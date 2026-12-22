// BL0006: RenderTreeFrame è un tipo «riservato al framework» per i componenti, ma qui serve proprio a
// leggere ciò che il componente emette: è l'unico modo di fissare il meccanismo senza un browser.
#pragma warning disable BL0006

using System.Reflection;
using Eton.Models;
using Eton.Shared;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.RenderTree;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.AspNetCore.Components.Web;

namespace Eton.Tests;

public class CampoInputTests
{
    // Gli attributi dell'<input> che il campo data emette, nell'ordine in cui li emette.
    private static List<RenderTreeFrame> AttributiDelCampoData()
    {
#pragma warning disable BL0005 // fuori dal rendering un parametro si imposta direttamente: qui non c'è un renderer
        var campo = new CampoInput
        {
            Campo = new CampoDefinizione { Key = "scadenza", Label = "Scadenza", Type = "date" },
            Valore = "2027-05-01",
            IdControllo = "campo-0",
            // Blazor non emette l'attributo di un EventCallback senza delegato: ne serve uno vero.
            ControllaData = new EventCallback(null, (Action)(() => { })),
        };
#pragma warning restore BL0005

        using var builder = new RenderTreeBuilder();
        var metodo = typeof(CampoInput).GetMethod("BuildRenderTree", BindingFlags.Instance | BindingFlags.NonPublic);
        Assert.NotNull(metodo);
        metodo.Invoke(campo, [builder]);

        var frames = builder.GetFrames();
        var inizio = -1;
        for (var i = 0; i < frames.Count; i++)
        {
            if (frames.Array[i].FrameType == RenderTreeFrameType.Element && frames.Array[i].ElementName == "input")
            {
                inizio = i;
                break;
            }
        }
        Assert.True(inizio >= 0, "il campo data deve produrre un <input>");

        var attributi = new List<RenderTreeFrame>();
        for (var i = inizio + 1; i < frames.Count && frames.Array[i].FrameType == RenderTreeFrameType.Attribute; i++)
            attributi.Add(frames.Array[i]);
        return attributi;
    }

    // Il campo data usa il binding di Blazor (@bind:get/set) e non value + @onchange: l'attributo
    // onchange porta con sé il nome dell'attributo che aggiorna, e Blazor riallinea il proprio albero
    // a ciò che il campo contiene invece di riscriverlo (che con una data a metà cancellerebbe anche
    // mese e anno). Il test fissa il meccanismo: se qualcuno torna a value + @onchange, fallisce.
    [Fact]
    public void Il_campo_data_non_viene_riscritto_da_blazor()
    {
        var attributi = AttributiDelCampoData();

        var tipo = attributi.FindIndex(a => a.AttributeName == "type");
        var valore = attributi.FindIndex(a => a.AttributeName == "value");
        var cambio = attributi.FindIndex(a => a.AttributeName == "onchange");

        Assert.True(tipo >= 0 && valore >= 0 && cambio >= 0, "type, value e onchange devono esserci tutti");
        Assert.Equal("date", attributi[tipo].AttributeValue);
        Assert.Equal("2027-05-01", attributi[valore].AttributeValue);
        Assert.True(tipo < valore, "type deve venire prima di value, o il browser scarta il valore");
        Assert.Equal("value", attributi[cambio].AttributeEventUpdatesAttributeName);
    }

    // Una data nuova scritta a metà non manda nessun change, e senza questo controllo «Salva» resta
    // spento finché non si esce dal campo.
    [Fact]
    public void Il_campo_data_si_controlla_a_ogni_tasto_rilasciato()
    {
        var attributi = AttributiDelCampoData();

        Assert.Contains(attributi, a => a.AttributeName == "onkeyup");
        Assert.Contains(attributi, a => a.AttributeName == "onblur");
    }

    [Theory]
    [InlineData("Enter", false, false, true)]
    [InlineData("a", false, false, false)]
    [InlineData("Enter", true, false, false)]   // tasto tenuto premuto
    [InlineData("Enter", false, true, false)]   // dentro una composizione (tastiera IME)
    public void Un_invio_ripetuto_o_in_composizione_non_salva(string tasto, bool ripetuto, bool inComposizione, bool atteso)
    {
        var e = new KeyboardEventArgs { Key = tasto, Repeat = ripetuto, IsComposing = inComposizione };

        Assert.Equal(atteso, CampoInput.EInvio(e));
    }
}
