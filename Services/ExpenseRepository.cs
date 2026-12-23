using System.Globalization;
using Eton.Models;
using Supabase.Postgrest;
using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace Eton.Services;

/// <summary>
/// Accesso alle spese. Come <see cref="NoteRepository"/>: ogni metodo riparte da
/// <see cref="SupabaseService.GetClientAsync"/> e non tiene mai il client in un campo.
/// <para>
/// Nessun controllo di autorizzazione qui dentro. Le query chiedono "le spese di questo spazio"
/// perché è il database a restituire già solo quelle che si possono vedere: filtrare lato client
/// sarebbe teatro, dato che chiunque può interrogare PostgREST con la chiave anon, che è pubblica.
/// </para>
/// </summary>
public class ExpenseRepository
{
    private readonly SupabaseService _supabase;
    private readonly RecurringExpenseRepository _ricorrenti;

    public ExpenseRepository(SupabaseService supabase, RecurringExpenseRepository ricorrenti)
    {
        _supabase = supabase;
        _ricorrenti = ricorrenti;
    }

    // È il max_rows di PostgREST (supabase/config.toml) e deve restare minore o uguale al tetto:
    // il ciclo si ferma al primo blocco con meno righe di quante ne ha chieste. Con un blocco
    // più grande del tetto ogni risposta sarebbe corta e ci si fermerebbe al primo giro.
    internal const int RighePerBlocco = 1000;

    internal static Task<IReadOnlyList<Expense>> LeggiABlocchiAsync(Func<int, int, Task<IReadOnlyList<Expense>>> blocco)
        => LeggiABlocchiAsync(blocco, e => e.Id);

    // Separato da ElencaAsync per provarlo senza il client: blocco(da, a) chiede le righe
    // con estremi inclusi, come .Range. L'offset conta le righe lette, duplicati compresi;
    // in fondo si deduplica per chiave (l'Id della riga) e vince la prima occorrenza.
    internal static async Task<IReadOnlyList<T>> LeggiABlocchiAsync<T>(Func<int, int, Task<IReadOnlyList<T>>> blocco, Func<T, Guid> chiave)
    {
        var righeLette = new List<T>();
        while (true)
        {
            var righe = await blocco(righeLette.Count, righeLette.Count + RighePerBlocco - 1);
            righeLette.AddRange(righe);
            if (righe.Count < RighePerBlocco) return righeLette.DistinctBy(chiave).ToList();
        }
    }

    /// <summary>Le spese di uno spazio con spent_on nell'intervallo [<paramref name="da"/>,
    /// <paramref name="a"/>], estremi inclusi, in ordine spent_on desc e poi id desc. Il secondo
    /// criterio è univoco e serve perché i blocchi successivi non saltino né ripetano righe fra
    /// spese della stessa data: con il solo spent_on l'ordine fra pari data non è garantito da
    /// una richiesta all'altra.
    /// <para>
    /// PostgREST tronca ogni risposta a max_rows senza errore: si legge a blocchi di
    /// RighePerBlocco finché un blocco torna incompleto. Se il totale è un multiplo esatto del
    /// blocco, serve un giro in più che torna vuoto.
    /// Una spesa ripetuta fra due blocchi si scarta per Id: vince la prima occorrenza letta.
    /// Inserimenti o eliminazioni possono ancora far saltare una riga in quella sola lettura,
    /// oltre 1000 spese nel periodo; si accetta: la lettura successiva è di nuovo esatta.
    /// </para>
    /// <para>
    /// Get() senza argomenti manda sempre Prefer: count=estimated, e sopra max_rows PostgREST usa
    /// come totale la stima del planner. PostgREST risponde 416 quando l'offset di un Range supera
    /// il totale: con una stima bassa un blocco che esiste davvero tornerebbe 416 e farebbe fallire
    /// la lettura. Con il conteggio esatto l'offset non supera mai il totale: il ciclo avanza solo
    /// dopo un blocco pieno, e un offset uguale al totale dà un blocco vuoto, non 416. Resta
    /// possibile solo se un altro membro elimina spese fra due blocchi, e allora la lettura
    /// fallisce e si riprova. Il conteggio è sulle sole righe filtrate per spazio e periodo.
    /// </para>
    /// <para>
    /// L'intervallo e non un singolo mese perché la pagina ha bisogno del mese corrente E di
    /// quello precedente per il confronto: due viaggi di rete dove ne basta uno sono due viaggi
    /// di rete.
    /// </para>
    /// <para>
    /// spent_on è un 'date', e il filtro va scritto come stringa 'yyyy-MM-dd' con
    /// CultureInfo.InvariantCulture: InvariantGlobalization è attivo e non esistono culture da
    /// impostare.
    /// </para>
    /// <para>
    /// Le due date usano .Filter e non .Where, a differenza della riga sopra e di ogni altro
    /// repository del progetto: è una deroga deliberata, come l'id generato dal client in
    /// <see cref="CreaAsync"/> e come SpentOn su DateTime invece che DateOnly (v. Models/Expense.cs).
    /// spent_on è un 'date', mentre <paramref name="da"/> e <paramref name="a"/> sono DateTime e si
    /// portano dietro un'ora e un Kind. Con .Where(e => e.SpentOn >= da) la stringa spedita la
    /// costruisce il convertitore della libreria, e quale sia esattamente — con o senza orario, con
    /// o senza offset — è un dettaglio interno che non si vede leggendo questa riga. Con .Filter e
    /// una stringa 'yyyy-MM-dd' scritta a mano, ciò che arriva al database è visibile qui, e il
    /// confine del giorno non dipende da niente che stia fuori da questo file. Detto con onestà: il
    /// convertitore della libreria è stato provato, e scrive l'orario a orologio senza convertirlo
    /// in UTC — anche .Where avrebbe funzionato. La ragione di preferire .Filter non è che l'altro
    /// rompe, è che qui la correttezza si legge sulla riga invece di dipendere da un comportamento
    /// verificato altrove.
    /// </para>
    /// <para>
    /// Privato di proposito: è il divieto del design delle ricorrenti §5. L'unico percorso di
    /// lettura è <see cref="ElencaConPrevisteAsync"/>; un chiamante diretto farebbe divergere i
    /// totali di due membri senza che nessun test se ne accorga.
    /// </para>
    /// </summary>
    private async Task<IReadOnlyList<Expense>> ElencaAsync(Guid spazioId, DateTime da, DateTime a)
    {
        var client = await _supabase.GetClientAsync();
        return await LeggiABlocchiAsync(async (inizio, fine) => (await client.From<Expense>()
                .Where(e => e.SpaceId == spazioId)
                .Filter("spent_on", Constants.Operator.GreaterThanOrEqual, da.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture))
                .Filter("spent_on", Constants.Operator.LessThanOrEqual, a.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture))
                .Order("spent_on", Constants.Ordering.Descending)
                .Order("id", Constants.Ordering.Descending)
                .Range(inizio, fine)
                .Get(default, Constants.CountType.Exact)).Models);
    }

    /// <summary>L'unico percorso di lettura delle spese (divieto §5 del design delle ricorrenti).
    /// All'apertura materializza le occorrenze scadute delle regole di cui l'utente corrente è il
    /// pagante — la policy di insert non ammette le altre, v. <see cref="MaterializzaAsync"/> —
    /// poi fonde le righe vere con le previste di chiunque. Se la lettura delle regole fallisce,
    /// fallisce tutto, di proposito: senza regole il totale sarebbe sbagliato senza dirlo.</summary>
    public async Task<SpeseDelPeriodo> ElencaConPrevisteAsync(Guid spazioId, DateTime da, DateTime a)
    {
        var oggi = DateTime.Today;
        var regole = await _ricorrenti.ElencaAsync(spazioId);
        await MaterializzaAsync(regole, oggi);
        var vere = await ElencaAsync(spazioId, da, a);
        return CalcoliRicorrenti.Fondi(vere, regole, da, a, oggi);
    }

    /// <summary>Tutta la storia di un fondo: le sue ricariche (le spese con recurring_id del fondo) e le spese pagate da lui
    /// (fund_id), più le ricariche previste e non ancora scritte. Non passa da <see cref="ElencaConPrevisteAsync"/>
    /// perché serve ogni movimento del fondo dall'inizio, non un intervallo di date, e non materializza: le previste
    /// restano righe in memoria, non si scrivono.</summary>
    public async Task<IReadOnlyList<Expense>> MovimentiDelFondoAsync(RecurringExpense fondo)
    {
        var client = await _supabase.GetClientAsync();
        Task<IReadOnlyList<Expense>> Leggi(string colonna) => LeggiABlocchiAsync(async (inizio, fine) => (await client.From<Expense>()
                .Where(e => e.SpaceId == fondo.SpaceId)
                .Filter(colonna, Constants.Operator.Equals, fondo.Id.ToString())
                .Order("spent_on", Constants.Ordering.Descending)
                .Order("id", Constants.Ordering.Descending)
                .Range(inizio, fine)
                .Get(default, Constants.CountType.Exact)).Models);
        var ricariche = await Leggi("recurring_id");
        var dalFondo = await Leggi("fund_id");

        var oggi = DateTime.Today;
        return CalcoliRicorrenti.Fondi([.. ricariche, .. dalFondo], [fondo], fondo.StartsOn, oggi, oggi).Righe;
    }

    /// <summary>Le spese pagate con una delle <paramref name="carte"/> (card_id), tutte, senza intervallo di date: il saldo di
    /// una carta le vuole dal suo saldo iniziale in poi. Non materializza e non aggiunge previste. Senza carte non fa richieste.</summary>
    public async Task<IReadOnlyList<Expense>> SpeseDelleCarteAsync(Guid spazioId, IReadOnlyCollection<Guid> carte)
    {
        if (carte.Count == 0) return [];
        var client = await _supabase.GetClientAsync();
        var ids = carte.Cast<object>().ToList();
        return await LeggiABlocchiAsync(async (inizio, fine) => (await client.From<Expense>()
                .Where(e => e.SpaceId == spazioId)
                .Filter("card_id", Constants.Operator.In, ids)
                .Order("spent_on", Constants.Ordering.Descending)
                .Order("id", Constants.Ordering.Descending)
                .Range(inizio, fine)
                .Get(default, Constants.CountType.Exact)).Models);
    }

    /// <summary>Le categorie delle ultime 200 spese dello spazio, una voce per spesa: l'abitudine recente, in una richiesta sola.
    /// Senza le entrate e senza le occorrenze delle ricorrenti, che nascono da sole e non le sceglie nessuno.
    /// Non materializza e non aggiunge previste.</summary>
    public async Task<IReadOnlyList<string>> CategorieUsateAsync(Guid spazioId)
    {
        var client = await _supabase.GetClientAsync();
        var risposta = await client.From<Expense>()
            .Select("category,recurring_id")
            .Where(e => e.SpaceId == spazioId)
            .Filter("kind", Constants.Operator.Equals, TipoMovimento.Spesa)
            .Order("spent_on", Constants.Ordering.Descending)
            .Order("id", Constants.Ordering.Descending)
            .Limit(200)
            .Get();
        return [.. risposta.Models.Where(e => e.RecurringId is null).Select(e => e.Category)];
    }

    /// <summary>La data del movimento più in avanti dello spazio, o <c>null</c> se non ce n'è nessuno: solo i movimenti già
    /// segnati, di spesa e di entrata. Non materializza e non aggiunge previste. Serve all'elenco dei mesi del Registro
    /// (<see cref="CalcoliRegistro.MesiSceglibili"/>) e non entra in nessun totale.</summary>
    public async Task<DateTime?> UltimaDataAsync(Guid spazioId)
    {
        var client = await _supabase.GetClientAsync();
        var risposta = await client.From<Expense>()
            .Select("spent_on")
            .Where(e => e.SpaceId == spazioId)
            .Order("spent_on", Constants.Ordering.Descending)
            .Limit(1)
            .Get();
        return risposta.Models.Count == 0 ? null : risposta.Models[0].SpentOn;
    }

    /// <summary>I fondi di spesa dello spazio (stesso elenco e ordine di <see cref="CalcoliFondo.Sceglibili"/>) col loro
    /// stato a oggi; Stato è null se la prima ricarica deve ancora arrivare. Una lettura per fondo,
    /// in sequenza: i fondi di uno spazio sono pochi.</summary>
    public async Task<IReadOnlyList<(RecurringExpense Fondo, StatoFondo? Stato)>> StatiDeiFondiAsync(Guid spazioId)
    {
        // Come MovimentiDelFondoAsync, che taglia le previste alla stessa data.
        var oggi = DateTime.Today;
        var fondi = CalcoliFondo.Sceglibili(await _ricorrenti.ElencaAsync(spazioId), null);
        var stati = new List<(RecurringExpense Fondo, StatoFondo? Stato)>();
        foreach (var fondo in fondi)
            stati.Add((fondo, CalcoliFondo.Stato(fondo, await MovimentiDelFondoAsync(fondo), oggi)));
        return stati;
    }

    /// <summary>Scrive le occorrenze scadute delle regole di cui l'utente corrente è il pagante:
    /// la policy di insert su expenses accetta un recurring_id solo se la regola è dello stesso
    /// spazio e dello stesso pagante. Una regola per volta, ciascuna nel proprio try/catch: una
    /// regola che fallisce non ferma le altre, e la previsione di <see cref="CalcoliRicorrenti.Fondi"/>
    /// copre comunque il totale.</summary>
    private async Task MaterializzaAsync(IReadOnlyList<RecurringExpense> regole, DateTime oggi)
    {
        var client = await _supabase.GetClientAsync();
        // Come AllineatoreProfilo: l'identità si legge dal client già in mano; nessun repository dipende da AuthStateService.
        if (!Guid.TryParse(client.Auth.CurrentSession?.User?.Id, out var io)) return;

        foreach (var r in regole.Where(r => r.PaidBy == io))
        {
            try
            {
                var dovuti = CalcoliRicorrenti.Dovuti(r.StartsOn, r.EndsOn, r.EveryMonths, r.DayOfMonth, r.MaterializedThrough, r.StartsOn, oggi);
                if (dovuti.Count == 0) continue;

                // Colonna per colonna da CalcoliRicorrenti.Occorrenza, senza regole di dominio: PaidBy
                // viene dalla regola, che il Where sopra ha già filtrato a r.PaidBy == io.
                var occorrenze = dovuti.Select(d => Riga(CalcoliRicorrenti.Occorrenza(r, d))).ToList();

                await client.From<OccorrenzaRicorrente>().Upsert(occorrenze, SenzaDoppioni());

                // Prima l'upsert, poi il watermark: se il watermark fallisce, al giro dopo gli
                // inserimenti si ripetono e il vincolo unique li ignora.
                await _ricorrenti.AvanzaWatermarkAsync(r.Id, dovuti[^1].Periodo);
                // La fusione che segue vede la regola come la vede ora il database.
                r.MaterializedThrough = dovuti[^1].Periodo;
            }
            catch (Exception ex)
            {
                Diagnostica.ErroreGestito($"[Ricorrenti] Occorrenze non scritte per una regola: {ex.Message}");
            }
        }
    }

    /// <summary>Scrive subito il movimento del mese di una regola appena creata, con la data <paramref name="data"/>: la stessa riga
    /// che scriverebbe la materializzazione, per il periodo di <paramref name="periodo"/> anche quando la data cade nel mese dopo.
    /// Errori di rete e del database sulla scrittura risalgono al chiamante; il watermark no: il movimento c'è già, e la
    /// materializzazione lo ripete senza raddoppiarlo.</summary>
    public async Task PrimaOccorrenzaAsync(RecurringExpense regola, DateTime periodo, DateTime data)
    {
        var client = await _supabase.GetClientAsync();
        var dovuto = new PeriodoDovuto(CalcoliRicorrenti.Periodo(periodo), periodo);
        var occorrenza = CalcoliRicorrenti.Occorrenza(regola, dovuto);
        occorrenza.SpentOn = data;

        await client.From<OccorrenzaRicorrente>().Upsert(new List<OccorrenzaRicorrente> { Riga(occorrenza) }, SenzaDoppioni());
        try { await _ricorrenti.AvanzaWatermarkAsync(regola.Id, dovuto.Periodo); }
        catch (Exception ex)
        {
            Diagnostica.ErroreGestito($"[Spese] Watermark della regola non avanzato: {ex.Message}");
        }
    }

    // Colonna per colonna da CalcoliRicorrenti.Occorrenza: tipo e carta li copia il database dalla regola.
    private static OccorrenzaRicorrente Riga(Expense e) => new()
    {
        Id              = e.Id,
        SpaceId         = e.SpaceId,
        PaidBy          = e.PaidBy,
        Amount          = e.Amount,
        Description     = e.Description,
        Category        = e.Category,
        SpentOn         = PerIlDatabase(e.SpentOn),
        RecurringId     = e.RecurringId!.Value,
        RecurringPeriod = PerIlDatabase(e.RecurringPeriod!.Value)
    };

    // OnConflict perché senza PostgREST risolverebbe il conflitto sulla chiave primaria, e con l'id generato dal client
    // la corsa fra due schede darebbe 23505 invece di un doppione ignorato. IgnoreDuplicates e mai MergeDuplicates, che
    // sovrascriverebbe con l'importo della regola una spesa già corretta a mano.
    private static QueryOptions SenzaDoppioni() => new()
    {
        OnConflict = "recurring_id,recurring_period",
        DuplicateResolution = QueryOptions.DuplicateResolutionType.IgnoreDuplicates,
        Returning = QueryOptions.ReturnType.Minimal
    };

    public async Task<Expense?> LeggiAsync(Guid speseId)
    {
        var client = await _supabase.GetClientAsync();
        var risposta = await client.From<Expense>().Where(e => e.Id == speseId).Get();
        return risposta.Models.FirstOrDefault();
    }

    /// <summary>Crea una spesa. L'id lo genera QUESTO metodo, con Guid.NewGuid(), e non il
    /// database: una spesa si segna al bar con la rete che va e viene, e se l'inserimento fallisce
    /// a metà non si sa se è passato. Con l'id generato dal client il ritentativo porta lo stesso
    /// uuid, quindi o passa (idempotente) o viene rifiutato dalla chiave primaria — mai una spesa
    /// doppia. Con l'id generato dal database ne nascerebbero due, identiche e indistinguibili.
    /// <para>
    /// Il pagante va passato esplicitamente e non dedotto qui, per la stessa ragione per cui
    /// <see cref="NoteRepository.CreaAsync"/> prende l'autore: la policy pretende
    /// paid_by = auth.uid(), quindi sbagliarlo produce un rifiuto netto invece di una riga firmata
    /// male.
    /// </para>
    /// <para>
    /// SpentOn passa da <see cref="PerIlDatabase"/> anche qui, ma non per correggere un difetto:
    /// l'inserimento produce già oggi la data giusta, perché .Insert() serializza il MODELLO e
    /// PostgrestContractResolver.CreateProperty aggancia a SpentOn il DateTimeConverter della
    /// libreria, che scrive il valore così com'è senza mai chiamare .ToUniversalTime() — a
    /// differenza di .Set() in <see cref="SalvaAsync"/>, dove si serializza un
    /// Dictionary&lt;object, object?&gt;, quel convertitore non entra in gioco e si ricade sul
    /// convertitore globale che converte davvero, ed è lì che nasceva il difetto corretto da
    /// PerIlDatabase. Il risultato di oggi non cambia: è un irrigidimento, non una correzione, e
    /// serve a togliere la dipendenza da un dettaglio interno della libreria — quale convertitore
    /// sceglie per il modello — che nessuno ci ha promesso di mantenere.
    /// </para>
    /// </summary>
    public async Task<Expense> CreaAsync(Guid spazioId, Guid pagante, decimal importo, string descrizione, string categoria, DateTime data, string tipo, Guid? fondo, Guid? carta = null)
    {
        if (fondo is not null && carta is not null)
            throw new ArgumentException("Una spesa si paga o da un fondo o con una carta, non con tutti e due.", nameof(carta));
        var client = await _supabase.GetClientAsync();
        var risposta = await client.From<Expense>().Insert(new Expense
        {
            Id          = Guid.NewGuid(),
            SpaceId     = spazioId,
            PaidBy      = pagante,
            Amount      = importo,
            Kind        = tipo,
            Description = descrizione.Trim(),
            Category    = categoria.Trim(),
            SpentOn     = PerIlDatabase(data),
            // Un'entrata non esce da un fondo.
            FundId      = tipo == TipoMovimento.Spesa ? fondo : null,
            CardId      = carta
        });

        return risposta.Models.FirstOrDefault()
               ?? throw new InvalidOperationException("Il database non ha restituito la spesa appena creata.");
    }

    /// <summary>
    /// Il valore di SpentOn così come deve arrivare al database quando si passa per .Set(), cioè
    /// per Table&lt;TModel&gt;.Update tramite un Dictionary&lt;object, object?&gt; invece che per
    /// il modello. Su questo percorso Newtonsoft instrada un DateTime a CreatePrimitiveContract e
    /// MAI a PostgrestContractResolver.CreateProperty: il DateTimeConverter della libreria (che
    /// non chiama ToUniversalTime) non entra in gioco, e si ricade sul convertitore globale — un
    /// IsoDateTimeConverter con AdjustToUniversal (Client.cs:55-63) — la cui WriteJson chiama
    /// .ToUniversalTime(). Su Kind = Unspecified quella chiamata tratta il valore come Local e
    /// sottrae il fuso, spostando la data indietro di un giorno quando il fuso è positivo
    /// (l'Italia in agosto è UTC+2): 2026-08-25 00:00 diventava 2026-08-24T22:00:00Z.
    /// <para>
    /// La cura NON è passare la stringa "yyyy-MM-dd" già formattata come fa ElencaAsync per i
    /// filtri: provato che Table&lt;TModel&gt;.Set(Expression&lt;Func&lt;TModel, object&gt;&gt;,
    /// object?) confronta il tipo del valore con quello atteso dalla proprietà
    /// (setExpressionVisitor.ExpectedType.IsInstanceOfType(value), Table.cs:535 del pacchetto
    /// decompilato) e rifiuta con ArgumentException una string dove la proprietà è un DateTime.
    /// La cura è specificare Kind = Utc PRIMA che il valore raggiunga il convertitore:
    /// .ToUniversalTime() su un valore già Utc è, per specifica .NET, un'operazione nulla — non
    /// applica alcun offset — quindi la parte di data resta quella scritta qui.
    /// </para>
    /// </summary>
    internal static DateTime PerIlDatabase(DateTime data) => DateTime.SpecifyKind(data.Date, DateTimeKind.Utc);

    /// <summary>
    /// Salva, ma solo se nessuno ha scritto dopo di te: <paramref name="versioneLetta"/> entra
    /// come FILTRO, non come valore da scrivere — su version il client non ha nemmeno il
    /// privilegio di colonna. Zero righe toccate significa "non se ne fa niente", ma i motivi
    /// sono tre e vanno distinti, altrimenti si dice all'utente di riprovare quando riprovare
    /// non serve. Un solo salvataggio, che scrive sempre fondo e carta (null toglie): una spesa
    /// si paga o da un fondo o con una carta, non con tutti e due.
    /// </summary>
    public async Task<RisultatoSalvataggio<Expense>> SalvaAsync(Guid speseId, int versioneLetta, decimal importo, string descrizione, string categoria, DateTime data, Guid? fondo, Guid? carta)
    {
        if (fondo is not null && carta is not null)
            throw new ArgumentException("Una spesa si paga o da un fondo o con una carta, non con tutti e due.", nameof(carta));
        var client = await _supabase.GetClientAsync();
        var risposta = await client.From<Expense>()
            .Where(e => e.Id == speseId && e.Version == versioneLetta)
            .Set(e => e.Amount, importo)
            .Set(e => e.Description, descrizione.Trim())
            .Set(e => e.Category, categoria.Trim())
            .Set(e => e.SpentOn, PerIlDatabase(data))
            .Set(e => e.FundId!, fondo)
            .Set(e => e.CardId!, carta)
            .Update();

        if (risposta.Models.Count > 0)
            return new RisultatoSalvataggio<Expense>(EsitoSalvataggio.Salvata, risposta.Models[0]);

        // Una seconda lettura per capire QUALE dei tre casi è: la prima query non lo dice, perché
        // "filtrata dalla RLS" e "versione non combacia" producono entrambe zero righe.
        var attuale = await LeggiAsync(speseId);

        if (attuale is null)
            return new RisultatoSalvataggio<Expense>(EsitoSalvataggio.Sparita, null);

        // La distinzione è quasi sempre esatta, ma non del tutto, e conviene saperlo: se chi salva
        // non ha diritto di scrittura E nell'intervallo fra l'UPDATE e questa rilettura chi ha
        // diritto salva davvero, la versione risulta cambiata e il caso viene letto come Conflitto
        // invece che come Rifiutata. Stessa finestra di NoteRepository.SalvaAsync, stesso motivo:
        // v. quel metodo.
        return attuale.Version != versioneLetta
            ? new RisultatoSalvataggio<Expense>(EsitoSalvataggio.Conflitto, attuale)
            : new RisultatoSalvataggio<Expense>(EsitoSalvataggio.Rifiutata, attuale);
    }

    /// <summary>Elimina. False se la RLS ha rifiutato — non sei né chi ha pagato né il proprietario
    /// dello spazio. Non lancia: il rifiuto è una risposta, non un guasto.
    /// <para>
    /// La lettura preventiva non è una cautela generica, è necessaria proprio QUI, come in
    /// <see cref="NoteRepository.EliminaAsync"/>: su 'expenses' expenses_select chiede
    /// is_space_member(space_id), mentre expenses_delete chiede paid_by = auth.uid() or
    /// is_space_owner(space_id). Sono le stesse condizioni di 'notes' (notes_select con
    /// is_space_member, notes_delete con owner_id = auth.uid() or is_space_owner), che si
    /// intersecano invece di contenersi: chi è membro dello spazio ma non ha pagato e non è
    /// proprietario vede la spesa ma non può cancellarla. La DELETE tocca zero righe E la rilettura
    /// di conferma ne trova zero, ma perché non ha il diritto di vederle, non perché siano sparite.
    /// Senza questa lettura il metodo direbbe "eliminata" su una spesa ancora lì e visibile a tutti
    /// gli altri membri — lo stesso rischio descritto nel commento lungo di
    /// NoteRepository.EliminaAsync, e qui vale identico: serve la stessa lettura prima e dopo.
    /// </para>
    /// <para>
    /// Il rovescio, dichiarato: siccome le due condizioni si intersecano, esiste anche il caso
    /// opposto — chi ha pagato una spesa ma poi è uscito dallo spazio soddisfa la condizione di
    /// DELETE (paid_by = auth.uid() non dipende dall'appartenenza) ma non quella di SELECT
    /// (is_space_member fallisce): la lettura preventiva non trova niente, il metodo restituisce
    /// false prima ancora di provare a cancellare, e chi chiama legge "non trovata" su una spesa
    /// che invece c'è, e che sarebbe stato in diritto di rimuovere. È un vicolo cieco raro, e si
    /// accetta perché l'alternativa — cancellare alla cieca senza lettura preventiva — direbbe
    /// "eliminata" su una spesa ancora lì e visibile a tutti gli altri membri, che è la bugia
    /// peggiore delle due.
    /// </para>
    /// </summary>
    public async Task<bool> EliminaAsync(Guid speseId)
    {
        var client = await _supabase.GetClientAsync();

        var prima = await client.From<Expense>().Where(e => e.Id == speseId).Get();
        if (prima.Models.Count == 0) return false;

        await client.From<Expense>().Where(e => e.Id == speseId).Delete();

        var dopo = await client.From<Expense>().Where(e => e.Id == speseId).Get();
        return dopo.Models.Count == 0;
    }

    // Ogni id pesa ≈ 45 caratteri nella riga di richiesta dopo la codifica: 100 id ≈ 4,5 KB, ben
    // sotto i tetti tipici (quello del gateway di Supabase non è documentato nel repo). Un insieme
    // vuoto produce zero blocchi e quindi zero richieste: niente `in.()` vuoto, che filtrerebbe male.
    private const int IdPerRichiesta = 100;

    // Helper perché questa è la regola che i test provano senza database.
    internal static IReadOnlyList<string> TipiAmmessi(string categoria, IReadOnlyList<string> personali) =>
        new[] { TipoMovimento.Spesa, TipoMovimento.Entrata }
            .Where(tipo => CategorieSpesa.Conosciuta(categoria, tipo, personali)).ToList();

    /// <summary>
    /// Cambia la categoria a più spese con un UPDATE per blocco di <see cref="IdPerRichiesta"/> id.
    /// Il filtro su kind impedisce di dare una categoria di spesa a un'entrata o il contrario
    /// (spec 2.4 §5.1): quelle righe tornano fra le rifiutate.
    /// Non è atomica nemmeno fra i blocchi: se una richiesta fallisce a metà l'eccezione risale e i
    /// blocchi già passati restano applicati (accettato: senza blocchi una selezione grande non
    /// funzionerebbe affatto; l'eccezione la gestisce la pagina). Vince l'ultima scrittura, senza
    /// filtro su version: si accetta perché la categoria sceglie da un elenco chiuso. Se un giorno si
    /// vorranno cambiare gli importi in massa, questa scelta va rivista (spec §5.4).
    /// La rilettura delle non toccate separa "non erano tue" (ancora presenti: la RLS ha escluso
    /// l'UPDATE) da "non c'erano più" (correzione 8 del piano).
    /// </summary>
    public async Task<EsitoMassa> CambiaCategoriaAsync(IReadOnlyCollection<Guid> ids, string categoria, IReadOnlyList<string> personali)
    {
        var valore = categoria.Trim();
        var tipi = TipiAmmessi(valore, personali);
        var richieste = ids.ToHashSet();
        var client = await _supabase.GetClientAsync();

        var toccate = new HashSet<Guid>();
        // Categoria che nessun tipo ammette: nessun UPDATE (un `kind=in.()` vuoto filtrerebbe male), e la
        // rilettura sotto smista tutta la selezione fra rifiutate e sparite.
        IReadOnlyCollection<Guid> daAggiornare = tipi.Count > 0 ? richieste : [];
        var kindAmmessi = tipi.Cast<object>().ToList();
        foreach (var blocco in daAggiornare.Chunk(IdPerRichiesta))
        {
            var risposta = await client.From<Expense>()
                .Filter("id", Constants.Operator.In, blocco.Cast<object>().ToList())
                .Filter("kind", Constants.Operator.In, kindAmmessi)
                .Set(e => e.Category, valore)
                .Update();
            toccate.UnionWith(risposta.Models.Select(e => e.Id));
        }

        var nonToccate = richieste.Where(id => !toccate.Contains(id)).ToList();
        var ancoraPresenti = await LeggiIdAsync(client, nonToccate);

        return EsitoMassa.DaModifica(richieste, toccate, ancoraPresenti);
    }

    /// <summary>
    /// Elimina più spese. Per il perché della lettura prima, con SELECT e DELETE che hanno
    /// condizioni RLS che si intersecano, v. <see cref="EliminaAsync"/>. Decisione del 7 ottobre:
    /// mai contare dalla risposta del DELETE (è un Task senza righe) e mai "richiesti meno presenti
    /// dopo", che direbbe "tutte eliminate" su righe che la RLS ha solo reso invisibili. Una riga
    /// già assente prima si conta fra le Sparite.
    /// Le richieste vanno a blocchi di <see cref="IdPerRichiesta"/> id, quindi l'azione non è atomica
    /// nemmeno fra i blocchi: se una richiesta fallisce a metà l'eccezione risale e i blocchi già
    /// passati restano applicati (accettato; l'eccezione la gestisce la pagina).
    /// </summary>
    public async Task<EsitoMassa> EliminaTutteAsync(IReadOnlyCollection<Guid> ids)
    {
        var richieste = ids.ToHashSet();
        var client = await _supabase.GetClientAsync();

        var prima = await LeggiIdAsync(client, richieste);
        foreach (var blocco in prima.Chunk(IdPerRichiesta))
        {
            await client.From<Expense>()
                .Filter("id", Constants.Operator.In, blocco.Cast<object>().ToList())
                .Delete();
        }

        var dopo = await LeggiIdAsync(client, prima);
        return EsitoMassa.DaEliminazione(richieste, prima, dopo);
    }

    // Tre call-site (due letture e una rilettura): per questo è un helper. Richieste in sequenza, a blocchi.
    private static async Task<IReadOnlySet<Guid>> LeggiIdAsync(SupabaseClient client, IReadOnlyCollection<Guid> ids)
    {
        var trovati = new HashSet<Guid>();
        foreach (var blocco in ids.Chunk(IdPerRichiesta))
        {
            var risposta = await client.From<Expense>()
                .Filter("id", Constants.Operator.In, blocco.Cast<object>().ToList())
                .Get();
            trovati.UnionWith(risposta.Models.Select(e => e.Id));
        }
        return trovati;
    }
}

/// <summary>Modello di sola scrittura per la materializzazione delle occorrenze ricorrenti: esiste
/// perché in Postgrest 4.4.0 <c>Upsert</c> serializza con <c>IsInsert</c> e <c>IsUpsert</c> insieme,
/// e <c>PostgrestContractResolver.CreateProperty</c> ignora anche le colonne <c>IgnoreOnUpdate</c> —
/// un <c>Upsert&lt;Expense&gt;</c> ometterebbe space_id, paid_by, recurring_id e recurring_period
/// (23502). Le colonne sono quelle del grant INSERT di expenses, e <c>PrivilegiInsertTests</c> lo
/// verifica; nessun flag ignore, e <c>FusioneRicorrentiTests</c> lo fissa. Non si legge mai con
/// questo tipo.
/// kind manca di proposito: lo copia dalla regola il trigger expenses_before_insert.</summary>
[Table("expenses")]
internal sealed class OccorrenzaRicorrente : BaseModel
{
    [PrimaryKey("id", true)] public Guid Id { get; set; }
    [Column("space_id")] public Guid SpaceId { get; set; }
    [Column("paid_by")] public Guid PaidBy { get; set; }
    [Column("amount")] public decimal Amount { get; set; }
    [Column("description")] public string Description { get; set; } = "";
    [Column("category")] public string Category { get; set; } = "";
    [Column("spent_on")] public DateTime SpentOn { get; set; }
    [Column("recurring_id")] public Guid RecurringId { get; set; }
    [Column("recurring_period")] public DateTime RecurringPeriod { get; set; }
}
