Sei la sessione Esecutore del progetto Eton. Lavori con l'utente presente.

UNITÀ: 15 — «Budget e fondi»: i fondi nella pagina dei budget, a schede richiudibili

OBIETTIVO: il 2026-12-17 l'utente ha scritto in chat: «se io segno una spesa ricorrente come fondo perche non appare
nei budget, cosi da poterci segnare le singole spese avute»; e sulla nuova guida dell'area spese: «in generale usiamo
piu card e componenti collassabili nelle spese e meno tabella excel».
- La pagina dei budget diventa «Budget e fondi»: due sezioni richiudibili, «Budget del mese» e «Fondi», ciascuna col
  totale nell'intestazione, e dentro una scheda per budget o per fondo (rimasto grande, «speso X di Y», barra).
- La scheda di un fondo si apre in linea: riporto dal periodo prima, avvertenza quando il rimasto scende sotto il 20%,
  ultime spese pagate dal fondo, «Segna una spesa dal fondo» (apre l'inserimento con «Pagata da» già sul fondo) e
  «Vedi tutte». «Importa da Satispay» NON si fa in questa unità: il formato del file non è ancora noto.
- La scheda di un budget si apre in linea con le sue ultime spese, «Vedi tutte» e «Modifica il budget».
- In Home, una scheda piccola «Fondi» col rimasto di ogni fondo e l'avvertenza sotto il 20%.
- Le regole di calcolo NON cambiano: le spese pagate da un fondo restano fuori dal totale del mese e dai budget di
  categoria; il fondo usa i calcoli già esistenti del suo stato (ricaricato, speso, rimasto, riporto).

SPECIFICA-UI: guida approvata | `docs/direzione-visiva-area-spese.md` (prevale per quest'area) e `docs/direzione-visiva.md`;
pagina di riferimento `docs/direzione-visiva.html`, pagine «Budget e fondi» e Home. WCAG 2.1 AA.

PERIMETRO: la pagina dei budget e il suo foglio di stile (anche nuovo) · un componente condiviso nuovo per il blocco
richiudibile e la scheda, se serve, col suo foglio di stile · `Pages/Home.razor` e `Pages/Home.razor.css` per la sola
scheda «Fondi» · `Services/CalcoliBudget.cs`, `Services/CalcoliFondo.cs` e i metodi di lettura dei repository di spese e
ricorrenti, solo se serve leggere i fondi dello spazio · le variabili nuove della guida dell'area spese in
`wwwroot/css/app.css` (solo aggiunte) · i test · `handoff/15-budget-e-fondi/`.
NON TOCCARE: `supabase/` (nessuna migration: non serve), la regola che esclude le spese dal fondo dai totali, le pagine
del registro, delle ricorrenti, della tabella e la sotto-navigazione delle spese (sono dell'unità successiva),
`handoff/PIANO.md`, `handoff/CODA.md`. Nessuna dipendenza nuova.

CAPO: ETON COORD 01
CONTRATTI: il blocco richiudibile e la scheda nascono qui e li riuserà l'unità 16 (registro e ricorrenti): nome,
parametri e classi CSS si scrivono nel resoconto, in CONTRATTI.
STATO: main dopo il commit della guida dell'area spese (2026-12-17). Nessuna migration. Docker spento: la prova nel
browser la fai con l'utente presente, sull'app avviata da te, col suo login.
GATE: `mcp__synapse__build` e `mcp__synapse__test` verdi, con test nuovi sullo stato dei fondi mostrato in pagina
(rimasto, riporto, soglia del 20%) e sull'esclusione invariata; §7 con live-testing e ui-critic sulla pagina «Budget e
fondi» e sulla Home, a 390 e 1280px, con l'utente che fa il login. | BUDGET: 4 M tok_eq
RESOCONTO IN: G:\Sviluppo\Eton\handoff\15-budget-e-fondi\resoconto.md
PARTI COMUNI: prima di cominciare, e di nuovo dopo ogni compaction, leggi per intero con Read
C:\Users\Andre!\.claude\architettura-sessioni\cartella-unita.md. La sua sezione «Le parti comuni del
mandato» — la domanda al capo, il lavoro nuovo, la forma del resoconto — vale come scritta in
questo mandato, e non è facoltativa.

Chiudi chat e resoconto con `COMPLETATO <hash>`, `COMPLETATO nessuna modifica` o `ASPETTA L'UTENTE: <cosa>`, e manda
la stessa riga con SendMessage al capo.
