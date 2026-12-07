-- =====================================================================================
-- Eton -- verifica empirica delle policy RLS, dal punto di vista di DUE utenti diversi.
--
-- Perche' esiste: in un'app senza server la sicurezza vive tutta nelle policy, e una policy
-- sbagliata non fa fallire nessuna compilazione ne' nessun collaudo manuale -- perche' chi prova
-- l'app i propri dati li vede giustamente. Il buco si vede solo dal punto di vista di un secondo
-- utente, che nei test manuali non c'e' mai.
--
-- Come si esegue (serve Docker Desktop avviato):
--     supabase start
--     supabase db reset
--     docker exec -i supabase_db_Eton psql -U postgres -d postgres -f - < supabase/verifica-rls.sql
--
-- Nota sulle porte: su Windows l'intervallo 54320-54419 puo' essere riservato dal sistema, e ci
-- cadono dentro tutte le porte di default di Supabase CLI. In questo progetto sono spostate a
-- 55320+ in config.toml. Gli intervalli riservati si elencano con:
--     netsh interface ipv4 show excludedportrange protocol=tcp
--
-- Questo file e' scritto senza accenti di proposito: passa per psql dentro un container Linux,
-- e la codifica del terminale di Windows non e' garantita.
--
-- Diventera' Eton.Tests.Integration nella fetta 2, quando ci sara' abbastanza da asserire da
-- giustificare un progetto xUnit. Fino ad allora si legge l'output a occhio: ogni sezione
-- dichiara il risultato atteso.
-- =====================================================================================

\set ON_ERROR_STOP off
\pset pager off

-- I claims restano qui per riusare le identita anche eseguendo lo script da standard input.
\set claims_alice '{"sub":"11111111-1111-1111-1111-111111111111","role":"authenticated"}'
\set claims_bruno '{"sub":"22222222-2222-2222-2222-222222222222","role":"authenticated"}'
\set claims_carla '{"sub":"33333333-3333-3333-3333-333333333333","role":"authenticated"}'

\echo '=== 1. Dove sta pgcrypto ==='
select extname, extnamespace::regnamespace as schema from pg_extension where extname = 'pgcrypto';

\echo '=== 2. Privilegi di colonna su spaces (atteso: f, f, t, f) ==='
select has_column_privilege('authenticated','public.spaces','is_personal','UPDATE') as auth_upd_is_personal,
       has_column_privilege('authenticated','public.spaces','owner_id','UPDATE')    as auth_upd_owner_id,
       has_column_privilege('authenticated','public.spaces','name','UPDATE')        as auth_upd_name,
       has_column_privilege('anon','public.spaces','name','UPDATE')                 as anon_upd_name;

\echo '=== 3. generate_invite_code funziona e produce 8 caratteri ==='
select public.generate_invite_code() as codice, length(public.generate_invite_code()) as lunghezza;

\echo '=== 4. generate_invite_code NON e eseguibile da authenticated (atteso: f) ==='
select has_function_privilege('authenticated','public.generate_invite_code()','EXECUTE') as auth_puo_generare,
       has_function_privilege('authenticated','public.create_space(text)','EXECUTE')     as auth_puo_creare,
       has_function_privilege('authenticated','public.is_space_member(uuid)','EXECUTE')  as auth_puo_is_member,
       has_function_privilege('anon','public.create_space(text)','EXECUTE')              as anon_puo_creare;

\echo '=== 5. Creo due utenti: il trigger deve creare profilo e spazio personale ==='
insert into auth.users (id, instance_id, aud, role, email, raw_user_meta_data, created_at, updated_at)
values ('11111111-1111-1111-1111-111111111111','00000000-0000-0000-0000-000000000000','authenticated','authenticated','alice@esempio.it','{"full_name":"Alice"}'::jsonb, now(), now()),
       ('22222222-2222-2222-2222-222222222222','00000000-0000-0000-0000-000000000000','authenticated','authenticated','bruno@esempio.it','{"full_name":"Bruno"}'::jsonb, now(), now());

select p.display_name, s.name, s.is_personal, not exists (select 1 from space_invites i where i.space_id = s.id) as senza_codice,
       (select count(*) from space_members m where m.space_id = s.id) as membri
from profiles p join spaces s on s.owner_id = p.id order by p.display_name;

\echo '=== 6. ALICE: vede solo il proprio spazio personale (atteso: 1) ==='
begin;
set local role authenticated;
set local request.jwt.claims = :'claims_alice';
select count(*) as spazi_visti_da_alice from spaces;
select count(*) as profili_visti_da_alice from profiles;

\echo '--- Alice crea uno spazio condiviso ---'
select public.create_space('Svapo con gli amici') as nuovo_spazio;
select count(*) as spazi_dopo_creazione from spaces;
commit;

\echo '=== 7. BRUNO: non vede lo spazio di Alice (atteso: 1) ne il suo profilo (atteso: 1, solo il proprio) ==='
begin;
set local role authenticated;
set local request.jwt.claims = :'claims_bruno';
select count(*) as spazi_visti_da_bruno from spaces;
select count(*) as profili_visti_da_bruno from profiles;

\echo '--- Bruno prova a inserire direttamente in spaces (atteso: ERRORE RLS) ---'
insert into spaces (name, owner_id, is_personal) values ('Abusivo','22222222-2222-2222-2222-222222222222', false);
commit;

\echo '=== 8. Catturo il codice invito di Alice (come postgres: Bruno non lo vedrebbe) ==='
select i.code as codice from space_invites i join spaces s on s.id = i.space_id where s.name = 'Svapo con gli amici' \gset
\echo 'codice catturato:' :codice

\echo '=== 9. BRUNO entra col codice: ora vede 2 spazi e 2 profili ==='
begin;
set local role authenticated;
set local request.jwt.claims = :'claims_bruno';
select public.join_space(:'codice') is not null as entrato;
commit;

begin;
set local role authenticated;
set local request.jwt.claims = :'claims_bruno';
select count(*) as spazi_visti_da_bruno_dopo from spaces;
select count(*) as profili_visti_da_bruno_dopo from profiles;

\echo '--- Bruno (non proprietario) prova a rinominare lo spazio di Alice (atteso: 0 righe) ---'
with rinominati as (update spaces set name = 'Mio ora' where name = 'Svapo con gli amici' returning 1)
select count(*) as rinominato_da_bruno from rinominati;

\echo '--- Bruno prova a cancellare lo spazio di Alice (atteso: 0 righe) ---'
with cancellati as (delete from spaces where name = 'Svapo con gli amici' returning 1)
select count(*) as cancellato_da_bruno from cancellati;
commit;

\echo '=== 10. ALICE prova ad azzerare is_personal sul proprio spazio personale (atteso: ERRORE di permesso) ==='
begin;
set local role authenticated;
set local request.jwt.claims = :'claims_alice';
update spaces set is_personal = false where name = 'Personale' and owner_id = '11111111-1111-1111-1111-111111111111';
commit;

\echo '=== 11. ALICE prova a cancellare il proprio spazio personale (atteso: 0 righe) ==='
begin;
set local role authenticated;
set local request.jwt.claims = :'claims_alice';
with cancellati as (delete from spaces where is_personal returning 1)
select count(*) as spazi_personali_cancellati from cancellati;

\echo '--- Alice (proprietaria) prova a uscire dal proprio spazio condiviso (atteso: 0 righe) ---'
with usciti as (
    delete from space_members
    where user_id = '11111111-1111-1111-1111-111111111111'
      and space_id = (select id from spaces where name = 'Svapo con gli amici')
    returning 1)
select count(*) as proprietaria_uscita from usciti;

\echo '--- Alice rinomina lo spazio condiviso (atteso: 1 riga, e il nome cambia) ---'
with rinominati as (
    update spaces set name = 'Svapo' where name = 'Svapo con gli amici' returning 1)
select count(*) as rinominati from rinominati;
commit;

\echo '=== 12. BRUNO prova a espellere Alice (atteso: 0 righe) e poi esce lui (atteso: 1 riga) ==='
begin;
set local role authenticated;
set local request.jwt.claims = :'claims_bruno';
with espulsi as (
    delete from space_members
    where user_id = '11111111-1111-1111-1111-111111111111'
    returning 1)
select count(*) as alice_espulsa_da_bruno from espulsi;

with usciti as (
    delete from space_members
    where user_id = '22222222-2222-2222-2222-222222222222'
      and space_id = (select id from spaces where name = 'Svapo')
    returning 1)
select count(*) as bruno_uscito from usciti;
commit;

\echo '=== 13. Dopo l uscita di Bruno: non vede piu lo spazio ne il profilo di Alice (atteso: 1 e 1) ==='
begin;
set local role authenticated;
set local request.jwt.claims = :'claims_bruno';
select count(*) as spazi_visti_da_bruno_finale from spaces;
select count(*) as profili_visti_da_bruno_finale from profiles;
commit;

\echo '=== 14. Privilegi della migrazione inviti sicuri ==='
\echo '--- authenticated non legge space_invites (atteso: f); la colonna invite_code non esiste piu in spaces (atteso: 0) ---'
select has_table_privilege('authenticated','public.space_invites','SELECT') as auth_legge_inviti,
       (select count(*) from information_schema.columns
         where table_schema = 'public' and table_name = 'spaces' and column_name = 'invite_code') as colonne_invite_code;

\echo '--- EXECUTE di authenticated su invite_code_of, rotate_invite_code, delete_my_account (atteso: t, t, t) ---'
select has_function_privilege('authenticated','public.invite_code_of(uuid)','EXECUTE')     as auth_invite_code_of,
       has_function_privilege('authenticated','public.rotate_invite_code(uuid)','EXECUTE') as auth_rotate,
       has_function_privilege('authenticated','public.delete_my_account()','EXECUTE')      as auth_delete_account;

\echo '--- EXECUTE di anon sulle stesse tre (atteso: f, f, f) ---'
select has_function_privilege('anon','public.invite_code_of(uuid)','EXECUTE')     as anon_invite_code_of,
       has_function_privilege('anon','public.rotate_invite_code(uuid)','EXECUTE') as anon_rotate,
       has_function_privilege('anon','public.delete_my_account()','EXECUTE')      as anon_delete_account;

\echo '=== 15. S1: il codice lo vede e lo cambia solo il proprietario ==='
select id as spazio_svapo from spaces where name = 'Svapo' \gset

\echo '--- Alice (proprietaria) legge il codice (atteso: un codice di 8 caratteri) ---'
begin;
set local role authenticated;
set local request.jwt.claims = :'claims_alice';
select public.invite_code_of(:'spazio_svapo') as codice_alice \gset
commit;
select :'codice_alice' as codice_letto_da_alice, length(:'codice_alice') as lunghezza;

\echo '--- Bruno entra col codice (atteso: t) ---'
begin;
set local role authenticated;
set local request.jwt.claims = :'claims_bruno';
select public.join_space(:'codice_alice') is not null as entrato;
commit;

\echo '--- Bruno (membro, non proprietario) legge il codice (atteso: null, cioe vero in colonna) ---'
begin;
set local role authenticated;
set local request.jwt.claims = :'claims_bruno';
select public.invite_code_of(:'spazio_svapo') is null as bruno_non_vede_il_codice;
commit;

\echo '--- Bruno prova a cambiare il codice (atteso: ERRORE 42501) ---'
begin;
set local role authenticated;
set local request.jwt.claims = :'claims_bruno';
select public.rotate_invite_code(:'spazio_svapo');
commit;

\echo '=== 16. S3: chi e stato rimosso non scrive piu ==='
\echo '--- Bruno, ancora membro, scrive una nota nello spazio condiviso (atteso: 1 riga) ---'
begin;
set local role authenticated;
set local request.jwt.claims = :'claims_bruno';
insert into public.notes (space_id, owner_id, title, body)
values (:'spazio_svapo', '22222222-2222-2222-2222-222222222222', 'Nota di Bruno', 'Mia')
returning id, title;
commit;

\echo '--- Alice rimuove Bruno (atteso: 1 riga) ---'
begin;
set local role authenticated;
set local request.jwt.claims = :'claims_alice';
with rimossi as (
    delete from space_members
    where user_id = '22222222-2222-2222-2222-222222222222' and space_id = :'spazio_svapo'
    returning 1)
select count(*) as bruno_rimosso from rimossi;
commit;

\echo '--- Il codice e cambiato da solo (letto come postgres da space_invites; atteso: t) ---'
select code as codice_dopo_rimozione from space_invites where space_id = :'spazio_svapo' \gset
select :'codice_alice' <> :'codice_dopo_rimozione' as codice_cambiato;

\echo '--- Bruno prova a rientrare col vecchio codice (atteso: null, cioe vero in colonna) ---'
begin;
set local role authenticated;
set local request.jwt.claims = :'claims_bruno';
select public.join_space(:'codice_alice') is null as vecchio_codice_respinto;
select count(*) as righe_dello_spazio_viste_da_bruno from spaces where id = :'spazio_svapo';
commit;

\echo '--- Bruno, rimosso, fa UPDATE e DELETE su notes SENZA filtro (atteso: UPDATE 0 e DELETE 0) ---'
begin;
set local role authenticated;
set local request.jwt.claims = :'claims_bruno';
update public.notes set title = 'x';
delete from public.notes;
commit;

\echo '--- La nota e intatta (atteso: 1 riga, titolo Nota di Bruno) ---'
select title, owner_id from public.notes where space_id = :'spazio_svapo';

\echo '--- Le policy di UPDATE e DELETE delle sette tabelle pretendono is_space_member (atteso: 14 righe, tutte t) ---'
select tablename, cmd,
       coalesce(qual like '%is_space_member%', false) as using_ok,
       case when cmd = 'UPDATE' then coalesce(with_check like '%is_space_member%', false) else true end as check_ok
from pg_policies
where schemaname = 'public'
  and tablename in ('notes','collections','collection_items','expenses','recurring_expenses','category_budgets','reviews')
  and cmd in ('UPDATE','DELETE')
order by tablename, cmd;

\echo '--- Alice cambia il codice (atteso: un codice nuovo, diverso dal precedente: t) ---'
begin;
set local role authenticated;
set local request.jwt.claims = :'claims_alice';
select public.rotate_invite_code(:'spazio_svapo') as codice_ruotato \gset
commit;
select :'codice_dopo_rimozione' <> :'codice_ruotato' as codice_diverso, length(:'codice_ruotato') as lunghezza;

\echo '=== 17. Profilo: forma di avatar e nome ==='
\echo '--- Alice mette un avatar http (atteso: ERRORE check) ---'
begin;
set local role authenticated;
set local request.jwt.claims = :'claims_alice';
update profiles set avatar_url = 'http://esempio.it/a.png' where id = '11111111-1111-1111-1111-111111111111';
commit;

\echo '--- Alice mette un avatar https di un altro sito (atteso: ERRORE check) ---'
begin;
set local role authenticated;
set local request.jwt.claims = :'claims_alice';
update profiles set avatar_url = 'https://esempio.it/a.png' where id = '11111111-1111-1111-1111-111111111111';
commit;

\echo '--- Alice mette un avatar https di un sito che finge Google (atteso: ERRORE check) ---'
begin;
set local role authenticated;
set local request.jwt.claims = :'claims_alice';
update profiles set avatar_url = 'https://lh3.googleusercontent.com.esempio.it/a.png' where id = '11111111-1111-1111-1111-111111111111';
commit;

\echo '--- Alice mette una foto Google (atteso: UPDATE 1) ---'
begin;
set local role authenticated;
set local request.jwt.claims = :'claims_alice';
update profiles set avatar_url = 'https://lh3.googleusercontent.com/a/foto=s96-c' where id = '11111111-1111-1111-1111-111111111111';
commit;

\echo '--- Alice mette un nome di 201 caratteri (atteso: ERRORE check) ---'
begin;
set local role authenticated;
set local request.jwt.claims = :'claims_alice';
update profiles set display_name = repeat('a', 201) where id = '11111111-1111-1111-1111-111111111111';
commit;

\echo '--- Un utente nuovo con una foto non Google: la registrazione passa e la foto resta vuota (atteso: t t) ---'
insert into auth.users (id, instance_id, aud, role, email, raw_user_meta_data, created_at, updated_at)
values ('44444444-4444-4444-4444-444444444444','00000000-0000-0000-0000-000000000000','authenticated','authenticated','dario@esempio.it','{"full_name":"Dario","avatar_url":"https://esempio.it/d.png"}'::jsonb, now(), now());
select count(*) = 1 as profilo_creato, bool_and(avatar_url is null) as foto_vuota from profiles where id = '44444444-4444-4444-4444-444444444444';

\echo '=== 18. delete_my_account ==='
insert into auth.users (id, instance_id, aud, role, email, raw_user_meta_data, created_at, updated_at)
values ('33333333-3333-3333-3333-333333333333','00000000-0000-0000-0000-000000000000','authenticated','authenticated','carla@esempio.it','{"full_name":"Carla"}'::jsonb, now(), now());

begin;
set local role authenticated;
set local request.jwt.claims = :'claims_carla';
select public.create_space('Spazio di Carla') as spazio_carla \gset
select public.create_space('Carla da sola') as spazio_carla_sola \gset
select public.invite_code_of(:'spazio_carla') as codice_carla \gset
commit;

\echo '--- Bruno entra nello spazio di Carla (atteso: t) ---'
begin;
set local role authenticated;
set local request.jwt.claims = :'claims_bruno';
select public.join_space(:'codice_carla') is not null as entrato;
commit;

\echo '--- Carla cancella il proprio account (atteso: nessun errore) ---'
begin;
set local role authenticated;
set local request.jwt.claims = :'claims_carla';
select public.delete_my_account();
commit;

\echo '--- Come postgres: Carla non c e piu in auth.users ne in profiles ne come proprietaria di spazi (atteso: 0, 0, 0) ---'
select (select count(*) from auth.users where id = '33333333-3333-3333-3333-333333333333') as utenti,
       (select count(*) from profiles where id = '33333333-3333-3333-3333-333333333333') as profili,
       (select count(*) from spaces where owner_id = '33333333-3333-3333-3333-333333333333') as spazi_suoi;

\echo '--- Lo spazio con Bruno esiste ed e passato a Bruno (atteso: t); quello dove Carla era sola non esiste piu (atteso: 0) ---'
select (select owner_id = '22222222-2222-2222-2222-222222222222' from spaces where id = :'spazio_carla') as passato_a_bruno,
       (select count(*) from spaces where id = :'spazio_carla_sola') as spazio_da_sola_rimasto;

\echo '--- Anon prova a chiamare delete_my_account (atteso: ERRORE di permesso) ---'
begin;
set local role anon;
select public.delete_my_account();
commit;

\echo '=== 19. Chiavi esterne verso auth.users e regola di cancellazione (atteso: nessuna NO ACTION o RESTRICT, che farebbe fallire delete_my_account) ==='
select conrelid::regclass as tabella, conname as vincolo,
       case confdeltype when 'a' then 'NO ACTION' when 'r' then 'RESTRICT' when 'c' then 'CASCADE'
                        when 'n' then 'SET NULL' when 'd' then 'SET DEFAULT' end as alla_cancellazione
from pg_constraint
where contype = 'f' and confrelid = 'auth.users'::regclass
order by 1, 2;

\echo '=== 20. Limiti di dimensione ==='
select id as spazio_personale_alice from spaces
 where owner_id = '11111111-1111-1111-1111-111111111111' and is_personal \gset

\echo '--- Alice crea una collezione con un campo normale nel suo spazio personale (atteso: INSERT 1, un id) ---'
begin;
set local role authenticated;
set local request.jwt.claims = :'claims_alice';
insert into public.collections (space_id, owner_id, name, fields)
values (:'spazio_personale_alice', '11111111-1111-1111-1111-111111111111', 'Collezione limiti',
        jsonb_build_array(jsonb_build_object('key', 'nota', 'label', 'Nota', 'type', 'text')))
returning id as collezione_limiti \gset
commit;
select :'collezione_limiti' as collezione_limiti;

\echo '--- Alice mette in fields un elemento con etichetta di 16001 caratteri (atteso: ERRORE check collections_campo_dimensione) ---'
begin;
set local role authenticated;
set local request.jwt.claims = :'claims_alice';
update public.collections
   set fields = jsonb_build_array(jsonb_build_object('key', 'nota', 'label', repeat('a', 16001), 'type', 'text'))
 where id = :'collezione_limiti';
commit;

\echo '--- Alice inserisce un elemento con un valore di 200000 caratteri (atteso: ERRORE check collection_items_data_dimensione) ---'
begin;
set local role authenticated;
set local request.jwt.claims = :'claims_alice';
insert into public.collection_items (collection_id, space_id, added_by, name, data)
values (:'collezione_limiti', :'spazio_personale_alice', '11111111-1111-1111-1111-111111111111', 'Troppo grande',
        jsonb_build_object('nota', repeat('a', 200000)));
commit;

\echo '--- Alice inserisce un elemento con data piccola (atteso: INSERT 1) ---'
begin;
set local role authenticated;
set local request.jwt.claims = :'claims_alice';
insert into public.collection_items (collection_id, space_id, added_by, name, data)
values (:'collezione_limiti', :'spazio_personale_alice', '11111111-1111-1111-1111-111111111111', 'Piccolo',
        jsonb_build_object('nota', 'ciao'));
commit;

\echo '--- Alice rinomina il suo spazio condiviso in una lettera e 100 spazi (atteso: ERRORE check spaces_name_lunghezza) ---'
begin;
set local role authenticated;
set local request.jwt.claims = :'claims_alice';
update public.spaces set name = 'a' || repeat(' ', 100) where id = :'spazio_svapo';
commit;

\echo '--- Alice inserisce una spesa con descrizione di una lettera e 300 spazi (atteso: ERRORE check expenses_description_lunghezza) ---'
begin;
set local role authenticated;
set local request.jwt.claims = :'claims_alice';
insert into public.expenses (space_id, paid_by, amount, description, category, spent_on)
values (:'spazio_personale_alice', '11111111-1111-1111-1111-111111111111', 10, 'a' || repeat(' ', 300), 'Cibo', current_date);
commit;

\echo '--- Quanti spazi non personali possiede Alice adesso ---'
select count(*) as n from spaces
 where owner_id = '11111111-1111-1111-1111-111111111111' and not is_personal \gset
select :n as spazi_di_alice_prima;

\echo '--- Alice ne crea fino ad arrivare a 50 (atteso: 50 meno i suoi spazi di prima) ---'
begin;
set local role authenticated;
set local request.jwt.claims = :'claims_alice';
select count(*) as spazi_creati from (select public.create_space('Riempimento ' || g) from generate_series(1, 50 - :n) g) t;
commit;

\echo '--- Alice ne crea uno in piu (atteso: ERRORE Puoi avere al massimo 50 spazi tuoi) ---'
begin;
set local role authenticated;
set local request.jwt.claims = :'claims_alice';
select public.create_space('Il cinquantunesimo');
commit;

\echo '--- I dieci vincoli nuovi esistono (atteso: 10 righe) ---'
select conname from pg_constraint
 where conname in ('spaces_name_lunghezza', 'collections_name_lunghezza', 'collection_items_name_lunghezza',
                   'expenses_description_lunghezza', 'expenses_category_lunghezza',
                   'recurring_expenses_description_lunghezza', 'recurring_expenses_category_lunghezza',
                   'category_budgets_category_lunghezza', 'collection_items_data_dimensione',
                   'collections_campo_dimensione')
 order by conname;

\echo '=== FINE ==='
