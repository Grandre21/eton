-- database: Supabase locale (postgres, porta 54322 o quella configurata) - da lanciare dopo la migration 20261219000000_sezioni_carte.sql
-- Senza accenti per attraversare il terminale Windows e psql nel container Linux.
-- Scrive solo dentro una transazione che finisce in rollback: nessun dato resta. Ogni riga e "controllo | esito": tutte devono dire ok.
-- Come si esegue (sul database locale, senza reset: la migration e idempotente):
-- docker exec -i supabase_db_Eton psql -U postgres -d postgres -v ON_ERROR_STOP=1 -f - < supabase/migrations/20261219000000_sezioni_carte.sql
-- docker exec -i supabase_db_Eton psql -U postgres -d postgres -v ON_ERROR_STOP=1 -f - < handoff/23-sezioni-carte/verifica-sezioni.sql
-- Gira come postgres: salta la RLS, ma vincoli e trigger scattano. Un rifiuto e "ok" solo se il messaggio e quello atteso.

begin;

create temp table esiti (controllo text, esito text);

-- Un utente (il trigger su auth.users crea da solo il suo spazio personale), due spazi suoi, un fondo.
insert into auth.users (id, email) values ('00000000-0000-0000-0000-0000000000a1', 'verifica-sezioni@example.invalid');
insert into public.spaces (id, name, owner_id) values
    ('00000000-0000-0000-0000-0000000000b1', 'Prova uno', '00000000-0000-0000-0000-0000000000a1'),
    ('00000000-0000-0000-0000-0000000000b2', 'Prova due', '00000000-0000-0000-0000-0000000000a1');
insert into public.recurring_expenses (id, space_id, paid_by, amount, description, category, day_of_month, starts_on, is_fund)
values ('00000000-0000-0000-0000-0000000000f1', '00000000-0000-0000-0000-0000000000b1',
        '00000000-0000-0000-0000-0000000000a1', 10, 'Fondo di prova', 'Altro', 1, '2026-01-01', true);

-- Carte di pagamento di partenza.
-- c1 madre valida; c2 archiviata; c3 carta-fondo; c4 con una spesa; c5 con una sezione; c9 pulita; c7 in un altro spazio.
insert into public.cards (id, space_id, name, archived, fund_id) values
    ('00000000-0000-0000-0000-0000000000c1', '00000000-0000-0000-0000-0000000000b1', 'Madre', false, null),
    ('00000000-0000-0000-0000-0000000000c2', '00000000-0000-0000-0000-0000000000b1', 'Archiviata', true, null),
    ('00000000-0000-0000-0000-0000000000c3', '00000000-0000-0000-0000-0000000000b1', 'Fondo', false, '00000000-0000-0000-0000-0000000000f1'),
    ('00000000-0000-0000-0000-0000000000c4', '00000000-0000-0000-0000-0000000000b1', 'Con spesa', false, null),
    ('00000000-0000-0000-0000-0000000000c5', '00000000-0000-0000-0000-0000000000b1', 'Con sezione', false, null),
    ('00000000-0000-0000-0000-0000000000c9', '00000000-0000-0000-0000-0000000000b1', 'Pulita', false, null),
    ('00000000-0000-0000-0000-0000000000c7', '00000000-0000-0000-0000-0000000000b2', 'Altro spazio', false, null);

insert into public.expenses (space_id, paid_by, amount, description, category, card_id)
values ('00000000-0000-0000-0000-0000000000b1', '00000000-0000-0000-0000-0000000000a1', 5, 'Spesa di prova', 'Altro',
        '00000000-0000-0000-0000-0000000000c4');

-- 10. accettata: sezione risparmio e sezione investimento sotto una carta di pagamento valida (e una sotto c5, per la prova 8).
do $$ begin
    insert into public.cards (id, space_id, name, kind, parent_id) values
        ('00000000-0000-0000-0000-0000000000d1', '00000000-0000-0000-0000-0000000000b1', 'Salvadanaio', 'risparmio', '00000000-0000-0000-0000-0000000000c1'),
        ('00000000-0000-0000-0000-0000000000d2', '00000000-0000-0000-0000-0000000000b1', 'Investimento', 'investimento', '00000000-0000-0000-0000-0000000000c1'),
        ('00000000-0000-0000-0000-0000000000d5', '00000000-0000-0000-0000-0000000000b1', 'Sezione di c5', 'risparmio', '00000000-0000-0000-0000-0000000000c5');
    insert into esiti values ('10 accettata: sezione risparmio e investimento sotto una madre valida', 'ok');
exception when others then
    insert into esiti values ('10 accettata: sezione risparmio e investimento sotto una madre valida', 'KO: ' || sqlerrm);
end $$;

-- 1. rifiutata: spesa con card_id di una sezione.
do $$ begin
    insert into public.expenses (space_id, paid_by, amount, description, category, card_id)
    values ('00000000-0000-0000-0000-0000000000b1', '00000000-0000-0000-0000-0000000000a1', 5, 'Su sezione', 'Altro',
            '00000000-0000-0000-0000-0000000000d1');
    insert into esiti values ('01 rifiutata: spesa su una sezione', 'KO: accettata');
exception when others then
    insert into esiti values ('01 rifiutata: spesa su una sezione',
        case when sqlerrm like '%una sezione (salvadanaio%' then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- 2. rifiutata: sezione con is_primary = true (insert, poi update su una sezione esistente).
do $$ begin
    insert into public.cards (id, space_id, name, kind, parent_id, is_primary)
    values ('00000000-0000-0000-0000-0000000000e1', '00000000-0000-0000-0000-0000000000b1', 'Sezione principale', 'risparmio',
            '00000000-0000-0000-0000-0000000000c1', true);
    insert into esiti values ('02a rifiutata: insert di una sezione principale', 'KO: accettata');
exception when others then
    insert into esiti values ('02a rifiutata: insert di una sezione principale',
        case when sqlerrm like '%cards_sezione_non_principale%' then 'ok' else 'KO: ' || sqlerrm end);
end $$;
do $$ begin
    update public.cards set is_primary = true where id = '00000000-0000-0000-0000-0000000000d1';
    insert into esiti values ('02b rifiutata: update is_primary su una sezione', 'KO: accettata');
exception when others then
    insert into esiti values ('02b rifiutata: update is_primary su una sezione',
        case when sqlerrm like '%cards_sezione_non_principale%' then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- 3. rifiutata: sezione con madre di un altro spazio.
do $$ begin
    insert into public.cards (id, space_id, name, kind, parent_id)
    values ('00000000-0000-0000-0000-0000000000e3', '00000000-0000-0000-0000-0000000000b1', 'Madre altrui', 'risparmio',
            '00000000-0000-0000-0000-0000000000c7');
    insert into esiti values ('03 rifiutata: madre di un altro spazio', 'KO: accettata');
exception when others then
    insert into esiti values ('03 rifiutata: madre di un altro spazio',
        case when sqlerrm like 'La carta madre%' then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- 4. rifiutata: sezione con madre che e una sezione.
do $$ begin
    insert into public.cards (id, space_id, name, kind, parent_id)
    values ('00000000-0000-0000-0000-0000000000e4', '00000000-0000-0000-0000-0000000000b1', 'Madre sezione', 'risparmio',
            '00000000-0000-0000-0000-0000000000d1');
    insert into esiti values ('04 rifiutata: madre che e una sezione', 'KO: accettata');
exception when others then
    insert into esiti values ('04 rifiutata: madre che e una sezione',
        case when sqlerrm like 'La carta madre%' then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- 5. rifiutata: sezione con madre che e una carta-fondo.
do $$ begin
    insert into public.cards (id, space_id, name, kind, parent_id)
    values ('00000000-0000-0000-0000-0000000000e5', '00000000-0000-0000-0000-0000000000b1', 'Madre fondo', 'risparmio',
            '00000000-0000-0000-0000-0000000000c3');
    insert into esiti values ('05 rifiutata: madre che e una carta-fondo', 'KO: accettata');
exception when others then
    insert into esiti values ('05 rifiutata: madre che e una carta-fondo',
        case when sqlerrm like 'La carta madre%' then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- 6. rifiutata: sezione senza madre, e carta di pagamento con madre.
do $$ begin
    insert into public.cards (id, space_id, name, kind, parent_id)
    values ('00000000-0000-0000-0000-0000000000e6', '00000000-0000-0000-0000-0000000000b1', 'Orfana', 'risparmio', null);
    insert into esiti values ('06a rifiutata: sezione senza madre', 'KO: accettata');
exception when others then
    insert into esiti values ('06a rifiutata: sezione senza madre',
        case when sqlerrm like '%cards_sezione_con_madre%' then 'ok' else 'KO: ' || sqlerrm end);
end $$;
do $$ begin
    insert into public.cards (id, space_id, name, kind, parent_id)
    values ('00000000-0000-0000-0000-0000000000e7', '00000000-0000-0000-0000-0000000000b1', 'Pagamento con madre', 'pagamento',
            '00000000-0000-0000-0000-0000000000c1');
    insert into esiti values ('06b rifiutata: carta di pagamento con madre', 'KO: accettata');
exception when others then
    insert into esiti values ('06b rifiutata: carta di pagamento con madre',
        case when sqlerrm like '%cards_sezione_con_madre%' then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- 7. rifiutata: conversione in sezione di una carta che ha una spesa.
do $$ begin
    update public.cards set kind = 'risparmio', parent_id = '00000000-0000-0000-0000-0000000000c1'
     where id = '00000000-0000-0000-0000-0000000000c4';
    insert into esiti values ('07 rifiutata: conversione di una carta con spese', 'KO: accettata');
exception when others then
    insert into esiti values ('07 rifiutata: conversione di una carta con spese',
        case when sqlerrm like '%delle spese%' then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- 8. rifiutata: conversione in sezione di una carta che ha sezioni.
do $$ begin
    update public.cards set kind = 'risparmio', parent_id = '00000000-0000-0000-0000-0000000000c1'
     where id = '00000000-0000-0000-0000-0000000000c5';
    insert into esiti values ('08 rifiutata: conversione di una carta con sezioni', 'KO: accettata');
exception when others then
    insert into esiti values ('08 rifiutata: conversione di una carta con sezioni',
        case when sqlerrm like '%delle sezioni%' then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- 9. rifiutata: sezione con madre archiviata.
do $$ begin
    insert into public.cards (id, space_id, name, kind, parent_id)
    values ('00000000-0000-0000-0000-0000000000e9', '00000000-0000-0000-0000-0000000000b1', 'Madre archiviata', 'risparmio',
            '00000000-0000-0000-0000-0000000000c2');
    insert into esiti values ('09 rifiutata: madre archiviata', 'KO: accettata');
exception when others then
    insert into esiti values ('09 rifiutata: madre archiviata',
        case when sqlerrm like 'La carta madre%' then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- 11. accettata: trasferimento dalla madre alla sezione.
do $$ begin
    insert into public.card_transfers (space_id, from_card_id, to_card_id, amount)
    values ('00000000-0000-0000-0000-0000000000b1', '00000000-0000-0000-0000-0000000000c1',
            '00000000-0000-0000-0000-0000000000d1', 20);
    insert into esiti values ('11 accettata: trasferimento dalla madre alla sezione', 'ok');
exception when others then
    insert into esiti values ('11 accettata: trasferimento dalla madre alla sezione', 'KO: ' || sqlerrm);
end $$;

-- 12. accettata: conversione in sezione di una carta di pagamento senza spese ne sezioni.
do $$ begin
    update public.cards set kind = 'investimento', parent_id = '00000000-0000-0000-0000-0000000000c1'
     where id = '00000000-0000-0000-0000-0000000000c9';
    insert into esiti values ('12 accettata: conversione di una carta pulita', 'ok');
exception when others then
    insert into esiti values ('12 accettata: conversione di una carta pulita', 'KO: ' || sqlerrm);
end $$;

-- 13. rifiutata: archiviare una madre che ha una sezione attiva.
do $$ begin
    insert into public.cards (id, space_id, name) values
        ('00000000-0000-0000-0000-0000000001a1', '00000000-0000-0000-0000-0000000000b1', 'Madre con sezione attiva');
    insert into public.cards (id, space_id, name, kind, parent_id) values
        ('00000000-0000-0000-0000-0000000001a2', '00000000-0000-0000-0000-0000000000b1', 'Sezione attiva', 'risparmio',
         '00000000-0000-0000-0000-0000000001a1');
    update public.cards set archived = true where id = '00000000-0000-0000-0000-0000000001a1';
    insert into esiti values ('13 rifiutata: archiviare una madre con una sezione attiva', 'KO: accettata');
exception when others then
    insert into esiti values ('13 rifiutata: archiviare una madre con una sezione attiva',
        case when sqlerrm like '%sezioni attive%' then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- 14. rifiutata: riattivare una sezione sotto una madre archiviata (prima si archivia la sezione, poi la madre).
do $$ begin
    insert into public.cards (id, space_id, name) values
        ('00000000-0000-0000-0000-0000000001b1', '00000000-0000-0000-0000-0000000000b1', 'Madre da archiviare');
    insert into public.cards (id, space_id, name, kind, parent_id) values
        ('00000000-0000-0000-0000-0000000001b2', '00000000-0000-0000-0000-0000000000b1', 'Sezione da riattivare', 'risparmio',
         '00000000-0000-0000-0000-0000000001b1');
    update public.cards set archived = true where id = '00000000-0000-0000-0000-0000000001b2';
    update public.cards set archived = true where id = '00000000-0000-0000-0000-0000000001b1';
    begin
        update public.cards set archived = false where id = '00000000-0000-0000-0000-0000000001b2';
        insert into esiti values ('14 rifiutata: riattivare una sezione sotto una madre archiviata', 'KO: accettata');
    exception when others then
        insert into esiti values ('14 rifiutata: riattivare una sezione sotto una madre archiviata',
            case when sqlerrm like 'La carta madre%' then 'ok' else 'KO: ' || sqlerrm end);
    end;
exception when others then
    insert into esiti values ('14 rifiutata: riattivare una sezione sotto una madre archiviata', 'KO: preparazione: ' || sqlerrm);
end $$;

-- 15. accettata: archiviare una madre dopo aver archiviato le sue sezioni.
do $$ begin
    insert into public.cards (id, space_id, name) values
        ('00000000-0000-0000-0000-0000000001c1', '00000000-0000-0000-0000-0000000000b1', 'Madre con sezione archiviata');
    insert into public.cards (id, space_id, name, kind, parent_id) values
        ('00000000-0000-0000-0000-0000000001c2', '00000000-0000-0000-0000-0000000000b1', 'Sezione archiviata', 'investimento',
         '00000000-0000-0000-0000-0000000001c1');
    update public.cards set archived = true where id = '00000000-0000-0000-0000-0000000001c2';
    update public.cards set archived = true where id = '00000000-0000-0000-0000-0000000001c1';
    insert into esiti values ('15 accettata: archiviare una madre dopo le sue sezioni', 'ok');
exception when others then
    insert into esiti values ('15 accettata: archiviare una madre dopo le sue sezioni', 'KO: ' || sqlerrm);
end $$;

-- 16. accettata: archiviare una sezione (la madre resta attiva).
do $$ begin
    insert into public.cards (id, space_id, name) values
        ('00000000-0000-0000-0000-0000000001d1', '00000000-0000-0000-0000-0000000000b1', 'Madre che resta');
    insert into public.cards (id, space_id, name, kind, parent_id) values
        ('00000000-0000-0000-0000-0000000001d2', '00000000-0000-0000-0000-0000000000b1', 'Sezione da archiviare', 'risparmio',
         '00000000-0000-0000-0000-0000000001d1');
    update public.cards set archived = true where id = '00000000-0000-0000-0000-0000000001d2';
    insert into esiti values ('16 accettata: archiviare una sezione', 'ok');
exception when others then
    insert into esiti values ('16 accettata: archiviare una sezione', 'KO: ' || sqlerrm);
end $$;

-- Prove 17 e 18: col ruolo dell'app (authenticated, con la RLS), non come amministratore. L'identita la legge auth.uid()
-- da request.jwt.claims. Lo spazio e la madre di un altro utente li crea postgres prima di cambiare ruolo; il ruolo
-- torna a postgres prima di scrivere in esiti (la tabella temporanea e sua), e nel ramo d'errore lo riporta il rollback del blocco.
insert into auth.users (id, email) values ('00000000-0000-0000-0000-0000000000a2', 'verifica-sezioni-altro@example.invalid');
insert into public.spaces (id, name, owner_id) values
    ('00000000-0000-0000-0000-0000000000b3', 'Prova altrui', '00000000-0000-0000-0000-0000000000a2');
insert into public.cards (id, space_id, name) values
    ('00000000-0000-0000-0000-0000000000c8', '00000000-0000-0000-0000-0000000000b3', 'Madre altrui con RLS');
-- L'utente di prova e membro del suo spazio (la policy delle carte guarda space_members), non di b3.
insert into public.space_members (space_id, user_id)
values ('00000000-0000-0000-0000-0000000000b1', '00000000-0000-0000-0000-0000000000a1')
on conflict do nothing;

-- 17. accettata: sezione creata col ruolo authenticated, sotto una madre del suo spazio (la lettura for share della madre passa dalla RLS).
do $$ begin
    set local role authenticated;
    set local request.jwt.claims = '{"sub":"00000000-0000-0000-0000-0000000000a1","role":"authenticated"}';
    insert into public.cards (id, space_id, name, kind, parent_id, created_by)
    values ('00000000-0000-0000-0000-0000000000f7', '00000000-0000-0000-0000-0000000000b1', 'Sezione col ruolo app', 'risparmio',
            '00000000-0000-0000-0000-0000000000c1', '00000000-0000-0000-0000-0000000000a1');
    reset role;
    reset request.jwt.claims;
    insert into esiti values ('17 accettata: sezione creata col ruolo authenticated', 'ok');
exception when others then
    reset role;
    insert into esiti values ('17 accettata: sezione creata col ruolo authenticated', 'KO: ' || sqlerrm);
end $$;

-- 18. rifiutata: col ruolo authenticated, sezione sotto una madre di uno spazio di cui non si e membri.
-- Scatta il trigger (before insert, prima della RLS): non vede la madre di b3, e il messaggio e «La carta madre...». Se un giorno la RLS
-- scattasse prima, il messaggio sarebbe «new row violates row-level security policy»: il like li accetta entrambi.
do $$ begin
    set local role authenticated;
    set local request.jwt.claims = '{"sub":"00000000-0000-0000-0000-0000000000a1","role":"authenticated"}';
    insert into public.cards (id, space_id, name, kind, parent_id, created_by)
    values ('00000000-0000-0000-0000-0000000000f8', '00000000-0000-0000-0000-0000000000b3', 'Sezione in spazio altrui', 'risparmio',
            '00000000-0000-0000-0000-0000000000c8', '00000000-0000-0000-0000-0000000000a1');
    reset role;
    reset request.jwt.claims;
    insert into esiti values ('18 rifiutata: col ruolo authenticated, madre di uno spazio non suo', 'KO: accettata');
exception when others then
    reset role;
    insert into esiti values ('18 rifiutata: col ruolo authenticated, madre di uno spazio non suo',
        case when sqlerrm like '%row-level security%' or sqlerrm like 'La carta madre%' then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- Catalogo.
insert into esiti
select 'vincolo ' || v.nome,
       case when exists (select 1 from pg_constraint k
                          where k.conrelid = 'public.cards'::regclass and k.conname = v.nome and k.contype = 'c' and k.convalidated)
            then 'ok' else 'KO' end
  from (values ('cards_kind_valori'), ('cards_sezione_con_madre'), ('cards_sezione_non_principale'),
               ('cards_sezione_senza_fondo'), ('cards_madre_diversa')) as v (nome);

insert into esiti
select 'FK cards_parent_id_fkey con on delete cascade',
       case when exists (select 1 from pg_constraint k
                          where k.conrelid = 'public.cards'::regclass and k.conname = 'cards_parent_id_fkey'
                            and k.contype = 'f' and k.confdeltype = 'c')
            then 'ok' else 'KO' end;

insert into esiti
select 'indice cards_parent_idx',
       case when exists (select 1 from pg_indexes i
                          where i.schemaname = 'public' and i.tablename = 'cards' and i.indexname = 'cards_parent_idx')
            then 'ok' else 'KO' end;

insert into esiti
select 'trigger cards_sezione_valida: before, insert e update of kind, parent_id, archived',
       case when exists (select 1 from pg_trigger t
                          where t.tgrelid = 'public.cards'::regclass and t.tgname = 'cards_sezione_valida'
                            and (t.tgtype & 2) = 2 and (t.tgtype & 4) = 4 and (t.tgtype & 16) = 16
                            and pg_get_triggerdef(t.oid) like '%UPDATE OF kind, parent_id, archived%')
            then 'ok' else 'KO' end;

insert into esiti
select 'funzione ' || f.nome || ' non eseguibile da anon ne da authenticated',
       case when not has_function_privilege('anon', 'public.' || f.nome || '()', 'EXECUTE')
             and not has_function_privilege('authenticated', 'public.' || f.nome || '()', 'EXECUTE')
            then 'ok' else 'KO' end
  from (values ('check_card_section'), ('check_expense_card')) as f (nome);

insert into esiti
select 'authenticated: insert e update su kind e parent_id',
       case when has_column_privilege('authenticated', 'public.cards', 'kind', 'INSERT')
             and has_column_privilege('authenticated', 'public.cards', 'parent_id', 'INSERT')
             and has_column_privilege('authenticated', 'public.cards', 'kind', 'UPDATE')
             and has_column_privilege('authenticated', 'public.cards', 'parent_id', 'UPDATE')
            then 'ok' else 'KO' end;

select controllo, esito from esiti order by 1;

rollback;
