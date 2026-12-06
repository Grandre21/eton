BRIEF 3 — Voce 2 passi a e b: editor delle note senza segni da programmatore

Worktree (radice di tutto): G:\Sviluppo\Eton\.unita\04-semplificazioni
PROGETTO: nessuno (il repo non ha un CLAUDE.md di progetto; convenzioni: commenti e testi in italiano, nessuna astrazione nuova)
SPECIFICA-UI: guida approvata il 2026-12-06 | docs/direzione-visiva.md — solo classi esistenti (`btn compatto`, `azioni`, `schede-testo`, `spiega`), nessuno stile nuovo.
WCAG: 2.1 AA

## Obiettivo osservabile
Nell'editor di una nota:
- sopra il testo due tasti, «Grassetto» e «Casella da spuntare»; la scheda «Anteprima» si chiama «Vedi la nota»;
- il testo d'esempio dell'area vuota non contiene segni (`**`, `#`, `- [ ]`);
- dopo una riga che è una casella (`- [ ] qualcosa` o `- [x] qualcosa`), Invio apre una nuova riga che è già una casella vuota;
  Invio su una casella vuota (`- [ ] ` senza testo) toglie il segno da quella riga e chiude la lista.
Il testo salvato resta Markdown come oggi; chi scrive i segni a mano continua a poterlo fare.

## File da toccare (solo questi)
1. `Pages/NoteEdit.razor`
2. `wwwroot/js/note-editor.js` (NUOVO; non toccare nessun altro file in wwwroot/js: l'unità 03 ne sta creando un altro)

## 1. wwwroot/js/note-editor.js
Modulo ES, stile e commenti di `wwwroot/js/griglia.js` (intestazione che dice perché esiste: `@onkeydown:preventDefault` di Blazor è
statico, non può fermare Invio solo su una casella). Tre funzioni esportate, tutte su un `HTMLTextAreaElement`:
- `collega(area)`: aggiunge un listener `keydown` (una volta sola per elemento: segna l'elemento, es. una proprietà o un WeakSet).
  Su `Enter` senza Maiusc/Ctrl/Alt/Meta e senza `e.isComposing`, con selezione vuota: prende la riga dal suo inizio al cursore;
  se corrisponde a `^(\s*)- \[[ xX]\] ?(.*)$`:
    - se il testo dopo il segno è vuoto e il resto della riga dopo il cursore è vuoto → `preventDefault`, toglie il segno da quella
      riga (resta l'eventuale rientro) e lascia il cursore lì;
    - altrimenti → `preventDefault`, inserisce `"\n" + rientro + "- [ ] "` al cursore.
  Altrimenti non fa niente (Invio normale).
- `grassetto(area)`: se c'è testo selezionato lo racchiude fra `**`; senza selezione inserisce `****` e mette il cursore nel mezzo.
- `casella(area)`: se la riga del cursore è vuota inserisce `- [ ] ` a inizio riga; altrimenti va a fine riga e inserisce `"\n- [ ] "`. Cursore dopo il segno.
- In tutte: modifica con `area.setRangeText(...)` oppure `value` + `setSelectionRange`, poi `area.dispatchEvent(new Event("input", { bubbles: true }))`
  perché `@bind:event="oninput"` di Blazor aggiorni `corpo`; `grassetto` e `casella` rimettono il fuoco sull'area (`area.focus()`).
- Restituisci da `collega` un oggetto `{ ferma() }` come `avvia` di griglia.js (riga 28), per lo smontaggio.

## 2. Pages/NoteEdit.razor
Modello di caricamento: `Shared/Griglia.razor` — `@inject IJSRuntime JS` (riga 3), `@implements IAsyncDisposable` (riga 4),
campo `IJSObjectReference? modulo` (riga 248), import a riga 287 dentro un try che contiene il guasto (righe 285-295: senza modulo la
pagina funziona ancora), `DisposeAsync` alle righe 311-322. Leggi quelle righe e rispecchiale.
- La pagina eredita `PaginaEditor`: controlla con `mcp__synapse__outline`/`source` che `PaginaEditor` non implementi già
  `IAsyncDisposable`/`IDisposable`; se lo fa, estendi quello invece di aggiungerne un secondo, e dillo in DEVIAZIONI.
- `<textarea>` (righe 77-78): `@ref="area"`; il placeholder diventa
  `"Scrivi qui la nota. Per una lista da spuntare usa «Casella da spuntare»: con Invio ne aggiungi un'altra."`.
- L'area si ricrea a ogni passaggio fra le due schede (`@if (anteprima)` a riga 66): in `OnAfterRenderAsync`, quando `!anteprima`,
  la textarea è a schermo e il modulo è caricato, chiama `collega(area)` (idempotente lato JS) e tieni l'ultimo oggetto restituito per
  chiamarne `ferma` in `DisposeAsync`. Import del modulo alla prima resa utile, una volta sola.
- Sopra la textarea, solo nel ramo «Scrivi» e solo se `PuoIntervenire`:
  `<div class="azioni"><button type="button" class="btn compatto" @onclick="Grassetto" disabled="@occupato">Grassetto</button>
   <button type="button" class="btn compatto" @onclick="Casella" disabled="@occupato">Casella da spuntare</button></div>`;
  i due handler chiamano `grassetto`/`casella` del modulo sull'area; modulo null → non fanno niente.
- Schede (righe 62-63): «Anteprima» → «Vedi la nota». Aggiungi `aria-pressed` alle due schede come le pastiglie
  (`aria-pressed="@(anteprima ? "true" : "false")"`, stringa e non bool: v. il commento in Pages/Spese.razor:66).
- Aiuto (riga 13): «Il testo si scrive in Markdown: la scheda Anteprima mostra come verrà.» diventa
  «Con «Grassetto» e «Casella da spuntare» formatti il testo senza scrivere segni; «Vedi la nota» mostra come verrà. Chi conosce il Markdown può scriverlo a mano.»

## NON toccare
- `Shared/MarkdownView.razor`, `Services/MarkdownRenderer.cs`, il salvataggio, i permessi, ogni altro file; `wwwroot/index.html`; `app.css`.

## Budget di complessità
Nessun tipo nuovo in C#; due handler e al più un campo per il modulo, uno per l'area, uno per l'oggetto di `collega`. JS: tre funzioni esportate, nessuna libreria.

## Verifica
NON compilare e NON lanciare test: un altro implementer sta compilando nello stesso worktree e `obj/` si corrompe con due build parallele.
Verifica con `mcp__synapse__diagnostics` su `Pages/NoteEdit.razor` (root=G:\Sviluppo\Eton\.unita\04-semplificazioni). La build la lancia l'orchestratore.
Rispondi nel formato FATTO / DEVIAZIONI / VERIFICA / NOTE.
