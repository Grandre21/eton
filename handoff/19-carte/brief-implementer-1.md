# Brief 1 — migration delle carte (solo SQL)

Worktree: `G:\Sviluppo\Eton\.unita\19-carte` (tutti i path sono relativi a questa radice; nei comandi Bash path assoluti).
PROGETTO: nessun CLAUDE.md di progetto; le convenzioni sono quelle delle migration citate qui sotto (commenti in italiano, idempotenza, `drop ... if exists` prima di ogni `create`).

## File da creare (solo questi due)
1. `supabase/migrations/20261218000000_carte.sql`
2. `handoff/19-carte/verifica-carte.sql` (controlli in sola lettura da lanciare dopo la migration, in locale)

## NON TOCCARE
Le migration esistenti, `supabase/verifica-fondi.sql`, qualunque file `.cs`/`.razor`/`.css`. Nessun database: non applicare la migration, non lanciare `supabase`, non usare `db_*` (Docker è spento). Non compilare.

## Pattern da rispecchiare (leggili prima di scrivere)
- Intestazione, idempotenza, trigger di validazione non SECURITY DEFINER, revoke della funzione trigger:
  `supabase/migrations/20261216100000_fondi.sql:1-84` (in particolare `check_expense_fund`, righe 61-84).
- Tabella con `created_by`, trigger di versione, RLS, grant di colonna: `supabase/migrations/20261024000000_budget.sql:10-108`.
- Policy di scrittura che pretendono l'appartenenza nella parte `using` E nella `with check`:
  `supabase/migrations/20261207000000_inviti_sicuri.sql:209-215` (forma testuale esatta: `public.is_space_member(space_id)`).
- Funzioni chiuse ad anon e la guardia finale: `supabase/migrations/20261217000000_revoca_anon.sql:202-256`.

## Vincoli imposti dai test che leggono le migration (non rompere)
- `Eton.Tests/PrivilegiInsertTests.cs:20-24,66-131`: ogni statement `grant`/`revoke` su tabella deve avere la forma
  `grant <privilegi> on public.<tabella> to <ruoli>` / `revoke ... from ...`, un'istruzione per `;`, ruoli solo fra
  `authenticated, anon, service_role, public`; sulle funzioni la forma `revoke all on function public.f() from ...`.
  Il parser toglie tutto ciò che segue `--` su ogni riga: niente `--` dentro stringhe.
- `Eton.Tests/PolicyScritturaTests.cs:39`: le policy si scrivono `create policy <nome> on public.<tabella> for update|delete ...`.

## Contenuto della migration (nomi FISSATI: il C# del brief 2 li usa identici)

### Tabella `public.cards`
| colonna | tipo e vincoli |
|---|---|
| `id` | `uuid primary key default gen_random_uuid()` (in pratica lo genera il client) |
| `space_id` | `uuid not null references public.spaces (id) on delete cascade` |
| `created_by` | `uuid null default auth.uid() references auth.users (id) on delete set null` — chi l'ha creata; set null perché una carta di uno spazio condiviso non sparisca con l'account di chi l'ha creata (commentarlo) |
| `name` | `text not null check (length(btrim(name)) between 1 and 40)` |
| `opening_balance` | `numeric(12,2) not null default 0` (può essere negativo) |
| `opening_balance_on` | `date not null default current_date check (opening_balance_on between '2000-01-01' and '2999-12-31')` |
| `is_primary` | `boolean not null default false` |
| `archived` | `boolean not null default false` |
| `fund_id` | `uuid null references public.recurring_expenses (id) on delete set null` — la ricorrente-fondo che la alimenta |
| `version` | `integer not null default 1` |
| `created_at`, `updated_at` | `timestamptz not null default now()` |

Vincoli con nome:
- `cards_principale_non_archiviata check (not (is_primary and archived))`
- `cards_fondo_senza_saldo_iniziale check (fund_id is null or opening_balance = 0)` — il saldo di una carta-fondo è quello del fondo.
Indici: `cards_space_idx (space_id)`; `cards_principale_uq` unique su `(space_id) where is_primary`; `cards_fondo_uq` unique su `(fund_id) where fund_id is not null`.
Commento in testa alla tabella: nessun campo per numeri di carta, IBAN o scadenze, di proposito.

Trigger `cards_before_update` (before update, for each row) → `public.handle_card_update()`, non SECURITY DEFINER, come
`handle_category_budget_update` (budget.sql:48-69): `version + 1`, `updated_at = now()`, rimette a `old` `created_by`,
`space_id`, `created_at`, `opening_balance`, `opening_balance_on`, `fund_id`; e **se `new.archived` allora `new.is_primary := false`**
(archiviare toglie la principale in un passo solo, e il check sopra resta vero).

Trigger `cards_fondo_valido` (before insert or update of fund_id) → `public.check_card_fund()`, non SECURITY DEFINER,
sul modello di `check_expense_fund`: se `new.fund_id` non è null e (INSERT o cambiato) → deve esistere
`recurring_expenses r` con `r.id = new.fund_id and r.space_id = new.space_id and r.is_fund`, altrimenti
`raise exception '<frase in italiano>' using errcode = '23503'`.

### Tabella `public.card_transfers`
| colonna | tipo e vincoli |
|---|---|
| `id` | `uuid primary key default gen_random_uuid()` |
| `space_id` | `uuid not null references public.spaces (id) on delete cascade` |
| `from_card_id` | `uuid null references public.cards (id) on delete cascade` (null = soldi che entrano da fuori) |
| `to_card_id` | `uuid not null references public.cards (id) on delete cascade` |
| `amount` | `numeric(12,2) not null check (amount > 0)` |
| `transferred_on` | `date not null default current_date check (transferred_on between '2000-01-01' and '2999-12-31')` |
| `note` | `text null check (note is null or length(note) <= 200)` |
| `created_by` | `uuid null default auth.uid() references auth.users (id) on delete set null` — chi l'ha fatto |
| `created_at` | `timestamptz not null default now()` |
Vincolo `card_transfers_carte_diverse check (from_card_id is distinct from to_card_id)`.
Indici: `card_transfers_space_idx (space_id, transferred_on desc)`, `card_transfers_to_idx (to_card_id)`,
`card_transfers_from_idx (from_card_id) where from_card_id is not null`.
Un trasferimento non si modifica: si annulla cancellandolo (niente version, niente trigger di update).
Commento: i trasferimenti non sono spese e non contano mai nel mese.

Trigger `card_transfers_carte_valide` (before insert) → `public.check_card_transfer()`, non SECURITY DEFINER: la carta
di arrivo e, se c'è, quella di partenza devono essere righe di `cards` con lo stesso `space_id` del trasferimento e
`not archived`; altrimenti eccezione con frase italiana, errcode `23503`.

### Colonna `public.expenses.card_id`
- `alter table public.expenses add column if not exists card_id uuid;` poi FK ricreata come in fondi.sql:35-39:
  `expenses_card_id_fkey foreign key (card_id) references public.cards (id) on delete set null`.
- Indice `expenses_card_idx on public.expenses (card_id) where card_id is not null`.
- `expenses_carta_o_fondo check (card_id is null or fund_id is null)` — o fund_id o carta, mai entrambi.
- `expenses_carta_solo_spese check (card_id is null or kind = 'expense')` — un'entrata non si paga con una carta
  (un'occorrenza di una ricorrente SÌ: un abbonamento pagato con la carta, o la ricarica del fondo pagata dalla principale).
- Trigger `expenses_carta_valida` (before insert or update of card_id) → `public.check_expense_card()`, non SECURITY
  DEFINER, solo quando `new.card_id` non è null e (INSERT o cambiato): la carta deve essere dello stesso spazio della
  spesa, `not archived`, e `fund_id is null` (una carta-fondo si usa col fondo, `expenses.fund_id`: con la carta la
  spesa conterebbe due volte, una con la ricarica e una da sé — commentarlo). Errcode `23503`, frase italiana.
- Nel trigger `check_card_fund` aggiungi: collegare un fondo a una carta che ha già spese con `card_id` = quella carta
  è rifiutato (stesso motivo del doppio conteggio).

### RLS
`alter table ... enable row level security` su entrambe.
- `cards`: select `using (public.is_space_member(space_id))`; insert `with check (public.is_space_member(space_id) and created_by = auth.uid())`;
  update `using (public.is_space_member(space_id)) with check (public.is_space_member(space_id))` — una carta dello
  spazio la gestisce ogni membro (commentarlo: decisione del 18 dicembre «ogni persona la muove»). Nessuna policy di delete.
- `card_transfers`: select membro; insert `with check (public.is_space_member(space_id) and created_by = auth.uid())`;
  delete `using (public.is_space_member(space_id) and (created_by = auth.uid() or public.is_space_owner(space_id)))`, come le spese.
  Nessuna policy di update.

### Privilegi (forma esatta, uno statement per riga logica)
```
revoke all on public.cards from anon, authenticated;
grant select on public.cards to authenticated;
grant insert (id, space_id, created_by, name, opening_balance, opening_balance_on, fund_id) on public.cards to authenticated;
grant update (name, is_primary, archived) on public.cards to authenticated;
grant all on public.cards to service_role;
revoke all on public.card_transfers from anon, authenticated;
grant select, delete on public.card_transfers to authenticated;
grant insert (id, space_id, from_card_id, to_card_id, amount, transferred_on, note, created_by) on public.card_transfers to authenticated;
grant all on public.card_transfers to service_role;
grant insert (card_id) on public.expenses to authenticated;
grant update (card_id) on public.expenses to authenticated;
```
Nessun `delete` su `cards` (si archivia). Funzioni: per ognuna delle quattro nuove
`revoke all on function public.<nome>() from public, anon, authenticated;`.

### Verifica in fondo alla migration (condizioni del 17 dicembre)
Un blocco `do $$ ... $$;` finale che annulla la migration con `raise exception` se:
(a) una funzione di `public` non di estensione è eseguibile da `anon` e non è `assistant_add_expense` — copia la guardia di
`20261217000000_revoca_anon.sql:240-256`; (b) `anon` ha un privilegio qualunque su `public.cards` o
`public.card_transfers` (`has_table_privilege('anon', 'public.cards', 'SELECT,INSERT,UPDATE,DELETE')` e idem per l'altra);
(c) una delle quattro funzioni nuove è eseguibile da `authenticated`.

Nessuna riga di dati inserita o riscritta; nessun `update`/`delete` sui dati.

## `handoff/19-carte/verifica-carte.sql`
Prima riga di commento: `-- database: Supabase locale (postgres, porta 54322 o quella configurata) — da lanciare dopo la migration 20261218000000_carte.sql`.
Solo `select` di catalogo, ognuna che restituisce una riga `controllo | esito (ok/KO)`: RLS attiva sulle due tabelle; le
policy attese esistono; `anon` senza privilegi sulle due tabelle; le quattro funzioni non eseguibili da anon né da
authenticated; i vincoli con nome esistono; nessuna colonna di `cards`/`card_transfers` il cui nome contiene
`number`, `iban`, `expir`, `cvv`, `pan`, `numero`, `scadenza`. Nessuna scrittura.

## Budget di complessità
Due tabelle, una colonna, quattro funzioni trigger, nessuna funzione chiamabile dal client, nessuna vista. Commenti
brevi che spiegano il perché, nello stile delle migration citate.

## Riporto
`FATTO / DEVIAZIONI / VERIFICA / NOTE`. VERIFICA: rileggi la migration e confermala contro i due test citati (regex);
nessun database, nessuna build.
