using System.Globalization;
using Eton.Models;
using Eton.Services;

namespace Eton.Tests;

public class ScrittoreProcedureTests
{
    private static readonly DateTime Oggi = new(2026, 9, 20);
    private static readonly Guid Spazio = Guid.NewGuid();
    private static readonly Guid Autore = Guid.NewGuid();

    // Il database in memoria. Ogni chiamata cede il controllo, così due scritture insieme si accavallano davvero.
    internal sealed class ArchivioFinto : IArchivioProcedure
    {
        public List<Card> Carte { get; } = [];
        public List<CardTransfer> Trasferimenti { get; } = [];
        public List<CardTransferRule> Passaggi { get; } = [];
        public List<Expense> Movimenti { get; } = [];
        public List<CategoryBudget> Limiti { get; } = [];
        public List<string> Personali { get; } = [];
        public List<string> Scritture { get; } = [];

        // La prossima chiamata a questa operazione fallisce, prima di scrivere o dopo (risposta persa).
        public (string Operazione, bool Dopo)? Guasto { get; set; }

        public int Quante(string operazione) => Scritture.Count(s => s == operazione);

        public async Task<DatiProcedure> LeggiAsync(Guid spazioId)
        {
            await Task.Yield();
            var carte = new DatiCarte(Carte.Select(Copia).ToList(), [], Trasferimenti.ToList(),
                Movimenti.Where(m => m.CardId is not null).ToList()) { Passaggi = Passaggi.ToList() };
            return new DatiProcedure(carte, Limiti.ToList(), Personali.ToList(), Movimenti.ToList());
        }

        public Task CreaCategoriaAsync(Guid spazioId, Guid autore, string nome)
            => Scrivi(nameof(CreaCategoriaAsync), () =>
            {
                Personali.Add(nome);
                return true;
            });

        public Task CreaLimiteAsync(Guid spazioId, Guid autore, string categoria, decimal importo, DateTime inizio, Guid id)
            => Scrivi(nameof(CreaLimiteAsync), () =>
            {
                if (Limiti.Any(l => l.Id == id)) throw new InvalidOperationException("limite doppio");
                Limiti.Add(new CategoryBudget
                {
                    Id = id, SpaceId = spazioId, CreatedBy = autore, Category = categoria, Amount = importo, StartsOn = inizio
                });
                return true;
            });

        public Task<bool> TogliLimiteAsync(Guid limiteId)
            => Scrivi(nameof(TogliLimiteAsync), () => Limiti.RemoveAll(l => l.Id == limiteId) > 0);

        public Task CreaSalvadanaioAsync(Guid spazioId, Guid autore, string nome, DateTime oggi, Guid madre, Guid id)
            => Scrivi(nameof(CreaSalvadanaioAsync), () =>
            {
                if (Carte.Any(c => c.Id == id)) throw new InvalidOperationException("carta doppia");
                Carte.Add(new Card
                {
                    Id = id, SpaceId = spazioId, CreatedBy = autore, Name = nome, OpeningBalanceOn = oggi,
                    Kind = TipoCarta.Risparmio, ParentId = madre
                });
                return true;
            });

        public Task<bool> SalvaObiettivoAsync(Guid cartaId, decimal? obiettivo, DateTime? entro)
            => Scrivi(nameof(SalvaObiettivoAsync), () =>
            {
                if (Carte.FirstOrDefault(c => c.Id == cartaId) is not { } carta) return false;
                (carta.Obiettivo, carta.ObiettivoEntro) = (obiettivo, entro);
                return true;
            });

        public Task TrasferisciAsync(Guid spazioId, Guid autore, Guid? da, Guid a, decimal importo, DateTime data, Guid id)
            => Scrivi(nameof(TrasferisciAsync), () =>
            {
                if (Trasferimenti.Any(t => t.Id == id)) throw new InvalidOperationException("trasferimento doppio");
                Trasferimenti.Add(new CardTransfer
                {
                    Id = id, SpaceId = spazioId, FromCardId = da, ToCardId = a, Amount = importo, TransferredOn = data,
                    Note = "Messi da parte", CreatedBy = autore, CreatedAt = data
                });
                return true;
            });

        public Task<bool> AnnullaTrasferimentoAsync(Guid id)
            => Scrivi(nameof(AnnullaTrasferimentoAsync), () => Trasferimenti.RemoveAll(t => t.Id == id) > 0);

        public Task CreaPassaggioAsync(Guid spazioId, Guid autore, Guid da, Guid a, DatiPassaggio dati, Guid id)
            => Scrivi(nameof(CreaPassaggioAsync), () =>
            {
                if (Passaggi.Any(p => p.Id == id)) throw new InvalidOperationException("regola doppia");
                Passaggi.Add(new CardTransferRule
                {
                    Id = id, SpaceId = spazioId, CreatedBy = autore, FromCardId = da, ToCardId = a, Mode = dati.Modo,
                    Amount = dati.Importo, Cadence = dati.Cadenza, DayOfMonth = dati.Giorno, Weekday = dati.GiornoSettimana,
                    IntervalWeeks = dati.Settimane, StartsOn = dati.Inizio, Note = dati.Nota
                });
                return true;
            });

        public Task<bool> TogliPassaggioAsync(Guid id)
            => Scrivi(nameof(TogliPassaggioAsync), () => Passaggi.RemoveAll(p => p.Id == id) > 0);

        public Task TogliSalvadanaioAsync(Card letta)
            => Scrivi(nameof(TogliSalvadanaioAsync), () => Carte.RemoveAll(c => c.Id == letta.Id));

        // Come dal database: chi ha letto una carta non la vede cambiare sotto le mani.
        private static Card Copia(Card c) => new()
        {
            Id = c.Id, SpaceId = c.SpaceId, CreatedBy = c.CreatedBy, Name = c.Name, OpeningBalance = c.OpeningBalance,
            OpeningBalanceOn = c.OpeningBalanceOn, IsPrimary = c.IsPrimary, Archived = c.Archived, Kind = c.Kind,
            ParentId = c.ParentId, Obiettivo = c.Obiettivo, ObiettivoEntro = c.ObiettivoEntro
        };

        private async Task<T> Scrivi<T>(string operazione, Func<T> scrivi)
        {
            await Task.Yield();
            Scritture.Add(operazione);
            var rotta = Guasto?.Operazione == operazione;
            var dopo = rotta && Guasto!.Value.Dopo;
            if (rotta) Guasto = null;
            if (rotta && !dopo) throw new InvalidOperationException($"guasto prima di scrivere: {operazione}");
            var esito = scrivi();
            if (dopo) throw new InvalidOperationException("risposta persa");
            return esito;
        }
    }

    private static BozzaMeno Meno(string scelta = "Spesa", string libera = "")
        => new() { Scelta = scelta, Libera = libera, Importo = "60", Passo = PassoMeno.Fine };

    private static BozzaParte Parte(string importo = "50", string serve = "500", bool ogniMese = false, int giorno = 5)
        => new() { Scelto = "Vacanze", Importo = importo, Serve = serve, OgniMese = ogniMese, Giorno = giorno, Passo = PassoParte.Fine };

    private static (ArchivioFinto, Card) ConConto()
    {
        var conto = new Card
        {
            Id = Guid.NewGuid(), SpaceId = Spazio, CreatedBy = Autore, Name = "Conto", OpeningBalance = 1000,
            OpeningBalanceOn = new DateTime(2026, 9, 1), IsPrimary = true
        };
        var archivio = new ArchivioFinto();
        archivio.Carte.Add(conto);
        return (archivio, conto);
    }

    private static Card SalvadanaioInUso(ArchivioFinto archivio, Card conto, decimal? obiettivo = null, DateTime? entro = null)
    {
        var carta = new Card
        {
            Id = Guid.NewGuid(), SpaceId = Spazio, CreatedBy = Autore, Name = "Vacanze", OpeningBalanceOn = new DateTime(2026, 9, 1),
            Kind = TipoCarta.Risparmio, ParentId = conto.Id, Obiettivo = obiettivo, ObiettivoEntro = entro
        };
        archivio.Carte.Add(carta);
        return carta;
    }

    // Una bozza che ha scelto un salvadanaio che c'era già: il nome scelto resta vuoto.
    private static BozzaParte SuQuello(Card salvadanaio, string serve = "500", bool ogniMese = false)
    {
        var b = Parte(serve: serve, ogniMese: ogniMese);
        b.Scelto = "";
        b.Salvadanaio = salvadanaio.Id;
        return b;
    }

    [Fact]
    public async Task Meno_scrive_un_limite_e_la_bozza_lo_ricorda()
    {
        var archivio = new ArchivioFinto();
        var b = Meno();

        Assert.Null(await new ScrittoreProcedure(archivio).SalvaAsync(Spazio, Autore, b, Oggi));

        var limite = Assert.Single(archivio.Limiti);
        Assert.Equal((Spazio, Autore, "Spesa", 60m), (limite.SpaceId, limite.CreatedBy, limite.Category, limite.Amount));
        Assert.Equal(new DateTime(2026, 9, 1), limite.StartsOn);
        Assert.Equal(limite.Id, b.Limite);
        Assert.True(b.Finita);
        Assert.Equal(new[] { nameof(IArchivioProcedure.CreaLimiteAsync) }, archivio.Scritture);
    }

    [Fact]
    public async Task Una_categoria_nuova_si_crea_prima_del_limite()
    {
        var archivio = new ArchivioFinto();

        await new ScrittoreProcedure(archivio).SalvaAsync(Spazio, Autore, Meno(Procedure.Altro, "Medicine"), Oggi);

        Assert.Equal(new[] { nameof(IArchivioProcedure.CreaCategoriaAsync), nameof(IArchivioProcedure.CreaLimiteAsync) }, archivio.Scritture);
        Assert.Equal("Medicine", Assert.Single(archivio.Personali));
        Assert.Equal("Medicine", Assert.Single(archivio.Limiti).Category);
    }

    [Theory]
    [InlineData("animali", "Animali")]
    [InlineData("spesa", "Spesa")]
    public async Task Una_categoria_che_c_e_gia_non_si_ricrea(string scritta, string vera)
    {
        var archivio = new ArchivioFinto();
        archivio.Personali.Add("Animali");

        await new ScrittoreProcedure(archivio).SalvaAsync(Spazio, Autore, Meno(Procedure.Altro, scritta), Oggi);

        Assert.Equal(new[] { nameof(IArchivioProcedure.CreaLimiteAsync) }, archivio.Scritture);
        Assert.Equal(vera, Assert.Single(archivio.Limiti).Category);
    }

    [Fact]
    public async Task Due_tocchi_su_Meno_insieme_o_dopo_scrivono_una_volta()
    {
        var archivio = new ArchivioFinto();
        var scrittore = new ScrittoreProcedure(archivio);
        var b = Meno(Procedure.Altro, "Medicine");

        var insieme = await Task.WhenAll(scrittore.SalvaAsync(Spazio, Autore, b, Oggi), scrittore.SalvaAsync(Spazio, Autore, b, Oggi));
        var dopo = await scrittore.SalvaAsync(Spazio, Autore, b, Oggi);

        Assert.All(insieme, m => Assert.Null(m));
        Assert.Null(dopo);
        Assert.Equal(1, archivio.Quante(nameof(IArchivioProcedure.CreaCategoriaAsync)));
        Assert.Equal(1, archivio.Quante(nameof(IArchivioProcedure.CreaLimiteAsync)));
        Assert.Equal(Assert.Single(archivio.Limiti).Id, b.Limite);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Un_limite_comparso_nel_frattempo_ferma_la_scrittura(bool mio)
    {
        var archivio = new ArchivioFinto();
        archivio.Limiti.Add(new CategoryBudget
        {
            Id = Guid.NewGuid(), SpaceId = Spazio, CreatedBy = mio ? Autore : Guid.NewGuid(), Category = "Spesa", Amount = 60,
            StartsOn = new DateTime(2026, 9, 1)
        });
        var b = Meno();

        var mancanza = await new ScrittoreProcedure(archivio).SalvaAsync(Spazio, Autore, b, Oggi);

        Assert.Equal(new Mancanza("Per «Spesa» c'è già un limite: lo trovi in Home.", "categoria"), mancanza);
        Assert.Empty(archivio.Scritture);
        Assert.Null(b.Limite);
    }

    [Theory]
    [InlineData(nameof(IArchivioProcedure.CreaCategoriaAsync), false)]
    [InlineData(nameof(IArchivioProcedure.CreaCategoriaAsync), true)]
    [InlineData(nameof(IArchivioProcedure.CreaLimiteAsync), false)]
    [InlineData(nameof(IArchivioProcedure.CreaLimiteAsync), true)]
    public async Task Meno_interrotto_riprovando_non_raddoppia(string operazione, bool rispostaPersa)
    {
        var archivio = new ArchivioFinto { Guasto = (operazione, rispostaPersa) };
        var scrittore = new ScrittoreProcedure(archivio);
        var b = Meno(Procedure.Altro, "Medicine");

        await Assert.ThrowsAsync<InvalidOperationException>(() => scrittore.SalvaAsync(Spazio, Autore, b, Oggi));
        Assert.False(b.Finita);
        Assert.True(b.Tentata);

        Assert.Null(await scrittore.SalvaAsync(Spazio, Autore, b, Oggi));

        Assert.Equal("Medicine", Assert.Single(archivio.Personali));
        Assert.Equal(Assert.Single(archivio.Limiti).Id, b.Limite);
        Assert.True(b.Finita);
    }

    [Fact]
    public async Task Annullare_Meno_dopo_una_risposta_persa_toglie_il_limite()
    {
        var archivio = new ArchivioFinto { Guasto = (nameof(IArchivioProcedure.CreaLimiteAsync), true) };
        var scrittore = new ScrittoreProcedure(archivio);
        var b = Meno();
        await Assert.ThrowsAsync<InvalidOperationException>(() => scrittore.SalvaAsync(Spazio, Autore, b, Oggi));

        Assert.True(await scrittore.AnnullaAsync(Spazio, b));

        Assert.Empty(archivio.Limiti);
        Assert.Null(b.Limite);
    }

    [Theory]
    [InlineData(nameof(IArchivioProcedure.CreaCategoriaAsync))]
    [InlineData(nameof(IArchivioProcedure.CreaLimiteAsync))]
    public async Task Annullare_Meno_dopo_un_guasto_prima_di_scrivere_pulisce_la_bozza(string operazione)
    {
        var archivio = new ArchivioFinto { Guasto = (operazione, false) };
        var scrittore = new ScrittoreProcedure(archivio);
        var b = Meno(Procedure.Altro, "Medicine");
        await Assert.ThrowsAsync<InvalidOperationException>(() => scrittore.SalvaAsync(Spazio, Autore, b, Oggi));

        Assert.True(await scrittore.AnnullaAsync(Spazio, b));

        Assert.Empty(archivio.Limiti);
        Assert.Null(b.Limite);
        Assert.False(b.Tentata);
        Assert.False(b.Finita);
    }

    [Fact]
    public async Task Annullare_Meno_toglie_il_limite_e_poi_si_puo_risalvare()
    {
        var archivio = new ArchivioFinto();
        var scrittore = new ScrittoreProcedure(archivio);
        var b = Meno();
        await scrittore.SalvaAsync(Spazio, Autore, b, Oggi);

        Assert.True(await scrittore.AnnullaAsync(Spazio, b));
        Assert.Empty(archivio.Limiti);
        Assert.Null(b.Limite);
        Assert.False(b.Finita);

        Assert.Null(await scrittore.SalvaAsync(Spazio, Autore, b, Oggi));
        Assert.Equal(Assert.Single(archivio.Limiti).Id, b.Limite);
    }

    [Fact]
    public async Task Annullare_un_limite_che_non_c_e_piu_riesce()
    {
        var archivio = new ArchivioFinto();
        var scrittore = new ScrittoreProcedure(archivio);
        var b = Meno();
        await scrittore.SalvaAsync(Spazio, Autore, b, Oggi);
        archivio.Limiti.Clear();

        Assert.True(await scrittore.AnnullaAsync(Spazio, b));
    }

    [Fact]
    public async Task Parte_scrive_salvadanaio_obiettivo_e_trasferimento_nell_ordine()
    {
        var (archivio, conto) = ConConto();
        var b = Parte();

        Assert.Null(await new ScrittoreProcedure(archivio).SalvaAsync(Spazio, Autore, b, Oggi));

        Assert.Equal(new[]
        {
            nameof(IArchivioProcedure.CreaSalvadanaioAsync), nameof(IArchivioProcedure.SalvaObiettivoAsync),
            nameof(IArchivioProcedure.TrasferisciAsync)
        }, archivio.Scritture);
        var salvadanaio = Assert.Single(archivio.Carte, c => c.Kind == TipoCarta.Risparmio);
        Assert.Equal(("Vacanze", (Guid?)conto.Id, 0m, Oggi),
            (salvadanaio.Name, salvadanaio.ParentId, salvadanaio.OpeningBalance, salvadanaio.OpeningBalanceOn));
        Assert.Equal(500m, salvadanaio.Obiettivo);
        var trasferimento = Assert.Single(archivio.Trasferimenti);
        Assert.Equal(((Guid?)conto.Id, (Guid?)salvadanaio.Id, 50m, Oggi),
            (trasferimento.FromCardId, trasferimento.ToCardId, trasferimento.Amount, trasferimento.TransferredOn));
        Assert.Equal(trasferimento.Id, b.Trasferimento);
        Assert.Equal(salvadanaio.Id, b.Salvadanaio);
        Assert.True(b.Creato);
        Assert.True(b.Finita);
        Assert.Null(b.Passaggio);
    }

    [Fact]
    public async Task Da_fuori_il_trasferimento_non_ha_una_carta_di_partenza()
    {
        var (archivio, _) = ConConto();
        var b = Parte();
        b.DaFuori = true;

        Assert.Null(await new ScrittoreProcedure(archivio).SalvaAsync(Spazio, Autore, b, Oggi));

        var salvadanaio = Assert.Single(archivio.Carte, c => c.Kind == TipoCarta.Risparmio);
        var trasferimento = Assert.Single(archivio.Trasferimenti);
        Assert.Equal(((Guid?)null, (Guid?)salvadanaio.Id, 50m),
            (trasferimento.FromCardId, trasferimento.ToCardId, trasferimento.Amount));
    }

    [Theory]
    [InlineData("")]
    [InlineData("0")]
    public async Task Senza_importo_non_si_trasferisce_niente(string importo)
    {
        var (archivio, _) = ConConto();

        await new ScrittoreProcedure(archivio).SalvaAsync(Spazio, Autore, Parte(importo, serve: ""), Oggi);

        Assert.Equal(new[] { nameof(IArchivioProcedure.CreaSalvadanaioAsync) }, archivio.Scritture);
        Assert.Empty(archivio.Trasferimenti);
    }

    [Theory]
    [InlineData("500")]
    [InlineData("")]
    public async Task Un_salvadanaio_che_c_era_non_si_ricrea_e_il_suo_obiettivo_resta(string serve)
    {
        var (archivio, conto) = ConConto();
        var salvadanaio = SalvadanaioInUso(archivio, conto, obiettivo: 500);
        var b = SuQuello(salvadanaio, serve);

        Assert.Null(await new ScrittoreProcedure(archivio).SalvaAsync(Spazio, Autore, b, Oggi));

        Assert.Equal(new[] { nameof(IArchivioProcedure.TrasferisciAsync) }, archivio.Scritture);
        Assert.Equal(500m, salvadanaio.Obiettivo);
        Assert.Equal((Guid?)salvadanaio.Id, Assert.Single(archivio.Trasferimenti).ToCardId);
        Assert.False(b.Creato);
        Assert.Null(b.ObiettivoPrima);
    }

    [Theory]
    [InlineData("2026-09-20", 5, "2026-10-05")]
    [InlineData("2026-09-05", 25, "2026-10-25")]
    [InlineData("2027-01-31", 28, "2027-02-28")]
    [InlineData("2026-12-15", 1, "2027-01-01")]
    public async Task Ogni_mese_trasferisce_oggi_e_ripete_dal_mese_dopo(string oggi, int giorno, string inizio)
    {
        var adesso = DateTime.Parse(oggi, CultureInfo.InvariantCulture);
        var (archivio, conto) = ConConto();
        var b = Parte(ogniMese: true, giorno: giorno);

        await new ScrittoreProcedure(archivio).SalvaAsync(Spazio, Autore, b, adesso);

        var salvadanaio = Assert.Single(archivio.Carte, c => c.Kind == TipoCarta.Risparmio);
        Assert.Equal(adesso, Assert.Single(archivio.Trasferimenti).TransferredOn);
        var regola = Assert.Single(archivio.Passaggi);
        Assert.Equal((conto.Id, salvadanaio.Id, (Guid?)Autore, 50m), (regola.FromCardId, regola.ToCardId, regola.CreatedBy, regola.Amount));
        Assert.Equal((ModoPassaggio.Fisso, CadenzaPassaggio.Mensile, (int?)giorno), (regola.Mode, regola.Cadence, regola.DayOfMonth));
        Assert.Equal(DateTime.Parse(inizio, CultureInfo.InvariantCulture), regola.StartsOn.Date);
        Assert.Equal("Messi da parte", regola.Note);
        Assert.Equal(regola.Id, b.Passaggio);
    }

    [Theory]
    [InlineData(nameof(IArchivioProcedure.CreaSalvadanaioAsync), false)]
    [InlineData(nameof(IArchivioProcedure.CreaSalvadanaioAsync), true)]
    [InlineData(nameof(IArchivioProcedure.SalvaObiettivoAsync), false)]
    [InlineData(nameof(IArchivioProcedure.SalvaObiettivoAsync), true)]
    [InlineData(nameof(IArchivioProcedure.TrasferisciAsync), false)]
    [InlineData(nameof(IArchivioProcedure.TrasferisciAsync), true)]
    [InlineData(nameof(IArchivioProcedure.CreaPassaggioAsync), false)]
    [InlineData(nameof(IArchivioProcedure.CreaPassaggioAsync), true)]
    public async Task Parte_interrotta_riprovando_non_raddoppia(string operazione, bool rispostaPersa)
    {
        var (archivio, _) = ConConto();
        archivio.Guasto = (operazione, rispostaPersa);
        var scrittore = new ScrittoreProcedure(archivio);
        var b = Parte(ogniMese: true);

        await Assert.ThrowsAsync<InvalidOperationException>(() => scrittore.SalvaAsync(Spazio, Autore, b, Oggi));
        Assert.False(b.Finita);
        Assert.True(b.Tentata);

        Assert.Null(await scrittore.SalvaAsync(Spazio, Autore, b, Oggi));

        var salvadanaio = Assert.Single(archivio.Carte, c => c.Kind == TipoCarta.Risparmio);
        Assert.Equal(500m, salvadanaio.Obiettivo);
        Assert.Equal(salvadanaio.Id, b.Salvadanaio);
        Assert.Equal(Assert.Single(archivio.Trasferimenti).Id, b.Trasferimento);
        Assert.Equal(Assert.Single(archivio.Passaggi).Id, b.Passaggio);
        Assert.True(b.Creato);
        Assert.True(b.Finita);
    }

    [Fact]
    public async Task Due_tocchi_su_Parte_insieme_o_dopo_scrivono_una_volta()
    {
        var (archivio, _) = ConConto();
        var scrittore = new ScrittoreProcedure(archivio);
        var b = Parte(ogniMese: true);

        var insieme = await Task.WhenAll(scrittore.SalvaAsync(Spazio, Autore, b, Oggi), scrittore.SalvaAsync(Spazio, Autore, b, Oggi));
        var dopo = await scrittore.SalvaAsync(Spazio, Autore, b, Oggi);

        Assert.All(insieme, m => Assert.Null(m));
        Assert.Null(dopo);
        Assert.Equal(1, archivio.Quante(nameof(IArchivioProcedure.CreaSalvadanaioAsync)));
        Assert.Equal(1, archivio.Quante(nameof(IArchivioProcedure.SalvaObiettivoAsync)));
        Assert.Equal(1, archivio.Quante(nameof(IArchivioProcedure.TrasferisciAsync)));
        Assert.Equal(1, archivio.Quante(nameof(IArchivioProcedure.CreaPassaggioAsync)));
    }

    [Fact]
    public async Task Un_salvadanaio_con_quel_nome_comparso_nel_frattempo_ferma_la_scrittura()
    {
        var (archivio, conto) = ConConto();
        SalvadanaioInUso(archivio, conto);

        var mancanza = await new ScrittoreProcedure(archivio).SalvaAsync(Spazio, Autore, Parte(), Oggi);

        Assert.Equal(new Mancanza("«Vacanze» c'è già: sceglilo qui sopra, oppure scrivi un altro nome.", "nome"), mancanza);
        Assert.Empty(archivio.Scritture);
    }

    [Fact]
    public async Task Annullare_Parte_toglie_regola_trasferimento_e_salvadanaio_creato_poi_si_puo_risalvare()
    {
        var (archivio, conto) = ConConto();
        var scrittore = new ScrittoreProcedure(archivio);
        var b = Parte(ogniMese: true);
        await scrittore.SalvaAsync(Spazio, Autore, b, Oggi);
        archivio.Scritture.Clear();

        Assert.True(await scrittore.AnnullaAsync(Spazio, b));

        Assert.Equal(new[]
        {
            nameof(IArchivioProcedure.TogliPassaggioAsync), nameof(IArchivioProcedure.AnnullaTrasferimentoAsync),
            nameof(IArchivioProcedure.TogliSalvadanaioAsync)
        }, archivio.Scritture);
        Assert.Equal(conto.Id, Assert.Single(archivio.Carte).Id);
        Assert.Empty(archivio.Trasferimenti);
        Assert.Empty(archivio.Passaggi);
        Assert.Null(b.Salvadanaio);
        Assert.Null(b.Trasferimento);
        Assert.Null(b.Passaggio);
        Assert.False(b.Creato);
        Assert.False(b.Finita);
        Assert.False(b.Tentata);

        Assert.Null(await scrittore.SalvaAsync(Spazio, Autore, b, Oggi));
        Assert.Single(archivio.Carte, c => c.Kind == TipoCarta.Risparmio);
        Assert.Single(archivio.Trasferimenti);
        Assert.Single(archivio.Passaggi);
    }

    [Theory]
    [InlineData(true, false)]
    [InlineData(false, false)]
    [InlineData(true, true)]
    [InlineData(false, true)]
    public async Task Annullare_non_toglie_un_salvadanaio_che_c_era_e_gli_rimette_l_obiettivo(bool avevaObiettivo, bool altraIstanza)
    {
        var (archivio, conto) = ConConto();
        decimal? prima = avevaObiettivo ? 300 : null;
        DateTime? entro = avevaObiettivo ? new DateTime(2027, 6, 30) : null;
        var salvadanaio = SalvadanaioInUso(archivio, conto, prima, entro);
        var scrittore = new ScrittoreProcedure(archivio);
        var b = SuQuello(salvadanaio, ogniMese: true);
        await scrittore.SalvaAsync(Spazio, Autore, b, Oggi);
        Assert.Equal(500m, salvadanaio.Obiettivo);
        Assert.Equal((prima, entro), b.ObiettivoPrima!.Value);
        if (altraIstanza) scrittore = new ScrittoreProcedure(archivio);

        Assert.True(await scrittore.AnnullaAsync(Spazio, b));

        Assert.Contains(salvadanaio, archivio.Carte);
        Assert.Equal((prima, entro), (salvadanaio.Obiettivo, salvadanaio.ObiettivoEntro));
        Assert.Null(b.ObiettivoPrima);
        Assert.Equal((Guid?)salvadanaio.Id, b.Salvadanaio);
        Assert.Empty(archivio.Trasferimenti);
        Assert.Empty(archivio.Passaggi);
        Assert.Equal(0, archivio.Quante(nameof(IArchivioProcedure.TogliSalvadanaioAsync)));

        Assert.Null(await scrittore.SalvaAsync(Spazio, Autore, b, Oggi));
        Assert.Equal((Guid?)salvadanaio.Id, Assert.Single(archivio.Trasferimenti).ToCardId);
        Assert.Equal(0, archivio.Quante(nameof(IArchivioProcedure.CreaSalvadanaioAsync)));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Annullando_il_salvadanaio_creato_resta_se_ha_dell_altro(bool conUnaRegola)
    {
        var (archivio, conto) = ConConto();
        var scrittore = new ScrittoreProcedure(archivio);
        var b = Parte(ogniMese: true);
        await scrittore.SalvaAsync(Spazio, Autore, b, Oggi);
        var salvadanaio = b.Salvadanaio!.Value;
        var altro = Guid.NewGuid();
        if (conUnaRegola)
            archivio.Passaggi.Add(new CardTransferRule
            {
                Id = altro, SpaceId = Spazio, CreatedBy = Autore, FromCardId = conto.Id, ToCardId = salvadanaio, Amount = 10,
                DayOfMonth = 15, StartsOn = new DateTime(2026, 10, 15)
            });
        else
            archivio.Trasferimenti.Add(new CardTransfer
            {
                Id = altro, SpaceId = Spazio, FromCardId = conto.Id, ToCardId = salvadanaio, Amount = 10, TransferredOn = Oggi,
                CreatedBy = Autore, CreatedAt = Oggi
            });

        Assert.True(await scrittore.AnnullaAsync(Spazio, b));

        Assert.Equal((Guid?)salvadanaio, b.Salvadanaio);
        Assert.True(b.Creato);
        Assert.Null(b.Trasferimento);
        Assert.Null(b.Passaggio);
        Assert.False(b.Finita);
        Assert.False(b.Tentata);
        Assert.Contains(archivio.Carte, c => c.Id == salvadanaio);
        Assert.Equal(0, archivio.Quante(nameof(IArchivioProcedure.TogliSalvadanaioAsync)));
        // Restano solo le righe che la bozza non ha scritto.
        Assert.Equal(new[] { altro }, archivio.Trasferimenti.Select(t => t.Id).Concat(archivio.Passaggi.Select(p => p.Id)));
    }

    [Theory]
    [InlineData(nameof(IArchivioProcedure.CreaSalvadanaioAsync), true)]
    [InlineData(nameof(IArchivioProcedure.CreaPassaggioAsync), true)]
    [InlineData(nameof(IArchivioProcedure.CreaSalvadanaioAsync), false)]
    [InlineData(nameof(IArchivioProcedure.TrasferisciAsync), false)]
    [InlineData(nameof(IArchivioProcedure.CreaPassaggioAsync), false)]
    [InlineData(nameof(IArchivioProcedure.TrasferisciAsync), true)]
    [InlineData(nameof(IArchivioProcedure.SalvaObiettivoAsync), true)]
    public async Task Annullare_Parte_interrotta_toglie_cio_che_e_scritto_e_pulisce_la_bozza(string operazione, bool rispostaPersa)
    {
        var (archivio, conto) = ConConto();
        archivio.Guasto = (operazione, rispostaPersa);
        var scrittore = new ScrittoreProcedure(archivio);
        var b = Parte(ogniMese: true);
        await Assert.ThrowsAsync<InvalidOperationException>(() => scrittore.SalvaAsync(Spazio, Autore, b, Oggi));

        Assert.True(await scrittore.AnnullaAsync(Spazio, b));

        Assert.Equal(conto.Id, Assert.Single(archivio.Carte).Id);
        Assert.Empty(archivio.Trasferimenti);
        Assert.Empty(archivio.Passaggi);
        Assert.Null(b.Salvadanaio);
        Assert.Null(b.Trasferimento);
        Assert.Null(b.Passaggio);
        Assert.False(b.Creato);
        Assert.False(b.Tentata);
        Assert.False(b.Finita);
    }

    [Fact]
    public async Task Una_regola_con_la_risposta_persa_non_si_ripete_riprovando_il_mese_dopo()
    {
        var (archivio, _) = ConConto();
        archivio.Guasto = (nameof(IArchivioProcedure.CreaPassaggioAsync), true);
        var scrittore = new ScrittoreProcedure(archivio);
        var b = Parte(ogniMese: true);
        await Assert.ThrowsAsync<InvalidOperationException>(() => scrittore.SalvaAsync(Spazio, Autore, b, Oggi));

        Assert.Null(await scrittore.SalvaAsync(Spazio, Autore, b, Oggi.AddMonths(1)));

        Assert.Equal(Assert.Single(archivio.Passaggi).Id, b.Passaggio);
        Assert.True(b.Finita);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Un_salvadanaio_scelto_e_poi_sparito_ferma_la_scrittura(bool archiviato)
    {
        var (archivio, conto) = ConConto();
        var salvadanaio = SalvadanaioInUso(archivio, conto);
        var b = SuQuello(salvadanaio, ogniMese: true);
        if (archiviato) salvadanaio.Archived = true;
        else archivio.Carte.Remove(salvadanaio);

        var mancanza = await new ScrittoreProcedure(archivio).SalvaAsync(Spazio, Autore, b, Oggi);

        Assert.Equal(new Mancanza("Quel salvadanaio non c'è più: scegline un altro.", "nome"), mancanza);
        Assert.Empty(archivio.Scritture);
    }

    [Fact]
    public async Task Un_salvadanaio_non_ancora_scritto_ricontrolla_il_nome()
    {
        var (archivio, conto) = ConConto();
        archivio.Guasto = (nameof(IArchivioProcedure.CreaSalvadanaioAsync), false);
        var scrittore = new ScrittoreProcedure(archivio);
        var b = Parte();
        await Assert.ThrowsAsync<InvalidOperationException>(() => scrittore.SalvaAsync(Spazio, Autore, b, Oggi));
        SalvadanaioInUso(archivio, conto);
        archivio.Scritture.Clear();

        var mancanza = await scrittore.SalvaAsync(Spazio, Autore, b, Oggi);

        Assert.Equal(new Mancanza("«Vacanze» c'è già: sceglilo qui sopra, oppure scrivi un altro nome.", "nome"), mancanza);
        Assert.Empty(archivio.Scritture);
    }
}
