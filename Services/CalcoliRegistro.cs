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

    /// <summary>I mesi che il filtro del Registro offre, dal più lontano al più vicino: <paramref name="quanti"/> a
    /// partire da quello di <paramref name="oggi"/> all'indietro, e davanti i mesi futuri fino a quello di
    /// <paramref name="ultima"/> (una rata, una ricorrente), al massimo <paramref name="quanti"/>: la data nel database non ha limiti.</summary>
    public static IReadOnlyList<(int Anno, int Mese)> MesiSceglibili(DateTime oggi, int quanti = 24, DateTime? ultima = null)
    {
        // Mesi come numero progressivo, non come DateTime: con date estreme AddMonths uscirebbe dal calendario.
        var corrente = oggi.Year * 12 + oggi.Month - 1;
        var avanti = ultima is { } u ? Math.Clamp(u.Year * 12 + u.Month - 1 - corrente, 0, quanti) : 0;
        return Enumerable.Range(0, avanti + quanti)
            .Select(i => corrente + avanti - i)
            .Select(n => (n / 12, n % 12 + 1))
            .ToList();
    }

    /// <summary>Un'uscita pagata dal saldo di un fondo, non dal conto.</summary>
    public static bool PagataDaFondo(Expense m) => m.FundId is not null && m.Kind != TipoMovimento.Entrata;

    private static decimal DalFondo(IEnumerable<Expense> movimenti)
        => movimenti.Where(PagataDaFondo).Sum(m => m.Amount);
}
