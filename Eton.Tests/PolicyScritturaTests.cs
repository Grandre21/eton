using System.Text.RegularExpressions;

namespace Eton.Tests;

// Una policy di UPDATE o DELETE scritta come «paid_by = auth.uid()» non chiede che chi scrive sia
// ancora membro dello spazio: la riga resta sua anche dopo che è stato rimosso, e un UPDATE o un
// DELETE senza filtro non passa dalla policy di SELECT (non legge colonne). Qui si legge l'ULTIMA
// definizione di ogni policy di scrittura nelle migrazioni, perché è quella che vale in produzione,
// e si verifica che pretenda l'appartenenza sia in using sia (per UPDATE) in with check.
public class PolicyScritturaTests
{
    private const string Appartenenza = "public.is_space_member(space_id)";

    private static readonly Dictionary<(string Tabella, string Comando), string> UltimaPolicy = LeggiPolicy();

    private static Dictionary<(string, string), string> LeggiPolicy()
    {
        var partenza = AppContext.BaseDirectory;
        string? cartella = null;
        for (var dir = new DirectoryInfo(partenza); dir is not null && cartella is null; dir = dir.Parent)
        {
            var candidata = Path.Combine(dir.FullName, "supabase", "migrations");
            if (Directory.Exists(candidata))
                cartella = candidata;
        }
        if (cartella is null)
            throw new InvalidOperationException($"Cartella supabase/migrations non trovata risalendo da {partenza}");

        var policy = new Dictionary<(string, string), string>();

        foreach (var file in Directory.GetFiles(cartella, "*.sql").OrderBy(Path.GetFileName, StringComparer.Ordinal))
        {
            var righeSenzaCommenti = File.ReadAllLines(file)
                .Select(riga => riga.Contains("--") ? riga[..riga.IndexOf("--", StringComparison.Ordinal)] : riga);
            var testoCollassato = Regex.Replace(string.Join(' ', righeSenzaCommenti), @"\s+", " ").Trim();

            foreach (var statement in testoCollassato.Split(';').Select(s => s.Trim()))
            {
                var m = Regex.Match(statement, @"^create policy (\w+) on public\.(\w+) for (update|delete)\b",
                    RegexOptions.IgnoreCase);
                if (m.Success)
                    policy[(m.Groups[2].Value.ToLowerInvariant(), m.Groups[3].Value.ToLowerInvariant())] =
                        statement.ToLowerInvariant();
            }
        }

        return policy;
    }

    [Theory]
    [InlineData("notes", "update")]
    [InlineData("notes", "delete")]
    [InlineData("collections", "update")]
    [InlineData("collections", "delete")]
    [InlineData("collection_items", "update")]
    [InlineData("collection_items", "delete")]
    [InlineData("expenses", "update")]
    [InlineData("expenses", "delete")]
    [InlineData("recurring_expenses", "update")]
    [InlineData("recurring_expenses", "delete")]
    [InlineData("category_budgets", "update")]
    [InlineData("category_budgets", "delete")]
    [InlineData("reviews", "update")]
    [InlineData("reviews", "delete")]
    public void L_ultima_policy_di_scrittura_pretende_l_appartenenza(string tabella, string comando)
    {
        Assert.True(UltimaPolicy.TryGetValue((tabella, comando), out var testo),
            $"{tabella}: nessuna policy di {comando} trovata nelle migrazioni");

        var posCheck = testo!.IndexOf("with check", StringComparison.Ordinal);
        var using_ = posCheck < 0 ? testo : testo[..posCheck];
        Assert.True(using_.Contains(Appartenenza, StringComparison.Ordinal),
            $"{tabella}: la policy di {comando} non pretende l'appartenenza nella parte using");

        if (comando == "update")
        {
            Assert.True(posCheck >= 0 && testo[posCheck..].Contains(Appartenenza, StringComparison.Ordinal),
                $"{tabella}: la policy di update non pretende l'appartenenza nella parte with check");
        }
    }
}
