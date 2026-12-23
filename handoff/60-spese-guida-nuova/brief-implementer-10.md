# Brief 10 — nove scritte con le parole vecchie

Radice e vincoli: `brief-comune.md` (stessa cartella), «Vincoli»: niente git, build, test, browser. PROGETTO: nessuno.
SPECIFICA-UI: guida approvata il 2026-12-22 | `docs/direzione-visiva.md` (solo parole, nessun valore). WCAG: 2.1 AA.
**Solo testi che l'utente legge**: nessun nome di codice, indirizzo, struttura o commento cambia. Non toccare altri file (un altro autore
lavora su `Shared/Icona.razor` e `wwwroot/css/app.css`). Usa `Edit` con righe intere e ricontrolla spazi e virgolette attorno alla parola cambiata.

- `Pages/Home.razor:140` «giorni dall'ultimo allineamento.» → «giorni dall'ultimo controllo dei saldi.»; il pulsante «Allinea tutto» → «Controlla i saldi» (l'`href` resta).
- `Pages/Home.razor:149` collegamento «Carte e budget» → «Carte».
- `Shared/PannelloPrimiPassi.razor:201` «apri «Carte e budget» e premi «Allinea tutto»:» → «apri «Carte» e premi «Controlla tutti i saldi, uno alla volta»:» (il pulsante è `Pages/Budget.razor:137`: ricopia la sua scritta esatta).
- `Shared/PannelloPrimiPassi.razor:260` «Vuoi un budget per qualcosa?» → «Vuoi un limite per qualcosa?»
- `Shared/PannelloPrimiPassi.razor:526` «C'è già un budget per» → «C'è già un limite per»
- `Shared/InvitoPrimiPassi.razor:22` «in fondo a «Carte e budget»» → «in fondo a «Carte»»
- `Services/PrimiPassi.cs:87` «cambiala dalla pagina Ricorrenti, oppure» → «cambiala da «Ogni mese», oppure»
- `Services/PrimiPassi.cs:123` etichetta `"Budget"` → `"Limiti"`
- `Pages/SpaceDetail.razor:169` «le spese, i budget e le ricorrenti che contiene» → «le spese, i limiti e le voci di ogni mese che contiene»

Test: `Eton.Tests/PrimiPassiTests.cs:190` `"Budget"` → `"Limiti"`; cerca in `Eton.Tests/` altri test che fissano questi testi e allineali
(solo il testo atteso). Se nel pannello `PannelloPrimiPassi.razor` restano altre scritte visibili con «budget» o «ricorrente», non toccarle: elencale in NOTE con la riga.
Ritorno: FATTO / DEVIAZIONI / VERIFICA (grep delle parole vecchie nei file toccati) / NOTE.
