using Eton.Models;
using Eton.Services;

namespace Eton.Tests;

// Un'entrata segnata con una carta alza il suo saldo, come una spesa lo abbassa.
public class EntrateSuCartaTests
{
    private static readonly Guid Spazio = Guid.NewGuid();

    private static Card Carta(decimal iniziale = 0, int giornoIniziale = 1, string nome = "Carta", Guid? fondo = null)
        => new()
        {
            Id = Guid.NewGuid(), SpaceId = Spazio, Name = nome, OpeningBalance = iniziale,
            OpeningBalanceOn = new DateTime(2026, 9, giornoIniziale), FundId = fondo, Kind = TipoCarta.Pagamento
        };

    private static Expense Entrata(Card? carta, decimal importo, int giorno, Guid? pagante = null)
        => new()
        {
            Id = Guid.NewGuid(), SpaceId = Spazio, PaidBy = pagante ?? Guid.NewGuid(), Amount = importo, Description = "stipendio",
            Category = "Altro", Kind = TipoMovimento.Entrata, CardId = carta?.Id, SpentOn = new DateTime(2026, 9, giorno)
        };

    private static DatiCarte Dati(IEnumerable<Card> carte, IEnumerable<Expense> spese, IEnumerable<RecurringExpense>? regole = null)
        => new([.. carte], [.. regole ?? []], [], [.. spese]);

    [Fact]
    public void Un_entrata_con_carta_alza_il_saldo()
    {
        var x = Carta(iniziale: 100);
        var dati = Dati([x], [Entrata(x, 50, 10)]);

        Assert.Equal(150m, Assert.Single(CalcoliCarte.Elenco(Spazio, dati)).Saldo);
        Assert.Equal(100m, CalcoliCarte.SaldoPrimaDi(x.Id, dati, new DateTime(2026, 9, 10)));
        Assert.Equal(150m, CalcoliCarte.SaldoAFineDi(x.Id, dati, new DateTime(2026, 9, 10)));
    }

    [Fact]
    public void Un_entrata_senza_carta_non_cambia_il_saldo()
    {
        var x = Carta(iniziale: 100);
        var dati = Dati([x], [Entrata(null, 50, 10)]);

        Assert.Equal(100m, Assert.Single(CalcoliCarte.Elenco(Spazio, dati)).Saldo);
    }

    [Fact]
    public void Prima_del_saldo_iniziale_e_esclusa_e_nel_giorno_stesso_e_contata()
    {
        var x = Carta(iniziale: 100, giornoIniziale: 10);
        var prima = Entrata(x, 40, 9);
        var stessoGiorno = Entrata(x, 25, 10);
        var dati = Dati([x], [prima, stessoGiorno]);

        var voce = Assert.Single(CalcoliCarte.Elenco(Spazio, dati));

        Assert.Equal(125m, voce.Saldo);
        Assert.Equal([stessoGiorno.Id], CalcoliCarte.Movimenti(voce, dati).Select(m => m.Id));
    }

    [Fact]
    public void Il_movimento_ha_importo_positivo_la_descrizione_e_conta_fra_le_entrate_della_persona()
    {
        var persona = Guid.NewGuid();
        var x = Carta();
        var dati = Dati([x], [Entrata(x, 50, 10, persona)]);

        var movimenti = CalcoliCarte.Movimenti(Assert.Single(CalcoliCarte.Elenco(Spazio, dati)), dati);
        var m = Assert.Single(movimenti);

        Assert.Equal(50m, m.Importo);
        Assert.Equal("stipendio", m.Descrizione);
        Assert.Equal(TipoMovimentoCarta.Spesa, m.Tipo);
        var totale = Assert.Single(CalcoliCarte.PerPersona(movimenti));
        Assert.Equal(new TotalePersona(persona, 50m, 0m), totale);
    }

    [Fact]
    public void Un_rabbocco_vede_il_saldo_alzato_della_carta_di_arrivo()
    {
        var da = Carta(nome: "Madre"); var a = Carta(nome: "Arrivo", iniziale: 100);
        var regola = new CardTransferRule
        {
            Id = Guid.NewGuid(), SpaceId = Spazio, FromCardId = da.Id, ToCardId = a.Id, Mode = ModoPassaggio.Rabbocco, Amount = 200,
            Cadence = CadenzaPassaggio.Mensile, DayOfMonth = 13, StartsOn = new DateTime(2026, 9, 1)
        };
        var dati = Dati([da, a], [Entrata(a, 30, 10)]) with { Passaggi = [regola] };

        var dovuto = Assert.Single(CalcoliPassaggi.Dovuti(Spazio, dati, new DateTime(2026, 9, 20)));

        Assert.Equal(70m, dovuto.Importo);
    }

    [Fact]
    public void Un_entrata_non_entra_nel_residuo_di_un_fondo()
    {
        var fondo = new RecurringExpense
        {
            Id = Guid.NewGuid(), SpaceId = Spazio, Amount = 50, Description = "Satispay", Category = "Altro",
            EveryMonths = 1, DayOfMonth = 5, StartsOn = new DateTime(2026, 9, 5), IsFund = true
        };
        var x = Carta(fondo: fondo.Id);
        var entrata = Entrata(x, 80, 10);
        entrata.FundId = fondo.Id;
        var dati = Dati([x], [entrata], [fondo]);

        Assert.Equal(0m, Assert.Single(CalcoliCarte.Elenco(Spazio, dati)).Saldo);
    }

    [Fact]
    public void I_totali_del_mese_non_cambiano_fra_un_entrata_con_e_senza_carta()
    {
        var x = Carta();
        var conCarta = CalcoliSpese.PerMese([Entrata(x, 80, 5)], 2026, 9);
        var senzaCarta = CalcoliSpese.PerMese([Entrata(null, 80, 5)], 2026, 9);

        Assert.Equal((senzaCarta.Totale, senzaCarta.Entrate), (conCarta.Totale, conCarta.Entrate));
        Assert.Equal((0m, 80m), (conCarta.Totale, conCarta.Entrate));
    }
}
