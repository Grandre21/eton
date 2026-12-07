using Eton.Pages;

namespace Eton.Tests;

// Il messaggio d'invito è l'unica cosa che il destinatario legge prima di entrare: se perde il
// codice, l'indirizzo o il nome del pulsante da toccare, l'invito non funziona.
public class MessaggioInvitoTests
{
    [Fact]
    public void Il_messaggio_contiene_nome_codice_indirizzo_e_pulsante_da_toccare()
    {
        var testo = SpaceDetail.MessaggioInvito("Casa", "AB12CD34", "https://eton.example/");

        Assert.Contains("Casa", testo);
        Assert.Contains("AB12CD34", testo);
        Assert.Contains("https://eton.example/", testo);
        Assert.Contains("«Ho ricevuto un codice»", testo);
    }

    [Fact]
    public void Il_codice_compare_una_volta_sola()
    {
        var testo = SpaceDetail.MessaggioInvito("Casa", "AB12CD34", "https://eton.example/");

        Assert.Equal(1, testo.Split("AB12CD34").Length - 1);
    }

    [Fact]
    public void Un_nome_con_spazi_e_apostrofi_resta_intatto()
    {
        var testo = SpaceDetail.MessaggioInvito("Casa d'Andrea", "AB12CD34", "https://eton.example/");

        Assert.Contains("«Casa d'Andrea»", testo);
    }
}
