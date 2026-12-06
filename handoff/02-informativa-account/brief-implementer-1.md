# Brief implementer 1 — Informativa, segnalazione, elimina account

ROOT (worktree): G:\Sviluppo\Eton\.unita\02-informativa-account — tutti i path qui sotto sono relativi a questa radice.
PROGETTO: nessun CLAUDE.md di progetto; convenzioni: commenti e nomi in italiano, commenti che spiegano il perché (vedi i file citati); `docs/direzione-visiva.md` per l'aspetto.
SPECIFICA-UI: guida approvata il 2026-12-06 | docs/direzione-visiva.md
WCAG: 2.1 AA

## Obiettivo
Chi usa Eton trova, dal Profilo e dal piede della navigazione larga: (1) una pagina «Informativa sulla privacy» leggibile anche senza essere entrato; (2) un link «Segnala un problema» che apre l'email con oggetto già scritto; (3) nel Profilo un pulsante «Elimina l'account», staccato da «Esci», che chiede conferma con una frase che dice cosa si perde, chiama la funzione SQL `public.delete_my_account()`, poi esce e porta a `benvenuto`. L'attesa è visibile e un secondo clic non parte due volte.

## TEST NUOVO
TEST NUOVO: Eton.Tests/ContattiTests.cs
TEST NUOVO: Eton.Tests/EliminazioneAccountTests.cs

Ordine obbligatorio: scrivi PRIMA i due file di test (nient'altro), lancia `mcp__synapse__test` con `root=G:\Sviluppo\Eton\.unita\02-informativa-account` e `filter=FullyQualifiedName~ContattiTests|FullyQualifiedName~EliminazioneAccountTests`: non compileranno. Nel tuo VERIFICA ricopia una riga per file, nel formato fisso:
    test rosso  <nome del file di test>: <riga d'errore del compilatore ricopiata dall'uscita di mcp__synapse__test>
Poi scrivi il codice di produzione e rilancia: devono passare.

Contenuto dei test (xunit, `using Eton.Services;`, stile di `Eton.Tests/CalcoliBudgetTests.cs` se esistono test su `RifiutoPerSovrapposizione`, altrimenti `[Fact]`/`[Theory]` semplici):
- `ContattiTests`: `Contatti.EmailSegnalazioni == "segnalazioni@example.invalid"`; `Contatti.MailtoSegnalazione` comincia con `"mailto:segnalazioni@example.invalid?subject="` e il resto, decodificato con `Uri.UnescapeDataString`, è uguale a `Contatti.OggettoSegnalazione`; l'oggetto non contiene spazi non codificati nell'URL (`!MailtoSegnalazione.Contains(' ')`).
- `EliminazioneAccountTests` su `AuthStateService.MessaggioRifiuto(string? corpo)`:
  - corpo `{"code":"P0001","details":null,"hint":null,"message":"Sei proprietario di uno spazio con altri membri."}` → restituisce esattamente `"Sei proprietario di uno spazio con altri membri."`;
  - codice diverso (`"42501"`) con un message → `null`;
  - `P0001` con message vuoto o solo spazi → `null`;
  - corpo `null`, `""`, `"non json"`, `"[]"` → `null`.

## File e cosa fare

### 1. `Services/Contatti.cs` (nuovo)
`public static class Contatti` in `namespace Eton.Services;` con:
- `public const string EmailSegnalazioni = "segnalazioni@example.invalid";` — commento: segnaposto, l'indirizzo vero lo sceglie il proprietario prima del rilascio (voce 04 del consenso 2026-12-06: fino al rilascio le segnalazioni arrivano per email); è l'unico posto da cambiare.
- `public const string OggettoSegnalazione = "Eton — segnalazione di un problema";`
- `public static readonly string MailtoSegnalazione = $"mailto:{EmailSegnalazioni}?subject={Uri.EscapeDataString(OggettoSegnalazione)}";`
Nient'altro nel file.

### 2. `Services/AuthStateService.cs`
- Estrai il corpo di `LogoutAsync` (righe 76-82) in un metodo privato `private async Task<bool> EsciEVaiAlBenvenutoAsync()` che fa esattamente le stesse quattro righe e restituisce `uscito`; `LogoutAsync()` diventa `=> await EsciEVaiAlBenvenutoAsync();` (o equivalente `public async Task LogoutAsync() { await …; }`). Il commento lungo resta su `LogoutAsync` (o si sposta sul privato, purché resti intero).
- Aggiungi:
  ```csharp
  public async Task<bool> EliminaAccountAsync()
  {
      var client = await _supabase.GetClientAsync();
      await client.Rpc<object?>("delete_my_account", new Dictionary<string, object>());
      return await EsciEVaiAlBenvenutoAsync();
  }
  ```
  `SupabaseClient.Rpc<T>` (`Services/SupabaseClient.cs:42`) vuole un dizionario non nullo: un dizionario vuoto è la chiamata senza argomenti. L'eccezione della chiamata NON si cattura qui: arriva alla pagina, che decide cosa mostrare. Doc-comment: true = account cancellato e sessione locale chiusa; false = cancellato ma la sessione locale non si è lasciata azzerare (la navigazione allora ricarica la pagina, come in `LogoutAsync`); un'eccezione = non cancellato. Spiega che la funzione SQL è dell'unità 01-inviti-sicuri e che può rifiutare con un messaggio leggibile (proprietario di uno spazio condiviso con altri membri).
- Aggiungi `public static string? MessaggioRifiuto(string? corpo)`: pattern di `Services/CalcoliBudget.cs:88-103` (`JsonDocument.Parse` in try/catch `JsonException`, oggetto, proprietà stringa). Restituisce il valore di `"message"` solo se `"code"` è `"P0001"` (eccezione sollevata da `raise exception` nella funzione SQL) e il messaggio non è vuoto né solo spazi; altrimenti `null`. Commento: gli altri codici portano testo tecnico (SQLSTATE, tabelle, GRANT) che non va all'utente — vedi il commento di `Pages/CollectionDetail.razor:245-249`; solo `P0001` è un testo scritto apposta per chi legge. `using System.Text.Json;` in testa.

### 3. `Pages/Profile.razor` (+ `Pages/Profile.razor.css` nuovo)
Dopo il blocco `<div class="azioni">` con «Esci» (righe 34-38), sempre dentro il ramo `else`, aggiungi in quest'ordine:
- un `<nav class="profilo-collegamenti" aria-label="Informazioni">` con due link: `<a href="privacy">Informativa sulla privacy</a>` e `<a href="@Contatti.MailtoSegnalazione">Segnala un problema</a>`;
- una zona separata `<section class="zona-elimina" aria-labelledby="titolo-elimina">` con `<h2 id="titolo-elimina">Elimina l'account</h2>`, un `<p class="testo-tenue">` di una riga («Cancella per sempre il tuo account e i tuoi dati da Eton.»), l'eventuale errore e una `<div class="azioni">` che contiene `<ConfermaAzione>` (`Shared/ConfermaAzione.razor`) con: `Etichetta="Elimina l'account"`, `EtichettaConferma="@(eliminando ? "Elimino…" : "Sì, elimina l'account")"`, `Occupato="@(eliminando || occupato)"`, `Chiave="@("account")"`, `OnConferma="Elimina"`, e `Avvertenza` = `<p class="conferma-elimina" role="alert">Eliminando l'account cancelli per sempre il tuo spazio personale con tutto ciò che contiene — note, collezioni, voti, spese e budget — e ciò che hai scritto negli spazi condivisi. Non si può annullare.</p>`.
- Il pulsante «Esci» esistente: `disabled="@(occupato || eliminando)"`.
- Errore: `@if (!string.IsNullOrEmpty(erroreElimina)) { <div class="errore" role="alert">@erroreElimina</div> }` dentro la zona, prima della `<div class="azioni">` (classe `.errore` già in `wwwroot/css/app.css:726`).
- `@code`: campi `private bool eliminando; private string? erroreElimina;` e
  ```csharp
  private async Task Elimina()
  {
      if (eliminando) return;          // il secondo clic non parte
      eliminando = true;
      erroreElimina = null;
      try
      {
          await AuthState.EliminaAccountAsync();
      }
      catch (PostgrestException ex) when (AuthStateService.MessaggioRifiuto(ex.Content) is { } leggibile)
      {
          Diagnostica.ErroreGestito($"[Profilo] Eliminazione dell'account rifiutata: {ex.Message}");
          erroreElimina = leggibile;
          eliminando = false;
      }
      catch (Exception ex)
      {
          Diagnostica.ErroreGestito($"[Profilo] Eliminazione dell'account non riuscita: {ex.Message}");
          erroreElimina = "Non è stato possibile eliminare l'account: può essere la connessione. Il tuo account e i tuoi dati sono ancora qui. Riprova fra un momento.";
          eliminando = false;
      }
  }
  ```
  Su successo `eliminando` resta vero: la navigazione verso `benvenuto` è già partita. Mai `Diagnostica.ErroreNonSegnalato` (accenderebbe la barra «errore imprevisto»). Il `using` di `PostgrestException` è quello che usa `Pages/BudgetEdit.razor` (controlla in testa al file o in `_Imports.razor`).
- Aggiorna il paragrafo d'aiuto su «Esci» (riga 16) o aggiungi un `<p>` all'`Aiuto`: «“Elimina l'account” invece cancella tutto, su ogni dispositivo, e non si annulla.» Aggiorna il commento in testa (righe 9-11) che dice «tre cose e basta».
- `Pages/Profile.razor.css` (nuovo, CSS isolato), valori dalla guida mappati sulle variabili di `app.css` (NON toccare `app.css` né `:root`):
  - `.profilo-collegamenti`: `display:flex; flex-wrap:wrap; gap: var(--s2) var(--s5); margin-top: var(--s5);` link alti almeno `var(--tocco)` (`display:inline-flex; align-items:center; min-height: var(--tocco);`), `font-size: var(--t-md)`, colore `var(--accento)` (blu = premere), sottolineati.
  - `.zona-elimina`: `margin-top: var(--s7); padding-top: var(--s5); border-top: 1px solid var(--bordo-forte);` (guida §7 regola 3: zona propria con filetto e 24px sopra).
  - `.zona-elimina h2`: `font-size: var(--t-lg); font-weight: 600; margin: 0 0 var(--s2); color: var(--testo);`
  - `.conferma-elimina` (il riquadro di conferma, guida «Riquadro di conferma distruttiva»): `flex-basis:100%; margin:0 0 var(--s2); padding: var(--s3) var(--s4); border:1px solid rgba(255,155,155,.35); background: rgba(255,155,155,.05); color: var(--testo); font-size: var(--t-md); border-radius: 0;` Serve `::deep` se il `<p>` è reso dentro `ConfermaAzione` (lo è: la Avvertenza è un RenderFragment del genitore, quindi porta l'attributo di scope di Profile — verificalo guardando come un altro `.razor.css` del progetto tratta i contenuti passati a un figlio; se non ne trovi, usa `::deep .conferma-elimina` dentro `.zona-elimina`).
  - Nella zona il pulsante distruttivo NON va spinto a destra: `.zona-elimina .azioni ::deep .azione-distruttiva { margin-left: 0; }` (la regola globale `app.css:882` lo spinge a destra; qui non c'è un «Salva» da cui allontanarlo, è già in una zona propria). Se `::deep` non è applicabile alla forma, scegli la forma corretta del CSS isolato di Blazor e dillo in DEVIAZIONI.

### 4. `Pages/Privacy.razor` (+ `Pages/Privacy.razor.css`) — nuovi
- `@page "/privacy"`, `@layout VetrinaLayout` (come `Pages/Benvenuto.razor:1-2`): fuori da `MainLayout`, quindi fuori da `AuthRedirect`, quindi leggibile senza accesso. Nessun servizio iniettato, nessun accesso a rete. `<PageTitle>Informativa sulla privacy — Eton</PageTitle>`.
- Markup: `<article class="informativa">` con:
  1. link in alto `<a href="" class="torna">← Torna a Eton</a>` (la radice: chi non è entrato viene portato a `benvenuto` da `AuthRedirect`);
  2. `<h1>Informativa sulla privacy</h1>`;
  3. `<p class="bozza" role="note"><strong>Bozza — da completare prima del rilascio.</strong> Le parti fra parentesi quadre mancano ancora.</p>`;
  4. le sezioni `<h2>` + paragrafi/elenchi qui sotto. I segnaposto vanno resi come `<mark class="segnaposto">[TITOLARE]</mark>` ecc.

  Testo (scrivilo così, in italiano semplice; puoi correggere solo refusi):
  - **Chi tiene i dati** — «Eton è tenuto da <mark>[TITOLARE]</mark>. Per qualunque domanda su questi dati scrivi a <mark>[EMAIL]</mark>.»
  - **Quali dati tiene Eton** — elenco:
    - «Dal tuo account Google: nome, indirizzo email e l'indirizzo della foto del profilo. Eton non riceve la tua password di Google.»
    - «Ciò che scrivi tu: gli spazi e chi ne fa parte, le note, le collezioni con i loro elementi, i voti e le recensioni, le spese, le spese ricorrenti e i budget.»
    - «Sul tuo dispositivo, nella memoria del browser: la sessione d'accesso, lo spazio che stavi usando, e per pochi istanti durante l'accesso un codice di verifica. Si cancellano quando premi “Esci”.»
  - **Dove stanno** — «I dati che scrivi e il tuo account stanno nel database di Supabase, il servizio che Eton usa per l'accesso e per salvare i dati (server in <mark>[REGIONE]</mark>). L'accesso passa da Google: Google sa che hai usato il tuo account per entrare in Eton. Il sito è pubblicato su GitHub Pages.»
  - **Chi li vede** — «Ciò che scrivi nel tuo spazio personale lo vedi solo tu. Ciò che scrivi in uno spazio condiviso lo vedono i membri di quello spazio, insieme al tuo nome e alla tua foto. La tua email non la vede nessun altro membro.»
  - **Cosa Eton non fa** — «Nessuna pubblicità, nessuno strumento di statistica o di tracciamento, nessuna vendita di dati. I caratteri del sito sono serviti da Eton stesso, non da servizi esterni.»
  - **Per quanto tempo** — «Finché tieni l'account. Le copie di sicurezza del database: <mark>[DA COMPLETARE: se esistono e per quanto restano]</mark>.»
  - **Come cancellarli** — «Un dato alla volta: lo elimini dall'app, dove l'hai scritto. Tutto insieme: Profilo → “Elimina l'account”. Cancella l'account e i tuoi dati, e non si annulla. Per tutto il resto (una copia dei tuoi dati, una correzione) scrivi a <mark>[EMAIL]</mark>.»
  - **Segnalare un problema** — «Se qualcosa non funziona: <a href="@Contatti.MailtoSegnalazione">Segnala un problema</a> (si apre la tua email con l'oggetto già scritto).»
  - riga finale fioca: «Ultimo aggiornamento: <mark>[DATA]</mark>.»
- Commento Razor in testa: perché `VetrinaLayout` (pubblica), perché nessun dato è letto a runtime, che i fatti vengono dal codice (sessione: `Services/BrowserSessionHandler.cs`, spazio: `Services/SpaceStateService.cs`, codice di verifica: `Services/PkceStore.cs`; tabelle: `supabase/migrations/`) e che i segnaposto li completa il proprietario prima del rilascio. Le tre frasi sulle AI del consenso NON vanno nel testo (Eton oggi non ha funzioni AI).
- `Pages/Privacy.razor.css`: colonna leggibile e nero pieno, valori della guida su variabili esistenti:
  - `.informativa { max-width: 42rem; margin-inline: auto; padding: var(--s7) 1.25rem var(--s8); color: var(--testo); font-size: var(--t-base); line-height: 1.6; }`
  - `h1 { font-size: var(--t-2xl); line-height: 1.08; letter-spacing: -.02em; font-weight: 600; margin: var(--s5) 0 var(--s4); padding-bottom: var(--s4); border-bottom: 1px solid var(--bordo-forte); }`
  - `h2 { font-size: var(--t-lg); font-weight: 600; margin: var(--s6) 0 var(--s2); }`
  - `p, li { color: var(--testo-tenue); }` (contrasto #a1a1a1 su nero ≥ 4,5:1), `ul { padding-left: 1.25rem; }`, `li + li { margin-top: var(--s2); }`
  - `.bozza { border: 1px solid rgba(255,155,155,.35); background: rgba(255,155,155,.05); color: var(--testo); padding: var(--s3) var(--s4); font-size: var(--t-md); }`
  - `.segnaposto { background: transparent; color: var(--errore); font-family: var(--mono); font-size: .95em; }`
  - `.torna`, e i link nel testo: colore `var(--accento)`, `.torna` alto almeno `var(--tocco)` (`display:inline-flex; align-items:center; min-height: var(--tocco);`), `font-size: var(--t-md)`.
  - `.aggiornato { font-size: var(--t-sm); color: var(--testo-fioco); margin-top: var(--s7); }` (non sotto 12px: regola 1 della guida).

### 5. `Shared/Navigazione.razor` (+ `Shared/Navigazione.razor.css` nuovo)
- Dopo la `<div class="nav-piede">` (righe 40-53), dentro la `<nav>`, aggiungi `<div class="nav-note"><a href="privacy">Privacy</a><a href="@Contatti.MailtoSegnalazione">Segnala un problema</a></div>`.
- Aggiorna il commento in testa (righe 11-25) con una frase: la riga dei due link esiste solo nella forma larga, come marchio e piede; sul telefono gli stessi due link stanno nel Profilo.
- `Shared/Navigazione.razor.css` (nuovo): `.nav-note { display: none; }` e `@media (min-width: 64rem) { .nav-note { display:flex; flex-wrap:wrap; gap: 0 var(--s4); padding: var(--s2) var(--s3) var(--s3); } .nav-note a { display:inline-flex; align-items:center; min-height: 44px; font-size: var(--t-sm); color: var(--testo-fioco); text-decoration: none; } .nav-note a:hover, .nav-note a:focus-visible { color: var(--testo); text-decoration: underline; } }` — 64rem è il punto in cui `app.css:2450` mostra la barra laterale e `.nav-piede`: verifica che `.nav-piede` sia davvero dentro quel `@media` (riga 2549) e usa lo stesso valore.
- Controlla che `Contatti` sia raggiungibile nei `.razor` (`_Imports.razor` ha già `@using Eton.Services`? se no, `@using Eton.Services` in testa ai file che lo usano).

## NON TOCCARE
`supabase/`, `docs/`, `Services/SpaceRepository.cs`, `Services/SupabaseClient.cs`, `Services/SupabaseService.cs`, `Pages/SpaceDetail.razor`, `Pages/Spaces.razor`, `Pages/Home.razor`, `Pages/Benvenuto.razor`, `wwwroot/` (in particolare `wwwroot/css/app.css`), `Shared/ConfermaAzione.razor`, `Layout/`, `handoff/` (salvo nulla), `_Imports.razor` salvo l'aggiunta di una riga `@using` se proprio manca.

## Budget di complessità
Al più due tipi nuovi: `Contatti` e nessun altro (i test sono classi di test, non contano). Nessuna astrazione nuova oltre al metodo privato `EsciEVaiAlBenvenutoAsync` (due call-site). Niente componenti nuovi in `Shared/`. Niente JavaScript.

## Verifica
verifica: `mcp__synapse__diagnostics` sui file toccati, poi `mcp__synapse__build`/`test` (in un worktree con `root=G:\Sviluppo\Eton\.unita\02-informativa-account`); `dotnet build|test` in shell lo nega `hooks/build-via-synapse.ps1`, e solo se il tool synapse fallisce si rilancia con `SYNAPSE_DOWN=1` davanti (PowerShell: `$env:SYNAPSE_DOWN=1;`), detto nel resoconto. Suite intera verde alla fine (`mcp__synapse__test` senza filtro).

Restituisci FATTO / DEVIAZIONI / VERIFICA (con le righe `test rosso`) / NOTE, e l'elenco dei file creati.
