Contesto comune ai revisori del brief 2 (unità 04-semplificazioni, progetto Eton, Blazor WebAssembly .NET + Supabase).

Worktree: G:\Sviluppo\Eton\.unita\04-semplificazioni (tool synapse: root=G:\Sviluppo\Eton\.unita\04-semplificazioni)
Brief eseguito: handoff/04-semplificazioni/brief-implementer-2.md (leggilo per intero).
Diff da revisionare (SOLO questi file; nello stesso albero ci sono modifiche di altri brief, non sono tue):
  git -C G:/Sviluppo/Eton/.unita/04-semplificazioni diff HEAD -- Pages/Budget.razor Pages/BudgetEdit.razor Pages/Spese.razor Pages/Home.razor Pages/Home.razor.css
  (Pages/Home.razor.css è nuovo, già in indice con -N.)
PROGETTO: nessuno (nessun CLAUDE.md di progetto). Convenzioni: testi e commenti in italiano; la guida visiva approvata è docs/direzione-visiva.md (componente «Confronto col mese scorso (forma corta)», righe 130-135); `wwwroot/css/app.css` è di un'altra unità e non si tocca.

Scostamenti dal brief dichiarati dall'autore:
- `CercaEsistenteAsync` in BudgetEdit esce con null se la pagina non è in creazione (in modifica avrebbe trovato il budget stesso).
- Nessun compilato: la build la lancia l'orchestratore dopo.

Call-site dei simboli toccati (mcp__synapse__impact non vede i simboli Razor):
- Home: `riepilogoSpese` è letto dalla striscia (Home.razor ~117-170) e da `CimeSpese()`; ora la lettura copre due mesi, `CalcoliSpese.PerMese` (Services/CalcoliSpese.cs:66-92) filtra per mese.
- BudgetEdit: `esistenteId` / `CercaEsistenteAsync` sono nuovi, usati solo nel catch di sovrapposizione di `Salva()` e nel markup dell'errore.
Omologhi esistenti: il confronto di Pages/Spese.razor:208 e 658-676 (TestoConfronto); stili scoped in Pages/Ricorrenti.razor.css e Pages/SpeseTabella.razor.css; rilettura dopo errore in Pages/RicorrenteEdit.razor.
File di pipeline: Program.cs; la sicurezza dei dati è nella RLS di Supabase (supabase/migrations), le pagine leggono via Services/*Repository.cs.
