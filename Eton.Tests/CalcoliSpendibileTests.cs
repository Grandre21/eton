using Eton.Models;
using Eton.Services;

namespace Eton.Tests;

// «Puoi ancora spendere»: i saldi delle carte di pagamento, meno le spese fisse e i passaggi da qui a fine mese.
public class CalcoliSpendibileTests
{
    private static readonly DateTime Oggi = new(2026, 9, 20);
    private static readonly Guid Spazio = Guid.NewGuid();
    private static readonly Guid AltroSpazio = Guid.NewGuid();

    private static Card Carta(string nome = "Carta", decimal iniziale = 0, int giornoIniziale = 1, bool archiviata = false,
        Guid? fondo = null, Guid? spazio = null, string tipo = TipoCarta.Pagamento, Card? madre = null)
        => new()
        {
            Id = Guid.NewGuid(), SpaceId = spazio ?? Spazio, Name = nome, OpeningBalance = iniziale,
            OpeningBalanceOn = new DateTime(2026, 9, giornoIniziale), Archived = archiviata, FundId = fondo,
            Kind = tipo, ParentId = madre?.Id
        };

    private static Expense Movimento(Card carta, decimal importo, DateTime data, string tipo = TipoMovimento.Spesa)
        => new()
        {
            Id = Guid.NewGuid(), SpaceId = carta.SpaceId, PaidBy = Guid.NewGuid(), Amount = importo, Description = "movimento",
            Category = "Altro", Kind = tipo, CardId = carta.Id, SpentOn = data, CreatedAt = data
        };

    private static RecurringExpense Regola(Card? carta, decimal importo, int giorno, string descrizione = "Affitto",
        DateTime? inizio = null, DateTime? fine = null, string? scritta = null, string tipo = TipoMovimento.Spesa,
        bool fondo = false, Guid? spazio = null)
        => new()
        {
            Id = Guid.NewGuid(), SpaceId = spazio ?? Spazio, Amount = importo, Description = descrizione, Category = "Altro",
            Kind = tipo, CardId = carta?.Id, EveryMonths = 1, DayOfMonth = giorno, StartsOn = inizio ?? new DateTime(2026, 9, 1),
            EndsOn = fine, MaterializedThrough = scritta, IsFund = fondo
        };

    private static CardTransferRule Passaggio(Card da, Card a, decimal importo, int giorno, string modo = ModoPassaggio.Fisso)
        => new()
        {
            Id = Guid.NewGuid(), SpaceId = da.SpaceId, FromCardId = da.Id, ToCardId = a.Id, Mode = modo, Amount = importo,
            Cadence = CadenzaPassaggio.Mensile, DayOfMonth = giorno, StartsOn = new DateTime(2026, 9, 1)
        };

    private static CardTransfer Trasferimento(Card? da, Card? a, decimal importo, DateTime data)
        => new()
        {
            Id = Guid.NewGuid(), SpaceId = Spazio, FromCardId = da?.Id, ToCardId = a?.Id, Amount = importo, TransferredOn = data,
            CreatedAt = data
        };

    private static DatiCarte Dati(IEnumerable<Card> carte, IEnumerable<RecurringExpense>? regole = null,
        IEnumerable<CardTransferRule>? passaggi = null, IEnumerable<Expense>? spese = null,
        IEnumerable<CardTransfer>? trasferimenti = null)
        => new([.. carte], [.. regole ?? []], [.. trasferimenti ?? []], [.. spese ?? []]) { Passaggi = [.. passaggi ?? []] };

    private static Spendibile Calcola(DatiCarte dati, DateTime? oggi = null)
        => Assert.IsType<Spendibile>(CalcoliSpendibile.Calcola(Spazio, dati, oggi ?? Oggi));

    [Fact]
    public void Senza_carte_di_pagamento_attive_non_c_e_una_cifra()
    {
        var fondo = Regola(null, 50, 5, "Satispay", fondo: true);
        var madre = Carta("Archiviata", archiviata: true);
        var eliminata = Carta("Eliminata", archiviata: true);
        eliminata.EliminataIl = Oggi;
        var dati = Dati(
            [madre, eliminata, Carta("Tessera", fondo: fondo.Id), Carta("Salvadanaio", tipo: TipoCarta.Risparmio, madre: madre),
                Carta("Altrove", spazio: AltroSpazio)],
            [fondo, Regola(null, 30, 5, "Fondo senza carta", fondo: true)]);

        Assert.Null(CalcoliSpendibile.Calcola(Spazio, dati, Oggi));
    }

    [Fact]
    public void Si_contano_solo_le_carte_di_pagamento_attive_e_senza_fondo()
    {
        var x = Carta("X", iniziale: 100);
        var y = Carta("Y", iniziale: 40);
        var eliminata = Carta("Eliminata", iniziale: 9, archiviata: true);
        eliminata.EliminataIl = Oggi;
        var dati = Dati([x, y, eliminata, Carta("Archiviata", iniziale: 7, archiviata: true),
            // La regola del fondo non è fra quelle lette: la tessera resta fuori lo stesso.
            Carta("Tessera", iniziale: 5, fondo: Guid.NewGuid()),
            Carta("Salvadanaio", iniziale: 3, tipo: TipoCarta.Risparmio, madre: x),
            Carta("Altrove", iniziale: 1000, spazio: AltroSpazio)]);

        var s = Calcola(dati);

        Assert.Equal(140m, s.Saldi);
        Assert.Equal(140m, s.Cifra);
        Assert.False(s.SottoZero);
    }

    [Theory]
    [InlineData(2026, 9, 20, 30)]
    [InlineData(2026, 2, 1, 28)]
    [InlineData(2028, 2, 29, 29)]
    public void Si_guarda_fino_all_ultimo_giorno_del_mese(int anno, int mese, int giorno, int ultimo)
        => Assert.Equal(new DateTime(anno, mese, ultimo), Calcola(Dati([Carta()]), new DateTime(anno, mese, giorno, 18, 30, 0)).FinoAl);

    [Fact]
    public void Un_entrata_non_ancora_arrivata_non_si_conta()
    {
        var x = Carta(iniziale: 100);
        var dati = Dati([x], spese:
        [
            Movimento(x, 10, Oggi, TipoMovimento.Entrata),
            Movimento(x, 500, Oggi.AddDays(1), TipoMovimento.Entrata),
            Movimento(x, 4, Oggi.AddDays(1))
        ]);

        var s = Calcola(dati);

        // La spesa futura torna nel saldo e sta fra le fisse: la cifra resta la stessa.
        Assert.Equal(110m, s.Saldi);
        Assert.Equal(106m, s.Cifra);
    }

    [Fact]
    public void Un_entrata_futura_prima_del_saldo_iniziale_non_si_toglie_perche_non_e_nel_saldo()
    {
        var x = Carta(iniziale: 100, giornoIniziale: 25);
        var dati = Dati([x], spese: [Movimento(x, 500, new DateTime(2026, 9, 22), TipoMovimento.Entrata)]);

        Assert.Equal(100m, Calcola(dati).Saldi);
    }

    [Fact]
    public void Un_trasferimento_futuro_che_porta_soldi_da_fuori_dalle_carte_contate_non_si_conta()
    {
        var x = Carta(iniziale: 100);
        var salvadanaio = Carta("Vacanze", iniziale: 40, tipo: TipoCarta.Risparmio, madre: x);
        var dati = Dati([x, salvadanaio], trasferimenti:
        [
            Trasferimento(null, x, 200, Oggi.AddDays(1)),
            Trasferimento(salvadanaio, x, 30, Oggi.AddDays(2))
        ]);

        Assert.Equal(100m, Calcola(dati).Saldi);
    }

    [Fact]
    public void Si_contano_i_trasferimenti_di_oggi_fra_carte_contate_e_in_uscita_verso_una_sezione()
    {
        var x = Carta("X", iniziale: 500);
        var y = Carta("Y", iniziale: 100);
        var salvadanaio = Carta("Vacanze", tipo: TipoCarta.Risparmio, madre: x);
        var dati = Dati([x, y, salvadanaio], trasferimenti:
        [
            Trasferimento(x, y, 50, Oggi.AddDays(1)),
            Trasferimento(null, x, 7, Oggi),
            Trasferimento(x, salvadanaio, 20, Oggi.AddDays(3))
        ]);

        Assert.Equal(587m, Calcola(dati).Saldi);
    }

    [Fact]
    public void Una_ricarica_di_fondo_scaduta_e_non_scritta_sta_fra_le_non_contate()
    {
        var x = Carta(iniziale: 100);
        var fondo = Regola(null, 50, 5, "Satispay", fondo: true);
        // Come le mette fra le spese ExpenseRepository.MovimentiDelFondoAsync.
        var previste = CalcoliRicorrenti.Fondi([], [fondo], fondo.StartsOn, Oggi, Oggi).Righe;

        var s = Calcola(Dati([x], [fondo], spese: previste));

        Assert.Equal(new DateTime(2026, 9, 5), Assert.Single(s.NonContate).SpentOn);
        Assert.Empty(s.Fisse);
        Assert.Equal(100m, s.Cifra);
    }

    [Fact]
    public void Una_ricarica_di_fondo_gia_scritta_non_si_ripropone()
    {
        var x = Carta(iniziale: 100);
        var fondo = Regola(null, 50, 5, "Satispay", fondo: true);
        var scritta = Movimento(x, 50, new DateTime(2026, 9, 5));
        scritta.CardId = null;
        scritta.RecurringId = fondo.Id;
        scritta.RecurringPeriod = new DateTime(2026, 9, 1);

        var s = Calcola(Dati([x], [fondo], spese: [scritta]));

        Assert.Empty(s.NonContate);
        Assert.Equal(100m, s.Cifra);
    }

    [Fact]
    public void Una_prevista_con_carta_gia_nel_saldo_non_si_toglie_due_volte()
    {
        var x = Carta(iniziale: 1000);
        var affitto = Regola(x, 500, 5);
        var previste = CalcoliRicorrenti.Fondi([], [affitto], affitto.StartsOn, Oggi, Oggi).Righe;

        var s = Calcola(Dati([x], [affitto], spese: previste));

        Assert.Empty(s.Fisse);
        Assert.Equal(500m, s.Cifra);
    }

    [Fact]
    public void Le_fisse_sono_le_scadute_non_scritte_e_quelle_in_arrivo_per_data_e_descrizione()
    {
        var x = Carta(iniziale: 1000);
        var dati = Dati([x],
        [
            Regola(x, 30, 25, "Palestra"), Regola(x, 20, 25, "Internet"), Regola(x, 500, 5),
            Regola(x, 8, 30, "Ultimo giorno del mese"), Regola(x, 7, 1, "Ottobre", inizio: new DateTime(2026, 10, 1))
        ]);

        var s = Calcola(dati);

        Assert.Equal(["Affitto", "Internet", "Palestra", "Ultimo giorno del mese"], s.Fisse.Select(f => f.Description));
        Assert.Equal(558m, s.TotaleFisse);
        Assert.Equal(442m, s.Cifra);
        Assert.Empty(s.NonContate);
    }

    [Fact]
    public void Una_fissa_gia_scritta_nel_mese_non_si_toglie_due_volte()
    {
        var x = Carta(iniziale: 1000);
        var affitto = Regola(x, 500, 5, scritta: "2026-09");
        var scritta = Movimento(x, 500, new DateTime(2026, 9, 5));
        scritta.RecurringId = affitto.Id;
        scritta.RecurringPeriod = new DateTime(2026, 9, 1);
        var senzaWatermark = Regola(x, 40, 6, "Luce");
        var luce = Movimento(x, 40, new DateTime(2026, 9, 6));
        luce.RecurringId = senzaWatermark.Id;
        luce.RecurringPeriod = new DateTime(2026, 9, 1);

        var s = Calcola(Dati([x], [affitto, senzaWatermark], spese: [scritta, luce]));

        Assert.Empty(s.Fisse);
        Assert.Equal(460m, s.Cifra);
    }

    [Fact]
    public void Una_scaduta_di_un_mese_passato_non_scritta_si_toglie()
    {
        var x = Carta(iniziale: 1000);
        x.OpeningBalanceOn = new DateTime(2025, 1, 1);
        var dati = Dati([x], [Regola(x, 100, 28, inizio: new DateTime(2025, 6, 1), scritta: "2026-07")]);

        var s = Calcola(dati);

        Assert.Equal([new DateTime(2026, 8, 28), new DateTime(2026, 9, 28)], s.Fisse.Select(f => f.SpentOn));
        Assert.Equal(800m, s.Cifra);
    }

    [Fact]
    public void Il_31_del_mese_cade_nell_ultimo_giorno_e_vale_anche_se_oggi_e_fine_mese()
    {
        var x = Carta(iniziale: 100);
        var fineMese = new DateTime(2026, 9, 30);

        var s = Calcola(Dati([x], [Regola(x, 10, 31)]), fineMese);

        Assert.Equal(fineMese, Assert.Single(s.Fisse).SpentOn);
        Assert.Equal(fineMese, s.FinoAl);
        Assert.Equal(90m, s.Cifra);
    }

    [Fact]
    public void L_ultima_rata_di_un_piano_porta_i_centesimi_avanzati()
    {
        var x = Carta(iniziale: 100);
        var piano = Regola(x, 33.33m, 25, "Telefono", inizio: new DateTime(2026, 7, 25), fine: new DateTime(2026, 9, 25), scritta: "2026-08");
        piano.Installments = 3;
        piano.PlanTotal = 100;

        var s = Calcola(Dati([x], [piano]));

        var rata = Assert.Single(s.Fisse);
        Assert.Equal(33.34m, rata.Amount);
        Assert.Equal("Telefono · rata 3/3", rata.Description);
        Assert.Equal(66.66m, s.Cifra);
    }

    [Fact]
    public void Una_regola_terminata_non_si_toglie()
    {
        var x = Carta(iniziale: 100);
        var finita = Regola(x, 10, 25, inizio: new DateTime(2026, 7, 1), fine: new DateTime(2026, 8, 31), scritta: "2026-08");

        Assert.Empty(Calcola(Dati([x], [finita])).Fisse);
    }

    [Fact]
    public void Regole_di_un_altro_spazio_ed_entrate_ricorrenti_non_contano()
    {
        var x = Carta(iniziale: 100);
        var dati = Dati([x],
        [
            Regola(x, 10, 25, spazio: AltroSpazio),
            Regola(x, 1500, 27, "Stipendio", tipo: TipoMovimento.Entrata),
            Regola(null, 900, 28, "Altra entrata", tipo: TipoMovimento.Entrata)
        ]);

        var s = Calcola(dati);

        Assert.Empty(s.Fisse);
        Assert.Empty(s.NonContate);
        Assert.Equal(100m, s.Cifra);
    }

    [Fact]
    public void Una_fissa_prima_del_saldo_iniziale_non_entra_ne_fra_le_tolte_ne_fra_le_non_contate()
    {
        var x = Carta(iniziale: 100, giornoIniziale: 10);
        var dati = Dati([x], [Regola(x, 10, 9, "Prima"), Regola(x, 20, 10, "Nel giorno")]);

        var s = Calcola(dati);

        Assert.Equal("Nel giorno", Assert.Single(s.Fisse).Description);
        Assert.Empty(s.NonContate);
        Assert.Equal(80m, s.Cifra);
    }

    [Fact]
    public void Le_fisse_che_nasceranno_senza_una_carta_contata_stanno_fra_le_non_contate()
    {
        var x = Carta(iniziale: 100);
        var archiviata = Carta("Archiviata", archiviata: true);
        var eliminata = Carta("Eliminata", archiviata: true);
        eliminata.EliminataIl = Oggi;
        var tessera = Carta("Tessera", fondo: Guid.NewGuid());
        var sezione = Carta("Salvadanaio", tipo: TipoCarta.Risparmio, madre: x);
        var nonLetta = Carta("Non letta");
        var dati = Dati([x, archiviata, eliminata, tessera, sezione],
        [
            Regola(null, 1, 21, "a senza carta"), Regola(archiviata, 2, 22, "b archiviata"), Regola(eliminata, 3, 23, "c eliminata"),
            Regola(tessera, 4, 24, "d tessera"), Regola(sezione, 5, 25, "e sezione"), Regola(nonLetta, 6, 26, "f non letta"),
            Regola(null, 7, 27, "g ricarica", fondo: true)
        ]);

        var s = Calcola(dati);

        Assert.Equal(["a senza carta", "b archiviata", "c eliminata", "d tessera", "e sezione", "f non letta", "g ricarica"],
            s.NonContate.Select(f => f.Description));
        Assert.Empty(s.Fisse);
        Assert.Equal(100m, s.Cifra);
    }

    [Fact]
    public void I_passaggi_verso_una_sezione_si_tolgono_fino_a_fine_mese()
    {
        var x = Carta(iniziale: 500);
        var salvadanaio = Carta("Vacanze", tipo: TipoCarta.Risparmio, madre: x);
        var investimento = Carta("Fondo pensione", tipo: TipoCarta.Investimento, madre: x);
        var dati = Dati([x, salvadanaio, investimento], passaggi: [Passaggio(x, salvadanaio, 50, 25), Passaggio(x, investimento, 30, 30)]);

        var s = Calcola(dati);

        Assert.Equal([50m, 30m], s.Passaggi.Select(p => p.Importo));
        Assert.Equal(80m, s.TotalePassaggi);
        Assert.Equal(420m, s.Cifra);
    }

    [Fact]
    public void Non_si_contano_i_passaggi_fra_carte_di_pagamento_da_un_salvadanaio_o_di_importo_zero()
    {
        var x = Carta("X", iniziale: 500);
        var y = Carta("Y", iniziale: 100);
        var salvadanaio = Carta("Vacanze", iniziale: 40, tipo: TipoCarta.Risparmio, madre: x);
        var dati = Dati([x, y, salvadanaio], passaggi:
        [
            Passaggio(x, y, 50, 25), Passaggio(salvadanaio, x, 20, 26),
            Passaggio(x, salvadanaio, 10, 27, ModoPassaggio.Rabbocco)
        ]);

        var s = Calcola(dati);

        Assert.Empty(s.Passaggi);
        Assert.Equal(600m, s.Cifra);
    }

    [Fact]
    public void Un_passaggio_che_parte_da_una_carta_non_contata_o_prima_del_suo_saldo_iniziale_non_si_toglie()
    {
        var x = Carta("X", iniziale: 500, giornoIniziale: 26);
        var tessera = Carta("Tessera", fondo: Guid.NewGuid());
        var salvadanaio = Carta("Vacanze", tipo: TipoCarta.Risparmio, madre: x);
        var dati = Dati([x, tessera, salvadanaio], passaggi: [Passaggio(x, salvadanaio, 50, 25), Passaggio(tessera, salvadanaio, 30, 27)]);

        var s = Calcola(dati);

        Assert.Empty(s.Passaggi);
        Assert.Equal(500m, s.Cifra);
    }

    [Fact]
    public void Il_saldo_controllato_e_il_piu_vecchio_fra_le_carte_contate()
    {
        var allineata = Carta("Allineata", giornoIniziale: 1);
        allineata.AllineataIl = new DateTime(2026, 9, 15, 10, 0, 0);
        var mai = Carta("Mai", giornoIniziale: 8);
        var fuori = Carta("Archiviata", archiviata: true);
        fuori.AllineataIl = new DateTime(2026, 1, 1);

        Assert.Equal(new DateTime(2026, 9, 8), Calcola(Dati([allineata, mai, fuori])).SaldoControllatoIl);
        mai.AllineataIl = new DateTime(2026, 9, 18, 10, 0, 0);
        Assert.Equal(new DateTime(2026, 9, 15), Calcola(Dati([allineata, mai, fuori])).SaldoControllatoIl);
    }

    [Fact]
    public void La_sottrazione_con_tutto_insieme_torna_al_centesimo_e_va_sotto_zero()
    {
        var x = Carta("X", iniziale: 100.10m);
        var y = Carta("Y", iniziale: -30.05m);
        var salvadanaio = Carta("Vacanze", tipo: TipoCarta.Risparmio, madre: x);
        var dati = Dati([x, y, salvadanaio],
            [Regola(x, 60.02m, 25), Regola(null, 999, 26, "Senza carta")],
            [Passaggio(x, salvadanaio, 20.04m, 28)],
            [Movimento(x, 0.01m, new DateTime(2026, 9, 3)), Movimento(y, 700, new DateTime(2026, 9, 29), TipoMovimento.Entrata)]);

        var s = Calcola(dati);

        Assert.Equal(70.04m, s.Saldi);
        Assert.Equal(60.02m, s.TotaleFisse);
        Assert.Equal(20.04m, s.TotalePassaggi);
        Assert.Equal(-10.02m, s.Cifra);
        Assert.True(s.SottoZero);
        Assert.Single(s.NonContate);
    }

    [Fact]
    public void NonArrivate_dice_quanto_e_lasciato_fuori_dalla_cifra()
    {
        var x = Carta(iniziale: 100);
        var dati = Dati([x],
            spese: [Movimento(x, 500, Oggi.AddDays(1), TipoMovimento.Entrata)],
            trasferimenti: [Trasferimento(null, x, 200, Oggi.AddDays(2))]);

        var s = Calcola(dati);

        Assert.Equal(700m, s.NonArrivate);
        Assert.Equal(100m, s.Saldi);
    }

    [Fact]
    public void Adesso_non_comprende_un_entrata_futura_che_il_saldo_della_carta_conta()
    {
        var x = Carta(iniziale: 474.40m);
        var dati = Dati([x], spese: [Movimento(x, 50, Oggi.AddDays(1), TipoMovimento.Entrata)]);

        var s = Calcola(dati);

        Assert.Equal(524.40m, s.Carte[0].Saldo);
        Assert.Equal(474.40m, s.Adesso[x.Id]);
    }

    [Fact]
    public void Adesso_per_carta_somma_a_Saldi_anche_con_spese_e_spostamenti_futuri()
    {
        var x = Carta("X", iniziale: 1000);
        var y = Carta("Y", iniziale: 100);
        var dati = Dati([x, y],
            spese: [Movimento(x, 30, Oggi.AddDays(6)), Movimento(y, 50, Oggi.AddDays(1), TipoMovimento.Entrata)],
            trasferimenti: [Trasferimento(x, y, 200, Oggi.AddDays(2)), Trasferimento(null, y, 10, Oggi.AddDays(2))]);

        var s = Calcola(dati);

        Assert.Equal(1000m, s.Adesso[x.Id]);
        Assert.Equal(100m, s.Adesso[y.Id]);
        Assert.Equal(1100m, s.Saldi);
        Assert.Equal(0m, s.AltreUsciteFuture);
    }

    [Fact]
    public void Adesso_rimette_anche_le_uscite_future_che_la_cifra_tiene_gia_tolte()
    {
        var x = Carta("X", iniziale: 1000);
        var salvadanaio = Carta("Vacanze", tipo: TipoCarta.Risparmio, madre: x);
        var dati = Dati([x, salvadanaio],
            spese: [Movimento(x, 300, new DateTime(2026, 10, 2)), Movimento(x, 50, Oggi.AddDays(2), TipoMovimento.Entrata)],
            trasferimenti: [Trasferimento(x, salvadanaio, 200, Oggi.AddDays(1))]);

        var s = Calcola(dati);

        Assert.Equal(1000m, s.Adesso[x.Id]);
        Assert.Equal(500m, s.Saldi);
        Assert.Equal(500m, s.AltreUsciteFuture);
        Assert.Equal(500m, s.Cifra);
    }

    [Fact]
    public void Una_spesa_futura_con_carta_sta_fra_le_fisse_e_la_cifra_non_cambia()
    {
        var x = Carta(iniziale: 1000);
        var futura = Movimento(x, 30, Oggi.AddDays(6));
        var dati = Dati([x], [Regola(x, 500, 25)], spese: [Movimento(x, 5, Oggi), futura]);

        var s = Calcola(dati);

        Assert.Equal(995m, s.Saldi);
        Assert.Equal(["Affitto", "movimento"], s.Fisse.Select(f => f.Description));
        Assert.Equal(futura.Id, s.Fisse[1].Id);
        Assert.Empty(s.NonContate);
        Assert.Equal(465m, s.Cifra);
    }

    [Fact]
    public void Una_spesa_futura_senza_carta_sta_fra_le_non_contate()
    {
        var x = Carta(iniziale: 100);
        Expense SenzaCarta(DateTime data, Guid? fondo = null)
        {
            var spesa = Movimento(x, 30, data);
            spesa.CardId = null;
            spesa.FundId = fondo;
            return spesa;
        }
        var futura = SenzaCarta(Oggi.AddDays(3));
        var dati = Dati([x], [Regola(null, 10, 25)],
            spese: [futura, SenzaCarta(Oggi), SenzaCarta(Oggi.AddDays(3), fondo: Guid.NewGuid()), SenzaCarta(new DateTime(2026, 10, 2))]);

        var s = Calcola(dati);

        Assert.Equal(["movimento", "Affitto"], s.NonContate.Select(f => f.Description));
        Assert.Equal(futura.Id, s.NonContate[0].Id);
        Assert.Empty(s.Fisse);
        Assert.Equal(100m, s.Cifra);
    }

    [Fact]
    public void Una_spesa_oltre_la_fine_del_mese_resta_tolta_dal_saldo()
    {
        var x = Carta(iniziale: 100);

        var s = Calcola(Dati([x], spese: [Movimento(x, 30, new DateTime(2026, 10, 2))]));

        Assert.Equal(70m, s.Saldi);
        Assert.Equal(70m, s.Cifra);
        Assert.Empty(s.Fisse);
        Assert.Empty(s.NonContate);
    }
}
