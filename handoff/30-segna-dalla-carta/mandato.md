UNITÀ: 30 — Segnare una spesa partendo da qualunque carta o fondo
CAPO: COORIDNATORE ETON

OBIETTIVO: toccando una carta o un fondo, da qualunque pagina lo si raggiunga, l'utente trova subito «Segna una spesa»
e il pannello si apre con quella carta o quel fondo già scelto. Parole dell'utente (2026-12-21, chat): «se devo segnare
delle spese su un fondo non posso cliccare sul fondo e fare registra spesa». Causa indicata dall'analisi, da confermare
da te: dalla Home la scheda del fondo porta alla pagina della ricorrente, dove non c'è nessun comando per segnare; in
«Carte e budget» il comando c'è, ma è il quinto di sette pulsanti e quello principale è «Trasferisci».

COSA DEVE ESSERE VERO:
- Dalla Home, toccando un fondo, si arriva a un punto in cui «Segna una spesa» è evidente e apre il pannello col fondo
  già scelto. Se la pagina d'arrivo resta quella della ricorrente, il comando sta lì.
- In «Carte e budget» «Segna una spesa» è il pulsante principale di ogni carta e di ogni fondo. Accanto restano
  «Trasferisci» e «Allinea saldo»; gli altri comandi stanno dietro «Altro». Nessun comando si perde.
- Il tasto fisso «+ Segna spesa», che oggi c'è solo in Home e nel Registro, c'è in tutte le pagine dell'area spese.
- Le sezioni (salvadanai, investimenti) non ammettono spese per una regola già esistente: lì il comando non compare, e
  le regole del database non si cambiano.
- La spesa salvata prende la carta o il fondo come oggi; gli spiccioli (unità 28) continuano a funzionare.
- Aspetto secondo `docs/direzione-visiva-area-spese.md` e `docs/direzione-visiva.md`; le scelte in `DA RATIFICARE`.
- Nessuna migration.

PERIMETRO: `Shared/SchedaCarta.razor` e `.css`, `Pages/Budget.razor` e `.css`, `Pages/Home.razor` e `.css`,
`Pages/RicorrenteEdit.razor`, `Layout/`, `Shared/SegnaSpesa.cs`, `Shared/PannelloSpesa.razor`,
`Services/CalcoliCarte.cs` (solo un calcolo puro, se serve) · test in `Eton.Tests/` · `handoff/30-segna-dalla-carta/`.
Un file fuori elenco che serve davvero va dichiarato in `SCOSTAMENTI`.
NON TOCCARE: `supabase/`, `docs/`, `Services/CalcoliSpese.cs`, `Services/CalcoliBudget.cs`, `Services/CalcoliFondo.cs`,
`Services/CarteRepository.cs`, `Shared/PannelloCarta.razor`, `handoff/PIANO.md`, `handoff/CODA.md`.
Non scrivere nel database di produzione.

CONTRATTI: `Shared/SegnaSpesa.cs` — `public void Apri(ElementReference? invocante, string? categoria = null, Guid? fondo = null, Guid? carta = null)`
(dalla ricognizione): resta compatibile, la usano le unità 32, 33 e 34.

STATO: unità 19-29 su main (resoconti nelle loro cartelle in `handoff/`). Un primo avvio di questa unità è stato fermato
dal capo prima di scrivere codice, per cambiare modello e mandato: lo scheletro di resoconto che trovi è suo, riscrivilo.

GATE: `mcp__synapse__test` verde (725 su main, più i nuovi). La build la lancia solo la tua sessione, una volta per
giro, non gli implementer (build parallele corrompono `obj/`). §7 alla sessione con l'utente: l'app locale punta al
Supabase di produzione, quindi niente prova nel browser che scriva dati; i punti da provare in `SCOSTAMENTI` come NON
VERIFICABILE. | BUDGET: 3 M tok_eq
RESOCONTO IN: G:\Sviluppo\Eton\.unita\30-segna-dalla-carta\handoff\30-segna-dalla-carta\resoconto.md
PARTI COMUNI: prima di cominciare, e di nuovo dopo ogni compaction, leggi per intero con Read
C:\Users\Andre!\.claude\architettura-sessioni\cartella-unita.md. La sua sezione «Le parti comuni del
mandato» — la domanda al capo, il lavoro nuovo, la forma del resoconto — vale come scritta in
questo mandato, e non è facoltativa.
