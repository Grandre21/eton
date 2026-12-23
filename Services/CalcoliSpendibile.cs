using Eton.Models;

namespace Eton.Services;

/// <summary>La sottrazione «Puoi ancora spendere», con le sue voci: la cifra si deve poter rifare a mano.</summary>
public sealed record Spendibile(decimal Saldi, IReadOnlyList<Expense> Fisse, IReadOnlyList<PassaggioDovuto> Passaggi,
    IReadOnlyList<Expense> NonContate, DateTime FinoAl, DateTime SaldoControllatoIl)
{
    /// <summary>Le carte contate; il loro <see cref="VoceCarta.Saldo"/> comprende anche i movimenti con una data futura.</summary>
    public IReadOnlyList<VoceCarta> Carte { get; init; } = [];
    /// <summary>Soldi con una data futura: sono in <see cref="VoceCarta.Saldo"/> ma non nella cifra.</summary>
    public decimal NonArrivate { get; init; }
    /// <summary>Per carta contata, quello che c'è oggi: il saldo senza i movimenti con una data futura.</summary>
    public IReadOnlyDictionary<Guid, decimal> Adesso { get; init; } = new Dictionary<Guid, decimal>();
    /// <summary>Ciò che esce con una data futura ma non sta fra le voci (spese dopo fine mese, spostamenti fuori dalle carte contate): è già tolto da <see cref="Saldi"/>.</summary>
    public decimal AltreUsciteFuture => Adesso.Values.Sum() - Saldi;
    public decimal TotaleFisse => Fisse.Sum(f => f.Amount);
    public decimal TotalePassaggi => Passaggi.Sum(p => p.Importo);
    public decimal Cifra => Saldi - TotaleFisse - TotalePassaggi;
    public bool SottoZero => Cifra < 0;
}

/// <summary>
/// Quanto resta da spendere fino a fine mese: i saldi delle carte di pagamento, meno ciò che deve ancora uscire da loro.
/// Le entrate non ancora arrivate non si aggiungono. I limiti di spesa non entrano: sono un proposito, non soldi che escono.
/// </summary>
public static class CalcoliSpendibile
{
    /// <summary><c>null</c> se non c'è nessuna carta di pagamento attiva. <paramref name="righeMese"/> sono le righe del mese lette
    /// dai movimenti, per le spese senza carta che <paramref name="dati"/> non ha.</summary>
    public static Spendibile? Calcola(Guid spazioId, DatiCarte dati, DateTime oggi, IReadOnlyList<Expense>? righeMese = null)
    {
        var voci = CalcoliCarte.Elenco(spazioId, dati)
            .Where(v => v.Carta is { } c && CalcoliRicorrenti.CartaUsabile(c))
            .ToList();
        if (voci.Count == 0) return null;

        var carte = voci.ToDictionary(v => v.Carta!.Id, v => v.Carta!);
        var finoAl = CalcoliBudget.PrimoDelMese(oggi).AddMonths(1).AddDays(-1);

        // Prima del saldo iniziale un movimento, anche una volta scritto, non tocca il saldo.
        bool ToccaISaldi(Guid? cartaId, DateTime data)
            => cartaId is { } id && carte.TryGetValue(id, out var c) && !CalcoliCarte.PrimaDelSaldoIniziale(c, data);

        // I soldi con una data futura sono già nel saldo ma non ci sono ancora; fra due carte contate la somma non cambia.
        var nonArrivate = dati.Spese
                .Where(s => s.Kind == TipoMovimento.Entrata && s.SpentOn.Date > oggi.Date && ToccaISaldi(s.CardId, s.SpentOn))
                .Sum(s => s.Amount)
            + dati.Trasferimenti
                .Where(t => t.TransferredOn.Date > oggi.Date && ToccaISaldi(t.ToCardId, t.TransferredOn)
                    && !ToccaISaldi(t.FromCardId, t.TransferredOn))
                .Sum(t => t.Amount);

        // Da sempre: una scaduta non ancora scritta si deve ancora pagare, per quanto vecchia (il resto lo dice il watermark).
        var regole = dati.Regole.Where(r => r.SpaceId == spazioId && r.Kind == TipoMovimento.Spesa).ToList();
        // LeggiDatiAsync mette fra le spese anche le ricariche previste dei fondi (senza CreatedAt), e Fondi le prenderebbe per
        // già scritte. Una prevista con carta invece resta: è già tolta dal suo saldo, e fra le fisse si toglierebbe due volte.
        // Le spese senza carta e senza fondo LeggiDatiAsync non le porta: quelle con una data futura vengono da righeMese.
        var vere = dati.Spese
            .Concat((righeMese ?? []).Where(e => e.CardId is null && e.FundId is null && e.SpentOn.Date > oggi.Date))
            .Where(e => e.CreatedAt != default || e.CardId is not null)
            .DistinctBy(e => e.Id)
            .ToList();
        var periodo = CalcoliRicorrenti.Fondi(vere, regole, DateTime.MinValue, finoAl, oggi);
        var occorrenze = periodo.Righe.Where(e => periodo.Previste.Contains(e.Id))
            .Concat(periodo.InArrivo)
            .ToList();

        // Una spesa già scritta con una data futura è già tolta dal saldo: ci torna, e si mostra fra ciò che deve uscire.
        var future = vere.Where(e => e.SpaceId == spazioId && e.Kind == TipoMovimento.Spesa
            && e.SpentOn.Date > oggi.Date && e.SpentOn.Date <= finoAl).ToList();
        var rimesse = future.Where(e => ToccaISaldi(e.CardId, e.SpentOn)).ToList();

        static List<Expense> InOrdine(IEnumerable<Expense> righe)
            => righe.OrderBy(e => e.SpentOn)
                .ThenBy(e => SchemaCampi.ChiaveConfronto(e.Description), StringComparer.Ordinal)
                .ToList();

        var fisse = InOrdine(occorrenze.Where(e => ToccaISaldi(e.CardId, e.SpentOn)).Concat(rimesse));
        var nonContate = InOrdine(occorrenze.Where(e => e.CardId is not { } id || !carte.ContainsKey(id))
            .Concat(future.Where(e => e.CardId is null && e.FundId is null)));

        // Fra due carte di pagamento la somma non cambia: contano solo quelli che vanno in una sezione.
        var passaggi = CalcoliPassaggi.Dovuti(spazioId, dati, finoAl)
            .Where(p => p.Importo > 0
                && ToccaISaldi(p.Regola.FromCardId, p.Data)
                && dati.Carte.Any(c => c.Id == p.Regola.ToCardId && c.Kind != TipoCarta.Pagamento))
            .ToList();

        var controllatoIl = carte.Values.Min(ControllatoIl);

        return new Spendibile(voci.Sum(v => v.Saldo) - nonArrivate + rimesse.Sum(e => e.Amount), fisse, passaggi, nonContate,
            finoAl, controllatoIl)
        {
            Carte = voci, NonArrivate = nonArrivate,
            Adesso = voci.ToDictionary(v => v.Carta!.Id, v => CalcoliCarte.SaldoAFineDi(v.Carta!.Id, dati, oggi))
        };
    }

    /// <summary>Il giorno a cui risale il saldo della carta: l'ultimo allineamento, o il saldo iniziale.</summary>
    public static DateTime ControllatoIl(Card carta) => CalcoliCarte.GiornoAllineamento(carta) ?? carta.OpeningBalanceOn.Date;
}
