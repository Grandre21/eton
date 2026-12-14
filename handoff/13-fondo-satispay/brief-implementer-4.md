# Brief 4 — correzione del brief 1: la spesa si stacca dal fondo quando la regola sparisce

PROGETTO: come il brief 1 (`handoff/13-fondo-satispay/brief-implementer-1.md`, leggilo: questo lo corregge).
WORKTREE: G:\Sviluppo\Eton\.unita\13-fondo-satispay.

## Il difetto (rilievo bug-hunter BH1, confermato dal checker)
`expenses.fund_id` ha una FK **no action** (`supabase/migrations/20261216100000_fondi.sql:29`), e un fondo lo usa qualunque membro dello spazio. Se Bruno ha una spesa dal fondo di Alice e Alice cancella il suo account (`delete_my_account`, `supabase/migrations/20261207000000_inviti_sicuri.sql:300-326`), la cascata da `auth.users` toglie la regola-fondo (`recurring_expenses.paid_by ... on delete cascade`) ma non la spesa di Bruno, che sta in uno spazio che sopravvive: a fine istruzione la FK fallisce con 23503 e l'account non si cancella più. Lo stesso blocco impedisce ad Alice di cancellare una sua regola-fondo ancora mai ricaricata, se Bruno ci ha collegato una spesa.

## La correzione decisa
La FK diventa **`on delete set null`**. Motivo, da scrivere nel commento al posto di quello attuale (righe 24-28): una spesa dal fondo sta fuori dal mese solo perché i suoi soldi sono già contati nelle ricariche; una regola si cancella solo se non ha ricariche scritte (la FK no action di `expenses.recurring_id` lo impedisce altrimenti, `20260922000000_ricorrenti.sql:76-82`), e quando sparisce con l'account del pagante le sue ricariche spariscono con lui (`expenses.paid_by ... on delete cascade`). In entrambi i casi la spesa, staccata, torna a contare nel mese, ed è il conto giusto: non conta due volte niente. Spegnere il fondo (`is_fund = false`) invece non stacca niente.
- La migration resta idempotente e deve correggere anche un database dove la versione precedente è già stata applicata (il locale): `add column if not exists fund_id uuid` **senza** `references`, poi `alter table public.expenses drop constraint if exists expenses_fund_id_fkey;` e `alter table public.expenses add constraint expenses_fund_id_fkey foreign key (fund_id) references public.recurring_expenses (id) on delete set null;`. Verifica con `\d public.expenses` sul locale che il nome della FK creata dal brief 1 sia proprio `expenses_fund_id_fkey` (l'errore 4h della prima verifica lo nominava così) e che dopo la migration ce ne sia una sola.
- L'azione `set null` è un UPDATE fatto dal database: fa scattare `expenses_before_update` (alza `version`, innocuo) e `expenses_fondo_valido`, che con `fund_id` nullo non controlla niente. Nessun'altra modifica alla funzione o al trigger.
- Aggiorna anche il commento di `is_fund` (riga 20 circa) se nomina la conseguenza vecchia, e l'intestazione se parla della FK no action.

## Lo script di verifica (`supabase/verifica-fondi.sql`)
- Il caso 4h (cancellare la regola-fondo con spese collegate → errore FK) non è più un errore: diventa un caso riuscito. Usa una regola-fondo **senza ricariche scritte** (per esempio una creata apposta con `starts_on` nel futuro, `materialized_through` nullo e nessuna occorrenza), una spesa di Bruno collegata, la cancellazione da Alice riesce e la spesa di Bruno resta con `fund_id` nullo (select che lo mostra).
- Caso nuovo: `delete_my_account()` chiamata impersonando Alice (con un fondo suo usato da Bruno nello spazio condiviso di cui Alice è proprietaria) riesce; lo spazio passa a Bruno, la spesa di Bruno resta con `fund_id` nullo, le ricariche di Alice non ci sono più. Mettilo **in fondo** allo script, perché cancella Alice; la pulizia in testa deve continuare a funzionare quando Alice non c'è già più.
- Aggiorna in testa il numero di errori attesi e l'elenco delle sezioni (8, se togli solo 4h), e gli `\echo` dei casi cambiati.

## Lo script di produzione
`docs/sql/2026-12-14_fondi_in_produzione-supabase.sql`: il corpo fra `begin;` e `commit;` resta la copia identica della migration corretta.

## Verifica (ricopia comandi ed esiti nel tuo VERIFICA)
- la migration due volte sul locale: `docker exec -i supabase_db_Eton psql -U postgres -d postgres -f - < /g/Sviluppo/Eton/.unita/13-fondo-satispay/supabase/migrations/20261216100000_fondi.sql` → nessun `ERROR:`; poi una query su `pg_constraint` che mostri la FK di `fund_id` con `confdeltype = 'n'` (set null) e una sola FK su quella colonna;
- lo script di verifica come nel brief 1 → `grep -c "ERROR:"` = il numero dichiarato, eseguito due volte (rieseguibilità);
- il `diff` fra migration e corpo dello script di produzione → nessuna differenza.
NON TOCCARE: altri file; nessuna build .NET; non spegnere Docker; nessun `supabase db reset`.
