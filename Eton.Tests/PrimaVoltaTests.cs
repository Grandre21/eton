using Eton.Services;

namespace Eton.Tests;

public class PrimaVoltaTests
{
    private static readonly DateTime SeiDicembre = new(2026, 12, 6);

    [Fact]
    public void Il_31_cade_l_ultimo_giorno_del_mese()
    {
        Assert.Equal(new DateTime(2026, 11, 30), PrimaVolta.DataDelMese(31, new DateTime(2026, 11, 10)));
        Assert.Equal(new DateTime(2027, 2, 28), PrimaVolta.DataDelMese(30, new DateTime(2027, 2, 1)));
        Assert.Equal(new DateTime(2028, 2, 29), PrimaVolta.DataDelMese(31, new DateTime(2028, 2, 1)));
        Assert.Equal(new DateTime(2026, 12, 31), PrimaVolta.DataDelMese(31, SeiDicembre));
        Assert.Equal(new DateTime(2026, 11, 30), PrimaVolta.Di(31, new DateTime(2026, 11, 10), null)!.Inizio);
    }

    [Fact]
    public void Oggi_si_segna_subito()
    {
        Assert.Equal(new PrimaVolta(SeiDicembre, SeiDicembre, false), PrimaVolta.Di(6, SeiDicembre, null));

        var fineNovembre = new DateTime(2026, 11, 30);
        Assert.Equal(new PrimaVolta(fineNovembre, fineNovembre, false), PrimaVolta.Di(31, fineNovembre, null));
        Assert.False(PrimaVolta.ChiedeSeGiaUscito(31, fineNovembre));
    }

    [Fact]
    public void Piu_avanti_oggi_non_si_segna_niente()
    {
        Assert.Equal(new PrimaVolta(new DateTime(2026, 12, 15), null, true), PrimaVolta.Di(15, SeiDicembre, null));
        Assert.False(PrimaVolta.ChiedeSeGiaUscito(15, SeiDicembre));
    }

    [Fact]
    public void Gia_passato_senza_risposta_non_si_salva()
    {
        Assert.True(PrimaVolta.ChiedeSeGiaUscito(5, SeiDicembre));
        Assert.False(PrimaVolta.ChiedeSeGiaUscito(6, SeiDicembre));
        Assert.Null(PrimaVolta.Di(5, SeiDicembre, null));
    }

    [Fact]
    public void Gia_uscito_si_segna_col_suo_giorno()
    {
        var cinque = new DateTime(2026, 12, 5);
        Assert.Equal(new PrimaVolta(cinque, cinque, false), PrimaVolta.Di(5, SeiDicembre, true));
    }

    [Fact]
    public void Non_ancora_uscito_resta_da_pagare_a_fine_mese()
        => Assert.Equal(new PrimaVolta(new DateTime(2026, 12, 5), new DateTime(2026, 12, 31), false), PrimaVolta.Di(5, SeiDicembre, false));

    [Fact]
    public void Non_ancora_l_ultimo_del_mese_va_a_domani()
        => Assert.Equal(new PrimaVolta(new DateTime(2026, 12, 5), new DateTime(2027, 1, 1), false),
            PrimaVolta.Di(5, new DateTime(2026, 12, 31), false));
}
