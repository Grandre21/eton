using System.Text.Json;
using System.Text.RegularExpressions;
using Eton.Services;

namespace Eton.Tests;

public class IstruzioniAgenteTests
{
    private static string TestoIstruzioni() => MigrationAgente.Leggi("wwwroot", "agente", "istruzioni.md");

    // Una funzione descritta e non concessa, o concessa e non descritta, è un'istruzione sbagliata per l'agente.
    [Fact]
    public void Le_istruzioni_descrivono_tutte_e_sole_le_funzioni_dell_agente()
    {
        var nelFile = Regex.Matches(TestoIstruzioni(), @"agent_\w+")
            .Select(m => m.Value)
            .Distinct()
            .Order(StringComparer.Ordinal)
            .ToArray();

        Assert.Equal(MigrationAgente.ConcesseA("anon"), nelFile);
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
        Assert.Equal(8, sezioni.Length);

        foreach (var (titolo, testo) in sezioni)
        {
            var funzione = titolo.Groups[1].Value;

            var attesi = MigrationAgente.Parametri(funzione);

            var blocco = Regex.Match(testo, @"```json\s*\n(?<json>.*?)\n\s*```", RegexOptions.Singleline);
            Assert.True(blocco.Success, $"{funzione}: blocco json non trovato");

            using var documento = JsonDocument.Parse(blocco.Groups["json"].Value);
            Assert.Equal(JsonValueKind.Object, documento.RootElement.ValueKind);
            Assert.Equal(attesi, documento.RootElement.EnumerateObject().Select(p => p.Name));
        }
    }

    // Un massimo sbagliato qui fa rinunciare l'agente a un movimento ammesso, o gliene fa tentare uno rifiutato.
    [Fact]
    public void I_massimi_scritti_per_i_movimenti_sono_quelli_della_funzione()
    {
        var sezione = Regex.Match(TestoIstruzioni().Replace("\r\n", "\n"),
            @"^### `agent_add_movement`\n(?<corpo>.*?)(?=^### |\z)", RegexOptions.Multiline | RegexOptions.Singleline);
        Assert.True(sezione.Success, "Sezione agent_add_movement non trovata");

        var spesa = MigrationAgente.Costante("agent_add_movement", "c_spesa_max");
        var entrata = MigrationAgente.Costante("agent_add_movement", "c_entrata_max");

        // [^`]* tiene ogni cifra nella frase del suo tipo, senza sconfinare nell'altro.
        Assert.Matches($@"`expense`[^`]*\ba {spesa} euro", sezione.Groups["corpo"].Value);
        Assert.Matches($@"`income`[^`]*\ba {entrata} euro", sezione.Groups["corpo"].Value);
    }

    // Il database accetta la carta su un movimento di entrata: negarlo lascia il saldo di quella carta indietro.
    [Fact]
    public void Le_istruzioni_dicono_che_un_entrata_puo_avere_la_carta()
    {
        var testo = TestoIstruzioni();

        Assert.DoesNotContain("Un'entrata non si collega a una carta.", testo);
        Assert.Contains("Un'entrata può indicare con `p_card_id` la carta su cui arriva", testo);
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
