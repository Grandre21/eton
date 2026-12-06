Istruttoria 2 (unità 04-semplificazioni). Worktree: G:\Sviluppo\Eton\.unita\04-semplificazioni

A) Rilievo da istruire (brief 1, contesto handoff/04-semplificazioni/review-brief-1.md):
conformity CF1 — Services/CalcoliRicorrenti.cs:198, bassa, naming.
CLAIM: il summary di `Stato` dice ancora solo «la prossima rata e il residuo», ma il metodo ora restituisce anche Ultima e Restano; nel file i summary dei metodi descrivono ciò che restituiscono (Occorrenza, Prossima).
FIX proposto: summary che nomina prossima rata, residuo (prossima compresa), data dell'ultima rata e quante ne restano.
Verdetto: fondato | infondato | fuori scope | non verificabile, con la riga citata.

B) Riga «test rosso» del brief 1 (TEST NUOVO: PianiARateTests.Stato_ultima_rata_e_quante_restano), dal VERIFICA dell'implementer:
  test rosso  PianiARateTests.Stato_ultima_rata_e_quante_restano: Eton.Tests/PianiARateTests.cs:106:31  error CS1061: 'StatoPiano' does not contain a definition for 'Pagate' and no accessible extension method 'Pagate' accepting a first argument of type 'StatoPiano' could be found (are you missing a using directive or an assembly reference?) [Eton.Tests]
Transcript dell'implementer: C:\Users\Andre!\.claude\projects\G--Sviluppo-Eton--unita-04-semplificazioni\ba519cd2-0398-40c3-9216-52985a15606d\subagents\agent-ad41795b3500565b5.jsonl
Confronta la riga con l'output del comando di test eseguito sul codice di prima in quel transcript (prima di qualunque modifica a Services/CalcoliRicorrenti.cs) e dai la riga `ROSSO: confermati N · non confermati N · non verificabili N`.

C) Verifica delle correzioni (brief handoff/04-semplificazioni/brief-implementer-4.md), verdetto `risolto | non risolto — file:line` per ciascuno:
  C1 bug-hunter BH1 (brief 2): aiuto «Tocca una spesa per modificarla.» solo se c'è almeno una riga non prevista — Pages/Spese.razor ~242.
  C2 conformity CF1 (brief 2): BudgetEdit ricava i budget aperti dal complemento di `disponibili` — Pages/BudgetEdit.razor ~61-62.
  C3 bug-hunter BH1-3 (brief 3): le modifiche da script rispettano maxlength — wwwroot/js/note-editor.js (grassetto, casella, ramo «nuova riga» di Invio).
  C4 backend-expert BE1 (brief 3): listener di Invio delegato su document, collegato una volta a firstRender; tolti AreaVisibile, Scollega, WeakMap — Pages/NoteEdit.razor, wwwroot/js/note-editor.js.
  C5 backend-expert BE2 (brief 3): `grassetto` con un ramo solo — wwwroot/js/note-editor.js.
  C6 backend-expert BE1 (brief 2): `Math.Abs` tolto dal ramo Residuo >= 0 — Pages/Budget.razor ~91.
Stato: mcp__synapse__build verde (0 errori), mcp__synapse__test 0 failed, 487 passed.

Rispondi con la riga `VERDETTI: fondati N · infondati N · fuori scope N · non verificabili N` (per A), la riga ROSSO (per B) e i sei verdetti di C.
