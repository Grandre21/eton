using Eton.Models;
using Eton.Services;

namespace Eton.Tests;

public class CalcoliRegistroTests
{
    private static readonly DateTime Oggi = new(2026, 12, 17);

    private static Expense Spesa(decimal importo, int anno, int mese, int giorno, string tipo = TipoMovimento.Spesa,
        string descrizione = "Spesa", string categoria = "Casa", Guid? pagante = null, Guid? fondo = null)
        => new()
        {
            Id = Guid.NewGuid(),
            SpaceId = Guid.NewGuid(),
            PaidBy = pagante ?? Guid.NewGuid(),
            Amount = importo,
            Kind = tipo,
            Description = descrizione,
            Category = categoria,
            FundId = fondo,
            SpentOn = new DateTime(anno, mese, giorno)
        };

    [Fact]
    public void PerGiorno_ordina_i_giorni_dal_piu_recente_e_tiene_l_ordine_dentro_il_giorno()
    {
        var a = Spesa(1, 2026, 12, 10, descrizione: "a");
        var b = Spesa(2, 2026, 12, 12, descrizione: "b");
        var c = Spesa(3, 2026, 12, 10, descrizione: "c");
        var giorni = CalcoliRegistro.PerGiorno([a, b, c]);
        Assert.Equal([new DateTime(2026, 12, 12), new DateTime(2026, 12, 10)], giorni.Select(g => g.Giorno));
        Assert.Equal(["a", "c"], giorni[1].Movimenti.Select(m => m.Description));
    }

    [Fact]
    public void PerGiorno_esclude_dalle_uscite_il_fondo_e_le_entrate()
    {
        var fondo = Guid.NewGuid();
        var giorni = CalcoliRegistro.PerGiorno([
            Spesa(10, 2026, 12, 10),
            Spesa(30, 2026, 12, 10, fondo: fondo),
            Spesa(500, 2026, 12, 10, TipoMovimento.Entrata)]);
        var giorno = Assert.Single(giorni);
        Assert.Equal(10m, giorno.Uscite);
        Assert.Equal(500m, giorno.Entrate);
        Assert.Equal(30m, giorno.DalFondo);
    }

    [Fact]
    public void PerGiorno_non_conta_in_DalFondo_un_entrata_con_fondo()
    {
        var giorno = Assert.Single(CalcoliRegistro.PerGiorno([
            Spesa(80, 2026, 12, 10, TipoMovimento.Entrata, fondo: Guid.NewGuid())]));
        Assert.Equal(0m, giorno.DalFondo);
        Assert.Equal(80m, giorno.Entrate);
    }

    [Fact]
    public void ApertoAllInizio_oggi_e_ieri_si_aprono_gli_altri_no()
    {
        Assert.True(CalcoliRegistro.ApertoAllInizio(Oggi, Oggi, false));
        Assert.True(CalcoliRegistro.ApertoAllInizio(Oggi.AddDays(-1), Oggi, false));
        Assert.False(CalcoliRegistro.ApertoAllInizio(Oggi.AddDays(-2), Oggi, false));
    }

    [Fact]
    public void ApertoAllInizio_con_filtri_attivi_si_apre_tutto()
    {
        Assert.True(CalcoliRegistro.ApertoAllInizio(Oggi.AddDays(-2), Oggi, true));
    }

    [Fact]
    public void ApertoAllInizio_ieri_a_cavallo_di_mese()
    {
        Assert.True(CalcoliRegistro.ApertoAllInizio(new DateTime(2026, 12, 31), new DateTime(2027, 1, 1), false));
    }

    [Fact]
    public void Filtra_per_categoria()
    {
        var casa = Spesa(1, 2026, 12, 1, categoria: "Casa");
        var svago = Spesa(1, 2026, 12, 1, categoria: "Svago");
        Assert.Equal([svago], CalcoliRegistro.Filtra([casa, svago], new FiltriRegistro(Categoria: "Svago")));
    }

    [Fact]
    public void Filtra_per_pagante()
    {
        var io = Guid.NewGuid();
        var mio = Spesa(1, 2026, 12, 1, pagante: io);
        var altro = Spesa(1, 2026, 12, 1);
        Assert.Equal([mio], CalcoliRegistro.Filtra([mio, altro], new FiltriRegistro(Pagante: io)));
    }

    [Fact]
    public void Filtra_solo_propri_toglie_chi_e_pagato_da_un_fondo()
    {
        var proprio = Spesa(1, 2026, 12, 1);
        var dalFondo = Spesa(1, 2026, 12, 1, fondo: Guid.NewGuid());
        Assert.Equal([proprio], CalcoliRegistro.Filtra([proprio, dalFondo], new FiltriRegistro(SoloPropri: true)));
    }

    [Fact]
    public void Filtra_per_fondo()
    {
        var fondo = Guid.NewGuid();
        var dentro = Spesa(1, 2026, 12, 1, fondo: fondo);
        var fuori = Spesa(1, 2026, 12, 1, fondo: Guid.NewGuid());
        var senza = Spesa(1, 2026, 12, 1);
        Assert.Equal([dentro], CalcoliRegistro.Filtra([dentro, fuori, senza], new FiltriRegistro(Fondo: fondo)));
    }

    [Fact]
    public void Filtra_per_testo_senza_badare_a_maiuscole_e_spazi()
    {
        var pane = Spesa(1, 2026, 12, 1, descrizione: "Pane e Latte");
        var affitto = Spesa(1, 2026, 12, 1, descrizione: "Affitto");
        Assert.Equal([pane], CalcoliRegistro.Filtra([pane, affitto], new FiltriRegistro(Testo: "  latte ")));
    }

    [Fact]
    public void Filtra_combina_due_criteri_e_tiene_l_ordine()
    {
        var a = Spesa(1, 2026, 12, 1, categoria: "Casa", descrizione: "luce");
        var b = Spesa(1, 2026, 12, 1, categoria: "Svago", descrizione: "luce");
        var c = Spesa(1, 2026, 12, 1, categoria: "Casa", descrizione: "luce gas");
        var d = Spesa(1, 2026, 12, 1, categoria: "Casa", descrizione: "affitto");
        Assert.Equal([a, c], CalcoliRegistro.Filtra([a, b, c, d], new FiltriRegistro(Categoria: "Casa", Testo: "luce")));
    }

    [Fact]
    public void Attivi_dipende_da_un_criterio_vero()
    {
        Assert.False(new FiltriRegistro().Attivi);
        Assert.False(new FiltriRegistro(Testo: "   ").Attivi);
        Assert.True(new FiltriRegistro(Categoria: "Casa").Attivi);
        Assert.True(new FiltriRegistro(SoloPropri: true).Attivi);
    }

    [Fact]
    public void Riepilogo_non_conta_il_fondo_e_calcola_il_saldo()
    {
        var r = CalcoliRegistro.Riepilogo([
            Spesa(100, 2026, 12, 1),
            Spesa(40, 2026, 12, 2, fondo: Guid.NewGuid()),
            Spesa(1000, 2026, 12, 3, TipoMovimento.Entrata)]);
        Assert.Equal(100m, r.Uscite);
        Assert.Equal(1000m, r.Entrate);
        Assert.Equal(40m, r.DalFondo);
        Assert.Equal(900m, r.Saldo);
    }

    [Fact]
    public void Il_riepilogo_delle_occorrenze_in_arrivo_separa_entrate_e_uscite()
    {
        RecurringExpense Regola(decimal importo, string tipo) => new()
        {
            Id = Guid.NewGuid(), SpaceId = Guid.NewGuid(), PaidBy = Guid.NewGuid(), Amount = importo, Description = "Regola", Category = "Casa",
            Kind = tipo, EveryMonths = 1, DayOfMonth = 27, StartsOn = new DateTime(2026, 1, 27)
        };
        var periodo = new PeriodoDovuto("2026-12", new DateTime(2026, 12, 27));
        var occorrenze = new[] { Regola(1500, TipoMovimento.Entrata), Regola(650, TipoMovimento.Spesa) }
            .Select(r => CalcoliRicorrenti.Occorrenza(r, periodo)).ToList();

        var riepilogo = CalcoliRegistro.Riepilogo(occorrenze);

        Assert.Equal(1500m, riepilogo.Entrate);
        Assert.Equal(650m, riepilogo.Uscite);
        Assert.Equal(850m, riepilogo.Saldo);
    }

    [Fact]
    public void TestaGiorno_oggi_e_ieri()
    {
        Assert.Equal("Oggi, 17 dicembre", CalcoliRegistro.TestaGiorno(Oggi, Oggi));
        Assert.Equal("Ieri, 16 dicembre", CalcoliRegistro.TestaGiorno(new DateTime(2026, 12, 16), Oggi));
    }

    [Fact]
    public void TestaGiorno_un_giorno_della_settimana()
    {
        Assert.Equal("Martedì, 15 dicembre", CalcoliRegistro.TestaGiorno(new DateTime(2026, 12, 15), Oggi));
        Assert.Equal("Domenica, 6 dicembre", CalcoliRegistro.TestaGiorno(new DateTime(2026, 12, 6), Oggi));
    }

    [Fact]
    public void TestaGiorno_un_anno_diverso_porta_l_anno()
    {
        Assert.Equal("Mercoledì, 31 dicembre 2025", CalcoliRegistro.TestaGiorno(new DateTime(2025, 12, 31), Oggi));
    }

    [Fact]
    public void MesiSceglibili_parte_dal_mese_corrente_e_attraversa_l_anno()
    {
        var mesi = CalcoliRegistro.MesiSceglibili(new DateTime(2027, 2, 10), 3);
        Assert.Equal([(2027, 2), (2027, 1), (2026, 12)], mesi);
    }

    [Fact]
    public void MesiSceglibili_ne_da_quanti_ne_servono()
    {
        Assert.Equal(24, CalcoliRegistro.MesiSceglibili(Oggi).Count);
        Assert.Equal(5, CalcoliRegistro.MesiSceglibili(Oggi, 5).Count);
    }

    // Una spesa segnata in un mese futuro (una rata, una ricorrente) deve poter essere filtrata:
    // l'elenco si allunga davanti fino al mese dell'ultima, dal più lontano, e attraversa l'anno.
    [Fact]
    public void MesiSceglibili_arriva_al_mese_dell_ultima_spesa_segnata()
    {
        var mesi = CalcoliRegistro.MesiSceglibili(Oggi, 2, new DateTime(2027, 2, 15));

        Assert.Equal([(2027, 2), (2027, 1), (2026, 12), (2026, 11)], mesi);
    }

    // Senza futuro da mostrare l'elenco è identico a quello senza il terzo argomento: un'ultima
    // spesa nel mese di oggi o prima non aggiunge e non toglie niente.
    [Fact]
    public void MesiSceglibili_senza_futuro_resta_com_era()
    {
        var comEra = CalcoliRegistro.MesiSceglibili(Oggi, 3);

        Assert.Equal([(2026, 12), (2026, 11), (2026, 10)], comEra);
        Assert.Equal(comEra, CalcoliRegistro.MesiSceglibili(Oggi, 3, null));
        Assert.Equal(comEra, CalcoliRegistro.MesiSceglibili(Oggi, 3, new DateTime(2026, 12, 28)));
        Assert.Equal(comEra, CalcoliRegistro.MesiSceglibili(Oggi, 3, new DateTime(2026, 5, 1)));
    }

    // Una data lontanissima (un errore di battitura, un piano a rate sbagliato) non deve
    // riempire il menu: davanti si aggiungono al massimo quanti mesi, come dietro.
    [Fact]
    public void MesiSceglibili_ha_un_tetto_anche_in_avanti()
    {
        var mesi = CalcoliRegistro.MesiSceglibili(Oggi, 3, new DateTime(2999, 1, 1));

        Assert.Equal(6, mesi.Count);
        Assert.Equal((2027, 3), mesi[0]);
        Assert.Equal((2026, 10), mesi[^1]);
    }
}
