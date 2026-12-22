# Coda — notte autonoma 2026-12-21 → 2026-12-22 09:00

Si rilegge a ogni resoconto e dopo una compaction. Prosegue con `claude --bg`, `architettura-sessioni/notte.md`.

Modello delle unità: 5.6, chiesto dall'utente in chat il 2026-12-21. Nel lancio `--model "claude-opus-5-6"`, fra
virgolette (senza, la guardia lo rifiuta) e prima di `--permission-mode`; l'alias `opus` porta ancora a 5.5. Dopo ogni
lancio: tornare col `cd` nella radice e controllare il modello nel transcript.

Unite: dalla 30 alla 38 (SQL e HTTP provati sul Supabase locale il 2026-12-22). In corso: 39-riattiva-carta.

In fila, mandati pronti: nessuno.

Quota: 2026-12-21 utente (chat): «non preoccuparti della quota, procedi pure». Nessun tetto sui lanci; se la quota si
esaurisce, si scrive `PROSSIMA AZIONE` e si riparte dalla coda dopo l'azzeramento (24/12 alle 12:00 UTC).

Al rientro dell'utente: script di produzione in ordine (elimina-carte, budget-con-carta, api-agente), push e
pubblicazione, §7, scheda unica delle ratifiche. Mai `docs/sql/2026-12-14_chiave-assistente…`.

Insieme alle unità, nel coordinatore: direzione grafica «semplificare l'utilizzo» (misure, candidata, prova con agenti
inesperti); non dà lavoro alle unità prima del sì dell'utente.

Docker: 2026-12-21 utente (chat): «quando te lo dico io puoi accenderti docker»: non si accende prima. Serve il `wsl rm` di `engine.sock` dall'utente; la cartella `run` è già rinominata `run.vecchia-2026-12-21`.
Se resta spento, le prove SQL locali delle unità 31, 32 e 35 si fanno prima di consegnare gli script.
