# Brief 7 — una riga nel pannello

PROGETTO: nessun CLAUDE.md di progetto; README.md.
WORKTREE: G:\Sviluppo\Eton\.unita\12-categorie-personali — nessun altro agente scrive in parallelo.

In `Shared/PannelloSpesa.razor`, metodo `LeggiPersonaliAsync` (~349-354), nel ramo che scatta quando lo spazio è cambiato:
```csharp
if (spazio != spazioPersonali)
{
    personali = [];
    spazioPersonali = spazio;
}
```
aggiungi `RiallineaCategoria();` subito dopo `spazioPersonali = spazio;`. Motivo: se poi la lettura del nuovo spazio fallisce, il metodo esce dal catch senza riallineare, e resta scelta una personale dello spazio precedente che lì non esiste. Con la riga in più, al cambio di spazio la categoria si riallinea subito sulle sole fisse (salvo quella arrivata da un budget, che `RiallineaCategoria` già rispetta). Nient'altro.

verifica: `mcp__synapse__diagnostics` sul file, poi `mcp__synapse__build`/`test` con `root=G:\Sviluppo\Eton\.unita\12-categorie-personali`; `dotnet build|test` in shell lo nega `hooks/build-via-synapse.ps1`.
