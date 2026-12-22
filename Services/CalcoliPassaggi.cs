using Eton.Models;

namespace Eton.Services;

/// <summary>Un passaggio dovuto da una regola: <see cref="Periodo"/> è la chiave di idempotenza (primo del mese o lunedì della
/// settimana), <see cref="Data"/> il giorno del trasferimento. Importo 0 = periodo da segnare come fatto senza trasferimento.</summary>
public sealed record PassaggioDovuto(CardTransferRule Regola, DateTime Periodo, DateTime Data, decimal Importo);

/// <summary>
/// Calcoli puri sui passaggi ricorrenti fra carte: quali trasferimenti sono dovuti e di quanto. Come
/// <see cref="CalcoliRicorrenti"/>: nessun accesso a rete o a stato, solo aritmetica su dati già in memoria.
/// </summary>
public static class CalcoliPassaggi
{
    /// <summary>I giorni della settimana, da lunedì (indice 0, weekday 1) a domenica.</summary>
    public static readonly IReadOnlyList<string> Giorni = ["lunedì", "martedì", "mercoledì", "giovedì", "venerdì", "sabato", "domenica"];

    /// <summary>Il periodo di una data: il primo del mese per la cadenza mensile, il lunedì della settimana per la settimanale
    /// (anche ogni due settimane: le occorrenze distano 14 giorni, quindi i periodi restano distinti).</summary>
    public static DateTime Periodo(CardTransferRule r, DateTime data) => r.Cadence switch
    {
        CadenzaPassaggio.Mensile => CalcoliBudget.PrimoDelMese(data),
        CadenzaPassaggio.Settimanale => data.Date.AddDays(1 - GiornoIso(data)),
        _ => throw new ArgumentOutOfRangeException(nameof(r), r.Cadence, "Cadenza sconosciuta.")
    };

    /// <summary>1 = lunedì … 7 = domenica, come la colonna weekday.</summary>
    public static int GiornoIso(DateTime data) => data.DayOfWeek == DayOfWeek.Sunday ? 7 : (int)data.DayOfWeek;

    // Il giorno della settimana di una regola settimanale, dopo aver controllato giorno (1..7) e intervallo (1..2).
    private static int GiornoSettimanaValido(CardTransferRule r)
    {
        var giorno = r.Weekday ?? throw new ArgumentOutOfRangeException(nameof(r), "Una regola settimanale ha il giorno della settimana.");
        ArgumentOutOfRangeException.ThrowIfLessThan(giorno, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(giorno, 7);
        ArgumentOutOfRangeException.ThrowIfLessThan(r.IntervalWeeks, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(r.IntervalWeeks, 2);
        return giorno;
    }

    /// <summary>Le date dovute in <c>[max(da, StartsOn), a]</c>, crescenti. Come <see cref="CalcoliRicorrenti.Dovuti"/>, un
    /// giorno fuori intervallo o assente per la cadenza lancia: degradare darebbe una data plausibile e sbagliata.
    /// Il giorno del mese è troncato all'ultimo del mese. Per la settimanale il ritmo parte da StartsOn: la prima data è il primo
    /// giorno della settimana da lì, poi ogni 7 × IntervalWeeks giorni, qualunque sia <paramref name="da"/>.</summary>
    public static IReadOnlyList<DateTime> Date(CardTransferRule r, DateTime da, DateTime a)
    {
        if (r.Cadence == CadenzaPassaggio.Mensile)
        {
            var giorno = r.DayOfMonth ?? throw new ArgumentOutOfRangeException(nameof(r), "Una regola mensile ha il giorno del mese.");
            return CalcoliRicorrenti.Dovuti(r.StartsOn, null, 1, giorno, null, da, a).Select(p => p.Data).ToList();
        }

        if (r.Cadence != CadenzaPassaggio.Settimanale)
            throw new ArgumentOutOfRangeException(nameof(r), r.Cadence, "Cadenza sconosciuta.");

        var giornoSettimana = GiornoSettimanaValido(r);

        var risultato = new List<DateTime>();
        var primo = r.StartsOn.Date.AddDays((giornoSettimana - GiornoIso(r.StartsOn) + 7) % 7);
        for (var data = primo; data <= a.Date; data = data.AddDays(7 * r.IntervalWeeks))
            if (data >= da.Date) risultato.Add(data);
        return risultato;
    }

    /// <summary>Perché la regola non genera, in una frase, o <c>null</c> se genera. Una carta di arrivo con un fondo ha il saldo
    /// del fondo, e da una sezione i soldi tornano solo alla carta che la contiene: come in un trasferimento a mano.</summary>
    public static string? MotivoFermo(CardTransferRule r, IReadOnlyList<Card> carte)
    {
        var partenza = carte.FirstOrDefault(c => c.Id == r.FromCardId);
        if (partenza is null || partenza.Archived) return Archiviata(partenza, "partenza");
        var arrivo = carte.FirstOrDefault(c => c.Id == r.ToCardId);
        if (arrivo is null || arrivo.Archived) return Archiviata(arrivo, "arrivo");
        if (arrivo.FundId is not null) return "Fermo: la carta di arrivo è alimentata da un fondo.";
        if (partenza.ParentId is not null && arrivo.Id != partenza.ParentId)
            return "Fermo: da un salvadanaio o da un investimento i soldi tornano solo alla carta che lo contiene.";
        return null;

        // Una sezione archiviata (salvadanaio o investimento) si chiama col suo nome; una carta di pagamento o una assente, «carta».
        static string Archiviata(Card? carta, string dove)
            => carta is { Kind: not TipoCarta.Pagamento }
                ? $"Fermo: {CalcoliCarte.ConArticolo(carta.Kind)} di {dove} è nascosto o non c'è più."
                : $"Fermo: la carta di {dove} è nascosta o non c'è più.";
    }

    /// <summary>Le regole ferme che partono da <paramref name="cartaId"/> o ci arrivano, ciascuna col periodo dell'ultima data fino
    /// a <paramref name="oggi"/> compreso: il watermark da scrivere prima di riattivare la carta, perché <see cref="Dovuti"/> non
    /// generi in blocco i periodi trascorsi da ferma. Restano fuori le regole senza date passate e quelle col watermark già lì o oltre.</summary>
    public static IReadOnlyList<(CardTransferRule Regola, DateTime Periodo)> DaSaltare(Guid cartaId, IReadOnlyList<CardTransferRule> regole, IReadOnlyList<Card> carte, DateTime oggi)
    {
        var risultato = new List<(CardTransferRule, DateTime)>();
        foreach (var r in regole.Where(r => (r.FromCardId == cartaId || r.ToCardId == cartaId) && MotivoFermo(r, carte) is not null))
        {
            var ultima = Date(r, r.StartsOn, oggi).LastOrDefault();
            if (ultima == default) continue;
            var periodo = Periodo(r, ultima);
            if (r.MaterializedThrough is { } fino && fino.Date >= periodo) continue;
            risultato.Add((r, periodo));
        }
        return risultato;
    }

    /// <summary>I passaggi dovuti dello spazio fino a <paramref name="oggi"/>: per ogni regola non ferma, le date da StartsOn il
    /// cui periodo è dopo il watermark e non ha già un trasferimento con quello stesso (RuleId, RulePeriod). Tutte insieme per
    /// data e poi per regola, e in sequenza: un rabbocco vede il saldo come lo lasciano i passaggi dovuti prima, anche quelli
    /// non ancora scritti e quelli dello stesso giorno (le spese del giorno restano escluse, come per ogni saldo all'inizio
    /// del giorno).</summary>
    public static IReadOnlyList<PassaggioDovuto> Dovuti(Guid spazioId, DatiCarte dati, DateTime oggi)
    {
        var candidati = new List<(CardTransferRule Regola, DateTime Periodo, DateTime Data)>();
        foreach (var r in dati.Passaggi.Where(r => r.SpaceId == spazioId && MotivoFermo(r, dati.Carte) is null))
        {
            var scritti = dati.Trasferimenti.Where(t => t.RuleId == r.Id && t.RulePeriod is not null)
                .Select(t => t.RulePeriod!.Value.Date).ToHashSet();
            foreach (var data in Date(r, r.StartsOn, oggi))
            {
                var periodo = Periodo(r, data);
                if (r.MaterializedThrough is { } fino && periodo <= fino.Date) continue;
                if (scritti.Contains(periodo)) continue;
                candidati.Add((r, periodo, data));
            }
        }

        var risultato = new List<PassaggioDovuto>();
        var copia = dati;
        foreach (var (regola, periodo, data) in candidati.OrderBy(c => c.Data).ThenBy(c => c.Regola.Id))
        {
            // SaldoPrimaDi non conta il giorno stesso: i passaggi automatici di questo giorno, scritti o appena calcolati, si aggiungono qui; i movimenti manuali del giorno restano fuori. Contano anche i passaggi di una regola eliminata oggi (rule_id annullato, rule_period resta).
            var delGiorno = copia.Trasferimenti.Where(t => t.RulePeriod is not null && t.TransferredOn.Date == data.Date).Sum(t =>
                (t.ToCardId == regola.ToCardId ? t.Amount : 0) - (t.FromCardId == regola.ToCardId ? t.Amount : 0));
            var importo = regola.Mode == ModoPassaggio.Rabbocco
                ? Math.Max(0, regola.Amount - (CalcoliCarte.SaldoPrimaDi(regola.ToCardId, copia, data) + delGiorno))
                : regola.Amount;
            risultato.Add(new PassaggioDovuto(regola, periodo, data, importo));
            if (importo > 0)
                copia = copia with
                {
                    Trasferimenti = [.. copia.Trasferimenti, new CardTransfer
                    {
                        Id = Guid.NewGuid(), SpaceId = spazioId, FromCardId = regola.FromCardId, ToCardId = regola.ToCardId,
                        Amount = importo, TransferredOn = data, RuleId = regola.Id, RulePeriod = periodo
                    }]
                };
        }
        return risultato;
    }

    /// <summary>La cadenza in una frase italiana: «ogni mese, il 13», «ogni lunedì», «ogni due settimane, il sabato». Stessa validazione di <see cref="Date"/>.</summary>
    public static string Cadenza(CardTransferRule r)
    {
        if (r.Cadence == CadenzaPassaggio.Mensile)
            return CalcoliRicorrenti.Cadenza(1, r.DayOfMonth ?? throw new ArgumentOutOfRangeException(nameof(r), "Una regola mensile ha il giorno del mese."), r.StartsOn);

        var giorno = GiornoSettimanaValido(r);
        return r.IntervalWeeks == 2 ? $"ogni due settimane, il {Giorni[giorno - 1]}" : $"ogni {Giorni[giorno - 1]}";
    }

    /// <summary>Vero se le due versioni della regola dicono la stessa cosa: modo, importo, cadenza, giorno, ritmo, inizio e nota.
    /// Versione e periodo già generato non contano: li avanza il generatore, non chi modifica la regola.</summary>
    public static bool StessaRegola(CardTransferRule a, CardTransferRule b)
        => a.Mode == b.Mode && a.Amount == b.Amount && a.Cadence == b.Cadence && a.DayOfMonth == b.DayOfMonth
            && a.Weekday == b.Weekday && a.IntervalWeeks == b.IntervalWeeks && a.StartsOn.Date == b.StartsOn.Date && a.Note == b.Note;

    /// <summary>La nota di un trasferimento generato: «Automatico», seguito dalla nota della regola se c'è.</summary>
    public static string NotaGenerata(CardTransferRule r)
        => string.IsNullOrWhiteSpace(r.Note) ? "Automatico" : "Automatico · " + r.Note.Trim();

    /// <summary>Le frasi da mostrare accanto a «Archivia» o «Riattiva», valutate come se la carta fosse attiva. Carta attiva: una
    /// per ogni gruppo di regole che oggi generano (si fermano) con la stessa descrizione (importo, carta e cadenza: se sono più
    /// di una la frase le conta) e una per ogni categoria di un budget ancora collegato alla carta, non finito prima
    /// del mese di <paramref name="oggi"/>. Carta archiviata: una sola se almeno una regola riprenderebbe. Vuoto se la carta non c'è.</summary>
    public static IReadOnlyList<string> AvvisiArchiviazione(Guid cartaId, DatiCarte dati, IReadOnlyList<CategoryBudget> budget, DateTime oggi)
    {
        var carta = dati.Carte.FirstOrDefault(c => c.Id == cartaId);
        if (carta is null) return [];

        // La carta letta non si muta: una copia attiva prende il suo posto.
        var comeAttiva = new Card { Id = carta.Id, FundId = carta.FundId, ParentId = carta.ParentId };
        var carte = dati.Carte.Select(c => c.Id == cartaId ? comeAttiva : c).ToList();
        var regole = dati.Passaggi.Where(r => (r.FromCardId == cartaId || r.ToCardId == cartaId) && MotivoFermo(r, carte) is null).ToList();

        if (carta.Archived)
            return regole.Count > 0 ? ["Gli spostamenti automatici riprendono dalla prossima data: quelli saltati non si recuperano."] : [];

        var avvisi = new List<string>();

        // Es. «di 40,00 € verso «Casa» (ogni mese, il 13)»: le regole con la stessa descrizione danno una frase sola.
        string Descrizione(CardTransferRule r)
        {
            var importo = (r.Mode == ModoPassaggio.Rabbocco ? "fino a " : "di ") + Denaro.Testo(r.Amount) + " €";
            var verso = r.FromCardId == cartaId
                ? "verso «" + dati.Carte.FirstOrDefault(c => c.Id == r.ToCardId)?.Name + "»"
                : "da «" + dati.Carte.FirstOrDefault(c => c.Id == r.FromCardId)?.Name + "»";
            return $"{importo} {verso} ({Cadenza(r)})";
        }

        var sezione = carta.Kind != TipoCarta.Pagamento;
        var seArchivi = sezione ? "Se lo nascondi" : "Se la nascondi";
        foreach (var gruppo in regole.GroupBy(Descrizione))
        {
            var quanti = gruppo.Count();
            avvisi.Add(quanti == 1
                ? $"{seArchivi}, si ferma lo spostamento automatico {gruppo.Key}."
                : $"{seArchivi}, si fermano {quanti} spostamenti automatici {gruppo.Key}.");
        }

        var primo = CalcoliBudget.PrimoDelMese(oggi);
        // Non si usa CalcoliBudget.ValeNelMese di proposito: anche un budget che comincia nei prossimi mesi resta collegato alla carta.
        foreach (var categoria in budget.Where(b => b.CardId == cartaId && (b.EndsOn is null || b.EndsOn.Value.Date >= primo))
                     .Select(b => b.Category).Distinct())
            avvisi.Add(sezione
                ? $"Se lo nascondi, il limite «{categoria}» resterà collegato a questo {CalcoliCarte.Parola(carta.Kind)}: potrai scegliere un'altra carta nel limite."
                : $"Se la nascondi, il limite «{categoria}» resterà collegato a questa carta: potrai sceglierne un'altra nel limite.");
        return avvisi;
    }

    /// <summary>La frase che dice quanti passaggi automatici spariscono eliminando la carta, o <c>null</c> se nessuno. Con delete_card la
    /// regola resta nel database ma non si vede più in nessuna scheda e non genera più: per chi usa l'app è sparita. Si contano le
    /// regole con un capo nella famiglia (la carta più le sue sezioni), ognuna una volta, senza quelle con un capo già eliminato
    /// (le schede le nascondono già).</summary>
    public static string? AvvisoEliminazione(Guid cartaId, DatiCarte dati)
    {
        var famiglia = CalcoliCarte.Famiglia(cartaId, dati);
        var eliminate = dati.Carte.Where(c => c.EliminataIl is not null).Select(c => c.Id).ToHashSet();
        var quanti = dati.Passaggi.Count(p => (famiglia.Contains(p.FromCardId) || famiglia.Contains(p.ToCardId))
            && !eliminate.Contains(p.FromCardId) && !eliminate.Contains(p.ToCardId));
        return quanti switch
        {
            0 => null,
            1 => "Sparisce anche lo spostamento automatico collegato.",
            _ => $"Spariscono anche {quanti} spostamenti automatici collegati."
        };
    }
}
