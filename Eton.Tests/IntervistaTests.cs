using Eton.Models;
using Eton.Services;

namespace Eton.Tests;

public class IntervistaTests
{
    private static readonly DateTime Oggi = new(2026, 9, 20);
    private static readonly Guid Spazio = Guid.NewGuid();
    private static readonly Guid Autore = Guid.NewGuid();

    private static Card Carta(string nome = "Conto in banca", decimal saldo = 1000, Guid? autore = null, bool archiviata = false, bool eliminata = false)
        => new()
        {
            Id = Guid.NewGuid(), SpaceId = Spazio, CreatedBy = autore ?? Autore, Name = nome, OpeningBalance = saldo,
            OpeningBalanceOn = new DateTime(2026, 9, 10), IsPrimary = true, Archived = archiviata,
            EliminataIl = eliminata ? new DateTime(2026, 9, 15) : null
        };

    private static RecurringExpense Regola(string nome, decimal importo = 650, int giorno = 1, string tipo = TipoMovimento.Spesa,
        DateTime? inizio = null, DateTime? fine = null)
        => new()
        {
            Id = Guid.NewGuid(), SpaceId = Spazio, PaidBy = Autore, Description = nome, Amount = importo, Category = "Casa", Kind = tipo,
            EveryMonths = 1, DayOfMonth = giorno, StartsOn = inizio ?? new DateTime(2026, 1, 1), EndsOn = fine
        };

    private static Expense Movimento(RecurringExpense regola, DateTime data)
        => new()
        {
            Id = Guid.NewGuid(), SpaceId = Spazio, PaidBy = Autore, Amount = regola.Amount, Kind = regola.Kind,
            Description = regola.Description, Category = regola.Category, SpentOn = data, RecurringId = regola.Id,
            RecurringPeriod = new DateTime(data.Year, data.Month, 1), CardId = regola.CardId, CreatedAt = Oggi
        };

    private static DatiIntervista Dati(IReadOnlyList<Card>? carte = null, IReadOnlyList<RecurringExpense>? regole = null,
        IReadOnlyList<Expense>? movimenti = null)
        => new(new DatiCarte(carte ?? [], regole ?? [], [], (movimenti ?? []).Where(m => m.CardId is not null).ToList()), movimenti ?? []);

    private static VoceMensile Voce(string importo = "650", int giorno = 27, bool? uscita = null)
        => new() { Nome = "Affitto o mutuo", Icona = "casa", Categoria = "Casa", Importo = importo, Giorno = giorno, GiaUscita = uscita };

    [Fact]
    public void Si_parte_con_le_quattro_voci_e_lo_stipendio()
    {
        var stato = Intervista.Nuova();

        Assert.Equal(new[] { "Affitto o mutuo", "Luce e gas", "Telefono", "Abbonamenti" }, stato.Voci.Select(v => v.Nome));
        Assert.Equal(new[] { "casa", "bolletta", "telefono", "ripeti" }, stato.Voci.Select(v => v.Icona));
        Assert.Equal(new[] { "Casa", "Casa", "Casa", "Svago" }, stato.Voci.Select(v => v.Categoria));
        Assert.All(stato.Voci, v =>
        {
            Assert.Equal(TipoMovimento.Spesa, v.Tipo);
            Assert.False(v.Entrata);
            Assert.False(v.Libera);
            Assert.False(v.Iniziata);
            Assert.Null(v.Regola);
            Assert.True(CategorieSpesa.Conosciuta(v.Categoria, v.Tipo, []));
        });

        Assert.Equal("Stipendio", stato.Stipendio.Nome);
        Assert.Equal("Stipendio", stato.Stipendio.Categoria);
        Assert.Equal("spese", stato.Stipendio.Icona);
        Assert.Equal(TipoMovimento.Entrata, stato.Stipendio.Tipo);
        Assert.True(stato.Stipendio.Entrata);
        Assert.False(stato.Stipendio.Iniziata);
        Assert.True(CategorieSpesa.Conosciuta(stato.Stipendio.Categoria, stato.Stipendio.Tipo, []));

        Assert.Equal(PassoIntervista.Ciao, stato.Passo);
        Assert.False(stato.Iniziata);
        Assert.False(stato.Finita);
        Assert.False(stato.InvitoChiuso);
        Assert.Null(stato.Conto.Carta);
        Assert.False(stato.Conto.Iniziato);
    }

    [Fact]
    public void Una_voce_libera_finisce_in_Altro()
    {
        var voce = new VoceMensile { Libera = true };

        Assert.Equal("Altro", voce.Categoria);
        Assert.Equal("altro", voce.Icona);
        Assert.True(CategorieSpesa.Conosciuta(voce.Categoria, voce.Tipo, []));
    }

    [Fact]
    public void I_nomi_proposti_per_il_conto()
        => Assert.Equal(new[] { "Conto in banca", "Carta prepagata", "Satispay" }, Intervista.NomiConto);

    // Oggi è il 20.
    [Theory]
    [InlineData(false, "Telefono", "", 0, null, false, MancaVoce.NonIniziata)]
    [InlineData(true, "", "", 0, null, false, MancaVoce.NonIniziata)]
    [InlineData(true, "", "10", 27, null, false, MancaVoce.Nome)]
    [InlineData(true, "Palestra", "", 0, null, false, MancaVoce.Importo)]
    [InlineData(false, "Telefono", "", 27, null, false, MancaVoce.Importo)]
    [InlineData(false, "Telefono", "abc", 27, null, false, MancaVoce.Importo)]
    [InlineData(false, "Telefono", "0", 27, null, false, MancaVoce.Importo)]
    [InlineData(false, "Telefono", "10", 0, null, false, MancaVoce.Giorno)]
    [InlineData(false, "Telefono", "10", 5, null, false, MancaVoce.Risposta)]
    [InlineData(false, "Telefono", "10", 20, null, false, MancaVoce.Risposta)]
    [InlineData(false, "Telefono", "10", 27, null, false, MancaVoce.Niente)]
    [InlineData(false, "Telefono", "10", 5, true, false, MancaVoce.Niente)]
    [InlineData(false, "Telefono", "10", 20, false, false, MancaVoce.Niente)]
    [InlineData(false, "Telefono", "10", 5, null, true, MancaVoce.Niente)]
    public void Di_una_voce_si_dice_cosa_manca(bool libera, string nome, string importo, int giorno, bool? uscita, bool daPrima, MancaVoce atteso)
    {
        var voce = new VoceMensile { Libera = libera, Nome = nome, Importo = importo, Giorno = giorno, GiaUscita = uscita, DaPrima = daPrima };

        Assert.Equal(atteso, Intervista.Manca(voce, Oggi));
    }

    [Theory]
    [InlineData(5, "2026-09-20", false, true)]
    [InlineData(20, "2026-09-20", false, true)]
    [InlineData(21, "2026-09-20", false, false)]
    [InlineData(31, "2026-09-20", false, false)]
    [InlineData(31, "2026-09-30", false, true)]
    [InlineData(31, "2027-02-28", false, true)]
    [InlineData(0, "2026-09-20", false, false)]
    [InlineData(5, "2026-09-20", true, false)]
    public void Se_e_gia_uscito_si_chiede_dal_giorno_stesso(int giorno, string oggi, bool daPrima, bool atteso)
    {
        var voce = Voce(giorno: giorno);
        voce.DaPrima = daPrima;

        Assert.Equal(atteso, Intervista.ChiedeSeUscita(voce, DateTime.Parse(oggi, System.Globalization.CultureInfo.InvariantCulture)));
    }

    [Fact]
    public void Un_giorno_che_deve_ancora_venire_non_scrive_movimenti()
        => Assert.Equal(new PrimaVolta(new DateTime(2026, 9, 27), null, true), Intervista.Quando(Voce(giorno: 27), Oggi, null));

    [Theory]
    [InlineData(5)]
    [InlineData(20)]
    public void Senza_risposta_non_si_sa_quando(int giorno)
        => Assert.Null(Intervista.Quando(Voce(giorno: giorno), Oggi, new DateTime(2026, 9, 1)));

    [Theory]
    [InlineData(5, 1)]
    [InlineData(20, 19)]
    public void Gia_uscito_dopo_che_il_saldo_e_stato_scritto_si_toglie(int giorno, int giornoDelSaldo)
    {
        var data = new DateTime(2026, 9, giorno);

        Assert.Equal(new PrimaVolta(data, data, false),
            Intervista.Quando(Voce(giorno: giorno, uscita: true), Oggi, new DateTime(2026, 9, giornoDelSaldo)));
    }

    [Theory]
    [InlineData(5, "2026-09-05")]
    [InlineData(5, "2026-09-10")]
    [InlineData(20, "2026-09-20")]
    [InlineData(5, null)]
    public void Gia_uscito_e_gia_fuori_dal_saldo_riparte_il_mese_prossimo(int giorno, string? saldoDal)
    {
        DateTime? dal = saldoDal is null ? null : DateTime.Parse(saldoDal, System.Globalization.CultureInfo.InvariantCulture);

        Assert.Equal(new PrimaVolta(new DateTime(2026, 10, giorno), null, true),
            Intervista.Quando(Voce(giorno: giorno, uscita: true), Oggi, dal));
    }

    [Fact]
    public void Il_mese_prossimo_dopo_dicembre_e_gennaio()
        => Assert.Equal(new PrimaVolta(new DateTime(2027, 1, 5), null, true),
            Intervista.Quando(Voce(giorno: 5, uscita: true), new DateTime(2026, 12, 20), null));

    [Fact]
    public void Il_31_in_un_mese_prossimo_corto_cade_all_ultimo()
        => Assert.Equal(new PrimaVolta(new DateTime(2027, 2, 28), null, true),
            Intervista.Quando(Voce(giorno: 31, uscita: true), new DateTime(2027, 1, 31), null));

    [Theory]
    [InlineData(5)]
    [InlineData(20)]
    public void Non_ancora_uscito_si_scrive_a_fine_mese_mai_fino_a_oggi(int giorno)
        => Assert.Equal(new PrimaVolta(new DateTime(2026, 9, giorno), new DateTime(2026, 9, 30), false),
            Intervista.Quando(Voce(giorno: giorno, uscita: false), Oggi, new DateTime(2026, 9, 1)));

    [Theory]
    [InlineData(5)]
    [InlineData(30)]
    public void Non_ancora_uscito_l_ultimo_del_mese_si_scrive_domani(int giorno)
        => Assert.Equal(new PrimaVolta(new DateTime(2026, 9, giorno), new DateTime(2026, 10, 1), false),
            Intervista.Quando(Voce(giorno: giorno, uscita: false), new DateTime(2026, 9, 30), null));

    [Fact]
    public void La_regola_di_una_voce_completa()
    {
        var carta = Guid.NewGuid();
        var voce = Voce();
        voce.Nome = "  Affitto o mutuo ";

        Assert.Equal(new DatiRegola(650m, "Affitto o mutuo", "Casa", 1, 27, new DateTime(2026, 9, 27), Kind: TipoMovimento.Spesa, Carta: carta),
            Intervista.Regola(voce, Oggi, carta, null));
    }

    [Fact]
    public void Anche_lo_stipendio_porta_la_carta()
    {
        var carta = Guid.NewGuid();
        var stipendio = Intervista.Nuova().Stipendio;
        stipendio.Importo = "1500";
        stipendio.Giorno = 27;

        Assert.Equal(new DatiRegola(1500m, "Stipendio", "Stipendio", 1, 27, new DateTime(2026, 9, 27), Kind: TipoMovimento.Entrata, Carta: carta),
            Intervista.Regola(stipendio, Oggi, carta, null));
    }

    [Theory]
    [InlineData("", 27)]
    [InlineData("650", 0)]
    [InlineData("650", 5)]
    public void Una_voce_incompleta_non_ha_regola(string importo, int giorno)
        => Assert.Null(Intervista.Regola(Voce(importo, giorno), Oggi, Guid.NewGuid(), null));

    [Theory]
    [InlineData("", "", "100", "Tocca dove li tieni.")]
    [InlineData("*", "  ", "100", "Scrivi come si chiama, per esempio Postepay.")]
    [InlineData("Satispay", "", "", "Scrivi quanto c'è, per esempio 850,00. Va bene anche 0.")]
    [InlineData("Satispay", "", "abc", "Scrivi quanto c'è, per esempio 850,00. Va bene anche 0.")]
    [InlineData("Satispay", "", "850,00", null)]
    [InlineData("Satispay", "", "0", null)]
    [InlineData("*", "Postepay", "-20", null)]
    public void Del_conto_si_dice_cosa_manca(string scelto, string libero, string importo, string? atteso)
    {
        var conto = new ContoScritto { Scelto = scelto, Libero = libero, Importo = importo };

        Assert.Equal(atteso, Intervista.ErroreConto(conto, Autore, [])?.Frase);
    }

    [Fact]
    public void Un_nome_di_conto_gia_usato_si_dice()
    {
        var carta = Carta("Satispay");
        var scelto = new ContoScritto { Scelto = "Satispay", Importo = "10" };
        var scritto = new ContoScritto { Scelto = ContoScritto.AltroNome, Libero = " satispay ", Importo = "10" };

        Assert.Equal("«Satispay» c'è già: scegli un altro nome.", Intervista.ErroreConto(scelto, Autore, [carta])?.Frase);
        Assert.Equal("«satispay» c'è già: scegli un altro nome.", Intervista.ErroreConto(scritto, Autore, [carta])?.Frase);
        Assert.Null(Intervista.ErroreConto(scelto, Autore, [Carta("Satispay", autore: Guid.NewGuid())]));

        // La carta del conto stesso non è un doppione.
        scelto.Carta = carta.Id;
        Assert.Null(Intervista.ErroreConto(scelto, Autore, [carta]));
    }

    [Fact]
    public void Una_voce_con_la_regola_si_rilegge_dai_dati()
    {
        var vecchia = Regola("Affitto o mutuo", 700, 1);
        // Cominciata questo mese e con il movimento ancora da uscire.
        var daUscire = Regola("Luce e gas", 90, 5, inizio: new DateTime(2026, 9, 5));
        // Già uscita: riparte il mese prossimo.
        var uscita = Regola("Telefono", 15.5m, 5, inizio: new DateTime(2026, 10, 5));
        // Cominciata questo mese, con un movimento fino a oggi.
        var segnata = Regola("Abbonamenti", 12, 5, inizio: new DateTime(2026, 9, 5));
        var stato = Intervista.Nuova();
        var regole = new[] { vecchia, daUscire, uscita, segnata };
        for (var i = 0; i < regole.Length; i++)
        {
            stato.Voci[i].Regola = regole[i].Id;
            stato.Voci[i].Importo = "1";
            stato.Voci[i].Giorno = 2;
        }

        Intervista.Riallinea(stato, Spazio, Autore,
            Dati(regole: regole, movimenti: [Movimento(daUscire, new DateTime(2026, 9, 30)), Movimento(segnata, new DateTime(2026, 9, 5))]), Oggi);

        Assert.Equal(new[] { "700,00", "90,00", "15,50", "12,00" }, stato.Voci.Select(v => v.Importo));
        Assert.Equal(new[] { 1, 5, 5, 5 }, stato.Voci.Select(v => v.Giorno));
        Assert.Equal(new[] { true, false, false, true }, stato.Voci.Select(v => v.DaPrima));
        Assert.False(stato.Voci[1].GiaUscita);
        Assert.True(stato.Voci[2].GiaUscita);
    }

    [Fact]
    public void Una_regola_sparita_o_finita_svuota_la_voce_pronta_e_toglie_la_libera()
    {
        var finita = Regola("Luce e gas", fine: new DateTime(2026, 6, 30));
        var stato = Intervista.Nuova();
        (stato.Voci[0].Regola, stato.Voci[0].Importo, stato.Voci[0].Giorno) = (Guid.NewGuid(), "650", 1);
        (stato.Voci[1].Regola, stato.Voci[1].Importo, stato.Voci[1].Giorno) = (finita.Id, "90", 1);
        stato.Voci.Add(new VoceMensile { Libera = true, Nome = "Palestra", Importo = "30", Giorno = 10, Regola = Guid.NewGuid() });

        Intervista.Riallinea(stato, Spazio, Autore, Dati(regole: [finita]), Oggi);

        Assert.Equal(4, stato.Voci.Count);
        Assert.All(stato.Voci, v =>
        {
            Assert.Null(v.Regola);
            Assert.False(v.Iniziata);
            Assert.Null(v.GiaUscita);
        });
    }

    [Fact]
    public void Le_voci_pronte_e_lo_stipendio_si_legano_alla_regola_con_lo_stesso_nome()
    {
        var affitto = Regola("AFFITTO O MUTUO", 700, 27);
        var stipendio = Regola("stipendio", 1500, 27, TipoMovimento.Entrata);
        var entrata = Regola("Telefono", tipo: TipoMovimento.Entrata);
        var finita = Regola("Abbonamenti", fine: new DateTime(2026, 6, 30));
        var stato = Intervista.Nuova();

        Intervista.Riallinea(stato, Spazio, Autore, Dati(regole: [affitto, stipendio, entrata, finita]), Oggi);

        Assert.Equal(affitto.Id, stato.Voci[0].Regola);
        Assert.Equal("700,00", stato.Voci[0].Importo);
        Assert.Equal(27, stato.Voci[0].Giorno);
        Assert.Null(stato.Voci[1].Regola);
        Assert.Null(stato.Voci[2].Regola);
        Assert.Null(stato.Voci[3].Regola);
        Assert.Equal(stipendio.Id, stato.Stipendio.Regola);
        Assert.Equal("1500,00", stato.Stipendio.Importo);
    }

    [Theory]
    [InlineData(2, null)]
    [InlineData(1, 12)]
    public void Una_regola_omonima_non_mensile_o_a_rate_non_si_lega(int ogniMesi, int? rate)
    {
        var regola = Regola("Luce e gas", 90, 27);
        (regola.EveryMonths, regola.Installments, regola.PlanTotal) = (ogniMesi, rate, regola.Amount * rate);
        var stato = Intervista.Nuova();

        Intervista.Riallinea(stato, Spazio, Autore, Dati(regole: [regola]), Oggi);

        Assert.Null(stato.Voci[1].Regola);
        Assert.False(stato.Voci[1].Iniziata);
    }

    [Fact]
    public void La_regola_omonima_di_un_altro_pagante_non_si_lega()
    {
        var regola = Regola("Luce e gas", 90, 27);
        regola.PaidBy = Guid.NewGuid();
        var stato = Intervista.Nuova();

        Intervista.Riallinea(stato, Spazio, Autore, Dati(regole: [regola]), Oggi);

        Assert.Null(stato.Voci[1].Regola);
        Assert.False(stato.Voci[1].Iniziata);
    }

    [Fact]
    public void Una_regola_creata_in_questa_apertura_resta_correggibile()
    {
        var regola = Regola("Affitto o mutuo", 650, 5, inizio: new DateTime(2026, 9, 5));
        var dati = Dati(regole: [regola], movimenti: [Movimento(regola, new DateTime(2026, 9, 5))]);
        StatoIntervista Risposta()
        {
            var stato = Intervista.Nuova();
            stato.Voci[0].Regola = regola.Id;
            stato.Voci[0].GiaUscita = true;
            return stato;
        }
        var subito = Risposta();
        var poi = Risposta();

        Intervista.Riallinea(subito, Spazio, Autore, dati, Oggi, new HashSet<Guid> { regola.Id });
        Intervista.Riallinea(poi, Spazio, Autore, dati, Oggi);

        Assert.Equal((false, (bool?)true), (subito.Voci[0].DaPrima, subito.Voci[0].GiaUscita));
        Assert.Equal((true, (bool?)null), (poi.Voci[0].DaPrima, poi.Voci[0].GiaUscita));
    }

    [Fact]
    public void Una_scheda_senza_carta_si_ricollega_al_conto_con_lo_stesso_nome_e_saldo_iniziale()
    {
        // Il saldo è scritto il 10, oggi è il 20.
        var carta = Carta("Conto in banca", 1000);
        var stato = Intervista.Nuova();
        stato.Conto = new ContoScritto { Scelto = "Conto in banca", Importo = "1000" };

        Intervista.Riallinea(stato, Spazio, Autore, Dati(carte: [carta]), Oggi);

        Assert.Equal(carta.Id, stato.Conto.Carta);
    }

    [Fact]
    public void Una_regola_gia_legata_non_si_lega_due_volte_e_il_mezzo_scritto_resta()
    {
        var telefono = Regola("Telefono", 15, 27);
        var affitto = Regola("Affitto o mutuo", 700, 27);
        var stato = Intervista.Nuova();
        stato.Voci[0].Importo = "65";
        stato.Voci.Add(new VoceMensile { Libera = true, Nome = "Telefono", Importo = "15", Giorno = 27, Regola = telefono.Id });
        stato.Voci.Add(new VoceMensile { Libera = true, Importo = "8" });

        Intervista.Riallinea(stato, Spazio, Autore, Dati(regole: [telefono, affitto]), Oggi);

        Assert.Equal(6, stato.Voci.Count);
        Assert.Null(stato.Voci[0].Regola);
        Assert.Equal("65", stato.Voci[0].Importo);
        Assert.Equal(0, stato.Voci[0].Giorno);
        Assert.Null(stato.Voci[2].Regola);
        Assert.False(stato.Voci[2].Iniziata);
        Assert.Equal(telefono.Id, stato.Voci[4].Regola);
        Assert.Null(stato.Voci[5].Regola);
        Assert.Equal("8", stato.Voci[5].Importo);
    }

    [Fact]
    public void Il_conto_si_rilegge_con_nome_e_saldo_di_adesso()
    {
        var carta = Carta("Postepay", 750);
        var stato = Intervista.Nuova();
        stato.Conto = new ContoScritto { Carta = carta.Id, Scelto = "Satispay", Importo = "100" };

        Intervista.Riallinea(stato, Spazio, Autore, Dati(carte: [carta]), Oggi);

        Assert.Equal(carta.Id, stato.Conto.Carta);
        Assert.Equal(ContoScritto.AltroNome, stato.Conto.Scelto);
        Assert.Equal("Postepay", stato.Conto.Nome);
        Assert.True(CalcoliCarte.ProvaSaldo(stato.Conto.Importo, out var saldo));
        Assert.Equal(750m, saldo);
    }

    [Theory]
    [InlineData(false, false, false)]
    [InlineData(true, true, false)]
    [InlineData(true, false, true)]
    public void Un_conto_sparito_nascosto_o_eliminato_si_ricomincia(bool presente, bool archiviata, bool eliminata)
    {
        var carta = Carta(archiviata: archiviata, eliminata: eliminata);
        var stato = Intervista.Nuova();
        stato.Conto = new ContoScritto { Carta = carta.Id, Scelto = "Satispay", Importo = "100" };

        Intervista.Riallinea(stato, Spazio, Autore, Dati(carte: presente ? [carta] : []), Oggi);

        Assert.Null(stato.Conto.Carta);
        Assert.Equal("", stato.Conto.Scelto);
        Assert.Equal("", stato.Conto.Importo);
    }

    [Fact]
    public void Uno_spazio_e_vuoto_solo_se_non_ha_niente()
    {
        var regola = Regola("Affitto o mutuo");

        Assert.True(Intervista.SpazioVuoto(Dati(), haCategorieUsate: false));
        Assert.False(Intervista.SpazioVuoto(Dati(), haCategorieUsate: true));
        Assert.False(Intervista.SpazioVuoto(Dati(carte: [Carta()]), false));
        Assert.False(Intervista.SpazioVuoto(Dati(carte: [Carta(archiviata: true)]), false));
        Assert.False(Intervista.SpazioVuoto(Dati(regole: [regola]), false));
        Assert.False(Intervista.SpazioVuoto(Dati(movimenti: [Movimento(regola, Oggi)]), false));
    }

    // Il saldo scritto il 10 è 1000; la voce da 300 cade il 5, oggi è il 20.
    [Theory]
    [InlineData(false, 700)]
    [InlineData(true, 1000)]
    public void Col_calcolo_vero_si_toglie_solo_cio_che_non_e_ancora_uscito(bool uscita, int atteso)
    {
        var carta = Carta(saldo: 1000);
        var voce = Voce("300", 5, uscita);
        var quando = Intervista.Quando(voce, Oggi, carta.OpeningBalanceOn)!;
        var regola = RecurringExpenseRepository.NuovaRegola(Spazio, Autore, Intervista.Regola(voce, Oggi, carta.Id, carta.OpeningBalanceOn)!);
        var movimenti = new List<Expense>();
        if (quando.SegnaSubito is { } data)
        {
            movimenti.Add(Movimento(regola, data));
            regola.MaterializedThrough = CalcoliRicorrenti.Periodo(quando.Inizio);
        }

        var spendibile = CalcoliSpendibile.Calcola(Spazio, new DatiCarte([carta], [regola], [], movimenti), Oggi)!;

        Assert.Equal(atteso, spendibile.Cifra);
    }

    [Fact]
    public void Uno_stipendio_arrivato_oggi_alza_il_saldo_della_carta()
    {
        var carta = Carta(saldo: 1000);
        var stipendio = Intervista.Nuova().Stipendio;
        stipendio.Importo = "1500";
        stipendio.Giorno = Oggi.Day;
        stipendio.GiaUscita = true;
        var quando = Intervista.Quando(stipendio, Oggi, carta.OpeningBalanceOn)!;
        var regola = RecurringExpenseRepository.NuovaRegola(Spazio, Autore, Intervista.Regola(stipendio, Oggi, carta.Id, carta.OpeningBalanceOn)!);

        Assert.Equal(Oggi, quando.SegnaSubito);
        var voce = Assert.Single(CalcoliCarte.Elenco(Spazio, new DatiCarte([carta], [regola], [], [Movimento(regola, quando.SegnaSubito!.Value)])));
        Assert.Equal(2500m, voce.Saldo);
    }
}
