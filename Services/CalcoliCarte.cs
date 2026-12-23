using System.Globalization;
using System.Text.Json;
using Eton.Models;

namespace Eton.Services;

/// <summary>Tutto ciò che serve a calcolare le carte di uno spazio, già letto: carte, regole ricorrenti (da cui i fondi),
/// trasferimenti e le spese che toccano le carte o i fondi.</summary>
public sealed record DatiCarte(IReadOnlyList<Card> Carte, IReadOnlyList<RecurringExpense> Regole,
    IReadOnlyList<CardTransfer> Trasferimenti, IReadOnlyList<Expense> Spese)
{
    /// <summary>I passaggi ricorrenti dello spazio. In <c>init</c> e non nel costruttore: chi non li usa non li nomina.</summary>
    public IReadOnlyList<CardTransferRule> Passaggi { get; init; } = [];
}

/// <summary>Spesa: una riga di expenses, spesa o entrata; il verso lo dice il segno di Importo.</summary>
public enum TipoMovimentoCarta { Spesa, Ricarica, TrasferimentoEntrata, TrasferimentoUscita }

/// <summary>Cosa fa «Elimina la carta»: la cancella del tutto (nessun movimento) o la nasconde (i movimenti restano).</summary>
public enum EsitoEliminazione { Cancellata, Nascosta }

/// <summary>Importo con segno: positivo entra nella carta, negativo esce. Chi = PaidBy della spesa o CreatedBy del trasferimento.
/// InseritoIl è posizionale e obbligatorio: a parità di giorno mostra prima l'ultimo inserito, e dimenticarlo ordinerebbe in silenzio per Id.</summary>
public sealed record MovimentoCarta(Guid Id, DateTime Data, DateTime InseritoIl, decimal Importo, TipoMovimentoCarta Tipo, Guid? Chi, string Descrizione)
{
    /// <summary>Un trasferimento prima del saldo iniziale della carta: si vede e si annulla, ma non cambia il saldo.</summary>
    public bool FuoriSaldo { get; init; }
}

/// <summary>Chiave = Carta.Id, oppure Fondo.Id per un fondo senza riga in cards. Carta e Fondo: almeno uno non null.</summary>
public sealed record VoceCarta(Card? Carta, RecurringExpense? Fondo, decimal Saldo)
{
    public Guid Chiave => Carta?.Id ?? Fondo!.Id;
    public string Nome => Carta?.Name ?? Fondo!.Description;
    public bool Principale => Carta?.IsPrimary ?? false;
    public bool Archiviata => Carta?.Archived ?? false;

    /// <summary>Le sezioni della carta (salvadanai, poi investimenti), con il loro saldo; vuote per una sezione e per un fondo.</summary>
    public IReadOnlyList<VoceCarta> Sezioni { get; init; } = [];
    public bool Sezione => Carta is { } c && c.Kind != TipoCarta.Pagamento;

    /// <summary>Quanto vale oggi un investimento con un valore segnato: quello, più ciò che è entrato o uscito dopo il suo giorno e fino a oggi.
    /// Null per tutto il resto. La riempie <see cref="CalcoliCarte.Elenco"/>.</summary>
    public decimal? ValoreOggi { get; init; }

    /// <summary>Quanto cambiano il saldo i movimenti con una data futura. Per un fondo contano i soli spostamenti: le sue spese e ricariche
    /// future sono già in «Rimasti» per scelta, gli spostamenti no, così nel totale le due parti si compensano.</summary>
    public decimal Dopo { get; init; }

    /// <summary>Il saldo a fine giornata di oggi: quello che si legge sulle carte; per un fondo si legge invece <see cref="Saldo"/> («Rimasti»).</summary>
    public decimal SaldoOggi => Saldo - Dopo;

    /// <summary>Quanto c'è oggi nei salvadanai non archiviati: già tolto dal saldo della carta, che resta il disponibile.</summary>
    public decimal Salvadanai => Sezioni.Where(s => !s.Archiviata && s.Carta!.Kind == TipoCarta.Risparmio).Sum(s => s.SaldoOggi);
    /// <summary>Quanto è stato versato fino a oggi negli investimenti non archiviati, non quanto valgono.</summary>
    public decimal Investimenti => Sezioni.Where(s => !s.Archiviata && s.Carta!.Kind == TipoCarta.Investimento).Sum(s => s.SaldoOggi);
    public decimal MessoDaParte => Salvadanai + Investimenti;
}

public sealed record TotalePersona(Guid? Chi, decimal Entrate, decimal Uscite) { public decimal Netto => Entrate - Uscite; }

/// <summary>I totali degli investimenti attivi di una carta. Valore: quello di oggi (<see cref="VoceCarta.ValoreOggi"/>), o il
/// versato per chi non ne ha uno segnato (<see cref="SenzaValore"/> li conta). Percentuale null se il versato non è maggiore di zero.</summary>
public sealed record TotaliInvestimenti(decimal Versato, decimal Valore, decimal Guadagno, decimal? Percentuale, int SenzaValore);

/// <summary>
/// Calcoli puri sulle carte: il saldo non sta in una colonna, si ricava da saldo iniziale, trasferimenti, spese ed entrate.
/// Come <see cref="CalcoliFondo"/>: nessun accesso a rete o a stato.
/// </summary>
public static class CalcoliCarte
{
    /// <summary>Le voci dello spazio: le carte (le archiviate solo con <paramref name="conArchiviate"/>, le eliminate mai) e i fondi
    /// di spesa che non hanno una carta collegata (nemmeno archiviata o eliminata), con Carta null. La principale per prima, poi le
    /// attive, poi le archiviate, ciascun gruppo per nome e per chiave; le sezioni, dopo il tipo, con le archiviate in fondo.
    /// Saldo: saldo iniziale della carta (0 per un fondo senza carta) più la somma dei suoi movimenti. Per una carta normale
    /// sono i trasferimenti in entrata e le entrate con la carta, meno i trasferimenti in uscita e le spese con la carta, dalla
    /// data del saldo iniziale in poi (prima c'è già dentro). Per una carta collegata a un fondo, o un fondo senza carta, sono le ricariche meno le spese
    /// col fondo, più i trasferimenti della carta: la stessa somma di <c>CalcoliFondo.Stato(...).Rimasto</c> quando la prima
    /// ricarica è arrivata; prima, le spese già fatte lo portano sotto zero. Le sezioni (salvadanai e investimenti) non sono
    /// voci di primo livello: stanno in <see cref="VoceCarta.Sezioni"/> della madre, quindi «Pagata con» non le offre mai.
    /// Una sezione la cui madre non è fra le carte lette non compare: il database non permette che accada.
    /// <see cref="VoceCarta.Saldo"/> conta anche i movimenti con una data futura, <see cref="VoceCarta.SaldoOggi"/> no:
    /// <see cref="VoceCarta.Dopo"/> è la somma di quelli datati dopo <paramref name="oggi"/> (null = <c>DateTime.Today</c>); per una voce con
    /// fondo, dei soli trasferimenti: spese e ricariche future sono già in «Rimasti» per scelta, gli spostamenti no, e nel totale le due parti
    /// si compensano.</summary>
    public static IReadOnlyList<VoceCarta> Elenco(Guid spazioId, DatiCarte dati, bool conArchiviate = false, DateTime? oggi = null)
    {
        var giorno = (oggi ?? DateTime.Today).Date;

        VoceCarta VoceDi(Card? carta, RecurringExpense? fondo)
        {
            var movimenti = MovimentiDi(carta, fondo, dati);
            return new VoceCarta(carta, fondo, (carta?.OpeningBalance ?? 0) + movimenti.Sum(m => m.Importo))
            {
                Dopo = movimenti.Where(m => m.Data.Date > giorno
                    && (fondo is null || m.Tipo is TipoMovimentoCarta.TrasferimentoEntrata or TipoMovimentoCarta.TrasferimentoUscita)).Sum(m => m.Importo)
            };
        }

        var visibili = dati.Carte.Where(c => c.SpaceId == spazioId && c.EliminataIl is null && (conArchiviate || !c.Archived)).ToList();

        IReadOnlyList<VoceCarta> SezioniDi(Card madre)
            => visibili.Where(c => c.ParentId == madre.Id)
                .OrderBy(c => c.Kind == TipoCarta.Risparmio ? 0 : 1)
                .ThenBy(c => c.Archived)
                .ThenBy(c => SchemaCampi.ChiaveConfronto(c.Name), StringComparer.Ordinal)
                .ThenBy(c => c.Id)
                .Select(c =>
                {
                    var voce = VoceDi(c, null);
                    return voce with { ValoreOggi = ValoreCon(c, dati, voce.SaldoOggi) };
                })
                .ToList();

        var voci = new List<VoceCarta>();
        foreach (var carta in visibili.Where(c => c.ParentId is null))
        {
            var fondo = carta.FundId is { } f ? dati.Regole.FirstOrDefault(r => r.Id == f) : null;
            voci.Add(VoceDi(carta, fondo) with { Sezioni = SezioniDi(carta) });
        }

        var collegati = dati.Carte.Where(c => c.FundId is not null).Select(c => c.FundId!.Value).ToHashSet();
        foreach (var fondo in CalcoliFondo.Sceglibili(dati.Regole, null).Where(r => r.SpaceId == spazioId && !collegati.Contains(r.Id)))
            voci.Add(VoceDi(null, fondo));

        return voci
            .OrderByDescending(v => v.Principale)
            .ThenBy(v => v.Archiviata)
            .ThenBy(v => SchemaCampi.ChiaveConfronto(v.Nome), StringComparer.Ordinal)
            .ThenBy(v => v.Chiave)
            .ToList();
    }

    /// <summary>Cosa succede eliminando la carta, o <c>null</c> se non si può: la carta non c'è, è attiva o è già eliminata. La famiglia
    /// è la carta più le sue sezioni: è <see cref="EsitoEliminazione.Nascosta"/> se una di loro ha una spesa, un trasferimento o un
    /// passaggio, da o verso. È la regola di <c>delete_card</c>, che decide davvero: qui serve al testo della conferma.</summary>
    public static EsitoEliminazione? Eliminazione(Guid cartaId, DatiCarte dati)
    {
        if (dati.Carte.FirstOrDefault(c => c.Id == cartaId) is not { Archived: true, EliminataIl: null }) return null;

        var famiglia = Famiglia(cartaId, dati);
        var conMovimenti = dati.Spese.Any(s => s.CardId is { } id && famiglia.Contains(id))
            || dati.Trasferimenti.Any(t => (t.FromCardId is { } da && famiglia.Contains(da)) || (t.ToCardId is { } a && famiglia.Contains(a)))
            || dati.Passaggi.Any(p => famiglia.Contains(p.FromCardId) || famiglia.Contains(p.ToCardId));
        return conMovimenti ? EsitoEliminazione.Nascosta : EsitoEliminazione.Cancellata;
    }

    /// <summary>La carta più le sue sezioni: ciò che delete_card elimina insieme.</summary>
    public static HashSet<Guid> Famiglia(Guid cartaId, DatiCarte dati)
        => dati.Carte.Where(c => c.Id == cartaId || c.ParentId == cartaId).Select(c => c.Id).ToHashSet();

    /// <summary>Se il fondo si vede: no se la carta collegata è archiviata (con la carta sparisce anche il suo fondo). Un fondo senza carta sì.</summary>
    public static bool FondoInVista(Guid fondoId, IEnumerable<Card> carte)
        => !carte.Any(c => c.FundId == fondoId && c.Archived);

    /// <summary>Il saldo di una carta all'inizio del giorno <paramref name="data"/>: saldo iniziale più i movimenti di
    /// <see cref="MovimentiDi"/> (con lo stesso fondo che le assegna <see cref="Elenco"/>) di date precedenti. 0 se la carta non c'è.</summary>
    public static decimal SaldoPrimaDi(Guid cartaId, DatiCarte dati, DateTime data)
    {
        if (dati.Carte.FirstOrDefault(c => c.Id == cartaId) is not { } carta) return 0;
        var fondo = carta.FundId is { } f ? dati.Regole.FirstOrDefault(r => r.Id == f) : null;
        return carta.OpeningBalance + MovimentiDi(carta, fondo, dati).Where(m => m.Data.Date < data.Date).Sum(m => m.Importo);
    }

    /// <summary>Il saldo di una carta alla fine del giorno <paramref name="data"/>: quello che la banca mostra la sera.</summary>
    public static decimal SaldoAFineDi(Guid cartaId, DatiCarte dati, DateTime data)
        => SaldoPrimaDi(cartaId, dati, data.Date.AddDays(1));

    /// <summary>Quanto c'è nelle sezioni della carta non archiviate e non eliminate alla fine del giorno <paramref name="data"/>:
    /// i salvadanai col loro saldo; gli investimenti col valore segnato entro quel giorno, più ciò che è entrato o uscito dopo il
    /// giorno del valore (quello dello stesso giorno è già dentro), o, senza, col versato. Null se la carta non ha sezioni di quel
    /// tipo.</summary>
    public static (decimal? Salvadanai, decimal? Investimenti) NelleSezioni(Guid cartaId, DatiCarte dati, DateTime data)
    {
        decimal? Somma(string tipo, Func<Card, decimal> quanto)
        {
            var sezioni = SezioniCheContano(cartaId, dati).Where(c => c.Kind == tipo).ToList();
            return sezioni.Count == 0 ? null : sezioni.Sum(quanto);
        }

        return (Somma(TipoCarta.Risparmio, c => SaldoAFineDi(c.Id, dati, data)),
            Somma(TipoCarta.Investimento, c =>
            {
                var saldo = SaldoAFineDi(c.Id, dati, data);
                return c.ValoreAl is { } al && al.Date <= data.Date ? ValoreCon(c, dati, saldo) ?? saldo : saldo;
            }));
    }

    // Il valore di un investimento con un saldo dato: quello segnato più ciò che è entrato o uscito dopo il suo giorno; null se non è segnato.
    private static decimal? ValoreCon(Card c, DatiCarte dati, decimal saldo)
        => c is { Kind: TipoCarta.Investimento, Valore: { } valore, ValoreAl: { } al } ? valore + saldo - SaldoAFineDi(c.Id, dati, al) : null;

    // Le sezioni che fanno parte del totale di una carta.
    private static IEnumerable<Card> SezioniCheContano(Guid cartaId, DatiCarte dati)
        => dati.Carte.Where(c => c.ParentId == cartaId && !c.Archived && c.EliminataIl is null);

    /// <summary>Quanto manca perché il saldo di Eton alla fine del giorno <paramref name="data"/> sia <paramref name="saldoVero"/>:
    /// positivo se entra da fuori, negativo se esce verso fuori, 0 se è già giusto. Con <paramref name="comprendeSezioni"/> la
    /// cifra vera è il totale della banca, e prima del confronto le si toglie ciò che dà <see cref="NelleSezioni"/>.</summary>
    public static decimal DifferenzaAllineamento(Guid cartaId, DatiCarte dati, DateTime data, decimal saldoVero, bool comprendeSezioni = false)
    {
        if (comprendeSezioni)
        {
            var (salvadanai, investimenti) = NelleSezioni(cartaId, dati, data);
            saldoVero -= (salvadanai ?? 0) + (investimenti ?? 0);
        }

        return saldoVero - SaldoAFineDi(cartaId, dati, data);
    }

    /// <summary>La regola del saldo iniziale: un movimento con la data prima del giorno in cui la carta comincia a tenere
    /// il conto è già dentro il saldo iniziale, e non si somma una seconda volta.</summary>
    public static bool PrimaDelSaldoIniziale(Card carta, DateTime data) => data.Date < carta.OpeningBalanceOn.Date;

    /// <summary>La frase che spiega perché la carta non si può allineare a <paramref name="data"/>, o <c>null</c>: ha il saldo del
    /// suo fondo, è archiviata, o la data è prima del saldo iniziale (i trasferimenti di prima non entrano nel saldo).</summary>
    public static string? MotivoAllineamentoBloccato(Card carta, DateTime data)
    {
        if (carta.FundId is not null) return "Questa carta ha il saldo del suo fondo: non si allinea.";
        if (carta.Archived) return "È nascosta: rimettila in uso per allinearla.";
        return PrimaDelSaldoIniziale(carta, data)
            ? $"Prima del saldo iniziale ({Testi.DataSola(carta.OpeningBalanceOn)}) non si allinea: scegli quel giorno o uno dopo."
            : null;
    }

    /// <summary>La frase che spiega perché a <paramref name="data"/> il totale della banca non si può confrontare, o <c>null</c>:
    /// una delle sezioni che contano ha un saldo iniziale diverso da zero preso dopo quel giorno.</summary>
    public static string? MotivoTotaleBloccato(Guid cartaId, DatiCarte dati, DateTime data)
        => SezioniCheContano(cartaId, dati).FirstOrDefault(c => c.OpeningBalance != 0 && PrimaDelSaldoIniziale(c, data)) is { } sezione
            ? $"«{sezione.Name}» ha un saldo iniziale del {Testi.DataSola(sezione.OpeningBalanceOn)}: prima di quel giorno il totale non si può confrontare."
            : null;

    /// <summary>Il trasferimento che porta il saldo al valore vero: da fuori verso la carta se <paramref name="differenza"/> è
    /// positiva, dalla carta verso fuori se è negativa. Lancia <see cref="ArgumentException"/> con differenza 0.</summary>
    public static CardTransfer TrasferimentoDiAllineamento(Guid spazioId, Guid cartaId, decimal differenza, DateTime data, string? nota, Guid? autore)
    {
        if (differenza == 0) throw new ArgumentException("Con differenza zero non c'è niente da allineare.", nameof(differenza));
        return new CardTransfer
        {
            Id = Guid.NewGuid(), SpaceId = spazioId,
            FromCardId = differenza > 0 ? null : cartaId, ToCardId = differenza > 0 ? cartaId : null,
            Amount = Math.Abs(differenza), TransferredOn = data.Date,
            Note = string.IsNullOrWhiteSpace(nota) ? null : nota.Trim(), CreatedBy = autore
        };
    }

    /// <summary>Legge il saldo vero scritto a mano: come <see cref="Denaro.Verifica"/>, ma accetta anche lo zero e un solo segno
    /// iniziale «-» o «−» (una carta di credito può essere in negativo). Con false <paramref name="saldo"/> vale 0.</summary>
    public static bool ProvaSaldo(string? testo, out decimal saldo)
    {
        saldo = 0;
        var pulito = (testo ?? "").Trim();
        var negativo = pulito.StartsWith('-') || pulito.StartsWith('\u2212');
        var resto = negativo ? pulito[1..] : pulito;
        var dopoIlSegno = resto.TrimStart();
        if (dopoIlSegno.StartsWith('+') || dopoIlSegno.StartsWith('-') || dopoIlSegno.StartsWith('\u2212')) return false;

        switch (Denaro.Verifica(resto, out var valore))
        {
            case EsitoImporto.Valido:
                saldo = negativo ? -valore : valore;
                return true;
            case EsitoImporto.NonPositivo:
                return true; // tolto il segno, NonPositivo può essere solo lo zero
            default:
                return false;
        }
    }

    /// <summary>Quanto manca all'euro superiore, in centesimi interi: 1,10 → 0,90; 2,00 → 0; 0,01 → 0,99. Lancia
    /// ArgumentOutOfRangeException se l'importo non è maggiore di zero o ha più di due decimali.</summary>
    public static decimal Spiccioli(decimal importo)
    {
        if (!InCentesimi(importo))
            throw new ArgumentOutOfRangeException(nameof(importo), importo, "Gli spiccioli si calcolano su un importo positivo con al massimo due decimali.");
        var resto = (100 - (long)(importo * 100m) % 100) % 100;
        return resto / 100m;
    }

    private static bool InCentesimi(decimal importo) => importo > 0 && importo * 100m == decimal.Truncate(importo * 100m);

    /// <summary>La domanda degli spiccioli per una spesa di <paramref name="importo"/> pagata con <paramref name="cartaId"/>,
    /// o null: la carta (fra <paramref name="carte"/>) è di pagamento, non archiviata, senza fondo, con SpiccioliVerso; la
    /// sezione è fra le carte, con ParentId = la carta, stesso SpaceId, Kind diverso da pagamento, non archiviata; gli spiccioli > 0.</summary>
    public static (Card Sezione, decimal Importo)? DomandaSpiccioli(Guid cartaId, IReadOnlyList<Card> carte, decimal importo)
    {
        if (!InCentesimi(importo)) return null;
        if (carte.FirstOrDefault(c => c.Id == cartaId) is not { Kind: TipoCarta.Pagamento, Archived: false, FundId: null, SpiccioliVerso: { } verso } carta) return null;
        if (carte.FirstOrDefault(c => c.Id == verso) is not { Archived: false } sezione
            || sezione.ParentId != carta.Id || sezione.SpaceId != carta.SpaceId || sezione.Kind == TipoCarta.Pagamento) return null;
        var spiccioli = Spiccioli(importo);
        return spiccioli > 0 ? (sezione, spiccioli) : null;
    }

    /// <summary>Dopo quanti giorni senza allineare una carta l'app lo ricorda.</summary>
    public const int GiorniPromemoria = 30;

    /// <summary>Il guadagno di un investimento: la differenza in euro fra <paramref name="valore"/> e <paramref name="versato"/>
    /// e la percentuale sul versato, a un decimale. Percentuale null se il versato non è maggiore di zero: niente divisione per
    /// zero, e su un versato negativo la percentuale non avrebbe senso.</summary>
    public static (decimal Euro, decimal? Percentuale) Guadagno(decimal versato, decimal valore)
    {
        var euro = Math.Round(valore - versato, 2, MidpointRounding.AwayFromZero);
        return (euro, versato > 0 ? Math.Round(euro / versato * 100m, 1, MidpointRounding.AwayFromZero) : null);
    }

    /// <summary>I totali degli investimenti fra <paramref name="sezioni"/>: conta solo chi è un investimento non archiviato. Il versato
    /// è il saldo di oggi (<see cref="VoceCarta.SaldoOggi"/>), il valore è quello di oggi (<see cref="VoceCarta.ValoreOggi"/>) o, per chi
    /// non ne ha uno segnato, il versato.</summary>
    public static TotaliInvestimenti InvestimentiDi(IEnumerable<VoceCarta> sezioni)
    {
        var investimenti = sezioni.Where(v => v.Carta is { Kind: TipoCarta.Investimento, Archived: false }).ToList();
        var versato = investimenti.Sum(v => v.SaldoOggi);
        var valore = investimenti.Sum(v => v.ValoreOggi ?? v.SaldoOggi);
        var (euro, percentuale) = Guadagno(versato, valore);
        return new TotaliInvestimenti(versato, valore, euro, percentuale, investimenti.Count(v => v.Carta!.Valore is null));
    }

    /// <summary>La percentuale per lo schermo: un decimale, la virgola, il segno vero («+12,3%», «−4,0%», «0,0%»).</summary>
    public static string TestoPercentuale(decimal percentuale)
    {
        var numero = Math.Abs(percentuale).ToString("0.0", CultureInfo.InvariantCulture).Replace('.', ',');
        return percentuale > 0 ? $"+{numero}%" : percentuale < 0 ? $"\u2212{numero}%" : $"{numero}%";
    }

    /// <summary>La classe CSS del guadagno: verde se positivo, rossa se negativo, neutra a zero (le stesse di <see cref="CalcoliBudget.ClasseRimasto"/>).</summary>
    public static string ClasseGuadagno(decimal euro) => euro > 0 ? "verde" : "rimasto " + CalcoliBudget.ClasseRimasto(euro);

    /// <summary>Legge il valore di un investimento scritto a mano: come <see cref="ProvaSaldo"/> ma solo zero o più, un negativo
    /// non è un valore. Con false <paramref name="valore"/> vale 0.</summary>
    public static bool ProvaValore(string? testo, out decimal valore)
    {
        if (ProvaSaldo(testo, out valore) && valore >= 0) return true;
        valore = 0;
        return false;
    }

    /// <summary>Da quanti giorni, a <paramref name="oggi"/>, non si allinea lo spazio: il giorno dell'allineamento più recente fra le
    /// carte dello spazio non archiviate (una archiviata non si allinea più e non deve tacere il promemoria), o null se nessuna è mai stata allineata.</summary>
    public static int? GiorniDallUltimoAllineamento(IEnumerable<Card> carte, Guid spazioId, DateTime oggi)
    {
        var ultimo = carte.Where(c => c.SpaceId == spazioId && !c.Archived).Max(GiornoAllineamento);
        return ultimo is { } giorno ? Math.Max(0, (oggi.Date - giorno).Days) : null;
    }

    /// <summary>Il giorno, nel fuso di chi guarda, dell'ultimo allineamento della carta, o null se non è mai stata allineata.</summary>
    internal static DateTime? GiornoAllineamento(Card c)
        => c.AllineataIl is { } quando ? (quando.Kind == DateTimeKind.Utc ? quando.ToLocalTime() : quando).Date : null;

    /// <summary>Se è ora di ricordare l'allineamento: sono passati almeno <see cref="GiorniPromemoria"/> giorni.</summary>
    public static bool ServePromemoria(int? giorni) => giorni >= GiorniPromemoria;

    /// <summary>Le voci dell'allineamento guidato, nell'ordine dell'elenco: le carte che si allineano (quelle di <see cref="Madri"/>), ognuna
    /// preceduta dalle sue sezioni non archiviate. Prima le sezioni perché la cifra della carta può comprenderle: si toglie ciò che
    /// hanno dopo le risposte appena date. Un investimento chiede il valore di oggi, le altre il saldo vero: lo dice il Kind della voce.
    /// I fondi senza carta e le carte con fondo non entrano: il loro saldo è quello del fondo (<see cref="MotivoAllineamentoBloccato"/>).</summary>
    public static IReadOnlyList<VoceCarta> PassiAllineamento(IReadOnlyList<VoceCarta> elenco)
        => Madri(elenco, null).SelectMany(v => v.Sezioni.Append(v)).Where(v => !v.Archiviata).ToList();

    /// <summary>Ogni voce dell'elenco seguita dalle sue sezioni: tutto ciò che ha un saldo e si può scegliere in un trasferimento.</summary>
    public static IReadOnlyList<VoceCarta> ConSezioni(IEnumerable<VoceCarta> elenco)
        => elenco.SelectMany(v => new[] { v }.Concat(v.Sezioni)).ToList();

    /// <summary>Le voci che possono fare da madre a una sezione: carte di pagamento attive, senza fondo, diverse da <paramref name="esclusa"/>.</summary>
    public static IReadOnlyList<VoceCarta> Madri(IReadOnlyList<VoceCarta> elenco, Guid? esclusa)
        => elenco.Where(v => v.Carta is { } c && v.Fondo is null && !c.Archived && !v.Sezione && c.Id != esclusa).ToList();

    /// <summary>La madre di un salvadanaio creato mentre si spostano soldi da <paramref name="da"/>: quella carta, o la madre di
    /// quella sezione; se non può farlo, la principale, altrimenti la prima possibile. <c>null</c> se nessuna può.
    /// <paramref name="voci"/> comprende le sezioni (v. <see cref="ConSezioni"/>).</summary>
    public static VoceCarta? MadrePerNuovo(IReadOnlyList<VoceCarta> voci, Guid? da)
    {
        var madri = Madri(voci, null);
        var partenza = voci.FirstOrDefault(v => v.Chiave == da);
        var cercata = partenza is { Sezione: true } ? partenza.Carta!.ParentId : da;
        return madri.FirstOrDefault(v => v.Chiave == cercata) ?? Principale(madri) ?? madri.FirstOrDefault();
    }

    /// <summary>Una carta di pagamento diventa sezione solo se è vuota: senza fondo, non principale, senza sezioni e senza spese. Una
    /// sezione della carta, anche archiviata o eliminata, la fa restare madre: il database la conta ancora.</summary>
    public static bool PuoDiventareSezione(Card carta, DatiCarte dati)
        => carta is { Kind: TipoCarta.Pagamento, FundId: null, IsPrimary: false }
            && !dati.Carte.Any(c => c.ParentId == carta.Id)
            && !dati.Spese.Any(s => s.CardId == carta.Id);

    /// <summary>La frase che spiega perché «Archivia» o «Riattiva» non si può usare, o <c>null</c>: una carta con sezioni non
    /// archiviate non si archivia, una sezione la cui madre è archiviata non si riattiva (prima la madre), e una carta o
    /// sezione archiviata il cui nome lo ha già una carta attiva dello stesso autore non si riattiva (lo duplicherebbe).
    /// <paramref name="elenco"/> è quello con le archiviate; <c>null</c> anche se la carta <paramref name="cartaId"/> non c'è.</summary>
    public static string? MotivoArchiviazioneBloccata(Guid cartaId, IReadOnlyList<VoceCarta> elenco)
    {
        var tutte = ConSezioni(elenco);
        if (tutte.FirstOrDefault(v => v.Chiave == cartaId) is not { Carta: { } carta } voce) return null;

        if (!carta.Archived)
            return !voce.Sezione && voce.Sezioni.Any(s => !s.Archiviata)
                ? "Ha dei salvadanai o degli investimenti in uso: nascondili prima, o spostali in un'altra carta."
                : null;

        if (voce.Sezione && elenco.FirstOrDefault(v => v.Chiave == carta.ParentId) is { Archiviata: true })
            return "La carta che lo contiene è nascosta: rimetti in uso prima quella.";

        if (CartaColNome(carta.Name, carta.CreatedBy, carta.Id, tutte.Select(v => v.Carta).OfType<Card>().ToList()) is not { } altra) return null;

        // Si nomina il tipo di chi ha già il nome; gli accordi del resto («cambiale», «rimettila») sono della carta archiviata.
        var quale = ConIndeterminativo(altra.Kind) + (altra.Kind == TipoCarta.Pagamento ? " attiva" : " attivo");
        if (!voce.Sezione) return $"C'è già {quale} con questo nome: cambiale nome qui sopra e premi «Salva», poi rimettila in uso.";
        return $"C'è già {quale} con questo nome: cambiagli nome qui sopra e premi «Salva», poi rimettilo in uso.";
    }

    /// <summary>La frase che dice quanto sparisce dal saldo totale archiviando la carta, o <c>null</c>: la carta non c'è, è già archiviata
    /// o ha saldo 0. La cifra è il <see cref="VoceCarta.SaldoOggi"/>, ciò che entra davvero nel totale (per un investimento il versato, non
    /// il valore segnato). Con un saldo positivo suggerisce di trasferirlo prima: a una carta che ne ha un'altra attiva dove andare
    /// (le destinazioni del pannello «Trasferisci»), alla madre per una sezione. <paramref name="elenco"/> è quello con le archiviate.</summary>
    public static string? AvvisoSaldoArchiviando(Guid cartaId, IReadOnlyList<VoceCarta> elenco)
    {
        var tutte = ConSezioni(elenco);
        if (tutte.FirstOrDefault(v => v.Chiave == cartaId) is not { Carta: { Archived: false } carta } voce || voce.SaldoOggi == 0) return null;

        var saldo = voce.SaldoOggi;
        var cifra = saldo < 0 ? CalcoliSpese.ConSegno(saldo) : Denaro.Testo(saldo);
        var testo = voce.Sezione
            ? $"{(carta.Kind == TipoCarta.Investimento ? "Il versato" : "Il saldo")} è di {cifra} €: se lo nascondi, non si conta più nel saldo totale finché resta nascosto."
            : $"Il saldo è di {cifra} €: se la nascondi, non si conta più nel saldo totale finché resta nascosta.";
        string? dove = null;
        if (saldo > 0 && voce.Sezione) dove = "nella carta che lo contiene";
        else if (saldo > 0 && tutte.Any(v => v.Carta is { Archived: false } e && e.Id != cartaId)) dove = "in un'altra carta";

        return dove is null ? testo : $"{testo} Se vuoi continuare a contarlo, spostalo prima {dove}.";
    }

    /// <summary>La carta principale dell'elenco, o <c>null</c> se nessuna lo è.</summary>
    public static VoceCarta? Principale(IReadOnlyList<VoceCarta> elenco) => elenco.FirstOrDefault(v => v.Principale);

    /// <summary>Gli elementi che entrano nel saldo, uno per riga (il saldo iniziale non c'è), più i trasferimenti di una carta
    /// normale prima del saldo iniziale, con <see cref="MovimentoCarta.FuoriSaldo"/>: si vedono e si annullano, ma non contano.
    /// Dal più recente: per data, poi per inserimento (<see cref="MovimentoCarta.InseritoIl"/>) e poi per id, tutti decrescenti. Carta normale: spese, entrate e trasferimenti dalla data del saldo iniziale.
    /// Fondo: le ricariche (+), le spese pagate dal fondo (−) e i trasferimenti della carta collegata, se c'è.</summary>
    public static IReadOnlyList<MovimentoCarta> Movimenti(VoceCarta voce, DatiCarte dati)
        => MovimentiDi(voce.Carta, voce.Fondo, dati, conFuoriSaldo: true);

    /// <summary>Per ogni persona (<see cref="MovimentoCarta.Chi"/>) quanto è entrato e quanto è uscito, da chi ha speso di più;
    /// chi non è noto, in fondo. Ciò che è fuori dal saldo non conta.</summary>
    public static IReadOnlyList<TotalePersona> PerPersona(IEnumerable<MovimentoCarta> movimenti)
        => movimenti.Where(m => !m.FuoriSaldo).GroupBy(m => m.Chi)
            .Select(g => new TotalePersona(g.Key, g.Where(m => m.Importo > 0).Sum(m => m.Importo), g.Where(m => m.Importo < 0).Sum(m => -m.Importo)))
            .OrderByDescending(p => p.Uscite)
            .ThenBy(p => p.Chi is null)
            .ThenBy(p => p.Chi)
            .ToList();

    // Con un fondo (di una carta collegata o senza carta) le spese sono le ricariche e quelle pagate dal fondo, e i
    // trasferimenti non hanno filtro di data; senza, le spese (−) e le entrate (+) con la carta e i trasferimenti dalla data del saldo iniziale.
    // Di default i trasferimenti prima del saldo iniziale restano fuori, perché da qui escono i saldi.
    private static IReadOnlyList<MovimentoCarta> MovimentiDi(Card? carta, RecurringExpense? fondo, DatiCarte dati, bool conFuoriSaldo = false)
    {
        var movimenti = new List<MovimentoCarta>();

        if (fondo is not null)
        {
            foreach (var s in dati.Spese.Where(s => s.Kind == TipoMovimento.Spesa))
            {
                if (s.RecurringId == fondo.Id)
                    movimenti.Add(new(s.Id, s.SpentOn, s.CreatedAt, s.Amount, TipoMovimentoCarta.Ricarica, s.PaidBy, s.Description));
                else if (s.FundId == fondo.Id)
                    movimenti.Add(new(s.Id, s.SpentOn, s.CreatedAt, -s.Amount, TipoMovimentoCarta.Spesa, s.PaidBy, s.Description));
            }
        }
        else
        {
            foreach (var s in dati.Spese.Where(s => s.CardId == carta!.Id && !PrimaDelSaldoIniziale(carta, s.SpentOn)))
                movimenti.Add(new(s.Id, s.SpentOn, s.CreatedAt, s.Kind == TipoMovimento.Entrata ? s.Amount : -s.Amount, TipoMovimentoCarta.Spesa, s.PaidBy, s.Description));
        }

        if (carta is not null)
        {
            foreach (var t in dati.Trasferimenti)
            {
                var fuori = fondo is null && PrimaDelSaldoIniziale(carta, t.TransferredOn);
                if (fuori && !conFuoriSaldo) continue;
                if (t.ToCardId == carta.Id)
                    movimenti.Add(new(t.Id, t.TransferredOn, t.CreatedAt, t.Amount, TipoMovimentoCarta.TrasferimentoEntrata, t.CreatedBy, t.Note ?? "") { FuoriSaldo = fuori });
                if (t.FromCardId == carta.Id)
                    movimenti.Add(new(t.Id, t.TransferredOn, t.CreatedAt, -t.Amount, TipoMovimentoCarta.TrasferimentoUscita, t.CreatedBy, t.Note ?? "") { FuoriSaldo = fuori });
            }
        }

        return movimenti.OrderByDescending(m => m.Data).ThenByDescending(m => m.InseritoIl).ThenByDescending(m => m.Id).ToList();
    }

    /// <summary>La frase da mostrare quando un trasferimento in <paramref name="data"/> cade prima del saldo iniziale di una delle due
    /// voci, o <c>null</c>. Contano solo le carte senza fondo; il giorno del saldo iniziale non è «prima».</summary>
    public static string? AvvisoPrimaDellInizio(VoceCarta? da, VoceCarta? verso, DateTime data)
    {
        var prime = new[] { da, verso }
            .Where(v => v is { Fondo: null, Carta: { } c } && PrimaDelSaldoIniziale(c, data))
            .Select(v => v!.Carta!)
            .ToList();
        return prime.Count switch
        {
            0 => null,
            1 => $"È prima dell'inizio di «{prime[0].Name}» ({Testi.DataSola(prime[0].OpeningBalanceOn)}): il suo saldo non cambia, perché quello iniziale comprende già tutto ciò che è successo prima.",
            _ => $"È prima dell'inizio di «{prime[0].Name}» ({Testi.DataSola(prime[0].OpeningBalanceOn)}) e di «{prime[1].Name}» ({Testi.DataSola(prime[1].OpeningBalanceOn)}): i loro saldi non cambiano, perché quelli iniziali comprendono già tutto ciò che è successo prima."
        };
    }

    /// <summary>La frase da mostrare quando <paramref name="data"/> è più vecchia dell'ultimo valore segnato di un investimento
    /// (salvando, il nuovo valore prende il posto di quello), o <c>null</c>: anche se valore o data non ci sono ancora.</summary>
    public static string? AvvisoValorePiuVecchio(Card carta, DateTime data)
        => carta is { Valore: { } valore, ValoreAl: { } al } && data.Date < al.Date
            ? $"È una data più vecchia dell'ultimo valore segnato: se salvi, questo prende il posto di {Denaro.Testo(valore)} € al {Testi.DataSola(al)}."
            : null;

    /// <summary>L'altra carta dell'autore che ha questo nome: attiva, non eliminata, e diversa da <paramref name="esclusa"/>; <c>null</c>
    /// se non c'è. Il nome si confronta senza spazi ai bordi, con quelli interni compattati e senza badare alle maiuscole; gli accenti
    /// contano («Papà» e «Papa» sono due nomi), quindi non <see cref="SchemaCampi.ChiaveConfronto"/>. Le sezioni contano: nelle tendine
    /// compaiono col solo nome. Senza autore noto, <c>null</c>.</summary>
    public static Card? CartaColNome(string nome, Guid? autore, Guid? esclusa, IReadOnlyList<Card> carte)
    {
        if (autore is null) return null;
        var cercato = Normalizzato(nome);
        return carte.FirstOrDefault(c => c.CreatedBy == autore && c.Id != esclusa && !c.Archived && c.EliminataIl is null && Normalizzato(c.Name) == cercato);

        static string Normalizzato(string testo) => NomeDaSalvare(testo).ToUpperInvariant();
    }

    /// <summary>La parola per un tipo di carta nei testi: «salvadanaio», «investimento», altrimenti «carta».</summary>
    public static string Parola(string tipo) => tipo switch
    {
        TipoCarta.Risparmio => "salvadanaio",
        TipoCarta.Investimento => "investimento",
        _ => "carta"
    };

    /// <summary>La parola per un tipo di carta con l'articolo: «il salvadanaio», «l'investimento», altrimenti «la carta».</summary>
    public static string ConArticolo(string tipo) => tipo switch
    {
        TipoCarta.Risparmio => "il salvadanaio",
        TipoCarta.Investimento => "l'investimento",
        _ => "la carta"
    };

    /// <summary>La parola per un tipo di carta con l'articolo indeterminativo: «un salvadanaio», «un investimento», altrimenti «una carta».</summary>
    public static string ConIndeterminativo(string tipo) => tipo switch
    {
        TipoCarta.Risparmio => "un salvadanaio",
        TipoCarta.Investimento => "un investimento",
        _ => "una carta"
    };

    /// <summary>Come chiamare i soldi da parte di una carta che ne ha (<see cref="NelleSezioni"/>): nella domanda se la cifra
    /// della banca li comprende e nelle frasi dei due pannelli di allineamento.</summary>
    public static string SoldiDaParte((decimal? Salvadanai, decimal? Investimenti) nelle) => nelle switch
    {
        (null, _) => "gli investimenti",
        (_, null) => "i salvadanai",
        _ => "salvadanai e investimenti"
    };

    /// <summary>Il nome da salvare: le parole unite da uno spazio solo (tab e spazi unificatori compresi). Se quello scritto, senza
    /// spazi ai bordi, è già il nome <paramref name="salvato"/> torna quello com'è: non lo si è modificato, e un nome salvato in passato
    /// con spazi doppi non cambia da sé.</summary>
    public static string NomeDaSalvare(string scritto, string? salvato = null)
        => scritto.Trim() == salvato ? salvato! : string.Join(' ', scritto.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));

    public static bool NomeValido(string nome) => nome.Trim().Length is > 0 and <= 40;

    // 23503 è il codice dei rifiuti dei trigger delle carte (check_card_section, check_expense_card) e delle chiavi esterne:
    // il testo del database non va mai all'utente.
    public static bool RifiutoDelleRegole(string? corpo)
    {
        if (string.IsNullOrWhiteSpace(corpo)) return false;
        try
        {
            using var documento = JsonDocument.Parse(corpo);
            return documento.RootElement.ValueKind == JsonValueKind.Object
                && documento.RootElement.TryGetProperty("code", out var codice)
                && codice.ValueKind == JsonValueKind.String
                && codice.GetString() == "23503";
        }
        catch (JsonException)
        {
            return false;
        }
    }
}
