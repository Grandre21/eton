using System.Text.RegularExpressions;

namespace Eton.Tests;

// Le migration dell'API per l'agente come le vede il database: di una funzione ridefinita più tardi vale l'ultima versione.
internal static class MigrationAgente
{
    public const string Prima = "20261221900000_api_agente.sql";

    private static string? Trova(params string[] percorso)
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
        {
            var candidato = Path.Combine(new[] { dir.FullName }.Concat(percorso).ToArray());
            if (File.Exists(candidato))
                return candidato;
        }
        return null;
    }

    public static string Leggi(params string[] percorso)
    {
        var file = Trova(percorso);
        Assert.True(file is not null, $"{string.Join('/', percorso)} non trovato risalendo da {AppContext.BaseDirectory}");
        return File.ReadAllText(file!);
    }

    public static string SenzaCommenti(string testo) =>
        Regex.Replace(testo, @"--[^\r\n]*", "");

    public static string Tutte()
    {
        var prima = Trova("supabase", "migrations", Prima);
        Assert.True(prima is not null, $"supabase/migrations/{Prima} non trovato risalendo da {AppContext.BaseDirectory}");
        return string.Join('\n', Directory.GetFiles(Path.GetDirectoryName(prima)!, "*.sql")
            .Where(f => string.CompareOrdinal(Path.GetFileName(f), Prima) >= 0)
            .Order(StringComparer.Ordinal)
            .Select(f => File.ReadAllText(f)));
    }

    public static string UltimaDefinizione(string testo, string funzione)
    {
        var definizioni = Regex.Matches(testo,
            $@"create or replace function public\.{funzione}\s*\(.*?\$\$;", RegexOptions.Singleline | RegexOptions.IgnoreCase);
        Assert.True(definizioni.Count > 0, $"Funzione {funzione} non trovata nelle migration");
        return definizioni[^1].Value;
    }

    public static string InVigore(string funzione) => UltimaDefinizione(Tutte(), funzione);

    // I nomi dei parametri, nell'ordine della firma in vigore.
    public static string[] Parametri(string funzione)
    {
        var m = Regex.Match(SenzaCommenti(InVigore(funzione)),
            $@"create or replace function public\.{funzione}\s*\((?<args>.*?)\)\s*returns", RegexOptions.Singleline | RegexOptions.IgnoreCase);
        Assert.True(m.Success, $"Firma di {funzione} non riconosciuta");
        return [.. m.Groups["args"].Value
            .Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
            .Select(a => a.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)[0])];
    }

    public static int Costante(string funzione, string nome)
    {
        var m = Regex.Match(SenzaCommenti(InVigore(funzione)),
            $@"\b{nome}\s+constant\s+(?:numeric|integer)\s*:=\s*(?<n>\d+)", RegexOptions.IgnoreCase);
        Assert.True(m.Success, $"Costante {nome} non trovata in {funzione}");
        return int.Parse(m.Groups["n"].Value);
    }

    // Lo script lanciato in produzione viene poi archiviato in storico.
    public static string Script(string nome)
    {
        var file = Trova("docs", "sql", nome) ?? Trova("storico", "docs", "sql", nome);
        Assert.True(file is not null, $"{nome} non trovato né in docs/sql né in storico/docs/sql");
        return File.ReadAllText(file!);
    }

    // Le funzioni a cui il ruolo può dare «execute», dal testo delle migration.
    public static string[] ConcesseA(string ruolo) =>
        [.. Regex.Matches(SenzaCommenti(Tutte()),
                @"grant\s+execute\s+on\s+function\s+public\.(\w+)\s*\([^)]*\)\s+to\s+(\w+)", RegexOptions.IgnoreCase)
            .Where(m => m.Groups[2].Value == ruolo)
            .Select(m => m.Groups[1].Value)
            .Distinct()
            .Order(StringComparer.Ordinal)];
}
