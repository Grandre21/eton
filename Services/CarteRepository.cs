using Eton.Models;
using Supabase.Postgrest;
using Supabase.Postgrest.Responses;

namespace Eton.Services;

/// <summary>Come BudgetRepository: client ripreso a ogni metodo; l'autorizzazione spetta alla RLS.</summary>
public class CarteRepository
{
    private readonly SupabaseService _supabase;
    private readonly ExpenseRepository _spese;
    private readonly RecurringExpenseRepository _ricorrenti;
    private readonly PassaggiRepository _passaggi;

    public CarteRepository(SupabaseService supabase, ExpenseRepository spese, RecurringExpenseRepository ricorrenti, PassaggiRepository passaggi)
    {
        _supabase = supabase;
        _spese = spese;
        _ricorrenti = ricorrenti;
        _passaggi = passaggi;
    }

    /// <summary>Tutte le carte dello spazio, dalla più vecchia: archiviate comprese, ed eliminate comprese (<see cref="Card.EliminataIl"/>),
    /// che servono ai nomi dei movimenti passati; <see cref="CalcoliCarte.Elenco"/> non le mostra mai.</summary>
    public async Task<IReadOnlyList<Card>> ElencaAsync(Guid spazioId)
    {
        var client = await _supabase.GetClientAsync();
        var risposta = await client.From<Card>().Where(c => c.SpaceId == spazioId)
            .Order("created_at", Constants.Ordering.Ascending).Get();
        return risposta.Models;
    }

    public async Task<Card?> LeggiAsync(Guid cartaId)
    {
        var client = await _supabase.GetClientAsync();
        var risposta = await client.From<Card>().Where(c => c.Id == cartaId).Get();
        return risposta.Models.FirstOrDefault();
    }

    /// <summary>Una carta collegata a un fondo prende il saldo dal fondo: il saldo iniziale deve essere zero. Una sezione
    /// (salvadanaio o investimento) vuole la madre e nessun fondo; una carta di pagamento nessuna madre.</summary>
    public async Task<Card> CreaAsync(Guid spazioId, Guid autore, string nome, decimal saldoIniziale, DateTime dataSaldo, Guid? fondo = null,
        string tipo = TipoCarta.Pagamento, Guid? madre = null, Guid? id = null)
    {
        if (fondo is not null && saldoIniziale != 0)
            throw new ArgumentException("Una carta collegata a un fondo non ha un saldo iniziale: il saldo è quello del fondo.", nameof(saldoIniziale));
        ControllaTipo(tipo, madre, fondo);
        var client = await _supabase.GetClientAsync();
        var risposta = await client.From<Card>().Insert(new Card
        {
            Id = id ?? Guid.NewGuid(), SpaceId = spazioId, CreatedBy = autore, Name = nome.Trim(),
            OpeningBalance = saldoIniziale, OpeningBalanceOn = ExpenseRepository.PerIlDatabase(dataSaldo), FundId = fondo,
            Kind = tipo, ParentId = madre
        });
        return risposta.Models.FirstOrDefault()
            ?? throw new InvalidOperationException("Il database non ha restituito la carta appena creata.");
    }

    /// <summary>Un solo UPDATE col filtro di versione: il nome e, se <paramref name="cambioTipo"/> non è null, anche il tipo e la
    /// madre (da pagamento a sezione o al contrario). Kind e ParentId si scrivono solo allora: il trigger del database
    /// scatta se la colonna è nel SET anche a valore invariato. Il database rifiuta una carta con spese o con sezioni,
    /// una principale o con fondo. <paramref name="spiccioliVerso"/> (la sezione degli spiccioli, o null) si scrive sempre:
    /// il trigger guarda la colonna solo se il valore cambia, quindi riscriverla uguale non fa niente. Con un cambio di tipo si
    /// salta prima, come in <see cref="ArchiviaAsync"/>: spostare una sezione può far cadere «verso un'altra carta» e fermare una regola.</summary>
    public async Task<RisultatoSalvataggio<Card>> AggiornaAsync(Guid cartaId, int versioneLetta, string nome, (string Tipo, Guid? Madre)? cambioTipo, Guid? spiccioliVerso)
    {
        if (cambioTipo is { } controllo)
            ControllaTipo(controllo.Tipo, controllo.Madre, null);

        async Task<RisultatoSalvataggio<Card>> Scrivi()
        {
            var client = await _supabase.GetClientAsync();
            // Version è solo filtro: il trigger la incrementa e il grant non consente di scriverla.
            var query = client.From<Card>().Where(c => c.Id == cartaId && c.Version == versioneLetta)
                .Set(c => c.Name, nome.Trim()).Set(c => c.SpiccioliVerso!, spiccioliVerso);
            if (cambioTipo is { } cambio)
                query = query.Set(c => c.Kind, cambio.Tipo).Set(c => c.ParentId!, cambio.Madre);

            var risposta = await query.Update();
            return await Esito(risposta, cartaId, versioneLetta);
        }

        if (cambioTipo is null) return await Scrivi();
        return await DopoAverSaltato(versioneLetta, () => LeggiAsync(cartaId), SaltaFermi, Scrivi);
    }

    private static void ControllaTipo(string tipo, Guid? madre, Guid? fondo)
    {
        if (tipo != TipoCarta.Pagamento && (madre is null || fondo is not null))
            throw new ArgumentException("Una sezione sta dentro una carta e non ha un fondo.", nameof(madre));
        if (tipo == TipoCarta.Pagamento && madre is not null)
            throw new ArgumentException("Una carta di pagamento non ha una madre.", nameof(madre));
    }

    /// <summary>Archiviare toglie anche la principale: lo fa il trigger del database, il client scrive solo archived. Riattivare
    /// prima porta avanti il watermark delle regole ferme della carta (<see cref="PassaggiRepository.SaltaFermiAsync"/>): i
    /// passaggi trascorsi da ferma non si recuperano. Se il salto fallisce l'errore risale e la carta resta archiviata.</summary>
    public async Task<RisultatoSalvataggio<Card>> ArchiviaAsync(Guid cartaId, int versioneLetta, bool archiviata)
    {
        async Task<RisultatoSalvataggio<Card>> Scrivi()
        {
            var client = await _supabase.GetClientAsync();
            var risposta = await client.From<Card>().Where(c => c.Id == cartaId && c.Version == versioneLetta)
                .Set(c => c.Archived, archiviata).Update();
            return await Esito(risposta, cartaId, versioneLetta);
        }

        if (archiviata) return await Scrivi();
        return await DopoAverSaltato(versioneLetta, () => LeggiAsync(cartaId), SaltaFermi, Scrivi);
    }

    // Le regole ferme della carta avanzano al periodo di oggi, con le carte dello spazio così come sono ora.
    private async Task SaltaFermi(Card carta)
        => await _passaggi.SaltaFermiAsync(carta.SpaceId, carta.Id, await ElencaAsync(carta.SpaceId), DateTime.Today);

    /// <summary>Elimina una carta archiviata: la cancella o la nasconde, lo decide la funzione <c>delete_card</c> (v.
    /// <see cref="CalcoliCarte.Eliminazione"/>). Un rifiuto (23503) risale come eccezione: il pannello mostra una frase sua.</summary>
    public async Task EliminaAsync(Guid cartaId)
    {
        var client = await _supabase.GetClientAsync();
        await client.Rpc<string?>("delete_card", new Dictionary<string, object> { ["p_card"] = cartaId.ToString() });
    }

    /// <summary>Archivia, poi elimina.</summary>
    public async Task TogliAsync(Card letta)
    {
        if ((await ArchiviaAsync(letta.Id, letta.Version, true)).Esito != EsitoSalvataggio.Salvata)
            throw new InvalidOperationException("La carta non è stata nascosta.");
        await EliminaAsync(letta.Id);
    }

    /// <summary>Sceglie la principale dello spazio, o nessuna con <c>null</c>. Con una carta è un solo UPDATE: la vecchia
    /// principale la toglie il trigger <c>handle_card_update</c> nello stesso UPDATE. Se la carta non va bene (archiviata,
    /// sparita o non visibile) non è scritto niente e la vecchia principale resta. False se la carta non è stata toccata.</summary>
    public async Task<bool> ScegliPrincipaleAsync(Guid spazioId, Guid? cartaId)
    {
        var client = await _supabase.GetClientAsync();
        if (cartaId is not { } carta)
        {
            await client.From<Card>().Where(c => c.SpaceId == spazioId).Filter("is_primary", Constants.Operator.Equals, "true")
                .Set(c => c.IsPrimary, false).Update();
            return true;
        }

        var risposta = await client.From<Card>().Where(c => c.Id == carta && c.SpaceId == spazioId)
            .Filter("archived", Constants.Operator.Equals, "false")
            .Set(c => c.IsPrimary, true).Update();
        return risposta.Models.Count > 0;
    }

    // Zero righe distingue cancellazione, concorrenza e RLS, come in BudgetRepository.Esito.
    private async Task<RisultatoSalvataggio<Card>> Esito(ModeledResponse<Card> risposta, Guid cartaId, int versioneLetta)
    {
        if (risposta.Models.Count > 0)
            return new(EsitoSalvataggio.Salvata, risposta.Models[0]);
        var attuale = await LeggiAsync(cartaId);
        if (attuale is null) return new(EsitoSalvataggio.Sparita, null);
        return attuale.Version != versioneLetta
            ? new(EsitoSalvataggio.Conflitto, attuale)
            : new(EsitoSalvataggio.Rifiutata, attuale);
    }

    /// <summary>Rilegge la carta e, solo se la versione è ancora quella letta, chiama <paramref name="salta"/> e poi
    /// <paramref name="scrivi"/>. La versione si controlla PRIMA di saltare: se un'altra persona ha già riattivato la carta, le sue
    /// regole girano e i loro arretrati non vanno persi. Carta assente → Sparita; versione diversa → Conflitto con la carta letta.
    /// Se <paramref name="salta"/> lancia l'errore risale e <paramref name="scrivi"/> non parte.</summary>
    internal static async Task<RisultatoSalvataggio<Card>> DopoAverSaltato(int versioneLetta, Func<Task<Card?>> leggi, Func<Card, Task> salta,
        Func<Task<RisultatoSalvataggio<Card>>> scrivi)
    {
        var carta = await leggi();
        if (carta is null) return new(EsitoSalvataggio.Sparita, null);
        if (carta.Version != versioneLetta) return new(EsitoSalvataggio.Conflitto, carta);
        await salta(carta);
        return await scrivi();
    }

    /// <summary>Tutti i trasferimenti dello spazio, dal più recente, letti a blocchi come le spese
    /// (<see cref="ExpenseRepository.LeggiABlocchiAsync{T}"/>).</summary>
    public async Task<IReadOnlyList<CardTransfer>> TrasferimentiAsync(Guid spazioId)
    {
        var client = await _supabase.GetClientAsync();
        return await ExpenseRepository.LeggiABlocchiAsync<CardTransfer>(async (inizio, fine) => (await client.From<CardTransfer>()
                .Where(t => t.SpaceId == spazioId)
                .Order("transferred_on", Constants.Ordering.Descending)
                .Order("id", Constants.Ordering.Descending)
                .Range(inizio, fine)
                .Get(default, Constants.CountType.Exact)).Models, t => t.Id);
    }

    /// <summary>Sposta denaro su <paramref name="aCarta"/>, da <paramref name="daCarta"/> o, se null, da fuori. Con <paramref name="id"/>
    /// chi chiama sceglie la chiave, per riconoscere una scrittura ripetuta.</summary>
    public async Task<CardTransfer> TrasferisciAsync(Guid spazioId, Guid autore, Guid? daCarta, Guid aCarta, decimal importo, DateTime data, string? nota, Guid? id = null)
    {
        if (importo <= 0)
            throw new ArgumentException("L'importo di un trasferimento è maggiore di zero.", nameof(importo));
        if (daCarta == aCarta)
            throw new ArgumentException("Un trasferimento va da una carta a un'altra.", nameof(aCarta));
        var client = await _supabase.GetClientAsync();
        var risposta = await client.From<CardTransfer>().Insert(new CardTransfer
        {
            Id = id ?? Guid.NewGuid(), SpaceId = spazioId, FromCardId = daCarta, ToCardId = aCarta, Amount = importo,
            TransferredOn = ExpenseRepository.PerIlDatabase(data), CreatedBy = autore,
            Note = string.IsNullOrWhiteSpace(nota) ? null : nota.Trim()
        });
        return risposta.Models.FirstOrDefault()
            ?? throw new InvalidOperationException("Il database non ha restituito il trasferimento appena creato.");
    }

    /// <summary>Registra un allineamento del saldo di <paramref name="cartaId"/>: <paramref name="differenza"/> positiva entra
    /// da fuori, negativa esce verso fuori (<see cref="CalcoliCarte.TrasferimentoDiAllineamento"/>). Poi segna la carta come
    /// allineata (<see cref="SegnaAllineataAsync"/>); se quel segno fallisce l'errore è solo registrato, perché il trasferimento
    /// è già salvato.</summary>
    public async Task<CardTransfer> AllineaAsync(Guid spazioId, Guid autore, Guid cartaId, decimal differenza, DateTime data, string? nota)
    {
        var trasferimento = CalcoliCarte.TrasferimentoDiAllineamento(spazioId, cartaId, differenza, ExpenseRepository.PerIlDatabase(data), nota, autore);
        var client = await _supabase.GetClientAsync();
        var risposta = await client.From<CardTransfer>().Insert(trasferimento);
        var creato = risposta.Models.FirstOrDefault()
            ?? throw new InvalidOperationException("Il database non ha restituito il trasferimento appena creato.");
        try
        {
            await SegnaAllineataAsync(cartaId);
        }
        catch (Exception ex)
        {
            // Il promemoria sbagliato di un giorno non vale un errore a schermo dopo un trasferimento già salvato.
            Diagnostica.ErroreGestito($"[Carte] Allineamento non segnato: {ex.Message}");
        }
        return creato;
    }

    /// <summary>Segna il valore di oggi di un investimento e il giorno a cui si riferisce; il database segna anche l'allineamento.
    /// False se nessuna riga è stata toccata (la carta non c'è più o non è visibile). Il database rifiuta un valore su una carta che
    /// non è un investimento.</summary>
    public async Task<bool> AggiornaValoreAsync(Guid cartaId, decimal valore, DateTime data)
    {
        if (valore < 0)
            throw new ArgumentOutOfRangeException(nameof(valore), valore, "Il valore di un investimento è zero o più.");
        var client = await _supabase.GetClientAsync();
        // Nessun filtro di versione: l'ultimo valore scritto vince, come un allineamento.
        // AllineataIl è solo il segnale (l'ora la scrive il database): senza, riscrivere lo stesso valore con lo stesso giorno non
        // cambierebbe niente per il trigger e l'allineamento non conterebbe.
        var risposta = await client.From<Card>().Where(c => c.Id == cartaId)
            .Set(c => c.Valore!, (decimal?)valore).Set(c => c.ValoreAl!, (DateTime?)ExpenseRepository.PerIlDatabase(data))
            .Set(c => c.AllineataIl!, (DateTime?)DateTime.UtcNow).Update();
        return risposta.Models.Count > 0;
    }

    /// <summary>Scrive l'obiettivo di un salvadanaio, la cifra e il giorno entro cui (facoltativo); tutti e due null lo tolgono.
    /// False se nessuna riga è stata toccata (la carta non c'è più o non è visibile). Il database rifiuta un obiettivo su una
    /// carta che non è un salvadanaio.</summary>
    public async Task<bool> AggiornaObiettivoAsync(Guid cartaId, decimal? obiettivo, DateTime? entro)
    {
        if (obiettivo <= 0)
            throw new ArgumentOutOfRangeException(nameof(obiettivo), obiettivo, "Un obiettivo è maggiore di zero.");
        if (entro is not null && obiettivo is null)
            throw new ArgumentException("La data di un obiettivo vuole anche la cifra.", nameof(entro));
        var client = await _supabase.GetClientAsync();
        // Nessun filtro di versione: l'ultimo obiettivo scritto vince, come il valore di un investimento.
        var risposta = await client.From<Card>().Where(c => c.Id == cartaId)
            .Set(c => c.Obiettivo!, obiettivo)
            .Set(c => c.ObiettivoEntro!, entro is { } giorno ? ExpenseRepository.PerIlDatabase(giorno) : (DateTime?)null)
            .Update();
        return risposta.Models.Count > 0;
    }

    /// <summary>Segna che la carta è stata allineata adesso: l'ora la scrive il database, quella mandata è solo il segnale.
    /// False se nessuna riga è stata toccata.</summary>
    public async Task<bool> SegnaAllineataAsync(Guid cartaId)
    {
        var client = await _supabase.GetClientAsync();
        var risposta = await client.From<Card>().Where(c => c.Id == cartaId)
            .Set(c => c.AllineataIl!, (DateTime?)DateTime.UtcNow).Update();
        return risposta.Models.Count > 0;
    }

    public async Task<bool> AnnullaTrasferimentoAsync(Guid trasferimentoId)
    {
        var client = await _supabase.GetClientAsync();
        // Le due letture distinguono una riga assente da una DELETE filtrata dalla RLS.
        var prima = await client.From<CardTransfer>().Where(t => t.Id == trasferimentoId).Get();
        if (prima.Models.Count == 0) return false;
        await client.From<CardTransfer>().Where(t => t.Id == trasferimentoId).Delete();
        var dopo = await client.From<CardTransfer>().Where(t => t.Id == trasferimentoId).Get();
        return dopo.Models.Count == 0;
    }

    /// <summary>Tutto ciò che serve a <see cref="CalcoliCarte"/>: carte, regole, trasferimenti e le spese delle carte più i
    /// movimenti di ogni fondo (quelli scelti fra i sceglibili e quelli collegati a una carta). La ricarica di un fondo
    /// pagata con una carta sta in entrambe le letture: si unisce per Id. Legge anche i passaggi ricorrenti e scrive quelli
    /// dovuti fino a oggi (<see cref="PassaggiRepository.GeneraAsync"/>), che entrano nei trasferimenti.</summary>
    public async Task<DatiCarte> LeggiDatiAsync(Guid spazioId)
    {
        var carte = await ElencaAsync(spazioId);
        var regole = await _ricorrenti.ElencaAsync(spazioId);

        // Le regole si leggono PRIMA dei trasferimenti: un watermark avanzato implica trasferimenti già visibili, mentre
        // all'incontrario una regola avanzata fra le due letture farebbe mancare i trasferimenti che lei ha già coperto.
        // Prima dello script che crea la tabella la lettura fallisce: le carte si leggono come prima, senza passaggi.
        IReadOnlyList<CardTransferRule> passaggi = [];
        try
        {
            passaggi = await _passaggi.ElencaAsync(spazioId);
        }
        catch (Exception ex)
        {
            Diagnostica.ErroreGestito($"[Passaggi] Passaggi non letti: {ex.Message}");
        }

        var trasferimenti = await TrasferimentiAsync(spazioId);

        var spese = (await _spese.SpeseDelleCarteAsync(spazioId, carte.Select(c => c.Id).ToList())).ToList();
        var fondi = CalcoliFondo.Sceglibili(regole, null).Concat(regole.Where(r => carte.Any(c => c.FundId == r.Id)))
            .DistinctBy(r => r.Id);
        foreach (var fondo in fondi)
            spese.AddRange(await _spese.MovimentiDelFondoAsync(fondo));

        var dati = new DatiCarte(carte, regole, trasferimenti, spese.DistinctBy(e => e.Id).ToList()) { Passaggi = passaggi };
        var generati = await _passaggi.GeneraAsync(spazioId, dati, DateTime.Today);
        return generati.Count == 0 ? dati : dati with { Trasferimenti = [.. trasferimenti, .. generati] };
    }
}
