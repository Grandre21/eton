using Eton.Services;

namespace Eton.Shared;

/// <summary>Le frasi di «Segna una spesa»: quelle prima di salvare dicono che cosa succede, quelle dopo che cosa è successo.</summary>
public static class TestiSegna
{
    /// <summary>La cifra con l'euro, che non va a capo da solo.</summary>
    public static string Euro(decimal importo) => $"{Denaro.Testo(importo)}\u00A0€";

    /// <summary>Il pulsante in fondo. Con <paramref name="prima"/> null, per ciò che si ripete, manca la risposta a «È già uscito?».
    /// Con le rate <paramref name="importo"/> è il totale.</summary>
    public static string Pulsante(decimal? importo, FormaSpesa forma, bool entrata = false, PrimaVolta? prima = null, int rate = 0)
    {
        if (importo is not { } cifra) return "Segna";
        if (forma == FormaSpesa.UnaVolta) return $"Segna {Euro(cifra)}";
        if (prima is null) return entrata ? "È già arrivato?" : "È già uscito?";
        if (prima.Futura) return $"Comincia {Dal(prima.Inizio.Day)} {Mese(prima.Inizio)}";
        if (prima.AncoraDaUscire) return entrata ? "Metti fra quelle da ricevere" : "Metti fra quelle da pagare";
        if (forma != FormaSpesa.ARate) return $"Segna {Euro(cifra)}, e poi ogni mese";
        return rate > 1 && CalcoliRicorrenti.RataValida(cifra, rate)
            ? $"Segna la prima rata, {Euro(CalcoliRicorrenti.ImportoRata(cifra, rate))}"
            : "Segna la prima rata";
    }

    /// <summary>La riga sopra le categorie: con <paramref name="subito"/> il tocco su una categoria salva, se no salva il pulsante.</summary>
    public static string Guida(decimal? importo, bool subito, string pulsante, bool entrata = false, bool categoriaScelta = false)
    {
        if (subito)
            return importo is { } cifra
                ? $"Tocca una categoria: {Euro(cifra)} si segnano subito."
                : "Scrivi l'importo, poi tocca una categoria: la spesa si segna subito.";
        if (categoriaScelta) return $"La categoria è già scelta: scrivi l'importo e tocca «{pulsante}».";
        return $"{(entrata ? "Scegli che entrata è" : "Scegli la categoria")}, poi tocca «{pulsante}».";
    }

    private static readonly string[] Quante = ["", "una", "due", "tre", "quattro", "cinque", "sei", "sette", "otto", "nove", "dieci", "undici"];

    /// <summary>La frase sotto «Che giorno del mese» per un piano. I centesimi avanzati stanno sull'ultima rata, come li scrive
    /// <see cref="CalcoliRicorrenti.Occorrenza"/>.</summary>
    public static string FraseRate(decimal? totale, int rate)
    {
        if (totale is not { } cifra) return "Scrivi sopra il totale: lo divide Eton.";
        var rata = CalcoliRicorrenti.ImportoRata(cifra, rate);
        var ultima = cifra - rata * (rate - 1);
        if (ultima == rata) return $"{rate} rate da {Euro(rata)}, una al mese.";
        var prime = rate - 1 < Quante.Length ? Quante[rate - 1] : $"{rate - 1}";
        return $"{rate} rate: {prime} da {Euro(rata)} e poi l'ultima da {Euro(ultima)}, una al mese.";
    }

    /// <summary>Come comincia <see cref="FraseRipetizione"/>: la parte da mettere in evidenza.</summary>
    public static string TestaRipetizione(int giorno) => $"Ogni mese, {Il(giorno)}";

    /// <summary>Che cosa si segna adesso di ciò che si ripete, e quando torna.</summary>
    public static string FraseRipetizione(int giorno, PrimaVolta? prima, DateTime oggi, bool entrata = false, bool rate = false)
    {
        var testa = $"{TestaRipetizione(giorno)}{(giorno > 28 ? ", o l'ultimo giorno nei mesi più corti" : "")}.";
        if (prima is null) return testa;

        var chi = rate ? "La prima rata" : "La prima";
        if (prima.Futura) return $"{testa} {chi} è {Testi.IlGiorno(prima.Inizio, conAnno: false)}: oggi non segno niente.";
        if (prima.AncoraDaUscire)
            return $"{testa} Questo mese deve ancora {(entrata ? "arrivare." : "uscire: resta fra le cose da pagare.")}";

        var prossima = PrimaVolta.DataDelMese(giorno, oggi.AddMonths(1));
        var adesso = prima.Inizio == oggi.Date
            ? $"{chi} è oggi"
            : $"Segno quella {Del(prima.Inizio.Day)} {Mese(prima.Inizio)}";
        return $"{testa} {adesso}, la prossima {Testi.IlGiorno(prossima, conAnno: false)}.";
    }

    /// <summary>L'avviso dopo un movimento segnato. <paramref name="resta"/> null: la frase su quanto resta non c'è.</summary>
    public static string Conferma(decimal importo, string categoria, string? carta, DateTime data, DateTime oggi, decimal? resta, bool entrata = false)
    {
        var testo = entrata
            ? $"Segnata un'entrata di {Euro(importo)}{(carta is null ? ", senza carta" : $" su {carta}")}"
            : $"Segnati {Euro(importo)} in {categoria}, {ConCarta(carta)}";
        if (data.Date != oggi.Date) testo += $", {Quando(data, oggi)}";
        return $"{testo}.{Resta(resta)}";
    }

    /// <summary>«ieri», «il 15 novembre»: il giorno di un movimento che non è di oggi. L'anno solo se non è quello di oggi.</summary>
    public static string Quando(DateTime data, DateTime oggi)
        => data.Date == oggi.Date ? "oggi"
            : data.Date == oggi.Date.AddDays(-1) ? "ieri"
            : Testi.IlGiorno(data, conAnno: data.Year != oggi.Year);

    /// <summary>L'avviso dopo aver creato ciò che si ripete. Con le rate <paramref name="importo"/> è il totale.</summary>
    public static string ConfermaRipetizione(string nome, decimal importo, int giorno, string? carta, PrimaVolta prima, DateTime oggi,
        bool entrata = false, int rate = 0)
    {
        var rata = rate > 0 ? CalcoliRicorrenti.ImportoRata(importo, rate) : importo;
        var ognuna = $"{Euro(importo)} {Il(giorno)} del mese";

        if (!prima.Futura && !prima.AncoraDaUscire)
        {
            var prossima = PrimaVolta.DataDelMese(giorno, oggi.AddMonths(1));
            var cosa = rate > 0 ? $"rata 1 di {rate} da {Euro(rata)}" : ognuna;
            return $"{nome}, {cosa}, {ConCarta(carta)}. Prossima: {prossima.Day} {Mese(prossima)}.";
        }

        var (giornoPrima, mese) = (prima.Inizio.Day, Mese(prima.Inizio));
        var attesa = entrata ? "Da ricevere" : "Da pagare";
        var scritto = prima.SegnaSubito ?? prima.Inizio;
        var quando = (prima.Futura, rate > 0) switch
        {
            (true, false) => $"La prima: {giornoPrima} {mese}.",
            (true, true) => $"La prima: {Euro(rata)} {Testi.IlGiorno(prima.Inizio, conAnno: false)}.",
            (false, false) => $"{attesa} {Testi.IlGiorno(scritto, conAnno: false)}.",
            (false, true) => $"{attesa}: {Euro(rata)} {Testi.IlGiorno(scritto, conAnno: false)}."
        };
        return $"{nome}, {(rate > 0 ? $"{rate} rate" : ognuna)}, {ConCarta(carta)}. {quando}";
    }

    public static string ConfermaSpiccioli(decimal importo, string sezione, decimal? resta) => $"Messi {Euro(importo)} in {sezione}.{Resta(resta)}";

    public static string ConfermaAnnullata(decimal? resta) => $"Annullato: tutto come prima.{Resta(resta)}";

    private static string ConCarta(string? carta) => carta is null ? "senza carta" : $"con {carta}";

    internal static string Resta(decimal? resta, Func<string, string?>? formato = null)
    {
        if (resta is not { } cifra) return "";
        var euro = Euro(Math.Abs(cifra));
        var scritta = formato is null ? euro : formato(euro);
        return cifra < 0 ? $" Ti mancano {scritta}." : $" Restano {scritta}.";
    }

    private static string Mese(DateTime data) => CalcoliSpese.NomeMese(data.Month);

    // «il 5», «l'8»; «dal 5», «dall'8»: otto e undici cominciano per vocale.
    public static string Il(int giorno) => (giorno is 8 or 11 ? "l'" : "il ") + giorno;
    private static string Del(int giorno) => (giorno is 8 or 11 ? "dell'" : "del ") + giorno;
    public static string Dal(int giorno) => (giorno is 8 or 11 ? "dall'" : "dal ") + giorno;
}
