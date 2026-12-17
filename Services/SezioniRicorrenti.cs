using Eton.Models;

namespace Eton.Services;

/// <summary>Le sezioni della pagina Ricorrenti a schede (guida area spese, 2026-12-17). L'ordine di dichiarazione è l'ordine in pagina.</summary>
public enum SezioneRicorrenti { Fondi, UsciteFisse, Entrate, Rate, Terminate }

/// <summary>TotaleMensile è null per le Terminate.</summary>
public sealed record SezioneDiRicorrenti(SezioneRicorrenti Sezione, IReadOnlyList<RecurringExpense> Regole, decimal? TotaleMensile);

public static class SezioniRicorrenti
{
    public static SezioneRicorrenti Sezione(RecurringExpense r, DateTime oggi)
    {
        if (CalcoliRicorrenti.Prossima(r, oggi) is null) return SezioneRicorrenti.Terminate;
        if (r.Kind == TipoMovimento.Entrata) return SezioneRicorrenti.Entrate;
        if (r.Installments is not null) return SezioneRicorrenti.Rate;
        return r.IsFund ? SezioneRicorrenti.Fondi : SezioneRicorrenti.UsciteFisse;
    }

    public static IReadOnlyList<SezioneDiRicorrenti> Raggruppa(IReadOnlyList<RecurringExpense> regole, DateTime oggi)
    {
        var sezioni = new List<SezioneDiRicorrenti>();
        foreach (var g in regole.GroupBy(r => Sezione(r, oggi)).OrderBy(g => g.Key))
        {
            var ordinate = g.OrderBy(r => SchemaCampi.ChiaveConfronto(r.Description), StringComparer.Ordinal)
                .ThenBy(r => r.Id).ToList();
            // La stessa quota mensile di CalcoliRicorrenti.QuotaMensile, che è privata.
            decimal? totale = g.Key == SezioneRicorrenti.Terminate
                ? null
                : Math.Round(g.Sum(r => r.Amount / r.EveryMonths), 2, MidpointRounding.AwayFromZero);
            sezioni.Add(new SezioneDiRicorrenti(g.Key, ordinate, totale));
        }
        return sezioni;
    }
}
