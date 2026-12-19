-- database: Supabase locale (contenitore supabase_db_Eton) - crea lo stato di partenza finto per provare la conversione
-- Senza accenti per attraversare il terminale Windows e psql nel container Linux.
-- Tutti i dati sono inventati (importi e giorni non coincidono con nessun dato vero). Rieseguibile: in testa toglie lo stato finto precedente (e la riserva della conversione).
-- docker exec -i supabase_db_Eton psql -U postgres -d postgres -v ON_ERROR_STOP=1 -f - < G:/Sviluppo/Eton/handoff/27-conversione-storico/stato-finto.sql
--
-- Cosa crea (utente a1, spazio b1):
--   Mediolanum (c1): principale, saldo 1000 al 2026-12-10
--   fondo Satispay (f1): 150 il 27 da settembre, tre ricariche, piu e0e dopo il saldo iniziale della Mediolanum; carta-fondo Satispay (c2) collegata
--   fondo Hype (f2): 120 il 14 da ottobre, due ricariche, piu e0f dopo il saldo iniziale della Mediolanum; NESSUNA carta collegata (prova il ramo segnaposto)
--   due ricariche dal saldo iniziale della Mediolanum in poi: e0e Satispay 150 il 2026-12-12, e0f Hype 120 il 2026-12-19
--   quattro spese pagate dai fondi (due per fondo): una Hype piu vecchia della prima ricarica Hype
--   un trasferimento da fuori verso la carta-fondo Satispay, piu vecchio della prima ricarica Satispay
--   due spese "azioni" (senza fondo ne carta) e due spese normali (una sulla Mediolanum)
-- Giorno d'inizio atteso delle carte nuove (il piu vecchio fra ricarica, spesa del fondo, trasferimento della carta-fondo):
--   Satispay 2026-08-25 (il trasferimento da fuori), Hype 2026-09-30 (la spesa).
-- Saldi di oggi dei fondi: Satispay 618.20 (600 - 18.20 + 36.40), Hype 337.40 (360 - 22.60).
-- Dopo la conversione: e0e ed e0f tolte, i saldi delle carte nuove restano 268.20 e 217.40.

begin;

-- ---------- pulizia dello stato finto precedente ----------
delete from public.card_transfers      where space_id = '00000000-0000-0000-0027-0000000000b1';
delete from public.card_transfer_rules where space_id = '00000000-0000-0000-0027-0000000000b1';
delete from public.expenses            where space_id = '00000000-0000-0000-0027-0000000000b1';
delete from public.recurring_expenses  where space_id = '00000000-0000-0000-0027-0000000000b1';
delete from public.cards               where space_id = '00000000-0000-0000-0027-0000000000b1';
delete from public.space_members       where space_id = '00000000-0000-0000-0027-0000000000b1';
delete from public.spaces              where id = '00000000-0000-0000-0027-0000000000b1';
delete from auth.users                 where id = '00000000-0000-0000-0027-0000000000a1';
drop table if exists public.conversione_d1_riserva;

-- ---------- utente e spazio ----------
-- Il trigger su auth.users crea da solo lo spazio personale dell'utente; lo spazio della prova e un altro.
insert into auth.users (id, email) values
    ('00000000-0000-0000-0027-0000000000a1', 'prova-27@example.invalid');
insert into public.spaces (id, name, owner_id) values
    ('00000000-0000-0000-0027-0000000000b1', 'Prova conversione', '00000000-0000-0000-0027-0000000000a1');
insert into public.space_members (space_id, user_id) values
    ('00000000-0000-0000-0027-0000000000b1', '00000000-0000-0000-0027-0000000000a1')
on conflict do nothing;

-- ---------- ricorrenti-fondo ----------
insert into public.recurring_expenses
    (id, space_id, paid_by, amount, description, category, day_of_month, starts_on, materialized_through, is_fund) values
    ('00000000-0000-0000-0027-0000000000f1', '00000000-0000-0000-0027-0000000000b1', '00000000-0000-0000-0027-0000000000a1',
     150, 'Satispay', 'Altro', 27, '2026-09-01', '2026-11', true),
    ('00000000-0000-0000-0027-0000000000f2', '00000000-0000-0000-0027-0000000000b1', '00000000-0000-0000-0027-0000000000a1',
     120, 'Hype', 'Altro', 14, '2026-10-01', '2026-11', true);

-- ---------- carte ----------
-- c1 Mediolanum principale; c2 la carta-fondo di Satispay (nessuna carta per Hype).
insert into public.cards (id, space_id, created_by, name, opening_balance, opening_balance_on, is_primary) values
    ('00000000-0000-0000-0027-0000000000c1', '00000000-0000-0000-0027-0000000000b1', '00000000-0000-0000-0027-0000000000a1',
     'Mediolanum', 1000, '2026-12-10', true);
insert into public.cards (id, space_id, created_by, name, opening_balance, opening_balance_on, fund_id) values
    ('00000000-0000-0000-0027-0000000000c2', '00000000-0000-0000-0027-0000000000b1', '00000000-0000-0000-0027-0000000000a1',
     'Satispay', 0, '2026-09-01', '00000000-0000-0000-0027-0000000000f1');

-- ---------- ricariche (occorrenze delle ricorrenti-fondo) ----------
insert into public.expenses
    (id, space_id, paid_by, amount, description, category, spent_on, recurring_id, recurring_period) values
    ('00000000-0000-0000-0027-000000000e01', '00000000-0000-0000-0027-0000000000b1', '00000000-0000-0000-0027-0000000000a1',
     150, 'Satispay', 'Altro', '2026-09-27', '00000000-0000-0000-0027-0000000000f1', '2026-09-01'),
    ('00000000-0000-0000-0027-000000000e02', '00000000-0000-0000-0027-0000000000b1', '00000000-0000-0000-0027-0000000000a1',
     150, 'Satispay', 'Altro', '2026-10-27', '00000000-0000-0000-0027-0000000000f1', '2026-10-01'),
    ('00000000-0000-0000-0027-000000000e03', '00000000-0000-0000-0027-0000000000b1', '00000000-0000-0000-0027-0000000000a1',
     150, 'Satispay', 'Altro', '2026-11-27', '00000000-0000-0000-0027-0000000000f1', '2026-11-01'),
    ('00000000-0000-0000-0027-000000000e04', '00000000-0000-0000-0027-0000000000b1', '00000000-0000-0000-0027-0000000000a1',
     120, 'Hype', 'Altro', '2026-10-14', '00000000-0000-0000-0027-0000000000f2', '2026-10-01'),
    ('00000000-0000-0000-0027-000000000e05', '00000000-0000-0000-0027-0000000000b1', '00000000-0000-0000-0027-0000000000a1',
     120, 'Hype', 'Altro', '2026-11-14', '00000000-0000-0000-0027-0000000000f2', '2026-11-01');

-- Due ricariche datate dal saldo iniziale della Mediolanum (2026-12-10) in poi: la conversione le toglie senza
-- trasferimento, e al loro posto ci pensa il passaggio automatico. e0e (Satispay, il 12) non coincide con nessun
-- passaggio automatico; e0f (Hype, il 19) coincide con quello di Hype se oggi e il 19.
insert into public.expenses
    (id, space_id, paid_by, amount, description, category, spent_on, recurring_id, recurring_period) values
    ('00000000-0000-0000-0027-000000000e0e', '00000000-0000-0000-0027-0000000000b1', '00000000-0000-0000-0027-0000000000a1',
     150, 'Satispay', 'Altro', '2026-12-12', '00000000-0000-0000-0027-0000000000f1', '2026-12-01'),
    ('00000000-0000-0000-0027-000000000e0f', '00000000-0000-0000-0027-0000000000b1', '00000000-0000-0000-0027-0000000000a1',
     120, 'Hype', 'Altro', '2026-12-19', '00000000-0000-0000-0027-0000000000f2', '2026-12-01');

-- ---------- spese pagate dai fondi ----------
-- Una delle Hype (e08) e datata prima della prima ricarica Hype (2026-10-14): il giorno d'inizio di Hype e la sua data.
insert into public.expenses
    (id, space_id, paid_by, amount, description, category, spent_on, fund_id) values
    ('00000000-0000-0000-0027-000000000e06', '00000000-0000-0000-0027-0000000000b1', '00000000-0000-0000-0027-0000000000a1',
     11.35, 'Spesa finta uno', 'Altro', '2026-09-29', '00000000-0000-0000-0027-0000000000f1'),
    ('00000000-0000-0000-0027-000000000e07', '00000000-0000-0000-0027-0000000000b1', '00000000-0000-0000-0027-0000000000a1',
     6.85, 'Spesa finta due', 'Altro', '2026-11-26', '00000000-0000-0000-0027-0000000000f1'),
    ('00000000-0000-0000-0027-000000000e08', '00000000-0000-0000-0027-0000000000b1', '00000000-0000-0000-0027-0000000000a1',
     18.65, 'Spesa finta tre', 'Altro', '2026-09-30', '00000000-0000-0000-0027-0000000000f2'),
    ('00000000-0000-0000-0027-000000000e09', '00000000-0000-0000-0027-0000000000b1', '00000000-0000-0000-0027-0000000000a1',
     3.95, 'Spesa finta quattro', 'Altro', '2026-11-13', '00000000-0000-0000-0027-0000000000f2');

-- ---------- trasferimento manuale da fuori verso la carta-fondo ----------
-- Datato prima della prima ricarica Satispay (2026-09-27): il giorno d'inizio di Satispay e la sua data.
insert into public.card_transfers (id, space_id, from_card_id, to_card_id, amount, transferred_on, note, created_by) values
    ('00000000-0000-0000-0027-000000000d01', '00000000-0000-0000-0027-0000000000b1', null,
     '00000000-0000-0000-0027-0000000000c2', 36.40, '2026-08-25', 'Da fuori finto', '00000000-0000-0000-0027-0000000000a1');

-- ---------- due acquisti di azioni (descrizioni inventate, come in azioni-finte.sql), una spesa normale senza carta, una sulla Mediolanum ----------
insert into public.expenses
    (id, space_id, paid_by, amount, description, category, spent_on, card_id) values
    ('00000000-0000-0000-0027-000000000e0a', '00000000-0000-0000-0027-0000000000b1', '00000000-0000-0000-0027-0000000000a1',
     117, 'Azione finta alfa', 'Altro', '2026-11-10', null),
    ('00000000-0000-0000-0027-000000000e0b', '00000000-0000-0000-0027-0000000000b1', '00000000-0000-0000-0027-0000000000a1',
     83, 'Azione finta beta', 'Altro', '2026-11-17', null),
    ('00000000-0000-0000-0027-000000000e0c', '00000000-0000-0000-0027-0000000000b1', '00000000-0000-0000-0027-0000000000a1',
     14.20, 'Spesa finta senza carta', 'Altro', '2026-10-27', null),
    ('00000000-0000-0000-0027-000000000e0d', '00000000-0000-0000-0027-0000000000b1', '00000000-0000-0000-0027-0000000000a1',
     28.40, 'Spesa finta Mediolanum', 'Altro', '2026-12-13', '00000000-0000-0000-0027-0000000000c1');

commit;

select 'stato finto creato' as esito,
       (select count(*) from public.cards where space_id = '00000000-0000-0000-0027-0000000000b1') as carte,
       (select count(*) from public.expenses where space_id = '00000000-0000-0000-0027-0000000000b1') as spese,
       (select count(*) from public.recurring_expenses where space_id = '00000000-0000-0000-0027-0000000000b1') as ricorrenti,
       (select count(*) from public.card_transfers where space_id = '00000000-0000-0000-0027-0000000000b1') as trasferimenti;
