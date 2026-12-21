namespace Eton.Services;

/// <summary>
/// Il testo che la persona incolla nella chat del suo agente. Sta una volta sola, nel file pubblico
/// <c>wwwroot/agente/istruzioni.md</c>, scritto con quattro segnaposto: l'app ci mette i valori, e la chiave
/// personale entra solo nel testo composto, mai nel file.
/// </summary>
public static class IstruzioniAgente
{
    /// <summary>Relativo a wwwroot.</summary>
    public const string Percorso = "agente/istruzioni.md";

    private const string Indirizzo = "{{INDIRIZZO}}";
    private const string ChiavePubblica = "{{CHIAVE_PUBBLICA}}";
    private const string ChiavePersonale = "{{CHIAVE_PERSONALE}}";
    private const string Permessi = "{{PERMESSI}}";

    /// <summary>Un server che non trova il file può rispondere con una pagina HTML: senza i quattro segnaposto non è il modello.</summary>
    public static bool Completo(string modello)
        => modello.Contains(Indirizzo) && modello.Contains(ChiavePubblica)
           && modello.Contains(ChiavePersonale) && modello.Contains(Permessi);

    public static string Componi(string modello, string urlSupabase, string chiavePubblica, string chiavePersonale, IEnumerable<string> permessi)
        => modello
            .Replace(Indirizzo, urlSupabase.TrimEnd('/') + "/rest/v1/rpc")
            .Replace(ChiavePubblica, chiavePubblica)
            .Replace(Permessi, string.Join(", ", permessi))
            .Replace(ChiavePersonale, chiavePersonale);
}
