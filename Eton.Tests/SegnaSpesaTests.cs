using Eton.Models;
using Eton.Services;
using Eton.Shared;

namespace Eton.Tests;

public class SegnaSpesaTests
{
    [Fact]
    public void L_annullamento_non_e_una_regola()
    {
        var spazio = Guid.NewGuid();

        var esito = EsitoSegna.Annullata(spazio, TipoMovimento.Entrata);

        Assert.True(esito.Annullamento);
        Assert.False(esito.Regola);
        Assert.Null(esito.Creata);
        Assert.Equal(spazio, esito.SpazioId);
        Assert.Equal(TipoMovimento.Entrata, esito.Tipo);

        var piano = EsitoSegna.Piano(spazio, 100m, 3);
        Assert.True(piano.Regola);
        Assert.False(piano.Annullamento);
    }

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
    public void Dopo_un_annuncio_la_pagina_pronta_rende_il_fuoco_una_volta_sola()
    {
        var stato = new SegnaSpesa();
        var rese = 0;
        stato.FuocoDaRendere += () => rese++;

        stato.PaginaPronta();
        Assert.Equal(0, rese);

        stato.Annuncia(EsitoSegna.Piano(Guid.NewGuid(), 100m, 3));
        Assert.Equal(0, rese);

        stato.PaginaPronta();
        stato.PaginaPronta();
        Assert.Equal(1, rese);
    }

    [Fact]
    public void Chi_annuncia_puo_rendere_il_fuoco_da_se()
    {
        var stato = new SegnaSpesa();
        var (sue, delPannello) = (0, 0);
        stato.FuocoDaRendere += () => delPannello++;
        stato.Segnata += _ => { };
        var esito = EsitoSegna.DaRileggere(Guid.NewGuid());

        stato.Annuncia(esito, () => sue++);
        stato.PaginaPronta();
        stato.PaginaPronta();
        Assert.Equal((1, 0), (sue, delPannello));

        stato.Annuncia(esito);
        stato.PaginaPronta();
        Assert.Equal((1, 1), (sue, delPannello));

        stato.Annuncia(esito, () => sue++);
        stato.ScordaFuoco();
        stato.PaginaPronta();
        stato.Annuncia(esito, () => sue++);
        stato.Apri(null);
        stato.Chiudi();
        stato.PaginaPronta();
        Assert.Equal((1, 1), (sue, delPannello));
    }

    [Fact]
    public void Se_nessuna_pagina_rilegge_il_fuoco_di_chi_annuncia_non_resta_in_sospeso()
    {
        var stato = new SegnaSpesa();
        var (sue, delPannello) = (0, 0);
        stato.FuocoDaRendere += () => delPannello++;
        var esito = EsitoSegna.DaRileggere(Guid.NewGuid());

        stato.Annuncia(esito, () => sue++);
        stato.PaginaPronta();
        Assert.Equal((0, 0), (sue, delPannello));

        stato.Segnata += _ => { };
        stato.Annuncia(esito, () => sue++);
        stato.PaginaPronta();
        Assert.Equal((1, 0), (sue, delPannello));
    }

    [Fact]
    public void Riaprire_o_cambiare_pagina_scorda_il_fuoco()
    {
        var stato = new SegnaSpesa();
        var rese = 0;
        stato.FuocoDaRendere += () => rese++;

        stato.Annuncia(EsitoSegna.Piano(Guid.NewGuid(), 100m, 3));
        stato.Apri(null);
        stato.Chiudi();
        stato.PaginaPronta();
        Assert.Equal(0, rese);

        stato.Annuncia(EsitoSegna.Piano(Guid.NewGuid(), 100m, 3));
        stato.ScordaFuoco();
        stato.PaginaPronta();
        Assert.Equal(0, rese);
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
        Assert.Equal("3 rate da 33,33 €, l'ultima da 33,34 €", esito.Dettaglio);
        Assert.True(esito.Regola);
        Assert.Null(esito.Creata);
    }

    [Fact]
    public void L_esito_di_una_ricorrente_dice_la_cadenza()
    {
        var dati = new DatiRegola(12.5m, " Affitto ", "Casa", 1, 5, new DateTime(2026, 12, 5));

        var esito = EsitoSegna.Ricorrente(Guid.NewGuid(), TipoMovimento.Spesa, dati);

        Assert.Equal("Segnata ogni mese", esito.Titolo);
        Assert.Equal("Affitto, ogni mese, il 5", esito.Dettaglio);
        Assert.True(esito.Regola);
    }

    [Fact]
    public void L_esito_nomina_la_carta()
    {
        var spazio = Guid.NewGuid();
        var dati = new DatiRegola(12.5m, " Affitto ", "Casa", 1, 5, new DateTime(2026, 12, 5));

        var singola = EsitoSegna.Singola(spazio, new Expense { Description = "Pane", Amount = 3.5m, Kind = TipoMovimento.Spesa }, "Satispay");
        var piano = EsitoSegna.Piano(spazio, 100m, 3, "Revolut");
        var ricorrente = EsitoSegna.Ricorrente(spazio, TipoMovimento.Spesa, dati, "Revolut");

        Assert.Equal("Pane · 3,50\u00a0€ con Satispay", singola.Dettaglio);
        Assert.Equal("3 rate da 33,33\u00a0€, l'ultima da 33,34\u00a0€, con Revolut", piano.Dettaglio);
        Assert.Equal("Affitto, ogni mese, il 5, con Revolut", ricorrente.Dettaglio);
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

    private static Card Carta(bool principale = false, Guid? fondo = null)
        => new() { Id = Guid.NewGuid(), Name = "Carta", IsPrimary = principale, FundId = fondo };

    private static RecurringExpense Fondo()
        => new() { Id = Guid.NewGuid(), Description = "Satispay", IsFund = true };

    private static VoceCarta Revolut(DateTime? eliminataIl = null)
        => new(new Card { Id = Guid.NewGuid(), Name = "Revolut", Archived = true, EliminataIl = eliminataIl }, null, 0);

    private static VoceCarta RevolutDalDieciSettembre(DateTime? eliminataIl = null)
        => new(new Card { Id = Guid.NewGuid(), Name = "Revolut", OpeningBalanceOn = new DateTime(2026, 9, 10), EliminataIl = eliminataIl }, null, 0);

    // Una spesa con la data prima dell'inizio della carta conta nel mese ma il saldo non la vede
    // (CalcoliCarte parte dal giorno del saldo iniziale): la frase sotto il campo deve dirlo, o chi
    // la segna si aspetta un saldo che non si muove.
    [Fact]
    public void Spiega_di_una_data_prima_dell_inizio_dice_che_il_saldo_non_si_tocca()
    {
        var revolut = RevolutDalDieciSettembre();

        Assert.Equal("Conta nel mese come sempre, ma non tocca il saldo di «Revolut»: la data viene prima del 10/09/2026, il giorno da cui la carta tiene il conto.",
            PagataCon.Spiega(revolut, new DateTime(2026, 9, 9)));

        // Il giorno stesso dell'inizio e la data assente tengono la frase di sempre.
        Assert.Equal("Conta nel mese come sempre, e scala il saldo di «Revolut».", PagataCon.Spiega(revolut, new DateTime(2026, 9, 10)));
        Assert.Equal("Conta nel mese come sempre, e scala il saldo di «Revolut».", PagataCon.Spiega(revolut, null));
        Assert.Equal("Conta nel mese come sempre, e scala il saldo di «Revolut».", PagataCon.Spiega(revolut));

        // Un fondo e una carta eliminata non cambiano frase, qualunque sia la data.
        var fondo = new VoceCarta(null, Fondo(), 0);
        var eliminata = RevolutDalDieciSettembre(new DateTime(2026, 9, 12));
        Assert.StartsWith("Scala quello che resta di «Satispay»", PagataCon.Spiega(fondo, new DateTime(2026, 9, 9)));
        Assert.Equal(PagataCon.Spiega(fondo), PagataCon.Spiega(fondo, new DateTime(2026, 9, 9)));
        Assert.Equal("Conta nel mese come sempre. «Revolut» è stata eliminata, e il suo saldo non si vede più.",
            PagataCon.Spiega(eliminata, new DateTime(2026, 9, 9)));
    }

    [Fact]
    public void SpiegaRate_dice_quali_rate_scalano_il_saldo()
    {
        var revolut = RevolutDalDieciSettembre();

        Assert.Equal("Ogni rata conta nel suo mese e scala il saldo di «Revolut».", PagataCon.SpiegaRate(revolut, new DateTime(2026, 9, 10)));
        Assert.Equal("Ogni rata conta nel suo mese. Le rate con la data prima del 10/09/2026, il giorno da cui la carta tiene il conto, non toccano il saldo di «Revolut»; le altre lo scalano.",
            PagataCon.SpiegaRate(revolut, new DateTime(2026, 9, 9)));
    }

    // Spendere più di quello che resta nel fondo si può, ma lo si dice prima: la frase sparisce
    // quando l'importo entra nel saldo, anche al centesimo. Fra la cifra e «€» c'è uno spazio
    // unificatore (U+00A0), perché la frase non vada a capo lasciando il simbolo da solo.
    [Fact]
    public void SuperaFondo_parla_solo_quando_l_importo_supera_quello_che_resta()
    {
        var fondo = new VoceCarta(null, Fondo(), 12.50m);

        Assert.Null(PagataCon.SuperaFondo(fondo, 12.50m));
        Assert.Null(PagataCon.SuperaFondo(fondo, 3m));
        Assert.Equal("Supera quello che resta di «Satispay»: restano 12,50 €. Puoi segnarla lo stesso.", PagataCon.SuperaFondo(fondo, 12.51m));

        Assert.Equal("Di «Satispay» non resta niente. Puoi segnarla lo stesso.", PagataCon.SuperaFondo(new VoceCarta(null, Fondo(), 0), 0.01m));
        Assert.Equal("Di «Satispay» non resta niente. Puoi segnarla lo stesso.", PagataCon.SuperaFondo(new VoceCarta(null, Fondo(), -5m), 1m));

        Assert.Null(PagataCon.SuperaFondo(RevolutDalDieciSettembre(), 100m));
    }

    [Fact]
    public void Passando_a_rate_il_fondo_lasciato_si_dice_con_la_carta_scelta()
    {
        var fondo = new VoceCarta(null, Fondo(), 0);

        Assert.Equal("A rate si paga solo con una carta, non con un fondo: al posto di «Satispay» ora è scelta «Revolut».",
            PagataCon.FondoLasciato(fondo, Revolut()));
        Assert.Equal("A rate si paga solo con una carta, non con un fondo: al posto di «Satispay» ora è scelto «Contanti o altro».",
            PagataCon.FondoLasciato(fondo, null));

        Assert.Null(PagataCon.FondoLasciato(null, Revolut()));
        Assert.Null(PagataCon.FondoLasciato(new VoceCarta(Carta(), null, 0), Revolut()));
    }

    [Fact]
    public void L_entrata_alza_il_saldo_della_carta()
    {
        var revolut = RevolutDalDieciSettembre();
        var prima = new DateTime(2026, 9, 9);
        var dopo = new DateTime(2026, 9, 10);

        Assert.Equal("Arriva su", PagataCon.Titolo(entrata: true));
        Assert.Equal("Pagata con", PagataCon.Titolo(entrata: false));
        Assert.Equal("Conta nel mese come sempre, e alza il saldo di «Revolut».", PagataCon.Spiega(revolut, dopo, entrata: true));
        Assert.Equal(PagataCon.Spiega(revolut, prima), PagataCon.Spiega(revolut, prima, entrata: true));
        var eliminata = RevolutDalDieciSettembre(new DateTime(2026, 9, 12));
        Assert.Equal(PagataCon.Spiega(eliminata, dopo), PagataCon.Spiega(eliminata, dopo, entrata: true));

        Assert.Equal("Ogni volta conta nel suo mese e alza il saldo di «Revolut».",
            PagataCon.SpiegaRicorrente(revolut, dopo, entrata: true));
        Assert.Equal("Ogni volta conta nel suo mese. Quelle con la data prima del 10/09/2026, il giorno da cui la carta tiene il conto, non toccano il saldo di «Revolut»; le altre lo alzano.",
            PagataCon.SpiegaRicorrente(revolut, prima, entrata: true));
    }

    [Fact]
    public void Per_un_entrata_si_sceglie_solo_una_carta_usabile()
    {
        var fondo = Fondo();
        var archiviata = Carta();
        archiviata.Archived = true;
        var usabile = new VoceCarta(Carta(), null, 0);
        var principale = new VoceCarta(Carta(principale: true), null, 0);
        var voci = new[]
        {
            principale, usabile, new VoceCarta(archiviata, null, 0), new VoceCarta(Carta(fondo: fondo.Id), fondo, 0), new VoceCarta(null, Fondo(), 0)
        };

        foreach (var forma in new[] { FormaSpesa.UnaVolta, FormaSpesa.Ricorrente, FormaSpesa.ARate })
            Assert.Equal([principale, usabile], PagataCon.Sceglibili(voci, forma, entrata: true));

        Assert.Equal("Nessuna carta", PagataCon.TestoNessunaEntrata);
        Assert.Equal(PagataCon.TestoNessunaEntrata, PagataCon.TestoDiNessuna(entrata: true));
        Assert.Equal(PagataCon.TestoNessuna, PagataCon.TestoDiNessuna(entrata: false));
    }

    [Fact]
    public void Etichetta_di_una_carta_eliminata_dice_eliminata_e_non_archiviata()
        => Assert.Equal("Revolut (eliminata)", PagataCon.Etichetta(Revolut(new DateTime(2026, 9, 10))));

    [Fact]
    public void Spiega_di_una_carta_eliminata_non_nomina_il_saldo()
        => Assert.Equal("Conta nel mese come sempre. «Revolut» è stata eliminata, e il suo saldo non si vede più.",
            PagataCon.Spiega(Revolut(new DateTime(2026, 9, 10))));

    [Fact]
    public void Etichetta_e_Spiega_di_una_carta_archiviata_restano_come_prima()
    {
        Assert.Equal("Revolut (nascosta)", PagataCon.Etichetta(Revolut()));
        Assert.Equal("Conta nel mese come sempre, e scala il saldo di «Revolut».", PagataCon.Spiega(Revolut()));
    }

    [Fact]
    public void La_scelta_a_mano_vince_su_tutto()
    {
        var scelta = Carta();
        var altra = Carta();
        var budget = Carta();
        var principale = Carta(principale: true);
        var voci = new[] { scelta, altra, budget, principale }.Select(c => new VoceCarta(c, null, 0)).ToList();

        Assert.Equal(PagataCon.Valore(null, scelta.Id),
            PagataCon.Corrente(PagataCon.Valore(null, scelta.Id), PagataCon.Valore(null, altra.Id), voci, budget));
        Assert.Equal(PagataCon.Nessuna, PagataCon.Corrente(PagataCon.Nessuna, PagataCon.Valore(null, altra.Id), voci, budget));
    }

    [Fact]
    public void Chi_apre_il_pannello_vince_su_budget_e_principale()
    {
        var daChiApre = Carta();
        var budget = Carta();
        var principale = Carta(principale: true);
        var fondo = Fondo();
        var voci = new[] { new VoceCarta(daChiApre, null, 0), new VoceCarta(budget, null, 0), new VoceCarta(principale, null, 0), new VoceCarta(null, fondo, 0) };

        Assert.Equal(PagataCon.Valore(null, daChiApre.Id), PagataCon.Corrente(null, PagataCon.Valore(null, daChiApre.Id), voci, budget));
        Assert.Equal(PagataCon.Valore(fondo.Id, null), PagataCon.Corrente(null, PagataCon.Valore(fondo.Id, null), voci, budget));
    }

    [Fact]
    public void La_carta_del_budget_vince_sulla_principale()
    {
        var budget = Carta();
        var principale = Carta(principale: true);
        var voci = new[] { new VoceCarta(budget, null, 0), new VoceCarta(principale, null, 0) };

        Assert.Equal(PagataCon.Valore(null, budget.Id), PagataCon.Corrente(null, null, voci, budget));
    }

    [Fact]
    public void Senza_altro_si_propone_la_principale()
    {
        var principale = Carta(principale: true);
        var voci = new[] { new VoceCarta(Carta(), null, 0), new VoceCarta(principale, null, 0) };

        Assert.Equal(PagataCon.Valore(null, principale.Id), PagataCon.Corrente(null, null, voci, null));
    }

    [Fact]
    public void Senza_principale_non_si_propone_niente()
    {
        var voci = new[] { new VoceCarta(Carta(), null, 0), new VoceCarta(null, Fondo(), 0) };

        Assert.Equal(PagataCon.Nessuna, PagataCon.Corrente(null, null, voci, null));
    }

    [Fact]
    public void Una_scelta_che_non_c_e_piu_passa_al_gradino_dopo()
    {
        var budget = Carta();
        var principale = Carta(principale: true);
        var sparita = Guid.NewGuid();
        var vociConBudget = new[] { new VoceCarta(budget, null, 0), new VoceCarta(principale, null, 0) };
        var vociSenzaBudget = new[] { new VoceCarta(principale, null, 0) };

        Assert.Equal(PagataCon.Valore(null, budget.Id),
            PagataCon.Corrente(PagataCon.Valore(null, sparita), PagataCon.Valore(null, sparita), vociConBudget, budget));
        Assert.Equal(PagataCon.Valore(null, principale.Id),
            PagataCon.Corrente(PagataCon.Valore(null, sparita), PagataCon.Valore(null, sparita), vociSenzaBudget, budget));
    }

    [Fact]
    public void Una_principale_collegata_a_un_fondo_non_si_propone()
    {
        var fondo = Fondo();
        var principale = Carta(principale: true, fondo: fondo.Id);
        var voci = new[] { new VoceCarta(principale, fondo, 0) };

        Assert.Equal(PagataCon.Nessuna, PagataCon.Corrente(null, null, voci, null));
    }

    [Fact]
    public void Una_carta_collegata_a_un_fondo_si_sceglie_come_il_fondo()
    {
        var fondo = Fondo();
        var collegata = Carta(fondo: fondo.Id);
        var voci = new[] { new VoceCarta(collegata, fondo, 0) };

        Assert.Equal(PagataCon.Valore(fondo.Id, null), PagataCon.Corrente(null, PagataCon.Valore(null, collegata.Id), voci, null));
    }

    [Fact]
    public void L_ultima_carta_usata_vince_sulla_principale_ma_non_sul_budget_ne_su_chi_apre()
    {
        var daChiApre = Carta();
        var budget = Carta();
        var ultima = Carta();
        var principale = Carta(principale: true);
        var voci = new[] { daChiApre, budget, ultima, principale }.Select(c => new VoceCarta(c, null, 0)).ToList();

        Assert.Equal(PagataCon.Valore(null, ultima.Id), PagataCon.Corrente(null, null, voci, null, ultima.Id));
        Assert.Equal(PagataCon.Valore(null, budget.Id), PagataCon.Corrente(null, null, voci, budget, ultima.Id));
        Assert.Equal(PagataCon.Valore(null, daChiApre.Id), PagataCon.Corrente(null, PagataCon.Valore(null, daChiApre.Id), voci, null, ultima.Id));
    }

    [Fact]
    public void Una_scelta_a_mano_vince_sull_ultima_usata()
    {
        var scelta = Carta();
        var ultima = Carta();
        var voci = new[] { new VoceCarta(scelta, null, 0), new VoceCarta(ultima, null, 0) };

        Assert.Equal(PagataCon.Valore(null, scelta.Id), PagataCon.Corrente(PagataCon.Valore(null, scelta.Id), null, voci, null, ultima.Id));
        Assert.Equal(PagataCon.Nessuna, PagataCon.Corrente(PagataCon.Nessuna, null, voci, null, ultima.Id));
    }

    [Fact]
    public void Un_ultima_usata_sparita_archiviata_o_collegata_a_un_fondo_si_ignora()
    {
        var fondo = Fondo();
        var archiviata = Carta();
        archiviata.Archived = true;
        var collegata = Carta(fondo: fondo.Id);
        var principale = Carta(principale: true);
        var voci = new[] { new VoceCarta(archiviata, null, 0), new VoceCarta(collegata, fondo, 0), new VoceCarta(principale, null, 0) };
        var proposta = PagataCon.Valore(null, principale.Id);

        Assert.Equal(proposta, PagataCon.Corrente(null, null, voci, null, Guid.NewGuid()));
        Assert.Equal(proposta, PagataCon.Corrente(null, null, voci, null, archiviata.Id));
        Assert.Equal(proposta, PagataCon.Corrente(null, null, voci, null, collegata.Id));
    }

    [Fact]
    public void Per_una_ricorrente_e_a_rate_si_scelgono_solo_carte_usabili()
    {
        var fondo = Fondo();
        var archiviata = Carta();
        archiviata.Archived = true;
        var usabile = new VoceCarta(Carta(), null, 0);
        var principale = new VoceCarta(Carta(principale: true), null, 0);
        var voci = new[]
        {
            principale, usabile, new VoceCarta(archiviata, null, 0), new VoceCarta(Carta(fondo: fondo.Id), fondo, 0), new VoceCarta(null, Fondo(), 0)
        };

        Assert.Equal(voci, PagataCon.Sceglibili(voci, FormaSpesa.UnaVolta));
        Assert.Equal([principale, usabile], PagataCon.Sceglibili(voci, FormaSpesa.Ricorrente));
        Assert.Equal([principale, usabile], PagataCon.Sceglibili(voci, FormaSpesa.ARate));
    }

    [Fact]
    public void SpiegaRicorrente_dice_quali_volte_scalano_il_saldo()
    {
        var revolut = RevolutDalDieciSettembre();

        Assert.Equal("Ogni volta conta nel suo mese e scala il saldo di «Revolut».", PagataCon.SpiegaRicorrente(revolut, new DateTime(2026, 9, 10)));
        Assert.Equal("Ogni volta conta nel suo mese. Quelle con la data prima del 10/09/2026, il giorno da cui la carta tiene il conto, non toccano il saldo di «Revolut»; le altre lo scalano.",
            PagataCon.SpiegaRicorrente(revolut, new DateTime(2026, 9, 9)));
    }

    [Fact]
    public void Passando_a_ricorrente_il_fondo_lasciato_si_dice()
    {
        var fondo = new VoceCarta(null, Fondo(), 0);

        Assert.Equal("Una spesa di ogni mese si paga solo con una carta, non con un fondo: al posto di «Satispay» ora è scelta «Revolut».",
            PagataCon.FondoLasciato(fondo, Revolut(), FormaSpesa.Ricorrente));
        Assert.Equal("Una spesa di ogni mese si paga solo con una carta, non con un fondo: al posto di «Satispay» ora è scelto «Contanti o altro».",
            PagataCon.FondoLasciato(fondo, null, FormaSpesa.Ricorrente));

        Assert.Null(PagataCon.FondoLasciato(null, Revolut(), FormaSpesa.Ricorrente));
        Assert.Null(PagataCon.FondoLasciato(new VoceCarta(Carta(), null, 0), Revolut(), FormaSpesa.Ricorrente));
    }
}
