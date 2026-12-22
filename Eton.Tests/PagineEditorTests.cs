// BL0006: RenderTreeFrame è un tipo «riservato al framework» per i componenti, ma qui serve proprio a
// leggere ciò che la pagina emette: è l'unico modo di fissare il meccanismo senza un browser.
#pragma warning disable BL0006

using System.Reflection;
using Eton.Models;
using Eton.Pages;
using Eton.Services;
using Eton.Shared;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.RenderTree;
using Microsoft.AspNetCore.Components.Rendering;

namespace Eton.Tests;

// Le pagine si guidano per reflection perché lo stato e i servizi iniettati sono privati e non c'è bUnit.
public class PagineEditorTests
{
    private const BindingFlags Tutti = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic
        | BindingFlags.DeclaredOnly;

    private const string FraseNotaVuota = "Scrivi il titolo o il testo della nota per poterla salvare.";

    // Il NavigationManager vero non esiste fuori da un host: questo tiene solo l'indirizzo corrente.
    private sealed class NavigatoreFinto : NavigationManager
    {
        public NavigatoreFinto() => Initialize("https://eton.test/", "https://eton.test/notes/new");

        protected override void NavigateToCore(string uri, NavigationOptions options)
            => Uri = ToAbsoluteUri(uri).AbsoluteUri;
    }

    // Una pagina minima che espone ciò che i test chiedono a PaginaEditor.
    private sealed class PaginaProva : PaginaEditor
    {
        public PaginaProva(NavigationManager navigazione) => Imposta(this, "Navigation", navigazione);

        protected override bool Cambiata => false;

        public void EsciCon(string uri, string conferma) => Esci(uri, replace: true, conferma: conferma);

        public string? Ritira() => RitiraConferma();
    }

    private static MemberInfo Membro(Type tipo, string nome)
    {
        for (var t = tipo; t is not null; t = t.BaseType)
        {
            MemberInfo? trovato = t.GetField(nome, Tutti) ?? (MemberInfo?)t.GetProperty(nome, Tutti);
            if (trovato is not null) return trovato;
        }
        throw new InvalidOperationException($"{tipo.Name} non ha il membro «{nome}»");
    }

    private static void Imposta(object oggetto, string nome, object? valore)
    {
        switch (Membro(oggetto.GetType(), nome))
        {
            case FieldInfo campo: campo.SetValue(oggetto, valore); break;
            case PropertyInfo proprieta: proprieta.SetValue(oggetto, valore); break;
        }
    }

    private static object? Leggi(object oggetto, string nome) => Membro(oggetto.GetType(), nome) switch
    {
        FieldInfo campo => campo.GetValue(oggetto),
        PropertyInfo proprieta => proprieta.GetValue(oggetto),
        _ => null,
    };

    private static List<RenderTreeFrame> Rendi(IComponent pagina)
    {
        using var builder = new RenderTreeBuilder();
        var metodo = pagina.GetType().GetMethod("BuildRenderTree", BindingFlags.Instance | BindingFlags.NonPublic);
        Assert.NotNull(metodo);
        metodo.Invoke(pagina, [builder]);

        var frames = builder.GetFrames();
        var risultato = new List<RenderTreeFrame>();
        for (var i = 0; i < frames.Count; i++) risultato.Add(frames.Array[i]);
        return risultato;
    }

    // Gli attributi di un elemento seguono il suo frame, prima di ogni altro frame.
    private static List<RenderTreeFrame> AttributiDelPulsantePrimario(List<RenderTreeFrame> frames)
    {
        for (var i = 0; i < frames.Count; i++)
        {
            if (frames[i].FrameType != RenderTreeFrameType.Element || frames[i].ElementName != "button") continue;

            var attributi = new List<RenderTreeFrame>();
            for (var j = i + 1; j < frames.Count && frames[j].FrameType == RenderTreeFrameType.Attribute; j++)
                attributi.Add(frames[j]);

            if (attributi.Any(a => a.AttributeName == "class" && Equals(a.AttributeValue, "btn primario")))
                return attributi;
        }
        Assert.Fail("la pagina deve rendere il pulsante «btn primario»");
        return [];
    }

    private static bool Disabilitato(List<RenderTreeFrame> attributi)
        => attributi.Any(a => a.AttributeName == "disabled" && Equals(a.AttributeValue, true));

    private static bool HaTesto(List<RenderTreeFrame> frames, string frase)
        => frames.Any(f =>
            (f.FrameType == RenderTreeFrameType.Text && f.TextContent?.Contains(frase) == true) ||
            (f.FrameType == RenderTreeFrameType.Markup && f.MarkupContent?.Contains(frase) == true));

    // Il layout ha @key sul percorso: al cambio di rotta la pagina è un'istanza nuova, e la conferma
    // scritta dalla vecchia deve arrivare a quella nuova passando dal NavigationManager condiviso.
    [Fact]
    public void La_conferma_di_una_creazione_arriva_alla_pagina_nuova()
    {
        var navigazione = new NavigatoreFinto();
        var vecchia = new PaginaProva(navigazione);
        var nuova = new PaginaProva(navigazione);

        vecchia.EsciCon($"notes/{Guid.NewGuid()}", "Salvata.");

        Assert.Equal("Salvata.", nuova.Ritira());
        Assert.Null(nuova.Ritira());
    }

    // La conferma vale per l'indirizzo dove si è atterrati: su un'altra pagina non deve comparire, e una
    // volta ignorata non deve riaffiorare tornando lì.
    [Fact]
    public void Una_conferma_non_compare_su_un_altra_pagina()
    {
        var navigazione = new NavigatoreFinto();
        var vecchia = new PaginaProva(navigazione);
        var nuova = new PaginaProva(navigazione);
        var destinazione = $"notes/{Guid.NewGuid()}";

        vecchia.EsciCon(destinazione, "Salvata.");
        navigazione.NavigateTo("collections");

        Assert.Null(nuova.Ritira());

        navigazione.NavigateTo(destinazione);

        Assert.Null(nuova.Ritira());
    }

    // Il pulsante Salva si preme col mouse: se il mousedown togliesse il fuoco dal campo, il riquadro
    // dell'errore potrebbe sparire, il pulsante spostarsi sotto il puntatore e il clic andare perso.
    [Theory]
    [InlineData(typeof(NoteEdit))]
    [InlineData(typeof(ItemEdit))]
    [InlineData(typeof(CollectionEdit))]
    public void Premere_Salva_non_toglie_il_fuoco_dal_campo(Type tipo)
    {
        var pagina = (PaginaEditor)Activator.CreateInstance(tipo)!;
        Imposta(pagina, "caricato", true);
        if (tipo == typeof(ItemEdit))
        {
            Imposta(pagina, "collezione", new Collection());
            Imposta(pagina, "campi", new List<CampoDefinizione> { new() { Key = "autore", Label = "Autore", Type = "text" } });
        }

        var attributi = AttributiDelPulsantePrimario(Rendi(pagina));

        var fermaFuoco = attributi.FirstOrDefault(a => a.AttributeName == "__internal_preventDefault_onmousedown");
        Assert.True(fermaFuoco.AttributeName is not null, "il pulsante «Salva» deve fermare il mousedown");
        Assert.Equal(true, fermaFuoco.AttributeValue);
    }

    private static NoteEdit NotaEsistente(string titolo, string corpo)
    {
        var mioId = Guid.NewGuid();
        var pagina = new NoteEdit();
        Imposta(pagina, "Id", Guid.NewGuid());
        Imposta(pagina, "caricato", true);
        Imposta(pagina, "mioId", mioId);
        Imposta(pagina, "nota", new Note { OwnerId = mioId, Title = "Titolo", Body = "Testo" });
        Imposta(pagina, "titolo", titolo);
        Imposta(pagina, "corpo", corpo);
        Imposta(pagina, "Spazi", new SpaceStateService(null!, null!));
        return pagina;
    }

    // Svuotare titolo e testo di una nota esistente la lascerebbe senza niente da leggere: il pulsante
    // si spegne e la pagina dice cosa serve, invece di tacere.
    [Fact]
    public void Una_nota_svuotata_chiede_titolo_o_testo()
    {
        var frames = Rendi(NotaEsistente("", ""));

        Assert.True(Disabilitato(AttributiDelPulsantePrimario(frames)), "«Salva» deve essere spento");
        Assert.True(HaTesto(frames, FraseNotaVuota), "la pagina deve dire cosa scrivere per poter salvare");
    }

    [Fact]
    public void Una_nota_modificata_si_puo_salvare()
    {
        var frames = Rendi(NotaEsistente("Altro", ""));

        Assert.False(Disabilitato(AttributiDelPulsantePrimario(frames)), "«Salva» deve essere acceso");
        Assert.False(HaTesto(frames, FraseNotaVuota), "la frase non serve con un titolo scritto");
    }

    // Un ridisegno della pagina rilancia OnParametersSetAsync con gli stessi parametri: non deve
    // cancellare ciò che l'utente sta scrivendo nella recensione.
    [Fact]
    public async Task Un_ridisegno_della_pagina_non_cancella_la_bozza_della_recensione()
    {
        var recensioni = new RecensioniElemento();
        Imposta(recensioni, "ElementoId", Guid.NewGuid());

        var metodo = typeof(RecensioniElemento).GetMethod("OnParametersSetAsync", BindingFlags.Instance | BindingFlags.NonPublic);
        Assert.NotNull(metodo);

        await (Task)metodo.Invoke(recensioni, [])!;
        Imposta(recensioni, "mioCommento", "bozza");
        await (Task)metodo.Invoke(recensioni, [])!;

        Assert.Equal("bozza", Leggi(recensioni, "mioCommento"));
    }
}
