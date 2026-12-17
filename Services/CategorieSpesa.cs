using System.Globalization;
using Eton.Models;

namespace Eton.Services;

/// <summary>
/// L'elenco chiuso delle categorie, offerto dall'interfaccia a pastiglie: quello fisso qui sotto
/// più, per le sole spese, le categorie personali dello spazio (tabella <c>expense_categories</c>).
/// <para>
/// Il database (<c>expenses.category</c>) accetta qualunque testo: un <c>check</c> contro una
/// lista fisserebbe nello schema una scelta che qui costa una riga di C#. Aggiungere «Animali»
/// domani è una riga in questo file, non una migration da incollare a mano nel SQL Editor di
/// produzione. I dati restano puliti lo stesso perché a scrivere la categoria non è mai la
/// tastiera: la sceglie sempre un'interfaccia a pastiglie. Le categorie definite dall'utente
/// stanno nella tabella e si passano ai metodi qui sotto come <c>personali</c>: spese,
/// ricorrenti e budget ne salvano il nome come testo, senza nessuna migrazione dei dati esistenti.
/// </para>
/// </summary>
public static class CategorieSpesa
{
    public const int NomeMassimo = 40;          // expenses_category_lunghezza e expense_categories_name_lunghezza
    public const int MassimoPerSpazio = 50;     // il tetto del trigger su expense_categories

    // Le categorie delle spese, offerte dall'interfaccia a pastiglie.
    public static readonly IReadOnlyList<string> Elenco =
    [
        "Spesa", "Casa", "Trasporti", "Ristoranti", "Salute", "Svago", "Abbigliamento",
        "Istruzione", "Regali", "Altro",
    ];

    public static readonly IReadOnlyList<string> Entrate = ["Stipendio", "Rimborso", "Regalo", "Vendita", "Altro"];

    /// <summary>L'elenco del tipo. Per una spesa: le fisse senza «Altro», poi le personali (nell'ordine
    /// ricevuto, senza quelle uguali a una fissa a parità ordinale), poi «Altro». Per un'entrata: le
    /// entrate, le personali si ignorano.</summary>
    public static IReadOnlyList<string> Di(string tipo, IReadOnlyList<string> personali)
    {
        if (tipo == TipoMovimento.Entrata) return Entrate;
        const string Altro = "Altro";
        return
        [
            .. Elenco.Where(c => c != Altro),
            .. personali.Where(p => !Elenco.Contains(p, StringComparer.Ordinal)),
            Altro,
        ];
    }

    /// <summary>Le categorie di spesa seguite dalle entrate non già presenti, a parità ordinale.</summary>
    public static IReadOnlyList<string> Tutte(IReadOnlyList<string> personali)
    {
        var spese = Di(TipoMovimento.Spesa, personali);
        return [.. spese, .. Entrate.Where(e => !spese.Contains(e, StringComparer.Ordinal))];
    }

    /// <summary>Una categoria si accetta se appartiene all'elenco del proprio tipo, a parità esatta.</summary>
    public static bool Conosciuta(string? categoria, string tipo, IReadOnlyList<string> personali)
        => categoria is not null && Di(tipo, personali).Contains(categoria, StringComparer.Ordinal);

    /// <summary>Un nome che può stare in un indirizzo o arrivare da un budget: non vuoto, uguale al proprio
    /// <c>Trim()</c>, al più <see cref="NomeMassimo"/> caratteri, senza virgole né caratteri di controllo.</summary>
    public static bool NomeBenFormato(string? testo)
        => !string.IsNullOrEmpty(testo) && testo == testo.Trim() && testo.Length <= NomeMassimo
           && !testo.Any(c => c == ',' || char.IsControl(c));

    /// <summary>Il messaggio per l'utente se il nome di una categoria nuova o rinominata non va, altrimenti
    /// <c>null</c>. Il nome è già passato da <c>Trim()</c>; <paramref name="altrePersonali"/> sono le personali
    /// dello spazio, esclusa quella che si sta rinominando.</summary>
    public static string? ErroreNome(string nome, IEnumerable<string> altrePersonali)
    {
        if (nome.Length == 0) return "Scrivi il nome della categoria.";
        if (nome.Length > NomeMassimo) return $"Il nome può avere al massimo {NomeMassimo} caratteri.";
        if (nome.Any(c => c == ',' || char.IsControl(c))) return "Il nome non può contenere virgole.";
        var esistente = Tutte([]).Concat(altrePersonali).FirstOrDefault(e => StringComparer.OrdinalIgnoreCase.Equals(e, nome));
        return esistente is null ? null : $"Esiste già la categoria «{esistente}».";
    }

    // Un emoji sono due char: prenderne uno solo darebbe un glifo rotto, quindi si prende l'intero elemento di testo.
    public static string Iniziale(string? categoria)
        => string.IsNullOrWhiteSpace(categoria)
            ? "?"
            : StringInfo.GetNextTextElement(categoria.Trim()).ToUpperInvariant();
}
