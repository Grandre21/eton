using System.Text.RegularExpressions;
using Eton.Services;

namespace Eton.Tests;

public class ApiAgenteTests
{
    private const string Migration = "20261221900000_api_agente.sql";
    private const string Produzione = "2026-12-21_api-agente_in_produzione-supabase.sql";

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

    private static string SenzaCommenti(string testo) =>
        Regex.Replace(testo, @"--[^\r\n]*", "");

    private static string[] Normalizza(string testo) =>
        testo.Replace("\r\n", "\n").TrimEnd('\n').Split('\n');

    // Le funzioni a cui il ruolo può dare «execute», dal testo della migration.
    private static string[] ConcesseA(string ruolo) =>
        [.. Regex.Matches(SenzaCommenti(TestoMigration()),
                @"grant\s+execute\s+on\s+function\s+public\.(\w+)\s*\([^)]*\)\s+to\s+(\w+)", RegexOptions.IgnoreCase)
            .Where(m => m.Groups[2].Value == ruolo)
            .Select(m => m.Groups[1].Value)
            .Order(StringComparer.Ordinal)];

    // Le fisse di agent_categories duplicano quelle di C#, come il vincolo expense_categories_name_non_fissa:
    // senza questo test una divergenza passerebbe in silenzio.
    [Fact]
    public void Le_categorie_fisse_della_migration_coincidono_con_quelle_di_C_sharp()
    {
        var corpo = Regex.Match(TestoMigration(),
            @"create or replace function public\.agent_categories.*?\$\$;", RegexOptions.Singleline | RegexOptions.IgnoreCase);
        Assert.True(corpo.Success, "Funzione agent_categories non trovata nella migration");

        var elenchi = Regex.Matches(corpo.Value, @"array\[([^\]]*)\]")
            .Select(m => Regex.Matches(m.Groups[1].Value, "'([^']*)'").Select(v => v.Groups[1].Value).ToArray())
            .ToArray();

        Assert.Equal(2, elenchi.Length);
        Assert.Equal(CategorieSpesa.Elenco, elenchi[0]);
        Assert.Equal(CategorieSpesa.Entrate, elenchi[1]);
    }

    // Lo script di produzione è la migration con due righe d'intestazione: se divergono, in produzione gira un'altra cosa.
    [Fact]
    public void Lo_script_di_produzione_e_la_migration_con_due_righe_in_testa()
    {
        var script = Normalizza(Leggi("docs", "sql", Produzione));

        Assert.Equal(Normalizza(TestoMigration()), script.Skip(2));
    }

    // anon esegue solo le otto funzioni dell'agente, authenticated solo le tre della persona: ogni altra in più apre una porta.
    [Fact]
    public void Le_funzioni_concesse_ad_anon_e_ad_authenticated_sono_quelle_del_contratto()
    {
        Assert.Equal(
            ["agent_add_movement", "agent_context", "agent_create_budget", "agent_create_card", "agent_create_category", "agent_create_recurring",
                "agent_create_savings", "agent_create_transfer_rule"],
            ConcesseA("anon"));
        Assert.Equal(
            ["agent_create_key", "agent_list_keys", "agent_revoke_key"],
            ConcesseA("authenticated"));
    }

    // Nomi e ordine dei parametri sono il contratto con l'agente (PostgREST li chiama per nome).
    [Theory]
    [InlineData("agent_context", "p_key")]
    [InlineData("agent_add_movement", "p_key,p_request_id,p_kind,p_amount,p_description,p_category,p_spent_on,p_card_id,p_no_card")]
    [InlineData("agent_create_category", "p_key,p_name")]
    [InlineData("agent_create_card", "p_key,p_name,p_opening_balance,p_opening_balance_on")]
    [InlineData("agent_create_budget", "p_key,p_category,p_amount,p_card_id,p_description")]
    [InlineData("agent_create_recurring", "p_key,p_kind,p_amount,p_description,p_category,p_day_of_month,p_card_id,p_every_months,p_starts_on")]
    [InlineData("agent_create_savings", "p_key,p_card_id,p_name,p_opening_balance,p_opening_balance_on")]
    [InlineData("agent_create_transfer_rule",
        "p_key,p_from_card_id,p_to_card_id,p_amount,p_mode,p_cadence,p_day_of_month,p_weekday,p_interval_weeks,p_starts_on,p_note")]
    [InlineData("agent_create_key", "p_label,p_scopes")]
    [InlineData("agent_list_keys", "")]
    [InlineData("agent_revoke_key", "p_id")]
    public void I_parametri_di_una_funzione_concessa_sono_quelli_del_contratto(string funzione, string attesi)
    {
        var m = Regex.Match(SenzaCommenti(TestoMigration()),
            $@"create or replace function public\.{funzione}\s*\((?<args>.*?)\)\s*returns", RegexOptions.Singleline | RegexOptions.IgnoreCase);
        Assert.True(m.Success, $"Funzione {funzione} non trovata nella migration");

        var nomi = m.Groups["args"].Value
            .Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
            .Select(a => a.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)[0]);

        Assert.Equal(attesi.Length == 0 ? [] : attesi.Split(','), nomi);
    }

    // Le cadenze che l'agente può dare a una ricorrente sono quelle del selettore dell'app: una divergenza creerebbe ricorrenze che l'app non sa mostrare.
    [Fact]
    public void Le_cadenze_delle_ricorrenti_sono_quelle_dell_app()
    {
        var corpo = Regex.Match(SenzaCommenti(TestoMigration()),
            @"create or replace function public\.agent_create_recurring.*?\$\$;", RegexOptions.Singleline | RegexOptions.IgnoreCase);
        Assert.True(corpo.Success, "Funzione agent_create_recurring non trovata nella migration");

        var elenco = Regex.Match(corpo.Value, @"not\s+in\s*\(\s*(?<valori>\d+(?:\s*,\s*\d+)*)\s*\)", RegexOptions.IgnoreCase);
        Assert.True(elenco.Success, "Elenco numerico 'not in (...)' non trovato in agent_create_recurring");

        var selettore = Regex.Match(Leggi("Pages", "RicorrenteEdit.razor"),
            @"<select @bind=""ogniMesi"".*?</select>", RegexOptions.Singleline);
        Assert.True(selettore.Success, "Selettore ogniMesi non trovato in RicorrenteEdit.razor");

        var nellApp = Regex.Matches(selettore.Value, @"<option value=""(\d+)""").Select(m => m.Groups[1].Value).ToArray();
        var nellaFunzione = Regex.Matches(elenco.Groups["valori"].Value, @"\d+").Select(m => m.Value).ToArray();

        Assert.NotEmpty(nellApp);
        Assert.Equal(nellApp, nellaFunzione);
    }

    // Una chiave vera nel repository sarebbe pubblica: nella migration e nello script ce ne sono solo i prefissi.
    [Fact]
    public void Ne_la_migration_ne_lo_script_di_produzione_contengono_una_chiave()
    {
        Assert.DoesNotMatch(@"eton_ak_[0-9a-fA-F]+", TestoMigration());
        Assert.DoesNotMatch(@"eton_ak_[0-9a-fA-F]+", Leggi("docs", "sql", Produzione));
    }
}
