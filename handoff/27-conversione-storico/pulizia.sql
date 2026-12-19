-- database: Supabase locale (contenitore supabase_db_Eton) - toglie lo stato finto della prova della conversione
-- Senza accenti per attraversare il terminale Windows e psql nel container Linux.
-- Toglie lo spazio finto, l'utente finto e le due tabelle della conversione (riserva e azioni) se esistono.
-- docker exec -i supabase_db_Eton psql -U postgres -d postgres -v ON_ERROR_STOP=1 -f - < G:/Sviluppo/Eton/handoff/27-conversione-storico/pulizia.sql
-- Rieseguibile: se non c'e niente da togliere non fa niente.

begin;

delete from public.card_transfers      where space_id = '00000000-0000-0000-0027-0000000000b1';
delete from public.card_transfer_rules where space_id = '00000000-0000-0000-0027-0000000000b1';
delete from public.expenses            where space_id = '00000000-0000-0000-0027-0000000000b1';
delete from public.recurring_expenses  where space_id = '00000000-0000-0000-0027-0000000000b1';
delete from public.cards               where space_id = '00000000-0000-0000-0027-0000000000b1';
delete from public.space_members       where space_id = '00000000-0000-0000-0027-0000000000b1';
delete from public.spaces              where id = '00000000-0000-0000-0027-0000000000b1';
-- Lo spazio personale che il trigger crea con l'utente va via con l'utente.
delete from auth.users                 where id = '00000000-0000-0000-0027-0000000000a1';

drop table if exists public.conversione_d1_riserva;
drop table if exists public.conversione_d1_azioni;

commit;
