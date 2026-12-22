using Eton.Models;
using Eton.Services;

namespace Eton.Tests;

public class PrimiPassiTests
{
    private static readonly DateTime Oggi = new(2026, 9, 20);
    private static readonly Guid Spazio = Guid.NewGuid();

    private static Card Carta(string nome = "Carta", bool principale = false, bool archiviata = false, bool eliminata = false)
        => new()
        {
            Id = Guid.NewGuid(), SpaceId = Spazio, Name = nome, OpeningBalanceOn = new DateTime(2026, 9, 1), IsPrimary = principale,
            Archived = archiviata, EliminataIl = eliminata ? new DateTime(2026, 9, 10) : null
        };

    private static RecurringExpense Regola(string nome = "Affitto", decimal importo = 650, int giorno = 1, string tipo = TipoMovimento.Spesa, DateTime? fine = null)
        => new()
        {
            Id = Guid.NewGuid(), SpaceId = Spazio, Description = nome, Amount = importo, Category = "Casa", Kind = tipo,
            EveryMonths = 1, DayOfMonth = giorno, StartsOn = new DateTime(2026, 1, 1), EndsOn = fine
        };

    // La regola che nascerebbe da una DatiRegola, come la lascia il database.
    private static RecurringExpense Nata(DatiRegola d)
        => new()
        {
            Id = Guid.NewGuid(), SpaceId = Spazio, Description = d.Descrizione, Amount = d.Importo, Category = d.Categoria, Kind = d.Kind,
            EveryMonths = d.OgniMesi, DayOfMonth = d.Giorno, StartsOn = d.Inizio, CardId = d.Carta
        };

    private static CategoryBudget Tetto(string categoria, DateTime? fine = null)
        => new() { Id = Guid.NewGuid(), SpaceId = Spazio, Category = categoria, StartsOn = new DateTime(2026, 1, 1), Amount = 100, EndsOn = fine };

    private static List<RigaMensile> Righe(params (int Indice, string Importo, int Giorno)[] compilate)
    {
        var righe = PrimiPassi.RigheNuove().ToList();
        foreach (var (indice, importo, giorno) in compilate)
        {
            righe[indice].Importo = importo;
            righe[indice].Giorno = giorno;
        }
        return righe;
    }

    [Fact]
    public void Si_offre_solo_a_uno_spazio_senza_niente()
        => Assert.True(PrimiPassi.SiOffre([], [], []));

    [Fact]
    public void Non_si_offre_con_una_carta_una_spesa_o_una_ricorrente()
    {
        Assert.False(PrimiPassi.SiOffre([Carta()], [], []));
        Assert.False(PrimiPassi.SiOffre([Carta(archiviata: true)], [], []));
        Assert.False(PrimiPassi.SiOffre([Carta(eliminata: true)], [], []));
        Assert.False(PrimiPassi.SiOffre([], [Regola()], []));
        Assert.False(PrimiPassi.SiOffre([], [], ["Casa"]));
    }

    [Fact]
    public void Non_si_offre_se_una_lettura_e_mancata()
    {
        Assert.False(PrimiPassi.SiOffre(null, [], []));
        Assert.False(PrimiPassi.SiOffre([], null, []));
        Assert.False(PrimiPassi.SiOffre([], [], null));
    }

    [Fact]
    public void La_carta_si_crea_solo_se_non_ce_n_e_una()
    {
        Assert.True(PrimiPassi.SiCreaLaCarta(Spazio, []));
        Assert.False(PrimiPassi.SiCreaLaCarta(Spazio, [Carta(principale: true)]));
        // Una carta usabile ma non principale: la scelta della principale non è riuscita, non se ne crea un'altra.
        Assert.False(PrimiPassi.SiCreaLaCarta(Spazio, [Carta()]));
    }

    [Fact]
    public void Le_righe_lasciate_vuote_non_creano_niente()
    {
        var righe = PrimiPassi.RigheNuove();

        Assert.Null(PrimiPassi.Errore(righe, [], Oggi));
        Assert.Empty(PrimiPassi.DaCreare(righe, [], null, Oggi));
    }

    [Fact]
    public void Una_riga_compilata_crea_la_ricorrente_da_oggi()
    {
        var carta = Guid.NewGuid();

        var creata = Assert.Single(PrimiPassi.DaCreare(Righe((0, "650", 1)), [], carta, Oggi));

        Assert.Equal(650m, creata.Importo);
        Assert.Equal("Affitto", creata.Descrizione);
        Assert.Equal("Casa", creata.Categoria);
        Assert.Equal(1, creata.OgniMesi);
        Assert.Equal(1, creata.Giorno);
        Assert.Equal(Oggi, creata.Inizio);
        Assert.Equal(TipoMovimento.Spesa, creata.Kind);
        Assert.Equal(carta, creata.Carta);
    }

    [Fact]
    public void Un_entrata_non_prende_la_carta()
    {
        var creata = Assert.Single(PrimiPassi.DaCreare(Righe((3, "1500", 27)), [], Guid.NewGuid(), Oggi));

        Assert.Equal("Stipendio", creata.Descrizione);
        Assert.Equal("Stipendio", creata.Categoria);
        Assert.Equal(TipoMovimento.Entrata, creata.Kind);
        Assert.Null(creata.Carta);
    }

    [Fact]
    public void Tornando_indietro_non_si_crea_due_volte()
    {
        var righe = Righe((0, "650", 1), (3, "1500", 27), (4, "30", 10));
        righe[4].Nome = "Palestra";

        var nate = PrimiPassi.DaCreare(righe, [], Guid.NewGuid(), Oggi).Select(Nata).ToList();

        Assert.Equal(3, nate.Count);
        Assert.Null(PrimiPassi.Errore(righe, nate, Oggi));
        Assert.Empty(PrimiPassi.DaCreare(righe, nate, Guid.NewGuid(), Oggi));
    }

    [Fact]
    public void Dopo_un_errore_a_meta_si_crea_solo_cio_che_manca()
    {
        var righe = Righe((0, "650", 1), (1, "90", 15));

        var creata = Assert.Single(PrimiPassi.DaCreare(righe, [Regola("Affitto")], null, Oggi));

        Assert.Equal("Bollette", creata.Descrizione);
    }

    [Fact]
    public void Una_ricorrente_finita_si_puo_rifare()
    {
        var finita = Regola("Affitto", fine: new DateTime(2026, 6, 30));

        var creata = Assert.Single(PrimiPassi.DaCreare(Righe((0, "650", 1)), [finita], null, Oggi));

        Assert.Equal("Affitto", creata.Descrizione);
    }

    [Theory]
    [InlineData("abc", 1, 0)]
    [InlineData("650", 0, 0)]
    [InlineData("20", 5, 4)]
    public void Una_riga_incompleta_si_dice(string importo, int giorno, int indice)
        => Assert.NotNull(PrimiPassi.Errore(Righe((indice, importo, giorno)), [], Oggi));

    [Fact]
    public void Due_righe_con_lo_stesso_nome_si_fermano()
    {
        var righe = Righe((0, "650", 1), (4, "10", 2));
        righe[4].Nome = " affitto ";

        Assert.NotNull(PrimiPassi.Errore(righe, [], Oggi));
    }

    [Fact]
    public void Una_riga_libera_senza_nome_dice_quale_riga()
        => Assert.Equal("Un'altra spesa o entrata: scrivi il nome.", PrimiPassi.Errore(Righe((4, "10", 2)), [], Oggi));

    [Fact]
    public void Un_nome_gia_usato_con_un_altra_cifra_si_dice()
    {
        var regole = new[] { Regola("Palestra", 30, 10) };
        var uguale = Righe((4, "30", 10));
        uguale[4].Nome = "Palestra";
        var diversa = Righe((4, "35", 10));
        diversa[4].Nome = "Palestra";
        var altroGiorno = Righe((4, "30", 12));
        altroGiorno[4].Nome = "Palestra";

        Assert.Null(PrimiPassi.Errore(uguale, regole, Oggi));
        Assert.Empty(PrimiPassi.DaCreare(uguale, regole, null, Oggi));
        Assert.NotNull(PrimiPassi.Errore(diversa, regole, Oggi));
        Assert.NotNull(PrimiPassi.Errore(altroGiorno, regole, Oggi));
    }

    [Fact]
    public void Un_passo_saltato_resta_scritto_nel_riepilogo()
    {
        var vuoto = PrimiPassi.Riepilogo(new DatiPrimiPassi([], [], []), Oggi);

        Assert.Equal(new[] { "Carta", "Ogni mese", "Budget" }, vuoto.Select(v => v.Nome));
        Assert.All(vuoto, v => Assert.Equal("per ora niente", v.Testo));

        var pieno = PrimiPassi.Riepilogo(new DatiPrimiPassi(
            [Carta("Revolut", principale: true)],
            [Regola("Affitto"), Regola("Vecchia", fine: new DateTime(2026, 6, 30)), Regola("Bollette", 90, 15)],
            [Tetto("Casa"), Tetto("Svago"), Tetto("Viaggi", new DateTime(2026, 6, 30))]), Oggi);

        Assert.Equal("Revolut", pieno[0].Testo);
        Assert.Equal("Esce: Affitto, Bollette", pieno[1].Testo);
        Assert.Equal("Casa, Svago", pieno[2].Testo);
    }

    [Fact]
    public void Il_riepilogo_distingue_entrate_e_uscite()
    {
        var uscite = new[] { Regola("Affitto"), Regola("Bollette", 90, 15) };
        var entrata = Regola("Stipendio", 1800, 27, TipoMovimento.Entrata);

        var tutte = PrimiPassi.Riepilogo(new DatiPrimiPassi([], [.. uscite, entrata], []), Oggi);
        var soloUscite = PrimiPassi.Riepilogo(new DatiPrimiPassi([], uscite, []), Oggi);
        var soloEntrate = PrimiPassi.Riepilogo(new DatiPrimiPassi([], [entrata], []), Oggi);

        Assert.Equal("Esce: Affitto, Bollette · Entra: Stipendio", tutte[1].Testo);
        Assert.Equal("Esce: Affitto, Bollette", soloUscite[1].Testo);
        Assert.Equal("Entra: Stipendio", soloEntrate[1].Testo);
    }
}
