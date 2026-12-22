# Coda — notte autonoma 2026-12-21 → 2026-12-22 09:00

Si rilegge a ogni resoconto e dopo una compaction. Prosegue con `claude --bg`, `architettura-sessioni/notte.md`.

Modello delle unità: 5.6, chiesto dall'utente in chat il 2026-12-21. Nel lancio `--model "claude-opus-5-6"`, fra
virgolette (senza, la guardia lo rifiuta) e prima di `--permission-mode`; l'alias `opus` porta ancora a 5.5. Dopo ogni
lancio: tornare col `cd` nella radice e controllare il modello nel transcript.

Unite: dalla 30 alla 39 (SQL e HTTP provati sul Supabase locale il 2026-12-22). In corso: 40-difetti-prova; prova nel browser della 39.

In fila, mandati pronti: 41-pannello-carta, dopo l'unione della 40.

Quota: 2026-12-21 utente (chat): «non preoccuparti della quota, procedi pure». Nessun tetto sui lanci; se la quota si
esaurisce, si scrive `PROSSIMA AZIONE` e si riparte dalla coda dopo l'azzeramento (24/12 alle 12:00 UTC).

Al rientro dell'utente: script di produzione in ordine (elimina-carte, budget-con-carta, api-agente), push e
pubblicazione, §7, scheda unica delle ratifiche. Mai `docs/sql/2026-12-14_chiave-assistente…`.

Insieme alle unità, nel coordinatore: direzione grafica «semplificare l'utilizzo» (misure, candidata, prova con agenti
inesperti); non dà lavoro alle unità prima del sì dell'utente.

Docker: acceso il 2026-12-22 col sì dell'utente; si spegne finite le prove (`docker desktop stop`).
