# Brief A — database: passaggi ricorrenti fra carte

PROGETTO: nessun CLAUDE.md di progetto; convenzioni = commenti e forma di `supabase/migrations/20261218000000_carte.sql`
e `supabase/migrations/20261219000000_sezioni_carte.sql` (leggile entrambe per intero: idempotente, rieseguibile,
commenti in italiano che dicono il perché, `drop … if exists` prima di ogni `add constraint` / `create trigger` /
`create policy`, funzioni trigger NON security definer con `set search_path = public` e
`revoke all on function … from public, anon, authenticated`, blocco `do $$` di verifica finale come in coda a
`20261218000000_carte.sql` righe 308-348). Per regola + generazione con vincolo unico il modello è
`supabase/migrations/20260922000000_ricorrenti.sql` (righe 63-100: provenienza, vincolo unico, perché).

## Obiettivo
Un «passaggio ricorrente» è una regola che sposta soldi da una carta a un'altra (o a una sua sezione) a ogni periodo.
Il client genera righe di `card_transfers` legate alla regola; il database impedisce di generare due volte lo stesso
periodo. Due modi d'importo: `fisso` (amount = la cifra) e `rabbocco` (amount = la cifra fino a cui riempire la carta
di arrivo: l'importo vero lo calcola il client). Due cadenze: `mensile` (day_of_month 1..31) e `settimanale`
(weekday 1..7, ISO: 1 = lunedì).

## File (solo questi)
1. NUOVO `supabase/migrations/20261219100000_passaggi_ricorrenti.sql`
2. NUOVO `docs/sql/2026-12-19_passaggi-ricorrenti_in_produzione-supabase.sql` — prima riga
   `-- database: produzione (Supabase), da incollare nel SQL Editor di Supabase; da lanciare dopo 2026-12-19_sezioni-carte`
   seconda riga `-- copia di supabase/migrations/20261219100000_passaggi_ricorrenti.sql del 2026-12-19`, poi il
   contenuto IDENTICO della migration (stessa forma di `docs/sql/2026-12-19_sezioni-carte_in_produzione-supabase.sql`).
3. NUOVO `handoff/24-passaggi-ricorrenti/verifica-passaggi.sql` — prova dei rifiuti (sotto).

NON TOCCARE: ogni migration esistente, ogni file C#/razor, `handoff/PIANO.md`, `handoff/CODA.md`, `docs/sql/2026-12-14_*`.

## Contratto (lo usa l'altro brief: nomi e tipi esatti, non cambiarli)
Tabella `public.card_transfer_rules`:
- `id uuid primary key default gen_random_uuid()`
- `space_id uuid not null references public.spaces (id) on delete cascade`
- `created_by uuid null default auth.uid() references auth.users (id) on delete set null` (come cards.created_by)
- `from_card_id uuid not null references public.cards (id) on delete cascade`
- `to_card_id uuid not null references public.cards (id) on delete cascade`
- `mode text not null` check in (`'fisso'`, `'rabbocco'`) — vincolo `card_transfer_rules_mode_valori`
- `amount numeric(12,2) not null check (amount > 0)`
- `cadence text not null` check in (`'mensile'`, `'settimanale'`) — `card_transfer_rules_cadence_valori`
- `day_of_month smallint null check (day_of_month between 1 and 31)`
- `weekday smallint null check (weekday between 1 and 7)`
- vincolo `card_transfer_rules_giorno_coerente`: `((cadence = 'mensile') = (day_of_month is not null)) and ((cadence = 'settimanale') = (weekday is not null))`
- `starts_on date not null default current_date check (starts_on between '2000-01-01' and '2999-12-31')`
- `note text null`, vincolo `card_transfer_rules_note_lunghezza` check `(note is null or length(note) <= 150)` (il client
  ci antepone «Automatico · », e card_transfers.note arriva a 200)
- `materialized_through date null` — l'inizio dell'ultimo periodo già generato (primo del mese per mensile, il lunedì
  della settimana per settimanale)
- `version integer not null default 1`, `created_at timestamptz not null default now()`, `updated_at timestamptz not null default now()`
- vincolo `card_transfer_rules_carte_diverse` check `(from_card_id <> to_card_id)`
- indici: `(space_id)`, `(from_card_id)`, `(to_card_id)`

Colonne nuove su `public.card_transfers`:
- `rule_id uuid null` con FK `card_transfers_rule_id_fkey` → `card_transfer_rules (id) on delete set null` (scritta come
  `expenses_card_id_fkey` in carte.sql righe 192-196: add column senza references, poi drop/add constraint). Set null e
  non no action: una regola si elimina, e i trasferimenti già fatti restano come trasferimenti normali.
- `rule_period date null`
- vincolo unico `card_transfers_rule_period_uq unique (rule_id, rule_period)` (il client scrive con
  `on conflict (rule_id, rule_period) do nothing`: il target deve coincidere esattamente)
- vincolo `card_transfers_rule_con_periodo` check `(rule_id is null or rule_period is not null)` (NON la coppia
  simmetrica di ricorrenti: il set null toglie solo rule_id)
- indice parziale su `(rule_id) where rule_id is not null`

## Regole
1. Trigger `card_transfer_rules_carte_valide` before insert or update of from_card_id, to_card_id → funzione
   `public.check_card_transfer_rule()` (non security definer, come check_card_transfer di carte.sql righe 159-187).
   Rifiuti con `errcode = '23503'` e frase italiana:
   - partenza: deve esistere nello stesso spazio e non archiviata; altrimenti
     'La carta di partenza non c''è più, è archiviata o non è di questo spazio: scegline un''altra.'
   - arrivo: stesso spazio, non archiviata; altrimenti
     'La carta di arrivo non c''è più, è archiviata o non è di questo spazio: scegline un''altra.'
   - arrivo con `fund_id is not null`:
     'Questa carta è alimentata da un fondo: un passaggio automatico non può andarci.'
   - partenza che è una sezione (`parent_id is not null`) e arrivo diverso dalla sua madre:
     'Da una sezione i soldi tornano solo alla carta che la contiene.'
2. Trigger `card_transfer_rules_before_update` → `public.handle_card_transfer_rule_update()`: copia di
   `handle_recurring_expense_update` (ricorrenti.sql 108-127): version+1, updated_at = now(), e rimette a old
   space_id, created_at, from_card_id, to_card_id. created_by NON si rimette a old (FK set null: stesso motivo scritto
   in handle_card_update, carte.sql righe 68-70).
3. La policy di insert di `card_transfers` si ricrea (drop/create `card_transfers_insert`):
   `is_space_member(space_id) and created_by = auth.uid() and (rule_id is null or exists (select 1 from
   public.card_transfer_rules r where r.id = card_transfers.rule_id and r.space_id = card_transfers.space_id and
   r.from_card_id = card_transfers.from_card_id and r.to_card_id = card_transfers.to_card_id))`. Commento: chiunque
   dello spazio genera (le carte le muove ogni membro, decisione del 18 dicembre), ma solo un trasferimento che
   corrisponde alla regola.
4. RLS su card_transfer_rules: select = membro; insert = membro e `created_by = auth.uid()`; update = membro (using e
   with check), come cards_update; delete = membro e (created_by = auth.uid() o proprietario dello spazio), come
   card_transfers_delete.
5. Privilegi: `revoke all on public.card_transfer_rules from anon, authenticated;`
   `grant select, delete on public.card_transfer_rules to authenticated;`
   `grant insert (id, space_id, created_by, from_card_id, to_card_id, mode, amount, cadence, day_of_month, weekday, starts_on, note) on public.card_transfer_rules to authenticated;`
   `grant update (mode, amount, cadence, day_of_month, weekday, starts_on, note, materialized_through) on public.card_transfer_rules to authenticated;`
   `grant all on public.card_transfer_rules to service_role;`
   `grant insert (rule_id, rule_period) on public.card_transfers to authenticated;` (nessun update: un trasferimento non si modifica)
   Ogni grant su UNA riga sola o comunque terminato da `;`: un test C# (`Eton.Tests/PrivilegiInsertTests.cs`) li legge
   con una regex `grant|revoke … on public.x to|from ruoli` — non usare altre forme.
6. Blocco `do $$` finale: come carte.sql 312-347 (funzioni di public eseguibili da anon → eccezione; anon con privilegi
   su public.card_transfer_rules → eccezione; le due funzioni trigger nuove eseguibili da authenticated → eccezione).

## Verifica (file 3)
Forma di `handoff/23-sezioni-carte/verifica-sezioni.sql` (leggilo per intero e rispecchialo: intestazione senza
accenti, `begin;` … `rollback;`, tabella temp `esiti`, un blocco `do $$` per prova, «ok» solo col messaggio atteso,
select finale degli esiti). Uuid di prova diversi da quelli dell'unità 23 (per esempio prefisso `...0024...`).
Prove, almeno:
- accettata: regola mensile fissa da carta a carta; regola settimanale da carta a una sua sezione; regola da sezione alla sua madre
- rifiutate: arrivo archiviato; partenza archiviata; arrivo carta-fondo; arrivo in un altro spazio; partenza sezione verso
  una carta che non è la madre; from = to; mensile senza day_of_month; settimanale con day_of_month; weekday 8;
  mode 'altro'; amount 0; note di 151 caratteri
- update: cambiare from_card_id con un update non lo cambia (resta il vecchio); version sale di 1
- card_transfers: un trasferimento con rule_id e rule_period accettato; lo stesso (rule_id, rule_period) una seconda
  volta con `on conflict (rule_id, rule_period) do nothing` non aggiunge righe (conta 1); rule_id senza rule_period rifiutato;
  eliminare la regola lascia il trasferimento con rule_id null
- col ruolo dell'utente (`set local role authenticated` + `set local request.jwt.claims` con `sub` dell'utente di prova,
  come fa la verifica dell'unità 23 se lo fa — altrimenti `select set_config('request.jwt.claims', json_build_object('sub', '<uuid>', 'role', 'authenticated')::text, true)`):
  regola accettata nel proprio spazio; regola in uno spazio non suo rifiutata (RLS); un trasferimento con rule_id ma
  from_card_id diverso da quello della regola rifiutato dalla policy; un trasferimento con rule_id di una regola
  esistente e carte giuste accettato; `update … set version = 99` rifiutato (privilegio); `update … set materialized_through` accettato.
Tutte le righe devono uscire «ok».

## Come provare
Docker e il contenitore `supabase_db_Eton` sono avviati dalla sessione (se `docker ps` non lo mostra ancora, aspetta
e riprova; non avviare né fermare Docker tu). Comandi (path assoluti, tool Bash):
`docker exec -i supabase_db_Eton psql -U postgres -d postgres -v ON_ERROR_STOP=1 -f - < G:/Sviluppo/Eton/supabase/migrations/20261219100000_passaggi_ricorrenti.sql`
(due volte di fila: deve finire con `DO` entrambe) e
`docker exec -i supabase_db_Eton psql -U postgres -d postgres -v ON_ERROR_STOP=1 -f - < G:/Sviluppo/Eton/handoff/24-passaggi-ricorrenti/verifica-passaggi.sql`
(tutte «ok»). Se la migration 20261219000000_sezioni_carte non è applicata al locale, applicala prima allo stesso modo
(è idempotente). Nessun `supabase db reset`, nessun altro database. Non compilare il progetto .NET.

Budget: nessuna astrazione oltre a quanto elencato; due funzioni trigger nuove, una policy ricreata.
Verifica: niente C# in questo brief; la verifica è la coppia di comandi psql sopra, e in VERIFICA ricopi l'ultima riga
di ciascuno e il numero di righe «ok».
