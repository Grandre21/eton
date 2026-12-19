# Coda — lotto D1, dashboard delle carte (2026-12-19)

Si rilegge a ogni resoconto e dopo una compaction. Side session, una alla volta (scrivono codice).
Si ferma alla voce successiva, che resta proposta, se l'utente non c'è.

Fatte: 23-sezioni-carte (4c83df1), 24-passaggi-ricorrenti (836dc89), 25-carta-sulle-ricorrenti (3bd30b7).
26-allinea-saldo FATTO (68d8fe3; prove locali lanciate dal coordinatore il 2026-12-19 dopo il riavvio).
In corso: 27-conversione-storico. Docker resta acceso fino a fine lotto: ripartirlo ha richiesto all'utente un
`wsl -d docker-desktop -e rm -f` sul socket bloccato (segnalazione 2026-12-19-docker-si-chiude-per-il-socket-dockerinference).
Dopo:
3. 27-conversione-storico — da fondi a carte vere, ricariche in trasferimenti, azioni nella sezione Investimenti,
   passaggi ricorrenti veri impostati; lettura di prova coi totali prima e dopo, poi script di produzione dell'utente.

Script di produzione in attesa, in quest'ordine: 2026-12-19_sezioni-carte, poi quelli delle unità 24-27.
