using System.Text.RegularExpressions;

namespace Eton.Tests;

// Un fieldset flex dentro una colonna con max-height non scorre sul telefono (Chromium), un div sì:
// il corpo di ogni pannello deve essere un div che contiene il fieldset, mai il fieldset stesso.
public class PannelliTests
{
    [Fact]
    public void Il_corpo_di_ogni_pannello_scorre_in_un_div_e_non_nel_fieldset()
    {
        var partenza = AppContext.BaseDirectory;
        string? cartella = null;
        for (var dir = new DirectoryInfo(partenza); dir is not null && cartella is null; dir = dir.Parent)
        {
            if (File.Exists(Path.Combine(dir.FullName, "Shared", "PannelloSpesa.razor")))
                cartella = Path.Combine(dir.FullName, "Shared");
        }
        Assert.True(cartella is not null, $"Cartella Shared non trovata risalendo da {partenza}");

        var file = Directory.GetFiles(cartella!, "Pannello*.razor");
        Assert.NotEmpty(file);

        var sbagliati = file
            .Where(f =>
            {
                var testo = File.ReadAllText(f);
                return Regex.IsMatch(testo, @"<fieldset[^>]*class=""[^""]*\bpannello-corpo\b")
                    || !testo.Contains("<div class=\"pannello-corpo\"><fieldset disabled=\"@occupato\">");
            })
            .Select(Path.GetFileName)
            .ToList();

        Assert.True(sbagliati.Count == 0, "Pannelli il cui corpo non è un div con dentro il fieldset: " + string.Join(", ", sbagliati));
    }
}
