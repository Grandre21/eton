# Brief 1 — database: categorie di spesa personali (migration, verifica, script di produzione)

PROGETTO: nessun CLAUDE.md di progetto; convenzioni in `README.md` (sezione «Com'è fatto»: la RLS è l'unico confine, i privilegi di colonna difendono ciò che il client non deve cambiare) e nelle migration esistenti, citate sotto.
WORKTREE: G:\Sviluppo\Eton\.unita\12-categorie-personali (tutti i path sono relativi a questa cartella; nei comandi Bash usa path assoluti).

## Cosa si costruisce
L'utente vuole categorie di spesa sue, oltre a quelle fisse del client (`Services/CategorieSpesa.cs:19-23`), da usare quando segna una spesa e quando imposta un budget. Le categorie appartengono allo **spazio** (come i budget). Le spese, le ricorrenti e i budget continuano a salvare la categoria come **testo** (`expenses.category`, `recurring_expenses.category`, `category_budgets.category`): nessuna colonna nuova su quelle tabelle, nessuna chiave esterna.

## File da creare (solo questi tre; nessun altro file si tocca)
1. `supabase/migrations/20261215000000_categorie_personali.sql`
2. `supabase/verifica-categorie-personali.sql`
3. `docs/sql/2026-12-14_categorie-personali_in_produzione-supabase.sql`

NON TOCCARE: le migration esistenti (si leggono e basta), qualunque file C#/razor, `handoff/PIANO.md`, `handoff/CODA.md`. Nessun `supabase db reset` (il database locale può servire ad altre sessioni): la migration si applica con psql, ed è idempotente.

## 1. La migration
Intestazione come `supabase/migrations/20261024000000_budget.sql:1-8` (scopo, «Idempotente e rieseguibile, additiva», da quali migration dipende e cosa riusa: `is_space_member()`, `is_space_owner()` da `20260811000000_initial_schema.sql`; il trigger dei budget da `20261024000000_budget.sql`; i tetti da `20261207010000_limiti_campi.sql`).

### 1a. Tabella `public.expense_categories`
- `id uuid primary key default gen_random_uuid()` (l'id lo genera il client, come `category_budgets`, commento come `20261024000000_budget.sql:113-114`)
- `space_id uuid not null references public.spaces (id) on delete cascade`
- `created_by uuid not null default auth.uid() references auth.users (id) on delete cascade`
- `name text not null`
- `created_at timestamptz not null default now()`
- vincoli con nome (il client li riconosce per nome, come spiega `20261207010000_limiti_campi.sql:17-19`):
  - `expense_categories_name_lunghezza` check `(length(name) between 1 and 40)` — 40 è il tetto di `expenses_category_lunghezza` (`20261207010000_limiti_campi.sql:37-39`);
  - `expense_categories_name_forma` check `(name = btrim(name) and position(',' in name) = 0 and name !~ '[[:cntrl:]]')` — niente spazi in testa/coda (il client salva la categoria con `Trim()`, `Services/ExpenseRepository.cs:231`), niente virgole (il filtro della tabella spese mette le categorie in un parametro dell'indirizzo separato da virgole, `Services/TabellaSpese.cs:104`), niente caratteri di controllo.
- indice `expense_categories_space_idx` su `(space_id)`;
- indice unico `expense_categories_nome_uq` su `(space_id, lower(name))`: due categorie che differiscono solo per le maiuscole nello stesso spazio non si possono avere.

### 1b. Tetto: al più 50 categorie per spazio
Funzione trigger `public.expense_categories_tetto()` BEFORE INSERT, `security definer`, `set search_path = public`: blocca la riga dello spazio (`perform 1 from spaces where id = new.space_id for update;` — stessa idea del lock di `create_space`, `20261207010000_limiti_campi.sql:83-85`, che mette in fila due inserimenti paralleli) e, se lo spazio ha già 50 categorie, `raise exception 'Puoi avere al massimo 50 categorie in uno spazio: per aggiungerne un''altra togline una che non usi più.';` (P0001: il client mostra il testo dei P0001, `Services/AuthStateService.cs:108-118`). Il 50 in una costante della funzione (`c_massimo constant int := 50;`) usata sia nel confronto sia nel messaggio con `%`, come ha corretto l'unità 11 (`20261214000000_accesso_assistente.sql`, cerca `c_importo_max`). `revoke all on function ... from public, anon, authenticated;` (una funzione trigger non serve a nessuno da chiamare; il privilegio EXECUTE di una funzione trigger si controlla solo alla `create trigger`). Trigger `expense_categories_before_insert`, `drop trigger if exists` prima.

### 1c. RLS e privilegi
Come i budget (`20261024000000_budget.sql:72-115`):
- `enable row level security`;
- select: `is_space_member(space_id)`;
- insert: `is_space_member(space_id) and created_by = auth.uid()`;
- delete: `created_by = auth.uid() or is_space_owner(space_id)`;
- **nessuna policy e nessun grant di update**: il nome cambia solo dalla funzione di rinomina (1d), così la rinomina porta sempre con sé spese e budget;
- `revoke all on public.expense_categories from anon, authenticated; grant select, delete on ... to authenticated; grant insert (id, space_id, created_by, name) on ... to authenticated; grant all on ... to service_role;`.

### 1d. Rinomina: `public.rename_expense_category(p_id uuid, p_name text) returns void`
`language plpgsql security definer set search_path = public`. Passi, nell'ordine:
1. `auth.uid()` nullo → `raise exception 'non autenticato'` (come `create_space`, `20261207010000_limiti_campi.sql:79-81`).
2. Legge la categoria `for update`. Se non esiste **o** chi chiama non è `created_by` né proprietario dello spazio (`is_space_owner(space_id)`) → `raise exception 'Categoria non trovata, o non puoi rinominarla: può farlo chi l''ha creata o chi possiede lo spazio.'` (stesso messaggio per i due casi: non si rivela se l'id esiste).
3. `v_nuovo := btrim(p_name)`; se è identico al nome attuale (`=`, sensibile alle maiuscole) → `return` senza scrivere nulla.
4. Se nello spazio esiste già un budget (`category_budgets`) con `category = v_nuovo` → `raise exception 'C''è già un budget sulla categoria «%»: rinominando le due categorie si unirebbero. Scegli un altro nome.', v_nuovo;` (senza questo controllo il vincolo `category_budgets_no_overlap` di `20261120000000_budget_periodo.sql:64-70` darebbe un errore tecnico).
5. `update public.expense_categories set name = v_nuovo where id = p_id;` — i vincoli di 1a e l'indice unico valgono anche qui (un nome già presente nello spazio, o più lungo di 40, fallisce con il loro errore e tutta la funzione si annulla).
6. Con il vecchio nome in `v_vecchio`, nello stesso spazio:
   - `update public.expenses set category = v_nuovo where space_id = v_space and category = v_vecchio and kind = 'expense';`
   - `update public.recurring_expenses set category = v_nuovo where space_id = v_space and category = v_vecchio and kind = 'expense';`
   - `update public.category_budgets set category = v_nuovo where space_id = v_space and category = v_vecchio;`
   Le entrate (`kind = 'income'`) non si toccano: le categorie personali sono solo di spesa. Verifica tu nelle migration il valore esatto di `kind` per le spese (`20261020000000_rate_entrate.sql`).
`revoke all on function public.rename_expense_category(uuid, text) from public, anon; grant execute ... to authenticated;` (forma di `20261207010000_limiti_campi.sql:100-101`).

### 1e. Il trigger dei budget lascia passare la rinomina
`public.handle_category_budget_update()` (`20261024000000_budget.sql:47-65`) rimette a forza `new.category := old.category`, quindi l'update del punto 1d.6 sui budget non avrebbe effetto. Nella migration nuova si ridefinisce (`create or replace`, il trigger esistente punta già a questa funzione e non va ricreato — stessa formula di `20261020000000_rate_entrate.sql:52-55`) **identica** all'originale tranne la riga della categoria, che diventa:
```
    -- La categoria la cambia solo rename_expense_category (security definer, gira come proprietario
    -- della tabella); dal client resta bloccata dal privilegio di colonna e, per ultima, da qui.
    if current_user in ('authenticated', 'anon') then
        new.category := old.category;
    end if;
```
Le altre righe (version, updated_at, created_by, space_id, created_at, starts_on) restano come sono. Controlla che nessuna migration successiva a `20261024000000_budget.sql` abbia già ridefinito la funzione (`grep -n handle_category_budget_update supabase/migrations/*.sql`): se sì, parti dall'ultima versione.

### 1f. Cosa NON si fa
Togliere una categoria (delete) non tocca spese, ricorrenti né budget: restano col loro testo, e il client le mostra come oggi mostra una categoria uscita dall'elenco. Nessun trigger di delete.

## 2. Lo script di verifica `supabase/verifica-categorie-personali.sql`
Forma, intestazione e tecnica come `supabase/verifica-budget-periodo.sql` (utenti finti in `auth.users` con id propri e diversi da quelli degli altri script, impersonati con `set local role authenticated` + `set local request.jwt.claims`, ogni errore atteso nella sua transazione, `\echo` con l'atteso per ogni sezione, senza accenti, in testa «QUESTO SCRIPT DEVE PRODURRE ESATTAMENTE N ERRORI» con l'elenco delle sezioni). Sezioni minime:
1. privilegi: `authenticated` ha INSERT su `name` e **non** UPDATE su `name`, `space_id`, `created_by`; `anon` senza SELECT sulla tabella; EXECUTE della rinomina: authenticated t, anon f.
2. preparazione: Alice (proprietaria) e Bruno (membro) in uno spazio condiviso, Carla fuori.
3. Bruno crea «Pranzo lavoro»; Alice e Bruno la vedono, Carla no (conteggi).
4. errori di forma (uno per transazione): nome vuoto, 41 caratteri, spazio in coda, virgola, doppione con maiuscole diverse («pranzo lavoro»), Carla che inserisce nello spazio di Alice (RLS), Bruno che inserisce con `created_by` di Alice.
5. tetto: con 50 categorie la 51a → ERRORE col messaggio del tetto (riempi con `generate_series` in una sola insert come Alice; la 51a in una transazione sua).
6. rinomina a cascata: prima crea come Bruno spese `kind='expense'` con categoria «Pranzo lavoro», una ricorrente, e come Alice un budget su «Pranzo lavoro»; una spesa di Carla nel suo spazio con la stessa categoria; poi Bruno rinomina in «Pranzi di lavoro» → atteso: categoria rinominata, le spese e la ricorrente dello spazio con il nome nuovo (anche quelle di Alice, se ne crei una come Alice), il budget col nome nuovo, la spesa di Carla nel suo spazio **invariata**, la `version` delle spese aumentata di 1.
7. rinomina rifiutata: Carla rinomina la categoria di Bruno → ERRORE; Bruno rinomina verso un nome con un budget esistente nello spazio → ERRORE col messaggio del budget; rinomina verso un nome già presente fra le categorie dello spazio → ERRORE (indice unico); rinomina con lo stesso nome → nessun errore, version delle spese invariata.
8. update diretto del client sul nome → ERRORE permission denied; update diretto di `category` su un budget da authenticated → permission denied (privilegio di colonna, come prima).
9. eliminazione: Alice (proprietaria) toglie la categoria creata da Bruno → riuscita; le spese e il budget restano col loro testo (conteggi invariati). Un membro non autore e non proprietario (aggiungi Dario allo spazio se serve) che prova a togliere → 0 righe cancellate, nessun errore (la RLS filtra la delete).
10. spazio eliminato → le categorie spariscono in cascata.

Lancio sul Supabase locale **senza reset**: prima `docker exec -i supabase_db_Eton psql -U postgres -d postgres -f - < <path assoluto della migration>` (deve passare due volte di fila: è idempotente), poi lo script di verifica con lo stesso comando. Lo script deve essere rieseguibile: in testa cancella gli utenti finti che crea (`delete from auth.users where id in (...)`, le cascate puliscono il resto) così una seconda esecuzione non aggiunge errori. Conta gli `ERROR:` con `grep -c` e confronta col numero dichiarato.

## 3. Lo script per la produzione `docs/sql/2026-12-14_categorie-personali_in_produzione-supabase.sql`
Prima riga: `-- Database: postgres del progetto Supabase di produzione · Dove: SQL Editor di Supabase (sito web)` (come `docs/sql/2026-12-14_chiave-assistente_in_produzione-supabase.sql:1`). Poi, in commento e in italiano semplice: cosa fa (tabella delle categorie personali, rinomina che porta con sé spese e budget, tetto di 50), che è la copia della migration `20261215000000_categorie_personali.sql`, che si incolla per intero e si lancia con Run, che è rieseguibile, e che va lanciato **prima** di pubblicare la versione dell'app che usa le categorie personali (l'app vecchia non legge la tabella nuova, quindi lanciarlo prima non rompe niente). Corpo: il testo della migration, identico, dentro `begin; … commit;` così una riga che fallisce non lascia metà schema.

## Budget di complessità
Nessun oggetto di database oltre a: 1 tabella, 2 indici, 1 funzione trigger nuova + 1 trigger, 1 funzione di rinomina, la ridefinizione di `handle_category_budget_update`, 3 policy. Commenti brevi, che dicono il perché, nello stile delle migration esistenti.

## Riporto
Formato del tuo agente (`FATTO / DEVIAZIONI / VERIFICA / NOTE`). In `VERIFICA` ricopia: le ultime righe dei due lanci della migration, il numero di `ERROR:` della verifica e quello atteso, e per ogni sezione l'esito che leggi nell'output (una riga per sezione).

verifica: per questo brief niente build né test .NET (nessun file C#); la verifica è lo script SQL sul locale come sopra. `dotnet build|test` in shell lo nega `hooks/build-via-synapse.ps1`, e non ti serve.
