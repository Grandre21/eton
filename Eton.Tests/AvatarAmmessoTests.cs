using Eton.Services;

namespace Eton.Tests;

// L'avatar di un membro arriva dal profilo di un altro utente: se il browser di chi apre lo spazio
// caricasse qualunque indirizzo, un membro potrebbe scegliere il server da contattare. Lo stesso
// vincolo vale nel database (profiles_avatar_url_forma) ma qui va ripetuto, perché la migrazione
// può non essere ancora stata applicata in produzione.
public class AvatarAmmessoTests
{
    [Fact]
    public void Un_https_valido_passa_invariato()
        => Assert.Equal("https://esempio.it/a.png", SpaceRepository.AvatarAmmesso("https://esempio.it/a.png"));

    [Theory]
    [InlineData("http://esempio.it/a.png")]
    [InlineData("javascript:alert(1)")]
    [InlineData("//esempio.it/a.png")]
    [InlineData("/a.png")]
    [InlineData("data:image/png;base64,AAAA")]
    [InlineData("")]
    [InlineData(null)]
    public void Un_indirizzo_non_https_viene_scartato(string? url)
        => Assert.Null(SpaceRepository.AvatarAmmesso(url));

    [Fact]
    public void Un_https_oltre_duemila_caratteri_viene_scartato()
    {
        var url = "https://esempio.it/" + new string('a', 2001 - "https://esempio.it/".Length);
        Assert.Equal(2001, url.Length);
        Assert.Null(SpaceRepository.AvatarAmmesso(url));
    }

    [Fact]
    public void Un_https_di_esattamente_duemila_caratteri_passa()
    {
        var url = "https://esempio.it/" + new string('a', 2000 - "https://esempio.it/".Length);
        Assert.Equal(2000, url.Length);
        Assert.Equal(url, SpaceRepository.AvatarAmmesso(url));
    }
}
