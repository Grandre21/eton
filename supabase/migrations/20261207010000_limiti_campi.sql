-- =====================================================================================
-- Eton — un tetto su tutto ciò che una persona scrive nel database (S4), e un massimo di 50
-- spazi creati per persona.
-- Idempotente e rieseguibile.
-- Dipende da: 20260811000000_initial_schema.sql (spaces, profiles), 20260812120000_collections.sql
-- (collections, collection_items), 20260824000000_spese.sql (expenses), 20260922000000_ricorrenti.sql
-- (recurring_expenses), 20261024000000_budget.sql (category_budgets) e da
-- 20261207000000_inviti_sicuri.sql (create_space con space_invites).
-- =====================================================================================

-- ---------- 1. Perché i vecchi tetti non bastano ----------
-- I check come «length(btrim(name)) between 1 and 60» limitano solo il testo SENZA gli spazi in
-- testa e in coda: 'a' || repeat(' ', 1000000) passa. Qui sotto ogni colonna di testo scrivibile
-- dall'utente riceve un tetto sulla lunghezza vera, e le due colonne jsonb un tetto in byte:
-- chiunque abbia un account Google entra, e un solo account non deve poter riempire il database
-- del piano gratuito. I nomi dei vincoli sono letti dal client (Services/LimitiCampi.cs) per
-- tradurre l'errore in una frase: non rinominarli senza cambiare anche quello.

-- ---------- 2. Testi: nomi, descrizioni, categorie ----------
alter table public.spaces drop constraint if exists spaces_name_lunghezza;
alter table public.spaces add constraint spaces_name_lunghezza
    check (length(name) <= 60);

alter table public.collections drop constraint if exists collections_name_lunghezza;
alter table public.collections add constraint collections_name_lunghezza
    check (length(name) <= 100);

alter table public.collection_items drop constraint if exists collection_items_name_lunghezza;
alter table public.collection_items add constraint collection_items_name_lunghezza
    check (length(name) <= 200);

alter table public.expenses drop constraint if exists expenses_description_lunghezza;
alter table public.expenses add constraint expenses_description_lunghezza
    check (length(description) <= 200);

alter table public.expenses drop constraint if exists expenses_category_lunghezza;
alter table public.expenses add constraint expenses_category_lunghezza
    check (length(category) <= 40);

alter table public.recurring_expenses drop constraint if exists recurring_expenses_description_lunghezza;
alter table public.recurring_expenses add constraint recurring_expenses_description_lunghezza
    check (length(description) <= 200);

alter table public.recurring_expenses drop constraint if exists recurring_expenses_category_lunghezza;
alter table public.recurring_expenses add constraint recurring_expenses_category_lunghezza
    check (length(category) <= 40);

alter table public.category_budgets drop constraint if exists category_budgets_category_lunghezza;
alter table public.category_budgets add constraint category_budgets_category_lunghezza
    check (length(category) <= 40);

-- ---------- 3. collection_items.data: tetto in byte ----------
-- Un elemento ha al più 40 campi; un testo libero è al più 500 caratteri, un url 2000
-- (Shared/CampoInput.razor), quindi l'uso onesto sta sotto ~90 KB anche con caratteri da 4 byte.
-- In più data conserva i valori dei campi tolti dalla collezione (Pages/ItemEdit.razor): per
-- questo il margine è largo. Stesso ordine di grandezza di notes.body (100000 caratteri).
alter table public.collection_items drop constraint if exists collection_items_data_dimensione;
alter table public.collection_items add constraint collection_items_data_dimensione
    check (octet_length(data::text) <= 200000);

-- ---------- 4. collections.fields: tetto in byte per ogni campo ----------
-- Etichetta ≤ 60, chiave ≤ 40, ≤ 40 opzioni da ≤ 60 caratteri (Services/SchemaCampi.cs,
-- Pages/CollectionEdit.razor): ~10 KB nel caso peggiore con caratteri da 4 byte, quindi 16000
-- byte per elemento. Il CASE come in collections_fields_shape: un fields che non è un array non
-- deve dare un errore di runtime ma una violazione di vincolo leggibile.
-- ATTENZIONE: non revocare EXECUTE di questa funzione ad authenticated né a public. Il CHECK si
-- valuta coi privilegi di chi scrive: senza EXECUTE ogni insert e update di collections fallirebbe.
-- La funzione va creata prima del vincolo che la usa.
-- Questa funzione non si modifica mai; se cambia, funzione e vincolo nuovi con un nome nuovo.
create or replace function public.campi_entro_dimensione(p_fields jsonb)
returns boolean language sql immutable
set search_path = pg_catalog as $$
    select coalesce(bool_and(octet_length(e::text) <= 16000), true)
      from jsonb_array_elements(case when jsonb_typeof(p_fields) = 'array' then p_fields else '[]'::jsonb end) as e;
$$;

alter table public.collections drop constraint if exists collections_campo_dimensione;
alter table public.collections add constraint collections_campo_dimensione
    check (public.campi_entro_dimensione(fields));

-- ---------- 5. create_space: al massimo 50 spazi propri ----------
-- Come in inviti_sicuri, con in più il tetto. Gli spazi condivisi di cui si è solo membri non
-- contano: conta quanti ne ha creati (e ne possiede) la persona.
create or replace function public.create_space(p_name text)
returns uuid language plpgsql security definer
set search_path = public as $$
declare v_space uuid;
begin
    if auth.uid() is null then
        raise exception 'non autenticato';
    end if;

    -- Due create_space in parallelo della stessa persona leggerebbero lo stesso conteggio: il lock
    -- sulla riga del profilo le mette in fila.
    perform 1 from profiles where id = auth.uid() for update;
    if (select count(*) from spaces where owner_id = auth.uid() and not is_personal) >= 50 then
        raise exception 'Puoi avere al massimo 50 spazi tuoi: per crearne un altro eliminane uno che non usi più.';
    end if;

    insert into spaces (name, owner_id, is_personal)
    values (btrim(p_name), auth.uid(), false)
    returning id into v_space;

    insert into space_invites (space_id, code)
    values (v_space, generate_invite_code());

    insert into space_members (space_id, user_id)
    values (v_space, auth.uid());

    return v_space;
end;
$$;

revoke all on function public.create_space(text) from public, anon;
grant execute on function public.create_space(text) to authenticated;
