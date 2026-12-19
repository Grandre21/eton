-- database: Supabase locale (postgres, porta 54322 o quella configurata) - da lanciare dopo la migration 20261219200000_carta_ricorrenti.sql
-- Senza accenti per attraversare il terminale Windows e psql nel container Linux.
-- Scrive solo dentro una transazione che finisce in rollback: nessun dato resta. Ogni riga e "controllo | esito": tutte devono dire ok.
-- Come si esegue (sul database locale, senza reset: la migration e idempotente):
-- docker exec -i supabase_db_Eton psql -U postgres -d postgres -v ON_ERROR_STOP=1 -f - < supabase/migrations/20261219200000_carta_ricorrenti.sql
-- docker exec -i supabase_db_Eton psql -U postgres -d postgres -v ON_ERROR_STOP=1 -f - < handoff/25-carta-sulle-ricorrenti/verifica-carta-ricorrenti.sql
-- Gira come postgres (salta la RLS, ma vincoli e trigger scattano) tranne le prove 30-35, che girano col ruolo authenticated.
-- Un rifiuto e "ok" solo se il messaggio o il vincolo e quello atteso.

begin;

create temp table esiti (controllo text, esito text);

-- Due utenti (il trigger su auth.users crea da solo lo spazio personale di ciascuno), tre spazi: b1 e b2 del primo, b3 del secondo.
insert into auth.users (id, email) values
    ('00000000-0000-0000-0025-0000000000a1', 'verifica-carta-ricorrenti@example.invalid'),
    ('00000000-0000-0000-0025-0000000000a2', 'verifica-carta-ricorrenti-altro@example.invalid');
insert into public.spaces (id, name, owner_id) values
    ('00000000-0000-0000-0025-0000000000b1', 'Prova uno', '00000000-0000-0000-0025-0000000000a1'),
    ('00000000-0000-0000-0025-0000000000b2', 'Prova due', '00000000-0000-0000-0025-0000000000a1'),
    ('00000000-0000-0000-0025-0000000000b3', 'Prova altrui', '00000000-0000-0000-0025-0000000000a2');
insert into public.space_members (space_id, user_id)
values ('00000000-0000-0000-0025-0000000000b1', '00000000-0000-0000-0025-0000000000a1')
on conflict do nothing;

-- f1: la ricorrente-fondo che alimenta la carta c3.
insert into public.recurring_expenses (id, space_id, paid_by, amount, description, category, day_of_month, starts_on, is_fund)
values ('00000000-0000-0000-0025-0000000000f1', '00000000-0000-0000-0025-0000000000b1',
        '00000000-0000-0000-0025-0000000000a1', 10, 'Fondo di prova', 'Altro', 1, '2026-01-01', true);

-- c1 normale; c2 archiviata; c3 carta-fondo; c4 e c5 normali (c4 si archivia nella prova 08, c5 si cancella nella prova 12);
-- c7 in un altro spazio (b2); c8 nello spazio altrui (b3); c9 e una sezione (risparmio) sotto c1; d1 e una carta di
-- pagamento che la prova 15 converte in sezione.
insert into public.cards (id, space_id, name, archived, fund_id) values
    ('00000000-0000-0000-0025-0000000000c1', '00000000-0000-0000-0025-0000000000b1', 'Normale', false, null),
    ('00000000-0000-0000-0025-0000000000c2', '00000000-0000-0000-0025-0000000000b1', 'Archiviata', true, null),
    ('00000000-0000-0000-0025-0000000000c3', '00000000-0000-0000-0025-0000000000b1', 'Fondo', false, '00000000-0000-0000-0025-0000000000f1'),
    ('00000000-0000-0000-0025-0000000000c4', '00000000-0000-0000-0025-0000000000b1', 'Da archiviare', false, null),
    ('00000000-0000-0000-0025-0000000000c5', '00000000-0000-0000-0025-0000000000b1', 'Da cancellare', false, null),
    ('00000000-0000-0000-0025-0000000000c7', '00000000-0000-0000-0025-0000000000b2', 'Altro spazio', false, null),
    ('00000000-0000-0000-0025-0000000000c8', '00000000-0000-0000-0025-0000000000b3', 'Altrui', false, null),
    ('00000000-0000-0000-0025-0000000000d1', '00000000-0000-0000-0025-0000000000b1', 'Da convertire', false, null);
insert into public.cards (id, space_id, name, kind, parent_id) values
    ('00000000-0000-0000-0025-0000000000c9', '00000000-0000-0000-0025-0000000000b1', 'Salvadanaio', 'risparmio', '00000000-0000-0000-0025-0000000000c1');

-- Ricorrenti di partenza: e2 e e4 senza carta; e3 con c4 e e5 con c5 (carte ancora usabili).
insert into public.recurring_expenses (id, space_id, paid_by, amount, description, category, day_of_month, starts_on, card_id) values
    ('00000000-0000-0000-0025-0000000000e2', '00000000-0000-0000-0025-0000000000b1', '00000000-0000-0000-0025-0000000000a1', 10, 'Senza carta due', 'Altro', 1, '2026-01-01', null),
    ('00000000-0000-0000-0025-0000000000e3', '00000000-0000-0000-0025-0000000000b1', '00000000-0000-0000-0025-0000000000a1', 10, 'Con carta da archiviare', 'Altro', 1, '2026-01-01', '00000000-0000-0000-0025-0000000000c4'),
    ('00000000-0000-0000-0025-0000000000e4', '00000000-0000-0000-0025-0000000000b1', '00000000-0000-0000-0025-0000000000a1', 10, 'Senza carta quattro', 'Altro', 1, '2026-01-01', null),
    ('00000000-0000-0000-0025-0000000000e5', '00000000-0000-0000-0025-0000000000b1', '00000000-0000-0000-0025-0000000000a1', 10, 'Con carta da cancellare', 'Altro', 1, '2026-01-01', '00000000-0000-0000-0025-0000000000c5');

-- 01. accettata: ricorrente-spesa con una carta normale dello stesso spazio, e la carta resta scritta.
do $$
declare
    v_carta uuid;
begin
    insert into public.recurring_expenses (id, space_id, paid_by, amount, description, category, day_of_month, starts_on, card_id)
    values ('00000000-0000-0000-0025-0000000000e1', '00000000-0000-0000-0025-0000000000b1', '00000000-0000-0000-0025-0000000000a1',
            10, 'Con carta', 'Altro', 1, '2026-01-01', '00000000-0000-0000-0025-0000000000c1');
    select card_id into v_carta from public.recurring_expenses where id = '00000000-0000-0000-0025-0000000000e1';
    insert into esiti values ('01 accettata: ricorrente-spesa con una carta normale dello stesso spazio',
        case when v_carta = '00000000-0000-0000-0025-0000000000c1' then 'ok' else 'KO: card_id ' || coalesce(v_carta::text, 'null') end);
exception when others then
    insert into esiti values ('01 accettata: ricorrente-spesa con una carta normale dello stesso spazio', 'KO: ' || sqlerrm);
end $$;

-- 02. rifiutata: carta di un altro spazio.
do $$ begin
    insert into public.recurring_expenses (space_id, paid_by, amount, description, category, day_of_month, starts_on, card_id)
    values ('00000000-0000-0000-0025-0000000000b1', '00000000-0000-0000-0025-0000000000a1',
            10, 'Carta altro spazio', 'Altro', 1, '2026-01-01', '00000000-0000-0000-0025-0000000000c7');
    insert into esiti values ('02 rifiutata: carta di un altro spazio', 'KO: accettata');
exception when others then
    insert into esiti values ('02 rifiutata: carta di un altro spazio',
        case when sqlerrm like 'La carta scelta%' then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- 03. rifiutata: carta archiviata.
do $$ begin
    insert into public.recurring_expenses (space_id, paid_by, amount, description, category, day_of_month, starts_on, card_id)
    values ('00000000-0000-0000-0025-0000000000b1', '00000000-0000-0000-0025-0000000000a1',
            10, 'Carta archiviata', 'Altro', 1, '2026-01-01', '00000000-0000-0000-0025-0000000000c2');
    insert into esiti values ('03 rifiutata: carta archiviata', 'KO: accettata');
exception when others then
    insert into esiti values ('03 rifiutata: carta archiviata',
        case when sqlerrm like 'La carta scelta%' then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- 04. rifiutata: carta-fondo.
do $$ begin
    insert into public.recurring_expenses (space_id, paid_by, amount, description, category, day_of_month, starts_on, card_id)
    values ('00000000-0000-0000-0025-0000000000b1', '00000000-0000-0000-0025-0000000000a1',
            10, 'Carta fondo', 'Altro', 1, '2026-01-01', '00000000-0000-0000-0025-0000000000c3');
    insert into esiti values ('04 rifiutata: carta-fondo', 'KO: accettata');
exception when others then
    insert into esiti values ('04 rifiutata: carta-fondo',
        case when sqlerrm like '%alimentata da un fondo%' then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- 05. rifiutata: carta su una ricorrente-fondo (is_fund).
do $$ begin
    insert into public.recurring_expenses (space_id, paid_by, amount, description, category, day_of_month, starts_on, is_fund, card_id)
    values ('00000000-0000-0000-0025-0000000000b1', '00000000-0000-0000-0025-0000000000a1',
            10, 'Fondo con carta', 'Altro', 1, '2026-01-01', true, '00000000-0000-0000-0025-0000000000c1');
    insert into esiti values ('05 rifiutata: carta su una ricorrente is_fund', 'KO: accettata');
exception when others then
    insert into esiti values ('05 rifiutata: carta su una ricorrente is_fund',
        case when sqlerrm like '%recurring_expenses_carta_solo_spese%' then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- 06. rifiutata: carta su una ricorrente kind = income.
do $$ begin
    insert into public.recurring_expenses (space_id, paid_by, amount, description, category, day_of_month, starts_on, kind, card_id)
    values ('00000000-0000-0000-0025-0000000000b1', '00000000-0000-0000-0025-0000000000a1',
            10, 'Entrata con carta', 'Altro', 1, '2026-01-01', 'income', '00000000-0000-0000-0025-0000000000c1');
    insert into esiti values ('06 rifiutata: carta su una ricorrente income', 'KO: accettata');
exception when others then
    insert into esiti values ('06 rifiutata: carta su una ricorrente income',
        case when sqlerrm like '%recurring_expenses_carta_solo_spese%' then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- 07. rifiutato: update che porta card_id su una carta archiviata.
do $$ begin
    update public.recurring_expenses set card_id = '00000000-0000-0000-0025-0000000000c2'
     where id = '00000000-0000-0000-0025-0000000000e2';
    insert into esiti values ('07 rifiutato: update che porta card_id su una carta archiviata', 'KO: accettato');
exception when others then
    insert into esiti values ('07 rifiutato: update che porta card_id su una carta archiviata',
        case when sqlerrm like 'La carta scelta%' then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- 08. accettato: dopo aver archiviato la carta, un update di amount passa e card_id resta.
do $$
declare
    v_carta uuid;
    v_importo numeric;
begin
    update public.cards set archived = true where id = '00000000-0000-0000-0025-0000000000c4';
    update public.recurring_expenses set amount = 20 where id = '00000000-0000-0000-0025-0000000000e3';
    select card_id, amount into v_carta, v_importo from public.recurring_expenses where id = '00000000-0000-0000-0025-0000000000e3';
    insert into esiti values ('08 accettato: update di amount con la carta archiviata, card_id resta',
        case when v_carta = '00000000-0000-0000-0025-0000000000c4' and v_importo = 20 then 'ok'
             else 'KO: card_id ' || coalesce(v_carta::text, 'null') || ' amount ' || coalesce(v_importo::text, 'null') end);
exception when others then
    insert into esiti values ('08 accettato: update di amount con la carta archiviata, card_id resta', 'KO: ' || sqlerrm);
end $$;

-- 09. rifiutato: update che accende is_fund su una ricorrente con carta.
do $$ begin
    update public.recurring_expenses set is_fund = true where id = '00000000-0000-0000-0025-0000000000e1';
    insert into esiti values ('09 rifiutato: update che accende is_fund su una ricorrente con carta', 'KO: accettato');
exception when others then
    insert into esiti values ('09 rifiutato: update che accende is_fund su una ricorrente con carta',
        case when sqlerrm like '%recurring_expenses_carta_solo_spese%' then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- 10. occorrenza di una ricorrente con carta usabile: eredita la carta, senza che l'insert la nomini.
do $$
declare
    v_carta uuid;
begin
    insert into public.expenses (id, space_id, paid_by, amount, description, category, recurring_id, recurring_period)
    values ('00000000-0000-0000-0025-000000000101', '00000000-0000-0000-0025-0000000000b1', '00000000-0000-0000-0025-0000000000a1',
            10, 'Occorrenza con carta', 'Altro', '00000000-0000-0000-0025-0000000000e1', '2026-12-01');
    select card_id into v_carta from public.expenses where id = '00000000-0000-0000-0025-000000000101';
    insert into esiti values ('10 occorrenza di una ricorrente con carta usabile: card_id uguale alla carta',
        case when v_carta = '00000000-0000-0000-0025-0000000000c1' then 'ok' else 'KO: card_id ' || coalesce(v_carta::text, 'null') end);
exception when others then
    insert into esiti values ('10 occorrenza di una ricorrente con carta usabile: card_id uguale alla carta', 'KO: ' || sqlerrm);
end $$;

-- 11. occorrenza di una ricorrente la cui carta e stata archiviata (prova 08): nasce lo stesso, senza carta.
do $$
declare
    v_trovata boolean;
    v_carta uuid;
begin
    insert into public.expenses (id, space_id, paid_by, amount, description, category, recurring_id, recurring_period)
    values ('00000000-0000-0000-0025-000000000102', '00000000-0000-0000-0025-0000000000b1', '00000000-0000-0000-0025-0000000000a1',
            10, 'Occorrenza con carta archiviata', 'Altro', '00000000-0000-0000-0025-0000000000e3', '2026-12-01');
    select true, card_id into v_trovata, v_carta from public.expenses where id = '00000000-0000-0000-0025-000000000102';
    insert into esiti values ('11 occorrenza di una ricorrente con carta archiviata: inserita, card_id null',
        case when v_trovata and v_carta is null then 'ok'
             else 'KO: trovata=' || coalesce(v_trovata::text, 'no') || ' card_id=' || coalesce(v_carta::text, 'null') end);
exception when others then
    insert into esiti values ('11 occorrenza di una ricorrente con carta archiviata: inserita, card_id null', 'KO: ' || sqlerrm);
end $$;

-- 12. occorrenza di una ricorrente senza carta: card_id null.
do $$
declare
    v_trovata boolean;
    v_carta uuid;
begin
    insert into public.expenses (id, space_id, paid_by, amount, description, category, recurring_id, recurring_period)
    values ('00000000-0000-0000-0025-000000000103', '00000000-0000-0000-0025-0000000000b1', '00000000-0000-0000-0025-0000000000a1',
            10, 'Occorrenza senza carta', 'Altro', '00000000-0000-0000-0025-0000000000e4', '2026-12-01');
    select true, card_id into v_trovata, v_carta from public.expenses where id = '00000000-0000-0000-0025-000000000103';
    insert into esiti values ('12 occorrenza di una ricorrente senza carta: card_id null',
        case when v_trovata and v_carta is null then 'ok'
             else 'KO: trovata=' || coalesce(v_trovata::text, 'no') || ' card_id=' || coalesce(v_carta::text, 'null') end);
exception when others then
    insert into esiti values ('12 occorrenza di una ricorrente senza carta: card_id null', 'KO: ' || sqlerrm);
end $$;

-- 13. cancellare la carta (come postgres) lascia la ricorrente con card_id null.
do $$
declare
    v_trovata boolean;
    v_carta uuid;
begin
    delete from public.cards where id = '00000000-0000-0000-0025-0000000000c5';
    select true, card_id into v_trovata, v_carta from public.recurring_expenses where id = '00000000-0000-0000-0025-0000000000e5';
    insert into esiti values ('13 cancellare la carta lascia la ricorrente con card_id null',
        case when v_trovata and v_carta is null then 'ok'
             else 'KO: trovata=' || coalesce(v_trovata::text, 'no') || ' card_id=' || coalesce(v_carta::text, 'null') end);
exception when others then
    insert into esiti values ('13 cancellare la carta lascia la ricorrente con card_id null', 'KO: ' || sqlerrm);
end $$;

-- 14. rifiutata: carta che e una sezione (salvadanaio): la spesa non la accetterebbe, quindi nemmeno la ricorrente.
do $$ begin
    insert into public.recurring_expenses (space_id, paid_by, amount, description, category, day_of_month, starts_on, card_id)
    values ('00000000-0000-0000-0025-0000000000b1', '00000000-0000-0000-0025-0000000000a1',
            10, 'Carta sezione', 'Altro', 1, '2026-01-01', '00000000-0000-0000-0025-0000000000c9');
    insert into esiti values ('14 rifiutata: carta che e una sezione (risparmio)', 'KO: accettata');
exception when others then
    insert into esiti values ('14 rifiutata: carta che e una sezione (risparmio)',
        case when sqlerrm like 'Questa % una sezione%' then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- 15. occorrenza di una ricorrente la cui carta e diventata una sezione dopo il collegamento: nasce lo stesso, senza carta.
do $$
declare
    v_trovata boolean;
    v_carta uuid;
begin
    insert into public.recurring_expenses (id, space_id, paid_by, amount, description, category, day_of_month, starts_on, card_id)
    values ('00000000-0000-0000-0025-0000000000e7', '00000000-0000-0000-0025-0000000000b1', '00000000-0000-0000-0025-0000000000a1',
            10, 'Carta poi sezione', 'Altro', 1, '2026-01-01', '00000000-0000-0000-0025-0000000000d1');
    update public.cards set kind = 'risparmio', parent_id = '00000000-0000-0000-0025-0000000000c1'
     where id = '00000000-0000-0000-0025-0000000000d1';
    insert into public.expenses (id, space_id, paid_by, amount, description, category, recurring_id, recurring_period)
    values ('00000000-0000-0000-0025-000000000105', '00000000-0000-0000-0025-0000000000b1', '00000000-0000-0000-0025-0000000000a1',
            10, 'Occorrenza con carta diventata sezione', 'Altro', '00000000-0000-0000-0025-0000000000e7', '2026-12-01');
    select true, card_id into v_trovata, v_carta from public.expenses where id = '00000000-0000-0000-0025-000000000105';
    insert into esiti values ('15 occorrenza di una ricorrente con carta diventata sezione: inserita, card_id null',
        case when v_trovata and v_carta is null then 'ok'
             else 'KO: trovata=' || coalesce(v_trovata::text, 'no') || ' card_id=' || coalesce(v_carta::text, 'null') end);
exception when others then
    insert into esiti values ('15 occorrenza di una ricorrente con carta diventata sezione: inserita, card_id null', 'KO: ' || sqlerrm);
end $$;

-- Prove 30-35: col ruolo dell'app (authenticated, con la RLS), non come amministratore. L'identita la legge auth.uid()
-- da request.jwt.claims. Il ruolo torna a postgres prima di scrivere in esiti (la tabella temporanea e sua), e nel ramo
-- d'errore lo riporta il rollback del blocco. L'utente di prova e membro di b1, non di b3.

-- 30. accettata: ricorrente con la sua carta nel proprio spazio.
do $$
declare
    v_carta uuid;
begin
    set local role authenticated;
    set local request.jwt.claims = '{"sub":"00000000-0000-0000-0025-0000000000a1","role":"authenticated"}';
    insert into public.recurring_expenses (id, space_id, paid_by, amount, description, category, day_of_month, starts_on, card_id)
    values ('00000000-0000-0000-0025-0000000000e6', '00000000-0000-0000-0025-0000000000b1', '00000000-0000-0000-0025-0000000000a1',
            10, 'Con carta authenticated', 'Altro', 1, '2026-01-01', '00000000-0000-0000-0025-0000000000c1');
    select card_id into v_carta from public.recurring_expenses where id = '00000000-0000-0000-0025-0000000000e6';
    reset role;
    reset request.jwt.claims;
    insert into esiti values ('30 accettata: ricorrente con la sua carta col ruolo authenticated',
        case when v_carta = '00000000-0000-0000-0025-0000000000c1' then 'ok' else 'KO: card_id ' || coalesce(v_carta::text, 'null') end);
exception when others then
    reset role;
    insert into esiti values ('30 accettata: ricorrente con la sua carta col ruolo authenticated', 'KO: ' || sqlerrm);
end $$;

-- 31. rifiutata: ricorrente in uno spazio non suo con una carta non sua. Scatta il trigger (before insert, prima della RLS):
-- non vede la carta di b3 e dice «La carta scelta...». Solo quel messaggio e ok.
do $$ begin
    set local role authenticated;
    set local request.jwt.claims = '{"sub":"00000000-0000-0000-0025-0000000000a1","role":"authenticated"}';
    insert into public.recurring_expenses (space_id, paid_by, amount, description, category, day_of_month, starts_on, card_id)
    values ('00000000-0000-0000-0025-0000000000b3', '00000000-0000-0000-0025-0000000000a1',
            10, 'Carta altrui', 'Altro', 1, '2026-01-01', '00000000-0000-0000-0025-0000000000c8');
    reset role;
    reset request.jwt.claims;
    insert into esiti values ('31 rifiutata: carta di uno spazio non suo col ruolo authenticated', 'KO: accettata');
exception when others then
    reset role;
    insert into esiti values ('31 rifiutata: carta di uno spazio non suo col ruolo authenticated',
        case when sqlerrm like 'La carta scelta%' then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- 32. rifiutata: carta archiviata col ruolo authenticated.
do $$ begin
    set local role authenticated;
    set local request.jwt.claims = '{"sub":"00000000-0000-0000-0025-0000000000a1","role":"authenticated"}';
    insert into public.recurring_expenses (space_id, paid_by, amount, description, category, day_of_month, starts_on, card_id)
    values ('00000000-0000-0000-0025-0000000000b1', '00000000-0000-0000-0025-0000000000a1',
            10, 'Carta archiviata authenticated', 'Altro', 1, '2026-01-01', '00000000-0000-0000-0025-0000000000c2');
    reset role;
    reset request.jwt.claims;
    insert into esiti values ('32 rifiutata: carta archiviata col ruolo authenticated', 'KO: accettata');
exception when others then
    reset role;
    insert into esiti values ('32 rifiutata: carta archiviata col ruolo authenticated',
        case when sqlerrm like 'La carta scelta%' then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- 33. rifiutata: carta su una ricorrente is_fund col ruolo authenticated.
do $$ begin
    set local role authenticated;
    set local request.jwt.claims = '{"sub":"00000000-0000-0000-0025-0000000000a1","role":"authenticated"}';
    insert into public.recurring_expenses (space_id, paid_by, amount, description, category, day_of_month, starts_on, is_fund, card_id)
    values ('00000000-0000-0000-0025-0000000000b1', '00000000-0000-0000-0025-0000000000a1',
            10, 'Fondo con carta authenticated', 'Altro', 1, '2026-01-01', true, '00000000-0000-0000-0025-0000000000c1');
    reset role;
    reset request.jwt.claims;
    insert into esiti values ('33 rifiutata: carta su una ricorrente is_fund col ruolo authenticated', 'KO: accettata');
exception when others then
    reset role;
    insert into esiti values ('33 rifiutata: carta su una ricorrente is_fund col ruolo authenticated',
        case when sqlerrm like '%recurring_expenses_carta_solo_spese%' then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- 34. accettata: occorrenza inserita dal pagante della regola (policy di insert su expenses), che eredita la carta.
do $$
declare
    v_carta uuid;
begin
    set local role authenticated;
    set local request.jwt.claims = '{"sub":"00000000-0000-0000-0025-0000000000a1","role":"authenticated"}';
    insert into public.expenses (id, space_id, paid_by, amount, description, category, recurring_id, recurring_period)
    values ('00000000-0000-0000-0025-000000000104', '00000000-0000-0000-0025-0000000000b1', '00000000-0000-0000-0025-0000000000a1',
            10, 'Occorrenza authenticated', 'Altro', '00000000-0000-0000-0025-0000000000e6', '2026-12-01');
    select card_id into v_carta from public.expenses where id = '00000000-0000-0000-0025-000000000104';
    reset role;
    reset request.jwt.claims;
    insert into esiti values ('34 accettata: occorrenza inserita col ruolo authenticated eredita la carta',
        case when v_carta = '00000000-0000-0000-0025-0000000000c1' then 'ok' else 'KO: card_id ' || coalesce(v_carta::text, 'null') end);
exception when others then
    reset role;
    insert into esiti values ('34 accettata: occorrenza inserita col ruolo authenticated eredita la carta', 'KO: ' || sqlerrm);
end $$;

-- 35. rifiutata: carta che e una sezione col ruolo authenticated.
do $$ begin
    set local role authenticated;
    set local request.jwt.claims = '{"sub":"00000000-0000-0000-0025-0000000000a1","role":"authenticated"}';
    insert into public.recurring_expenses (space_id, paid_by, amount, description, category, day_of_month, starts_on, card_id)
    values ('00000000-0000-0000-0025-0000000000b1', '00000000-0000-0000-0025-0000000000a1',
            10, 'Carta sezione authenticated', 'Altro', 1, '2026-01-01', '00000000-0000-0000-0025-0000000000c9');
    reset role;
    reset request.jwt.claims;
    insert into esiti values ('35 rifiutata: carta che e una sezione col ruolo authenticated', 'KO: accettata');
exception when others then
    reset role;
    insert into esiti values ('35 rifiutata: carta che e una sezione col ruolo authenticated',
        case when sqlerrm like 'Questa % una sezione%' then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- Catalogo.
insert into esiti
select 'FK recurring_expenses_card_id_fkey su cards con on delete set null',
       case when exists (select 1 from pg_constraint k
                          where k.conrelid = 'public.recurring_expenses'::regclass and k.conname = 'recurring_expenses_card_id_fkey'
                            and k.contype = 'f' and k.confdeltype = 'n'
                            and k.confrelid = 'public.cards'::regclass)
            then 'ok' else 'KO' end;

insert into esiti
select 'vincolo recurring_expenses_carta_solo_spese convalidato',
       case when exists (select 1 from pg_constraint k
                          where k.conrelid = 'public.recurring_expenses'::regclass and k.conname = 'recurring_expenses_carta_solo_spese'
                            and k.contype = 'c' and k.convalidated)
            then 'ok' else 'KO' end;

insert into esiti
select 'indice parziale recurring_expenses_card_idx',
       case when exists (select 1 from pg_indexes i
                          where i.schemaname = 'public' and i.tablename = 'recurring_expenses' and i.indexname = 'recurring_expenses_card_idx'
                            and i.indexdef like '%(card_id)%' and i.indexdef like '%WHERE (card_id IS NOT NULL)%')
            then 'ok' else 'KO' end;

insert into esiti
select 'trigger recurring_expenses_carta_valida: before, insert e update di card_id, esegue check_expense_card',
       case when exists (select 1 from pg_trigger t
                          where t.tgrelid = 'public.recurring_expenses'::regclass and t.tgname = 'recurring_expenses_carta_valida'
                            and t.tgfoid = 'public.check_expense_card'::regproc
                            and (t.tgtype & 2) = 2 and (t.tgtype & 4) = 4 and (t.tgtype & 16) = 16
                            and pg_get_triggerdef(t.oid) like '%UPDATE OF card_id%')
            then 'ok' else 'KO' end;

insert into esiti
select 'trigger expenses_carta_dalla_ricorrente: before insert soltanto',
       case when exists (select 1 from pg_trigger t
                          where t.tgrelid = 'public.expenses'::regclass and t.tgname = 'expenses_carta_dalla_ricorrente'
                            and (t.tgtype & 2) = 2 and (t.tgtype & 4) = 4 and (t.tgtype & 16) = 0
                            and pg_get_triggerdef(t.oid) not like '%UPDATE%')
            then 'ok' else 'KO' end;

insert into esiti
select 'trigger expenses_carta_dalla_ricorrente ordinato prima di expenses_carta_valida',
       case when exists (select 1
                           from pg_trigger a
                           join pg_trigger b on b.tgrelid = a.tgrelid
                          where a.tgrelid = 'public.expenses'::regclass
                            and a.tgname = 'expenses_carta_dalla_ricorrente'
                            and b.tgname = 'expenses_carta_valida'
                            and a.tgname collate "C" < b.tgname collate "C")
            then 'ok' else 'KO' end;

insert into esiti
select 'funzione ' || f.nome || ' non eseguibile da anon ne da authenticated',
       case when not has_function_privilege('anon', 'public.' || f.nome || '()', 'EXECUTE')
             and not has_function_privilege('authenticated', 'public.' || f.nome || '()', 'EXECUTE')
            then 'ok' else 'KO' end
  from (values ('check_expense_card'), ('handle_expense_card_from_recurring')) as f (nome);

insert into esiti
select 'la funzione check_recurring_card non esiste piu',
       case when to_regprocedure('public.check_recurring_card()') is null then 'ok' else 'KO' end;

insert into esiti
select 'authenticated: insert e update su recurring_expenses.card_id',
       case when has_column_privilege('authenticated', 'public.recurring_expenses', 'card_id', 'INSERT')
             and has_column_privilege('authenticated', 'public.recurring_expenses', 'card_id', 'UPDATE')
            then 'ok' else 'KO' end;

insert into esiti
select 'anon: nessun privilegio su recurring_expenses.card_id',
       case when not has_column_privilege('anon', 'public.recurring_expenses', 'card_id', 'SELECT')
             and not has_column_privilege('anon', 'public.recurring_expenses', 'card_id', 'INSERT')
             and not has_column_privilege('anon', 'public.recurring_expenses', 'card_id', 'UPDATE')
            then 'ok' else 'KO' end;

select controllo, esito from esiti order by 1;

rollback;
