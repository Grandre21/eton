using System.Text.RegularExpressions;
using Eton.Models;
using Eton.Services;
using Newtonsoft.Json;

namespace Eton.Tests;

public class ChiaveAgenteTests
{
    private static string Leggi(params string[] percorso)
    {
        var partenza = AppContext.BaseDirectory;
        string? file = null;
        for (var dir = new DirectoryInfo(partenza); dir is not null && file is null; dir = dir.Parent)
        {
            var candidato = Path.Combine(new[] { dir.FullName }.Concat(percorso).ToArray());
            if (File.Exists(candidato))
                file = candidato;
        }
        Assert.True(file is not null, $"{string.Join('/', percorso)} non trovato risalendo da {partenza}");
        return File.ReadAllText(file!);
    }

    // PostgREST risponde con le date a microsecondi e offset +00:00, senza deserializzatore su misura.
    [Fact]
    public void Una_chiave_si_legge_dalla_risposta_del_database()
    {
        const string json = """
            [{"id":"0b6f5a52-7d0e-4a39-9a7e-3f1c2d4b5a60","label":"Assistente","scopes":["lettura","movimenti"],
              "created_at":"2026-12-21T20:15:00.123456+00:00","expires_at":"2027-03-21T20:15:00.123456+00:00",
              "revoked_at":null,"last_used_at":"2026-12-22T08:30:00+00:00","calls_today":7}]
            """;

        var chiavi = JsonConvert.DeserializeObject<List<ChiaveAgente>>(json);

        var chiave = Assert.Single(chiavi!);
        Assert.Equal(Guid.Parse("0b6f5a52-7d0e-4a39-9a7e-3f1c2d4b5a60"), chiave.Id);
        Assert.Equal("Assistente", chiave.Label);
        Assert.Equal(["lettura", "movimenti"], chiave.Scopes);
        Assert.Equal(new DateTime(2026, 12, 21, 20, 15, 0, DateTimeKind.Utc).AddTicks(1234560), chiave.CreatedAt.ToUniversalTime());
        Assert.Equal(new DateTime(2027, 3, 21, 20, 15, 0, DateTimeKind.Utc).AddTicks(1234560), chiave.ExpiresAt.ToUniversalTime());
        Assert.Null(chiave.RevokedAt);
        Assert.Equal(new DateTime(2026, 12, 22, 8, 30, 0, DateTimeKind.Utc), chiave.LastUsedAt?.ToUniversalTime());
        Assert.Equal(7, chiave.CallsToday);
    }

    [Fact]
    public void La_chiave_creata_si_legge_dalla_risposta()
    {
        const string json = """
            {"id":"0b6f5a52-7d0e-4a39-9a7e-3f1c2d4b5a60","key":"chiave-finta","expires_at":"2027-03-21T20:15:00+00:00"}
            """;

        var creata = JsonConvert.DeserializeObject<ChiaveCreata>(json);

        Assert.Equal("chiave-finta", creata!.Key);
        Assert.Equal(new DateTime(2027, 3, 21, 20, 15, 0, DateTimeKind.Utc), creata.ExpiresAt.ToUniversalTime());
    }

    [Fact]
    public void Attiva_solo_se_non_revocata_e_non_scaduta()
    {
        var adesso = new DateTime(2026, 12, 21, 12, 0, 0, DateTimeKind.Utc);
        ChiaveAgente Chiave(DateTime scadenza, DateTime? revocata = null) =>
            new() { ExpiresAt = scadenza, RevokedAt = revocata };

        Assert.True(Chiave(adesso.AddDays(1)).Attiva(adesso));
        Assert.False(Chiave(adesso.AddDays(1), adesso.AddHours(-1)).Attiva(adesso));
        Assert.False(Chiave(adesso.AddSeconds(-1)).Attiva(adesso));
        Assert.False(Chiave(adesso).Attiva(adesso));
    }

    // I permessi offerti nell'app e il vincolo del database devono dire la stessa cosa.
    [Fact]
    public void I_permessi_sono_quelli_della_migration()
    {
        var vincolo = Regex.Match(Leggi("supabase", "migrations", "20261221900000_api_agente.sql"),
            @"assistant_keys_scopes_valori\s+check\s*\(scopes\s*<@\s*array\[(?<valori>[^\]]*)\]", RegexOptions.IgnoreCase);
        Assert.True(vincolo.Success, "Vincolo assistant_keys_scopes_valori non trovato nella migration");

        var attesi = Regex.Matches(vincolo.Groups["valori"].Value, "'([^']*)'").Select(v => v.Groups[1].Value);

        Assert.Equal(attesi, PermessoAgente.Tutti.Select(p => p.Codice));
    }

    // Il limite mostrato nell'app e quello imposto dal database devono dire la stessa cosa.
    [Fact]
    public void Il_limite_di_chiavi_attive_e_quello_della_migration()
    {
        var limite = Regex.Match(Leggi("supabase", "migrations", "20261221900000_api_agente.sql"),
            @"c_massimo_chiavi\s+constant\s+integer\s*:=\s*(?<n>\d+)", RegexOptions.IgnoreCase);
        Assert.True(limite.Success, "Costante c_massimo_chiavi non trovata nella migration");

        Assert.Equal(int.Parse(limite.Groups["n"].Value), ChiaveAgente.MassimoAttive);
    }

    [Theory]
    [InlineData("""{"code":"PGRST202","message":"Could not find the function"}""", true)]
    [InlineData("""{"code":"42501","message":"permission denied"}""", false)]
    [InlineData("""{"code":"P0001","message":"chiave_non_valida"}""", false)]
    [InlineData(null, false)]
    [InlineData("", false)]
    [InlineData("non json", false)]
    [InlineData("[]", false)]
    public void Una_funzione_che_manca_si_riconosce_dal_codice(string? corpo, bool attesa)
    {
        Assert.Equal(attesa, ChiaviAgenteRepository.FunzioneAssente(corpo));
    }
}
