-- =====================================================================================
-- Eton — anon esegue una sola funzione: assistant_add_expense.
-- Idempotente e rieseguibile.
--
-- Una funzione creata senza ACL esplicito è eseguibile da PUBLIC, quindi anche da anon (il
-- ruolo della chiave pubblica del progetto, quella dentro il JavaScript). Le migration
-- precedenti non l'hanno mai revocato: oggi anon esegue 16 funzioni dello schema public,
-- assistant_add_expense (voluta) più 15 che nessuno ha mai revocato. Questa migration porta
-- l'elenco a una sola e lo dichiara funzione per funzione; in fondo una guardia annulla tutto se
-- in public esiste ancora una funzione eseguibile da anon diversa da quella (in produzione
-- potrebbero esisterne che il repository non conosce).
-- In più: assistant_add_expense valida descrizione e categoria prima dell'inserimento (l'errore
-- di un vincolo di expenses riporterebbe la riga rifiutata a chi chiama), e
-- expense_categories_tetto() non risponde più a chi non è membro dello spazio.
--
-- Dipende da: 20260811000000_initial_schema.sql (is_space_member, is_space_owner_of,
-- is_space_owner, space_is_personal, shares_space_with, handle_new_user), le migration che hanno
-- creato le funzioni handle_* e campi_entro_dimensione (note, collezioni, recensioni, spese,
-- ricorrenti, budget, limiti_campi), 20261207000000_inviti_sicuri.sql (create_space, join_space,
-- invite_code_of, rotate_invite_code, delete_my_account, generate_invite_code,
-- handle_space_member_delete), 20261214000000_accesso_assistente.sql (assistant_add_expense),
-- 20261215000000_categorie_personali.sql (expense_categories_tetto, rename_expense_category),
-- 20261216100000_fondi.sql (check_expense_fund).
-- =====================================================================================

-- ---------- assistant_add_expense: validazione dei testi ----------
-- Identica a 20261214000000_accesso_assistente.sql (stessa firma) tranne il passo 4b e il
-- commento del passo 7.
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

-- ---------- expense_categories_tetto: un non membro non riceve il messaggio del tetto ----------
-- Il trigger scatta PRIMA della with check della policy di insert: senza questa uscita un
-- autenticato non membro che inserisce con lo space_id di uno spazio altrui prendeva il lock
-- della riga dello spazio e, se lo spazio aveva già 50 categorie, riceveva il messaggio del tetto
-- invece dell'errore RLS (e così sapeva che lo spazio esiste ed è pieno). Il trigger esistente
-- punta già a questa funzione e non si ricrea.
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

-- =====================================================================================
-- Privilegi, funzione per funzione. service_role non riceve grant (l'aveva solo tramite PUBLIC
-- sulle 15 non revocate, bypassa la RLS e l'app non lo usa), tranne campi_entro_dimensione: sta
-- dentro il vincolo collections_campo_dimensione e Postgres controlla EXECUTE anche lì, senza la
-- chiave amministrativa non potrebbe più scrivere su collections (permission denied).
-- =====================================================================================

-- Finora aperte ad anon, valutate col ruolo di chi interroga: authenticated sì, anon e PUBLIC no
-- (le policy RLS e il vincolo collections_campo_dimensione per campi_entro_dimensione: Postgres
-- controlla EXECUTE anche lì).
revoke all on function public.is_space_member(uuid) from public, anon;
grant execute on function public.is_space_member(uuid) to authenticated;
revoke all on function public.is_space_owner_of(uuid, uuid) from public, anon;
grant execute on function public.is_space_owner_of(uuid, uuid) to authenticated;
revoke all on function public.is_space_owner(uuid) from public, anon;
grant execute on function public.is_space_owner(uuid) to authenticated;
revoke all on function public.space_is_personal(uuid) from public, anon;
grant execute on function public.space_is_personal(uuid) to authenticated;
revoke all on function public.shares_space_with(uuid) from public, anon;
grant execute on function public.shares_space_with(uuid) to authenticated;
revoke all on function public.campi_entro_dimensione(jsonb) from public, anon;
grant execute on function public.campi_entro_dimensione(jsonb) to authenticated;
grant execute on function public.campi_entro_dimensione(jsonb) to service_role;

-- Già a posto: si ribadiscono perché la produzione potrebbe divergere. Authenticated sì, anon e
-- PUBLIC no.
revoke all on function public.create_space(text) from public, anon;
grant execute on function public.create_space(text) to authenticated;
revoke all on function public.join_space(text) from public, anon;
grant execute on function public.join_space(text) to authenticated;
revoke all on function public.invite_code_of(uuid) from public, anon;
grant execute on function public.invite_code_of(uuid) to authenticated;
revoke all on function public.rotate_invite_code(uuid) from public, anon;
grant execute on function public.rotate_invite_code(uuid) to authenticated;
revoke all on function public.delete_my_account() from public, anon;
grant execute on function public.delete_my_account() to authenticated;
revoke all on function public.item_is_blind(uuid) from public, anon;
grant execute on function public.item_is_blind(uuid) to authenticated;
revoke all on function public.has_reviewed(uuid) from public, anon;
grant execute on function public.has_reviewed(uuid) to authenticated;
revoke all on function public.review_counts(uuid) from public, anon;
grant execute on function public.review_counts(uuid) to authenticated;
revoke all on function public.rename_expense_category(uuid, text) from public, anon;
grant execute on function public.rename_expense_category(uuid, text) to authenticated;

-- Funzioni trigger e d'appoggio: nessuno. Il trigger le esegue senza controllare EXECUTE (lo
-- provano già expense_categories_tetto e check_expense_fund, revocate ad authenticated e verdi
-- nelle loro verifiche) e nessun client ha motivo di chiamarle.
revoke all on function public.handle_new_user() from public, anon, authenticated;
revoke all on function public.handle_note_update() from public, anon, authenticated;
revoke all on function public.handle_collection_update() from public, anon, authenticated;
revoke all on function public.handle_collection_item_update() from public, anon, authenticated;
revoke all on function public.handle_review_update() from public, anon, authenticated;
revoke all on function public.handle_expense_update() from public, anon, authenticated;
revoke all on function public.handle_recurring_expense_update() from public, anon, authenticated;
revoke all on function public.handle_expense_insert() from public, anon, authenticated;
revoke all on function public.handle_category_budget_update() from public, anon, authenticated;
revoke all on function public.handle_space_member_delete() from public, anon, authenticated;
revoke all on function public.expense_categories_tetto() from public, anon, authenticated;
revoke all on function public.check_expense_fund() from public, anon, authenticated;
revoke all on function public.generate_invite_code() from public, anon, authenticated;

-- L'unica eccezione, come in 20261214000000_accesso_assistente.sql: solo anon la esegue. Va
-- dopo il create or replace qui sopra.
revoke all on function public.assistant_add_expense(text, text, numeric, text, text, date)
    from public, anon, authenticated;
grant execute on function public.assistant_add_expense(text, text, numeric, text, text, date)
    to anon;

-- ---------- le funzioni future nascono chiuse ----------
-- Una funzione creata senza ACL esplicito nasce eseguibile da PUBLIC, per il default globale di
-- Postgres. Il default per schema di postgres in public, sul locale, è già solo {postgres=X}.
-- Le due istruzioni valgono per le funzioni che crea il ruolo postgres (quello delle migration e
-- dello SQL Editor), non per quelle interne di Supabase (di supabase_admin e degli altri ruoli di
-- servizio). Da qui in poi ogni funzione che l'app chiama vuole un grant execute ... to
-- authenticated esplicito nella sua migration.
alter default privileges for role postgres revoke execute on functions from public;
alter default privileges for role postgres in schema public revoke execute on functions from anon, authenticated;

-- ---------- la guardia finale ----------
-- Se dopo le revoche una funzione di public che non appartiene a un'estensione è ancora
-- eseguibile da anon, e non è assistant_add_expense, la migration si annulla per intero. Serve
-- in produzione, dove potrebbero esistere funzioni che il repository non conosce.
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
       and p.oid <> 'public.assistant_add_expense(text,text,numeric,text,text,date)'::regprocedure;
    if v_nomi is not null then
        raise exception 'funzioni di public ancora eseguibili da anon: %', v_nomi;
    end if;
end;
$$;
