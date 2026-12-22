# Coda — notte autonoma 2026-12-21 → 2026-12-22 09:00

Si rilegge a ogni resoconto e dopo una compaction. Prosegue con `claude --bg`, `architettura-sessioni/notte.md`.

Modello delle unità: 5.6, chiesto dall'utente in chat il 2026-12-21. Nel lancio `--model "claude-opus-5-6"`, fra
virgolette (senza, la guardia lo rifiuta) e prima di `--permission-mode`; l'alias `opus` porta ancora a 5.5. Dopo ogni
lancio: tornare col `cd` nella radice e controllare il modello nel transcript.

Unite: dalla 30 alla 48 (SQL e HTTP provati sul Supabase locale il 2026-12-22). In corso: 49-conferme-salvataggio, 50-passaggio-nuovo; ultime prove nel browser.

In fila: 51-nomi-e-recensioni (M11, M12 di `prove-app-2026-12-22.md`), da aprire unite 49 e 50, che toccano gli stessi file; poi riprova dei punti corretti, di «elimina elemento e collezione» e, se avanza tempo, e dei casi rimasti in fondo a `prove-app-2026-12-22.md`.

Quota: 2026-12-21 utente (chat): «non preoccuparti della quota, procedi pure». Nessun tetto sui lanci; se la quota si
esaurisce, si scrive `PROSSIMA AZIONE` e si riparte dalla coda dopo l'azzeramento (24/12 alle 12:00 UTC).

Al rientro dell'utente: script di produzione in ordine (elimina-carte, budget-con-carta, api-agente), push e
pubblicazione, §7, scheda unica delle ratifiche. Mai `docs/sql/2026-12-14_chiave-assistente…`.

Insieme alle unità, nel coordinatore: direzione grafica «semplificare l'utilizzo» (misure, candidata, prova con agenti
inesperti); non dà lavoro alle unità prima del sì dell'utente.

Docker: acceso il 2026-12-22 col sì dell'utente; si spegne finite le prove (`docker desktop stop`).

Prima di chiudere: controllo di tutte le funzioni, `handoff/controllo-totale-2026-12-22.md`, e correzione degli errori trovati.
Fine notte: l'amministratore (sessione `local_d88be40f-62a9-4fa1-bf85-7f98e6640b93`) spegne il PC quando Eton e Synapse hanno finito
(suo messaggio del 2026-12-22, che riferisce una richiesta dell'utente). A unità chiuse, ambiente smontato, lavoro in
commit e `PROSSIMA AZIONE` scritta: `SendMessage` a quell'id con «FINITO: eton — <stato>»; se si riparte, «NON FINITO: eton».
