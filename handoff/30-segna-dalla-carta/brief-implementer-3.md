# Brief 3 — Ricorrenti: la rilettura non svuota la pagina (rilievo BH1)

PROGETTO: nessuno (il repository non ha un CLAUDE.md di progetto)
RADICE: G:\Sviluppo\Eton\.unita\30-segna-dalla-carta

FILE DA TOCCARE: soltanto `Pages/Ricorrenti.razor`, solo dentro `@code`. Il markup non cambia.

Difetto: `SuSegnata` rilegge con `RileggiERidisegna()`, ma `Leggi` (righe 212-254 circa) azzera `regole`, `sezioni`, `stati`,
`carte` e `quota` prima del primo `await`. Durante la rilettura la pagina disegna «Ancora nessuna spesa ricorrente qui» e
smonta i blocchi richiudibili, che poi tornano nello stato iniziale (aperti o chiusi) perdendo quello scelto.

Correzione, sul pattern di `Pages/Budget.razor` (`Leggi`, blocco `if (attivo.Id != spazioLetto)`, e assegnazione dei campi solo a
lettura finita):

- campo `private Guid? spazioLetto;`; in testa a `Leggi` l'azzeramento dei cinque campi avviene solo se
  `attivo.Id != spazioLetto`, e poi `spazioLetto = attivo.Id`;
- primo `try`: si legge in una variabile locale, e solo dopo si assegnano insieme `oggi`, `regole`, `sezioni`, `quota` (la
  `oggi` nuova si calcola in una locale prima della lettura, così il render intermedio resta coerente);
  nel `catch`, prima di `SegnalaNonLetti(ex)`, `regole`, `sezioni`, `stati`, `carte` e `quota` tornano vuoti;
- `stati` e `carte`: si assegnano a lettura riuscita; nei loro `catch` tornano vuoti, come oggi dopo un errore;
- un commento breve sul perché.

BUDGET DI COMPLESSITÀ: nessun metodo, tipo o helper nuovo; un solo campo nuovo.

VERIFICA: niente build né test: li lancia la sessione. `mcp__synapse__diagnostics` in questo worktree non risolve i riferimenti
Blazor: rileggi il file a mano.
