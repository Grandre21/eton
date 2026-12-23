using Eton.Models;
using Supabase.Postgrest;
using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace Eton.Services;

/// <summary>I dati di un passaggio ricorrente per <see cref="PassaggiRepository.CreaAsync"/> e
/// <see cref="PassaggiRepository.SalvaAsync"/>. Le carte non sono qui: si danno solo in creazione. Giorno vale per la
/// cadenza mensile, GiornoSettimana (1 = lunedì … 7) per la settimanale: l'altro è null. Settimane (1 o 2) è ogni quante
/// settimane, solo per la settimanale (il ritmo parte da Inizio): per la mensile vale 1.</summary>
public sealed record DatiPassaggio(string Modo, decimal Importo, string Cadenza, int? Giorno, int? GiornoSettimana, DateTime Inizio, string? Nota, int Settimane = 1);

/// <summary>
/// Accesso ai passaggi ricorrenti fra carte e alla loro generazione. Come <see cref="RecurringExpenseRepository"/>: ogni
/// metodo riparte da <see cref="SupabaseService.GetClientAsync"/> e non tiene mai il client in un campo.
/// Nessun controllo di autorizzazione qui dentro: lo fa la RLS.
/// </summary>
public class PassaggiRepository
{
    private readonly SupabaseService _supabase;

    public PassaggiRepository(SupabaseService supabase) => _supabase = supabase;

    /// <summary>I passaggi di uno spazio, dal modificato più di recente.</summary>
    public async Task<IReadOnlyList<CardTransferRule>> ElencaAsync(Guid spazioId)
    {
        var client = await _supabase.GetClientAsync();
        var risposta = await client.From<CardTransferRule>()
            .Where(r => r.SpaceId == spazioId)
            .Order("updated_at", Constants.Ordering.Descending)
            .Get();
        return risposta.Models;
    }

    public async Task<CardTransferRule?> LeggiAsync(Guid id)
    {
        var client = await _supabase.GetClientAsync();
        var risposta = await client.From<CardTransferRule>().Where(r => r.Id == id).Get();
        return risposta.Models.FirstOrDefault();
    }

    /// <summary>Crea un passaggio. Con <paramref name="id"/> chi chiama sceglie la chiave, per riconoscere una scrittura
    /// ripetuta; senza, l'id lo genera questo metodo.</summary>
    public async Task<CardTransferRule> CreaAsync(Guid spazioId, Guid autore, Guid daCarta, Guid aCarta, DatiPassaggio dati, Guid? id = null)
    {
        if (daCarta == aCarta)
            throw new ArgumentException("Un passaggio va da una carta a un'altra.", nameof(aCarta));
        ControllaCadenza(dati);
        var client = await _supabase.GetClientAsync();
        var risposta = await client.From<CardTransferRule>().Insert(new CardTransferRule
        {
            Id = id ?? Guid.NewGuid(), SpaceId = spazioId, CreatedBy = autore, FromCardId = daCarta, ToCardId = aCarta,
            Mode = dati.Modo, Amount = dati.Importo, Cadence = dati.Cadenza, DayOfMonth = dati.Giorno, Weekday = dati.GiornoSettimana,
            IntervalWeeks = dati.Settimane, StartsOn = ExpenseRepository.PerIlDatabase(dati.Inizio), Note = NotaPulita(dati.Nota)
        });
        return risposta.Models.FirstOrDefault()
            ?? throw new InvalidOperationException("Il database non ha restituito il passaggio appena creato.");
    }

    /// <summary>Salva, ma solo se nessuno ha scritto dopo di te: la versione di <paramref name="letta"/> entra come FILTRO, come
    /// in <see cref="RecurringExpenseRepository.SalvaAsync"/>. Le carte non si cambiano. Zero righe toccate: Sparita, Conflitto
    /// o Rifiutata (stessa finestra di imprecisione di <see cref="ExpenseRepository.SalvaAsync"/>). Il generatore avanza la
    /// versione da solo (materialized_through): vedi <see cref="SalvaSopraIlGeneratore"/>.</summary>
    public async Task<RisultatoSalvataggio<CardTransferRule>> SalvaAsync(CardTransferRule letta, DatiPassaggio dati)
    {
        ControllaCadenza(dati);
        var client = await _supabase.GetClientAsync();

        async Task<CardTransferRule?> Scrivi(int versione)
        {
            var risposta = await client.From<CardTransferRule>()
                .Where(r => r.Id == letta.Id && r.Version == versione)
                .Set(r => r.Mode, dati.Modo)
                .Set(r => r.Amount, dati.Importo)
                .Set(r => r.Cadence, dati.Cadenza)
                .Set(r => r.DayOfMonth!, dati.Giorno)
                .Set(r => r.Weekday!, dati.GiornoSettimana)
                .Set(r => r.IntervalWeeks, dati.Settimane)
                .Set(r => r.StartsOn, ExpenseRepository.PerIlDatabase(dati.Inizio))
                .Set(r => r.Note!, NotaPulita(dati.Nota))
                .Update();
            return risposta.Models.FirstOrDefault();
        }

        return await SalvaSopraIlGeneratore(letta, Scrivi, () => LeggiAsync(letta.Id));
    }

    /// <summary>La generazione dei movimenti scrive materialized_through e il trigger alza la versione: la regola in memoria ha
    /// quella vecchia e il primo salvataggio andrebbe in conflitto da solo. Se la regola riletta ha lo stesso contenuto di
    /// <paramref name="letta"/> (<see cref="CalcoliPassaggi.StessaRegola"/>) si ritenta una volta con la sua versione; il filtro di
    /// versione c'è sempre, quindi una modifica altrui resta un Conflitto. Mai più di due scritture. Regola assente → Sparita;
    /// stessa versione dopo una scrittura a vuoto → Rifiutata.</summary>
    internal static async Task<RisultatoSalvataggio<CardTransferRule>> SalvaSopraIlGeneratore(CardTransferRule letta,
        Func<int, Task<CardTransferRule?>> scrivi, Func<Task<CardTransferRule?>> rileggi)
    {
        var esito = await Prova(letta.Version);
        return esito is { Esito: EsitoSalvataggio.Conflitto, Aggiornata: { } attuale } && CalcoliPassaggi.StessaRegola(letta, attuale)
            ? await Prova(attuale.Version)
            : esito;

        async Task<RisultatoSalvataggio<CardTransferRule>> Prova(int versione)
        {
            if (await scrivi(versione) is { } scritta) return new(EsitoSalvataggio.Salvata, scritta);
            if (await rileggi() is not { } riletta) return new(EsitoSalvataggio.Sparita, null);
            return new(riletta.Version == versione ? EsitoSalvataggio.Rifiutata : EsitoSalvataggio.Conflitto, riletta);
        }
    }

    /// <summary>Elimina. False se la RLS ha rifiutato. I trasferimenti già generati restano (la chiave esterna li stacca).
    /// Le due letture distinguono "non trovata" da "filtrata dalla RLS": v. <see cref="ExpenseRepository.EliminaAsync"/>.</summary>
    public async Task<bool> EliminaAsync(Guid id)
    {
        var client = await _supabase.GetClientAsync();

        var prima = await client.From<CardTransferRule>().Where(r => r.Id == id).Get();
        if (prima.Models.Count == 0) return false;

        await client.From<CardTransferRule>().Where(r => r.Id == id).Delete();

        var dopo = await client.From<CardTransferRule>().Where(r => r.Id == id).Get();
        return dopo.Models.Count == 0;
    }

    /// <summary>Scrive i trasferimenti dovuti fino a <paramref name="oggi"/> (v. <see cref="CalcoliPassaggi.Dovuti"/>) e ritorna
    /// quelli scritti, da aggiungere ai dati senza rileggerli. L'autore è l'utente corrente: senza una sessione non scrive. Una
    /// regola per volta, ciascuna nel proprio try/catch, come <see cref="ExpenseRepository"/> per le occorrenze ricorrenti.</summary>
    public async Task<IReadOnlyList<CardTransfer>> GeneraAsync(Guid spazioId, DatiCarte dati, DateTime oggi)
    {
        IReadOnlyList<PassaggioDovuto> dovuti;
        try
        {
            dovuti = CalcoliPassaggi.Dovuti(spazioId, dati, oggi);
        }
        catch (Exception ex)
        {
            // Una regola con dati incoerenti lancia: le carte si leggono comunque, senza passaggi generati.
            Diagnostica.ErroreGestito($"[Passaggi] Passaggi dovuti non calcolati: {ex.Message}");
            return [];
        }
        if (dovuti.Count == 0) return [];

        var client = await _supabase.GetClientAsync();
        // Come ExpenseRepository.MaterializzaAsync: l'identità si legge dal client già in mano.
        if (!Guid.TryParse(client.Auth.CurrentSession?.User?.Id, out var io)) return [];

        var scritti = new List<CardTransfer>();
        foreach (var gruppo in dovuti.GroupBy(d => d.Regola))
        {
            try
            {
                var righe = gruppo.Where(d => d.Importo > 0).Select(d => new TrasferimentoGenerato
                {
                    Id            = Guid.NewGuid(),
                    SpaceId       = spazioId,
                    FromCardId    = d.Regola.FromCardId,
                    ToCardId      = d.Regola.ToCardId,
                    Amount        = d.Importo,
                    TransferredOn = ExpenseRepository.PerIlDatabase(d.Data),
                    Note          = CalcoliPassaggi.NotaGenerata(d.Regola),
                    CreatedBy     = io,
                    RuleId        = d.Regola.Id,
                    RulePeriod    = ExpenseRepository.PerIlDatabase(d.Periodo)
                }).ToList();

                // OnConflict e IgnoreDuplicates per lo stesso motivo delle occorrenze ricorrenti: v. OccorrenzaRicorrente.
                if (righe.Count > 0)
                    await client.From<TrasferimentoGenerato>().Upsert(righe, new QueryOptions
                    {
                        OnConflict = "rule_id,rule_period",
                        DuplicateResolution = QueryOptions.DuplicateResolutionType.IgnoreDuplicates,
                        Returning = QueryOptions.ReturnType.Minimal
                    });

                // Prima i trasferimenti, poi il watermark: se il watermark fallisce, al giro dopo gli inserimenti si ripetono
                // e il vincolo unico li ignora. Nessun filtro di versione, come RecurringExpenseRepository.AvanzaWatermarkAsync.
                var ultimo = gruppo.Last().Periodo;
                await ScriviWatermarkAsync(client, gruppo.Key.Id, ultimo);
                gruppo.Key.MaterializedThrough = ultimo;

                scritti.AddRange(righe.Select(r => new CardTransfer
                {
                    Id = r.Id, SpaceId = r.SpaceId, FromCardId = r.FromCardId, ToCardId = r.ToCardId, Amount = r.Amount,
                    TransferredOn = r.TransferredOn, Note = r.Note, CreatedBy = r.CreatedBy, RuleId = r.RuleId, RulePeriod = r.RulePeriod
                }));
            }
            catch (Exception ex)
            {
                Diagnostica.ErroreGestito($"[Passaggi] Trasferimenti non scritti per una regola: {ex.Message}");
            }
        }
        return scritti;
    }

    /// <summary>Porta avanti il watermark delle regole ferme di <paramref name="cartaId"/> fino all'ultimo periodo trascorso (v.
    /// <see cref="CalcoliPassaggi.DaSaltare"/>), da chiamare prima di riattivare la carta. Nessun try/catch: se una scrittura
    /// fallisce l'errore risale e la carta resta archiviata.</summary>
    public async Task SaltaFermiAsync(Guid spazioId, Guid cartaId, IReadOnlyList<Card> carte, DateTime oggi)
    {
        var regole = await ElencaAsync(spazioId);
        var client = await _supabase.GetClientAsync();
        foreach (var (regola, periodo) in CalcoliPassaggi.DaSaltare(cartaId, regole, carte, oggi))
            await ScriviWatermarkAsync(client, regola.Id, periodo);
    }

    private static Task ScriviWatermarkAsync(SupabaseClient client, Guid regolaId, DateTime periodo)
        => client.From<CardTransferRule>()
            .Where(r => r.Id == regolaId)
            .Set(r => r.MaterializedThrough!, ExpenseRepository.PerIlDatabase(periodo))
            .Update();

    // Due call-site (creazione e salvataggio): il giorno giusto per la cadenza, l'altro null, negli stessi intervalli dei check.
    private static void ControllaCadenza(DatiPassaggio dati)
    {
        var coerente = dati.Cadenza switch
        {
            CadenzaPassaggio.Mensile => dati.Giorno is >= 1 and <= 31 && dati.GiornoSettimana is null && dati.Settimane == 1,
            CadenzaPassaggio.Settimanale => dati.GiornoSettimana is >= 1 and <= 7 && dati.Giorno is null && dati.Settimane is 1 or 2,
            _ => false
        };
        if (!coerente)
            throw new ArgumentException("Il giorno non è coerente con la cadenza del passaggio.", nameof(dati));
    }

    private static string? NotaPulita(string? nota) => string.IsNullOrWhiteSpace(nota) ? null : nota.Trim();
}

/// <summary>Modello di sola scrittura dei trasferimenti generati dai passaggi ricorrenti: esiste per lo stesso motivo di
/// <see cref="OccorrenzaRicorrente"/> (un <c>Upsert&lt;CardTransfer&gt;</c> ometterebbe le colonne con <c>IgnoreOnUpdate</c>,
/// e <see cref="CardTransfer"/> le ha tutte). Le colonne sono quelle del grant INSERT di card_transfers; nessun flag ignore.
/// Non si legge mai con questo tipo.</summary>
[Table("card_transfers")]
internal sealed class TrasferimentoGenerato : BaseModel
{
    [PrimaryKey("id", true)] public Guid Id { get; set; }
    [Column("space_id")] public Guid SpaceId { get; set; }
    [Column("from_card_id")] public Guid? FromCardId { get; set; }
    [Column("to_card_id")] public Guid ToCardId { get; set; }
    [Column("amount")] public decimal Amount { get; set; }
    [Column("transferred_on")] public DateTime TransferredOn { get; set; }
    [Column("note")] public string? Note { get; set; }
    [Column("created_by")] public Guid? CreatedBy { get; set; }
    [Column("rule_id")] public Guid? RuleId { get; set; }
    [Column("rule_period")] public DateTime? RulePeriod { get; set; }
}
