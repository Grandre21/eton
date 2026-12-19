# Coda — lotto D1, dashboard delle carte (2026-12-19)

Si rilegge a ogni resoconto e dopo una compaction.

Unità fatte: 23-sezioni-carte (4c83df1), 24-passaggi-ricorrenti (836dc89), 25-carta-sulle-ricorrenti (3bd30b7),
26-allinea-saldo (68d8fe3), 27-conversione-storico (4220372). Nessuna unità in corso. Docker acceso per tutto il
lotto (segnalazione 2026-12-19-docker-si-chiude-per-il-socket-dockerinference).

Script di produzione: li lancia l'utente nel SQL Editor di Supabase, uno alla volta, incollando l'esito. Tutti PRIMA di
pubblicare l'app. In quest'ordine:
1. docs/sql/2026-12-19_sezioni-carte_in_produzione-supabase.sql
2. docs/sql/2026-12-19_passaggi-ricorrenti_in_produzione-supabase.sql
3. docs/sql/2026-12-19_carta-ricorrenti_in_produzione-supabase.sql
4. docs/sql/2026-12-19_allinea-saldo_in_produzione-supabase.sql
5. docs/sql/2026-12-19_passaggi-due-settimane_in_produzione-supabase.sql
6. handoff/analisi-2026-12-18/2026-12-19_azioni_in_produzione-supabase.sql (personale, escluso da git)
7. docs/sql/2026-12-19_conversione-prova_in_produzione-supabase.sql — l'esito si legge con l'utente prima del passo 8
8. docs/sql/2026-12-19_conversione_in_produzione-supabase.sql
   (`2026-12-19_conversione-indietro` solo per annullare)
Mai `docs/sql/2026-12-14_chiave-assistente…`.

Poi: script lanciati in `storico/docs/sql/` con git mv; push e pubblicazione; «Allinea saldo» su Satispay e Hype
fatto dall'utente; §7 con l'utente (unità 21, 23-27); scheda unica delle ratifiche.
