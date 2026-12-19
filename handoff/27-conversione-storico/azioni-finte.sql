-- database: Supabase locale (contenitore supabase_db_Eton) - da lanciare dopo stato-finto.sql e prima della prova della conversione
-- Come lo script personale delle azioni, ma con due descrizioni inventate dello stato finto. Nessun dato personale.
-- docker exec -i supabase_db_Eton psql -U postgres -d postgres -v ON_ERROR_STOP=1 -f - < G:/Sviluppo/Eton/handoff/27-conversione-storico/azioni-finte.sql
-- Rieseguibile.

create table if not exists public.conversione_d1_azioni (
    descrizione text not null primary key
);

alter table public.conversione_d1_azioni enable row level security;
revoke all on public.conversione_d1_azioni from anon, authenticated;

insert into public.conversione_d1_azioni (descrizione) values
    ('Azione finta alfa'),
    ('Azione finta beta')
on conflict do nothing;

select descrizione from public.conversione_d1_azioni order by descrizione;
