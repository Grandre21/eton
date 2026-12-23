using Eton.Services;
using Eton.Shared;

namespace Eton.Tests;

public class TestiSegnaTests
{
    private static readonly DateTime SeiDicembre = new(2026, 12, 6);

    // Lo spazio duro davanti a € (U+00A0), scritto per esteso perché si veda.
    private const string E = "\u00A0€";

    private static PrimaVolta Prima(int giorno, bool? giaUscito = null) => PrimaVolta.Di(giorno, SeiDicembre, giaUscito)!;

    [Theory]
    [InlineData(34.20, FormaSpesa.UnaVolta, false, null, null, "Segna 34,20\u00A0€")]
    [InlineData(null, FormaSpesa.UnaVolta, false, null, null, "Segna")]
    [InlineData(null, FormaSpesa.Ricorrente, false, 6, null, "Segna")]
    [InlineData(50.00, FormaSpesa.Ricorrente, false, 6, null, "Segna 50,00\u00A0€, e poi ogni mese")]
    [InlineData(50.00, FormaSpesa.Ricorrente, false, 5, true, "Segna 50,00\u00A0€, e poi ogni mese")]
    [InlineData(100.00, FormaSpesa.ARate, false, 6, null, "Segna la prima rata, 33,33\u00A0€")]
    [InlineData(50.00, FormaSpesa.Ricorrente, false, 15, null, "Comincia dal 15 dicembre")]
    [InlineData(50.00, FormaSpesa.Ricorrente, false, 5, null, "È già uscito?")]
    [InlineData(50.00, FormaSpesa.Ricorrente, true, 5, null, "È già arrivato?")]
    [InlineData(50.00, FormaSpesa.Ricorrente, false, 5, false, "Metti fra quelle da pagare")]
    [InlineData(50.00, FormaSpesa.Ricorrente, true, 5, false, "Metti fra quelle da ricevere")]
    public void Il_pulsante_dice_che_cosa_succede(double? importo, FormaSpesa forma, bool entrata, int? giorno, bool? giaUscito, string atteso)
    {
        var prima = giorno is { } g ? PrimaVolta.Di(g, SeiDicembre, giaUscito) : null;

        Assert.Equal(atteso, TestiSegna.Pulsante((decimal?)importo, forma, entrata, prima, forma == FormaSpesa.ARate ? 3 : 0));
    }

    [Fact]
    public void La_guida_dice_che_il_tocco_salva()
    {
        Assert.Equal("Scrivi l'importo, poi tocca una categoria: la spesa si segna subito.",
            TestiSegna.Guida(null, subito: true, pulsante: "Segna"));
        Assert.Equal($"Tocca una categoria: 34,20{E} si segnano subito.",
            TestiSegna.Guida(34.20m, subito: true, pulsante: "Segna"));
        Assert.Equal($"Scegli la categoria, poi tocca «Segna 34,20{E}».",
            TestiSegna.Guida(34.20m, subito: false, pulsante: "Segna 34,20" + E));
        Assert.Equal("Scegli che entrata è, poi tocca «Segna».",
            TestiSegna.Guida(null, subito: false, pulsante: "Segna", entrata: true));
    }

    [Fact]
    public void La_frase_dice_la_prossima_volta()
    {
        Assert.Equal("Ogni mese, il 6. La prima è oggi, la prossima il 6 gennaio.",
            TestiSegna.FraseRipetizione(6, Prima(6), SeiDicembre));
        Assert.Equal("Ogni mese, il 6. La prima rata è oggi, la prossima il 6 gennaio.",
            TestiSegna.FraseRipetizione(6, Prima(6), SeiDicembre, rate: true));
        Assert.Equal("Ogni mese, il 15. La prima è il 15 dicembre: oggi non segno niente.",
            TestiSegna.FraseRipetizione(15, Prima(15), SeiDicembre));
        Assert.Equal("Ogni mese, il 15. La prima rata è il 15 dicembre: oggi non segno niente.",
            TestiSegna.FraseRipetizione(15, Prima(15), SeiDicembre, rate: true));
        Assert.Equal("Ogni mese, il 5. Segno quella del 5 dicembre, la prossima il 5 gennaio.",
            TestiSegna.FraseRipetizione(5, Prima(5, true), SeiDicembre));
        Assert.Equal("Ogni mese, il 5. Questo mese deve ancora uscire: resta fra le cose da pagare.",
            TestiSegna.FraseRipetizione(5, Prima(5, false), SeiDicembre));
        Assert.Equal("Ogni mese, il 5. Questo mese deve ancora arrivare.",
            TestiSegna.FraseRipetizione(5, Prima(5, false), SeiDicembre, entrata: true));
        // Senza la risposta a «È già uscito?» la frase non promette niente.
        Assert.Equal("Ogni mese, il 5.", TestiSegna.FraseRipetizione(5, null, SeiDicembre));
        Assert.Equal("Ogni mese, il 31, o l'ultimo giorno nei mesi più corti. La prima è il 31 dicembre: oggi non segno niente.",
            TestiSegna.FraseRipetizione(31, Prima(31), SeiDicembre));
    }

    [Fact]
    public void La_conferma_dice_carta_categoria_e_quanto_resta()
    {
        Assert.Equal($"Segnati 34,20{E} in Bar, con Revolut. Restano 412,30{E}.",
            TestiSegna.Conferma(34.20m, "Bar", "Revolut", SeiDicembre, SeiDicembre, 412.30m));
        Assert.Equal($"Segnati 34,20{E} in Bar, senza carta, ieri.",
            TestiSegna.Conferma(34.20m, "Bar", null, SeiDicembre.AddDays(-1), SeiDicembre, null));
        Assert.Equal($"Segnati 34,20{E} in Bar, con Revolut, il 15 novembre. Ti mancano 5,00{E}.",
            TestiSegna.Conferma(34.20m, "Bar", "Revolut", new DateTime(2026, 11, 15), SeiDicembre, -5m));
        Assert.Equal($"Segnata un'entrata di 100,00{E} su Revolut. Restano 412,30{E}.",
            TestiSegna.Conferma(100m, "Stipendio", "Revolut", SeiDicembre, SeiDicembre, 412.30m, entrata: true));

        Assert.Equal($"Affitto, 500,00{E} il 5 del mese, con Revolut. Prossima: 5 gennaio.",
            TestiSegna.ConfermaRipetizione("Affitto", 500m, 5, "Revolut", Prima(5, true), SeiDicembre));
        Assert.Equal($"Bici, rata 1 di 3 da 33,33{E}, con Revolut. Prossima: 6 gennaio.",
            TestiSegna.ConfermaRipetizione("Bici", 100m, 6, "Revolut", Prima(6), SeiDicembre, rate: 3));
        Assert.Equal($"Affitto, 500,00{E} il 15 del mese, con Revolut. La prima: 15 dicembre.",
            TestiSegna.ConfermaRipetizione("Affitto", 500m, 15, "Revolut", Prima(15), SeiDicembre));
        Assert.Equal($"Bici, 3 rate, con Revolut. La prima: 33,33{E} il 15 dicembre.",
            TestiSegna.ConfermaRipetizione("Bici", 100m, 15, "Revolut", Prima(15), SeiDicembre, rate: 3));

        Assert.Equal("Annullato: tutto come prima.", TestiSegna.ConfermaAnnullata(null));
        Assert.Equal($"Annullato: tutto come prima. Restano 412,30{E}.", TestiSegna.ConfermaAnnullata(412.30m));
    }

    [Fact]
    public void Un_ripetuto_ancora_da_uscire_dice_la_data_del_movimento()
    {
        Assert.Equal($"Affitto, 500,00{E} il 5 del mese, con Revolut. Da pagare il 31 dicembre.",
            TestiSegna.ConfermaRipetizione("Affitto", 500m, 5, "Revolut", Prima(5, false), SeiDicembre));
        Assert.Equal($"Stipendio, 500,00{E} il 5 del mese, con Revolut. Da ricevere il 31 dicembre.",
            TestiSegna.ConfermaRipetizione("Stipendio", 500m, 5, "Revolut", Prima(5, false), SeiDicembre, entrata: true));
        Assert.Equal($"Bici, 3 rate, con Revolut. Da pagare: 33,33{E} il 31 dicembre.",
            TestiSegna.ConfermaRipetizione("Bici", 100m, 5, "Revolut", Prima(5, false), SeiDicembre, rate: 3));
    }
}
