-- database: Supabase locale (postgres, porta 54322 o quella configurata) - da lanciare dopo le migration 20261222200000_entrate_su_carta.sql e 20261222300000_obiettivi_da_parte.sql
-- Senza accenti per attraversare il terminale Windows e psql nel container Linux.
-- Scrive solo dentro una transazione che finisce in rollback: nessun dato resta. Ogni riga e "controllo | esito": tutte devono dire ok.
-- Come si esegue (sul database locale, senza reset: le migration sono idempotenti, e si lanciano due volte per provarlo):
-- docker exec -i supabase_db_Eton psql -U postgres -d postgres -v ON_ERROR_STOP=1 -f - < supabase/migrations/20261222200000_entrate_su_carta.sql
-- docker exec -i supabase_db_Eton psql -U postgres -d postgres -v ON_ERROR_STOP=1 -f - < supabase/migrations/20261222300000_obiettivi_da_parte.sql
-- docker exec -i supabase_db_Eton psql -U postgres -d postgres -v ON_ERROR_STOP=1 -f - < handoff/62-dati-entrate-obiettivi/verifica-entrate-obiettivi.sql
-- Gira come postgres (salta la RLS, ma vincoli e trigger scattano) tranne le prove A e G, che girano col ruolo authenticated o anon.
-- Un rifiuto e "ok" solo se il messaggio, il vincolo o il codice d'errore e quello atteso.

begin;

create temp table esiti (controllo text, esito text);

-- Tre utenti: a1 proprietario di b1, a3 membro di b1 non proprietario, a2 estraneo a b1 (proprietario di b3). b2 e un secondo spazio di a1.
insert into auth.users (id, email) values
    ('00000000-0000-0000-0062-0000000000a1', 'verifica-entrate-obiettivi@example.invalid'),
    ('00000000-0000-0000-0062-0000000000a2', 'verifica-entrate-obiettivi-estraneo@example.invalid'),
    ('00000000-0000-0000-0062-0000000000a3', 'verifica-entrate-obiettivi-membro@example.invalid');
insert into public.spaces (id, name, owner_id) values
    ('00000000-0000-0000-0062-0000000000b1', 'Prova uno', '00000000-0000-0000-0062-0000000000a1'),
    ('00000000-0000-0000-0062-0000000000b2', 'Prova due', '00000000-0000-0000-0062-0000000000a1'),
    ('00000000-0000-0000-0062-0000000000b3', 'Prova altrui', '00000000-0000-0000-0062-0000000000a2');
insert into public.space_members (space_id, user_id) values
    ('00000000-0000-0000-0062-0000000000b1', '00000000-0000-0000-0062-0000000000a1'),
    ('00000000-0000-0000-0062-0000000000b1', '00000000-0000-0000-0062-0000000000a3'),
    ('00000000-0000-0000-0062-0000000000b3', '00000000-0000-0000-0062-0000000000a2')
on conflict do nothing;

-- f1: la ricorrente-fondo che alimenta la carta c3.
insert into public.recurring_expenses (id, space_id, paid_by, amount, description, category, day_of_month, starts_on, is_fund)
values ('00000000-0000-0000-0062-0000000000f1', '00000000-0000-0000-0062-0000000000b1',
        '00000000-0000-0000-0062-0000000000a1', 10, 'Fondo di prova', 'Altro', 1, '2026-01-01', true);

-- c1 di pagamento; c2 archiviata; c3 carta-fondo; c7 in un altro spazio (b2); c8 nello spazio altrui (b3);
-- d1, d2, d3 salvadanai e d4 investimento sotto c1.
insert into public.cards (id, space_id, name, archived, fund_id) values
    ('00000000-0000-0000-0062-0000000000c1', '00000000-0000-0000-0062-0000000000b1', 'Normale', false, null),
    ('00000000-0000-0000-0062-0000000000c2', '00000000-0000-0000-0062-0000000000b1', 'Archiviata', true, null),
    ('00000000-0000-0000-0062-0000000000c3', '00000000-0000-0000-0062-0000000000b1', 'Fondo', false, '00000000-0000-0000-0062-0000000000f1'),
    ('00000000-0000-0000-0062-0000000000c7', '00000000-0000-0000-0062-0000000000b2', 'Altro spazio', false, null),
    ('00000000-0000-0000-0062-0000000000c8', '00000000-0000-0000-0062-0000000000b3', 'Altrui', false, null);
insert into public.cards (id, space_id, name, kind, parent_id) values
    ('00000000-0000-0000-0062-0000000000d1', '00000000-0000-0000-0062-0000000000b1', 'Salvadanaio uno', 'risparmio', '00000000-0000-0000-0062-0000000000c1'),
    ('00000000-0000-0000-0062-0000000000d2', '00000000-0000-0000-0062-0000000000b1', 'Salvadanaio due', 'risparmio', '00000000-0000-0000-0062-0000000000c1'),
    ('00000000-0000-0000-0062-0000000000d3', '00000000-0000-0000-0062-0000000000b1', 'Salvadanaio tre', 'risparmio', '00000000-0000-0000-0062-0000000000c1'),
    ('00000000-0000-0000-0062-0000000000d4', '00000000-0000-0000-0062-0000000000b1', 'Investimento', 'investimento', '00000000-0000-0000-0062-0000000000c1');

-- ---------- entrate su carta ----------

-- E01. accettata: entrata con una carta di pagamento dello stesso spazio, e la carta resta scritta.
do $$
declare
    v_e public.expenses;
begin
    insert into public.expenses (id, space_id, paid_by, amount, description, category, kind, card_id)
    values ('00000000-0000-0000-0062-000000000101', '00000000-0000-0000-0062-0000000000b1', '00000000-0000-0000-0062-0000000000a1',
            10, 'Entrata con carta', 'Stipendio', 'income', '00000000-0000-0000-0062-0000000000c1');
    select * into v_e from public.expenses where id = '00000000-0000-0000-0062-000000000101';
    insert into esiti values ('E01 accettata: entrata con una carta di pagamento dello stesso spazio',
        case when v_e.kind = 'income' and v_e.card_id = '00000000-0000-0000-0062-0000000000c1' then 'ok'
             else 'KO: kind ' || coalesce(v_e.kind, 'null') || ' card_id ' || coalesce(v_e.card_id::text, 'null') end);
exception when others then
    insert into esiti values ('E01 accettata: entrata con una carta di pagamento dello stesso spazio', 'KO: ' || sqlerrm);
end $$;

-- E02. accettata: entrata senza carta.
do $$
declare
    v_e public.expenses;
begin
    insert into public.expenses (id, space_id, paid_by, amount, description, category, kind)
    values ('00000000-0000-0000-0062-000000000102', '00000000-0000-0000-0062-0000000000b1', '00000000-0000-0000-0062-0000000000a1',
            10, 'Entrata senza carta', 'Stipendio', 'income');
    select * into v_e from public.expenses where id = '00000000-0000-0000-0062-000000000102';
    insert into esiti values ('E02 accettata: entrata senza carta',
        case when v_e.kind = 'income' and v_e.card_id is null then 'ok'
             else 'KO: kind ' || coalesce(v_e.kind, 'null') || ' card_id ' || coalesce(v_e.card_id::text, 'null') end);
exception when others then
    insert into esiti values ('E02 accettata: entrata senza carta', 'KO: ' || sqlerrm);
end $$;

-- E03. rifiutata: carta-fondo.
do $$ begin
    insert into public.expenses (space_id, paid_by, amount, description, category, kind, card_id)
    values ('00000000-0000-0000-0062-0000000000b1', '00000000-0000-0000-0062-0000000000a1',
            10, 'Entrata su fondo', 'Stipendio', 'income', '00000000-0000-0000-0062-0000000000c3');
    insert into esiti values ('E03 rifiutata: entrata con una carta-fondo', 'KO: accettata');
exception when others then
    insert into esiti values ('E03 rifiutata: entrata con una carta-fondo',
        case when sqlerrm like '%alimentata da un fondo%' then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- E04. rifiutata: carta di un altro spazio.
do $$ begin
    insert into public.expenses (space_id, paid_by, amount, description, category, kind, card_id)
    values ('00000000-0000-0000-0062-0000000000b1', '00000000-0000-0000-0062-0000000000a1',
            10, 'Entrata altro spazio', 'Stipendio', 'income', '00000000-0000-0000-0062-0000000000c7');
    insert into esiti values ('E04 rifiutata: entrata con una carta di un altro spazio', 'KO: accettata');
exception when others then
    insert into esiti values ('E04 rifiutata: entrata con una carta di un altro spazio',
        case when sqlerrm like 'La carta scelta%' then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- E05. rifiutata: carta archiviata.
do $$ begin
    insert into public.expenses (space_id, paid_by, amount, description, category, kind, card_id)
    values ('00000000-0000-0000-0062-0000000000b1', '00000000-0000-0000-0062-0000000000a1',
            10, 'Entrata su archiviata', 'Stipendio', 'income', '00000000-0000-0000-0062-0000000000c2');
    insert into esiti values ('E05 rifiutata: entrata con una carta archiviata', 'KO: accettata');
exception when others then
    insert into esiti values ('E05 rifiutata: entrata con una carta archiviata',
        case when sqlerrm like 'La carta scelta%' then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- E06. rifiutata: sezione (salvadanaio).
do $$ begin
    insert into public.expenses (space_id, paid_by, amount, description, category, kind, card_id)
    values ('00000000-0000-0000-0062-0000000000b1', '00000000-0000-0000-0062-0000000000a1',
            10, 'Entrata su sezione', 'Stipendio', 'income', '00000000-0000-0000-0062-0000000000d1');
    insert into esiti values ('E06 rifiutata: entrata con una sezione', 'KO: accettata');
exception when others then
    insert into esiti values ('E06 rifiutata: entrata con una sezione',
        case when sqlerrm like 'Questa % una sezione%' then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- E07. rifiutata: entrata con fund_id.
do $$ begin
    insert into public.expenses (space_id, paid_by, amount, description, category, kind, fund_id)
    values ('00000000-0000-0000-0062-0000000000b1', '00000000-0000-0000-0062-0000000000a1',
            10, 'Entrata dal fondo', 'Stipendio', 'income', '00000000-0000-0000-0062-0000000000f1');
    insert into esiti values ('E07 rifiutata: entrata con fund_id', 'KO: accettata');
exception when others then
    insert into esiti values ('E07 rifiutata: entrata con fund_id',
        case when sqlerrm like '%expenses_fondo_solo_spese_a_mano%' then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- ---------- ricorrenti ----------

-- R01. accettata: ricorrente di entrata con carta, e la carta resta scritta.
do $$
declare
    v_carta uuid;
begin
    insert into public.recurring_expenses (id, space_id, paid_by, amount, description, category, day_of_month, starts_on, kind, card_id)
    values ('00000000-0000-0000-0062-0000000000e1', '00000000-0000-0000-0062-0000000000b1', '00000000-0000-0000-0062-0000000000a1',
            10, 'Entrata ricorrente con carta', 'Stipendio', 1, '2026-01-01', 'income', '00000000-0000-0000-0062-0000000000c1');
    select card_id into v_carta from public.recurring_expenses where id = '00000000-0000-0000-0062-0000000000e1';
    insert into esiti values ('R01 accettata: ricorrente di entrata con carta',
        case when v_carta = '00000000-0000-0000-0062-0000000000c1' then 'ok' else 'KO: card_id ' || coalesce(v_carta::text, 'null') end);
exception when others then
    insert into esiti values ('R01 accettata: ricorrente di entrata con carta', 'KO: ' || sqlerrm);
end $$;

-- R02. l'occorrenza della ricorrente di R01 eredita la carta (e il tipo), senza che l'insert li nomini.
do $$
declare
    v_e public.expenses;
begin
    insert into public.expenses (id, space_id, paid_by, amount, description, category, recurring_id, recurring_period)
    values ('00000000-0000-0000-0062-000000000103', '00000000-0000-0000-0062-0000000000b1', '00000000-0000-0000-0062-0000000000a1',
            10, 'Occorrenza di entrata', 'Stipendio', '00000000-0000-0000-0062-0000000000e1', '2026-12-01');
    select * into v_e from public.expenses where id = '00000000-0000-0000-0062-000000000103';
    insert into esiti values ('R02 l''occorrenza di una ricorrente di entrata eredita la carta',
        case when v_e.kind = 'income' and v_e.card_id = '00000000-0000-0000-0062-0000000000c1' then 'ok'
             else 'KO: kind ' || coalesce(v_e.kind, 'null') || ' card_id ' || coalesce(v_e.card_id::text, 'null') end);
exception when others then
    insert into esiti values ('R02 l''occorrenza di una ricorrente di entrata eredita la carta', 'KO: ' || sqlerrm);
end $$;

-- R03. rifiutata: ricorrente di entrata con carta-fondo.
do $$ begin
    insert into public.recurring_expenses (space_id, paid_by, amount, description, category, day_of_month, starts_on, kind, card_id)
    values ('00000000-0000-0000-0062-0000000000b1', '00000000-0000-0000-0062-0000000000a1',
            10, 'Entrata ricorrente su fondo', 'Stipendio', 1, '2026-01-01', 'income', '00000000-0000-0000-0062-0000000000c3');
    insert into esiti values ('R03 rifiutata: ricorrente di entrata con carta-fondo', 'KO: accettata');
exception when others then
    insert into esiti values ('R03 rifiutata: ricorrente di entrata con carta-fondo',
        case when sqlerrm like '%alimentata da un fondo%' then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- R04. rifiutata: ricorrente di entrata con la carta di un altro spazio.
do $$ begin
    insert into public.recurring_expenses (space_id, paid_by, amount, description, category, day_of_month, starts_on, kind, card_id)
    values ('00000000-0000-0000-0062-0000000000b1', '00000000-0000-0000-0062-0000000000a1',
            10, 'Entrata ricorrente altro spazio', 'Stipendio', 1, '2026-01-01', 'income', '00000000-0000-0000-0062-0000000000c7');
    insert into esiti values ('R04 rifiutata: ricorrente di entrata con carta di un altro spazio', 'KO: accettata');
exception when others then
    insert into esiti values ('R04 rifiutata: ricorrente di entrata con carta di un altro spazio',
        case when sqlerrm like 'La carta scelta%' then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- R05. rifiutata: carta su una ricorrente-fondo (is_fund), dal vincolo nuovo.
do $$ begin
    insert into public.recurring_expenses (space_id, paid_by, amount, description, category, day_of_month, starts_on, is_fund, card_id)
    values ('00000000-0000-0000-0062-0000000000b1', '00000000-0000-0000-0062-0000000000a1',
            10, 'Fondo con carta', 'Altro', 1, '2026-01-01', true, '00000000-0000-0000-0062-0000000000c1');
    insert into esiti values ('R05 rifiutata: carta su una ricorrente is_fund', 'KO: accettata');
exception when others then
    insert into esiti values ('R05 rifiutata: carta su una ricorrente is_fund',
        case when sqlerrm like '%recurring_expenses_carta_senza_fondo%' then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- R06. accettata: ricorrente di spesa con carta, come prima.
do $$
declare
    v_carta uuid;
begin
    insert into public.recurring_expenses (id, space_id, paid_by, amount, description, category, day_of_month, starts_on, card_id)
    values ('00000000-0000-0000-0062-0000000000e2', '00000000-0000-0000-0062-0000000000b1', '00000000-0000-0000-0062-0000000000a1',
            10, 'Spesa ricorrente con carta', 'Altro', 1, '2026-01-01', '00000000-0000-0000-0062-0000000000c1');
    select card_id into v_carta from public.recurring_expenses where id = '00000000-0000-0000-0062-0000000000e2';
    insert into esiti values ('R06 accettata: ricorrente di spesa con carta',
        case when v_carta = '00000000-0000-0000-0062-0000000000c1' then 'ok' else 'KO: card_id ' || coalesce(v_carta::text, 'null') end);
exception when others then
    insert into esiti values ('R06 accettata: ricorrente di spesa con carta', 'KO: ' || sqlerrm);
end $$;

-- ---------- col ruolo dell'app (authenticated, con la RLS) ----------
-- L'identita la legge auth.uid() da request.jwt.claims. Il ruolo torna a postgres prima di scrivere in esiti (la tabella
-- temporanea e sua), e nel ramo d'errore lo riporta il rollback del blocco.

-- A01. accettata: entrata con carta inserita da un membro dello spazio.
do $$
declare
    v_carta uuid;
begin
    set local role authenticated;
    set local request.jwt.claims = '{"sub":"00000000-0000-0000-0062-0000000000a3","role":"authenticated"}';
    insert into public.expenses (id, space_id, paid_by, amount, description, category, kind, card_id)
    values ('00000000-0000-0000-0062-000000000104', '00000000-0000-0000-0062-0000000000b1', '00000000-0000-0000-0062-0000000000a3',
            10, 'Entrata del membro', 'Stipendio', 'income', '00000000-0000-0000-0062-0000000000c1');
    select card_id into v_carta from public.expenses where id = '00000000-0000-0000-0062-000000000104';
    reset role;
    reset request.jwt.claims;
    insert into esiti values ('A01 accettata: entrata con carta col ruolo authenticated di un membro',
        case when v_carta = '00000000-0000-0000-0062-0000000000c1' then 'ok' else 'KO: card_id ' || coalesce(v_carta::text, 'null') end);
exception when others then
    reset role;
    insert into esiti values ('A01 accettata: entrata con carta col ruolo authenticated di un membro', 'KO: ' || sqlerrm);
end $$;

-- A02. rifiutata: la carta e di uno spazio non suo.
do $$ begin
    set local role authenticated;
    set local request.jwt.claims = '{"sub":"00000000-0000-0000-0062-0000000000a3","role":"authenticated"}';
    insert into public.expenses (space_id, paid_by, amount, description, category, kind, card_id)
    values ('00000000-0000-0000-0062-0000000000b1', '00000000-0000-0000-0062-0000000000a3',
            10, 'Entrata su carta altrui', 'Stipendio', 'income', '00000000-0000-0000-0062-0000000000c8');
    reset role;
    reset request.jwt.claims;
    insert into esiti values ('A02 rifiutata: entrata su una carta di uno spazio non suo col ruolo authenticated', 'KO: accettata');
exception when others then
    reset role;
    insert into esiti values ('A02 rifiutata: entrata su una carta di uno spazio non suo col ruolo authenticated',
        case when sqlerrm like 'La carta scelta%' then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- ---------- obiettivi ----------

-- G01. accettati: cifra e data su un salvadanaio.
do $$
declare
    v_importo numeric;
    v_data date;
begin
    set local role authenticated;
    set local request.jwt.claims = '{"sub":"00000000-0000-0000-0062-0000000000a1","role":"authenticated"}';
    update public.cards set goal_amount = 1500, goal_on = '2027-06-30' where id = '00000000-0000-0000-0062-0000000000d1';
    select goal_amount, goal_on into v_importo, v_data from public.cards where id = '00000000-0000-0000-0062-0000000000d1';
    reset role;
    reset request.jwt.claims;
    insert into esiti values ('G01 accettati: cifra e data su un salvadanaio col ruolo authenticated',
        case when v_importo = 1500 and v_data = '2027-06-30' then 'ok'
             else 'KO: ' || coalesce(v_importo::text, 'null') || ' ' || coalesce(v_data::text, 'null') end);
exception when others then
    reset role;
    insert into esiti values ('G01 accettati: cifra e data su un salvadanaio col ruolo authenticated', 'KO: ' || sqlerrm);
end $$;

-- G02. accettata: la sola cifra.
do $$
declare
    v_importo numeric;
    v_data date;
begin
    set local role authenticated;
    set local request.jwt.claims = '{"sub":"00000000-0000-0000-0062-0000000000a1","role":"authenticated"}';
    update public.cards set goal_amount = 200.50 where id = '00000000-0000-0000-0062-0000000000d2';
    select goal_amount, goal_on into v_importo, v_data from public.cards where id = '00000000-0000-0000-0062-0000000000d2';
    reset role;
    reset request.jwt.claims;
    insert into esiti values ('G02 accettata: la sola cifra',
        case when v_importo = 200.50 and v_data is null then 'ok'
             else 'KO: ' || coalesce(v_importo::text, 'null') || ' ' || coalesce(v_data::text, 'null') end);
exception when others then
    reset role;
    insert into esiti values ('G02 accettata: la sola cifra', 'KO: ' || sqlerrm);
end $$;

-- G03-G10. rifiutati, ciascuno dal suo vincolo. d3 non ha obiettivo, c1 e di pagamento, d4 e un investimento.
do $$
declare
    v_caso record;
    v_msg text;
begin
    for v_caso in
        select * from (values
            ('G03 rifiutata: la sola data', 'd3', 'goal_on = ''2027-06-30''', 'cards_obiettivo_data_con_importo'),
            ('G04 rifiutata: cifra zero', 'd3', 'goal_amount = 0', 'cards_obiettivo_positivo'),
            ('G05 rifiutata: cifra negativa', 'd3', 'goal_amount = -1', 'cards_obiettivo_positivo'),
            ('G06 rifiutata: cifra NaN', 'd3', 'goal_amount = ''NaN''', 'cards_obiettivo_positivo'),
            ('G07 rifiutata: data dell''anno 0001', 'd3', 'goal_amount = 100, goal_on = ''0001-01-01''', 'cards_obiettivo_data_valida'),
            ('G08 rifiutata: data dell''anno 3000', 'd3', 'goal_amount = 100, goal_on = ''3000-01-01''', 'cards_obiettivo_data_valida'),
            ('G09 rifiutato: obiettivo su una carta di pagamento', 'c1', 'goal_amount = 100', 'cards_obiettivo_solo_risparmio'),
            ('G10 rifiutato: obiettivo su un investimento', 'd4', 'goal_amount = 100', 'cards_obiettivo_solo_risparmio')
        ) as t (nome, carta, assegnazione, vincolo)
    loop
        begin
            set local role authenticated;
            set local request.jwt.claims = '{"sub":"00000000-0000-0000-0062-0000000000a1","role":"authenticated"}';
            execute format('update public.cards set %s where id = %L', v_caso.assegnazione,
                           '00000000-0000-0000-0062-0000000000' || v_caso.carta);
            reset role;
            reset request.jwt.claims;
            insert into esiti values (v_caso.nome, 'KO: accettato');
        exception when others then
            v_msg := sqlerrm;
            reset role;
            insert into esiti values (v_caso.nome, case when v_msg like '%' || v_caso.vincolo || '%' then 'ok' else 'KO: ' || v_msg end);
        end;
    end loop;
end $$;

-- G11. un membro non proprietario dello spazio scrive l'obiettivo.
do $$
declare
    v_righe integer;
    v_importo numeric;
begin
    set local role authenticated;
    set local request.jwt.claims = '{"sub":"00000000-0000-0000-0062-0000000000a3","role":"authenticated"}';
    update public.cards set goal_amount = 1600 where id = '00000000-0000-0000-0062-0000000000d1';
    get diagnostics v_righe = row_count;
    reset role;
    reset request.jwt.claims;
    select goal_amount into v_importo from public.cards where id = '00000000-0000-0000-0062-0000000000d1';
    insert into esiti values ('G11 un membro non proprietario dello spazio scrive l''obiettivo',
        case when v_righe = 1 and v_importo = 1600 then 'ok' else 'KO: righe ' || v_righe || ' cifra ' || coalesce(v_importo::text, 'null') end);
exception when others then
    reset role;
    insert into esiti values ('G11 un membro non proprietario dello spazio scrive l''obiettivo', 'KO: ' || sqlerrm);
end $$;

-- G12. un estraneo tocca zero righe.
do $$
declare
    v_righe integer;
    v_importo numeric;
begin
    set local role authenticated;
    set local request.jwt.claims = '{"sub":"00000000-0000-0000-0062-0000000000a2","role":"authenticated"}';
    update public.cards set goal_amount = 1 where id = '00000000-0000-0000-0062-0000000000d1';
    get diagnostics v_righe = row_count;
    reset role;
    reset request.jwt.claims;
    select goal_amount into v_importo from public.cards where id = '00000000-0000-0000-0062-0000000000d1';
    insert into esiti values ('G12 un estraneo tocca zero righe',
        case when v_righe = 0 and v_importo is distinct from 1 then 'ok' else 'KO: righe ' || v_righe end);
exception when others then
    reset role;
    insert into esiti values ('G12 un estraneo tocca zero righe', 'KO: ' || sqlerrm);
end $$;

-- G13. anon rifiutato.
do $$ begin
    set local role anon;
    update public.cards set goal_amount = 1 where id = '00000000-0000-0000-0062-0000000000d1';
    reset role;
    insert into esiti values ('G13 rifiutato: anon scrive un obiettivo', 'KO: accettato');
exception when others then
    reset role;
    insert into esiti values ('G13 rifiutato: anon scrive un obiettivo',
        case when sqlstate = '42501' then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- G14. rifiutato: goal_amount in un insert col ruolo authenticated (permesso negato).
do $$ begin
    set local role authenticated;
    set local request.jwt.claims = '{"sub":"00000000-0000-0000-0062-0000000000a1","role":"authenticated"}';
    insert into public.cards (space_id, created_by, name, kind, parent_id, goal_amount)
    values ('00000000-0000-0000-0062-0000000000b1', '00000000-0000-0000-0062-0000000000a1', 'Nuovo con obiettivo',
            'risparmio', '00000000-0000-0000-0062-0000000000c1', 100);
    reset role;
    reset request.jwt.claims;
    insert into esiti values ('G14 rifiutato: insert di goal_amount col ruolo authenticated', 'KO: accettato');
exception when others then
    reset role;
    insert into esiti values ('G14 rifiutato: insert di goal_amount col ruolo authenticated',
        case when sqlstate = '42501' then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- G15. un salvadanaio con obiettivo diventa investimento: l'update passa e le due colonne tornano null.
do $$
declare
    v_c record;
begin
    update public.cards set goal_amount = 300, goal_on = '2027-01-31' where id = '00000000-0000-0000-0062-0000000000d3';
    set local role authenticated;
    set local request.jwt.claims = '{"sub":"00000000-0000-0000-0062-0000000000a1","role":"authenticated"}';
    update public.cards set kind = 'investimento' where id = '00000000-0000-0000-0062-0000000000d3';
    reset role;
    reset request.jwt.claims;
    select kind, goal_amount, goal_on into v_c from public.cards where id = '00000000-0000-0000-0062-0000000000d3';
    insert into esiti values ('G15 da salvadanaio a investimento: l''update passa e l''obiettivo si svuota',
        case when v_c.kind = 'investimento' and v_c.goal_amount is null and v_c.goal_on is null then 'ok'
             else 'KO: ' || v_c.kind || ' ' || coalesce(v_c.goal_amount::text, 'null') || ' ' || coalesce(v_c.goal_on::text, 'null') end);
exception when others then
    reset role;
    insert into esiti values ('G15 da salvadanaio a investimento: l''update passa e l''obiettivo si svuota', 'KO: ' || sqlerrm);
end $$;

-- G16. svuotare l'obiettivo passa (d1 ha cifra e data da G01).
do $$
declare
    v_c record;
begin
    set local role authenticated;
    set local request.jwt.claims = '{"sub":"00000000-0000-0000-0062-0000000000a1","role":"authenticated"}';
    update public.cards set goal_amount = null, goal_on = null where id = '00000000-0000-0000-0062-0000000000d1';
    reset role;
    reset request.jwt.claims;
    select goal_amount, goal_on into v_c from public.cards where id = '00000000-0000-0000-0062-0000000000d1';
    insert into esiti values ('G16 svuotare l''obiettivo passa',
        case when v_c.goal_amount is null and v_c.goal_on is null then 'ok'
             else 'KO: ' || coalesce(v_c.goal_amount::text, 'null') || ' ' || coalesce(v_c.goal_on::text, 'null') end);
exception when others then
    reset role;
    insert into esiti values ('G16 svuotare l''obiettivo passa', 'KO: ' || sqlerrm);
end $$;

-- ---------- struttura ----------
insert into esiti
select 'S01 i vincoli expenses_carta_solo_spese e recurring_expenses_carta_solo_spese non esistono piu',
       case when not exists (select 1 from pg_constraint k
                              where k.conrelid in ('public.expenses'::regclass, 'public.recurring_expenses'::regclass)
                                and k.conname in ('expenses_carta_solo_spese', 'recurring_expenses_carta_solo_spese'))
            then 'ok' else 'KO' end;

insert into esiti
select 'S02 vincolo recurring_expenses_carta_senza_fondo presente e convalidato',
       case when exists (select 1 from pg_constraint k
                          where k.conrelid = 'public.recurring_expenses'::regclass and k.conname = 'recurring_expenses_carta_senza_fondo'
                            and k.contype = 'c' and k.convalidated)
            then 'ok' else 'KO' end;

select controllo, esito from esiti order by 1;

rollback;
