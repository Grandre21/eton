using System.Globalization;
using Eton.Services;

namespace Eton.Tests;

public class DenaroTests
{
    // ---------- Prova ----------

    [Fact]
    public void La_virgola_italiana_viene_accettata()
    {
        Assert.True(Denaro.Prova("12,50", out var importo));
        Assert.Equal(12.50m, importo);
    }

    [Fact]
    public void Il_punto_del_tastierino_numerico_viene_accettato()
    {
        Assert.True(Denaro.Prova("12.50", out var importo));
        Assert.Equal(12.50m, importo);
    }

    [Fact]
    public void Un_piu_iniziale_viene_accettato()
    {
        // Una battuta a vuoto sulla tastiera, non un'ambiguità sul segno: il valore che ne esce è
        // lo stesso di "12,50".
        Assert.True(Denaro.Prova("+12,50", out var importo));
        Assert.Equal(12.50m, importo);
    }

    [Theory]
    [InlineData("0")]                // il vincolo del database è amount > 0
    // "-3" supera il parsing: AllowLeadingSign (v. la docstring di Prova) ammette anche il "-"
    // iniziale. A fermarlo non è il parsing ma il controllo su valore <= 0 più sotto nel metodo,
    // la stessa regola del vincolo amount > 0 del database — non un fallimento di lettura. Chi in
    // futuro togliesse AllowLeadingSign "per pulizia" starebbe spostando anche questo controllo.
    [InlineData("-3")]
    [InlineData("12,505")]            // tre decimali: la colonna è numeric(12,2)
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("abc")]
    [InlineData("12,34,56")]          // due virgole: due separatori decimali, non uno
    [InlineData("12 , 50")]           // gli spazi ai bordi si tolgono col Trim, quelli in mezzo no:
                                       // in mezzo a un numero uno spazio è un errore di battitura,
                                       // non una formattazione da tollerare
    public void Valori_non_ammessi_vengono_rifiutati(string testo)
    {
        Assert.False(Denaro.Prova(testo, out var importo));

        // Chi chiama può usare l'out senza guardare il valore di ritorno: un residuo diverso da
        // zero qui finirebbe scritto nel database come se fosse un importo valido.
        Assert.Equal(0m, importo);
    }

    // Il punto delle migliaia si accetta solo se c'è anche la virgola decimale e i gruppi sono
    // regolari (da uno a tre cifre in testa, poi gruppi da tre): è la forma che Testo mostra e che
    // una persona incolla da un estratto conto. Il valore è passato come stringa invariante perché
    // un decimal non può stare in un attributo.
    [Theory]
    [InlineData("1.234,56", "1234.56")]
    [InlineData("12.345,60", "12345.60")]
    [InlineData("1.234,5", "1234.5")]
    [InlineData("1.234.567,89", "1234567.89")]
    [InlineData("+1.234,56", "1234.56")]
    [InlineData(" 1.234,56 ", "1234.56")]
    public void Le_migliaia_col_punto_e_la_virgola_decimale_si_accettano(string testo, string atteso)
    {
        Assert.True(Denaro.Prova(testo, out var importo));
        Assert.Equal(decimal.Parse(atteso, CultureInfo.InvariantCulture), importo);
        Assert.Equal(EsitoImporto.Valido, Denaro.Verifica(testo, out var viaVerifica));
        Assert.Equal(importo, viaVerifica);
    }

    // Caratterizzazione: senza la virgola decimale il punto resta un decimale ("1.234" è a tre
    // decimali, non milleduecento), e con gruppi irregolari o separatori scambiati non si indovina.
    [Theory]
    [InlineData("1.234")]
    [InlineData("1.234.567")]
    [InlineData("12.34,56")]
    [InlineData("1234.567,89")]
    [InlineData("1,234.56")]
    [InlineData("0.123,45")]
    [InlineData("1.234,567")]
    [InlineData("1.23,4")]
    [InlineData("1.234,")]
    [InlineData("12,34,56")]
    public void Migliaia_irregolari_restano_rifiutate(string testo)
    {
        Assert.False(Denaro.Prova(testo, out var importo));
        Assert.Equal(0m, importo);
    }

    [Fact]
    public void Il_valore_piu_alto_rappresentabile_da_numeric_12_2_viene_accettato()
    {
        // numeric(12,2): 12 cifre di precisione meno 2 di scala fanno 10 cifre intere. Questo è
        // l'ultimo valore che il campo può contenere.
        Assert.True(Denaro.Prova("9999999999,99", out var importo));
        Assert.Equal(9999999999.99m, importo);
    }

    [Fact]
    public void Il_primo_valore_che_supera_numeric_12_2_viene_rifiutato()
        // Un'unità in più rispetto al test precedente: la prima cifra che numeric(12,2) non può
        // più contenere.
        => Assert.False(Denaro.Prova("10000000000", out _));

    [Fact]
    public void Il_valore_nullo_viene_rifiutato()
        => Assert.False(Denaro.Prova(null, out _));

    [Fact]
    public void Gli_spazi_intorno_non_danno_fastidio()
    {
        Assert.True(Denaro.Prova(" 12,50 ", out var importo));
        Assert.Equal(12.50m, importo);
    }

    [Fact]
    public void Un_intero_senza_decimali_passa()
    {
        Assert.True(Denaro.Prova("7", out var importo));
        Assert.Equal(7m, importo);
    }

    // ---------- Verifica ----------

    [Theory]
    // Il caso che ha originato tutto: "0" rispetta perfettamente il formato (virgola o punto, al
    // massimo due decimali), quindi non è NonNumerico. A fermarlo è il vincolo amount > 0 del
    // database, non un problema di come è scritto — ed EsitoImporto deve dirlo.
    [InlineData("0", EsitoImporto.NonPositivo)]
    [InlineData("0,00", EsitoImporto.NonPositivo)]
    // Il segno meno viene letto (AllowLeadingSign, v. la docstring di Verifica): a fermarlo è il
    // controllo sul valore più sotto nel metodo, non un fallimento di parsing.
    [InlineData("-3", EsitoImporto.NonPositivo)]
    [InlineData("abc", EsitoImporto.NonNumerico)]
    // Due virgole: non è un numero grande, è una stringa che il parsing non legge affatto. Per
    // questo NonNumerico, non TroppoGrande.
    [InlineData("12,34,56", EsitoImporto.NonNumerico)]
    [InlineData("12,505", EsitoImporto.TroppiDecimali)]
    // Con la sola virgola o un solo gruppo che non è di tre cifre non c'è ambiguità sulle migliaia:
    // restano decimali di troppo, non MigliaiaAmbigue.
    [InlineData("1,234", EsitoImporto.TroppiDecimali)]
    [InlineData("0.123", EsitoImporto.TroppiDecimali)]
    [InlineData("10000000000", EsitoImporto.TroppoGrande)]
    [InlineData(null, EsitoImporto.Vuoto)]
    [InlineData("", EsitoImporto.Vuoto)]
    [InlineData("   ", EsitoImporto.Vuoto)]
    [InlineData("12,50", EsitoImporto.Valido)]
    public void Verifica_distingue_il_motivo_del_rifiuto(string? testo, EsitoImporto atteso)
        => Assert.Equal(atteso, Denaro.Verifica(testo, out _));

    // "1.234" può essere milleduecentotrentaquattro (migliaia all'italiana) o uno e 234 millesimi
    // (punto del tastierino): non si indovina, si chiede di riscriverlo. Il rifiuto è lo stesso di
    // prima, cambia solo la frase che lo accompagna.
    [Theory]
    [InlineData("1.234")]
    [InlineData("+1.234")]
    [InlineData("1.234.567")]
    public void Le_migliaia_senza_decimali_sono_ambigue(string testo)
    {
        Assert.Equal(EsitoImporto.MigliaiaAmbigue, Denaro.Verifica(testo, out var importo));
        Assert.Equal(0m, importo);
    }

    [Fact]
    public void Verifica_di_un_importo_valido_restituisce_anche_il_valore()
    {
        Assert.Equal(EsitoImporto.Valido, Denaro.Verifica("12,50", out var importo));
        Assert.Equal(12.50m, importo);
    }

    [Theory]
    [InlineData("0")]
    [InlineData("0,00")]
    [InlineData("-3")]
    [InlineData("abc")]
    [InlineData("12,34,56")]
    [InlineData("12,505")]
    [InlineData("10000000000")]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Quando_l_esito_non_e_valido_l_importo_resta_zero(string? testo)
    {
        var esito = Denaro.Verifica(testo, out var importo);

        Assert.NotEqual(EsitoImporto.Valido, esito);

        // Chi chiama può usare l'out senza guardare l'esito: un residuo diverso da zero qui
        // finirebbe scritto nel database come se fosse un importo valido. Vale anche per Vuoto,
        // che non è un errore ma comunque non porta con sé nessun valore utilizzabile.
        Assert.Equal(0m, importo);
    }

    // ---------- Testo ----------

    // Questo è il test che conta più di tutti. È precisamente il punto in cui una sostituzione a
    // due passaggi (virgola -> punto, poi punto -> virgola) ritroverebbe i punti che ha appena
    // scritto lei stessa — comprese le migliaia — e produrrebbe "1,284,50" invece di "1.284,50".
    // Sotto il migliaio il difetto non si vede, perché non c'è nessun separatore delle migliaia da
    // scambiare per sbaglio: ecco perché serve un valore sopra i mille per accorgersene.
    [Fact]
    public void Testo_sopra_il_migliaio_mette_il_punto_alle_migliaia_e_la_virgola_ai_decimali()
        => Assert.Equal("1.284,50", Denaro.Testo(1284.50m));

    [Fact]
    public void Testo_di_un_valore_sotto_l_unita_mostra_lo_zero_iniziale()
        => Assert.Equal("0,05", Denaro.Testo(0.05m));

    [Fact]
    public void Testo_con_piu_gruppi_di_migliaia_mette_un_punto_per_gruppo()
        => Assert.Equal("1.000.000,00", Denaro.Testo(1000000m));

    [Fact]
    public void Testo_di_un_intero_mostra_comunque_due_decimali()
        => Assert.Equal("7,00", Denaro.Testo(7m));

    // ---------- TestoDigitabile ----------

    [Fact]
    public void TestoDigitabile_non_mette_il_punto_delle_migliaia()
        => Assert.Equal("1284,50", Denaro.TestoDigitabile(1284.50m));

    // I due decimali sempre presenti non sono cosmesi: chi confronta il testo del campo con
    // quello ricalcolato deve far passare entrambi i lati dalla stessa funzione, e "7" contro
    // "7,00" darebbe una differenza inesistente.
    [Fact]
    public void TestoDigitabile_di_un_intero_mostra_comunque_due_decimali()
        => Assert.Equal("7,00", Denaro.TestoDigitabile(7m));

    [Fact]
    public void TestoDigitabile_non_raggruppa_a_nessuna_scala()
        => Assert.Equal("1000000,00", Denaro.TestoDigitabile(1000000m));

    // È l'invariante su cui si regge Cambiata in SpesaEdit.razor: il campo viene riempito da
    // TestoDigitabile e riconfrontato con TestoDigitabile dello stesso importo, quindi i due lati
    // devono coincidere carattere per carattere o la pagina nasce già "modificata". Un decimal
    // porta con sé una scala oltre al valore: 1284.500m e 1284.5m sono lo stesso numero ma non
    // la stessa rappresentazione. Quale scala abbia spesa.Amount dipende da come PostgREST
    // serializza numeric(12,2), e non è sotto il controllo di questo codice né verificato qui:
    // per questo l'invariante deve reggere per qualunque scala arrivi. È "F2" a normalizzare
    // sempre a due decimali, ciò che la rende vera per costruzione invece che per fortuna.
    [Fact]
    public void TestoDigitabile_non_dipende_dalla_scala_del_decimal()
    {
        Assert.Equal("1284,50", Denaro.TestoDigitabile(1284.5m));
        Assert.Equal("1284,50", Denaro.TestoDigitabile(1284.500m));
        Assert.Equal("1284,00", Denaro.TestoDigitabile(1284m));
        Assert.Equal("7,00", Denaro.TestoDigitabile(7.0m));
    }

    // ---------- andata e ritorno ----------

    // Prova accetta le migliaia all'italiana quando c'è anche la virgola decimale e i gruppi sono
    // regolari, quindi ciò che Testo mostra ("1.284,50") si può rileggere: chi copia un importo
    // dalla pagina e lo incolla in un campo lo ritrova uguale. Il gemello qui sotto copre il
    // campo modificabile, che usa TestoDigitabile e non ha il punto delle migliaia.
    [Fact]
    public void Testo_e_Prova_sono_l_uno_l_inverso_dell_altro_sopra_il_migliaio()
    {
        var testo = Denaro.Testo(1284.50m);

        Assert.Equal("1.284,50", testo);
        Assert.True(Denaro.Prova(testo, out var importo));
        Assert.Equal(1284.50m, importo);
    }

    [Fact]
    public void TestoDigitabile_e_Prova_sono_l_uno_l_inverso_dell_altro_sopra_il_migliaio()
    {
        Assert.True(Denaro.Prova(Denaro.TestoDigitabile(1284.50m), out var importo));
        Assert.Equal(1284.50m, importo);
    }

    [Fact]
    public void TestoDigitabile_e_Prova_sono_l_uno_l_inverso_dell_altro_al_bordo_superiore_di_numeric_12_2()
    {
        // Il bordo superiore di numeric(12,2), il tipo della colonna expenses.amount sul database.
        Assert.True(Denaro.Prova(Denaro.TestoDigitabile(9999999999.99m), out var importo));
        Assert.Equal(9999999999.99m, importo);
    }

    [Fact]
    public void Testo_e_Prova_sono_coerenti_sotto_il_migliaio()
    {
        var testo = Denaro.Testo(12.50m);

        Assert.True(Denaro.Prova(testo, out var importo));
        Assert.Equal(12.50m, importo);
    }
}
