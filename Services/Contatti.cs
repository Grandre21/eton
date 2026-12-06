namespace Eton.Services;

public static class Contatti
{
    // Segnaposto: l'indirizzo vero lo sceglie il proprietario prima del rilascio (voce 04 del
    // consenso 2026-12-06: fino al rilascio le segnalazioni arrivano per email). È l'unico posto da
    // cambiare: il link del Profilo, quello della navigazione larga e quello dell'informativa lo
    // leggono da qui.
    public const string EmailSegnalazioni = "segnalazioni@example.invalid";

    public const string OggettoSegnalazione = "Eton — segnalazione di un problema";

    public static readonly string MailtoSegnalazione =
        $"mailto:{EmailSegnalazioni}?subject={Uri.EscapeDataString(OggettoSegnalazione)}";
}
