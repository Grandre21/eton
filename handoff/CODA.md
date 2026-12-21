# Coda — notte autonoma 2026-12-21 → 2026-12-22 09:00

Si rilegge a ogni resoconto e dopo una compaction. Prosegue con `claude --bg`, `architettura-sessioni/notte.md`.

Modello delle unità: 5.6, chiesto dall'utente in chat il 2026-12-21. Nel lancio `--model "claude-opus-5-6"`, fra
virgolette (senza, la guardia lo rifiuta) e prima di `--permission-mode`; l'alias `opus` porta ancora a 5.5. Dopo ogni
lancio: tornare col `cd` nella radice e controllare il modello nel transcript.

In corso: 30-segna-dalla-carta (job 3491dc40).

In fila, mandati pronti:
1. 31-carte-archiviate
2. 32-budget-con-carta
3. 33-segna-veloce, insieme a 35-api-agente (file disgiunti)
4. 34-primi-passi (dopo 33), insieme a 36-schermo-agenti (dopo 35)

Al rientro dell'utente: script di produzione in ordine (elimina-carte, budget-con-carta, api-agente), push e
pubblicazione, §7, scheda unica delle ratifiche. Mai `docs/sql/2026-12-14_chiave-assistente…`.

Docker: serve il `wsl rm` di `engine.sock` dall'utente; la cartella `run` è già rinominata `run.vecchia-2026-12-21`.
Se resta spento, le prove SQL locali delle unità 31, 32 e 35 si fanno prima di consegnare gli script.
