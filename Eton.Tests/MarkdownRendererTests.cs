using System.Text.RegularExpressions;
using Eton.Services;

namespace Eton.Tests;

public class MarkdownRendererTests
{
    private readonly MarkdownRenderer _rendi = new();

    // ---------- formattazione ----------

    [Fact]
    public void Il_grassetto_diventa_strong()
        => Assert.Contains("<strong>ciao</strong>", _rendi.InHtml("**ciao**"));

    [Fact]
    public void Le_checklist_diventano_caselle()
    {
        var html = _rendi.InHtml("- [x] fatto\n- [ ] da fare");
        Assert.Contains("type=\"checkbox\"", html);
        Assert.Contains("checked", html);
    }

    [Fact]
    public void Un_link_normale_resta_cliccabile()
        => Assert.Contains("href=\"https://esempio.it/\"", _rendi.InHtml("[qui](https://esempio.it/)"));

    [Fact]
    public void Il_testo_vuoto_non_produce_html()
    {
        Assert.Equal("", _rendi.InHtml(null));
        Assert.Equal("", _rendi.InHtml("   "));
    }

    [Fact]
    public void Il_testo_semplice_perde_la_formattazione()
        => Assert.DoesNotContain("**", _rendi.InTestoSemplice("un **titolo** e del testo"));

    [Fact]
    public void Il_testo_semplice_perde_i_segni_delle_caselle()
    {
        var semplice = _rendi.InTestoSemplice("- [ ] prima\n- [x] seconda");
        Assert.DoesNotContain("[", semplice);
        Assert.Contains("prima", semplice);
        Assert.Contains("seconda", semplice);
    }

    [Fact]
    public void Il_testo_semplice_tiene_le_parentesi_in_mezzo_alla_riga()
        => Assert.Equal("testo con [x] in mezzo", _rendi.InTestoSemplice("testo con [x] in mezzo").Trim());

    // ---------- sicurezza: HTML grezzo ----------
    // Queste sono le prove che contano: in uno spazio condiviso la nota la scrive qualcun altro.

    [Fact]
    public void Lo_script_grezzo_non_sopravvive()
    {
        var html = _rendi.InHtml("<script>alert(1)</script>");
        Assert.DoesNotContain("<script>", html);
    }

    [Fact]
    public void Un_gestore_di_evento_in_html_grezzo_non_sopravvive()
    {
        var html = _rendi.InHtml("<img src=x onerror=alert(1)>");

        // DisableHtml non cancella il tag: lo riscrive come testo, con < e > sostituiti dalle
        // rispettive entità. La parola "onerror" resta quindi leggibile a schermo, ed è innocua
        // precisamente perché non esiste alcun elemento <img> a cui possa agganciarsi.
        // L'asserzione va fatta sul TAG, non sulla parola: cercare "onerror" verificherebbe una
        // proprietà che non serve a nessuno e che il rendering corretto non garantisce.
        Assert.DoesNotContain("<img", html);
        Assert.Contains("&lt;img", html);
    }

    // ---------- sicurezza: URL ----------

    [Theory]
    [InlineData("javascript:alert(1)")]
    [InlineData("JaVaScRiPt:alert(1)")]
    [InlineData("  javascript:alert(1)")]
    [InlineData("java\tscript:alert(1)")]
    [InlineData("java\nscript:alert(1)")]
    [InlineData("data:text/html;base64,PHNjcmlwdD4=")]
    [InlineData("vbscript:msgbox(1)")]
    public void Uno_schema_pericoloso_viene_respinto(string url)
        => Assert.False(MarkdownRenderer.UrlAmmessa(url));

    [Theory]
    [InlineData("https://esempio.it")]
    [InlineData("http://esempio.it/pagina?x=1")]
    [InlineData("mailto:tizio@esempio.it")]
    [InlineData("/pagina/interna")]
    [InlineData("pagina-relativa.html")]
    [InlineData("#ancora")]
    [InlineData("pagina/a:b")]        // i due punti dopo uno / non sono uno schema
    public void Un_indirizzo_legittimo_passa(string url)
        => Assert.True(MarkdownRenderer.UrlAmmessa(url));

    [Fact]
    public void Un_link_javascript_viene_neutralizzato_ma_il_testo_resta()
    {
        var html = _rendi.InHtml("[premi qui](javascript:alert(1))");
        Assert.DoesNotContain("javascript", html);
        Assert.Contains("premi qui", html);
    }

    [Fact]
    public void Anche_un_immagine_con_schema_pericoloso_viene_neutralizzata()
    {
        var html = _rendi.InHtml("![x](javascript:alert(1))");
        Assert.DoesNotContain("javascript", html);
    }

    [Fact]
    public void Il_link_automatico_di_un_indirizzo_scritto_nudo_resta_sicuro()
    {
        var html = _rendi.InHtml("scrivimi su https://esempio.it e poi vediamo");
        Assert.Contains("href=\"https://esempio.it\"", html);
    }

    // La sintassi <schema:...> di CommonMark produce un AutolinkInline, che è un tipo di nodo
    // DIVERSO da LinkInline. La prima versione della bonifica camminava solo sui LinkInline e
    // lasciava passare questo caso intatto: era una XSS vera, trovata in revisione. Il test resta
    // qui perché la differenza fra i due tipi di nodo non si vede leggendo il codice.
    [Fact]
    public void Un_autolink_fra_parentesi_angolari_con_schema_pericoloso_viene_neutralizzato()
    {
        var html = _rendi.InHtml("<javascript:alert(document.cookie)>");

        // Il testo resta leggibile: ciò che si vieta è il collegamento, non la scritta.
        Assert.DoesNotContain("<a", html);
        Assert.DoesNotContain("href", html);
        Assert.Contains("javascript:alert(document.cookie)", html);
    }

    [Theory]
    [InlineData("[premi **qui**](javascript:alert(1))")]
    [InlineData("[premi **qui**](#sezione)")]
    [InlineData("[premi **qui**]( #sezione )")]
    public void Un_link_neutralizzato_diventa_testo_semplice(string markdown)
    {
        var html = _rendi.InHtml(markdown);

        Assert.DoesNotContain("<a", html);
        Assert.DoesNotContain("href", html);
        Assert.Contains("premi <strong>qui</strong>", html);
    }

    [Fact]
    public void Un_immagine_neutralizzata_lascia_solo_il_testo_alternativo()
    {
        var html = _rendi.InHtml("![foto](javascript:alert(1))");

        Assert.DoesNotContain("<img", html);
        Assert.Contains("foto", html);
    }

    [Fact]
    public void Un_immagine_neutralizzata_dentro_un_link_valido_non_rompe_il_link()
    {
        var html = _rendi.InHtml("[![foto](javascript:alert(1))](https://esempio.it)");

        Assert.DoesNotContain("<img", html);
        Assert.Contains("href=\"https://esempio.it\"", html);
        Assert.Contains("foto", html);
    }

    [Fact]
    public void Un_autolink_fra_parentesi_angolari_legittimo_resta_cliccabile()
    {
        var html = _rendi.InHtml("<https://esempio.it/pagina>");
        Assert.Contains("href=\"https://esempio.it/pagina\"", html);
    }

    // ---------- robustezza ----------
    // Markdig lancia oltre un certo annidamento. L'estratto si calcola dentro il @foreach
    // dell'elenco note, quindi un'eccezione qui non romperebbe una nota: romperebbe la pagina di
    // chiunque stia in quello spazio.

    [Fact]
    public void Un_annidamento_assurdo_non_fa_esplodere_il_rendering()
    {
        var mostro = new string('>', 500) + " testo";

        var html = _rendi.InHtml(mostro);
        var semplice = _rendi.InTestoSemplice(mostro);

        Assert.NotNull(html);
        Assert.NotNull(semplice);
        // Qualunque cosa esca, non deve contenere marcatura attiva non prevista.
        Assert.DoesNotContain("<script", html);
    }

    [Fact]
    public void Anche_una_nota_enorme_non_fa_esplodere_il_rendering()
    {
        var enorme = string.Join("\n\n", Enumerable.Repeat("Paragrafo con **grassetto** e [link](https://esempio.it).", 2000));
        Assert.NotEmpty(_rendi.InHtml(enorme));
    }

    // ---------- caselle ----------
    // La posizione di una casella è l'indice del suo '[' nel Markdown: spuntarla cambia solo il carattere dopo.

    [Theory]
    [InlineData("- [ ] pane", 2, true, "- [x] pane")]
    [InlineData("- [x] pane", 2, false, "- [ ] pane")]
    [InlineData("- [X] pane", 2, false, "- [ ] pane")]
    [InlineData("- [ ] pane\r\n- [ ] latte\r\n", 14, true, "- [ ] pane\r\n- [x] latte\r\n")]
    public void Spuntare_cambia_solo_il_segno_di_quella_casella(string testo, int posizione, bool spuntata, string atteso)
        => Assert.Equal(atteso, _rendi.Spunta(testo, posizione, spuntata));

    [Fact]
    public void Con_due_righe_uguali_cambia_solo_quella_toccata()
    {
        const string testo = "- [ ] pane\n- [ ] pane";

        Assert.Equal("- [x] pane\n- [ ] pane", _rendi.Spunta(testo, 2, true));
        Assert.Equal("- [ ] pane\n- [x] pane", _rendi.Spunta(testo, 13, true));
    }

    [Theory]
    [InlineData("```\n- [ ] pane\n```\n\n- [ ] pane")]
    [InlineData("Esempio:\n\n    - [ ] pane\n\n- [ ] pane")]
    public void Una_casella_in_un_blocco_di_codice_non_si_spunta(string testo)
    {
        var nelCodice = testo.IndexOf('[');
        var vera = testo.LastIndexOf('[');

        Assert.Null(_rendi.Spunta(testo, nelCodice, true));
        Assert.Equal(testo.Remove(vera + 1, 1).Insert(vera + 1, "x"), _rendi.Spunta(testo, vera, true));
    }

    [Fact]
    public void Ogni_casella_di_una_nota_mista_si_spunta_al_suo_posto()
    {
        var testo = string.Join("\n",
            "# Spesa 🛒 di **sabato**",
            "",
            "Vedi [il volantino](https://esempio.it/volantino) 😀 prima.",
            "",
            "- [ ] **pane** e [latte](https://esempio.it/latte)",
            "- [x] uova 🥚",
            "  - [ ] annidata 🧀 con **grassetto**",
            "\t- [ ] rientrata con tab",
            "",
            "1. [ ] primo",
            "2. [X] [secondo](https://esempio.it/secondo)",
            "",
            "> - [ ] citata",
            "> - [x] citata spuntata",
            "",
            "```",
            "- [ ] solo codice",
            "```",
            "",
            "- [ ] ultima");

        var posizioni = Regex.Matches(_rendi.InHtml(testo, caselleAttive: true), "data-casella=\"(\\d+)\"")
            .Select(m => int.Parse(m.Groups[1].Value))
            .ToList();

        Assert.Equal(9, posizioni.Count);
        Assert.Equal(9, posizioni.Distinct().Count());
        Assert.All(posizioni, posizione =>
        {
            Assert.Equal('[', testo[posizione]);

            var nuovo = _rendi.Spunta(testo, posizione, testo[posizione + 1] == ' ');

            Assert.NotNull(nuovo);
            Assert.Equal(testo.Length, nuovo.Length);
            Assert.Equal(posizione + 1, Assert.Single(Enumerable.Range(0, testo.Length), i => nuovo[i] != testo[i]));
        });
    }

    [Theory]
    [InlineData("- [x] pane", -1, false)]
    [InlineData("- [x] pane", 10, false)]    // la fine del testo
    [InlineData("- [x] pane", 1000, false)]
    [InlineData("- [x] pane", 7, false)]     // a metà di una parola
    [InlineData("- [x] pane", 3, false)]     // dentro la casella, non sul '['
    [InlineData("- [x] pane", 2, true)]      // già spuntata
    [InlineData("- [ ] pane", 2, false)]     // già vuota
    [InlineData(null, 2, true)]
    [InlineData("", 0, true)]
    public void Una_posizione_sbagliata_o_uno_stato_gia_vero_non_cambia_niente(string? testo, int posizione, bool spuntata)
        => Assert.Null(_rendi.Spunta(testo, posizione, spuntata));

    [Fact]
    public void Le_caselle_attive_portano_posizione_e_nome()
    {
        var html = _rendi.InHtml("- [ ] **pane** e latte\n- [x] uova\n- [ ] ", caselleAttive: true);

        var caselle = Regex.Matches(html, "<input[^>]*>");
        Assert.Equal(3, caselle.Count);
        Assert.Equal(3, Regex.Matches(html, "<label class=\"casella\">").Count);
        Assert.All(caselle, c => Assert.Contains("type=\"checkbox\"", c.Value));
        Assert.DoesNotContain("disabled", html);

        Assert.Contains("data-casella=\"2\"", caselle[0].Value);
        Assert.Contains("aria-label=\"pane e latte\"", caselle[0].Value);
        Assert.DoesNotContain("checked=\"checked\"", caselle[0].Value);

        Assert.Contains("data-casella=\"25\"", caselle[1].Value);
        Assert.Contains("aria-label=\"uova\"", caselle[1].Value);
        Assert.Contains("checked=\"checked\"", caselle[1].Value);

        Assert.Contains("data-casella=\"36\"", caselle[2].Value);
        Assert.Contains("aria-label=\"Casella\"", caselle[2].Value);
    }

    [Theory]
    [InlineData("- [ ] \"><img src=x onerror=alert(1)>")]
    [InlineData("- [ ] \" onfocus=\"alert(1)")]
    public void Il_nome_di_una_casella_non_puo_uscire_dall_attributo(string markdown)
    {
        Assert.All(new[] { false, true }, attive =>
        {
            var html = _rendi.InHtml(markdown, attive);

            Assert.Contains("type=\"checkbox\"", html);
            Assert.Contains("aria-label=\"", html);
            Assert.DoesNotContain("<img", html);
            Assert.DoesNotContain(" onfocus=\"", html);
        });
    }

    // L'alt è un attributo: un elemento scritto lì dentro lo chiuderebbe alla sua prima virgoletta.
    [Fact]
    public void Una_casella_nel_testo_di_un_immagine_non_diventa_un_elemento()
    {
        var html = _rendi.InHtml("- ![[ ] x](https://esempio.it/a.png)", caselleAttive: true);

        var alt = Regex.Match(html, "alt=\"([^\"]*)\"");
        Assert.True(alt.Success);
        Assert.DoesNotContain("<", alt.Groups[1].Value);
        Assert.DoesNotContain("<input", html);
    }

    [Fact]
    public void Le_caselle_spente_non_portano_la_posizione()
    {
        var html = _rendi.InHtml("- [x] **fatto**\n- [ ] da fare");

        var caselle = Regex.Matches(html, "<input[^>]*>");
        Assert.Equal(2, caselle.Count);
        Assert.All(caselle, c =>
        {
            Assert.Contains("type=\"checkbox\"", c.Value);
            Assert.Contains("disabled=\"disabled\"", c.Value);
        });
        Assert.DoesNotContain("data-casella", html);

        Assert.Contains("aria-label=\"fatto\"", caselle[0].Value);
        Assert.Contains("checked=\"checked\"", caselle[0].Value);
        Assert.Contains("aria-label=\"da fare\"", caselle[1].Value);
        Assert.DoesNotContain("checked=\"checked\"", caselle[1].Value);
    }

    // Attiva e spenta devono occupare lo stesso spazio, se no la lista si sposta quando un conflitto
    // spegne le caselle.
    [Fact]
    public void Una_casella_spenta_ha_la_stessa_struttura_di_una_attiva()
    {
        const string testo = "- [x] **fatto**\n- [ ] da fare";

        var spente = _rendi.InHtml(testo);
        var attive = _rendi.InHtml(testo, caselleAttive: true);

        Assert.Equal(2, Regex.Matches(spente, "<span class=\"casella\"><input").Count);
        Assert.DoesNotContain("<label", spente);

        Assert.Equal(2, Regex.Matches(attive, "<label class=\"casella\"><input").Count);
        Assert.DoesNotContain("<span class=\"casella\">", attive);
    }

    // Nella colonna di sinistra sta solo la casella che apre la voce: un'altra, spostata lì, finirebbe
    // accanto alla parola sbagliata.
    [Theory]
    [InlineData("- sì [ ] no [ ]", new[] { "casella in-riga", "casella in-riga" })]
    [InlineData("- [ ] uno [ ] due", new[] { "casella", "casella in-riga" })]
    [InlineData("- uno\n\n  [ ] due", new[] { "casella in-riga" })]    // apre il secondo paragrafo, non la voce
    [InlineData("- | cosa | preso |\n  |---|---|\n  | pane | [ ] |\n  | latte | [ ] |", new[] { "casella in-riga", "casella in-riga" })]    // apre la cella di una tabella, non la voce
    [InlineData("- # [ ] titolo", new[] { "casella in-riga" })]    // apre un titolo dentro la voce, non la voce
    public void Una_casella_a_meta_riga_resta_al_suo_posto(string markdown, string[] attese)
    {
        Assert.Equal(attese, ClassiDelleCaselle(markdown, caselleAttive: false));
        Assert.Equal(attese, ClassiDelleCaselle(markdown, caselleAttive: true));
    }

    [Theory]
    [InlineData("- [ ] uno\n\n- [ ] due", new[] { "casella", "casella" })]
    [InlineData("- **[ ] fatto**", new[] { "casella" })]
    [InlineData("- [ ] madre\n  - [ ] figlia", new[] { "casella", "casella" })]
    public void La_casella_che_apre_la_voce_sta_in_colonna(string markdown, string[] attese)
    {
        Assert.Equal(attese, ClassiDelleCaselle(markdown, caselleAttive: false));
        Assert.Equal(attese, ClassiDelleCaselle(markdown, caselleAttive: true));
    }

    private IEnumerable<string> ClassiDelleCaselle(string markdown, bool caselleAttive) =>
        Regex.Matches(_rendi.InHtml(markdown, caselleAttive: caselleAttive), "<(?:label|span) class=\"(casella[^\"]*)\">")
            .Select(m => m.Groups[1].Value);

    // Chi scrive la nota può mettere migliaia di caselle su una riga, annidate o no: nomi che si contengono
    // l'un l'altro bloccherebbero la scheda di chi la apre.
    [Theory]
    [InlineData("- [ ] uno [ ] due")]
    [InlineData("- [ ] uno **[ ] due**")]
    public void Il_nome_di_una_casella_si_ferma_alla_successiva(string markdown)
    {
        var html = _rendi.InHtml(markdown, caselleAttive: true);

        var nomi = Regex.Matches(html, "aria-label=\"([^\"]*)\"").Select(m => m.Groups[1].Value);

        Assert.Equal(new[] { "uno", "due" }, nomi);
    }

    [Fact]
    public void Il_nome_di_una_casella_ha_un_limite()
    {
        var html = _rendi.InHtml("- [ ] " + new string('a', 5000));

        Assert.Equal(200, Regex.Match(html, "aria-label=\"([^\"]*)\"").Groups[1].Value.Length);
    }

    // In uno spazio condiviso la nota la scrive un altro, e una classe dell'app può coprire lo schermo.
    [Theory]
    [InlineData("```csharp\ntesto\n```")]
    [InlineData("```x&#32;velo-pannello&#32;aperto\ntesto\n```")]    // l'entità diventa uno spazio: più classi
    [InlineData("```x&#9;velo-pannello\ntesto\n```")]
    [InlineData("~~~x&#32;velo-pannello\ntesto\n~~~")]
    [InlineData("> ```x&#32;velo-pannello\n> testo\n> ```")]
    [InlineData("- ```x&#32;velo-pannello\n  testo\n  ```")]
    public void La_riga_d_apertura_di_un_blocco_di_codice_non_mette_attributi(string markdown)
    {
        var html = _rendi.InHtml(markdown);

        Assert.Contains("<pre><code>", html);
        Assert.DoesNotContain("class=", html);
    }

    [Theory]
    [InlineData("# titolo {.velo-pannello .aperto}")]
    [InlineData("testo {#id .velo-pannello}")]
    [InlineData("[a](https://esempio.it){.velo-pannello}")]
    [InlineData("::: velo-pannello\ntesto\n:::")]
    public void Gli_attributi_scritti_fra_graffe_restano_testo(string markdown)
    {
        var html = _rendi.InHtml(markdown);

        Assert.Contains("velo-pannello", html);
        Assert.DoesNotContain("class=", html);
        Assert.DoesNotContain(" id=", html);
    }
}
