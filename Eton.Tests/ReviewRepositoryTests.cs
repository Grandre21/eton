using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Eton.Services;
using Eton.Shared;

namespace Eton.Tests;

// Il repository vero parla con un server HTTP finto che risponde come PostgREST: così si prova il
// percorso intero (richiesta, risposta, lettura delle colonne) e non una copia scritta a mano.
public class ReviewRepositoryTests
{
    private const BindingFlags Tutti = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

    // Il SupabaseService vero vuole configurazione, JS e navigazione del browser, che qui non ci sono:
    // si salta il costruttore e lo si dichiara già inizializzato, con un client puntato al server
    // finto. Senza sessione (CurrentSession nulla) GetClientAsync non tenta nessun rinnovo.
    private static ReviewRepository RepositoryVero(string url)
    {
        var servizio = (SupabaseService)RuntimeHelpers.GetUninitializedObject(typeof(SupabaseService));
        var auth = new Supabase.Gotrue.Client(new Supabase.Gotrue.ClientOptions { Url = url });
        Imposta(servizio, "_initialized", true);
        Imposta(servizio, "_auth", auth);
        Imposta(servizio, "_facade", new SupabaseClient(auth, new Supabase.Postgrest.Client(url, new Supabase.Postgrest.ClientOptions())));
        return new ReviewRepository(servizio);
    }

    private static void Imposta(object oggetto, string nome, object? valore)
    {
        var tipo = oggetto.GetType();
        if (tipo.GetField(nome, Tutti) is { } campo) campo.SetValue(oggetto, valore);
        else tipo.GetProperty(nome, Tutti)!.SetValue(oggetto, valore);
    }

    private static object? Leggi(object oggetto, string nome)
        => oggetto.GetType().GetField(nome, Tutti)!.GetValue(oggetto);

    [Fact]
    public async Task Una_recensione_appena_creata_si_modifica_al_primo_colpo()
    {
        await using var server = new ServerFinto();
        var repository = RepositoryVero(server.Url);

        var creata = await repository.CreaAsync(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), 7m, "ok");
        var esito = await repository.SalvaAsync(creata.Id, creata.Version, 8m, "meglio");

        Assert.Equal(EsitoSalvataggio.Salvata, esito.Esito);
        Assert.Equal(2, esito.Aggiornata!.Version);
    }

    // Due clic di fila sul pulsante: il secondo parte prima che il primo abbia finito, e senza una
    // guardia nascerebbero due INSERT della stessa recensione.
    [Fact]
    public async Task Un_doppio_clic_su_Salva_crea_una_recensione_sola()
    {
        await using var server = new ServerFinto();
        var recensioni = new RecensioniElemento();
        Imposta(recensioni, "Repository", RepositoryVero(server.Url));
        Imposta(recensioni, "ElementoId", Guid.NewGuid());
        Imposta(recensioni, "SpazioId", Guid.NewGuid());
        Imposta(recensioni, "io", Guid.NewGuid());
        Imposta(recensioni, "mioCommento", "bello");
        Imposta(recensioni, "caricato", true);

        var salva = typeof(RecensioniElemento).GetMethod("Salva", Tutti);
        Assert.NotNull(salva);
        var primo = (Task)salva.Invoke(recensioni, [])!;
        var secondo = (Task)salva.Invoke(recensioni, [])!;
        await Task.WhenAll(primo, secondo);

        Assert.Equal(1, server.Post);
        Assert.Equal("Salvata.", Leggi(recensioni, "avviso"));
    }

    // Il pulsante premuto si spegne durante il salvataggio e il fuoco cadrebbe su body: a salvataggio
    // riuscito va al messaggio d'esito.
    [Fact]
    public async Task Dopo_Salva_recensione_il_fuoco_va_all_esito()
    {
        await using var server = new ServerFinto();
        var recensioni = new RecensioniElemento();
        Imposta(recensioni, "Repository", RepositoryVero(server.Url));
        Imposta(recensioni, "ElementoId", Guid.NewGuid());
        Imposta(recensioni, "SpazioId", Guid.NewGuid());
        Imposta(recensioni, "io", Guid.NewGuid());
        Imposta(recensioni, "mioCommento", "bello");
        Imposta(recensioni, "caricato", true);

        var salva = typeof(RecensioniElemento).GetMethod("Salva", Tutti);
        Assert.NotNull(salva);
        await (Task)salva.Invoke(recensioni, [])!;

        Assert.Equal("Salvata.", Leggi(recensioni, "avviso"));
        Assert.Equal(true, Leggi(recensioni, "portaAllEsito"));
    }

    [Fact]
    public async Task Una_recensione_cambiata_da_un_altra_scheda_va_in_conflitto()
    {
        await using var server = new ServerFinto();
        var repository = RepositoryVero(server.Url);

        var creata = await repository.CreaAsync(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), 7m, "ok");
        server.PortaAllaVersione(2);

        // 1 e non creata.Version: la versione che ha in mano chi ha letto prima dell'altra scheda.
        var esito = await repository.SalvaAsync(creata.Id, 1, 8m, "meglio");

        Assert.Equal(EsitoSalvataggio.Conflitto, esito.Esito);
        Assert.Equal(2, esito.Aggiornata!.Version);
    }

    [Fact]
    public void Una_recensione_nasce_alla_versione_1_anche_nel_database()
    {
        var partenza = AppContext.BaseDirectory;
        string? file = null;
        for (var dir = new DirectoryInfo(partenza); dir is not null && file is null; dir = dir.Parent)
        {
            var candidato = Path.Combine(dir.FullName, "supabase", "migrations", "20260812200000_recensioni.sql");
            if (File.Exists(candidato))
                file = candidato;
        }
        if (file is null)
            throw new InvalidOperationException($"Migrazione delle recensioni non trovata risalendo da {partenza}");

        var senzaCommenti = File.ReadAllLines(file)
            .Select(riga => riga.Contains("--") ? riga[..riga.IndexOf("--", StringComparison.Ordinal)] : riga);
        var testo = string.Join('\n', senzaCommenti);

        var tabella = Regex.Match(testo, @"create\s+table\s+(?:if\s+not\s+exists\s+)?public\.reviews\s*\((?<corpo>.*?)\)\s*;",
            RegexOptions.IgnoreCase | RegexOptions.Singleline);
        Assert.True(tabella.Success, "la migrazione deve creare public.reviews");
        Assert.Matches(@"\bversion\s+integer\s+not\s+null\s+default\s+1\b", tabella.Groups["corpo"].Value);
    }

    // Tiene UNA riga di reviews con la sua versione. Ogni richiesta va in un compito suo, così due
    // richieste arrivate insieme si servono davvero insieme.
    private sealed class ServerFinto : IAsyncDisposable
    {
        private readonly HttpListener _ascolto = new();
        private readonly Task _ciclo;
        private readonly object _blocco = new();
        private readonly JsonObject _riga = new();
        private int _versione;
        private int _post;

        public ServerFinto()
        {
            var libero = new TcpListener(IPAddress.Loopback, 0);
            libero.Start();
            var porta = ((IPEndPoint)libero.LocalEndpoint).Port;
            libero.Stop();

            Url = $"http://localhost:{porta}";
            _ascolto.Prefixes.Add(Url + "/");
            _ascolto.Start();
            _ciclo = Task.Run(Accetta);
        }

        public string Url { get; }

        public int Post { get { lock (_blocco) return _post; } }

        public void PortaAllaVersione(int versione)
        {
            lock (_blocco) _versione = versione;
        }

        public async ValueTask DisposeAsync()
        {
            _ascolto.Close();
            await _ciclo;
        }

        private async Task Accetta()
        {
            while (true)
            {
                HttpListenerContext contesto;
                try
                {
                    contesto = await _ascolto.GetContextAsync();
                }
                catch (Exception)
                {
                    return; // il server è stato chiuso
                }
                _ = Task.Run(() => Servi(contesto));
            }
        }

        private void Servi(HttpListenerContext contesto)
        {
            try
            {
                string corpo;
                using (var lettore = new StreamReader(contesto.Request.InputStream, Encoding.UTF8))
                    corpo = lettore.ReadToEnd();
                var query = Uri.UnescapeDataString(contesto.Request.Url!.Query);

                int stato = 200;
                string json;
                lock (_blocco)
                {
                    switch (contesto.Request.HttpMethod)
                    {
                        case "POST":
                            _post++;
                            Crea(corpo);
                            stato = 201;
                            json = Riga();
                            break;
                        case "PATCH":
                            json = Modifica(query, corpo);
                            break;
                        default:
                            json = Riga();
                            break;
                    }
                }

                var byteRisposta = Encoding.UTF8.GetBytes(json);
                contesto.Response.StatusCode = stato;
                contesto.Response.ContentType = "application/json";
                contesto.Response.ContentLength64 = byteRisposta.Length;
                contesto.Response.OutputStream.Write(byteRisposta);
            }
            catch (Exception)
            {
                contesto.Response.StatusCode = 500;
            }
            finally
            {
                contesto.Response.Close();
            }
        }

        // La riga resta com'è arrivata, colonna per colonna: una richiesta incompleta si vede nella
        // risposta invece di essere completata dal server. Il corpo di un INSERT può essere un
        // oggetto o un array di uno.
        private void Copia(string corpo)
        {
            var radice = JsonNode.Parse(corpo)!;
            foreach (var (nome, valore) in (radice is JsonArray lista ? lista[0]! : radice).AsObject())
                _riga[nome] = valore?.DeepClone();
        }

        // Id e date le decide il server, e created_at e updated_at vogliono due valori distinti
        // (un JsonNode ha un solo genitore).
        private void Crea(string corpo)
        {
            Copia(corpo);
            _riga["id"] = Guid.NewGuid();
            _riga["created_at"] = DateTimeOffset.UtcNow;
            _riga["updated_at"] = DateTimeOffset.UtcNow;
            _versione = 1;
        }

        // La riga cambia solo se la versione chiesta nel filtro è quella che il server ha: la query
        // arriva come `version=eq.N` o dentro un `and=(…,version.eq.N)`, a seconda di come il client
        // compone il filtro.
        private string Modifica(string query, string corpo)
        {
            var filtro = Regex.Match(query, @"version(?:=|\.)eq\.(\d+)");
            if (!filtro.Success || int.Parse(filtro.Groups[1].Value) != _versione) return "[]";

            _versione++;
            Copia(corpo);
            _riga["updated_at"] = DateTimeOffset.UtcNow;
            return Riga();
        }

        // La versione viene sempre dal contatore del server, mai dal corpo ricevuto.
        private string Riga()
        {
            _riga["version"] = _versione;
            return $"[{_riga.ToJsonString()}]";
        }
    }
}
