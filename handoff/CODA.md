# Coda — giorno 2026-12-22

si ferma alla voce successiva, che resta proposta

Si rilegge a ogni resoconto e dopo una compaction. Di giorno le unità sono side session, una alla volta se scrivono codice.

Modello delle unità: Opus 5.6, chiesto dall'utente in chat il 2026-12-21.

Unite, provate nel browser e pubblicate: dalla 30 alla 55, 57 e 58 (e7a207f, 2026-12-22). Pubblicata anche la 56 (fd63ae0), script
lanciato dall'utente il 2026-12-22; la sua frase nuova non è stata vista nel browser.

Giro 1 di utilizzo per la grafica concluso; proposta approvata dall'utente il 2026-12-22 («Procedi con entrambi»).
Nuova grafica approvata dall'utente il 2026-12-22 con tutti e tre gli aspetti (`docs/direzione-visiva.md` e `.html`).

Fila approvata: 2026-12-22 utente (chat): «puoi avviare tutte le sessioni mancanti, ho bisogno di finire in fretta». A onde, al più due che
scrivono insieme, a file disgiunti, ognuna nel suo worktree (la 59 nella cartella principale):
1. in corso: 59 (tre aspetti); 62 chiusa sul suo ramo `SYS/62-dati-entrate-obiettivi-7662eb`, da unire quando la 59 ha committato (con `git mv` dei due script in `storico/docs/sql/`);
2. alla chiusura della 59: 60 (area spese) e 61 (altre pagine), mandati pronti in `handoff/`;
3. unione, prova nel browser, poi la prima pubblicazione (script della 62 già lanciati dall'utente il 2026-12-22);
4. 63 (Home, spesa in due gesti, «Arriva su» per le entrate) e 64 (obiettivi, schermate);
5. 65 (intervista), poi 66 («Ti aiuto io»).
Nessun push prima del punto 3.

Quota: 2026-12-21 utente (chat): «non preoccuparti della quota, procedi pure».

Docker: spento il 2026-12-22 dopo la prova di 57 e 58. Si accende solo con `Start-ScheduledTask -TaskName 'Avvia Docker (Eton)'`, mai con
`docker desktop start`: avviato dall'app di Claude lascia file che bloccano l'avvio dopo. Si spegne con `docker desktop stop`. All'utente non si chiedono più comandi.
Mai `docs/sql/2026-12-14_chiave-assistente…`.
