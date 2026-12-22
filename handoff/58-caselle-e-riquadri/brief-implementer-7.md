# Brief 7 — solo test: le caselle spente hanno la stessa struttura di quelle attive

Radice: `G:\Sviluppo\Eton`. PROGETTO: nessuno. Niente build, test, browser: li lancia la sessione.
File: SOLO `Eton.Tests/MarkdownRendererTests.cs`. Nessun file di produzione.

TEST NUOVO: `Una_casella_spenta_ha_la_stessa_struttura_di_una_attiva`

Accanto a `Le_caselle_spente_non_portano_la_posizione` (riga 328), stesso stile. Perché: attiva e spenta devono occupare lo stesso spazio, se no la
lista si sposta quando un conflitto spegne le caselle. Con `- [x] **fatto**\n- [ ] da fare`:
- spente (`InHtml(testo)`): 2 `<span class="casella">` subito seguiti da `<input`, nessun `<label`;
- attive: 2 `<label class="casella">` subito seguiti da `<input`, nessun `<span class="casella">`.

Verifica: `mcp__synapse__diagnostics` sul file. La riga `test rosso` la scrive la sessione dopo aver lanciato la suite.
Ritorno: `FATTO / DEVIAZIONI / VERIFICA / NOTE`.
