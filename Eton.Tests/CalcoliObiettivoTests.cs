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

    [Fact]
    public void Un_valore_sbagliato_ha_la_sua_frase()
    {
        const string serveLaCifra = "Con una data serve anche la cifra: scrivila, oppure scegli «Non lo so» qui sotto.";
        var data = new DateTime(2027, 6, 30);

        Assert.Null(CalcoliObiettivo.ErroreImporto("", null));
        Assert.Null(CalcoliObiettivo.ErroreImporto("1200", null));
        Assert.Null(CalcoliObiettivo.ErroreImporto("1200", data));
        Assert.Equal(serveLaCifra, CalcoliObiettivo.ErroreImporto("", data));
        Assert.Equal(serveLaCifra, CalcoliObiettivo.ErroreImporto("  ", data));
        foreach (var sbagliato in new[] { "abc", "0" })
        {
            var atteso = Testi.MessaggioImporto(Denaro.Verifica(sbagliato, out _));
            Assert.NotNull(atteso);
            Assert.Equal(atteso, CalcoliObiettivo.ErroreImporto(sbagliato, null));
        }

        Assert.Null(CalcoliObiettivo.Leggi(""));
        Assert.Null(CalcoliObiettivo.Leggi("abc"));
        Assert.Equal(1200.50m, CalcoliObiettivo.Leggi("1200,50"));
    }

    [Fact]
    public void I_mesi_da_scegliere_partono_dal_prossimo_e_tengono_quello_gia_scelto()
    {
        var mesi = CalcoliObiettivo.Mesi(Oggi, null);
        Assert.Equal(36, mesi.Count);
        Assert.Equal(new DateTime(2027, 1, 31), mesi[0]);
        Assert.Equal(new DateTime(2027, 2, 28), mesi[1]);
        Assert.Equal(new DateTime(2029, 12, 31), mesi[^1]);

        var conScelto = CalcoliObiettivo.Mesi(Oggi, new DateTime(2027, 6, 15));
        Assert.Equal(36, conScelto.Count);
        Assert.Contains(new DateTime(2027, 6, 15), conScelto);
        Assert.DoesNotContain(new DateTime(2027, 6, 30), conScelto);

        var passato = CalcoliObiettivo.Mesi(Oggi, new DateTime(2026, 3, 10));
        Assert.Equal(37, passato.Count);
        Assert.Equal(new DateTime(2026, 3, 10), passato[0]);

        var lontano = CalcoliObiettivo.Mesi(Oggi, new DateTime(2035, 5, 1));
        Assert.Equal(37, lontano.Count);
        Assert.Equal(new DateTime(2035, 5, 1), lontano[^1]);
    }

    [Fact]
    public void Il_traguardo_dice_la_cifra_e_il_mese()
    {
        Assert.Null(CalcoliObiettivo.Traguardo(Salvadanaio(null)));
        Assert.Equal("di 1.200,00\u00a0€", CalcoliObiettivo.Traguardo(Salvadanaio(1200)));
        Assert.Equal("di 1.200,00\u00a0€, entro giugno 2027", CalcoliObiettivo.Traguardo(Salvadanaio(1200, new DateTime(2027, 6, 30))));
    }

    [Fact]
    public void A_che_punto_lo_dice_con_calma()
    {
        const string ciSei = "Ci sei: c'è tutto quello che ti serve.";
        var passata = new DateTime(2026, 12, 21);

        Assert.Null(CalcoliObiettivo.AChePunto(Salvadanaio(null), 50, Oggi));
        Assert.Equal(ciSei, CalcoliObiettivo.AChePunto(Salvadanaio(100), 100, Oggi));
        Assert.Equal(ciSei, CalcoliObiettivo.AChePunto(Salvadanaio(100), 130, Oggi));
        Assert.Equal(ciSei, CalcoliObiettivo.AChePunto(Salvadanaio(100, passata), 100, Oggi));
        Assert.Equal("Mancano 70,00\u00a0€.", CalcoliObiettivo.AChePunto(Salvadanaio(100), 30, Oggi));
        Assert.Equal("Mancano 600,00\u00a0€: servirebbero 100,00\u00a0€ al mese.",
            CalcoliObiettivo.AChePunto(Salvadanaio(600, new DateTime(2027, 6, 22)), 0, Oggi));
        Assert.Equal("Mancano 100,00\u00a0€. La data scelta è passata: se vuoi, cambiala da «Modifica».",
            CalcoliObiettivo.AChePunto(Salvadanaio(100, passata), 0, Oggi));
    }

    [Theory]
    [InlineData(100, 0, 0)]
    [InlineData(100, -5, 0)]
    [InlineData(100, 99.99, 99)]
    [InlineData(100, 100, 100)]
    [InlineData(100, 250, 100)]
    public void La_quota_sta_fra_zero_e_cento(int obiettivo, double saldo, int quota)
        => Assert.Equal(quota, CalcoliObiettivo.Quota(obiettivo, (decimal)saldo));
}
