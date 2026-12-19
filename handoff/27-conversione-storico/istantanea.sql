-- database: Supabase locale (contenitore supabase_db_Eton) - istantanea dello stato dello spazio finto, sola lettura
-- Senza accenti per attraversare il terminale Windows e psql nel container Linux.
-- Output deterministico (righe ordinate, nessun timestamp): si confronta con diff.
--   istantanea prima della prova = istantanea dopo la prova;
--   istantanea prima della conversione = istantanea dopo il ritorno indietro.
-- Mai version ne updated_at: i trigger li fanno crescere a ogni update e il ritorno indietro non puo rimetterli.
-- docker exec -i supabase_db_Eton psql -U postgres -d postgres -v ON_ERROR_STOP=1 -f - < G:/Sviluppo/Eton/handoff/27-conversione-storico/istantanea.sql

\echo == conteggi
select 'cards' as tabella, count(*) as righe, coalesce(sum(opening_balance), 0) as somma from public.cards where space_id = '00000000-0000-0000-0027-0000000000b1'
union all select 'expenses', count(*), coalesce(sum(amount), 0) from public.expenses where space_id = '00000000-0000-0000-0027-0000000000b1'
union all select 'card_transfers', count(*), coalesce(sum(amount), 0) from public.card_transfers where space_id = '00000000-0000-0000-0027-0000000000b1'
union all select 'card_transfer_rules', count(*), coalesce(sum(amount), 0) from public.card_transfer_rules where space_id = '00000000-0000-0000-0027-0000000000b1'
union all select 'recurring_expenses', count(*), coalesce(sum(amount), 0) from public.recurring_expenses where space_id = '00000000-0000-0000-0027-0000000000b1'
order by 1;

\echo == cards
select id, name, kind, parent_id, is_primary, archived, fund_id, opening_balance, opening_balance_on, created_by
  from public.cards
 where space_id = '00000000-0000-0000-0027-0000000000b1'
 order by name, kind, id;

\echo == expenses
select id, amount, description, category, kind, fund_id, card_id, recurring_id, recurring_period, spent_on, paid_by
  from public.expenses
 where space_id = '00000000-0000-0000-0027-0000000000b1'
 order by spent_on, id;

\echo == card_transfers
select id, from_card_id, to_card_id, amount, transferred_on, note, created_by, rule_id, rule_period
  from public.card_transfers
 where space_id = '00000000-0000-0000-0027-0000000000b1'
 order by transferred_on, id;

\echo == card_transfer_rules
select id, from_card_id, to_card_id, mode, amount, cadence, day_of_month, weekday, interval_weeks, starts_on, note, materialized_through, created_by
  from public.card_transfer_rules
 where space_id = '00000000-0000-0000-0027-0000000000b1'
 order by starts_on, id;

\echo == recurring_expenses
select id, amount, description, day_of_month, starts_on, ends_on, materialized_through, card_id, is_fund, kind, paid_by
  from public.recurring_expenses
 where space_id = '00000000-0000-0000-0027-0000000000b1'
 order by id;
