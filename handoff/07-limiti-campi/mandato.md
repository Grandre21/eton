UNITÀ: 07 (lotto 4) — Un tetto su tutto ciò che una persona può scrivere nel database

OBIETTIVO: chiudere il resto di S4 (`docs/superpowers/specs/2026-11-12-analisi-sicurezza.md:137-160`): chiunque abbia un
account Google entra, e oggi alcune colonne non hanno un tetto di dimensione, così un solo account può riempire il
database del piano gratuito e fermare l'app per tutti. Una migrazione nuova mette un tetto (CHECK) su ogni colonna di
testo o `jsonb` che l'utente può scrivere e che oggi non ne ha (fra cui `collection_items.data`, i singoli elementi di
`fields`, e ogni altra che la ricognizione trovi; `profiles.display_name` e `avatar_url` li ha già fatti l'unità 01),
e un numero massimo di spazi per persona in `create_space`. I tetti stanno ben sopra l'uso onesto (nessun dato vero
deve violarli): scegli i valori leggendo i tetti già presenti (`notes.body` ≤ 100000, `image_url` ≤ 2000,
`reviews.comment` ≤ 4000) e i campi dell'interfaccia; l'app mostra un messaggio comprensibile se un tetto scatta, e
dove l'interfaccia ha un campo di testo libero porta un `maxlength` coerente. Niente limiti per numero di righe al
giorno: fuori da qui. Poi: casi in `supabase/verifica-rls.sql` (sezione nuova, da lanciare dall'utente sul Supabase
locale) e uno script per l'utente in `docs/sql/2026-12-07_limiti-campi_in_produzione-supabase.sql` (prima riga: database
e connessione DBeaver, come lo script dell'unità 01), che **prima** conta le righe di produzione che violerebbero
ciascun tetto e si ferma se ce ne sono, e poi applica la migrazione.

PERIMETRO: una migrazione nuova in `supabase/migrations/` (data 20261207010000) · `supabase/verifica-rls.sql` ·
`docs/sql/2026-12-07_limiti-campi_in_produzione-supabase.sql` · le pagine con campi di testo libero solo per
`maxlength` e per il messaggio d'errore · `Services/` solo per tradurre l'errore del vincolo in un messaggio ·
`Eton.Tests/` · `handoff/07-limiti-campi/`.
NON TOCCARE: le migrazioni esistenti, `docs/sql/2026-12-07_inviti-sicuri_in_produzione-supabase.sql`, `wwwroot/css/`,
`Layout/`, `handoff/PIANO.md`, `handoff/CODA.md`.

CAPO: ETON COORD 01
CONTRATTI: nessuna firma pubblica cambia; `create_space` mantiene firma e ritorno, aggiunge solo il rifiuto oltre il
tetto con un messaggio riconoscibile dal client.
STATO: lotti 1-3 uniti su main, test 496. Database: di notte `db_*` sono negati; nessuna prova sul database da qui,
le prove le lancia l'utente (sezione nuova di `verifica-rls.sql`). Leggi il resoconto della 01
(`handoff/01-inviti-sicuri/resoconto.md`) per la forma dello script di produzione.
GATE: `mcp__synapse__build` e `mcp__synapse__test` verdi; `threat-hunter` sul diff della migrazione. §7 alla sessione
con l'utente. | BUDGET: 15 M tok_eq
RESOCONTO IN: G:\Sviluppo\Eton\.unita\07-limiti-campi\handoff\07-limiti-campi\resoconto.md
PARTI COMUNI: prima di cominciare, e di nuovo dopo ogni compaction, leggi per intero con Read
C:\Users\Andre!\.claude\architettura-sessioni\cartella-unita.md. La sua sezione «Le parti comuni del
mandato» — la domanda al capo, il lavoro nuovo, la forma del resoconto — vale come scritta in
questo mandato, e non è facoltativa.
