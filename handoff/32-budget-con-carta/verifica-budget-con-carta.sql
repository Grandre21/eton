-- database: Supabase locale (postgres, porta 54322 o quella configurata) - da lanciare dopo la migration 20261221200000_budget_con_carta.sql
-- Senza accenti per attraversare il terminale Windows e psql nel container Linux.
-- Scrive solo dentro una transazione che finisce in rollback: nessun dato resta. Ogni riga e "controllo | esito": tutte devono dire ok.
-- Come si esegue (sul database locale, senza reset: la migration e idempotente, e si lancia due volte per provarlo):
-- docker exec -i supabase_db_Eton psql -U postgres -d postgres -v ON_ERROR_STOP=1 -f - < supabase/migrations/20261221200000_budget_con_carta.sql
-- docker exec -i supabase_db_Eton psql -U postgres -d postgres -v ON_ERROR_STOP=1 -f - < supabase/migrations/20261221200000_budget_con_carta.sql
-- docker exec -i supabase_db_Eton psql -U postgres -d postgres -v ON_ERROR_STOP=1 -f - < handoff/32-budget-con-carta/verifica-budget-con-carta.sql
-- Gira come postgres (salta la RLS, ma vincoli e trigger scattano) tranne le prove 01-11, che girano col ruolo authenticated
-- e l'identita del primo utente (la 10 del secondo). Un rifiuto e "ok" solo se il messaggio atteso e quello del controllo della carta.
-- Nota: dentro una transazione now() e costante. Le prove 07, 08 e 09 usano budget collegati a una carta che il resto dello script archivia
-- prima di cominciare: se una di quelle prove e KO, le altre si leggono comunque da sole.

begin;

create temp table esiti (controllo text, esito text);

-- Due utenti (il trigger su auth.users crea da solo lo spazio personale di ciascuno), due spazi: b1 del primo, b3 del secondo.
-- L'utente a1 e proprietario e membro di b1, e non e membro di b3. L'utente a2 e proprietario di b3 e membro di b1 senza esserne
-- proprietario ne autore dei budget (prova 10).
insert into auth.users (id, email) values
    ('00000000-0000-0000-0032-0000000000a1', 'verifica-budget-con-carta@example.invalid'),
    ('00000000-0000-0000-0032-0000000000a2', 'verifica-budget-con-carta-altro@example.invalid');
insert into public.spaces (id, name, owner_id) values
    ('00000000-0000-0000-0032-0000000000b1', 'Prova uno', '00000000-0000-0000-0032-0000000000a1'),
    ('00000000-0000-0000-0032-0000000000b3', 'Prova altrui', '00000000-0000-0000-0032-0000000000a2');
insert into public.space_members (space_id, user_id) values
    ('00000000-0000-0000-0032-0000000000b1', '00000000-0000-0000-0032-0000000000a1'),
    ('00000000-0000-0000-0032-0000000000b1', '00000000-0000-0000-0032-0000000000a2')
on conflict do nothing;

-- Un fondo pagato da a1, per la carta-fondo cb (prova 06).
insert into public.recurring_expenses (id, space_id, paid_by, amount, description, category, day_of_month, starts_on, is_fund)
values ('00000000-0000-0000-0032-0000000000f1', '00000000-0000-0000-0032-0000000000b1',
        '00000000-0000-0000-0032-0000000000a1', 10, 'Fondo di prova', 'Altro', 1, '2026-01-01', true);

-- Carte di b1, tutte attive: c1 e c2 per le prove 02-03 e 10; c3 per il rifiuto della carta archiviata (06); c4 per la prova 07;
-- c5 per la prova 08 (senza movimenti); c6 per la prova 09 (con una spesa); cb carta-fondo (06); c7 madre della sezione d1 (06);
-- ce carta di b3, un altro spazio (04, 05, 12). Si archiviano dopo aver creato i budget collegati.
insert into public.cards (id, space_id, name, opening_balance) values
    ('00000000-0000-0000-0032-0000000000c1', '00000000-0000-0000-0032-0000000000b1', 'Prima', 0),
    ('00000000-0000-0000-0032-0000000000c2', '00000000-0000-0000-0032-0000000000b1', 'Seconda', 0),
    ('00000000-0000-0000-0032-0000000000c3', '00000000-0000-0000-0032-0000000000b1', 'Da archiviare subito', 0),
    ('00000000-0000-0000-0032-0000000000c4', '00000000-0000-0000-0032-0000000000b1', 'Archiviata dopo il collegamento', 0),
    ('00000000-0000-0000-0032-0000000000c5', '00000000-0000-0000-0032-0000000000b1', 'Cancellabile', 0),
    ('00000000-0000-0000-0032-0000000000c6', '00000000-0000-0000-0032-0000000000b1', 'Con spesa', 0),
    ('00000000-0000-0000-0032-0000000000c7', '00000000-0000-0000-0032-0000000000b1', 'Madre', 0),
    ('00000000-0000-0000-0032-0000000000ce', '00000000-0000-0000-0032-0000000000b3', 'Altrui', 0);
insert into public.cards (id, space_id, name, fund_id) values
    ('00000000-0000-0000-0032-0000000000cb', '00000000-0000-0000-0032-0000000000b1', 'Carta-fondo', '00000000-0000-0000-0032-0000000000f1');
insert into public.cards (id, space_id, name, kind, parent_id) values
    ('00000000-0000-0000-0032-0000000000d1', '00000000-0000-0000-0032-0000000000b1', 'Sezione', 'risparmio', '00000000-0000-0000-0032-0000000000c7');

-- Budget di partenza per le prove 03, 05, 07, 08, 09 e 10, tutti di a1 in b1, una categoria ciascuno, tutti aperti dal primo gennaio.
-- Quelli delle prove 07, 08 e 09 nascono gia collegati alla carta (ancora attiva: il trigger la accetta).
insert into public.category_budgets (space_id, created_by, category, amount, starts_on, card_id) values
    ('00000000-0000-0000-0032-0000000000b1', '00000000-0000-0000-0032-0000000000a1', 'Prova 03', 10, '2026-01-01', null),
    ('00000000-0000-0000-0032-0000000000b1', '00000000-0000-0000-0032-0000000000a1', 'Prova 05', 10, '2026-01-01', null),
    ('00000000-0000-0000-0032-0000000000b1', '00000000-0000-0000-0032-0000000000a1', 'Prova 07', 10, '2026-01-01', '00000000-0000-0000-0032-0000000000c4'),
    ('00000000-0000-0000-0032-0000000000b1', '00000000-0000-0000-0032-0000000000a1', 'Prova 08', 10, '2026-01-01', '00000000-0000-0000-0032-0000000000c5'),
    ('00000000-0000-0000-0032-0000000000b1', '00000000-0000-0000-0032-0000000000a1', 'Prova 09', 10, '2026-01-01', '00000000-0000-0000-0032-0000000000c6'),
    ('00000000-0000-0000-0032-0000000000b1', '00000000-0000-0000-0032-0000000000a1', 'Prova 10', 10, '2026-01-01', null);

-- La spesa che rende la carta c6 non cancellabile (prova 09).
insert into public.expenses (space_id, paid_by, amount, description, category, card_id)
values ('00000000-0000-0000-0032-0000000000b1', '00000000-0000-0000-0032-0000000000a1', 5, 'Spesa su c6', 'Altro',
        '00000000-0000-0000-0032-0000000000c6');

-- Archiviazione, dopo il collegamento: c3 (rifiuto della 06), c4 (prova 07), c5 (prova 08), c6 (prova 09).
update public.cards set archived = true
 where id in ('00000000-0000-0000-0032-0000000000c3', '00000000-0000-0000-0032-0000000000c4',
              '00000000-0000-0000-0032-0000000000c5', '00000000-0000-0000-0032-0000000000c6');

-- Le prove 01-11 girano col ruolo authenticated e l'identita di a1 (la 10 di a2).
-- Il ruolo torna a postgres prima di leggere e di scrivere in esiti (la tabella temporanea e sua); nel ramo d'errore lo riporta
-- il rollback del blocco piu un reset role esplicito.

-- 01. insert di un budget senza carta: accettato, card_id null.
do $$ begin
    set local role authenticated;
    set local request.jwt.claims = '{"sub":"00000000-0000-0000-0032-0000000000a1","role":"authenticated"}';
    insert into public.category_budgets (space_id, created_by, category, amount, starts_on)
    values ('00000000-0000-0000-0032-0000000000b1', '00000000-0000-0000-0032-0000000000a1', 'Prova 01', 50, '2026-01-01');
    reset role;
    reset request.jwt.claims;
    insert into esiti values ('01 insert di un budget senza carta: accettato, card_id null',
        case when exists (select 1 from public.category_budgets
                           where space_id = '00000000-0000-0000-0032-0000000000b1' and category = 'Prova 01' and card_id is null) then 'ok'
             else 'KO: budget non trovato o con una carta' end);
exception when others then
    reset role;
    insert into esiti values ('01 insert di un budget senza carta: accettato, card_id null', 'KO: ' || sqlerrm);
end $$;

-- 02. insert con una carta di b1: accettato, card_id valorizzato.
do $$ begin
    set local role authenticated;
    set local request.jwt.claims = '{"sub":"00000000-0000-0000-0032-0000000000a1","role":"authenticated"}';
    insert into public.category_budgets (space_id, created_by, category, amount, starts_on, card_id)
    values ('00000000-0000-0000-0032-0000000000b1', '00000000-0000-0000-0032-0000000000a1', 'Prova 02', 50, '2026-01-01',
            '00000000-0000-0000-0032-0000000000c1');
    reset role;
    reset request.jwt.claims;
    insert into esiti values ('02 insert con una carta di b1: accettato, card_id valorizzato',
        case when exists (select 1 from public.category_budgets
                           where space_id = '00000000-0000-0000-0032-0000000000b1' and category = 'Prova 02'
                             and card_id = '00000000-0000-0000-0032-0000000000c1') then 'ok'
             else 'KO: budget non trovato o con un''altra carta' end);
exception when others then
    reset role;
    insert into esiti values ('02 insert con una carta di b1: accettato, card_id valorizzato', 'KO: ' || sqlerrm);
end $$;

-- 03. update che mette la carta (c1), la cambia (c2) e la toglie (null).
do $$
declare
    v_messa uuid;
    v_cambiata uuid;
    v_tolta boolean;
begin
    set local role authenticated;
    set local request.jwt.claims = '{"sub":"00000000-0000-0000-0032-0000000000a1","role":"authenticated"}';
    update public.category_budgets set card_id = '00000000-0000-0000-0032-0000000000c1'
     where space_id = '00000000-0000-0000-0032-0000000000b1' and category = 'Prova 03';
    reset role;
    reset request.jwt.claims;
    select card_id into v_messa from public.category_budgets
     where space_id = '00000000-0000-0000-0032-0000000000b1' and category = 'Prova 03';

    set local role authenticated;
    set local request.jwt.claims = '{"sub":"00000000-0000-0000-0032-0000000000a1","role":"authenticated"}';
    update public.category_budgets set card_id = '00000000-0000-0000-0032-0000000000c2'
     where space_id = '00000000-0000-0000-0032-0000000000b1' and category = 'Prova 03';
    reset role;
    reset request.jwt.claims;
    select card_id into v_cambiata from public.category_budgets
     where space_id = '00000000-0000-0000-0032-0000000000b1' and category = 'Prova 03';

    set local role authenticated;
    set local request.jwt.claims = '{"sub":"00000000-0000-0000-0032-0000000000a1","role":"authenticated"}';
    update public.category_budgets set card_id = null
     where space_id = '00000000-0000-0000-0032-0000000000b1' and category = 'Prova 03';
    reset role;
    reset request.jwt.claims;
    select card_id is null into v_tolta from public.category_budgets
     where space_id = '00000000-0000-0000-0032-0000000000b1' and category = 'Prova 03';

    insert into esiti values ('03 update che mette, cambia e toglie la carta',
        case when v_messa = '00000000-0000-0000-0032-0000000000c1'
                  and v_cambiata = '00000000-0000-0000-0032-0000000000c2'
                  and v_tolta then 'ok'
             else 'KO: messa ' || coalesce(v_messa::text, 'null') || ' cambiata ' || coalesce(v_cambiata::text, 'null')
                  || ' tolta ' || coalesce(v_tolta::text, 'null') end);
exception when others then
    reset role;
    insert into esiti values ('03 update che mette, cambia e toglie la carta', 'KO: ' || sqlerrm);
end $$;

-- 04. rifiutato: insert con la carta di b3 (a1 non e membro di b3). Messaggio del controllo della carta, nessun budget creato.
do $$ begin
    set local role authenticated;
    set local request.jwt.claims = '{"sub":"00000000-0000-0000-0032-0000000000a1","role":"authenticated"}';
    insert into public.category_budgets (space_id, created_by, category, amount, starts_on, card_id)
    values ('00000000-0000-0000-0032-0000000000b1', '00000000-0000-0000-0032-0000000000a1', 'Prova 04', 50, '2026-01-01',
            '00000000-0000-0000-0032-0000000000ce');
    reset role;
    reset request.jwt.claims;
    insert into esiti values ('04 rifiutato: insert con la carta di un altro spazio', 'KO: accettato');
exception when others then
    reset role;
    insert into esiti values ('04 rifiutato: insert con la carta di un altro spazio',
        case when sqlerrm like 'La carta scelta%archiviata%'
                  and not exists (select 1 from public.category_budgets where category = 'Prova 04') then 'ok'
             else 'KO: ' || sqlerrm end);
end $$;

-- 05. rifiutato: update verso la carta di b3. Il budget resta senza carta.
do $$ begin
    set local role authenticated;
    set local request.jwt.claims = '{"sub":"00000000-0000-0000-0032-0000000000a1","role":"authenticated"}';
    update public.category_budgets set card_id = '00000000-0000-0000-0032-0000000000ce'
     where space_id = '00000000-0000-0000-0032-0000000000b1' and category = 'Prova 05';
    reset role;
    reset request.jwt.claims;
    insert into esiti values ('05 rifiutato: update verso la carta di un altro spazio', 'KO: accettato');
exception when others then
    reset role;
    insert into esiti values ('05 rifiutato: update verso la carta di un altro spazio',
        case when sqlerrm like 'La carta scelta%archiviata%'
                  and exists (select 1 from public.category_budgets
                               where space_id = '00000000-0000-0000-0032-0000000000b1' and category = 'Prova 05' and card_id is null) then 'ok'
             else 'KO: ' || sqlerrm end);
end $$;

-- 06a. rifiutato: insert con una carta archiviata (c3).
do $$ begin
    set local role authenticated;
    set local request.jwt.claims = '{"sub":"00000000-0000-0000-0032-0000000000a1","role":"authenticated"}';
    insert into public.category_budgets (space_id, created_by, category, amount, starts_on, card_id)
    values ('00000000-0000-0000-0032-0000000000b1', '00000000-0000-0000-0032-0000000000a1', 'Prova 06a', 50, '2026-01-01',
            '00000000-0000-0000-0032-0000000000c3');
    reset role;
    reset request.jwt.claims;
    insert into esiti values ('06a rifiutato: insert con una carta archiviata', 'KO: accettato');
exception when others then
    reset role;
    insert into esiti values ('06a rifiutato: insert con una carta archiviata',
        case when sqlerrm like 'La carta scelta%archiviata%' then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- 06b. rifiutato: insert con una carta-fondo (cb).
do $$ begin
    set local role authenticated;
    set local request.jwt.claims = '{"sub":"00000000-0000-0000-0032-0000000000a1","role":"authenticated"}';
    insert into public.category_budgets (space_id, created_by, category, amount, starts_on, card_id)
    values ('00000000-0000-0000-0032-0000000000b1', '00000000-0000-0000-0032-0000000000a1', 'Prova 06b', 50, '2026-01-01',
            '00000000-0000-0000-0032-0000000000cb');
    reset role;
    reset request.jwt.claims;
    insert into esiti values ('06b rifiutato: insert con una carta-fondo', 'KO: accettato');
exception when others then
    reset role;
    insert into esiti values ('06b rifiutato: insert con una carta-fondo',
        case when sqlerrm like '%alimentata da un fondo%' then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- 06c. rifiutato: insert con una sezione (d1).
do $$ begin
    set local role authenticated;
    set local request.jwt.claims = '{"sub":"00000000-0000-0000-0032-0000000000a1","role":"authenticated"}';
    insert into public.category_budgets (space_id, created_by, category, amount, starts_on, card_id)
    values ('00000000-0000-0000-0032-0000000000b1', '00000000-0000-0000-0032-0000000000a1', 'Prova 06c', 50, '2026-01-01',
            '00000000-0000-0000-0032-0000000000d1');
    reset role;
    reset request.jwt.claims;
    insert into esiti values ('06c rifiutato: insert con una sezione', 'KO: accettato');
exception when others then
    reset role;
    insert into esiti values ('06c rifiutato: insert con una sezione',
        case when sqlerrm like '%una sezione%' then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- 07. carta archiviata dopo il collegamento (c4): l'importo si salva ancora, anche ripetendo lo stesso card_id nel SET; il collegamento resta.
do $$
declare
    v_righe_a integer;
    v_righe_b integer;
begin
    set local role authenticated;
    set local request.jwt.claims = '{"sub":"00000000-0000-0000-0032-0000000000a1","role":"authenticated"}';
    update public.category_budgets set amount = 20
     where space_id = '00000000-0000-0000-0032-0000000000b1' and category = 'Prova 07';
    get diagnostics v_righe_a = row_count;
    update public.category_budgets set amount = 25, card_id = '00000000-0000-0000-0032-0000000000c4'
     where space_id = '00000000-0000-0000-0032-0000000000b1' and category = 'Prova 07';
    get diagnostics v_righe_b = row_count;
    reset role;
    reset request.jwt.claims;
    insert into esiti values ('07 carta archiviata dopo il collegamento: l''importo si salva ancora, il collegamento resta',
        case when v_righe_a = 1 and v_righe_b = 1
                  and exists (select 1 from public.category_budgets
                               where space_id = '00000000-0000-0000-0032-0000000000b1' and category = 'Prova 07'
                                 and amount = 25 and card_id = '00000000-0000-0000-0032-0000000000c4') then 'ok'
             else 'KO: righe ' || v_righe_a || ' e ' || v_righe_b end);
exception when others then
    reset role;
    insert into esiti values ('07 carta archiviata dopo il collegamento: l''importo si salva ancora, il collegamento resta', 'KO: ' || sqlerrm);
end $$;

-- 08. delete_card su una carta archiviata senza movimenti (c5): cancellata, il budget c'e ancora con card_id null.
do $$
declare
    v_esito text;
begin
    set local role authenticated;
    set local request.jwt.claims = '{"sub":"00000000-0000-0000-0032-0000000000a1","role":"authenticated"}';
    v_esito := public.delete_card('00000000-0000-0000-0032-0000000000c5');
    reset role;
    reset request.jwt.claims;
    insert into esiti values ('08 carta cancellata: il budget resta e perde la carta',
        case when v_esito = 'cancellata'
                  and not exists (select 1 from public.cards where id = '00000000-0000-0000-0032-0000000000c5')
                  and exists (select 1 from public.category_budgets
                               where space_id = '00000000-0000-0000-0032-0000000000b1' and category = 'Prova 08' and card_id is null) then 'ok'
             else 'KO: esito ' || coalesce(v_esito, 'null') end);
exception when others then
    reset role;
    insert into esiti values ('08 carta cancellata: il budget resta e perde la carta', 'KO: ' || sqlerrm);
end $$;

-- 09. delete_card su una carta archiviata con una spesa (c6): nascosta, il budget resta con la carta e l'importo si salva ancora.
do $$
declare
    v_esito text;
    v_righe integer;
begin
    set local role authenticated;
    set local request.jwt.claims = '{"sub":"00000000-0000-0000-0032-0000000000a1","role":"authenticated"}';
    v_esito := public.delete_card('00000000-0000-0000-0032-0000000000c6');
    update public.category_budgets set amount = 30
     where space_id = '00000000-0000-0000-0032-0000000000b1' and category = 'Prova 09';
    get diagnostics v_righe = row_count;
    reset role;
    reset request.jwt.claims;
    insert into esiti values ('09 carta nascosta: il budget resta con la carta e l''importo si salva ancora',
        case when v_esito = 'nascosta' and v_righe = 1
                  and exists (select 1 from public.cards where id = '00000000-0000-0000-0032-0000000000c6' and deleted_at is not null)
                  and exists (select 1 from public.category_budgets
                               where space_id = '00000000-0000-0000-0032-0000000000b1' and category = 'Prova 09'
                                 and amount = 30 and card_id = '00000000-0000-0000-0032-0000000000c6') then 'ok'
             else 'KO: esito ' || coalesce(v_esito, 'null') || ' righe ' || coalesce(v_righe::text, 'null') end);
exception when others then
    reset role;
    insert into esiti values ('09 carta nascosta: il budget resta con la carta e l''importo si salva ancora', 'KO: ' || sqlerrm);
end $$;

-- 10. a2, membro di b1 ma non autore ne proprietario: update di card_id su un budget di a1 tocca zero righe, il budget resta senza carta.
do $$
declare
    v_righe integer;
begin
    set local role authenticated;
    set local request.jwt.claims = '{"sub":"00000000-0000-0000-0032-0000000000a2","role":"authenticated"}';
    update public.category_budgets set card_id = '00000000-0000-0000-0032-0000000000c1'
     where space_id = '00000000-0000-0000-0032-0000000000b1' and category = 'Prova 10';
    get diagnostics v_righe = row_count;
    reset role;
    reset request.jwt.claims;
    insert into esiti values ('10 non autore ne proprietario: update di card_id tocca zero righe',
        case when v_righe = 0
                  and exists (select 1 from public.category_budgets
                               where space_id = '00000000-0000-0000-0032-0000000000b1' and category = 'Prova 10' and card_id is null) then 'ok'
             else 'KO: righe ' || v_righe end);
exception when others then
    reset role;
    insert into esiti values ('10 non autore ne proprietario: update di card_id tocca zero righe', 'KO: ' || sqlerrm);
end $$;

-- 12. (come postgres, senza RLS) rifiutato: insert in b1 con una carta di un altro spazio (ce, in b3). Il trigger non dipende dalla RLS.
do $$ begin
    insert into public.category_budgets (space_id, created_by, category, amount, starts_on, card_id)
    values ('00000000-0000-0000-0032-0000000000b1', '00000000-0000-0000-0032-0000000000a1', 'Prova 12', 50, '2026-01-01',
            '00000000-0000-0000-0032-0000000000ce');
    insert into esiti values ('12 rifiutato come postgres: insert con la carta di un altro spazio', 'KO: accettato');
exception when others then
    insert into esiti values ('12 rifiutato come postgres: insert con la carta di un altro spazio',
        case when sqlerrm like 'La carta scelta%archiviata%'
                  and not exists (select 1 from public.category_budgets where category = 'Prova 12') then 'ok'
             else 'KO: ' || sqlerrm end);
end $$;

-- 11. privilegi: anon senza privilegi su category_budgets.card_id; authenticated con INSERT e UPDATE; la funzione del trigger non eseguibile da authenticated.
insert into esiti values
    ('11 anon: nessun privilegio su category_budgets.card_id',
        case when not has_column_privilege('anon', 'public.category_budgets', 'card_id', 'SELECT,INSERT,UPDATE') then 'ok' else 'KO' end),
    ('11 authenticated: insert su category_budgets.card_id',
        case when has_column_privilege('authenticated', 'public.category_budgets', 'card_id', 'INSERT') then 'ok' else 'KO' end),
    ('11 authenticated: update su category_budgets.card_id',
        case when has_column_privilege('authenticated', 'public.category_budgets', 'card_id', 'UPDATE') then 'ok' else 'KO' end),
    ('11 authenticated non esegue check_expense_card',
        case when not has_function_privilege('authenticated', 'public.check_expense_card()', 'EXECUTE') then 'ok' else 'KO' end);

select controllo, esito from esiti order by 1;

rollback;
