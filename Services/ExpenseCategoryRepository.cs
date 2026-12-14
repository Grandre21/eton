using Eton.Models;
using Supabase.Postgrest;

namespace Eton.Services;

/// <summary>Come BudgetRepository: client ripreso a ogni metodo; l'autorizzazione e i tetti sul nome spettano al database.</summary>
public class ExpenseCategoryRepository
{
    private readonly SupabaseService _supabase;
    public ExpenseCategoryRepository(SupabaseService supabase) => _supabase = supabase;

    public async Task<IReadOnlyList<ExpenseCategory>> ElencaAsync(Guid spazioId)
    {
        var client = await _supabase.GetClientAsync();
        var risposta = await client.From<ExpenseCategory>().Where(c => c.SpaceId == spazioId)
            .Order("name", Constants.Ordering.Ascending).Get();
        return risposta.Models;
    }

    public async Task<IReadOnlyList<string>> NomiAsync(Guid spazioId)
        => (await ElencaAsync(spazioId)).Select(c => c.Name).ToList();

    /// <summary>Le personali dello spazio, o un elenco vuoto se la lettura fallisce: chi sceglie una categoria
    /// può sempre usare le fisse, e la categoria già salvata compare comunque come pastiglia in più.</summary>
    public async Task<IReadOnlyList<string>> NomiOVuotoAsync(Guid? spazioId, string marcatore)
    {
        if (spazioId is null) return [];
        try { return await NomiAsync(spazioId.Value); }
        catch (Exception ex)
        {
            Diagnostica.ErroreGestito($"[{marcatore}] Categorie dello spazio non lette: {ex.Message}");
            return [];
        }
    }

    public async Task<ExpenseCategory> CreaAsync(Guid spazioId, Guid autore, string nome)
    {
        var client = await _supabase.GetClientAsync();
        var risposta = await client.From<ExpenseCategory>().Insert(new ExpenseCategory
        {
            Id = Guid.NewGuid(), SpaceId = spazioId, CreatedBy = autore, Name = nome.Trim()
        });
        return risposta.Models.FirstOrDefault()
            ?? throw new InvalidOperationException("Il database non ha restituito la categoria appena creata.");
    }

    /// <summary>Rinomina e porta il nome nuovo su spese, ricorrenti e budget dello spazio, in una transazione sola:
    /// lo fa la funzione. Un rifiuto (P0001) risale come eccezione, la pagina ne mostra il testo.</summary>
    public async Task RinominaAsync(Guid categoriaId, string nome)
    {
        var client = await _supabase.GetClientAsync();
        await client.Rpc<object?>("rename_expense_category",
            new Dictionary<string, object> { ["p_id"] = categoriaId.ToString(), ["p_name"] = nome.Trim() });
    }

    public async Task<bool> EliminaAsync(Guid categoriaId)
    {
        var client = await _supabase.GetClientAsync();
        // Le due letture distinguono una riga assente da una DELETE filtrata dalla RLS.
        var prima = await client.From<ExpenseCategory>().Where(c => c.Id == categoriaId).Get();
        if (prima.Models.Count == 0) return false;
        await client.From<ExpenseCategory>().Where(c => c.Id == categoriaId).Delete();
        var dopo = await client.From<ExpenseCategory>().Where(c => c.Id == categoriaId).Get();
        return dopo.Models.Count == 0;
    }
}
