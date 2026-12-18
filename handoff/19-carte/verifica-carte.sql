-- database: Supabase locale (postgres, porta 54322 o quella configurata) - da lanciare dopo la migration 20261218000000_carte.sql
-- Senza accenti per attraversare il terminale Windows e psql nel container Linux.
-- Solo select di catalogo, nessuna scrittura. Ogni riga e "controllo | esito": tutte devono dire ok.
-- Come si esegue (sul database locale, senza reset: la migration e idempotente):
-- docker exec -i supabase_db_Eton psql -U postgres -d postgres -f - < supabase/migrations/20261218000000_carte.sql
-- docker exec -i supabase_db_Eton psql -U postgres -d postgres -f - < handoff/19-carte/verifica-carte.sql

select 'RLS attiva su ' || c.relname as controllo,
       case when c.relrowsecurity then 'ok' else 'KO' end as esito
  from pg_class c
  join pg_namespace n on n.oid = c.relnamespace
 where n.nspname = 'public' and c.relname in ('cards', 'card_transfers')

union all

select 'policy ' || attesa.polname || ' (' || attesa.cmd || ')',
       case when exists (
                select 1 from pg_policies p
                 where p.schemaname = 'public' and p.policyname = attesa.polname
                   and p.tablename = attesa.tabella and p.cmd = attesa.cmd)
            then 'ok' else 'KO' end
  from (values
        ('cards_select', 'cards', 'SELECT'),
        ('cards_insert', 'cards', 'INSERT'),
        ('cards_update', 'cards', 'UPDATE'),
        ('card_transfers_select', 'card_transfers', 'SELECT'),
        ('card_transfers_insert', 'card_transfers', 'INSERT'),
        ('card_transfers_delete', 'card_transfers', 'DELETE')
       ) as attesa (polname, tabella, cmd)

union all

select 'nessuna policy di delete su cards',
       case when not exists (
                select 1 from pg_policies p
                 where p.schemaname = 'public' and p.tablename = 'cards' and p.cmd in ('DELETE', 'ALL'))
            then 'ok' else 'KO' end

union all

select 'nessuna policy di update su card_transfers',
       case when not exists (
                select 1 from pg_policies p
                 where p.schemaname = 'public' and p.tablename = 'card_transfers' and p.cmd in ('UPDATE', 'ALL'))
            then 'ok' else 'KO' end

union all

select 'anon senza privilegi su ' || t.nome,
       case when not has_table_privilege('anon', 'public.' || t.nome, 'SELECT,INSERT,UPDATE,DELETE,TRUNCATE,REFERENCES,TRIGGER')
             and not has_any_column_privilege('anon', 'public.' || t.nome, 'SELECT,INSERT,UPDATE,REFERENCES')
            then 'ok' else 'KO' end
  from (values ('cards'), ('card_transfers')) as t (nome)

union all

select 'authenticated senza delete ne truncate su cards',
       case when not has_table_privilege('authenticated', 'public.cards', 'DELETE,TRUNCATE')
            then 'ok' else 'KO' end

union all

select 'authenticated senza update ne truncate su card_transfers',
       case when not has_table_privilege('authenticated', 'public.card_transfers', 'UPDATE,TRUNCATE')
            then 'ok' else 'KO' end

union all

select 'funzione ' || f.nome || ' non eseguibile da anon ne da authenticated',
       case when not has_function_privilege('anon', 'public.' || f.nome || '()', 'EXECUTE')
             and not has_function_privilege('authenticated', 'public.' || f.nome || '()', 'EXECUTE')
            then 'ok' else 'KO' end
  from (values ('handle_card_update'), ('check_card_fund'), ('check_card_transfer'), ('check_expense_card')) as f (nome)

union all

select 'nessuna funzione di public eseguibile da anon oltre assistant_add_expense',
       case when not exists (
                select 1
                  from pg_proc p
                  join pg_namespace n on n.oid = p.pronamespace
                 where n.nspname = 'public'
                   and not exists (select 1 from pg_depend d where d.objid = p.oid and d.deptype = 'e')
                   and has_function_privilege('anon', p.oid, 'EXECUTE')
                   -- to_regprocedure e non ::regprocedure: dove l'assistente non e installato (produzione) la funzione non esiste e il cast fallirebbe
                   and p.oid is distinct from to_regprocedure('public.assistant_add_expense(text,text,numeric,text,text,date)'))
            then 'ok' else 'KO' end

union all

select 'vincolo ' || v.nome || ' su ' || v.tabella,
       case when exists (
                select 1 from pg_constraint k
                  join pg_class c on c.oid = k.conrelid
                  join pg_namespace n on n.oid = c.relnamespace
                 where n.nspname = 'public' and c.relname = v.tabella and k.conname = v.nome)
            then 'ok' else 'KO' end
  from (values
        ('cards_principale_non_archiviata', 'cards'),
        ('cards_fondo_senza_saldo_iniziale', 'cards'),
        ('cards_name_forma', 'cards'),
        ('cards_name_lunghezza', 'cards'),
        ('card_transfers_carte_diverse', 'card_transfers'),
        ('card_transfers_note_lunghezza', 'card_transfers'),
        ('expenses_card_id_fkey', 'expenses'),
        ('expenses_carta_o_fondo', 'expenses'),
        ('expenses_carta_solo_spese', 'expenses')
       ) as v (nome, tabella)

union all

select 'indice ' || i.nome,
       case when exists (select 1 from pg_indexes x where x.schemaname = 'public' and x.indexname = i.nome)
            then 'ok' else 'KO' end
  from (values
        ('cards_space_idx'), ('cards_principale_uq'), ('cards_fondo_uq'),
        ('card_transfers_space_idx'), ('card_transfers_to_idx'), ('card_transfers_from_idx'),
        ('expenses_card_idx')
       ) as i (nome)

union all

select 'trigger ' || g.nome || ' su ' || g.tabella,
       case when exists (
                select 1 from pg_trigger t
                  join pg_class c on c.oid = t.tgrelid
                  join pg_namespace n on n.oid = c.relnamespace
                 where n.nspname = 'public' and c.relname = g.tabella and t.tgname = g.nome and not t.tgisinternal)
            then 'ok' else 'KO' end
  from (values
        ('cards_before_update', 'cards'),
        ('cards_fondo_valido', 'cards'),
        ('card_transfers_carte_valide', 'card_transfers'),
        ('expenses_carta_valida', 'expenses')
       ) as g (nome, tabella)

union all

-- tgtype: bit 4 = INSERT, bit 16 = UPDATE. Il fondo di una carta si sceglie solo alla creazione.
select 'trigger cards_fondo_valido solo su insert',
       case when exists (
                select 1 from pg_trigger t
                 where t.tgrelid = 'public.cards'::regclass and t.tgname = 'cards_fondo_valido'
                   and (t.tgtype & 4) <> 0 and (t.tgtype & 16) = 0)
            then 'ok' else 'KO' end

union all

select 'nessun campo sensibile in cards e card_transfers',
       case when not exists (
                select 1 from information_schema.columns col
                 where col.table_schema = 'public' and col.table_name in ('cards', 'card_transfers')
                   and col.column_name ~* '(number|iban|expir|cvv|pan|numero|scadenza)')
            then 'ok' else 'KO' end

order by 1;

-- =====================================================================================
-- PROVE A MANO (solo commenti: nessuno statement, nessuna scrittura)
-- La principale in un passo solo (trigger handle_card_update) si prova dall'app locale.
-- 1. Nell'app locale, in uno spazio, crea due carte: A e B.
-- 2. Scegli A come principale, poi scegli B come principale.
-- 3. Controlla con una select che ce ne sia una sola e che sia B:
--      select name, is_primary from public.cards where space_id = '<id dello spazio>' order by name;
-- 4. Scegli "nessuna principale" e ripeti la select: nessuna riga con is_primary vero.
-- 5. Archivia la principale: la select mostra archived vero e is_primary falso.
-- =====================================================================================
