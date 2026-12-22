using System.Globalization;
using System.Text.RegularExpressions;
using Eton.Models;

namespace Eton.Services;

/// <summary>
/// Conversione fra il valore digitato dall'utente, quello leggibile a schermo e quello salvato nel
/// jsonb di <c>collection_items.data</c>, per ciascun tipo di <see cref="SchemaCampi.TipiAmmessi"/>.
/// <para>
/// Ogni formattazione usa <see cref="CultureInfo.InvariantCulture"/> più un pattern esplicito, mai
/// <see cref="CultureInfo.CurrentCulture"/>: con <c>InvariantGlobalization</c> attivo esiste una
/// sola cultura, quindi impostarne un'altra lancerebbe. La virgola nei numeri è una scelta
/// d'interfaccia — l'app è in italiano — non l'effetto di una cultura del browser: l'uscita è la
/// stessa per chiunque apra l'app, ovunque si trovi.
/// </para>
/// </summary>
public static class ValoriElemento
{
    private static readonly string[] FormatiData = ["yyyy-MM-dd", "dd/MM/yyyy"];

    // Stessa forma di Denaro.Migliaia, ma i decimali dopo la virgola sono liberi: un numero non ha
    // la scala fissa di una colonna numeric(12,2). [0-9] e non \d (che in .NET prende anche le
    // cifre di altre scritture), \z e non $ (che accetta un a-capo finale).
    private static readonly Regex Migliaia =
        new(@"^[+-]?[1-9][0-9]{0,2}(\.[0-9]{3})+(,[0-9]+)?\z");

    /// <summary>
    /// Il valore reso leggibile a schermo.
    /// <para>
    /// <c>number</c>: al massimo due decimali, senza zeri finali inutili, separatore decimale
    /// virgola. <c>date</c>: formato <c>dd/MM/yyyy</c>. <c>bool</c>: "Sì" o "No". <c>text</c>,
    /// <c>url</c> e <c>select</c>: il valore così com'è. <c>null</c> diventa sempre stringa vuota.
    /// </para>
    /// <para>
    /// Accetta <see cref="object"/> perché dal jsonb un numero torna deserializzato come
    /// <see cref="long"/> o <see cref="double"/> a seconda che porti decimali, e una data può
    /// tornare come <see cref="string"/> (se salvata senza orario) o come <see cref="DateTime"/>
    /// (se Newtonsoft la riconosce come ISO 8601 completa): entrambi i casi vanno gestiti.
    /// </para>
    /// </summary>
    public static string Testo(object? valore, string tipo)
    {
        if (valore is null) return "";

        try
        {
            return tipo switch
            {
                "number" => FormattaNumero(Convert.ToDouble(valore, CultureInfo.InvariantCulture)),
                "date" => FormattaData(valore),
                "bool" => (bool)valore ? "Sì" : "No",
                _ => valore.ToString() ?? "",
            };
        }
        catch (Exception ex)
        {
            // Stesso ragionamento di MarkdownRenderer.InTestoSemplice: questo testo finisce dentro
            // un @foreach di una scheda elemento, e un'eccezione qui romperebbe la pagina di
            // chiunque stia in quello spazio, non solo la scheda del valore malformato.
            Diagnostica.ErroreGestito($"[ValoriElemento] Valore non convertibile, lo mostro grezzo: {ex.Message}");
            return valore.ToString() ?? "";
        }
    }

    private static string FormattaNumero(double numero)
        // Il separatore decimale è una scelta d'interfaccia — l'app è in italiano — non l'effetto
        // di una cultura: sotto InvariantGlobalization le culture non esistono, quindi il
        // separatore va deciso e scritto a mano, qui con una sostituzione dopo la formattazione
        // invariante.
        => numero.ToString("0.##", CultureInfo.InvariantCulture).Replace('.', ',');

    private static string FormattaData(object valore)
    {
        if (valore is DateTime data) return data.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);

        var testo = valore.ToString() ?? "";
        return DateTime.TryParseExact(testo, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsata)
            ? parsata.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)
            : testo;
    }

    /// <summary>
    /// Il valore da salvare nel jsonb, ricavato da quello che l'utente ha digitato. Null significa
    /// "non scrivere questa chiave".
    /// <para>
    /// <c>number</c>: accetta sia il punto sia la virgola come separatore decimale, e un solo
    /// simbolo <c>%</c> o <c>€</c> in testa o in coda. I punti delle migliaia si leggono solo con la
    /// virgola decimale («1.500,5»): senza («1.500») il punto può essere un decimale, e il valore
    /// ambiguo dà null. <c>date</c>:
    /// accetta <c>yyyy-MM-dd</c> o <c>dd/MM/yyyy</c> in ingresso e restituisce sempre una
    /// <see cref="string"/> in formato <c>yyyy-MM-dd</c>, mai un <see cref="DateTime"/> — una
    /// stringa ISO senza orario resta stringa al ritorno dal database, mentre una con orario
    /// verrebbe riconvertita in <see cref="DateTime"/> da Newtonsoft: un tipo che cambia a seconda
    /// del contenuto è una fonte di bug permanente. <c>bool</c>: <c>"true"</c>/<c>"false"</c>, senza
    /// distinzione di maiuscole. <c>url</c>: l'indirizzo che dà <see cref="Collegamento"/> (con
    /// <c>https://</c> aggiunto se manca), o null. <c>select</c>: l'input senza <c>Trim</c>, perché
    /// un'opzione può avere spazi e il valore deve combaciare con lei. <c>text</c>: la stringa
    /// senza spazi ai lati.
    /// </para>
    /// </summary>
    public static object? DaTesto(string? input, string tipo)
    {
        if (string.IsNullOrWhiteSpace(input)) return null;

        var pulito = input.Trim();

        return tipo switch
        {
            "number" => DaTestoNumero(pulito),
            "date" => DaTestoData(pulito),
            "bool" => DaTestoBool(pulito),
            "url" => Collegamento(pulito),
            "select" => input,
            _ => pulito,
        };
    }

    /// <summary>
    /// L'indirizzo http/https pronto per un <c>href</c>, o null. Si restituisce il testo com'è
    /// scritto (con <c>https://</c> davanti se manca lo schema), non <c>AbsoluteUri</c>.
    /// <para>
    /// Non riusa <see cref="MarkdownRenderer.UrlAmmessa"/>: quella ammette anche percorsi relativi
    /// e <c>mailto:</c>, mentre un <c>href</c> scritto da un altro membro dello spazio deve
    /// portare fuori solo verso il web. Nel dubbio rende null.
    /// </para>
    /// </summary>
    public static string? Collegamento(string? input)
    {
        if (string.IsNullOrWhiteSpace(input)) return null;

        var testo = input.Trim();
        if (testo.Any(c => char.IsControl(c) || char.IsWhiteSpace(c))) return null;

        if (!testo.StartsWith("http://", StringComparison.OrdinalIgnoreCase)
            && !testo.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
        {
            if (testo.Contains('@') || testo.Contains('\\')) return null;

            // Il punto nell'host ferma javascript:, mailto:, tel:, "/x" e "//x"; un ':' senza una
            // porta valida lo rifiuta Uri.
            if (!testo.Split('/', '?', '#', ':')[0].Contains('.')) return null;

            testo = "https://" + testo;
        }

        return Uri.TryCreate(testo, UriKind.Absolute, out var uri) && uri.Host.Length > 0 ? testo : null;
    }

    public const string DataIncompleta = "Qui serve una data completa: giorno, mese e anno.";

    /// <summary>
    /// La frase che dice cosa non va in un valore scritto in un campo di quel tipo, o null se è
    /// vuoto o <see cref="DaTesto"/> lo sa leggere.
    /// </summary>
    public static string? Errore(string? input, string tipo)
    {
        if (string.IsNullOrWhiteSpace(input) || DaTesto(input, tipo) is not null) return null;

        return tipo switch
        {
            "number" => PuntoAmbiguo(SenzaSimbolo(input))
                ? "Non si capisce se il punto separa le migliaia: scrivi il numero senza punti, come 1500, oppure con la virgola, come 1,5."
                : "Qui serve un numero, per esempio 6,5.",
            "url" => "Qui serve un indirizzo web, per esempio https://www.esempio.it.",
            "date" => DataIncompleta,
            _ => "Questo valore non si può salvare: scrivilo in un altro modo.",
        };
    }

    /// <summary>
    /// I dati da scrivere in <c>collection_items.data</c>: una copia di <paramref name="salvati"/>
    /// in cui si toccano solo i campi il cui testo è cambiato rispetto a <paramref name="iniziali"/>.
    /// Un campo non toccato conserva il valore salvato com'è: ricalcolarlo dal testo perderebbe un
    /// valore arrotondato a schermo, o scritto prima che il tipo del campo cambiasse.
    /// </summary>
    public static Dictionary<string, object> DatiDaSalvare(
        IReadOnlyDictionary<string, object>? salvati,
        IReadOnlyList<CampoDefinizione> campi,
        IReadOnlyDictionary<string, string> valori,
        IReadOnlyDictionary<string, string> iniziali)
    {
        // Si parte da una copia di quanto già salvato, non da un dizionario vuoto: se un campo viene
        // tolto dalla collezione, i valori già inseriti restano nel jsonb degli elementi — è la
        // promessa che CollectionEdit fa all'utente ("I valori già inseriti restano salvati ma non
        // si vedranno più"). Ricostruire 'data' dai soli campi attuali la tradirebbe al primo
        // salvataggio di un elemento qualunque.
        var dati = salvati is null
            ? new Dictionary<string, object>()
            : new Dictionary<string, object>(salvati);

        foreach (var campo in campi)
        {
            var testo = valori.GetValueOrDefault(campo.Key, "");
            if (testo == iniziali.GetValueOrDefault(campo.Key, "")) continue;

            var valore = DaTesto(testo, campo.Type);
            if (valore is null) dati.Remove(campo.Key); else dati[campo.Key] = valore;
        }

        return dati;
    }

    private static object? DaTestoNumero(string testo)
    {
        testo = SenzaSimbolo(testo);

        // Gruppi di tre cifre col punto: con la virgola decimale ("1.500,5") le migliaia sono
        // inequivocabili e si tolgono; senza ("1.500") possono essere un decimale, e non si indovina.
        if (PuntoAmbiguo(testo)) return null;
        if (Migliaia.IsMatch(testo)) testo = testo.Replace(".", "");

        // Accettare la virgola non è una gentilezza: è quello che digita chi scrive in italiano.
        // Rifiutarla renderebbe inutilizzabile un campo come "prezzo".
        var normalizzato = testo.Replace(',', '.');
        if (!double.TryParse(normalizzato, NumberStyles.Float, CultureInfo.InvariantCulture, out var numero))
            return null;

        // NumberStyles.Float accetta "Infinity", "-Infinity" e "NaN", e un letterale come "1e400"
        // supera il range di double e diventa infinito: TryParse lo dichiara comunque riuscito.
        // Newtonsoft serializza un infinito come la stringa "Infinity", cambiando di nascosto il
        // tipo JSON da numero a stringa dentro collection_items.data.
        return double.IsFinite(numero) ? numero : null;
    }

    // Un simbolo di troppo ("6,5%", "3 €") è quello che scrive chi pensa a una percentuale o a
    // un prezzo: lo si toglie, uno solo, e il numero resta. "%" da solo diventa vuoto e quindi null.
    private static string SenzaSimbolo(string testo)
    {
        testo = testo.Trim();
        if (testo.Length == 0) return testo;

        if (testo[0] is '%' or '€') testo = testo[1..];
        else if (testo[^1] is '%' or '€') testo = testo[..^1];
        return testo.Trim();
    }

    // Solo punti a gruppi di tre cifre e nessuna virgola ("1.500", "1.500.000"): può essere un
    // migliaio all'italiana o un decimale all'inglese, e salvare l'uno per l'altro sbaglierebbe di mille volte.
    private static bool PuntoAmbiguo(string testo)
        => Migliaia.IsMatch(testo) && !testo.Contains(',');

    private static object? DaTestoData(string testo)
        // Si salva sempre una data secca come stringa, mai un DateTime: una stringa ISO senza
        // orario torna stringa dal database, mentre una con orario verrebbe riconvertita in
        // DateTime da Newtonsoft in lettura — un tipo che cambia a seconda del contenuto è una
        // fonte di bug permanente. È un comportamento misurato sul pacchetto reale.
        => DateTime.TryParseExact(testo, FormatiData, CultureInfo.InvariantCulture, DateTimeStyles.None, out var data)
            ? data.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
            : null;

    private static object? DaTestoBool(string testo)
    {
        if (string.Equals(testo, "true", StringComparison.OrdinalIgnoreCase)) return true;
        if (string.Equals(testo, "false", StringComparison.OrdinalIgnoreCase)) return false;
        return null;
    }

    /// <summary>Il valore così come va messo dentro un campo di input, cioè nella forma che
    /// <see cref="DaTesto"/> sa rileggere senza perdite.
    /// <para>
    /// Serve perché <see cref="Testo"/> e <see cref="DaTesto"/> non sono inverse per <c>bool</c>:
    /// <c>Testo(true, "bool")</c> restituisce "Sì", ma <c>DaTesto("Sì", "bool")</c> restituisce
    /// null, perché accetta solo "true"/"false" — il testo a schermo è in italiano, il valore
    /// salvato deve restare indipendente dalla lingua. Un editor che caricasse i valori con
    /// <see cref="Testo"/> e li risalvasse con <see cref="DaTesto"/> cancellerebbe ogni casella
    /// Sì/No al primo salvataggio, in silenzio.
    /// </para>
    /// </summary>
    public static string PerModifica(object? valore, string tipo)
    {
        if (valore is null) return "";

        return tipo switch
        {
            // "Sì"/"No" (Testo) non sono ciò che DaTesto sa rileggere: qui serve la forma
            // indipendente dalla lingua che DaTesto("true"/"false", ...) accetta.
            "bool" => valore is bool booleano ? (booleano ? "true" : "false") : "",

            // Il jsonb contiene già una stringa yyyy-MM-dd (la scrive DaTesto), ma un DateTime può
            // arrivare da dati scritti a mano: va normalizzato esplicitamente, altrimenti
            // ToString() userebbe un formato che DaTesto non riconosce.
            "date" => valore is DateTime data ? data.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) : valore.ToString() ?? "",

            "number" => NumeroPerModifica(valore),

            // text, url, select: passano invariati, ed è esattamente ciò che serve per rimetterli
            // in un campo di input.
            _ => Testo(valore, tipo),
        };
    }

    // Tutti i decimali e non i due di Testo: arrotondando, il primo salvataggio di un altro campo
    // riscriverebbe 12,345 come 12,35. "R" può dare "1E+20", che DaTesto rilegge.
    private static string NumeroPerModifica(object valore)
    {
        try
        {
            return Convert.ToDouble(valore, CultureInfo.InvariantCulture)
                .ToString("R", CultureInfo.InvariantCulture).Replace('.', ',');
        }
        catch (Exception)
        {
            return Testo(valore, "number");
        }
    }
}
