using Eton.Models;

namespace Eton.Services;

/// <summary>Ciò che l'intervista legge e scrive; il vero è <see cref="ArchivioIntervista"/>.</summary>
public interface IArchivioIntervista
{
    Task<DatiIntervista> LeggiAsync(Guid spazioId);
    Task<Card> CreaContoAsync(Guid spazioId, Guid autore, string nome, decimal saldo, DateTime oggi);
    Task<bool> ScegliPrincipaleAsync(Guid spazioId, Guid cartaId);
    Task<bool> RinominaContoAsync(Card letta, string nome);
    Task CorreggiSaldoAsync(Guid spazioId, Guid autore, Guid cartaId, decimal differenza, DateTime oggi);
    /// <summary>Archivia, poi elimina.</summary>
    Task TogliContoAsync(Card letta);
    Task<RecurringExpense> CreaRegolaAsync(Guid spazioId, Guid autore, DatiRegola dati);
    Task SegnaPrimaAsync(RecurringExpense regola, DateTime periodo, DateTime data);
    Task<bool> SalvaRegolaAsync(RecurringExpense letta, DatiRegola dati);
    /// <summary>Con i suoi movimenti.</summary>
    Task<bool> TogliRegolaAsync(Guid regolaId);
}

/// <summary>
/// Le scritture dell'intervista, uno per apertura e una per volta. Ogni metodo rilegge, scrive solo la differenza e torna i dati
/// riletti dopo. Le eccezioni risalgono e si può riprovare: la voce resta senza regola, o com'era, salvo che la regola appena
/// scritta non si riesca a togliere. <paramref name="legate"/> sono le regole già date alle voci dello stato.
/// </summary>
public sealed class ScrittoreIntervista(IArchivioIntervista archivio, IEnumerable<Guid> legate)
{
    private readonly SemaphoreSlim _turno = new(1);

    // Le regole già date a una voce: un'altra voce uguale non se le riprende.
    private readonly HashSet<Guid> _legate = [.. legate];

    // Le regole create in questa apertura.
    private readonly HashSet<Guid> _create = [];

    /// <summary>Le regole create in questa apertura: per <see cref="Intervista.Riallinea"/> non sono ancora partite.</summary>
    public IReadOnlySet<Guid> Create => _create;

    public Task<DatiIntervista> SalvaContoAsync(Guid spazioId, Guid autore, ContoScritto c, DateTime oggi)
        => UnaPerVolta(spazioId, async dati =>
        {
            var carte = dati.Carte.Carte;
            var vive = CalcoliRicorrenti.CarteSceglibili(spazioId, carte);
            if (c.Carta is { } scritta && vive.All(x => x.Id != scritta)) c.Carta = null;

            c.Carta ??= Intervista.Ritrovata(c, autore, vive)?.Id;
            if (Intervista.ErroreConto(c, autore, carte) is not null) return;

            CalcoliCarte.ProvaSaldo(c.Importo, out var saldo);
            var carta = vive.FirstOrDefault(x => x.Id == c.Carta);
            if (carta is null)
            {
                carta = await archivio.CreaContoAsync(spazioId, autore, CalcoliCarte.NomeDaSalvare(c.Nome), saldo, oggi);
                c.Carta = carta.Id;
            }
            else
            {
                var nome = CalcoliCarte.NomeDaSalvare(c.Nome, carta.Name);
                if (nome != carta.Name && !await archivio.RinominaContoAsync(carta, nome))
                    throw new InvalidOperationException("Il nome del conto non è stato salvato.");
                var differenza = CalcoliCarte.DifferenzaAllineamento(carta.Id, dati.Carte, oggi, saldo);
                if (differenza != 0)
                    await archivio.CorreggiSaldoAsync(spazioId, autore, carta.Id, differenza, oggi);
            }

            if (!carte.Any(x => x.SpaceId == spazioId && x.IsPrimary && !x.Archived && x.EliminataIl is null)
                && !await archivio.ScegliPrincipaleAsync(spazioId, carta.Id))
                throw new InvalidOperationException("Il conto non è diventato il principale.");
        });

    public Task<DatiIntervista> SalvaVoceAsync(Guid spazioId, Guid autore, VoceMensile v, DateTime oggi)
        => UnaPerVolta(spazioId, async dati =>
        {
            if (v.Regola is { } gia) _legate.Add(gia);
            var principale = CalcoliRicorrenti.CarteSceglibili(spazioId, dati.Carte.Carte).FirstOrDefault(x => x.IsPrimary)?.Id;

            if (dati.Carte.Regole.FirstOrDefault(r => r.Id == v.Regola) is { } letta)
                await AggiornaAsync(spazioId, autore, v, letta, principale, dati, oggi);
            else
                await RiprendiOCreaAsync(spazioId, autore, v, principale, v.Categoria, dati, oggi);
        });

    private async Task AggiornaAsync(Guid spazioId, Guid autore, VoceMensile v, RecurringExpense letta, Guid? principale,
        DatiIntervista dati, DateTime oggi)
    {
        var partita = Partita(letta, dati, oggi);
        if (Intervista.Manca(v, oggi) != MancaVoce.Niente)
        {
            // Una regola che l'intervista non ha scritto resta anche se la voce è a metà.
            if (v.Creata && !partita) await Togli(v, letta.Id);
            return;
        }

        // Un fondo non ha mai una carta; una regola non scritta dall'intervista tiene quella che ha, anche nessuna.
        var carta = letta.IsFund ? null : letta.CardId ?? (v.Creata ? principale : null);
        Denaro.Prova(v.Importo, out var importo);
        var nome = v.Nome.Trim();

        // Solo una regola dell'intervista non ancora partita può spostare l'inizio e rifare il suo movimento.
        var quando = v.Creata && !partita ? Intervista.Quando(v, oggi, SaldoDal(dati, carta)) : null;
        var movimento = dati.Movimenti.FirstOrDefault(m => m.RecurringId == letta.Id)?.SpentOn.Date;
        var stessoInizio = quando is null || quando.Inizio == letta.StartsOn.Date;
        if (letta.Amount == importo && letta.Description == nome && letta.DayOfMonth == v.Giorno && letta.CardId == carta
            && stessoInizio && (quando is null || movimento == quando.SegnaSubito))
            return;

        if (stessoInizio && (quando is null || (movimento is null && quando.SegnaSubito is null)))
        {
            var nuovi = new DatiRegola(importo, nome, letta.Category, letta.EveryMonths, v.Giorno, letta.StartsOn,
                letta.Installments, letta.PlanTotal, letta.Kind, letta.IsFund, carta);
            if (!await archivio.SalvaRegolaAsync(letta, nuovi))
                throw new InvalidOperationException("La regola non è stata salvata.");
            return;
        }

        // Rifatta, resta sulla carta e nella categoria che aveva.
        await Togli(v, letta.Id);
        await RiprendiOCreaAsync(spazioId, autore, v, carta, letta.Category, dati, oggi);
    }

    private async Task RiprendiOCreaAsync(Guid spazioId, Guid autore, VoceMensile v, Guid? carta, string categoria,
        DatiIntervista dati, DateTime oggi)
    {
        (v.Regola, v.Creata) = (null, false);
        var saldoDal = SaldoDal(dati, carta);
        if (Intervista.Regola(v, oggi, carta, saldoDal) is not { } daScrivere) return;
        var prima = Intervista.Quando(v, oggi, saldoDal)!;

        // La risposta di una creazione può essersi persa: la regola identica c'è già e si riprende.
        var chiave = SchemaCampi.ChiaveConfronto(daScrivere.Descrizione);
        var regola = dati.Carte.Regole.FirstOrDefault(r => !_legate.Contains(r.Id) && r.PaidBy == autore && r.Kind == daScrivere.Kind
            && r.Amount == daScrivere.Importo && r.DayOfMonth == daScrivere.Giorno
            && r.EveryMonths == 1 && r.Installments is null && !r.IsFund && r.StartsOn.Date == daScrivere.Inizio.Date
            && SchemaCampi.ChiaveConfronto(r.Description) == chiave && CalcoliRicorrenti.Prossima(r, oggi) is not null);
        var ripresa = regola is not null;
        if (regola is null)
        {
            regola = await archivio.CreaRegolaAsync(spazioId, autore, daScrivere with { Categoria = categoria });
            _create.Add(regola.Id);
        }

        (v.Regola, v.Creata) = (regola.Id, true);

        // Su una regola già partita non si scrive.
        if (prima.SegnaSubito is { } data && !Intervista.Partita(regola, dati.Movimenti, oggi))
        {
            try
            {
                await archivio.SegnaPrimaAsync(regola, prima.Inizio, data);
            }
            catch
            {
                if (ripresa)
                {
                    // C'era già: non si toglie, e riprovando si riprende.
                    (v.Regola, v.Creata) = (null, false);
                }
                else
                {
                    try
                    {
                        await Togli(v, regola.Id);
                    }
                    catch (Exception ex)
                    {
                        // La regola è rimasta: resta della voce, e riprovando si rifà.
                        Diagnostica.ErroreGestito($"[Intervista] Regola senza il suo movimento non tolta: {ex.Message}");
                        _legate.Add(regola.Id);
                    }
                }

                throw;
            }
        }

        _legate.Add(regola.Id);
    }

    public Task<DatiIntervista> TogliVoceAsync(Guid spazioId, VoceMensile v, DateTime oggi)
        => UnaPerVolta(spazioId, async dati =>
        {
            if (dati.Carte.Regole.FirstOrDefault(r => r.Id == v.Regola) is not { } letta)
                (v.Regola, v.Creata) = (null, false);
            else if (!Partita(letta, dati, oggi))
                await Togli(v, letta.Id);
        });

    public Task<DatiIntervista> TogliContoAsync(Guid spazioId, ContoScritto c)
        => UnaPerVolta(spazioId, async dati =>
        {
            if (dati.Carte.Carte.FirstOrDefault(x => x.Id == c.Carta) is { } carta)
            {
                if (!PuoTogliereConto(carta.Id, dati)) return;
                await archivio.TogliContoAsync(carta);
            }

            c.Carta = null;
        });

    public static bool PuoTogliereConto(Guid cartaId, DatiIntervista dati)
        => dati.Carte.Carte.Any(c => c.Id == cartaId && !c.IsPrimary)
            && !dati.Carte.Carte.Any(c => c.ParentId == cartaId)
            && !dati.Carte.Spese.Any(e => e.CardId == cartaId)
            && !dati.Carte.Trasferimenti.Any(t => t.FromCardId == cartaId || t.ToCardId == cartaId)
            && !dati.Carte.Passaggi.Any(p => p.FromCardId == cartaId || p.ToCardId == cartaId)
            && !dati.Carte.Regole.Any(r => r.CardId == cartaId);

    private async Task Togli(VoceMensile v, Guid regolaId)
    {
        if (!await archivio.TogliRegolaAsync(regolaId))
            throw new InvalidOperationException("La regola non è stata tolta.");
        (v.Regola, v.Creata) = (null, false);
    }

    // Ciò che è stato creato in questa apertura non è «partito»: si può ancora rifare o togliere.
    private bool Partita(RecurringExpense regola, DatiIntervista dati, DateTime oggi)
        => !_create.Contains(regola.Id) && Intervista.Partita(regola, dati.Movimenti, oggi);

    private static DateTime? SaldoDal(DatiIntervista dati, Guid? carta)
        => dati.Carte.Carte.FirstOrDefault(c => c.Id == carta)?.OpeningBalanceOn;

    private async Task<DatiIntervista> UnaPerVolta(Guid spazioId, Func<DatiIntervista, Task> scrivi)
    {
        await _turno.WaitAsync();
        try
        {
            await scrivi(await archivio.LeggiAsync(spazioId));
            return await archivio.LeggiAsync(spazioId);
        }
        finally
        {
            _turno.Release();
        }
    }
}
