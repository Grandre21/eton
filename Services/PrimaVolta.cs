namespace Eton.Services;

/// <summary>Quando cade la prima volta di ciò che si ripete ogni mese, e che cosa si scrive subito insieme alla regola.</summary>
/// <param name="Inizio">La data da cui parte la regola: il giorno scelto, in questo mese.</param>
/// <param name="SegnaSubito">La data del movimento di questo mese da scrivere subito; null se oggi non si scrive niente.
/// Dopo <paramref name="Inizio"/> vuol dire che il movimento deve ancora uscire.</param>
/// <param name="Futura">Il giorno scelto in questo mese non è ancora arrivato.</param>
public sealed record PrimaVolta(DateTime Inizio, DateTime? SegnaSubito, bool Futura)
{
    /// <summary>Il movimento di questo mese si scrive subito ma deve ancora uscire.</summary>
    public bool AncoraDaUscire => SegnaSubito > Inizio;

    /// <summary>Il giorno scelto nel mese di <paramref name="oggi"/>; in un mese più corto, l'ultimo.</summary>
    public static DateTime DataDelMese(int giorno, DateTime oggi)
        => new(oggi.Year, oggi.Month, Math.Min(giorno, DateTime.DaysInMonth(oggi.Year, oggi.Month)));

    /// <summary>Se il giorno di questo mese è passato, solo chi usa l'app sa se il movimento c'è già stato.</summary>
    public static bool ChiedeSeGiaUscito(int giorno, DateTime oggi) => DataDelMese(giorno, oggi) < oggi.Date;

    /// <summary>La data di un movimento che deve ancora uscire: l'ultimo del mese, o domani se oggi è l'ultimo.</summary>
    public static DateTime DataDaUscire(DateTime oggi)
    {
        var fineMese = DataDelMese(31, oggi);
        return fineMese > oggi.Date ? fineMese : oggi.Date.AddDays(1);
    }

    /// <summary>Null se serve la risposta a «È già uscito?» e non c'è. Se non è ancora uscito, quello di questo mese si scrive con
    /// una data futura (<see cref="DataDaUscire"/>): resta fra le cose da pagare.</summary>
    public static PrimaVolta? Di(int giorno, DateTime oggi, bool? giaUscito)
    {
        var data = DataDelMese(giorno, oggi);
        var adesso = oggi.Date;
        if (data == adesso) return new(data, data, false);
        if (data > adesso) return new(data, null, true);
        if (giaUscito is not { } uscito) return null;
        return new(data, uscito ? data : DataDaUscire(oggi), false);
    }
}
