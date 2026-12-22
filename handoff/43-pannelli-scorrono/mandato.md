UNITÀ: 43 — I pannelli scorrono sul telefono
CAPO: COORIDNATORE ETON

OBIETTIVO: a misura di telefono ogni campo di ogni pannello si raggiunge col dito e da tastiera. Parole dell'utente
(2026-12-21, chat): «voglio che finiamo di sistemare i problemi che ci sono sul progetto».

FONTE: `handoff/prove-app-2026-12-22.md`, sezione «Pannelli e sezione Agenti»: misure e causa isolata nel browser. I
codici D1-D3 sono i suoi.

COSA DEVE ESSERE VERO:
- D1 (il più importante): sotto i 900 px il corpo di tutti gli otto pannelli scorre, il piede con «Salva» resta fermo e
  visibile, la pagina dietro non si muove (nemmeno a fine corsa), e un campo raggiunto col Tab si porta in vista, non
  sotto il piede. Misurato: un `fieldset` flex dentro una colonna con `max-height` non scorre, un `div` uguale sì. Una
  soluzione sola per tutti i pannelli; `disabled="@occupato"` deve continuare a spegnere i campi durante il
  salvataggio. A 900 px e oltre non cambia nulla. Vale anche il riquadro della domanda sugli spiccioli.
- D2: dopo «Archivia la carta» e «Riattiva la carta» il fuoco va su un controllo sensato che esiste ancora.
- D3: «Aggiorna il valore», con «Salva» spento, Maiusc+Tab da «Chiudi» percorre i segmenti della data come in avanti. Se
  dipende dal browser e non dal nostro codice, si scrive perché e non si corregge.
- Il giro del fuoco della 41 (`wwwroot/js/pannelli.js`) continua a funzionare.

PERIMETRO: `Shared/Pannello*.razor*`, `wwwroot/css/app.css`, `wwwroot/js/pannelli.js`, `Pages/Budget.razor`,
`Layout/MainLayout.razor*` · test in `Eton.Tests/` · `handoff/43-pannelli-scorrono/`. Un file fuori elenco che serve
davvero va dichiarato in `SCOSTAMENTI`.
NON TOCCARE: `supabase/`, `docs/`, `Program.cs`, `handoff/direzione-visiva/`, `handoff/PIANO.md`, `handoff/CODA.md`.
Nessuna dipendenza, nessuna migration, nessuna direzione grafica nuova. Non scrivere nel database di produzione.

STATO: unità 30-42 unite su main, 854 test verdi.

GATE: `mcp__synapse__test` verde. La build la lancia solo la tua sessione, non gli implementer. §7: lo fa il capo nel
browser subito dopo, sul database locale; i punti da provare in `SCOSTAMENTI` come NON VERIFICABILE.
BUDGET: 600 k tok_eq
RESOCONTO IN: G:\Sviluppo\Eton\.unita\43-pannelli-scorrono\handoff\43-pannelli-scorrono\resoconto.md
PARTI COMUNI: prima di cominciare, e di nuovo dopo ogni compaction, leggi per intero con Read
C:\Users\Andre!\.claude\architettura-sessioni\cartella-unita.md. La sua sezione «Le parti comuni del
mandato» — la domanda al capo, il lavoro nuovo, la forma del resoconto — vale come scritta in
questo mandato, e non è facoltativa.
