# Brief 4: «Segna una spesa» nella pagina «Carte»

PROGETTO: nessun CLAUDE.md; convenzioni: i file vicini. Radice: `G:\Sviluppo\Eton\.claude\worktrees\62-dati-entrate-obiettivi-7662eb`. Path assoluti.
SPECIFICA-UI: guida approvata il 2026-12-22 | docs/direzione-visiva.md (pagina: docs/direzione-visiva.html:1357-1364). Un solo pulsante pieno (`btn primario`) per schermata; senza carte «Segna una spesa» non c'è, né in testata né nel corpo.
WCAG: 2.1 AA
FILE: `Pages/Budget.razor`, `Pages/Budget.razor.css`, `Shared/SchedaCarta.razor`. NON TOCCARE altro, in particolare `Pages/Spese*`, `Shared/PannelloSpesa.razor`, `wwwroot/css/app.css`.
BUDGET: nessun tipo nuovo; una sola proprietà privata nuova; un solo `ElementReference` nuovo.

## 1. Pulsante nel corpo, solo sotto 900px
Modello: `Pages/Spese.razor:39-42`. In `Budget.razor`, subito dopo `<NavigazioneSpese …/>`:
`<button type="button" class="btn primario pieno solo-stretto segna-corpo" data-segna @ref="pulsanteSegnaCorpo" @onclick="() => Pannello.Apri(pulsanteSegnaCorpo)"><span aria-hidden="true">+</span> Segna una spesa</button>`
`pulsanteSegnaCorpo` accanto a `pulsanteSegna` (riga 195). In `Budget.razor.css` la stessa regola e lo stesso commento di `Pages/Spese.razor.css:32-33` (il css è isolato: quella di Spese qui non vale). Sopra il pulsante di testata, il commento di `Spese.razor:15`.

## 2. Quando si vede
Nella pagina senza carte c'è già un pulsante pieno, «Aggiungi una carta o un salvadanaio» (riga 86): lì «Segna una spesa» non si mostra, né in testata né nel corpo.
Proprietà privata `NessunaCarta`, vera quando la pagina mostra quel ramo: `caricato && !datiNonLetti && !carteNonLette && SchedeVisibili.Count == 0`. Usala con `Spazi.Attivo is not null && !NessunaCarta` nei due pulsanti. «Impostazioni» in testata resta com'è, visibile con lo spazio attivo. Durante il caricamento e con un errore di lettura il pulsante resta.

## 3. `data-segna`
Aggiungi l'attributo `data-segna` ai «Segna una spesa»: testata (`Budget.razor:15`), scheda di un fondo (`Budget.razor:437`), `Shared/SchedaCarta.razor:17`. Nient'altro cambia in quei pulsanti.

VERIFICA: `mcp__synapse__diagnostics` sui file toccati con `root=<radice>`. Build e test li lancia la sessione, NON tu.
Ritorno: FATTO / DEVIAZIONI / VERIFICA / NOTE.
