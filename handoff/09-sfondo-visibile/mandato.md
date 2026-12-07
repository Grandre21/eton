Sei la sessione Esecutore del progetto Eton. Lavori con l'utente presente.

UNITÀ: 09 — Sfondo neurale più visibile

OBIETTIVO: il 2026-12-07, sull'app pubblicata, l'utente ha scritto in chat: «lo sfondo si vede veramente poco». Prima
aveva chiesto uno sfondo «non troppo invasivo» e l'unità 03 l'aveva tenuto al minimo.
- Rendi lo sfondo neurale chiaramente percepibile su ogni pagina dell'app, ma ancora dietro ai contenuti.
- Le cifre, i testi e i campi restano leggibili come oggi: il contrasto WCAG 2.1 AA dei testi sopra lo sfondo va
  rispettato e misurato.
- Il tetto «al massimo .18» dell'opacità del canvas, scritto in `wwwroot/js/sfondo-neurale.js`, si può alzare: aggiorna
  il commento.
- Le leve stanno nel foglio di stile (`--neurale-intensita`, `--neurale-tinta`, `--neurale-impulso`) e, se serve,
  nella densità di nodi e fili del modulo JS.
- Con l'utente presente, fai vedere il risultato nel browser integrato (app locale) prima di chiudere: decide lui se
  basta.

SPECIFICA-UI: guida approvata il 2026-12-06 | docs/direzione-visiva.md (sfondo neurale, regole d'uso). WCAG 2.1 AA.

PERIMETRO: `wwwroot/css/app.css` (solo le variabili e le regole dello sfondo neurale) · `wwwroot/js/sfondo-neurale.js` ·
`Shared/SfondoNeurale.razor` (+ `.razor.css`) · `docs/direzione-visiva.md` solo per aggiornare il valore dell'intensità ·
`handoff/09-sfondo-visibile/`.
NON TOCCARE: pagine, servizi, `supabase/`, `handoff/PIANO.md`, `handoff/CODA.md`.

CAPO: ETON COORD 01
CONTRATTI: nessuno.
STATO: main pubblicato il 2026-12-07 (GitHub Pages), test 520. Docker è spento; questa unità non ne ha bisogno.
GATE: `mcp__synapse__build` e `mcp__synapse__test` verdi; §7 con `live-testing` e `ui-critic` sull'app locale, con il
contrasto misurato sui testi sopra lo sfondo; l'utente guarda e approva. | BUDGET: 5 M tok_eq
RESOCONTO IN: G:\Sviluppo\Eton\handoff\09-sfondo-visibile\resoconto.md
PARTI COMUNI: prima di cominciare, e di nuovo dopo ogni compaction, leggi per intero con Read
C:\Users\Andre!\.claude\architettura-sessioni\cartella-unita.md. La sua sezione «Le parti comuni del
mandato» — la domanda al capo, il lavoro nuovo, la forma del resoconto — vale come scritta in
questo mandato, e non è facoltativa.
Chiudi chat e resoconto con `COMPLETATO <hash>`, `COMPLETATO nessuna modifica` o `ASPETTA L'UTENTE: <cosa>`, e manda
la stessa riga con SendMessage alla sessione del capo.
