using Eton.Models;
using Eton.Services;

namespace Eton.Tests;

public class ValoriElementoTests
{
    // ---------- DaTesto ----------

    [Fact]
    public void Il_testo_libero_passa_cosi_com_e()
        => Assert.Equal("Vaporart", ValoriElemento.DaTesto("Vaporart", "text"));

    [Fact]
    public void Il_testo_libero_viene_ripulito_dagli_spazi_ai_lati()
        => Assert.Equal("Vaporart", ValoriElemento.DaTesto("  Vaporart  ", "text"));

    [Fact]
    public void Un_testo_vuoto_non_produce_un_valore()
        => Assert.Null(ValoriElemento.DaTesto("", "text"));

    [Fact]
    public void Un_testo_nullo_non_produce_un_valore()
        => Assert.Null(ValoriElemento.DaTesto(null, "text"));

    [Theory]
    [InlineData("12.90")]
    [InlineData("12,90")]   // la virgola decimale non è un dettaglio: è quello che digita chi scrive in italiano
    public void Un_numero_si_riconosce_col_punto_o_con_la_virgola(string input)
        => Assert.Equal(12.90d, ValoriElemento.DaTesto(input, "number"));

    [Theory]
    [InlineData("6,5%", 6.5d)]
    [InlineData("6,5 %", 6.5d)]
    [InlineData("3 €", 3d)]
    [InlineData("€ 3", 3d)]
    public void Un_numero_si_legge_anche_col_simbolo_accanto(string input, double atteso)
        => Assert.Equal(atteso, ValoriElemento.DaTesto(input, "number"));

    [Theory]
    [InlineData("1.500,5", 1500.5d)]
    [InlineData("1.234,56", 1234.56d)]
    [InlineData("1.234.567,8", 1234567.8d)]
    [InlineData("-1.500,5", -1500.5d)]
    [InlineData("1.500,00 €", 1500d)]
    public void Un_numero_con_le_migliaia_e_la_virgola_si_legge(string input, double atteso)
        => Assert.Equal(atteso, ValoriElemento.DaTesto(input, "number"));

    [Theory]
    [InlineData("1.500")]
    [InlineData("12.345")]
    [InlineData("+1.500")]
    [InlineData("1.500 €")]
    [InlineData("1.500.000")]
    public void Un_punto_seguito_da_tre_cifre_e_ambiguo_e_si_ferma(string input)
    {
        // Può essere 1500 (migliaia all'italiana) o 1,5 (decimale all'inglese): indovinare
        // salverebbe in silenzio un valore mille volte sbagliato, quindi si chiede all'utente.
        Assert.Null(ValoriElemento.DaTesto(input, "number"));
        Assert.Contains("migliaia", ValoriElemento.Errore(input, "number"));
    }

    [Theory]
    [InlineData("1.5", 1.5d)]
    [InlineData("0.500", 0.5d)]
    [InlineData("1.50", 1.5d)]
    [InlineData("1234.567", 1234.567d)]
    [InlineData("1500", 1500d)]
    public void Un_punto_che_non_puo_separare_le_migliaia_resta_decimale(string input, double atteso)
        => Assert.Equal(atteso, ValoriElemento.DaTesto(input, "number"));

    [Fact]
    public void Un_numero_non_riconoscibile_non_produce_un_valore()
        => Assert.Null(ValoriElemento.DaTesto("abc", "number"));

    [Theory]
    [InlineData("Infinity")]
    [InlineData("-Infinity")]
    [InlineData("NaN")]
    [InlineData("1e400")]
    public void Un_numero_non_finito_non_e_un_numero(string input)
        // double.TryParse con NumberStyles.Float accetta questi valori, e Newtonsoft serializza
        // un infinito come la stringa "Infinity", cambiando di nascosto il tipo JSON da numero
        // a stringa dentro collection_items.data, e mostrando all'utente una parola inglese in
        // un campo che ovunque altrove è curato per restare in italiano.
        => Assert.Null(ValoriElemento.DaTesto(input, "number"));

    [Fact]
    public void Una_data_gia_in_formato_iso_resta_tale()
        => Assert.Equal("2027-05-01", ValoriElemento.DaTesto("2027-05-01", "date"));

    [Fact]
    public void Una_data_in_formato_italiano_viene_normalizzata_in_iso()
        => Assert.Equal("2027-05-01", ValoriElemento.DaTesto("01/05/2027", "date"));

    [Fact]
    public void Una_data_non_riconoscibile_non_produce_un_valore()
        => Assert.Null(ValoriElemento.DaTesto("non una data", "date"));

    [Theory]
    [InlineData("true", true)]
    [InlineData("false", false)]
    public void Un_booleano_si_riconosce_dal_testo(string input, bool atteso)
        => Assert.Equal(atteso, ValoriElemento.DaTesto(input, "bool"));

    [Fact]
    public void Un_url_legittimo_passa_cosi_com_e()
        => Assert.Equal("https://esempio.it", ValoriElemento.DaTesto("https://esempio.it", "url"));

    [Fact]
    public void Un_url_con_schema_pericoloso_non_produce_un_valore()
        => Assert.Null(ValoriElemento.DaTesto("javascript:alert(1)", "url"));

    [Fact]
    public void Un_indirizzo_senza_schema_si_legge_come_https()
        => Assert.Equal("https://www.example.com", ValoriElemento.DaTesto("www.example.com", "url"));

    [Theory]
    [InlineData("mailto:a@esempio.it")]
    [InlineData("mario@esempio.it")]
    [InlineData("pagina")]
    [InlineData("/pagina")]
    [InlineData("//esempio.it")]
    public void Un_testo_che_non_e_un_indirizzo_web_non_produce_un_collegamento(string input)
        => Assert.Null(ValoriElemento.DaTesto(input, "url"));

    [Theory]
    [InlineData("javascript:1")]
    [InlineData("data:text/html,x")]
    [InlineData("vbscript:x")]
    [InlineData("java\tscript:alert(1)")]
    [InlineData("tel:0612345")]
    public void Uno_schema_diverso_da_http_e_https_non_passa(string input)
        => Assert.Null(ValoriElemento.DaTesto(input, "url"));

    [Fact]
    public void Una_scelta_conserva_gli_spazi_della_sua_opzione()
        // Se gli spazi si perdessero, il valore salvato non combacerebbe più con l'opzione dello schema.
        => Assert.Equal(" 33 cl", ValoriElemento.DaTesto(" 33 cl", "select"));

    // ---------- Testo ----------

    [Fact]
    public void Un_valore_nullo_diventa_stringa_vuota()
        => Assert.Equal("", ValoriElemento.Testo(null, "text"));

    [Fact]
    public void Un_intero_dal_jsonb_arriva_come_int64()
        // Dal jsonb un numero senza decimali torna deserializzato come Int64, non come int: se
        // Testo() lo gestisse solo per int, un prezzo intero romperebbe la scheda.
        => Assert.Equal("6", ValoriElemento.Testo(6L, "number"));

    [Theory]
    [InlineData(12.9d, "12,9")]
    [InlineData(12.5d, "12,5")]
    [InlineData(6.0d, "6")]   // zeri finali inutili non si mostrano, nemmeno il separatore decimale
    public void Un_numero_si_mostra_con_la_virgola_decimale(double valore, string atteso)
        => Assert.Equal(atteso, ValoriElemento.Testo(valore, "number"));

    // Il formato non dipende dalla cultura del browser. Sotto InvariantGlobalization esiste una
    // sola cultura, quindi impostarne una lancerebbe: l'unico modo di avere un'uscita in italiano
    // è scriverne il pattern a mano. Questa prova esiste perché il giorno in cui qualcuno
    // "semplificasse" con un ToString() senza argomenti, il numero uscirebbe col punto e nessun
    // altro test se ne accorgerebbe.
    [Fact]
    public void Il_numero_usa_sempre_la_virgola_indipendentemente_dalla_cultura_del_sistema()
    {
        var testo = ValoriElemento.Testo(12.9d, "number");
        Assert.Contains(",", testo);
        Assert.DoesNotContain(".", testo);
    }

    [Theory]
    [InlineData(true, "Sì")]
    [InlineData(false, "No")]
    public void Un_booleano_si_mostra_in_italiano(bool valore, string atteso)
        => Assert.Equal(atteso, ValoriElemento.Testo(valore, "bool"));

    [Fact]
    public void Una_data_iso_si_mostra_in_formato_italiano()
        => Assert.Equal("01/05/2027", ValoriElemento.Testo("2027-05-01", "date"));

    [Fact]
    public void Una_data_arrivata_come_datetime_si_mostra_in_formato_italiano()
        // Serve davvero: se qualcuno salvasse una stringa ISO con orario, dal database tornerebbe
        // un DateTime (Newtonsoft la riconvertirebbe in fase di lettura), e questa prova documenta
        // che il caso è gestito invece di far esplodere la scheda.
        => Assert.Equal("01/05/2027", ValoriElemento.Testo(new DateTime(2027, 5, 1), "date"));

    // ---------- PerModifica ----------

    [Fact]
    public void Un_valore_nullo_per_la_modifica_diventa_stringa_vuota()
        => Assert.Equal("", ValoriElemento.PerModifica(null, "text"));

    [Theory]
    [InlineData(true, "true")]
    [InlineData(false, "false")]
    public void Un_booleano_per_la_modifica_usa_true_false_non_si_no(bool valore, string atteso)
        // A differenza di Testo (che scrive "Sì"/"No" per lo schermo), PerModifica deve produrre
        // ciò che DaTesto sa rileggere: un editor che ricaricasse con Testo e risalvasse con
        // DaTesto azzererebbe ogni casella Sì/No al primo salvataggio.
        => Assert.Equal(atteso, ValoriElemento.PerModifica(valore, "bool"));

    [Fact]
    public void Un_valore_non_booleano_per_un_campo_bool_diventa_stringa_vuota_per_la_modifica()
        => Assert.Equal("", ValoriElemento.PerModifica("qualcosa", "bool"));

    [Fact]
    public void Un_valore_nullo_per_un_campo_bool_diventa_stringa_vuota_per_la_modifica()
        => Assert.Equal("", ValoriElemento.PerModifica(null, "bool"));

    [Fact]
    public void Un_numero_per_la_modifica_conserva_tutti_i_decimali()
        => Assert.Equal("12,345", ValoriElemento.PerModifica(12.345d, "number"));

    [Fact]
    public void Una_data_iso_per_la_modifica_resta_iso()
        => Assert.Equal("2027-05-01", ValoriElemento.PerModifica("2027-05-01", "date"));

    [Fact]
    public void Una_data_arrivata_come_datetime_per_la_modifica_si_normalizza_in_iso()
        // A differenza di Testo (che la mostrerebbe in italiano), PerModifica deve restituire
        // sempre yyyy-MM-dd: è il formato che il campo HTML type="date" si aspetta e che DaTesto
        // sa rileggere.
        => Assert.Equal("2027-05-01", ValoriElemento.PerModifica(new DateTime(2027, 5, 1), "date"));

    [Theory]
    [InlineData("text", "Vaporart")]
    [InlineData("url", "https://esempio.it")]
    [InlineData("select", "60/40")]
    public void Il_giro_completo_PerModifica_DaTesto_ripropone_lo_stesso_valore_per_i_tipi_testuali(string tipo, string valore)
        => Assert.Equal(valore, ValoriElemento.DaTesto(ValoriElemento.PerModifica(valore, tipo), tipo));

    [Fact]
    public void Il_giro_completo_PerModifica_DaTesto_ripropone_lo_stesso_numero()
        => Assert.Equal(12.9d, ValoriElemento.DaTesto(ValoriElemento.PerModifica(12.9d, "number"), "number"));

    [Fact]
    public void Il_giro_completo_PerModifica_DaTesto_ripropone_la_stessa_data()
        => Assert.Equal("2027-05-01", ValoriElemento.DaTesto(ValoriElemento.PerModifica(new DateTime(2027, 5, 1), "date"), "date"));

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Il_giro_completo_PerModifica_DaTesto_ripropone_lo_stesso_booleano(bool valore)
        => Assert.Equal(valore, ValoriElemento.DaTesto(ValoriElemento.PerModifica(valore, "bool"), "bool"));

    // ---------- Collegamento ----------

    [Theory]
    [InlineData("https://esempio.it", "https://esempio.it")]
    [InlineData(" http://esempio.it/a?b=c ", "http://esempio.it/a?b=c")]
    [InlineData("HTTPS://esempio.it", "HTTPS://esempio.it")]
    [InlineData("www.example.com", "https://www.example.com")]
    [InlineData("esempio.it:8080/x", "https://esempio.it:8080/x")]
    public void Un_collegamento_valido_si_apre(string input, string atteso)
        => Assert.Equal(atteso, ValoriElemento.Collegamento(input));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("javascript:alert(1)")]
    [InlineData(" JaVaScRiPt:alert(1)")]
    [InlineData("java\nscript:alert(1)")]
    [InlineData("data:text/html,x")]
    [InlineData("mailto:a@esempio.it")]
    [InlineData("utente@esempio.it")]
    [InlineData("https://")]
    [InlineData("https:esempio.it")]
    [InlineData("//esempio.it")]
    [InlineData("\\\\esempio.it")]
    [InlineData("ftp://esempio.it")]
    [InlineData("javascript:1.5")]
    [InlineData("a.b:alert(1)")]
    [InlineData("esempio.it:porta/x")]
    [InlineData("esempio.it:99999")]
    public void Un_collegamento_non_web_non_si_apre(string? input)
        => Assert.Null(ValoriElemento.Collegamento(input));

    // ---------- Errore ----------

    [Theory]
    [InlineData("", "number")]
    [InlineData("  ", "url")]
    [InlineData("6,5%", "number")]
    [InlineData("www.example.com", "url")]
    [InlineData("2027-05-01", "date")]
    [InlineData("qualsiasi cosa", "text")]
    [InlineData("Rosso", "select")]
    [InlineData("true", "bool")]
    public void Un_valore_vuoto_o_leggibile_non_ha_errore(string input, string tipo)
        => Assert.Null(ValoriElemento.Errore(input, tipo));

    [Theory]
    [InlineData("circa sei", "number")]
    [InlineData("6 o 7", "number")]
    [InlineData("%", "number")]
    [InlineData("mailto:a@b.it", "url")]
    [InlineData("ieri", "date")]
    public void Un_valore_illeggibile_ha_un_errore(string input, string tipo)
        => Assert.False(string.IsNullOrEmpty(ValoriElemento.Errore(input, tipo)));

    // ---------- DatiDaSalvare ----------

    private static List<CampoDefinizione> Campi(params (string Key, string Type)[] campi)
        => campi.Select(c => new CampoDefinizione { Key = c.Key, Label = c.Key, Type = c.Type }).ToList();

    [Fact]
    public void Un_campo_non_toccato_conserva_il_valore_salvato_cosi_com_e()
    {
        var salvati = new Dictionary<string, object> { ["prezzo"] = 12.345d, ["sito"] = "pagina-vecchia", ["tolto"] = "x" };
        var valori = new Dictionary<string, string> { ["prezzo"] = "12,35", ["sito"] = "pagina-vecchia" };
        var iniziali = new Dictionary<string, string> { ["prezzo"] = "12,35", ["sito"] = "pagina-vecchia" };

        var dati = ValoriElemento.DatiDaSalvare(salvati, Campi(("prezzo", "number"), ("sito", "url")), valori, iniziali);

        Assert.Equal((object)12.345d, dati["prezzo"]);
        Assert.Equal("pagina-vecchia", dati["sito"]);
        Assert.Equal("x", dati["tolto"]);
    }

    [Fact]
    public void Un_numero_ambiguo_gia_salvato_e_non_toccato_resta_com_era()
    {
        // Scritto quando il campo era di testo: ora che il campo è numerico quel "1.500" non si
        // sa più leggere, ma finché l'utente non lo tocca non va né convertito né perso.
        var salvati = new Dictionary<string, object> { ["prezzo"] = "1.500" };
        var valori = new Dictionary<string, string> { ["prezzo"] = "1.500" };
        var iniziali = new Dictionary<string, string> { ["prezzo"] = "1.500" };

        var dati = ValoriElemento.DatiDaSalvare(salvati, Campi(("prezzo", "number")), valori, iniziali);

        Assert.Equal("1.500", dati["prezzo"]);
    }

    [Fact]
    public void Un_campo_cambiato_si_converte_e_uno_svuotato_si_toglie()
    {
        var salvati = new Dictionary<string, object> { ["prezzo"] = 3d, ["marca"] = "A" };
        var valori = new Dictionary<string, string> { ["prezzo"] = "6,5%", ["marca"] = "" };
        var iniziali = new Dictionary<string, string> { ["prezzo"] = "3", ["marca"] = "A" };

        var dati = ValoriElemento.DatiDaSalvare(salvati, Campi(("prezzo", "number"), ("marca", "text")), valori, iniziali);

        Assert.Equal((object)6.5d, dati["prezzo"]);
        Assert.False(dati.ContainsKey("marca"));
        Assert.Equal(2, salvati.Count);
        Assert.Equal((object)3d, salvati["prezzo"]);
        Assert.Equal("A", salvati["marca"]);
    }

    [Fact]
    public void Un_elemento_nuovo_scrive_solo_i_campi_compilati()
    {
        var valori = new Dictionary<string, string> { ["marca"] = "Vaporart", ["note"] = "" };
        var iniziali = new Dictionary<string, string> { ["marca"] = "", ["note"] = "" };

        var dati = ValoriElemento.DatiDaSalvare(null, Campi(("marca", "text"), ("note", "text")), valori, iniziali);

        Assert.Single(dati);
        Assert.Equal("Vaporart", dati["marca"]);
    }
}
