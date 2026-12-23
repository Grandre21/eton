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

    /// <summary>La frase sotto «Quanto ti serve», o <c>null</c>: il campo vuoto va bene solo senza una data.</summary>
    public static string? ErroreImporto(string importo, DateTime? entro)
        => entro is not null && string.IsNullOrWhiteSpace(importo)
            ? "Con una data serve anche la cifra: scrivila, oppure scegli «Non lo so» qui sotto."
            : Testi.MessaggioImporto(Denaro.Verifica(importo, out _));

    public static decimal? Leggi(string importo) => Denaro.Prova(importo, out var cifra) ? cifra : null;

    /// <summary>Le date fra cui scegliere «Entro quando»: l'ultimo giorno di ognuno dei 36 mesi dopo quello di oggi.
    /// <paramref name="attuale"/> prende il posto del suo mese, o si aggiunge: una data già salvata non cambia da sé.</summary>
    public static IReadOnlyList<DateTime> Mesi(DateTime oggi, DateTime? attuale)
    {
        var primo = new DateTime(oggi.Year, oggi.Month, 1);
        var mesi = Enumerable.Range(1, 36).Select(i => primo.AddMonths(i + 1).AddDays(-1)).ToList();
        if (attuale?.Date is not { } scelto) return mesi;

        mesi.RemoveAll(m => m.Year == scelto.Year && m.Month == scelto.Month);
        mesi.Add(scelto);
        mesi.Sort();
        return mesi;
    }

    /// <summary>«di 1.200,00 €, entro giugno 2027»; <c>null</c> senza un obiettivo.</summary>
    public static string? Traguardo(Card carta)
    {
        if (carta.Obiettivo is not { } obiettivo) return null;

        var testo = $"di {Denaro.Testo(obiettivo)}\u00a0€";
        return carta.ObiettivoEntro is { } entro ? $"{testo}, entro {CalcoliSpese.NomeMese(entro.Month)} {entro.Year}" : testo;
    }

    /// <summary>La frase su quanto manca; <c>null</c> senza un obiettivo.</summary>
    public static string? AChePunto(Card carta, decimal saldo, DateTime oggi)
    {
        if (Stato(carta, saldo, oggi) is not { } stato) return null;
        if (stato.Manca == 0) return "Ci sei: c'è tutto quello che ti serve.";

        var mancano = $"Mancano {Denaro.Testo(stato.Manca)}\u00a0€";
        if (stato.AlMese is { } alMese) return $"{mancano}: servirebbero {Denaro.Testo(alMese)}\u00a0€ al mese.";
        // Con una data e senza un ritmo da dire, la data è passata.
        return carta.ObiettivoEntro is null ? $"{mancano}." : $"{mancano}. La data scelta è passata: se vuoi, cambiala da «Modifica».";
    }

    /// <summary>La parte dell'obiettivo già da parte, in percentuale intera per difetto, fra 0 e 100.</summary>
    public static int Quota(decimal obiettivo, decimal saldo)
        => (int)Math.Clamp(Math.Floor(saldo * 100 / obiettivo), 0, 100);
}
