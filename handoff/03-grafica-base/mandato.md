UNITÀ: 03 (lotto 2) — Grafica, prima tranche: le fondamenta della guida D

OBIETTIVO: l'app prende le fondamenta della guida approvata `docs/direzione-visiva.md` (2026-12-06), senza cambiare
funzioni: (1) variabili di `:root` in `wwwroot/css/app.css` allineate alla guida — ruoli dei caratteri (titoli serif
400, cifre e numeri mono 400, etichette in prosa 500 a 14px minuscolo), scala dei testi con `--t-xs` a 12px, colori,
raggi, spazi — e le righe «da portare» della sezione «Com'è oggi l'app» della guida; (2) nessun testo da leggere sotto
i 12px nei fogli di stile; (3) un'etichetta sola per blocco; (4) la navigazione (barra in basso sotto 900px, laterale
sopra) con i nomi delle voci leggibili e un nome accessibile su ogni pulsante; (5) lo sfondo neurale 3D discreto della
guida (sezione «Sfondo neurale 3D»), come componente a sé con il suo modulo JS, dietro il contenuto, che non intercetta
i clic. Il riferimento navigabile è `docs/direzione-visiva.html`.

SPECIFICA-UI: guida approvata il 2026-12-06 | docs/direzione-visiva.md — i valori li copi da lì nel brief; uno
scostamento è un errore. L'animazione c'è sempre: niente blocco `prefers-reduced-motion` (scelta dell'utente).
WCAG: 2.1 AA.

PERIMETRO: `wwwroot/css/app.css` · `Layout/MainLayout.razor` · `Layout/VetrinaLayout.razor` (+ `.razor.css`) ·
`Shared/Navigazione.razor` (+ `.razor.css` nuovo se serve) · `Shared/TestataPagina.razor` · componente nuovo dello
sfondo in `Shared/` e il suo modulo in `wwwroot/js/` · i `.razor.css` esistenti solo per portare sotto soglia i corpi
sotto i 12px · `wwwroot/index.html` solo per il riferimento al modulo JS · `handoff/03-grafica-base/`.
NON TOCCARE: il markup di `Pages/*.razor` (è dell'unità 04 o del lotto 3), `Services/`, `Models/`, `supabase/`,
`docs/`, `handoff/PIANO.md`, `handoff/CODA.md`. Nessun carattere web nuovo da scaricare né CDN (dipendenza = utente):
si usano i caratteri che l'app carica già e i ripieghi di sistema della guida; se il serif dei titoli richiede un file
nuovo, usa il ripiego di sistema e scrivilo in `DA RATIFICARE`.

CAPO: ETON COORD 01
CONTRATTI: nessuno con l'unità 04, che gira insieme su `Pages/`. Le classi globali esistenti in `app.css` non si
rinominano (le usa l'unità 04).
STATO: lotto 1 (01-inviti-sicuri, 02-informativa-account) unito su main: i loro resoconti in `handoff/01-inviti-sicuri/`
e `handoff/02-informativa-account/`.
GATE: `mcp__synapse__build` e `mcp__synapse__test` verdi. §7 alla sessione con l'utente (nessun browser in background):
scrivi in `SCOSTAMENTI` le schermate da guardare. | BUDGET: 15 M tok_eq
RESOCONTO IN: G:\Sviluppo\Eton\.unita\03-grafica-base\handoff\03-grafica-base\resoconto.md
PARTI COMUNI: prima di cominciare, e di nuovo dopo ogni compaction, leggi per intero con Read
C:\Users\Andre!\.claude\architettura-sessioni\cartella-unita.md. La sua sezione «Le parti comuni del
mandato» — la domanda al capo, il lavoro nuovo, la forma del resoconto — vale come scritta in
questo mandato, e non è facoltativa.
