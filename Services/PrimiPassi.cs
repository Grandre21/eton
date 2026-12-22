using Eton.Models;

namespace Eton.Services;

/// <summary>Ciò che la procedura legge dello spazio.</summary>
public sealed record DatiPrimiPassi(IReadOnlyList<Card> Carte, IReadOnlyList<RecurringExpense> Regole, IReadOnlyList<CategoryBudget> Budget);

/// <summary>Una riga del passo «ogni mese», legata ai campi: Importo è il testo scritto, Giorno 0 = non scelto.</summary>
public sealed class RigaMensile
{
    public string Nome { get; set; } = "";
    public string Tipo { get; set; } = TipoMovimento.Spesa;
    public string Categoria { get; init; } = "Altro";
    public bool Libera { get; init; }
    public string Importo { get; set; } = "";
    public int Giorno { get; set; }
}

/// <summary>Calcoli puri della procedura «Primi passi»: chi la vede e cosa scrive, senza accesso a rete o a stato.</summary>
public static class PrimiPassi
{
    private const string PerOraNiente = "per ora niente";

    /// <summary>Si offre solo a uno spazio senza niente: le tre letture devono esserci (null = non letta) ed essere vuote.
    /// Una carta archiviata o eliminata conta, lo spazio non è nuovo. Le categorie usate vengono dalle sole uscite: chi ha segnato solo
    /// entrate, o solo un budget, può ancora vedere l'invito nei mesi vuoti.</summary>
    public static bool SiOffre(IReadOnlyList<Card>? carte, IReadOnlyList<RecurringExpense>? regole, IReadOnlyList<string>? categorieUsate)
        => carte is { Count: 0 } && regole is { Count: 0 } && categorieUsate is { Count: 0 };

    public static Card? Principale(IReadOnlyList<Card> carte)
        => carte.FirstOrDefault(c => c.IsPrimary && !c.Archived && c.EliminataIl is null);

    /// <summary>Una carta usabile ma non principale vuol dire che la scelta non è riuscita: si sceglie, non se ne crea un'altra.</summary>
    public static bool SiCreaLaCarta(Guid spazioId, IReadOnlyList<Card> carte)
        => Principale(carte) is null && CalcoliRicorrenti.CarteSceglibili(spazioId, carte).Count == 0;

    /// <summary>Le regole che hanno ancora una prossima data: quelle terminate non contano come già segnate.</summary>
    public static IReadOnlyList<RecurringExpense> OgniMese(IReadOnlyList<RecurringExpense> regole, DateTime oggi)
        => regole.Where(r => CalcoliRicorrenti.Prossima(r, oggi) is not null).ToList();

    public static IReadOnlyList<RigaMensile> RigheNuove() =>
    [
        new() { Nome = "Affitto", Categoria = "Casa" },
        new() { Nome = "Bollette", Categoria = "Casa" },
        new() { Nome = "Abbonamenti", Categoria = "Svago" },
        new() { Nome = "Stipendio", Tipo = TipoMovimento.Entrata, Categoria = "Stipendio" },
        new() { Libera = true },
    ];

    /// <summary>Fra le ricorrenti vive c'è già una regola dello stesso tipo con lo stesso nome (senza spazi ai bordi, senza badare a maiuscole e accenti).</summary>
    public static bool GiaSegnata(RigaMensile riga, IReadOnlyList<RecurringExpense> regole, DateTime oggi)
        => Esistente(riga, regole, oggi) is not null;

    private static RecurringExpense? Esistente(RigaMensile riga, IReadOnlyList<RecurringExpense> regole, DateTime oggi)
    {
        var chiave = SchemaCampi.ChiaveConfronto(riga.Nome.Trim());
        return OgniMese(regole, oggi).FirstOrDefault(r => r.Kind == riga.Tipo
            && string.Equals(SchemaCampi.ChiaveConfronto(r.Description.Trim()), chiave, StringComparison.Ordinal));
    }

    // Una riga conta se ha un importo, e una pronta già segnata non conta mai: la libera sì, per accorgersi di una cifra diversa.
    private static List<RigaMensile> Compilate(IReadOnlyList<RigaMensile> righe, IReadOnlyList<RecurringExpense> regole, DateTime oggi)
        => righe.Where(r => !string.IsNullOrWhiteSpace(r.Importo) && (r.Libera || !GiaSegnata(r, regole, oggi))).ToList();

    /// <summary>La frase del primo problema delle righe compilate, o null se si può scrivere.</summary>
    public static string? Errore(IReadOnlyList<RigaMensile> righe, IReadOnlyList<RecurringExpense> regole, DateTime oggi)
    {
        var compilate = Compilate(righe, regole, oggi);
        foreach (var riga in compilate)
        {
            // Solo la libera può non avere il nome: le pronte lo hanno sempre.
            var nome = riga.Nome.Trim();
            if (nome.Length == 0) return "Un'altra spesa o entrata: scrivi il nome.";
            var esito = Denaro.Verifica(riga.Importo, out _);
            if (esito != EsitoImporto.Valido) return $"{nome}. {Testi.MessaggioImporto(esito)}";
            if (riga.Giorno is < 1 or > 31) return $"{nome}: scegli il giorno del mese.";
        }

        var doppia = compilate.GroupBy(r => (r.Tipo, Chiave: SchemaCampi.ChiaveConfronto(r.Nome.Trim()))).FirstOrDefault(g => g.Count() > 1);
        if (doppia is not null) return $"«{doppia.First().Nome.Trim()}» è scritto due volte: cambia un nome o lascia vuota una riga.";

        foreach (var riga in compilate.Where(r => r.Libera))
        {
            if (Esistente(riga, regole, oggi) is not { } esistente) continue;
            Denaro.Prova(riga.Importo, out var importo);
            if (importo != esistente.Amount || riga.Giorno != esistente.DayOfMonth)
                return $"C'è già «{esistente.Description}», {Denaro.Testo(esistente.Amount)} € il {esistente.DayOfMonth}: cambiala dalla pagina Ricorrenti, oppure usa un altro nome.";
        }

        return null;
    }

    /// <summary>Una regola per riga compilata e non ancora segnata, da oggi. Un'entrata non ha carta.</summary>
    public static IReadOnlyList<DatiRegola> DaCreare(IReadOnlyList<RigaMensile> righe, IReadOnlyList<RecurringExpense> regole, Guid? carta, DateTime oggi)
    {
        var nuove = new List<DatiRegola>();
        foreach (var riga in Compilate(righe, regole, oggi))
        {
            if (GiaSegnata(riga, regole, oggi) || !Denaro.Prova(riga.Importo, out var importo)) continue;
            nuove.Add(new DatiRegola(importo, riga.Nome.Trim(), riga.Categoria, 1, riga.Giorno, oggi,
                Kind: riga.Tipo, Carta: riga.Tipo == TipoMovimento.Spesa ? carta : null));
        }
        return nuove;
    }

    /// <summary>Tre voci fisse: ciò che manca dice «per ora niente», così un passo saltato resta scritto. «Ogni mese» separa
    /// ciò che esce da ciò che entra, e omette il gruppo vuoto.</summary>
    public static IReadOnlyList<(string Nome, string Testo)> Riepilogo(DatiPrimiPassi dati, DateTime oggi)
    {
        static string Elenco(IEnumerable<string> voci) => voci.ToList() is { Count: > 0 } l ? string.Join(", ", l) : PerOraNiente;

        var regole = OgniMese(dati.Regole, oggi);
        var gruppi = new List<string>();
        var escono = regole.Where(r => r.Kind != TipoMovimento.Entrata).Select(r => r.Description).ToList();
        var entrano = regole.Where(r => r.Kind == TipoMovimento.Entrata).Select(r => r.Description).ToList();
        if (escono.Count > 0) gruppi.Add($"Esce: {string.Join(", ", escono)}");
        if (entrano.Count > 0) gruppi.Add($"Entra: {string.Join(", ", entrano)}");

        return
        [
            ("Carta", Principale(dati.Carte)?.Name ?? PerOraNiente),
            ("Ogni mese", gruppi.Count > 0 ? string.Join(" · ", gruppi) : PerOraNiente),
            ("Budget", Elenco(dati.Budget.Where(b => b.EndsOn is null).Select(b => b.Category))),
        ];
    }
}
