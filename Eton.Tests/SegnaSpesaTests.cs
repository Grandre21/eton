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
