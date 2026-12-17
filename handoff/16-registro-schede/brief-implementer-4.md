# Brief 4 — due correzioni di backend-expert sul brief 1

PROGETTO: nessun CLAUDE.md di progetto (convenzioni come nel brief 1: `handoff/16-registro-schede/brief-implementer-1.md`). Worktree `G:\Sviluppo\Eton\.unita\16-registro-schede`.

**Non compilare e non lanciare test**: altri implementer scrivono in parallelo. Solo `mcp__synapse__diagnostics`.

1. `Services/CalcoliRegistro.cs:40-45` (`PerGiorno`): i totali del giorno vengono da `Riepilogo(elenco)` invece di ripetere `BilancioDi` + `DalFondo`:
   ```csharp
   var elenco = g.ToList();
   var totali = Riepilogo(elenco);
   return new GiornoDelRegistro(g.Key, elenco, totali.Uscite, totali.Entrate, totali.DalFondo);
   ```
   Firme pubbliche invariate.
2. `Services/SezioniRicorrenti.cs:15`: la terminata si riconosce con `CalcoliRicorrenti.Prossima(r, oggi) is null` (pubblica, `Services/CalcoliRicorrenti.cs:109`) invece di passare da `Gruppo(...) == GruppoRicorrenti.Terminate`. Il resto della precedenza invariato.

Nient'altro. Nessun altro file.

verifica: `mcp__synapse__diagnostics` sui due file; build e test li lancia l'orchestratore.

Formato del ritorno: `FATTO / DEVIAZIONI / VERIFICA / NOTE`.
