// BL0006: RenderTreeFrame è un tipo «riservato al framework» per i componenti, ma qui serve proprio a
// leggere ciò che la pagina emette: è l'unico modo di fissare il meccanismo senza un browser.
#pragma warning disable BL0006

using System.Reflection;
using System.Runtime.CompilerServices;
using Eton.Models;
using Eton.Pages;
using Eton.Services;
using Eton.Shared;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.RenderTree;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.JSInterop;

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
    private static List<List<RenderTreeFrame>> AttributiDegliElementi(List<RenderTreeFrame> frames, string nome)
    {
        var risultato = new List<List<RenderTreeFrame>>();
        for (var i = 0; i < frames.Count; i++)
        {
            if (frames[i].FrameType != RenderTreeFrameType.Element || frames[i].ElementName != nome) continue;

            var attributi = new List<RenderTreeFrame>();
            for (var j = i + 1; j < frames.Count && frames[j].FrameType == RenderTreeFrameType.Attribute; j++)
                attributi.Add(frames[j]);
            risultato.Add(attributi);
        }
        return risultato;
    }

    private static bool HaClasse(List<RenderTreeFrame> attributi, string classe)
        => attributi.Any(a => a.AttributeName == "class" && Equals(a.AttributeValue, classe));

    private static bool FermaIlMousedown(List<RenderTreeFrame> attributi)
        => attributi.Any(a => a.AttributeName == "__internal_preventDefault_onmousedown" && Equals(a.AttributeValue, true));

    private static List<RenderTreeFrame> AttributiDelPulsantePrimario(List<RenderTreeFrame> frames)
    {
        var trovato = AttributiDegliElementi(frames, "button").FirstOrDefault(a => HaClasse(a, "btn primario"));
        Assert.True(trovato is not null, "la pagina deve rendere il pulsante «btn primario»");
        return trovato!;
    }

    private static ItemEdit ItemEditCaricato()
    {
        var pagina = new ItemEdit();
        Imposta(pagina, "caricato", true);
        Imposta(pagina, "collezione", new Collection());
        Imposta(pagina, "campi", new List<CampoDefinizione> { new() { Key = "autore", Label = "Autore", Type = "text" } });
        return pagina;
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
        var pagina = tipo == typeof(ItemEdit) ? ItemEditCaricato() : (PaginaEditor)Activator.CreateInstance(tipo)!;
        Imposta(pagina, "caricato", true);

        Assert.True(FermaIlMousedown(AttributiDelPulsantePrimario(Rendi(pagina))), "il pulsante «Salva» deve fermare il mousedown");
    }

    // Stesso motivo di «Salva»: «Chiudi» è l'altro pulsante che si preme col mouse, e il mousedown che
    // toglie il fuoco al campo fa scattare i controlli di uscita prima del clic.
    [Fact]
    public void Premere_Chiudi_nell_elemento_non_toglie_il_fuoco_dal_campo()
    {
        var frames = Rendi(ItemEditCaricato());

        var chiudi = AttributiDegliElementi(frames, "a").FirstOrDefault(a => HaClasse(a, "btn"));

        Assert.NotNull(chiudi);
        Assert.True(FermaIlMousedown(chiudi), "il link «Chiudi» deve fermare il mousedown");
    }

    [Fact]
    public void Premere_Salva_recensione_non_toglie_il_fuoco_dal_campo()
    {
        var recensioni = new RecensioniElemento();
        Imposta(recensioni, "caricato", true);

        var frames = Rendi(recensioni);

        // Il primo pulsante emesso è «Salva recensione»: VotoInput è un componente figlio e qui non emette frame.
        var salva = AttributiDegliElementi(frames, "button").FirstOrDefault(a => HaClasse(a, "btn") && a.Any(x => x.AttributeName == "onclick"));

        Assert.NotNull(salva);
        Assert.True(FermaIlMousedown(salva), "il pulsante «Salva recensione» deve fermare il mousedown");
    }

    // Il fuoco si tiene solo dove i pulsanti della scheda stanno sotto un campo che lo ha: lo decide
    // chi la usa, perciò senza il parametro nessun pulsante ferma il mousedown.
    [Fact]
    public void La_scheda_di_conflitto_tiene_il_fuoco_solo_dove_serve()
    {
        var scheda = new SchedaConflitto();
        Imposta(scheda, "Premessa", "Mentre modificavi, qualcosa è cambiato.");
        Imposta(scheda, "SovrascriviAbilitato", true);

        var senza = AttributiDegliElementi(Rendi(scheda), "button");
        Assert.Equal(2, senza.Count);
        Assert.All(senza, a => Assert.False(FermaIlMousedown(a), "senza TieniFuoco il mousedown non si ferma"));

        Imposta(scheda, "TieniFuoco", true);

        var con = AttributiDegliElementi(Rendi(scheda), "button");
        Assert.Equal(2, con.Count);
        Assert.All(con, a => Assert.True(FermaIlMousedown(a), "con TieniFuoco il mousedown si ferma"));
    }

    [Fact]
    public void L_elemento_in_conflitto_chiede_di_tenere_il_fuoco()
    {
        var pagina = ItemEditCaricato();
        Imposta(pagina, "conflitto", new CollectionItem());

        var frames = Rendi(pagina);

        Assert.Contains(frames, f => f.FrameType == RenderTreeFrameType.Attribute
            && f.AttributeName == "TieniFuoco" && Equals(f.AttributeValue, true));
    }

    private static NoteEdit NotaEsistente(string titolo, string corpo, string corpoSalvato = "Testo")
    {
        var mioId = Guid.NewGuid();
        var pagina = new NoteEdit();
        Imposta(pagina, "Id", Guid.NewGuid());
        Imposta(pagina, "caricato", true);
        Imposta(pagina, "mioId", mioId);
        Imposta(pagina, "nota", new Note { OwnerId = mioId, Title = "Titolo", Body = corpoSalvato });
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

    // Dopo una spunta non riuscita il testo è com'era, quindi niente risulta cambiato: dire che non c'è
    // niente da salvare contraddirebbe il messaggio d'errore appena sopra.
    [Fact]
    public void Dopo_una_spunta_fallita_non_dice_che_non_c_e_niente_da_salvare()
    {
        const string frase = "Non c'è niente da salvare: non hai ancora cambiato niente.";
        var pagina = NotaEsistente("Titolo", "Testo");
        Assert.True(HaTesto(Rendi(pagina), frase), "senza errore la nota non cambiata deve dirlo");

        Imposta(pagina, "errore", "Non è stato possibile salvare la spunta.");

        Assert.False(HaTesto(Rendi(pagina), frase), "con un errore a schermo la frase non deve comparire");
    }

    // La casella sta alla posizione 2 e la nota è in anteprima, l'unica scheda dove si tocca.
    private static NoteEdit NotaConCasella(string corpo = "- [ ] pane")
    {
        var pagina = NotaEsistente("Titolo", corpo, corpoSalvato: corpo);
        Imposta(pagina, "Markdown", new MarkdownRenderer());
        Imposta(pagina, "anteprima", true);
        return pagina;
    }

    private static Task<bool> SpuntaCasella(NoteEdit pagina, int posizione, bool spuntata)
    {
        var metodo = typeof(NoteEdit).GetMethod("SpuntaCasella", Tutti);
        Assert.NotNull(metodo);
        return (Task<bool>)metodo.Invoke(pagina, [posizione, spuntata])!;
    }

    // Repository resta null, quindi il salvataggio lancia come farebbe senza rete.
    [Fact]
    public async Task Una_casella_non_salvata_resta_com_era()
    {
        var pagina = NotaConCasella();

        Assert.False(await SpuntaCasella(pagina, 2, true));
        Assert.Equal("- [ ] pane", Leggi(pagina, "corpo"));
        Assert.Contains("rimasta com'era", (string?)Leggi(pagina, "errore"));
        Assert.Equal(false, Leggi(pagina, "occupato"));
    }

    [Fact]
    public async Task In_una_nota_nuova_la_spunta_cambia_il_testo()
    {
        var pagina = NotaConCasella();
        Imposta(pagina, "Id", null);
        Imposta(pagina, "nota", null);

        Assert.True(await SpuntaCasella(pagina, 2, true));
        Assert.Equal("- [x] pane", Leggi(pagina, "corpo"));
        Assert.Null(Leggi(pagina, "errore"));
    }

    // 'errore' nullo: il rifiuto arriva prima di tentare il salvataggio, non da un salvataggio fallito.
    [Fact]
    public async Task Con_un_conflitto_aperto_le_caselle_non_rispondono()
    {
        var pagina = NotaConCasella();
        Imposta(pagina, "conflitto", new Note());

        Assert.False(await SpuntaCasella(pagina, 2, true));
        Assert.Equal("- [ ] pane", Leggi(pagina, "corpo"));
        Assert.Null(Leggi(pagina, "errore"));
    }

    // GetClientAsync resta fermo su _initLock finché il test non chiama Release(); poi _auth è null e il
    // salvataggio lancia, come senza rete.
    private static SemaphoreSlim SalvataggioInSospeso(NoteEdit pagina)
    {
        var semaforo = new SemaphoreSlim(0, 1);
        var servizio = (SupabaseService)RuntimeHelpers.GetUninitializedObject(typeof(SupabaseService));
        Imposta(servizio, "_initLock", semaforo);
        Imposta(pagina, "Repository", new NoteRepository(servizio));
        return semaforo;
    }

    [Fact]
    public async Task Una_spunta_in_corso_e_una_modifica_non_salvata()
    {
        var pagina = NotaConCasella();
        var semaforo = SalvataggioInSospeso(pagina);

        var spunta = SpuntaCasella(pagina, 2, true);
        Assert.Equal(true, Leggi(pagina, "Cambiata"));

        semaforo.Release();
        Assert.False(await spunta);
        Assert.Equal(false, Leggi(pagina, "Cambiata"));
    }

    [Fact]
    public async Task Dopo_una_spunta_non_riuscita_quella_in_fila_non_parte()
    {
        const string corpo = "- [ ] pane\n- [ ] latte";
        var pagina = NotaConCasella(corpo);
        var semaforo = SalvataggioInSospeso(pagina);

        var prima = SpuntaCasella(pagina, 2, true);
        var seconda = SpuntaCasella(pagina, 13, true);
        Assert.False(seconda.IsCompleted, "la seconda spunta deve aspettare il suo turno, non andare persa");

        // Una spunta che partisse da qui in poi lancerebbe.
        Imposta(pagina, "Markdown", null);
        semaforo.Release();

        Assert.False(await prima);
        Assert.False(await seconda);
        Assert.Contains("rimasta com'era", (string?)Leggi(pagina, "errore"));
        Assert.Equal(corpo, Leggi(pagina, "corpo"));
    }

    // Il minimo per far credere alla pagina che il modulo dell'editor sia collegato.
    private sealed class CollegamentoFinto : IJSObjectReference
    {
        public ValueTask<TValue> InvokeAsync<TValue>(string identifier, object?[]? args) => default;

        public ValueTask<TValue> InvokeAsync<TValue>(string identifier, CancellationToken cancellationToken, object?[]? args) => default;

        public ValueTask DisposeAsync() => default;
    }

    [Fact]
    public void Le_caselle_si_accendono_solo_se_l_editor_e_collegato()
    {
        var pagina = NotaConCasella();
        object? Accese() => AttributoDelComponente(Rendi(pagina), typeof(MarkdownView), "CaselleAttive")?.AttributeValue;

        Assert.Equal(false, Accese());

        Imposta(pagina, "istanza", new CollegamentoFinto());
        Assert.Equal(true, Accese());

        Imposta(pagina, "conflitto", new Note());
        Assert.Equal(false, Accese());
    }

    private static ItemEdit ElementoEsistente()
    {
        var mioId = Guid.NewGuid();
        var pagina = ItemEditCaricato();
        Imposta(pagina, "ItemId", Guid.NewGuid());
        Imposta(pagina, "mioId", mioId);
        Imposta(pagina, "elemento", new CollectionItem { AddedBy = mioId, Name = "Titolo" });
        Imposta(pagina, "nome", "Titolo");
        Imposta(pagina, "Spazi", new SpaceStateService(null!, null!));
        return pagina;
    }

    // L'attributo di un componente figlio, dai frame Attribute che seguono il suo frame; null se manca.
    private static RenderTreeFrame? AttributoDelComponente(List<RenderTreeFrame> frames, Type componente, string nome)
    {
        var inizio = frames.FindIndex(f => f.FrameType == RenderTreeFrameType.Component && f.ComponentType == componente);
        if (inizio < 0) return null;
        for (var j = inizio + 1; j < frames.Count && frames[j].FrameType == RenderTreeFrameType.Attribute; j++)
            if (frames[j].AttributeName == nome) return frames[j];
        return null;
    }

    private static void SegnaPersa(ItemEdit pagina, string frase)
    {
        var metodo = typeof(ItemEdit).GetMethod("SegnaPersa", Tutti);
        Assert.NotNull(metodo);
        metodo.Invoke(pagina, [frase]);
    }

    private const string FraseElementoSparito = "Questo elemento non c'è più: l'ha eliminato qualcuno.";

    [Theory]
    [InlineData(0, "Non si può annullare.")]
    [InlineData(1, "Eliminando l'elemento sparisce anche la sua recensione. Non si può annullare.")]
    [InlineData(3, "Eliminando l'elemento spariscono anche le sue 3 recensioni. Non si può annullare.")]
    [InlineData(null, "Se qualcuno ha recensito l'elemento, spariscono anche le recensioni. Non si può annullare.")]
    public void Eliminare_un_elemento_dice_che_spariscono_le_recensioni_solo_se_ci_sono(int? quante, string attesa)
    {
        var pagina = ElementoEsistente();
        Imposta(pagina, "quanteRecensioni", quante);

        var frames = Rendi(pagina);

        Assert.Equal(attesa, AttributoDelComponente(frames, typeof(ConfermaAzione), "Perdita")?.AttributeValue);
    }

    [Fact]
    public void Un_elemento_sparito_lascia_un_solo_messaggio()
    {
        var pagina = ElementoEsistente();
        Imposta(pagina, "avviso", "Salvato.");
        Imposta(pagina, "errore", "errore vecchio");
        SegnaPersa(pagina, FraseElementoSparito);

        var frames = Rendi(pagina);

        Assert.True(HaTesto(frames, FraseElementoSparito));
        Assert.False(HaTesto(frames, "Salvato."));
        Assert.False(HaTesto(frames, "errore vecchio"));
        Assert.False(HaTesto(frames, "Non c'è niente da salvare"));
        Assert.Null(AttributoDelComponente(frames, typeof(ConfermaAzione), "OnConferma"));
        Assert.DoesNotContain(AttributiDegliElementi(frames, "button"), a => HaClasse(a, "btn primario"));
        Assert.DoesNotContain(AttributiDegliElementi(frames, "input"), a => HaClasse(a, "titolo-grande"));
        Assert.Equal(true, AttributoDelComponente(frames, typeof(RecensioniElemento), "ElementoSparito")?.AttributeValue);
    }

    [Fact]
    public void Un_elemento_sparito_lascia_copiabile_cio_che_era_scritto()
    {
        var pagina = ElementoEsistente();
        Imposta(pagina, "nome", "Altro");
        SegnaPersa(pagina, FraseElementoSparito);

        var frames = Rendi(pagina);

        var titolo = AttributiDegliElementi(frames, "input").FirstOrDefault(a => HaClasse(a, "titolo-grande"));
        Assert.NotNull(titolo);
        Assert.False(Disabilitato(titolo));
    }

    [Fact]
    public void Con_l_elemento_sparito_la_recensione_non_si_salva()
    {
        var recensioni = new RecensioniElemento();
        Imposta(recensioni, "caricato", true);
        Imposta(recensioni, "mioCommento", "bello");
        Imposta(recensioni, "errore", "vecchio");
        Imposta(recensioni, "ElementoSparito", true);

        var frames = Rendi(recensioni);
        var salva = AttributiDegliElementi(frames, "button").FirstOrDefault(a => a.Any(x => x.AttributeName == "onclick"));

        Assert.NotNull(salva);
        Assert.True(Disabilitato(salva), "con l'elemento sparito «Salva recensione» deve essere spento");
        Assert.False(HaTesto(frames, "vecchio"));

        Imposta(recensioni, "ElementoSparito", false);

        var salvaAcceso = AttributiDegliElementi(Rendi(recensioni), "button").FirstOrDefault(a => a.Any(x => x.AttributeName == "onclick"));
        Assert.NotNull(salvaAcceso);
        Assert.False(Disabilitato(salvaAcceso), "con l'elemento presente «Salva recensione» deve essere acceso");
    }

    [Fact]
    public void Il_conteggio_delle_recensioni_e_ignoto_finche_non_si_legge()
    {
        static RecensioniElemento Caricata()
        {
            var r = new RecensioniElemento();
            Imposta(r, "caricato", true);
            return r;
        }

        Assert.Null(Leggi(new RecensioniElemento(), "Conteggio"));

        var due = Caricata();
        Imposta(due, "recensioni", new List<Review> { new(), new() });
        Assert.Equal(2, Leggi(due, "Conteggio"));

        Imposta(due, "recensioniNonLette", true);
        Assert.Null(Leggi(due, "Conteggio"));

        var altre = Caricata();
        Imposta(altre, "recensioni", new List<Review> { new(), new() });
        Imposta(altre, "altreNonLette", true);
        Assert.Null(Leggi(altre, "Conteggio"));

        var cieca = Caricata();
        Imposta(cieca, "AllaCieca", true);
        Imposta(cieca, "recensori", 4);
        Assert.Equal(4, Leggi(cieca, "Conteggio"));
    }

    [Fact]
    public void Il_titolo_della_collezione_c_e_anche_durante_il_caricamento()
    {
        var pagina = new CollectionDetail();
        string? Titolo() => AttributoDelComponente(Rendi(pagina), typeof(TestataPagina), "Titolo")?.AttributeValue as string;

        Assert.False(string.IsNullOrWhiteSpace(Titolo()));

        Imposta(pagina, "caricato", true);
        Imposta(pagina, "sparita", true);

        Assert.False(string.IsNullOrWhiteSpace(Titolo()));
        Assert.NotEmpty(AttributiDegliElementi(Rendi(new TestataPagina()), "h1"));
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

    // «Allinea tutto» fermo sul passo di una carta: i passi si prendono all'apertura, che qui non avviene.
    private static PannelloAllineaTutto AllineaTuttoSulPasso(Card[] carte, Card carta)
    {
        var dati = new DatiCarte([.. carte], [], [], []);
        var pannello = new PannelloAllineaTutto();
        Imposta(pannello, "Dati", dati);
        Imposta(pannello, "Voci", CalcoliCarte.Elenco(carta.SpaceId, dati));
        Imposta(pannello, "Aperto", true);
        Imposta(pannello, "passi", new List<(Guid Chiave, string Nome, bool Investimento)> { (carta.Id, carta.Name, false) });
        return pannello;
    }

    [Fact]
    public void In_Allinea_tutto_un_saldo_iniziale_futuro_dice_di_saltare_il_passo()
    {
        var madre = new Card
        {
            Id = Guid.NewGuid(), SpaceId = Guid.NewGuid(), Name = "Carta", Kind = TipoCarta.Pagamento,
            OpeningBalanceOn = DateTime.Today.AddDays(-10)
        };
        var salvadanaio = new Card
        {
            Id = Guid.NewGuid(), SpaceId = madre.SpaceId, Name = "Vacanze", Kind = TipoCarta.Risparmio, ParentId = madre.Id,
            OpeningBalanceOn = DateTime.Today.AddDays(10)
        };

        var frames = Rendi(AllineaTuttoSulPasso([madre, salvadanaio], salvadanaio));

        Assert.True(HaTesto(frames, "potrai farlo da quel giorno"));
        Assert.True(HaTesto(frames, "salta questo passo"));
        Assert.False(HaTesto(frames, "scegli quel giorno"));
    }

    [Fact]
    public void In_Allinea_tutto_il_saldo_vero_viene_prima_della_scelta()
    {
        var madre = new Card
        {
            Id = Guid.NewGuid(), SpaceId = Guid.NewGuid(), Name = "Carta", Kind = TipoCarta.Pagamento,
            OpeningBalanceOn = DateTime.Today.AddDays(-10)
        };
        var salvadanaio = new Card
        {
            Id = Guid.NewGuid(), SpaceId = madre.SpaceId, Name = "Vacanze", Kind = TipoCarta.Risparmio, ParentId = madre.Id,
            OpeningBalanceOn = DateTime.Today.AddDays(-10)
        };

        var frames = Rendi(AllineaTuttoSulPasso([madre, salvadanaio], madre));

        var saldoVero = frames.FindIndex(f => HaTesto([f], "Saldo vero"));
        var scelta = frames.FindIndex(f => f.FrameType == RenderTreeFrameType.Component && f.ComponentType == typeof(BancaComprende));
        Assert.True(saldoVero >= 0, "il passo della carta deve rendere il campo «Saldo vero»");
        Assert.True(scelta >= 0, "il passo di una carta con sezioni deve rendere «BancaComprende»");
        Assert.True(saldoVero < scelta, "«Saldo vero» deve venire prima della scelta");
    }
}
