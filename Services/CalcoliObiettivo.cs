using Eton.Models;

namespace Eton.Services;

/// <summary>Quanto manca all'obiettivo e quanto mettere da parte al mese; AlMese null se non c'è un ritmo da dire.</summary>
public sealed record StatoObiettivo(decimal Manca, decimal? AlMese);

/// <summary>Calcoli puri sull'obiettivo di un salvadanaio.</summary>
public static class CalcoliObiettivo
{
    /// <summary><c>null</c> se la carta non ha un obiettivo. <paramref name="saldo"/> = quanto c'è già nel salvadanaio.</summary>
    public static StatoObiettivo? Stato(Card carta, decimal saldo, DateTime oggi)
    {
        if (carta.Obiettivo is not { } obiettivo) return null;

        var manca = Math.Max(0, obiettivo - saldo);
        if (manca == 0 || carta.ObiettivoEntro is not { } entro || entro.Date < oggi.Date)
            return new StatoObiettivo(manca, null);

        // I mesi interi da oggi alla data; anche con meno di un mese davanti la quota è una.
        var mesi = (entro.Year - oggi.Year) * 12 + entro.Month - oggi.Month;
        if (oggi.Date.AddMonths(mesi) > entro.Date) mesi--;

        // Per eccesso al centesimo: per difetto, all'ultimo mese non ci si arriverebbe.
        return new StatoObiettivo(manca, Math.Ceiling(manca * 100 / Math.Max(1, mesi)) / 100);
    }
}
