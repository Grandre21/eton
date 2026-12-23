using Eton.Services;

namespace Eton.Tests;

public class RicordoIntervistaTests
{
    private const string UtenteA = "11111111-1111-1111-1111-111111111111";
    private const string UtenteB = "22222222-2222-2222-2222-222222222222";
    private static readonly Guid Casa = Guid.NewGuid();
    private static readonly Guid Lavoro = Guid.NewGuid();

    [Fact]
    public void Uno_stato_lasciato_a_meta_torna_com_era()
    {
        var carta = Guid.NewGuid();
        var regola = Guid.NewGuid();
        var stato = Intervista.Nuova();
        stato.Passo = PassoIntervista.Mese;
        stato.Iniziata = true;
        stato.InvitoChiuso = true;
        stato.Conto = new ContoScritto { Carta = carta, Scelto = ContoScritto.AltroNome, Libero = "Postepay", Importo = "850," };
        stato.Voci[0].Importo = "650";
        stato.Voci[0].Giorno = 5;
        stato.Voci[0].Regola = regola;
        stato.Voci[0].DaPrima = true;
        stato.Voci[1].GiaUscita = false;
        stato.Voci.Add(new VoceMensile { Libera = true, Nome = "Palestra" });
        stato.Stipendio.Importo = "1500";

        var archivio = RicordoIntervista.Registra(null, UtenteA, Casa, stato);
        var letto = RicordoIntervista.Cerca(archivio, UtenteA, Casa);

        Assert.NotNull(letto);
        Assert.Equal(PassoIntervista.Mese, letto.Passo);
        Assert.True(letto.Iniziata);
        Assert.False(letto.Finita);
        Assert.True(letto.InvitoChiuso);
        Assert.Equal(carta, letto.Conto.Carta);
        // Di ciò che è già salvato tornano gli id, non i valori.
        Assert.Equal("", letto.Conto.Nome);
        Assert.Equal("", letto.Conto.Importo);
        Assert.Equal(5, letto.Voci.Count);
        Assert.Equal("", letto.Voci[0].Importo);
        Assert.Equal(5, letto.Voci[0].Giorno);
        Assert.Equal(regola, letto.Voci[0].Regola);
        Assert.True(letto.Voci[0].DaPrima);
        Assert.Null(letto.Voci[0].GiaUscita);
        Assert.False(letto.Voci[1].GiaUscita);
        Assert.True(letto.Voci[4].Libera);
        Assert.Equal("Palestra", letto.Voci[4].Nome);
        Assert.Equal("1500", letto.Stipendio.Importo);
        Assert.True(letto.Stipendio.Entrata);
        // Le proprietà calcolate non si salvano.
        Assert.DoesNotContain("\"Entrata\"", archivio);
        Assert.DoesNotContain("\"Iniziato\"", archivio);
    }

    [Fact]
    public void Cio_che_e_gia_salvato_non_lascia_importi_ne_nomi_sul_dispositivo()
    {
        var stato = Intervista.Nuova();
        stato.Conto = new ContoScritto { Carta = Guid.NewGuid(), Scelto = ContoScritto.AltroNome, Libero = "Postepay", Importo = "850,75" };
        stato.Voci.Add(new VoceMensile { Libera = true, Nome = "Palestra", Importo = "30,50", Giorno = 10, Regola = Guid.NewGuid() });
        stato.Voci.Add(new VoceMensile { Libera = true, Nome = "Piscina", Importo = "45,25" });

        var archivio = RicordoIntervista.Registra(null, UtenteA, Casa, stato);

        Assert.DoesNotContain("Postepay", archivio);
        Assert.DoesNotContain("850,75", archivio);
        Assert.DoesNotContain("Palestra", archivio);
        Assert.DoesNotContain("30,50", archivio);
        Assert.Contains("Piscina", archivio);
        Assert.Contains("45,25", archivio);
        // Lo stato in mano alla pagina resta com'era.
        Assert.Equal(("Postepay", "850,75"), (stato.Conto.Libero, stato.Conto.Importo));
        Assert.Equal(("Palestra", "30,50"), (stato.Voci[4].Nome, stato.Voci[4].Importo));
    }

    [Fact]
    public void Due_spazi_convivono()
    {
        var archivio = RicordoIntervista.Registra(null, UtenteA, Casa, new StatoIntervista { Passo = PassoIntervista.Soldi });
        archivio = RicordoIntervista.Registra(archivio, UtenteA, Lavoro, new StatoIntervista { Passo = PassoIntervista.Aiuto });
        archivio = RicordoIntervista.Registra(archivio, UtenteA, Casa, new StatoIntervista { Passo = PassoIntervista.Fine });

        Assert.Equal(PassoIntervista.Fine, RicordoIntervista.Cerca(archivio, UtenteA, Casa)?.Passo);
        Assert.Equal(PassoIntervista.Aiuto, RicordoIntervista.Cerca(archivio, UtenteA, Lavoro)?.Passo);
        Assert.Null(RicordoIntervista.Cerca(archivio, UtenteA, Guid.NewGuid()));
    }

    [Fact]
    public void Il_ricordo_di_una_persona_non_passa_a_un_altra()
    {
        var archivio = RicordoIntervista.Registra(null, UtenteA, Casa, new StatoIntervista());
        archivio = RicordoIntervista.Registra(archivio, UtenteA, Lavoro, new StatoIntervista());

        Assert.Null(RicordoIntervista.Cerca(archivio, UtenteB, Casa));

        archivio = RicordoIntervista.Registra(archivio, UtenteB, Casa, new StatoIntervista());

        Assert.NotNull(RicordoIntervista.Cerca(archivio, UtenteB, Casa));
        Assert.Null(RicordoIntervista.Cerca(archivio, UtenteB, Lavoro));
        Assert.Null(RicordoIntervista.Cerca(archivio, UtenteA, Casa));
        Assert.Null(RicordoIntervista.Cerca(archivio, UtenteA, Lavoro));
    }

    [Fact]
    public void Un_archivio_vuoto_o_rovinato_non_da_niente_e_si_riparte()
    {
        foreach (var rovinato in new[] { null, "", "testo a caso", "{\"Utente\":", "null", "[]", $"{{\"Utente\":\"{UtenteA}\",\"Spazi\":null}}" })
        {
            Assert.Null(RicordoIntervista.Cerca(rovinato, UtenteA, Casa));

            var nuovo = RicordoIntervista.Registra(rovinato, UtenteA, Casa, new StatoIntervista { Passo = PassoIntervista.Soldi });

            Assert.Equal(PassoIntervista.Soldi, RicordoIntervista.Cerca(nuovo, UtenteA, Casa)?.Passo);
        }
    }
}
