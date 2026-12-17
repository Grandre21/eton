using System.Globalization;
using Eton.Models;

namespace Eton.Services;

/// <summary>I filtri del registro. Fondo e SoloPropri si escludono a vicenda (lo garantisce la pagina).</summary>
public sealed record FiltriRegistro(string? Categoria = null, Guid? Pagante = null, bool SoloPropri = false,
    Guid? Fondo = null, string Testo = "")
{
    public bool Attivi => Categoria is not null || Pagante is not null || SoloPropri || Fondo is not null
        || !string.IsNullOrWhiteSpace(Testo);
}

/// <summary>Un giorno del registro: i movimenti nell'ordine ricevuto, e i totali. Uscite NON contiene le spese pagate da un fondo né le entrate.</summary>
public sealed record GiornoDelRegistro(DateTime Giorno, IReadOnlyList<Expense> Movimenti, decimal Uscite, decimal Entrate, decimal DalFondo);

/// <summary>Il riepilogo del periodo: Uscite senza le spese dal fondo; DalFondo a parte.</summary>
public sealed record RiepilogoRegistro(decimal Uscite, decimal Entrate, decimal DalFondo)
{
    public decimal Saldo => Entrate - Uscite;
}

/// <summary>Calcoli puri del registro a schede: filtri, giorni, riepilogo del periodo. Come <see cref="CalcoliSpese"/>.</summary>
public static class CalcoliRegistro
{
    public static IReadOnlyList<Expense> Filtra(IEnumerable<Expense> movimenti, FiltriRegistro filtri)
    {
        var testo = filtri.Testo.Trim();
        return movimenti.Where(m =>
                (filtri.Categoria is null || string.Equals(m.Category, filtri.Categoria, StringComparison.Ordinal))
                && (filtri.Pagante is null || m.PaidBy == filtri.Pagante)
                && (!filtri.SoloPropri || m.FundId is null)
                && (filtri.Fondo is null || m.FundId == filtri.Fondo)
                && (testo.Length == 0 || m.Description.Contains(testo, StringComparison.OrdinalIgnoreCase)))
            .ToList();
    }

    public static IReadOnlyList<GiornoDelRegistro> PerGiorno(IEnumerable<Expense> movimenti)
        => movimenti.GroupBy(m => m.SpentOn.Date)
            .OrderByDescending(g => g.Key)
            .Select(g =>
            {
                var elenco = g.ToList();
                var totali = Riepilogo(elenco);
                return new GiornoDelRegistro(g.Key, elenco, totali.Uscite, totali.Entrate, totali.DalFondo);
            })
            .ToList();

    public static RiepilogoRegistro Riepilogo(IEnumerable<Expense> movimenti)
    {
        var elenco = movimenti as IReadOnlyCollection<Expense> ?? movimenti.ToList();
        var bilancio = CalcoliSpese.BilancioDi(elenco);
        return new RiepilogoRegistro(bilancio.Spese, bilancio.Entrate, DalFondo(elenco));
    }

    public static bool ApertoAllInizio(DateTime giorno, DateTime oggi, bool filtriAttivi)
        => filtriAttivi || giorno.Date == oggi.Date || giorno.Date == oggi.Date.AddDays(-1);

    // Sotto InvariantGlobalization i nomi dei giorni non escono in italiano: stessa ragione di CalcoliSpese.NomeMese.
    private static readonly string[] NomiGiorni =
        ["Domenica", "Lunedì", "Martedì", "Mercoledì", "Giovedì", "Venerdì", "Sabato"];

    public static string TestaGiorno(DateTime giorno, DateTime oggi)
    {
        var apertura = giorno.Date == oggi.Date ? "Oggi"
            : giorno.Date == oggi.Date.AddDays(-1) ? "Ieri"
            : NomiGiorni[(int)giorno.DayOfWeek];
        var testa = $"{apertura}, {giorno.Day} {CalcoliSpese.NomeMese(giorno.Month)}";
        return giorno.Year == oggi.Year ? testa : $"{testa} {giorno.Year}";
    }

    public static IReadOnlyList<(int Anno, int Mese)> MesiSceglibili(DateTime oggi, int quanti = 24)
    {
        var primo = new DateTime(oggi.Year, oggi.Month, 1);
        return Enumerable.Range(0, quanti).Select(i => primo.AddMonths(-i)).Select(d => (d.Year, d.Month)).ToList();
    }

    // Un emoji sono due char: prenderne uno solo darebbe un glifo rotto, quindi si prende l'intero elemento di testo.
    public static string Iniziale(string? categoria)
        => string.IsNullOrWhiteSpace(categoria)
            ? "?"
            : StringInfo.GetNextTextElement(categoria.Trim()).ToUpperInvariant();

    private static decimal DalFondo(IEnumerable<Expense> movimenti)
        => movimenti.Where(m => m.FundId is not null && m.Kind != TipoMovimento.Entrata).Sum(m => m.Amount);
}
