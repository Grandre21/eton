# Brief 1 — riproduzione del difetto (solo test)

ROOT: G:\Sviluppo\Eton\.unita\39-riattiva-carta (worktree). PROGETTO: nessuno.
FILE DA TOCCARE: solo `Eton.Tests/CalcoliPassaggiTests.cs`. Nessun file di produzione.
TEST NUOVO: Riattivata_la_carta_i_periodi_trascorsi_da_ferma_non_si_generano

Aggiungi il `[Fact]` subito dopo `Una_regola_dalla_carta_archiviata_o_assente_e_ferma`, con gli helper del file (`Carta`,
`Mensile`, `Dati`), nello stesso stile. La sequenza:

1. `da`, `a` attive; regola `Mensile(da, a, Fisso, 40, giorno 13, inizio 2026-08-01, materializzato: 2026-09-01)`:
   agosto e settembre già generati.
2. `a.Archived = true`: `Dovuti` al 2026-12-05 è vuoto.
3. `a.Archived = false` (la riattivazione): `Dovuti` al 2026-12-05 deve essere vuoto (ottobre e novembre sono saltati).
4. `Dovuti` al 2026-12-20 deve dare un solo passaggio, periodo 2026-12-01.

Il codice di oggi deve fallire al punto 3. NON compilare e NON lanciare test: li lancia la sessione. Verifica solo con
`mcp__synapse__diagnostics` sul file (root=il worktree). Nel ritorno scrivi che la riga `test rosso` la produce la sessione.
