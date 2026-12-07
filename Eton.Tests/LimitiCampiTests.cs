using Eton.Services;

namespace Eton.Tests;

// I tetti di dimensione stanno nel database (check constraint): il client li riconosce dal nome del
// vincolo nell'errore 23514 e li traduce in una frase leggibile. Qui si verifica la traduzione e che
// ogni nome tradotto esista davvero nella migrazione, così i due non possono divergere.
public class LimitiCampiTests
{
    private const string FraseDati = "I valori di questo elemento sono troppo grandi per essere salvati: accorcia i testi più lunghi e riprova. Quello che hai scritto è ancora qui.";
    private const string FraseCampi = "Uno dei campi è troppo grande per essere salvato: accorcia l'etichetta o le opzioni e riprova. Quello che hai scritto è ancora qui.";
    private const string FraseTesto = "Un testo è più lungo del consentito: accorcialo e riprova. Quello che hai scritto è ancora qui.";

    private static string Corpo(string codice, string tabella, string vincolo)
        => $$"""{"code":"{{codice}}","details":null,"hint":null,"message":"new row for relation \"{{tabella}}\" violates check constraint \"{{vincolo}}\""}""";

    [Fact]
    public void Il_tetto_dei_valori_di_un_elemento_ha_la_sua_frase()
        => Assert.Equal(FraseDati, LimitiCampi.Messaggio(Corpo("23514", "collection_items", "collection_items_data_dimensione")));

    [Fact]
    public void Il_tetto_di_un_campo_della_collezione_ha_la_sua_frase()
        => Assert.Equal(FraseCampi, LimitiCampi.Messaggio(Corpo("23514", "collections", "collections_campo_dimensione")));

    [Fact]
    public void Un_tetto_di_lunghezza_ha_la_frase_dei_testi()
        => Assert.Equal(FraseTesto, LimitiCampi.Messaggio(Corpo("23514", "expenses", "expenses_description_lunghezza")));

    [Fact]
    public void Un_vincolo_non_nostro_non_arriva()
        => Assert.Null(LimitiCampi.Messaggio(Corpo("23514", "reviews", "reviews_non_vuota")));

    [Theory]
    [InlineData("P0001")]
    [InlineData("23505")]
    public void Un_altro_codice_col_nostro_nome_non_arriva(string codice)
        => Assert.Null(LimitiCampi.Messaggio(Corpo(codice, "collection_items", "collection_items_data_dimensione")));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("non json")]
    [InlineData("[]")]
    public void Un_corpo_che_non_e_un_oggetto_json_non_arriva(string? corpo)
        => Assert.Null(LimitiCampi.Messaggio(corpo));

    [Fact]
    public void Ogni_vincolo_tradotto_esiste_nella_migrazione()
    {
        var partenza = AppContext.BaseDirectory;
        string? file = null;
        for (var dir = new DirectoryInfo(partenza); dir is not null && file is null; dir = dir.Parent)
        {
            var candidato = Path.Combine(dir.FullName, "supabase", "migrations", "20261207010000_limiti_campi.sql");
            if (File.Exists(candidato))
                file = candidato;
        }
        Assert.True(file is not null, $"Migrazione 20261207010000_limiti_campi.sql non trovata risalendo da {partenza}");

        var testo = File.ReadAllText(file!);
        var mancanti = LimitiCampi.Vincoli.Keys
            .Where(nome => !testo.Contains($"add constraint {nome}", StringComparison.OrdinalIgnoreCase))
            .ToList();

        Assert.True(mancanti.Count == 0, "Vincoli tradotti ma assenti dalla migrazione: " + string.Join(", ", mancanti));
    }
}
