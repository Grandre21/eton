# Brief implementer 1 — accesso per un assistente esterno (solo database)

Worktree: `G:\Sviluppo\Eton\.unita\11-accesso-assistente` (tutti i path qui sotto sono relativi a questa cartella).
PROGETTO: nessun CLAUDE.md di progetto; convenzioni = le migration esistenti in `supabase/migrations/` e gli script `supabase/verifica-*.sql`.

## Scopo
Un assistente esterno (Muse) deve poter creare spese in UN solo spazio di Eton, con una chiave generata da Eton,
chiamando una sola funzione Postgres esposta al ruolo `anon` (PostgREST `/rest/v1/rpc/...`). È la prima eccezione
alla regola «anon non può nulla» (`supabase/migrations/20260811000000_initial_schema.sql:292-297`): il danno massimo
deve essere limitato e provato da uno script.

## File da creare (tre, nessun altro)
1. `supabase/migrations/20261214000000_accesso_assistente.sql` — migration nuova.
2. `supabase/verifica-accesso-assistente.sql` — script di verifica.
3. `docs/sql/2026-12-14_chiave-assistente_in_produzione-supabase.sql` — script di creazione della chiave per il SQL Editor.

NON TOCCARE: le migration esistenti, ogni file C#/razor, `handoff/PIANO.md`, `handoff/CODA.md`, altri file.
Nessuna rete esterna, nessuna dipendenza nuova.

## Pattern da rispecchiare (letti, con riga)
- Testata, commenti in italiano che spiegano il perché, idempotenza (`create table if not exists`, `drop policy if exists`,
  `create or replace function`): `supabase/migrations/20260824000000_spese.sql:1-9`, `:11-44`.
- Funzioni `security definer` con `search_path` fissato: `initial_schema.sql:138-158` (create_space). Qui usa
  `set search_path = pg_catalog, public, pg_temp` e chiama pgcrypto qualificata: `extensions.digest(...)`,
  `extensions.gen_random_bytes(...)` (pgcrypto sta nello schema `extensions`: `initial_schema.sql:11-12`).
- Blocco privilegi finale con `revoke all ... from anon, authenticated` prima dei grant minimi:
  `spese.sql:117-155`, `inviti_sicuri.sql:328-349`. Supabase concede per default EXECUTE ad anon/authenticated sulle
  funzioni nuove e può concedere privilegi sulle tabelle nuove: le revoche vanno scritte esplicitamente.
- Lock per contare senza gare: `limiti_campi.sql:96-101` (`perform 1 ... for update` poi `count(*)`).
- `delete_my_account` (cascata da auth.users): `inviti_sicuri.sql:295-325`.
- Script di verifica: stile ESATTO di `supabase/verifica-rls-spese.sql` (testata con numero di errori attesi, `\set ON_ERROR_STOP off`,
  utenti finti in `auth.users`, impersonazione con `set local role` + `set local request.jwt.claims`, `\echo` con
  l'atteso per ogni sezione, riepilogo finale, SENZA accenti).
- Script per il SQL Editor: intestazione come `storico/docs/sql/2026-12-07_foto-profilo-google_in_produzione-supabase.sql:1-25`
  (prima riga = database e connessione; guardia `do $$ ... raise exception` se manca la migration).

## 1. Migration `20261214000000_accesso_assistente.sql`

### Tabella `public.assistant_keys`
- `id uuid primary key default gen_random_uuid()`
- `user_id uuid not null references auth.users (id) on delete cascade` — il titolare, che diventa `paid_by`
- `space_id uuid not null references public.spaces (id) on delete cascade`
- FK composita `(space_id, user_id) references public.space_members (space_id, user_id) on delete cascade`
  (esiste `unique (space_id, user_id)`: `initial_schema.sql:44`): un membro rimosso perde la chiave.
- `key_hash bytea not null unique check (octet_length(key_hash) = 32)` — sha256 del segreto; il segreto non si salva mai.
- `label text not null default 'Assistente' check (length(btrim(label)) between 1 and 60 and length(label) <= 60)`
- `created_at timestamptz not null default now()`
- `expires_at timestamptz not null default now() + interval '90 days'`, con `check (expires_at > created_at and expires_at <= created_at + interval '90 days')`
- `revoked_at timestamptz` (null = attiva)
- RLS abilitata, NESSUNA policy; `revoke all ... from anon, authenticated`; `grant all ... to service_role`.

### Tabella `public.assistant_calls` (registro delle scritture accettate)
- `id uuid primary key default gen_random_uuid()`
- `key_id uuid not null references public.assistant_keys (id) on delete cascade`
- `request_id text not null check (length(request_id) between 1 and 100)` — id che l'assistente manda per ogni voce
- `expense_id uuid references public.expenses (id) on delete set null` — la spesa creata; null se poi cancellata
- `created_at timestamptz not null default now()`
- `unique (key_id, request_id)` — i doppioni si decidono qui, non sulla spesa
- indice `(key_id, created_at)` per il tetto giornaliero
- RLS abilitata, nessuna policy; revoche ad anon/authenticated; `grant all to service_role`.
Commento: le voci dell'assistente si riconoscono da qui (nessuna colonna nuova su `expenses`, scelta del capo).

### Funzione `public.assistant_add_expense`
Firma esatta:
```
assistant_add_expense(p_key text, p_request_id text, p_amount numeric, p_description text,
                      p_category text, p_spent_on date default null)
returns jsonb language plpgsql security definer volatile
set search_path = pg_catalog, public, pg_temp
```
Passi, in quest'ordine:
1. Chiave: se `p_key` è null o `length(p_key) > 200` → risposta di chiave non valida. Altrimenti
   `select ... from assistant_keys k where k.key_hash = extensions.digest(p_key, 'sha256') for update` (il lock
   mette in fila le chiamate concorrenti della stessa chiave: serve a tetto e doppioni).
   Non trovata, `revoked_at is not null`, `expires_at <= now()`, oppure il titolare non è più in `space_members`
   per quello spazio (`not exists (select 1 from space_members where space_id = k.space_id and user_id = k.user_id)`)
   → **la stessa identica risposta**: `raise exception 'chiave non valida' using errcode = '28000';` — un solo punto
   del codice che la solleva (una costante o una sola `raise` raggiunta da tutti i casi), mai dettagli su quale caso.
2. `p_request_id`: null, vuoto dopo btrim o > 100 caratteri → `raise exception 'request_id mancante o troppo lungo' using errcode = '22023'`.
3. Doppione: se esiste `assistant_calls` con `(key_id, request_id)` → `return jsonb_build_object('esito','gia_registrata','spesa', <expense_id, anche null>)`
   SENZA creare nulla e SENZA toccare la spesa esistente. Il doppione si controlla PRIMA di tetto e importo.
4. Importo: null, `<= 0`, `> 500`, oppure con più di 2 decimali (`p_amount <> round(p_amount, 2)`) →
   `raise exception 'importo non valido: deve essere fra 0,01 e 500 euro, con al massimo due decimali' using errcode = '22023'`.
   Il 500 è una costante dichiarata in testa alla funzione con un commento «valore scelto dal capo il 2026-12-14, da ratificare».
5. Data: `v_oggi := (now() at time zone 'Europe/Rome')::date`; `v_data := coalesce(p_spent_on, v_oggi)`; se
   `v_data > v_oggi + 1` oppure `v_data < v_oggi - 31` → `raise exception 'data non valida: al più 31 giorni fa e non nel futuro' using errcode = '22023'`.
6. Tetto: conta le righe di `assistant_calls` della chiave con
   `(created_at at time zone 'Europe/Rome')::date = v_oggi`; se `>= 30` → `raise exception 'tetto giornaliero raggiunto: al massimo 30 spese al giorno per chiave' using errcode = '54000'`.
   Costante in testa, stesso commento «da ratificare».
7. Inserimento: `insert into expenses (space_id, paid_by, amount, description, category, spent_on, kind)
   values (k.space_id, k.user_id, p_amount, p_description, p_category, v_data, 'expense') returning id`.
   Spazio, pagante e tipo vengono dalla chiave/costanti: la funzione NON ha parametri per spazio, pagante o tipo.
   description e category passano così come sono: i check esistenti di `expenses` (btrim 1..200, length ≤200;
   category btrim 1..40, length ≤40) li rifiutano con la loro violazione di vincolo; null → not null violation.
8. Registro: `insert into assistant_calls (key_id, request_id, expense_id) values (...)`.
9. `return jsonb_build_object('esito','creata','spesa', <id>)`.
Mai includere il valore di `p_key` in un messaggio d'errore o di log.

Privilegi della funzione:
```
revoke all on function public.assistant_add_expense(text, text, numeric, text, text, date) from public, anon, authenticated;
grant execute on function public.assistant_add_expense(text, text, numeric, text, text, date) to anon;
```
Commento lungo come quelli esistenti: perché anon e solo anon (l'assistente ha solo la chiave pubblica + la sua
chiave), perché authenticated no, che è la prima eccezione alla regola di `initial_schema.sql` e quali vincoli la limitano.
Nessuna altra funzione nuova (niente helper): tutto dentro questa.

## 2. `supabase/verifica-accesso-assistente.sql`
Esecuzione: `docker exec -i supabase_db_Eton psql -U postgres -d postgres -f - < supabase/verifica-accesso-assistente.sql`
dopo `supabase db reset`. In testa il numero ESATTO di errori attesi (contali a fine scrittura dall'output reale) e
l'elenco delle sezioni che li producono.

**I segreti non compaiono mai nell'output**: generali in variabili psql con `\gset` (es.
`select 'eton_ak_' || encode(extensions.gen_random_bytes(32), 'hex') as k_alice \gset`, che non stampa), inserisci
in `assistant_keys` solo `extensions.digest(:'k_alice', 'sha256')`, e non fare mai `select :'k_alice'`. Per
riusarli dentro un `do $$ ... $$` passali con `select set_config('verifica.k_x', :'k_x', false) \gset` assegnando
l'output a una variabile inutile (es. `as _ignora \gset`) così non si stampa.

Utenti: Alice `1111…`, Bruno `2222…`, Carla `3333…` (stesso insert di `verifica-rls-spese.sql:60-62`).
Le chiamate dell'assistente si fanno con `begin; set local role anon; select public.assistant_add_expense(...); commit;`
(senza jwt claims). Le azioni di Alice come in `verifica-rls-spese.sql`.

Sezioni minime (ognuna con `\echo` dell'atteso):
1. Privilegi: `has_function_privilege('anon', 'public.assistant_add_expense(text,text,numeric,text,text,date)', 'EXECUTE')` = t,
   stessa per `authenticated` = f e per `public`? (usa il ruolo `public` non è un ruolo: salta); `has_table_privilege('anon', …)` su
   `assistant_keys`, `assistant_calls`, `expenses` per SELECT/INSERT/UPDATE/DELETE = tutti f; idem `authenticated` sulle due tabelle nuove = f.
   Più l'elenco di TUTTE le funzioni dello schema public che anon può eseguire
   (`select p.oid::regprocedure from pg_proc p join pg_namespace n on n.oid = p.pronamespace where n.nspname = 'public' and has_function_privilege('anon', p.oid, 'EXECUTE') order by 1`)
   con l'atteso scritto nell'echo: le cinque booleane già note (`is_space_member`, `is_space_owner`,
   `is_space_owner_of`, `shares_space_with`, `space_is_personal`), eventuali altre già esistenti che vedrai
   nell'output reale (riportale nell'atteso e segnalale nel tuo VERIFICA), e `assistant_add_expense`.
2. Setup: tre utenti; Alice crea uno spazio condiviso e Bruno ci entra (come `verifica-rls-spese.sql:64-82`).
   Chiavi: `k_alice` (Alice, spazio Personale di Alice), `k_scaduta` (Alice personale, created_at e expires_at nel passato
   rispettando il check), `k_revocata` (Alice personale, revoked_at = now()), `k_bruno` (Bruno, spazio condiviso di Alice),
   `k_carla` (Carla, suo Personale), `k_condivisa_alice` (Alice, spazio condiviso), `k_sbagliata` (mai inserita).
3. Chiamata valida con `k_alice`, request `r1`, 12.50 → `creata`; verifica (da postgres) che la spesa sia nel Personale di
   Alice, `paid_by` = Alice, `kind` = expense, e che ci sia la riga di registro.
4. Stessa risposta: un unico `do $$` eseguito come anon che chiama la funzione con `k_sbagliata`, `k_scaduta`,
   `k_revocata`, una stringa di 500 caratteri, e null, cattura `sqlstate` e `sqlerrm` di ciascuna e stampa con
   `raise notice` il numero di coppie distinte (atteso: 1) e la coppia (atteso: 28000 chiave non valida).
5. Importo: 500.01 → ERRORE; 0 → ERRORE; -3 → ERRORE; 1.005 → ERRORE; 500.00 → creata.
6. Vincoli dei dati: description '   ' → ERRORE; description di 201 caratteri → ERRORE; category di 41 → ERRORE;
   category null → ERRORE; request_id null → ERRORE; request_id di 101 caratteri → ERRORE; data domani+2 → ERRORE;
   data 32 giorni fa → ERRORE; data 31 giorni fa → creata.
7. Doppione dopo cancellazione: Alice (authenticated) cancella la spesa di `r1`; l'assistente rimanda `r1` →
   `gia_registrata` con spesa null, e il numero di spese di Alice non cambia.
8. Doppione dopo correzione: crea `r2` (10.00); Alice corregge l'importo a 11.00; l'assistente rimanda `r2` con 99.00 →
   `gia_registrata`; la spesa resta 11.00, una sola riga.
9. Tetto: porta la chiave a 30 registrazioni nel giorno (es. `select count(public.assistant_add_expense(:'k_alice', 't' || g, 1.00, 'Tetto', 'Altro', null)) from generate_series(1, N) g` come anon, con N calcolato perché il totale del giorno arrivi a 30 — conta prima quante ce ne sono); la 31a → ERRORE tetto; un doppione di una request già registrata al tetto → `gia_registrata` (non errore).
10. anon non legge `assistant_keys` direttamente → ERRORE permission denied; anon non inserisce in `expenses` → ERRORE.
    authenticated (Alice) non esegue la funzione → ERRORE permission denied for function.
11. Membro rimosso: `k_bruno` crea una spesa nel condiviso (creata, paid_by Bruno); Alice rimuove Bruno dallo spazio
    (`delete from space_members` come Alice); conteggio chiavi di Bruno = 0 (cascata); `k_bruno` → ERRORE chiave non valida.
12. Spazio eliminato: Alice elimina lo spazio condiviso; la riga di `k_condivisa_alice` e il suo registro spariscono (conteggi 0).
13. Account eliminato: `k_carla` crea una spesa; Carla chiama `delete_my_account()`; chiavi e registro di Carla = 0;
    `k_carla` → ERRORE chiave non valida.
14. Riepilogo finale con l'atteso per ogni sezione, come in `verifica-rls-spese.sql:271-290`.

## 3. `docs/sql/2026-12-14_chiave-assistente_in_produzione-supabase.sql`
Prima riga: `-- Database: postgres del progetto Supabase di produzione · Dove: SQL Editor di Supabase (sito web)`.
Seconda: `-- NON LANCIARE ORA: serve prima la migration 20261214000000_accesso_assistente.sql, che l'utente lancerà solo quando l'assistente saprà filtrare le notifiche.`
Poi, in italiano con accenti: cosa fa (crea una chiave per l'assistente legata a una persona e al suo spazio Personale,
90 giorni), che il segreto compare UNA volta sola nel risultato e va copiato subito, che non si recupera (nel database
c'è solo l'impronta), come revocare.
- Una riga da modificare in testa: l'email della persona (`'METTI-QUI-LA-EMAIL'`), letta da `auth.users.email`.
- Guardia: `do $$ ... if to_regclass('public.assistant_keys') is null then raise exception 'Manca la migration accesso_assistente: nulla è stato creato.' ...`.
- Creazione in UNA query con CTE che genera il segreto dentro la query (`'eton_ak_' || encode(extensions.gen_random_bytes(32), 'hex')`),
  inserisce `extensions.digest(segreto, 'sha256')` con `user_id` dall'email e `space_id` dello spazio Personale
  (`spaces where owner_id = … and is_personal`), e restituisce segreto, id della chiave e scadenza. Il CTE del segreto va
  referenziato due volte (inserimento e select finale) — Postgres lo materializza una volta sola; verifica che il
  segreto restituito corrisponda all'impronta salvata (vedi VERIFICA). Se l'email non esiste non deve creare nulla
  (zero righe: dillo nel commento).
- In fondo, commentata, la revoca: `-- update public.assistant_keys set revoked_at = now() where id = '<id della chiave>';`
  e un elenco delle chiavi attive (`select id, label, created_at, expires_at, revoked_at from public.assistant_keys ...`).

## Budget di complessità
Nessuna funzione oltre `assistant_add_expense`; nessun tipo, vista, trigger o tabella oltre le due; nessuna modifica a
oggetti esistenti.

## VERIFICA (cosa fai e riporti)
Docker è acceso e il Supabase locale del progetto (`supabase_db_Eton`) è avviato. Dalla cartella del worktree:
1. `supabase db reset` (nel worktree; non `supabase stop`, non toccare Docker).
2. `docker exec -i supabase_db_Eton psql -U postgres -d postgres -f - < supabase/verifica-accesso-assistente.sql` — itera
   finché ogni sezione dà l'atteso; conta gli `ERROR:` e scrivi quel numero in testa allo script.
3. Prova lo script della chiave in locale SENZA mostrare il segreto: con un utente finto, sostituendo l'email in una
   copia temporanea in `C:\Users\Andre!\.claude\jobs\a7c8f44f\tmp\` (non nel repo), e filtrando l'output con
   `sed -E 's/eton_ak_[0-9a-f]+/eton_ak_<nascosto>/g'`; poi verifica a parte con una query che l'impronta salvata
   corrisponde (es. nella stessa sessione psql, `\gset` del segreto e confronto `digest = key_hash` → t), e che una
   chiamata come anon con quel segreto risponda `creata`.
4. Nessun segreto in file del repo, nell'output che riporti o nei commenti.
Non serve `mcp__synapse__build`/`test` (nessun file C#): li lancia l'orchestratore.
Riporta nel formato FATTO / DEVIAZIONI / VERIFICA / NOTE: in VERIFICA ricopia il conteggio degli errori e, per ogni
sezione, l'esito reale in una riga.
