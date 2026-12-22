using Eton.Services;

namespace Eton.Tests;

public class UltimaCartaTests
{
    private const string UtenteA = "11111111-1111-1111-1111-111111111111";
    private const string UtenteB = "22222222-2222-2222-2222-222222222222";
    private static readonly Guid Casa = Guid.NewGuid();
    private static readonly Guid Lavoro = Guid.NewGuid();

    [Fact]
    public void La_carta_ricordata_si_ritrova_per_il_suo_spazio()
    {
        var diCasa = Guid.NewGuid();
        var diLavoro = Guid.NewGuid();
        var nuova = Guid.NewGuid();

        var archivio = UltimaCarta.Registra(null, UtenteA, Casa, diCasa);
        archivio = UltimaCarta.Registra(archivio, UtenteA, Lavoro, diLavoro);

        Assert.Equal(diCasa, UltimaCarta.Cerca(archivio, UtenteA, Casa));
        Assert.Equal(diLavoro, UltimaCarta.Cerca(archivio, UtenteA, Lavoro));
        Assert.Null(UltimaCarta.Cerca(archivio, UtenteA, Guid.NewGuid()));

        archivio = UltimaCarta.Registra(archivio, UtenteA, Casa, nuova);

        Assert.Equal(nuova, UltimaCarta.Cerca(archivio, UtenteA, Casa));
        Assert.Equal(diLavoro, UltimaCarta.Cerca(archivio, UtenteA, Lavoro));
    }

    [Fact]
    public void Il_ricordo_di_una_persona_non_passa_a_un_altra()
    {
        var diB = Guid.NewGuid();
        var archivio = UltimaCarta.Registra(null, UtenteA, Casa, Guid.NewGuid());
        archivio = UltimaCarta.Registra(archivio, UtenteA, Lavoro, Guid.NewGuid());

        Assert.Null(UltimaCarta.Cerca(archivio, UtenteB, Casa));

        archivio = UltimaCarta.Registra(archivio, UtenteB, Casa, diB);

        Assert.Equal(diB, UltimaCarta.Cerca(archivio, UtenteB, Casa));
        Assert.Null(UltimaCarta.Cerca(archivio, UtenteB, Lavoro));
        Assert.Null(UltimaCarta.Cerca(archivio, UtenteA, Casa));
        Assert.Null(UltimaCarta.Cerca(archivio, UtenteA, Lavoro));
    }

    [Fact]
    public void Un_archivio_vuoto_o_rovinato_non_da_niente()
    {
        var carta = Guid.NewGuid();

        // Vuoto, non nostro, riga a metà, carta o spazio illeggibile.
        foreach (var rovinato in new[] { null, "", "testo a caso", $"{UtenteA}\n{Casa}", $"{UtenteA}\n{Casa} non-un-guid", $"{UtenteA}\nnon-un-guid {Guid.NewGuid()}" })
        {
            Assert.Null(UltimaCarta.Cerca(rovinato, UtenteA, Casa));
            Assert.Equal(carta, UltimaCarta.Cerca(UltimaCarta.Registra(rovinato, UtenteA, Casa, carta), UtenteA, Casa));
        }
    }
}
