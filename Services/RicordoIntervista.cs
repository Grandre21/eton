using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.JSInterop;

namespace Eton.Services;

/// <summary>
/// Dove si era arrivati con l'intervista su questo dispositivo, uno stato per spazio. Sta in localStorage come JSON, con dentro
/// l'id utente perché un'altra persona sullo stesso browser non lo legga. <see cref="Registra"/> e <see cref="Cerca"/> sono le due
/// parti pure, verificabili senza browser. All'uscita lo toglie <see cref="RicordiGuide.Dimentica"/>.
/// Nomi e importi di ciò che è già nel database non si scrivono: li rimette <see cref="Intervista.Riallinea"/>.
/// </summary>
public partial class RicordoIntervista
{
    private const string ChiaveArchivio = "eton.intervista";

    private readonly IJSInProcessRuntime _js;

    public RicordoIntervista(IJSInProcessRuntime js) => _js = js;

    /// <summary>Il testo nuovo da salvare: tiene gli altri spazi dello stesso utente; di un archivio di un altro utente o
    /// illeggibile non tiene niente.</summary>
    public static string Registra(string? archivio, string utenteId, Guid spazio, StatoIntervista stato)
    {
        var spazi = Apri(archivio, utenteId)?.Spazi ?? [];
        // Si oscura una copia: lo stato in mano alla pagina resta com'è.
        var copia = JsonSerializer.Deserialize(JsonSerializer.Serialize(stato, Contesto.Default.StatoIntervista), Contesto.Default.StatoIntervista)!;
        foreach (var v in copia.Voci.Append(copia.Stipendio).Where(v => v.Regola is not null))
            (v.Nome, v.Importo) = ("", "");
        if (copia.Conto.Carta is not null)
            (copia.Conto.Scelto, copia.Conto.Libero, copia.Conto.Importo) = ("", "", "");
        spazi[spazio] = copia;
        return JsonSerializer.Serialize(new Archivio(utenteId, spazi), Contesto.Default.Archivio);
    }

    public static StatoIntervista? Cerca(string? archivio, string utenteId, Guid spazio)
        => Apri(archivio, utenteId)?.Spazi.GetValueOrDefault(spazio);

    private static Archivio? Apri(string? archivio, string utenteId)
    {
        if (string.IsNullOrEmpty(archivio)) return null;
        try
        {
            return JsonSerializer.Deserialize(archivio, Contesto.Default.Archivio) is { Spazi: not null } letto && letto.Utente == utenteId
                ? letto
                : null;
        }
        catch (JsonException)
        {
            return null;
        }
    }

    /// <summary>Non lancia mai: ciò che l'intervista ha scritto è già salvato.</summary>
    public void Ricorda(string utenteId, Guid spazio, StatoIntervista stato)
    {
        try
        {
            _js.InvokeVoid("localStorage.setItem", ChiaveArchivio, Registra(Leggi(), utenteId, spazio, stato));
        }
        catch (Exception ex)
        {
            Diagnostica.ErroreGestito($"[RicordoIntervista] Salvataggio del punto raggiunto fallito: {ex.Message}");
        }
    }

    public StatoIntervista? Per(string? utenteId, Guid spazio) => utenteId is null ? null : Cerca(Leggi(), utenteId, spazio);

    private string? Leggi()
    {
        try
        {
            return _js.Invoke<string?>("localStorage.getItem", ChiaveArchivio);
        }
        catch (Exception ex)
        {
            Diagnostica.ErroreGestito($"[RicordoIntervista] Punto raggiunto illeggibile, lo ignoro: {ex.Message}");
            return null;
        }
    }

    private sealed record Archivio(string Utente, Dictionary<Guid, StatoIntervista> Spazi);

    // Serializzatore generato: l'app è pubblicata con il trimming.
    [JsonSerializable(typeof(Archivio))]
    private sealed partial class Contesto : JsonSerializerContext;
}
