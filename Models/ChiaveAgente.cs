using Newtonsoft.Json;

namespace Eton.Models;

/// <summary>
/// Una riga di <c>agent_list_keys</c>. Attributi <c>[JsonProperty]</c> e classe con setter per lo stesso
/// motivo di <see cref="Eton.Services.ConteggioRecensioni"/>: <c>Rpc&lt;T&gt;</c> deserializza con un
/// <c>JsonConvert</c> nudo, che non conosce <c>[Column]</c>.
/// </summary>
public sealed class ChiaveAgente
{
    /// <summary>Il limite <c>c_massimo_chiavi</c> della migration: un test li confronta.</summary>
    public const int MassimoAttive = 5;

    [JsonProperty("id")]           public Guid Id { get; set; }
    [JsonProperty("label")]        public string Label { get; set; } = "";
    [JsonProperty("scopes")]       public string[] Scopes { get; set; } = [];
    [JsonProperty("created_at")]   public DateTime CreatedAt { get; set; }
    [JsonProperty("expires_at")]   public DateTime ExpiresAt { get; set; }
    [JsonProperty("revoked_at")]   public DateTime? RevokedAt { get; set; }
    [JsonProperty("last_used_at")] public DateTime? LastUsedAt { get; set; }
    [JsonProperty("calls_today")]  public int CallsToday { get; set; }

    public bool Attiva(DateTime adesso)
        => RevokedAt is null && ExpiresAt.ToUniversalTime() > adesso.ToUniversalTime();
}

/// <summary>La risposta di <c>agent_create_key</c>: il segreto compare qui e mai più.</summary>
public sealed class ChiaveCreata
{
    [JsonProperty("id")]         public Guid Id { get; set; }
    [JsonProperty("key")]        public string Key { get; set; } = "";
    [JsonProperty("expires_at")] public DateTime ExpiresAt { get; set; }
}

/// <summary>Un permesso che si può dare a una chiave. I codici sono quelli del vincolo
/// <c>assistant_keys_scopes_valori</c> della migration, nello stesso ordine.</summary>
public sealed record PermessoAgente(string Codice, string Nome, string Spiegazione)
{
    public static readonly IReadOnlyList<PermessoAgente> Tutti =
    [
        new("lettura", "Vedere i nomi",
            "Legge nomi e descrizioni di carte, salvadanai, categorie, budget e ricorrenti, e quali passaggi automatici ci sono, per sapere dove scrivere. Non legge importi: né saldi, né stipendi, né le tue spese."),
        new("movimenti", "Registrare movimenti",
            "Aggiunge spese fino a 500 € l'una ed entrate fino a 10.000 € l'una, in tutto al più 30 al giorno, e per ogni spesa sa il nome della carta usata. Non può modificare né cancellare niente."),
        new("configurazione", "Preparare Eton",
            "Crea categorie, carte, salvadanai, budget, ricorrenti e passaggi automatici, fino a 40 al giorno. Comodo all'inizio, poi puoi farne a meno."),
    ];
}
