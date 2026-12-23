using Eton.Models;
using Eton.Services;

namespace Eton.Tests;

// Le due procedure guidate, «spendere meno» e «mettere da parte»: che cosa manca, che cosa succede, che cosa si legge prima di salvare.
public class ProcedureTests
{
    private static readonly DateTime Oggi = new(2026, 9, 20);
    private static readonly Guid Spazio = Guid.NewGuid();
    private static readonly Guid Autore = Guid.NewGuid();

    private static Card Carta(string nome, decimal saldo = 0, bool principale = false, string tipo = TipoCarta.Pagamento, Card? madre = null,
        bool archiviata = false, Guid? spazio = null, Guid? autore = null)
        => new()
        {
            Id = Guid.NewGuid(), SpaceId = spazio ?? Spazio, CreatedBy = autore ?? Autore, Name = nome, OpeningBalance = saldo,
            OpeningBalanceOn = new DateTime(2026, 9, 1), IsPrimary = principale, Kind = tipo, ParentId = madre?.Id, Archived = archiviata
        };

    private static CategoryBudget Limite(string categoria, decimal importo = 60, DateTime? fine = null)
        => new()
        {
            Id = Guid.NewGuid(), SpaceId = Spazio, CreatedBy = Autore, Category = categoria, Amount = importo,
            StartsOn = new DateTime(2026, 8, 1), EndsOn = fine
        };

    private static Expense Spesa(string categoria, decimal importo, DateTime data)
        => new()
        {
            Id = Guid.NewGuid(), SpaceId = Spazio, PaidBy = Autore, Amount = importo, Description = categoria, Category = categoria,
            SpentOn = data, CreatedAt = data
        };

    private static DatiProcedure Dati(Card[]? carte = null, CategoryBudget[]? limiti = null, string[]? personali = null,
        Expense[]? righe = null, RecurringExpense[]? regole = null)
        => new(new DatiCarte(carte ?? [], regole ?? [], [], []), limiti ?? [], personali ?? [], righe ?? []);

    // Con una carta che può contenere un salvadanaio.
    private static DatiProcedure ConConto() => Dati([Carta("Conto", principale: true)]);

    private static BozzaMeno Meno(string scelta = "Spesa", string libera = "", string importo = "60", PassoMeno passo = PassoMeno.Fine)
        => new() { Scelta = scelta, Libera = libera, Importo = importo, Passo = passo };

    private static BozzaParte Parte(string scelto = "Vacanze", string importo = "", string serve = "", PassoParte passo = PassoParte.Fine)
        => new() { Scelto = scelto, Importo = importo, Serve = serve, Passo = passo };

    [Theory]
    [InlineData("", "", "Tocca una categoria.", "categoria")]
    [InlineData(Procedure.Altro, "  ", "Scrivi un nome, per esempio Medicine.", "libera")]
    [InlineData(Procedure.Altro, "a,b", "Il nome non può contenere virgole.", "libera")]
    [InlineData(Procedure.Altro, "Un nome di categoria lungo quarantuno car", "Il nome può avere al massimo 40 caratteri.", "libera")]
    public void Meno_senza_una_categoria_buona_non_va_avanti(string scelta, string libera, string frase, string campo)
    {
        var b = Meno(scelta, libera, passo: PassoMeno.Categoria);

        Assert.Equal(new Mancanza(frase, campo), Procedure.Manca(b, Dati()));
    }

    [Theory]
    [InlineData("Spesa", "", "categoria")]
    [InlineData(Procedure.Altro, "Spesa", "libera")]
    public void Meno_su_una_categoria_con_un_limite_aperto_dice_che_c_e_gia(string scelta, string libera, string campo)
    {
        var b = Meno(scelta, libera, passo: PassoMeno.Categoria);

        Assert.Equal(new Mancanza("Per «Spesa» c'è già un limite: lo trovi in Home.", campo),
            Procedure.Manca(b, Dati(limiti: [Limite("Spesa")])));
    }

    [Fact]
    public void Un_limite_chiuso_e_quello_creato_dalla_bozza_non_bloccano()
    {
        var chiuso = Limite("Spesa", fine: new DateTime(2026, 8, 1));
        var mio = Limite("Casa");
        var sullaMia = Meno("Casa", passo: PassoMeno.Categoria);
        sullaMia.Limite = mio.Id;

        Assert.Null(Procedure.Manca(Meno(passo: PassoMeno.Categoria), Dati(limiti: [chiuso])));
        Assert.Null(Procedure.Manca(sullaMia, Dati(limiti: [mio])));
    }

    [Theory]
    [InlineData("  sPESA ", "Spesa")]
    [InlineData("animali", "Animali")]
    [InlineData("Medicine", "Medicine")]
    public void Un_nome_scritto_uguale_a_una_categoria_che_c_e_vale_quella(string scritta, string vera)
    {
        string[] personali = ["Animali"];
        var b = Meno(Procedure.Altro, scritta, passo: PassoMeno.Categoria);

        Assert.Null(Procedure.Manca(b, Dati(personali: personali)));
        Assert.Equal(vera, Procedure.CategoriaVera(b.Categoria, personali));
    }

    [Fact]
    public void Meno_senza_cifra_la_chiede()
        => Assert.Equal(new Mancanza("Scrivi la cifra, per esempio 60,00.", "importo"),
            Procedure.Manca(Meno(importo: "", passo: PassoMeno.Quanto), Dati()));

    [Theory]
    [InlineData("abc")]
    [InlineData("0")]
    [InlineData("1,234")]
    public void Meno_con_una_cifra_non_valida_dice_perche(string importo)
    {
        var frase = Testi.MessaggioImporto(Denaro.Verifica(importo, out _))!;

        Assert.Equal(new Mancanza(frase, "importo"), Procedure.Manca(Meno(importo: importo, passo: PassoMeno.Quanto), Dati()));
    }

    [Fact]
    public void Meno_con_categoria_e_cifra_va_avanti()
    {
        Assert.Null(Procedure.Manca(Meno(importo: "60,00", passo: PassoMeno.Quanto), Dati()));
        Assert.Null(Procedure.Manca(Meno(importo: "60,00"), Dati()));
    }

    [Fact]
    public void Meno_alla_fine_ricontrolla_dal_primo_passo_che_manca()
    {
        Assert.Equal(new Mancanza("Tocca una categoria.", "categoria"), Procedure.Manca(Meno("", importo: ""), Dati()));
        Assert.Equal(new Mancanza("Scrivi la cifra, per esempio 60,00.", "importo"), Procedure.Manca(Meno(importo: ""), Dati()));
    }

    [Theory]
    [InlineData("", "", "Tocca un nome.", "nome")]
    [InlineData(Procedure.Altro, "  ", "Scrivi un nome, per esempio Bici nuova.", "libero")]
    [InlineData(Procedure.Altro, "Un nome di salvadanaio di quarantuno car.", "Il nome può avere al massimo 40 caratteri.", "libero")]
    public void Parte_senza_un_nome_buono_non_va_avanti(string scelto, string libero, string frase, string campo)
    {
        var b = Parte(scelto, passo: PassoParte.Nome);
        b.Libero = libero;

        Assert.Equal(new Mancanza(frase, campo), Procedure.Manca(b, Spazio, Autore, ConConto()));
    }

    [Theory]
    [InlineData(TipoCarta.Risparmio, Procedure.Altro, "«Vacanze» c'è già: sceglilo qui sopra, oppure scrivi un altro nome.", "libero")]
    [InlineData(TipoCarta.Risparmio, "Vacanze", "«Vacanze» c'è già: sceglilo qui sopra, oppure scrivi un altro nome.", "nome")]
    [InlineData(TipoCarta.Pagamento, Procedure.Altro, "«Vacanze» c'è già: scegli un altro nome.", "libero")]
    [InlineData(TipoCarta.Pagamento, "Vacanze", "«Vacanze» c'è già: scegli un altro nome.", "nome")]
    public void Parte_con_il_nome_di_una_carta_che_c_e_gia_lo_dice(string tipo, string scelto, string frase, string campo)
    {
        var b = Parte(scelto, passo: PassoParte.Nome);
        b.Libero = scelto == Procedure.Altro ? "Vacanze" : "";
        var dati = Dati([Carta("Conto", principale: true), Carta("Vacanze", tipo: tipo)]);

        Assert.Equal(new Mancanza(frase, campo), Procedure.Manca(b, Spazio, Autore, dati));
    }

    [Theory]
    [InlineData(PassoParte.Nome)]
    [InlineData(PassoParte.Fine)]
    public void Senza_un_conto_che_lo_contenga_il_salvadanaio_non_si_fa(PassoParte passo)
    {
        var dati = Dati([Carta("Chiuso", archiviata: true)]);

        Assert.Equal(new Mancanza("Prima dimmi quanti soldi hai: un salvadanaio sta dentro un conto.", "nome"),
            Procedure.Manca(Parte("", passo: passo), Spazio, Autore, dati));
    }

    [Theory]
    [InlineData(PassoParte.Nome)]
    [InlineData(PassoParte.Fine)]
    public void Con_un_salvadanaio_gia_scelto_il_nome_e_il_conto_non_si_controllano(PassoParte passo)
    {
        var bici = Carta("Bici", tipo: TipoCarta.Risparmio);
        var b = Parte("", passo: passo);
        b.Salvadanaio = bici.Id;

        Assert.Null(Procedure.Manca(b, Spazio, Autore, Dati([bici])));
    }

    [Theory]
    [InlineData(PassoParte.Nome)]
    [InlineData(PassoParte.Fine)]
    public void Un_salvadanaio_scelto_che_non_c_e_piu_va_riscelto(PassoParte passo)
    {
        var b = Parte("", passo: passo);
        b.Salvadanaio = Guid.NewGuid();

        Assert.Equal(new Mancanza("Quel salvadanaio non c'è più: scegline un altro.", "nome"),
            Procedure.Manca(b, Spazio, Autore, ConConto()));
    }

    [Theory]
    [InlineData("", false)]
    [InlineData("1200,00", true)]
    [InlineData("abc", false)]
    [InlineData("", true)]
    public void Quanto_serve_segue_la_regola_dell_obiettivo(string serve, bool conData)
    {
        DateTime? entro = conData ? new DateTime(2027, 6, 30) : null;
        var b = Parte(serve: serve, passo: PassoParte.Serve);
        b.Entro = entro;
        var frase = CalcoliObiettivo.ErroreImporto(serve, entro);

        Assert.Equal(frase is null ? null : new Mancanza(frase, "serve"), Procedure.Manca(b, Spazio, Autore, ConConto()));
    }

    [Theory]
    [InlineData("")]
    [InlineData("0")]
    [InlineData("0,00")]
    [InlineData("50")]
    public void Adesso_si_puo_anche_non_mettere_niente(string importo)
        => Assert.Null(Procedure.Manca(Parte(importo: importo, passo: PassoParte.Quanto), Spazio, Autore, ConConto()));

    [Fact]
    public void Adesso_con_una_cifra_non_valida_dice_perche()
    {
        var frase = Testi.MessaggioImporto(Denaro.Verifica("abc", out _))!;

        Assert.Equal(new Mancanza(frase, "importo"),
            Procedure.Manca(Parte(importo: "abc", passo: PassoParte.Quanto), Spazio, Autore, ConConto()));
    }

    [Theory]
    [InlineData("")]
    [InlineData("0")]
    public void Per_ripeterlo_ogni_mese_serve_una_cifra(string importo)
    {
        var b = Parte(importo: importo, passo: PassoParte.Quanto);
        b.OgniMese = true;

        Assert.Equal(new Mancanza("Per ripeterlo ogni mese serve una cifra, per esempio 50,00.", "importo"),
            Procedure.Manca(b, Spazio, Autore, ConConto()));
    }

    [Fact]
    public void Parte_alla_fine_ricontrolla_dal_primo_passo_che_manca()
    {
        var b = Parte("", serve: "abc");
        b.OgniMese = true;
        Assert.Equal("Tocca un nome.", Procedure.Manca(b, Spazio, Autore, ConConto())?.Frase);

        b.Scelto = "Vacanze";
        Assert.Equal("serve", Procedure.Manca(b, Spazio, Autore, ConConto())?.Campo);

        b.Serve = "";
        Assert.Equal("Per ripeterlo ogni mese serve una cifra, per esempio 50,00.", Procedure.Manca(b, Spazio, Autore, ConConto())?.Frase);

        b.Importo = "50";
        Assert.Null(Procedure.Manca(b, Spazio, Autore, ConConto()));
    }

    [Fact]
    public void Si_scelgono_solo_i_salvadanai_in_uso_dello_spazio()
    {
        var conto = Carta("Conto", principale: true);
        var buono = Carta("Bici", tipo: TipoCarta.Risparmio, madre: conto);
        var dati = Dati(
        [
            conto, buono, Carta("Vecchio", tipo: TipoCarta.Risparmio, madre: conto, archiviata: true),
            Carta("Altrove", tipo: TipoCarta.Risparmio, spazio: Guid.NewGuid()), Carta("Fondo pensione", tipo: TipoCarta.Investimento, madre: conto)
        ]);

        Assert.Equal(new[] { buono.Id }, Procedure.Salvadanai(Spazio, dati.Carte).Select(c => c.Id));
    }

    [Fact]
    public void Si_parte_dalla_carta_scelta_poi_dalla_principale()
    {
        var alfa = Carta("Alfa");
        var principale = Carta("Zeta", principale: true);
        var nascosta = Carta("Beta", archiviata: true);
        var dati = Dati([alfa, principale, nascosta]).Carte;
        var b = Parte();

        Assert.Equal(principale.Id, Procedure.Partenza(b, Spazio, dati)?.Id);
        b.Da = alfa.Id;
        Assert.Equal(alfa.Id, Procedure.Partenza(b, Spazio, dati)?.Id);
        b.Da = nascosta.Id;
        Assert.Equal(principale.Id, Procedure.Partenza(b, Spazio, dati)?.Id);
    }

    [Fact]
    public void Senza_una_principale_si_parte_dalla_prima_e_senza_carte_da_nessuna()
    {
        var alfa = Carta("Alfa");

        Assert.Equal(alfa.Id, Procedure.Partenza(Parte(), Spazio, Dati([alfa, Carta("Beta")]).Carte)?.Id);
        Assert.Null(Procedure.Partenza(Parte(), Spazio, Dati([Carta("Bici", tipo: TipoCarta.Risparmio)]).Carte));
    }

    [Fact]
    public void Mettere_da_parte_abbassa_la_cifra_di_quanto_si_mette_senza_toccare_i_dati()
    {
        var conto = Carta("Conto", 1000, principale: true);
        var bici = Carta("Bici", tipo: TipoCarta.Risparmio, madre: conto);
        bici.Obiettivo = 300;
        var affitto = new RecurringExpense
        {
            Id = Guid.NewGuid(), SpaceId = Spazio, Amount = 300, Description = "Affitto", Category = "Casa", CardId = conto.Id,
            EveryMonths = 1, DayOfMonth = 27, StartsOn = new DateTime(2026, 9, 1)
        };
        var dati = Dati([conto, bici], regole: [affitto]);
        var vera = CalcoliSpendibile.Calcola(Spazio, dati.Carte, Oggi, dati.RigheMese)!.Cifra;
        var b = Parte("", "50", "500");
        b.Salvadanaio = bici.Id;
        b.OgniMese = true;
        b.Giorno = 5;

        var effetto = Procedure.Effetto(b, Spazio, dati, Oggi);

        Assert.Equal(700m, vera);
        Assert.Equal(((decimal?)vera, (decimal?)(vera - 50)), effetto);
        Assert.Equal(2, dati.Carte.Carte.Count);
        Assert.Empty(dati.Carte.Trasferimenti);
        Assert.Empty(dati.Carte.Passaggi);
        Assert.Equal(300m, bici.Obiettivo);
    }

    [Fact]
    public void Anche_un_salvadanaio_nuovo_abbassa_la_cifra_e_non_si_crea_davvero()
    {
        var dati = Dati([Carta("Conto", 1000, principale: true)]);
        var b = Parte(importo: "50");

        Assert.Equal(((decimal?)1000m, (decimal?)950m), Procedure.Effetto(b, Spazio, dati, Oggi));
        Assert.Single(dati.Carte.Carte);
        Assert.Null(b.Salvadanaio);
    }

    [Fact]
    public void Da_fuori_non_si_parte_da_nessuna_carta_e_la_cifra_non_cambia()
    {
        var dati = Dati([Carta("Conto", 1000, principale: true)]);
        var b = Parte(importo: "50");
        b.DaFuori = true;

        Assert.Null(Procedure.Partenza(b, Spazio, dati.Carte));
        Assert.Equal(((decimal?)1000m, (decimal?)1000m), Procedure.Effetto(b, Spazio, dati, Oggi));
    }

    [Theory]
    [InlineData(PassoParte.Quanto)]
    [InlineData(PassoParte.Fine)]
    public void Da_fuori_non_si_ripete_ogni_mese(PassoParte passo)
    {
        var b = Parte(importo: "50", passo: passo);
        b.DaFuori = true;
        b.OgniMese = true;

        Assert.Equal(new Mancanza("Per ripeterlo ogni mese scegli da quale carta prenderli.", "da"),
            Procedure.Manca(b, Spazio, Autore, ConConto()));

        b.OgniMese = false;
        Assert.Null(Procedure.Manca(b, Spazio, Autore, ConConto()));
    }

    [Fact]
    public void Senza_importo_la_cifra_non_cambia()
        => Assert.Equal(((decimal?)1000m, (decimal?)1000m),
            Procedure.Effetto(Parte(), Spazio, Dati([Carta("Conto", 1000, principale: true)]), Oggi));

    [Fact]
    public void Un_trasferimento_gia_scritto_non_si_conta_due_volte()
    {
        var conto = Carta("Conto", 1000, principale: true);
        var bici = Carta("Bici", tipo: TipoCarta.Risparmio, madre: conto);
        var b = Parte("", "50");
        b.Salvadanaio = bici.Id;
        b.Trasferimento = Guid.NewGuid();
        var scritto = new CardTransfer
        {
            Id = b.Trasferimento.Value, SpaceId = Spazio, FromCardId = conto.Id, ToCardId = bici.Id, Amount = 50, TransferredOn = Oggi
        };
        var dati = new DatiProcedure(new DatiCarte([conto, bici], [], [scritto], []), [], [], []);

        Assert.Equal(((decimal?)950m, (decimal?)950m), Procedure.Effetto(b, Spazio, dati, Oggi));
        Assert.Equal(new[]
        {
            "Bici: da parte ci sono 50,00\u00a0€.",
            "La cifra della Home non cambia: resta 950,00\u00a0€.",
            "In banca questi soldi li sposti tu: Eton li segna soltanto."
        }, Procedure.Riepilogo(b, Spazio, dati, Oggi));
    }

    // Nessun conto in uso, quindi la Home non ha una cifra: resta solo il salvadanaio che c'era, scelto dalla bozza.
    private static (BozzaParte, DatiProcedure) SenzaContiInUso()
    {
        var chiuso = Carta("Conto", archiviata: true);
        var salvadanaio = Carta("Vacanze", tipo: TipoCarta.Risparmio, madre: chiuso);
        var b = Parte("", "50");
        b.Salvadanaio = salvadanaio.Id;
        return (b, Dati([chiuso, salvadanaio]));
    }

    [Fact]
    public void Senza_una_cifra_in_Home_non_c_e_un_effetto()
    {
        var (b, dati) = SenzaContiInUso();

        Assert.Equal(((decimal?)null, (decimal?)null), Procedure.Effetto(b, Spazio, dati, Oggi));
    }

    [Fact]
    public void Il_riepilogo_di_Meno_dice_quanto_resta_nel_mese_e_che_la_cifra_non_cambia()
    {
        var dati = Dati([Carta("Conto", 1000, principale: true)],
            righe: [Spesa("Spesa", 15, new DateTime(2026, 9, 10)), Spesa("Casa", 200, new DateTime(2026, 9, 10))]);

        Assert.Equal(new[]
        {
            "Spesa: al massimo 60,00\u00a0€ al mese.",
            "Questo mese ne restano 45,00.",
            "La cifra della Home non cambia: resta 1.000,00\u00a0€. Un limite ti dice a che punto sei, non blocca niente."
        }, Procedure.Riepilogo(Meno(), Spazio, dati, Oggi));
    }

    [Fact]
    public void Senza_spese_e_senza_cifra_resta_tutto_il_limite()
        => Assert.Equal(new[]
        {
            "Spesa: al massimo 60,00\u00a0€ al mese.",
            "Questo mese ne restano 60,00.",
            "Un limite ti dice a che punto sei, non blocca niente."
        }, Procedure.Riepilogo(Meno(), Spazio, Dati(), Oggi));

    [Fact]
    public void Se_si_e_gia_oltre_a_dicembre_si_ricomincia_a_gennaio()
    {
        var oggi = new DateTime(2026, 12, 15);
        var dati = Dati(righe: [Spesa("Spesa", 80, new DateTime(2026, 12, 3))]);

        Assert.Equal("Questo mese sei già oltre di 20,00\u00a0€: puoi partire lo stesso, e a gennaio si ricomincia.",
            Procedure.Riepilogo(Meno(), Spazio, dati, oggi)[1]);
    }

    [Fact]
    public void Un_limite_che_parte_dopo_dice_da_che_mese()
    {
        var dati = Dati(limiti: [Limite("Spesa", fine: new DateTime(2026, 9, 1))]);

        Assert.Equal("Comincia a ottobre.", Procedure.Riepilogo(Meno(), Spazio, dati, Oggi)[1]);
    }

    [Fact]
    public void Il_riepilogo_di_Parte_senza_obiettivo_dice_quanto_c_e_e_dove_va_la_cifra()
        => Assert.Equal(new[]
        {
            "Vacanze: da parte ci sono 50,00\u00a0€.",
            "La cifra della Home passa da 1.000,00\u00a0€ a 950,00\u00a0€.",
            "In banca questi soldi li sposti tu: Eton li segna soltanto."
        }, Procedure.Riepilogo(Parte(importo: "50"), Spazio, Dati([Carta("Conto", 1000, principale: true)]), Oggi));

    [Fact]
    public void Con_l_obiettivo_si_somma_quello_che_c_era_nel_salvadanaio()
    {
        var conto = Carta("Conto", 1000, principale: true);
        var bici = Carta("Bici", 100, tipo: TipoCarta.Risparmio, madre: conto);
        var b = Parte("", "50", "500");
        b.Salvadanaio = bici.Id;

        Assert.Equal("Bici: da parte ci sono 150,00\u00a0€ dei 500,00\u00a0€ che servono.",
            Procedure.Riepilogo(b, Spazio, Dati([conto, bici]), Oggi)[0]);
    }

    [Fact]
    public void A_obiettivo_raggiunto_dice_che_ci_sei_gia()
        => Assert.Equal("Vacanze: da parte ci sono 50,00\u00a0€ dei 50,00\u00a0€ che servono, ci sei già.",
            Procedure.Riepilogo(Parte(importo: "50", serve: "50"), Spazio, Dati([Carta("Conto", 1000, principale: true)]), Oggi)[0]);

    [Fact]
    public void Senza_importo_la_cifra_resta_e_non_si_parla_della_banca()
        => Assert.Equal(new[]
        {
            "Vacanze: da parte ci sono 0,00\u00a0€.",
            "La cifra della Home non cambia: resta 1.000,00\u00a0€."
        }, Procedure.Riepilogo(Parte(), Spazio, Dati([Carta("Conto", 1000, principale: true)]), Oggi));

    [Fact]
    public void Se_la_cifra_va_sotto_zero_avverte_che_non_ci_sta_tutto()
    {
        var frasi = Procedure.Riepilogo(Parte(importo: "50"), Spazio, Dati([Carta("Conto", 20, principale: true)]), Oggi);

        Assert.Equal("La cifra della Home passa da 20,00\u00a0€ a \u221230,00\u00a0€: così non ci starebbe tutto quello che deve ancora uscire.",
            frasi[1]);
    }

    [Fact]
    public void Senza_cifra_in_Home_dice_che_i_soldi_restano_a_parte()
    {
        var (b, dati) = SenzaContiInUso();

        Assert.Equal(new[]
        {
            "Vacanze: da parte ci sono 50,00\u00a0€.",
            "La Home non ha ancora una cifra: quando scrivi quanto hai, questi restano a parte.",
            "In banca questi soldi li sposti tu: Eton li segna soltanto."
        }, Procedure.Riepilogo(b, Spazio, dati, Oggi));
    }

    [Theory]
    [InlineData(1, "il 1")]
    [InlineData(5, "il 5")]
    [InlineData(8, "l'8")]
    [InlineData(11, "l'11")]
    public void Ogni_mese_dice_il_giorno_in_cui_li_segna_da_solo(int giorno, string quando)
    {
        var b = Parte(importo: "50");
        b.OgniMese = true;
        b.Giorno = giorno;

        Assert.Equal($"In banca questi soldi li sposti tu: Eton li segna soltanto. Ogni mese, {quando}, li segna da solo.",
            Procedure.Riepilogo(b, Spazio, Dati([Carta("Conto", 1000, principale: true)]), Oggi)[2]);
    }

    [Theory]
    [InlineData(null, null, false)]
    [InlineData(29, null, false)]
    [InlineData(30, null, true)]
    [InlineData(31, null, true)]
    [InlineData(40, 1, false)]
    [InlineData(60, 30, true)]
    public void Il_saldo_fermo_si_propone_da_30_giorni_e_dopo_una_chiusura_ne_aspetta_altri_30(int? giorni, int? chiusaDa, bool atteso)
    {
        DateTime? chiusaIl = chiusaDa is { } n ? Oggi.AddDays(-n) : null;

        Assert.Equal(atteso, Procedure.ProponiSaldo(giorni, chiusaIl, Oggi));
    }
}
