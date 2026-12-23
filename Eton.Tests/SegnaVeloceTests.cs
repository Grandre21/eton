using Eton.Models;
using Eton.Services;

namespace Eton.Tests;

public class SegnaVeloceTests
{
    private static readonly IReadOnlyList<string> Spese = CategorieSpesa.Di(TipoMovimento.Spesa, []);

    // Una voce per spesa, come le passa la pagina.
    private static List<string> Usate(params (string Categoria, int Volte)[] conteggi)
        => [.. conteggi.SelectMany(c => Enumerable.Repeat(c.Categoria, c.Volte))];

    private static List<string> TanteSpese()
        => Usate(("Svago", 5), ("Casa", 4), ("Regali", 3), ("Salute", 2), ("Altro", 1));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Una_descrizione_vuota_diventa_la_categoria(string? scritta)
        => Assert.Equal("Casa", SegnaVeloce.Descrizione(scritta, "Casa"));

    [Fact]
    public void Una_descrizione_scritta_resta_senza_spazi_ai_bordi()
        => Assert.Equal("Pizza con Anna", SegnaVeloce.Descrizione("  Pizza con Anna ", "Ristoranti"));

    [Fact]
    public void Con_poche_spese_le_categorie_restano_nell_ordine_di_oggi()
    {
        var vista = SegnaVeloce.Categorie(Spese, Usate(("Altro", SegnaVeloce.SpeseMinime - 1)));

        Assert.Equal(Spese, vista.Testa);
        Assert.Empty(vista.Altre);
    }

    [Fact]
    public void Con_tante_spese_le_piu_usate_stanno_in_testa()
    {
        var vista = SegnaVeloce.Categorie(Spese, TanteSpese());

        Assert.Equal(new[] { "Svago", "Casa", "Regali", "Salute", "Altro" }, vista.Testa);
        Assert.Equal(new[] { "Spesa", "Trasporti", "Ristoranti", "Abbigliamento", "Istruzione" }, vista.Altre);
    }

    [Fact]
    public void A_parita_di_uso_vale_l_ordine_dell_elenco()
    {
        var vista = SegnaVeloce.Categorie(Spese, Usate(("Svago", 4), ("Regali", 3), ("Casa", 3)));

        Assert.Equal(new[] { "Svago", "Casa", "Regali", "Spesa", "Trasporti" }, vista.Testa);
        Assert.Equal(new[] { "Ristoranti", "Salute", "Abbigliamento", "Istruzione", "Altro" }, vista.Altre);
    }

    [Fact]
    public void Le_categorie_fuori_elenco_non_contano()
    {
        var vista = SegnaVeloce.Categorie(Spese, Usate(("Svago", SegnaVeloce.SpeseMinime / 2), ("Tolta", SegnaVeloce.SpeseMinime)));

        Assert.Equal(Spese, vista.Testa);
        Assert.Empty(vista.Altre);
    }

    [Fact]
    public void Un_elenco_corto_non_si_divide()
    {
        var vista = SegnaVeloce.Categorie(CategorieSpesa.Entrate, Usate(("Stipendio", 20), ("Altro", 5)));

        Assert.Equal(CategorieSpesa.Entrate, vista.Testa);
        Assert.Empty(vista.Altre);
    }

    [Fact]
    public void La_scelta_fuori_dalla_testa_resta_visibile()
    {
        var vista = SegnaVeloce.Categorie(Spese, TanteSpese());

        Assert.Equal(vista.Testa.Append("Istruzione"), vista.Mostrate("Istruzione", false));
        Assert.Equal(vista.Testa.Concat(vista.Altre), vista.Mostrate("Istruzione", true));
        Assert.Equal(vista.Testa, vista.Mostrate("Svago", false));
        Assert.Equal(vista.Testa.Concat(vista.Altre), vista.Mostrate("Svago", true));
    }

    private static readonly DateTime Oggi = new(2026, 12, 22);

    [Fact]
    public void Una_data_futura_ricordata_torna_a_oggi()
        => Assert.Equal(Oggi, SegnaVeloce.DataAllApertura(Oggi.AddDays(40), Oggi, false, true));

    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    public void Una_data_passata_ricordata_resta(int giorni)
    {
        var ricordata = Oggi.AddDays(giorni);

        Assert.Equal(ricordata, SegnaVeloce.DataAllApertura(ricordata, Oggi, false, true));
    }

    [Fact]
    public void Una_data_futura_resta_finche_la_voce_e_una_bozza()
    {
        var ricordata = Oggi.AddDays(40);

        Assert.Equal(ricordata, SegnaVeloce.DataAllApertura(ricordata, Oggi, true, false));
    }

    [Fact]
    public void Una_data_vuota_resta_vuota()
        => Assert.Null(SegnaVeloce.DataAllApertura(null, Oggi, true, false));

    [Fact]
    public void Una_bozza_abbandonata_senza_importo_riparte_da_oggi()
    {
        Assert.Equal(Oggi, SegnaVeloce.DataAllApertura(Oggi.AddDays(-1), Oggi, false, false));
        Assert.Equal(Oggi, SegnaVeloce.DataAllApertura(Oggi.AddDays(3), Oggi, false, false));
        Assert.Equal(Oggi, SegnaVeloce.DataAllApertura(null, Oggi, false, false));
    }
}
