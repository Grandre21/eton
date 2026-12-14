# Brief 6 — correzioni del brief 3

PROGETTO: come il brief 3 (`handoff/13-fondo-satispay/brief-implementer-3.md`).
WORKTREE: G:\Sviluppo\Eton\.unita\13-fondo-satispay.

## File da toccare (solo questi)
`Services/CalcoliFondo.cs`, `Eton.Tests/CalcoliFondoTests.cs`, `Pages/RicorrenteEdit.razor`.
NON TOCCARE: ogni altro file, `handoff/PIANO.md`, `handoff/CODA.md`.

## 1. Disponibile e quota stanno nel record, con un test (backend-expert)
La quota della barra e la somma `Riporto + Ricaricato` sono calcolate nella pagina (`Pages/RicorrenteEdit.razor:300` e `:617-621`), mentre il gemello `StatoBudget.Quota` sta nel record (`Services/CalcoliBudget.cs:7-11`).
TEST NUOVO: CalcoliFondoTests — `La_quota_e_lo_speso_sul_disponibile` (riporto 10, ricaricato 40, speso 20 → `Disponibile` 50, `Quota` 40) e `Senza_disponibile_la_quota_e_piena` (riporto −5, ricaricato 0, speso 3 → `Quota` 100). Costruisci `StatoFondo` direttamente. Scrivili e lanciali **prima** di toccare `CalcoliFondo.cs` (con `mcp__synapse__test` e un filtro sui due nomi) e ricopia nel VERIFICA una riga per test:
`test rosso  <nome del test>: <riga di fallimento ricopiata dall'output>`
Poi nel record `StatoFondo`:
```csharp
public decimal Disponibile => Riporto + Ricaricato;
public decimal Rimasto => Disponibile - Speso;
public int Quota => Disponibile <= 0 ? 100
    : (int)Math.Clamp(Math.Round(Speso / Disponibile * 100, MidpointRounding.AwayFromZero), 0, 100);
```
e nella pagina via `QuotaFondo` e la variabile locale `disponibile`: si usano `stato.Quota` e `stato.Disponibile`.

## 2. Il residuo si rilegge anche dopo «Ricarica» e «Termina» (bug-hunter BH1-3)
In `Pages/RicorrenteEdit.razor`, `Ricarica` (righe 733-749) mette in pagina la regola del server ma non rilegge il residuo; `Termina` (riga 793, ramo `Salvata`) lo stesso. `Ricarica` diventa `async Task` (verifica che `SchedaConflitto` accetti un `EventCallback` che punta a un metodo async: `OnRicarica="Ricarica"`, come già per `OnSovrascrivi`) e chiama `await CaricaFondoAsync();` dopo aver assegnato `regola`; `Termina` la chiama dopo `regola = esito.Aggiornata;`.
In `SalvaCon` (righe 710-713) togli le due assegnazioni `statoFondo = null; fondoNonLetto = false;` prima di `await CaricaFondoAsync();`: le scrive già `CaricaFondoAsync` in ogni ramo, e l'azzeramento farebbe vedere per un attimo «La prima ricarica è il…» su un fondo che ha già ricariche. Tieni il commento.

verifica: `mcp__synapse__diagnostics` sui file toccati, poi `mcp__synapse__build`/`test` (suite intera) con `root=G:\Sviluppo\Eton\.unita\13-fondo-satispay`; `dotnet build|test` in shell lo nega `hooks/build-via-synapse.ps1`, e solo se il tool synapse fallisce si rilancia con `SYNAPSE_DOWN=1` davanti, detto nel resoconto.
