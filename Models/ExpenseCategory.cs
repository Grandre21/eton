using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace Eton.Models;

[Table("expense_categories")]
public class ExpenseCategory : BaseModel
{
    // L'id nasce sul client, come in Expense.cs.
    [PrimaryKey("id", true)] public Guid Id { get; set; }

    // Il database non ammette UPDATE dal client: il nome cambia solo con rename_expense_category.
    [Column("space_id", ignoreOnUpdate: true)] public Guid SpaceId { get; set; }
    [Column("created_by", ignoreOnUpdate: true)] public Guid CreatedBy { get; set; }
    [Column("name", ignoreOnUpdate: true)] public string Name { get; set; } = "";

    [Column("created_at", ignoreOnInsert: true, ignoreOnUpdate: true)] public DateTime CreatedAt { get; set; }
}
