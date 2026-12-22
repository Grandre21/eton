UNITÀ: 40 — Difetti trovati provando l'app nel browser
CAPO: COORIDNATORE ETON

OBIETTIVO: togliere i difetti visti provando l'app vera. Parole dell'utente (2026-12-21, chat): «voglio che finiamo di
sistemare i problemi che ci sono sul progetto».

FONTE: `handoff/prove-app-2026-12-22.md`, passi per riprodurli e valori letti. I codici qui sotto sono i suoi.

COSA DEVE ESSERE VERO:
- P1 (il più serio): in «In arrivo» un'entrata si legge come entrata. Oggi il segno è fisso: `Pages/Spese.razor:253`
  («−» davanti alla somma) e le righe sotto. Col gruppo misto il totale tiene conto dei segni e non inganna. Prima un
  test rosso sul calcolo, se il calcolo non è già in un servizio portacelo. Cerca lo stesso segno fisso altrove.
- C1: chiuso il pannello aperto da un budget, una carta o un fondo, il «+» generico parte come a pagina ricaricata.
- P2: in Profilo > Agenti, dopo «Revoca» il fuoco va sulla conferma; dopo «Annulla» e «Sì, revoca» su un controllo
  sensato. P4: inviando senza nome il fuoco va sul primo campo sbagliato, che si vede. P5: il messaggio del limite
  sparisce quando non è più vero.
- P3: a 390 un elemento raggiunto col Tab non finisce sotto la barra in basso. Se la correzione giusta è generale
  (`scroll-padding` o simile), vale per tutta l'app: dillo nel resoconto.
- P6: nessuno scorrimento orizzontale nemmeno mentre la Home carica, a 1280.
- C2: uno spazio prima di «al». C3: l'avviso non copre la domanda degli spiccioli. C4: una ricorrente la cui carta è
  stata eliminata non dice che ne scala il saldo né che è archiviata; se i dati non bastano a distinguere i due casi,
  una frase vera per entrambi.
- Testi dei Primi passi, per chi non ha mai usato l'app: la parola è «budget» come nel resto dell'app, non «tetto»;
  via «scrivine una vicina» (una cifra approssimativa va bene), «Un'altra» senza dire cosa, e «quando allinei» prima
  che sia spiegato. Frasi brevi.
- Un difetto che nel codice non torna non si corregge alla cieca: si scrive perché.

PERIMETRO: `Pages/Spese.razor`, `Pages/RicorrenteEdit.razor`, `Pages/SpesaEdit.razor`, `Pages/Home.razor`,
`Pages/Budget.razor`, `Shared/SezioneAgenti.razor*`, `Shared/PannelloPrimiPassi.razor*`, `Shared/PannelloSpesa.razor*`,
`Layout/MainLayout.razor*`, `Services/` (calcoli, testi, `PrimiPassi.cs`), `wwwroot/css/app.css` · test in
`Eton.Tests/` · `handoff/40-difetti-prova/`. Un file fuori elenco che serve davvero va dichiarato in `SCOSTAMENTI`.
NON TOCCARE: `supabase/`, `docs/`, `Program.cs`, `handoff/direzione-visiva/`, `handoff/PIANO.md`, `handoff/CODA.md`.
Nessuna dipendenza, nessuna migration, nessuna direzione grafica nuova: si correggono difetti. Non scrivere nel database
di produzione.

STATO: unità 30-39 unite su main, 847 test verdi.

GATE: `mcp__synapse__test` verde (847 più i nuovi). La build la lancia solo la tua sessione, non gli implementer. §7: lo
fa il capo nel browser subito dopo, sul database locale; i punti da provare in `SCOSTAMENTI` come NON VERIFICABILE.
BUDGET: 1 M tok_eq
RESOCONTO IN: G:\Sviluppo\Eton\.unita\40-difetti-prova\handoff\40-difetti-prova\resoconto.md
PARTI COMUNI: prima di cominciare, e di nuovo dopo ogni compaction, leggi per intero con Read
C:\Users\Andre!\.claude\architettura-sessioni\cartella-unita.md. La sua sezione «Le parti comuni del
mandato» — la domanda al capo, il lavoro nuovo, la forma del resoconto — vale come scritta in
questo mandato, e non è facoltativa.
