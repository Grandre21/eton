using Eton.Models;
using Eton.Services;

namespace Eton.Tests;

public class CalcoliFondoTests
{
    private static readonly DateTime Oggi = new(2026, 9, 20);

    // Un fondo mensile il 5, ricarica da 50, a partire dal mese indicato.
    private static RecurringExpense Fondo(int meseInizio = 9, bool isFund = true, string descrizione = "Satispay", DateTime? fine = null)
        => new()
        {
            Id = Guid.NewGuid(), Amount = 50, Description = descrizione, Category = "Altro",
            EveryMonths = 1, DayOfMonth = 5, StartsOn = new DateTime(2026, meseInizio, 5), EndsOn = fine, IsFund = isFund
        };

    private static Expense Ricarica(RecurringExpense fondo, int mese, decimal importo = 50)
        => new() { Id = Guid.NewGuid(), Amount = importo, Kind = TipoMovimento.Spesa, RecurringId = fondo.Id, SpentOn = new DateTime(2026, mese, 5) };

    private static Expense DalFondo(RecurringExpense fondo, decimal importo, int mese, int giorno)
        => new() { Id = Guid.NewGuid(), Amount = importo, Kind = TipoMovimento.Spesa, FundId = fondo.Id, SpentOn = new DateTime(2026, mese, giorno) };

    // Fondo da agosto: ricarica 30 senza spese (riporto 30), poi ricarica 70 a settembre (disponibile 100); a settembre spende il valore passato.
    private static StatoFondo StatoConDisponibile100(decimal speso)
    {
        var fondo = Fondo(meseInizio: 8);
        return CalcoliFondo.Stato(fondo, [Ricarica(fondo, 8, 30), Ricarica(fondo, 9, 70), DalFondo(fondo, speso, 9, 9)], Oggi)!;
    }

    [Fact]
    public void Il_residuo_del_periodo_e_ricarica_meno_spese_dal_fondo()
    {
        var fondo = Fondo();
        var spesa12 = DalFondo(fondo, 12, 9, 8);
        var spesa8 = DalFondo(fondo, 8, 9, 12);

        var stato = CalcoliFondo.Stato(fondo, [Ricarica(fondo, 9), spesa12, spesa8], Oggi)!;

        Assert.Equal(new DateTime(2026, 9, 5), stato.Dal);
        Assert.Equal(new DateTime(2026, 10, 4), stato.Al);
        Assert.Equal(0m, stato.Riporto);
        Assert.Equal(50m, stato.Ricaricato);
        Assert.Equal(20m, stato.Speso);
        Assert.Equal(30m, stato.Rimasto);
        Assert.Equal([spesa8.Id, spesa12.Id], stato.SpeseDelPeriodo.Select(s => s.Id));
    }

    [Fact]
    public void A_parita_di_giorno_le_spese_del_fondo_vanno_dall_ultima_inserita()
    {
        var fondo = Fondo();
        var giorno = new DateTime(2026, 9, 10);
        Guid Fisso(int n) => Guid.Parse($"00000000-0000-0000-0000-{n:D12}");

        var prima = DalFondo(fondo, 1, 9, 10);
        prima.Id = Fisso(5);
        prima.CreatedAt = giorno.AddHours(10);
        var meta = DalFondo(fondo, 2, 9, 10);
        meta.Id = Fisso(3);
        meta.CreatedAt = giorno.AddHours(11);
        var senzaOra = DalFondo(fondo, 3, 9, 10);
        senzaOra.Id = Fisso(9);
        var gemellaBassa = DalFondo(fondo, 4, 9, 10);
        gemellaBassa.Id = Fisso(2);
        gemellaBassa.CreatedAt = giorno.AddHours(13);
        var gemellaAlta = DalFondo(fondo, 5, 9, 10);
        gemellaAlta.Id = Fisso(4);
        gemellaAlta.CreatedAt = giorno.AddHours(13);

        var stato = CalcoliFondo.Stato(fondo, [Ricarica(fondo, 9), prima, meta, senzaOra, gemellaBassa, gemellaAlta], Oggi)!;

        Assert.Equal([gemellaAlta.Id, gemellaBassa.Id, meta.Id, prima.Id, senzaOra.Id], stato.SpeseDelPeriodo.Select(s => s.Id));
    }

    [Fact]
    public void L_avanzo_del_periodo_prima_si_porta_nel_nuovo()
    {
        var fondo = Fondo(meseInizio: 8);

        var stato = CalcoliFondo.Stato(fondo, [Ricarica(fondo, 8), DalFondo(fondo, 40, 8, 10), Ricarica(fondo, 9)], Oggi)!;

        Assert.Equal(new DateTime(2026, 9, 5), stato.Dal);
        Assert.Equal(10m, stato.Riporto);
        Assert.Equal(50m, stato.Ricaricato);
        Assert.Equal(0m, stato.Speso);
        Assert.Equal(60m, stato.Rimasto);
    }

    [Fact]
    public void Il_residuo_puo_andare_sotto_zero()
    {
        var fondo = Fondo();

        var stato = CalcoliFondo.Stato(fondo, [Ricarica(fondo, 9), DalFondo(fondo, 70, 9, 9)], Oggi)!;

        Assert.Equal(-20m, stato.Rimasto);
    }

    [Fact]
    public void Un_debito_del_periodo_prima_si_porta_nel_nuovo()
    {
        var fondo = Fondo(meseInizio: 8);

        var stato = CalcoliFondo.Stato(fondo, [Ricarica(fondo, 8), DalFondo(fondo, 65, 8, 20), Ricarica(fondo, 9)], Oggi)!;

        Assert.Equal(-15m, stato.Riporto);
        Assert.Equal(35m, stato.Rimasto);
    }

    [Fact]
    public void Una_spesa_dal_fondo_il_giorno_prima_di_Dal_sta_nel_riporto()
    {
        var fondo = Fondo(meseInizio: 8);

        var stato = CalcoliFondo.Stato(fondo, [Ricarica(fondo, 8), Ricarica(fondo, 9), DalFondo(fondo, 15, 9, 4)], Oggi)!;

        Assert.Equal(35m, stato.Riporto);
        Assert.Equal(0m, stato.Speso);
        Assert.Empty(stato.SpeseDelPeriodo);
    }

    [Fact]
    public void Una_spesa_dal_fondo_con_data_futura_sta_nel_periodo_corrente()
    {
        var fondo = Fondo();

        var stato = CalcoliFondo.Stato(fondo, [Ricarica(fondo, 9), DalFondo(fondo, 10, 9, 28)], Oggi)!;

        Assert.Equal(10m, stato.Speso);
        Assert.Single(stato.SpeseDelPeriodo);
    }

    [Fact]
    public void Le_righe_di_altre_regole_o_senza_collegamento_si_ignorano()
    {
        var fondo = Fondo();
        var altro = Fondo(descrizione: "Altro fondo");
        var entrata = Ricarica(fondo, 9, 999);
        entrata.Kind = TipoMovimento.Entrata;

        var stato = CalcoliFondo.Stato(fondo,
            [Ricarica(fondo, 9), Ricarica(altro, 9, 70), DalFondo(altro, 33, 9, 9), entrata,
             new Expense { Id = Guid.NewGuid(), Amount = 11, Kind = TipoMovimento.Spesa, SpentOn = new DateTime(2026, 9, 9) }], Oggi)!;

        Assert.Equal(50m, stato.Ricaricato);
        Assert.Equal(0m, stato.Speso);
        Assert.Equal(50m, stato.Rimasto);
        Assert.Empty(stato.SpeseDelPeriodo);
    }

    [Fact]
    public void Senza_nessuna_ricarica_ancora_avvenuta_non_c_e_stato()
    {
        Assert.Null(CalcoliFondo.Stato(Fondo(meseInizio: 10), [], Oggi));
    }

    [Fact]
    public void Un_fondo_terminato_non_ha_la_fine_del_periodo()
    {
        var fondo = Fondo(fine: new DateTime(2026, 9, 5));

        var stato = CalcoliFondo.Stato(fondo, [Ricarica(fondo, 9)], Oggi)!;

        Assert.Equal(new DateTime(2026, 9, 5), stato.Dal);
        Assert.Null(stato.Al);
    }

    [Fact]
    public void Un_fondo_spento_ha_lo_stesso_il_suo_stato()
    {
        var fondo = Fondo(isFund: false);

        var stato = CalcoliFondo.Stato(fondo, [Ricarica(fondo, 9), DalFondo(fondo, 20, 9, 9)], Oggi)!;

        Assert.Equal(30m, stato.Rimasto);
    }

    [Fact]
    public void La_quota_e_lo_speso_sul_disponibile()
    {
        var stato = new StatoFondo(new DateTime(2026, 9, 5), null, 10m, 40m, 20m, []);

        Assert.Equal(50m, stato.Disponibile);
        Assert.Equal(40, stato.Quota);
    }

    [Fact]
    public void Senza_disponibile_la_quota_e_piena()
    {
        var stato = new StatoFondo(new DateTime(2026, 9, 5), null, -5m, 0m, 3m, []);

        Assert.Equal(100, stato.Quota);
    }

    [Fact]
    public void Sceglibili_esclude_entrate_e_regole_non_fondo_e_ordina_per_descrizione()
    {
        var b = Fondo(descrizione: "Bancomat");
        var a = Fondo(descrizione: "Satispay");
        var spenta = Fondo(isFund: false, descrizione: "Affitto");
        var entrata = Fondo(descrizione: "Stipendio");
        entrata.Kind = TipoMovimento.Entrata;

        var scelte = CalcoliFondo.Sceglibili([a, spenta, entrata, b], null);

        Assert.Equal([b.Id, a.Id], scelte.Select(r => r.Id));
    }

    [Fact]
    public void Sotto_soglia_quando_il_rimasto_e_meno_del_20_per_cento_di_riporto_piu_ricaricato()
    {
        var stato = StatoConDisponibile100(81);

        Assert.Equal(30m, stato.Riporto);
        Assert.Equal(19m, stato.Rimasto);
        Assert.True(stato.SottoSoglia);
    }

    [Fact]
    public void Non_sotto_soglia_col_rimasto_esattamente_al_20_per_cento()
    {
        var stato = StatoConDisponibile100(80);

        Assert.Equal(20m, stato.Rimasto);
        Assert.False(stato.SottoSoglia);
    }

    [Fact]
    public void Sotto_soglia_col_rimasto_negativo()
    {
        var stato = StatoConDisponibile100(130);

        Assert.Equal(-30m, stato.Rimasto);
        Assert.True(stato.SottoSoglia);
    }

    [Fact]
    public void Una_spesa_dal_fondo_scala_il_fondo_e_resta_fuori_dal_mese_e_dal_budget()
    {
        var fondo = Fondo(meseInizio: 9);
        var dalFondo = new Expense { Id = Guid.NewGuid(), Amount = 25, Category = "Ristoranti", Kind = TipoMovimento.Spesa, FundId = fondo.Id, SpentOn = new DateTime(2026, 9, 9) };
        var normale = new Expense { Id = Guid.NewGuid(), Amount = 40, Category = "Ristoranti", Kind = TipoMovimento.Spesa, SpentOn = new DateTime(2026, 9, 10) };
        var budget = new CategoryBudget { Id = Guid.NewGuid(), Category = "Ristoranti", Amount = 100, StartsOn = new DateTime(2026, 9, 1) };

        var riepilogo = CalcoliSpese.PerMese([dalFondo, normale], 2026, 9);
        var stato = CalcoliFondo.Stato(fondo, [Ricarica(fondo, 9), dalFondo], Oggi)!;

        Assert.Equal(40m, riepilogo.Totale);
        Assert.Equal(40m, Assert.Single(CalcoliBudget.DelMese([budget], riepilogo, 2026, 9)).Speso);
        Assert.Equal(25m, stato.Speso);
    }

    [Fact]
    public void Sceglibili_include_la_regola_attuale_anche_se_non_e_piu_un_fondo()
    {
        var a = Fondo(descrizione: "Satispay");
        var spenta = Fondo(isFund: false, descrizione: "Affitto");

        var scelte = CalcoliFondo.Sceglibili([a, spenta], spenta.Id);

        Assert.Equal([spenta.Id, a.Id], scelte.Select(r => r.Id));
    }
}
