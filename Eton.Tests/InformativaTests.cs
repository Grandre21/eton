using System.Text.RegularExpressions;

namespace Eton.Tests;

// L'informativa è testo fisso: si legge il sorgente senza commenti e senza tag, cioè ciò che si vede.
public class InformativaTests
{
    [Fact]
    public void L_informativa_nomina_cio_che_resta_nel_browser()
    {
        var sorgente = File.ReadAllText(Path.Combine(Radice(), "Pages", "Privacy.razor"));
        var senzaMarcatura = Regex.Replace(sorgente, @"@\*.*?\*@|<[^>]+>", " ", RegexOptions.Singleline);
        var visibile = Regex.Replace(senzaMarcatura, @"\s+", " ");

        Assert.Contains("eton.profilo", visibile, StringComparison.Ordinal);
        Assert.Contains("eton.rotta-richiesta", visibile, StringComparison.Ordinal);
        Assert.Contains("eton.aspetto", visibile, StringComparison.Ordinal);
        Assert.Contains("eton.intervista", visibile, StringComparison.Ordinal);

        var esci = visibile.IndexOf("Esci", StringComparison.Ordinal);
        Assert.True(esci >= 0, "L'informativa non nomina «Esci»");
        Assert.DoesNotContain("il segno delle guide che hai già visto o chiuso", visibile[esci..], StringComparison.Ordinal);
    }

    private static string Radice()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "Shared", "PannelloSpesa.razor")))
            dir = dir.Parent;
        Assert.True(dir is not null, "Radice del progetto non trovata");
        return dir!.FullName;
    }
}
