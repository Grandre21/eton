using Eton.Models;

namespace Eton.Services;

/// <summary>La sottrazione «Puoi ancora spendere», con le sue voci: la cifra si deve poter rifare a mano.</summary>
public sealed record Spendibile(decimal Saldi, IReadOnlyList<Expense> Fisse, IReadOnlyList<PassaggioDovuto> Passaggi,
    IReadOnlyList<Expense> NonContate, DateTime FinoAl, DateTime SaldoControllatoIl)
{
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
    /// <summary><c>null</c> se non c'è nessuna carta di pagamento attiva.</summary>
    public static Spendibile? Calcola(Guid spazioId, DatiCarte dati, DateTime oggi)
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
        var vere = dati.Spese.Where(e => e.CreatedAt != default || e.CardId is not null).ToList();
        var periodo = CalcoliRicorrenti.Fondi(vere, regole, DateTime.MinValue, finoAl, oggi);
        var occorrenze = periodo.Righe.Where(e => periodo.Previste.Contains(e.Id))
            .Concat(periodo.InArrivo)
            .OrderBy(e => e.SpentOn)
            .ThenBy(e => SchemaCampi.ChiaveConfronto(e.Description), StringComparer.Ordinal)
            .ToList();

        var fisse = occorrenze.Where(e => ToccaISaldi(e.CardId, e.SpentOn)).ToList();
        var nonContate = occorrenze.Where(e => e.CardId is not { } id || !carte.ContainsKey(id)).ToList();

        // Fra due carte di pagamento la somma non cambia: contano solo quelli che vanno in una sezione.
        var passaggi = CalcoliPassaggi.Dovuti(spazioId, dati, finoAl)
            .Where(p => p.Importo > 0
                && ToccaISaldi(p.Regola.FromCardId, p.Data)
                && dati.Carte.Any(c => c.Id == p.Regola.ToCardId && c.Kind != TipoCarta.Pagamento))
            .ToList();

        var controllatoIl = carte.Values.Min(c => CalcoliCarte.GiornoAllineamento(c) ?? c.OpeningBalanceOn.Date);

        return new Spendibile(voci.Sum(v => v.Saldo) - nonArrivate, fisse, passaggi, nonContate, finoAl, controllatoIl);
    }
}
