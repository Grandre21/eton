using System.Text.RegularExpressions;
using Eton.Services;

namespace Eton.Tests;

public class ApiAgenteTests
{
    private static string[] Normalizza(string testo) =>
        testo.Replace("\r\n", "\n").TrimEnd('\n').Split('\n');

    private static string[] Righe(string migration) =>
        MigrationAgente.SenzaCommenti(MigrationAgente.UltimaDefinizione(
                MigrationAgente.Leggi("supabase", "migrations", migration), "agent_add_movement"))
            .Split('\n', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);

    // Le fisse di agent_categories duplicano quelle di C#, come il vincolo expense_categories_name_non_fissa:
    // senza questo test una divergenza passerebbe in silenzio.
    [Fact]
    public void Le_categorie_fisse_della_migration_coincidono_con_quelle_di_C_sharp()
    {
        var elenchi = Regex.Matches(MigrationAgente.InVigore("agent_categories"), @"array\[([^\]]*)\]")
            .Select(m => Regex.Matches(m.Groups[1].Value, "'([^']*)'").Select(v => v.Groups[1].Value).ToArray())
            .ToArray();

        Assert.Equal(2, elenchi.Length);
        Assert.Equal(CategorieSpesa.Elenco, elenchi[0]);
        Assert.Equal(CategorieSpesa.Entrate, elenchi[1]);
    }

    // Lo script di produzione è la migration con due righe d'intestazione: se divergono, in produzione gira un'altra cosa.
    [Theory]
    [InlineData("20261221900000_api_agente.sql", "2026-12-21_api-agente_in_produzione-supabase.sql")]
    [InlineData("20261222100000_tetto_entrate_agente.sql", "2026-12-22_tetto-entrate-agente_in_produzione-supabase.sql")]
    [InlineData("20261222200000_entrate_su_carta.sql", "2026-12-22_entrate-su-carta_in_produzione-supabase.sql")]
    [InlineData("20261222300000_obiettivi_da_parte.sql", "2026-12-22_obiettivi-da-parte_in_produzione-supabase.sql")]
    public void Lo_script_di_produzione_e_la_migration_con_due_righe_in_testa(string migration, string script)
    {
        var righe = Normalizza(MigrationAgente.Script(script));

        Assert.Equal(Normalizza(MigrationAgente.Leggi("supabase", "migrations", migration)), righe.Skip(2));
    }

    // anon esegue solo le otto funzioni dell'agente, authenticated solo le tre della persona: ogni altra in più apre una porta.
    [Fact]
    public void Le_funzioni_concesse_ad_anon_e_ad_authenticated_sono_quelle_del_contratto()
    {
        Assert.Equal(
            ["agent_add_movement", "agent_context", "agent_create_budget", "agent_create_card", "agent_create_category", "agent_create_recurring",
                "agent_create_savings", "agent_create_transfer_rule"],
            MigrationAgente.ConcesseA("anon"));
        Assert.Equal(
            ["agent_create_key", "agent_list_keys", "agent_revoke_key"],
            MigrationAgente.ConcesseA("authenticated"));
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
        Assert.Equal(attesi.Length == 0 ? [] : attesi.Split(','), MigrationAgente.Parametri(funzione));
    }

    // Le cadenze che l'agente può dare a una ricorrente sono quelle del selettore dell'app: una divergenza creerebbe ricorrenze che l'app non sa mostrare.
    [Fact]
    public void Le_cadenze_delle_ricorrenti_sono_quelle_dell_app()
    {
        var corpo = MigrationAgente.SenzaCommenti(MigrationAgente.InVigore("agent_create_recurring"));

        var elenco = Regex.Match(corpo, @"not\s+in\s*\(\s*(?<valori>\d+(?:\s*,\s*\d+)*)\s*\)", RegexOptions.IgnoreCase);
        Assert.True(elenco.Success, "Elenco numerico 'not in (...)' non trovato in agent_create_recurring");

        var selettore = Regex.Match(MigrationAgente.Leggi("Pages", "RicorrenteEdit.razor"),
            @"<select @bind=""ogniMesi"".*?</select>", RegexOptions.Singleline);
        Assert.True(selettore.Success, "Selettore ogniMesi non trovato in RicorrenteEdit.razor");

        var nellApp = Regex.Matches(selettore.Value, @"<option value=""(\d+)""").Select(m => m.Groups[1].Value).ToArray();
        var nellaFunzione = Regex.Matches(elenco.Groups["valori"].Value, @"\d+").Select(m => m.Value).ToArray();

        Assert.NotEmpty(nellApp);
        Assert.Equal(nellApp, nellaFunzione);
    }

    // Ridefinire una funzione ne riscrive tutto il corpo: fra le due versioni devono cambiare solo le righe degli importi.
    [Fact]
    public void Il_tetto_delle_entrate_cambia_solo_gli_importi_della_funzione()
    {
        static bool DegliImporti(string riga) =>
            Regex.IsMatch(riga, @"c_importo_max|c_spesa_max|c_entrata_max|v_max");

        var prima = Righe(MigrationAgente.Prima);
        var dopo = Righe("20261222100000_tetto_entrate_agente.sql");

        Assert.NotEqual(prima, dopo);
        // Tolte le righe degli importi, il resto è identico, ordine compreso.
        Assert.Equal(prima.Where(r => !DegliImporti(r)), dopo.Where(r => !DegliImporti(r)));
    }

    // Cade il rifiuto di un'entrata con carta e nasce quello della carta di un fondo: il resto del corpo non cambia.
    [Fact]
    public void La_carta_sulle_entrate_cambia_solo_il_ramo_della_carta()
    {
        const string tolte = "if p_kind = 'income' then\n"
            + "raise exception 'un''entrata non si collega a una carta: lascia vuota la carta';\n"
            + "end if;\n";
        const string precede = "v_carta := p_card_id;\n";
        const string aggiunte = "elsif p_kind = 'income' then\n"
            + "raise exception 'questa carta è alimentata da un fondo: un''entrata non ci può arrivare, scegli un''altra carta';\n";

        var prima = string.Join("\n", Righe("20261222100000_tetto_entrate_agente.sql"));
        var dopo = string.Join("\n", Righe("20261222200000_entrate_su_carta.sql"));
        var atteso = prima.Replace(tolte, "").Replace(precede, precede + aggiunte);

        Assert.NotEqual(prima, dopo);
        Assert.Equal(atteso, dopo);
    }

    // Una chiave vera nel repository sarebbe pubblica: nella migration e nello script ce ne sono solo i prefissi.
    [Theory]
    [InlineData("20261221900000_api_agente.sql", "2026-12-21_api-agente_in_produzione-supabase.sql")]
    [InlineData("20261222100000_tetto_entrate_agente.sql", "2026-12-22_tetto-entrate-agente_in_produzione-supabase.sql")]
    [InlineData("20261222200000_entrate_su_carta.sql", "2026-12-22_entrate-su-carta_in_produzione-supabase.sql")]
    [InlineData("20261222300000_obiettivi_da_parte.sql", "2026-12-22_obiettivi-da-parte_in_produzione-supabase.sql")]
    public void Ne_la_migration_ne_lo_script_di_produzione_contengono_una_chiave(string migration, string script)
    {
        Assert.DoesNotMatch(@"eton_ak_[0-9a-fA-F]+", MigrationAgente.Leggi("supabase", "migrations", migration));
        Assert.DoesNotMatch(@"eton_ak_[0-9a-fA-F]+", MigrationAgente.Script(script));
    }
}
