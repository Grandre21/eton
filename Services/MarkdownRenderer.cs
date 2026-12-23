using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using Markdig;
using Markdig.Extensions.TaskLists;
using Markdig.Renderers.Html;
using Markdig.Syntax;
using Markdig.Syntax.Inlines;

namespace Eton.Services;

/// <summary>
/// Rende in HTML il Markdown di una nota. Registrato come singleton: la pipeline si costruisce
/// una volta sola ed è immutabile.
/// <para>
/// È codice di sicurezza, non di presentazione. In uno spazio condiviso il testo lo scrive
/// qualcun altro, quindi ogni nota è potenzialmente ostile. Le difese sono tre e servono
/// tutte: <c>DisableHtml()</c> per l'HTML grezzo, la bonifica delle URL qui sotto per i
/// link — che Markdig genera per conto suo e non controlla in alcun modo — e, sempre lì, la
/// rimozione degli attributi dei blocchi di codice, che l'autore sceglie con la riga d'apertura.
/// </para>
/// </summary>
public sealed class MarkdownRenderer
{
    // Le estensioni sono scelte a mano e NON con UseAdvancedExtensions(): quella scorciatoia
    // include UseMediaLinks(), che trasforma certi link in <iframe>. Su testo scritto da altri
    // significa regalare un iframe a chiunque sappia scrivere un URL di YouTube.
    private static readonly MarkdownPipeline Pipeline = new MarkdownPipelineBuilder()
        .DisableHtml()
        .UseTaskLists()
        .UseAutoLinks()
        .UsePipeTables()
        .UseEmphasisExtras()
        .UseSoftlineBreakAsHardlineBreak()
        // Spunta riscrive il testo alla posizione della casella: deve essere quella vera.
        .UsePreciseSourceLocation()
        .Build();

    // Il testo semplice di una lista da spuntare tiene «[ ]» e «[x]», che nell'estratto sono solo rumore.
    private static readonly Regex SegniCaselle =
        new(@"^\[[ xX]\] ?", RegexOptions.Multiline);

    /// <summary>Il Markdown reso in HTML, già bonificato: il risultato si può inserire con
    /// <c>MarkupString</c> senza ulteriori passaggi. Con <paramref name="caselleAttive"/> le caselle
    /// si possono toccare e portano la posizione da passare a <see cref="Spunta"/>.</summary>
    public string InHtml(string? markdown, bool caselleAttive = false)
    {
        if (string.IsNullOrWhiteSpace(markdown)) return "";

        try
        {
            var documento = Markdown.Parse(markdown, Pipeline);
            Bonifica(documento);

            // Si scorre una copia: nel ciclo si modifica l'albero.
            foreach (var casella in documento.Descendants<TaskList>().ToList())
            {
                // L'escape è una difesa: il nome è l'unico dato dell'utente in questo tag, che finisce
                // nell'HTML così com'è.
                var attributi = $"aria-label=\"{WebUtility.HtmlEncode(Nome(casella))}\""
                    + (casella.Checked ? " checked=\"checked\"" : "");
                var posizione = casella.Span.Start;
                var classe = ApreLaVoce(casella) ? "casella" : "casella in-riga";

                // Attiva e spenta occupano lo stesso spazio: la lista non si sposta quando un conflitto le spegne.
                casella.ReplaceBy(new HtmlInline(caselleAttive && CasellaNelTesto(markdown, posizione)
                    ? $"<label class=\"{classe}\"><input type=\"checkbox\" data-casella=\"{posizione}\" {attributi} /></label>"
                    : $"<span class=\"{classe}\"><input type=\"checkbox\" disabled=\"disabled\" {attributi} /></span>"));
            }

            return documento.ToHtml(Pipeline);
        }
        catch (Exception ex)
        {
            // Markdig ha un tetto di annidamento e lancia quando viene superato: bastano ~130 '>'
            // consecutivi, cioè una catena di citazioni incollata da un'email. Senza questa rete
            // l'eccezione risalirebbe fino al rendering di Blazor, e siccome l'estratto si calcola
            // DENTRO il @foreach dell'elenco, una sola nota malformata romperebbe la pagina di
            // chiunque stia in quello spazio — non solo di chi l'ha scritta.
            Diagnostica.ErroreGestito($"[Markdown] Testo non interpretabile, lo mostro grezzo: {ex.Message}");

            // Il ripiego è sicuro per costruzione: HtmlEncode non può produrre marcatura attiva.
            return $"<p>{WebUtility.HtmlEncode(markdown)}</p>";
        }
    }

    /// <summary>Il testo con la casella che sta in <paramref name="posizione"/> spuntata o no, cambiando
    /// quel solo carattere; null se lì non c'è una casella o è già così.</summary>
    public string? Spunta(string? markdown, int posizione, bool spuntata)
    {
        if (markdown is null) return null;

        try
        {
            // Si riparsa: un «[ ]» in un blocco di codice è testo, non una casella.
            var trovata = Markdown.Parse(markdown, Pipeline).Descendants<TaskList>()
                .Any(casella => casella.Span.Start == posizione);
            if (!trovata || !CasellaNelTesto(markdown, posizione)) return null;
            if ((markdown[posizione + 1] != ' ') == spuntata) return null;

            return string.Concat(markdown.AsSpan(0, posizione + 1), spuntata ? "x" : " ", markdown.AsSpan(posizione + 2));
        }
        catch (Exception ex)
        {
            // Stesso tetto di annidamento di InHtml.
            Diagnostica.ErroreGestito($"[Markdown] Casella non spuntabile, testo non interpretabile: {ex.Message}");
            return null;
        }
    }

    private static bool CasellaNelTesto(string testo, int posizione)
        => posizione >= 0 && posizione <= testo.Length - 3
            && testo.AsSpan(posizione, 3) is "[ ]" or "[x]" or "[X]";

    // Vero se prima della casella non c'è niente nella sua voce, anche quando sta dentro un grassetto o un link.
    // Solo nel primo paragrafo della voce: in una cella di tabella o in un titolo resta al suo posto.
    private static bool ApreLaVoce(TaskList casella)
    {
        for (Inline nodo = casella; nodo.PreviousSibling is null; nodo = nodo.Parent!)
        {
            if (nodo is ContainerInline { ParentBlock: { } blocco })
                return blocco is ParagraphBlock { Parent: ListItemBlock voce } && voce[0] == blocco;
        }

        return false;
    }

    /// <summary>
    /// Neutralizza ogni URL che non si può mettere in un <c>href</c> e toglie gli attributi che
    /// l'autore della nota può scegliere sui blocchi di codice.
    /// <para>
    /// Si interviene sull'albero e non sull'HTML già prodotto: una sostituzione a stringhe sul
    /// risultato finale è una gara a chi conosce più codifiche, e la si perde sempre.
    /// </para>
    /// </summary>
    private static void Bonifica(MarkdownDocument documento)
    {
        // Si scorre una copia: nel ciclo si modifica l'albero.
        foreach (var link in documento.Descendants<LinkInline>().ToList())
        {
            // Il '#' si toglie come un indirizzo vietato: i titoli delle note non hanno id (la
            // pipeline non usa AutoIdentifiers), quindi una sezione dove andare non c'è, e con
            // <base href="/"> un href "#..." porterebbe alla Home.
            if (!UrlAmmessa(link.Url) || link.Url!.TrimStart().StartsWith('#'))
            {
                // Al posto del collegamento resta il suo testo, con la formattazione: chi legge
                // capisce che c'era un link, ma non c'è più un href che porti da qualche parte.
                link.MoveChildrenAfter(link);
                link.Remove();
            }
        }

        // AutolinkInline è un tipo di nodo DIVERSO da LinkInline: lo produce la sintassi
        // <schema:...> di CommonMark. Trattarlo a parte non è pignoleria — senza questo ciclo
        // <javascript:fetch(...)> arriva intatto nell'href, DisableHtml() non lo sfiora (l'ancora
        // la genera Markdig, non l'autore della nota) e il risultato finisce in un MarkupString.
        // Era una XSS vera: in uno spazio condiviso bastava una nota per leggere la sessione
        // Supabase di chiunque cliccasse.
        foreach (var autolink in documento.Descendants<AutolinkInline>().ToList())
        {
            if (!UrlAmmessa(autolink.Url))
            {
                // Qui il testo mostrato È l'URL: resta come testo semplice, che il renderer
                // codifica da sé, senza un'ancora che lo renda cliccabile.
                autolink.ReplaceBy(new LiteralInline(autolink.Url));
            }
        }

        // La riga d'apertura di un blocco di codice finisce in class, e un'entità vi diventa uno spazio:
        // così l'autore della nota sceglie le classi, e una dell'app (il velo dei pannelli) coprirebbe
        // lo schermo di chi la apre. Nessun attributo sopravvive.
        foreach (var blocco in documento.Descendants<FencedCodeBlock>())
        {
            blocco.SetAttributes(new HtmlAttributes());
        }
    }

    private const int LunghezzaNome = 200;

    // Il nome di una casella è il testo che la segue, fino alla casella successiva. La nota la può
    // scrivere un altro membro: fermarsi lì evita che migliaia di caselle, in fila o annidate, abbiano
    // nomi che si contengono l'un l'altro e blocchino la scheda di chi la apre. Il limite di lunghezza
    // serve a chi ascolta il lettore di schermo.
    private static string Nome(TaskList casella)
    {
        // NextSibling e non Parent con SkipWhile: con molte caselle sulla stessa riga sarebbe quadratico.
        IEnumerable<MarkdownObject> Seguito()
        {
            for (var fratello = casella.NextSibling; fratello is not null; fratello = fratello.NextSibling)
            {
                yield return fratello;
                foreach (var discendente in fratello.Descendants()) yield return discendente;
            }
        }

        var testo = new StringBuilder();
        foreach (var pezzo in Seguito().TakeWhile(p => p is not TaskList))
        {
            testo.Append(pezzo switch
            {
                LiteralInline letterale => letterale.Content.ToString(),
                CodeInline codice => codice.Content,
                AutolinkInline autolink => autolink.Url,
                HtmlEntityInline entita => entita.Transcoded.ToString(),
                LineBreakInline => " ",
                _ => "",
            });
        }

        var nome = testo.ToString().Trim();
        if (nome.Length > LunghezzaNome)
        {
            // Come in Pages/Notes.razor: il taglio non cade fra le due metà di una coppia surrogata.
            var fine = char.IsHighSurrogate(nome[LunghezzaNome - 1]) ? LunghezzaNome - 1 : LunghezzaNome;
            nome = nome[..fine].TrimEnd();
        }

        return nome.Length == 0 ? "Casella" : nome;
    }

    /// <summary>Il testo senza formattazione, per gli estratti nell'elenco delle note.</summary>
    public string InTestoSemplice(string? markdown)
    {
        if (string.IsNullOrWhiteSpace(markdown)) return "";

        try
        {
            return SegniCaselle.Replace(Markdown.ToPlainText(markdown, Pipeline), "");
        }
        catch (Exception ex)
        {
            // Stesso tetto di annidamento di InHtml. Il ripiego qui è il testo grezzo così com'è:
            // finisce in un'interpolazione Razor normale, che l'escape lo fa da sé.
            Diagnostica.ErroreGestito($"[Markdown] Estratto non calcolabile, uso il testo grezzo: {ex.Message}");
            return markdown;
        }
    }

    /// <summary>
    /// Vero se l'URL si può mettere in un <c>href</c> senza rischi.
    /// <para>
    /// Non basta guardare il prefisso: prima di interpretare lo schema i browser scartano spazi e
    /// caratteri di controllo, quindi <c>" java&#9;script:alert(1)"</c> viene eseguito benissimo
    /// pur non cominciando per "javascript". Per questo si giudica la stringa ripulita, non
    /// quella originale.
    /// </para>
    /// </summary>
    internal static bool UrlAmmessa(string? url)
    {
        if (url is null) return false;

        var pulita = new string(url.Where(c => !char.IsWhiteSpace(c) && !char.IsControl(c)).ToArray());
        if (pulita.Length == 0) return false;

        var duePunti = pulita.IndexOf(':');
        if (duePunti < 0) return true;   // nessuno schema: è relativa, e una relativa non esegue nulla

        // Un ':' che arriva dopo il primo /, ? o # non introduce uno schema: sta dentro il
        // percorso o la query, e "pagina/a:b" è un indirizzo relativo del tutto legittimo.
        var separatore = pulita.IndexOfAny(['/', '?', '#']);
        if (separatore >= 0 && separatore < duePunti) return true;

        var schema = pulita[..duePunti].ToLowerInvariant();
        return schema is "http" or "https" or "mailto";
    }
}
