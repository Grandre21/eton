using Eton.Models;

namespace Eton.Services;

/// <summary>Tutto ciò che serve a calcolare le carte di uno spazio, già letto: carte, regole ricorrenti (da cui i fondi),
/// trasferimenti e le spese che toccano le carte o i fondi.</summary>
public sealed record DatiCarte(IReadOnlyList<Card> Carte, IReadOnlyList<RecurringExpense> Regole,
    IReadOnlyList<CardTransfer> Trasferimenti, IReadOnlyList<Expense> Spese);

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
    /// ricarica è arrivata; prima, le spese già fatte lo portano sotto zero.</summary>
    public static IReadOnlyList<VoceCarta> Elenco(Guid spazioId, DatiCarte dati, bool conArchiviate = false)
    {
        decimal SaldoDi(Card? carta, RecurringExpense? fondo)
            => (carta?.OpeningBalance ?? 0) + MovimentiDi(carta, fondo, dati).Sum(m => m.Importo);

        var voci = new List<VoceCarta>();
        foreach (var carta in dati.Carte.Where(c => c.SpaceId == spazioId && (conArchiviate || !c.Archived)))
        {
            var fondo = carta.FundId is { } f ? dati.Regole.FirstOrDefault(r => r.Id == f) : null;
            voci.Add(new VoceCarta(carta, fondo, SaldoDi(carta, fondo)));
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
}
