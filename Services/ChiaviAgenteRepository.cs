using System.Text.Json;
using Eton.Models;
using Supabase.Postgrest.Exceptions;

namespace Eton.Services;

/// <summary>Come ExpenseCategoryRepository: client ripreso a ogni metodo. Tutto passa da funzioni del database
/// (<c>agent_create_key</c>, <c>agent_list_keys</c>, <c>agent_revoke_key</c>), che sanno chi chiama: qui nessun controllo.</summary>
public class ChiaviAgenteRepository
{
    private readonly SupabaseService _supabase;
    public ChiaviAgenteRepository(SupabaseService supabase) => _supabase = supabase;

    /// <summary>Le chiavi di chi chiama, o <c>null</c> se il database non ha ancora la funzione: la sezione allora non si mostra.
    /// Ogni altro errore risale.</summary>
    public async Task<IReadOnlyList<ChiaveAgente>?> ElencaAsync()
    {
        var client = await _supabase.GetClientAsync();
        try
        {
            var risposta = await client.Rpc<List<ChiaveAgente>>("agent_list_keys", new Dictionary<string, object>());
            return risposta ?? [];
        }
        catch (PostgrestException ex) when (FunzioneAssente(ex.Content))
        {
            return null;
        }
    }

    /// <summary>Crea la chiave e ne restituisce il segreto, che non si può rileggere. Un rifiuto (P0001) risale come eccezione.</summary>
    public async Task<ChiaveCreata> CreaAsync(string nome, IEnumerable<string> permessi)
    {
        var client = await _supabase.GetClientAsync();
        var risposta = await client.Rpc<ChiaveCreata>("agent_create_key",
            new Dictionary<string, object> { ["p_label"] = nome.Trim(), ["p_scopes"] = permessi.ToArray() });
        if (risposta is null || string.IsNullOrEmpty(risposta.Key))
            throw new InvalidOperationException("Il database non ha restituito la chiave appena creata.");
        return risposta;
    }

    /// <summary><c>false</c> se la chiave non c'è, non è tua o era già revocata.</summary>
    public async Task<bool> RevocaAsync(Guid id)
    {
        var client = await _supabase.GetClientAsync();
        return await client.Rpc<bool?>("agent_revoke_key", new Dictionary<string, object> { ["p_id"] = id.ToString() }) == true;
    }

    /// <summary>PGRST202: PostgREST non trova la funzione, cioè la migration non è ancora applicata.</summary>
    internal static bool FunzioneAssente(string? corpo)
    {
        if (string.IsNullOrWhiteSpace(corpo)) return false;
        try
        {
            using var documento = JsonDocument.Parse(corpo);
            var radice = documento.RootElement;
            return radice.ValueKind == JsonValueKind.Object
                && radice.TryGetProperty("code", out var codice)
                && codice.ValueKind == JsonValueKind.String
                && codice.GetString() == "PGRST202";
        }
        catch (JsonException)
        {
            return false;
        }
    }
}
