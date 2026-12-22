UNITÀ: 41 — Pannello della carta: tastiera, frasi, spazio
CAPO: COORIDNATORE ETON

OBIETTIVO: togliere i tre difetti visti provando la 39 nel browser. Parole dell'utente (2026-12-21, chat): «voglio che
finiamo di sistemare i problemi che ci sono sul progetto».

FONTE: `handoff/prove-app-2026-12-22.md`, sezione «Riattivare una carta»; i codici sono i suoi.

COSA DEVE ESSERE VERO:
- R2: a pannello aperto il fuoco non esce dietro (Tab dopo «Salva», Maiusc+Tab prima di «Chiudi») ed Esc chiude sempre.
  `PannelloSpesa` lo fa già: si riusa lo stesso modo. Vale per ogni `Shared/Pannello*.razor` a cui manca; se per uno
  non costa poco, `FUORI SCOPE` col motivo.
- R3: a carta attiva le frasi dicono che cosa accade se la archivi («Se la archivi, si ferma…», «il budget «Svago»
  resterà collegato…»), non che è già accaduto. A carta archiviata la frase su «Riattiva» resta com'è.
- R1: un po' di spazio sopra e sotto «Archivia la carta»/«Riattiva la carta», coi valori già usati negli altri pannelli.
- Nel contenuto nascosto della Home c'era «Non riesco a leggere questo spazio adesso», mai visto a schermo: leggi il
  codice, se può comparire a torto è un difetto da togliere, se no scrivi perché.

PERIMETRO: `Shared/Pannello*.razor*`, `Services/CalcoliPassaggi.cs` (frasi), `wwwroot/css/app.css`, `wwwroot/js/` se il
fuoco si trattiene lì, `Pages/Home.razor` · test in `Eton.Tests/` · `handoff/41-pannello-carta/`. Un file fuori elenco
che serve davvero va dichiarato in `SCOSTAMENTI`.
NON TOCCARE: `supabase/`, `docs/`, `Program.cs`, `handoff/direzione-visiva/`, `handoff/PIANO.md`, `handoff/CODA.md`.
Nessuna dipendenza, nessuna migration, nessuna direzione grafica nuova. Non scrivere nel database di produzione.

STATO: unità 30-40 unite su main, test verdi.

GATE: `mcp__synapse__test` verde. La build la lancia solo la tua sessione, non gli implementer. §7: lo fa il capo nel
browser subito dopo, sul database locale; i punti da provare in `SCOSTAMENTI` come NON VERIFICABILE.
BUDGET: 600 k tok_eq
RESOCONTO IN: G:\Sviluppo\Eton\.unita\41-pannello-carta\handoff\41-pannello-carta\resoconto.md
PARTI COMUNI: prima di cominciare, e di nuovo dopo ogni compaction, leggi per intero con Read
C:\Users\Andre!\.claude\architettura-sessioni\cartella-unita.md. La sua sezione «Le parti comuni del
mandato» — la domanda al capo, il lavoro nuovo, la forma del resoconto — vale come scritta in
questo mandato, e non è facoltativa.
