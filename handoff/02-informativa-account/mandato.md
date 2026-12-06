UNITÀ: 02/02 (lotto 1) — Informativa sulla privacy, segnalazione via email, cancellazione dell'account

OBIETTIVO: chi usa Eton trova, dal Profilo e dal piede della navigazione, (1) una pagina «Informativa sulla privacy»
leggibile anche senza essere entrato (quali dati tiene l'app, dove, per quanto, come cancellarli, chi contattare);
(2) un link «Segnala un problema» che apre l'email con oggetto già scritto; (3) nel Profilo un pulsante «Elimina
l'account», staccato da «Esci», che chiede conferma con una frase che dice cosa si perde, chiama la funzione del
contratto, poi esce e porta alla pagina di benvenuto. L'attesa è visibile e un secondo clic non parte due volte.

FONTI: `handoff/consenso-2026-12-06/esito.md` voce 01 punto 7 e voce 04 (console = email fino al rilascio);
`handoff/analisi-2026-12-06/prodotto.md`; `handoff/analisi-2026-12-06/semplificazione.md` voce 7 (azioni che cancellano
lontane da Salva). Aspetto: `docs/direzione-visiva.md` (guida approvata il 2026-12-06) → nel brief `SPECIFICA-UI: guida
approvata il 2026-12-06 | docs/direzione-visiva.md`, con i valori presi da lì e mappati sulle variabili che `app.css` ha
oggi; non cambiare le variabili di `:root` (è la tranche grafica del lotto 2).

DATI CHE NON HAI: l'indirizzo email per le segnalazioni e i dati del titolare dell'informativa non li conosci e non li
cerchi in file personali: una costante unica (es. `Contatti.EmailSegnalazioni`) con valore segnaposto
`segnalazioni@example.invalid` e, nell'informativa, segnaposto `[TITOLARE]`, `[EMAIL]` ben visibili. La pagina dice in
testa «Bozza — da completare prima del rilascio». Mettilo in `DA RATIFICARE`. Il testo è una bozza onesta sui fatti
del codice (Supabase, cosa salva, nessun tracciamento se non ce n'è): non inventare servizi che l'app non usa.

PERIMETRO: pagina nuova in `Pages/` (es. `Pages/Privacy.razor` + `.razor.css`) · `Pages/Profile.razor` (+ `.razor.css`)
· `Services/AuthStateService.cs` (metodo nuovo `Task<bool> EliminaAccountAsync()`) · `Shared/Navigazione.razor` (+
`.razor.css`) solo per il link di piede · `Layout/VetrinaLayout.razor` solo se serve per la pagina pubblica · un file
nuovo per la costante dei contatti · `Eton.Tests/` (test nuovi) · `handoff/02-informativa-account/`.
NON TOCCARE: `supabase/` (la funzione SQL la crea l'unità 01), `docs/sql/`, `Services/SpaceRepository.cs`,
`Pages/SpaceDetail.razor`, `Pages/Spaces.razor`, `Pages/Home.razor`, `Pages/Benvenuto.razor`, `wwwroot/css/app.css`,
`handoff/PIANO.md`, `handoff/CODA.md`, `docs/direzione-visiva.*`.

CAPO: ETON COORD 01
CONTRATTI: consumi la funzione SQL dell'unità 01, che in questo lotto non c'è ancora sul database:
  `public.delete_my_account() returns void` — chiamata `Rpc("delete_my_account", null)`; se l'utente è proprietario di
  uno spazio condiviso con altri membri può alzare un'eccezione con un messaggio leggibile: mostrala com'è, senza
  la barra «errore imprevisto». Esponi `Task<bool> EliminaAccountAsync()` su `AuthStateService` (true = cancellato e
  uscito). Nient'altro passa fra le due unità.
STATO: primo lotto della notte del 2026-12-07; gira insieme all'unità 01 (`handoff/01-inviti-sicuri/`), a file
disgiunti. Il goal 2.5 è chiuso.
GATE: `mcp__synapse__build` e `mcp__synapse__test` verdi. Nessun database, nessun Docker, nessuna rete. §7 alla
sessione con l'utente (il browser integrato non c'è in background): scrivi in `SCOSTAMENTI` cosa va guardato. | BUDGET:
12 M tok_eq
RESOCONTO IN: G:\Sviluppo\Eton\.unita\02-informativa-account\handoff\02-informativa-account\resoconto.md
PARTI COMUNI: prima di cominciare, e di nuovo dopo ogni compaction, leggi per intero con Read
C:\Users\Andre!\.claude\architettura-sessioni\cartella-unita.md. La sua sezione «Le parti comuni del
mandato» — la domanda al capo, il lavoro nuovo, la forma del resoconto — vale come scritta in
questo mandato, e non è facoltativa.
