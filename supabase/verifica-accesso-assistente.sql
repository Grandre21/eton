-- =====================================================================================
-- Eton -- verifica empirica dell'accesso per un assistente esterno (assistant_add_expense).
--
-- Perche' esiste: la funzione e' la PRIMA eccezione alla regola "anon non puo' nulla"
-- (initial_schema.sql). Il danno massimo di una chiave rubata deve essere limitato, e questo
-- script lo prova: privilegi (anon esegue solo quella funzione nuova e non tocca alcuna tabella,
-- authenticated non la esegue), una sola risposta per ogni chiave non valida, importi, date e
-- testi nei limiti, doppioni, tetto giornaliero, e la sparizione delle chiavi quando il membro
-- esce, lo spazio viene eliminato o l'account viene cancellato.
-- Meccanica come verifica-rls-spese.sql: utenti finti in auth.users, impersonati con
-- 'set local role' e 'set local request.jwt.claims'; l'assistente e' 'set local role anon'
-- senza claims.
--
-- I SEGRETI NON COMPAIONO MAI NELL'OUTPUT: si generano in variabili psql con \gset (che non
-- stampa) e nella tabella entra solo la loro impronta sha256.
--
-- QUESTO SCRIPT DEVE PRODURRE ESATTAMENTE 20 ERRORI, dalle sezioni:
--   5 (4: 500.01, 0, -3, 1.005), 6 (8: description vuota, 201 caratteri, category 41,
--   category null, request_id null, request_id 101, data +2, data -32), 9 (1: la 31a voce),
--   10 (5: anon su keys, calls, insert e delete di expenses; authenticated sulla funzione),
--   11 (1: chiave di un membro rimosso), 13 (1: chiave di un account cancellato).
-- Ottenerne un numero diverso significa che qualcosa e' cambiato -- e' il senso stesso dello
-- script.
--
-- Come si esegue (serve Docker Desktop avviato):
--     supabase start
--     supabase db reset
--     docker exec -i supabase_db_Eton psql -U postgres -d postgres -f - < supabase/verifica-accesso-assistente.sql
--
-- Scritto senza accenti di proposito: passa per psql dentro un container Linux, e la codifica
-- del terminale di Windows non e' garantita.
-- =====================================================================================

\set ON_ERROR_STOP off
\pset pager off

\set claims_alice '{"sub":"11111111-1111-1111-1111-111111111111","role":"authenticated"}'
\set claims_bruno '{"sub":"22222222-2222-2222-2222-222222222222","role":"authenticated"}'
\set claims_carla '{"sub":"33333333-3333-3333-3333-333333333333","role":"authenticated"}'

\echo ''
\echo '=== 1a. Privilegi sulla funzione (atteso: anon t, authenticated f) ==='
select has_function_privilege('anon', 'public.assistant_add_expense(text,text,numeric,text,text,date)', 'EXECUTE') as anon_esegue,
       has_function_privilege('authenticated', 'public.assistant_add_expense(text,text,numeric,text,text,date)', 'EXECUTE') as authenticated_esegue;

\echo ''
\echo '=== 1b. anon e authenticated non toccano le tabelle (atteso: 5 righe, tutte f f f f) ==='
\echo '=== (anon su keys, calls, expenses; authenticated su keys e calls)                   ==='
select x.ruolo, x.tabella,
       has_table_privilege(x.ruolo::name, 'public.' || x.tabella, 'SELECT') as sel,
       has_table_privilege(x.ruolo::name, 'public.' || x.tabella, 'INSERT') as ins,
       has_table_privilege(x.ruolo::name, 'public.' || x.tabella, 'UPDATE') as upd,
       has_table_privilege(x.ruolo::name, 'public.' || x.tabella, 'DELETE') as del
  from (values ('anon', 'assistant_keys'),
               ('anon', 'assistant_calls'),
               ('anon', 'expenses'),
               ('authenticated', 'assistant_keys'),
               ('authenticated', 'assistant_calls')) as x(ruolo, tabella);

\echo ''
\echo '=== 1c. TUTTE le funzioni di public che anon puo eseguire (atteso: 16 righe) ==='
\echo '=== Le 5 booleane di initial_schema (is_space_member, is_space_owner_of, is_space_owner, ==='
\echo '=== space_is_personal, shares_space_with); le 10 funzioni trigger o di vincolo create     ==='
\echo '=== prima di questa migration (handle_new_user, handle_note_update, handle_collection_update, ==='
\echo '=== handle_collection_item_update, handle_review_update, handle_expense_update,          ==='
\echo '=== handle_recurring_expense_update, handle_expense_insert, handle_category_budget_update, ==='
\echo '=== campi_entro_dimensione): Supabase concede EXECUTE ad anon in automatico e quelle     ==='
\echo '=== migration non lo hanno revocato; non sono di questa unita e non si chiamano da fuori ==='
\echo '=== con effetto (le funzioni trigger non sono invocabili direttamente). La sedicesima    ==='
\echo '=== e assistant_add_expense: l''UNICA aggiunta di questa migration.                       ==='
select p.oid::regprocedure as funzione
  from pg_proc p join pg_namespace n on n.oid = p.pronamespace
 where n.nspname = 'public' and has_function_privilege('anon', p.oid, 'EXECUTE')
 order by p.oid::regprocedure::text;

\echo ''
\echo '=== 2. Setup: tre utenti, uno spazio condiviso di Alice con Bruno dentro, sei chiavi (atteso: chiavi_inserite 6) ==='
insert into auth.users (id, instance_id, aud, role, email, raw_user_meta_data, created_at, updated_at)
values ('11111111-1111-1111-1111-111111111111','00000000-0000-0000-0000-000000000000','authenticated','authenticated','alice@esempio.it','{"full_name":"Alice"}'::jsonb, now(), now()),
       ('22222222-2222-2222-2222-222222222222','00000000-0000-0000-0000-000000000000','authenticated','authenticated','bruno@esempio.it','{"full_name":"Bruno"}'::jsonb, now(), now()),
       ('33333333-3333-3333-3333-333333333333','00000000-0000-0000-0000-000000000000','authenticated','authenticated','carla@esempio.it','{"full_name":"Carla"}'::jsonb, now(), now());

begin;
set local role authenticated;
set local request.jwt.claims = :'claims_alice';
select public.create_space('Spese condivise') as condiviso \gset
commit;

select code as codice from public.space_invites where space_id = :'condiviso' \gset

begin;
set local role authenticated;
set local request.jwt.claims = :'claims_bruno';
select public.join_space(:'codice') as entrato \gset
commit;

select id as sp_alice from public.spaces where owner_id = '11111111-1111-1111-1111-111111111111' and is_personal \gset
select id as sp_carla from public.spaces where owner_id = '33333333-3333-3333-3333-333333333333' and is_personal \gset

-- Sette segreti casuali, mai stampati. k_sbagliata non entra mai nella tabella.
select 'eton_ak_' || encode(extensions.gen_random_bytes(32), 'hex') as k_alice \gset
select 'eton_ak_' || encode(extensions.gen_random_bytes(32), 'hex') as k_scaduta \gset
select 'eton_ak_' || encode(extensions.gen_random_bytes(32), 'hex') as k_revocata \gset
select 'eton_ak_' || encode(extensions.gen_random_bytes(32), 'hex') as k_bruno \gset
select 'eton_ak_' || encode(extensions.gen_random_bytes(32), 'hex') as k_carla \gset
select 'eton_ak_' || encode(extensions.gen_random_bytes(32), 'hex') as k_condivisa_alice \gset
select 'eton_ak_' || encode(extensions.gen_random_bytes(32), 'hex') as k_sbagliata \gset

insert into public.assistant_keys (user_id, space_id, key_hash, label) values
    ('11111111-1111-1111-1111-111111111111', :'sp_alice',  extensions.digest(:'k_alice', 'sha256'), 'Alice personale'),
    ('22222222-2222-2222-2222-222222222222', :'condiviso', extensions.digest(:'k_bruno', 'sha256'), 'Bruno condiviso'),
    ('33333333-3333-3333-3333-333333333333', :'sp_carla',  extensions.digest(:'k_carla', 'sha256'), 'Carla personale'),
    ('11111111-1111-1111-1111-111111111111', :'condiviso', extensions.digest(:'k_condivisa_alice', 'sha256'), 'Alice condiviso');

insert into public.assistant_keys (user_id, space_id, key_hash, label, created_at, expires_at) values
    ('11111111-1111-1111-1111-111111111111', :'sp_alice', extensions.digest(:'k_scaduta', 'sha256'), 'Scaduta',
     now() - interval '95 days', now() - interval '10 days');

insert into public.assistant_keys (user_id, space_id, key_hash, label, revoked_at) values
    ('11111111-1111-1111-1111-111111111111', :'sp_alice', extensions.digest(:'k_revocata', 'sha256'), 'Revocata', now());

select id as kid_condivisa from public.assistant_keys where key_hash = extensions.digest(:'k_condivisa_alice', 'sha256') \gset
select id as kid_carla from public.assistant_keys where key_hash = extensions.digest(:'k_carla', 'sha256') \gset
select id as kid_alice from public.assistant_keys where key_hash = extensions.digest(:'k_alice', 'sha256') \gset

select (select count(*) from public.assistant_keys) as chiavi_inserite;

\echo ''
\echo '=== 3. Chiamata valida con k_alice (atteso: esito creata; poi t t t t t) ==='
\echo '=== La spesa sta nel Personale di Alice, pagata da Alice, di tipo expense, importo 12.50, e nel registro. ==='
begin;
set local role anon;
select public.assistant_add_expense(:'k_alice', 'r1', 12.50, 'Pranzo', 'Ristoranti') as risposta;
commit;

select expense_id as spesa_r1 from public.assistant_calls where request_id = 'r1' \gset

select e.space_id = :'sp_alice' as nel_personale_di_alice,
       e.paid_by = '11111111-1111-1111-1111-111111111111' as pagata_da_alice,
       e.kind = 'expense' as tipo_expense,
       e.amount = 12.50 as importo,
       exists (select 1 from public.assistant_calls c where c.expense_id = e.id and c.request_id = 'r1') as nel_registro
  from public.expenses e where e.id = :'spesa_r1';

\echo ''
\echo '=== 4. Ogni chiave non valida da la STESSA risposta ==='
\echo '=== (sbagliata, scaduta, revocata, 500 caratteri, null: atteso coppie distinte 1, coppia 28000 chiave non valida) ==='
select set_config('verifica.k_sbagliata', :'k_sbagliata', false) as _ignora \gset
select set_config('verifica.k_scaduta', :'k_scaduta', false) as _ignora \gset
select set_config('verifica.k_revocata', :'k_revocata', false) as _ignora \gset

begin;
set local role anon;
do $$
declare
    v_chiavi text[] := array[current_setting('verifica.k_sbagliata'),
                             current_setting('verifica.k_scaduta'),
                             current_setting('verifica.k_revocata'),
                             repeat('x', 500),
                             null];
    k        text;
    v_stato  text;
    v_msg    text;
    v_coppie text[] := '{}';
begin
    foreach k in array v_chiavi loop
        begin
            perform public.assistant_add_expense(k, 'x1', 1.00, 'Prova', 'Altro', null);
            v_stato := 'nessun errore';
            v_msg := '';
        exception when others then
            v_stato := sqlstate;
            v_msg := sqlerrm;
        end;
        v_coppie := v_coppie || (v_stato || ' ' || v_msg);
    end loop;
    raise notice 'coppie distinte: %', (select count(distinct c) from unnest(v_coppie) c);
    raise notice 'coppia: %', (select min(c) from unnest(v_coppie) c);
end;
$$;
commit;

\echo '--- ...e nessuna di quelle chiamate ha scritto (atteso: 0) ---'
select count(*) as registrate_x1 from public.assistant_calls where request_id = 'x1';

\echo ''
\echo '=== 5. Importo (atteso: ERRORE, ERRORE, ERRORE, ERRORE, poi esito creata) ==='
\echo '--- 500.01 ---'
begin;
set local role anon;
select public.assistant_add_expense(:'k_alice', 'i1', 500.01, 'Importo', 'Altro');
commit;
\echo '--- 0 ---'
begin;
set local role anon;
select public.assistant_add_expense(:'k_alice', 'i2', 0, 'Importo', 'Altro');
commit;
\echo '--- -3 ---'
begin;
set local role anon;
select public.assistant_add_expense(:'k_alice', 'i3', -3, 'Importo', 'Altro');
commit;
\echo '--- 1.005 (tre decimali) ---'
begin;
set local role anon;
select public.assistant_add_expense(:'k_alice', 'i4', 1.005, 'Importo', 'Altro');
commit;
\echo '--- 500.00 (il massimo, accettato) ---'
begin;
set local role anon;
select public.assistant_add_expense(:'k_alice', 'i5', 500.00, 'Importo massimo', 'Altro');
commit;

\echo ''
\echo '=== 6. Vincoli dei dati (atteso: 8 ERRORI, poi esito creata) ==='
\echo '--- description di soli spazi ---'
begin;
set local role anon;
select public.assistant_add_expense(:'k_alice', 'v1', 1.00, '   ', 'Altro');
commit;
\echo '--- description di 201 caratteri ---'
begin;
set local role anon;
select public.assistant_add_expense(:'k_alice', 'v2', 1.00, repeat('d', 201), 'Altro');
commit;
\echo '--- category di 41 caratteri ---'
begin;
set local role anon;
select public.assistant_add_expense(:'k_alice', 'v3', 1.00, 'Prova', repeat('c', 41));
commit;
\echo '--- category null ---'
begin;
set local role anon;
select public.assistant_add_expense(:'k_alice', 'v4', 1.00, 'Prova', null);
commit;
\echo '--- request_id null ---'
begin;
set local role anon;
select public.assistant_add_expense(:'k_alice', null, 1.00, 'Prova', 'Altro');
commit;
\echo '--- request_id di 101 caratteri ---'
begin;
set local role anon;
select public.assistant_add_expense(:'k_alice', repeat('r', 101), 1.00, 'Prova', 'Altro');
commit;
\echo '--- data fra due giorni ---'
begin;
set local role anon;
select public.assistant_add_expense(:'k_alice', 'v5', 1.00, 'Prova', 'Altro', (now() at time zone 'Europe/Rome')::date + 2);
commit;
\echo '--- data 32 giorni fa ---'
begin;
set local role anon;
select public.assistant_add_expense(:'k_alice', 'v6', 1.00, 'Prova', 'Altro', (now() at time zone 'Europe/Rome')::date - 32);
commit;
\echo '--- data 31 giorni fa (accettata) ---'
begin;
set local role anon;
select public.assistant_add_expense(:'k_alice', 'v7', 1.00, 'Vecchia di 31 giorni', 'Altro', (now() at time zone 'Europe/Rome')::date - 31);
commit;

\echo ''
\echo '=== 7. Doppione dopo cancellazione (atteso: delete 1 riga; poi gia_registrata con spesa null; spese di Alice prima e dopo uguali) ==='
select count(*) as spese_alice_prima from public.expenses where space_id = :'sp_alice' \gset
begin;
set local role authenticated;
set local request.jwt.claims = :'claims_alice';
delete from public.expenses where id = :'spesa_r1' returning id;
commit;
select count(*) as spese_alice_dopo_cancellazione from public.expenses where space_id = :'sp_alice' \gset

begin;
set local role anon;
select public.assistant_add_expense(:'k_alice', 'r1', 12.50, 'Pranzo', 'Ristoranti') as risposta;
commit;

select :spese_alice_dopo_cancellazione = :spese_alice_prima - 1 as una_in_meno,
       (select count(*) from public.expenses where space_id = :'sp_alice') = :spese_alice_dopo_cancellazione as invariato_dopo_rinvio;

\echo ''
\echo '=== 8. Doppione dopo correzione (atteso: creata; update 1 riga; gia_registrata con la stessa spesa; importo 11.00, una riga) ==='
begin;
set local role anon;
select public.assistant_add_expense(:'k_alice', 'r2', 10.00, 'Voce r2', 'Casa') as risposta;
commit;
select expense_id as spesa_r2 from public.assistant_calls where request_id = 'r2' \gset

begin;
set local role authenticated;
set local request.jwt.claims = :'claims_alice';
update public.expenses set amount = 11.00 where id = :'spesa_r2' returning id, amount, version;
commit;

begin;
set local role anon;
select public.assistant_add_expense(:'k_alice', 'r2', 99.00, 'Voce r2 rimandata', 'Altro') as risposta;
commit;

select count(*) as righe, min(amount) as importo, min(description) as descrizione
  from public.expenses where id = :'spesa_r2' or description like 'Voce r2%';

\echo ''
\echo '=== 9. Tetto giornaliero: 30 voci per chiave (atteso: registrate fino a 30; la 31a ERRORE; il doppione gia_registrata) ==='
select 30 - count(*) as mancano
  from public.assistant_calls
 where key_id = :'kid_alice'
   and (created_at at time zone 'Europe/Rome')::date = (now() at time zone 'Europe/Rome')::date \gset

begin;
set local role anon;
select count(public.assistant_add_expense(:'k_alice', 't' || g, 1.00, 'Tetto', 'Altro', null)) as registrate_ora
  from generate_series(1, :mancano) g;
commit;

select count(*) as voci_oggi_della_chiave
  from public.assistant_calls
 where key_id = :'kid_alice'
   and (created_at at time zone 'Europe/Rome')::date = (now() at time zone 'Europe/Rome')::date;

\echo '--- la 31a voce nuova ---'
begin;
set local role anon;
select public.assistant_add_expense(:'k_alice', 'oltre', 1.00, 'Oltre il tetto', 'Altro');
commit;

\echo '--- il doppione di una voce gia registrata, a tetto raggiunto ---'
begin;
set local role anon;
select public.assistant_add_expense(:'k_alice', 't1', 1.00, 'Tetto', 'Altro') ->> 'esito' as esito;
commit;

\echo ''
\echo '=== 10. anon e authenticated non toccano nulla direttamente (atteso: 5 ERRORI permission denied) ==='
\echo '--- anon legge assistant_keys ---'
begin;
set local role anon;
select * from public.assistant_keys;
commit;
\echo '--- anon legge assistant_calls ---'
begin;
set local role anon;
select * from public.assistant_calls;
commit;
\echo '--- anon inserisce in expenses ---'
begin;
set local role anon;
insert into public.expenses (space_id, paid_by, amount, description, category)
values (:'sp_alice', '11111111-1111-1111-1111-111111111111', 1.00, 'Scritta diretta', 'Altro');
commit;
\echo '--- anon cancella da expenses ---'
begin;
set local role anon;
delete from public.expenses where space_id = :'sp_alice';
commit;
\echo '--- authenticated (Alice) esegue la funzione con una chiave valida ---'
begin;
set local role authenticated;
set local request.jwt.claims = :'claims_alice';
select public.assistant_add_expense(:'k_alice', 'da-alice', 1.00, 'Prova', 'Altro');
commit;

\echo ''
\echo '=== 11. Membro rimosso (atteso: creata, paid_by Bruno t; delete 1 riga; chiavi di Bruno 0; poi ERRORE chiave non valida) ==='
begin;
set local role anon;
select public.assistant_add_expense(:'k_bruno', 'b1', 7.00, 'Spesa di Bruno', 'Casa') as risposta;
commit;
select e.paid_by = '22222222-2222-2222-2222-222222222222' as pagata_da_bruno, e.space_id = :'condiviso' as nel_condiviso
  from public.expenses e where e.description = 'Spesa di Bruno';

begin;
set local role authenticated;
set local request.jwt.claims = :'claims_alice';
delete from public.space_members where space_id = :'condiviso' and user_id = '22222222-2222-2222-2222-222222222222' returning user_id;
commit;

select count(*) as chiavi_di_bruno from public.assistant_keys where user_id = '22222222-2222-2222-2222-222222222222';

begin;
set local role anon;
select public.assistant_add_expense(:'k_bruno', 'b2', 7.00, 'Dopo la rimozione', 'Casa');
commit;

\echo ''
\echo '=== 12. Spazio eliminato (atteso: prima chiavi 1 registro 1; dopo chiavi 0 registro 0) ==='
begin;
set local role anon;
select public.assistant_add_expense(:'k_condivisa_alice', 'c1', 3.00, 'Nel condiviso', 'Casa') ->> 'esito' as esito;
commit;
select (select count(*) from public.assistant_keys where space_id = :'condiviso') as chiavi_prima,
       (select count(*) from public.assistant_calls where key_id = :'kid_condivisa') as registro_prima;

begin;
set local role authenticated;
set local request.jwt.claims = :'claims_alice';
delete from public.spaces where id = :'condiviso' returning id;
commit;

select (select count(*) from public.assistant_keys where space_id = :'condiviso') as chiavi_dopo,
       (select count(*) from public.assistant_calls where key_id = :'kid_condivisa') as registro_dopo;

\echo ''
\echo '=== 13. Account eliminato (atteso: creata; prima chiavi 1 registro 1; dopo 0 e 0; poi ERRORE chiave non valida) ==='
begin;
set local role anon;
select public.assistant_add_expense(:'k_carla', 'k1', 4.00, 'Spesa di Carla', 'Casa') ->> 'esito' as esito;
commit;
select (select count(*) from public.assistant_keys where user_id = '33333333-3333-3333-3333-333333333333') as chiavi_prima,
       (select count(*) from public.assistant_calls where key_id = :'kid_carla') as registro_prima;

begin;
set local role authenticated;
set local request.jwt.claims = :'claims_carla';
select public.delete_my_account();
commit;

select (select count(*) from public.assistant_keys where user_id = '33333333-3333-3333-3333-333333333333') as chiavi_dopo,
       (select count(*) from public.assistant_calls where key_id = :'kid_carla') as registro_dopo;

begin;
set local role anon;
select public.assistant_add_expense(:'k_carla', 'k2', 4.00, 'Dopo la cancellazione', 'Casa');
commit;

\echo ''
\echo '=== FINE. Riepilogo di cosa doveva succedere ==='
\echo '  1a  t, f                       -- solo anon esegue la funzione'
\echo '  1b  5 righe f f f f            -- nessuna tabella e leggibile o scrivibile da anon o authenticated'
\echo '  1c  16 funzioni                -- le 15 gia esistenti (default di Supabase) piu assistant_add_expense'
\echo '  3   creata, t t t t t          -- spesa nel Personale, pagata da Alice, expense, 12.50, a registro'
\echo '  4   1 coppia: 28000 chiave non valida; 0 scritture -- stessa risposta per ogni chiave non valida'
\echo '  5   ERRORE x4, poi creata      -- 500.01, 0, -3, 1.005 respinti; 500.00 accettato'
\echo '  6   ERRORE x8, poi creata      -- testi, request_id e date fuori limite respinti; 31 giorni fa accettato'
\echo '  7   gia_registrata, spesa null -- una spesa cancellata non rinasce rimandando la voce'
\echo '  8   gia_registrata, 11.00      -- una spesa corretta non si sovrascrive rimandando la voce'
\echo '  9   30 voci; 31a ERRORE 54000; doppione gia_registrata -- il tetto ferma le nuove, non i rinvii'
\echo ' 10   ERRORE x5 permission denied -- nessun accesso diretto, e authenticated non esegue la funzione'
\echo ' 11   creata, ERRORE            -- un membro rimosso perde la chiave'
\echo ' 12   1 e 1, poi 0 e 0          -- uno spazio eliminato porta via chiavi e registro'
\echo ' 13   creata, 1 e 1, poi 0 e 0, ERRORE -- un account cancellato porta via chiavi e registro'
