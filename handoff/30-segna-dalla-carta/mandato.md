UNITÀ: 30 — Segnare una spesa partendo da qualunque carta, fondo o sezione
CAPO: COORIDNATORE ETON

OBIETTIVO: nella pagina «Carte e budget» l'utente vuole toccare una carta (o un fondo, o una sezione come un salvadanaio)
e da lì segnare una spesa con quella carta già scelta. Parole dell'utente (2026-12-21, chat): «se devo segnare delle
spese su un fondo non posso cliccare sul fondo e fare registra spesa». Oggi, dalla ricognizione: il comando «Segna una
spesa con la carta» c'è solo sulle carte che non sono sezioni, e i fondi hanno un comando a parte; la causa precisa di
ciò che l'utente vede va trovata da te prima di decidere.

COSA DEVE ESSERE VERO:
- Ogni scheda della pagina «Carte e budget» che rappresenta soldi spendibili (carta di pagamento, sezione salvadanaio,
  fondo se ancora esiste come concetto visibile) ha un comando evidente per segnare una spesa, che apre il pannello
  della spesa con quella carta/sezione già scelta in «pagata con». Una sezione «investimento» non lo ha (non si spende
  da un investimento): se trovi un motivo per fare diversamente, scrivilo in `DA RATIFICARE`.
- Toccare la scheda stessa (non solo un bottone piccolo) deve rendere il comando facile da trovare: per esempio la
  scheda si apre e mostra «Segna una spesa» come prima azione. La forma la scegli tu seguendo
  `docs/direzione-visiva-area-spese.md`; scrivila in `DA RATIFICARE`.
- La spesa salvata così prende quella carta (`card_id`) e il saldo della carta scende di conseguenza, come oggi per le
  spese segnate dal pannello con la carta scelta a mano. Se una sezione non può essere «pagata con» per una regola già
  esistente (vincoli SQL o repository), non cambiare le regole del database: dillo in `SCOSTAMENTI` e mostra il comando
  solo dove la spesa si può davvero salvare.
- Gli spiccioli (unità 28) continuano a funzionare quando la spesa nasce da qui.
- Nessuna migration.

PERIMETRO: `Shared/SchedaCarta.razor` e il suo `.css`, `Pages/Budget.razor` e il suo `.css`, `Shared/SegnaSpesa.cs`,
`Shared/PannelloSpesa.razor`, `Services/CalcoliCarte.cs` (solo se serve un calcolo puro su quali carte ammettono la
spesa) · test in `Eton.Tests/` · `handoff/30-segna-dalla-carta/`. Un file fuori elenco che serve davvero va dichiarato
in `SCOSTAMENTI`.
NON TOCCARE: `supabase/`, `docs/sql/`, `Services/CalcoliSpese.cs`, `Services/CalcoliBudget.cs`, `Services/CalcoliFondo.cs`,
`Services/CarteRepository.cs`, `Shared/PannelloCarta.razor`, `Pages/Home.razor`, `handoff/PIANO.md`, `handoff/CODA.md`.
Non scrivere nel database di produzione.

STATO: le unità 19-29 hanno fatto carte, sezioni, passaggi ricorrenti, carta sulle ricorrenti, allinea saldo,
conversione dei fondi in carte, spiccioli, investimenti (resoconti in `handoff/19-carte/` … `handoff/29-investimenti-e-allineamento/`).
Main è a 40e8e60 più i commit del capo. Test su main: 725 passati (unità 29).

GATE: `mcp__synapse__test` verde (725 più i nuovi). Build: la lancia solo la tua sessione, una volta per giro, non gli
implementer (memoria del progetto: build parallele corrompono `obj/`). §7 alla sessione con l'utente: l'app locale punta
al Supabase di produzione, quindi niente prova nel browser che scriva dati; scrivi i punti da provare in `SCOSTAMENTI`
come NON VERIFICABILE. | BUDGET: 3 M tok_eq
RESOCONTO IN: G:\Sviluppo\Eton\.unita\30-segna-dalla-carta\handoff\30-segna-dalla-carta\resoconto.md
PARTI COMUNI: prima di cominciare, e di nuovo dopo ogni compaction, leggi per intero con Read
C:\Users\Andre!\.claude\architettura-sessioni\cartella-unita.md. La sua sezione «Le parti comuni del
mandato» — la domanda al capo, il lavoro nuovo, la forma del resoconto — vale come scritta in
questo mandato, e non è facoltativa.
