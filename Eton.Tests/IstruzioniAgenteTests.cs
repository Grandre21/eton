using System.Text.Json;
using System.Text.RegularExpressions;
using Eton.Services;

namespace Eton.Tests;

public class IstruzioniAgenteTests
{
    private const string Migration = "20261221900000_api_agente.sql";

    private static string Leggi(params string[] percorso)
    {
        var partenza = AppContext.BaseDirectory;
        string? file = null;
        for (var dir = new DirectoryInfo(partenza); dir is not null && file is null; dir = dir.Parent)
        {
            var candidato = Path.Combine(new[] { dir.FullName }.Concat(percorso).ToArray());
            if (File.Exists(candidato))
                file = candidato;
        }
        Assert.True(file is not null, $"{string.Join('/', percorso)} non trovato risalendo da {partenza}");
        return File.ReadAllText(file!);
    }

    private static string TestoMigration() => Leggi("supabase", "migrations", Migration);

    private static string TestoIstruzioni() => Leggi("wwwroot", "agente", "istruzioni.md");

    private static string SenzaCommenti(string testo) =>
        Regex.Replace(testo, @"--[^\r\n]*", "");

    private static string[] ConcesseA(string ruolo) =>
        [.. Regex.Matches(SenzaCommenti(TestoMigration()),
                @"grant\s+execute\s+on\s+function\s+public\.(\w+)\s*\([^)]*\)\s+to\s+(\w+)", RegexOptions.IgnoreCase)
            .Where(m => m.Groups[2].Value == ruolo)
            .Select(m => m.Groups[1].Value)
            .Order(StringComparer.Ordinal)];

    // Una funzione descritta e non concessa, o concessa e non descritta, è un'istruzione sbagliata per l'agente.
    [Fact]
    public void Le_istruzioni_descrivono_tutte_e_sole_le_funzioni_dell_agente()
    {
        var nelFile = Regex.Matches(TestoIstruzioni(), @"agent_\w+")
            .Select(m => m.Value)
            .Distinct()
            .Order(StringComparer.Ordinal)
            .ToArray();

        Assert.Equal(ConcesseA("anon"), nelFile);
    }

    // Nomi e ordine dei parametri nell'esempio sono quelli che PostgREST si aspetta.
    [Fact]
    public void Ogni_esempio_ha_i_parametri_della_funzione()
    {
        var sezioni = Regex.Split(TestoIstruzioni().Replace("\r\n", "\n"), @"(?m)^(?=### )")
            .Select(s => (Titolo: Regex.Match(s, @"^### `(agent_\w+)`"), Testo: s))
            .Where(s => s.Titolo.Success)
            .ToArray();

        // Se i titoli non si trovassero, il test passerebbe a vuoto.
        Assert.Equal(6, sezioni.Length);

        foreach (var (titolo, testo) in sezioni)
        {
            var funzione = titolo.Groups[1].Value;

            var m = Regex.Match(SenzaCommenti(TestoMigration()),
                $@"create or replace function public\.{funzione}\s*\((?<args>.*?)\)\s*returns", RegexOptions.Singleline | RegexOptions.IgnoreCase);
            Assert.True(m.Success, $"Funzione {funzione} non trovata nella migration");
            var attesi = m.Groups["args"].Value
                .Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
                .Select(a => a.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)[0])
                .ToArray();

            var blocco = Regex.Match(testo, @"```json\s*\n(?<json>.*?)\n\s*```", RegexOptions.Singleline);
            Assert.True(blocco.Success, $"{funzione}: blocco json non trovato");

            using var documento = JsonDocument.Parse(blocco.Groups["json"].Value);
            Assert.Equal(JsonValueKind.Object, documento.RootElement.ValueKind);
            Assert.Equal(attesi, documento.RootElement.EnumerateObject().Select(p => p.Name));
        }
    }

    // Il file è pubblico: una chiave dentro sarebbe di tutti.
    [Fact]
    public void Il_file_pubblico_non_contiene_chiavi()
    {
        var testo = TestoIstruzioni();

        Assert.DoesNotMatch(@"eton_ak_[0-9a-fA-F]+", testo);
        Assert.DoesNotContain("eyJ", testo);
        Assert.DoesNotContain("supabase.co", testo);
    }

    [Fact]
    public void Il_modello_pubblico_ha_i_quattro_segnaposto_una_volta()
    {
        var testo = TestoIstruzioni();

        Assert.True(IstruzioniAgente.Completo(testo));
        foreach (var segnaposto in new[] { "{{INDIRIZZO}}", "{{CHIAVE_PUBBLICA}}", "{{CHIAVE_PERSONALE}}", "{{PERMESSI}}" })
            Assert.Equal(1, Regex.Count(testo, Regex.Escape(segnaposto)));
    }

    [Fact]
    public void Componi_mette_i_valori_e_non_lascia_segnaposto()
    {
        var testo = IstruzioniAgente.Componi(
            TestoIstruzioni(), "https://esempio.test/", "pubblica-finta", "personale-finta", ["lettura", "movimenti"]);

        Assert.Contains("https://esempio.test/rest/v1/rpc", testo);
        Assert.Contains("pubblica-finta", testo);
        Assert.Contains("personale-finta", testo);
        Assert.Contains("lettura, movimenti", testo);
        Assert.Equal(1, Regex.Count(testo, "personale-finta"));
        Assert.DoesNotContain("{{", testo);
    }

    // L'ultimo caso è ciò che un server può restituire al posto del file mancante.
    [Theory]
    [InlineData("{{CHIAVE_PUBBLICA}} {{CHIAVE_PERSONALE}} {{PERMESSI}}")]
    [InlineData("{{INDIRIZZO}} {{CHIAVE_PERSONALE}} {{PERMESSI}}")]
    [InlineData("{{INDIRIZZO}} {{CHIAVE_PUBBLICA}} {{PERMESSI}}")]
    [InlineData("{{INDIRIZZO}} {{CHIAVE_PUBBLICA}} {{CHIAVE_PERSONALE}}")]
    [InlineData("<!DOCTYPE html><html><body>Non trovato</body></html>")]
    public void Un_modello_senza_un_segnaposto_non_e_completo(string modello)
    {
        Assert.False(IstruzioniAgente.Completo(modello));
    }
}
