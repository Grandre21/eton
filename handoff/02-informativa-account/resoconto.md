UNITÀ: 02 — ESITO: FATTO
TOCCATI:
- Pages/Privacy.razor → +53/−0 (nuovo)
- Pages/Privacy.razor.css → +64/−0 (nuovo)
- Pages/Profile.razor → +60/−4
- Pages/Profile.razor.css → +52/−0 (nuovo)
- Services/AuthStateService.cs → +46/−1
- Services/Contatti.cs → +15/−0 (nuovo)
- Shared/Navigazione.razor → +7/−0
- Shared/Navigazione.razor.css → +27/−0 (nuovo)
- Eton.Tests/ContattiTests.cs → +18/−0 (nuovo)
- Eton.Tests/EliminazioneAccountTests.cs → +29/−0 (nuovo)
- handoff/02-informativa-account/brief-implementer-1.md → +137/−0 (nuovo)
- handoff/02-informativa-account/brief-implementer-2.md → +40/−0 (nuovo)

REVIEW:
review: 1 — informativa, segnalazione, elimina account (brief-implementer-1.md)
  bug-hunter      RILIEVI: 0
  conformity      RILIEVI: 3
                  NON VERIFICABILE — per live-testing/ui-critic: l'effetto reale di `.zona-elimina .azioni ::deep .azione-distruttiva { margin-left: 0 }` contro `.azioni .azione-distruttiva { margin-left: auto }` (app.css:882), e la resa del riquadro `.conferma-elimina` con `flex-basis:100%` dentro il flex di `.azioni`.
  threat-hunter   RILIEVI: 0
  backend-expert  RILIEVI: 3
                  NON VERIFICABILE — per live-testing/ui-critic: in Shared/Navigazione.razor.css:16 i link di `.nav-note` hanno `min-height: 44px` mentre il progetto ha `--tocco: 48px` (wwwroot/css/app.css:219) e gli altri due CSS nuovi usano `var(--tocco)`; il valore viene dal brief, non c'è un commento che dica se la differenza è voluta. Da guardare a schermo anche: `.zona-elimina .azioni ::deep .azione-distruttiva { margin-left: 0 }` (Pages/Profile.razor.css:48) che deve vincere su `.azioni .azione-distruttiva { margin-left: auto }` (app.css:882), e il riquadro `.conferma-elimina` senza `::deep` reso dentro `ConfermaAzione`.
  test rosso      ContattiTests.cs: Eton.Tests/ContattiTests.cs:9:57  error CS0103: The name 'Contatti' does not exist in the current context [Eton.Tests]
  test rosso      EliminazioneAccountTests.cs: Eton.Tests/EliminazioneAccountTests.cs:10:30  error CS0117: 'AuthStateService' does not contain a definition for 'MessaggioRifiuto' [Eton.Tests]
  checker         VERDETTI: fondati 0 · infondati 0 · fuori scope 3 · non verificabili 0
                  ROSSO: confermati 2 · non confermati 0 · non verificabili 0
  live-testing    non lanciato — §7 alla sessione con l'utente (GATE del mandato: unità in background senza browser integrato)
  ui-critic       non lanciato — §7 alla sessione con l'utente (tabella §7 riga 3: file .razor nuovo e .razor.css toccati, metro SPECIFICA-UI) — 10 files changed, 376 insertions(+), 4 deletions(-)
review: 2 — correzioni dalla review (brief-implementer-2.md)
  bug-hunter      RILIEVI: 0
  threat-hunter   RILIEVI: 0
  conformity      non lanciato — 5 files changed, 15 insertions(+), 21 deletions(-)
  backend-expert  non lanciato — 5 files changed, 15 insertions(+), 21 deletions(-)
                  · 0 create mode · 0 dichiarazioni/endpoint
  checker         VERDETTI: risolti 4 · non risolti 0 · non verificabili 0

CONTRATTI:
- `public async Task<bool> EliminaAccountAsync()` — Services/AuthStateService.cs:96; chiama `await client.Rpc<object?>("delete_my_account", new Dictionary<string, object>());` (Services/AuthStateService.cs:99): dizionario vuoto perché il wrapper `SupabaseClient.Rpc<T>` (Services/SupabaseClient.cs:42) non accetta null; è la chiamata senza argomenti. true = cancellato e sessione locale chiusa; false = cancellato ma la sessione locale non si è azzerata (la navigazione ricarica la pagina); eccezione = non cancellato, la gestisce la pagina.
- `public async Task<bool> LogoutAsync()` — Services/AuthStateService.cs:78 (prima `Task`): ora restituisce il bool che `EliminaAccountAsync` inoltra; unico altro chiamante Pages/Profile.razor (Esci), che lo scarta.
- `public static string? MessaggioRifiuto(string? corpo)` — Services/AuthStateService.cs:108: il `message` del corpo PostgREST solo se `code` = `P0001` (un `raise exception` della funzione SQL), altrimenti null; Profile lo mostra com'è, con `Diagnostica.ErroreGestito` (stdout, nessuna barra «errore imprevisto»).
- Lato SQL consumo solo il nome e la forma del contratto (`public.delete_my_account() returns void`); la funzione non esiste ancora sul database.

ADJUDICA:
- conformity C1: infondato — i rgba sono i valori del «Riquadro di conferma distruttiva» della SPECIFICA-UI approvata, mentre `--errore-bordo`/`--errore-sfondo` di app.css sono colori diversi (#5e2b2e, #241416) e app.css è fuori perimetro; aggiunto solo un commento che cita la guida — docs/direzione-visiva.md:34 `bordo rgba(255,155,155,.35), fondo rgba(255,155,155,.05)` (riverificato da me sulla guida: è l'infondato del campione)
- conformity C2: fondato → corretto — il brief 1 era incoerente (44px qui, `var(--tocco)` negli altri link) — `min-height: 44px;`
  verificato: risolto — Shared/Navigazione.razor.css:16 `min-height: var(--tocco);`
- conformity C3: fuori scope — spostare `MessaggioRifiuto` in una classe statica comune tocca Services/Testi.cs o Services/CalcoliBudget.cs, fuori dal perimetro del mandato — `public static string? MessaggioRifiuto(string? corpo)`
- backend-expert BE1: fondato → corretto — il privato `EsciEVaiAlBenvenutoAsync` staccava le righe di LogoutAsync dal suo commento; tolto, e `LogoutAsync` restituisce il bool (la firma `Task<bool>` di `EliminaAccountAsync` è del contratto e resta) — `private async Task<bool> EsciEVaiAlBenvenutoAsync()`
  verificato: risolto — Services/AuthStateService.cs:78-85 e :100
- backend-expert BE2: fondato → corretto — condizione a sei clausole con variabile `out` usata dopo l'if; ora a passi con la funzione locale `Testo` — `if (radice.ValueKind != JsonValueKind.Object || !radice.TryGetProperty("code", out var codice) …`
  verificato: risolto — Services/AuthStateService.cs:115-118
- backend-expert BE3: fondato → corretto — un test confrontava la costante con una sua copia e il letterale era ricopiato — `Assert.Equal("segnalazioni@example.invalid", Contatti.EmailSegnalazioni);`
  verificato: risolto — Eton.Tests/ContattiTests.cs:10

FUORI SCOPE:
- conformity C3: `MessaggioRifiuto` è un helper puro nel servizio di sessione; il posto naturale è una classe statica comune (come `CalcoliBudget.RifiutoPerSovrapposizione`), da spostare quando un'unità ha quel file nel perimetro.

GATE: mcp__synapse__build root=G:\Sviluppo\Eton\.unita\02-informativa-account → build: succeeded — 0 errors, 0 warnings — 3.6s — root: G:/Sviluppo/Eton/.unita/02-informativa-account
GATE: mcp__synapse__test root=G:\Sviluppo\Eton\.unita\02-informativa-account → test: 0 failed, 462 passed, 0 skipped — 5.7s — root: G:/Sviluppo/Eton/.unita/02-informativa-account

SCOSTAMENTI:
- §7 non fatto qui (unità in background, nessun browser integrato): va alla sessione con l'utente. Cosa guardare:
  1. /privacy aperta da anonimo (finestra senza accesso): si legge, niente rimbalzo a «benvenuto»; il riquadro «Bozza — da completare prima del rilascio» in testa; i segnaposto [TITOLARE], [EMAIL], [REGIONE], [DA COMPLETARE …], [DATA] ben visibili in rosso tenue; «← Torna a Eton» porta alla radice.
  2. Profilo (telefono e largo): sotto «Esci» i due link «Informativa sulla privacy» e «Segnala un problema»; «Segnala un problema» apre il programma di posta con oggetto «Eton — segnalazione di un problema» e destinatario segnalazioni@example.invalid.
  3. Zona «Elimina l'account» staccata da «Esci» (filetto, 48px sopra): il primo clic mostra il riquadro rosato con la frase su cosa si perde e «Sì, elimina l'account» / «Annulla»; il pulsante distruttivo NON spinto a destra (la regola `::deep` deve vincere su app.css:882); il riquadro `.conferma-elimina` largo quanto la riga.
  4. Con la funzione SQL non ancora sul database, «Sì, elimina l'account» deve mostrare il messaggio generico («Non è stato possibile eliminare l'account… Il tuo account e i tuoi dati sono ancora qui») senza la barra gialla «errore imprevisto», e i pulsanti tornano attivi; durante l'attesa «Elimino…» e tutto disabilitato.
  5. Barra laterale da 64rem: sotto il piede i link «Privacy» e «Segnala un problema», fiochi, bersaglio 48px.
  6. Prova vera della cancellazione solo dopo che lo script dell'unità 01 è stato lanciato, su un account di prova.
- `Rpc<object?>` su una funzione `void`: bug-hunter l'ha verificato sul decompilato di Supabase.Postgrest 4.4.0 (contenuto vuoto → `default`, nessuna eccezione sul successo); non provato contro il database (la funzione non c'è ancora). Niente `doc-checker`: nessuna rete in questo lotto.
- La frase di conferma («cancelli per sempre il tuo spazio personale con tutto ciò che contiene — note, collezioni, voti, spese e budget — e ciò che hai scritto negli spazi condivisi») l'ho confrontata con la bozza ancora in corso della migrazione dell'unità 01 (`.unita/01-inviti-sicuri/supabase/migrations/20261207000000_inviti_sicuri.sql:291-318`, letta in sola lettura): lì gli spazi condivisi con altri membri passano al membro più anziano invece di rifiutare, e cascade cancella ciò che l'utente ha scritto anche negli spazi altrui. La frase è coerente; se la 01 cambia, va riallineata. Con quella bozza l'unico `raise exception` è `'non autenticato'` (P0001): arriverebbe all'utente così com'è (rilievo non contato di bug-hunter).
- Il capo può ignorare: la pagina /privacy non è collegata dalla vetrina (`Pages/Benvenuto.razor` è in NON TOCCARE); oggi ci si arriva dal Profilo, dalla barra larga e dall'indirizzo diretto.
- Nessun file fuori perimetro toccato; i due brief sono in `handoff/02-informativa-account/`.

DECISIONI DELL'UTENTE QUI: nessuna

DA RATIFICARE:
- Segnaposto da completare prima del rilascio: indirizzo delle segnalazioni (`Services/Contatti.cs`, `segnalazioni@example.invalid`), e nell'informativa [TITOLARE], [EMAIL], [REGIONE] dei server Supabase, copie di sicurezza e durata, [DATA]. Raccomandazione: li scrive l'utente, poi si toglie il riquadro «Bozza».
- Testo dell'informativa: scritto dai fatti del codice (sessione, spazio e codice di verifica nel browser; tabelle in supabase/migrations; caratteri serviti dall'app; nessuno strumento di statistica); le tre frasi sulle AI del consenso 2026-12-06 NON sono entrate, perché Eton oggi non ha funzioni AI. Raccomandazione: rilettura dell'utente prima di pubblicarla.
- L'informativa usa il layout della vetrina (pubblica, senza barra di navigazione): aperta da dentro l'app si torna con «← Torna a Eton». Raccomandazione: tenere così; annullare = togliere `@layout VetrinaLayout` (diventerebbe privata).
- Link «Segnala un problema» con solo l'oggetto, senza traccia nel corpo della mail. Raccomandazione: tenere; un corpo guidato si aggiunge in `Contatti.MailtoSegnalazione`.

SEGNALAZIONI: nessuna
COMMIT: d3874e3
