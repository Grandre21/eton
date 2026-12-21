-- database: Supabase locale (postgres, porta 54322 o quella configurata) - da lanciare dopo la migration 20261221900000_api_agente.sql
-- Senza accenti per attraversare il terminale Windows e psql nel container Linux.
-- Scrive solo dentro una transazione che finisce in rollback: nessun dato resta. Ogni riga e "controllo | esito": tutte devono dire ok.
-- Come si esegue (sul database locale, senza reset: la migration e idempotente, e si lancia due volte per provarlo):
-- docker exec -i supabase_db_Eton psql -U postgres -d postgres -v ON_ERROR_STOP=1 -f - < supabase/migrations/20261221900000_api_agente.sql
-- docker exec -i supabase_db_Eton psql -U postgres -d postgres -v ON_ERROR_STOP=1 -f - < supabase/migrations/20261221900000_api_agente.sql
-- docker exec -i supabase_db_Eton psql -U postgres -d postgres -v ON_ERROR_STOP=1 -f - < handoff/35-api-agente/verifica-api-agente.sql
-- Le chiavi le crea lo script a ogni lancio con agent_create_key (nessun segreto e scritto qui) e le tiene in una tabella temporanea.
-- Gira come postgres, tranne le chiamate delle funzioni: quelle della persona col ruolo authenticated e l'identita dell'utente, quelle
-- dell'agente col ruolo anon. Un blocco che fallisce non ferma lo script: scrive una riga "KO: <errore>" col numero del blocco.
-- Nota: dentro una transazione now() e costante. I tetti sono per chiave, per questo le prove sui tetti hanno una chiave ciascuna.
-- Utenti: a1 titolare principale (chiavi all, lett, mov, dup), a2 altro spazio, a3 chiave scaduta e revocata, a4 uscito dallo spazio,
-- a5 account cancellato, a6 duecento righe di registro, a7 limite delle cinque chiavi, a8 spazio appena nato, a9 tetto 40, ab tetto 30.

begin;

create temp table esiti (controllo text, esito text);
create temp table chiavi (nome text primary key, utente uuid not null, id uuid not null, chiave text not null, scade timestamptz not null);
create temp table sp (utente uuid primary key, id uuid not null);
grant select on chiavi to anon, authenticated;
grant select on sp to anon, authenticated;
grant select, insert on esiti to anon, authenticated;

-- Scrive una riga di esito: ok se la condizione e vera (null conta come falsa), altrimenti KO con quello che si e visto.
create function pg_temp.reg(p_controllo text, p_ok boolean, p_visto text default null)
returns void language sql as $$
    insert into esiti (controllo, esito)
    values (p_controllo, case when p_ok is true then 'ok' else 'KO: ' || coalesce(p_visto, 'condizione non soddisfatta') end);
$$;

-- Crea una chiave per una persona (ruolo authenticated, identita della persona) e la tiene in chiavi sotto un nome.
create function pg_temp.nuova_chiave(p_nome text, p_utente uuid, p_permessi text[])
returns void language plpgsql as $$
declare
    v_risposta jsonb;
begin
    perform set_config('request.jwt.claims', jsonb_build_object('sub', p_utente, 'role', 'authenticated')::text, true);
    set local role authenticated;
    v_risposta := public.agent_create_key('Prova ' || p_nome, p_permessi);
    reset role;
    perform set_config('request.jwt.claims', '', true);
    insert into chiavi (nome, utente, id, chiave, scade)
    values (p_nome, p_utente, (v_risposta ->> 'id')::uuid, v_risposta ->> 'key', (v_risposta ->> 'expires_at')::timestamptz);
end;
$$;

-- Dieci utenti finti (il trigger su auth.users crea da solo profilo e spazio Personale di ciascuno).
insert into auth.users (id, email)
select ('00000000-0000-0000-0035-0000000000' || s.n)::uuid, 'verifica-api-agente-' || s.n || '@example.invalid'
  from unnest(array['a1', 'a2', 'a3', 'a4', 'a5', 'a6', 'a7', 'a8', 'a9', 'ab']) as s (n);

insert into sp (utente, id)
select s.owner_id, s.id from public.spaces s
 where s.is_personal and s.owner_id::text like '00000000-0000-0000-0035-%';

update public.spaces set name = 'Spazio agente prova'
 where id = (select p.id from sp p where p.utente = '00000000-0000-0000-0035-0000000000a1');

-- Stato di partenza, scritto da postgres: lo spazio di a1 (S1) con carte di ogni tipo, due fondi, budget, ricorrenti e una spesa
-- con importi riconoscibili (7341.77, 5822.33, 912.64, 4455.21, 6677.89: non devono comparire in agent_context); lo spazio di a2 (S2)
-- con roba che nessuna chiave di a1 deve vedere (tutto cio che porta ZZaltro nel nome).
do $$
declare
    v_u1 constant uuid := '00000000-0000-0000-0035-0000000000a1';
    v_u2 constant uuid := '00000000-0000-0000-0035-0000000000a2';
    v_s1 uuid := (select p.id from sp p where p.utente = '00000000-0000-0000-0035-0000000000a1');
    v_s2 uuid := (select p.id from sp p where p.utente = '00000000-0000-0000-0035-0000000000a2');
    v_mese date := date_trunc('month', now() at time zone 'Europe/Rome')::date;
begin
    -- Due fondi (il secondo si spegne dopo aver creato la sua carta) e le carte di S1.
    insert into public.recurring_expenses (id, space_id, paid_by, amount, description, category, day_of_month, starts_on, is_fund)
    values ('00000000-0000-0000-0035-0000000000f1', v_s1, v_u1, 10, 'Fondo uno', 'Altro', 1, '2026-01-01', true),
           ('00000000-0000-0000-0035-0000000000f2', v_s1, v_u1, 10, 'Fondo due', 'Altro', 1, '2026-01-01', true);

    insert into public.cards (id, space_id, name, opening_balance, is_primary) values
        ('00000000-0000-0000-0035-0000000000c1', v_s1, 'Principale', 4455.21, true),
        ('00000000-0000-0000-0035-0000000000c2', v_s1, 'Carta uso', 0, false),
        ('00000000-0000-0000-0035-0000000000c8', v_s1, 'Carta poi archiviata', 0, false);
    insert into public.cards (id, space_id, name, archived) values
        ('00000000-0000-0000-0035-0000000000c3', v_s1, 'Archiviata', true);
    insert into public.cards (id, space_id, name, archived, deleted_at) values
        ('00000000-0000-0000-0035-0000000000c4', v_s1, 'Nascosta', true, now());
    insert into public.cards (id, space_id, name, kind, parent_id) values
        ('00000000-0000-0000-0035-0000000000c5', v_s1, 'Salvadanaio', 'risparmio', '00000000-0000-0000-0035-0000000000c1');
    insert into public.cards (id, space_id, name, fund_id) values
        ('00000000-0000-0000-0035-0000000000c6', v_s1, 'Carta del fondo', '00000000-0000-0000-0035-0000000000f1'),
        ('00000000-0000-0000-0035-0000000000c7', v_s1, 'Carta fondo spento', '00000000-0000-0000-0035-0000000000f2');
    update public.recurring_expenses set is_fund = false where id = '00000000-0000-0000-0035-0000000000f2';

    -- Ricorrenti di S1: due vive (una spesa con carta, un'entrata), una terminata, una con una carta poi archiviata.
    insert into public.recurring_expenses (space_id, paid_by, amount, description, category, day_of_month, starts_on, ends_on, kind, card_id) values
        (v_s1, v_u1, 912.64, 'Affitto finto', 'Casa', 5, '2026-01-01', null, 'expense', '00000000-0000-0000-0035-0000000000c2'),
        (v_s1, v_u1, 5822.33, 'Stipendio finto', 'Stipendio', 27, '2026-01-01', null, 'income', null),
        (v_s1, v_u1, 15, 'Vecchio abbonamento', 'Altro', 3, '2026-01-01', '2026-06-30', 'expense', null),
        (v_s1, v_u1, 9.99, 'Con carta poi archiviata', 'Altro', 9, '2026-01-01', null, 'expense', '00000000-0000-0000-0035-0000000000c8');

    -- Budget di S1: Casa aperto, Trasporti chiuso nel mese corrente (vale ancora), Ristoranti con la carta poi archiviata, Altro con una carta attiva.
    insert into public.category_budgets (space_id, created_by, category, amount, starts_on, ends_on, card_id) values
        (v_s1, v_u1, 'Casa', 7341.77, v_mese, null, null),
        (v_s1, v_u1, 'Trasporti', 100, (v_mese - interval '1 month')::date, v_mese, null),
        (v_s1, v_u1, 'Ristoranti', 50, v_mese, null, '00000000-0000-0000-0035-0000000000c8'),
        (v_s1, v_u1, 'Altro', 20, v_mese, null, '00000000-0000-0000-0035-0000000000c2');

    update public.cards set archived = true where id = '00000000-0000-0000-0035-0000000000c8';

    insert into public.expense_categories (space_id, created_by, name) values (v_s1, v_u1, 'Palestra');
    insert into public.expenses (space_id, paid_by, amount, description, category)
    values (v_s1, v_u1, 6677.89, 'Spesa del frigo', 'Casa');

    -- S2: niente di tutto questo deve comparire per le chiavi di a1.
    insert into public.cards (id, space_id, name) values ('00000000-0000-0000-0035-0000000000ce', v_s2, 'ZZaltro carta');
    insert into public.expense_categories (space_id, created_by, name) values (v_s2, v_u2, 'ZZaltro cat');
    insert into public.category_budgets (space_id, created_by, category, amount, starts_on)
    values (v_s2, v_u2, 'ZZaltro cat', 1111.11, v_mese);
    insert into public.recurring_expenses (space_id, paid_by, amount, description, category, day_of_month, starts_on)
    values (v_s2, v_u2, 22.22, 'ZZaltro ricorrente', 'ZZaltro cat', 4, '2026-01-01');
    insert into public.expenses (space_id, paid_by, amount, description, category)
    values (v_s2, v_u2, 33.33, 'ZZaltro spesa', 'ZZaltro cat');
exception when others then
    insert into esiti values ('00 stato di partenza (fixture)', 'KO: ' || sqlerrm);
end $$;

-- Le chiavi di prova, create dalle persone con agent_create_key.
do $$
declare
    v_tutti constant text[] := array['lettura', 'movimenti', 'configurazione'];
begin
    perform pg_temp.nuova_chiave('all', '00000000-0000-0000-0035-0000000000a1', v_tutti);
    perform pg_temp.nuova_chiave('lett', '00000000-0000-0000-0035-0000000000a1', array['lettura']);
    perform pg_temp.nuova_chiave('mov', '00000000-0000-0000-0035-0000000000a1', array['movimenti']);
    perform pg_temp.nuova_chiave('dup', '00000000-0000-0000-0035-0000000000a1', array['lettura', 'lettura']);
    perform pg_temp.nuova_chiave('altro', '00000000-0000-0000-0035-0000000000a2', v_tutti);
    perform pg_temp.nuova_chiave('scad', '00000000-0000-0000-0035-0000000000a3', v_tutti);
    perform pg_temp.nuova_chiave('rev', '00000000-0000-0000-0035-0000000000a3', v_tutti);
    perform pg_temp.nuova_chiave('memb', '00000000-0000-0000-0035-0000000000a4', v_tutti);
    perform pg_temp.nuova_chiave('acc', '00000000-0000-0000-0035-0000000000a5', v_tutti);
    perform pg_temp.nuova_chiave('c200', '00000000-0000-0000-0035-0000000000a6', array['lettura']);
    perform pg_temp.nuova_chiave('new', '00000000-0000-0000-0035-0000000000a8', array['lettura', 'configurazione']);
    perform pg_temp.nuova_chiave('c40', '00000000-0000-0000-0035-0000000000a9', array['configurazione']);
    perform pg_temp.nuova_chiave('c30', '00000000-0000-0000-0035-0000000000ab', array['movimenti']);
exception when others then
    reset role;
    reset request.jwt.claims;
    insert into esiti values ('00 creazione delle chiavi di prova', 'KO: ' || sqlerrm);
end $$;

-- ===================================================================================================
-- CHIAVI (della persona)
-- ===================================================================================================

-- 01. la chiave appena creata: prefisso, scadenza a 90 giorni, impronta, segreto non in tabella, titolare e spazio, permessi senza doppioni.
do $$
declare
    v_k text := (select c.chiave from chiavi c where c.nome = 'all');
    v_id uuid := (select c.id from chiavi c where c.nome = 'all');
    v_scade timestamptz := (select c.scade from chiavi c where c.nome = 'all');
    v_dup uuid := (select c.id from chiavi c where c.nome = 'dup');
    v_s1 uuid := (select p.id from sp p where p.utente = '00000000-0000-0000-0035-0000000000a1');
    v_key public.assistant_keys;
begin
    select * into v_key from public.assistant_keys k where k.id = v_id;
    perform pg_temp.reg('01a chiave: prefisso eton_ak_ e 64 caratteri esadecimali',
        left(v_k, 8) = 'eton_ak_' and substr(v_k, 9) ~ '^[0-9a-f]{64}$',
        'lunghezza ' || coalesce(length(v_k)::text, 'null'));
    perform pg_temp.reg('01b chiave: scade esattamente dopo 90 giorni e la risposta dice la stessa data',
        v_key.expires_at - v_key.created_at = interval '90 days' and v_key.expires_at = v_scade,
        'durata ' || coalesce((v_key.expires_at - v_key.created_at)::text, 'null'));
    perform pg_temp.reg('01c chiave: l''impronta salvata combacia con lo sha256 del segreto',
        v_key.key_hash = extensions.digest(v_k, 'sha256'), 'impronta diversa');
    perform pg_temp.reg('01d chiave: il segreto in chiaro non sta in nessuna riga delle due tabelle',
        not exists (select 1 from public.assistant_keys k where k::text like '%' || v_k || '%')
        and not exists (select 1 from public.assistant_calls c where c::text like '%' || v_k || '%'),
        'segreto trovato in tabella');
    perform pg_temp.reg('01e chiave: legata al titolare e al suo spazio Personale, non revocata',
        v_key.user_id = '00000000-0000-0000-0035-0000000000a1' and v_key.space_id = v_s1 and v_key.revoked_at is null,
        'titolare o spazio diversi');
    perform pg_temp.reg('01f chiave: i permessi ripetuti si salvano senza doppioni',
        (select k.scopes from public.assistant_keys k where k.id = v_dup) = array['lettura'],
        'permessi salvati ' || coalesce((select k.scopes::text from public.assistant_keys k where k.id = v_dup), 'null'));
exception when others then
    insert into esiti values ('01 chiave: creazione', 'KO: ' || sqlerrm);
end $$;

-- 02. permessi non validi (sbagliato, vuoto, null, null dentro l'array, uno estraneo) ed etichette non valide (di soli spazi, null, 61 caratteri):
-- tutti rifiutati, e nessuna chiave in piu. a1 ha 4 chiavi attive, quindi il rifiuto non puo venire dal tetto delle cinque.
do $$
declare
    v_sql text[] := array[
        $q$select public.agent_create_key('Prova', array['sbagliato'])$q$,
        $q$select public.agent_create_key('Prova', array[]::text[])$q$,
        $q$select public.agent_create_key('Prova', null::text[])$q$,
        $q$select public.agent_create_key('Prova', array['lettura', null])$q$,
        $q$select public.agent_create_key('Prova', array['lettura', 'movimenti', 'altro'])$q$,
        $q$select public.agent_create_key('   ', array['lettura'])$q$,
        $q$select public.agent_create_key(null, array['lettura'])$q$,
        $q$select public.agent_create_key(repeat('x', 61), array['lettura'])$q$
    ];
    v_perm integer := 0;
    v_eti integer := 0;
    v_messaggi text := '';
    v_prima integer := (select count(*) from public.assistant_keys k where k.user_id = '00000000-0000-0000-0035-0000000000a1');
begin
    perform set_config('request.jwt.claims',
        jsonb_build_object('sub', '00000000-0000-0000-0035-0000000000a1'::uuid, 'role', 'authenticated')::text, true);
    for v_i in 1..array_length(v_sql, 1) loop
        begin
            set local role authenticated;
            execute v_sql[v_i];
            reset role;
        exception when others then
            reset role;
            v_messaggi := v_messaggi || sqlerrm || ' | ';
            if v_i <= 5 then
                v_perm := v_perm + 1;
            else
                v_eti := v_eti + 1;
            end if;
        end;
    end loop;
    reset request.jwt.claims;
    perform pg_temp.reg('02a permessi sbagliati, vuoti, null e con un null dentro: tutti rifiutati e nessuna chiave in piu',
        v_perm = 5 and v_messaggi not like '%massimo 5%'
        and (select count(*) from public.assistant_keys k where k.user_id = '00000000-0000-0000-0035-0000000000a1') = v_prima,
        'rifiutati ' || v_perm || ' su 5: ' || v_messaggi);
    perform pg_temp.reg('02b etichette di soli spazi, null e di 61 caratteri: tutte rifiutate',
        v_eti = 3 and (select count(*) from public.assistant_keys k where k.user_id = '00000000-0000-0000-0035-0000000000a1') = v_prima,
        'rifiutate ' || v_eti || ' su 3: ' || v_messaggi);
exception when others then
    reset role;
    reset request.jwt.claims;
    insert into esiti values ('02 permessi ed etichette non validi', 'KO: ' || sqlerrm);
end $$;

-- 03. al massimo cinque chiavi attive per persona: la sesta e rifiutata, e dopo una revoca si puo crearne un'altra.
do $$
declare
    v_u7 constant uuid := '00000000-0000-0000-0035-0000000000a7';
    v_sesta boolean := false;
    v_msg text;
    v_rev boolean;
    v_dopo boolean := false;
begin
    perform pg_temp.nuova_chiave('s1', v_u7, array['lettura']);
    perform pg_temp.nuova_chiave('s2', v_u7, array['lettura']);
    perform pg_temp.nuova_chiave('s3', v_u7, array['lettura']);
    perform pg_temp.nuova_chiave('s4', v_u7, array['lettura']);
    perform pg_temp.nuova_chiave('s5', v_u7, array['lettura']);
    begin
        perform pg_temp.nuova_chiave('s6', v_u7, array['lettura']);
        v_sesta := true;
    exception when others then
        v_msg := sqlerrm;
    end;
    perform pg_temp.reg('03a la sesta chiave attiva e rifiutata, con una frase che dice il limite',
        not v_sesta and v_msg like '%5 chiavi%', 'sesta ' || case when v_sesta then 'accettata' else 'rifiutata con: ' || coalesce(v_msg, 'null') end);

    perform set_config('request.jwt.claims', jsonb_build_object('sub', v_u7, 'role', 'authenticated')::text, true);
    set local role authenticated;
    v_rev := public.agent_revoke_key((select c.id from chiavi c where c.nome = 's1'));
    reset role;
    reset request.jwt.claims;
    begin
        perform pg_temp.nuova_chiave('s6', v_u7, array['lettura']);
        v_dopo := true;
    exception when others then
        v_msg := sqlerrm;
    end;
    perform pg_temp.reg('03b dopo una revoca la sesta chiave si puo creare',
        v_rev and v_dopo, 'revoca ' || coalesce(v_rev::text, 'null') || ', creazione ' || case when v_dopo then 'ok' else coalesce(v_msg, 'null') end);
exception when others then
    reset role;
    reset request.jwt.claims;
    insert into esiti values ('03 limite delle cinque chiavi', 'KO: ' || sqlerrm);
end $$;

-- 04. elenco: solo le chiavi della persona, nessuna di altri, e nessuna colonna con l'impronta.
do $$
declare
    v_u1 constant uuid := '00000000-0000-0000-0035-0000000000a1';
    v_attese uuid[] := (select array_agg(c.id) from chiavi c where c.utente = '00000000-0000-0000-0035-0000000000a1');
    v_altro uuid := (select c.id from chiavi c where c.nome = 'altro');
    v_ids uuid[];
begin
    perform set_config('request.jwt.claims', jsonb_build_object('sub', v_u1, 'role', 'authenticated')::text, true);
    set local role authenticated;
    select array_agg(l.id) into v_ids from public.agent_list_keys() l;
    reset role;
    reset request.jwt.claims;
    perform pg_temp.reg('04a elenco: le chiavi di a1 e solo quelle',
        v_ids @> v_attese and v_attese @> v_ids and not (v_altro = any(v_ids)),
        'ids ' || coalesce(v_ids::text, 'null'));
    perform pg_temp.reg('04b elenco: le colonne restituite non contengono l''impronta',
        pg_get_function_result('public.agent_list_keys()'::regprocedure) not ilike '%hash%',
        pg_get_function_result('public.agent_list_keys()'::regprocedure));
exception when others then
    reset role;
    reset request.jwt.claims;
    insert into esiti values ('04 elenco delle proprie chiavi', 'KO: ' || sqlerrm);
end $$;

-- 05. revoca di una chiave altrui (a1 sulla chiave di a2): false, la chiave resta valida e funziona.
do $$
declare
    v_altro uuid := (select c.id from chiavi c where c.nome = 'altro');
    v_k text := (select c.chiave from chiavi c where c.nome = 'altro');
    v_rev boolean;
    v_ctx jsonb;
begin
    perform set_config('request.jwt.claims',
        jsonb_build_object('sub', '00000000-0000-0000-0035-0000000000a1'::uuid, 'role', 'authenticated')::text, true);
    set local role authenticated;
    v_rev := public.agent_revoke_key(v_altro);
    reset role;
    reset request.jwt.claims;
    set local role anon;
    v_ctx := public.agent_context(v_k);
    reset role;
    perform pg_temp.reg('05 revoca di una chiave altrui: false, e la chiave funziona ancora',
        v_rev is false
        and (select k.revoked_at from public.assistant_keys k where k.id = v_altro) is null
        and (v_ctx ->> 'esito') = 'letta',
        'revoca ' || coalesce(v_rev::text, 'null') || ', contesto ' || coalesce(v_ctx ->> 'esito', 'null'));
exception when others then
    reset role;
    reset request.jwt.claims;
    insert into esiti values ('05 revoca di una chiave altrui', 'KO: ' || sqlerrm);
end $$;

-- 06. revoca di una chiave propria (a3): true la prima volta, false la seconda; revoked_at valorizzato.
do $$
declare
    v_rev uuid := (select c.id from chiavi c where c.nome = 'rev');
    v_a boolean;
    v_b boolean;
begin
    perform set_config('request.jwt.claims',
        jsonb_build_object('sub', '00000000-0000-0000-0035-0000000000a3'::uuid, 'role', 'authenticated')::text, true);
    set local role authenticated;
    v_a := public.agent_revoke_key(v_rev);
    v_b := public.agent_revoke_key(v_rev);
    reset role;
    reset request.jwt.claims;
    perform pg_temp.reg('06 revoca di una chiave propria: true, poi false; la chiave risulta revocata',
        v_a is true and v_b is false and (select k.revoked_at from public.assistant_keys k where k.id = v_rev) is not null,
        'prima ' || coalesce(v_a::text, 'null') || ', seconda ' || coalesce(v_b::text, 'null'));
exception when others then
    reset role;
    reset request.jwt.claims;
    insert into esiti values ('06 revoca di una chiave propria', 'KO: ' || sqlerrm);
end $$;

-- ===================================================================================================
-- PRIVILEGI
-- ===================================================================================================

-- 07. authenticated e anon non leggono ne scrivono assistant_keys e assistant_calls (nessun privilegio: ogni istruzione da 42501).
do $$
declare
    v_ruolo text;
    v_sql text;
    v_aperti text := '';
begin
    foreach v_ruolo in array array['authenticated', 'anon'] loop
        foreach v_sql in array array[
            'select 1 from public.assistant_keys limit 1',
            'select 1 from public.assistant_calls limit 1',
            'insert into public.assistant_keys (label) values (''x'')',
            'insert into public.assistant_calls (action) values (''x'')',
            'update public.assistant_keys set label = label',
            'update public.assistant_calls set action = action',
            'delete from public.assistant_keys',
            'delete from public.assistant_calls'
        ] loop
            begin
                execute 'set local role ' || v_ruolo;
                execute v_sql;
                reset role;
                v_aperti := v_aperti || v_ruolo || ': ' || v_sql || '; ';
            exception when insufficient_privilege then
                null;
            end;
        end loop;
    end loop;
    perform pg_temp.reg('07 authenticated e anon non toccano assistant_keys e assistant_calls (tabella e colonne)',
        v_aperti = ''
        and not has_any_column_privilege('anon', 'public.assistant_keys', 'SELECT,INSERT,UPDATE')
        and not has_any_column_privilege('anon', 'public.assistant_calls', 'SELECT,INSERT,UPDATE')
        and not has_any_column_privilege('authenticated', 'public.assistant_keys', 'SELECT,INSERT,UPDATE')
        and not has_any_column_privilege('authenticated', 'public.assistant_calls', 'SELECT,INSERT,UPDATE'),
        'istruzioni riuscite: ' || v_aperti);
exception when others then
    reset role;
    insert into esiti values ('07 privilegi sulle due tabelle', 'KO: ' || sqlerrm);
end $$;

-- 08. anon non chiama le tre funzioni della persona.
do $$
declare
    v_sql text;
    v_negate integer := 0;
begin
    foreach v_sql in array array[
        $q$select public.agent_create_key('x', array['lettura'])$q$,
        $q$select * from public.agent_list_keys()$q$,
        $q$select public.agent_revoke_key(gen_random_uuid())$q$
    ] loop
        begin
            set local role anon;
            execute v_sql;
            reset role;
        exception when insufficient_privilege then
            v_negate := v_negate + 1;
        end;
    end loop;
    perform pg_temp.reg('08 anon non chiama agent_create_key, agent_list_keys e agent_revoke_key', v_negate = 3,
        'negate ' || v_negate || ' su 3');
exception when others then
    reset role;
    insert into esiti values ('08 anon e le funzioni della persona', 'KO: ' || sqlerrm);
end $$;

-- 09. authenticated non chiama le sei funzioni dell'agente.
do $$
declare
    v_sql text;
    v_negate integer := 0;
begin
    foreach v_sql in array array[
        $q$select public.agent_context('x')$q$,
        $q$select public.agent_add_movement('x', 'r', 'expense', 1, 'd', 'c')$q$,
        $q$select public.agent_create_category('x', 'n')$q$,
        $q$select public.agent_create_card('x', 'n')$q$,
        $q$select public.agent_create_budget('x', 'c', 1)$q$,
        $q$select public.agent_create_recurring('x', 'expense', 1, 'd', 'c', 1)$q$
    ] loop
        begin
            set local role authenticated;
            execute v_sql;
            reset role;
        exception when insufficient_privilege then
            v_negate := v_negate + 1;
        end;
    end loop;
    perform pg_temp.reg('09 authenticated non chiama le sei funzioni dell''agente', v_negate = 6,
        'negate ' || v_negate || ' su 6');
exception when others then
    reset role;
    insert into esiti values ('09 authenticated e le funzioni dell''agente', 'KO: ' || sqlerrm);
end $$;

-- 10. i privilegi di esecuzione, per firma: le sei dell'agente solo ad anon, le tre della persona solo ad authenticated, le cinque d'appoggio a nessuno dei due.
do $$
declare
    v_sei text[] := array[
        'public.agent_context(text)',
        'public.agent_add_movement(text,text,text,numeric,text,text,date,uuid)',
        'public.agent_create_category(text,text)',
        'public.agent_create_card(text,text,numeric,date)',
        'public.agent_create_budget(text,text,numeric,uuid,text)',
        'public.agent_create_recurring(text,text,numeric,text,text,integer,uuid)'];
    v_tre text[] := array[
        'public.agent_create_key(text,text[])',
        'public.agent_list_keys()',
        'public.agent_revoke_key(uuid)'];
    v_cinque text[] := array[
        'public.agent_key(text)',
        'public.agent_reply(uuid,text,text,uuid,text,text)',
        'public.agent_remaining_today(uuid,text)',
        'public.agent_categories(uuid,text)',
        'public.agent_card_fund(uuid,uuid)'];
begin
    perform pg_temp.reg('10a le sei funzioni dell''agente: eseguibili da anon, non da authenticated',
        (select bool_and(has_function_privilege('anon', f, 'EXECUTE') and not has_function_privilege('authenticated', f, 'EXECUTE'))
           from unnest(v_sei) f),
        'privilegi diversi da quelli attesi');
    perform pg_temp.reg('10b le tre funzioni della persona: eseguibili da authenticated, non da anon',
        (select bool_and(has_function_privilege('authenticated', f, 'EXECUTE') and not has_function_privilege('anon', f, 'EXECUTE'))
           from unnest(v_tre) f),
        'privilegi diversi da quelli attesi');
    perform pg_temp.reg('10c le cinque funzioni d''appoggio: ne anon ne authenticated',
        (select bool_and(not has_function_privilege('anon', f, 'EXECUTE') and not has_function_privilege('authenticated', f, 'EXECUTE'))
           from unnest(v_cinque) f),
        'privilegi diversi da quelli attesi');
exception when others then
    insert into esiti values ('10 privilegi di esecuzione per firma', 'KO: ' || sqlerrm);
end $$;

-- ===================================================================================================
-- ACCESSO
-- ===================================================================================================

-- 11. chiave falsa, scaduta, revocata, null, lunghissima, di chi e uscito dallo spazio, di un account cancellato: stesso errcode 28000 e
-- stesso messaggio, con due funzioni diverse. La scadenza si forza da postgres rispettando il vincolo dei 90 giorni (creata 100 giorni fa).
do $$
declare
    v_scad uuid := (select c.id from chiavi c where c.nome = 'scad');
    v_memb uuid := (select c.id from chiavi c where c.nome = 'memb');
    v_acc uuid := (select c.id from chiavi c where c.nome = 'acc');
    v_cand text[];
    v_c text;
    v_visti text[] := '{}';
begin
    v_cand := array[
        'eton_ak_' || repeat('0', 64),
        (select c.chiave from chiavi c where c.nome = 'scad'),
        (select c.chiave from chiavi c where c.nome = 'rev'),
        null,
        repeat('a', 5000),
        (select c.chiave from chiavi c where c.nome = 'memb'),
        (select c.chiave from chiavi c where c.nome = 'acc')];

    update public.assistant_keys set created_at = now() - interval '100 days', expires_at = now() - interval '10 days' where id = v_scad;
    delete from public.space_members m where m.user_id = '00000000-0000-0000-0035-0000000000a4';
    delete from auth.users u where u.id = '00000000-0000-0000-0035-0000000000a5';

    foreach v_c in array v_cand loop
        begin
            set local role anon;
            perform public.agent_context(v_c);
            reset role;
        exception when others then
            reset role;
            v_visti := v_visti || (sqlstate || ' ' || sqlerrm);
        end;
        begin
            set local role anon;
            perform public.agent_add_movement(v_c, 'accesso-prova', 'expense', 1, 'Accesso prova', 'Altro');
            reset role;
        exception when others then
            reset role;
            v_visti := v_visti || (sqlstate || ' ' || sqlerrm);
        end;
    end loop;

    perform pg_temp.reg('11a chiave falsa, scaduta, revocata, null, lunghissima, di chi e uscito dallo spazio, di un account cancellato: stesso errore 28000',
        cardinality(v_visti) = 14 and (select count(distinct x) from unnest(v_visti) x) = 1 and v_visti[1] = '28000 chiave non valida',
        'errori visti: ' || coalesce(array_to_string(v_visti, ' | '), 'nessuno'));
    perform pg_temp.reg('11b account cancellato o uscita dallo spazio: la chiave sparisce dalla tabella',
        not exists (select 1 from public.assistant_keys k where k.id in (v_memb, v_acc)), 'chiavi ancora presenti');
exception when others then
    reset role;
    insert into esiti values ('11 accesso con chiavi non valide', 'KO: ' || sqlerrm);
end $$;

-- 12. duecento righe di registro di oggi: la chiamata e rifiutata con la frase del tetto (non 28000) e non scrive altre righe.
do $$
declare
    v_kid uuid := (select c.id from chiavi c where c.nome = 'c200');
    v_k text := (select c.chiave from chiavi c where c.nome = 'c200');
    v_stato text;
    v_msg text;
begin
    insert into public.assistant_calls (key_id, action, outcome)
    select v_kid, 'agent_add_movement', 'creata' from generate_series(1, 200);
    begin
        set local role anon;
        perform public.agent_context(v_k);
        reset role;
    exception when others then
        reset role;
        v_stato := sqlstate;
        v_msg := sqlerrm;
    end;
    perform pg_temp.reg('12 duecento righe di registro di oggi: rifiuto con la frase del tetto, senza altre righe',
        v_msg like 'troppe chiamate oggi%' and v_stato <> '28000'
        and (select count(*) from public.assistant_calls c where c.key_id = v_kid) = 200,
        'stato ' || coalesce(v_stato, 'nessuno') || ', messaggio ' || coalesce(v_msg, 'nessuno'));
exception when others then
    reset role;
    insert into esiti values ('12 tetto delle duecento righe', 'KO: ' || sqlerrm);
end $$;

-- 13. ognuna delle sei funzioni senza il permesso giusto: risposta rifiutata e una riga di registro con la frase d'errore.
-- Chiave lett (solo lettura) per le cinque di scrittura, chiave mov (solo movimenti) per il contesto.
do $$
declare
    v_lett text := (select c.chiave from chiavi c where c.nome = 'lett');
    v_lett_id uuid := (select c.id from chiavi c where c.nome = 'lett');
    v_mov text := (select c.chiave from chiavi c where c.nome = 'mov');
    v_mov_id uuid := (select c.id from chiavi c where c.nome = 'mov');
    v jsonb;
begin
    set local role anon;
    v := jsonb_build_object(
        'mov', public.agent_add_movement(v_lett, 'perm-1', 'expense', 1, 'Permesso prova', 'Altro'),
        'cat', public.agent_create_category(v_lett, 'Categoria permesso'),
        'car', public.agent_create_card(v_lett, 'Carta permesso'),
        'bud', public.agent_create_budget(v_lett, 'Salute', 10),
        'ric', public.agent_create_recurring(v_lett, 'expense', 10, 'Ricorrente permesso', 'Altro', 1),
        'ctx', public.agent_context(v_mov));
    reset role;
    perform pg_temp.reg('13a le sei funzioni senza il permesso giusto rispondono rifiutata',
        (select bool_and((e.value ->> 'esito') = 'rifiutata' and (e.value ->> 'errore') ilike '%permesso%') from jsonb_each(v) e),
        v::text);
    perform pg_temp.reg('13b ogni rifiuto per permesso ha la sua riga di registro: una per funzione, con error',
        (select count(*) = 5 and count(distinct l.action) = 5 and bool_and(l.error is not null and l.outcome = 'rifiutata')
            and array_agg(l.action) @> array['agent_add_movement', 'agent_create_category', 'agent_create_card', 'agent_create_budget', 'agent_create_recurring']
           from public.assistant_calls l where l.key_id = v_lett_id)
        and (select count(*) = 1 and bool_and(l.action = 'agent_context' and l.error is not null and l.outcome = 'rifiutata')
               from public.assistant_calls l where l.key_id = v_mov_id),
        'righe lett ' || (select count(*) from public.assistant_calls l where l.key_id = v_lett_id)
        || ', righe mov ' || (select count(*) from public.assistant_calls l where l.key_id = v_mov_id));
    perform pg_temp.reg('13c nessuna spesa, categoria, carta, budget o ricorrente nata da una chiave senza permesso',
        not exists (select 1 from public.expenses x where x.description = 'Permesso prova')
        and not exists (select 1 from public.expense_categories ec where ec.name = 'Categoria permesso')
        and not exists (select 1 from public.cards ca where ca.name = 'Carta permesso')
        and not exists (select 1 from public.recurring_expenses r where r.description = 'Ricorrente permesso'),
        'trovata una riga creata');
exception when others then
    reset role;
    insert into esiti values ('13 funzioni senza il permesso giusto', 'KO: ' || sqlerrm);
end $$;

-- ===================================================================================================
-- CONTESTO
-- ===================================================================================================

-- 14. agent_context di S1 con la chiave all (prima di ogni altra creazione con quella chiave): campi, valori, carte, categorie, budget,
-- ricorrenti, nessun importo, niente di S2, riga di registro.
do $$
declare
    v_k text := (select c.chiave from chiavi c where c.nome = 'all');
    v_kid uuid := (select c.id from chiavi c where c.nome = 'all');
    v_oggi date := (now() at time zone 'Europe/Rome')::date;
    v_ctx jsonb;
begin
    set local role anon;
    v_ctx := public.agent_context(v_k);
    reset role;

    perform pg_temp.reg('14a contesto: i campi attesi, ne uno di piu ne uno di meno',
        (select count(*) from jsonb_object_keys(v_ctx)) = 9
        and (select count(*) from jsonb_object_keys(v_ctx) k
              where k = any(array['esito', 'spazio', 'oggi', 'permessi', 'carte', 'categorie', 'budget', 'ricorrenti', 'rimaste_oggi'])) = 9
        and (select count(*) from jsonb_object_keys(v_ctx -> 'categorie') k where k = any(array['spese', 'entrate'])) = 2
        and (select count(*) from jsonb_object_keys(v_ctx -> 'rimaste_oggi') k where k = any(array['movimenti', 'configurazione'])) = 2,
        left(v_ctx::text, 300));
    perform pg_temp.reg('14b contesto: esito letta, nome dello spazio, data di oggi a Roma, permessi e tetti del giorno',
        (v_ctx ->> 'esito') = 'letta' and (v_ctx ->> 'spazio') = 'Spazio agente prova' and (v_ctx ->> 'oggi') = v_oggi::text
        and jsonb_array_length(v_ctx -> 'permessi') = 3
        and (v_ctx -> 'permessi') @> '["lettura", "movimenti", "configurazione"]'::jsonb
        and (v_ctx #>> '{rimaste_oggi,movimenti}') = '30' and (v_ctx #>> '{rimaste_oggi,configurazione}') = '40',
        left(v_ctx::text, 300));
    perform pg_temp.reg('14c contesto: le carte attive (anche la sezione e la carta-fondo), la principale prima; archiviate e nascoste assenti',
        jsonb_array_length(v_ctx -> 'carte') = 5
        and (v_ctx #>> '{carte,0,nome}') = 'Principale'
        and exists (select 1 from jsonb_array_elements(v_ctx -> 'carte') el
                     where el ->> 'nome' = 'Principale' and el ->> 'id' = '00000000-0000-0000-0035-0000000000c1'
                       and el ->> 'tipo' = 'pagamento' and (el ->> 'principale')::boolean and not (el ->> 'fondo')::boolean)
        and exists (select 1 from jsonb_array_elements(v_ctx -> 'carte') el
                     where el ->> 'nome' = 'Salvadanaio' and el ->> 'tipo' = 'risparmio' and not (el ->> 'principale')::boolean)
        and exists (select 1 from jsonb_array_elements(v_ctx -> 'carte') el
                     where el ->> 'nome' = 'Carta del fondo' and (el ->> 'fondo')::boolean)
        and not exists (select 1 from jsonb_array_elements(v_ctx -> 'carte') el
                         where el ->> 'nome' in ('Archiviata', 'Nascosta', 'Carta poi archiviata')),
        v_ctx ->> 'carte');
    perform pg_temp.reg('14d contesto: categorie di spesa (fisse e personali) e di entrata, senza quelle di un altro spazio',
        (v_ctx #> '{categorie,spese}') @> '["Casa", "Altro", "Palestra"]'::jsonb
        and not ((v_ctx #> '{categorie,spese}') @> '["Stipendio"]'::jsonb)
        and (v_ctx #> '{categorie,entrate}') @> '["Stipendio"]'::jsonb
        and not ((v_ctx #> '{categorie,entrate}') @> '["Casa"]'::jsonb),
        (v_ctx -> 'categorie')::text);
    perform pg_temp.reg('14e contesto: budget aperti o chiusi non prima del mese corrente, con la carta solo se ancora attiva',
        jsonb_array_length(v_ctx -> 'budget') = 4
        and exists (select 1 from jsonb_array_elements(v_ctx -> 'budget') el where el ->> 'categoria' = 'Casa' and el ->> 'carta_id' is null)
        and exists (select 1 from jsonb_array_elements(v_ctx -> 'budget') el where el ->> 'categoria' = 'Trasporti')
        and exists (select 1 from jsonb_array_elements(v_ctx -> 'budget') el where el ->> 'categoria' = 'Ristoranti' and el ->> 'carta_id' is null)
        and exists (select 1 from jsonb_array_elements(v_ctx -> 'budget') el
                     where el ->> 'categoria' = 'Altro' and el ->> 'carta_id' = '00000000-0000-0000-0035-0000000000c2'),
        v_ctx ->> 'budget');
    perform pg_temp.reg('14f contesto: ricorrenti non terminate con tipo, giorno, ogni_mesi, fondo e carta solo se attiva',
        jsonb_array_length(v_ctx -> 'ricorrenti') = 5
        and exists (select 1 from jsonb_array_elements(v_ctx -> 'ricorrenti') el
                     where el ->> 'descrizione' = 'Affitto finto' and el ->> 'tipo' = 'expense' and el ->> 'categoria' = 'Casa'
                       and (el ->> 'giorno')::int = 5 and (el ->> 'ogni_mesi')::int = 1 and not (el ->> 'fondo')::boolean
                       and el ->> 'carta_id' = '00000000-0000-0000-0035-0000000000c2')
        and exists (select 1 from jsonb_array_elements(v_ctx -> 'ricorrenti') el
                     where el ->> 'descrizione' = 'Stipendio finto' and el ->> 'tipo' = 'income' and (el ->> 'giorno')::int = 27)
        and exists (select 1 from jsonb_array_elements(v_ctx -> 'ricorrenti') el
                     where el ->> 'descrizione' = 'Fondo uno' and (el ->> 'fondo')::boolean)
        and exists (select 1 from jsonb_array_elements(v_ctx -> 'ricorrenti') el
                     where el ->> 'descrizione' = 'Con carta poi archiviata' and el ->> 'carta_id' is null)
        and not exists (select 1 from jsonb_array_elements(v_ctx -> 'ricorrenti') el where el ->> 'descrizione' = 'Vecchio abbonamento'),
        v_ctx ->> 'ricorrenti');
    perform pg_temp.reg('14g contesto: nessun saldo, importo di budget o di ricorrente, nessuna spesa',
        v_ctx::text not like '%7341.77%' and v_ctx::text not like '%5822.33%' and v_ctx::text not like '%912.64%'
        and v_ctx::text not like '%4455.21%' and v_ctx::text not like '%6677.89%' and v_ctx::text not like '%Spesa del frigo%'
        and v_ctx::text not like '%9.99%',
        'un importo o una spesa e comparso nel contesto');
    perform pg_temp.reg('14h contesto: niente di un altro spazio',
        v_ctx::text not like '%ZZaltro%', 'compare roba dello spazio di a2');
    perform pg_temp.reg('14i contesto: lascia una riga di registro letta',
        exists (select 1 from public.assistant_calls l
                 where l.key_id = v_kid and l.action = 'agent_context' and l.outcome = 'letta' and l.error is null),
        'riga di registro mancante');
exception when others then
    reset role;
    insert into esiti values ('14 contesto', 'KO: ' || sqlerrm);
end $$;

-- 15. spazio appena nato (a8): array vuoti e non null.
do $$
declare
    v_k text := (select c.chiave from chiavi c where c.nome = 'new');
    v_ctx jsonb;
begin
    set local role anon;
    v_ctx := public.agent_context(v_k);
    reset role;
    perform pg_temp.reg('15 contesto di uno spazio appena nato: carte, budget e ricorrenti sono array vuoti, non null',
        (v_ctx -> 'carte') = '[]'::jsonb and (v_ctx -> 'budget') = '[]'::jsonb and (v_ctx -> 'ricorrenti') = '[]'::jsonb
        and (v_ctx ->> 'spazio') = 'Personale' and jsonb_array_length(v_ctx -> 'permessi') = 2
        and (v_ctx #> '{categorie,spese}') @> '["Altro"]'::jsonb,
        left(v_ctx::text, 300));
exception when others then
    reset role;
    insert into esiti values ('15 contesto di uno spazio appena nato', 'KO: ' || sqlerrm);
end $$;

-- ===================================================================================================
-- MOVIMENTI (chiave all, spazio S1)
-- ===================================================================================================

-- 16. spese e un'entrata accettate: spesa semplice (testi ripuliti, autore il titolare), categoria in minuscolo e personale col nome giusto,
-- spesa su carta, spesa su carta-fondo (fund_id e card_id null), entrata.
do $$
declare
    v_k text := (select c.chiave from chiavi c where c.nome = 'all');
    v_kid uuid := (select c.id from chiavi c where c.nome = 'all');
    v_s1 uuid := (select p.id from sp p where p.utente = '00000000-0000-0000-0035-0000000000a1');
    v_oggi date := (now() at time zone 'Europe/Rome')::date;
    v jsonb;
    v_e public.expenses;
    v_log public.assistant_calls;
begin
    set local role anon;
    v := jsonb_build_object(
        'sem', public.agent_add_movement(v_k, 'prova-sem', 'expense', 12.50, '  Pranzo di prova  ', 'Ristoranti'),
        'min', public.agent_add_movement(v_k, 'prova-min', 'expense', 3, 'Minuscola prova', 'casa'),
        'per', public.agent_add_movement(v_k, 'prova-per', 'expense', 4, 'Personale prova', 'palestra'),
        'car', public.agent_add_movement(v_k, 'prova-car', 'expense', 5, 'Su carta prova', 'Altro', null, '00000000-0000-0000-0035-0000000000c2'),
        'fon', public.agent_add_movement(v_k, 'prova-fon', 'expense', 6, 'Su fondo prova', 'Altro', null, '00000000-0000-0000-0035-0000000000c6'),
        'ent', public.agent_add_movement(v_k, 'prova-ent', 'income', 450, 'Entrata prova', 'Stipendio'));
    reset role;

    select * into v_e from public.expenses x where x.id = (v #>> '{sem,id}')::uuid;
    perform pg_temp.reg('16a spesa semplice: creata, il titolare come autore, testi ripuliti, data di oggi a Roma, nessuna carta ne fondo',
        (v #>> '{sem,esito}') = 'creata' and v_e.paid_by = '00000000-0000-0000-0035-0000000000a1' and v_e.space_id = v_s1
        and v_e.amount = 12.50 and v_e.description = 'Pranzo di prova' and v_e.category = 'Ristoranti' and v_e.kind = 'expense'
        and v_e.spent_on = v_oggi and v_e.card_id is null and v_e.fund_id is null,
        v::text);
    select * into v_log from public.assistant_calls l where l.key_id = v_kid and l.request_id = 'prova-sem';
    perform pg_temp.reg('16b spesa creata: una riga di registro con azione, esito, request_id e id della spesa',
        v_log.outcome = 'creata' and v_log.action = 'agent_add_movement' and v_log.expense_id = v_e.id and v_log.error is null,
        coalesce(v_log::text, 'riga mancante'));
    select * into v_e from public.expenses x where x.id = (v #>> '{min,id}')::uuid;
    perform pg_temp.reg('16c categoria in minuscolo (casa): salvata col nome dell''elenco (Casa)',
        (v #>> '{min,esito}') = 'creata' and v_e.category = 'Casa', coalesce(v_e.category, v::text));
    select * into v_e from public.expenses x where x.id = (v #>> '{per,id}')::uuid;
    perform pg_temp.reg('16d categoria personale in minuscolo (palestra): salvata col nome della personale (Palestra)',
        (v #>> '{per,esito}') = 'creata' and v_e.category = 'Palestra', coalesce(v_e.category, v::text));
    select * into v_e from public.expenses x where x.id = (v #>> '{car,id}')::uuid;
    perform pg_temp.reg('16e spesa su carta: card_id valorizzato, nessun fondo',
        (v #>> '{car,esito}') = 'creata' and v_e.card_id = '00000000-0000-0000-0035-0000000000c2' and v_e.fund_id is null,
        v::text);
    select * into v_e from public.expenses x where x.id = (v #>> '{fon,id}')::uuid;
    perform pg_temp.reg('16f spesa su carta-fondo: fund_id valorizzato, card_id null',
        (v #>> '{fon,esito}') = 'creata' and v_e.fund_id = '00000000-0000-0000-0035-0000000000f1' and v_e.card_id is null,
        v::text);
    select * into v_e from public.expenses x where x.id = (v #>> '{ent,id}')::uuid;
    perform pg_temp.reg('16g entrata: kind income, categoria di entrata, nessuna carta',
        (v #>> '{ent,esito}') = 'creata' and v_e.kind = 'income' and v_e.category = 'Stipendio' and v_e.amount = 450 and v_e.card_id is null,
        v::text);
exception when others then
    reset role;
    insert into esiti values ('16 movimenti accettati', 'KO: ' || sqlerrm);
end $$;

-- 17. importi: 0, negativo, 500.01, tre decimali, NaN, Infinity, null e un'entrata di 500.01 rifiutati (ognuno con la sua riga di registro); 500 accettato.
do $$
declare
    v_k text := (select c.chiave from chiavi c where c.nome = 'all');
    v_kid uuid := (select c.id from chiavi c where c.nome = 'all');
    v_s1 uuid := (select p.id from sp p where p.utente = '00000000-0000-0000-0035-0000000000a1');
    v_prima integer;
    v_dopo integer;
    v_rif jsonb;
    v_ok jsonb;
begin
    select count(*) into v_prima from public.assistant_calls l
     where l.key_id = v_kid and l.action = 'agent_add_movement' and l.outcome = 'rifiutata' and l.error is not null;
    set local role anon;
    v_rif := jsonb_build_object(
        'zero', public.agent_add_movement(v_k, 'imp-zero', 'expense', 0, 'Importo prova', 'Altro'),
        'neg', public.agent_add_movement(v_k, 'imp-neg', 'expense', -5, 'Importo prova', 'Altro'),
        'alto', public.agent_add_movement(v_k, 'imp-alto', 'expense', 500.01, 'Importo prova', 'Altro'),
        'tre', public.agent_add_movement(v_k, 'imp-tre', 'expense', 1.234, 'Importo prova', 'Altro'),
        'nan', public.agent_add_movement(v_k, 'imp-nan', 'expense', 'NaN'::numeric, 'Importo prova', 'Altro'),
        'inf', public.agent_add_movement(v_k, 'imp-inf', 'expense', 'Infinity'::numeric, 'Importo prova', 'Altro'),
        'nul', public.agent_add_movement(v_k, 'imp-nul', 'expense', null::numeric, 'Importo prova', 'Altro'),
        'entalto', public.agent_add_movement(v_k, 'imp-entalto', 'income', 500.01, 'Importo prova', 'Stipendio'));
    v_ok := public.agent_add_movement(v_k, 'imp-cinquecento', 'expense', 500, 'Importo prova', 'Altro');
    reset role;
    select count(*) into v_dopo from public.assistant_calls l
     where l.key_id = v_kid and l.action = 'agent_add_movement' and l.outcome = 'rifiutata' and l.error is not null;

    perform pg_temp.reg('17a importi 0, negativo, 500.01, tre decimali, NaN, Infinity, null e un''entrata di 500.01: tutti rifiutati',
        (select count(*) = 8 and bool_and((e.value ->> 'esito') = 'rifiutata' and (e.value ->> 'errore') is not null) from jsonb_each(v_rif) e),
        v_rif::text);
    perform pg_temp.reg('17b importo 500: accettato, ed e l''unica spesa nata dalle prove sugli importi',
        (v_ok ->> 'esito') = 'creata'
        and (select count(*) from public.expenses x where x.space_id = v_s1 and x.description = 'Importo prova') = 1
        and (select x.amount from public.expenses x where x.id = (v_ok ->> 'id')::uuid) = 500,
        v_ok::text);
    perform pg_temp.reg('17c importi rifiutati: otto righe di registro, tutte con error',
        v_dopo - v_prima = 8
        and not exists (select 1 from public.assistant_calls l where l.key_id = v_kid and l.outcome = 'rifiutata' and l.error is null),
        'righe nuove ' || (v_dopo - v_prima));
exception when others then
    reset role;
    insert into esiti values ('17 importi', 'KO: ' || sqlerrm);
end $$;

-- 18. date fuori finestra, categorie e descrizioni non valide, tipo non valido: rifiutati. Accettati: 31 giorni fa, domani, 200 caratteri.
do $$
declare
    v_k text := (select c.chiave from chiavi c where c.nome = 'all');
    v_kid uuid := (select c.id from chiavi c where c.nome = 'all');
    v_s1 uuid := (select p.id from sp p where p.utente = '00000000-0000-0000-0035-0000000000a1');
    v_oggi date := (now() at time zone 'Europe/Rome')::date;
    v_prima integer;
    v_dopo integer;
    v_rif jsonb;
    v_ok jsonb;
begin
    select count(*) into v_prima from public.assistant_calls l
     where l.key_id = v_kid and l.action = 'agent_add_movement' and l.outcome = 'rifiutata' and l.error is not null;
    set local role anon;
    v_rif := jsonb_build_object(
        'd32', public.agent_add_movement(v_k, 'val-d32', 'expense', 1, 'Validazione prova', 'Altro', v_oggi - 32),
        'd2', public.agent_add_movement(v_k, 'val-d2', 'expense', 1, 'Validazione prova', 'Altro', v_oggi + 2),
        'catno', public.agent_add_movement(v_k, 'val-catno', 'expense', 1, 'Validazione prova', 'Categoria che non esiste'),
        'catent', public.agent_add_movement(v_k, 'val-catent', 'expense', 1, 'Validazione prova', 'Stipendio'),
        'entsp', public.agent_add_movement(v_k, 'val-entsp', 'income', 1, 'Validazione prova', 'Casa'),
        'dvuota', public.agent_add_movement(v_k, 'val-dvuota', 'expense', 1, '   ', 'Altro'),
        'd201', public.agent_add_movement(v_k, 'val-d201', 'expense', 1, repeat('a', 201), 'Altro'),
        'kind', public.agent_add_movement(v_k, 'val-kind', 'transfer', 1, 'Validazione prova', 'Altro'));
    v_ok := jsonb_build_object(
        'd31', public.agent_add_movement(v_k, 'val-ok31', 'expense', 1, 'Validazione prova', 'Altro', v_oggi - 31),
        'dom', public.agent_add_movement(v_k, 'val-okdom', 'expense', 1, 'Validazione prova', 'Altro', v_oggi + 1),
        'd200', public.agent_add_movement(v_k, 'val-ok200', 'expense', 1, repeat('b', 200), 'Altro'));
    reset role;
    select count(*) into v_dopo from public.assistant_calls l
     where l.key_id = v_kid and l.action = 'agent_add_movement' and l.outcome = 'rifiutata' and l.error is not null;

    perform pg_temp.reg('18a data 32 giorni fa e dopodomani, categoria inesistente, categoria di entrata su una spesa, categoria di spesa su un''entrata, descrizione vuota e di 201 caratteri, tipo sconosciuto: tutti rifiutati',
        (select count(*) = 8 and bool_and((e.value ->> 'esito') = 'rifiutata' and (e.value ->> 'errore') is not null) from jsonb_each(v_rif) e),
        v_rif::text);
    perform pg_temp.reg('18b 31 giorni fa, domani e 200 caratteri di descrizione: accettati, con la data data',
        (select bool_and((e.value ->> 'esito') = 'creata') from jsonb_each(v_ok) e)
        and (select x.spent_on from public.expenses x where x.id = (v_ok #>> '{d31,id}')::uuid) = v_oggi - 31
        and (select x.spent_on from public.expenses x where x.id = (v_ok #>> '{dom,id}')::uuid) = v_oggi + 1
        and (select length(x.description) from public.expenses x where x.id = (v_ok #>> '{d200,id}')::uuid) = 200,
        v_ok::text);
    perform pg_temp.reg('18c nessuna spesa nata dai rifiuti di validazione (solo le due accettate con quella descrizione)',
        (select count(*) from public.expenses x where x.space_id = v_s1 and x.description = 'Validazione prova') = 2,
        'spese trovate ' || (select count(*) from public.expenses x where x.space_id = v_s1 and x.description = 'Validazione prova'));
    perform pg_temp.reg('18d rifiuti di validazione: otto righe di registro, tutte con error',
        v_dopo - v_prima = 8
        and not exists (select 1 from public.assistant_calls l where l.key_id = v_kid and l.outcome = 'rifiutata' and l.error is null),
        'righe nuove ' || (v_dopo - v_prima));
exception when others then
    reset role;
    insert into esiti values ('18 date, categorie e descrizioni', 'KO: ' || sqlerrm);
end $$;

-- 19. carte nelle spese: carta di un altro spazio, archiviata, nascosta e inesistente con lo stesso messaggio; sezione rifiutata; carta-fondo con
-- fondo spento rifiutata; entrata con carta rifiutata.
do $$
declare
    v_k text := (select c.chiave from chiavi c where c.nome = 'all');
    v_kid uuid := (select c.id from chiavi c where c.nome = 'all');
    v_s1 uuid := (select p.id from sp p where p.utente = '00000000-0000-0000-0035-0000000000a1');
    v_prima integer;
    v_dopo integer;
    v_non_trovata jsonb;
    v_altri jsonb;
begin
    select count(*) into v_prima from public.assistant_calls l
     where l.key_id = v_kid and l.action = 'agent_add_movement' and l.outcome = 'rifiutata' and l.error is not null;
    set local role anon;
    v_non_trovata := jsonb_build_object(
        'altro', public.agent_add_movement(v_k, 'car-altro', 'expense', 1, 'Carta prova', 'Altro', null, '00000000-0000-0000-0035-0000000000ce'),
        'arch', public.agent_add_movement(v_k, 'car-arch', 'expense', 1, 'Carta prova', 'Altro', null, '00000000-0000-0000-0035-0000000000c3'),
        'nasc', public.agent_add_movement(v_k, 'car-nasc', 'expense', 1, 'Carta prova', 'Altro', null, '00000000-0000-0000-0035-0000000000c4'),
        'inex', public.agent_add_movement(v_k, 'car-inex', 'expense', 1, 'Carta prova', 'Altro', null, '00000000-0000-0000-0035-0000000000ff'));
    v_altri := jsonb_build_object(
        'sez', public.agent_add_movement(v_k, 'car-sez', 'expense', 1, 'Carta prova', 'Altro', null, '00000000-0000-0000-0035-0000000000c5'),
        'fspento', public.agent_add_movement(v_k, 'car-fspento', 'expense', 1, 'Carta prova', 'Altro', null, '00000000-0000-0000-0035-0000000000c7'),
        'entc', public.agent_add_movement(v_k, 'car-entc', 'income', 1, 'Carta prova', 'Stipendio', null, '00000000-0000-0000-0035-0000000000c2'));
    reset role;
    select count(*) into v_dopo from public.assistant_calls l
     where l.key_id = v_kid and l.action = 'agent_add_movement' and l.outcome = 'rifiutata' and l.error is not null;

    perform pg_temp.reg('19a carta di un altro spazio, archiviata, nascosta e inesistente: rifiutate con lo stesso identico messaggio',
        (select count(*) = 4 and bool_and((e.value ->> 'esito') = 'rifiutata') and count(distinct e.value ->> 'errore') = 1
            and bool_and((e.value ->> 'errore') ilike '%carta non trovata%') from jsonb_each(v_non_trovata) e),
        v_non_trovata::text);
    perform pg_temp.reg('19b sezione, carta di un fondo spento e entrata con carta: rifiutate, la sezione con un messaggio che lo dice',
        (select count(*) = 3 and bool_and((e.value ->> 'esito') = 'rifiutata' and (e.value ->> 'errore') is not null) from jsonb_each(v_altri) e)
        and (v_altri #>> '{sez,errore}') ilike '%sezione%',
        v_altri::text);
    perform pg_temp.reg('19c nessuna spesa nata dalle carte rifiutate',
        not exists (select 1 from public.expenses x where x.space_id = v_s1 and x.description = 'Carta prova'),
        'trovata una spesa con quella descrizione');
    perform pg_temp.reg('19d carte rifiutate: sette righe di registro, tutte con error',
        v_dopo - v_prima = 7, 'righe nuove ' || (v_dopo - v_prima));
exception when others then
    reset role;
    insert into esiti values ('19 carte nelle spese', 'KO: ' || sqlerrm);
end $$;

-- 20. request_id: lo stesso id e gia_registrata (stesso id, una sola spesa, riga di registro senza request_id); dopo una spesa cancellata
-- l'id e null; dopo un rifiuto lo stesso id va; vuoto, di soli spazi, di 101 caratteri e null rifiutati.
do $$
declare
    v_k text := (select c.chiave from chiavi c where c.nome = 'all');
    v_kid uuid := (select c.id from chiavi c where c.nome = 'all');
    v_s1 uuid := (select p.id from sp p where p.utente = '00000000-0000-0000-0035-0000000000a1');
    v_prima integer;
    v_dopo integer;
    v_a jsonb;
    v_b jsonb;
    v_c jsonb;
    v_d jsonb;
    v_e jsonb;
    v_rif jsonb;
begin
    select count(*) into v_prima from public.assistant_calls l
     where l.key_id = v_kid and l.action = 'agent_add_movement' and l.outcome = 'rifiutata' and l.error is not null;
    set local role anon;
    v_a := public.agent_add_movement(v_k, 'dup-1', 'expense', 7, 'Doppione prova', 'Altro');
    v_b := public.agent_add_movement(v_k, 'dup-1', 'expense', 9, 'Doppione cambiato', 'Altro');
    v_c := public.agent_add_movement(v_k, 'rid-rif', 'expense', 0, 'Dopo rifiuto', 'Altro');
    v_d := public.agent_add_movement(v_k, 'rid-rif', 'expense', 8, 'Dopo rifiuto', 'Altro');
    v_rif := jsonb_build_object(
        'vuoto', public.agent_add_movement(v_k, '', 'expense', 1, 'Id vuoto', 'Altro'),
        'spazi', public.agent_add_movement(v_k, '   ', 'expense', 1, 'Id spazi', 'Altro'),
        'lungo', public.agent_add_movement(v_k, repeat('r', 101), 'expense', 1, 'Id lungo', 'Altro'),
        'nullo', public.agent_add_movement(v_k, null, 'expense', 1, 'Id nullo', 'Altro'));
    reset role;
    select count(*) into v_dopo from public.assistant_calls l
     where l.key_id = v_kid and l.action = 'agent_add_movement' and l.outcome = 'rifiutata' and l.error is not null;

    perform pg_temp.reg('20a stesso request_id: gia_registrata con lo stesso id, una sola spesa, nessuna sovrascrittura',
        (v_a ->> 'esito') = 'creata' and (v_b ->> 'esito') = 'gia_registrata' and (v_b ->> 'id') = (v_a ->> 'id')
        and (select count(*) from public.expenses x where x.space_id = v_s1 and x.description = 'Doppione prova') = 1
        and not exists (select 1 from public.expenses x where x.space_id = v_s1 and x.description = 'Doppione cambiato'),
        v_a::text || ' / ' || v_b::text);
    perform pg_temp.reg('20b registro del doppione: una sola riga col request_id, e la riga gia_registrata senza request_id',
        (select count(*) from public.assistant_calls l where l.key_id = v_kid and l.request_id = 'dup-1') = 1
        and exists (select 1 from public.assistant_calls l
                     where l.key_id = v_kid and l.outcome = 'gia_registrata' and l.request_id is null and l.action = 'agent_add_movement'),
        'righe di registro non come atteso');
    perform pg_temp.reg('20c stesso request_id dopo un rifiuto: la seconda volta va',
        (v_c ->> 'esito') = 'rifiutata' and (v_d ->> 'esito') = 'creata',
        v_c::text || ' / ' || v_d::text);
    perform pg_temp.reg('20d request_id vuoto, di soli spazi, di 101 caratteri e null: rifiutati',
        (select count(*) = 4 and bool_and((e.value ->> 'esito') = 'rifiutata' and (e.value ->> 'errore') is not null) from jsonb_each(v_rif) e),
        v_rif::text);
    perform pg_temp.reg('20e rifiuti del request_id: cinque righe di registro in tutto (con quello dell''importo 0), tutte con error',
        v_dopo - v_prima = 5, 'righe nuove ' || (v_dopo - v_prima));

    delete from public.expenses x where x.id = (v_a ->> 'id')::uuid;
    set local role anon;
    v_e := public.agent_add_movement(v_k, 'dup-1', 'expense', 7, 'Doppione prova', 'Altro');
    reset role;
    perform pg_temp.reg('20f spesa cancellata dopo: lo stesso request_id e ancora gia_registrata, con id null',
        (v_e ->> 'esito') = 'gia_registrata' and (v_e ->> 'id') is null
        and not exists (select 1 from public.expenses x where x.space_id = v_s1 and x.description = 'Doppione prova'),
        v_e::text);
exception when others then
    reset role;
    insert into esiti values ('20 request_id', 'KO: ' || sqlerrm);
end $$;

-- 21. tetto di 30 movimenti al giorno per chiave (chiave c30, sola): il trentunesimo e rifiutato, un doppione non e un errore, resta 0.
do $$
declare
    v_k text := (select c.chiave from chiavi c where c.nome = 'c30');
    v_kid uuid := (select c.id from chiavi c where c.nome = 'c30');
    v_s uuid := (select p.id from sp p where p.utente = '00000000-0000-0000-0035-0000000000ab');
    v_male integer := 0;
    v_r jsonb;
    v_31 jsonb;
    v_dop jsonb;
begin
    set local role anon;
    for v_i in 1..30 loop
        v_r := public.agent_add_movement(v_k, 'tetto-' || v_i, 'expense', 1, 'Tetto prova', 'Altro');
        if (v_r ->> 'esito') <> 'creata' then
            v_male := v_male + 1;
        end if;
    end loop;
    v_31 := public.agent_add_movement(v_k, 'tetto-31', 'expense', 1, 'Tetto prova', 'Altro');
    v_dop := public.agent_add_movement(v_k, 'tetto-1', 'expense', 1, 'Tetto prova', 'Altro');
    reset role;
    perform pg_temp.reg('21a il trentunesimo movimento del giorno e rifiutato, con la sua riga di registro; i primi trenta sono creati',
        v_male = 0 and (v_31 ->> 'esito') = 'rifiutata' and (v_31 ->> 'errore') is not null
        and (select count(*) from public.expenses x where x.space_id = v_s and x.description = 'Tetto prova') = 30
        and exists (select 1 from public.assistant_calls l where l.key_id = v_kid and l.outcome = 'rifiutata' and l.error is not null),
        'non riusciti ' || v_male || ', trentunesimo ' || v_31::text);
    perform pg_temp.reg('21b al tetto un request_id gia visto e ancora gia_registrata, non un errore; ne restano 0',
        (v_dop ->> 'esito') = 'gia_registrata' and public.agent_remaining_today(v_kid, 'movimenti') = 0,
        v_dop::text || ', rimaste ' || coalesce(public.agent_remaining_today(v_kid, 'movimenti')::text, 'null'));
exception when others then
    reset role;
    insert into esiti values ('21 tetto dei trenta movimenti', 'KO: ' || sqlerrm);
end $$;

-- ===================================================================================================
-- CONFIGURAZIONE (chiave all, spazio S1)
-- ===================================================================================================

-- 22. categoria: creata poi gia_presente (stesso id, una sola riga, anche con maiuscole diverse); una fissa e gia_presente con id null;
-- una fissa delle entrate, una con la virgola, vuota e di 41 caratteri sono rifiutate.
do $$
declare
    v_k text := (select c.chiave from chiavi c where c.nome = 'all');
    v_kid uuid := (select c.id from chiavi c where c.nome = 'all');
    v_s1 uuid := (select p.id from sp p where p.utente = '00000000-0000-0000-0035-0000000000a1');
    v_prima integer;
    v_dopo integer;
    v_a jsonb;
    v_b jsonb;
    v_fissa jsonb;
    v_rif jsonb;
begin
    select count(*) into v_prima from public.assistant_calls l
     where l.key_id = v_kid and l.action = 'agent_create_category' and l.outcome = 'rifiutata' and l.error is not null;
    set local role anon;
    v_a := public.agent_create_category(v_k, '  Hobby agente ');
    v_b := public.agent_create_category(v_k, 'HOBBY AGENTE');
    v_fissa := public.agent_create_category(v_k, 'casa');
    v_rif := jsonb_build_object(
        'entrata', public.agent_create_category(v_k, 'Stipendio'),
        'virgola', public.agent_create_category(v_k, 'Uno,due'),
        'vuota', public.agent_create_category(v_k, '   '),
        'lunga', public.agent_create_category(v_k, repeat('c', 41)));
    reset role;
    select count(*) into v_dopo from public.assistant_calls l
     where l.key_id = v_kid and l.action = 'agent_create_category' and l.outcome = 'rifiutata' and l.error is not null;

    perform pg_temp.reg('22a categoria nuova: creata col nome ripulito, nello spazio del titolare, con il suo id',
        (v_a ->> 'esito') = 'creata'
        and exists (select 1 from public.expense_categories ec
                     where ec.id = (v_a ->> 'id')::uuid and ec.space_id = v_s1 and ec.name = 'Hobby agente'
                       and ec.created_by = '00000000-0000-0000-0035-0000000000a1'),
        v_a::text);
    perform pg_temp.reg('22b stessa categoria con maiuscole diverse: gia_presente con lo stesso id e una sola riga',
        (v_b ->> 'esito') = 'gia_presente' and (v_b ->> 'id') = (v_a ->> 'id')
        and (select count(*) from public.expense_categories ec where ec.space_id = v_s1 and lower(ec.name) = 'hobby agente') = 1,
        v_b::text);
    perform pg_temp.reg('22c categoria fissa (casa): gia_presente con id null',
        (v_fissa ->> 'esito') = 'gia_presente' and (v_fissa ->> 'id') is null
        and not exists (select 1 from public.expense_categories ec where ec.space_id = v_s1 and lower(ec.name) = 'casa'),
        v_fissa::text);
    perform pg_temp.reg('22d fissa delle entrate, con virgola, vuota e di 41 caratteri: rifiutate, nessuna riga nata',
        (select count(*) = 4 and bool_and((e.value ->> 'esito') = 'rifiutata' and (e.value ->> 'errore') is not null) from jsonb_each(v_rif) e)
        and not exists (select 1 from public.expense_categories ec where ec.space_id = v_s1 and ec.name in ('Stipendio', 'Uno,due')),
        v_rif::text);
    perform pg_temp.reg('22e categorie rifiutate: quattro righe di registro con error', v_dopo - v_prima = 4, 'righe nuove ' || (v_dopo - v_prima));
exception when others then
    reset role;
    insert into esiti values ('22 categoria', 'KO: ' || sqlerrm);
end $$;

-- 23. carta: creata poi gia_presente (maiuscole diverse); saldo NaN, fuori limite, con tre decimali, null e data troppo vecchia rifiutati.
-- Poi lo spazio appena nato (chiave new): la prima carta e principale, la seconda no, la ventunesima e rifiutata.
do $$
declare
    v_k text := (select c.chiave from chiavi c where c.nome = 'all');
    v_kid uuid := (select c.id from chiavi c where c.nome = 'all');
    v_s1 uuid := (select p.id from sp p where p.utente = '00000000-0000-0000-0035-0000000000a1');
    v_oggi date := (now() at time zone 'Europe/Rome')::date;
    v_prima integer;
    v_dopo integer;
    v_a jsonb;
    v_b jsonb;
    v_rif jsonb;
    v_ca public.cards;
begin
    select count(*) into v_prima from public.assistant_calls l
     where l.key_id = v_kid and l.action = 'agent_create_card' and l.outcome = 'rifiutata' and l.error is not null;
    set local role anon;
    v_a := public.agent_create_card(v_k, '  Wallet agente ', 12.5);
    v_b := public.agent_create_card(v_k, 'WALLET AGENTE', 99);
    v_rif := jsonb_build_object(
        'nan', public.agent_create_card(v_k, 'Carta NaN', 'NaN'::numeric),
        'alto', public.agent_create_card(v_k, 'Carta alta', 1000000.01),
        'basso', public.agent_create_card(v_k, 'Carta bassa', -1000000.01),
        'tre', public.agent_create_card(v_k, 'Carta tre', 1.234),
        'nul', public.agent_create_card(v_k, 'Carta nulla', null::numeric),
        'data', public.agent_create_card(v_k, 'Carta vecchia', 0, '1999-12-31'));
    reset role;
    select count(*) into v_dopo from public.assistant_calls l
     where l.key_id = v_kid and l.action = 'agent_create_card' and l.outcome = 'rifiutata' and l.error is not null;
    select * into v_ca from public.cards c where c.id = (v_a ->> 'id')::uuid;

    perform pg_temp.reg('23a carta nuova: creata di pagamento, col nome ripulito, saldo e data di oggi, autore il titolare, non principale (S1 ha gia la sua)',
        (v_a ->> 'esito') = 'creata' and v_ca.space_id = v_s1 and v_ca.name = 'Wallet agente' and v_ca.kind = 'pagamento'
        and v_ca.opening_balance = 12.5 and v_ca.opening_balance_on = v_oggi and v_ca.created_by = '00000000-0000-0000-0035-0000000000a1'
        and not v_ca.is_primary and v_ca.fund_id is null and not v_ca.archived,
        v_a::text);
    perform pg_temp.reg('23b stessa carta con maiuscole diverse: gia_presente con lo stesso id, una sola riga, saldo invariato',
        (v_b ->> 'esito') = 'gia_presente' and (v_b ->> 'id') = (v_a ->> 'id')
        and (select count(*) from public.cards c where c.space_id = v_s1 and lower(c.name) = 'wallet agente') = 1
        and (select c.opening_balance from public.cards c where c.id = (v_a ->> 'id')::uuid) = 12.5,
        v_b::text);
    perform pg_temp.reg('23c saldo NaN, sopra e sotto il limite, con tre decimali, null e data del 1999: rifiutati, nessuna carta nata',
        (select count(*) = 6 and bool_and((e.value ->> 'esito') = 'rifiutata' and (e.value ->> 'errore') is not null) from jsonb_each(v_rif) e)
        and not exists (select 1 from public.cards c where c.space_id = v_s1 and c.name like 'Carta %' and c.name not in ('Carta uso', 'Carta del fondo', 'Carta fondo spento', 'Carta poi archiviata')),
        v_rif::text);
    perform pg_temp.reg('23d carte rifiutate: sei righe di registro con error', v_dopo - v_prima = 6, 'righe nuove ' || (v_dopo - v_prima));
exception when others then
    reset role;
    insert into esiti values ('23 carta', 'KO: ' || sqlerrm);
end $$;

-- 23e-g. spazio appena nato: principale, non principale, tetto di 20 carte di pagamento attive.
do $$
declare
    v_k text := (select c.chiave from chiavi c where c.nome = 'new');
    v_s8 uuid := (select p.id from sp p where p.utente = '00000000-0000-0000-0035-0000000000a8');
    v_prima jsonb;
    v_seconda jsonb;
    v_male integer := 0;
    v_r jsonb;
    v_21 jsonb;
begin
    set local role anon;
    v_prima := public.agent_create_card(v_k, 'Prima carta');
    v_seconda := public.agent_create_card(v_k, 'Seconda carta');
    for v_i in 3..20 loop
        v_r := public.agent_create_card(v_k, 'Carta numero ' || v_i);
        if (v_r ->> 'esito') <> 'creata' then
            v_male := v_male + 1;
        end if;
    end loop;
    v_21 := public.agent_create_card(v_k, 'Carta numero 21');
    reset role;
    perform pg_temp.reg('23e spazio senza carte: la prima carta creata e principale',
        (v_prima ->> 'esito') = 'creata'
        and (select c.is_primary from public.cards c where c.id = (v_prima ->> 'id')::uuid) is true,
        v_prima::text);
    perform pg_temp.reg('23f la seconda carta non e principale (ce ne e gia una)',
        (v_seconda ->> 'esito') = 'creata'
        and (select c.is_primary from public.cards c where c.id = (v_seconda ->> 'id')::uuid) is false
        and (select count(*) from public.cards c where c.space_id = v_s8 and c.is_primary) = 1,
        v_seconda::text);
    perform pg_temp.reg('23g la ventunesima carta di pagamento attiva e rifiutata, le prime venti esistono',
        v_male = 0 and (v_21 ->> 'esito') = 'rifiutata' and (v_21 ->> 'errore') is not null
        and (select count(*) from public.cards c where c.space_id = v_s8 and c.kind = 'pagamento' and not c.archived) = 20,
        'non riuscite ' || v_male || ', ventunesima ' || v_21::text);
exception when others then
    reset role;
    insert into esiti values ('23e spazio appena nato: carte', 'KO: ' || sqlerrm);
end $$;

-- 24. budget: creato poi gia_presente (anche con maiuscole diverse); con una carta valida; chiuso nel mese corrente gia_presente; categoria
-- inesistente, carta-fondo, carta archiviata e importo sopra 10.000 rifiutati.
do $$
declare
    v_k text := (select c.chiave from chiavi c where c.nome = 'all');
    v_kid uuid := (select c.id from chiavi c where c.nome = 'all');
    v_s1 uuid := (select p.id from sp p where p.utente = '00000000-0000-0000-0035-0000000000a1');
    v_mese date := date_trunc('month', now() at time zone 'Europe/Rome')::date;
    v_prima integer;
    v_dopo integer;
    v_a jsonb;
    v_b jsonb;
    v_carta jsonb;
    v_chiuso jsonb;
    v_rif jsonb;
    v_bu public.category_budgets;
begin
    select count(*) into v_prima from public.assistant_calls l
     where l.key_id = v_kid and l.action = 'agent_create_budget' and l.outcome = 'rifiutata' and l.error is not null;
    set local role anon;
    v_a := public.agent_create_budget(v_k, 'Salute', 150);
    v_b := public.agent_create_budget(v_k, 'salute', 200);
    v_carta := public.agent_create_budget(v_k, 'Svago', 80, '00000000-0000-0000-0035-0000000000c2', '  Con carta  ');
    v_chiuso := public.agent_create_budget(v_k, 'Trasporti', 70);
    v_rif := jsonb_build_object(
        'catno', public.agent_create_budget(v_k, 'Categoria inesistente', 10),
        'fondo', public.agent_create_budget(v_k, 'Regali', 10, '00000000-0000-0000-0035-0000000000c6'),
        'arch', public.agent_create_budget(v_k, 'Regali', 10, '00000000-0000-0000-0035-0000000000c3'),
        'alto', public.agent_create_budget(v_k, 'Istruzione', 10000.01));
    reset role;
    select count(*) into v_dopo from public.assistant_calls l
     where l.key_id = v_kid and l.action = 'agent_create_budget' and l.outcome = 'rifiutata' and l.error is not null;

    select * into v_bu from public.category_budgets b where b.id = (v_a ->> 'id')::uuid;
    perform pg_temp.reg('24a budget nuovo: creato dal primo giorno del mese corrente, senza fine, senza carta, autore il titolare',
        (v_a ->> 'esito') = 'creata' and v_bu.space_id = v_s1 and v_bu.category = 'Salute' and v_bu.amount = 150
        and v_bu.starts_on = v_mese and v_bu.ends_on is null and v_bu.card_id is null and v_bu.description = ''
        and v_bu.created_by = '00000000-0000-0000-0035-0000000000a1',
        v_a::text);
    perform pg_temp.reg('24b stesso budget con la categoria in minuscolo: gia_presente con lo stesso id, una sola riga, importo invariato',
        (v_b ->> 'esito') = 'gia_presente' and (v_b ->> 'id') = (v_a ->> 'id')
        and (select count(*) from public.category_budgets b where b.space_id = v_s1 and b.category = 'Salute') = 1
        and (select b.amount from public.category_budgets b where b.id = (v_a ->> 'id')::uuid) = 150,
        v_b::text);
    select * into v_bu from public.category_budgets b where b.id = (v_carta ->> 'id')::uuid;
    perform pg_temp.reg('24c budget con una carta di pagamento attiva: creato con card_id e con la descrizione ripulita dagli spazi',
        (v_carta ->> 'esito') = 'creata' and v_bu.card_id = '00000000-0000-0000-0035-0000000000c2' and v_bu.description = 'Con carta',
        v_carta::text);
    perform pg_temp.reg('24d budget chiuso nel mese corrente (Trasporti): gia_presente con l''id di quello che c''e',
        (v_chiuso ->> 'esito') = 'gia_presente'
        and (v_chiuso ->> 'id') = (select b.id::text from public.category_budgets b where b.space_id = v_s1 and b.category = 'Trasporti')
        and (select count(*) from public.category_budgets b where b.space_id = v_s1 and b.category = 'Trasporti') = 1,
        v_chiuso::text);
    perform pg_temp.reg('24e budget su categoria inesistente, su carta-fondo, su carta archiviata e sopra 10.000: rifiutati, nessuna riga nata',
        (select count(*) = 4 and bool_and((e.value ->> 'esito') = 'rifiutata' and (e.value ->> 'errore') is not null) from jsonb_each(v_rif) e)
        and not exists (select 1 from public.category_budgets b
                         where b.space_id = v_s1 and b.category in ('Categoria inesistente', 'Regali', 'Istruzione')),
        v_rif::text);
    perform pg_temp.reg('24f budget rifiutati: quattro righe di registro con error', v_dopo - v_prima = 4, 'righe nuove ' || (v_dopo - v_prima));
exception when others then
    reset role;
    insert into esiti values ('24 budget', 'KO: ' || sqlerrm);
end $$;

-- 25. ricorrente: creata (da oggi, mensile, senza fine, pagante il titolare, non fondo) poi gia_presente con descrizione ripulita e maiuscole
-- diverse; entrata senza carta; giorno 0 e 32 rifiutati; entrata con carta rifiutata.
do $$
declare
    v_k text := (select c.chiave from chiavi c where c.nome = 'all');
    v_kid uuid := (select c.id from chiavi c where c.nome = 'all');
    v_s1 uuid := (select p.id from sp p where p.utente = '00000000-0000-0000-0035-0000000000a1');
    v_oggi date := (now() at time zone 'Europe/Rome')::date;
    v_prima integer;
    v_dopo integer;
    v_a jsonb;
    v_b jsonb;
    v_ent jsonb;
    v_rif jsonb;
    v_r public.recurring_expenses;
begin
    select count(*) into v_prima from public.assistant_calls l
     where l.key_id = v_kid and l.action = 'agent_create_recurring' and l.outcome = 'rifiutata' and l.error is not null;
    set local role anon;
    v_a := public.agent_create_recurring(v_k, 'expense', 29.90, 'Palestra mensile', 'palestra', 15, '00000000-0000-0000-0035-0000000000c2');
    v_b := public.agent_create_recurring(v_k, 'expense', 31, '  palestra MENSILE  ', 'Palestra', 16);
    v_ent := public.agent_create_recurring(v_k, 'income', 20, 'Rimborso mensile', 'Rimborso', 10);
    v_rif := jsonb_build_object(
        'g0', public.agent_create_recurring(v_k, 'expense', 5, 'Giorno zero', 'Altro', 0),
        'g32', public.agent_create_recurring(v_k, 'expense', 5, 'Giorno trentadue', 'Altro', 32),
        'entc', public.agent_create_recurring(v_k, 'income', 5, 'Rimborso con carta', 'Rimborso', 10, '00000000-0000-0000-0035-0000000000c2'));
    reset role;
    select count(*) into v_dopo from public.assistant_calls l
     where l.key_id = v_kid and l.action = 'agent_create_recurring' and l.outcome = 'rifiutata' and l.error is not null;

    select * into v_r from public.recurring_expenses r where r.id = (v_a ->> 'id')::uuid;
    perform pg_temp.reg('25a ricorrente nuova: da oggi, ogni mese, senza fine, pagante il titolare, non fondo, categoria col nome giusto, carta',
        (v_a ->> 'esito') = 'creata' and v_r.space_id = v_s1 and v_r.kind = 'expense' and v_r.amount = 29.90
        and v_r.description = 'Palestra mensile' and v_r.category = 'Palestra' and v_r.day_of_month = 15 and v_r.every_months = 1
        and v_r.starts_on = v_oggi and v_r.ends_on is null and v_r.paid_by = '00000000-0000-0000-0035-0000000000a1'
        and not v_r.is_fund and v_r.installments is null and v_r.card_id = '00000000-0000-0000-0035-0000000000c2',
        v_a::text);
    perform pg_temp.reg('25b stessa descrizione ripulita e con maiuscole diverse: gia_presente con lo stesso id, una sola riga, importo invariato',
        (v_b ->> 'esito') = 'gia_presente' and (v_b ->> 'id') = (v_a ->> 'id')
        and (select count(*) from public.recurring_expenses r where r.space_id = v_s1 and lower(btrim(r.description)) = 'palestra mensile') = 1
        and (select r.amount from public.recurring_expenses r where r.id = (v_a ->> 'id')::uuid) = 29.90,
        v_b::text);
    select * into v_r from public.recurring_expenses r where r.id = (v_ent ->> 'id')::uuid;
    perform pg_temp.reg('25c entrata ricorrente senza carta: creata di tipo income',
        (v_ent ->> 'esito') = 'creata' and v_r.kind = 'income' and v_r.category = 'Rimborso' and v_r.card_id is null and v_r.paid_by = '00000000-0000-0000-0035-0000000000a1',
        v_ent::text);
    perform pg_temp.reg('25d giorno 0, giorno 32 e entrata con carta: rifiutati, nessuna riga nata',
        (select count(*) = 3 and bool_and((e.value ->> 'esito') = 'rifiutata' and (e.value ->> 'errore') is not null) from jsonb_each(v_rif) e)
        and not exists (select 1 from public.recurring_expenses r
                         where r.space_id = v_s1 and r.description in ('Giorno zero', 'Giorno trentadue', 'Rimborso con carta')),
        v_rif::text);
    perform pg_temp.reg('25e ricorrenti rifiutate: tre righe di registro con error', v_dopo - v_prima = 3, 'righe nuove ' || (v_dopo - v_prima));
exception when others then
    reset role;
    insert into esiti values ('25 ricorrente', 'KO: ' || sqlerrm);
end $$;

-- 26. tetto di 40 creazioni di configurazione al giorno per chiave (chiave c40, sola): la quarantunesima e rifiutata, un gia_presente al tetto no.
do $$
declare
    v_k text := (select c.chiave from chiavi c where c.nome = 'c40');
    v_kid uuid := (select c.id from chiavi c where c.nome = 'c40');
    v_s9 uuid := (select p.id from sp p where p.utente = '00000000-0000-0000-0035-0000000000a9');
    v_male integer := 0;
    v_r jsonb;
    v_41 jsonb;
    v_gia jsonb;
begin
    set local role anon;
    for v_i in 1..40 loop
        v_r := public.agent_create_category(v_k, 'Prova cat ' || v_i);
        if (v_r ->> 'esito') <> 'creata' then
            v_male := v_male + 1;
        end if;
    end loop;
    v_41 := public.agent_create_category(v_k, 'Prova cat 41');
    v_gia := public.agent_create_category(v_k, 'Prova cat 1');
    reset role;
    perform pg_temp.reg('26a la quarantunesima creazione del giorno e rifiutata, con la sua riga di registro; le prime quaranta sono create',
        v_male = 0 and (v_41 ->> 'esito') = 'rifiutata' and (v_41 ->> 'errore') is not null
        and (select count(*) from public.expense_categories ec where ec.space_id = v_s9 and ec.name like 'Prova cat %') = 40
        and exists (select 1 from public.assistant_calls l where l.key_id = v_kid and l.outcome = 'rifiutata' and l.error is not null),
        'non riuscite ' || v_male || ', quarantunesima ' || v_41::text);
    perform pg_temp.reg('26b al tetto una categoria gia presente e ancora gia_presente, non un errore; ne restano 0',
        (v_gia ->> 'esito') = 'gia_presente' and public.agent_remaining_today(v_kid, 'configurazione') = 0,
        v_gia::text || ', rimaste ' || coalesce(public.agent_remaining_today(v_kid, 'configurazione')::text, 'null'));
exception when others then
    reset role;
    insert into esiti values ('26 tetto delle quaranta creazioni', 'KO: ' || sqlerrm);
end $$;

-- 27. i tetti si consumano solo con le voci create (non con i rifiuti, i doppioni e le letture): per la chiave all
-- movimenti create = 12 (6 + 1 + 3 + 2), configurazione create = 6 (1 categoria, 1 carta, 2 budget, 2 ricorrenti).
do $$
declare
    v_kid uuid := (select c.id from chiavi c where c.nome = 'all');
    v_mov integer;
    v_cfg integer;
    v_rm integer;
    v_rc integer;
begin
    select count(*) filter (where l.action = 'agent_add_movement'), count(*) filter (where l.action <> 'agent_add_movement')
      into v_mov, v_cfg
      from public.assistant_calls l where l.key_id = v_kid and l.outcome = 'creata';
    v_rm := public.agent_remaining_today(v_kid, 'movimenti');
    v_rc := public.agent_remaining_today(v_kid, 'configurazione');
    perform pg_temp.reg('27 tetti residui della chiave all: 30 meno 12 movimenti creati e 40 meno 6 creazioni di configurazione',
        v_mov = 12 and v_cfg = 6 and v_rm = 18 and v_rc = 34,
        'create ' || v_mov || ' + ' || v_cfg || ', rimaste ' || coalesce(v_rm::text, 'null') || ' + ' || coalesce(v_rc::text, 'null'));
exception when others then
    insert into esiti values ('27 tetti residui', 'KO: ' || sqlerrm);
end $$;

-- 27b. testi fatti di soli a capo o tab (btrim toglie solo gli spazi): descrizione di movimento, ricorrente e budget e nome di carta
-- rifiutati con una frase che parla dei caratteri di controllo, nessuna riga nata; e una categoria di entrata inesistente, in movimento
-- e in ricorrente, non suggerisce agent_create_category (che crea solo categorie di spesa).
do $$
declare
    v_k text := (select c.chiave from chiavi c where c.nome = 'all');
    v_kid uuid := (select c.id from chiavi c where c.nome = 'all');
    v_s1 uuid := (select p.id from sp p where p.utente = '00000000-0000-0000-0035-0000000000a1');
    v_prima integer;
    v_dopo integer;
    v_cc jsonb;
    v_ent jsonb;
begin
    select count(*) into v_prima from public.assistant_calls l where l.key_id = v_kid and l.outcome = 'rifiutata' and l.error is not null;
    set local role anon;
    v_cc := jsonb_build_object(
        'mov_nl', public.agent_add_movement(v_k, 'cc-mov-nl', 'expense', 1, E'\n', 'Altro'),
        'mov_tab', public.agent_add_movement(v_k, 'cc-mov-tab', 'expense', 1, E'\t', 'Altro'),
        'ric', public.agent_create_recurring(v_k, 'expense', 5, E'\t', 'Altro', 1),
        'bud', public.agent_create_budget(v_k, 'Regali', 10, null, E'\n'),
        'car', public.agent_create_card(v_k, E'\t'));
    v_ent := jsonb_build_object(
        'mov', public.agent_add_movement(v_k, 'cc-ent', 'income', 1, 'Entrata senza categoria', 'Categoria che non esiste'),
        'ric', public.agent_create_recurring(v_k, 'income', 5, 'Ricorrente senza categoria', 'Categoria che non esiste', 1));
    reset role;
    select count(*) into v_dopo from public.assistant_calls l where l.key_id = v_kid and l.outcome = 'rifiutata' and l.error is not null;

    perform pg_temp.reg('27b descrizione di movimento (a capo e tab), di ricorrente e di budget e nome di carta fatti di soli caratteri di controllo: rifiutati',
        (select count(*) = 5 and bool_and((e.value ->> 'esito') = 'rifiutata' and (e.value ->> 'errore') ilike '%caratteri di controllo%') from jsonb_each(v_cc) e),
        v_cc::text);
    perform pg_temp.reg('27c nessuna spesa, ricorrente, budget o carta nata dai testi di soli caratteri di controllo',
        not exists (select 1 from public.expenses x where x.space_id = v_s1 and x.description in (E'\n', E'\t'))
        and not exists (select 1 from public.recurring_expenses r where r.space_id = v_s1 and r.description in (E'\n', E'\t'))
        and not exists (select 1 from public.category_budgets b where b.space_id = v_s1 and b.description = E'\n')
        and not exists (select 1 from public.cards c where c.space_id = v_s1 and c.name = E'\t'),
        'trovata una riga creata');
    perform pg_temp.reg('27d categoria di entrata inesistente (movimento e ricorrente): rifiutata, il messaggio non suggerisce agent_create_category',
        (select count(*) = 2 and bool_and((e.value ->> 'esito') = 'rifiutata'
                and (e.value ->> 'errore') ilike '%categoria di entrata non trovata%'
                and (e.value ->> 'errore') not ilike '%agent_create_category%') from jsonb_each(v_ent) e),
        v_ent::text);
    perform pg_temp.reg('27e testi con caratteri di controllo e categorie di entrata: sette righe di registro con error',
        v_dopo - v_prima = 7, 'righe nuove ' || (v_dopo - v_prima));
exception when others then
    reset role;
    insert into esiti values ('27b caratteri di controllo e categoria di entrata', 'KO: ' || sqlerrm);
end $$;

-- ===================================================================================================
-- STRUTTURA
-- ===================================================================================================

-- 28. la funzione di oggi non esiste piu, e delle funzioni nuove non ne manca nessuna.
insert into esiti values
    ('28a assistant_add_expense non esiste piu',
        case when not exists (select 1 from pg_proc p join pg_namespace n on n.oid = p.pronamespace
                               where n.nspname = 'public' and p.proname = 'assistant_add_expense') then 'ok'
             else 'KO: la funzione esiste ancora' end),
    ('28b le quattordici funzioni nuove esistono tutte',
        case when (select count(*) from pg_proc p join pg_namespace n on n.oid = p.pronamespace
                    where n.nspname = 'public' and p.proname in ('agent_key', 'agent_reply', 'agent_remaining_today', 'agent_categories',
                          'agent_card_fund', 'agent_create_key', 'agent_list_keys', 'agent_revoke_key', 'agent_context', 'agent_add_movement',
                          'agent_create_category', 'agent_create_card', 'agent_create_budget', 'agent_create_recurring')) = 14 then 'ok'
             else 'KO: ne trovo ' || (select count(*) from pg_proc p join pg_namespace n on n.oid = p.pronamespace
                    where n.nspname = 'public' and p.proname like 'agent\_%') end);

select controllo, esito from esiti order by 1;

rollback;
