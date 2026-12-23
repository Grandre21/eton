# Brief 9 — chiudere i conflitti dell'unione con main

Radice e vincoli: `brief-comune.md` (stessa cartella), «Vincoli»: niente git, build, test, browser. PROGETTO: nessuno.
SPECIFICA-UI: guida approvata il 2026-12-22 | `docs/direzione-visiva.md` (nessun valore nuovo). WCAG: 2.1 AA.
Tocchi solo questi due file; lavora con `Edit`, senza cambiare altro.

1. `Shared/Icona.razor`
   - Nel `<summary>` di `Nome` (riga ~120) i segni di conflitto spariscono e resta una riga sola con le icone in quest'ordine:
     casa, note, collezioni, gruppo, persona, spese, voto, commento, avviso, avanti, indietro, budget, scambio, salvadanaio, ingranaggio, spunta, altro
     (mantieni la forma e la punteggiatura della riga di oggi).
   - `case "indietro"` compare due volte: togli quello con `<path d="M15 5l-7 7 7 7" />` (col suo `break;` e l'eventuale commento suo);
     resta quello con `<path d="M19 12H5M11 6l-6 6 6 6" />` e il suo commento. Il commento dice che serve al link sopra il titolo:
     aggiungi che lo usano anche i collegamenti di `Pages/SpeseImpostazioni.razor` e `Pages/Categorie.razor`, in poche parole.
2. `wwwroot/css/app.css`, righe ~785-799, due conflitti:
   - `.testata, .barra-elenco, .testa-registro, .vuoto, .rich-sezione {`
   - `:is(.scheda, .registro) :is(.testata, .barra-elenco, .testa-registro, .vuoto, .rich-sezione) { background: none; box-shadow: none; }`

Verifica: `Grep` di `<<<<<<<|=======|>>>>>>>` nei due file = zero; ogni `case "…"` di `Icona.razor` una volta sola.
Budget: zero righe nuove oltre a queste. Ritorno: FATTO / DEVIAZIONI / VERIFICA / NOTE.
