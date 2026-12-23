# Brief 6 — Tabella
Leggi prima `brief-comune.md` in questa cartella.
FILE: `Pages/SpeseTabella.razor(.css)`, `Shared/Griglia.razor(.css)`, test legati a questi file.
PAGINA: CSS 147-389 (classi `.tabella-box` e vicine); Movimenti e tabella 1251-1330.

1. Titolo «Spese», `<NavigazioneSpese Attiva="expenses" />`, le due azioni del comune in testata; interruttore «Elenco / Tabella» da 640px con «Tabella» attiva e «Elenco» → `expenses` (lo stesso markup della pagina; il gemello in `Pages/Spese.razor` lo scrive il brief 2:
   classe `.interruttore-vista`, due `<a>`, `aria-current="page"` su quella attiva; se la pagina di riferimento usa un'altra classe, tieni questa e copia i valori).
2. Griglia: `.tabella-box` padding 10px, fondo `--scheda`, celle min 52px (oggi 38), righe pari `--scheda-2`, passaggio `--premi-tenue`, nessun filetto, testata delle colonne leggibile; caselle 22px dentro un'etichetta 52×48.
   `Griglia` è usata anche altrove? Verificalo con `mcp__synapse__references` o Grep; se sì la resa nuova deve andare bene anche lì (stesse variabili).
3. Strumenti (periodo con Dal/Al, raggruppa, filtri, azioni di massa, tutorial, colonne) restano tutti, coi componenti nuovi. Sotto i 40rem resta l'avviso col collegamento all'elenco.
4. «budget» → «limite» in ciò che si legge; via i nomi vecchi (`--superficie --bordo --accento*`).
Budget: nessun file nuovo, nessun tipo nuovo. I calcoli e `VistaTabella` non cambiano.
