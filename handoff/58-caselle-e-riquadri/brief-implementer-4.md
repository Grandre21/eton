# Brief 4 — soli test: coda delle spunte e nome delle caselle

Radice: `G:\Sviluppo\Eton`. PROGETTO: nessuno (non c'è `CLAUDE.md`).
Giro di **soli test**: nessun file di produzione si tocca. I test li lancia la sessione, non tu: niente build, niente test, niente
browser. Verifica: `mcp__synapse__diagnostics` sui due file. Se una proprietà del genere non si può scrivere come detto, `BLOCKED:`.

File: `Eton.Tests/MarkdownRendererTests.cs`, `Eton.Tests/PagineEditorTests.cs`.
Budget: nessun tipo nuovo; un solo helper nuovo; commenti di una riga dove il perché non si vede.

TEST NUOVO: Il_nome_di_una_casella_si_ferma_alla_successiva
TEST NUOVO: Il_nome_di_una_casella_ha_un_limite
TEST NUOVO: Una_spunta_in_corso_e_una_modifica_non_salvata
TEST NUOVO: Dopo_una_spunta_non_riuscita_quella_in_fila_non_parte

## MarkdownRendererTests.cs, in fondo alla sezione «caselle»
1. `Il_nome_di_una_casella_si_ferma_alla_successiva` — `[Theory]`, `InHtml(markdown, caselleAttive: true)`; si raccolgono in ordine gli
   `aria-label="…"` con `Regex.Matches` e devono essere esattamente «uno» e «due»:
   `- [ ] uno [ ] due` e `- [ ] uno **[ ] due**`.
   Commento: chi scrive la nota può mettere migliaia di caselle su una riga, annidate o no; nomi che si contengono l'un l'altro
   bloccherebbero la scheda di chi la apre.
2. `Il_nome_di_una_casella_ha_un_limite` — `"- [ ] " + new string('a', 5000)`: il gruppo catturato di `aria-label` è lungo 200.

## PagineEditorTests.cs, dopo `Con_un_conflitto_aperto_le_caselle_non_rispondono`
Helper `private static SemaphoreSlim SalvataggioInSospeso(NoteEdit pagina)`: crea `new SemaphoreSlim(0, 1)`, un `SupabaseService` con
`RuntimeHelpers.GetUninitializedObject` (come `Eton.Tests/ReviewRepositoryTests.cs:24`), gli mette il semaforo nel campo `_initLock`
(`Services/SupabaseService.cs:28`), imposta `Repository` della pagina a `new NoteRepository(servizio)` e rende il semaforo.
`GetClientAsync` (`Services/SupabaseService.cs:88-103`) resta fermo su `_initLock.WaitAsync()` finché il test non chiama `Release()`; poi
`_auth` è null e il salvataggio lancia, come senza rete. Dillo in un commento.

3. `Una_spunta_in_corso_e_una_modifica_non_salvata`: `NotaConCasella()`, salvataggio in sospeso, `var spunta = SpuntaCasella(pagina, 2, true)`;
   `Leggi(pagina, "Cambiata")` è `true`; `Release()`; `Assert.False(await spunta)`; `Cambiata` torna `false`.
4. `Dopo_una_spunta_non_riuscita_quella_in_fila_non_parte`: nota con due caselle, `"- [ ] pane\n- [ ] latte"` (salvata e in modifica; imposta
   `corpo` e `nota.Body` sulla pagina di `NotaConCasella()`, o dai a quell'helper un parametro opzionale), salvataggio in sospeso;
   `prima = SpuntaCasella(pagina, 2, true)`, `seconda = SpuntaCasella(pagina, 13, true)`; `Assert.False(seconda.IsCompleted, …)`: aspetta il
   suo turno invece di andare persa. Poi `Imposta(pagina, "Markdown", null)` con il commento «una spunta che partisse da qui in poi
   lancerebbe», `Release()`, entrambe rendono `false`, `errore` contiene «rimasta com'era», `corpo` è intatto.

Attesi rossi sul codice di oggi: 1, 2, 3 e 4. Se leggendo il codice uno ti sembra verde già oggi, dillo.

Ritorno: `FATTO / DEVIAZIONI / VERIFICA / NOTE`; in `VERIFICA` scrivi che la prova rossa la lancia la sessione.
