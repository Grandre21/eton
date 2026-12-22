using Eton.Models;

namespace Eton.Services;

/// <summary>Il fondo nel periodo della ricarica in corso: dal giorno dell'ultima ricarica (Dal) al giorno prima della
/// prossima (Al, null se il fondo è terminato). Riporto = ricariche meno spese prima di Dal; può essere negativo.</summary>
public sealed record StatoFondo(DateTime Dal, DateTime? Al, decimal Riporto, decimal Ricaricato, decimal Speso,
    IReadOnlyList<Expense> SpeseDelPeriodo)
{
    /// <summary>La soglia dell'avvertenza: il rimasto sotto questa parte di riporto + ricaricato.</summary>
    public const decimal SogliaAvvertenza = 0.2m;

    public decimal Disponibile => Riporto + Ricaricato;

    /// <summary>Il rimasto è sotto il 20% del disponibile (riporto + ricaricato). Vero anche col rimasto negativo.</summary>
    public bool SottoSoglia => Rimasto < Disponibile * SogliaAvvertenza;

    public decimal Rimasto => Disponibile - Speso;

    public int Quota => Disponibile <= 0 ? 100
        : (int)Math.Clamp(Math.Round(Speso / Disponibile * 100, MidpointRounding.AwayFromZero), 0, 100);
}

/// <summary>
/// Calcoli puri sui fondi, cioè le regole ricorrenti con <see cref="RecurringExpense.IsFund"/>: quanto resta
/// del denaro ricaricato. Come <see cref="CalcoliBudget"/>: nessun accesso a rete o a stato.
/// </summary>
public static class CalcoliFondo
{
    /// <summary>Lo stato del fondo a <paramref name="oggi"/>, o <c>null</c> se la prima ricarica deve ancora arrivare.
    /// Non guarda <see cref="RecurringExpense.IsFund"/>: un fondo spento ha ancora il suo stato, e decide la pagina se mostrarlo.
    /// Il residuo si porta da un periodo all'altro (i soldi restano dove sono) e le spese dal fondo con data futura
    /// stanno nel periodo corrente.</summary>
    public static StatoFondo? Stato(RecurringExpense fondo, IEnumerable<Expense> movimenti, DateTime oggi)
    {
        var ricariche = CalcoliRicorrenti.Dovuti(fondo.StartsOn, fondo.EndsOn, fondo.EveryMonths, fondo.DayOfMonth,
            materializzatoFinoA: null, fondo.StartsOn, oggi);
        if (ricariche.Count == 0) return null;

        var dal = ricariche[^1].Data;
        var al = CalcoliRicorrenti.Prossima(fondo, oggi)?.AddDays(-1);

        decimal riporto = 0, ricaricato = 0, speso = 0;
        var speseDelPeriodo = new List<Expense>();
        foreach (var m in movimenti)
        {
            if (m.Kind != TipoMovimento.Spesa) continue;
            var ricarica = m.RecurringId == fondo.Id;
            if (!ricarica && m.FundId != fondo.Id) continue;

            if (m.SpentOn.Date < dal) riporto += ricarica ? m.Amount : -m.Amount;
            else if (ricarica) ricaricato += m.Amount;
            else
            {
                speso += m.Amount;
                speseDelPeriodo.Add(m);
            }
        }

        return new StatoFondo(dal, al, riporto, ricaricato, speso,
            speseDelPeriodo.OrderByDescending(s => s.SpentOn).ThenByDescending(s => s.CreatedAt).ThenByDescending(s => s.Id).ToList());
    }

    /// <summary>I fondi fra cui scegliere per una spesa: le regole di spesa che sono un fondo, più quella già scelta
    /// (<paramref name="attuale"/>) anche se nel frattempo non lo è più, così l'editor la mostra ancora. Stesso ordine di
    /// <see cref="CalcoliRicorrenti.Raggruppa"/>.</summary>
    public static IReadOnlyList<RecurringExpense> Sceglibili(IEnumerable<RecurringExpense> regole, Guid? attuale)
        => regole.Where(r => (r.IsFund && r.Kind == TipoMovimento.Spesa) || r.Id == attuale)
            .OrderBy(r => SchemaCampi.ChiaveConfronto(r.Description), StringComparer.Ordinal)
            .ThenBy(r => r.Id)
            .ToList();
}
