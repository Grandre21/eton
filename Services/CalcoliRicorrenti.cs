using System.Globalization;
using Eton.Models;

namespace Eton.Services;

/// <summary>Un'occorrenza dovuta di una regola ricorrente. <see cref="Periodo"/> è <c>yyyy-MM</c> ed
/// è la chiave di idempotenza: la stessa occorrenza non si materializza due volte.</summary>
public sealed record PeriodoDovuto(string Periodo, DateTime Data);

/// <summary>Il risultato della fusione fra le spese vere e le occorrenze delle regole ricorrenti
/// per un intervallo. <c>Righe</c> = vere + previste scadute, sono ciò che entra nei totali;
/// <c>Previste</c> = gli Id sintetici delle previste dentro <c>Righe</c>, le pagine le marcano e
/// non ci mettono un collegamento; <c>InArrivo</c> = occorrenze con data futura rispetto a oggi,
/// fuori da <c>Righe</c> e da ogni totale, per la vista tabellare.</summary>
public sealed record SpeseDelPeriodo(IReadOnlyList<Expense> Righe, IReadOnlySet<Guid> Previste,
    IReadOnlyList<Expense> InArrivo);

/// <summary>I gruppi della pagina Ricorrenti. L'ordine di dichiarazione è l'ordine in pagina:
/// Entrate precede Mensili; A rate segue Mensili.</summary>
public enum GruppoRicorrenti { Entrate, Mensili, ARate, Annuali, OgniNMesi, Terminate }

/// <summary>Lo stato di un piano a rate attivo: la prossima rata, il numero di rate, il residuo (prossima compresa), la data dell'ultima rata che il piano segnerà, le rate ancora da segnare (prossima compresa); Pagate = rate già passate.</summary>
public sealed record StatoPiano(int Prossima, int Rate, decimal Residuo, DateTime Ultima, int Restano)
{
    public int Pagate => Prossima - 1;
}

/// <summary>Un gruppo di regole ordinate con la relativa quota mensile.
/// <c>TotaleMensile</c> è null per le Terminate, che stanno fuori dai totali.</summary>
public sealed record GruppoDiRicorrenti(GruppoRicorrenti Gruppo, IReadOnlyList<RecurringExpense> Regole,
    decimal? TotaleMensile);

/// <summary>
/// Calcoli puri sulle regole ricorrenti: quali occorrenze sono dovute in una finestra di date e
/// quando cade la prossima. Nessun accesso a rete o a stato, solo aritmetica su date già in memoria.
/// </summary>
public static class CalcoliRicorrenti
{
    // Un anno non bisestile: chi sceglie il 29 febbraio lo legge come "l'ultimo giorno", che è ciò
    // che accade tre anni su quattro (v. Dovuti: Math.Min(giorno, DaysInMonth)).
    private const int AnnoNonBisestile = 2001;


    /// <summary>Le occorrenze dovute in <c>[da.Date, a.Date]</c>, in ordine cronologico crescente,
    /// escludendo quelle già coperte dal watermark <paramref name="materializzatoFinoA"/>.
    /// A differenza di <see cref="CalcoliSpese.NomeMese"/>, qui un valore fuori intervallo lancia,
    /// perché degradare darebbe un risultato plausibile e sbagliato (un <paramref name="giorno"/> 99
    /// troncato all'ultimo del mese, un <paramref name="ogniMesi"/> negativo che si comporta come
    /// positivo); gli intervalli sono gli stessi dei check del database (<c>every_months</c> 1..12,
    /// <c>day_of_month</c> 1..31).</summary>
    public static IReadOnlyList<PeriodoDovuto> Dovuti(
        DateTime inizio, DateTime? fine, int ogniMesi, int giorno,
        string? materializzatoFinoA, DateTime da, DateTime a)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(ogniMesi, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(ogniMesi, 12);
        ArgumentOutOfRangeException.ThrowIfLessThan(giorno, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(giorno, 31);

        var risultato = new List<PeriodoDovuto>();

        var inizioIterazione = da.Date > inizio.Date ? da.Date : inizio.Date;
        var fineIterazione = fine.HasValue && fine.Value.Date < a.Date ? fine.Value.Date : a.Date;
        if (fineIterazione < inizioIterazione)
            return risultato;

        var meseBase = inizio.Year * 12 + inizio.Month - 1;
        var ultimo = fineIterazione.Year * 12 + fineIterazione.Month - 1;

        for (var indice = inizioIterazione.Year * 12 + inizioIterazione.Month - 1; indice <= ultimo; indice++)
        {
            if ((indice - meseBase) % ogniMesi != 0) continue;

            var anno = indice / 12;
            var mese = indice % 12 + 1;
            var data = new DateTime(anno, mese, Math.Min(giorno, DateTime.DaysInMonth(anno, mese)));
            if (data < inizioIterazione || data > fineIterazione) continue;

            var periodo = Periodo(data);
            // "yyyy-MM" si ordina come stringa esattamente come le date che rappresenta.
            if (materializzatoFinoA is null || string.CompareOrdinal(periodo, materializzatoFinoA) > 0)
                risultato.Add(new PeriodoDovuto(periodo, data));
        }

        return risultato;
    }

    /// <summary>Il periodo <c>yyyy-MM</c> di una data.</summary>
    public static string Periodo(DateTime data) => data.ToString("yyyy-MM", CultureInfo.InvariantCulture);

    /// <summary>La data della prima occorrenza dopo <paramref name="oggi"/>, o <c>null</c> se la
    /// regola è terminata. Ignora il watermark: serve a sapere cosa arriverà, non cosa manca.</summary>
    public static DateTime? Prossima(
        DateTime inizio, DateTime? fine, int ogniMesi, int giorno, DateTime oggi)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(ogniMesi, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(ogniMesi, 12);

        var da = oggi.Date.AddDays(1) > inizio.Date ? oggi.Date.AddDays(1) : inizio.Date;
        // Una regola la scrive il pagante e la leggono tutti i membri: una data d'inizio estrema non
        // deve far cadere la pagina di un altro. Oltre il limite di DateTime la finestra si ferma lì.
        var a = da <= DateTime.MaxValue.AddMonths(-(ogniMesi + 1)) ? da.AddMonths(ogniMesi + 1) : DateTime.MaxValue.Date;

        var dovuti = Dovuti(inizio, fine, ogniMesi, giorno, materializzatoFinoA: null, da, a);
        return dovuti.Count > 0 ? dovuti[0].Data : null;
    }

    /// <summary>La prossima occorrenza di una regola: v. l'overload sui campi.</summary>
    public static DateTime? Prossima(RecurringExpense r, DateTime oggi)
        => Prossima(r.StartsOn, r.EndsOn, r.EveryMonths, r.DayOfMonth, oggi);

    /// <summary>La cadenza di una regola in una frase italiana, per l'elenco e i form: "ogni mese, il 5",
    /// "ogni 2 mesi, l'ultimo giorno", "ogni anno, l'8 marzo". Stessa validazione di
    /// <see cref="Dovuti"/> e stesso motivo: v. lì.</summary>
    public static string Cadenza(int ogniMesi, int giorno, DateTime inizio)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(ogniMesi, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(ogniMesi, 12);
        ArgumentOutOfRangeException.ThrowIfLessThan(giorno, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(giorno, 31);

        if (ogniMesi == 12)
        {
            var mese = inizio.Month;
            var nomeMese = CalcoliSpese.NomeMese(mese);

            var ultimoDelMese = DateTime.DaysInMonth(AnnoNonBisestile, mese);
            if (giorno == 31 || giorno > ultimoDelMese)
                return $"ogni anno, l'ultimo giorno di {nomeMese}";

            return $"ogni anno, {GiornoInParole(giorno)} {nomeMese}";
        }

        var frequenza = ogniMesi == 1 ? "ogni mese" : $"ogni {ogniMesi} mesi";
        return $"{frequenza}, {GiornoInParole(giorno)}";
    }

    /// <summary>Il giorno come lo direbbe una persona: l'elisione per gli unici due numeri che la
    /// vogliono (8, 11), l'ordinale per il primo, "l'ultimo giorno" per il 31. Due call-site in
    /// <see cref="Cadenza"/>: mensile/ogni-N-mesi e annuale.</summary>
    private static string GiornoInParole(int giorno) => giorno switch
    {
        1  => "il 1°",
        8  => "l'8",
        11 => "l'11",
        31 => "l'ultimo giorno",
        _  => $"il {giorno}"
    };

    /// <summary>L'occorrenza di una regola in un periodo, così come esiste — prevista o scritta. Una sola
    /// sede, perché una riga prevista e la stessa riga materializzata non devono poter divergere; il
    /// periodo è il primo giorno del mese (check expenses_recurring_period_primo_del_mese).
    /// Per un piano aggiunge il numero di rata e assegna all'ultima i centesimi avanzati.</summary>
    public static Expense Occorrenza(RecurringExpense r, PeriodoDovuto d)
    {
        var descrizione = r.Description;
        var importo = r.Amount;
        if (r.Installments is int n)
        {
            var k = NumeroRata(r, d.Data);
            descrizione = $"{r.Description} · rata {k}/{n}";
            importo = k == n ? r.PlanTotal!.Value - r.Amount * (n - 1) : r.Amount;
        }
        return new Expense
        {
            Id              = Guid.NewGuid(),
            SpaceId         = r.SpaceId,
            PaidBy          = r.PaidBy,
            Amount          = importo,
            Kind            = r.Kind,
            Description     = descrizione,
            Category        = r.Category,
            SpentOn         = d.Data,
            RecurringId     = r.Id,
            RecurringPeriod = new DateTime(d.Data.Year, d.Data.Month, 1),
            CardId          = r.CardId
        };
    }

    /// <summary>Una carta a cui una ricorrente può far uscire le spese: le stesse condizioni del trigger
    /// expenses_carta_dalla_ricorrente (carta dello spazio, non archiviata, non collegata a un fondo, di pagamento:
    /// check_expense_card rifiuta una spesa su una sezione).</summary>
    public static bool CartaUsabile(Card c) => !c.Archived && c.FundId is null && c.Kind == TipoCarta.Pagamento;

    /// <summary>Le carte dello spazio che «Pagata con» offre a una ricorrente: quelle di primo livello (le sezioni no),
    /// usabili, con la principale per prima e poi per nome, come in <see cref="CalcoliCarte.Elenco"/>.</summary>
    public static IReadOnlyList<Card> CarteSceglibili(Guid spazioId, IReadOnlyList<Card> carte)
        => CalcoliCarte.Elenco(spazioId, new DatiCarte(carte, [], [], [])).Select(v => v.Carta!).Where(CartaUsabile).ToList();

    /// <summary>La frase per una carta che una ricorrente non può più usare (le sue spese, o entrate, nascono senza carta);
    /// null se la carta è usabile.</summary>
    public static string? AvvisoCarta(Card carta, bool entrata = false)
    {
        if (CartaUsabile(carta))
            return null;
        var senza = $"le {(entrata ? "entrate" : "spese")} nascono senza carta";
        // Una carta eliminata ha anche Archived: il suo caso va prima.
        if (carta.EliminataIl is not null)
            return $"«{carta.Name}» è stata eliminata: {senza}";
        if (carta.Archived)
            return $"«{carta.Name}» è nascosta: {senza}";
        if (carta.FundId is not null)
            return $"«{carta.Name}» è alimentata da un fondo: {senza}";
        return $"«{carta.Name}» sta a parte in un'altra carta: {senza}";
    }

    /// <summary>L'importo di ogni rata, arrotondato per difetto a due decimali.</summary>
    public static decimal ImportoRata(decimal totale, int rate) => Math.Floor(totale * 100 / rate) / 100;

    /// <summary>Quante rate e di quanto, per dirlo a chi le sta creando; l'ultima si nomina solo se prende i centesimi avanzati.</summary>
    public static string TestoRate(decimal totale, int rate)
    {
        // Lo spazio prima di «€» è unificatore: il simbolo non va a capo da solo.
        var rata = ImportoRata(totale, rate);
        var ultima = totale - rata * (rate - 1);
        var testo = $"{rate} rate da {Denaro.Testo(rata)} €";
        return ultima == rata ? testo : $"{testo}, l'ultima da {Denaro.Testo(ultima)} €";
    }

    /// <summary>La descrizione più lunga di un piano: 200 (check di expenses.description) meno il suffisso più lungo, « · rata 60/60».</summary>
    public const int DescrizioneMassimaPiano = 187;

    /// <summary>Un piano si accetta se ogni rata vale almeno un centesimo.</summary>
    public static bool RataValida(decimal totale, int rate) => ImportoRata(totale, rate) >= 0.01m;

    /// <summary>La data dell'ultima rata: il giorno della regola (o quello d'inizio) nel mese dell'ultima, l'ultimo se il mese è più
    /// corto. Sommare i mesi alla data d'inizio non basta: con il 31 e un inizio a fine novembre si fermerebbe al 30 gennaio e
    /// l'ultima rata non nascerebbe.</summary>
    public static DateTime FinePiano(DateTime inizio, int rate, int? giorno = null)
        => PrimaVolta.DataDelMese(giorno ?? inizio.Day, inizio.AddMonths(rate - 1));

    /// <summary>L'unico punto che traduce totale e numero di rate in una regola, usato dal Registro e dall'editor.</summary>
    public static DatiRegola DatiPiano(decimal totale, int rate, string descrizione, string categoria, DateTime inizio)
        => new(ImportoRata(totale, rate), descrizione, categoria, OgniMesi: 1, Giorno: inizio.Day, inizio, Rate: rate, TotalePiano: totale);

    /// <summary>Il numero della rata nel mese della data, a partire dal mese della prima.</summary>
    public static int NumeroRata(RecurringExpense r, DateTime data) => (data.Year * 12 + data.Month) - (r.StartsOn.Year * 12 + r.StartsOn.Month) + 1;

    /// <summary>La prossima rata, il residuo (prossima compresa), la data dell'ultima rata e quante ne restano; la rata di oggi conta come già pagata.</summary>
    public static StatoPiano? Stato(RecurringExpense r, DateTime oggi)
    {
        if (r.Installments is null || Prossima(r, oggi) is not DateTime prossima)
            return null;
        var k = NumeroRata(r, prossima);
        var residuo = r.PlanTotal!.Value - r.Amount * (k - 1);
        var daQui = Dovuti(r.StartsOn, r.EndsOn, 1, r.DayOfMonth, materializzatoFinoA: null, prossima, FinePiano(r.StartsOn, r.Installments.Value, r.DayOfMonth));
        return daQui.Count == 0
            ? new StatoPiano(k, r.Installments.Value, residuo, prossima, 1)
            : new StatoPiano(k, r.Installments.Value, residuo, daQui[^1].Data, daQui.Count);
    }

    /// <summary>Partito = almeno una rata segnata, oppure la data della prima è già arrivata.
    /// Una rata dovuta ma non ancora scritta conta come partita: il passato non si riscrive.</summary>
    public static bool PianoPartito(RecurringExpense r, DateTime oggi) => r.MaterializedThrough is not null || r.StartsOn.Date <= oggi.Date;

    /// <summary>Fonde le spese vere con le occorrenze dovute delle regole ricorrenti nell'intervallo
    /// <c>[da, a]</c>: il criterio è il §5 del design delle ricorrenti — il totale è ciò che
    /// esisterebbe se ogni pagante avesse aperto l'app, e le occorrenze future non entrano.
    /// Rispetta il watermark di ciascuna regola: un buco lasciato dall'utente (v.
    /// <see cref="Dovuti"/>) resta un buco anche nella previsione.</summary>
    public static SpeseDelPeriodo Fondi(IReadOnlyList<Expense> vere, IReadOnlyList<RecurringExpense> regole,
        DateTime da, DateTime a, DateTime oggi)
    {
        var presenti = vere
            .Where(e => e.RecurringId is not null && e.RecurringPeriod is not null)
            .Select(e => (RecurringId: e.RecurringId!.Value, Periodo: Periodo(e.RecurringPeriod!.Value)))
            .ToHashSet();

        var previsteRighe = new List<Expense>();
        var inArrivo = new List<Expense>();

        foreach (var r in regole)
        {
            var dovuti = Dovuti(r.StartsOn, r.EndsOn, r.EveryMonths, r.DayOfMonth, r.MaterializedThrough, da, a);
            foreach (var d in dovuti)
            {
                if (presenti.Contains((r.Id, d.Periodo))) continue;

                var occorrenza = Occorrenza(r, d);

                if (d.Data <= oggi.Date) previsteRighe.Add(occorrenza);
                else inArrivo.Add(occorrenza);
            }
        }

        var previste = previsteRighe.Select(e => e.Id).ToHashSet();

        // Le previste hanno un Id casuale a ogni lettura: per loro l'Id non entra nell'ordine (restano nell'ordine delle
        // regole) e, senza CreatedAt, vanno in fondo al giorno.
        var righe = vere.Concat(previsteRighe)
            .OrderByDescending(e => e.SpentOn)
            .ThenByDescending(e => e.CreatedAt)
            .ThenByDescending(e => previste.Contains(e.Id) ? Guid.Empty : e.Id)
            .ToList();
        var inArrivoOrdinato = inArrivo.OrderByDescending(e => e.SpentOn).ToList();

        return new SpeseDelPeriodo(righe, previste, inArrivoOrdinato);
    }

    /// <summary>Il gruppo della regola, secondo la prossima occorrenza e la cadenza.</summary>
    public static GruppoRicorrenti Gruppo(RecurringExpense r, DateTime oggi)
    {
        if (Prossima(r, oggi) is null)
            return GruppoRicorrenti.Terminate;

        if (r.Kind == TipoMovimento.Entrata) return GruppoRicorrenti.Entrate;
        if (r.Installments is not null) return GruppoRicorrenti.ARate;

        return r.EveryMonths switch
        {
            1 => GruppoRicorrenti.Mensili,
            12 => GruppoRicorrenti.Annuali,
            _ => GruppoRicorrenti.OgniNMesi
        };
    }

    /// <summary>Raggruppa e ordina le regole con i totali mensili, incluse quelle future.</summary>
    public static IReadOnlyList<GruppoDiRicorrenti> Raggruppa(IReadOnlyList<RecurringExpense> regole, DateTime oggi)
    {
        var gruppi = new List<GruppoDiRicorrenti>();
        foreach (var g in regole.GroupBy(r => Gruppo(r, oggi)).OrderBy(g => g.Key))
        {
            var ordinate = g.OrderBy(r => SchemaCampi.ChiaveConfronto(r.Description), StringComparer.Ordinal)
                .ThenBy(r => r.Id).ToList();
            decimal? totale = g.Key == GruppoRicorrenti.Terminate ? null : Arrotonda(g.Sum(QuotaMensile));
            gruppi.Add(new GruppoDiRicorrenti(g.Key, ordinate, totale));
        }
        return gruppi;
    }

    /// <summary>Somma i totali di gruppo già arrotondati di annuali e periodiche: la quota torna al centesimo con le testate dei gruppi.</summary>
    public static decimal QuotaDaAccantonare(IReadOnlyList<RecurringExpense> regole, DateTime oggi)
        => Raggruppa(regole, oggi).Where(g => g.Gruppo is GruppoRicorrenti.Annuali or GruppoRicorrenti.OgniNMesi).Sum(g => g.TotaleMensile!.Value);

    internal static decimal QuotaMensile(RecurringExpense r) => r.Amount / r.EveryMonths;
    internal static decimal Arrotonda(decimal importo) => Math.Round(importo, 2, MidpointRounding.AwayFromZero);
}
