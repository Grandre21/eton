-- database: Supabase locale (postgres, porta 54322 o quella configurata) - da lanciare dopo la migration 20261219600000_investimenti_valore.sql
-- Senza accenti per attraversare il terminale Windows e psql nel container Linux.
-- Scrive solo dentro una transazione che finisce in rollback: nessun dato resta. Ogni riga e "controllo | esito": tutte devono dire ok.
-- Come si esegue (sul database locale, senza reset: la migration e idempotente):
-- docker exec -i supabase_db_Eton psql -U postgres -d postgres -v ON_ERROR_STOP=1 -f - < supabase/migrations/20261219600000_investimenti_valore.sql
-- docker exec -i supabase_db_Eton psql -U postgres -d postgres -v ON_ERROR_STOP=1 -f - < handoff/29-investimenti-e-allineamento/verifica-investimenti.sql
-- Gira come postgres (salta la RLS, ma vincoli e trigger scattano) tranne le prove 20-25, che girano col ruolo authenticated.
-- Un rifiuto e "ok" solo se il messaggio o il vincolo e quello atteso.
-- Nota: dentro una transazione now() e costante, quindi "entro un minuto da now()" prova che il valore e quello del database e non
-- quello mandato dal client (che e sempre il 2001 o un altro istante).

begin;

create temp table esiti (controllo text, esito text);

-- Due utenti (il trigger su auth.users crea da solo lo spazio personale di ciascuno), due spazi: b1 del primo, b3 del secondo.
-- L'utente a1 e membro solo di b1: b3 non e suo per la RLS.
insert into auth.users (id, email) values
    ('00000000-0000-0000-0029-0000000000a1', 'verifica-investimenti@example.invalid'),
    ('00000000-0000-0000-0029-0000000000a2', 'verifica-investimenti-altro@example.invalid');
insert into public.spaces (id, name, owner_id) values
    ('00000000-0000-0000-0029-0000000000b1', 'Prova uno', '00000000-0000-0000-0029-0000000000a1'),
    ('00000000-0000-0000-0029-0000000000b3', 'Prova altrui', '00000000-0000-0000-0029-0000000000a2');
insert into public.space_members (space_id, user_id)
values ('00000000-0000-0000-0029-0000000000b1', '00000000-0000-0000-0029-0000000000a1')
on conflict do nothing;

-- Carte di pagamento: c1 in b1, c8 in b3.
insert into public.cards (id, space_id, name) values
    ('00000000-0000-0000-0029-0000000000c1', '00000000-0000-0000-0029-0000000000b1', 'Carta uno'),
    ('00000000-0000-0000-0029-0000000000c8', '00000000-0000-0000-0029-0000000000b3', 'Altrui');
-- Sezioni sotto c1: e1 salvadanaio, e2..e7 investimenti (mai allineati, senza valore); sotto c8: e8 investimento altrui.
insert into public.cards (id, space_id, name, kind, parent_id) values
    ('00000000-0000-0000-0029-0000000000e1', '00000000-0000-0000-0029-0000000000b1', 'Salvadanaio', 'risparmio', '00000000-0000-0000-0029-0000000000c1'),
    ('00000000-0000-0000-0029-0000000000e2', '00000000-0000-0000-0029-0000000000b1', 'Investimento due', 'investimento', '00000000-0000-0000-0029-0000000000c1'),
    ('00000000-0000-0000-0029-0000000000e3', '00000000-0000-0000-0029-0000000000b1', 'Investimento tre', 'investimento', '00000000-0000-0000-0029-0000000000c1'),
    ('00000000-0000-0000-0029-0000000000e4', '00000000-0000-0000-0029-0000000000b1', 'Investimento quattro', 'investimento', '00000000-0000-0000-0029-0000000000c1'),
    ('00000000-0000-0000-0029-0000000000e5', '00000000-0000-0000-0029-0000000000b1', 'Investimento cinque', 'investimento', '00000000-0000-0000-0029-0000000000c1'),
    ('00000000-0000-0000-0029-0000000000e6', '00000000-0000-0000-0029-0000000000b1', 'Investimento sei', 'investimento', '00000000-0000-0000-0029-0000000000c1'),
    ('00000000-0000-0000-0029-0000000000e7', '00000000-0000-0000-0029-0000000000b1', 'Investimento sette', 'investimento', '00000000-0000-0000-0029-0000000000c1'),
    ('00000000-0000-0000-0029-0000000000e8', '00000000-0000-0000-0029-0000000000b3', 'Investimento altrui', 'investimento', '00000000-0000-0000-0029-0000000000c8');

-- 01. accettato: valore 1234.56 al 2026-12-01 su un investimento (e2): scritto, e aligned_at deciso dal database.
do $$
declare
    v_valore numeric;
    v_giorno date;
    v_allineata timestamptz;
begin
    update public.cards set market_value = 1234.56, market_value_on = '2026-12-01'
     where id = '00000000-0000-0000-0029-0000000000e2';
    select market_value, market_value_on, aligned_at into v_valore, v_giorno, v_allineata
      from public.cards where id = '00000000-0000-0000-0029-0000000000e2';
    insert into esiti values ('01 accettato: valore 1234.56 al 2026-12-01 su un investimento, aligned_at scritto dal database',
        case when v_valore = 1234.56 and v_giorno = '2026-12-01'
                  and abs(extract(epoch from (v_allineata - now()))) < 60 then 'ok'
             else 'KO: valore ' || coalesce(v_valore::text, 'null') || ' giorno ' || coalesce(v_giorno::text, 'null')
                  || ' aligned_at ' || coalesce(v_allineata::text, 'null') end);
exception when others then
    insert into esiti values ('01 accettato: valore 1234.56 al 2026-12-01 su un investimento, aligned_at scritto dal database', 'KO: ' || sqlerrm);
end $$;

-- 02. rifiutato: valore su una carta di pagamento (c1). Il trigger non lo cancella in silenzio: lo rifiuta il vincolo.
do $$ begin
    update public.cards set market_value = 10, market_value_on = '2026-12-01'
     where id = '00000000-0000-0000-0029-0000000000c1';
    insert into esiti values ('02 rifiutato: valore su una carta di pagamento', 'KO: accettato');
exception when others then
    insert into esiti values ('02 rifiutato: valore su una carta di pagamento',
        case when sqlerrm like '%cards_valore_solo_investimento%' then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- 03. rifiutato: valore su un salvadanaio (e1).
do $$ begin
    update public.cards set market_value = 10, market_value_on = '2026-12-01'
     where id = '00000000-0000-0000-0029-0000000000e1';
    insert into esiti values ('03 rifiutato: valore su un salvadanaio', 'KO: accettato');
exception when others then
    insert into esiti values ('03 rifiutato: valore su un salvadanaio',
        case when sqlerrm like '%cards_valore_solo_investimento%' then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- 04. rifiutato: valore negativo su un investimento (e5).
do $$ begin
    update public.cards set market_value = -1, market_value_on = '2026-12-01'
     where id = '00000000-0000-0000-0029-0000000000e5';
    insert into esiti values ('04 rifiutato: valore negativo su un investimento', 'KO: accettato');
exception when others then
    insert into esiti values ('04 rifiutato: valore negativo su un investimento',
        case when sqlerrm like '%cards_valore_non_negativo%' then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- 05. rifiutato: valore senza data (e5).
do $$ begin
    update public.cards set market_value = 5, market_value_on = null
     where id = '00000000-0000-0000-0029-0000000000e5';
    insert into esiti values ('05 rifiutato: valore senza data', 'KO: accettato');
exception when others then
    insert into esiti values ('05 rifiutato: valore senza data',
        case when sqlerrm like '%cards_valore_con_data%' then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- 06. accettato: valore zero (e3).
do $$
declare
    v_valore numeric;
begin
    update public.cards set market_value = 0, market_value_on = '2026-12-02'
     where id = '00000000-0000-0000-0029-0000000000e3';
    select market_value into v_valore from public.cards where id = '00000000-0000-0000-0029-0000000000e3';
    insert into esiti values ('06 accettato: valore zero',
        case when v_valore = 0 then 'ok' else 'KO: valore ' || coalesce(v_valore::text, 'null') end);
exception when others then
    insert into esiti values ('06 accettato: valore zero', 'KO: ' || sqlerrm);
end $$;

-- 07. l'ora la decide il database: il client manda il 2001 (e7, mai allineata), resta un valore entro un minuto da now().
do $$
declare
    v_allineata timestamptz;
begin
    update public.cards set aligned_at = '2001-01-01' where id = '00000000-0000-0000-0029-0000000000e7';
    select aligned_at into v_allineata from public.cards where id = '00000000-0000-0000-0029-0000000000e7';
    insert into esiti values ('07 l''ora la decide il database: aligned_at 2001 mandato dal client diventa now()',
        case when abs(extract(epoch from (v_allineata - now()))) < 60 then 'ok'
             else 'KO: aligned_at ' || coalesce(v_allineata::text, 'null') end);
exception when others then
    insert into esiti values ('07 l''ora la decide il database: aligned_at 2001 mandato dal client diventa now()', 'KO: ' || sqlerrm);
end $$;

-- 08. un investimento con valore (e3) che diventa salvadanaio perde valore e data.
do $$
declare
    v_kind text;
    v_valore numeric;
    v_giorno date;
begin
    update public.cards set market_value = 100, market_value_on = '2026-12-03'
     where id = '00000000-0000-0000-0029-0000000000e3';
    update public.cards set kind = 'risparmio' where id = '00000000-0000-0000-0029-0000000000e3';
    select kind, market_value, market_value_on into v_kind, v_valore, v_giorno
      from public.cards where id = '00000000-0000-0000-0029-0000000000e3';
    insert into esiti values ('08 un investimento con valore che diventa salvadanaio perde valore e data',
        case when v_kind = 'risparmio' and v_valore is null and v_giorno is null then 'ok'
             else 'KO: kind ' || v_kind || ' valore ' || coalesce(v_valore::text, 'null') || ' giorno ' || coalesce(v_giorno::text, 'null') end);
exception when others then
    insert into esiti values ('08 un investimento con valore che diventa salvadanaio perde valore e data', 'KO: ' || sqlerrm);
end $$;

-- 09. un update del solo nome (e4, mai allineata) lascia aligned_at null.
do $$
declare
    v_nome text;
    v_allineata timestamptz;
begin
    update public.cards set name = 'Investimento quattro rinominato' where id = '00000000-0000-0000-0029-0000000000e4';
    select name, aligned_at into v_nome, v_allineata from public.cards where id = '00000000-0000-0000-0029-0000000000e4';
    insert into esiti values ('09 un update del solo nome lascia aligned_at com''era (null)',
        case when v_nome = 'Investimento quattro rinominato' and v_allineata is null then 'ok'
             else 'KO: nome ' || coalesce(v_nome, 'null') || ' aligned_at ' || coalesce(v_allineata::text, 'null') end);
exception when others then
    insert into esiti values ('09 un update del solo nome lascia aligned_at com''era (null)', 'KO: ' || sqlerrm);
end $$;

-- Prove 20-25: col ruolo dell'app (authenticated, con la RLS), non come amministratore. L'identita la legge auth.uid()
-- da request.jwt.claims. Il ruolo torna a postgres prima di scrivere in esiti (la tabella temporanea e sua), e nel ramo
-- d'errore lo riporta il rollback del blocco. L'utente di prova e membro di b1, non di b3.

-- 20. accettato: valore su un investimento del suo spazio (e5): una riga toccata.
do $$
declare
    v_righe int;
    v_valore numeric;
begin
    set local role authenticated;
    set local request.jwt.claims = '{"sub":"00000000-0000-0000-0029-0000000000a1","role":"authenticated"}';
    update public.cards set market_value = 250.5, market_value_on = '2026-12-10'
     where id = '00000000-0000-0000-0029-0000000000e5';
    get diagnostics v_righe = row_count;
    reset role;
    reset request.jwt.claims;
    select market_value into v_valore from public.cards where id = '00000000-0000-0000-0029-0000000000e5';
    insert into esiti values ('20 accettato: valore su un investimento del suo spazio col ruolo authenticated (1 riga)',
        case when v_righe = 1 and v_valore = 250.5 then 'ok'
             else 'KO: righe ' || v_righe || ' valore ' || coalesce(v_valore::text, 'null') end);
exception when others then
    reset role;
    insert into esiti values ('20 accettato: valore su un investimento del suo spazio col ruolo authenticated (1 riga)', 'KO: ' || sqlerrm);
end $$;

-- 21. rifiutato: valore su un investimento di uno spazio altrui (e8, in b3). La RLS di cards_update non fa vedere la riga:
-- zero righe toccate e valore invariato (null).
do $$
declare
    v_righe int;
    v_valore numeric;
begin
    set local role authenticated;
    set local request.jwt.claims = '{"sub":"00000000-0000-0000-0029-0000000000a1","role":"authenticated"}';
    update public.cards set market_value = 99, market_value_on = '2026-12-10'
     where id = '00000000-0000-0000-0029-0000000000e8';
    get diagnostics v_righe = row_count;
    reset role;
    reset request.jwt.claims;
    select market_value into v_valore from public.cards where id = '00000000-0000-0000-0029-0000000000e8';
    insert into esiti values ('21 rifiutato: valore su un investimento di uno spazio altrui (0 righe, valore invariato)',
        case when v_righe = 0 and v_valore is null then 'ok'
             else 'KO: righe ' || v_righe || ' valore ' || coalesce(v_valore::text, 'null') end);
exception when others then
    reset role;
    insert into esiti values ('21 rifiutato: valore su un investimento di uno spazio altrui (0 righe, valore invariato)', 'KO: ' || sqlerrm);
end $$;

-- 22. accettato: aligned_at su una carta sua (e6, mai allineata) col ruolo authenticated: il database scrive l'ora, non il 2001.
do $$
declare
    v_allineata timestamptz;
begin
    set local role authenticated;
    set local request.jwt.claims = '{"sub":"00000000-0000-0000-0029-0000000000a1","role":"authenticated"}';
    update public.cards set aligned_at = '2001-01-01' where id = '00000000-0000-0000-0029-0000000000e6';
    select aligned_at into v_allineata from public.cards where id = '00000000-0000-0000-0029-0000000000e6';
    reset role;
    reset request.jwt.claims;
    insert into esiti values ('22 accettato: aligned_at su una carta sua col ruolo authenticated, scritto dal database',
        case when abs(extract(epoch from (v_allineata - now()))) < 60 then 'ok'
             else 'KO: aligned_at ' || coalesce(v_allineata::text, 'null') end);
exception when others then
    reset role;
    insert into esiti values ('22 accettato: aligned_at su una carta sua col ruolo authenticated, scritto dal database', 'KO: ' || sqlerrm);
end $$;

-- 23. rifiutato: valore negativo col ruolo authenticated (e5).
do $$ begin
    set local role authenticated;
    set local request.jwt.claims = '{"sub":"00000000-0000-0000-0029-0000000000a1","role":"authenticated"}';
    update public.cards set market_value = -5, market_value_on = '2026-12-11'
     where id = '00000000-0000-0000-0029-0000000000e5';
    reset role;
    reset request.jwt.claims;
    insert into esiti values ('23 rifiutato: valore negativo col ruolo authenticated', 'KO: accettato');
exception when others then
    reset role;
    insert into esiti values ('23 rifiutato: valore negativo col ruolo authenticated',
        case when sqlerrm like '%cards_valore_non_negativo%' then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- 24. rifiutato: valore su una carta di pagamento (c1) col ruolo authenticated.
do $$ begin
    set local role authenticated;
    set local request.jwt.claims = '{"sub":"00000000-0000-0000-0029-0000000000a1","role":"authenticated"}';
    update public.cards set market_value = 10, market_value_on = '2026-12-11'
     where id = '00000000-0000-0000-0029-0000000000c1';
    reset role;
    reset request.jwt.claims;
    insert into esiti values ('24 rifiutato: valore su una carta di pagamento col ruolo authenticated', 'KO: accettato');
exception when others then
    reset role;
    insert into esiti values ('24 rifiutato: valore su una carta di pagamento col ruolo authenticated',
        case when sqlerrm like '%cards_valore_solo_investimento%' then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- 25. rifiutato: insert di una carta nuova con market_value. Manca il grant di insert sulla colonna: permission denied.
do $$ begin
    set local role authenticated;
    set local request.jwt.claims = '{"sub":"00000000-0000-0000-0029-0000000000a1","role":"authenticated"}';
    insert into public.cards (space_id, created_by, name, market_value)
    values ('00000000-0000-0000-0029-0000000000b1', '00000000-0000-0000-0029-0000000000a1', 'Carta con valore', 10);
    reset role;
    reset request.jwt.claims;
    insert into esiti values ('25 rifiutato: insert di una carta con market_value (nessun grant di insert)', 'KO: accettato');
exception when others then
    reset role;
    insert into esiti values ('25 rifiutato: insert di una carta con market_value (nessun grant di insert)',
        case when sqlerrm like 'permission denied%' then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- 30-31. privilegi: anon non ha privilegi sulle tre colonne; authenticated non esegue handle_card_value().
insert into esiti
select '30 anon: nessun privilegio su cards.' || c,
       case when not has_column_privilege('anon', 'public.cards', c, 'SELECT,INSERT,UPDATE') then 'ok' else 'KO' end
  from unnest(array['market_value', 'market_value_on', 'aligned_at']) c;
insert into esiti
select '31 authenticated non esegue handle_card_value',
       case when not has_function_privilege('authenticated', 'public.handle_card_value()', 'EXECUTE') then 'ok' else 'KO' end;

select controllo, esito from esiti order by 1;

rollback;
