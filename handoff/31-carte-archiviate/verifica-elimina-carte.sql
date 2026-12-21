-- database: Supabase locale (postgres, porta 54322 o quella configurata) - da lanciare dopo la migration 20261221100000_elimina_carte.sql
-- Senza accenti per attraversare il terminale Windows e psql nel container Linux.
-- Scrive solo dentro una transazione che finisce in rollback: nessun dato resta. Ogni riga e "controllo | esito": tutte devono dire ok.
-- Come si esegue (sul database locale, senza reset: la migration e idempotente):
-- docker exec -i supabase_db_Eton psql -U postgres -d postgres -v ON_ERROR_STOP=1 -f - < supabase/migrations/20261221100000_elimina_carte.sql
-- docker exec -i supabase_db_Eton psql -U postgres -d postgres -v ON_ERROR_STOP=1 -f - < handoff/31-carte-archiviate/verifica-elimina-carte.sql
-- Gira come postgres (salta la RLS, ma vincoli e trigger scattano) tranne le prove 01-19, che girano col ruolo authenticated
-- e l'identita del primo utente (la 13 senza identita, la 19 del secondo). Un rifiuto e "ok" solo se il messaggio o il vincolo e quello atteso.
-- Nota: dentro una transazione now() e costante. Le prove dal 12 al 18 usano la carta nascosta dalla prova 02: se la 02 e KO, quelle sono da rileggere.

begin;

create temp table esiti (controllo text, esito text);

-- Il saldo di una carta come lo calcola l'app: saldo iniziale + trasferimenti in entrata - trasferimenti in uscita - spese.
create function pg_temp.saldo(p_carta uuid) returns numeric language sql as $$
    select c.opening_balance
         + coalesce((select sum(t.amount) from public.card_transfers t where t.to_card_id = c.id), 0)
         - coalesce((select sum(t.amount) from public.card_transfers t where t.from_card_id = c.id), 0)
         - coalesce((select sum(e.amount) from public.expenses e where e.card_id = c.id), 0)
      from public.cards c where c.id = p_carta;
$$;

-- Due utenti (il trigger su auth.users crea da solo lo spazio personale di ciascuno), due spazi: b1 del primo, b3 del secondo.
-- L'utente a1 e proprietario e membro di b1, e non e membro di b3. L'utente a2 e proprietario di b3 e membro di b1 senza esserne
-- proprietario (prova 19).
insert into auth.users (id, email) values
    ('00000000-0000-0000-0031-0000000000a1', 'verifica-elimina-carte@example.invalid'),
    ('00000000-0000-0000-0031-0000000000a2', 'verifica-elimina-carte-altro@example.invalid');
insert into public.spaces (id, name, owner_id) values
    ('00000000-0000-0000-0031-0000000000b1', 'Prova uno', '00000000-0000-0000-0031-0000000000a1'),
    ('00000000-0000-0000-0031-0000000000b3', 'Prova altrui', '00000000-0000-0000-0031-0000000000a2');
insert into public.space_members (space_id, user_id) values
    ('00000000-0000-0000-0031-0000000000b1', '00000000-0000-0000-0031-0000000000a1'),
    ('00000000-0000-0000-0031-0000000000b1', '00000000-0000-0000-0031-0000000000a2')
on conflict do nothing;

-- Due fondi pagati da a1: f1 per la carta cb (prova 08), f2 per la carta cf (prova 19). E una ricorrente normale (r1, creata piu sotto, dopo la carta cc).
insert into public.recurring_expenses (id, space_id, paid_by, amount, description, category, day_of_month, starts_on, is_fund)
values ('00000000-0000-0000-0031-0000000000f1', '00000000-0000-0000-0031-0000000000b1',
        '00000000-0000-0000-0031-0000000000a1', 10, 'Fondo di prova', 'Altro', 1, '2026-01-01', true),
       ('00000000-0000-0000-0031-0000000000f2', '00000000-0000-0000-0031-0000000000b1',
        '00000000-0000-0000-0031-0000000000a1', 10, 'Secondo fondo di prova', 'Altro', 1, '2026-01-01', true);

-- Carte di pagamento di b1, tutte attive: si popolano e poi si archiviano (i trigger rifiutano movimenti su carte archiviate).
-- c1 vuota (prova 01); c2 con una spesa (02, e le prove dal 12); c3 destinataria di un trasferimento da c4 (03); c5 con la sola regola (04);
-- c7 madre con sezione vuota (05); c8 madre con sezione che riceve un trasferimento da c9 (06); ca madre attiva con sezione con movimenti (07);
-- cb carta-fondo (08); cf carta-fondo del fondo f2, pagato da a1 (19); cc con una spesa e una ricorrente (09); cd attiva (10);
-- c6 attiva, sorgente della regola e dei rifiuti.
insert into public.cards (id, space_id, name, opening_balance) values
    ('00000000-0000-0000-0031-0000000000c1', '00000000-0000-0000-0031-0000000000b1', 'Vuota', 0),
    ('00000000-0000-0000-0031-0000000000c2', '00000000-0000-0000-0031-0000000000b1', 'Con spesa', 0),
    ('00000000-0000-0000-0031-0000000000c3', '00000000-0000-0000-0031-0000000000b1', 'Con trasferimento', 0),
    ('00000000-0000-0000-0031-0000000000c4', '00000000-0000-0000-0031-0000000000b1', 'Altra con saldo', 100),
    ('00000000-0000-0000-0031-0000000000c5', '00000000-0000-0000-0031-0000000000b1', 'Con regola', 0),
    ('00000000-0000-0000-0031-0000000000c6', '00000000-0000-0000-0031-0000000000b1', 'Sorgente attiva', 0),
    ('00000000-0000-0000-0031-0000000000c7', '00000000-0000-0000-0031-0000000000b1', 'Madre vuota', 0),
    ('00000000-0000-0000-0031-0000000000c8', '00000000-0000-0000-0031-0000000000b1', 'Madre con sezione mossa', 0),
    ('00000000-0000-0000-0031-0000000000c9', '00000000-0000-0000-0031-0000000000b1', 'Da fuori', 50),
    ('00000000-0000-0000-0031-0000000000ca', '00000000-0000-0000-0031-0000000000b1', 'Madre attiva', 100),
    ('00000000-0000-0000-0031-0000000000cc', '00000000-0000-0000-0031-0000000000b1', 'Con ricorrente', 0),
    ('00000000-0000-0000-0031-0000000000cd', '00000000-0000-0000-0031-0000000000b1', 'Attiva', 0),
    ('00000000-0000-0000-0031-0000000000ce', '00000000-0000-0000-0031-0000000000b3', 'Altrui', 0);
insert into public.cards (id, space_id, name, fund_id) values
    ('00000000-0000-0000-0031-0000000000cb', '00000000-0000-0000-0031-0000000000b1', 'Carta-fondo', '00000000-0000-0000-0031-0000000000f1'),
    ('00000000-0000-0000-0031-0000000000cf', '00000000-0000-0000-0031-0000000000b1', 'Carta-fondo di a1', '00000000-0000-0000-0031-0000000000f2');
-- Sezioni: d1 sotto c7, d2 sotto c8, d3 (investimento) sotto ca.
insert into public.cards (id, space_id, name, kind, parent_id) values
    ('00000000-0000-0000-0031-0000000000d1', '00000000-0000-0000-0031-0000000000b1', 'Sezione vuota', 'risparmio', '00000000-0000-0000-0031-0000000000c7'),
    ('00000000-0000-0000-0031-0000000000d2', '00000000-0000-0000-0031-0000000000b1', 'Sezione mossa', 'risparmio', '00000000-0000-0000-0031-0000000000c8'),
    ('00000000-0000-0000-0031-0000000000d3', '00000000-0000-0000-0031-0000000000b1', 'Sezione con movimenti', 'investimento', '00000000-0000-0000-0031-0000000000ca');

-- Movimenti.
insert into public.expenses (space_id, paid_by, amount, description, category, card_id) values
    ('00000000-0000-0000-0031-0000000000b1', '00000000-0000-0000-0031-0000000000a1', 5, 'Spesa su c2', 'Altro', '00000000-0000-0000-0031-0000000000c2'),
    ('00000000-0000-0000-0031-0000000000b1', '00000000-0000-0000-0031-0000000000a1', 7, 'Spesa su cc', 'Altro', '00000000-0000-0000-0031-0000000000cc');
insert into public.card_transfers (space_id, from_card_id, to_card_id, amount) values
    ('00000000-0000-0000-0031-0000000000b1', '00000000-0000-0000-0031-0000000000c4', '00000000-0000-0000-0031-0000000000c3', 30),
    ('00000000-0000-0000-0031-0000000000b1', '00000000-0000-0000-0031-0000000000c9', '00000000-0000-0000-0031-0000000000d2', 15),
    ('00000000-0000-0000-0031-0000000000b1', '00000000-0000-0000-0031-0000000000ca', '00000000-0000-0000-0031-0000000000d3', 20);
insert into public.card_transfer_rules (id, space_id, from_card_id, to_card_id, mode, amount, cadence, day_of_month) values
    ('00000000-0000-0000-0031-0000000000e1', '00000000-0000-0000-0031-0000000000b1',
     '00000000-0000-0000-0031-0000000000c6', '00000000-0000-0000-0031-0000000000c5', 'fisso', 10, 'mensile', 5);
-- La ricorrente che esce dalla carta cc.
insert into public.recurring_expenses (id, space_id, paid_by, amount, description, category, day_of_month, starts_on, card_id)
values ('00000000-0000-0000-0031-0000000000a9', '00000000-0000-0000-0031-0000000000b1',
        '00000000-0000-0000-0031-0000000000a1', 9, 'Ricorrente su cc', 'Altro', 3, '2026-01-01',
        '00000000-0000-0000-0031-0000000000cc');

-- Archiviazione: prima le sezioni, poi le carte (una madre con sezioni attive non si archivia). ca, c4, c6, c9, cd restano attive.
update public.cards set archived = true
 where id in ('00000000-0000-0000-0031-0000000000d1', '00000000-0000-0000-0031-0000000000d2', '00000000-0000-0000-0031-0000000000d3');
update public.cards set archived = true
 where id in ('00000000-0000-0000-0031-0000000000c1', '00000000-0000-0000-0031-0000000000c2', '00000000-0000-0000-0031-0000000000c3',
              '00000000-0000-0000-0031-0000000000c5', '00000000-0000-0000-0031-0000000000c7', '00000000-0000-0000-0031-0000000000c8',
              '00000000-0000-0000-0031-0000000000cb', '00000000-0000-0000-0031-0000000000cc', '00000000-0000-0000-0031-0000000000ce',
              '00000000-0000-0000-0031-0000000000cf');

-- Le prove 01-12 chiamano delete_card col ruolo authenticated e l'identita del primo utente (a1), membro di b1 e non di b3.
-- Il ruolo torna a postgres prima di leggere e di scrivere in esiti (la tabella temporanea e sua); nel ramo d'errore lo riporta
-- il rollback del blocco piu un reset role esplicito.

-- 01. carta archiviata senza movimenti: cancellata, riga sparita.
do $$
declare
    v_esito text;
begin
    set local role authenticated;
    set local request.jwt.claims = '{"sub":"00000000-0000-0000-0031-0000000000a1","role":"authenticated"}';
    v_esito := public.delete_card('00000000-0000-0000-0031-0000000000c1');
    reset role;
    reset request.jwt.claims;
    insert into esiti values ('01 carta archiviata senza movimenti: cancellata, riga sparita',
        case when v_esito = 'cancellata' and not exists (select 1 from public.cards where id = '00000000-0000-0000-0031-0000000000c1') then 'ok'
             else 'KO: esito ' || coalesce(v_esito, 'null') end);
exception when others then
    reset role;
    insert into esiti values ('01 carta archiviata senza movimenti: cancellata, riga sparita', 'KO: ' || sqlerrm);
end $$;

-- 02. carta archiviata con una spesa: nascosta, deleted_at valorizzata, la spesa resta col suo card_id.
do $$
declare
    v_esito text;
begin
    set local role authenticated;
    set local request.jwt.claims = '{"sub":"00000000-0000-0000-0031-0000000000a1","role":"authenticated"}';
    v_esito := public.delete_card('00000000-0000-0000-0031-0000000000c2');
    reset role;
    reset request.jwt.claims;
    insert into esiti values ('02 carta archiviata con una spesa: nascosta, deleted_at valorizzata, la spesa resta con la carta',
        case when v_esito = 'nascosta'
                  and exists (select 1 from public.cards where id = '00000000-0000-0000-0031-0000000000c2' and deleted_at is not null and archived)
                  and exists (select 1 from public.expenses where card_id = '00000000-0000-0000-0031-0000000000c2') then 'ok'
             else 'KO: esito ' || coalesce(v_esito, 'null') end);
exception when others then
    reset role;
    insert into esiti values ('02 carta archiviata con una spesa: nascosta, deleted_at valorizzata, la spesa resta con la carta', 'KO: ' || sqlerrm);
end $$;

-- 03. carta archiviata con un trasferimento da un'altra carta (c4 verso c3): nascosta; il saldo di c4 non cambia e il trasferimento c'e ancora.
do $$
declare
    v_esito text;
    v_prima numeric;
    v_dopo numeric;
begin
    v_prima := pg_temp.saldo('00000000-0000-0000-0031-0000000000c4');
    set local role authenticated;
    set local request.jwt.claims = '{"sub":"00000000-0000-0000-0031-0000000000a1","role":"authenticated"}';
    v_esito := public.delete_card('00000000-0000-0000-0031-0000000000c3');
    reset role;
    reset request.jwt.claims;
    v_dopo := pg_temp.saldo('00000000-0000-0000-0031-0000000000c4');
    insert into esiti values ('03 carta con un trasferimento da un''altra: nascosta, saldo dell''altra invariato, trasferimento ancora li',
        case when v_esito = 'nascosta' and v_prima = 70 and v_dopo = v_prima
                  and exists (select 1 from public.card_transfers
                               where from_card_id = '00000000-0000-0000-0031-0000000000c4' and to_card_id = '00000000-0000-0000-0031-0000000000c3') then 'ok'
             else 'KO: esito ' || coalesce(v_esito, 'null') || ' saldo prima ' || coalesce(v_prima::text, 'null') || ' dopo ' || coalesce(v_dopo::text, 'null') end);
exception when others then
    reset role;
    insert into esiti values ('03 carta con un trasferimento da un''altra: nascosta, saldo dell''altra invariato, trasferimento ancora li', 'KO: ' || sqlerrm);
end $$;

-- 04. carta archiviata con la sola regola di passaggio (c6 verso c5): nascosta, la regola c'e ancora.
do $$
declare
    v_esito text;
begin
    set local role authenticated;
    set local request.jwt.claims = '{"sub":"00000000-0000-0000-0031-0000000000a1","role":"authenticated"}';
    v_esito := public.delete_card('00000000-0000-0000-0031-0000000000c5');
    reset role;
    reset request.jwt.claims;
    insert into esiti values ('04 carta archiviata con la sola regola di passaggio: nascosta, regola ancora li',
        case when v_esito = 'nascosta'
                  and exists (select 1 from public.cards where id = '00000000-0000-0000-0031-0000000000c5' and deleted_at is not null)
                  and exists (select 1 from public.card_transfer_rules where id = '00000000-0000-0000-0031-0000000000e1') then 'ok'
             else 'KO: esito ' || coalesce(v_esito, 'null') end);
exception when others then
    reset role;
    insert into esiti values ('04 carta archiviata con la sola regola di passaggio: nascosta, regola ancora li', 'KO: ' || sqlerrm);
end $$;

-- 05. madre archiviata senza movimenti con una sezione vuota archiviata: cancellata, spariscono tutte e due.
do $$
declare
    v_esito text;
begin
    set local role authenticated;
    set local request.jwt.claims = '{"sub":"00000000-0000-0000-0031-0000000000a1","role":"authenticated"}';
    v_esito := public.delete_card('00000000-0000-0000-0031-0000000000c7');
    reset role;
    reset request.jwt.claims;
    insert into esiti values ('05 madre senza movimenti con sezione vuota: cancellata, spariscono madre e sezione',
        case when v_esito = 'cancellata'
                  and not exists (select 1 from public.cards where id in ('00000000-0000-0000-0031-0000000000c7', '00000000-0000-0000-0031-0000000000d1')) then 'ok'
             else 'KO: esito ' || coalesce(v_esito, 'null') end);
exception when others then
    reset role;
    insert into esiti values ('05 madre senza movimenti con sezione vuota: cancellata, spariscono madre e sezione', 'KO: ' || sqlerrm);
end $$;

-- 06. madre senza movimenti propri con una sezione che ha un trasferimento da fuori (c9 verso d2): nascosta, deleted_at su tutte e due.
do $$
declare
    v_esito text;
begin
    set local role authenticated;
    set local request.jwt.claims = '{"sub":"00000000-0000-0000-0031-0000000000a1","role":"authenticated"}';
    v_esito := public.delete_card('00000000-0000-0000-0031-0000000000c8');
    reset role;
    reset request.jwt.claims;
    insert into esiti values ('06 madre con una sezione mossa da fuori: nascosta, deleted_at su madre e sezione',
        case when v_esito = 'nascosta'
                  and (select count(*) from public.cards
                        where id in ('00000000-0000-0000-0031-0000000000c8', '00000000-0000-0000-0031-0000000000d2')
                          and deleted_at is not null and archived) = 2
                  and exists (select 1 from public.card_transfers
                               where from_card_id = '00000000-0000-0000-0031-0000000000c9' and to_card_id = '00000000-0000-0000-0031-0000000000d2') then 'ok'
             else 'KO: esito ' || coalesce(v_esito, 'null') end);
exception when others then
    reset role;
    insert into esiti values ('06 madre con una sezione mossa da fuori: nascosta, deleted_at su madre e sezione', 'KO: ' || sqlerrm);
end $$;

-- 07. sezione archiviata con movimenti sotto una madre attiva (ca): nascosta, la madre resta attiva col suo saldo.
do $$
declare
    v_esito text;
    v_prima numeric;
    v_dopo numeric;
begin
    v_prima := pg_temp.saldo('00000000-0000-0000-0031-0000000000ca');
    set local role authenticated;
    set local request.jwt.claims = '{"sub":"00000000-0000-0000-0031-0000000000a1","role":"authenticated"}';
    v_esito := public.delete_card('00000000-0000-0000-0031-0000000000d3');
    reset role;
    reset request.jwt.claims;
    v_dopo := pg_temp.saldo('00000000-0000-0000-0031-0000000000ca');
    insert into esiti values ('07 sezione con movimenti sotto una madre attiva: nascosta, la madre resta attiva col suo saldo',
        case when v_esito = 'nascosta' and v_prima = 80 and v_dopo = v_prima
                  and exists (select 1 from public.cards where id = '00000000-0000-0000-0031-0000000000d3' and deleted_at is not null)
                  and exists (select 1 from public.cards where id = '00000000-0000-0000-0031-0000000000ca' and not archived and deleted_at is null) then 'ok'
             else 'KO: esito ' || coalesce(v_esito, 'null') || ' saldo prima ' || coalesce(v_prima::text, 'null') || ' dopo ' || coalesce(v_dopo::text, 'null') end);
exception when others then
    reset role;
    insert into esiti values ('07 sezione con movimenti sotto una madre attiva: nascosta, la madre resta attiva col suo saldo', 'KO: ' || sqlerrm);
end $$;

-- 08. carta-fondo archiviata senza movimenti propri: cancellata; la ricorrente c'e ancora con is_fund false.
do $$
declare
    v_esito text;
begin
    set local role authenticated;
    set local request.jwt.claims = '{"sub":"00000000-0000-0000-0031-0000000000a1","role":"authenticated"}';
    v_esito := public.delete_card('00000000-0000-0000-0031-0000000000cb');
    reset role;
    reset request.jwt.claims;
    insert into esiti values ('08 carta-fondo senza movimenti: cancellata, la ricorrente resta con is_fund false',
        case when v_esito = 'cancellata'
                  and not exists (select 1 from public.cards where id = '00000000-0000-0000-0031-0000000000cb')
                  and exists (select 1 from public.recurring_expenses where id = '00000000-0000-0000-0031-0000000000f1' and not is_fund) then 'ok'
             else 'KO: esito ' || coalesce(v_esito, 'null') end);
exception when others then
    reset role;
    insert into esiti values ('08 carta-fondo senza movimenti: cancellata, la ricorrente resta con is_fund false', 'KO: ' || sqlerrm);
end $$;

-- 09. la ricorrente che usciva dalla carta cc (con una spesa, quindi nascosta) perde card_id; la spesa resta sulla carta.
do $$
declare
    v_esito text;
begin
    set local role authenticated;
    set local request.jwt.claims = '{"sub":"00000000-0000-0000-0031-0000000000a1","role":"authenticated"}';
    v_esito := public.delete_card('00000000-0000-0000-0031-0000000000cc');
    reset role;
    reset request.jwt.claims;
    insert into esiti values ('09 la ricorrente che usciva dalla carta nascosta ha card_id null',
        case when v_esito = 'nascosta'
                  and exists (select 1 from public.recurring_expenses where id = '00000000-0000-0000-0031-0000000000a9' and card_id is null)
                  and exists (select 1 from public.expenses where card_id = '00000000-0000-0000-0031-0000000000cc') then 'ok'
             else 'KO: esito ' || coalesce(v_esito, 'null') end);
exception when others then
    reset role;
    insert into esiti values ('09 la ricorrente che usciva dalla carta nascosta ha card_id null', 'KO: ' || sqlerrm);
end $$;

-- 10. rifiutato: carta attiva (cd). Messaggio dell'archiviazione, la carta resta.
do $$ begin
    set local role authenticated;
    set local request.jwt.claims = '{"sub":"00000000-0000-0000-0031-0000000000a1","role":"authenticated"}';
    perform public.delete_card('00000000-0000-0000-0031-0000000000cd');
    reset role;
    reset request.jwt.claims;
    insert into esiti values ('10 rifiutato: carta attiva', 'KO: accettata');
exception when others then
    reset role;
    insert into esiti values ('10 rifiutato: carta attiva',
        case when sqlerrm like '%archivia la carta%'
                  and exists (select 1 from public.cards where id = '00000000-0000-0000-0031-0000000000cd' and deleted_at is null) then 'ok'
             else 'KO: ' || sqlerrm end);
end $$;

-- 11. rifiutato: carta di un altro spazio (ce, in b3). Messaggio unico, la carta resta.
do $$ begin
    set local role authenticated;
    set local request.jwt.claims = '{"sub":"00000000-0000-0000-0031-0000000000a1","role":"authenticated"}';
    perform public.delete_card('00000000-0000-0000-0031-0000000000ce');
    reset role;
    reset request.jwt.claims;
    insert into esiti values ('11 rifiutato: carta di un altro spazio', 'KO: accettata');
exception when others then
    reset role;
    insert into esiti values ('11 rifiutato: carta di un altro spazio',
        case when sqlerrm like 'Carta non trovata%'
                  and exists (select 1 from public.cards where id = '00000000-0000-0000-0031-0000000000ce' and deleted_at is null) then 'ok'
             else 'KO: ' || sqlerrm end);
end $$;

-- 12. rifiutato: carta gia nascosta (c2, dalla prova 02), chiamata una seconda volta. Stesso messaggio unico.
do $$ begin
    set local role authenticated;
    set local request.jwt.claims = '{"sub":"00000000-0000-0000-0031-0000000000a1","role":"authenticated"}';
    perform public.delete_card('00000000-0000-0000-0031-0000000000c2');
    reset role;
    reset request.jwt.claims;
    insert into esiti values ('12 rifiutato: carta gia nascosta, seconda chiamata', 'KO: accettata');
exception when others then
    reset role;
    insert into esiti values ('12 rifiutato: carta gia nascosta, seconda chiamata',
        case when sqlerrm like 'Carta non trovata%' then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- 13. rifiutato: senza utente (claims vuoti).
do $$ begin
    set local role authenticated;
    set local request.jwt.claims = '{}';
    perform public.delete_card('00000000-0000-0000-0031-0000000000cd');
    reset role;
    reset request.jwt.claims;
    insert into esiti values ('13 rifiutato: senza utente', 'KO: accettata');
exception when others then
    reset role;
    insert into esiti values ('13 rifiutato: senza utente',
        case when sqlerrm = 'non autenticato' then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- 14. rifiutato: spesa nuova sulla carta nascosta (c2), col ruolo authenticated. Lo rifiuta il controllo gia esistente della carta archiviata.
do $$ begin
    set local role authenticated;
    set local request.jwt.claims = '{"sub":"00000000-0000-0000-0031-0000000000a1","role":"authenticated"}';
    insert into public.expenses (space_id, paid_by, amount, description, category, card_id)
    values ('00000000-0000-0000-0031-0000000000b1', '00000000-0000-0000-0031-0000000000a1', 3, 'Su carta nascosta', 'Altro',
            '00000000-0000-0000-0031-0000000000c2');
    reset role;
    reset request.jwt.claims;
    insert into esiti values ('14 rifiutato: spesa nuova sulla carta nascosta', 'KO: accettata');
exception when others then
    reset role;
    insert into esiti values ('14 rifiutato: spesa nuova sulla carta nascosta',
        case when sqlerrm like 'La carta scelta%archiviata%' then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- 15a. rifiutato: trasferimento verso la carta nascosta (da c6 a c2), col ruolo authenticated.
do $$ begin
    set local role authenticated;
    set local request.jwt.claims = '{"sub":"00000000-0000-0000-0031-0000000000a1","role":"authenticated"}';
    insert into public.card_transfers (space_id, from_card_id, to_card_id, amount, created_by)
    values ('00000000-0000-0000-0031-0000000000b1', '00000000-0000-0000-0031-0000000000c6',
            '00000000-0000-0000-0031-0000000000c2', 10, '00000000-0000-0000-0031-0000000000a1');
    reset role;
    reset request.jwt.claims;
    insert into esiti values ('15a rifiutato: trasferimento verso la carta nascosta', 'KO: accettato');
exception when others then
    reset role;
    insert into esiti values ('15a rifiutato: trasferimento verso la carta nascosta',
        case when sqlerrm like 'La carta di arrivo%archiviata%' then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- 15b. rifiutato: trasferimento dalla carta nascosta (da c2 a c6), col ruolo authenticated.
do $$ begin
    set local role authenticated;
    set local request.jwt.claims = '{"sub":"00000000-0000-0000-0031-0000000000a1","role":"authenticated"}';
    insert into public.card_transfers (space_id, from_card_id, to_card_id, amount, created_by)
    values ('00000000-0000-0000-0031-0000000000b1', '00000000-0000-0000-0031-0000000000c2',
            '00000000-0000-0000-0031-0000000000c6', 10, '00000000-0000-0000-0031-0000000000a1');
    reset role;
    reset request.jwt.claims;
    insert into esiti values ('15b rifiutato: trasferimento dalla carta nascosta', 'KO: accettato');
exception when others then
    reset role;
    insert into esiti values ('15b rifiutato: trasferimento dalla carta nascosta',
        case when sqlerrm like 'La carta di partenza%archiviata%' then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- 16. rifiutato: regola di passaggio verso la carta nascosta (da c6 a c2), col ruolo authenticated.
do $$ begin
    set local role authenticated;
    set local request.jwt.claims = '{"sub":"00000000-0000-0000-0031-0000000000a1","role":"authenticated"}';
    insert into public.card_transfer_rules (space_id, from_card_id, to_card_id, mode, amount, cadence, day_of_month, created_by)
    values ('00000000-0000-0000-0031-0000000000b1', '00000000-0000-0000-0031-0000000000c6',
            '00000000-0000-0000-0031-0000000000c2', 'fisso', 10, 'mensile', 1, '00000000-0000-0000-0031-0000000000a1');
    reset role;
    reset request.jwt.claims;
    insert into esiti values ('16 rifiutato: regola di passaggio verso la carta nascosta', 'KO: accettata');
exception when others then
    reset role;
    insert into esiti values ('16 rifiutato: regola di passaggio verso la carta nascosta',
        case when sqlerrm like 'La carta di arrivo%archiviata%' then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- 17. rifiutato: riattivare la carta nascosta (c2, archived = false), col ruolo authenticated. Lo rifiuta il vincolo cards_eliminata_archiviata.
do $$ begin
    set local role authenticated;
    set local request.jwt.claims = '{"sub":"00000000-0000-0000-0031-0000000000a1","role":"authenticated"}';
    update public.cards set archived = false where id = '00000000-0000-0000-0031-0000000000c2';
    reset role;
    reset request.jwt.claims;
    insert into esiti values ('17 rifiutato: riattivare la carta nascosta', 'KO: accettato');
exception when others then
    reset role;
    insert into esiti values ('17 rifiutato: riattivare la carta nascosta',
        case when sqlerrm like '%cards_eliminata_archiviata%' then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- 18a. rifiutato: update di deleted_at col ruolo authenticated (nessun grant sulla colonna).
do $$ begin
    set local role authenticated;
    set local request.jwt.claims = '{"sub":"00000000-0000-0000-0031-0000000000a1","role":"authenticated"}';
    update public.cards set deleted_at = null where id = '00000000-0000-0000-0031-0000000000c2';
    reset role;
    reset request.jwt.claims;
    insert into esiti values ('18a rifiutato: update di deleted_at (nessun grant)', 'KO: accettato');
exception when others then
    reset role;
    insert into esiti values ('18a rifiutato: update di deleted_at (nessun grant)',
        case when sqlerrm like 'permission denied%' then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- 18b. rifiutato: delete from cards col ruolo authenticated (nessun grant di delete).
do $$ begin
    set local role authenticated;
    set local request.jwt.claims = '{"sub":"00000000-0000-0000-0031-0000000000a1","role":"authenticated"}';
    delete from public.cards where id = '00000000-0000-0000-0031-0000000000c2';
    reset role;
    reset request.jwt.claims;
    insert into esiti values ('18b rifiutato: delete from cards (nessun grant)', 'KO: accettato');
exception when others then
    reset role;
    insert into esiti values ('18b rifiutato: delete from cards (nessun grant)',
        case when sqlerrm like 'permission denied%' then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- 19. rifiutato: carta-fondo (cf) con un fondo pagato da a1, chiamata da a2 (membro di b1, non proprietario). Messaggio del fondo di un'altra persona,
-- la carta resta con fund_id e il fondo e ancora acceso.
do $$ begin
    set local role authenticated;
    set local request.jwt.claims = '{"sub":"00000000-0000-0000-0031-0000000000a2","role":"authenticated"}';
    perform public.delete_card('00000000-0000-0000-0031-0000000000cf');
    reset role;
    reset request.jwt.claims;
    insert into esiti values ('19 rifiutato: carta collegata al fondo di un''altra persona', 'KO: accettata');
exception when others then
    reset role;
    insert into esiti values ('19 rifiutato: carta collegata al fondo di un''altra persona',
        case when sqlerrm like '%fondo di un''altra persona%'
                  and exists (select 1 from public.cards where id = '00000000-0000-0000-0031-0000000000cf' and deleted_at is null and fund_id is not null)
                  and exists (select 1 from public.recurring_expenses where id = '00000000-0000-0000-0031-0000000000f2' and is_fund) then 'ok'
             else 'KO: ' || sqlerrm end);
end $$;

-- 19b. la stessa carta, chiamata da a1 che paga il fondo: cancellata.
do $$
declare
    v_esito text;
begin
    set local role authenticated;
    set local request.jwt.claims = '{"sub":"00000000-0000-0000-0031-0000000000a1","role":"authenticated"}';
    v_esito := public.delete_card('00000000-0000-0000-0031-0000000000cf');
    reset role;
    reset request.jwt.claims;
    insert into esiti values ('19b la stessa carta, chiamata da chi paga il fondo: cancellata',
        case when v_esito = 'cancellata'
                  and not exists (select 1 from public.cards where id = '00000000-0000-0000-0031-0000000000cf') then 'ok'
             else 'KO: esito ' || coalesce(v_esito, 'null') end);
exception when others then
    reset role;
    insert into esiti values ('19b la stessa carta, chiamata da chi paga il fondo: cancellata', 'KO: ' || sqlerrm);
end $$;

-- 30. privilegi: anon non esegue delete_card, authenticated si; anon senza privilegi su cards.deleted_at; authenticated non la scrive.
insert into esiti values
    ('30 anon non esegue delete_card',
        case when not has_function_privilege('anon', 'public.delete_card(uuid)', 'EXECUTE') then 'ok' else 'KO' end),
    ('30 authenticated esegue delete_card',
        case when has_function_privilege('authenticated', 'public.delete_card(uuid)', 'EXECUTE') then 'ok' else 'KO' end),
    ('30 anon: nessun privilegio su cards.deleted_at',
        case when not has_column_privilege('anon', 'public.cards', 'deleted_at', 'SELECT,INSERT,UPDATE') then 'ok' else 'KO' end),
    ('30 authenticated: nessun insert/update su cards.deleted_at e nessun delete su cards',
        case when not has_column_privilege('authenticated', 'public.cards', 'deleted_at', 'INSERT,UPDATE')
                  and not has_table_privilege('authenticated', 'public.cards', 'DELETE') then 'ok' else 'KO' end);

select controllo, esito from esiti order by 1;

rollback;
