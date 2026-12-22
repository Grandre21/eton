using Microsoft.JSInterop;

namespace Eton.Services;

/// <summary>
/// L'ultima carta con cui si è segnata una spesa su questo dispositivo, una per spazio: «Pagata con» la ripropone. Sta in localStorage
/// come testo a righe: la prima è l'id utente, le altre «spazio carta». L'id sta dentro perché un'altra persona sullo stesso browser
/// non legga il ricordo nemmeno se <see cref="Dimentica"/> non è passata. <see cref="Registra"/> e <see cref="Cerca"/> sono le due
/// parti pure, verificabili senza browser.
/// </summary>
public class UltimaCarta
{
    private const string ChiaveArchivio = "eton.ultima-carta";

    private readonly IJSInProcessRuntime _js;

    public UltimaCarta(IJSInProcessRuntime js) => _js = js;

    /// <summary>Il testo nuovo da salvare: tiene le carte degli altri spazi dello stesso utente; di un archivio di un altro utente o
    /// illeggibile non tiene niente.</summary>
    public static string Registra(string? archivio, string utenteId, Guid spazio, Guid carta)
    {
        var righe = DellUtente(archivio, utenteId).Where(r => r.Spazio != spazio).Append((Spazio: spazio, Carta: carta));
        return string.Join('\n', righe.Select(r => $"{r.Spazio} {r.Carta}").Prepend(utenteId));
    }

    /// <summary>La carta ricordata per questo utente in questo spazio, o null.</summary>
    public static Guid? Cerca(string? archivio, string utenteId, Guid spazio)
        => DellUtente(archivio, utenteId).Where(r => r.Spazio == spazio).Select(r => (Guid?)r.Carta).FirstOrDefault();

    private static IEnumerable<(Guid Spazio, Guid Carta)> DellUtente(string? archivio, string utenteId)
    {
        var righe = archivio?.Split('\n') ?? [];
        if (righe.Length == 0 || righe[0] != utenteId) yield break;
        foreach (var riga in righe.Skip(1))
        {
            var parti = riga.Split(' ');
            if (parti.Length == 2 && Guid.TryParse(parti[0], out var spazio) && Guid.TryParse(parti[1], out var carta))
                yield return (spazio, carta);
        }
    }

    /// <summary>Non lancia mai: la spesa è già segnata quando si chiama.</summary>
    public void Ricorda(string utenteId, Guid spazio, Guid carta)
    {
        try
        {
            _js.InvokeVoid("localStorage.setItem", ChiaveArchivio, Registra(Leggi(), utenteId, spazio, carta));
        }
        catch (Exception ex)
        {
            // Si perde solo la proposta della prossima volta: si torna alla principale.
            Diagnostica.ErroreGestito($"[UltimaCarta] Salvataggio della carta usata fallito: {ex.Message}");
        }
    }

    public Guid? Per(string? utenteId, Guid spazio) => utenteId is null ? null : Cerca(Leggi(), utenteId, spazio);

    /// <summary>Da chiamare al logout: il ricordo non deve restare sul dispositivo di chi se n'è andato.</summary>
    public void Dimentica()
    {
        try
        {
            _js.InvokeVoid("localStorage.removeItem", ChiaveArchivio);
        }
        catch (Exception ex)
        {
            // Se resta, un altro utente non lo legge comunque: l'id dentro non combacia.
            Diagnostica.ErroreGestito($"[UltimaCarta] Rimozione della carta ricordata fallita: {ex.Message}");
        }
    }

    private string? Leggi()
    {
        try
        {
            return _js.Invoke<string?>("localStorage.getItem", ChiaveArchivio);
        }
        catch (Exception ex)
        {
            Diagnostica.ErroreGestito($"[UltimaCarta] Carta ricordata illeggibile, la ignoro: {ex.Message}");
            return null;
        }
    }
}
