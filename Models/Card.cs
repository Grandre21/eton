using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace Eton.Models;

/// <summary>
/// Una carta dello spazio: solo il nome, di proposito nessun numero, IBAN o scadenza. Il saldo non è una colonna: lo
/// calcola <see cref="Services.CalcoliCarte"/> da saldo iniziale, trasferimenti, spese ed entrate.
/// </summary>
[Table("cards")]
public class Card : BaseModel
{
    // L'id nasce sul client, come in Expense.cs.
    [PrimaryKey("id", true)] public Guid Id { get; set; }

    // Il grant permette di deciderli solo in creazione: una carta non cambia spazio, saldo iniziale né fondo collegato.
    [Column("space_id", ignoreOnUpdate: true)] public Guid SpaceId { get; set; }
    // Null se l'account di chi l'ha creata non c'è più.
    [Column("created_by", ignoreOnUpdate: true)] public Guid? CreatedBy { get; set; }
    [Column("name")] public string Name { get; set; } = "";
    [Column("opening_balance", ignoreOnUpdate: true)] public decimal OpeningBalance { get; set; }
    // DateTime e non DateOnly: v. Expense.SpentOn per la catena di serializzazione e trimming.
    [Column("opening_balance_on", ignoreOnUpdate: true)] public DateTime OpeningBalanceOn { get; set; }

    // Le decide il database: la principale si sceglie e si toglie con un UPDATE, l'archiviazione la toglie da sola.
    [Column("is_primary", ignoreOnInsert: true)] public bool IsPrimary { get; set; }
    [Column("archived", ignoreOnInsert: true)] public bool Archived { get; set; }

    // La regola ricorrente con is_fund di cui questa carta è la vista: il saldo viene dal fondo.
    [Column("fund_id", ignoreOnUpdate: true)] public Guid? FundId { get; set; }

    // Il tipo di carta: una carta di pagamento, oppure una sezione (salvadanaio o investimento) dentro un'altra carta.
    [Column("kind")] public string Kind { get; set; } = TipoCarta.Pagamento;

    // La carta madre di una sezione, null per una carta di pagamento; il database ne vieta gli incroci incoerenti.
    [Column("parent_id")] public Guid? ParentId { get; set; }

    // La sezione di questa carta in cui mettere gli spiccioli delle spese (arrotondamento all'euro); null = nessuna.
    // Solo in update: una carta nuova non ha ancora sezioni, e il grant di insert non la comprende.
    [Column("roundup_to_id", ignoreOnInsert: true)] public Guid? SpiccioliVerso { get; set; }

    // Quanto vale oggi un investimento, scritto a mano, e il giorno a cui si riferisce; null = mai segnato. Non è un movimento: il
    // saldo resta il versato. Solo in update, come SpiccioliVerso: il grant di insert non le comprende.
    [Column("market_value", ignoreOnInsert: true)] public decimal? Valore { get; set; }
    // DateTime e non DateOnly: v. Expense.SpentOn per la catena di serializzazione e trimming.
    [Column("market_value_on", ignoreOnInsert: true)] public DateTime? ValoreAl { get; set; }
    // L'ultima volta che la carta è stata allineata (saldo o valore). L'ora la scrive il database: il client manda un valore
    // qualunque solo per dire «segnala adesso».
    [Column("aligned_at", ignoreOnInsert: true)] public DateTime? AllineataIl { get; set; }

    // La cifra che un salvadanaio vuole raggiungere, e il giorno entro cui; facoltative (null = nessuna) e solo di un salvadanaio.
    // Solo in update, come Valore: il grant di insert non le comprende.
    [Column("goal_amount", ignoreOnInsert: true)] public decimal? Obiettivo { get; set; }
    // DateTime e non DateOnly: v. Expense.SpentOn per la catena di serializzazione e trimming.
    [Column("goal_on", ignoreOnInsert: true)] public DateTime? ObiettivoEntro { get; set; }

    // Eliminata ma con movimenti: la riga resta solo perché i movimenti e i saldi delle altre carte non cambino. La scrive
    // delete_card, mai il client.
    [Column("deleted_at", ignoreOnInsert: true, ignoreOnUpdate: true)] public DateTime? EliminataIl { get; set; }

    // La versione si usa come filtro, mai come valore: la scrive il trigger, come in Expense.cs.
    [Column("version", ignoreOnInsert: true, ignoreOnUpdate: true)] public int Version { get; set; }
    [Column("created_at", ignoreOnInsert: true, ignoreOnUpdate: true)] public DateTime CreatedAt { get; set; }
    [Column("updated_at", ignoreOnInsert: true, ignoreOnUpdate: true)] public DateTime UpdatedAt { get; set; }
}

/// <summary>I valori di <see cref="Card.Kind"/>: gli stessi del vincolo del database.</summary>
public static class TipoCarta
{
    public const string Pagamento = "pagamento";
    public const string Risparmio = "risparmio";
    public const string Investimento = "investimento";
}
