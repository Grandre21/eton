UNITÀ: 33 — Segnare una spesa con meno tocchi
CAPO: COORIDNATORE ETON

OBIETTIVO: «ho speso 12 € al bar» si segna scrivendo l'importo e toccando la categoria: carta e descrizione non
obbligano più a niente. Parole dell'utente (2026-12-21, chat): «sono ancora convinto che sia abbastanza complesso da
utilizzare per una persona che di base non ha voglia di segnare tutte le spese, le funzionalità che ci sono vanno
benissimo». Analisi: `handoff/analisi-2026-12-21/semplicita.md`.

COSA DEVE ESSERE VERO:
- Aprendo il pannello per una spesa nuova, «Pagata con» parte dalla carta principale dello spazio, se c'è. L'ordine di
  precedenza: carta o fondo passati da chi apre il pannello; scelta fatta a mano; carta del budget della categoria
  (unità 32); carta principale; nessuna. Modificare una spesa esistente non cambia mai la sua carta.
- «Nessuna: i tuoi soldi» diventa una voce che si capisce a colpo d'occhio, per esempio «Contanti o altro».
- Salvando prima che carte e fondi siano stati letti, o se quella lettura fallisce, la spesa non si segna più in silenzio
  senza carta: «Salva» aspetta, o l'app avvisa (rilievo dell'unità 30, `CampoPagataConVisibile`).
- La descrizione è facoltativa: vuota, si salva il nome della categoria. Il vincolo del database resta com'è.
- Le categorie più usate nello spazio stanno in testa, le altre dietro «Altre»; quella scelta è sempre visibile. Con
  poche spese registrate l'ordine è quello di oggi.
- Nessuna funzione tolta, nessuna migration. Le scelte in `DA RATIFICARE`, ciascuna col modo di annullarla.

PERIMETRO: `Shared/PannelloSpesa.razor` e `.css`, `Shared/SegnaSpesa.cs`, `Pages/SpesaEdit.razor`,
`Services/CategorieSpesa.cs`, un file nuovo in `Services/` per i calcoli puri · test in `Eton.Tests/` ·
`handoff/33-segna-veloce/`. Un file fuori elenco che serve davvero va dichiarato in `SCOSTAMENTI`.
NON TOCCARE: `supabase/`, `docs/`, `Services/CalcoliSpese.cs`, `Services/CalcoliBudget.cs`, `Services/CalcoliFondo.cs`,
`Pages/Profile.razor`, `handoff/PIANO.md`, `handoff/CODA.md`. Non scrivere nel database di produzione.

STATO: unità 30, 31, 32 unite su main prima del tuo lancio; resoconti nelle loro cartelle in `handoff/`.

GATE: `mcp__synapse__test` verde (il numero che lascia la 32, più i nuovi: ogni gradino della precedenza; descrizione
vuota; ordine delle categorie con tante e con poche spese). La build la lancia solo la tua sessione, non gli
implementer. §7 alla sessione con l'utente: l'app locale punta al Supabase di produzione; i punti da provare in
`SCOSTAMENTI` come NON VERIFICABILE. | BUDGET: 3 M tok_eq
RESOCONTO IN: G:\Sviluppo\Eton\.unita\33-segna-veloce\handoff\33-segna-veloce\resoconto.md
PARTI COMUNI: prima di cominciare, e di nuovo dopo ogni compaction, leggi per intero con Read
C:\Users\Andre!\.claude\architettura-sessioni\cartella-unita.md. La sua sezione «Le parti comuni del
mandato» — la domanda al capo, il lavoro nuovo, la forma del resoconto — vale come scritta in
questo mandato, e non è facoltativa.
