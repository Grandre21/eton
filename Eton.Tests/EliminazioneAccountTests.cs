using Eton.Services;

namespace Eton.Tests;

public class EliminazioneAccountTests
{
    [Fact]
    public void Un_rifiuto_scritto_apposta_arriva_all_utente_com_e()
        => Assert.Equal("Sei proprietario di uno spazio con altri membri.",
            AuthStateService.MessaggioRifiuto("""{"code":"P0001","details":null,"hint":null,"message":"Sei proprietario di uno spazio con altri membri."}"""));

    [Fact]
    public void Un_altro_codice_porta_testo_tecnico_e_non_arriva()
        => Assert.Null(AuthStateService.MessaggioRifiuto("""{"code":"42501","details":null,"hint":null,"message":"permission denied for table spaces"}"""));

    [Theory]
    [InlineData("""{"code":"P0001","message":""}""")]
    [InlineData("""{"code":"P0001","message":"   "}""")]
    public void Un_messaggio_vuoto_non_arriva(string corpo)
        => Assert.Null(AuthStateService.MessaggioRifiuto(corpo));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("non json")]
    [InlineData("[]")]
    public void Un_corpo_che_non_e_un_oggetto_json_non_arriva(string? corpo)
        => Assert.Null(AuthStateService.MessaggioRifiuto(corpo));
}
