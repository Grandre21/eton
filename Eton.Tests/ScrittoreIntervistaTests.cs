using Eton.Models;
using Eton.Services;

namespace Eton.Tests;

public class ScrittoreIntervistaTests
{
    private static readonly DateTime Oggi = new(2026, 9, 20);
    private static readonly Guid Spazio = Guid.NewGuid();
    private static readonly Guid Autore = Guid.NewGuid();

    // Il database in memoria. Ogni chiamata cede il controllo, così due scritture insieme si accavallano davvero.
    private sealed class ArchivioFinto : IArchivioIntervista
    {
        public List<Card> Carte { get; } = [];
        public List<RecurringExpense> Regole { get; } = [];
        public List<CardTransfer> Trasferimenti { get; } = [];
        public List<Expense> Movimenti { get; } = [];
        public List<string> Scritture { get; } = [];

        // La prossima chiamata a questa operazione fallisce, prima di scrivere o dopo (risposta persa).
        public (string Operazione, bool Dopo)? Guasto { get; set; }

        // Finché è acceso, togliere una regola fallisce; si somma al guasto qui sopra.
        public bool TogliRegolaRotta { get; set; }

        public int Quante(string operazione) => Scritture.Count(s => s == operazione);

        public async Task<DatiIntervista> LeggiAsync(Guid spazioId)
        {
            await Task.Yield();
            return new DatiIntervista(
                new DatiCarte(Carte.ToList(), Regole.ToList(), Trasferimenti.ToList(), Movimenti.Where(m => m.CardId is not null).ToList()),
                Movimenti.ToList());
        }

        public Task<Card> CreaContoAsync(Guid spazioId, Guid autore, string nome, decimal saldo, DateTime oggi)
            => Scrivi(nameof(CreaContoAsync), () =>
            {
                var carta = new Card
                {
                    Id = Guid.NewGuid(), SpaceId = spazioId, CreatedBy = autore, Name = nome, OpeningBalance = saldo, OpeningBalanceOn = oggi
                };
                Carte.Add(carta);
                return carta;
            });

        public Task<bool> ScegliPrincipaleAsync(Guid spazioId, Guid cartaId)
            => Scrivi(nameof(ScegliPrincipaleAsync), () =>
            {
                foreach (var c in Carte) c.IsPrimary = c.Id == cartaId;
                return true;
            });

        public Task<bool> RinominaContoAsync(Card letta, string nome)
            => Scrivi(nameof(RinominaContoAsync), () =>
            {
                Carte.Single(c => c.Id == letta.Id).Name = nome;
                return true;
            });

        public Task CorreggiSaldoAsync(Guid spazioId, Guid autore, Guid cartaId, decimal differenza, DateTime oggi)
            => Scrivi(nameof(CorreggiSaldoAsync), () =>
            {
                Trasferimenti.Add(CalcoliCarte.TrasferimentoDiAllineamento(spazioId, cartaId, differenza, oggi, null, autore));
                return true;
            });

        public Task TogliContoAsync(Card letta)
            => Scrivi(nameof(TogliContoAsync), () => Carte.RemoveAll(c => c.Id == letta.Id));

        public Task<RecurringExpense> CreaRegolaAsync(Guid spazioId, Guid autore, DatiRegola dati)
            => Scrivi(nameof(CreaRegolaAsync), () =>
            {
                var regola = RecurringExpenseRepository.NuovaRegola(spazioId, autore, dati);
                Regole.Add(regola);
                return regola;
            });

        public Task SegnaPrimaAsync(RecurringExpense regola, DateTime periodo, DateTime data)
            => Scrivi(nameof(SegnaPrimaAsync), () =>
            {
                var mese = new DateTime(periodo.Year, periodo.Month, 1);
                if (!Movimenti.Any(m => m.RecurringId == regola.Id && m.RecurringPeriod == mese))
                    Movimenti.Add(new Expense
                    {
                        Id = Guid.NewGuid(), SpaceId = regola.SpaceId, PaidBy = regola.PaidBy, Amount = regola.Amount, Kind = regola.Kind,
                        Description = regola.Description, Category = regola.Category, SpentOn = data, RecurringId = regola.Id,
                        RecurringPeriod = mese, CardId = regola.CardId, CreatedAt = Oggi
                    });
                regola.MaterializedThrough = CalcoliRicorrenti.Periodo(periodo);
                return true;
            });

        public Task<bool> SalvaRegolaAsync(RecurringExpense letta, DatiRegola dati)
            => Scrivi(nameof(SalvaRegolaAsync), () =>
            {
                var r = Regole.Single(x => x.Id == letta.Id);
                (r.Amount, r.Description, r.Category, r.EveryMonths, r.DayOfMonth, r.CardId, r.StartsOn)
                    = (dati.Importo, dati.Descrizione, dati.Categoria, dati.OgniMesi, dati.Giorno, dati.Carta, dati.Inizio);
                return true;
            });

        public Task<bool> TogliRegolaAsync(Guid regolaId)
            => Scrivi(nameof(TogliRegolaAsync), () =>
            {
                Movimenti.RemoveAll(m => m.RecurringId == regolaId);
                return Regole.RemoveAll(r => r.Id == regolaId) > 0;
            });

        private async Task<T> Scrivi<T>(string operazione, Func<T> scrivi)
        {
            await Task.Yield();
            Scritture.Add(operazione);
            var rotta = Guasto?.Operazione == operazione;
            var dopo = rotta && Guasto!.Value.Dopo;
            if (rotta) Guasto = null;
            if (TogliRegolaRotta && operazione == nameof(TogliRegolaAsync)) (rotta, dopo) = (true, false);
            if (rotta && !dopo) throw new InvalidOperationException($"guasto prima di scrivere: {operazione}");
            var esito = scrivi();
            if (dopo) throw new InvalidOperationException("risposta persa");
            return esito;
        }
    }

    private static VoceMensile Voce(string importo = "300", int giorno = 1, bool? uscita = false)
        => new() { Nome = "Affitto o mutuo", Icona = "casa", Categoria = "Casa", Importo = importo, Giorno = giorno, GiaUscita = uscita };

    private static ContoScritto Conto() => new() { Scelto = "Conto in banca", Importo = "1000" };

    private static Card Carta(string nome, bool principale = false)
        => new()
        {
            Id = Guid.NewGuid(), SpaceId = Spazio, CreatedBy = Autore, Name = nome, OpeningBalance = 1000,
            OpeningBalanceOn = new DateTime(2026, 9, 1), IsPrimary = principale
        };

    [Fact]
    public async Task Due_salvataggi_insieme_della_stessa_voce_creano_una_regola()
    {
        var archivio = new ArchivioFinto();
        var scrittore = new ScrittoreIntervista(archivio, []);
        var voce = Voce();

        await Task.WhenAll(scrittore.SalvaVoceAsync(Spazio, Autore, voce, Oggi), scrittore.SalvaVoceAsync(Spazio, Autore, voce, Oggi));

        var regola = Assert.Single(archivio.Regole);
        Assert.Equal(regola.Id, voce.Regola);
        Assert.Single(archivio.Movimenti);
        Assert.Equal(1, archivio.Quante(nameof(IArchivioIntervista.CreaRegolaAsync)));
    }

    [Fact]
    public async Task Se_la_risposta_della_regola_si_perde_riprovando_non_si_raddoppia()
    {
        var archivio = new ArchivioFinto { Guasto = (nameof(IArchivioIntervista.CreaRegolaAsync), Dopo: true) };
        var scrittore = new ScrittoreIntervista(archivio, []);
        var voce = Voce();

        await Assert.ThrowsAsync<InvalidOperationException>(() => scrittore.SalvaVoceAsync(Spazio, Autore, voce, Oggi));
        Assert.Null(voce.Regola);

        await scrittore.SalvaVoceAsync(Spazio, Autore, voce, Oggi);

        var regola = Assert.Single(archivio.Regole);
        Assert.Equal(regola.Id, voce.Regola);
        Assert.Single(archivio.Movimenti);
        Assert.Equal(1, archivio.Quante(nameof(IArchivioIntervista.CreaRegolaAsync)));
    }

    [Fact]
    public async Task Se_il_movimento_del_mese_non_si_scrive_la_regola_si_toglie()
    {
        var archivio = new ArchivioFinto { Guasto = (nameof(IArchivioIntervista.SegnaPrimaAsync), Dopo: false) };
        var voce = Voce();

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => new ScrittoreIntervista(archivio, []).SalvaVoceAsync(Spazio, Autore, voce, Oggi));

        Assert.Empty(archivio.Regole);
        Assert.Empty(archivio.Movimenti);
        Assert.Null(voce.Regola);
    }

    [Fact]
    public async Task Correggere_una_regola_non_partita_lascia_una_sola_regola_e_un_solo_movimento()
    {
        var archivio = new ArchivioFinto();
        var scrittore = new ScrittoreIntervista(archivio, []);
        var voce = Voce();
        await scrittore.SalvaVoceAsync(Spazio, Autore, voce, Oggi);

        voce.Importo = "350";
        var dati = await scrittore.SalvaVoceAsync(Spazio, Autore, voce, Oggi);

        var regola = Assert.Single(archivio.Regole);
        Assert.Equal(350m, regola.Amount);
        Assert.Equal(regola.Id, voce.Regola);
        var movimento = Assert.Single(archivio.Movimenti);
        Assert.Equal(350m, movimento.Amount);
        Assert.Equal(new DateTime(2026, 9, 30), movimento.SpentOn);
        Assert.Equal(350m, Assert.Single(dati.Movimenti).Amount);
    }

    [Theory]
    // Con un movimento fino a oggi, anche se cominciata questo mese.
    [InlineData("2026-09-01", true)]
    // Cominciata prima di questo mese, anche senza movimenti letti.
    [InlineData("2026-01-01", false)]
    public async Task Una_regola_partita_si_salva_senza_toccare_inizio_e_movimenti(string inizio, bool conMovimento)
    {
        var dal = DateTime.Parse(inizio, System.Globalization.CultureInfo.InvariantCulture);
        var archivio = new ArchivioFinto();
        var regola = RecurringExpenseRepository.NuovaRegola(Spazio, Autore, new DatiRegola(300, "Affitto o mutuo", "Casa", 1, 1, dal));
        archivio.Regole.Add(regola);
        if (conMovimento)
            archivio.Movimenti.Add(new Expense
            {
                Id = Guid.NewGuid(), SpaceId = Spazio, PaidBy = Autore, Amount = 300, Description = "Affitto o mutuo", Category = "Casa",
                SpentOn = new DateTime(2026, 9, 1), RecurringId = regola.Id, RecurringPeriod = new DateTime(2026, 9, 1), CreatedAt = Oggi
            });
        var voce = Voce("350", uscita: null);
        voce.Regola = regola.Id;
        voce.DaPrima = true;
        var scrittore = new ScrittoreIntervista(archivio, []);

        await scrittore.SalvaVoceAsync(Spazio, Autore, voce, Oggi);

        Assert.Equal(new[] { nameof(IArchivioIntervista.SalvaRegolaAsync) }, archivio.Scritture);
        Assert.Equal(350m, Assert.Single(archivio.Regole).Amount);
        Assert.Equal(dal, regola.StartsOn);
        Assert.Equal(regola.Id, voce.Regola);
        Assert.Equal(conMovimento ? 1 : 0, archivio.Movimenti.Count);
        Assert.All(archivio.Movimenti, m => Assert.Equal(300m, m.Amount));

        // Resa incompleta, una regola partita non si tocca.
        voce.Importo = "";
        await scrittore.SalvaVoceAsync(Spazio, Autore, voce, Oggi);

        Assert.Single(archivio.Scritture);
        Assert.Single(archivio.Regole);
        Assert.Equal(regola.Id, voce.Regola);
    }

    [Fact]
    public async Task Una_voce_uguale_non_scrive_niente()
    {
        var archivio = new ArchivioFinto();
        archivio.Carte.Add(Carta("Conto in banca", principale: true));
        var scrittore = new ScrittoreIntervista(archivio, []);
        var voce = Voce();
        await scrittore.SalvaVoceAsync(Spazio, Autore, voce, Oggi);
        var scritture = archivio.Scritture.Count;
        var regola = voce.Regola;

        await scrittore.SalvaVoceAsync(Spazio, Autore, voce, Oggi);

        Assert.Equal(scritture, archivio.Scritture.Count);
        Assert.Equal(regola, voce.Regola);
    }

    [Fact]
    public async Task Una_voce_resa_incompleta_si_toglie()
    {
        var archivio = new ArchivioFinto();
        var scrittore = new ScrittoreIntervista(archivio, []);
        var voce = Voce();
        await scrittore.SalvaVoceAsync(Spazio, Autore, voce, Oggi);

        voce.Importo = "";
        await scrittore.SalvaVoceAsync(Spazio, Autore, voce, Oggi);

        Assert.Empty(archivio.Regole);
        Assert.Empty(archivio.Movimenti);
        Assert.Null(voce.Regola);
    }

    [Fact]
    public async Task Due_salvataggi_insieme_del_conto_ne_creano_uno_e_lo_fanno_principale()
    {
        var archivio = new ArchivioFinto();
        var scrittore = new ScrittoreIntervista(archivio, []);
        var conto = Conto();

        await Task.WhenAll(scrittore.SalvaContoAsync(Spazio, Autore, conto, Oggi), scrittore.SalvaContoAsync(Spazio, Autore, conto, Oggi));

        var carta = Assert.Single(archivio.Carte);
        Assert.True(carta.IsPrimary);
        Assert.Equal(carta.Id, conto.Carta);
        Assert.Equal(1, archivio.Quante(nameof(IArchivioIntervista.CreaContoAsync)));
    }

    [Fact]
    public async Task Correggere_nome_e_saldo_tocca_lo_stesso_conto()
    {
        var archivio = new ArchivioFinto();
        var scrittore = new ScrittoreIntervista(archivio, []);
        var conto = Conto();
        await scrittore.SalvaContoAsync(Spazio, Autore, conto, Oggi);
        var id = conto.Carta;

        conto.Scelto = ContoScritto.AltroNome;
        conto.Libero = "Postepay";
        conto.Importo = "1200";
        var dati = await scrittore.SalvaContoAsync(Spazio, Autore, conto, Oggi);

        Assert.Equal(id, conto.Carta);
        Assert.Equal("Postepay", Assert.Single(archivio.Carte).Name);
        Assert.Equal(1200m, Assert.Single(CalcoliCarte.Elenco(Spazio, dati.Carte)).Saldo);
        Assert.Equal(1, archivio.Quante(nameof(IArchivioIntervista.CreaContoAsync)));
    }

    [Fact]
    public async Task Se_la_risposta_del_conto_si_perde_riprovando_non_si_raddoppia()
    {
        var archivio = new ArchivioFinto { Guasto = (nameof(IArchivioIntervista.CreaContoAsync), Dopo: true) };
        var scrittore = new ScrittoreIntervista(archivio, []);
        var conto = Conto();

        await Assert.ThrowsAsync<InvalidOperationException>(() => scrittore.SalvaContoAsync(Spazio, Autore, conto, Oggi));
        await scrittore.SalvaContoAsync(Spazio, Autore, conto, Oggi);

        var carta = Assert.Single(archivio.Carte);
        Assert.True(carta.IsPrimary);
        Assert.Equal(carta.Id, conto.Carta);
        Assert.Equal(1, archivio.Quante(nameof(IArchivioIntervista.CreaContoAsync)));
    }

    [Fact]
    public async Task Una_voce_scritta_prima_del_conto_risalvata_prende_la_carta_senza_doppioni()
    {
        var archivio = new ArchivioFinto();
        var scrittore = new ScrittoreIntervista(archivio, []);
        var voce = Voce();
        await scrittore.SalvaVoceAsync(Spazio, Autore, voce, Oggi);
        Assert.Null(Assert.Single(archivio.Regole).CardId);
        var conto = Conto();
        await scrittore.SalvaContoAsync(Spazio, Autore, conto, Oggi);

        await scrittore.SalvaVoceAsync(Spazio, Autore, voce, Oggi);

        var regola = Assert.Single(archivio.Regole);
        Assert.Equal(conto.Carta, regola.CardId);
        Assert.Equal(regola.Id, voce.Regola);
        Assert.Equal(conto.Carta, Assert.Single(archivio.Movimenti).CardId);
    }

    // Il «Sì» a un giorno passato, col saldo scritto prima: il movimento c'è già.
    private static async Task<(ArchivioFinto, ScrittoreIntervista, VoceMensile)> GiaSegnata()
    {
        var archivio = new ArchivioFinto();
        archivio.Carte.Add(Carta("Conto in banca", principale: true));
        var scrittore = new ScrittoreIntervista(archivio, []);
        var voce = Voce(giorno: 5, uscita: true);
        await scrittore.SalvaVoceAsync(Spazio, Autore, voce, Oggi);
        Assert.Equal(new DateTime(2026, 9, 5), Assert.Single(archivio.Movimenti).SpentOn);
        return (archivio, scrittore, voce);
    }

    [Fact]
    public async Task Cambiare_il_si_in_no_lascia_una_regola_col_solo_movimento_a_fine_mese()
    {
        var (archivio, scrittore, voce) = await GiaSegnata();

        voce.GiaUscita = false;
        await scrittore.SalvaVoceAsync(Spazio, Autore, voce, Oggi);

        var regola = Assert.Single(archivio.Regole);
        Assert.Equal(regola.Id, voce.Regola);
        Assert.Equal(new DateTime(2026, 9, 30), Assert.Single(archivio.Movimenti).SpentOn);
    }

    [Fact]
    public async Task Una_voce_appena_segnata_come_uscita_si_toglie_col_suo_movimento()
    {
        var (archivio, scrittore, voce) = await GiaSegnata();

        await scrittore.TogliVoceAsync(Spazio, voce, Oggi);

        Assert.Empty(archivio.Regole);
        Assert.Empty(archivio.Movimenti);
        Assert.Null(voce.Regola);
    }

    // Il «No» in cui non si scrive il movimento e nemmeno si riesce a togliere la regola.
    private static (ArchivioFinto, ScrittoreIntervista, VoceMensile) DoppioGuasto()
    {
        var archivio = new ArchivioFinto
        {
            Guasto = (nameof(IArchivioIntervista.SegnaPrimaAsync), Dopo: false), TogliRegolaRotta = true
        };
        return (archivio, new ScrittoreIntervista(archivio, []), Voce());
    }

    [Fact]
    public async Task Se_non_si_riesce_nemmeno_a_togliere_la_regola_esce_il_primo_errore()
    {
        var (_, scrittore, voce) = DoppioGuasto();

        var errore = await Assert.ThrowsAsync<InvalidOperationException>(() => scrittore.SalvaVoceAsync(Spazio, Autore, voce, Oggi));

        Assert.Contains(nameof(IArchivioIntervista.SegnaPrimaAsync), errore.Message);
    }

    [Fact]
    public async Task Riprovando_dopo_il_doppio_guasto_il_movimento_passato_diventa_quello_di_fine_mese()
    {
        var (archivio, scrittore, voce) = DoppioGuasto();
        await Assert.ThrowsAsync<InvalidOperationException>(() => scrittore.SalvaVoceAsync(Spazio, Autore, voce, Oggi));
        // La regola rimasta si materializza al giorno passato.
        var rimasta = Assert.Single(archivio.Regole);
        var passato = new DateTime(2026, 9, 1);
        archivio.Movimenti.Add(new Expense
        {
            Id = Guid.NewGuid(), SpaceId = Spazio, PaidBy = Autore, Amount = rimasta.Amount, Kind = rimasta.Kind,
            Description = rimasta.Description, Category = rimasta.Category, SpentOn = passato, RecurringId = rimasta.Id,
            RecurringPeriod = passato, CardId = rimasta.CardId, CreatedAt = Oggi
        });
        rimasta.MaterializedThrough = CalcoliRicorrenti.Periodo(passato);
        archivio.TogliRegolaRotta = false;

        await scrittore.SalvaVoceAsync(Spazio, Autore, voce, Oggi);

        var regola = Assert.Single(archivio.Regole);
        Assert.Equal(regola.Id, voce.Regola);
        Assert.Equal(new DateTime(2026, 9, 30), Assert.Single(archivio.Movimenti).SpentOn);
    }

    [Fact]
    public async Task Una_regola_non_partita_prende_la_carta_principale_restando_la_stessa()
    {
        var archivio = new ArchivioFinto();
        var scrittore = new ScrittoreIntervista(archivio, []);
        var voce = Voce(giorno: 27, uscita: null);
        await scrittore.SalvaVoceAsync(Spazio, Autore, voce, Oggi);
        var id = voce.Regola;
        Assert.Null(Assert.Single(archivio.Regole).CardId);
        Assert.Empty(archivio.Movimenti);
        voce.Creata = true;
        var carta = Carta("Conto in banca", principale: true);
        archivio.Carte.Add(carta);

        await scrittore.SalvaVoceAsync(Spazio, Autore, voce, Oggi);

        var regola = Assert.Single(archivio.Regole);
        Assert.Equal(id, regola.Id);
        Assert.Equal(id, voce.Regola);
        Assert.Equal(carta.Id, regola.CardId);
    }

    [Fact]
    public async Task Una_voce_uguale_a_una_regola_gia_data_ne_crea_un_altra()
    {
        var archivio = new ArchivioFinto();
        var prima = Voce();
        await new ScrittoreIntervista(archivio, []).SalvaVoceAsync(Spazio, Autore, prima, Oggi);
        var seconda = Voce();

        await new ScrittoreIntervista(archivio, [prima.Regola!.Value]).SalvaVoceAsync(Spazio, Autore, seconda, Oggi);

        Assert.Equal(2, archivio.Regole.Count);
        Assert.NotEqual(prima.Regola, seconda.Regola);
    }

    [Fact]
    public async Task Una_regola_non_scritta_dall_intervista_non_prende_la_carta_principale()
    {
        var archivio = new ArchivioFinto();
        var regola = RecurringExpenseRepository.NuovaRegola(Spazio, Autore,
            new DatiRegola(300, "Affitto o mutuo", "Casa", 1, 27, new DateTime(2026, 9, 27)));
        archivio.Regole.Add(regola);
        archivio.Carte.Add(Carta("Conto in banca", principale: true));
        var voce = Voce(giorno: 27, uscita: null);
        voce.Regola = regola.Id;
        voce.Creata = false;

        await new ScrittoreIntervista(archivio, []).SalvaVoceAsync(Spazio, Autore, voce, Oggi);

        Assert.Equal(regola.Id, Assert.Single(archivio.Regole).Id);
        Assert.Equal(regola.Id, voce.Regola);
        Assert.Null(regola.CardId);
    }

    [Fact]
    public async Task Una_regola_non_scritta_dall_intervista_non_si_cancella_se_la_voce_resta_a_meta()
    {
        var archivio = new ArchivioFinto();
        var regola = RecurringExpenseRepository.NuovaRegola(Spazio, Autore,
            new DatiRegola(300, "Affitto o mutuo", "Casa", 1, 27, new DateTime(2026, 9, 27)));
        archivio.Regole.Add(regola);
        var voce = Voce("", giorno: 27, uscita: null);
        voce.Regola = regola.Id;
        voce.Creata = false;

        await new ScrittoreIntervista(archivio, []).SalvaVoceAsync(Spazio, Autore, voce, Oggi);

        Assert.Empty(archivio.Scritture);
        Assert.Equal(regola.Id, Assert.Single(archivio.Regole).Id);
        Assert.Equal(regola.Id, voce.Regola);
    }

    [Fact]
    public async Task La_voce_che_crea_la_regola_si_segna_creata()
    {
        var voce = Voce();

        await new ScrittoreIntervista(new ArchivioFinto(), []).SalvaVoceAsync(Spazio, Autore, voce, Oggi);

        Assert.True(voce.Creata);
    }

    // Voce() scriverebbe una regola mensile che comincia il 1° settembre.
    [Theory]
    [InlineData(12, null, false, "2026-09-01")]
    [InlineData(1, 12, false, "2026-09-01")]
    [InlineData(1, null, true, "2026-09-01")]
    [InlineData(1, null, false, "2026-01-01")]
    public async Task Una_regola_annuale_a_rate_o_fondo_non_si_riprende_come_identica(int ogniMesi, int? rate, bool fondo, string inizio)
    {
        var dal = DateTime.Parse(inizio, System.Globalization.CultureInfo.InvariantCulture);
        var archivio = new ArchivioFinto();
        var altra = RecurringExpenseRepository.NuovaRegola(Spazio, Autore,
            new DatiRegola(300, "Affitto o mutuo", "Casa", ogniMesi, 1, dal, rate, rate * 300, Fondo: fondo));
        archivio.Regole.Add(altra);
        var voce = Voce();

        await new ScrittoreIntervista(archivio, []).SalvaVoceAsync(Spazio, Autore, voce, Oggi);

        Assert.Equal(2, archivio.Regole.Count);
        Assert.NotEqual(altra.Id, voce.Regola);
        Assert.Equal((ogniMesi, rate, fondo, dal), (altra.EveryMonths, altra.Installments, altra.IsFund, altra.StartsOn));
        Assert.DoesNotContain(archivio.Movimenti, m => m.RecurringId == altra.Id);
    }

    [Fact]
    public async Task Se_il_movimento_fallisce_una_regola_ripresa_non_si_toglie()
    {
        var archivio = new ArchivioFinto { Guasto = (nameof(IArchivioIntervista.SegnaPrimaAsync), Dopo: false) };
        var ripresa = RecurringExpenseRepository.NuovaRegola(Spazio, Autore,
            new DatiRegola(300, "Affitto o mutuo", "Casa", 1, 1, new DateTime(2026, 9, 1)));
        archivio.Regole.Add(ripresa);
        var scrittore = new ScrittoreIntervista(archivio, []);
        var voce = Voce();

        var errore = await Assert.ThrowsAsync<InvalidOperationException>(() => scrittore.SalvaVoceAsync(Spazio, Autore, voce, Oggi));

        Assert.Contains(nameof(IArchivioIntervista.SegnaPrimaAsync), errore.Message);
        Assert.Equal(0, archivio.Quante(nameof(IArchivioIntervista.TogliRegolaAsync)));
        Assert.Null(voce.Regola);

        await scrittore.SalvaVoceAsync(Spazio, Autore, voce, Oggi);

        Assert.Equal(ripresa.Id, voce.Regola);
        Assert.Equal(ripresa.Id, Assert.Single(archivio.Regole).Id);
        Assert.Equal(ripresa.Id, Assert.Single(archivio.Movimenti).RecurringId);
        Assert.Equal(0, archivio.Quante(nameof(IArchivioIntervista.CreaRegolaAsync)));
    }

    [Fact]
    public async Task Rifare_una_regola_tiene_la_sua_carta_e_la_sua_categoria()
    {
        var archivio = new ArchivioFinto();
        var altra = Carta("Satispay");
        archivio.Carte.AddRange([Carta("Conto in banca", principale: true), altra]);
        var scrittore = new ScrittoreIntervista(archivio, []);
        var voce = Voce();
        await scrittore.SalvaVoceAsync(Spazio, Autore, voce, Oggi);
        // Poi, dalla sua pagina: un'altra carta e un'altra categoria.
        var prima = Assert.Single(archivio.Regole);
        (prima.CardId, prima.Category) = (altra.Id, "Svago");

        voce.Importo = "350";
        await scrittore.SalvaVoceAsync(Spazio, Autore, voce, Oggi);

        var regola = Assert.Single(archivio.Regole);
        Assert.Equal(350m, regola.Amount);
        Assert.Equal(((Guid?)altra.Id, "Svago"), (regola.CardId, regola.Category));
        var movimento = Assert.Single(archivio.Movimenti);
        Assert.Equal(((Guid?)altra.Id, "Svago"), (movimento.CardId, movimento.Category));
    }

    [Fact]
    public async Task Se_la_risposta_del_conto_si_perde_riprovando_il_giorno_dopo_si_riprende()
    {
        var archivio = new ArchivioFinto { Guasto = (nameof(IArchivioIntervista.CreaContoAsync), Dopo: true) };
        var scrittore = new ScrittoreIntervista(archivio, []);
        var conto = Conto();
        await Assert.ThrowsAsync<InvalidOperationException>(() => scrittore.SalvaContoAsync(Spazio, Autore, conto, Oggi));

        await scrittore.SalvaContoAsync(Spazio, Autore, conto, Oggi.AddDays(1));

        var carta = Assert.Single(archivio.Carte);
        Assert.Equal(carta.Id, conto.Carta);
        Assert.Equal(1, archivio.Quante(nameof(IArchivioIntervista.CreaContoAsync)));
    }

    [Fact]
    public void Si_toglie_solo_un_conto_non_principale_e_senza_niente_sopra()
    {
        var principale = Carta("Conto in banca", principale: true);
        var altro = Carta("Satispay");
        var spesa = new Expense { Id = Guid.NewGuid(), SpaceId = Spazio, Amount = 5, SpentOn = Oggi, CardId = altro.Id };
        var passaggio = CalcoliCarte.TrasferimentoDiAllineamento(Spazio, altro.Id, 10, Oggi, null, Autore);
        var regola = RecurringExpenseRepository.NuovaRegola(Spazio, Autore,
            new DatiRegola(9, "Abbonamenti", "Svago", 1, 1, Oggi, Carta: altro.Id));

        DatiIntervista Dati(RecurringExpense[] regole, CardTransfer[] trasferimenti, Expense[] spese)
            => new(new DatiCarte([principale, altro], regole, trasferimenti, spese), spese);

        Assert.True(ScrittoreIntervista.PuoTogliereConto(altro.Id, Dati([], [], [])));
        Assert.False(ScrittoreIntervista.PuoTogliereConto(principale.Id, Dati([], [], [])));
        Assert.False(ScrittoreIntervista.PuoTogliereConto(altro.Id, Dati([], [], [spesa])));
        Assert.False(ScrittoreIntervista.PuoTogliereConto(altro.Id, Dati([], [passaggio], [])));
        Assert.False(ScrittoreIntervista.PuoTogliereConto(altro.Id, Dati([regola], [], [])));
    }
}
