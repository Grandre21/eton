using System.Text.RegularExpressions;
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

    [Theory]
    [InlineData("expense_categories_name_lunghezza")]
    [InlineData("expense_categories_name_forma")]
    [InlineData("expense_categories_name_non_fissa")]
    public void I_vincoli_delle_categorie_hanno_una_frase(string vincolo)
        => Assert.NotNull(LimitiCampi.Messaggio(Corpo("23514", "expense_categories", vincolo)));

    [Theory]
    [InlineData("cards", "cards_name_lunghezza")]
    [InlineData("cards", "cards_name_forma")]
    [InlineData("card_transfers", "card_transfers_note_lunghezza")]
    public void I_vincoli_delle_carte_hanno_una_frase(string tabella, string vincolo)
        => Assert.NotNull(LimitiCampi.Messaggio(Corpo("23514", tabella, vincolo)));

    [Fact]
    public void La_forma_del_nome_della_carta_dice_cosa_manca()
        => Assert.Contains("nome", LimitiCampi.Messaggio(Corpo("23514", "cards", "cards_name_forma")), StringComparison.OrdinalIgnoreCase);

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
        // I vincoli delle categorie personali, quelli delle carte e quelli dei passaggi ricorrenti stanno nelle loro migrazioni, gli altri in quella dei limiti.
        string[] migrazioni = ["20261207010000_limiti_campi.sql", "20261215000000_categorie_personali.sql", "20261218000000_carte.sql", "20261219100000_passaggi_ricorrenti.sql"];
        var partenza = AppContext.BaseDirectory;
        var testo = "";
        foreach (var nomeFile in migrazioni)
        {
            string? file = null;
            for (var dir = new DirectoryInfo(partenza); dir is not null && file is null; dir = dir.Parent)
            {
                var candidato = Path.Combine(dir.FullName, "supabase", "migrations", nomeFile);
                if (File.Exists(candidato))
                    file = candidato;
            }
            Assert.True(file is not null, $"Migrazione {nomeFile} non trovata risalendo da {partenza}");
            testo += File.ReadAllText(file!);
        }

        // Conta solo una dichiarazione: né una riga di commento né un "drop constraint".
        testo = Regex.Replace(testo, @"^[ \t]*--.*$", "", RegexOptions.Multiline);
        var mancanti = LimitiCampi.Vincoli.Keys
            .Where(nome => !Regex.IsMatch(testo, $@"(?<!drop\s+)\bconstraint\s+{Regex.Escape(nome)}\b", RegexOptions.IgnoreCase))
            .ToList();

        Assert.True(mancanti.Count == 0, "Vincoli tradotti ma assenti dalla migrazione: " + string.Join(", ", mancanti));
    }
}
