Contesto comune ai revisori del brief 3 (unità 04-semplificazioni, progetto Eton, Blazor WebAssembly .NET + Supabase).

Worktree: G:\Sviluppo\Eton\.unita\04-semplificazioni (tool synapse: root=G:\Sviluppo\Eton\.unita\04-semplificazioni)
Brief eseguito: handoff/04-semplificazioni/brief-implementer-3.md (leggilo per intero).
Diff da revisionare (SOLO questi file; nello stesso albero ci sono modifiche di altri brief, non sono tue):
  git -C G:/Sviluppo/Eton/.unita/04-semplificazioni diff HEAD -- Pages/NoteEdit.razor wwwroot/js/note-editor.js
  (wwwroot/js/note-editor.js è nuovo, già in indice con -N.)
PROGETTO: nessuno (nessun CLAUDE.md di progetto). Convenzioni: testi e commenti in italiano; nessuno stile nuovo; `wwwroot/css/app.css` non si tocca.

Scostamenti dal brief dichiarati dall'autore:
- `PaginaEditor` (Shared/PaginaEditor.cs:29) implementa già `IDisposable`; NoteEdit aggiunge `IAsyncDisposable` e in `DisposeAsync` chiama `base.Dispose()`.
- La proprietà iniettata si chiama `JSRuntime` perché `PaginaEditor` ha già `[Inject] private IJSRuntime JS`.
- Non compilato: la build la lancia l'orchestratore.
- Nota dell'autore: `setRangeText` non entra nello storico «annulla» del browser.

Call-site: il modulo JS è usato solo da Pages/NoteEdit.razor. La guardia d'uscita è in Shared/PaginaEditor.cs (NavigationLock + GuardaUscita), il cui `Dispose` alza `smontata`.
Omologhi esistenti: Shared/Griglia.razor (righe 3-4, 248, 280-322: caricamento del modulo, contenimento del guasto, DisposeAsync) e wwwroot/js/griglia.js (stile del modulo); Shared/Tutorial.razor:64 e Shared/GrafoSpazio.razor:39 (altri import di moduli).
File di pipeline: Program.cs; wwwroot/index.html (nessun cambio). Il corpo della nota si rende con Shared/MarkdownView.razor + Services/MarkdownRenderer.cs (HTML grezzo disattivato), non toccati.
