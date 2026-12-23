using Microsoft.JSInterop;

namespace Eton.Services;

/// <summary>
/// I segni delle guide già viste o chiuse su questo dispositivo: <c>eton.tutorial.*</c> (Shared/Tutorial.razor),
/// <c>eton.primi-passi</c> (l'invito di prima) ed <c>eton.intervista</c> (<see cref="RicordoIntervista"/>).
/// </summary>
public class RicordiGuide
{
    private readonly IJSInProcessRuntime _js;

    public RicordiGuide(IJSInProcessRuntime js) => _js = js;

    /// <summary>Da chiamare al logout: chi usa lo stesso dispositivo dopo ritrova le guide. Non lancia mai.</summary>
    public void Dimentica()
    {
        try
        {
            // Si raccoglie prima e si toglie dopo: togliendo mentre si scorre, gli indici scalano.
            var segni = new List<string>();
            for (var i = 0; _js.Invoke<string?>("localStorage.key", i) is { } chiave; i++)
            {
                if (chiave is "eton.primi-passi" or "eton.intervista"
                    || chiave.StartsWith("eton.tutorial.", StringComparison.Ordinal))
                    segni.Add(chiave);
            }

            foreach (var chiave in segni)
                _js.InvokeVoid("localStorage.removeItem", chiave);
        }
        catch (Exception ex)
        {
            Diagnostica.ErroreGestito($"[RicordiGuide] Rimozione dei segni delle guide fallita: {ex.Message}");
        }
    }
}
