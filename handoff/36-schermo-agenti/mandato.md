UNITÀ: 36 — «Agenti» nel Profilo: crea la chiave e copia le istruzioni
CAPO: COORIDNATORE ETON

OBIETTIVO: dal Profilo l'utente crea una chiave per il proprio agente IA, copia un blocco di istruzioni da incollargli
in chat, vede quando è stata usata e la revoca. Parole dell'utente (2026-12-18, chat): «vorrei che un utente possa far
uscire una sorta di apikey da eton per connetterla al proprio agente (DI CUI SI PRENDE LA RESPONSABILITA' DEI DATI)».

COSA DEVE ESSERE VERO:
- Nel Profilo una sezione «Agenti»: elenco delle chiavi (etichetta, permessi, scadenza, ultimo uso, voci di oggi),
  «Nuova chiave» e «Revoca» con la conferma delle azioni distruttive già usata nell'app.
- Creando la chiave si scelgono etichetta e permessi, spiegati in parole normali, e si accetta in chiaro che i dati
  passano al fornitore dell'agente sotto la propria responsabilità.
- Il segreto si vede una sola volta, dentro un blocco copiabile che contiene tutto: indirizzo, chiave pubblica, chiave
  personale, regole d'uso ed esempi di chiamata. Non finisce in log, URL né memoria del browser.
- Un file statico senza segreti, `wwwroot/agente/istruzioni.md`, descrive le stesse chiamate; un test controlla che i
  nomi delle funzioni coincidano con la migration.
- Se il database non ha ancora le funzioni (script di produzione non lanciato) la sezione non compare e il Profilo
  funziona come oggi.
- Aspetto secondo `docs/direzione-visiva.md`; scelte e testi in `DA RATIFICARE`. Nessuna migration.

PERIMETRO: `Pages/Profile.razor` e `.css`, componenti nuovi in `Shared/`, un servizio nuovo in `Services/` e il suo
modello in `Models/`, `Program.cs` (la registrazione), `wwwroot/agente/` · test in `Eton.Tests/` ·
`handoff/36-schermo-agenti/`. Un file fuori elenco che serve davvero va dichiarato in `SCOSTAMENTI`.
NON TOCCARE: `supabase/`, `docs/`, `Pages/Privacy.razor`, l'area spese, `handoff/PIANO.md`, `handoff/CODA.md`. Non
scrivere nel database di produzione, non generare chiavi vere.

CONTRATTI: le firme `agent_*` in `CONTRATTI` di `handoff/35-api-agente/resoconto.md`.
STATO: unità 35 unita su main prima del tuo lancio.

GATE: `mcp__synapse__test` verde (il numero che trovi su main, più i nuovi). La build la lancia solo la tua sessione,
non gli implementer. `threat-hunter` è dovuto (gestione di un segreto). §7 alla sessione con l'utente: i punti da
provare in `SCOSTAMENTI` come NON VERIFICABILE. | BUDGET: 3 M tok_eq
RESOCONTO IN: G:\Sviluppo\Eton\.unita\36-schermo-agenti\handoff\36-schermo-agenti\resoconto.md
PARTI COMUNI: prima di cominciare, e di nuovo dopo ogni compaction, leggi per intero con Read
C:\Users\Andre!\.claude\architettura-sessioni\cartella-unita.md. La sua sezione «Le parti comuni del
mandato» — la domanda al capo, il lavoro nuovo, la forma del resoconto — vale come scritta in
questo mandato, e non è facoltativa.
