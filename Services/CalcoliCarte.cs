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

public enum TipoMovimentoCarta { Spesa, Ricarica, TrasferimentoEntrata, TrasferimentoUscita }

/// <summary>Importo con segno: positivo entra nella carta, negativo esce. Chi = PaidBy della spesa o CreatedBy del trasferimento.</summary>
public sealed record MovimentoCarta(Guid Id, DateTime Data, decimal Importo, TipoMovimentoCarta Tipo, Guid? Chi, string Descrizione);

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

    /// <summary>Quanto c'è nei salvadanai non archiviati: già tolto dal saldo della carta, che resta il disponibile.</summary>
    public decimal Salvadanai => Sezioni.Where(s => !s.Archiviata && s.Carta!.Kind == TipoCarta.Risparmio).Sum(s => s.Saldo);
    /// <summary>Quanto è stato versato negli investimenti non archiviati, non quanto valgono oggi.</summary>
    public decimal Investimenti => Sezioni.Where(s => !s.Archiviata && s.Carta!.Kind == TipoCarta.Investimento).Sum(s => s.Saldo);
    public decimal MessoDaParte => Salvadanai + Investimenti;
}

public sealed record TotalePersona(Guid? Chi, decimal Entrate, decimal Uscite) { public decimal Netto => Entrate - Uscite; }

/// <summary>
/// Calcoli puri sulle carte: il saldo non sta in una colonna, si ricava da saldo iniziale, trasferimenti e spese.
/// Come <see cref="CalcoliFondo"/>: nessun accesso a rete o a stato.
/// </summary>
public static class CalcoliCarte
{
    /// <summary>Le voci dello spazio: le carte (le archiviate solo con <paramref name="conArchiviate"/>) e i fondi di spesa
    /// che non hanno una carta collegata (nemmeno archiviata), con Carta null. La principale per prima, poi per nome e per chiave.
    /// Saldo: saldo iniziale della carta (0 per un fondo senza carta) più la somma dei suoi movimenti. Per una carta normale
    /// sono i trasferimenti in entrata, meno quelli in uscita e le spese con la carta, dalla data del saldo iniziale in poi
    /// (prima c'è già dentro). Per una carta collegata a un fondo, o un fondo senza carta, sono le ricariche meno le spese
    /// col fondo, più i trasferimenti della carta: la stessa somma di <c>CalcoliFondo.Stato(...).Rimasto</c> quando la prima
    /// ricarica è arrivata; prima, le spese già fatte lo portano sotto zero. Le sezioni (salvadanai e investimenti) non sono
    /// voci di primo livello: stanno in <see cref="VoceCarta.Sezioni"/> della madre, quindi «Pagata con» non le offre mai.
    /// Una sezione la cui madre non è fra le carte lette non compare: il database non permette che accada.</summary>
    public static IReadOnlyList<VoceCarta> Elenco(Guid spazioId, DatiCarte dati, bool conArchiviate = false)
    {
        decimal SaldoDi(Card? carta, RecurringExpense? fondo)
            => (carta?.OpeningBalance ?? 0) + MovimentiDi(carta, fondo, dati).Sum(m => m.Importo);

        IReadOnlyList<VoceCarta> SezioniDi(Card madre)
            => dati.Carte.Where(c => c.ParentId == madre.Id && c.SpaceId == spazioId && (conArchiviate || !c.Archived))
                .OrderBy(c => c.Kind == TipoCarta.Risparmio ? 0 : 1)
                .ThenBy(c => SchemaCampi.ChiaveConfronto(c.Name), StringComparer.Ordinal)
                .ThenBy(c => c.Id)
                .Select(c => new VoceCarta(c, null, SaldoDi(c, null)))
                .ToList();

        var voci = new List<VoceCarta>();
        foreach (var carta in dati.Carte.Where(c => c.ParentId is null && c.SpaceId == spazioId && (conArchiviate || !c.Archived)))
        {
            var fondo = carta.FundId is { } f ? dati.Regole.FirstOrDefault(r => r.Id == f) : null;
            voci.Add(new VoceCarta(carta, fondo, SaldoDi(carta, fondo)) { Sezioni = SezioniDi(carta) });
        }

        var collegati = dati.Carte.Where(c => c.FundId is not null).Select(c => c.FundId!.Value).ToHashSet();
        foreach (var fondo in CalcoliFondo.Sceglibili(dati.Regole, null).Where(r => r.SpaceId == spazioId && !collegati.Contains(r.Id)))
            voci.Add(new VoceCarta(null, fondo, SaldoDi(null, fondo)));

        return voci
            .OrderByDescending(v => v.Principale)
            .ThenBy(v => SchemaCampi.ChiaveConfronto(v.Nome), StringComparer.Ordinal)
            .ThenBy(v => v.Chiave)
            .ToList();
    }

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

    /// <summary>Quanto manca perché il saldo di Eton alla fine del giorno <paramref name="data"/> sia <paramref name="saldoVero"/>:
    /// positivo se entra da fuori, negativo se esce verso fuori, 0 se è già giusto.</summary>
    public static decimal DifferenzaAllineamento(Guid cartaId, DatiCarte dati, DateTime data, decimal saldoVero)
        => saldoVero - SaldoAFineDi(cartaId, dati, data);

    /// <summary>La frase che spiega perché la carta non si può allineare a <paramref name="data"/>, o <c>null</c>: ha il saldo del
    /// suo fondo, è archiviata, o la data è prima del saldo iniziale (i trasferimenti di prima non entrano nel saldo).</summary>
    public static string? MotivoAllineamentoBloccato(Card carta, DateTime data)
    {
        if (carta.FundId is not null) return "Questa carta ha il saldo del suo fondo: non si allinea.";
        if (carta.Archived) return "È archiviata: riattivala per allinearla.";
        return data.Date < carta.OpeningBalanceOn.Date
            ? $"Prima del saldo iniziale ({Testi.DataSola(carta.OpeningBalanceOn)}) non si allinea: scegli quel giorno o uno dopo."
            : null;
    }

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

    /// <summary>Ogni voce dell'elenco seguita dalle sue sezioni: tutto ciò che ha un saldo e si può scegliere in un trasferimento.</summary>
    public static IReadOnlyList<VoceCarta> ConSezioni(IEnumerable<VoceCarta> elenco)
        => elenco.SelectMany(v => new[] { v }.Concat(v.Sezioni)).ToList();

    /// <summary>Le voci che possono fare da madre a una sezione: carte di pagamento attive, senza fondo, diverse da <paramref name="esclusa"/>.</summary>
    public static IReadOnlyList<VoceCarta> Madri(IReadOnlyList<VoceCarta> elenco, Guid? esclusa)
        => elenco.Where(v => v.Carta is { } c && v.Fondo is null && !c.Archived && !v.Sezione && c.Id != esclusa).ToList();

    /// <summary>Una carta di pagamento diventa sezione solo se è vuota: senza fondo, non principale, senza sezioni (anche archiviate,
    /// quindi <paramref name="elenco"/> è quello con le archiviate) e senza spese.</summary>
    public static bool PuoDiventareSezione(Card carta, IReadOnlyList<VoceCarta> elenco, IEnumerable<Expense> spese)
        => carta is { Kind: TipoCarta.Pagamento, FundId: null, IsPrimary: false }
            && elenco.FirstOrDefault(v => v.Chiave == carta.Id) is { Sezioni.Count: 0 }
            && !spese.Any(s => s.CardId == carta.Id);

    /// <summary>La frase che spiega perché «Archivia» o «Riattiva» non si può usare, o <c>null</c>: una carta con sezioni non
    /// archiviate non si archivia, e una sezione la cui madre è archiviata non si riattiva. <paramref name="elenco"/> è quello
    /// con le archiviate; <c>null</c> anche se la carta <paramref name="cartaId"/> non c'è.</summary>
    public static string? MotivoArchiviazioneBloccata(Guid cartaId, IReadOnlyList<VoceCarta> elenco)
    {
        if (ConSezioni(elenco).FirstOrDefault(v => v.Chiave == cartaId) is not { Carta: { } carta } voce) return null;
        if (!voce.Sezione)
            return !carta.Archived && voce.Sezioni.Any(s => !s.Archiviata)
                ? "Ha delle sezioni attive: archiviale prima, o spostale in un'altra carta."
                : null;
        return carta.Archived && elenco.FirstOrDefault(v => v.Chiave == carta.ParentId) is { Archiviata: true }
            ? "La carta che la contiene è archiviata: riattiva prima quella."
            : null;
    }

    /// <summary>La carta principale dell'elenco, o <c>null</c> se nessuna lo è.</summary>
    public static VoceCarta? Principale(IReadOnlyList<VoceCarta> elenco) => elenco.FirstOrDefault(v => v.Principale);

    /// <summary>Gli stessi elementi che entrano nel saldo, uno per riga (il saldo iniziale non c'è), dal più recente:
    /// per data e poi per id, decrescenti. Carta normale: spese e trasferimenti dalla data del saldo iniziale. Fondo:
    /// le ricariche (+), le spese pagate dal fondo (−) e i trasferimenti della carta collegata, se c'è.</summary>
    public static IReadOnlyList<MovimentoCarta> Movimenti(VoceCarta voce, DatiCarte dati) => MovimentiDi(voce.Carta, voce.Fondo, dati);

    /// <summary>Per ogni persona (<see cref="MovimentoCarta.Chi"/>) quanto è entrato e quanto è uscito, da chi ha speso di più;
    /// chi non è noto, in fondo.</summary>
    public static IReadOnlyList<TotalePersona> PerPersona(IEnumerable<MovimentoCarta> movimenti)
        => movimenti.GroupBy(m => m.Chi)
            .Select(g => new TotalePersona(g.Key, g.Where(m => m.Importo > 0).Sum(m => m.Importo), g.Where(m => m.Importo < 0).Sum(m => -m.Importo)))
            .OrderByDescending(p => p.Uscite)
            .ThenBy(p => p.Chi is null)
            .ThenBy(p => p.Chi)
            .ToList();

    // Con un fondo (di una carta collegata o senza carta) le spese sono le ricariche e quelle pagate dal fondo, e i
    // trasferimenti non hanno filtro di data; senza, le spese con la carta e i trasferimenti dalla data del saldo iniziale.
    private static IReadOnlyList<MovimentoCarta> MovimentiDi(Card? carta, RecurringExpense? fondo, DatiCarte dati)
    {
        var movimenti = new List<MovimentoCarta>();

        if (fondo is not null)
        {
            foreach (var s in dati.Spese.Where(s => s.Kind == TipoMovimento.Spesa))
            {
                if (s.RecurringId == fondo.Id)
                    movimenti.Add(new(s.Id, s.SpentOn, s.Amount, TipoMovimentoCarta.Ricarica, s.PaidBy, s.Description));
                else if (s.FundId == fondo.Id)
                    movimenti.Add(new(s.Id, s.SpentOn, -s.Amount, TipoMovimentoCarta.Spesa, s.PaidBy, s.Description));
            }
        }
        else
        {
            foreach (var s in dati.Spese.Where(s => s.CardId == carta!.Id && s.Kind == TipoMovimento.Spesa && s.SpentOn.Date >= carta.OpeningBalanceOn.Date))
                movimenti.Add(new(s.Id, s.SpentOn, -s.Amount, TipoMovimentoCarta.Spesa, s.PaidBy, s.Description));
        }

        if (carta is not null)
        {
            foreach (var t in dati.Trasferimenti.Where(t => fondo is not null || t.TransferredOn.Date >= carta.OpeningBalanceOn.Date))
            {
                if (t.ToCardId == carta.Id)
                    movimenti.Add(new(t.Id, t.TransferredOn, t.Amount, TipoMovimentoCarta.TrasferimentoEntrata, t.CreatedBy, t.Note ?? ""));
                if (t.FromCardId == carta.Id)
                    movimenti.Add(new(t.Id, t.TransferredOn, -t.Amount, TipoMovimentoCarta.TrasferimentoUscita, t.CreatedBy, t.Note ?? ""));
            }
        }

        return movimenti.OrderByDescending(m => m.Data).ThenByDescending(m => m.Id).ToList();
    }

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
