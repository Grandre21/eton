using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace Eton.Models;

/// <summary>Un trasferimento di denaro fra due carte dello spazio, dall'esterno verso una carta o da una carta verso
/// l'esterno (un allineamento del saldo). Non si modifica: si annulla e si rifà.</summary>
[Table("card_transfers")]
public class CardTransfer : BaseModel
{
    // L'id nasce sul client, come in Expense.cs.
    [PrimaryKey("id", true)] public Guid Id { get; set; }

    // Nessuna colonna è aggiornabile: un trasferimento sbagliato si annulla.
    [Column("space_id", ignoreOnUpdate: true)] public Guid SpaceId { get; set; }
    // Null = soldi che arrivano da fuori.
    [Column("from_card_id", ignoreOnUpdate: true)] public Guid? FromCardId { get; set; }
    // Null = soldi che escono verso fuori (un allineamento del saldo); mai entrambe null.
    [Column("to_card_id", ignoreOnUpdate: true)] public Guid? ToCardId { get; set; }
    [Column("amount", ignoreOnUpdate: true)] public decimal Amount { get; set; }
    // DateTime e non DateOnly: v. Expense.SpentOn per la catena di serializzazione e trimming.
    [Column("transferred_on", ignoreOnUpdate: true)] public DateTime TransferredOn { get; set; }
    [Column("note", ignoreOnUpdate: true)] public string? Note { get; set; }
    // Null se l'account di chi l'ha fatto non c'è più.
    [Column("created_by", ignoreOnUpdate: true)] public Guid? CreatedBy { get; set; }
    // Il passaggio ricorrente che l'ha generato e il suo periodo; null per un trasferimento a mano, che non li invia. Quello
    // generato li scrive con un modello a parte (PassaggiRepository.TrasferimentoGenerato).
    [Column("rule_id", ignoreOnInsert: true, ignoreOnUpdate: true)] public Guid? RuleId { get; set; }
    [Column("rule_period", ignoreOnInsert: true, ignoreOnUpdate: true)] public DateTime? RulePeriod { get; set; }
    [Column("created_at", ignoreOnInsert: true, ignoreOnUpdate: true)] public DateTime CreatedAt { get; set; }
}
