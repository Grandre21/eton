using Eton.Models;
using Eton.Services;

namespace Eton.Tests;

// La riattivazione di una carta salta i passaggi trascorsi da ferma prima di scrivere: i delegate isolano rilettura,
// salto e scrittura, così l'ordine e i casi di uscita si provano senza database.
public class CarteRepositoryTests
{
    [Fact]
    public async Task Carta_assente_segnala_sparita_senza_saltare_ne_scrivere()
    {
        var salti = 0;
        var scritture = 0;

        var esito = await CarteRepository.DopoAverSaltato(4, () => Task.FromResult<Card?>(null),
            _ => { salti++; return Task.CompletedTask; },
            () => { scritture++; return Task.FromResult(new RisultatoSalvataggio<Card>(EsitoSalvataggio.Salvata, new Card())); });

        Assert.Equal(EsitoSalvataggio.Sparita, esito.Esito);
        Assert.Null(esito.Aggiornata);
        Assert.Equal(0, salti);
        Assert.Equal(0, scritture);
    }

    [Fact]
    public async Task Versione_diversa_segnala_conflitto_con_la_carta_letta_senza_saltare_ne_scrivere()
    {
        var letta = new Card { Version = 5 };
        var salti = 0;
        var scritture = 0;

        var esito = await CarteRepository.DopoAverSaltato(4, () => Task.FromResult<Card?>(letta),
            _ => { salti++; return Task.CompletedTask; },
            () => { scritture++; return Task.FromResult(new RisultatoSalvataggio<Card>(EsitoSalvataggio.Salvata, new Card())); });

        Assert.Equal(EsitoSalvataggio.Conflitto, esito.Esito);
        Assert.Same(letta, esito.Aggiornata);
        Assert.Equal(0, salti);
        Assert.Equal(0, scritture);
    }

    [Fact]
    public async Task Se_il_salto_lancia_l_eccezione_risale_e_la_scrittura_non_parte()
    {
        var scritture = 0;

        await Assert.ThrowsAsync<InvalidOperationException>(() => CarteRepository.DopoAverSaltato(4,
            () => Task.FromResult<Card?>(new Card { Version = 4 }),
            _ => throw new InvalidOperationException("rete"),
            () => { scritture++; return Task.FromResult(new RisultatoSalvataggio<Card>(EsitoSalvataggio.Salvata, new Card())); }));

        Assert.Equal(0, scritture);
    }

    [Fact]
    public async Task Con_la_versione_giusta_salta_prima_di_scrivere_e_ritorna_l_esito_della_scrittura()
    {
        var letta = new Card { Version = 4 };
        var scritta = new RisultatoSalvataggio<Card>(EsitoSalvataggio.Salvata, new Card { Version = 5 });
        var ordine = new List<string>();
        Card? saltata = null;

        var esito = await CarteRepository.DopoAverSaltato(4, () => Task.FromResult<Card?>(letta),
            carta => { ordine.Add("salta"); saltata = carta; return Task.CompletedTask; },
            () => { ordine.Add("scrivi"); return Task.FromResult(scritta); });

        Assert.Equal(["salta", "scrivi"], ordine);
        Assert.Same(letta, saltata);
        Assert.Same(scritta, esito);
    }
}
