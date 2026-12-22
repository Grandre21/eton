using Microsoft.JSInterop;

namespace Eton.Services;

/// <summary>
/// L'aspetto scelto su questo dispositivo (luce, sera, colori): lo applica e lo conserva js/aspetto.js. A differenza di
/// <see cref="UltimaCarta"/> NON si cancella all'uscita: è una preferenza del dispositivo, non un dato della persona.
/// </summary>
public class Aspetto
{
    private const string Predefinito = "colori";

    private readonly IJSInProcessRuntime _js;

    public Aspetto(IJSInProcessRuntime js) => _js = js;

    public string Attuale()
    {
        try
        {
            return _js.Invoke<string?>("etonAspetto.attuale") ?? Predefinito;
        }
        catch (Exception ex)
        {
            Diagnostica.ErroreGestito($"[Aspetto] Aspetto in uso illeggibile, si assume quello predefinito: {ex.Message}");
            return Predefinito;
        }
    }

    /// <summary>Non lancia mai. Un nome sconosciuto lo ignora lo script.</summary>
    public void Scegli(string nome)
    {
        try
        {
            _js.InvokeVoid("etonAspetto.scegli", nome);
        }
        catch (Exception ex)
        {
            Diagnostica.ErroreGestito($"[Aspetto] Cambio dell'aspetto non riuscito: {ex.Message}");
        }
    }
}
