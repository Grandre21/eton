using System.Globalization;
using Eton.Models;
using Eton.Services;
using Eton.Shared;

namespace Eton.Tests;

public class CalcoliCarteTests
{
    private static readonly DateTime Oggi = new(2026, 9, 20);
    private static readonly Guid Spazio = Guid.NewGuid();
    private static readonly Guid AltroSpazio = Guid.NewGuid();

    private static Card Carta(string nome = "Carta", decimal iniziale = 0, int giornoIniziale = 1, bool principale = false,
        bool archiviata = false, Guid? fondo = null, Guid? spazio = null, string tipo = TipoCarta.Pagamento, Card? madre = null, Card? spiccioli = null)
        => new()
        {
            Id = Guid.NewGuid(), SpaceId = spazio ?? Spazio, Name = nome, OpeningBalance = iniziale,
            OpeningBalanceOn = new DateTime(2026, 9, giornoIniziale), IsPrimary = principale, Archived = archiviata, FundId = fondo,
            Kind = tipo, ParentId = madre?.Id, SpiccioliVerso = spiccioli?.Id
        };

    private static Expense Spesa(Card carta, decimal importo, int mese, int giorno, Guid? pagante = null)
        => new()
        {
            Id = Guid.NewGuid(), SpaceId = carta.SpaceId, PaidBy = pagante ?? Guid.NewGuid(), Amount = importo, Description = "spesa",
            Category = "Altro", Kind = TipoMovimento.Spesa, CardId = carta.Id, SpentOn = new DateTime(2026, mese, giorno)
        };

    private static CardTransfer Trasferimento(Card? da, Card a, decimal importo, int mese, int giorno, Guid? autore = null, string? nota = null)
        => new()
        {
            Id = Guid.NewGuid(), SpaceId = a.SpaceId, FromCardId = da?.Id, ToCardId = a.Id, Amount = importo,
            TransferredOn = new DateTime(2026, mese, giorno), CreatedBy = autore, Note = nota
        };

    private static RecurringExpense Fondo(bool isFund = true, string descrizione = "Satispay", Guid? spazio = null)
        => new()
        {
            Id = Guid.NewGuid(), SpaceId = spazio ?? Spazio, Amount = 50, Description = descrizione, Category = "Altro",
            EveryMonths = 1, DayOfMonth = 5, StartsOn = new DateTime(2026, 9, 5), IsFund = isFund
        };

    private static Expense Ricarica(RecurringExpense fondo, int mese, decimal importo = 50)
        => new() { Id = Guid.NewGuid(), SpaceId = fondo.SpaceId, Amount = importo, Kind = TipoMovimento.Spesa, RecurringId = fondo.Id, SpentOn = new DateTime(2026, mese, 5) };

    private static Expense DalFondo(RecurringExpense fondo, decimal importo, int mese, int giorno)
        => new() { Id = Guid.NewGuid(), SpaceId = fondo.SpaceId, Amount = importo, Kind = TipoMovimento.Spesa, FundId = fondo.Id, SpentOn = new DateTime(2026, mese, giorno) };

    private static DatiCarte Dati(IEnumerable<Card>? carte = null, IEnumerable<RecurringExpense>? regole = null,
        IEnumerable<CardTransfer>? trasferimenti = null, IEnumerable<Expense>? spese = null)
        => new([.. carte ?? []], [.. regole ?? []], [.. trasferimenti ?? []], [.. spese ?? []]);

    [Fact]
    public void Un_trasferimento_da_fuori_non_e_una_spesa_e_non_si_conta_due_volte()
    {
        var x = Carta();
        var spese = new[] { Spesa(x, 100, 9, 5), Spesa(x, 50, 9, 6) };
        var dati = Dati([x], trasferimenti: [Trasferimento(null, x, 200, 9, 2)], spese: spese);

        var elenco = CalcoliCarte.Elenco(Spazio, dati);

        Assert.Equal(150m, CalcoliSpese.PerMese(spese, 2026, 9).Totale);
        Assert.Equal(50m, Assert.Single(elenco).Saldo);
    }

    [Fact]
    public void Una_spesa_con_carta_conta_nel_mese_come_una_spesa_senza_carta()
    {
        var x = Carta();
        var conCarta = Spesa(x, 80, 9, 5);
        var senzaCarta = Spesa(x, 80, 9, 5);
        senzaCarta.CardId = null;

        Assert.Equal(CalcoliSpese.PerMese([senzaCarta], 2026, 9).Totale, CalcoliSpese.PerMese([conCarta], 2026, 9).Totale);
        Assert.Equal(80m, CalcoliSpese.PerMese([conCarta], 2026, 9).Totale);
    }

    [Fact]
    public void Il_saldo_iniziale_comprende_cio_che_e_successo_prima_della_sua_data()
    {
        var x = Carta(iniziale: 300, giornoIniziale: 10);
        var prima = Spesa(x, 40, 9, 5);
        var dopo = Spesa(x, 25, 9, 12);
        var dati = Dati([x], spese: [prima, dopo]);

        var voce = Assert.Single(CalcoliCarte.Elenco(Spazio, dati));
        var movimenti = CalcoliCarte.Movimenti(voce, dati);

        Assert.Equal(275m, voce.Saldo);
        Assert.Equal([dopo.Id], movimenti.Select(m => m.Id));
    }

    [Fact]
    public void Un_trasferimento_prima_dell_inizio_si_vede_nei_movimenti_ma_non_cambia_il_saldo()
    {
        var madre = Carta("Madre", iniziale: 500, giornoIniziale: 1);
        var nuova = Carta("Nuova", iniziale: 100, giornoIniziale: 10);
        var prima = Trasferimento(madre, nuova, 40, 9, 5);
        var dopo = Trasferimento(madre, nuova, 20, 9, 12);
        var spesaDiPrima = Spesa(nuova, 15, 9, 6);
        var dati = Dati([madre, nuova], trasferimenti: [prima, dopo], spese: [spesaDiPrima]);

        var elenco = CalcoliCarte.Elenco(Spazio, dati);
        var voceMadre = elenco.Single(v => v.Chiave == madre.Id);
        var voceNuova = elenco.Single(v => v.Chiave == nuova.Id);
        var movimentiNuova = CalcoliCarte.Movimenti(voceNuova, dati);

        Assert.Equal(440m, voceMadre.Saldo);
        Assert.Equal(120m, voceNuova.Saldo);
        Assert.Equal([dopo.Id, prima.Id], movimentiNuova.Select(m => m.Id));
        Assert.Equal([false, true], movimentiNuova.Select(m => m.FuoriSaldo));
        Assert.All(CalcoliCarte.Movimenti(voceMadre, dati), m => Assert.False(m.FuoriSaldo));
    }

    [Fact]
    public void A_parita_di_giorno_i_movimenti_di_una_carta_vanno_dall_ultimo_inserito()
    {
        var x = Carta();
        var giorno = new DateTime(2026, 9, 10);
        Guid Fisso(int n) => Guid.Parse($"00000000-0000-0000-0000-{n:D12}");

        var prima = Spesa(x, 10, 9, 10);
        prima.Id = Fisso(5);
        prima.CreatedAt = giorno.AddHours(10);
        var trasferimento = Trasferimento(null, x, 20, 9, 10);
        trasferimento.Id = Fisso(1);
        trasferimento.CreatedAt = giorno.AddHours(12);
        var meta = Spesa(x, 30, 9, 10);
        meta.Id = Fisso(3);
        meta.CreatedAt = giorno.AddHours(11);
        var senzaOra = Spesa(x, 40, 9, 10);
        senzaOra.Id = Fisso(9);
        var gemellaBassa = Spesa(x, 50, 9, 10);
        gemellaBassa.Id = Fisso(2);
        gemellaBassa.CreatedAt = giorno.AddHours(13);
        var gemellaAlta = Spesa(x, 60, 9, 10);
        gemellaAlta.Id = Fisso(4);
        gemellaAlta.CreatedAt = giorno.AddHours(13);
        var dati = Dati([x], trasferimenti: [trasferimento], spese: [prima, meta, senzaOra, gemellaBassa, gemellaAlta]);

        var voce = Assert.Single(CalcoliCarte.Elenco(Spazio, dati));

        Assert.Equal([gemellaAlta.Id, gemellaBassa.Id, trasferimento.Id, meta.Id, prima.Id, senzaOra.Id],
            CalcoliCarte.Movimenti(voce, dati).Select(m => m.Id));
    }

    [Fact]
    public void Un_trasferimento_prima_dell_inizio_di_una_carta_con_fondo_non_e_fuori_dal_saldo()
    {
        var fondo = Fondo();
        var carta = Carta("Satispay", giornoIniziale: 10, fondo: fondo.Id);
        var dati = Dati([carta], [fondo], [Trasferimento(null, carta, 25, 9, 5)]);

        var voce = Assert.Single(CalcoliCarte.Elenco(Spazio, dati));

        var movimento = Assert.Single(CalcoliCarte.Movimenti(voce, dati));
        Assert.False(movimento.FuoriSaldo);
    }

    [Fact]
    public void I_totali_per_persona_non_contano_cio_che_e_fuori_dal_saldo()
    {
        var anna = Guid.NewGuid();
        var luca = Guid.NewGuid();
        var x = Carta(giornoIniziale: 10);
        var dati = Dati([x], trasferimenti: [Trasferimento(null, x, 100, 9, 5, anna), Trasferimento(null, x, 50, 9, 12, luca)]);

        var voce = Assert.Single(CalcoliCarte.Elenco(Spazio, dati));
        var persone = CalcoliCarte.PerPersona(CalcoliCarte.Movimenti(voce, dati));

        var persona = Assert.Single(persone);
        Assert.Equal(luca, persona.Chi);
        Assert.Equal(50m, persona.Entrate);
    }

    [Fact]
    public void Un_trasferimento_dalla_principale_sposta_il_saldo_e_la_principale_sta_in_testa()
    {
        var principale = Carta("Zeta", iniziale: 1000, principale: true);
        var b = Carta("Alfa");
        var dati = Dati([b, principale], trasferimenti: [Trasferimento(principale, b, 200, 9, 5)]);

        var elenco = CalcoliCarte.Elenco(Spazio, dati);

        Assert.Equal(800m, elenco.Single(v => v.Chiave == principale.Id).Saldo);
        Assert.Equal(200m, elenco.Single(v => v.Chiave == b.Id).Saldo);
        Assert.Equal(principale.Id, CalcoliCarte.Principale(elenco)!.Chiave);
        Assert.Equal(principale.Id, elenco[0].Chiave);
    }

    [Fact]
    public void Senza_principale_Principale_e_null()
    {
        var dati = Dati([Carta("A"), Carta("B")]);

        Assert.Null(CalcoliCarte.Principale(CalcoliCarte.Elenco(Spazio, dati)));
    }

    [Fact]
    public void Una_carta_archiviata_compare_solo_se_richiesta()
    {
        var archiviata = Carta("Vecchia", archiviata: true);
        var attiva = Carta("Nuova");
        var dati = Dati([archiviata, attiva]);

        Assert.Equal([attiva.Id], CalcoliCarte.Elenco(Spazio, dati).Select(v => v.Chiave));

        var tutte = CalcoliCarte.Elenco(Spazio, dati, conArchiviate: true);
        Assert.Equal(2, tutte.Count);
        Assert.True(tutte.Single(v => v.Chiave == archiviata.Id).Archiviata);
        Assert.False(tutte.Single(v => v.Chiave == attiva.Id).Archiviata);
    }

    [Fact]
    public void Le_archiviate_stanno_in_fondo_all_elenco_e_alle_sezioni()
    {
        var zeta = Carta("Zeta", principale: true);
        var beta = Carta("Beta");
        var alfa = Carta("Alfa", archiviata: true);
        var vacanze = Carta("Vacanze", tipo: TipoCarta.Risparmio, madre: zeta);
        var auto = Carta("Auto", tipo: TipoCarta.Risparmio, madre: zeta, archiviata: true);
        var titoli = Carta("Titoli", tipo: TipoCarta.Investimento, madre: zeta);

        var elenco = CalcoliCarte.Elenco(Spazio, Dati([alfa, beta, zeta, auto, titoli, vacanze]), conArchiviate: true);

        Assert.Equal(["Zeta", "Beta", "Alfa"], elenco.Select(v => v.Nome));
        Assert.Equal(["Vacanze", "Auto", "Titoli"], elenco[0].Sezioni.Select(v => v.Nome));
    }

    [Fact]
    public void Una_carta_di_un_altro_spazio_non_compare_e_non_cambia_i_saldi()
    {
        var mia = Carta("Mia", iniziale: 100);
        var altrui = Carta("Altrui", iniziale: 500, spazio: AltroSpazio);
        var dati = Dati([mia, altrui],
            trasferimenti: [Trasferimento(null, altrui, 70, 9, 3)],
            spese: [Spesa(altrui, 30, 9, 4)]);

        var voce = Assert.Single(CalcoliCarte.Elenco(Spazio, dati));

        Assert.Equal(mia.Id, voce.Chiave);
        Assert.Equal(100m, voce.Saldo);
    }

    [Fact]
    public void Un_fondo_senza_carta_compare_come_voce_col_saldo_del_fondo()
    {
        var fondo = Fondo();
        var spese = new[] { Ricarica(fondo, 9), DalFondo(fondo, 12, 9, 9) };
        var dati = Dati(regole: [fondo], spese: spese);

        var voce = Assert.Single(CalcoliCarte.Elenco(Spazio, dati));

        Assert.Null(voce.Carta);
        Assert.Equal(fondo.Id, voce.Chiave);
        Assert.Equal(fondo.Id, voce.Fondo!.Id);
        Assert.Equal("Satispay", voce.Nome);
        Assert.Equal(CalcoliFondo.Stato(fondo, spese, Oggi)!.Rimasto, voce.Saldo);
        Assert.Equal(38m, voce.Saldo);
    }

    [Fact]
    public void Un_fondo_collegato_a_una_carta_e_una_sola_voce_col_trasferimento_in_piu()
    {
        var fondo = Fondo();
        var carta = Carta("Satispay", fondo: fondo.Id);
        var spese = new[] { Ricarica(fondo, 9), DalFondo(fondo, 12, 9, 9) };
        var dati = Dati([carta], [fondo], [Trasferimento(null, carta, 25, 9, 10)], spese);

        var voce = Assert.Single(CalcoliCarte.Elenco(Spazio, dati));

        Assert.Equal(carta.Id, voce.Carta!.Id);
        Assert.Equal(CalcoliFondo.Stato(fondo, spese, Oggi)!.Rimasto + 25, voce.Saldo);
    }

    [Fact]
    public void Il_fondo_con_spese_prima_della_prima_ricarica_ha_saldo_negativo()
    {
        var fondo = Fondo();
        fondo.StartsOn = new DateTime(2026, 10, 5);
        var dati = Dati(regole: [fondo], spese: [DalFondo(fondo, 12, 9, 9)]);

        Assert.Null(CalcoliFondo.Stato(fondo, dati.Spese, Oggi));
        Assert.Equal(-12m, Assert.Single(CalcoliCarte.Elenco(Spazio, dati)).Saldo);
    }

    [Fact]
    public void Una_regola_ricorrente_che_non_e_un_fondo_non_compare()
    {
        var dati = Dati(regole: [Fondo(isFund: false, descrizione: "Affitto")]);

        Assert.Empty(CalcoliCarte.Elenco(Spazio, dati));
    }

    [Fact]
    public void Su_una_carta_condivisa_i_movimenti_e_i_totali_dicono_chi_ha_fatto_cosa()
    {
        var anna = Guid.NewGuid();
        var luca = Guid.NewGuid();
        var x = Carta();
        var versamentoAnna = Trasferimento(null, x, 100, 9, 1, anna);
        var versamentoLuca = Trasferimento(null, x, 50, 9, 2, luca, "mensile");
        var spesaLuca = Spesa(x, 20, 9, 3, luca);
        var spesaAnna = Spesa(x, 30, 9, 5, anna);
        var dati = Dati([x], trasferimenti: [versamentoAnna, versamentoLuca], spese: [spesaLuca, spesaAnna]);

        var voce = Assert.Single(CalcoliCarte.Elenco(Spazio, dati));
        var movimenti = CalcoliCarte.Movimenti(voce, dati);
        var persone = CalcoliCarte.PerPersona(movimenti);

        Assert.Equal([spesaAnna.Id, spesaLuca.Id, versamentoLuca.Id, versamentoAnna.Id], movimenti.Select(m => m.Id));
        Assert.Equal([TipoMovimentoCarta.Spesa, TipoMovimentoCarta.Spesa, TipoMovimentoCarta.TrasferimentoEntrata, TipoMovimentoCarta.TrasferimentoEntrata],
            movimenti.Select(m => m.Tipo));
        Assert.Equal(-30m, movimenti[0].Importo);
        Assert.Equal("mensile", movimenti[2].Descrizione);

        Assert.Equal(2, persone.Count);
        Assert.Equal(anna, persone[0].Chi);
        Assert.Equal(100m, persone[0].Entrate);
        Assert.Equal(30m, persone[0].Uscite);
        Assert.Equal(70m, persone[0].Netto);
        Assert.Equal(luca, persone[1].Chi);
        Assert.Equal(50m, persone[1].Entrate);
        Assert.Equal(20m, persone[1].Uscite);
    }

    [Fact]
    public void Le_sezioni_non_stanno_in_elenco_ma_sotto_la_madre()
    {
        var m = Carta("Madre");
        var s = Carta("Vacanze", tipo: TipoCarta.Risparmio, madre: m);
        // Il nome dell'investimento viene prima: conta il tipo, non il nome.
        var i = Carta("Azioni", tipo: TipoCarta.Investimento, madre: m);

        var elenco = CalcoliCarte.Elenco(Spazio, Dati([m, i, s]));

        var voce = Assert.Single(elenco);
        Assert.Equal(m.Id, voce.Chiave);
        Assert.Equal([s.Id, i.Id], voce.Sezioni.Select(v => v.Chiave));
        Assert.All(voce.Sezioni, v => Assert.True(v.Sezione));
        Assert.False(voce.Sezione);
    }

    [Fact]
    public void Messo_da_parte_somma_le_sezioni_e_non_tocca_il_disponibile()
    {
        var m = Carta("Madre", iniziale: 1000);
        var s = Carta("Vacanze", tipo: TipoCarta.Risparmio, madre: m);
        var i = Carta("Azioni", tipo: TipoCarta.Investimento, madre: m);
        var dati = Dati([m, s, i], trasferimenti: [Trasferimento(m, s, 300, 9, 5), Trasferimento(m, i, 200, 9, 6)]);

        var voce = Assert.Single(CalcoliCarte.Elenco(Spazio, dati));

        Assert.Equal(500m, voce.Saldo);
        Assert.Equal(300m, voce.Salvadanai);
        Assert.Equal(200m, voce.Investimenti);
        Assert.Equal(500m, voce.MessoDaParte);
        Assert.Equal(0m, CalcoliSpese.PerMese(dati.Spese, 2026, 9).Totale);
    }

    [Fact]
    public void Le_sezioni_archiviate_restano_fuori_dal_messo_da_parte()
    {
        var m = Carta("Madre", iniziale: 1000);
        var s = Carta("Vacanze", tipo: TipoCarta.Risparmio, madre: m, archiviata: true);
        var dati = Dati([m, s], trasferimenti: [Trasferimento(m, s, 300, 9, 5)]);

        var senza = Assert.Single(CalcoliCarte.Elenco(Spazio, dati));
        var con = Assert.Single(CalcoliCarte.Elenco(Spazio, dati, conArchiviate: true));

        Assert.Empty(senza.Sezioni);
        Assert.Equal(0m, senza.MessoDaParte);
        Assert.Equal(s.Id, Assert.Single(con.Sezioni).Chiave);
        Assert.Equal(0m, con.Salvadanai);
        Assert.Equal(0m, con.MessoDaParte);
    }

    [Fact]
    public void Le_madri_sono_carte_di_pagamento_attive_senza_fondo()
    {
        var m = Carta("Madre");
        var altra = Carta("Altra");
        var esclusa = Carta("Esclusa");
        var archiviata = Carta("Vecchia", archiviata: true);
        var fondo = Fondo();
        var conFondo = Carta("Hype", fondo: fondo.Id);
        var s = Carta("Vacanze", tipo: TipoCarta.Risparmio, madre: m);
        var dati = Dati([m, altra, esclusa, archiviata, conFondo, s], regole: [fondo]);
        var elenco = CalcoliCarte.Elenco(Spazio, dati, conArchiviate: true);

        var madri = CalcoliCarte.Madri(CalcoliCarte.ConSezioni(elenco), esclusa.Id);

        Assert.Equal(new[] { altra.Id, m.Id }.Order(), madri.Select(v => v.Chiave).Order());
    }

    [Fact]
    public void Puo_diventare_sezione_solo_una_carta_di_pagamento_libera()
    {
        var libera = Carta("Libera");
        var principale = Carta("Principale", principale: true);
        var fondo = Fondo();
        var conFondo = Carta("Hype", fondo: fondo.Id);
        var madre = Carta("Madre");
        var sezione = Carta("Vacanze", tipo: TipoCarta.Risparmio, madre: madre);
        var conSpesa = Carta("Con spesa");
        var spese = new[] { Spesa(conSpesa, 10, 9, 5) };
        var dati = Dati([libera, principale, conFondo, madre, sezione, conSpesa], regole: [fondo], spese: spese);

        bool Puo(Card c) => CalcoliCarte.PuoDiventareSezione(c, dati);

        Assert.True(Puo(libera));
        Assert.False(Puo(principale));
        Assert.False(Puo(conFondo));
        Assert.False(Puo(madre));
        Assert.False(Puo(conSpesa));
        Assert.False(Puo(sezione));
    }

    [Fact]
    public void Una_carta_con_una_sezione_eliminata_non_diventa_sezione()
    {
        var madre = Carta("Madre");
        var sezioneEliminata = Carta("Sezione eliminata", tipo: TipoCarta.Risparmio, madre: madre, archiviata: true);
        sezioneEliminata.EliminataIl = Oggi;
        var dati = Dati([madre, sezioneEliminata]);

        Assert.False(CalcoliCarte.PuoDiventareSezione(madre, dati));
    }

    [Fact]
    public void Archiviabile_solo_senza_sezioni_attive()
    {
        var madre = Carta("Madre");
        var attiva = Carta("Attiva", tipo: TipoCarta.Risparmio, madre: madre);
        var madreArchiviata = Carta("Madre vecchia", archiviata: true);
        var sezioneVecchia = Carta("Sezione vecchia", tipo: TipoCarta.Risparmio, madre: madreArchiviata, archiviata: true);
        var altraMadre = Carta("Altra madre");
        var sezioneAltra = Carta("Sezione altra", tipo: TipoCarta.Investimento, madre: altraMadre, archiviata: true);

        var elenco = CalcoliCarte.Elenco(Spazio, Dati([madre, attiva, madreArchiviata, sezioneVecchia, altraMadre, sezioneAltra]), conArchiviate: true);

        Assert.NotNull(CalcoliCarte.MotivoArchiviazioneBloccata(madre.Id, elenco));
        Assert.Null(CalcoliCarte.MotivoArchiviazioneBloccata(altraMadre.Id, elenco));
        Assert.Null(CalcoliCarte.MotivoArchiviazioneBloccata(attiva.Id, elenco));
        Assert.NotNull(CalcoliCarte.MotivoArchiviazioneBloccata(sezioneVecchia.Id, elenco));
        Assert.Null(CalcoliCarte.MotivoArchiviazioneBloccata(sezioneAltra.Id, elenco));
    }

    [Fact]
    public void Pagata_con_non_offre_le_sezioni()
    {
        var m = Carta("Madre");
        var s = Carta("Vacanze", tipo: TipoCarta.Risparmio, madre: m);

        var opzioni = PagataCon.Opzioni(Spazio, [m, s], []);

        Assert.Equal(m.Id, Assert.Single(opzioni).Chiave);
    }

    [Fact]
    public void Rifiuto_delle_regole_delle_carte()
    {
        const string corpo = "{\"code\":\"23503\",\"details\":null,\"hint\":null,\"message\":\"la madre è archiviata\"}";
        Assert.True(CalcoliCarte.RifiutoDelleRegole(corpo));
        Assert.False(CalcoliCarte.RifiutoDelleRegole(null));
        Assert.False(CalcoliCarte.RifiutoDelleRegole(""));
        Assert.False(CalcoliCarte.RifiutoDelleRegole("   "));
        Assert.False(CalcoliCarte.RifiutoDelleRegole("non json"));
        Assert.False(CalcoliCarte.RifiutoDelleRegole("[]"));
        Assert.False(CalcoliCarte.RifiutoDelleRegole("{\"code\":23503}"));
        Assert.False(CalcoliCarte.RifiutoDelleRegole("{\"code\":\"23514\"}"));
        Assert.False(CalcoliCarte.RifiutoDelleRegole("{\"message\":\"23503\"}"));
    }

    [Fact]
    public void Allineamento_con_saldo_vero_piu_alto_entra_da_fuori()
    {
        var x = Carta(iniziale: 100);
        var dati = Dati([x], spese: [Spesa(x, 30, 9, 5)]);
        var data = new DateTime(2026, 9, 10);

        var differenza = CalcoliCarte.DifferenzaAllineamento(x.Id, dati, data, 80);
        var trasferimento = CalcoliCarte.TrasferimentoDiAllineamento(Spazio, x.Id, differenza, data, "  Allineamento ", null);

        Assert.Equal(10m, differenza);
        Assert.Null(trasferimento.FromCardId);
        Assert.Equal(x.Id, trasferimento.ToCardId);
        Assert.Equal(10m, trasferimento.Amount);
        Assert.Equal("Allineamento", trasferimento.Note);
        Assert.Equal(80m, CalcoliCarte.SaldoAFineDi(x.Id, Dati([x], [], [trasferimento], dati.Spese), data));
    }

    [Fact]
    public void Allineamento_con_saldo_vero_piu_basso_esce_verso_fuori()
    {
        var x = Carta(iniziale: 100);
        var dati = Dati([x], spese: [Spesa(x, 30, 9, 5)]);
        var data = new DateTime(2026, 9, 10);

        var differenza = CalcoliCarte.DifferenzaAllineamento(x.Id, dati, data, 50);
        var trasferimento = CalcoliCarte.TrasferimentoDiAllineamento(Spazio, x.Id, differenza, data, null, null);
        var dopo = Dati([x], [], [trasferimento], dati.Spese);

        Assert.Equal(-20m, differenza);
        Assert.Equal(x.Id, trasferimento.FromCardId);
        Assert.Null(trasferimento.ToCardId);
        Assert.Equal(20m, trasferimento.Amount);
        Assert.Null(trasferimento.Note);
        Assert.Equal(50m, CalcoliCarte.SaldoAFineDi(x.Id, dopo, data));
        Assert.Equal(50m, Assert.Single(CalcoliCarte.Elenco(Spazio, dopo)).Saldo);
    }

    [Fact]
    public void Allineamento_con_saldo_uguale_non_ha_differenza()
    {
        var x = Carta(iniziale: 100);
        var dati = Dati([x], spese: [Spesa(x, 30, 9, 5)]);
        var data = new DateTime(2026, 9, 10);

        var differenza = CalcoliCarte.DifferenzaAllineamento(x.Id, dati, data, 70);

        Assert.Equal(0m, differenza);
        Assert.Throws<ArgumentException>(() => CalcoliCarte.TrasferimentoDiAllineamento(Spazio, x.Id, differenza, data, null, null));
    }

    [Fact]
    public void Allineamento_a_una_data_passata_da_il_saldo_giusto_a_quella_data_e_lascia_le_altre_carte()
    {
        var a = Carta("A", iniziale: 100);
        var b = Carta("B", iniziale: 50);
        var spese = new[] { Spesa(a, 30, 9, 5), Spesa(a, 10, 9, 15) };
        var prima = Dati([a, b], spese: spese, trasferimenti: [Trasferimento(a, b, 5, 9, 12)]);
        var data = new DateTime(2026, 9, 10);

        var differenza = CalcoliCarte.DifferenzaAllineamento(a.Id, prima, data, 60);
        var trasferimento = CalcoliCarte.TrasferimentoDiAllineamento(Spazio, a.Id, differenza, data, null, null);
        var dopo = Dati([a, b], spese: spese, trasferimenti: [.. prima.Trasferimenti, trasferimento]);

        Assert.Equal(-10m, differenza);
        Assert.Equal(60m, CalcoliCarte.SaldoAFineDi(a.Id, dopo, data));
        Assert.Equal(70m, CalcoliCarte.SaldoAFineDi(a.Id, dopo, new DateTime(2026, 9, 9)));
        Assert.Equal(70m, CalcoliCarte.SaldoAFineDi(a.Id, prima, new DateTime(2026, 9, 9)));
        Assert.Equal(45m, CalcoliCarte.Elenco(Spazio, dopo).Single(v => v.Chiave == a.Id).Saldo);
        Assert.Equal(
            CalcoliCarte.Elenco(Spazio, prima).Single(v => v.Chiave == b.Id).Saldo,
            CalcoliCarte.Elenco(Spazio, dopo).Single(v => v.Chiave == b.Id).Saldo);
    }

    // Disponibile 100 sulla carta e 50 nel salvadanaio, al 10 settembre.
    private static (Card Madre, Card Salvadanaio, DatiCarte Dati) CentoDisponibiliECinquantaDaParte()
    {
        var madre = Carta("Madre", iniziale: 150);
        var salvadanaio = Carta("Vacanze", tipo: TipoCarta.Risparmio, madre: madre);
        return (madre, salvadanaio, Dati([madre, salvadanaio], trasferimenti: [Trasferimento(madre, salvadanaio, 50, 9, 5)]));
    }

    [Fact]
    public void Con_la_cifra_della_banca_che_comprende_i_salvadanai_non_c_e_niente_da_correggere()
    {
        var (madre, _, dati) = CentoDisponibiliECinquantaDaParte();

        Assert.Equal(0m, CalcoliCarte.DifferenzaAllineamento(madre.Id, dati, new DateTime(2026, 9, 10), 150, comprendeSezioni: true));
    }

    [Fact]
    public void Una_cifra_comprensiva_piu_bassa_toglie_solo_la_differenza_vera()
    {
        var (madre, _, dati) = CentoDisponibiliECinquantaDaParte();

        Assert.Equal(-20m, CalcoliCarte.DifferenzaAllineamento(madre.Id, dati, new DateTime(2026, 9, 10), 130, comprendeSezioni: true));
    }

    [Fact]
    public void Una_cifra_non_comprensiva_si_confronta_col_solo_disponibile()
    {
        var (madre, _, dati) = CentoDisponibiliECinquantaDaParte();

        Assert.Equal(30m, CalcoliCarte.DifferenzaAllineamento(madre.Id, dati, new DateTime(2026, 9, 10), 130, comprendeSezioni: false));
    }

    [Fact]
    public void NelleSezioni_conta_salvadanai_e_valore_degli_investimenti_a_quella_data()
    {
        var madre = Carta("Madre", iniziale: 1000);
        var salvadanaio = Carta("Vacanze", tipo: TipoCarta.Risparmio, madre: madre);
        var segnatoPrima = Carta("Azioni", tipo: TipoCarta.Investimento, madre: madre);
        segnatoPrima.Valore = 230m;
        segnatoPrima.ValoreAl = new DateTime(2026, 9, 10);
        var segnatoDopo = Carta("Obbligazioni", tipo: TipoCarta.Investimento, madre: madre);
        segnatoDopo.Valore = 180m;
        segnatoDopo.ValoreAl = new DateTime(2026, 9, 15);
        var dati = Dati([madre, salvadanaio, segnatoPrima, segnatoDopo], trasferimenti:
        [
            Trasferimento(madre, salvadanaio, 30, 9, 5), Trasferimento(madre, salvadanaio, 20, 9, 10), Trasferimento(madre, salvadanaio, 25, 9, 11),
            Trasferimento(madre, segnatoPrima, 200, 9, 5),
            Trasferimento(madre, segnatoDopo, 100, 9, 5), Trasferimento(madre, segnatoDopo, 40, 9, 15)
        ]);

        var nelle = CalcoliCarte.NelleSezioni(madre.Id, dati, new DateTime(2026, 9, 10));

        // Salvadanaio: 30 + 20, il giorno stesso compreso. Investimenti: 230 di valore più 100 di versato.
        Assert.Equal(((decimal?)50m, (decimal?)330m), nelle);
    }

    [Fact]
    public void InvestimentiDi_e_NelleSezioni_danno_lo_stesso_valore_quando_si_versa_dopo_il_valore_segnato()
    {
        var madre = Carta("Madre", iniziale: 1000);
        var titoli = Carta("Titoli", tipo: TipoCarta.Investimento, madre: madre);
        titoli.Valore = 230m;
        titoli.ValoreAl = new DateTime(2026, 9, 10);
        var dati = Dati([madre, titoli], trasferimenti: [Trasferimento(madre, titoli, 200, 9, 5), Trasferimento(madre, titoli, 40, 9, 12)]);

        var voce = Assert.Single(CalcoliCarte.Elenco(Spazio, dati));
        var totali = CalcoliCarte.InvestimentiDi(voce.Sezioni);

        // I 40 versati dopo il 10 non stanno nel valore segnato quel giorno: 230 + 40, contro 240 versati.
        Assert.Equal(270m, totali.Valore);
        Assert.Equal((decimal?)totali.Valore, CalcoliCarte.NelleSezioni(madre.Id, dati, new DateTime(2026, 9, 30)).Investimenti);
        Assert.Equal(30m, totali.Guadagno);
    }

    [Fact]
    public void NelleSezioni_ignora_archiviate_eliminate_e_altre_carte()
    {
        var madre = Carta("Madre");
        var salvadanaio = Carta("Vacanze", iniziale: 50, tipo: TipoCarta.Risparmio, madre: madre);
        var salvadanaioArchiviato = Carta("Vecchio", iniziale: 70, tipo: TipoCarta.Risparmio, madre: madre, archiviata: true);
        var salvadanaioEliminato = Carta("Tolto", iniziale: 80, tipo: TipoCarta.Risparmio, madre: madre);
        salvadanaioEliminato.EliminataIl = new DateTime(2026, 9, 2);
        var titoli = Carta("Titoli", iniziale: 40, tipo: TipoCarta.Investimento, madre: madre);
        var titoliArchiviati = Carta("Titoli vecchi", iniziale: 90, tipo: TipoCarta.Investimento, madre: madre, archiviata: true);
        var titoliEliminati = Carta("Titoli tolti", iniziale: 15, tipo: TipoCarta.Investimento, madre: madre);
        titoliEliminati.EliminataIl = new DateTime(2026, 9, 2);
        var altra = Carta("Altra");
        var salvadanaioAltrui = Carta("Ferie", iniziale: 10, tipo: TipoCarta.Risparmio, madre: altra);
        var sola = Carta("Sola", iniziale: 500);
        var dati = Dati([madre, salvadanaio, salvadanaioArchiviato, salvadanaioEliminato, titoli, titoliArchiviati, titoliEliminati,
            altra, salvadanaioAltrui, sola]);
        var data = new DateTime(2026, 9, 10);

        Assert.Equal(((decimal?)50m, (decimal?)40m), CalcoliCarte.NelleSezioni(madre.Id, dati, data));
        Assert.Equal(((decimal?)10m, (decimal?)null), CalcoliCarte.NelleSezioni(altra.Id, dati, data));
        Assert.Equal(((decimal?)null, (decimal?)null), CalcoliCarte.NelleSezioni(sola.Id, dati, data));
    }

    [Fact]
    public void Dopo_aver_allineato_il_salvadanaio_la_carta_toglie_il_saldo_nuovo()
    {
        var (madre, salvadanaio, dati) = CentoDisponibiliECinquantaDaParte();
        var data = new DateTime(2026, 9, 10);

        var trasferimento = CalcoliCarte.TrasferimentoDiAllineamento(Spazio, salvadanaio.Id,
            CalcoliCarte.DifferenzaAllineamento(salvadanaio.Id, dati, data, 60), data, null, null);
        var dopo = Dati([madre, salvadanaio], trasferimenti: [.. dati.Trasferimenti, trasferimento]);

        Assert.Equal(10m, trasferimento.Amount);
        Assert.Equal(0m, CalcoliCarte.DifferenzaAllineamento(madre.Id, dopo, data, 160, comprendeSezioni: true));
        Assert.Equal(-10m, CalcoliCarte.DifferenzaAllineamento(madre.Id, dopo, data, 150, comprendeSezioni: true));
    }

    [Fact]
    public void I_soldi_spostati_dopo_il_valore_segnato_non_diventano_un_movimento_finto()
    {
        // Disponibile al 12 settembre: 1000 iniziali, meno 900 versati, più 400 tornati = 500. Investimenti: 1000 meno 400 = 600.
        var madre = Carta("Madre", iniziale: 1000);
        var titoli = Carta("Titoli", tipo: TipoCarta.Investimento, madre: madre);
        titoli.Valore = 1000m;
        titoli.ValoreAl = new DateTime(2026, 9, 5);
        var dati = Dati([madre, titoli], trasferimenti: [Trasferimento(madre, titoli, 900, 9, 2), Trasferimento(titoli, madre, 400, 9, 10)]);
        var data = new DateTime(2026, 9, 12);

        Assert.Equal((decimal?)600m, CalcoliCarte.NelleSezioni(madre.Id, dati, data).Investimenti);
        Assert.Equal(0m, CalcoliCarte.DifferenzaAllineamento(madre.Id, dati, data, 1100, comprendeSezioni: true));
        Assert.Equal((decimal?)1000m, CalcoliCarte.NelleSezioni(madre.Id, dati, new DateTime(2026, 9, 7)).Investimenti);

        // Un movimento del giorno del valore è già dentro il valore segnato; uno successivo verso i titoli lo alza.
        var stessoGiorno = Dati([madre, titoli], trasferimenti: [.. dati.Trasferimenti, Trasferimento(madre, titoli, 50, 9, 5)]);
        var versatiDopo = Dati([madre, titoli], trasferimenti: [.. dati.Trasferimenti, Trasferimento(madre, titoli, 100, 9, 11)]);

        Assert.Equal((decimal?)600m, CalcoliCarte.NelleSezioni(madre.Id, stessoGiorno, data).Investimenti);
        Assert.Equal((decimal?)700m, CalcoliCarte.NelleSezioni(madre.Id, versatiDopo, data).Investimenti);
    }

    [Fact]
    public void Allineamento_bloccato_su_carta_fondo_archiviata_o_prima_del_saldo_iniziale()
    {
        var conFondo = Carta(fondo: Fondo().Id);
        var archiviata = Carta(archiviata: true);
        var normale = Carta(giornoIniziale: 10);

        Assert.NotNull(CalcoliCarte.MotivoAllineamentoBloccato(conFondo, new DateTime(2026, 9, 20)));
        Assert.NotNull(CalcoliCarte.MotivoAllineamentoBloccato(archiviata, new DateTime(2026, 9, 20)));
        Assert.NotNull(CalcoliCarte.MotivoAllineamentoBloccato(normale, new DateTime(2026, 9, 9)));
        Assert.Null(CalcoliCarte.MotivoAllineamentoBloccato(normale, new DateTime(2026, 9, 10)));
        Assert.Null(CalcoliCarte.MotivoAllineamentoBloccato(normale, new DateTime(2026, 9, 20)));
    }

    [Fact]
    public void Il_totale_non_si_confronta_prima_del_saldo_iniziale_di_una_sezione()
    {
        var madre = Carta("Madre");
        var prima = new DateTime(2026, 9, 10);

        Card Salvadanaio(decimal iniziale = 50, bool archiviata = false) =>
            Carta("Vacanze", iniziale: iniziale, giornoIniziale: 15, archiviata: archiviata, tipo: TipoCarta.Risparmio, madre: madre);
        string? Motivo(Card salvadanaio, DateTime giorno) =>
            CalcoliCarte.MotivoTotaleBloccato(madre.Id, Dati([madre, salvadanaio]), giorno);

        var attivo = Salvadanaio();
        var motivo = Motivo(attivo, prima);
        Assert.NotNull(motivo);
        Assert.Contains("Vacanze", motivo);
        Assert.Contains("15", motivo);
        Assert.Null(Motivo(attivo, new DateTime(2026, 9, 15)));

        // Con saldo iniziale 0 non c'è niente da togliere.
        Assert.Null(Motivo(Salvadanaio(iniziale: 0), prima));
        Assert.Null(Motivo(Salvadanaio(archiviata: true), prima));

        var eliminato = Salvadanaio();
        eliminato.EliminataIl = new DateTime(2026, 9, 2);
        Assert.Null(Motivo(eliminato, prima));
    }

    [Fact]
    public void Saldo_vero_accetta_il_meno_e_lo_zero()
    {
        Assert.True(CalcoliCarte.ProvaSaldo("\u221212,50", out var conMenoVero));
        Assert.Equal(-12.50m, conMenoVero);
        Assert.True(CalcoliCarte.ProvaSaldo("-12,50", out var conTrattino));
        Assert.Equal(-12.50m, conTrattino);
        Assert.True(CalcoliCarte.ProvaSaldo("0", out var zero));
        Assert.Equal(0m, zero);
        Assert.True(CalcoliCarte.ProvaSaldo("0,00", out var zeroDecimali));
        Assert.Equal(0m, zeroDecimali);

        foreach (var testo in new[] { "", "--3", "-+3", "abc", "1,234" })
        {
            Assert.False(CalcoliCarte.ProvaSaldo(testo, out var saldo));
            Assert.Equal(0m, saldo);
        }
    }

    // Le migliaia all'italiana valgono anche per il saldo, col meno davanti: stessa regola di
    // Denaro.Prova (punto delle migliaia solo con la virgola decimale e gruppi regolari).
    [Fact]
    public void Saldo_vero_accetta_le_migliaia_con_la_virgola()
    {
        Assert.True(CalcoliCarte.ProvaSaldo("1.234,5", out var positivo));
        Assert.Equal(1234.5m, positivo);
        Assert.True(CalcoliCarte.ProvaSaldo("-1.234,56", out var negativo));
        Assert.Equal(-1234.56m, negativo);
    }

    // Il confronto è sul giorno, non sull'istante: la carta tiene il conto dal giorno del saldo
    // iniziale compreso, a qualunque ora. Il saldo calcolato deve seguire la stessa regola,
    // altrimenti la pagina direbbe una cosa e il saldo ne farebbe un'altra.
    [Fact]
    public void Il_giorno_del_saldo_iniziale_non_e_prima()
    {
        var carta = Carta(iniziale: 100, giornoIniziale: 10);

        Assert.True(CalcoliCarte.PrimaDelSaldoIniziale(carta, new DateTime(2026, 9, 9)));
        Assert.False(CalcoliCarte.PrimaDelSaldoIniziale(carta, new DateTime(2026, 9, 10)));
        Assert.False(CalcoliCarte.PrimaDelSaldoIniziale(carta, new DateTime(2026, 9, 10, 18, 30, 0)));
        Assert.False(CalcoliCarte.PrimaDelSaldoIniziale(carta, new DateTime(2026, 9, 11)));

        var delGiornoPrima = Spesa(carta, 30, 9, 9);
        var delGiornoStesso = Spesa(carta, 20, 9, 10);
        Assert.Equal(100m, Assert.Single(CalcoliCarte.Elenco(Spazio, Dati([carta], spese: [delGiornoPrima]))).Saldo);
        Assert.Equal(80m, Assert.Single(CalcoliCarte.Elenco(Spazio, Dati([carta], spese: [delGiornoStesso]))).Saldo);
    }

    [Fact]
    public void Saldo_vero_rifiuta_un_doppio_segno_con_spazio()
    {
        foreach (var testo in new[] { "- -3", "- +3", "\u2212 \u22123" })
        {
            Assert.False(CalcoliCarte.ProvaSaldo(testo, out var saldo));
            Assert.Equal(0m, saldo);
        }
    }

    [Theory]
    [InlineData("1.10", "0.90")]
    [InlineData("2.00", "0")]
    [InlineData("0.01", "0.99")]
    [InlineData("12.99", "0.01")]
    public void Spiccioli_e_quanto_manca_all_euro_superiore(string importo, string atteso)
        => Assert.Equal(decimal.Parse(atteso, CultureInfo.InvariantCulture), CalcoliCarte.Spiccioli(decimal.Parse(importo, CultureInfo.InvariantCulture)));

    [Theory]
    [InlineData("12.345")]
    [InlineData("0")]
    [InlineData("-1.50")]
    public void Spiccioli_rifiuta_un_importo_nullo_negativo_o_con_tre_decimali(string importo)
        => Assert.Throws<ArgumentOutOfRangeException>(() => CalcoliCarte.Spiccioli(decimal.Parse(importo, CultureInfo.InvariantCulture)));

    private static (Card Madre, Card Sezione) CartaConSezione(string tipo = TipoCarta.Investimento)
    {
        var madre = Carta("Mediolanum");
        var sezione = Carta("Investimenti", tipo: tipo, madre: madre);
        madre.SpiccioliVerso = sezione.Id;
        return (madre, sezione);
    }

    [Fact]
    public void DomandaSpiccioli_senza_impostazione_non_chiede_niente()
    {
        var madre = Carta();
        var sezione = Carta("Investimenti", tipo: TipoCarta.Investimento, madre: madre);

        Assert.Null(CalcoliCarte.DomandaSpiccioli(madre.Id, [madre, sezione], 1.10m));
    }

    [Fact]
    public void DomandaSpiccioli_con_sezione_valida_porta_sezione_e_importo()
    {
        var (madre, sezione) = CartaConSezione();

        var domanda = CalcoliCarte.DomandaSpiccioli(madre.Id, [madre, sezione], 1.10m);

        Assert.NotNull(domanda);
        Assert.Same(sezione, domanda.Value.Sezione);
        Assert.Equal(0.90m, domanda.Value.Importo);
    }

    [Fact]
    public void DomandaSpiccioli_con_importo_tondo_non_chiede_niente()
    {
        var (madre, sezione) = CartaConSezione();

        Assert.Null(CalcoliCarte.DomandaSpiccioli(madre.Id, [madre, sezione], 2.00m));
    }

    [Fact]
    public void DomandaSpiccioli_con_sezione_archiviata_non_chiede_niente()
    {
        var (madre, sezione) = CartaConSezione();
        sezione.Archived = true;

        Assert.Null(CalcoliCarte.DomandaSpiccioli(madre.Id, [madre, sezione], 1.10m));
    }

    [Fact]
    public void DomandaSpiccioli_con_sezione_di_un_altra_carta_non_chiede_niente()
    {
        var madre = Carta("Mediolanum");
        var altra = Carta("Altra");
        var sezione = Carta("Investimenti", tipo: TipoCarta.Investimento, madre: altra);
        madre.SpiccioliVerso = sezione.Id;

        Assert.Null(CalcoliCarte.DomandaSpiccioli(madre.Id, [madre, altra, sezione], 1.10m));
    }

    [Fact]
    public void DomandaSpiccioli_con_carta_archiviata_non_chiede_niente()
    {
        var (madre, sezione) = CartaConSezione();
        madre.Archived = true;

        Assert.Null(CalcoliCarte.DomandaSpiccioli(madre.Id, [madre, sezione], 1.10m));
    }

    [Fact]
    public void DomandaSpiccioli_con_carta_che_non_e_fra_le_carte_non_chiede_niente()
    {
        var (madre, sezione) = CartaConSezione();

        Assert.Null(CalcoliCarte.DomandaSpiccioli(Guid.NewGuid(), [madre, sezione], 1.10m));
    }

    [Fact]
    public void DomandaSpiccioli_con_importo_a_tre_decimali_non_lancia_e_non_chiede()
    {
        var (madre, sezione) = CartaConSezione();

        Assert.Null(CalcoliCarte.DomandaSpiccioli(madre.Id, [madre, sezione], 12.345m));
        Assert.Null(CalcoliCarte.DomandaSpiccioli(madre.Id, [madre, sezione], 0m));
    }

    [Fact]
    public void Guadagno_positivo_in_euro_e_percentuale()
    {
        var (euro, percentuale) = CalcoliCarte.Guadagno(1000m, 1123.45m);

        Assert.Equal(123.45m, euro);
        Assert.Equal(12.3m, percentuale);
    }

    [Fact]
    public void Guadagno_negativo()
    {
        var (euro, percentuale) = CalcoliCarte.Guadagno(1000m, 900m);

        Assert.Equal(-100m, euro);
        Assert.Equal(-10.0m, percentuale);
    }

    [Fact]
    public void Guadagno_zero()
    {
        var (euro, percentuale) = CalcoliCarte.Guadagno(1000m, 1000m);

        Assert.Equal(0m, euro);
        Assert.Equal(0m, percentuale);
    }

    [Fact]
    public void Guadagno_con_versato_zero_non_divide()
    {
        var (euro, percentuale) = CalcoliCarte.Guadagno(0m, 50m);
        Assert.Equal(50m, euro);
        Assert.Null(percentuale);

        Assert.Null(CalcoliCarte.Guadagno(-100m, 50m).Percentuale);
    }

    [Fact]
    public void InvestimentiDi_con_un_titolo_senza_valore_conta_il_versato()
    {
        var madre = Carta("Mediolanum");
        var conValore = Carta("Azioni", tipo: TipoCarta.Investimento, madre: madre);
        conValore.Valore = 1200m;
        var senzaValore = Carta("Obbligazioni", tipo: TipoCarta.Investimento, madre: madre);
        var salvadanaio = Carta("Vacanze", tipo: TipoCarta.Risparmio, madre: madre);
        var archiviato = Carta("Vecchio", tipo: TipoCarta.Investimento, madre: madre, archiviata: true);
        archiviato.Valore = 9999m;

        var totali = CalcoliCarte.InvestimentiDi([
            new VoceCarta(conValore, null, 1000m) { ValoreOggi = 1200m }, new VoceCarta(senzaValore, null, 500m),
            new VoceCarta(salvadanaio, null, 300m), new VoceCarta(archiviato, null, 700m)]);

        Assert.Equal(1500m, totali.Versato);
        Assert.Equal(1700m, totali.Valore);
        Assert.Equal(200m, totali.Guadagno);
        Assert.Equal(13.3m, totali.Percentuale);
        Assert.Equal(1, totali.SenzaValore);
    }

    [Fact]
    public void GiorniDallUltimoAllineamento_a_29_giorni_non_serve_il_promemoria()
    {
        var carta = Carta();
        carta.AllineataIl = Oggi.AddDays(-29);

        var giorni = CalcoliCarte.GiorniDallUltimoAllineamento([carta], Spazio, Oggi);

        Assert.Equal(29, giorni);
        Assert.False(CalcoliCarte.ServePromemoria(giorni));
    }

    [Fact]
    public void GiorniDallUltimoAllineamento_a_30_giorni_serve_il_promemoria()
    {
        var carta = Carta();
        carta.AllineataIl = Oggi.AddDays(-30);

        var giorni = CalcoliCarte.GiorniDallUltimoAllineamento([carta], Spazio, Oggi);

        Assert.Equal(30, giorni);
        Assert.True(CalcoliCarte.ServePromemoria(giorni));
    }

    [Fact]
    public void GiorniDallUltimoAllineamento_senza_allineamenti_e_null_e_nessun_promemoria()
    {
        var giorni = CalcoliCarte.GiorniDallUltimoAllineamento([Carta()], Spazio, Oggi);

        Assert.Null(giorni);
        Assert.False(CalcoliCarte.ServePromemoria(giorni));
    }

    [Fact]
    public void GiorniDallUltimoAllineamento_prende_il_piu_recente_dello_spazio()
    {
        var vecchia = Carta("Vecchia");
        vecchia.AllineataIl = Oggi.AddDays(-40);
        var recente = Carta("Recente");
        recente.AllineataIl = Oggi.AddDays(-12);
        var altroSpazio = Carta("Altro", spazio: AltroSpazio);
        altroSpazio.AllineataIl = Oggi.AddDays(-1);

        Assert.Equal(12, CalcoliCarte.GiorniDallUltimoAllineamento([vecchia, recente, altroSpazio], Spazio, Oggi));
    }

    [Fact]
    public void GiorniDallUltimoAllineamento_non_conta_le_archiviate()
    {
        var attiva = Carta("Attiva");
        attiva.AllineataIl = Oggi.AddDays(-40);
        var archiviata = Carta("Archiviata", archiviata: true);
        archiviata.AllineataIl = Oggi.AddDays(-12);

        Assert.Equal(40, CalcoliCarte.GiorniDallUltimoAllineamento([attiva, archiviata], Spazio, Oggi));
        Assert.Null(CalcoliCarte.GiorniDallUltimoAllineamento([archiviata], Spazio, Oggi));
    }

    [Fact]
    public void PassiAllineamento_sezioni_poi_carta_senza_fondi_ne_archiviate()
    {
        var madre = Carta("Madre", principale: true);
        var salvadanaio = Carta("Salvadanaio", tipo: TipoCarta.Risparmio, madre: madre);
        var titoli = Carta("Titoli", tipo: TipoCarta.Investimento, madre: madre);
        var vecchio = Carta("Vecchio", tipo: TipoCarta.Investimento, madre: madre, archiviata: true);
        var seconda = Carta("Seconda");
        var ferie = Carta("Ferie", tipo: TipoCarta.Risparmio, madre: seconda);
        var fondoCollegato = Fondo(descrizione: "Buoni pasto");
        var conFondo = Carta("Con fondo", fondo: fondoCollegato.Id);
        var archiviata = Carta("Archiviata", archiviata: true);
        var elenco = CalcoliCarte.Elenco(Spazio,
            Dati([madre, salvadanaio, titoli, vecchio, seconda, ferie, conFondo, archiviata], [fondoCollegato, Fondo(descrizione: "Satispay")]),
            conArchiviate: true);

        var passi = CalcoliCarte.PassiAllineamento(elenco);

        Assert.Equal(
            [("Salvadanaio", TipoCarta.Risparmio), ("Titoli", TipoCarta.Investimento), ("Madre", TipoCarta.Pagamento),
                ("Ferie", TipoCarta.Risparmio), ("Seconda", TipoCarta.Pagamento)],
            passi.Select(v => (v.Nome, v.Carta!.Kind)).ToArray());
    }

    [Fact]
    public void ProvaValore_accetta_zero_e_rifiuta_negativi()
    {
        Assert.True(CalcoliCarte.ProvaValore("1234,50", out var valore));
        Assert.Equal(1234.50m, valore);
        Assert.True(CalcoliCarte.ProvaValore("0", out var zero));
        Assert.Equal(0m, zero);

        foreach (var testo in new[] { "-12,50", "\u221212,50", "", "abc", "1,234" })
        {
            Assert.False(CalcoliCarte.ProvaValore(testo, out var rifiutato));
            Assert.Equal(0m, rifiutato);
        }
    }

    [Fact]
    public void TestoPercentuale_segno_vero_e_virgola()
    {
        Assert.Equal("+12,3%", CalcoliCarte.TestoPercentuale(12.3m));
        Assert.Equal("\u22124,0%", CalcoliCarte.TestoPercentuale(-4.0m));
        Assert.Equal("0,0%", CalcoliCarte.TestoPercentuale(0m));
    }

    [Fact]
    public void ClasseGuadagno_verde_rossa_o_zero()
    {
        Assert.Equal("verde", CalcoliCarte.ClasseGuadagno(10m));
        Assert.Equal("rimasto neg", CalcoliCarte.ClasseGuadagno(-10m));
        Assert.Equal("rimasto zero", CalcoliCarte.ClasseGuadagno(0m));
    }

    [Fact]
    public void Una_carta_archiviata_senza_movimenti_si_cancella()
    {
        var sola = Carta("Sola", archiviata: true);
        var madre = Carta("Madre", archiviata: true);
        var sezioneVuota = Carta("Sezione vuota", tipo: TipoCarta.Risparmio, madre: madre, archiviata: true);
        var altra = Carta("Altra");

        Assert.Equal(EsitoEliminazione.Cancellata, CalcoliCarte.Eliminazione(sola.Id, Dati([sola])));
        Assert.Equal(EsitoEliminazione.Cancellata, CalcoliCarte.Eliminazione(madre.Id, Dati([madre, sezioneVuota])));
        Assert.Equal(EsitoEliminazione.Cancellata,
            CalcoliCarte.Eliminazione(sola.Id, Dati([sola, altra], spese: [Spesa(altra, 20, 9, 5)], trasferimenti: [Trasferimento(null, altra, 50, 9, 2)])));
    }

    [Fact]
    public void Una_carta_archiviata_con_movimenti_si_nasconde()
    {
        var conSpesa = Carta("Con spesa", archiviata: true);
        Assert.Equal(EsitoEliminazione.Nascosta,
            CalcoliCarte.Eliminazione(conSpesa.Id, Dati([conSpesa], spese: [Spesa(conSpesa, 10, 9, 5)])));

        var altra = Carta("Altra");
        var inArrivo = Carta("In arrivo", archiviata: true);
        Assert.Equal(EsitoEliminazione.Nascosta,
            CalcoliCarte.Eliminazione(inArrivo.Id, Dati([inArrivo, altra], trasferimenti: [Trasferimento(altra, inArrivo, 10, 9, 5)])));

        var inUscita = Carta("In uscita", archiviata: true);
        Assert.Equal(EsitoEliminazione.Nascosta,
            CalcoliCarte.Eliminazione(inUscita.Id, Dati([inUscita, altra], trasferimenti: [Trasferimento(inUscita, altra, 10, 9, 5)])));

        var conPassaggio = Carta("Con passaggio", archiviata: true);
        var regola = new CardTransferRule { Id = Guid.NewGuid(), SpaceId = Spazio, FromCardId = altra.Id, ToCardId = conPassaggio.Id };
        Assert.Equal(EsitoEliminazione.Nascosta,
            CalcoliCarte.Eliminazione(conPassaggio.Id, Dati([conPassaggio, altra]) with { Passaggi = [regola] }));

        var madreConSezione = Carta("Madre con sezione", archiviata: true);
        var sezioneConTrasferimento = Carta("Sezione", tipo: TipoCarta.Risparmio, madre: madreConSezione, archiviata: true);
        Assert.Equal(EsitoEliminazione.Nascosta,
            CalcoliCarte.Eliminazione(madreConSezione.Id,
                Dati([madreConSezione, sezioneConTrasferimento, altra], trasferimenti: [Trasferimento(altra, sezioneConTrasferimento, 10, 9, 5)])));
    }

    [Fact]
    public void Una_sezione_eliminata_senza_movimenti_non_impedisce_la_cancellazione()
    {
        var madre = Carta("Madre con eliminata", archiviata: true);
        var sezioneEliminata = Carta("Sezione eliminata", tipo: TipoCarta.Risparmio, madre: madre, archiviata: true);
        sezioneEliminata.EliminataIl = Oggi;

        Assert.Equal(EsitoEliminazione.Cancellata, CalcoliCarte.Eliminazione(madre.Id, Dati([madre, sezioneEliminata])));
    }

    [Fact]
    public void Una_carta_attiva_o_gia_eliminata_non_si_elimina()
    {
        var attiva = Carta("Attiva");
        var eliminata = Carta("Eliminata", archiviata: true);
        eliminata.EliminataIl = Oggi;
        var dati = Dati([attiva, eliminata]);

        Assert.Null(CalcoliCarte.Eliminazione(attiva.Id, dati));
        Assert.Null(CalcoliCarte.Eliminazione(eliminata.Id, dati));
        Assert.Null(CalcoliCarte.Eliminazione(Guid.NewGuid(), dati));
    }

    [Fact]
    public void Una_carta_eliminata_sparisce_e_i_saldi_delle_altre_non_cambiano()
    {
        var conto = Carta("Conto", iniziale: 100);
        var vecchia = Carta("Vecchia", archiviata: true);
        var sezione = Carta("Sezione", tipo: TipoCarta.Risparmio, madre: conto, archiviata: true);
        var dati = Dati([conto, vecchia, sezione], trasferimenti: [Trasferimento(conto, vecchia, 30, 9, 5), Trasferimento(conto, sezione, 10, 9, 6)]);

        Assert.Equal(60m, Assert.Single(CalcoliCarte.Elenco(Spazio, dati)).Saldo);

        vecchia.EliminataIl = Oggi;
        sezione.EliminataIl = Oggi;
        var voce = Assert.Single(CalcoliCarte.Elenco(Spazio, dati, conArchiviate: true));

        Assert.Equal(conto.Id, voce.Chiave);
        Assert.Empty(voce.Sezioni);
        Assert.Equal(60m, voce.Saldo);
    }

    [Fact]
    public void Il_fondo_di_una_carta_archiviata_non_e_in_vista()
    {
        var fondoArchiviato = Fondo(descrizione: "Archiviato");
        var fondoAttivo = Fondo(descrizione: "Attivo");
        var fondoSenzaCarta = Fondo(descrizione: "Senza carta");
        var carte = new[] { Carta("Vecchia", fondo: fondoArchiviato.Id, archiviata: true), Carta("Attiva", fondo: fondoAttivo.Id) };

        Assert.False(CalcoliCarte.FondoInVista(fondoArchiviato.Id, carte));
        Assert.True(CalcoliCarte.FondoInVista(fondoAttivo.Id, carte));
        Assert.True(CalcoliCarte.FondoInVista(fondoSenzaCarta.Id, carte));
    }

    private static VoceCarta Voce(Card carta) => new(carta, null, 0m);

    private static string AvvisoUna(string nome, DateTime inizio)
        => $"È prima dell'inizio di «{nome}» ({Testi.DataSola(inizio)}): il suo saldo non cambia, perché quello iniziale comprende già tutto ciò che è successo prima.";

    [Fact]
    public void Avviso_prima_dell_inizio_dice_quale_saldo_non_cambia()
    {
        var a = Carta("A", giornoIniziale: 10);
        var b = Carta("B", giornoIniziale: 12);
        var presto = Carta("Presto", giornoIniziale: 2);
        var data = new DateTime(2026, 9, 5);

        Assert.Equal(AvvisoUna("A", a.OpeningBalanceOn), CalcoliCarte.AvvisoPrimaDellInizio(Voce(a), Voce(presto), data));
        Assert.Equal(AvvisoUna("B", b.OpeningBalanceOn), CalcoliCarte.AvvisoPrimaDellInizio(Voce(presto), Voce(b), data));
        Assert.Equal(AvvisoUna("B", b.OpeningBalanceOn), CalcoliCarte.AvvisoPrimaDellInizio(null, Voce(b), data));
        Assert.Equal(
            $"È prima dell'inizio di «A» ({Testi.DataSola(a.OpeningBalanceOn)}) e di «B» ({Testi.DataSola(b.OpeningBalanceOn)}): i loro saldi non cambiano, perché quelli iniziali comprendono già tutto ciò che è successo prima.",
            CalcoliCarte.AvvisoPrimaDellInizio(Voce(a), Voce(b), data));
        Assert.Null(CalcoliCarte.AvvisoPrimaDellInizio(Voce(presto), Voce(presto), data));
        Assert.Null(CalcoliCarte.AvvisoPrimaDellInizio(null, null, data));
        Assert.Null(CalcoliCarte.AvvisoPrimaDellInizio(Voce(a), null, a.OpeningBalanceOn));
    }

    [Fact]
    public void Avviso_prima_dell_inizio_non_riguarda_una_carta_con_fondo()
    {
        var fondo = Fondo();
        var conFondo = new VoceCarta(Carta("Satispay", giornoIniziale: 10, fondo: fondo.Id), fondo, 0m);
        var soloFondo = new VoceCarta(null, fondo, 0m);
        var normale = Carta("A", giornoIniziale: 10);
        var data = new DateTime(2026, 9, 5);

        Assert.Null(CalcoliCarte.AvvisoPrimaDellInizio(conFondo, soloFondo, data));
        Assert.Equal(AvvisoUna("A", normale.OpeningBalanceOn), CalcoliCarte.AvvisoPrimaDellInizio(conFondo, Voce(normale), data));
    }

    [Fact]
    public void Avviso_valore_piu_vecchio_dice_quale_valore_si_perde()
    {
        var titolo = Carta("Azioni", tipo: TipoCarta.Investimento);
        titolo.Valore = 1200.50m;
        titolo.ValoreAl = new DateTime(2026, 9, 15);

        Assert.Equal(
            $"È una data più vecchia dell'ultimo valore segnato: se salvi, questo prende il posto di {Denaro.Testo(1200.50m)} € al {Testi.DataSola(titolo.ValoreAl.Value)}.",
            CalcoliCarte.AvvisoValorePiuVecchio(titolo, new DateTime(2026, 9, 10)));
        Assert.Null(CalcoliCarte.AvvisoValorePiuVecchio(titolo, new DateTime(2026, 9, 15, 18, 0, 0)));
        Assert.Null(CalcoliCarte.AvvisoValorePiuVecchio(titolo, new DateTime(2026, 9, 16)));

        var mai = Carta("Mai segnato", tipo: TipoCarta.Investimento);
        Assert.Null(CalcoliCarte.AvvisoValorePiuVecchio(mai, new DateTime(2026, 9, 10)));
        mai.Valore = 100m;
        Assert.Null(CalcoliCarte.AvvisoValorePiuVecchio(mai, new DateTime(2026, 9, 10)));
        mai.Valore = null;
        mai.ValoreAl = new DateTime(2026, 9, 15);
        Assert.Null(CalcoliCarte.AvvisoValorePiuVecchio(mai, new DateTime(2026, 9, 10)));
    }

    private static Card CartaDi(Guid? autore, string nome, bool archiviata = false, bool eliminata = false)
    {
        var carta = Carta(nome, archiviata: archiviata);
        carta.CreatedBy = autore;
        carta.EliminataIl = eliminata ? new DateTime(2026, 9, 10) : null;
        return carta;
    }

    [Fact]
    public void Nome_gia_usato_a_parte_maiuscole_e_spazi()
    {
        var autore = Guid.NewGuid();
        var esistente = CartaDi(autore, "Conto casa");

        Assert.NotNull(CalcoliCarte.CartaColNome("Conto casa", autore, null, [esistente]));
        Assert.NotNull(CalcoliCarte.CartaColNome("  conto   CASA ", autore, null, [esistente]));
        Assert.Null(CalcoliCarte.CartaColNome("Conto cassa", autore, null, [esistente]));

        var papa = CartaDi(autore, "Papà");
        Assert.NotNull(CalcoliCarte.CartaColNome("papà", autore, null, [papa]));
        Assert.Null(CalcoliCarte.CartaColNome("Papa", autore, null, [papa]));

        Assert.Null(CalcoliCarte.CartaColNome("Conto casa", autore, null, [CartaDi(autore, "Conto casa", archiviata: true)]));
        Assert.Null(CalcoliCarte.CartaColNome("Conto casa", autore, null, [CartaDi(autore, "Conto casa", eliminata: true)]));
        Assert.Null(CalcoliCarte.CartaColNome("Conto casa", autore, null, [CartaDi(Guid.NewGuid(), "Conto casa")]));
        Assert.Null(CalcoliCarte.CartaColNome("Conto casa", autore, esistente.Id, [esistente]));
        Assert.Null(CalcoliCarte.CartaColNome("Conto casa", null, null, [CartaDi(null, "Conto casa")]));

        var madre = Carta("Madre");
        var sezione = CartaDi(autore, "Vacanze");
        sezione.Kind = TipoCarta.Risparmio;
        sezione.ParentId = madre.Id;
        Assert.NotNull(CalcoliCarte.CartaColNome("vacanze", autore, null, [madre, sezione]));
    }

    private const string FraseNomeInUso = "C'è già una carta attiva con questo nome: cambiale nome qui sopra e premi «Salva», poi rimettila in uso.";

    private static IReadOnlyList<VoceCarta> ElencoConArchiviate(params Card[] carte)
        => CalcoliCarte.Elenco(Spazio, Dati(carte), conArchiviate: true);

    // Riattivare una carta il cui nome lo ha già una attiva dello stesso autore lo duplicherebbe: lo
    // stesso controllo del nome che vale in creazione deve fermare anche la riattivazione.
    [Fact]
    public void Una_carta_archiviata_col_nome_di_una_attiva_non_si_riattiva()
    {
        var autore = Guid.NewGuid();
        var archiviata = CartaDi(autore, "Conto casa", archiviata: true);
        var attiva = CartaDi(autore, "conto  CASA");

        var elenco = ElencoConArchiviate(archiviata, attiva);
        Assert.Equal(FraseNomeInUso, CalcoliCarte.MotivoArchiviazioneBloccata(archiviata.Id, elenco));
        Assert.Null(CalcoliCarte.MotivoArchiviazioneBloccata(attiva.Id, elenco));

        archiviata.Name = "Conto vecchio";
        Assert.Null(CalcoliCarte.MotivoArchiviazioneBloccata(archiviata.Id, ElencoConArchiviate(archiviata, attiva)));

        var altroAutore = CartaDi(Guid.NewGuid(), "Conto casa");
        var altraArchiviata = CartaDi(autore, "Conto casa", archiviata: true);
        var daRiattivare = CartaDi(autore, "Conto casa", archiviata: true);
        Assert.Null(CalcoliCarte.MotivoArchiviazioneBloccata(daRiattivare.Id, ElencoConArchiviate(daRiattivare, altroAutore)));
        Assert.Null(CalcoliCarte.MotivoArchiviazioneBloccata(daRiattivare.Id, ElencoConArchiviate(daRiattivare, altraArchiviata)));
    }

    [Theory]
    [InlineData(TipoCarta.Risparmio, "salvadanaio")]
    [InlineData(TipoCarta.Investimento, "investimento")]
    public void Una_carta_archiviata_col_nome_di_un_salvadanaio_o_di_un_investimento_nomina_il_tipo(string tipo, string parola)
    {
        var autore = Guid.NewGuid();
        var madre = Carta("Madre");
        var sezione = CartaDi(autore, "Vacanze");
        sezione.Kind = tipo;
        sezione.ParentId = madre.Id;
        var cartaArchiviata = CartaDi(autore, "vacanze", archiviata: true);

        Assert.Equal(
            $"C'è già un {parola} attivo con questo nome: cambiale nome qui sopra e premi «Salva», poi rimettila in uso.",
            CalcoliCarte.MotivoArchiviazioneBloccata(cartaArchiviata.Id, ElencoConArchiviate(madre, sezione, cartaArchiviata)));
    }

    [Theory]
    [InlineData(TipoCarta.Risparmio, "salvadanaio")]
    [InlineData(TipoCarta.Investimento, "investimento")]
    public void Anche_un_salvadanaio_o_un_investimento_non_si_riattiva_col_nome_di_una_carta_attiva(string tipo, string parola)
    {
        var autore = Guid.NewGuid();
        Card Sezione(string nome, Card genitore, bool archiviata = false)
        {
            var sezione = CartaDi(autore, nome, archiviata);
            sezione.Kind = tipo;
            sezione.ParentId = genitore.Id;
            return sezione;
        }

        var madre = Carta("Madre");
        var altraMadre = Carta("Altra madre");
        var vecchia = Sezione("Vacanze", madre, archiviata: true);
        var stessaMadre = Sezione("vacanze", madre);
        var altraSezione = Sezione("VACANZE", altraMadre);

        var frase = $"C'è già un {parola} attivo con questo nome: cambiagli nome qui sopra e premi «Salva», poi rimettilo in uso.";
        Assert.Equal(frase, CalcoliCarte.MotivoArchiviazioneBloccata(vecchia.Id, ElencoConArchiviate(madre, vecchia, stessaMadre)));
        Assert.Equal(frase, CalcoliCarte.MotivoArchiviazioneBloccata(vecchia.Id, ElencoConArchiviate(madre, altraMadre, vecchia, altraSezione)));

        // Il nome è di una carta di pagamento vera: resta «una carta».
        var quellaCarta = CartaDi(autore, "vacanze");
        Assert.Equal("C'è già una carta attiva con questo nome: cambiagli nome qui sopra e premi «Salva», poi rimettilo in uso.",
            CalcoliCarte.MotivoArchiviazioneBloccata(vecchia.Id, ElencoConArchiviate(madre, vecchia, quellaCarta)));

        // Con la madre archiviata prima va riattivata lei: la frase di sempre vince su quella del nome.
        var madreArchiviata = Carta("Madre vecchia", archiviata: true);
        var dellaMadreArchiviata = Sezione("Vacanze", madreArchiviata, archiviata: true);
        Assert.Equal("La carta che lo contiene è nascosta: rimetti in uso prima quella.",
            CalcoliCarte.MotivoArchiviazioneBloccata(dellaMadreArchiviata.Id, ElencoConArchiviate(madre, madreArchiviata, dellaMadreArchiviata, stessaMadre)));
    }

    [Fact]
    public void Nome_da_salvare_ha_uno_spazio_solo_fra_le_parole_e_non_tocca_quello_gia_salvato()
    {
        Assert.Equal("Conto di casa", CalcoliCarte.NomeDaSalvare("  Conto   di  casa "));
        Assert.Equal("Conto di casa", CalcoliCarte.NomeDaSalvare("Conto\tdi casa"));
        Assert.Equal("Conto di casa", CalcoliCarte.NomeDaSalvare("Conto\u00A0di casa"));
        Assert.Equal("Papà Èva", CalcoliCarte.NomeDaSalvare(" Papà   Èva "));

        // Il nome già salvato, se non lo si modifica, resta com'è (anche con gli spazi doppi).
        Assert.Equal("Conto  casa", CalcoliCarte.NomeDaSalvare("Conto  casa", "Conto  casa"));
        Assert.Equal("Conto  casa", CalcoliCarte.NomeDaSalvare(" Conto  casa ", "Conto  casa"));

        // Se lo si modifica davvero, si salva ripulito.
        Assert.Equal("Conto casa blu", CalcoliCarte.NomeDaSalvare("Conto  casa blu", "Conto  casa"));
        Assert.Equal("Conto casa", CalcoliCarte.NomeDaSalvare("Conto casa", "Conto  casa"));
    }

    [Fact]
    public void Archiviando_con_dei_soldi_dentro_l_avviso_dice_quanto_e_come_non_perderli()
    {
        const string suggerimentoCarta = " Se vuoi continuare a contarlo, spostalo prima in un'altra carta.";
        const string suggerimentoMadre = " Se vuoi continuare a contarlo, spostalo prima nella carta che lo contiene.";

        var carta = Carta("Conto", iniziale: 1284.50m);
        var altra = Carta("Altra");
        Assert.Equal(
            "Il saldo è di 1.284,50 €: se la nascondi, non si conta più nel saldo totale finché resta nascosta." + suggerimentoCarta,
            CalcoliCarte.AvvisoSaldoArchiviando(carta.Id, CalcoliCarte.Elenco(Spazio, Dati([carta, altra]), conArchiviate: true)));

        // Unica carta attiva: non c'è dove trasferirlo, quindi niente suggerimento.
        var altraArchiviata = Carta("Vecchia", archiviata: true);
        Assert.Equal(
            "Il saldo è di 1.284,50 €: se la nascondi, non si conta più nel saldo totale finché resta nascosta.",
            CalcoliCarte.AvvisoSaldoArchiviando(carta.Id, CalcoliCarte.Elenco(Spazio, Dati([carta, altraArchiviata]), conArchiviate: true)));

        var madre = Carta("Madre");
        var salvadanaio = Carta("Vacanze", iniziale: 2, tipo: TipoCarta.Risparmio, madre: madre);
        Assert.Equal(
            "Il saldo è di 2,00 €: se lo nascondi, non si conta più nel saldo totale finché resta nascosto." + suggerimentoMadre,
            CalcoliCarte.AvvisoSaldoArchiviando(salvadanaio.Id, CalcoliCarte.Elenco(Spazio, Dati([madre, salvadanaio]), conArchiviate: true)));

        // Il valore segnato di un investimento non conta nel totale: conta il versato.
        var investimento = Carta("Azioni", iniziale: 100, tipo: TipoCarta.Investimento, madre: madre);
        investimento.Valore = 130m;
        investimento.ValoreAl = Oggi;
        Assert.Equal(
            "Il versato è di 100,00 €: se lo nascondi, non si conta più nel saldo totale finché resta nascosto." + suggerimentoMadre,
            CalcoliCarte.AvvisoSaldoArchiviando(investimento.Id, CalcoliCarte.Elenco(Spazio, Dati([madre, investimento]), conArchiviate: true)));

        // Il segno è il meno vero (U+2212), come in CalcoliSpese.ConSegno; con un saldo negativo non c'è nulla da trasferire.
        var inRosso = Carta("In rosso", iniziale: -5);
        Assert.Equal(
            "Il saldo è di −5,00 €: se la nascondi, non si conta più nel saldo totale finché resta nascosta.",
            CalcoliCarte.AvvisoSaldoArchiviando(inRosso.Id, CalcoliCarte.Elenco(Spazio, Dati([inRosso, altra]), conArchiviate: true)));
    }

    [Fact]
    public void Senza_soldi_o_gia_archiviata_l_avviso_del_saldo_non_c_e()
    {
        var vuota = Carta("Vuota");
        var tornataAZero = Carta("Tornata a zero", iniziale: 10);
        var altra = Carta("Altra");
        var archiviata = Carta("Vecchia", iniziale: 10, archiviata: true);
        var elenco = CalcoliCarte.Elenco(Spazio,
            Dati([vuota, tornataAZero, altra, archiviata], trasferimenti: [Trasferimento(tornataAZero, altra, 10, 9, 5)]),
            conArchiviate: true);

        Assert.Null(CalcoliCarte.AvvisoSaldoArchiviando(vuota.Id, elenco));
        Assert.Null(CalcoliCarte.AvvisoSaldoArchiviando(tornataAZero.Id, elenco));
        Assert.Null(CalcoliCarte.AvvisoSaldoArchiviando(archiviata.Id, elenco));
        Assert.Null(CalcoliCarte.AvvisoSaldoArchiviando(Guid.NewGuid(), elenco));
    }

    [Fact]
    public void Il_salvadanaio_nuovo_nasce_nella_carta_da_cui_si_prendono_i_soldi()
    {
        var principale = Carta("Principale", principale: true);
        var altra = Carta("Altra");
        var salvadanaio = Carta("Vacanze", tipo: TipoCarta.Risparmio, madre: altra);
        var fondo = Fondo();
        var conFondo = Carta("Hype", fondo: fondo.Id);
        var voci = CalcoliCarte.ConSezioni(CalcoliCarte.Elenco(Spazio,
            Dati([principale, altra, salvadanaio, conFondo], regole: [fondo])));

        Assert.Equal(altra.Id, CalcoliCarte.MadrePerNuovo(voci, altra.Id)?.Chiave);
        Assert.Equal(altra.Id, CalcoliCarte.MadrePerNuovo(voci, salvadanaio.Id)?.Chiave);
        Assert.Equal(principale.Id, CalcoliCarte.MadrePerNuovo(voci, null)?.Chiave);
        Assert.Equal(principale.Id, CalcoliCarte.MadrePerNuovo(voci, conFondo.Id)?.Chiave);

        // Per nome la carta col fondo verrebbe prima, ma non può fare da madre.
        var primaColFondo = Carta("Alfa", fondo: fondo.Id);
        var prima = Carta("Beta");
        var seconda = Carta("Gamma");
        var senzaPrincipale = CalcoliCarte.ConSezioni(CalcoliCarte.Elenco(Spazio,
            Dati([seconda, prima, primaColFondo], regole: [fondo])));

        Assert.Equal(prima.Id, CalcoliCarte.MadrePerNuovo(senzaPrincipale, null)?.Chiave);

        var nessunaPossibile = CalcoliCarte.ConSezioni(CalcoliCarte.Elenco(Spazio, Dati([conFondo], regole: [fondo])));

        Assert.Null(CalcoliCarte.MadrePerNuovo(nessunaPossibile, null));
    }

    [Fact]
    public void Il_saldo_di_oggi_lascia_fuori_i_movimenti_con_una_data_futura()
    {
        var conto = Carta("Conto", iniziale: 900);
        var stipendio = Spesa(conto, 1100, 9, 27);
        stipendio.Kind = TipoMovimento.Entrata;
        var dati = Dati([conto], spese: [Spesa(conto, 200, 9, 30), stipendio]);

        var voce = Assert.Single(CalcoliCarte.Elenco(Spazio, dati, oggi: Oggi));

        Assert.Equal(1800m, voce.Saldo);
        Assert.Equal(900m, voce.SaldoOggi);
        Assert.Equal(900m, voce.Dopo);
        Assert.Equal(CalcoliCarte.SaldoAFineDi(conto.Id, dati, Oggi), voce.SaldoOggi);

        // Il movimento di oggi conta già; il trasferimento di domani no, da tutte e due le parti.
        var da = Carta("Da", iniziale: 500);
        var a = Carta("Verso", iniziale: 100);
        var conTrasferimento = Dati([da, a], trasferimenti: [Trasferimento(da, a, 60, 9, 21)], spese: [Spesa(da, 40, 9, 20)]);

        var elenco = CalcoliCarte.Elenco(Spazio, conTrasferimento, oggi: Oggi);
        var voceDa = elenco.Single(v => v.Chiave == da.Id);
        var voceA = elenco.Single(v => v.Chiave == a.Id);

        Assert.Equal((400m, 460m, -60m), (voceDa.Saldo, voceDa.SaldoOggi, voceDa.Dopo));
        Assert.Equal((160m, 100m, 60m), (voceA.Saldo, voceA.SaldoOggi, voceA.Dopo));
    }

    [Fact]
    public void Per_un_fondo_il_saldo_di_oggi_e_quello_che_resta_futuri_compresi()
    {
        var senzaCarta = Fondo(descrizione: "Regali");
        var conCarta = Fondo();
        var carta = Carta("Hype", fondo: conCarta.Id);
        var dati = Dati([carta], regole: [senzaCarta, conCarta],
            spese: [Ricarica(senzaCarta, 9), DalFondo(senzaCarta, 20, 9, 30), Ricarica(conCarta, 9), DalFondo(conCarta, 15, 9, 30)]);

        var elenco = CalcoliCarte.Elenco(Spazio, dati, oggi: Oggi);
        var voceFondo = elenco.Single(v => v.Chiave == senzaCarta.Id);
        var voceCarta = elenco.Single(v => v.Chiave == carta.Id);

        Assert.Equal((30m, 30m, 0m), (voceFondo.Saldo, voceFondo.SaldoOggi, voceFondo.Dopo));
        Assert.Equal((35m, 35m, 0m), (voceCarta.Saldo, voceCarta.SaldoOggi, voceCarta.Dopo));
    }

    [Fact]
    public void Nelle_sezioni_il_saldo_di_oggi_vale_per_totali_e_valore()
    {
        var madre = Carta("Madre", iniziale: 1000);
        var salvadanaio = Carta("Vacanze", tipo: TipoCarta.Risparmio, madre: madre);
        var titoli = Carta("Titoli", tipo: TipoCarta.Investimento, madre: madre);
        titoli.Valore = 230m;
        titoli.ValoreAl = new DateTime(2026, 9, 10);
        var dati = Dati([madre, salvadanaio, titoli], trasferimenti:
        [
            Trasferimento(madre, salvadanaio, 30, 9, 5), Trasferimento(madre, salvadanaio, 70, 9, 25),
            Trasferimento(madre, titoli, 200, 9, 5), Trasferimento(madre, titoli, 40, 9, 12), Trasferimento(madre, titoli, 500, 9, 28)
        ]);

        var voce = Assert.Single(CalcoliCarte.Elenco(Spazio, dati, oggi: Oggi));
        var voceTitoli = voce.Sezioni.Single(s => s.Chiave == titoli.Id);
        var totali = CalcoliCarte.InvestimentiDi(voce.Sezioni);

        Assert.Equal(730m, voce.SaldoOggi);
        Assert.Equal(30m, voce.Salvadanai);
        Assert.Equal(240m, voce.Investimenti);
        Assert.Equal((decimal?)270m, voceTitoli.ValoreOggi);
        Assert.Equal((240m, 270m, 30m), (totali.Versato, totali.Valore, totali.Guadagno));
    }

    [Fact]
    public void Archiviando_l_avviso_dice_il_saldo_di_oggi()
    {
        var conto = Carta("Conto", iniziale: 900);
        var altra = Carta("Altra");
        var dati = Dati([conto, altra], spese: [Spesa(conto, 200, 9, 30)]);

        Assert.Equal(
            "Il saldo è di 900,00 €: se la nascondi, non si conta più nel saldo totale finché resta nascosta. Se vuoi continuare a contarlo, spostalo prima in un'altra carta.",
            CalcoliCarte.AvvisoSaldoArchiviando(conto.Id, CalcoliCarte.Elenco(Spazio, dati, conArchiviate: true, oggi: Oggi)));
    }

    [Fact]
    public void Un_trasferimento_futuro_con_una_carta_del_fondo_non_cambia_il_totale_di_oggi()
    {
        var conto = Carta("Conto", iniziale: 1000);
        var fondo = Fondo();
        var hype = Carta("Hype", fondo: fondo.Id);
        var dati = Dati([conto, hype], regole: [fondo], trasferimenti: [Trasferimento(conto, hype, 100, 9, 25)],
            spese: [Ricarica(fondo, 9), DalFondo(fondo, 15, 9, 30)]);

        var elenco = CalcoliCarte.Elenco(Spazio, dati, oggi: Oggi);
        var voceConto = elenco.Single(v => v.Chiave == conto.Id);
        var voceHype = elenco.Single(v => v.Chiave == hype.Id);

        Assert.Equal((900m, 1000m, -100m), (voceConto.Saldo, voceConto.SaldoOggi, voceConto.Dopo));
        // La spesa futura del fondo resta contata, lo spostamento no.
        Assert.Equal((135m, 35m, 100m), (voceHype.Saldo, voceHype.SaldoOggi, voceHype.Dopo));
        Assert.Equal(0m, elenco.Sum(v => v.Dopo));
        Assert.Equal((1035m, 1035m), (elenco.Sum(v => v.SaldoOggi), elenco.Sum(v => v.Saldo)));
    }
}
