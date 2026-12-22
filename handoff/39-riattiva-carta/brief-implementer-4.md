# Brief 4 — due rilievi bassi di conformity

ROOT: G:\Sviluppo\Eton\.unita\39-riattiva-carta (worktree). PROGETTO: nessuno.
FILE DA TOCCARE: `Services/CalcoliPassaggi.cs` (solo un commento), `Eton.Tests/CalcoliPassaggiTests.cs` (solo uno spostamento).
NON TOCCARE: ogni altro file, e nessun comportamento.

1. `Services/CalcoliPassaggi.cs`, in `AvvisiArchiviazione`, sopra il `foreach (var categoria in budget.Where(…))` (riga 181):
   un commento di una riga che dica che non si usa `CalcoliBudget.ValeNelMese` di proposito, perché anche un budget che
   comincia nei prossimi mesi resta collegato alla carta.
2. `Eton.Tests/CalcoliPassaggiTests.cs:445`: sposta l'helper `private static CategoryBudget Budget(…)` accanto agli altri
   helper in cima alla classe (righe 9-47), subito prima di `Dati`, senza cambiarne il testo. Al vecchio posto non resta
   una riga vuota doppia.

BUDGET DI COMPLESSITÀ: nessun codice nuovo. Commento in italiano.
VERIFICA: rileggi il diff dei due file. NON lanciare build né test: li lancia la sessione.
