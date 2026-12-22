using Eton.Models;
using Eton.Services;

namespace Eton.Tests;

// L'obiettivo di un salvadanaio: quanto manca, e quanto mettere da parte al mese per arrivarci in tempo.
public class CalcoliObiettivoTests
{
    private static readonly DateTime Oggi = new(2026, 12, 22);

    private static Card Salvadanaio(decimal? obiettivo, DateTime? entro = null)
        => new() { Id = Guid.NewGuid(), Kind = TipoCarta.Risparmio, Obiettivo = obiettivo, ObiettivoEntro = entro };

    [Fact]
    public void Senza_obiettivo_non_c_e_uno_stato()
        => Assert.Null(CalcoliObiettivo.Stato(Salvadanaio(null), 50, Oggi));

    [Fact]
    public void Senza_data_dice_solo_quanto_manca()
        => Assert.Equal(new StatoObiettivo(70, null), CalcoliObiettivo.Stato(Salvadanaio(100), 30, Oggi));

    [Theory]
    [InlineData(100)]
    [InlineData(130)]
    public void Raggiunto_o_superato_non_manca_niente(int saldo)
        => Assert.Equal(new StatoObiettivo(0, null), CalcoliObiettivo.Stato(Salvadanaio(100, new DateTime(2027, 6, 22)), saldo, Oggi));

    [Fact]
    public void Con_la_data_passata_non_c_e_una_quota_al_mese()
        => Assert.Equal(new StatoObiettivo(100, null), CalcoliObiettivo.Stato(Salvadanaio(100, new DateTime(2026, 12, 21)), 0, Oggi));

    [Theory]
    [InlineData(2027, 6, 22, 6)]
    [InlineData(2027, 6, 10, 5)]
    [InlineData(2026, 12, 22, 1)]
    [InlineData(2027, 1, 10, 1)]
    public void Divide_cio_che_manca_per_i_mesi_interi_fino_alla_data(int anno, int mese, int giorno, int mesi)
    {
        var stato = CalcoliObiettivo.Stato(Salvadanaio(600, new DateTime(anno, mese, giorno)), 0, Oggi)!;

        Assert.Equal(600m / mesi, stato.AlMese);
    }

    [Fact]
    public void La_quota_si_arrotonda_per_eccesso_al_centesimo()
        => Assert.Equal(new StatoObiettivo(100, 33.34m), CalcoliObiettivo.Stato(Salvadanaio(100, new DateTime(2027, 3, 22)), 0, Oggi));

    [Fact]
    public void L_ora_di_oggi_non_conta()
    {
        var sera = Oggi.AddHours(23);

        Assert.Equal(100m, CalcoliObiettivo.Stato(Salvadanaio(100, Oggi), 0, sera)!.AlMese);
        Assert.Equal(50m, CalcoliObiettivo.Stato(Salvadanaio(100, new DateTime(2027, 2, 22)), 0, sera)!.AlMese);
    }
}
