BRIEF 4 — Correzioni dei rilievi fondati dei brief 2 e 3

Worktree: G:\Sviluppo\Eton\.unita\04-semplificazioni (tool synapse: root=G:\Sviluppo\Eton\.unita\04-semplificazioni)
PROGETTO: nessuno. SPECIFICA-UI: guida approvata il 2026-12-06 | docs/direzione-visiva.md (nessuno stile nuovo). WCAG: 2.1 AA

File da toccare (solo questi): Pages/Spese.razor, Pages/BudgetEdit.razor, Pages/Budget.razor, Pages/NoteEdit.razor, wwwroot/js/note-editor.js

1. Pages/Spese.razor (riga ~242, `<p class="spiega">Tocca una spesa per modificarla.</p>`): mostrala solo se
   `speseDelMese.Any(s => !previste.Contains(s.Id))` — le righe previste non si aprono.

2. Pages/BudgetEdit.razor (righe ~62-64): `var aperti = budgetDelloSpazio.Where(b => b.EndsOn is null && !disponibili.Contains(b.Category)).ToList();`
   (un'unica regola: quella di `CalcoliBudget.CategorieDisponibili`, tramite `disponibili`). Aggiorna il commento di riga 62 di conseguenza.

3. Pages/Budget.razor (riga ~91, ramo `s.Residuo >= 0`): `@Denaro.Testo(s.Residuo)` al posto di `@Denaro.Testo(Math.Abs(s.Residuo))`.

4. Listener di Invio delegato, collegato una volta sola (modello: Shared/Griglia.razor:283-295 — import e avvia a firstRender, poi niente).
   - wwwroot/js/note-editor.js: `collega()` senza argomenti: un solo listener `keydown` su `document` che agisce solo se
     `e.target instanceof HTMLTextAreaElement && e.target.matches(".corpo-nota")`, col corpo di oggi invariato; restituisce
     `{ ferma: () => document.removeEventListener("keydown", suTasto) }`. Togli la WeakMap `collegate`.
   - Pages/NoteEdit.razor: in `OnAfterRenderAsync`, solo a `firstRender`: import del modulo e `istanza = await modulo.InvokeAsync<IJSObjectReference>("collega")`,
     in un try che contiene il guasto come oggi. Togli `AreaVisibile`, `Scollega` e il ricontrollo dopo l'await. `@ref="area"` resta (serve a grassetto/casella).
     `DisposeAsync`: `base.Dispose()` più il corpo di Shared/Griglia.razor:311-326 (ferma l'istanza, dispone istanza e modulo, guasto contenuto).
     Il commento d'intestazione del modulo dice perché il listener sta su `document` (la textarea si ricrea a ogni cambio di scheda e di nota).

5. wwwroot/js/note-editor.js, `grassetto`: un ramo solo — `area.setRangeText("**" + area.value.slice(da, a) + "**", da, a); area.setSelectionRange(da + 2, a + 2);`
   con un commento di una riga (senza selezione slice è "", restano quattro asterischi col cursore nel mezzo).

6. wwwroot/js/note-editor.js, limite di lunghezza: in `grassetto`, `casella` e nel ramo «nuova riga» di Invio, se
   `area.maxLength > 0 && area.value.length - (a - da) + inserito.length > area.maxLength` non modificare niente
   (per Invio: lascia anche il comportamento normale del tasto, cioè niente preventDefault, così il browser applica il suo maxlength).
   Un commento di una riga: le modifiche da script non fanno rispettare maxlength al browser.

NON toccare: ogni altro file; il testo dei messaggi; `app.css`; nessun `.razor.css`.
Budget di complessità: nessun tipo nuovo, nessun helper nuovo salvo, se serve, una funzione JS privata `ciSta(area, da, a, inserito)` con tre call-site.

Verifica: NON compilare e NON lanciare test (un altro implementer compila nello stesso worktree): solo `mcp__synapse__diagnostics` sui file toccati.
Rispondi nel formato FATTO / DEVIAZIONI / VERIFICA / NOTE.
