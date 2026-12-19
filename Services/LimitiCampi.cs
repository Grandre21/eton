using System.Text.Json;

namespace Eton.Services;

/// <summary>
/// Traduce in una frase leggibile la violazione di uno dei tetti di dimensione della migrazione
/// 20261207010000_limiti_campi.sql (check constraint, SQLSTATE <c>23514</c>). Il testo tecnico di
/// quell'errore non va all'utente: lo si riconosce dal nome del vincolo.
/// </summary>
public static class LimitiCampi
{
    private const string FraseTesto = "Un testo è più lungo del consentito: accorcialo e riprova. Quello che hai scritto è ancora qui.";

    internal static readonly IReadOnlyDictionary<string, string> Vincoli = new Dictionary<string, string>
    {
        ["collection_items_data_dimensione"] = "I valori di questo elemento sono troppo grandi per essere salvati: accorcia i testi più lunghi e riprova. Quello che hai scritto è ancora qui.",
        ["collections_campo_dimensione"] = "Uno dei campi è troppo grande per essere salvato: accorcia l'etichetta o le opzioni e riprova. Quello che hai scritto è ancora qui.",
        ["spaces_name_lunghezza"] = FraseTesto,
        ["collections_name_lunghezza"] = FraseTesto,
        ["collection_items_name_lunghezza"] = FraseTesto,
        ["expenses_description_lunghezza"] = FraseTesto,
        ["expenses_category_lunghezza"] = FraseTesto,
        ["recurring_expenses_description_lunghezza"] = FraseTesto,
        ["recurring_expenses_category_lunghezza"] = FraseTesto,
        ["category_budgets_category_lunghezza"] = FraseTesto,
        ["expense_categories_name_lunghezza"] = FraseTesto,
        ["expense_categories_name_forma"] = "Il nome della categoria non può contenere virgole né spazi all'inizio o alla fine.",
        ["expense_categories_name_non_fissa"] = "C'è già una categoria fissa con questo nome: scegline un altro.",
        ["cards_name_lunghezza"] = FraseTesto,
        ["cards_name_forma"] = "Il nome della carta non può essere vuoto: scrivine uno.",
        ["card_transfers_note_lunghezza"] = FraseTesto,
        ["card_transfer_rules_note_lunghezza"] = FraseTesto,
    };

    // Il tetto degli spazi (50 per persona) non passa da qui: è un raise exception (P0001) e lo
    // legge già AuthStateService.MessaggioRifiuto.
    public static string? Messaggio(string? corpo)
    {
        if (string.IsNullOrWhiteSpace(corpo)) return null;
        try
        {
            using var documento = JsonDocument.Parse(corpo);
            var radice = documento.RootElement;
            if (radice.ValueKind != JsonValueKind.Object) return null;
            if (Testo(radice, "code") != "23514") return null;
            var messaggio = Testo(radice, "message");
            if (messaggio is null) return null;
            foreach (var (nome, frase) in Vincoli)
                if (messaggio.Contains("\"" + nome + "\"", StringComparison.Ordinal))
                    return frase;
            return null;
        }
        catch (JsonException)
        {
            return null;
        }

        static string? Testo(JsonElement oggetto, string nome)
            => oggetto.TryGetProperty(nome, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;
    }
}
