# Brief 9 — solo test: una casella a metà riga resta al suo posto

Radice: `G:\Sviluppo\Eton`. PROGETTO: nessuno. Niente build, test, browser: li lancia la sessione.
File: SOLO `Eton.Tests/MarkdownRendererTests.cs`, subito dopo `Una_casella_spenta_ha_la_stessa_struttura_di_una_attiva`. Nessun file di produzione.

Una casella che apre la voce ha `class="casella"` (sta nella colonna di sinistra); ogni altra ha `class="casella in-riga"` e resta fra le parole, se
no finirebbe accanto alla parola sbagliata. Il controllo guarda la sequenza delle classi delle caselle nell'HTML, nell'ordine
(regex `<(?:label|span) class="(casella[^"]*)">`), con caselle attive e spente (stesso risultato).

TEST NUOVO: `Una_casella_a_meta_riga_resta_al_suo_posto` — Theory (`string markdown, string[] attese` o forma equivalente già usata nel file):
- `- sì [ ] no [ ]` → in-riga, in-riga
- `- [ ] uno [ ] due` → casella, in-riga
- `- uno\n\n  [ ] due` → in-riga (apre il secondo paragrafo, non la voce)

TEST DI CARATTERIZZAZIONE: `La_casella_che_apre_la_voce_sta_in_colonna` — Theory, tutte `casella`, oggi passa già:
- `- [ ] uno\n\n- [ ] due` (due)
- `- **[ ] fatto**` (una)
- `- [ ] madre\n  - [ ] figlia` (due)

Verifica: `mcp__synapse__diagnostics` sul file. La riga `test rosso` la scrive la sessione.
Ritorno: `FATTO / DEVIAZIONI / VERIFICA / NOTE`.
