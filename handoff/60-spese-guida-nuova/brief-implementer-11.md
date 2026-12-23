# Brief 11 — «In <spazio>» solo su schermo largo, nelle sei pagine spese

Radice e vincoli: `brief-comune.md` (stessa cartella), «Vincoli»: niente git, build, test, browser. PROGETTO: nessuno.
SPECIFICA-UI: guida approvata il 2026-12-22 | `docs/direzione-visiva.md` (nessun valore nuovo). WCAG: 2.1 AA.
Perché: sotto 900px la striscia in cima (`Shared/StrisciaTelefono.razor`) dice già lo spazio in uso.

1. `wwwroot/css/app.css`: classe nuova `.in-spazio`, sul modello di `.segna-largo` (~riga 2926: `display: none` di base, e la sua riga nella
   `@media (min-width: 900px)`): nascosta sotto 900px, `display: block` da 900px. Commento di una riga col perché. Non toccare `.sottotitolo`.
2. In queste sei pagine `<p class="sottotitolo">In <strong>…` diventa `<p class="sottotitolo in-spazio">In <strong>…`, niente altro:
   `Pages/Spese.razor:63`, `Pages/Budget.razor:49`, `Pages/Ricorrenti.razor:52`, `Pages/SpeseTabella.razor:74`, `Pages/Categorie.razor:44`,
   `Pages/SpeseImpostazioni.razor:66`.

Verifica: `Grep` di `in-spazio` = sei pagine e le due regole. Se un'altra regola con più peso rimette il paragrafo visibile sotto 900px, dillo in NOTE.
Ritorno: FATTO / DEVIAZIONI / VERIFICA / NOTE.
