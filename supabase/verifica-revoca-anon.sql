-- =====================================================================================
-- Eton -- verifica di 20261217000000_revoca_anon.sql: anon esegue una sola funzione.
-- Collauda l'elenco dei privilegi di EXECUTE sulle funzioni di public, che anon non possa
-- chiamare le booleane e quella di vincolo, che i trigger scattino anche senza EXECUTE per
-- authenticated, la validazione dei testi di assistant_add_expense e il tetto delle categorie
-- che non risponde a chi non e membro dello spazio.
-- Utenti finti in auth.users, impersonati con set local role e set local request.jwt.claims.
-- I SEGRETI NON COMPAIONO MAI NELL'OUTPUT: si generano in variabili psql con \gset.
-- QUESTO SCRIPT DEVE PRODURRE ESATTAMENTE 11 ERRORI, dalle sezioni:
--   3 (4: anon su is_space_member, space_is_personal, shares_space_with, campi_entro_dimensione),
--   5 (5: description di soli spazi, di 201 caratteri, null; category di 41, di soli spazi),
--   6 (2: il non membro riceve l'errore RLS; il membro alla 51a categoria riceve il tetto).
-- Ogni errore ha una transazione propria. Le sezioni 1, 2 e 4 sono prove di lettura o riuscite.
-- Come si esegue (sul database locale dopo supabase db reset):
--     docker exec -i supabase_db_Eton psql -U postgres -d postgres -f - < supabase/verifica-revoca-anon.sql
-- Gli utenti sono diversi da quelli degli altri script di verifica: possono girare uno dopo l'altro.
-- Lo script e rieseguibile: in testa e in fondo cancella gli utenti finti e, a cascata, quello che
-- avevano creato.
-- Senza accenti per attraversare il terminale Windows e psql nel container Linux.
-- =====================================================================================

\set ON_ERROR_STOP off
\pset pager off

\set claims_alice '{"sub":"a1400000-0000-0000-0000-000000000001","role":"authenticated"}'
\set claims_bruno '{"sub":"a2400000-0000-0000-0000-000000000002","role":"authenticated"}'

-- Pulizia di una esecuzione precedente.
delete from auth.users where id in ('a1400000-0000-0000-0000-000000000001','a2400000-0000-0000-0000-000000000002');

\echo ''
\echo '=== 1. L''elenco: tutte le funzioni di public non di estensione (atteso: 29 righe) ==='
\echo '=== anon t SOLO su assistant_add_expense; authenticated t sulle 15 chiamate dall''app o dalle policy ==='
\echo '=== (is_space_member, is_space_owner_of, is_space_owner, space_is_personal, shares_space_with, ==='
\echo '=== campi_entro_dimensione, create_space, join_space, invite_code_of, rotate_invite_code, ==='
\echo '=== delete_my_account, item_is_blind, has_reviewed, review_counts, rename_expense_category) ==='
\echo '=== e f su tutte le funzioni trigger o d''appoggio e su assistant_add_expense; service_role f ovunque ==='
\echo '=== TRANNE campi_entro_dimensione (service_role t: sta dentro il vincolo di collections) ==='
select p.oid::regprocedure as funzione,
       has_function_privilege('anon', p.oid, 'EXECUTE') as anon,
       has_function_privilege('authenticated', p.oid, 'EXECUTE') as authenticated,
       has_function_privilege('service_role', p.oid, 'EXECUTE') as service_role,
       p.prorettype = 'trigger'::regtype as "trigger"
  from pg_proc p join pg_namespace n on n.oid = p.pronamespace
 where n.nspname = 'public'
   and not exists (select 1 from pg_depend d where d.objid = p.oid and d.deptype = 'e')
 order by p.oid::regprocedure::text;

\echo ''
\echo '=== 2. Il conteggio (atteso: anon_esegue 1, nomi assistant_add_expense; trigger_di_authenticated 0) ==='
select count(*) as anon_esegue,
       string_agg(p.oid::regprocedure::text, ', ') as nomi
  from pg_proc p join pg_namespace n on n.oid = p.pronamespace
 where n.nspname = 'public'
   and not exists (select 1 from pg_depend d where d.objid = p.oid and d.deptype = 'e')
   and has_function_privilege('anon', p.oid, 'EXECUTE');
select count(*) as trigger_di_authenticated
  from pg_proc p join pg_namespace n on n.oid = p.pronamespace
 where n.nspname = 'public'
   and not exists (select 1 from pg_depend d where d.objid = p.oid and d.deptype = 'e')
   and p.prorettype = 'trigger'::regtype
   and has_function_privilege('authenticated', p.oid, 'EXECUTE');

\echo ''
\echo '=== 2b. Una funzione creata dopo la migration nasce non eseguibile (atteso: anon f, authenticated f) ==='
\echo '=== e il default globale di postgres sulle funzioni e solo {postgres=X/postgres} ==='
begin;
create function public.zz_verifica_default() returns int language sql as 'select 1';
select has_function_privilege('anon', 'public.zz_verifica_default()', 'EXECUTE') as anon,
       has_function_privilege('authenticated', 'public.zz_verifica_default()', 'EXECUTE') as authenticated;
rollback;
select d.defaclacl as default_globale_di_postgres
  from pg_default_acl d
 where d.defaclrole = 'postgres'::regrole and d.defaclnamespace = 0 and d.defaclobjtype = 'f';

\echo ''
\echo '=== 3. anon chiama le funzioni booleane e quella di vincolo (atteso: 4 ERRORI permission denied for function) ==='
\echo '--- is_space_member ---'
begin;
set local role anon;
select public.is_space_member('00000000-0000-0000-0000-000000000000');
commit;
\echo '--- space_is_personal ---'
begin;
set local role anon;
select public.space_is_personal('00000000-0000-0000-0000-000000000000');
commit;
\echo '--- shares_space_with ---'
begin;
set local role anon;
select public.shares_space_with('00000000-0000-0000-0000-000000000000');
commit;
\echo '--- campi_entro_dimensione ---'
begin;
set local role anon;
select public.campi_entro_dimensione('{}'::jsonb);
commit;

\echo ''
\echo '=== 4. I trigger scattano senza EXECUTE (atteso: setup 2 utenti; profili 1; poi 1 riga inserita, 1 aggiornata) ==='
\echo '=== (check_expense_fund e handle_expense_insert sull''insert, handle_expense_update sull''update: ==='
\echo '=== authenticated non puo eseguirle. handle_new_user qui gira come postgres, proprietario: ==='
\echo '=== la prova senza EXECUTE sta negli altri tre) ==='
insert into auth.users (id, instance_id, aud, role, email, raw_user_meta_data, created_at, updated_at)
values ('a1400000-0000-0000-0000-000000000001','00000000-0000-0000-0000-000000000000','authenticated','authenticated','alice-revoca@esempio.it','{"full_name":"Alice Revoca"}'::jsonb, now(), now()),
       ('a2400000-0000-0000-0000-000000000002','00000000-0000-0000-0000-000000000000','authenticated','authenticated','bruno-revoca@esempio.it','{"full_name":"Bruno Revoca"}'::jsonb, now(), now());

select id as sp_alice from public.spaces where owner_id = 'a1400000-0000-0000-0000-000000000001' and is_personal \gset

select count(*) as profili_di_alice from public.profiles where id = 'a1400000-0000-0000-0000-000000000001';

begin;
set local role authenticated;
set local request.jwt.claims = :'claims_alice';
insert into public.expenses (id, space_id, paid_by, amount, description, category)
values ('a1400000-0000-0000-0000-0000000000e1', :'sp_alice', 'a1400000-0000-0000-0000-000000000001', 10.00, 'Prova trigger', 'Altro')
returning id, amount, version;
update public.expenses set amount = 20.00 where id = 'a1400000-0000-0000-0000-0000000000e1' returning id, amount, version;
commit;

\echo ''
\echo '=== 5. La validazione dell''assistente (atteso: 5 ERRORI col messaggio nuovo, poi esito creata) ==='
\echo '=== Nessun messaggio deve contenere Failing row ne l''id dello spazio. ==='
select 'eton_ak_' || encode(extensions.gen_random_bytes(32), 'hex') as k_alice \gset
insert into public.assistant_keys (user_id, space_id, key_hash, label)
values ('a1400000-0000-0000-0000-000000000001', :'sp_alice', extensions.digest(:'k_alice', 'sha256'), 'Alice revoca');

\echo '--- description di soli spazi ---'
begin;
set local role anon;
select public.assistant_add_expense(:'k_alice', 'w1', 1.00, '   ', 'Altro');
commit;
\echo '--- description di 201 caratteri ---'
begin;
set local role anon;
select public.assistant_add_expense(:'k_alice', 'w2', 1.00, repeat('x', 201), 'Altro');
commit;
\echo '--- description null ---'
begin;
set local role anon;
select public.assistant_add_expense(:'k_alice', 'w3', 1.00, null, 'Altro');
commit;
\echo '--- category di 41 caratteri ---'
begin;
set local role anon;
select public.assistant_add_expense(:'k_alice', 'w4', 1.00, 'Prova', repeat('c', 41));
commit;
\echo '--- category di soli spazi ---'
begin;
set local role anon;
select public.assistant_add_expense(:'k_alice', 'w5', 1.00, 'Prova', '   ');
commit;
\echo '--- chiamata valida (atteso: creata) ---'
begin;
set local role anon;
select public.assistant_add_expense(:'k_alice', 'w6', 1.00, 'Pranzo', 'Ristoranti') ->> 'esito' as esito;
commit;

\echo ''
\echo '=== 6. Il tetto delle categorie non risponde a un non membro (atteso: 2 ERRORI) ==='
\echo '=== Prima: 50 categorie nel personale di Alice (atteso: 50). ==='
insert into public.expense_categories (space_id, created_by, name)
select :'sp_alice', 'a1400000-0000-0000-0000-000000000001', 'cat' || g from generate_series(1, 50) g;
select count(*) as categorie_di_alice from public.expense_categories where space_id = :'sp_alice';

\echo '--- Bruno, non membro, inserisce in quello spazio (atteso: ERRORE new row violates row-level security policy, NON il tetto) ---'
begin;
set local role authenticated;
set local request.jwt.claims = :'claims_bruno';
insert into public.expense_categories (space_id, created_by, name)
values (:'sp_alice', 'a2400000-0000-0000-0000-000000000002', 'intrusa');
commit;
\echo '--- Alice, membro, inserisce la 51a (atteso: ERRORE Puoi avere al massimo 50 categorie) ---'
begin;
set local role authenticated;
set local request.jwt.claims = :'claims_alice';
insert into public.expense_categories (space_id, created_by, name)
values (:'sp_alice', 'a1400000-0000-0000-0000-000000000001', 'cinquantunesima');
commit;

\echo ''
\echo '=== 7. Pulizia finale (atteso: DELETE 2) ==='
delete from auth.users where id in ('a1400000-0000-0000-0000-000000000001','a2400000-0000-0000-0000-000000000002');

\echo ''
\echo '=== FINE. Riepilogo di cosa doveva succedere ==='
\echo '  1   29 righe                   -- anon t solo su assistant_add_expense; authenticated t sulle 15 dell''app; service_role t solo su campi_entro_dimensione'
\echo '  2   1 + assistant_add_expense; 0 -- una sola funzione per anon, nessun trigger per authenticated'
\echo '  2b  f f; {postgres=X/postgres}  -- una funzione nuova nasce chiusa; default globale di postgres'
\echo '  3   ERRORE x4 permission denied -- anon non chiama le booleane ne campi_entro_dimensione'
\echo '  4   1 profilo; 1 riga inserita; 1 riga aggiornata -- i trigger girano senza EXECUTE'
\echo '  5   ERRORE x5, poi creata      -- testi fuori limite respinti con il messaggio nuovo'
\echo '  6   50; ERRORE RLS; ERRORE tetto -- un non membro non vede il tetto'
\echo 'QUESTO SCRIPT DEVE PRODURRE ESATTAMENTE 11 ERRORI: 4 nella sezione 3, 5 nella sezione 5, 2 nella sezione 6.'
