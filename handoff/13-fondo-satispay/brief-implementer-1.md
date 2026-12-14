# Brief 1 — database: una spesa ricorrente che fa da fondo (migration, verifica, script di produzione)

PROGETTO: nessun CLAUDE.md di progetto; convenzioni in `README.md` (sezione «Com'è fatto»: la RLS è l'unico confine, i privilegi di colonna difendono ciò che il client non deve cambiare) e nelle migration esistenti, citate sotto.
WORKTREE: G:\Sviluppo\Eton\.unita\13-fondo-satispay (path relativi a questa cartella; nei comandi Bash path assoluti).

## Cosa si costruisce
L'utente ricarica Satispay ogni mese con una spesa ricorrente, e poi spende da Satispay. Vuole:
- marcare una spesa ricorrente come **fondo** (colonna nuova `recurring_expenses.is_fund`). La ricarica resta una spesa e conta nel mese come oggi;
- dire, quando segna una spesa, che l'ha pagata **da quel fondo** (colonna nuova `expenses.fund_id`). Quella spesa non si somma di nuovo ai totali (lo fa il client, non il database): qui serve solo che il collegamento sia valido e difeso.

## File da creare (solo questi tre; nessun altro file si tocca)
1. `supabase/migrations/20261216100000_fondi.sql`
2. `supabase/verifica-fondi.sql`
3. `docs/sql/2026-12-14_fondi_in_produzione-supabase.sql`

NON TOCCARE: le migration esistenti (si leggono e basta), qualunque file C#/razor, `handoff/PIANO.md`, `handoff/CODA.md`. Nessun `supabase db reset`: il database locale è condiviso con altre sessioni; la migration si applica con psql ed è idempotente. Non ridefinire `handle_expense_update()`, `handle_expense_insert()`, `expenses_insert` né altre funzioni o policy esistenti: tutto ciò che serve è additivo.

## 1. La migration
Intestazione come `supabase/migrations/20261215000000_categorie_personali.sql:1-12` (scopo, «Idempotente e rieseguibile, additiva: il client già pubblicato non legge le colonne nuove», da quali migration dipende: `20260922000000_ricorrenti.sql` per `recurring_expenses` e per il motivo della FK no action, `20261020000000_rate_entrate.sql` per `kind` e `installments`, `20260824000000_spese.sql` per i privilegi di colonna di `expenses`).

### 1a. `recurring_expenses.is_fund`
- `alter table public.recurring_expenses add column if not exists is_fund boolean not null default false;`
- vincolo con nome, col pattern drop-if-exists + add di `20261020000000_rate_entrate.sql:47-50`: `recurring_expenses_fondo_solo_spese` check `(not is_fund or (kind = 'expense' and installments is null))` — un fondo è una spesa ricorrente semplice: niente entrate, niente piani a rate.
- `grant insert (is_fund) on public.recurring_expenses to authenticated;` e `grant update (is_fund) ...` (forma di `20261020000000_rate_entrate.sql:131-133`). Si può accendere e spegnere: spegnerlo non tocca le spese già collegate (decisione dell'unità, v. 1c).

### 1b. `expenses.fund_id`
- `alter table public.expenses add column if not exists fund_id uuid references public.recurring_expenses (id);` — **on delete no action, il default**, con il commento che rimanda a `20260922000000_ricorrenti.sql:76-82`: set null perderebbe il collegamento, e la spesa tornerebbe a contare nel mese contando due volte gli stessi soldi; conseguenza: una regola-fondo con spese collegate non si cancella, si termina o si spegne.
- indice parziale `expenses_fund_idx` su `(fund_id) where fund_id is not null` (serve al controllo della FK quando si cancella una regola e alla lettura «le spese di questo fondo»).
- vincolo con nome `expenses_fondo_solo_spese_a_mano` check `(fund_id is null or (kind = 'expense' and recurring_id is null))`: un'entrata non si paga da un fondo, e un'occorrenza di una ricorrente (compresa la ricarica stessa) non esce da un fondo.
- `grant insert (fund_id) on public.expenses to authenticated;` e `grant update (fund_id) on public.expenses to authenticated;` — a differenza di `recurring_id` (`20260922000000_ricorrenti.sql:220-223`) il collegamento al fondo si cambia: chi ha sbagliato lo corregge dall'editor della spesa.

### 1c. Il collegamento è valido: trigger `expenses_fondo_valido`
Funzione `public.check_expense_fund()` `returns trigger language plpgsql set search_path = public`, **non** security definer (come `handle_expense_insert`, `20261020000000_rate_entrate.sql:96-120`, e per lo stesso motivo: la lettura passa dalla RLS di chi scrive, e chi scrive una spesa è membro dello spazio, quindi vede le regole dello spazio).
Corpo:
```
if new.fund_id is not null
   and (tg_op = 'INSERT' or new.fund_id is distinct from old.fund_id) then
    perform 1 from public.recurring_expenses r
     where r.id = new.fund_id and r.space_id = new.space_id and r.is_fund;
    if not found then
        raise exception 'Il fondo scelto non c''è più, o non è più un fondo di questo spazio: scegline un altro.'
            using errcode = '23503';
    end if;
end if;
return new;
```
- Il controllo scatta solo quando il collegamento nasce o cambia: una spesa già collegata a un fondo poi spento si salva ancora (cambiandole importo o descrizione), e il collegamento resta. È la decisione dell'unità su «cosa succede se il fondo si toglie»: le spese restano collegate e fuori dai totali del mese, nessun dato si perde; riaccendendo il fondo il residuo torna.
- `revoke all on function public.check_expense_fund() from public, anon, authenticated;` (come `expense_categories_tetto`, `20261215000000_categorie_personali.sql:64-65`).
- `drop trigger if exists expenses_fondo_valido on public.expenses; create trigger expenses_fondo_valido before insert or update of fund_id on public.expenses for each row execute function public.check_expense_fund();`

Commenti in italiano come nelle migration vicine: brevi, dicono il perché.

## 2. Lo script di verifica `supabase/verifica-fondi.sql`
Forma e tecnica di `supabase/verifica-categorie-personali.sql` (leggilo per intero): intestazione col numero esatto di errori attesi e le sezioni che li producono, utenti finti in `auth.users` con id **nuovi** (prefisso `f1100000-…`, `f2200000-…`, `f3300000-…`, diversi da ogni altro script), pulizia in testa, `\set ON_ERROR_STOP off`, impersonazione con `set local request.jwt.claims` e `set local role authenticated` in transazioni proprie, ogni errore atteso nella sua transazione con rollback, `\echo` con l'atteso di ogni sezione, senza accenti.
Casi minimi (aggiungine se servono a coprire il §1):
1. Privilegi: `is_fund` INSERT/UPDATE t per authenticated; `fund_id` INSERT/UPDATE t; anon SELECT su expenses f; EXECUTE di `check_expense_fund` per authenticated f.
2. Preparazione: Alice e Bruno nello stesso spazio (Alice proprietaria), Carla in uno spazio suo. Alice crea la ricorrente «Ricarica Satispay» con `is_fund = true`, una ricorrente normale «Affitto», e Carla un fondo nel suo spazio.
3. Riusciti: Bruno (non pagante della regola) segna una spesa da fondo di Alice nello stesso spazio; Alice cambia `fund_id` di una sua spesa da null al fondo; Alice spegne il fondo (`is_fund = false`) con spese collegate e le spese restano con `fund_id`; poi Alice cambia l'importo di una spesa collegata al fondo spento (riesce); poi lo riaccende.
4. Errori attesi: `fund_id` verso «Affitto» (non fondo); verso il fondo di Carla (altro spazio); su un'entrata (`kind = 'income'`); su un'occorrenza con `recurring_id`; `update` di `fund_id` verso «Affitto»; `is_fund = true` su un'entrata ricorrente; `is_fund = true` su un piano a rate; `delete` della regola-fondo con spese collegate (FK); una spesa nuova verso il fondo mentre è spento.
5. Una select finale che mostra, per lo spazio di Alice, le spese con `fund_id` e il valore di `is_fund` della regola.
Lancia tu lo script sul locale e conta gli errori: devono essere esattamente quelli dichiarati in testa.

## 3. Lo script di produzione `docs/sql/2026-12-14_fondi_in_produzione-supabase.sql`
Forma di `docs/sql/2026-12-14_categorie-personali_in_produzione-supabase.sql:1-16` e la sua coda: prima riga `-- Database: postgres del progetto Supabase di produzione · Dove: SQL Editor di Supabase (sito web)`, poi «Cosa fa» in parole normali (marca una spesa ricorrente come fondo e collega a un fondo le spese pagate da lì), «È la copia, identica, della migration 20261216100000_fondi.sql», rieseguibile, dentro `begin;`/`commit;`, e «Va lanciato PRIMA di pubblicare la versione dell'app che usa i fondi: la versione nuova manda la colonna fund_id e senza lo script le spese non si segnerebbero». Fra `begin;` e `commit;` il testo **identico** della migration.

## Verifica
- `docker exec -i supabase_db_Eton psql -U postgres -d postgres -f - < /g/Sviluppo/Eton/.unita/13-fondo-satispay/supabase/migrations/20261216100000_fondi.sql` due volte: nessun `ERROR:` (idempotenza).
- `docker exec -i supabase_db_Eton psql -U postgres -d postgres -f - < /g/Sviluppo/Eton/.unita/13-fondo-satispay/supabase/verifica-fondi.sql > "$CLAUDE_JOB_DIR/tmp/verifica-fondi.txt" 2>&1` (se `$CLAUDE_JOB_DIR` non c'è, una cartella temporanea tua fuori dal repository) e `grep -c "ERROR:"` = il numero dichiarato; ricopia nel tuo VERIFICA le righe dei due comandi e i loro esiti, e i testi degli errori uno per sezione.
- il confronto fra la migration e il corpo dello script di produzione: `diff` → nessuna differenza.
Non spegnere Docker. Niente build .NET: questo brief non tocca C#.

Budget di complessità: nessuna funzione oltre `check_expense_fund`; nessuna policy nuova o ridefinita; al più due vincoli nuovi, un indice, un trigger.
