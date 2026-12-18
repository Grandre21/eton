# Coda — lotto D1, dashboard delle carte (2026-12-19)

Si rilegge a ogni resoconto e dopo una compaction. Side session, una alla volta (scrivono codice).
Si ferma alla voce successiva, che resta proposta, se l'utente non c'è.

Fatta: 23-sezioni-carte (4c83df1). In corso: 24-passaggi-ricorrenti.
Dopo, in ordine:
1. 25-carta-sulle-ricorrenti — carta sulla ricorrente, copiata nelle occorrenze; carta archiviata gestita senza
   fermare la materializzazione in silenzio.
2. 26-allinea-saldo — «allinea saldo» di una carta o sezione; soldi che escono verso fuori (oggi to_card_id è
   obbligatorio).
3. 27-conversione-storico — da fondi a carte vere, ricariche in trasferimenti, azioni nella sezione Investimenti,
   passaggi ricorrenti veri impostati; lettura di prova coi totali prima e dopo, poi script di produzione dell'utente.

Script di produzione in attesa, in quest'ordine: 2026-12-19_sezioni-carte, poi quelli delle unità 24-27.
