using Eton.Services;

namespace Eton.Tests;

// L'avatar di un membro arriva dal profilo di un altro utente: se il browser di chi apre lo spazio
// caricasse qualunque indirizzo, un membro potrebbe scegliere il server da contattare. Per questo
// si accettano solo le foto degli account Google. Lo stesso vincolo vale nel database
// (profiles_avatar_url_forma) ma qui va ripetuto, perché la migrazione può non essere ancora
// stata applicata in produzione.
public class AvatarAmmessoTests
{
    [Fact]
    public void Una_foto_google_passa_invariata()
        => Assert.Equal("https://lh3.googleusercontent.com/a/foto=s96-c",
                        SpaceRepository.AvatarAmmesso("https://lh3.googleusercontent.com/a/foto=s96-c"));

    [Theory]
    [InlineData("http://esempio.it/a.png")]
    [InlineData("javascript:alert(1)")]
    [InlineData("//esempio.it/a.png")]
    [InlineData("/a.png")]
    [InlineData("data:image/png;base64,AAAA")]
    [InlineData("")]
    [InlineData(null)]
    [InlineData("https://esempio.it/a.png")]
    [InlineData("https://lh3.googleusercontent.com.esempio.it/a.png")]
    [InlineData("https://lh3.googleusercontent.com")]
    [InlineData("https://lh.googleusercontent.com/a")]
    [InlineData("https://LH3.googleusercontent.com/a")]
    [InlineData("http://lh3.googleusercontent.com/a")]
    [InlineData("https://lh٣.googleusercontent.com/a")]
    [InlineData("https://evil.it/https://lh3.googleusercontent.com/a")]
    public void Un_indirizzo_non_google_viene_scartato(string? url)
        => Assert.Null(SpaceRepository.AvatarAmmesso(url));

    [Fact]
    public void Una_foto_google_oltre_duemila_caratteri_viene_scartata()
    {
        var url = "https://lh3.googleusercontent.com/" + new string('a', 2001 - "https://lh3.googleusercontent.com/".Length);
        Assert.Equal(2001, url.Length);
        Assert.Null(SpaceRepository.AvatarAmmesso(url));
    }

    [Fact]
    public void Una_foto_google_di_esattamente_duemila_caratteri_passa()
    {
        var url = "https://lh3.googleusercontent.com/" + new string('a', 2000 - "https://lh3.googleusercontent.com/".Length);
        Assert.Equal(2000, url.Length);
        Assert.Equal(url, SpaceRepository.AvatarAmmesso(url));
    }
}
