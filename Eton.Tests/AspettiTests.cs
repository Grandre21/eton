using System.Text.RegularExpressions;

namespace Eton.Tests;

// I tre aspetti vivono in CSS, JS, HTML e manifest: qui si controlla che dicano la stessa cosa.
public class AspettiTests
{
    private static readonly string[] Aspetti = ["luce", "sera", "colori"];
    private const string FoglioApp = "wwwroot/css/app.css";
    private const string Dichiarazione = @"(?<![\w-])(--[\w-]+)\s*:";

    [Fact]
    public void I_tre_aspetti_definiscono_le_stesse_variabili()
    {
        var nomi = Aspetti.ToDictionary(a => a, a =>
            Regex.Matches(BloccoAspetto(a), Dichiarazione).Select(m => m.Groups[1].Value).ToHashSet());
        foreach (var aspetto in Aspetti)
        {
            Valore(aspetto, "color-scheme");
            Assert.True(nomi[aspetto].Count > 0, $"Il blocco di {aspetto} non dichiara variabili");
        }

        var tutti = nomi.Values.SelectMany(n => n).ToHashSet();
        var differenze = Aspetti.Where(a => !nomi[a].SetEquals(tutti))
            .Select(a => $"a {a} mancano {string.Join(", ", tutti.Except(nomi[a]).Order())}")
            .ToList();
        Assert.True(differenze.Count == 0, "Variabili diverse fra gli aspetti: " + string.Join("; ", differenze));
    }

    [Fact]
    public void Il_colore_della_barra_del_browser_e_lo_sfondo_dell_aspetto()
    {
        var js = TogliCommenti(Leggi("wwwroot/js/aspetto.js"));
        foreach (var aspetto in Aspetti)
        {
            var voce = Regex.Match(js, $@"\b{aspetto}\s*:\s*\{{\s*sfondo\s*:\s*""(#[0-9a-fA-F]{{6}})""\s*,\s*schema\s*:\s*""(light|dark)""\s*\}}");
            Assert.True(voce.Success, $"aspetto.js non ha la voce di {aspetto}");
            Assert.Equal(Valore(aspetto, "--sfondo"), voce.Groups[1].Value, ignoreCase: true);
            Assert.Equal(Valore(aspetto, "color-scheme"), voce.Groups[2].Value, ignoreCase: true);
        }
    }

    [Fact]
    public void L_app_parte_con_Colori()
    {
        var sfondo = Valore("colori", "--sfondo");
        var manifest = Leggi("wwwroot/manifest.webmanifest");
        var index = Leggi("wwwroot/index.html");
        void Uguale(string testo, string modello, string dove)
        {
            var trovato = Regex.Match(testo, modello).Groups[1].Value;
            Assert.True(string.Equals(sfondo, trovato, StringComparison.OrdinalIgnoreCase),
                $"{dove} è '{trovato}', lo sfondo di Colori è {sfondo}");
        }
        Uguale(manifest, @"""background_color""\s*:\s*""([^""]*)""", "background_color del manifest");
        Uguale(manifest, @"""theme_color""\s*:\s*""([^""]*)""", "theme_color del manifest");
        Uguale(index, @"<meta\s+name=""theme-color""\s+content=""([^""]*)""", "theme-color di index.html");
        Uguale(Leggi("wwwroot/404.html"), @"background(?:-color)?\s*:\s*(#[0-9a-fA-F]{6})", "il fondo di 404.html");
        Assert.Matches(@"<html\b[^>]*\bdata-aspetto=""colori""", index);
    }

    [Fact]
    public void L_aspetto_si_decide_prima_del_foglio_di_stile()
    {
        var index = Regex.Replace(Leggi("wwwroot/index.html"), "<!--.*?-->", "", RegexOptions.Singleline);
        var script = Regex.Match(index, @"<script\s+src=""js/aspetto\.js""\s*>\s*</script>");
        var meta = index.IndexOf("name=\"theme-color\"", StringComparison.Ordinal);
        var schema = index.IndexOf("name=\"color-scheme\"", StringComparison.Ordinal);
        var radice = index.IndexOf("<base", StringComparison.Ordinal);
        var foglio = index.IndexOf("rel=\"stylesheet\"", StringComparison.Ordinal);
        Assert.True(script.Success, "index.html non carica js/aspetto.js con uno script classico e senza attributi");
        Assert.True(meta >= 0 && schema >= 0 && radice >= 0 && foglio >= 0,
            "In index.html manca il meta theme-color, il meta color-scheme, <base o il foglio di stile");
        Assert.True(script.Index < foglio, "aspetto.js deve stare prima del primo foglio di stile");
        Assert.True(script.Index > meta && script.Index > schema && script.Index > radice,
            "aspetto.js deve stare dopo i meta theme-color e color-scheme e dopo <base");
    }

    [Fact]
    public void Nessun_colore_a_mano_nei_componenti_comuni()
    {
        var file = new[] { FoglioApp, "Pages/Profile.razor.css", "Pages/Privacy.razor.css" }
            .Concat(Elenca("Shared", "*.razor.css")).Concat(Elenca("Layout", "*.razor.css"));
        var trovati = new List<string>();
        foreach (var nome in file)
        {
            var testo = TogliCommenti(Leggi(nome));
            // Nei blocchi delle variabili i colori sono al loro posto: si svuotano tenendo le righe.
            if (nome == FoglioApp)
                testo = Regex.Replace(testo, @"([^{}]+)\{([^{}]*)\}", m =>
                    Regex.IsMatch(m.Groups[1].Value, @"^\s*(:root|\.ant-)")
                        ? $"{m.Groups[1].Value}{{{SoloRighe(m.Groups[2].Value)}}}"
                        : m.Value);

            // Un #hex è un valore se dopo viene ';' o '}' prima di '{': in un selettore viene prima '{'.
            trovati.AddRange(Regex.Matches(testo, @"#[0-9a-fA-F]{3,8}(?![\w-])(?=[^{}]*[;}])|\b(?:rgba?|hsla?)\(")
                .Select(m => $"{nome}:{testo.Take(m.Index).Count(c => c == '\n') + 1}"));
        }

        Assert.True(trovati.Count == 0, "Colori scritti a mano: " + string.Join(", ", trovati));
    }

    [Fact]
    public void Ogni_variabile_usata_esiste()
    {
        string[] cartelle = ["Shared", "Layout", "Pages"];
        var fogli = cartelle.SelectMany(c => Elenca(c, "*.razor.css")).Prepend(FoglioApp)
            .Select(nome => (Nome: nome, Testo: TogliCommenti(Leggi(nome))))
            .ToList();
        var daStile = cartelle.SelectMany(c => Elenca(c, "*.razor"))
            .SelectMany(nome => Regex.Matches(Leggi(nome), @"style=""[^""]*"""))
            .SelectMany(stile => Regex.Matches(stile.Value, Dichiarazione));
        var daScript = Elenca("wwwroot/js", "*.js")
            .SelectMany(nome => Regex.Matches(Leggi(nome), @"setProperty\(\s*[""'](--[\w-]+)[""']"));
        var dichiarate = fogli.SelectMany(f => Regex.Matches(f.Testo, Dichiarazione))
            .Concat(daStile).Concat(daScript).Select(m => m.Groups[1].Value).ToHashSet();
        var mancanti = fogli
            .SelectMany(f => Regex.Matches(f.Testo, @"var\(\s*(--[\w-]+)\s*\)")
                .Select(m => m.Groups[1].Value)
                .Where(v => !dichiarate.Contains(v))
                .Distinct()
                .Select(v => $"{f.Nome}: {v}"))
            .ToList();
        Assert.True(mancanti.Count == 0, "Variabili usate e mai dichiarate: " + string.Join(", ", mancanti));
    }

    private static string Radice()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "Shared", "PannelloSpesa.razor")))
            dir = dir.Parent;
        Assert.True(dir is not null, "Radice del progetto non trovata");
        return dir!.FullName;
    }

    private static string Leggi(string relativo)
    {
        var percorso = Path.Combine(Radice(), relativo);
        Assert.True(File.Exists(percorso), $"File non trovato: {relativo}");
        return File.ReadAllText(percorso);
    }

    private static IEnumerable<string> Elenca(string cartella, string modello) =>
        Directory.GetFiles(Path.Combine(Radice(), cartella), modello).Select(f => $"{cartella}/{Path.GetFileName(f)}");

    private static string SoloRighe(string testo) => new('\n', testo.Count(c => c == '\n'));

    private static string TogliCommenti(string testo) => Regex.Replace(testo, @"/\*.*?\*/", m => SoloRighe(m.Value), RegexOptions.Singleline);

    // Il blocco dei colori è quello col selettore doppio: .ant-<nome> e :root[data-aspetto="<nome>"].
    private static string BloccoAspetto(string aspetto)
    {
        var blocco = Regex.Matches(TogliCommenti(Leggi(FoglioApp)), @"([^{}]+)\{([^{}]*)\}")
            .FirstOrDefault(m => m.Groups[1].Value.Contains($":root[data-aspetto=\"{aspetto}\"]")
                && Regex.IsMatch(m.Groups[1].Value, $@"\.ant-{aspetto}(?![\w-])"));
        Assert.True(blocco is not null, $"In app.css manca il blocco .ant-{aspetto}, :root[data-aspetto=\"{aspetto}\"]");
        return blocco!.Groups[2].Value;
    }

    private static string Valore(string aspetto, string proprieta)
    {
        var valore = Regex.Match(BloccoAspetto(aspetto), $@"(?<![\w-]){proprieta}\s*:\s*(#[0-9a-fA-F]{{6}}|[a-zA-Z]+)");
        Assert.True(valore.Success, $"Il blocco di {aspetto} non dichiara {proprieta}");
        return valore.Groups[1].Value;
    }
}
