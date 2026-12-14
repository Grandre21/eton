# Brief 8 — spostare una riga nel pannello

PROGETTO: nessun CLAUDE.md di progetto; README.md.
WORKTREE: G:\Sviluppo\Eton\.unita\12-categorie-personali — nessun altro agente scrive in parallelo.

In `Shared/PannelloSpesa.razor`, metodo `AllApertura` (righe 257-276), la riga 262 `_ = LeggiPersonaliAsync();` parte prima che l'`if/else` aggiorni `categoriaDaBudget`: la parte sincrona di `LeggiPersonaliAsync` (il ramo del cambio di spazio con `RiallineaCategoria()`) vede così il valore della apertura precedente. Sposta quella riga dopo l'`if/else`, subito prima di `mettiFuocoImporto = true;`, insieme al commento che la riguarda se ce n'è uno; il commento della riga 263 resta sopra l'`if`. Nient'altro.

verifica: `mcp__synapse__diagnostics` sul file, poi `mcp__synapse__build`/`test` con `root=G:\Sviluppo\Eton\.unita\12-categorie-personali`; `dotnet build|test` in shell lo nega `hooks/build-via-synapse.ps1`.
