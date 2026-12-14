# Brief 5 — correzioni del brief 2

PROGETTO: come il brief 2 (`handoff/13-fondo-satispay/brief-implementer-2.md`).
WORKTREE: G:\Sviluppo\Eton\.unita\13-fondo-satispay.

## File da toccare (solo questi)
`Services/TabellaSpese.cs`, `Eton.Tests/TabellaSpeseTests.cs`, `Services/ExpenseRepository.cs`, `Services/CalcoliFondo.cs`, `Eton.Tests/CalcoliFondoTests.cs`.
NON TOCCARE: pagine, migration e SQL (un altro implementer lavora in parallelo sui file SQL), `handoff/PIANO.md`, `handoff/CODA.md`.

## 1. La tabella non deve perdere il fondo (bug-hunter BH1-2)
`TabellaSpese.Copia` (`Services/TabellaSpese.cs:307-313`) ricopia la spesa prima di cambiare una cella, ma non copia `FundId`: la cella salvata da `Pages/SpeseTabella.razor:562` e `:639` passa `nuova.FundId` (null) a `ExpenseRepository.SalvaAsync`, che lo scrive, e la spesa perde il fondo e torna a contare nel mese.
TEST NUOVO: TabellaSpeseTests — `Una_modifica_di_cella_tiene_il_fondo` (una spesa con `FundId` valorizzato, `TabellaSpese.Applica` su ciascuna delle quattro colonne modificabili — importo, descrizione, categoria, data — con un valore valido: `esito.Nuova!.FundId` uguale a quello di partenza; un `[Theory]` va bene, forma dei test vicini, `Eton.Tests/TabellaSpeseTests.cs:207-220`). Scrivilo e lancialo **prima** del fix con `mcp__synapse__test` (filtro sul test va bene) e ricopia nel VERIFICA la riga
`test rosso  <nome del test>: <riga di fallimento ricopiata dall'output>`
Poi il fix: `FundId = s.FundId` nell'inizializzatore di `Copia`.

## 2. Una query sola in `MovimentiDelFondoAsync` (backend-expert)
In `Services/ExpenseRepository.cs` (righe 135-148 circa) le due letture differiscono solo per il nome della colonna: una funzione locale `Leggi(string colonna)` dentro il metodo, chiamata due volte (`"recurring_id"`, `"fund_id"`), col corpo identico a quello attuale. Comportamento invariato.

## 3. Il nome `Scegliibili` ha un refuso (backend-expert)
Rinomina `CalcoliFondo.Scegliibili` in `CalcoliFondo.Sceglibili` (`Services/CalcoliFondo.cs:56`) e i suoi usi e i nomi dei due test in `Eton.Tests/CalcoliFondoTests.cs` (righe 146, 154, 160, 165). Nessuna pagina lo usa ancora.

verifica: `mcp__synapse__diagnostics` sui file toccati, poi `mcp__synapse__build`/`test` (suite intera) con `root=G:\Sviluppo\Eton\.unita\13-fondo-satispay`; `dotnet build|test` in shell lo nega `hooks/build-via-synapse.ps1`, e solo se il tool synapse fallisce si rilancia con `SYNAPSE_DOWN=1` davanti, detto nel resoconto.
