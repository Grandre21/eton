using Eton.Services;

namespace Eton.Tests;

public class ContattiTests
{
    [Fact]
    public void Il_mailto_porta_l_indirizzo_e_l_oggetto_gia_scritto()
    {
        var testa = $"mailto:{Contatti.EmailSegnalazioni}?subject=";
        Assert.StartsWith(testa, Contatti.MailtoSegnalazione);
        Assert.Equal(Contatti.OggettoSegnalazione, Uri.UnescapeDataString(Contatti.MailtoSegnalazione[testa.Length..]));
    }

    [Fact]
    public void Il_mailto_non_ha_spazi_non_codificati()
        => Assert.DoesNotContain(' ', Contatti.MailtoSegnalazione);
}
