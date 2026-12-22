using Eton.Models;
using Eton.Services;
using Eton.Shared;

namespace Eton.Tests;

public class CalcoliPassaggiTests
{
    private static readonly Guid Spazio = Guid.NewGuid();

    private static Card Carta(string nome = "Carta", decimal iniziale = 0, bool archiviata = false, Guid? fondo = null,
        string tipo = TipoCarta.Pagamento, Card? madre = null)
        => new()
        {
            Id = Guid.NewGuid(), SpaceId = Spazio, Name = nome, OpeningBalance = iniziale, OpeningBalanceOn = new DateTime(2026, 1, 1),
            Archived = archiviata, FundId = fondo, Kind = tipo, ParentId = madre?.Id
        };

    private static Expense Spesa(Card carta, decimal importo, int mese, int giorno)
        => new()
        {
            Id = Guid.NewGuid(), SpaceId = carta.SpaceId, PaidBy = Guid.NewGuid(), Amount = importo, Description = "spesa",
            Category = "Altro", Kind = TipoMovimento.Spesa, CardId = carta.Id, SpentOn = new DateTime(2026, mese, giorno)
        };

    private static CardTransfer Trasferimento(Card? da, Card a, decimal importo, int mese, int giorno, CardTransferRule? regola = null, DateTime? periodo = null)
        => new()
        {
            Id = Guid.NewGuid(), SpaceId = a.SpaceId, FromCardId = da?.Id, ToCardId = a.Id, Amount = importo,
            TransferredOn = new DateTime(2026, mese, giorno), RuleId = regola?.Id, RulePeriod = periodo
        };

    private static CardTransferRule Mensile(Card da, Card a, string modo, decimal importo, int giorno, DateTime inizio, DateTime? materializzato = null)
        => new()
        {
            Id = Guid.NewGuid(), SpaceId = Spazio, FromCardId = da.Id, ToCardId = a.Id, Mode = modo, Amount = importo,
            Cadence = CadenzaPassaggio.Mensile, DayOfMonth = giorno, StartsOn = inizio, MaterializedThrough = materializzato
        };

    private static CardTransferRule Settimanale(Card da, Card a, string modo, decimal importo, int giornoSettimana, DateTime inizio, int settimane = 1)
        => new()
        {
            Id = Guid.NewGuid(), SpaceId = Spazio, FromCardId = da.Id, ToCardId = a.Id, Mode = modo, Amount = importo,
            Cadence = CadenzaPassaggio.Settimanale, Weekday = giornoSettimana, IntervalWeeks = settimane, StartsOn = inizio
        };

    private static CategoryBudget Budget(string categoria, Card carta, DateTime? fine = null)
        => new() { Id = Guid.NewGuid(), SpaceId = Spazio, Category = categoria, StartsOn = new DateTime(2026, 1, 1), EndsOn = fine, CardId = carta.Id };

    private static DatiCarte Dati(IEnumerable<Card> carte, IEnumerable<CardTransferRule> regole,
        IEnumerable<CardTransfer>? trasferimenti = null, IEnumerable<Expense>? spese = null)
        => new([.. carte], [], [.. trasferimenti ?? []], [.. spese ?? []]) { Passaggi = [.. regole] };

    [Fact]
    public void Un_rabbocco_porta_la_carta_di_arrivo_al_tetto()
    {
        var da = Carta("Madre"); var a = Carta("Arrivo", iniziale: 3.50m);
        var regola = Mensile(da, a, ModoPassaggio.Rabbocco, 200, 13, new DateTime(2026, 9, 1));

        var dovuti = CalcoliPassaggi.Dovuti(Spazio, Dati([da, a], [regola]), new DateTime(2026, 9, 20));

        var d = Assert.Single(dovuti);
        Assert.Equal(196.50m, d.Importo);
        Assert.Equal(new DateTime(2026, 9, 13), d.Data);
        Assert.Equal(new DateTime(2026, 9, 1), d.Periodo);
    }

    [Theory]
    [InlineData(200)]
    [InlineData(250)]
    public void Un_rabbocco_con_la_carta_gia_al_tetto_non_trasferisce_niente(int saldo)
    {
        var da = Carta("Madre"); var a = Carta("Arrivo", iniziale: saldo);
        var regola = Mensile(da, a, ModoPassaggio.Rabbocco, 200, 13, new DateTime(2026, 9, 1));

        var dovuti = CalcoliPassaggi.Dovuti(Spazio, Dati([da, a], [regola]), new DateTime(2026, 9, 20));

        Assert.All(dovuti, d => Assert.Equal(0, d.Importo));
    }

    [Fact]
    public void Un_rabbocco_non_conta_le_spese_del_giorno_dovuto()
    {
        var da = Carta("Madre"); var a = Carta("Arrivo", iniziale: 200);
        var regola = Mensile(da, a, ModoPassaggio.Rabbocco, 200, 13, new DateTime(2026, 9, 1));
        var dati = Dati([da, a], [regola], spese: [Spesa(a, 50, 9, 13)]);

        var dovuti = CalcoliPassaggi.Dovuti(Spazio, dati, new DateTime(2026, 9, 20));

        Assert.All(dovuti, d => Assert.Equal(0, d.Importo));
    }

    [Fact]
    public void Il_rabbocco_conta_un_trasferimento_verso_fuori_della_carta_di_arrivo()
    {
        var da = Carta("Madre"); var a = Carta("Arrivo", iniziale: 100);
        var regola = Mensile(da, a, ModoPassaggio.Rabbocco, 100, 13, new DateTime(2026, 9, 1));
        var versoFuori = new CardTransfer
        {
            Id = Guid.NewGuid(), SpaceId = Spazio, FromCardId = a.Id, ToCardId = null, Amount = 30, TransferredOn = new DateTime(2026, 9, 12)
        };

        var dovuti = CalcoliPassaggi.Dovuti(Spazio, Dati([da, a], [regola], [versoFuori]), new DateTime(2026, 9, 20));

        var d = Assert.Single(dovuti);
        Assert.Equal(30m, d.Importo);
    }

    [Fact]
    public void Due_mesi_di_rabbocco_di_seguito_il_secondo_vede_il_primo()
    {
        var da = Carta("Madre"); var a = Carta("Arrivo");
        var regola = Mensile(da, a, ModoPassaggio.Rabbocco, 200, 13, new DateTime(2026, 8, 1));

        var dovuti = CalcoliPassaggi.Dovuti(Spazio, Dati([da, a], [regola]), new DateTime(2026, 9, 20));

        Assert.Equal([200m, 0m], dovuti.Select(d => d.Importo));
        Assert.Equal([new DateTime(2026, 8, 1), new DateTime(2026, 9, 1)], dovuti.Select(d => d.Periodo));
    }

    [Fact]
    public void Due_rabbocchi_verso_la_stessa_carta_nello_stesso_giorno_non_superano_il_tetto()
    {
        var primo = Carta("Madre"); var secondo = Carta("Altra"); var a = Carta("Arrivo");
        var regola1 = Mensile(primo, a, ModoPassaggio.Rabbocco, 200, 13, new DateTime(2026, 9, 1));
        var regola2 = Mensile(secondo, a, ModoPassaggio.Rabbocco, 200, 13, new DateTime(2026, 9, 1));

        var dovuti = CalcoliPassaggi.Dovuti(Spazio, Dati([primo, secondo, a], [regola1, regola2]), new DateTime(2026, 9, 20));

        Assert.Equal(200, dovuti.Where(d => d.Data == new DateTime(2026, 9, 13)).Sum(d => d.Importo));
    }

    [Fact]
    public void Un_fisso_e_un_rabbocco_nello_stesso_giorno_il_rabbocco_vede_il_fisso()
    {
        var primo = Carta("Madre"); var secondo = Carta("Altra"); var a = Carta("Arrivo");
        var fisso = Mensile(primo, a, ModoPassaggio.Fisso, 50, 13, new DateTime(2026, 9, 1));
        var rabbocco = Mensile(secondo, a, ModoPassaggio.Rabbocco, 200, 13, new DateTime(2026, 9, 1));
        fisso.Id = new Guid("00000000-0000-0000-0000-000000000001");
        rabbocco.Id = new Guid("00000000-0000-0000-0000-000000000002");

        var dovuti = CalcoliPassaggi.Dovuti(Spazio, Dati([primo, secondo, a], [rabbocco, fisso]), new DateTime(2026, 9, 20));

        Assert.Equal([50m, 150m], dovuti.Select(d => d.Importo));
    }

    [Fact]
    public void Un_passaggio_gia_scritto_oggi_conta_per_il_rabbocco_dello_stesso_giorno()
    {
        var primo = Carta("Madre"); var secondo = Carta("Altra"); var a = Carta("Arrivo");
        var periodo = new DateTime(2026, 9, 1);
        var fisso = Mensile(primo, a, ModoPassaggio.Fisso, 50, 13, periodo, materializzato: periodo);
        var rabbocco = Mensile(secondo, a, ModoPassaggio.Rabbocco, 200, 13, periodo);
        var scritto = Trasferimento(primo, a, 50, 9, 13, fisso, periodo);

        var dovuti = CalcoliPassaggi.Dovuti(Spazio, Dati([primo, secondo, a], [fisso, rabbocco], [scritto]), new DateTime(2026, 9, 20));

        var d = Assert.Single(dovuti);
        Assert.Equal(rabbocco.Id, d.Regola.Id);
        Assert.Equal(150m, d.Importo);
    }

    [Fact]
    public void Un_passaggio_di_una_regola_eliminata_oggi_conta_per_il_rabbocco_dello_stesso_giorno()
    {
        var primo = Carta("Madre"); var secondo = Carta("Altra"); var a = Carta("Arrivo");
        var periodo = new DateTime(2026, 9, 1);
        var rabbocco = Mensile(secondo, a, ModoPassaggio.Rabbocco, 200, 13, periodo);
        var scritto = Trasferimento(primo, a, 50, 9, 13, regola: null, periodo: periodo);

        var dovuti = CalcoliPassaggi.Dovuti(Spazio, Dati([primo, secondo, a], [rabbocco], [scritto]), new DateTime(2026, 9, 20));

        var d = Assert.Single(dovuti);
        Assert.Equal(150m, d.Importo);
    }

    [Fact]
    public void Un_fisso_mensile_il_31_in_un_mese_di_30_giorni_cade_il_30()
    {
        var da = Carta("Madre"); var a = Carta("Arrivo");
        var regola = Mensile(da, a, ModoPassaggio.Fisso, 40, 31, new DateTime(2026, 9, 1));

        var dovuti = CalcoliPassaggi.Dovuti(Spazio, Dati([da, a], [regola]), new DateTime(2026, 9, 30));

        var d = Assert.Single(dovuti);
        Assert.Equal(new DateTime(2026, 9, 30), d.Data);
        Assert.Equal(40, d.Importo);
    }

    [Fact]
    public void Un_settimanale_il_lunedi_in_giugno_2026_ha_cinque_date()
    {
        var da = Carta("Madre"); var a = Carta("Arrivo");
        var regola = Settimanale(da, a, ModoPassaggio.Fisso, 10, 1, new DateTime(2026, 1, 1));

        var date = CalcoliPassaggi.Date(regola, new DateTime(2026, 6, 1), new DateTime(2026, 6, 30));

        DateTime[] lunedi = [new(2026, 6, 1), new(2026, 6, 8), new(2026, 6, 15), new(2026, 6, 22), new(2026, 6, 29)];
        Assert.Equal(lunedi, date);
        Assert.Equal(lunedi, date.Select(d => CalcoliPassaggi.Periodo(regola, d)));
    }

    [Fact]
    public void Ogni_due_settimane_il_ritmo_parte_dalla_data_di_inizio()
    {
        var da = Carta("Madre"); var a = Carta("Arrivo");
        var regola = Settimanale(da, a, ModoPassaggio.Fisso, 175, 6, new DateTime(2026, 12, 5), settimane: 2);

        var date = CalcoliPassaggi.Date(regola, new DateTime(2026, 12, 1), new DateTime(2027, 1, 31));

        DateTime[] attese = [new(2026, 12, 5), new(2026, 12, 19), new(2027, 1, 2), new(2027, 1, 16), new(2027, 1, 30)];
        Assert.Equal(attese, date);
    }

    [Fact]
    public void Ogni_due_settimane_da_una_data_successiva_mantiene_il_ritmo()
    {
        var da = Carta("Madre"); var a = Carta("Arrivo");
        var regola = Settimanale(da, a, ModoPassaggio.Fisso, 175, 6, new DateTime(2026, 12, 5), settimane: 2);

        Assert.Equal([new DateTime(2026, 12, 19), new DateTime(2027, 1, 2)],
            CalcoliPassaggi.Date(regola, new DateTime(2026, 12, 6), new DateTime(2027, 1, 10)));
        Assert.Empty(CalcoliPassaggi.Date(regola, new DateTime(2026, 12, 12), new DateTime(2026, 12, 18)));
    }

    [Fact]
    public void Ogni_due_settimane_con_inizio_fuori_dal_giorno_parte_dal_primo_giorno_utile()
    {
        var da = Carta("Madre"); var a = Carta("Arrivo");
        var regola = Settimanale(da, a, ModoPassaggio.Fisso, 175, 6, new DateTime(2026, 12, 2), settimane: 2);

        Assert.Equal([new DateTime(2026, 12, 5), new DateTime(2026, 12, 19)],
            CalcoliPassaggi.Date(regola, new DateTime(2026, 12, 1), new DateTime(2026, 12, 31)));
    }

    [Fact]
    public void Ogni_due_settimane_non_genera_doppioni_rigenerando()
    {
        var da = Carta("Madre"); var a = Carta("Arrivo");
        var regola = Settimanale(da, a, ModoPassaggio.Fisso, 175, 6, new DateTime(2026, 12, 5), settimane: 2);

        var dovuti = CalcoliPassaggi.Dovuti(Spazio, Dati([da, a], [regola]), new DateTime(2027, 1, 5));

        Assert.Equal([new DateTime(2026, 12, 5), new DateTime(2026, 12, 19), new DateTime(2027, 1, 2)], dovuti.Select(d => d.Data));
        DateTime[] periodi = [new(2026, 11, 30), new(2026, 12, 14), new(2026, 12, 28)];
        Assert.Equal(periodi, dovuti.Select(d => d.Periodo));

        var scritti = dovuti.Select(d =>
        {
            var t = Trasferimento(da, a, 175, 12, 5, regola, d.Periodo);
            t.TransferredOn = d.Data;
            return t;
        }).ToList();
        regola.MaterializedThrough = new DateTime(2026, 12, 28);

        Assert.Empty(CalcoliPassaggi.Dovuti(Spazio, Dati([da, a], [regola], scritti), new DateTime(2027, 1, 5)));
        var dopo = Assert.Single(CalcoliPassaggi.Dovuti(Spazio, Dati([da, a], [regola], scritti), new DateTime(2027, 1, 16)));
        Assert.Equal(new DateTime(2027, 1, 16), dopo.Data);
    }

    [Fact]
    public void Il_periodo_settimanale_e_il_lunedi_anche_per_la_domenica()
    {
        var da = Carta("Madre"); var a = Carta("Arrivo");
        var regola = Settimanale(da, a, ModoPassaggio.Fisso, 10, 7, new DateTime(2026, 1, 1));

        Assert.Equal(new DateTime(2026, 6, 1), CalcoliPassaggi.Periodo(regola, new DateTime(2026, 6, 7)));
    }

    [Fact]
    public void Dopo_il_watermark_non_si_rigenera()
    {
        var da = Carta("Madre"); var a = Carta("Arrivo");
        var regola = Mensile(da, a, ModoPassaggio.Fisso, 40, 13, new DateTime(2026, 8, 1), materializzato: new DateTime(2026, 9, 1));

        Assert.Empty(CalcoliPassaggi.Dovuti(Spazio, Dati([da, a], [regola]), new DateTime(2026, 9, 20)));
    }

    [Fact]
    public void Un_trasferimento_gia_scritto_per_il_periodo_non_si_duplica_anche_col_watermark_indietro()
    {
        var da = Carta("Madre"); var a = Carta("Arrivo");
        var regola = Mensile(da, a, ModoPassaggio.Fisso, 40, 13, new DateTime(2026, 8, 1));
        var scritto = Trasferimento(da, a, 40, 8, 13, regola, new DateTime(2026, 8, 1));

        var dovuti = CalcoliPassaggi.Dovuti(Spazio, Dati([da, a], [regola], [scritto]), new DateTime(2026, 9, 20));

        var d = Assert.Single(dovuti);
        Assert.Equal(new DateTime(2026, 9, 1), d.Periodo);
    }

    [Fact]
    public void Una_regola_verso_una_carta_archiviata_e_ferma()
    {
        var da = Carta("Madre"); var a = Carta("Arrivo", archiviata: true);
        var regola = Mensile(da, a, ModoPassaggio.Fisso, 40, 13, new DateTime(2026, 9, 1));

        Assert.NotNull(CalcoliPassaggi.MotivoFermo(regola, [da, a]));
        Assert.Empty(CalcoliPassaggi.Dovuti(Spazio, Dati([da, a], [regola]), new DateTime(2026, 9, 20)));
    }

    [Fact]
    public void Una_regola_dalla_carta_archiviata_o_assente_e_ferma()
    {
        var da = Carta("Madre", archiviata: true); var a = Carta("Arrivo");
        var regola = Mensile(da, a, ModoPassaggio.Fisso, 40, 13, new DateTime(2026, 9, 1));

        Assert.NotNull(CalcoliPassaggi.MotivoFermo(regola, [da, a]));
        Assert.NotNull(CalcoliPassaggi.MotivoFermo(regola, [a]));
    }

    [Theory]
    [InlineData(TipoCarta.Risparmio, "il salvadanaio")]
    [InlineData(TipoCarta.Investimento, "l'investimento")]
    public void Un_passaggio_fermo_per_un_salvadanaio_o_un_investimento_archiviato_lo_chiama_col_suo_nome(string tipo, string conArticolo)
    {
        var madre = Carta("Madre");
        var sezione = Carta("Vacanze", archiviata: true, tipo: tipo, madre: madre);

        var versoLaSezione = Mensile(madre, sezione, ModoPassaggio.Fisso, 40, 13, new DateTime(2026, 9, 1));
        Assert.Equal($"Fermo: {conArticolo} di arrivo è nascosto o non c'è più.", CalcoliPassaggi.MotivoFermo(versoLaSezione, [madre, sezione]));

        var dallaSezione = Mensile(sezione, madre, ModoPassaggio.Fisso, 40, 13, new DateTime(2026, 9, 1));
        Assert.Equal($"Fermo: {conArticolo} di partenza è nascosto o non c'è più.", CalcoliPassaggi.MotivoFermo(dallaSezione, [madre, sezione]));
    }

    [Fact]
    public void Un_passaggio_fermo_per_una_carta_archiviata_dice_carta()
    {
        var attiva = Carta("Attiva");
        var archiviata = Carta("Archiviata", archiviata: true);

        var versoLArchiviata = Mensile(attiva, archiviata, ModoPassaggio.Fisso, 40, 13, new DateTime(2026, 9, 1));
        Assert.Equal("Fermo: la carta di arrivo è nascosta o non c'è più.", CalcoliPassaggi.MotivoFermo(versoLArchiviata, [attiva, archiviata]));

        var dallArchiviata = Mensile(archiviata, attiva, ModoPassaggio.Fisso, 40, 13, new DateTime(2026, 9, 1));
        Assert.Equal("Fermo: la carta di partenza è nascosta o non c'è più.", CalcoliPassaggi.MotivoFermo(dallArchiviata, [attiva, archiviata]));

        var altra = Carta("Altra");
        var traDueAttive = Mensile(attiva, altra, ModoPassaggio.Fisso, 40, 13, new DateTime(2026, 9, 1));
        Assert.Equal("Fermo: la carta di partenza è nascosta o non c'è più.", CalcoliPassaggi.MotivoFermo(traDueAttive, [altra]));
        Assert.Equal("Fermo: la carta di arrivo è nascosta o non c'è più.", CalcoliPassaggi.MotivoFermo(traDueAttive, [attiva]));
    }

    [Fact]
    public void Riattivata_la_carta_i_periodi_trascorsi_da_ferma_non_si_generano()
    {
        var da = Carta("Madre"); var a = Carta("Arrivo");
        var regola = Mensile(da, a, ModoPassaggio.Fisso, 40, 13, new DateTime(2026, 8, 1), materializzato: new DateTime(2026, 9, 1));

        a.Archived = true;
        Assert.Empty(CalcoliPassaggi.Dovuti(Spazio, Dati([da, a], [regola]), new DateTime(2026, 12, 5)));

        var saltato = Assert.Single(CalcoliPassaggi.DaSaltare(a.Id, [regola], [da, a], new DateTime(2026, 12, 5)));
        Assert.Same(regola, saltato.Regola);
        Assert.Equal(new DateTime(2026, 11, 1), saltato.Periodo);
        regola.MaterializedThrough = saltato.Periodo;

        a.Archived = false;
        Assert.Empty(CalcoliPassaggi.Dovuti(Spazio, Dati([da, a], [regola]), new DateTime(2026, 12, 5)));

        var d = Assert.Single(CalcoliPassaggi.Dovuti(Spazio, Dati([da, a], [regola]), new DateTime(2026, 12, 20)));
        Assert.Equal(new DateTime(2026, 12, 1), d.Periodo);
    }

    [Fact]
    public void Riattivata_la_carta_di_partenza_i_periodi_trascorsi_da_ferma_non_si_generano()
    {
        var da = Carta("Madre"); var a = Carta("Arrivo");
        var regola = Mensile(da, a, ModoPassaggio.Fisso, 40, 13, new DateTime(2026, 8, 1), materializzato: new DateTime(2026, 9, 1));

        da.Archived = true;
        var saltato = Assert.Single(CalcoliPassaggi.DaSaltare(da.Id, [regola], [da, a], new DateTime(2026, 12, 5)));
        Assert.Equal(new DateTime(2026, 11, 1), saltato.Periodo);
        regola.MaterializedThrough = saltato.Periodo;

        da.Archived = false;
        Assert.Empty(CalcoliPassaggi.Dovuti(Spazio, Dati([da, a], [regola]), new DateTime(2026, 12, 5)));

        var d = Assert.Single(CalcoliPassaggi.Dovuti(Spazio, Dati([da, a], [regola]), new DateTime(2026, 12, 20)));
        Assert.Equal(new DateTime(2026, 12, 1), d.Periodo);
    }

    [Fact]
    public void La_data_di_oggi_e_saltata_e_quella_dopo_si_genera()
    {
        var da = Carta("Madre"); var a = Carta("Arrivo", archiviata: true);
        var regola = Settimanale(da, a, ModoPassaggio.Fisso, 10, 1, new DateTime(2026, 11, 2));
        var oggi = new DateTime(2026, 12, 7);

        var saltato = Assert.Single(CalcoliPassaggi.DaSaltare(a.Id, [regola], [da, a], oggi));
        Assert.Equal(oggi, saltato.Periodo);
        regola.MaterializedThrough = saltato.Periodo;
        a.Archived = false;

        Assert.Empty(CalcoliPassaggi.Dovuti(Spazio, Dati([da, a], [regola]), oggi));
        var dopo = Assert.Single(CalcoliPassaggi.Dovuti(Spazio, Dati([da, a], [regola]), new DateTime(2026, 12, 14)));
        Assert.Equal(new DateTime(2026, 12, 14), dopo.Data);
    }

    [Fact]
    public void Ogni_due_settimane_dopo_il_salto_la_prossima_data_mantiene_il_ritmo()
    {
        var da = Carta("Madre"); var a = Carta("Arrivo", archiviata: true);
        var regola = Settimanale(da, a, ModoPassaggio.Fisso, 175, 6, new DateTime(2026, 12, 5), settimane: 2);

        var saltato = Assert.Single(CalcoliPassaggi.DaSaltare(a.Id, [regola], [da, a], new DateTime(2027, 1, 5)));
        Assert.Equal(new DateTime(2026, 12, 28), saltato.Periodo);
        regola.MaterializedThrough = saltato.Periodo;
        a.Archived = false;

        Assert.Empty(CalcoliPassaggi.Dovuti(Spazio, Dati([da, a], [regola]), new DateTime(2027, 1, 5)));
        Assert.Empty(CalcoliPassaggi.Dovuti(Spazio, Dati([da, a], [regola]), new DateTime(2027, 1, 15)));
        var dopo = Assert.Single(CalcoliPassaggi.Dovuti(Spazio, Dati([da, a], [regola]), new DateTime(2027, 1, 16)));
        Assert.Equal(new DateTime(2027, 1, 16), dopo.Data);
        Assert.Equal(new DateTime(2027, 1, 11), dopo.Periodo);
    }

    [Fact]
    public void Da_saltare_lascia_fuori_le_regole_di_altre_carte_anche_se_ferme()
    {
        var da = Carta("Madre"); var a = Carta("Arrivo", archiviata: true);
        var x = Carta("Altra"); var y = Carta("Altra arrivo", archiviata: true);
        var sua = Mensile(da, a, ModoPassaggio.Fisso, 40, 13, new DateTime(2026, 8, 1));
        var altrui = Mensile(x, y, ModoPassaggio.Fisso, 40, 13, new DateTime(2026, 8, 1));

        var saltati = CalcoliPassaggi.DaSaltare(a.Id, [sua, altrui], [da, a, x, y], new DateTime(2026, 12, 5));

        Assert.Same(sua, Assert.Single(saltati).Regola);
    }

    [Fact]
    public void Da_saltare_lascia_fuori_una_regola_attiva_con_arretrati()
    {
        var da = Carta("Madre"); var a = Carta("Arrivo");
        var regola = Mensile(da, a, ModoPassaggio.Fisso, 40, 13, new DateTime(2026, 8, 1));

        Assert.Empty(CalcoliPassaggi.DaSaltare(a.Id, [regola], [da, a], new DateTime(2026, 12, 5)));
        Assert.NotEmpty(CalcoliPassaggi.Dovuti(Spazio, Dati([da, a], [regola]), new DateTime(2026, 12, 5)));
    }

    [Fact]
    public void Da_saltare_lascia_fuori_una_regola_con_inizio_futuro()
    {
        var da = Carta("Madre"); var a = Carta("Arrivo", archiviata: true);
        var regola = Mensile(da, a, ModoPassaggio.Fisso, 40, 13, new DateTime(2027, 1, 1));

        Assert.Empty(CalcoliPassaggi.DaSaltare(a.Id, [regola], [da, a], new DateTime(2026, 12, 5)));
    }

    [Fact]
    public void Da_saltare_non_porta_mai_il_watermark_indietro()
    {
        var da = Carta("Madre"); var a = Carta("Arrivo", archiviata: true);
        var oggi = new DateTime(2026, 12, 20);
        var allo_stesso_periodo = Mensile(da, a, ModoPassaggio.Fisso, 40, 13, new DateTime(2026, 8, 1), materializzato: new DateTime(2026, 12, 1));
        var oltre = Mensile(da, a, ModoPassaggio.Fisso, 40, 13, new DateTime(2026, 8, 1), materializzato: new DateTime(2027, 2, 1));
        var indietro = Mensile(da, a, ModoPassaggio.Fisso, 40, 13, new DateTime(2026, 8, 1), materializzato: new DateTime(2026, 11, 1));

        var saltati = CalcoliPassaggi.DaSaltare(a.Id, [allo_stesso_periodo, oltre, indietro], [da, a], oggi);

        var s = Assert.Single(saltati);
        Assert.Same(indietro, s.Regola);
        Assert.Equal(new DateTime(2026, 12, 1), s.Periodo);
    }

    [Fact]
    public void Da_saltare_include_la_regola_di_una_sezione_spostata_verso_la_madre_di_prima()
    {
        var vecchia = Carta("Madre di prima"); var nuova = Carta("Madre nuova");
        var sezione = Carta("Salvadanaio", tipo: TipoCarta.Risparmio, madre: nuova);
        var regola = Mensile(sezione, vecchia, ModoPassaggio.Fisso, 40, 13, new DateTime(2026, 8, 1));
        Card[] carte = [vecchia, nuova, sezione];

        Assert.NotNull(CalcoliPassaggi.MotivoFermo(regola, carte));
        var saltato = Assert.Single(CalcoliPassaggi.DaSaltare(sezione.Id, [regola], carte, new DateTime(2026, 12, 5)));
        Assert.Same(regola, saltato.Regola);
        Assert.Equal(new DateTime(2026, 11, 1), saltato.Periodo);
    }

    [Fact]
    public void Archiviando_una_carta_attiva_gli_avvisi_dicono_i_passaggi_che_si_fermano()
    {
        var conto = Carta("Conto"); var casa = Carta("Casa"); var mutuo = Carta("Mutuo");
        var inPartenza = Mensile(conto, casa, ModoPassaggio.Fisso, 40, 13, new DateTime(2026, 8, 1));
        var inArrivo = Settimanale(mutuo, conto, ModoPassaggio.Fisso, 10, 1, new DateTime(2026, 8, 3));
        var dati = Dati([conto, casa, mutuo], [inPartenza, inArrivo]);

        var avvisi = CalcoliPassaggi.AvvisiArchiviazione(conto.Id, dati, [], new DateTime(2026, 12, 5));

        Assert.Equal(2, avvisi.Count);
        Assert.Contains("Se la nascondi, si ferma lo spostamento automatico di 40,00 € verso «Casa» (ogni mese, il 13).", avvisi);
        Assert.Contains("Se la nascondi, si ferma lo spostamento automatico di 10,00 € da «Mutuo» (ogni lunedì).", avvisi);
    }

    [Fact]
    public void Archiviando_gli_avvisi_distinguono_due_passaggi_verso_la_stessa_carta()
    {
        var conto = Carta("Conto"); var casa = Carta("Casa");
        var fisso = Mensile(conto, casa, ModoPassaggio.Fisso, 40, 13, new DateTime(2026, 8, 1));
        var rabbocco = Mensile(conto, casa, ModoPassaggio.Rabbocco, 200, 13, new DateTime(2026, 8, 1));
        var dati = Dati([conto, casa], [fisso, rabbocco]);

        var avvisi = CalcoliPassaggi.AvvisiArchiviazione(conto.Id, dati, [], new DateTime(2026, 12, 5));

        Assert.Equal(2, avvisi.Count);
        Assert.Contains("Se la nascondi, si ferma lo spostamento automatico di 40,00 € verso «Casa» (ogni mese, il 13).", avvisi);
        Assert.Contains("Se la nascondi, si ferma lo spostamento automatico fino a 200,00 € verso «Casa» (ogni mese, il 13).", avvisi);
    }

    [Fact]
    public void Due_passaggi_uguali_danno_una_frase_sola_che_li_conta()
    {
        var conto = Carta("Conto"); var casa = Carta("Casa");
        var primo = Mensile(conto, casa, ModoPassaggio.Fisso, 40, 13, new DateTime(2026, 8, 1));
        var secondo = Mensile(conto, casa, ModoPassaggio.Fisso, 40, 13, new DateTime(2026, 8, 1));
        var dati = Dati([conto, casa], [primo, secondo]);

        var avvisi = CalcoliPassaggi.AvvisiArchiviazione(conto.Id, dati, [], new DateTime(2026, 12, 5));

        var frase = Assert.Single(avvisi);
        Assert.Equal("Se la nascondi, si fermano 2 spostamenti automatici di 40,00 € verso «Casa» (ogni mese, il 13).", frase);
    }

    [Fact]
    public void Un_passaggio_gia_fermo_per_l_altra_carta_non_da_avvisi()
    {
        var conto = Carta("Conto"); var casa = Carta("Casa", archiviata: true);
        var regola = Mensile(conto, casa, ModoPassaggio.Fisso, 40, 13, new DateTime(2026, 8, 1));

        Assert.Empty(CalcoliPassaggi.AvvisiArchiviazione(conto.Id, Dati([conto, casa], [regola]), [], new DateTime(2026, 12, 5)));
    }

    [Fact]
    public void Un_budget_ancora_aperto_collegato_alla_carta_da_un_avviso_e_uno_finito_prima_di_questo_mese_no()
    {
        var conto = Carta("Conto"); var altra = Carta("Altra");
        var oggi = new DateTime(2026, 12, 5);
        CategoryBudget[] budget =
        [
            Budget("Spesa", conto),
            Budget("Svago", conto, fine: new DateTime(2026, 12, 31)),
            Budget("Viaggi", conto, fine: new DateTime(2026, 11, 30)),
            Budget("Auto", altra)
        ];

        var avvisi = CalcoliPassaggi.AvvisiArchiviazione(conto.Id, Dati([conto, altra], []), budget, oggi);

        Assert.Equal(2, avvisi.Count);
        Assert.Contains("Se la nascondi, il limite «Spesa» resterà collegato a questa carta: potrai sceglierne un'altra nel limite.", avvisi);
        Assert.Contains("Se la nascondi, il limite «Svago» resterà collegato a questa carta: potrai sceglierne un'altra nel limite.", avvisi);
    }

    [Fact]
    public void Due_budget_della_stessa_categoria_danno_un_solo_avviso()
    {
        var conto = Carta("Conto");
        CategoryBudget[] budget = [Budget("Spesa", conto), Budget("Spesa", conto, fine: new DateTime(2026, 12, 31))];

        var avvisi = CalcoliPassaggi.AvvisiArchiviazione(conto.Id, Dati([conto], []), budget, new DateTime(2026, 12, 5));

        Assert.Equal(["Se la nascondi, il limite «Spesa» resterà collegato a questa carta: potrai sceglierne un'altra nel limite."], avvisi);
    }

    [Theory]
    [InlineData(TipoCarta.Risparmio, "salvadanaio")]
    [InlineData(TipoCarta.Investimento, "investimento")]
    public void Archiviando_un_salvadanaio_o_un_investimento_gli_avvisi_sono_al_maschile(string tipo, string parola)
    {
        var conto = Carta("Conto");
        var sezione = Carta("Vacanze", tipo: tipo, madre: conto);
        var inArrivo = Mensile(conto, sezione, ModoPassaggio.Fisso, 40, 13, new DateTime(2026, 8, 1));
        var primo = Mensile(sezione, conto, ModoPassaggio.Fisso, 10, 5, new DateTime(2026, 8, 1));
        var secondo = Mensile(sezione, conto, ModoPassaggio.Fisso, 10, 5, new DateTime(2026, 8, 1));
        var dati = Dati([conto, sezione], [inArrivo, primo, secondo]);

        var avvisi = CalcoliPassaggi.AvvisiArchiviazione(sezione.Id, dati, [Budget("Spesa", sezione)], new DateTime(2026, 12, 5));

        Assert.Equal(
        [
            "Se lo nascondi, si ferma lo spostamento automatico di 40,00 € da «Conto» (ogni mese, il 13).",
            "Se lo nascondi, si fermano 2 spostamenti automatici di 10,00 € verso «Conto» (ogni mese, il 5).",
            $"Se lo nascondi, il limite «Spesa» resterà collegato a questo {parola}: potrai scegliere un'altra carta nel limite."
        ], avvisi);
    }

    [Fact]
    public void Riattivando_una_carta_archiviata_con_un_passaggio_che_riprende_l_avviso_e_uno_solo()
    {
        var conto = Carta("Conto", archiviata: true); var casa = Carta("Casa"); var mutuo = Carta("Mutuo");
        var inPartenza = Mensile(conto, casa, ModoPassaggio.Fisso, 40, 13, new DateTime(2026, 8, 1));
        var inArrivo = Settimanale(mutuo, conto, ModoPassaggio.Fisso, 10, 1, new DateTime(2026, 8, 3));

        var avvisi = CalcoliPassaggi.AvvisiArchiviazione(conto.Id, Dati([conto, casa, mutuo], [inPartenza, inArrivo]), [],
            new DateTime(2026, 12, 5));

        Assert.Equal(["Gli spostamenti automatici riprendono dalla prossima data: quelli saltati non si recuperano."], avvisi);
    }

    [Fact]
    public void Riattivando_una_carta_archiviata_con_l_altra_carta_archiviata_non_ci_sono_avvisi()
    {
        var conto = Carta("Conto", archiviata: true); var casa = Carta("Casa", archiviata: true);
        var regola = Mensile(conto, casa, ModoPassaggio.Fisso, 40, 13, new DateTime(2026, 8, 1));

        Assert.Empty(CalcoliPassaggi.AvvisiArchiviazione(conto.Id, Dati([conto, casa], [regola]), [], new DateTime(2026, 12, 5)));
    }

    [Fact]
    public void Senza_regole_ne_budget_o_senza_la_carta_gli_avvisi_sono_vuoti()
    {
        var conto = Carta("Conto");

        Assert.Empty(CalcoliPassaggi.AvvisiArchiviazione(conto.Id, Dati([conto], []), [], new DateTime(2026, 12, 5)));
        Assert.Empty(CalcoliPassaggi.AvvisiArchiviazione(Guid.NewGuid(), Dati([conto], []), [Budget("Spesa", conto)], new DateTime(2026, 12, 5)));
    }

    [Fact]
    public void Eliminando_la_conferma_dice_quanti_passaggi_automatici_spariscono()
    {
        var madre = Carta("Madre");
        var salvadanaio = Carta("Vacanze", archiviata: true, tipo: TipoCarta.Risparmio, madre: madre);
        var inizio = new DateTime(2026, 8, 1);
        var inArrivo = Mensile(madre, salvadanaio, ModoPassaggio.Fisso, 40, 13, inizio);
        var inPartenza = Mensile(salvadanaio, madre, ModoPassaggio.Fisso, 10, 5, inizio);

        Assert.Equal("Sparisce anche lo spostamento automatico collegato.",
            CalcoliPassaggi.AvvisoEliminazione(salvadanaio.Id, Dati([madre, salvadanaio], [inArrivo])));
        Assert.Equal("Spariscono anche 2 spostamenti automatici collegati.",
            CalcoliPassaggi.AvvisoEliminazione(salvadanaio.Id, Dati([madre, salvadanaio], [inArrivo, inPartenza])));

        // Si elimina tutta la famiglia: i passaggi delle sezioni archiviate spariscono con la carta.
        var carta = Carta("Conto", archiviata: true);
        var sezione = Carta("Accantonati", archiviata: true, tipo: TipoCarta.Risparmio, madre: carta);
        var altra = Carta("Altra");
        var daAltra = Mensile(altra, sezione, ModoPassaggio.Fisso, 20, 1, inizio);
        Assert.Equal("Sparisce anche lo spostamento automatico collegato.",
            CalcoliPassaggi.AvvisoEliminazione(carta.Id, Dati([carta, sezione, altra], [daAltra])));

        // Un passaggio fra la carta e la sua sezione è uno solo, non due.
        var frale = Mensile(carta, sezione, ModoPassaggio.Fisso, 20, 1, inizio);
        Assert.Equal("Sparisce anche lo spostamento automatico collegato.",
            CalcoliPassaggi.AvvisoEliminazione(carta.Id, Dati([carta, sezione], [frale])));

        var terza = Carta("Terza");
        var diAltre = Mensile(altra, terza, ModoPassaggio.Fisso, 20, 1, inizio);
        Assert.Null(CalcoliPassaggi.AvvisoEliminazione(carta.Id, Dati([carta, sezione, altra, terza], [diAltre])));

        // L'altro capo è già eliminato: quel passaggio non si vede già più.
        var eliminata = Carta("Eliminata");
        eliminata.EliminataIl = new DateTime(2026, 9, 10);
        var versoEliminata = Mensile(carta, eliminata, ModoPassaggio.Fisso, 20, 1, inizio);
        Assert.Null(CalcoliPassaggi.AvvisoEliminazione(carta.Id, Dati([carta, eliminata], [versoEliminata])));

        Assert.Null(CalcoliPassaggi.AvvisoEliminazione(carta.Id, Dati([carta, sezione], [])));
    }

    [Fact]
    public void Una_regola_verso_una_carta_con_un_fondo_e_ferma()
    {
        var da = Carta("Madre"); var a = Carta("Arrivo", fondo: Guid.NewGuid());
        var regola = Mensile(da, a, ModoPassaggio.Fisso, 40, 13, new DateTime(2026, 9, 1));

        Assert.NotNull(CalcoliPassaggi.MotivoFermo(regola, [da, a]));
        Assert.Empty(CalcoliPassaggi.Dovuti(Spazio, Dati([da, a], [regola]), new DateTime(2026, 9, 20)));
    }

    [Fact]
    public void Da_una_sezione_si_torna_solo_alla_madre()
    {
        var madre = Carta("Madre"); var altra = Carta("Altra");
        var sezione = Carta("Salvadanaio", tipo: TipoCarta.Risparmio, madre: madre);
        var versoAltra = Mensile(sezione, altra, ModoPassaggio.Fisso, 40, 13, new DateTime(2026, 9, 1));
        var versoMadre = Mensile(sezione, madre, ModoPassaggio.Fisso, 40, 13, new DateTime(2026, 9, 1));
        Card[] carte = [madre, altra, sezione];

        Assert.NotNull(CalcoliPassaggi.MotivoFermo(versoAltra, carte));
        Assert.Null(CalcoliPassaggi.MotivoFermo(versoMadre, carte));
        Assert.Empty(CalcoliPassaggi.Dovuti(Spazio, Dati(carte, [versoAltra]), new DateTime(2026, 9, 20)));
        Assert.Single(CalcoliPassaggi.Dovuti(Spazio, Dati(carte, [versoMadre]), new DateTime(2026, 9, 20)));
    }

    [Fact]
    public void Il_saldo_prima_di_un_giorno_esclude_quel_giorno_e_i_successivi()
    {
        var da = Carta("Madre"); var a = Carta("Arrivo", iniziale: 100);
        var dati = Dati([da, a], [], [Trasferimento(da, a, 20, 9, 10), Trasferimento(da, a, 30, 9, 13)], [Spesa(a, 5, 9, 14)]);

        Assert.Equal(120, CalcoliCarte.SaldoPrimaDi(a.Id, dati, new DateTime(2026, 9, 13)));
        Assert.Equal(0, CalcoliCarte.SaldoPrimaDi(Guid.NewGuid(), dati, new DateTime(2026, 9, 13)));
    }

    [Fact]
    public void La_cadenza_si_scrive_in_italiano()
    {
        var da = Carta("Madre"); var a = Carta("Arrivo");

        Assert.Equal("ogni mese, il 13", CalcoliPassaggi.Cadenza(Mensile(da, a, ModoPassaggio.Fisso, 10, 13, new DateTime(2026, 9, 1))));
        Assert.Equal("ogni lunedì", CalcoliPassaggi.Cadenza(Settimanale(da, a, ModoPassaggio.Fisso, 10, 1, new DateTime(2026, 9, 1))));
        Assert.Equal("ogni domenica", CalcoliPassaggi.Cadenza(Settimanale(da, a, ModoPassaggio.Fisso, 10, 7, new DateTime(2026, 9, 1))));
    }

    [Fact]
    public void Cadenza_ogni_due_settimane_dice_il_giorno()
    {
        var da = Carta("Madre"); var a = Carta("Arrivo");

        Assert.Equal("ogni due settimane, il sabato",
            CalcoliPassaggi.Cadenza(Settimanale(da, a, ModoPassaggio.Fisso, 175, 6, new DateTime(2026, 12, 5), settimane: 2)));
    }

    [Fact]
    public void Date_lancia_per_una_cadenza_mensile_senza_giorno()
    {
        var da = Carta("Madre"); var a = Carta("Arrivo");
        var regola = Mensile(da, a, ModoPassaggio.Fisso, 10, 13, new DateTime(2026, 9, 1));
        regola.DayOfMonth = null;

        Assert.Throws<ArgumentOutOfRangeException>(() => CalcoliPassaggi.Date(regola, new DateTime(2026, 9, 1), new DateTime(2026, 9, 30)));
    }

    [Fact]
    public void La_nota_generata_porta_il_prefisso_automatico()
    {
        var da = Carta("Madre"); var a = Carta("Arrivo");
        var regola = Mensile(da, a, ModoPassaggio.Fisso, 10, 13, new DateTime(2026, 9, 1));

        Assert.Equal("Automatico", CalcoliPassaggi.NotaGenerata(regola));
        regola.Note = "  affitto ";
        Assert.Equal("Automatico · affitto", CalcoliPassaggi.NotaGenerata(regola));
    }

    [Fact]
    public void Stessa_regola_ignora_versione_e_periodo_generato_ma_non_il_contenuto()
    {
        var da = Carta("Madre"); var a = Carta("Arrivo");
        var regola = Mensile(da, a, ModoPassaggio.Fisso, 50, 13, new DateTime(2026, 9, 1));
        regola.Note = "affitto";
        var avanzata = Mensile(da, a, ModoPassaggio.Fisso, 50, 13, new DateTime(2026, 9, 1, 15, 30, 0));
        avanzata.Note = "affitto";
        avanzata.Version = 7;
        avanzata.MaterializedThrough = new DateTime(2026, 9, 1);
        avanzata.UpdatedAt = new DateTime(2026, 9, 14);

        Assert.True(CalcoliPassaggi.StessaRegola(regola, avanzata));

        Assert.False(CalcoliPassaggi.StessaRegola(regola, Cambiata(avanzata, r => r.Mode = ModoPassaggio.Rabbocco)));
        Assert.False(CalcoliPassaggi.StessaRegola(regola, Cambiata(avanzata, r => r.Amount = 60)));
        Assert.False(CalcoliPassaggi.StessaRegola(regola, Cambiata(avanzata, r => r.Cadence = CadenzaPassaggio.Settimanale)));
        Assert.False(CalcoliPassaggi.StessaRegola(regola, Cambiata(avanzata, r => r.DayOfMonth = 14)));
        Assert.False(CalcoliPassaggi.StessaRegola(regola, Cambiata(avanzata, r => r.Weekday = 2)));
        Assert.False(CalcoliPassaggi.StessaRegola(regola, Cambiata(avanzata, r => r.IntervalWeeks = 2)));
        Assert.False(CalcoliPassaggi.StessaRegola(regola, Cambiata(avanzata, r => r.StartsOn = new DateTime(2026, 9, 2))));
        Assert.False(CalcoliPassaggi.StessaRegola(regola, Cambiata(avanzata, r => r.Note = "bollette")));
        Assert.False(CalcoliPassaggi.StessaRegola(regola, Cambiata(avanzata, r => r.Note = null)));
    }

    // Una copia della regola con un solo campo cambiato.
    private static CardTransferRule Cambiata(CardTransferRule regola, Action<CardTransferRule> modifica)
    {
        var copia = new CardTransferRule
        {
            Id = regola.Id, SpaceId = regola.SpaceId, FromCardId = regola.FromCardId, ToCardId = regola.ToCardId, Mode = regola.Mode,
            Amount = regola.Amount, Cadence = regola.Cadence, DayOfMonth = regola.DayOfMonth, Weekday = regola.Weekday,
            IntervalWeeks = regola.IntervalWeeks, StartsOn = regola.StartsOn, Note = regola.Note, MaterializedThrough = regola.MaterializedThrough,
            Version = regola.Version, UpdatedAt = regola.UpdatedAt
        };
        modifica(copia);
        return copia;
    }
}
