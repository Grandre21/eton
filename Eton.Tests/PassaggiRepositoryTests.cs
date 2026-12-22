using Eton.Models;
using Eton.Services;

namespace Eton.Tests;

// Il generatore dei passaggi avanza la versione della regola (materialized_through) senza che l'utente tocchi niente: il salvataggio
// ritenta una volta sola se la regola riletta ha lo stesso contenuto. I delegate isolano scrittura e rilettura, senza database.
public class PassaggiRepositoryTests
{
    private static CardTransferRule Regola(int versione, decimal importo = 50)
        => new()
        {
            Id = Guid.NewGuid(), Mode = ModoPassaggio.Fisso, Amount = importo, Cadence = CadenzaPassaggio.Mensile, DayOfMonth = 13,
            StartsOn = new DateTime(2026, 9, 1), Version = versione
        };

    // Le risposte arrivano nell'ordine: una chiamata in più di quelle attese fa fallire il test con un'eccezione.
    private static async Task<(RisultatoSalvataggio<CardTransferRule> Esito, List<int> Versioni, int Riletture)> Salva(
        CardTransferRule letta, IEnumerable<CardTransferRule?> scritture, IEnumerable<CardTransferRule?> riletture)
    {
        var risposteScrittura = new Queue<CardTransferRule?>(scritture);
        var risposteRilettura = new Queue<CardTransferRule?>(riletture);
        var versioni = new List<int>();
        var lette = 0;

        var esito = await PassaggiRepository.SalvaSopraIlGeneratore(letta,
            versione => { versioni.Add(versione); return Task.FromResult(risposteScrittura.Dequeue()); },
            () => { lette++; return Task.FromResult(risposteRilettura.Dequeue()); });

        return (esito, versioni, lette);
    }

    [Fact]
    public async Task Una_regola_avanzata_solo_dal_generatore_si_salva_al_primo_colpo()
    {
        var letta = Regola(1);
        var avanzata = Regola(2);
        var scritta = Regola(3);

        var (esito, versioni, riletture) = await Salva(letta, [null, scritta], [avanzata]);

        Assert.Equal(EsitoSalvataggio.Salvata, esito.Esito);
        Assert.Same(scritta, esito.Aggiornata);
        Assert.Equal([1, 2], versioni);
        Assert.Equal(1, riletture);
    }

    [Fact]
    public async Task Una_regola_scritta_subito_non_si_rilegge()
    {
        var scritta = Regola(2);

        var (esito, versioni, riletture) = await Salva(Regola(1), [scritta], []);

        Assert.Equal(EsitoSalvataggio.Salvata, esito.Esito);
        Assert.Same(scritta, esito.Aggiornata);
        Assert.Equal([1], versioni);
        Assert.Equal(0, riletture);
    }

    [Fact]
    public async Task Una_regola_cambiata_da_qualcun_altro_resta_un_conflitto()
    {
        var cambiata = Regola(2, importo: 80);

        var (esito, versioni, riletture) = await Salva(Regola(1), [null], [cambiata]);

        Assert.Equal(EsitoSalvataggio.Conflitto, esito.Esito);
        Assert.Same(cambiata, esito.Aggiornata);
        Assert.Equal([1], versioni);
        Assert.Equal(1, riletture);
    }

    [Fact]
    public async Task Una_regola_che_cambia_ancora_durante_il_secondo_tentativo_e_un_conflitto_senza_un_terzo()
    {
        var avanzata = Regola(2);
        var cambiata = Regola(3, importo: 80);

        var (esito, versioni, riletture) = await Salva(Regola(1), [null, null], [avanzata, cambiata]);

        Assert.Equal(EsitoSalvataggio.Conflitto, esito.Esito);
        Assert.Same(cambiata, esito.Aggiornata);
        Assert.Equal([1, 2], versioni);
        Assert.Equal(2, riletture);
    }

    [Fact]
    public async Task Una_regola_senza_permesso_resta_rifiutata()
    {
        var uguale = Regola(1);
        var (subito, versioniSubito, _) = await Salva(Regola(1), [null], [uguale]);

        Assert.Equal(EsitoSalvataggio.Rifiutata, subito.Esito);
        Assert.Same(uguale, subito.Aggiornata);
        Assert.Equal([1], versioniSubito);

        var avanzata = Regola(2);
        var ancoraUguale = Regola(2);
        var (dopoIlGeneratore, versioni, riletture) = await Salva(Regola(1), [null, null], [avanzata, ancoraUguale]);

        Assert.Equal(EsitoSalvataggio.Rifiutata, dopoIlGeneratore.Esito);
        Assert.Same(ancoraUguale, dopoIlGeneratore.Aggiornata);
        Assert.Equal([1, 2], versioni);
        Assert.Equal(2, riletture);
    }

    [Fact]
    public async Task Una_regola_sparita_resta_sparita()
    {
        var (subito, versioniSubito, _) = await Salva(Regola(1), [null], [null]);

        Assert.Equal(EsitoSalvataggio.Sparita, subito.Esito);
        Assert.Null(subito.Aggiornata);
        Assert.Equal([1], versioniSubito);

        var (dopoIlGeneratore, versioni, riletture) = await Salva(Regola(1), [null, null], [Regola(2), null]);

        Assert.Equal(EsitoSalvataggio.Sparita, dopoIlGeneratore.Esito);
        Assert.Null(dopoIlGeneratore.Aggiornata);
        Assert.Equal([1, 2], versioni);
        Assert.Equal(2, riletture);
    }
}
