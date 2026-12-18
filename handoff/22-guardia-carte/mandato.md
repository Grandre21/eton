Sei la sessione Esecutore del progetto Eton (side session del coordinatore ETON COORD 01; l'utente è presente).

UNITÀ: 22 — La migration delle carte fallisce in produzione: guardia finale

OBIETTIVO: il 2026-12-18 l'utente ha lanciato nel SQL Editor di Supabase (produzione)
`docs/sql/2026-12-18_carte_in_produzione-supabase.sql`, copia di `supabase/migrations/20261218000000_carte.sql`, ed è
tornato:
`ERROR: 42883: function "public.assistant_add_expense(text,text,numeric,text,text,date)" does not exist`
dal blocco `do $$` finale (riga 324 della migration: `and p.oid <> 'public.assistant_add_expense(…)'::regprocedure;`).
In produzione la funzione dell'assistente non esiste (lo script di Muse non è stato lanciato, e non va lanciato); in
locale sì, per questo la prova locale passava.
1. Nella migration e in `handoff/19-carte/verifica-carte.sql` (riga 85, stessa forma) l'esclusione deve reggere una
   funzione che non esiste: `p.oid is distinct from to_regprocedure('public.assistant_add_expense(text,text,numeric,text,text,date)')`
   o equivalente; una riga di commento dice perché.
2. Cerca nella migration ogni altro riferimento a oggetti che in produzione potrebbero mancare (funzioni o tabelle di
   Muse, dell'unità 11, `assistant_*`): elencali nel resoconto, e correggi solo quelli che farebbero fallire lo script.
3. Rigenera `docs/sql/2026-12-18_carte_in_produzione-supabase.sql`: le due righe d'intestazione di oggi più il contenuto
   nuovo della migration.

PERIMETRO: `supabase/migrations/20261218000000_carte.sql` · `handoff/19-carte/verifica-carte.sql` ·
`docs/sql/2026-12-18_carte_in_produzione-supabase.sql` · `handoff/22-guardia-carte/`.
NON TOCCARE: ogni altro file; `docs/sql/2026-12-14_chiave-assistente…`; `handoff/PIANO.md`, `handoff/CODA.md`. Non
scrivere nel database di produzione e non chiedere all'utente di lanciare nulla: lo script lo consegna il coordinatore.

GATE: prova sul Supabase locale SIMULANDO la produzione, cioè senza la funzione dell'assistente: Docker si accende con
`docker desktop start` e si spegne a fine prova con `docker desktop stop`; i contenitori sono `supabase_db_Eton`; in
una transazione annullata (`begin; drop function if exists public.assistant_add_expense(text,text,numeric,text,text,date);`
poi la migration poi `rollback;`, in un solo `psql -v ON_ERROR_STOP=1`) la migration deve passare; poi applicala sul
locale normale e lancia `verifica-carte.sql` (comando nella sua intestazione): tutte le righe «ok». Il database locale
si rigenera e si può scrivere. `mcp__synapse__test` verde (641).
RESOCONTO IN: G:\Sviluppo\Eton\handoff\22-guardia-carte\resoconto.md — chiudi con `COMPLETATO <hash>` e avvisa il
coordinatore.
PARTI COMUNI: leggi per intero con Read C:\Users\Andre!\.claude\architettura-sessioni\cartella-unita.md, sezione «Le
parti comuni del mandato».
