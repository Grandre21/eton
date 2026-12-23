using System.Text.RegularExpressions;
using Eton.Services;
using Microsoft.JSInterop;

namespace Eton.Tests;

public class RicordiGuideTests
{
    // localStorage come elenco ordinato: togliere una chiave fa scalare quelle dopo, come nel browser.
    private sealed class ArchivioFinto(params string[] iniziali) : IJSInProcessRuntime
    {
        public List<string> Chiavi { get; } = [.. iniziali];

        public bool Rifiuta { get; init; }

        public TValue Invoke<TValue>(string identifier, params object?[]? args)
        {
            if (Rifiuta) throw new JSException("accesso negato");

            switch (identifier)
            {
                case "localStorage.key":
                    var i = (int)args![0]!;
                    return (TValue)(object?)(i < Chiavi.Count ? Chiavi[i] : null)!;
                case "localStorage.removeItem":
                    Chiavi.Remove((string)args![0]!);
                    return default!;
                default:
                    throw new NotSupportedException(identifier);
            }
        }

        public ValueTask<TValue> InvokeAsync<TValue>(string identifier, object?[]? args)
            => throw new NotSupportedException(identifier);

        public ValueTask<TValue> InvokeAsync<TValue>(string identifier, CancellationToken cancellationToken, object?[]? args)
            => throw new NotSupportedException(identifier);
    }

    [Fact]
    public void All_uscita_spariscono_i_segni_delle_guide()
    {
        var archivio = new ArchivioFinto(
            "eton.tutorial.spese-tabella", "eton.tutorial.altra", "eton.primi-passi", "eton.aspetto", "eton.spazio", "altro");

        new RicordiGuide(archivio).Dimentica();

        Assert.Equal(new[] { "eton.aspetto", "eton.spazio", "altro" }, archivio.Chiavi);
    }

    [Fact]
    public void All_uscita_sparisce_il_ricordo_dell_intervista()
    {
        var archivio = new ArchivioFinto("eton.intervista", "eton.spazio");

        new RicordiGuide(archivio).Dimentica();

        Assert.Equal(new[] { "eton.spazio" }, archivio.Chiavi);
    }

    [Fact]
    public void Se_il_browser_rifiuta_l_uscita_prosegue()
    {
        var guide = new RicordiGuide(new ArchivioFinto("eton.primi-passi") { Rifiuta = true });

        Assert.Null(Record.Exception(guide.Dimentica));
    }

    [Fact]
    public void L_uscita_dimentica_le_guide()
    {
        var sorgente = File.ReadAllText(Path.Combine(Radice(), "Services", "AuthStateService.cs"));
        var senzaCommenti = Regex.Replace(sorgente, "//[^\r\n]*", "");
        var corpo = Regex.Match(senzaCommenti, @"Task<bool>\s+LogoutAsync\(\)\s*\{(.*?)\n    \}", RegexOptions.Singleline);
        Assert.True(corpo.Success, "LogoutAsync non trovato in AuthStateService.cs");

        var uscita = corpo.Groups[1].Value.IndexOf("SignOutAsync(", StringComparison.Ordinal);
        var guide = corpo.Groups[1].Value.IndexOf("_guide.Dimentica()", StringComparison.Ordinal);
        Assert.True(uscita >= 0, "LogoutAsync non chiama SignOutAsync");
        Assert.True(guide > uscita, "LogoutAsync deve chiamare _guide.Dimentica() dopo SignOutAsync");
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
