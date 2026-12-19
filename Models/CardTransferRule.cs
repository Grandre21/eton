using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace Eton.Models;

/// <summary>
/// Un passaggio ricorrente fra due carte: a ogni scadenza il client scrive un <see cref="CardTransfer"/> legato alla regola
/// (<see cref="CardTransfer.RuleId"/>), una volta sola per periodo. Lo calcola <see cref="Services.CalcoliPassaggi"/>.
/// </summary>
[Table("card_transfer_rules")]
public class CardTransferRule : BaseModel
{
    // L'id nasce sul client, come in Expense.cs.
    [PrimaryKey("id", true)] public Guid Id { get; set; }

    // Il grant permette di deciderli solo in creazione: una regola non cambia spazio, autore né carte.
    [Column("space_id", ignoreOnUpdate: true)] public Guid SpaceId { get; set; }
    // Null se l'account di chi l'ha creata non c'è più.
    [Column("created_by", ignoreOnUpdate: true)] public Guid? CreatedBy { get; set; }
    [Column("from_card_id", ignoreOnUpdate: true)] public Guid FromCardId { get; set; }
    [Column("to_card_id", ignoreOnUpdate: true)] public Guid ToCardId { get; set; }

    // Un valore di ModoPassaggio: «fisso» passa Amount, «rabbocco» passa quanto manca ad Amount sulla carta di arrivo.
    [Column("mode")] public string Mode { get; set; } = ModoPassaggio.Fisso;
    [Column("amount")] public decimal Amount { get; set; }

    // Un valore di CadenzaPassaggio; il giorno del mese vale solo per la mensile, quello della settimana (1 = lunedì … 7) solo per la settimanale.
    [Column("cadence")] public string Cadence { get; set; } = CadenzaPassaggio.Mensile;
    [Column("day_of_month")] public int? DayOfMonth { get; set; }
    [Column("weekday")] public int? Weekday { get; set; }
    // Ogni quante settimane, per la cadenza settimanale: 1 o 2 (il ritmo parte da StartsOn). Per la mensile è sempre 1.
    [Column("interval_weeks")] public int IntervalWeeks { get; set; } = 1;

    // DateTime e non DateOnly: v. Expense.SpentOn per la catena di serializzazione e trimming.
    [Column("starts_on")] public DateTime StartsOn { get; set; }
    [Column("note")] public string? Note { get; set; }

    // L'inizio dell'ultimo periodo generato: lo avanza il client dopo aver scritto i trasferimenti.
    [Column("materialized_through", ignoreOnInsert: true)] public DateTime? MaterializedThrough { get; set; }

    // La versione si usa come filtro, mai come valore: la scrive il trigger, come in Expense.cs.
    [Column("version", ignoreOnInsert: true, ignoreOnUpdate: true)] public int Version { get; set; }
    [Column("created_at", ignoreOnInsert: true, ignoreOnUpdate: true)] public DateTime CreatedAt { get; set; }
    [Column("updated_at", ignoreOnInsert: true, ignoreOnUpdate: true)] public DateTime UpdatedAt { get; set; }
}

/// <summary>I valori di <see cref="CardTransferRule.Mode"/>: gli stessi del vincolo del database.</summary>
public static class ModoPassaggio
{
    public const string Fisso = "fisso";
    public const string Rabbocco = "rabbocco";
}

/// <summary>I valori di <see cref="CardTransferRule.Cadence"/>: gli stessi del vincolo del database.</summary>
public static class CadenzaPassaggio
{
    public const string Mensile = "mensile";
    public const string Settimanale = "settimanale";
}
