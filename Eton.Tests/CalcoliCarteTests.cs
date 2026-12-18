using Eton.Models;
using Eton.Services;

namespace Eton.Tests;

public class CalcoliCarteTests
{
    private static readonly DateTime Oggi = new(2026, 9, 20);
    private static readonly Guid Spazio = Guid.NewGuid();
    private static readonly Guid AltroSpazio = Guid.NewGuid();

    private static Card Carta(string nome = "Carta", decimal iniziale = 0, int giornoIniziale = 1, bool principale = false,
        bool archiviata = false, Guid? fondo = null, Guid? spazio = null)
        => new()
        {
            Id = Guid.NewGuid(), SpaceId = spazio ?? Spazio, Name = nome, OpeningBalance = iniziale,
            OpeningBalanceOn = new DateTime(2026, 9, giornoIniziale), IsPrimary = principale, Archived = archiviata, FundId = fondo
        };

    private static Expense Spesa(Card carta, decimal importo, int mese, int giorno, Guid? pagante = null)
        => new()
        {
            Id = Guid.NewGuid(), SpaceId = carta.SpaceId, PaidBy = pagante ?? Guid.NewGuid(), Amount = importo, Description = "spesa",
            Category = "Altro", Kind = TipoMovimento.Spesa, CardId = carta.Id, SpentOn = new DateTime(2026, mese, giorno)
        };

    private static CardTransfer Trasferimento(Card? da, Card a, decimal importo, int mese, int giorno, Guid? autore = null, string? nota = null)
        => new()
        {
            Id = Guid.NewGuid(), SpaceId = a.SpaceId, FromCardId = da?.Id, ToCardId = a.Id, Amount = importo,
            TransferredOn = new DateTime(2026, mese, giorno), CreatedBy = autore, Note = nota
        };

    private static RecurringExpense Fondo(bool isFund = true, string descrizione = "Satispay", Guid? spazio = null)
        => new()
        {
            Id = Guid.NewGuid(), SpaceId = spazio ?? Spazio, Amount = 50, Description = descrizione, Category = "Altro",
            EveryMonths = 1, DayOfMonth = 5, StartsOn = new DateTime(2026, 9, 5), IsFund = isFund
        };

    private static Expense Ricarica(RecurringExpense fondo, int mese, decimal importo = 50)
        => new() { Id = Guid.NewGuid(), SpaceId = fondo.SpaceId, Amount = importo, Kind = TipoMovimento.Spesa, RecurringId = fondo.Id, SpentOn = new DateTime(2026, mese, 5) };

    private static Expense DalFondo(RecurringExpense fondo, decimal importo, int mese, int giorno)
        => new() { Id = Guid.NewGuid(), SpaceId = fondo.SpaceId, Amount = importo, Kind = TipoMovimento.Spesa, FundId = fondo.Id, SpentOn = new DateTime(2026, mese, giorno) };

    private static DatiCarte Dati(IEnumerable<Card>? carte = null, IEnumerable<RecurringExpense>? regole = null,
        IEnumerable<CardTransfer>? trasferimenti = null, IEnumerable<Expense>? spese = null)
        => new([.. carte ?? []], [.. regole ?? []], [.. trasferimenti ?? []], [.. spese ?? []]);

    [Fact]
    public void Un_trasferimento_da_fuori_non_e_una_spesa_e_non_si_conta_due_volte()
    {
        var x = Carta();
        var spese = new[] { Spesa(x, 100, 9, 5), Spesa(x, 50, 9, 6) };
        var dati = Dati([x], trasferimenti: [Trasferimento(null, x, 200, 9, 2)], spese: spese);

        var elenco = CalcoliCarte.Elenco(Spazio, dati);

        Assert.Equal(150m, CalcoliSpese.PerMese(spese, 2026, 9).Totale);
        Assert.Equal(50m, Assert.Single(elenco).Saldo);
    }

    [Fact]
    public void Una_spesa_con_carta_conta_nel_mese_come_una_spesa_senza_carta()
    {
        var x = Carta();
        var conCarta = Spesa(x, 80, 9, 5);
        var senzaCarta = Spesa(x, 80, 9, 5);
        senzaCarta.CardId = null;

        Assert.Equal(CalcoliSpese.PerMese([senzaCarta], 2026, 9).Totale, CalcoliSpese.PerMese([conCarta], 2026, 9).Totale);
        Assert.Equal(80m, CalcoliSpese.PerMese([conCarta], 2026, 9).Totale);
    }

    [Fact]
    public void Il_saldo_iniziale_comprende_cio_che_e_successo_prima_della_sua_data()
    {
        var x = Carta(iniziale: 300, giornoIniziale: 10);
        var prima = Spesa(x, 40, 9, 5);
        var dopo = Spesa(x, 25, 9, 12);
        var dati = Dati([x], spese: [prima, dopo]);

        var voce = Assert.Single(CalcoliCarte.Elenco(Spazio, dati));
        var movimenti = CalcoliCarte.Movimenti(voce, dati);

        Assert.Equal(275m, voce.Saldo);
        Assert.Equal([dopo.Id], movimenti.Select(m => m.Id));
    }

    [Fact]
    public void Un_trasferimento_dalla_principale_sposta_il_saldo_e_la_principale_sta_in_testa()
    {
        var principale = Carta("Zeta", iniziale: 1000, principale: true);
        var b = Carta("Alfa");
        var dati = Dati([b, principale], trasferimenti: [Trasferimento(principale, b, 200, 9, 5)]);

        var elenco = CalcoliCarte.Elenco(Spazio, dati);

        Assert.Equal(800m, elenco.Single(v => v.Chiave == principale.Id).Saldo);
        Assert.Equal(200m, elenco.Single(v => v.Chiave == b.Id).Saldo);
        Assert.Equal(principale.Id, CalcoliCarte.Principale(elenco)!.Chiave);
        Assert.Equal(principale.Id, elenco[0].Chiave);
    }

    [Fact]
    public void Senza_principale_Principale_e_null()
    {
        var dati = Dati([Carta("A"), Carta("B")]);

        Assert.Null(CalcoliCarte.Principale(CalcoliCarte.Elenco(Spazio, dati)));
    }

    [Fact]
    public void Una_carta_archiviata_compare_solo_se_richiesta()
    {
        var archiviata = Carta("Vecchia", archiviata: true);
        var attiva = Carta("Nuova");
        var dati = Dati([archiviata, attiva]);

        Assert.Equal([attiva.Id], CalcoliCarte.Elenco(Spazio, dati).Select(v => v.Chiave));

        var tutte = CalcoliCarte.Elenco(Spazio, dati, conArchiviate: true);
        Assert.Equal(2, tutte.Count);
        Assert.True(tutte.Single(v => v.Chiave == archiviata.Id).Archiviata);
        Assert.False(tutte.Single(v => v.Chiave == attiva.Id).Archiviata);
    }

    [Fact]
    public void Una_carta_di_un_altro_spazio_non_compare_e_non_cambia_i_saldi()
    {
        var mia = Carta("Mia", iniziale: 100);
        var altrui = Carta("Altrui", iniziale: 500, spazio: AltroSpazio);
        var dati = Dati([mia, altrui],
            trasferimenti: [Trasferimento(null, altrui, 70, 9, 3)],
            spese: [Spesa(altrui, 30, 9, 4)]);

        var voce = Assert.Single(CalcoliCarte.Elenco(Spazio, dati));

        Assert.Equal(mia.Id, voce.Chiave);
        Assert.Equal(100m, voce.Saldo);
    }

    [Fact]
    public void Un_fondo_senza_carta_compare_come_voce_col_saldo_del_fondo()
    {
        var fondo = Fondo();
        var spese = new[] { Ricarica(fondo, 9), DalFondo(fondo, 12, 9, 9) };
        var dati = Dati(regole: [fondo], spese: spese);

        var voce = Assert.Single(CalcoliCarte.Elenco(Spazio, dati));

        Assert.Null(voce.Carta);
        Assert.Equal(fondo.Id, voce.Chiave);
        Assert.Equal(fondo.Id, voce.Fondo!.Id);
        Assert.Equal("Satispay", voce.Nome);
        Assert.Equal(CalcoliFondo.Stato(fondo, spese, Oggi)!.Rimasto, voce.Saldo);
        Assert.Equal(38m, voce.Saldo);
    }

    [Fact]
    public void Un_fondo_collegato_a_una_carta_e_una_sola_voce_col_trasferimento_in_piu()
    {
        var fondo = Fondo();
        var carta = Carta("Satispay", fondo: fondo.Id);
        var spese = new[] { Ricarica(fondo, 9), DalFondo(fondo, 12, 9, 9) };
        var dati = Dati([carta], [fondo], [Trasferimento(null, carta, 25, 9, 10)], spese);

        var voce = Assert.Single(CalcoliCarte.Elenco(Spazio, dati));

        Assert.Equal(carta.Id, voce.Carta!.Id);
        Assert.Equal(CalcoliFondo.Stato(fondo, spese, Oggi)!.Rimasto + 25, voce.Saldo);
    }

    [Fact]
    public void Il_fondo_con_spese_prima_della_prima_ricarica_ha_saldo_negativo()
    {
        var fondo = Fondo();
        fondo.StartsOn = new DateTime(2026, 10, 5);
        var dati = Dati(regole: [fondo], spese: [DalFondo(fondo, 12, 9, 9)]);

        Assert.Null(CalcoliFondo.Stato(fondo, dati.Spese, Oggi));
        Assert.Equal(-12m, Assert.Single(CalcoliCarte.Elenco(Spazio, dati)).Saldo);
    }

    [Fact]
    public void Una_regola_ricorrente_che_non_e_un_fondo_non_compare()
    {
        var dati = Dati(regole: [Fondo(isFund: false, descrizione: "Affitto")]);

        Assert.Empty(CalcoliCarte.Elenco(Spazio, dati));
    }

    [Fact]
    public void Su_una_carta_condivisa_i_movimenti_e_i_totali_dicono_chi_ha_fatto_cosa()
    {
        var anna = Guid.NewGuid();
        var luca = Guid.NewGuid();
        var x = Carta();
        var versamentoAnna = Trasferimento(null, x, 100, 9, 1, anna);
        var versamentoLuca = Trasferimento(null, x, 50, 9, 2, luca, "mensile");
        var spesaLuca = Spesa(x, 20, 9, 3, luca);
        var spesaAnna = Spesa(x, 30, 9, 5, anna);
        var dati = Dati([x], trasferimenti: [versamentoAnna, versamentoLuca], spese: [spesaLuca, spesaAnna]);

        var voce = Assert.Single(CalcoliCarte.Elenco(Spazio, dati));
        var movimenti = CalcoliCarte.Movimenti(voce, dati);
        var persone = CalcoliCarte.PerPersona(movimenti);

        Assert.Equal([spesaAnna.Id, spesaLuca.Id, versamentoLuca.Id, versamentoAnna.Id], movimenti.Select(m => m.Id));
        Assert.Equal([TipoMovimentoCarta.Spesa, TipoMovimentoCarta.Spesa, TipoMovimentoCarta.TrasferimentoEntrata, TipoMovimentoCarta.TrasferimentoEntrata],
            movimenti.Select(m => m.Tipo));
        Assert.Equal(-30m, movimenti[0].Importo);
        Assert.Equal("mensile", movimenti[2].Descrizione);

        Assert.Equal(2, persone.Count);
        Assert.Equal(anna, persone[0].Chi);
        Assert.Equal(100m, persone[0].Entrate);
        Assert.Equal(30m, persone[0].Uscite);
        Assert.Equal(70m, persone[0].Netto);
        Assert.Equal(luca, persone[1].Chi);
        Assert.Equal(50m, persone[1].Entrate);
        Assert.Equal(20m, persone[1].Uscite);
    }
}
