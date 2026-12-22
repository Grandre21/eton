# Brief 11 — solo test: caselle in una tabella o in un titolo dentro una voce (BH10)

Radice: `G:\Sviluppo\Eton`. PROGETTO: nessuno. Niente build, test, browser: li lancia la sessione.
File: SOLO `Eton.Tests/MarkdownRendererTests.cs`. Nessun file di produzione.

Difetto: una casella che apre la cella di una tabella dentro una voce è trattata come se aprisse la voce. Va in colonna, quindi esce dalla tabella e
si sovrappone alle altre. Lo stesso per un titolo dentro la voce: la casella si stacca dalla riga del titolo.

Aggiungi due casi alla Theory esistente `Una_casella_a_meta_riga_resta_al_suo_posto`, con un commento breve in coda alla riga come quello già presente:
- `- | cosa | preso |\n  |---|---|\n  | pane | [ ] |\n  | latte | [ ] |` → in-riga, in-riga (celle di una tabella)
- `- # [ ] titolo` → in-riga (titolo dentro la voce)

TEST NUOVO: `Una_casella_a_meta_riga_resta_al_suo_posto` (i due casi nuovi).

Verifica: `mcp__synapse__diagnostics` sul file. La riga `test rosso` la scrive la sessione.
Ritorno: `FATTO / DEVIAZIONI / VERIFICA / NOTE`.
