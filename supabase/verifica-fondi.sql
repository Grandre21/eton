-- =====================================================================================
-- Eton -- verifica dei fondi dopo 20261216100000_fondi.sql.
-- Collauda privilegi, spese segnate da un fondo (stesso spazio, altro pagante), collegamento
-- aggiunto in un secondo momento, fondo spento e riacceso con le spese che restano collegate,
-- e i rifiuti: fondo che non e un fondo, fondo di un altro spazio, entrata, occorrenza di una
-- ricorrente, fondo su un'entrata o su un piano a rate, spesa nuova verso un fondo spento.
-- Collauda anche che la regola-fondo si cancelli (senza ricariche scritte) staccando le spese
-- collegate, che tornano a contare nel mese, e che delete_my_account() di chi ha un fondo usato
-- da un altro membro riesca (lo spazio passa a Bruno, le spese di Bruno restano staccate).
-- Utenti finti in auth.users, impersonati con set local request.jwt.claims.
-- QUESTO SCRIPT DEVE PRODURRE ESATTAMENTE 8 ERRORI: le sezioni 4a, 4b, 4c, 4d, 4e, 4f, 4g, 4i.
-- Ogni errore ha una transazione propria con rollback. La 4h e un caso riuscito, non un errore.
-- La sezione 6 cancella l'account di Alice: sta in fondo.
-- Come si esegue (sul database locale, senza reset: la migration e idempotente):
-- docker exec -i supabase_db_Eton psql -U postgres -d postgres -f - < supabase/migrations/20261216100000_fondi.sql
-- docker exec -i supabase_db_Eton psql -U postgres -d postgres -f - < supabase/verifica-fondi.sql
-- Gli utenti sono diversi da quelli degli altri script di verifica: possono girare uno dopo l'altro.
-- Lo script e rieseguibile: in testa cancella gli utenti finti e, a cascata, quello che avevano creato.
-- Senza accenti per attraversare il terminale Windows e psql nel container Linux.
-- =====================================================================================

\set ON_ERROR_STOP off
\pset pager off

\set claims_alice '{"sub":"f1100000-0000-0000-0000-000000000001","role":"authenticated"}'
\set claims_bruno '{"sub":"f2200000-0000-0000-0000-000000000002","role":"authenticated"}'
\set claims_carla '{"sub":"f3300000-0000-0000-0000-000000000003","role":"authenticated"}'

-- Pulizia di una esecuzione precedente: le cascate tolgono spazi, ricorrenti e spese.
delete from auth.users where id in ('f1100000-0000-0000-0000-000000000001','f2200000-0000-0000-0000-000000000002','f3300000-0000-0000-0000-000000000003');

\echo '=== 1. Privilegi (atteso: is_fund INSERT t e UPDATE t; fund_id INSERT t e UPDATE t; anon SELECT su expenses f; EXECUTE di check_expense_fund per authenticated f) ==='
select has_column_privilege('authenticated','public.recurring_expenses','is_fund','INSERT') as is_fund_ins,
       has_column_privilege('authenticated','public.recurring_expenses','is_fund','UPDATE') as is_fund_upd,
       has_column_privilege('authenticated','public.expenses','fund_id','INSERT') as fund_id_ins,
       has_column_privilege('authenticated','public.expenses','fund_id','UPDATE') as fund_id_upd,
       has_table_privilege('anon','public.expenses','SELECT') as anon_select,
       has_function_privilege('authenticated','public.check_expense_fund()','EXECUTE') as check_auth;

\echo '=== 2. Preparazione (atteso: 3 utenti, Alice proprietaria e Bruno nello spazio condiviso, Carla nel suo; 2 ricorrenti di Alice, 1 di Carla) ==='
insert into auth.users (id, instance_id, aud, role, email, raw_user_meta_data, created_at, updated_at)
values ('f1100000-0000-0000-0000-000000000001','00000000-0000-0000-0000-000000000000','authenticated','authenticated','alice-fondi@esempio.it','{"full_name":"Alice Fondi"}'::jsonb,now(),now()),
       ('f2200000-0000-0000-0000-000000000002','00000000-0000-0000-0000-000000000000','authenticated','authenticated','bruno-fondi@esempio.it','{"full_name":"Bruno Fondi"}'::jsonb,now(),now()),
       ('f3300000-0000-0000-0000-000000000003','00000000-0000-0000-0000-000000000000','authenticated','authenticated','carla-fondi@esempio.it','{"full_name":"Carla Fondi"}'::jsonb,now(),now());

\echo '=== Alice crea lo spazio (atteso: uno spazio) ==='
begin;
set local role authenticated;
set local request.jwt.claims = :'claims_alice';
select public.create_space('Fondi condivisi') as condiviso \gset
commit;
-- Fuori RLS: chi entra non legge il codice prima di entrare.
select code as codice from public.space_invites where space_id = :'condiviso' \gset

\echo '=== Bruno entra (atteso: uno spazio) ==='
begin;
set local role authenticated;
set local request.jwt.claims = :'claims_bruno';
select public.join_space(:'codice') as bruno_entrato;
commit;

\echo '=== Carla crea il suo spazio (atteso: uno spazio) ==='
begin;
set local role authenticated;
set local request.jwt.claims = :'claims_carla';
select public.create_space('Spazio Carla fondi') as spazio_carla \gset
commit;

\echo '=== Alice crea la ricarica Satispay (fondo) e Affitto (normale) (atteso: 2 righe, is_fund t e f) ==='
begin;
set local role authenticated;
set local request.jwt.claims = :'claims_alice';
insert into public.recurring_expenses (id, space_id, paid_by, amount, description, category, every_months, day_of_month, starts_on, is_fund)
values ('fa000000-0000-0000-0000-000000000001', :'condiviso', 'f1100000-0000-0000-0000-000000000001', 100.00, 'Ricarica Satispay', 'Altro', 1, 1, '2026-12-01', true),
       ('fa000000-0000-0000-0000-000000000002', :'condiviso', 'f1100000-0000-0000-0000-000000000001', 600.00, 'Affitto', 'Casa', 1, 5, '2026-12-01', false)
returning description, is_fund;
commit;

\echo '=== Carla crea il suo fondo (atteso: 1 riga, is_fund t) ==='
begin;
set local role authenticated;
set local request.jwt.claims = :'claims_carla';
insert into public.recurring_expenses (id, space_id, paid_by, amount, description, category, every_months, day_of_month, starts_on, is_fund)
values ('fa000000-0000-0000-0000-000000000003', :'spazio_carla', 'f3300000-0000-0000-0000-000000000003', 50.00, 'Fondo di Carla', 'Altro', 1, 1, '2026-12-01', true)
returning description, is_fund;
commit;

\echo '=== 3a. Bruno segna una spesa dal fondo di Alice (atteso: 1 riga con fund_id del fondo) ==='
begin;
set local role authenticated;
set local request.jwt.claims = :'claims_bruno';
insert into public.expenses (id, space_id, paid_by, amount, description, category, spent_on, fund_id)
values ('fb000000-0000-0000-0000-000000000001', :'condiviso', 'f2200000-0000-0000-0000-000000000002', 12.50, 'Caffe da Satispay', 'Ristoranti', '2026-12-03', 'fa000000-0000-0000-0000-000000000001')
returning description, fund_id;
commit;

\echo '=== 3b. Alice segna una spesa senza fondo, poi le collega il fondo (atteso: 1 riga con fund_id null, poi 1 riga con fund_id del fondo e versione 2) ==='
begin;
set local role authenticated;
set local request.jwt.claims = :'claims_alice';
insert into public.expenses (id, space_id, paid_by, amount, description, category, spent_on)
values ('fb000000-0000-0000-0000-000000000002', :'condiviso', 'f1100000-0000-0000-0000-000000000001', 30.00, 'Cena', 'Ristoranti', '2026-12-04')
returning description, fund_id;
update public.expenses set fund_id = 'fa000000-0000-0000-0000-000000000001'
 where id = 'fb000000-0000-0000-0000-000000000002'
returning description, fund_id, version;
commit;

\echo '=== 3c. Alice spegne il fondo (atteso: 1 riga con is_fund f; poi le 2 spese restano con fund_id) ==='
begin;
set local role authenticated;
set local request.jwt.claims = :'claims_alice';
update public.recurring_expenses set is_fund = false where id = 'fa000000-0000-0000-0000-000000000001' returning description, is_fund;
select count(*) as spese_ancora_collegate from public.expenses where fund_id = 'fa000000-0000-0000-0000-000000000001';
commit;

\echo '=== 3d. Alice cambia l importo di una spesa collegata al fondo spento (atteso: 1 riga con importo 35.00, fund_id ancora presente) ==='
begin;
set local role authenticated;
set local request.jwt.claims = :'claims_alice';
update public.expenses set amount = 35.00 where id = 'fb000000-0000-0000-0000-000000000002' returning description, amount, fund_id;
commit;

\echo '=== 3e. Alice riaccende il fondo (atteso: 1 riga con is_fund t) ==='
begin;
set local role authenticated;
set local request.jwt.claims = :'claims_alice';
update public.recurring_expenses set is_fund = true where id = 'fa000000-0000-0000-0000-000000000001' returning description, is_fund;
commit;

\echo '=== 4a. Spesa nuova verso Affitto, che non e un fondo (atteso: ERRORE Il fondo scelto non c e piu) ==='
begin;
set local role authenticated;
set local request.jwt.claims = :'claims_alice';
insert into public.expenses (id, space_id, paid_by, amount, description, category, spent_on, fund_id)
values (gen_random_uuid(), :'condiviso', 'f1100000-0000-0000-0000-000000000001', 5.00, 'Verso affitto', 'Altro', '2026-12-05', 'fa000000-0000-0000-0000-000000000002');
rollback;

\echo '=== 4b. Spesa nuova verso il fondo di Carla, di un altro spazio (atteso: ERRORE Il fondo scelto non c e piu) ==='
begin;
set local role authenticated;
set local request.jwt.claims = :'claims_alice';
insert into public.expenses (id, space_id, paid_by, amount, description, category, spent_on, fund_id)
values (gen_random_uuid(), :'condiviso', 'f1100000-0000-0000-0000-000000000001', 5.00, 'Verso fondo altrui', 'Altro', '2026-12-05', 'fa000000-0000-0000-0000-000000000003');
rollback;

\echo '=== 4c. Un entrata con fund_id (atteso: ERRORE check expenses_fondo_solo_spese_a_mano) ==='
begin;
set local role authenticated;
set local request.jwt.claims = :'claims_alice';
insert into public.expenses (id, space_id, paid_by, amount, description, category, spent_on, kind, fund_id)
values (gen_random_uuid(), :'condiviso', 'f1100000-0000-0000-0000-000000000001', 5.00, 'Entrata da fondo', 'Rimborso', '2026-12-05', 'income', 'fa000000-0000-0000-0000-000000000001');
rollback;

\echo '=== 4d. Un occorrenza di una ricorrente con fund_id (atteso: ERRORE check expenses_fondo_solo_spese_a_mano) ==='
begin;
set local role authenticated;
set local request.jwt.claims = :'claims_alice';
insert into public.expenses (id, space_id, paid_by, amount, description, category, spent_on, recurring_id, recurring_period, fund_id)
values (gen_random_uuid(), :'condiviso', 'f1100000-0000-0000-0000-000000000001', 600.00, 'Affitto da fondo', 'Casa', '2026-12-05', 'fa000000-0000-0000-0000-000000000002', '2026-12-01', 'fa000000-0000-0000-0000-000000000001');
rollback;

\echo '=== 4e. Update del fund_id di una spesa verso Affitto (atteso: ERRORE Il fondo scelto non c e piu) ==='
begin;
set local role authenticated;
set local request.jwt.claims = :'claims_alice';
update public.expenses set fund_id = 'fa000000-0000-0000-0000-000000000002' where id = 'fb000000-0000-0000-0000-000000000002';
rollback;

\echo '=== 4f. Un entrata ricorrente marcata come fondo (atteso: ERRORE check recurring_expenses_fondo_solo_spese) ==='
begin;
set local role authenticated;
set local request.jwt.claims = :'claims_alice';
insert into public.recurring_expenses (id, space_id, paid_by, amount, description, category, every_months, day_of_month, starts_on, kind, is_fund)
values (gen_random_uuid(), :'condiviso', 'f1100000-0000-0000-0000-000000000001', 1000.00, 'Stipendio fondo', 'Stipendio', 1, 27, '2026-12-01', 'income', true);
rollback;

\echo '=== 4g. Un piano a rate marcato come fondo (atteso: ERRORE check recurring_expenses_fondo_solo_spese) ==='
begin;
set local role authenticated;
set local request.jwt.claims = :'claims_alice';
insert into public.recurring_expenses (id, space_id, paid_by, amount, description, category, every_months, day_of_month, starts_on, installments, plan_total, is_fund)
values (gen_random_uuid(), :'condiviso', 'f1100000-0000-0000-0000-000000000001', 10.00, 'Rate fondo', 'Altro', 1, 10, '2026-12-01', 3, 30.00, true);
rollback;

\echo '=== 4h. Alice crea un fondo mai ricaricato, Bruno ci collega una spesa (atteso: 1 riga con il fondo, poi 1 riga con fund_id del fondo) ==='
begin;
set local role authenticated;
set local request.jwt.claims = :'claims_alice';
insert into public.recurring_expenses (id, space_id, paid_by, amount, description, category, every_months, day_of_month, starts_on, is_fund)
values ('fa000000-0000-0000-0000-000000000004', :'condiviso', 'f1100000-0000-0000-0000-000000000001', 20.00, 'Fondo futuro', 'Altro', 1, 1, '2027-06-01', true)
returning description, is_fund, materialized_through;
commit;
begin;
set local role authenticated;
set local request.jwt.claims = :'claims_bruno';
insert into public.expenses (id, space_id, paid_by, amount, description, category, spent_on, fund_id)
values ('fb000000-0000-0000-0000-000000000003', :'condiviso', 'f2200000-0000-0000-0000-000000000002', 7.00, 'Spesa da fondo futuro', 'Altro', '2026-12-06', 'fa000000-0000-0000-0000-000000000004')
returning description, fund_id;
commit;

\echo '=== 4h. Alice cancella quel fondo (atteso: 1 riga cancellata, NESSUN errore; poi la spesa di Bruno resta con fund_id null) ==='
begin;
set local role authenticated;
set local request.jwt.claims = :'claims_alice';
delete from public.recurring_expenses where id = 'fa000000-0000-0000-0000-000000000004' returning description;
select description, amount, fund_id from public.expenses where id = 'fb000000-0000-0000-0000-000000000003';
commit;

\echo '=== 4i. Spesa nuova verso il fondo mentre e spento (atteso: ERRORE Il fondo scelto non c e piu) ==='
begin;
set local role authenticated;
set local request.jwt.claims = :'claims_alice';
update public.recurring_expenses set is_fund = false where id = 'fa000000-0000-0000-0000-000000000001';
insert into public.expenses (id, space_id, paid_by, amount, description, category, spent_on, fund_id)
values (gen_random_uuid(), :'condiviso', 'f1100000-0000-0000-0000-000000000001', 5.00, 'Verso fondo spento', 'Altro', '2026-12-05', 'fa000000-0000-0000-0000-000000000001');
rollback;

\echo '=== 5. Spese con fund_id dello spazio di Alice (atteso: Caffe da Satispay 12.50 e Cena 35.00, entrambe con is_fund t) ==='
begin;
set local role authenticated;
set local request.jwt.claims = :'claims_alice';
select e.description, e.amount, r.description as fondo, r.is_fund
  from public.expenses e
  join public.recurring_expenses r on r.id = e.fund_id
 where e.space_id = :'condiviso' and e.fund_id is not null
 order by e.description;
commit;

\echo '=== 6a. Alice cancella il suo account, con un fondo usato da Bruno (atteso: nessun errore, delete_my_account torna senza righe) ==='
begin;
set local role authenticated;
set local request.jwt.claims = :'claims_alice';
select public.delete_my_account();
commit;

\echo '=== 6b. Dopo (atteso: proprietario dello spazio Bruno t; Alice senza utente, ricorrenti e spese: 0, 0, 0; spesa di Bruno Caffe da Satispay con fund_id null) ==='
select (select owner_id from public.spaces where id = :'condiviso') = 'f2200000-0000-0000-0000-000000000002' as proprietario_bruno,
       (select count(*) from auth.users where id = 'f1100000-0000-0000-0000-000000000001') as utente_alice,
       (select count(*) from public.recurring_expenses where paid_by = 'f1100000-0000-0000-0000-000000000001') as ricorrenti_alice,
       (select count(*) from public.expenses where paid_by = 'f1100000-0000-0000-0000-000000000001') as spese_alice;
select description, amount, fund_id from public.expenses where id = 'fb000000-0000-0000-0000-000000000001';

\echo '=== 7. Pulizia: spazi eliminati (atteso: 2 righe, il condiviso ora di Bruno e quello di Carla) ==='
begin;
set local role authenticated;
set local request.jwt.claims = :'claims_bruno';
delete from public.spaces where id = :'condiviso' returning id;
commit;
begin;
set local role authenticated;
set local request.jwt.claims = :'claims_carla';
delete from public.spaces where id = :'spazio_carla' returning id;
commit;

\echo '=== 8. FINE. Riepilogo di cosa doveva succedere ==='
\echo '1: is_fund e fund_id INSERT t e UPDATE t, anon SELECT f, check_expense_fund authenticated f'
\echo '2: tre utenti e due spazi, due ricorrenti di Alice e una di Carla'
\echo '3a-3e: spesa da fondo di Bruno, collegamento aggiunto da Alice, fondo spento con le spese che restano collegate, importo cambiato sul fondo spento, fondo riacceso'
\echo '4a-4i: otto ERRORI (non fondo, altro spazio, entrata, occorrenza, update verso non fondo, fondo entrata, fondo a rate, fondo spento); 4h riuscita: fondo mai ricaricato cancellato, spesa staccata'
\echo '5: due spese collegate al fondo; 6: delete_my_account di Alice riesce, spazio a Bruno, spesa di Bruno staccata; 7: spazi cancellati'
\echo 'QUESTO SCRIPT DEVE PRODURRE ESATTAMENTE 8 ERRORI: le sezioni 4a, 4b, 4c, 4d, 4e, 4f, 4g, 4i.'
