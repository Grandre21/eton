-- Database: postgres del progetto Supabase di produzione · Dove: SQL Editor di Supabase (sito web)
--
-- Cosa fa: chiude le funzioni del database a chi non è entrato. Oggi anon, la chiave pubblica del
-- sito (quella che sta dentro il JavaScript), può eseguire 15 funzioni che nessuno ha mai
-- revocato, oltre a quella dell'assistente. Dopo lo script anon potrà eseguire solo la funzione
-- dell'assistente (assistant_add_expense), se c'è già in produzione; le altre restano a chi è
-- entrato nell'app (o a nessuno, quelle che servono solo ai trigger). Le funzioni che si creeranno
-- da qui in poi nasceranno chiuse: ognuna che l'app chiama avrà bisogno del suo permesso esplicito.
-- In più, se ci sono già, rende più rigide due funzioni: l'assistente rifiuta descrizioni e
-- categorie troppo lunghe o vuote senza restituire la riga rifiutata, e il tetto delle categorie
-- non risponde più a chi non fa parte dello spazio.
--
-- Non è la copia della migration 20261217000000_revoca_anon.sql: in produzione le migration
-- dell'assistente (11), delle categorie personali (12) e dei fondi (13) possono non esserci
-- ancora, e questo script salta le funzioni che non trova invece di fermarsi.
-- Si incolla per intero nel SQL Editor e si lancia con Run. È rieseguibile: lanciarlo due volte
-- non cambia niente la seconda volta. Sta dentro begin/commit, quindi se una riga fallisce non
-- resta metà schema. Se alla fine una funzione è ancora eseguibile da anon (e non è quella
-- dell'assistente), si ferma con un errore che elenca i nomi e non cambia nulla.
--
-- Quando: può andare subito, prima o dopo la pubblicazione dell'app, non rompe nulla di ciò che
-- l'app usa oggi. VA RILANCIATO dopo ognuno degli script delle unità 11 (assistente), 12
-- (categorie personali) e 13 (fondi): quegli script ricreano le loro funzioni con le revoche di
-- allora, e quello dell'11 rimetterebbe la versione dell'assistente senza la validazione dei
-- testi. Rilanciarlo quando è già tutto a posto non cambia niente.
--
-- Alla fine mostra l'elenco delle funzioni di public con i permessi di anon e authenticated.
-- Atteso: anon t solo su assistant_add_expense, se esiste (altrimenti nessuna riga con anon t).

begin;

-- ---------- le funzioni future nascono chiuse ----------
-- Una funzione creata senza ACL esplicito nasce eseguibile da PUBLIC, per il default globale di
-- Postgres. Le due istruzioni valgono per le funzioni che crea il ruolo postgres (quello delle
-- migration e dello SQL Editor), non per quelle interne di Supabase.
alter default privileges for role postgres revoke execute on functions from public;
alter default privileges for role postgres in schema public revoke execute on functions from anon, authenticated;

-- ---------- le due funzioni che cambiano corpo, solo se ci sono ----------
do $do$
begin
    if to_regprocedure('public.assistant_add_expense(text,text,numeric,text,text,date)') is not null then
        execute $fn$
create or replace function public.assistant_add_expense(
    p_key         text,
    p_request_id  text,
    p_amount      numeric,
    p_description text,
    p_category    text,
    p_spent_on    date default null
)
returns jsonb language plpgsql security definer volatile
set search_path = pg_catalog, public, pg_temp as $$
declare
    -- Valore scelto dal capo il 2026-12-14, da ratificare.
    c_importo_max  constant numeric := 500;
    -- Valore scelto dal capo il 2026-12-14, da ratificare.
    c_tetto_giorno constant integer := 30;

    v_key     public.assistant_keys%rowtype;
    v_valida  boolean := false;
    v_exp     uuid;
    v_oggi    date;
    v_data    date;
    v_nuova   uuid;
begin
    -- 1. La chiave. Un solo punto solleva l'errore, raggiunto da ogni caso di rifiuto.
    if p_key is not null and length(p_key) <= 200 then
        select k.* into v_key
          from public.assistant_keys k
         where k.key_hash = extensions.digest(p_key, 'sha256')
           and k.revoked_at is null
           and k.expires_at > now()
           and exists (select 1 from public.space_members m
                        where m.space_id = k.space_id and m.user_id = k.user_id)
           for update of k;
        v_valida := found;
    end if;
    if not v_valida then
        raise exception 'chiave non valida' using errcode = '28000';
    end if;

    -- 2. L'id della voce, scelto dall'assistente.
    if p_request_id is null or length(btrim(p_request_id)) = 0 or length(p_request_id) > 100 then
        raise exception 'request_id mancante o troppo lungo' using errcode = '22023';
    end if;

    -- 3. Doppione: prima di tetto e importo, così un rinvio al tetto non è un errore. Non crea
    -- nulla e non tocca la spesa esistente, che può essere stata corretta o cancellata.
    select c.expense_id into v_exp
      from public.assistant_calls c
     where c.key_id = v_key.id and c.request_id = p_request_id;
    if found then
        return jsonb_build_object('esito', 'gia_registrata', 'spesa', v_exp);
    end if;

    -- 4. Importo: da 0,01 a c_importo_max, al massimo due decimali (numeric(12,2) arrotonderebbe in silenzio).
    if p_amount is null or p_amount <= 0 or p_amount > c_importo_max
       or p_amount <> round(p_amount, 2) then
        raise exception 'importo non valido: deve essere fra 0,01 e % euro, con al massimo due decimali', c_importo_max
            using errcode = '22023';
    end if;

    -- 4b. Testi: le stesse regole dei vincoli di expenses, controllate qui perché l'errore di un vincolo
    -- riporterebbe la riga rifiutata (con spazio e pagante della chiave) a chi chiama.
    if p_description is null or length(btrim(p_description)) = 0 or length(p_description) > 200 then
        raise exception 'descrizione non valida: da 1 a 200 caratteri' using errcode = '22023';
    end if;
    if p_category is null or length(btrim(p_category)) = 0 or length(p_category) > 40 then
        raise exception 'categoria non valida: da 1 a 40 caratteri' using errcode = '22023';
    end if;

    -- 5. Data: al più 31 giorni fa, al più domani (il fuso dell'utente può essere avanti di un
    -- giorno rispetto a Roma), calcolata a Roma come fa il resto di Eton.
    v_oggi := (now() at time zone 'Europe/Rome')::date;
    v_data := coalesce(p_spent_on, v_oggi);
    if v_data > v_oggi + 1 or v_data < v_oggi - 31 then
        raise exception 'data non valida: al più 31 giorni fa e al più domani'
            using errcode = '22023';
    end if;

    -- 6. Tetto giornaliero: conta le voci accettate oggi, anche quelle poi cancellate.
    if (select count(*) from public.assistant_calls c
         where c.key_id = v_key.id
           and (c.created_at at time zone 'Europe/Rome')::date = v_oggi) >= c_tetto_giorno then
        raise exception 'tetto giornaliero raggiunto: al massimo % spese al giorno per chiave', c_tetto_giorno
            using errcode = '54000';
    end if;

    -- 7. Inserimento. Description e category sono già validate al 4b: i vincoli di expenses
    -- restano come seconda difesa.
    insert into public.expenses (space_id, paid_by, amount, description, category, spent_on, kind)
    values (v_key.space_id, v_key.user_id, p_amount, p_description, p_category, v_data, 'expense')
    returning id into v_nuova;

    -- 8. Registro.
    insert into public.assistant_calls (key_id, request_id, expense_id)
    values (v_key.id, p_request_id, v_nuova);

    -- 9.
    return jsonb_build_object('esito', 'creata', 'spesa', v_nuova);
end;
$$;
        $fn$;
    end if;

    if to_regprocedure('public.expense_categories_tetto()') is not null then
        execute $fn$
create or replace function public.expense_categories_tetto()
returns trigger language plpgsql security definer
set search_path = public as $$
declare
    c_massimo constant int := 50;
begin
    -- Un non membro esce subito: la with check della policy di insert lo rifiuterà con l'errore RLS di sempre,
    -- senza lock sulla riga dello spazio e senza sapere quante categorie ha. Con auth.uid() null (postgres, una
    -- funzione definer) il tetto vale comunque.
    if auth.uid() is not null and not public.is_space_member(new.space_id) then
        return new;
    end if;

    perform 1 from spaces where id = new.space_id for update;
    if (select count(*) from expense_categories where space_id = new.space_id) >= c_massimo then
        raise exception 'Puoi avere al massimo % categorie in uno spazio: per aggiungerne un''altra togline una che non usi più.', c_massimo;
    end if;
    return new;
end;
$$;
        $fn$;
    end if;
end;
$do$;

-- ---------- i permessi, funzione per funzione, solo per quelle che esistono ----------
-- Gruppo app: authenticated sì, anon e PUBLIC no (il grant a service_role di
-- campi_entro_dimensione sta più sotto, fuori dal ciclo). Gruppo trigger: nessuno. Gruppo
-- assistente: solo anon. La firma risolta da to_regprocedure è l'unico testo che entra nei comandi.
do $do$
declare
    r record;
begin
    for r in
        select f.firma, f.gruppo, to_regprocedure(f.firma)::text as risolta
          from (values
              ('public.is_space_member(uuid)', 'app'),
              ('public.is_space_owner_of(uuid,uuid)', 'app'),
              ('public.is_space_owner(uuid)', 'app'),
              ('public.space_is_personal(uuid)', 'app'),
              ('public.shares_space_with(uuid)', 'app'),
              ('public.campi_entro_dimensione(jsonb)', 'app'),
              ('public.create_space(text)', 'app'),
              ('public.join_space(text)', 'app'),
              ('public.invite_code_of(uuid)', 'app'),
              ('public.rotate_invite_code(uuid)', 'app'),
              ('public.delete_my_account()', 'app'),
              ('public.item_is_blind(uuid)', 'app'),
              ('public.has_reviewed(uuid)', 'app'),
              ('public.review_counts(uuid)', 'app'),
              ('public.rename_expense_category(uuid,text)', 'app'),
              ('public.handle_new_user()', 'trigger'),
              ('public.handle_note_update()', 'trigger'),
              ('public.handle_collection_update()', 'trigger'),
              ('public.handle_collection_item_update()', 'trigger'),
              ('public.handle_review_update()', 'trigger'),
              ('public.handle_expense_update()', 'trigger'),
              ('public.handle_recurring_expense_update()', 'trigger'),
              ('public.handle_expense_insert()', 'trigger'),
              ('public.handle_category_budget_update()', 'trigger'),
              ('public.handle_space_member_delete()', 'trigger'),
              ('public.expense_categories_tetto()', 'trigger'),
              ('public.check_expense_fund()', 'trigger'),
              ('public.generate_invite_code()', 'trigger'),
              ('public.assistant_add_expense(text,text,numeric,text,text,date)', 'assistente')
          ) as f(firma, gruppo)
         where to_regprocedure(f.firma) is not null
    loop
        if r.gruppo = 'app' then
            execute format('revoke all on function %s from public, anon', r.risolta);
            execute format('grant execute on function %s to authenticated', r.risolta);
        elsif r.gruppo = 'trigger' then
            execute format('revoke all on function %s from public, anon, authenticated', r.risolta);
        else
            execute format('revoke all on function %s from public, anon, authenticated', r.risolta);
            execute format('grant execute on function %s to anon', r.risolta);
        end if;
    end loop;
end;
$do$;

-- campi_entro_dimensione sta dentro il vincolo di collections: serve anche alla chiave amministrativa.
-- C'è già in produzione (limiti-campi, 2026-12-07): se mancasse, lo script si fermerebbe qui senza cambiare nulla.
grant execute on function public.campi_entro_dimensione(jsonb) to service_role;

-- ---------- la guardia finale ----------
-- Se dopo le revoche una funzione di public che non appartiene a un'estensione è ancora
-- eseguibile da anon, e non è assistant_add_expense, lo script si annulla per intero.
do $$
declare
    v_nomi text;
begin
    select string_agg(p.oid::regprocedure::text, ', ' order by p.oid::regprocedure::text)
      into v_nomi
      from pg_proc p
      join pg_namespace n on n.oid = p.pronamespace
     where n.nspname = 'public'
       and not exists (select 1 from pg_depend d where d.objid = p.oid and d.deptype = 'e')
       and has_function_privilege('anon', p.oid, 'EXECUTE')
       and p.oid is distinct from to_regprocedure('public.assistant_add_expense(text,text,numeric,text,text,date)');
    if v_nomi is not null then
        raise exception 'funzioni di public ancora eseguibili da anon: %', v_nomi;
    end if;
end;
$$;

commit;

-- Atteso: anon t solo su assistant_add_expense, se esiste; altrimenti anon f su ogni riga.
select p.oid::regprocedure as funzione,
       has_function_privilege('anon', p.oid, 'EXECUTE') as anon,
       has_function_privilege('authenticated', p.oid, 'EXECUTE') as authenticated
  from pg_proc p
  join pg_namespace n on n.oid = p.pronamespace
 where n.nspname = 'public'
   and not exists (select 1 from pg_depend d where d.objid = p.oid and d.deptype = 'e')
 order by p.oid::regprocedure::text;
