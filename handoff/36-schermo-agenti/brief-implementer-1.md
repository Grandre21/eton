# Brief 1 — solo test (giro rosso)

RADICE: `G:\Sviluppo\Eton\.unita\36-schermo-agenti` (worktree; tutti i path sono relativi a questa).
PROGETTO: nessuno (il progetto non ha un `CLAUDE.md`; le convenzioni si leggono dai file omologhi citati).

Scrivi SOLO due file di test. Il codice di produzione che usano non esiste ancora: non crearlo, il progetto di test non deve
compilare, ed è voluto. **Non lanciare build né test**: lo fa la sessione. Niente altro va toccato.

## Firme che i test usano (le scriverà il brief 2)

```csharp
namespace Eton.Models;
public sealed class ChiaveAgente      // [JsonProperty] di Newtonsoft, come ConteggioRecensioni in Services/ReviewRepository.cs:22
{
    Guid Id; string Label; string[] Scopes; DateTime CreatedAt; DateTime ExpiresAt; DateTime? RevokedAt; DateTime? LastUsedAt; int CallsToday;
    public bool Attiva(DateTime adesso);   // non revocata e non scaduta; confronta in UTC
}
public sealed class ChiaveCreata { string Key; DateTime ExpiresAt; }
public sealed record PermessoAgente(string Codice, string Nome, string Spiegazione)
{ public static readonly IReadOnlyList<PermessoAgente> Tutti; }   // lettura, movimenti, configurazione

namespace Eton.Services;
public static class IstruzioniAgente
{
    public const string Percorso = "agente/istruzioni.md";           // relativo a wwwroot
    public static bool Completo(string modello);                      // il modello contiene tutti e quattro i segnaposto
    public static string Componi(string modello, string urlSupabase, string chiavePubblica, string chiavePersonale, IEnumerable<string> permessi);
}
public class ChiaviAgenteRepository { internal static bool FunzioneAssente(string? corpo); }   // corpo JSON con "code":"PGRST202"
```
Segnaposto del modello: `{{INDIRIZZO}}`, `{{CHIAVE_PUBBLICA}}`, `{{CHIAVE_PERSONALE}}`, `{{PERMESSI}}`. `{{INDIRIZZO}}` diventa
`<urlSupabase senza barra finale>/rest/v1/rpc`; `{{PERMESSI}}` i codici separati da «, ».

## File

`TEST NUOVO: Eton.Tests/IstruzioniAgenteTests.cs` — classe `IstruzioniAgenteTests`. Lettura dei file del repository risalendo le
cartelle, come `Leggi` in `Eton.Tests/ApiAgenteTests.cs:11` (copiala: l'aiutante comune è una decisione dell'utente ancora aperta).
Il file è `wwwroot/agente/istruzioni.md`, la migration `supabase/migrations/20261221900000_api_agente.sql`.
1. `Le_istruzioni_descrivono_tutte_e_sole_le_funzioni_dell_agente`: l'insieme delle parole `agent_\w+` nel file è uguale all'insieme
   delle funzioni concesse ad `anon` nella migration (stessa espressione di `ConcesseA`, `ApiAgenteTests.cs:34`).
2. `Ogni_esempio_ha_i_parametri_della_funzione`: ogni titolo `### ` seguito dal nome fra apici inversi (`### `agent_x``) ha, prima del
   titolo successivo, un blocco ```` ```json ```` che si interpreta come oggetto e le cui proprietà, in ordine, sono i parametri della
   funzione nella migration (estrazione come `ApiAgenteTests.cs:90` circa, metodo `I_parametri_di_una_funzione_concessa…`). I titoli
   così trovati sono sei: verificalo, o il test passerebbe a vuoto.
3. `Il_file_pubblico_non_contiene_chiavi`: né `eton_ak_` seguito da caratteri esadecimali, né `eyJ` (inizio di un JWT), né `supabase.co`.
4. `Il_modello_pubblico_ha_i_quattro_segnaposto_una_volta`: `Completo` è vero, e ognuno compare una volta sola.
5. `Componi_mette_i_valori_e_non_lascia_segnaposto`: col file vero e valori finti (`https://esempio.test/`, `pubblica-finta`,
   `personale-finta`, permessi lettura e movimenti): contiene `https://esempio.test/rest/v1/rpc`, i valori, `lettura, movimenti`, la
   chiave personale una volta sola, e nessun `{{`.
6. `Un_modello_senza_un_segnaposto_non_e_completo`: `Theory`, uno per segnaposto tolto, più la pagina `<!DOCTYPE html>…` (ciò che un
   server può restituire al posto del file mancante).

`TEST NUOVO: Eton.Tests/ChiaveAgenteTests.cs` — classe `ChiaveAgenteTests`.
1. `Una_chiave_si_legge_dalla_risposta_del_database`: `JsonConvert.DeserializeObject<List<ChiaveAgente>>` nudo su un JSON scritto a mano
   con gli otto campi (`id,label,scopes,created_at,expires_at,revoked_at,last_used_at,calls_today`), date come
   `2026-12-21T20:15:00.123456+00:00`, `revoked_at` null: tutti i campi letti, gli istanti confrontati in UTC.
2. `La_chiave_creata_si_legge_dalla_risposta`: `{"id":"…","key":"chiave-finta","expires_at":"…"}`.
3. `Attiva_solo_se_non_revocata_e_non_scaduta`: attiva; revocata; scaduta; scadenza uguale ad adesso → non attiva.
4. `I_permessi_sono_quelli_della_migration`: i codici di `PermessoAgente.Tutti` sono quelli del vincolo `assistant_keys_scopes_valori`
   (dalla riga `array[...]` nella migration).
5. `Una_funzione_che_manca_si_riconosce_dal_codice`: `Theory` — `PGRST202` vero; `42501`, `P0001`, null, `""`, `non json`, `[]` falso.

Convenzioni: nomi in italiano con i trattini bassi, commenti brevi solo sul perché, come negli omologhi. UTF-8 senza BOM, LF.
Budget di complessità: nessun tipo d'appoggio, nessun test oltre questi.

Torna con `FATTO / DEVIAZIONI / VERIFICA / NOTE`; in `VERIFICA` scrivi che non hai lanciato nulla.
