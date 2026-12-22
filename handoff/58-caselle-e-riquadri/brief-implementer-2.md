# Brief 2 — caselle spuntabili: il codice

I test sono già scritti (brief 1, `Eton.Tests/MarkdownRendererTests.cs` e `Eton.Tests/PagineEditorTests.cs`): leggili, non modificarli.

FILE: `Services/MarkdownRenderer.cs`, `Shared/MarkdownView.razor`, `Pages/NoteEdit.razor`, `wwwroot/js/note-editor.js`.
Il CSS di `.markdown .casella` lo scrive il brief 3 (`wwwroot/css/app.css`): non toccarlo.
PROGETTO: nessuno. Commenti in italiano, solo per il perché che non si vede, nello stile dei vicini.
SPECIFICA-UI: guida approvata il 2026-12-17 | storico/docs/direzione-visiva-2026-12-17.md (nessun valore visivo in questo brief)
WCAG: 2.1 AA
BUDGET DI COMPLESSITÀ: nessun tipo nuovo, nessuna astrazione; helper con un solo chiamante in linea, salvo quelli nominati qui.

## 1. `MarkdownRenderer.cs` — è codice di sicurezza
- Pipeline (riga 55 del .cs originale): aggiungi `.UsePreciseSourceLocation()`: `TaskList.Span.Start` deve essere la posizione vera nel testo.
- `InHtml(string? markdown, bool caselleAttive = false)`: dopo `Bonifica(documento)` e prima di `ToHtml`, sostituisci ogni `TaskList`
  (`Markdig.Extensions.TaskLists`) con un `HtmlInline(tag)` via `ReplaceBy`, come `Bonifica` fa con gli autolink: niente renderer proprio. Il renderer
  di `HtmlInline` non scrive nulla dentro l'`alt` di un'immagine, ed è voluto. `DisableHtml()` toglie il parser dell'HTML scritto dall'utente, non questo.
  Tag:
  - attiva: `<label class="casella"><input type="checkbox" data-casella="N" aria-label="NOME" /></label>`
  - spenta: `<input type="checkbox" disabled="disabled" aria-label="NOME" />`
  - ` checked="checked"` se spuntata.
  Se il testo in `Span.Start` non è davvero `[ ]`, `[x]` o `[X]`, la casella esce spenta anche con `caselleAttive`.
  NOME: il testo degli inline fratelli successivi e dei loro discendenti (`LiteralInline.Content`, `CodeInline.Content`, `AutolinkInline.Url`,
  `HtmlEntityInline.Transcoded`; spazio per `LineBreakInline`), `Trim()`, «Casella» se vuoto, **sempre** `WebUtility.HtmlEncode`. È l'unico
  dato dell'utente nel tag: scrivi nel commento che quell'escape è una difesa.
- `public string? Spunta(string? markdown, int posizione, bool spuntata)`: riparsa, cerca un `TaskList` con `Span.Start == posizione`, controlla che lì
  ci sia davvero la casella, confronta lo stato leggendo il carattere del testo; rende il testo con il solo carattere `posizione + 1` cambiato in `x` o
  spazio, `null` se non c'è o è già così. Il parser può lanciare (v. catch di `InHtml`): in quel caso `null`.
  Un helper privato unico per «in questa posizione c'è una casella?», usato da entrambi.

## 2. `MarkdownView.razor`
`[Parameter] public bool CaselleAttive { get; set; }`, passato a `InHtml` e incluso nel confronto che memoizza.

## 3. `NoteEdit.razor`
- `@inject MarkdownRenderer Markdown`.
- Ramo `anteprima` (riga 73): `<MarkdownView Testo="@corpo" CaselleAttive="@(PuoIntervenire && conflitto is null && istanza is not null)" />`.
  Commento breve: senza il modulo JS il browser le spunterebbe da solo senza salvare; e non dipende da `occupato`, che ridisegnerebbe l'elenco
  a ogni tocco facendo cadere il fuoco. Il ramo `SolaLettura` resta com'è (spente).
- Aiuto (riga 14): aggiungi, dopo «mostra come verrà», che lì le caselle si spuntano con un tocco e la nota si salva da sola.
- `OnAfterRenderAsync`: crea un `DotNetObjectReference<NoteEdit>` in un campo, passalo a `collega`, poi `StateHasChanged()` (le caselle si accendono
  adesso). In `DisposeAsync` rilascialo anche se il JS lancia. Se la pagina è stata chiusa durante l'import non chiamare `StateHasChanged` se il progetto ha
  già un modo di saperlo; altrimenti lascialo dentro il `try`.
- `[JSInvokable] public async Task<bool> Spunta(int posizione, bool spuntata)`: solo involucro. Chi chiama è il JS, quindi Blazor non ridisegna da solo:
  avvia `SpuntaCasella`, `StateHasChanged()`, `await`, `StateHasChanged()`, rende il risultato.
- `private async Task<bool> SpuntaCasella(int posizione, bool spuntata)`:
  - false subito se `occupato`, `conflitto is not null`, `!PuoIntervenire`, `!anteprima` o `Markdown.Spunta(corpo, …)` è null;
  - `Nuova` o `persa is not null`: `corpo = testo; return true;` (non c'è una nota su cui salvare: resta una modifica in corso, come scrivere);
  - altrimenti salva come `Scrivi` (righe 411-444: `generazione`, `occupato`, azzeramento di errore/avviso, catch, finally), ma **senza cambiare `corpo`
    prima dell'esito**. Il catch: `errore = "Non è stato possibile salvare la spunta: il database ha rifiutato la scrittura, oppure non è stato raggiunto. La casella è rimasta com'era: riprova fra un momento."`
  - rende true solo se salvata; `PortaAllEsito()` solo se **non** salvata (con la spunta riuscita il fuoco resta sulla casella), e solo se
    `mia == generazione`.
- `SalvaCon(int versione, string testo)`: il testo da scrivere arriva dal chiamante (`Scrivi` e `Sovrascrivi` passano `corpo`). Nei casi `Conflitto` e
  `Sparita` `corpo = testo`, perché Sovrascrivi, Copia e «Salva come nota nuova» devono portare anche la spunta: la scheda che compare dice che non è
  salvata. In `Rifiutata` `corpo` non cambia. In `Sparita` assegnalo solo dopo il controllo di `generazione`, insieme a `persa`.
  Il titolo e le altre modifiche in corso si salvano insieme, come con «Salva».

## 4. `note-editor.js`
- `collega(pagina)`: oltre a `keydown`, un listener `click` delegato su `document`. Se `e.target` è un `input[data-casella]` dentro `.markdown`: leggi
  `const voluto = e.target.checked`, poi `e.preventDefault()` (la spunta a schermo la mette il ridisegno dopo il salvataggio: mai una spunta che
  sembra salvata e non lo è), `aria-busy="true"`, e accoda `pagina.invokeMethodAsync("Spunta", posizione, voluto)` a una catena di promesse, così due
  tocchi rapidi su due caselle si salvano in fila invece di perdersi. Errori: contenuti, con `console.error` come fa il resto del progetto in JS se c'è un
  precedente, e la catena continua. Alla fine togli `aria-busy`.
- Se la chiamata rende true e la casella toccata aveva il fuoco ma il ridisegno l'ha tolta (`document.activeElement` è `body`), rimetti il fuoco su
  `.markdown input[data-casella="N"]` con `{ preventScroll: true }`.
- `ferma()` toglie entrambi i listener; dopo `ferma` i tocchi ancora in coda non chiamano più .NET.
- Il listener vive per istanza (chiusura in `collega`), non a livello di modulo. Aggiorna il commento in testa e il JSDoc.
- Un `<label>` che contiene l'input genera da sé il click sull'input: non gestire il click della label. Con Spazio arriva lo stesso `click`.

NON TOCCARE: `Services/NoteRepository.cs`, `Shared/PaginaEditor.cs`, i test, `wwwroot/css/`, ogni altro file. Nessuna dipendenza.
verifica: `mcp__synapse__diagnostics` sui file toccati; `mcp__synapse__build`/`test` **li lancia solo la sessione** (mandato), tu no.
RITORNO: FATTO / DEVIAZIONI / VERIFICA / NOTE.
