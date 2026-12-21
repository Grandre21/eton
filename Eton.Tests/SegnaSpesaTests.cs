using Eton.Models;
using Eton.Services;
using Eton.Shared;

namespace Eton.Tests;

public class SegnaSpesaTests
{
    [Fact]
    public void Apri_porta_il_pannello_ad_aperto_e_avvisa_una_volta_sola()
    {
        var stato = new SegnaSpesa();
        var avvisi = 0;
        stato.Cambiato += () => avvisi++;

        stato.Apri(null, "Casa");
        stato.Apri(null, "Svago");

        Assert.True(stato.Aperto);
        Assert.Equal(1, avvisi);
        Assert.Equal("Casa", stato.Categoria);
    }

    [Fact]
    public void Apri_dal_fondo_porta_il_fondo_e_una_riapertura_senza_lo_toglie()
    {
        var stato = new SegnaSpesa();
        var fondo = Guid.NewGuid();

        stato.Apri(null, fondo: fondo);
        Assert.Equal(fondo, stato.Fondo);

        stato.Chiudi();
        stato.Apri(null);
        Assert.Null(stato.Fondo);
    }

    [Fact]
    public void Apri_dalla_carta_porta_la_carta_e_una_riapertura_senza_la_toglie()
    {
        var stato = new SegnaSpesa();
        var carta = Guid.NewGuid();

        stato.Apri(null, carta: carta);
        Assert.Equal(carta, stato.Carta);
        Assert.Null(stato.Fondo);

        stato.Chiudi();
        stato.Apri(null);
        Assert.Null(stato.Carta);
    }

    [Theory]
    [InlineData("", true)]
    [InlineData("expenses", true)]
    [InlineData("expenses/recurring", true)]
    [InlineData("expenses/recurring/new", true)]
    [InlineData("expenses/budgets", true)]
    [InlineData("expenses/categories", true)]
    [InlineData("expenses/table", true)]
    [InlineData("expenses/00000000-0000-0000-0000-000000000001", true)]
    [InlineData("notes", false)]
    [InlineData("spaces", false)]
    [InlineData("collections", false)]
    [InlineData("profile", false)]
    [InlineData("expensesx", false)]
    public void Il_tasto_fisso_c_e_in_Home_e_in_tutta_l_area_spese(string percorso, bool atteso)
        => Assert.Equal(atteso, SegnaSpesa.TastoIn(percorso));

    [Fact]
    public void Il_fondo_della_pagina_vale_solo_sulla_sua_pagina()
    {
        var stato = new SegnaSpesa();
        var fondo = Guid.NewGuid();
        var altro = Guid.NewGuid();

        Assert.Null(stato.FondoIn($"expenses/recurring/{fondo}"));

        stato.FondoDellaPagina = fondo;

        Assert.Equal(fondo, stato.FondoIn($"expenses/recurring/{fondo}"));
        Assert.Null(stato.FondoIn("expenses/recurring"));
        Assert.Null(stato.FondoIn($"expenses/recurring/{altro}"));
        Assert.Null(stato.FondoIn(""));
    }

    [Fact]
    public void Chiudi_porta_il_pannello_a_chiuso_e_a_pannello_chiuso_non_avvisa()
    {
        var stato = new SegnaSpesa();
        stato.Apri(null);
        var avvisi = 0;
        stato.Cambiato += () => avvisi++;

        stato.Chiudi();
        stato.Chiudi();

        Assert.False(stato.Aperto);
        Assert.Equal(1, avvisi);
    }

    [Fact]
    public void Annuncia_consegna_l_esito_a_chi_ascolta()
    {
        var stato = new SegnaSpesa();
        EsitoSegna? ricevuto = null;
        stato.Segnata += e => ricevuto = e;
        var esito = EsitoSegna.Piano(Guid.NewGuid(), 100m, 3);

        stato.Annuncia(esito);

        Assert.Same(esito, ricevuto);
    }

    [Fact]
    public void L_esito_di_una_spesa_singola_dice_cosa_e_stato_segnato()
    {
        var spazio = Guid.NewGuid();
        var esito = EsitoSegna.Singola(spazio, new Expense { Description = "Pane", Amount = 3.5m, Kind = TipoMovimento.Spesa });

        Assert.Equal("Segnata", esito.Titolo);
        Assert.Equal("Pane · 3,50 €", esito.Dettaglio);
        Assert.False(esito.Regola);
        Assert.Equal(spazio, esito.SpazioId);
    }

    [Fact]
    public void EsitoSegna_spiccioli_cambia_solo_il_testo_dell_avviso()
    {
        var spesa = EsitoSegna.Singola(Guid.NewGuid(), new Expense { Description = "Pane", Amount = 3.1m, Kind = TipoMovimento.Spesa });

        var esito = EsitoSegna.Spiccioli(spesa, 0.90m, "Investimenti");

        Assert.Equal("Spiccioli", esito.Titolo);
        Assert.Equal("0,90 € in Investimenti", esito.Dettaglio);
        Assert.Same(spesa.Creata, esito.Creata);
        Assert.Equal(spesa.Tipo, esito.Tipo);
        Assert.Equal(spesa.SpazioId, esito.SpazioId);
    }

    [Fact]
    public void L_esito_di_un_piano_dice_quante_rate_e_di_quanto()
    {
        var esito = EsitoSegna.Piano(Guid.NewGuid(), 100m, 3);

        Assert.Equal("Piano a rate creato", esito.Titolo);
        Assert.Equal("3 rate da 33,33 €", esito.Dettaglio);
        Assert.True(esito.Regola);
        Assert.Null(esito.Creata);
    }

    [Fact]
    public void L_esito_di_una_ricorrente_dice_la_cadenza()
    {
        var dati = new DatiRegola(12.5m, " Affitto ", "Casa", 1, 5, new DateTime(2026, 12, 5));

        var esito = EsitoSegna.Ricorrente(Guid.NewGuid(), TipoMovimento.Spesa, dati);

        Assert.Equal("Ricorrente creata", esito.Titolo);
        Assert.Equal("Affitto, ogni mese, il 5", esito.Dettaglio);
        Assert.True(esito.Regola);
    }
}

public class PagataConTests
{
    [Fact]
    public void Il_valore_dice_fondo_carta_o_nessuna()
    {
        var fondo = Guid.NewGuid();
        var carta = Guid.NewGuid();

        Assert.Equal(PagataCon.Nessuna, PagataCon.Valore(null, null));
        Assert.Equal("fondo:" + fondo, PagataCon.Valore(fondo, null));
        Assert.Equal("carta:" + carta, PagataCon.Valore(null, carta));
    }

    [Fact]
    public void Il_valore_con_fondo_e_carta_insieme_non_si_puo_scrivere()
        => Assert.Throws<ArgumentException>(() => PagataCon.Valore(Guid.NewGuid(), Guid.NewGuid()));

    [Fact]
    public void Leggi_e_l_inverso_di_Valore()
    {
        var fondo = Guid.NewGuid();
        var carta = Guid.NewGuid();

        Assert.Equal((fondo, (Guid?)null), PagataCon.Leggi(PagataCon.Valore(fondo, null)));
        Assert.Equal(((Guid?)null, carta), PagataCon.Leggi(PagataCon.Valore(null, carta)));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("carta:non-un-guid")]
    [InlineData("fondo:non-un-guid")]
    [InlineData("carta:")]
    [InlineData("banca:00000000-0000-0000-0000-000000000001")]
    [InlineData("00000000-0000-0000-0000-000000000001")]
    public void Leggi_un_valore_che_non_e_nostro_da_nessuno(string? valore)
        => Assert.Equal(((Guid?)null, (Guid?)null), PagataCon.Leggi(valore));
}
