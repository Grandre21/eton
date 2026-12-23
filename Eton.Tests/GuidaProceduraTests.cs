using System.Reflection;
using Eton.Models;
using Eton.Services;
using Eton.Shared;
using Supabase.Postgrest.Exceptions;
using ArchivioFinto = Eton.Tests.ScrittoreProcedureTests.ArchivioFinto;

namespace Eton.Tests;

public class GuidaProceduraTests
{
    private static readonly DateTime Oggi = new(2026, 9, 20);
    private static readonly Guid Spazio = Guid.NewGuid();
    private static readonly Guid Autore = Guid.NewGuid();

    private const string NonTolta = "Una parte era già stata scritta e non riesco a toglierla: riprova fra un momento.";

    // L'archivio finto che in più rifiuta il limite come il database quando si sovrappone.
    public class LimiteRifiutato : DispatchProxy
    {
        private IArchivioProcedure _vero = null!;

        public static IArchivioProcedure Su(IArchivioProcedure vero)
        {
            var proxy = Create<IArchivioProcedure, LimiteRifiutato>();
            ((LimiteRifiutato)(object)proxy)._vero = vero;
            return proxy;
        }

        protected override object? Invoke(MethodInfo? metodo, object?[]? argomenti)
        {
            if (metodo!.Name != nameof(IArchivioProcedure.CreaLimiteAsync)) return metodo.Invoke(_vero, argomenti);
            var rifiuto = new PostgrestException("rifiutato");
            typeof(PostgrestException).GetProperty(nameof(PostgrestException.StatusCode))!.SetValue(rifiuto, 409);
            typeof(PostgrestException).GetProperty(nameof(PostgrestException.Content))!.SetValue(rifiuto, """{"code":"23505"}""");
            return Task.FromException(rifiuto);
        }
    }

    private static Card Carta(string nome, string tipo, Guid? madre = null) => new()
    {
        Id = Guid.NewGuid(), SpaceId = Spazio, CreatedBy = Autore, Name = nome, Kind = tipo, ParentId = madre,
        OpeningBalanceOn = new DateTime(2026, 9, 1)
    };

    private static (ArchivioFinto, Card) ConConto()
    {
        var conto = Carta("Conto", TipoCarta.Pagamento);
        (conto.OpeningBalance, conto.IsPrimary) = (1000, true);
        var archivio = new ArchivioFinto();
        archivio.Carte.Add(conto);
        return (archivio, conto);
    }

    private static async Task<GuidaProcedura> Apri(Procedura quale, BozzeProcedura bozze, IArchivioProcedure archivio)
    {
        var guida = new GuidaProcedura(quale, bozze, archivio, Spazio, Autore);
        await guida.ApriAsync();
        return guida;
    }

    // «Mettere da parte» compilata fino a «Va bene così?»: il prossimo Avanti salva.
    private static async Task<GuidaProcedura> ParteAllaFine(BozzeProcedura bozze, IArchivioProcedure archivio)
    {
        var guida = await Apri(Procedura.Parte, bozze, archivio);
        guida.ScegliNome("Vacanze");
        await guida.AvantiAsync(Oggi);
        guida.Parte.Serve = "500";
        await guida.AvantiAsync(Oggi);
        guida.Parte.Importo = "50";
        await guida.AvantiAsync(Oggi);
        return guida;
    }

    private static async Task<GuidaProcedura> MenoAllaFine(BozzeProcedura bozze, IArchivioProcedure archivio)
    {
        var guida = await Apri(Procedura.Meno, bozze, archivio);
        guida.ScegliCategoria("Spesa");
        await guida.AvantiAsync(Oggi);
        guida.Meno.Importo = "60";
        await guida.AvantiAsync(Oggi);
        return guida;
    }

    [Fact]
    public async Task Avanti_resta_al_passo_finche_manca_qualcosa()
    {
        var guida = await Apri(Procedura.Meno, new(), new ArchivioFinto());

        Assert.Null(await guida.AvantiAsync(Oggi));
        Assert.Equal(1, guida.Numero);
        Assert.Equal("categoria", guida.Errore?.Campo);

        guida.ScegliCategoria("Spesa");
        await guida.AvantiAsync(Oggi);

        Assert.Equal(2, guida.Numero);
        Assert.Null(guida.Errore);
    }

    [Fact]
    public async Task Indietro_al_primo_passo_e_falso_senza_errore()
    {
        var guida = await Apri(Procedura.Meno, new(), new ArchivioFinto());

        Assert.False(await guida.IndietroAsync());

        Assert.Null(guida.Errore);
        Assert.Equal(1, guida.Numero);
    }

    [Fact]
    public async Task Cambia_da_Fine_riporta_a_Fine_senza_perdere_il_resto()
    {
        var (archivio, _) = ConConto();
        var guida = await ParteAllaFine(new(), archivio);

        await guida.VaiAAsync(1);
        Assert.Equal(1, guida.Numero);
        guida.ScegliNome("Imprevisti");
        await guida.AvantiAsync(Oggi);

        Assert.Equal(4, guida.Numero);
        Assert.Equal("500", guida.Parte.Serve);
        Assert.Equal("50", guida.Parte.Importo);
    }

    [Theory]
    [InlineData(Procedura.Meno, "[data-campo=libera]")]
    [InlineData(Procedura.Parte, "[data-campo=libero]")]
    public async Task Tornando_a_un_nome_scritto_a_mano_si_riprende_dal_suo_campo(Procedura quale, string campo)
    {
        var (archivio, _) = ConConto();
        var guida = await Apri(quale, new(), archivio);
        void Scegli(string scelta)
        {
            if (quale == Procedura.Meno) guida.ScegliCategoria(scelta);
            else guida.ScegliNome(scelta);
        }

        Scegli(Procedure.Altro);
        Assert.Equal(campo, guida.CampoDaRiprendere);

        Scegli(quale == Procedura.Meno ? "Spesa" : "Vacanze");
        Assert.Null(guida.CampoDaRiprendere);

        Scegli(Procedure.Altro);
        (guida.Meno.Libera, guida.Parte.Libero) = ("Animali", "Bici nuova");
        await guida.AvantiAsync(Oggi);
        Assert.Equal(2, guida.Numero);
        Assert.Null(guida.CampoDaRiprendere);

        await guida.VaiAAsync(1);
        Assert.Equal(campo, guida.CampoDaRiprendere);
    }

    [Fact]
    public async Task Con_la_cifra_gia_scritta_la_categoria_porta_a_Fine()
    {
        var bozze = new BozzeProcedura();
        bozze.Meno.Importo = "60";
        var guida = await Apri(Procedura.Meno, bozze, new ArchivioFinto());

        guida.ScegliCategoria("Spesa");
        await guida.AvantiAsync(Oggi);

        Assert.Equal(3, guida.Numero);
    }

    [Fact]
    public async Task Salvato_da_l_esito_e_riparte_da_una_bozza_vuota()
    {
        var (archivio, _) = ConConto();
        var bozze = new BozzeProcedura();
        var guida = await ParteAllaFine(bozze, archivio);

        var esito = await guida.AvantiAsync(Oggi);

        Assert.Equal($"Fatto: Vacanze, con {TestiSegna.Euro(50)} da parte. Vuoi altro?", esito?.Detto);
        Assert.Contains("Vacanze", esito!.Conferma(null));
        Assert.Equal("", bozze.Parte.Scelto);
        Assert.Equal("", bozze.Parte.Importo);
        Assert.Single(archivio.Trasferimenti);
    }

    [Fact]
    public async Task Un_salvataggio_fallito_resta_li_e_riprovando_non_fa_doppioni()
    {
        var (archivio, _) = ConConto();
        var guida = await ParteAllaFine(new(), archivio);
        archivio.Guasto = (nameof(IArchivioProcedure.TrasferisciAsync), true);

        Assert.Null(await guida.AvantiAsync(Oggi));
        Assert.Equal(4, guida.Numero);
        Assert.Equal("Non è stato possibile salvare: riprova fra un momento. Quello che hai scritto è ancora qui.", guida.Errore?.Frase);

        Assert.NotNull(await guida.AvantiAsync(Oggi));
        Assert.Single(archivio.Trasferimenti);
        Assert.Single(archivio.Carte, c => c.Kind == TipoCarta.Risparmio);
    }

    [Fact]
    public async Task Un_limite_che_si_sovrappone_dice_che_c_e_gia()
    {
        var guida = await MenoAllaFine(new(), LimiteRifiutato.Su(new ArchivioFinto()));

        Assert.Null(await guida.AvantiAsync(Oggi));

        Assert.Equal("Per «Spesa» c'è già un limite: lo trovi in Home.", guida.Errore?.Frase);
    }

    [Fact]
    public async Task Indietro_dopo_un_tentativo_a_meta_prima_toglie_lo_scritto()
    {
        var (archivio, _) = ConConto();
        var guida = await ParteAllaFine(new(), archivio);
        archivio.Guasto = (nameof(IArchivioProcedure.TrasferisciAsync), false);
        await guida.AvantiAsync(Oggi);

        archivio.Guasto = (nameof(IArchivioProcedure.TogliSalvadanaioAsync), false);
        Assert.False(await guida.IndietroAsync());
        Assert.Equal(4, guida.Numero);
        Assert.Equal(NonTolta, guida.Errore?.Frase);

        Assert.True(await guida.IndietroAsync());
        Assert.Equal(3, guida.Numero);
        Assert.Null(guida.Errore);
        Assert.Single(archivio.Carte);
    }

    [Fact]
    public async Task Annulla_toglie_lo_scritto_e_rimette_la_bozza()
    {
        var (archivio, _) = ConConto();
        var bozze = new BozzeProcedura();
        var guida = await ParteAllaFine(bozze, archivio);
        var scritta = bozze.Parte;
        var esito = await guida.AvantiAsync(Oggi);

        Assert.True(await esito!.Annulla());

        Assert.Same(scritta, bozze.Parte);
        Assert.Equal("Vacanze", bozze.Parte.Scelto);
        Assert.Single(archivio.Carte);
        Assert.Empty(archivio.Trasferimenti);
    }

    [Fact]
    public async Task Annulla_non_rimette_la_bozza_sopra_una_nuova()
    {
        var archivio = new ArchivioFinto();
        var bozze = new BozzeProcedura();
        var guida = await MenoAllaFine(bozze, archivio);
        var esito = await guida.AvantiAsync(Oggi);
        bozze.Meno.Importo = "25";

        Assert.True(await esito!.Annulla());

        Assert.Equal("25", bozze.Meno.Importo);
        Assert.Empty(archivio.Limiti);
    }

    [Fact]
    public async Task Senza_un_conto_non_si_mette_da_parte()
    {
        var senza = await Apri(Procedura.Parte, new(), new ArchivioFinto());
        var con = await Apri(Procedura.Parte, new(), ConConto().Item1);

        Assert.True(senza.SenzaConto);
        Assert.Null(senza.TestoAvanti);
        Assert.False(con.SenzaConto);
        Assert.Equal("Avanti", con.TestoAvanti);
        Assert.False((await Apri(Procedura.Meno, new(), new ArchivioFinto())).SenzaConto);
    }

    [Fact]
    public async Task L_errore_di_quanto_serve_lo_dice_il_campo()
    {
        var (archivio, _) = ConConto();
        var parte = await Apri(Procedura.Parte, new(), archivio);
        parte.ScegliNome("Vacanze");
        await parte.AvantiAsync(Oggi);
        Assert.Null(parte.Selettore);
        parte.Parte.Serve = "abc";

        Assert.Null(await parte.AvantiAsync(Oggi));

        Assert.Equal("serve", parte.Errore?.Campo);
        Assert.Null(parte.FraseErrore);
        Assert.Equal("[data-campo=serve] [aria-invalid=true]", parte.Selettore);

        var meno = await Apri(Procedura.Meno, new(), new ArchivioFinto());
        await meno.AvantiAsync(Oggi);

        Assert.Equal("Tocca una categoria.", meno.FraseErrore);
        Assert.Equal(meno.Errore?.Frase, meno.FraseErrore);
        Assert.Equal("[data-campo=categoria]", meno.Selettore);
    }

    [Fact]
    public async Task Un_salvadanaio_scelto_porta_il_suo_obiettivo_e_un_nome_lo_toglie()
    {
        var (archivio, conto) = ConConto();
        var salvadanaio = Carta("Vacanze", TipoCarta.Risparmio, conto.Id);
        (salvadanaio.Obiettivo, salvadanaio.ObiettivoEntro) = (800, new DateTime(2027, 6, 30));
        archivio.Carte.Add(salvadanaio);
        var guida = await Apri(Procedura.Parte, new(), archivio);

        guida.ScegliSalvadanaio(salvadanaio);

        Assert.Equal(salvadanaio.Id, guida.Parte.Salvadanaio);
        Assert.Equal(Denaro.TestoDigitabile(800), guida.Parte.Serve);
        Assert.Equal(new DateTime(2027, 6, 30), guida.Parte.Entro);

        guida.ScegliNome("Imprevisti");

        Assert.Null(guida.Parte.Salvadanaio);
        Assert.Equal("", guida.Parte.Serve);
        Assert.Null(guida.Parte.Entro);
    }

    [Fact]
    public async Task Lasciato_un_salvadanaio_si_scorda_il_suo_obiettivo_di_prima()
    {
        var (archivio, conto) = ConConto();
        var vacanze = Carta("Vacanze", TipoCarta.Risparmio, conto.Id);
        var regali = Carta("Regali", TipoCarta.Risparmio, conto.Id);
        archivio.Carte.AddRange([vacanze, regali]);
        var guida = await Apri(Procedura.Parte, new(), archivio);

        guida.ScegliSalvadanaio(vacanze);
        guida.Parte.ObiettivoPrima = (800, null);
        guida.ScegliSalvadanaio(regali);
        Assert.Null(guida.Parte.ObiettivoPrima);

        guida.Parte.ObiettivoPrima = (800, null);
        guida.ScegliNome("Imprevisti");
        Assert.Null(guida.Parte.ObiettivoPrima);
    }

    [Fact]
    public void Sposta_soldi_non_tocca_una_bozza_scritta_a_meta()
    {
        var aiuto = new TiAiuto();
        var bozza = aiuto.Bozze("utente", Spazio).Parte;
        (bozza.Importo, bozza.Tentata) = ("50", true);
        aiuto.Apri(null, Procedura.Parte, "80", Guid.NewGuid());

        Assert.Equal("50", aiuto.Bozze("utente", Spazio).Parte.Importo);
        Assert.Null(bozza.Da);

        // La richiesta è consumata: non ricompare più tardi.
        bozza.Tentata = false;
        Assert.Equal("50", aiuto.Bozze("utente", Spazio).Parte.Importo);
    }

    [Fact]
    public void Sposta_soldi_porta_anche_da_fuori()
    {
        var aiuto = new TiAiuto();
        aiuto.Apri(null, Procedura.Parte, "80", daFuori: true);
        var bozza = aiuto.Bozze("utente", Spazio).Parte;
        Assert.Equal(("80", true, (Guid?)null), (bozza.Importo, bozza.DaFuori, bozza.Da));

        var carta = Guid.NewGuid();
        aiuto.Chiudi();
        aiuto.Apri(null, Procedura.Parte, "80", carta);
        bozza = aiuto.Bozze("utente", Spazio).Parte;
        Assert.Equal(("80", false, (Guid?)carta), (bozza.Importo, bozza.DaFuori, bozza.Da));

        aiuto.Chiudi();
        aiuto.Apri(null, Procedura.Parte);
        bozza = aiuto.Bozze("utente", Spazio).Parte;
        Assert.Equal(("80", false, (Guid?)carta), (bozza.Importo, bozza.DaFuori, bozza.Da));
    }

    // «Mettili da parte» rimasto a metà, col trasferimento da 50 già scritto; il secondo conto è quello di «Sposta soldi».
    private static async Task<(ArchivioFinto, TiAiuto, Card)> RimastaAMeta()
    {
        var (archivio, _) = ConConto();
        var secondo = Carta("Secondo", TipoCarta.Pagamento);
        secondo.OpeningBalance = 1000;
        archivio.Carte.Add(secondo);

        var aiuto = new TiAiuto();
        var guida = await ParteAllaFine(aiuto.Bozze("utente", Spazio), archivio);
        archivio.Guasto = (nameof(IArchivioProcedure.TrasferisciAsync), true);
        Assert.Null(await guida.AvantiAsync(Oggi));
        Assert.Equal(50, Assert.Single(archivio.Trasferimenti).Amount);
        return (archivio, aiuto, secondo);
    }

    [Fact]
    public async Task Sposta_soldi_su_una_bozza_scritta_a_meta_la_disfa_e_porta_la_cifra_nuova()
    {
        var (archivio, aiuto, secondo) = await RimastaAMeta();

        aiuto.Apri(null, Procedura.Parte, "80", secondo.Id);
        var guida = await Apri(Procedura.Parte, aiuto.Bozze("utente", Spazio), archivio);

        Assert.Equal(("80", (Guid?)secondo.Id, 4), (guida.Parte.Importo, guida.Parte.Da, guida.Numero));
        Assert.Null(guida.Errore);
        Assert.Empty(archivio.Trasferimenti);

        Assert.NotNull(await guida.AvantiAsync(Oggi));
        var trasferimento = Assert.Single(archivio.Trasferimenti);
        Assert.Equal((80m, (Guid?)secondo.Id), (trasferimento.Amount, trasferimento.FromCardId));
        Assert.Single(archivio.Carte, c => c.Kind == TipoCarta.Risparmio);
    }

    [Fact]
    public async Task Se_la_meta_scritta_non_si_toglie_la_cifra_vecchia_non_si_salva()
    {
        var (archivio, aiuto, secondo) = await RimastaAMeta();
        archivio.Guasto = (nameof(IArchivioProcedure.AnnullaTrasferimentoAsync), false);

        aiuto.Apri(null, Procedura.Parte, "80", secondo.Id);
        var guida = await Apri(Procedura.Parte, aiuto.Bozze("utente", Spazio), archivio);

        Assert.Equal(NonTolta, guida.Errore?.Frase);

        Assert.Null(await guida.AvantiAsync(Oggi));
        Assert.Equal("80", guida.Parte.Importo);
        Assert.Empty(archivio.Trasferimenti);

        Assert.NotNull(await guida.AvantiAsync(Oggi));
        Assert.Equal(80, Assert.Single(archivio.Trasferimenti).Amount);
    }

    [Fact]
    public async Task Un_secondo_Sposta_soldi_senza_cifra_tiene_quella_in_attesa()
    {
        var (archivio, aiuto, secondo) = await RimastaAMeta();
        archivio.Guasto = (nameof(IArchivioProcedure.AnnullaTrasferimentoAsync), false);

        aiuto.Apri(null, Procedura.Parte, "80");
        var guida = await Apri(Procedura.Parte, aiuto.Bozze("utente", Spazio), archivio);
        Assert.Equal(NonTolta, guida.Errore?.Frase);

        aiuto.Chiudi();
        aiuto.Apri(null, Procedura.Parte, null, secondo.Id);
        guida = await Apri(Procedura.Parte, aiuto.Bozze("utente", Spazio), archivio);

        Assert.Equal(("80", (Guid?)secondo.Id), (guida.Parte.Importo, guida.Parte.Da));
        Assert.Null(guida.Errore);
    }
}
