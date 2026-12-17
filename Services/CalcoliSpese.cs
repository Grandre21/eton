using Eton.Models;

namespace Eton.Services;

/// <summary>Il totale di una categoria dentro un mese, con la sua quota percentuale sul totale del
/// mese — serve alla larghezza delle barre del registro.</summary>
public sealed record VoceCategoria(string Categoria, decimal Totale, int Quota);

/// <summary>Spese ed entrate di un insieme di movimenti, e il saldo.</summary>
public sealed record Bilancio(decimal Spese, decimal Entrate)
{
    public decimal Saldo => Entrate - Spese;
}

/// <summary>Il riepilogo del mese e il confronto col precedente: totale e categorie contano solo le spese,
/// le entrate stanno a parte e, quando ci sono, il numero del mese è il saldo. Le spese pagate da un fondo non contano: sono già uscite con la ricarica.</summary>
public sealed record RiepilogoMese(
    decimal Totale,
    IReadOnlyList<VoceCategoria> Categorie,
    decimal TotalePrecedente,
    int? VariazionePercentuale,
    decimal Entrate = 0)
{
    public decimal Saldo => Entrate - Totale;

    /// <summary>Con entrate nel mese il numero che conta è il saldo, come un budget del mese; senza, il totale speso.</summary>
    public bool ConSaldo => Entrate > 0;
}

/// <summary>
/// Calcoli puri sulle spese: nessun accesso a rete o a stato, solo aggregazione di dati già in
/// memoria. Come <see cref="CalcoliVoti"/>.
/// </summary>
public static class CalcoliSpese
{
    // Una spesa pagata da un fondo non conta: quei soldi sono già usciti con la ricarica, che è una spesa normale.
    internal static bool ContaNelMese(Expense s) => s.Kind != TipoMovimento.Entrata && s.FundId is null;

    public static Bilancio BilancioDi(IEnumerable<Expense> movimenti)
    {
        decimal spese = 0, entrate = 0;
        foreach (var movimento in movimenti)
        {
            if (movimento.Kind == TipoMovimento.Entrata) entrate += movimento.Amount;
            else if (ContaNelMese(movimento)) spese += movimento.Amount;
        }
        return new Bilancio(spese, entrate);
    }

    public static string ConSegno(decimal importo) => importo switch
    {
        > 0 => "+" + Denaro.Testo(importo),
        < 0 => "−" + Denaro.Testo(-importo),
        _ => Denaro.Testo(0m)
    };

    /// <summary>Il numero grande del riepilogo, senza «€»: il saldo col segno se il mese ha entrate, altrimenti il totale speso. Registro e Home lo prendono da qui.</summary>
    public static string NumeroDelMese(RiepilogoMese r) => r.ConSaldo ? ConSegno(r.Saldo) : Denaro.Testo(r.Totale);

    // DateTime.ToString("MMMM") sotto InvariantGlobalization restituisce "August", non "agosto":
    // non esiste una cultura it-IT da poter impostare (v. CalcoliVoti.Testo per lo stesso problema
    // sui numeri). I nomi restano qui, e non in una pagina, perché la stessa tabella serve sia al
    // riepilogo del mese sia alle frecce ◀ ▶ per scorrerli.
    private static readonly string[] NomiMesi =
    [
        "gennaio", "febbraio", "marzo", "aprile", "maggio", "giugno",
        "luglio", "agosto", "settembre", "ottobre", "novembre", "dicembre"
    ];

    /// <summary>Il nome del mese in italiano, da 1 a 12. Un numero fuori intervallo non lancia:
    /// restituisce una stringa vuota, perché un mese sbagliato è un errore di chi chiama e non un
    /// motivo per far cadere una pagina che sta solo mostrando un'intestazione.</summary>
    public static string NomeMese(int mese) => mese is >= 1 and <= 12 ? NomiMesi[mese - 1] : "";

    /// <summary>Totale, categorie e confronto col mese precedente (da includere nella raccolta): solo spese; le entrate a parte.
    /// Le spese pagate da un fondo non contano: sono già uscite con la ricarica.
    /// Con <paramref name="finoAlGiorno"/> il totale del mese precedente conta solo le spese fino a quel giorno
    /// (un 31 su un mese più corto vale come il suo ultimo giorno); il mese richiesto non si taglia mai.</summary>
    public static RiepilogoMese PerMese(IEnumerable<Expense> spese, int anno, int mese, int? finoAlGiorno = null)
    {
        var lista = spese as IReadOnlyCollection<Expense> ?? spese.ToList();

        var delMese = lista.Where(s => s.SpentOn.Year == anno && s.SpentOn.Month == mese).ToList();
        var speseDelMese = delMese.Where(ContaNelMese).ToList();
        var totale = speseDelMese.Sum(s => s.Amount);
        var entrate = delMese.Where(s => s.Kind == TipoMovimento.Entrata).Sum(s => s.Amount);

        var mesePrecedente = mese == 1 ? 12 : mese - 1;
        var annoPrecedente = mese == 1 ? anno - 1 : anno;
        var taglio = finoAlGiorno is null
            ? 31
            : Math.Clamp(finoAlGiorno.Value, 1, DateTime.DaysInMonth(annoPrecedente, mesePrecedente));
        var totalePrecedente = lista
            .Where(s => s.SpentOn.Year == annoPrecedente && s.SpentOn.Month == mesePrecedente && s.SpentOn.Day <= taglio && ContaNelMese(s))
            .Sum(s => s.Amount);

        int? variazione = totalePrecedente == 0
            ? null
            : (int)Math.Round((totale - totalePrecedente) / totalePrecedente * 100, MidpointRounding.AwayFromZero);

        var categorie = speseDelMese
            .GroupBy(s => s.Category)
            .Select(g => (Categoria: g.Key, Totale: g.Sum(s => s.Amount)))
            .OrderByDescending(c => c.Totale)
            .ToList();

        return new RiepilogoMese(totale, ConQuote(categorie, totale), totalePrecedente, variazione, entrate);
    }

    /// <summary>Assegna a ogni categoria una quota intera, con la garanzia che la somma faccia
    /// esattamente 100 quando c'è almeno una spesa. Arrotondare ogni quota per conto proprio dà 99
    /// o 101 — tre categorie da un terzo ciascuna arrotondano tutte a 33, e il totale non torna.
    /// <para>
    /// Metodo del resto maggiore: si arrotonda ogni quota per difetto, poi si distribuisce un punto
    /// alla volta alle categorie con il resto più grande, finché il totale non torna a 100.
    /// </para>
    /// </summary>
    private static List<VoceCategoria> ConQuote(List<(string Categoria, decimal Totale)> categorie, decimal totale)
    {
        if (categorie.Count == 0 || totale == 0)
            return categorie.Select(c => new VoceCategoria(c.Categoria, c.Totale, 0)).ToList();

        var quote = categorie
            .Select(c =>
            {
                var esatta = c.Totale / totale * 100;
                var perDifetto = (int)Math.Floor(esatta);
                return (c.Categoria, c.Totale, PerDifetto: perDifetto, Resto: esatta - perDifetto);
            })
            .ToList();

        var mancanti = 100 - quote.Sum(q => q.PerDifetto);

        var daAumentare = quote
            .Select((q, indice) => (q.Categoria, Indice: indice, q.Resto))
            .OrderByDescending(q => q.Resto)
            .Take(mancanti)
            .Select(q => q.Indice)
            .ToHashSet();

        return quote
            .Select((q, indice) => new VoceCategoria(q.Categoria, q.Totale, q.PerDifetto + (daAumentare.Contains(indice) ? 1 : 0)))
            .ToList();
    }
}
