-- database: Supabase locale (postgres, porta 54322 o quella configurata) - da lanciare dopo la migration 20261219300000_allinea_saldo.sql
-- Senza accenti per attraversare il terminale Windows e psql nel container Linux.
-- Scrive solo dentro una transazione che finisce in rollback: nessun dato resta. Ogni riga e "controllo | esito": tutte devono dire ok.
-- Come si esegue (sul database locale, senza reset: la migration e idempotente):
-- docker exec -i supabase_db_Eton psql -U postgres -d postgres -v ON_ERROR_STOP=1 -f - < supabase/migrations/20261219300000_allinea_saldo.sql
-- docker exec -i supabase_db_Eton psql -U postgres -d postgres -v ON_ERROR_STOP=1 -f - < handoff/26-allinea-saldo/verifica-allinea-saldo.sql
-- Gira come postgres (salta la RLS, ma vincoli e trigger scattano) tranne le prove 30-34, che girano col ruolo authenticated.
-- Un rifiuto e "ok" solo se il messaggio o il vincolo e quello atteso.

begin;

create temp table esiti (controllo text, esito text);

-- Due utenti (il trigger su auth.users crea da solo lo spazio personale di ciascuno), tre spazi: b1 e b2 del primo, b3 del secondo.
insert into auth.users (id, email) values
    ('00000000-0000-0000-0026-0000000000a1', 'verifica-allinea-saldo@example.invalid'),
    ('00000000-0000-0000-0026-0000000000a2', 'verifica-allinea-saldo-altro@example.invalid');
insert into public.spaces (id, name, owner_id) values
    ('00000000-0000-0000-0026-0000000000b1', 'Prova uno', '00000000-0000-0000-0026-0000000000a1'),
    ('00000000-0000-0000-0026-0000000000b2', 'Prova due', '00000000-0000-0000-0026-0000000000a1'),
    ('00000000-0000-0000-0026-0000000000b3', 'Prova altrui', '00000000-0000-0000-0026-0000000000a2');
insert into public.space_members (space_id, user_id)
values ('00000000-0000-0000-0026-0000000000b1', '00000000-0000-0000-0026-0000000000a1')
on conflict do nothing;

-- f1: la ricorrente-fondo che alimenta la carta c3.
insert into public.recurring_expenses (id, space_id, paid_by, amount, description, category, day_of_month, starts_on, is_fund)
values ('00000000-0000-0000-0026-0000000000f1', '00000000-0000-0000-0026-0000000000b1',
        '00000000-0000-0000-0026-0000000000a1', 10, 'Fondo di prova', 'Altro', 1, '2026-01-01', true);

-- c1 normale; c2 archiviata; c3 carta-fondo; c4 normale; c7 in un altro spazio (b2); c8 nello spazio altrui (b3);
-- c9 e una sezione (risparmio) sotto c1.
insert into public.cards (id, space_id, name, archived, fund_id) values
    ('00000000-0000-0000-0026-0000000000c1', '00000000-0000-0000-0026-0000000000b1', 'Normale', false, null),
    ('00000000-0000-0000-0026-0000000000c2', '00000000-0000-0000-0026-0000000000b1', 'Archiviata', true, null),
    ('00000000-0000-0000-0026-0000000000c3', '00000000-0000-0000-0026-0000000000b1', 'Fondo', false, '00000000-0000-0000-0026-0000000000f1'),
    ('00000000-0000-0000-0026-0000000000c4', '00000000-0000-0000-0026-0000000000b1', 'Seconda normale', false, null),
    ('00000000-0000-0000-0026-0000000000c7', '00000000-0000-0000-0026-0000000000b2', 'Altro spazio', false, null),
    ('00000000-0000-0000-0026-0000000000c8', '00000000-0000-0000-0026-0000000000b3', 'Altrui', false, null);
insert into public.cards (id, space_id, name, kind, parent_id) values
    ('00000000-0000-0000-0026-0000000000c9', '00000000-0000-0000-0026-0000000000b1', 'Salvadanaio', 'risparmio', '00000000-0000-0000-0026-0000000000c1');

-- Una regola di passaggio da c1 a c4, per la prova 10 (inserita come postgres).
insert into public.card_transfer_rules (id, space_id, from_card_id, to_card_id, mode, amount, cadence, day_of_month, starts_on)
values ('00000000-0000-0000-0026-0000000000d1', '00000000-0000-0000-0026-0000000000b1',
        '00000000-0000-0000-0026-0000000000c1', '00000000-0000-0000-0026-0000000000c4', 'fisso', 10, 'mensile', 1, '2026-01-01');

-- 01. accettata: da fuori verso c1 (from null).
do $$ begin
    insert into public.card_transfers (space_id, from_card_id, to_card_id, amount)
    values ('00000000-0000-0000-0026-0000000000b1', null, '00000000-0000-0000-0026-0000000000c1', 10);
    insert into esiti values ('01 accettata: da fuori verso c1', 'ok');
exception when others then
    insert into esiti values ('01 accettata: da fuori verso c1', 'KO: ' || sqlerrm);
end $$;

-- 02. accettata: da c1 verso fuori (to null), e la riga letta ha to_card_id null.
do $$
declare
    v_trovata boolean;
    v_arrivo uuid;
begin
    insert into public.card_transfers (id, space_id, from_card_id, to_card_id, amount)
    values ('00000000-0000-0000-0026-000000000102', '00000000-0000-0000-0026-0000000000b1',
            '00000000-0000-0000-0026-0000000000c1', null, 10);
    select true, to_card_id into v_trovata, v_arrivo from public.card_transfers where id = '00000000-0000-0000-0026-000000000102';
    insert into esiti values ('02 accettata: da c1 verso fuori, to_card_id null nella riga letta',
        case when v_trovata and v_arrivo is null then 'ok'
             else 'KO: trovata=' || coalesce(v_trovata::text, 'no') || ' to_card_id=' || coalesce(v_arrivo::text, 'null') end);
exception when others then
    insert into esiti values ('02 accettata: da c1 verso fuori, to_card_id null nella riga letta', 'KO: ' || sqlerrm);
end $$;

-- 03. accettata: dalla sezione c9 verso fuori.
do $$ begin
    insert into public.card_transfers (space_id, from_card_id, to_card_id, amount)
    values ('00000000-0000-0000-0026-0000000000b1', '00000000-0000-0000-0026-0000000000c9', null, 10);
    insert into esiti values ('03 accettata: dalla sezione c9 verso fuori', 'ok');
exception when others then
    insert into esiti values ('03 accettata: dalla sezione c9 verso fuori', 'KO: ' || sqlerrm);
end $$;

-- 04. accettata: da c1 a c4 (fra due carte, come prima).
do $$ begin
    insert into public.card_transfers (space_id, from_card_id, to_card_id, amount)
    values ('00000000-0000-0000-0026-0000000000b1', '00000000-0000-0000-0026-0000000000c1', '00000000-0000-0000-0026-0000000000c4', 10);
    insert into esiti values ('04 accettata: da c1 a c4', 'ok');
exception when others then
    insert into esiti values ('04 accettata: da c1 a c4', 'KO: ' || sqlerrm);
end $$;

-- 05. accettata: da fuori verso la carta-fondo c3 (resta come oggi).
do $$ begin
    insert into public.card_transfers (space_id, from_card_id, to_card_id, amount)
    values ('00000000-0000-0000-0026-0000000000b1', null, '00000000-0000-0000-0026-0000000000c3', 10);
    insert into esiti values ('05 accettata: da fuori verso la carta-fondo c3', 'ok');
exception when others then
    insert into esiti values ('05 accettata: da fuori verso la carta-fondo c3', 'KO: ' || sqlerrm);
end $$;

-- 06. rifiutata: nessuna delle due carte (la rifiutano sia card_transfers_almeno_una_carta sia card_transfers_carte_diverse).
do $$ begin
    insert into public.card_transfers (space_id, from_card_id, to_card_id, amount)
    values ('00000000-0000-0000-0026-0000000000b1', null, null, 10);
    insert into esiti values ('06 rifiutata: nessuna delle due carte', 'KO: accettata');
exception when others then
    insert into esiti values ('06 rifiutata: nessuna delle due carte',
        case when sqlerrm like '%card_transfers_almeno_una_carta%' or sqlerrm like '%card_transfers_carte_diverse%'
             then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- 07. rifiutata: verso fuori da c7 (carta di un altro spazio, b2) con space_id b1.
do $$ begin
    insert into public.card_transfers (space_id, from_card_id, to_card_id, amount)
    values ('00000000-0000-0000-0026-0000000000b1', '00000000-0000-0000-0026-0000000000c7', null, 10);
    insert into esiti values ('07 rifiutata: verso fuori da una carta di un altro spazio', 'KO: accettata');
exception when others then
    insert into esiti values ('07 rifiutata: verso fuori da una carta di un altro spazio',
        case when sqlerrm like 'La carta di partenza%' then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- 08. rifiutata: verso fuori dalla carta archiviata c2.
do $$ begin
    insert into public.card_transfers (space_id, from_card_id, to_card_id, amount)
    values ('00000000-0000-0000-0026-0000000000b1', '00000000-0000-0000-0026-0000000000c2', null, 10);
    insert into esiti values ('08 rifiutata: verso fuori da una carta archiviata', 'KO: accettata');
exception when others then
    insert into esiti values ('08 rifiutata: verso fuori da una carta archiviata',
        case when sqlerrm like 'La carta di partenza%' then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- 09. rifiutata: verso fuori dalla carta-fondo c3.
do $$ begin
    insert into public.card_transfers (space_id, from_card_id, to_card_id, amount)
    values ('00000000-0000-0000-0026-0000000000b1', '00000000-0000-0000-0026-0000000000c3', null, 10);
    insert into esiti values ('09 rifiutata: verso fuori dalla carta-fondo', 'KO: accettata');
exception when others then
    insert into esiti values ('09 rifiutata: verso fuori dalla carta-fondo',
        case when sqlerrm like '%alimentata da un fondo%' then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- 10. rifiutata: un trasferimento di regola (rule_id e rule_period) verso fuori, anche come postgres (che salta la RLS).
do $$ begin
    insert into public.card_transfers (space_id, from_card_id, to_card_id, amount, rule_id, rule_period)
    values ('00000000-0000-0000-0026-0000000000b1', '00000000-0000-0000-0026-0000000000c1', null, 10,
            '00000000-0000-0000-0026-0000000000d1', '2026-12-01');
    insert into esiti values ('10 rifiutata: trasferimento di regola verso fuori', 'KO: accettata');
exception when others then
    insert into esiti values ('10 rifiutata: trasferimento di regola verso fuori',
        case when sqlerrm like '%card_transfers_regola_fra_carte%' then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- 11. controllo: to_card_id ora ammette null.
insert into esiti
select '11 controllo: card_transfers.to_card_id is_nullable = YES',
       case when exists (select 1 from information_schema.columns
                          where table_schema = 'public' and table_name = 'card_transfers'
                            and column_name = 'to_card_id' and is_nullable = 'YES')
            then 'ok' else 'KO' end;

-- Prove 30-34: col ruolo dell'app (authenticated, con la RLS), non come amministratore. L'identita la legge auth.uid()
-- da request.jwt.claims. Il ruolo torna a postgres prima di scrivere in esiti (la tabella temporanea e sua), e nel ramo
-- d'errore lo riporta il rollback del blocco. L'utente di prova e membro di b1, non di b3.

-- 30. accettata: verso fuori da c1 nel proprio spazio, con created_by = utente.
do $$
declare
    v_trovata boolean;
    v_arrivo uuid;
begin
    set local role authenticated;
    set local request.jwt.claims = '{"sub":"00000000-0000-0000-0026-0000000000a1","role":"authenticated"}';
    insert into public.card_transfers (id, space_id, from_card_id, to_card_id, amount, created_by)
    values ('00000000-0000-0000-0026-000000000130', '00000000-0000-0000-0026-0000000000b1',
            '00000000-0000-0000-0026-0000000000c1', null, 10, '00000000-0000-0000-0026-0000000000a1');
    select true, to_card_id into v_trovata, v_arrivo from public.card_transfers where id = '00000000-0000-0000-0026-000000000130';
    reset role;
    reset request.jwt.claims;
    insert into esiti values ('30 accettata: verso fuori da c1 col ruolo authenticated',
        case when v_trovata and v_arrivo is null then 'ok'
             else 'KO: trovata=' || coalesce(v_trovata::text, 'no') || ' to_card_id=' || coalesce(v_arrivo::text, 'null') end);
exception when others then
    reset role;
    insert into esiti values ('30 accettata: verso fuori da c1 col ruolo authenticated', 'KO: ' || sqlerrm);
end $$;

-- 31. rifiutata: verso fuori da c8 in b3 (spazio non suo). Scatta il trigger (before insert, prima della RLS): non vede
-- la carta di b3 e dice «La carta di partenza...». E ok anche un rifiuto della RLS (row-level security), se il trigger
-- non scattasse per primo: in entrambi i casi la riga non entra.
do $$ begin
    set local role authenticated;
    set local request.jwt.claims = '{"sub":"00000000-0000-0000-0026-0000000000a1","role":"authenticated"}';
    insert into public.card_transfers (space_id, from_card_id, to_card_id, amount, created_by)
    values ('00000000-0000-0000-0026-0000000000b3', '00000000-0000-0000-0026-0000000000c8', null, 10,
            '00000000-0000-0000-0026-0000000000a1');
    reset role;
    reset request.jwt.claims;
    insert into esiti values ('31 rifiutata: verso fuori da una carta di uno spazio non suo col ruolo authenticated', 'KO: accettata');
exception when others then
    reset role;
    insert into esiti values ('31 rifiutata: verso fuori da una carta di uno spazio non suo col ruolo authenticated',
        case when sqlerrm like 'La carta di partenza%' or sqlerrm like '%row-level security%' then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- 32. rifiutata: verso fuori dalla carta archiviata c2 col ruolo authenticated.
do $$ begin
    set local role authenticated;
    set local request.jwt.claims = '{"sub":"00000000-0000-0000-0026-0000000000a1","role":"authenticated"}';
    insert into public.card_transfers (space_id, from_card_id, to_card_id, amount, created_by)
    values ('00000000-0000-0000-0026-0000000000b1', '00000000-0000-0000-0026-0000000000c2', null, 10,
            '00000000-0000-0000-0026-0000000000a1');
    reset role;
    reset request.jwt.claims;
    insert into esiti values ('32 rifiutata: verso fuori da una carta archiviata col ruolo authenticated', 'KO: accettata');
exception when others then
    reset role;
    insert into esiti values ('32 rifiutata: verso fuori da una carta archiviata col ruolo authenticated',
        case when sqlerrm like 'La carta di partenza%' then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- 33. rifiutata: verso fuori dalla carta-fondo c3 col ruolo authenticated.
do $$ begin
    set local role authenticated;
    set local request.jwt.claims = '{"sub":"00000000-0000-0000-0026-0000000000a1","role":"authenticated"}';
    insert into public.card_transfers (space_id, from_card_id, to_card_id, amount, created_by)
    values ('00000000-0000-0000-0026-0000000000b1', '00000000-0000-0000-0026-0000000000c3', null, 10,
            '00000000-0000-0000-0026-0000000000a1');
    reset role;
    reset request.jwt.claims;
    insert into esiti values ('33 rifiutata: verso fuori dalla carta-fondo col ruolo authenticated', 'KO: accettata');
exception when others then
    reset role;
    insert into esiti values ('33 rifiutata: verso fuori dalla carta-fondo col ruolo authenticated',
        case when sqlerrm like '%alimentata da un fondo%' then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- 34. rifiutata: nessuna delle due carte col ruolo authenticated.
do $$ begin
    set local role authenticated;
    set local request.jwt.claims = '{"sub":"00000000-0000-0000-0026-0000000000a1","role":"authenticated"}';
    insert into public.card_transfers (space_id, from_card_id, to_card_id, amount, created_by)
    values ('00000000-0000-0000-0026-0000000000b1', null, null, 10, '00000000-0000-0000-0026-0000000000a1');
    reset role;
    reset request.jwt.claims;
    insert into esiti values ('34 rifiutata: nessuna delle due carte col ruolo authenticated', 'KO: accettata');
exception when others then
    reset role;
    insert into esiti values ('34 rifiutata: nessuna delle due carte col ruolo authenticated',
        case when sqlerrm like '%card_transfers_almeno_una_carta%' or sqlerrm like '%card_transfers_carte_diverse%'
             then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- Catalogo e privilegi.
insert into esiti
select 'vincolo card_transfers_almeno_una_carta convalidato',
       case when exists (select 1 from pg_constraint k
                          where k.conrelid = 'public.card_transfers'::regclass and k.conname = 'card_transfers_almeno_una_carta'
                            and k.contype = 'c' and k.convalidated)
            then 'ok' else 'KO' end;

insert into esiti
select 'vincolo card_transfers_regola_fra_carte convalidato',
       case when exists (select 1 from pg_constraint k
                          where k.conrelid = 'public.card_transfers'::regclass and k.conname = 'card_transfers_regola_fra_carte'
                            and k.contype = 'c' and k.convalidated)
            then 'ok' else 'KO' end;

insert into esiti
select 'anon: nessun privilegio su card_transfers',
       case when not has_table_privilege('anon', 'public.card_transfers', 'SELECT,INSERT,UPDATE,DELETE')
             and not has_any_column_privilege('anon', 'public.card_transfers', 'SELECT,INSERT,UPDATE')
            then 'ok' else 'KO' end;

insert into esiti
select 'authenticated non esegue check_card_transfer()',
       case when not has_function_privilege('authenticated', 'public.check_card_transfer()', 'EXECUTE')
            then 'ok' else 'KO' end;

select controllo, esito from esiti order by 1;

rollback;
