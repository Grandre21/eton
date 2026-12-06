Contesto comune ai revisori del brief 1 (unità 04-semplificazioni, progetto Eton, Blazor WebAssembly .NET + Supabase).

Worktree: G:\Sviluppo\Eton\.unita\04-semplificazioni (tool synapse: root=G:\Sviluppo\Eton\.unita\04-semplificazioni)
Brief eseguito: handoff/04-semplificazioni/brief-implementer-1.md (leggilo per intero).
Diff da revisionare (SOLO questi file; nello stesso albero ci sono modifiche di altri brief, non sono tue):
  git -C G:/Sviluppo/Eton/.unita/04-semplificazioni diff HEAD -- Services/CalcoliRicorrenti.cs Eton.Tests/PianiARateTests.cs Pages/Ricorrenti.razor Pages/RicorrenteEdit.razor
PROGETTO: nessuno (nessun CLAUDE.md di progetto). Convenzioni: testi e commenti in italiano; date con Testi.DataSola (dd/MM/yyyy).
Stato della build: non ancora verde per un errore in un file di un altro brief (BudgetEdit.razor), in correzione; il test nuovo è stato visto fallire sul codice di prima (errore di compilazione).

Call-site dei simboli modificati (mcp__synapse__impact, compact):
Services/CalcoliRicorrenti.cs:23  record Eton.Services.StatoPiano  (changed) → 1 call-site
  Services/CalcoliRicorrenti.cs:199  in CalcoliRicorrenti
Services/CalcoliRicorrenti.cs:199  method Eton.Services.CalcoliRicorrenti.Stato(RecurringExpense r, DateTime oggi)  (changed) → 4 call-sites
  Eton.Tests/PianiARateTests.cs:86/91/97  in PianiARateTests.Stato_prossima_rata_e_residuo
  Pages/Ricorrenti.razor:100  in Ricorrenti.BuildRenderTree
(nuovo call-site: Pages/RicorrenteEdit.razor ~117-120)
Funzioni usate dal fix: CalcoliRicorrenti.Dovuti (riga 48), FinePiano (riga 186), Prossima (riga 90), NumeroRata (riga 193).
Omologhi: Pages/Ricorrenti.razor (le altre voci della riga meta), Eton.Tests/PianiARateTests.cs (stile dei test esistenti).
File di pipeline: Program.cs; nessun endpoint, i dati arrivano da Services/RecurringExpenseRepository.cs sotto RLS.
