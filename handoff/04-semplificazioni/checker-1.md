Istruttoria dei rilievi dei brief 2 e 3 (unità 04-semplificazioni). Worktree: G:\Sviluppo\Eton\.unita\04-semplificazioni
Contesti: handoff/04-semplificazioni/review-brief-2.md e review-brief-3.md; brief: brief-implementer-2.md, brief-implementer-3.md.
Per ogni rilievo: apri il codice, verifica il claim, verdetto fondato | infondato | fuori scope | non verificabile, con la riga citata testualmente.

--- brief 2 ---
bug-hunter BH1 — Pages/Spese.razor:242, bassa, logica.
CLAIM: L'aiuto «Tocca una spesa per modificarla.» compare anche quando nessuna riga del mese è toccabile: le righe previste non hanno href (commento alle righe 254-257).
SCENARIO: un mese con solo righe previste (una ricorrente scaduta non ancora scritta, nessuna spesa vera): speseDelMese.Count > 0, previste contiene tutti gli Id; l'aiuto sta sopra righe <a> senza href.
FIX proposto: mostrare l'aiuto solo se speseDelMese.Any(s => !previste.Contains(s.Id)).

conformity CF1 — Pages/BudgetEdit.razor:62-64, bassa, duplicazione.
CLAIM: la regola «un budget aperto toglie la categoria dall'elenco» è riscritta nel markup (`budgetDelloSpazio.Where(b => b.EndsOn is null)`), ripetendo Services/CalcoliBudget.cs:40 (`CategorieDisponibili`); se la regola cambia, l'elenco delle categorie e i collegamenti «Modifica il budget di…» divergono.
FIX proposto: ricavare i budget aperti dal complemento di `disponibili`: `budgetDelloSpazio.Where(b => b.EndsOn is null && !disponibili.Contains(b.Category))`.

--- brief 3 ---
bug-hunter BH1-3 — wwwroot/js/note-editor.js:62 (stessa causa :56, :74-75, :88-89), bassa, edge-case.
CLAIM: le modifiche con setRangeText ignorano maxlength="100000" della textarea (NoteEdit.razor); «Grassetto», «Casella da spuntare» e Invio su casella possono portare il testo oltre il limite del database (check length(body) <= 100000), cosa che il commento di NoteEdit.razor attorno alla textarea dice di voler evitare.
FIX proposto: in grassetto, casella e nel ramo «nuova riga» di Invio, non modificare se area.value.length + inserito.length > area.maxLength.

Rispondi con la riga `VERDETTI: fondati N · infondati N · fuori scope N · non verificabili N` e un verdetto per rilievo.
