using Eton.Models;
using Eton.Services;

namespace Eton.Tests;

// La carta di una spesa ricorrente: l'occorrenza prevista la porta, la riga la dice se non è più usabile,
// e l'elenco delle carte sceglibili è quello che il trigger del database accetterebbe.
public class CartaRicorrentiTests
{
    private static readonly Guid Spazio = Guid.NewGuid();
    private static readonly Guid Pagante = Guid.NewGuid();

    private static Card Carta(string nome = "Carta", bool archiviata = false, Guid? fondo = null, Card? madre = null, Guid? spazio = null)
        => new()
        {
            Id = Guid.NewGuid(), SpaceId = spazio ?? Spazio, Name = nome, OpeningBalanceOn = new DateTime(2026, 1, 1),
            Archived = archiviata, FundId = fondo, ParentId = madre?.Id,
            Kind = madre is null ? TipoCarta.Pagamento : TipoCarta.Risparmio
        };

    private static RecurringExpense Regola(Guid? carta = null) => new()
    {
        Id = Guid.NewGuid(), SpaceId = Spazio, PaidBy = Pagante, Amount = 12.50m, Description = "Palestra", Category = "Sport",
        EveryMonths = 1, DayOfMonth = 5, StartsOn = new DateTime(2026, 9, 5), CardId = carta
    };

    [Fact]
    public void L_occorrenza_di_una_ricorrente_con_carta_porta_quella_carta()
    {
        var carta = Guid.NewGuid();
        var r = Regola(carta);

        var occorrenza = CalcoliRicorrenti.Occorrenza(r, new PeriodoDovuto("2026-09", new DateTime(2026, 9, 5)));

        Assert.Equal(carta, occorrenza.CardId);
    }

    [Fact]
    public void L_occorrenza_di_una_ricorrente_senza_carta_non_ne_ha_e_il_resto_e_come_prima()
    {
        var r = Regola();

        var occorrenza = CalcoliRicorrenti.Occorrenza(r, new PeriodoDovuto("2026-09", new DateTime(2026, 9, 5)));

        Assert.Null(occorrenza.CardId);
        Assert.Equal(12.50m, occorrenza.Amount);
        Assert.Equal("Palestra", occorrenza.Description);
        Assert.Equal("Sport", occorrenza.Category);
    }

    [Fact]
    public void Anche_la_prevista_dei_fondi_porta_la_carta()
    {
        var carta = Guid.NewGuid();
        var r = Regola(carta);

        var periodo = CalcoliRicorrenti.Fondi([], [r], new DateTime(2026, 9, 1), new DateTime(2026, 9, 30), new DateTime(2026, 9, 20));

        var prevista = Assert.Single(periodo.Righe);
        Assert.Equal(carta, prevista.CardId);
    }

    [Fact]
    public void NuovaRegola_porta_la_carta_se_c_e_e_null_se_manca()
    {
        var carta = Guid.NewGuid();
        var dati = new DatiRegola(12.50m, "Palestra", "Sport", 1, 5, new DateTime(2026, 9, 5));

        Assert.Equal(carta, RecurringExpenseRepository.NuovaRegola(Spazio, Pagante, dati with { Carta = carta }).CardId);
        Assert.Null(RecurringExpenseRepository.NuovaRegola(Spazio, Pagante, dati).CardId);
    }

    [Fact]
    public void AvvisoCarta_con_la_carta_archiviata_dice_che_le_spese_nascono_senza_carta()
    {
        var archiviata = Carta("Revolut", archiviata: true);

        var avviso = CalcoliRicorrenti.AvvisoCarta(archiviata);

        Assert.Equal("«Revolut» è nascosta: le spese nascono senza carta", avviso);
    }

    [Fact]
    public void AvvisoCarta_con_la_carta_eliminata_dice_eliminata_e_non_archiviata()
    {
        var eliminata = Carta("Revolut", archiviata: true);
        eliminata.EliminataIl = new DateTime(2026, 9, 10);

        var avviso = CalcoliRicorrenti.AvvisoCarta(eliminata);

        Assert.Equal("«Revolut» è stata eliminata: le spese nascono senza carta", avviso);
    }

    [Fact]
    public void AvvisoCarta_con_la_carta_alimentata_da_un_fondo_lo_dice()
    {
        var alimentata = Carta("Satispay", fondo: Guid.NewGuid());

        var avviso = CalcoliRicorrenti.AvvisoCarta(alimentata);

        Assert.Equal("«Satispay» è alimentata da un fondo: le spese nascono senza carta", avviso);
    }

    [Fact]
    public void AvvisoCarta_con_una_sezione_dice_che_e_una_sezione()
    {
        var sezione = Carta("Salvadanaio", madre: Carta("Madre"));

        var avviso = CalcoliRicorrenti.AvvisoCarta(sezione);

        Assert.Equal("«Salvadanaio» sta a parte in un'altra carta: le spese nascono senza carta", avviso);
    }

    [Fact]
    public void AvvisoCarta_per_un_entrata_parla_di_entrate()
    {
        var archiviata = Carta("Revolut", archiviata: true);

        var avviso = CalcoliRicorrenti.AvvisoCarta(archiviata, entrata: true);

        Assert.Equal("«Revolut» è nascosta: le entrate nascono senza carta", avviso);
    }

    [Fact]
    public void AvvisoCarta_e_null_se_la_carta_e_usabile()
    {
        Assert.Null(CalcoliRicorrenti.AvvisoCarta(Carta("Conto")));
    }

    [Fact]
    public void Una_sezione_non_e_usabile_per_una_ricorrente()
    {
        var madre = Carta("Madre");
        var sezione = Carta("Salvadanaio", madre: madre);

        Assert.False(CalcoliRicorrenti.CartaUsabile(sezione));
    }

    [Fact]
    public void CarteSceglibili_esclude_archiviate_carte_fondo_sezioni_e_carte_di_altri_spazi()
    {
        var principale = Carta("Madre"); principale.IsPrimary = true;
        var altra = Carta("Altra");
        var archiviata = Carta("Vecchia", archiviata: true);
        var fondo = Carta("Ricarica", fondo: Guid.NewGuid());
        var sezione = Carta("Salvadanaio", madre: principale);
        var estranea = Carta("Estranea", spazio: Guid.NewGuid());

        var sceglibili = CalcoliRicorrenti.CarteSceglibili(Spazio, [altra, archiviata, fondo, sezione, estranea, principale]);

        Assert.Equal([principale.Id, altra.Id], sceglibili.Select(c => c.Id));
    }
}
