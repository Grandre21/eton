using System.Text.RegularExpressions;
using Eton.Models;
using Eton.Services;

namespace Eton.Tests;

public class CategorieSpesaTests
{
    [Fact]
    public void Una_categoria_vale_solo_per_il_suo_tipo()
    {
        Assert.True(CategorieSpesa.Conosciuta("Stipendio", TipoMovimento.Entrata, []));
        Assert.False(CategorieSpesa.Conosciuta("Stipendio", TipoMovimento.Spesa, []));
        Assert.True(CategorieSpesa.Conosciuta("Casa", TipoMovimento.Spesa, []));
        Assert.False(CategorieSpesa.Conosciuta("Casa", TipoMovimento.Entrata, []));
        Assert.True(CategorieSpesa.Conosciuta("Altro", TipoMovimento.Spesa, []));
        Assert.True(CategorieSpesa.Conosciuta("Altro", TipoMovimento.Entrata, []));
        Assert.Equal(["Stipendio", "Rimborso", "Regalo", "Vendita", "Altro"], CategorieSpesa.Entrate);
        Assert.Equal(CategorieSpesa.Tutte([]).Count, CategorieSpesa.Tutte([]).Distinct().Count());
    }

    [Fact]
    public void L_elenco_non_e_vuoto()
        => Assert.NotEmpty(CategorieSpesa.Elenco);

    [Fact]
    public void L_elenco_non_ha_duplicati()
        => Assert.Equal(CategorieSpesa.Elenco.Count, CategorieSpesa.Elenco.Distinct().Count());

    [Fact]
    public void L_elenco_non_ha_stringhe_vuote_o_di_soli_spazi()
        => Assert.All(CategorieSpesa.Elenco, categoria => Assert.False(string.IsNullOrWhiteSpace(categoria)));

    [Fact]
    public void Una_categoria_dell_elenco_e_conosciuta()
        => Assert.True(CategorieSpesa.Conosciuta("Casa", TipoMovimento.Spesa, []));

    [Fact]
    public void Una_categoria_fuori_dall_elenco_non_e_conosciuta()
        => Assert.False(CategorieSpesa.Conosciuta("Animali", TipoMovimento.Spesa, []));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("spesa")]  // minuscolo: il confronto è ordinale, non case-insensitive
    [InlineData("CASA")]   // tutto maiuscolo: stesso motivo
    public void Varianti_di_maiuscole_e_valori_vuoti_non_sono_conosciuti(string? categoria)
        // Il confronto è ordinale e sensibile alle maiuscole di proposito: le categorie non le
        // digita nessuno, le sceglie da un elenco chiuso mostrato dall'interfaccia a pastiglie.
        // Una variante di maiuscole quindi non è un utente distratto ma un dato arrivato da
        // un'altra strada, e vale la pena che si veda come "sconosciuta" invece di passare.
        => Assert.False(CategorieSpesa.Conosciuta(categoria, TipoMovimento.Spesa, []));

    [Fact]
    public void Le_personali_stanno_fra_le_fisse_e_Altro()
    {
        var elenco = CategorieSpesa.Di(TipoMovimento.Spesa, ["Pranzo lavoro", "Animali"]);

        Assert.Equal(
            [.. CategorieSpesa.Elenco.Where(c => c != "Altro"), "Pranzo lavoro", "Animali", "Altro"],
            elenco);
    }

    [Fact]
    public void Una_personale_e_conosciuta_solo_come_spesa()
    {
        Assert.True(CategorieSpesa.Conosciuta("Pranzo lavoro", TipoMovimento.Spesa, ["Pranzo lavoro"]));
        Assert.False(CategorieSpesa.Conosciuta("Pranzo lavoro", TipoMovimento.Entrata, ["Pranzo lavoro"]));
        Assert.False(CategorieSpesa.Conosciuta("Pranzo lavoro", TipoMovimento.Spesa, []));
        Assert.Equal(CategorieSpesa.Entrate, CategorieSpesa.Di(TipoMovimento.Entrata, ["Pranzo lavoro"]));
    }

    [Fact]
    public void Una_personale_uguale_a_una_fissa_non_si_ripete()
    {
        var elenco = CategorieSpesa.Di(TipoMovimento.Spesa, ["Casa", "Pranzo lavoro", "casa"]);

        Assert.Single(elenco, "Casa");
        Assert.Contains("casa", elenco);
        Assert.Equal(CategorieSpesa.Elenco.Count + 2, elenco.Count);
        Assert.Equal(elenco.Count, elenco.Distinct().Count());

        var tutte = CategorieSpesa.Tutte(["Casa", "Rimborso", "Pranzo lavoro"]);
        Assert.Equal(tutte.Count, tutte.Distinct().Count());
        Assert.Contains("Pranzo lavoro", tutte);
        Assert.Contains("Stipendio", tutte);
    }

    [Theory]
    [InlineData("", "Scrivi il nome della categoria.")]
    [InlineData("Pranzo, lavoro", "Il nome non può contenere virgole.")]
    [InlineData("Pranzo\tlavoro", "Il nome non può contenere virgole.")]
    [InlineData("casa", "Esiste già la categoria «Casa».")]
    [InlineData("ALTRO", "Esiste già la categoria «Altro».")]
    [InlineData("stipendio", "Esiste già la categoria «Stipendio».")]
    [InlineData("pranzo LAVORO", "Esiste già la categoria «Pranzo lavoro».")]
    public void ErroreNome_rifiuta_vuoto_lungo_virgola_e_doppioni_senza_maiuscole(string nome, string messaggio)
        => Assert.Equal(messaggio, CategorieSpesa.ErroreNome(nome, ["Pranzo lavoro", "Animali"]));

    [Fact]
    public void ErroreNome_accetta_un_nome_nuovo()
    {
        Assert.Null(CategorieSpesa.ErroreNome("Palestra", ["Pranzo lavoro"]));
        // Rinominare «Pranzo lavoro» in «pranzo lavoro»: la categoria che si rinomina non è fra le altre.
        Assert.Null(CategorieSpesa.ErroreNome("pranzo lavoro", ["Animali"]));
    }

    [Theory]
    [InlineData(null, false)]
    [InlineData("", false)]
    [InlineData(" Casa", false)]
    [InlineData("Casa ", false)]
    [InlineData("Pranzo,lavoro", false)]
    [InlineData("Pranzo\nlavoro", false)]
    [InlineData("Pranzo lavoro", true)]
    public void NomeBenFormato_rifiuta_spazi_virgole_e_nomi_lunghi(string? testo, bool atteso)
        => Assert.Equal(atteso, CategorieSpesa.NomeBenFormato(testo));

    [Fact]
    public void Il_nome_ammette_NomeMassimo_caratteri_e_non_uno_di_piu()
    {
        var alLimite = new string('a', CategorieSpesa.NomeMassimo);
        var oltre = alLimite + "a";

        Assert.True(CategorieSpesa.NomeBenFormato(alLimite));
        Assert.False(CategorieSpesa.NomeBenFormato(oltre));
        Assert.Null(CategorieSpesa.ErroreNome(alLimite, []));
        Assert.Equal($"Il nome può avere al massimo {CategorieSpesa.NomeMassimo} caratteri.", CategorieSpesa.ErroreNome(oltre, []));
    }

    // TEST DI CARATTERIZZAZIONE: la lista del vincolo expense_categories_name_non_fissa duplica le fisse di C#.
    [Fact]
    public void Le_fisse_coincidono_con_il_vincolo_della_migration()
    {
        var partenza = AppContext.BaseDirectory;
        string? file = null;
        for (var dir = new DirectoryInfo(partenza); dir is not null && file is null; dir = dir.Parent)
        {
            var candidato = Path.Combine(dir.FullName, "supabase", "migrations", "20261215000000_categorie_personali.sql");
            if (File.Exists(candidato))
                file = candidato;
        }
        Assert.True(file is not null, $"Migrazione 20261215000000_categorie_personali.sql non trovata risalendo da {partenza}");

        var testo = File.ReadAllText(file!);
        var vincolo = Regex.Match(testo, @"add constraint expense_categories_name_non_fissa\s+check\s*\((.*?)\);", RegexOptions.Singleline | RegexOptions.IgnoreCase);
        Assert.True(vincolo.Success, "Vincolo expense_categories_name_non_fissa non trovato nella migration");

        var nelVincolo = Regex.Matches(vincolo.Groups[1].Value, "'([^']*)'").Select(m => m.Groups[1].Value).ToHashSet();
        var inCodice = CategorieSpesa.Tutte([]).Select(c => c.ToLowerInvariant()).ToHashSet();

        Assert.Equal(inCodice.Order(StringComparer.Ordinal), nelVincolo.Order(StringComparer.Ordinal));
    }

    [Fact]
    public void Iniziale_prende_il_primo_carattere_intero_anche_con_un_emoji()
    {
        Assert.Equal("C", CategorieSpesa.Iniziale("casa"));
        Assert.Equal("S", CategorieSpesa.Iniziale("  svago"));
        Assert.Equal("?", CategorieSpesa.Iniziale(""));
        Assert.Equal("?", CategorieSpesa.Iniziale(null));
        Assert.Equal("🏠", CategorieSpesa.Iniziale("🏠 Casa"));
    }
}
