-- Database: postgres del progetto Supabase di produzione · Dove: SQL Editor di Supabase (sito web)
--
-- Cosa fa: aggiunge le categorie di spesa personali. Crea la tabella delle categorie che ogni
-- spazio aggiunge a quelle fisse dell'app, la funzione che le rinomina portando con sé spese,
-- spese ricorrenti e budget che le usano, e il tetto di 50 categorie per spazio. Aggiorna anche
-- il controllo dei budget perché la rinomina possa cambiare la categoria di un budget.
--
-- È la copia, identica, della migration 20261215000000_categorie_personali.sql.
-- Si incolla per intero nel SQL Editor e si lancia con Run. È rieseguibile: lanciarlo due volte
-- non cambia niente la seconda volta. Sta dentro begin/commit, quindi se una riga fallisce non
-- resta metà schema.
--
-- Va lanciato PRIMA di pubblicare la versione dell'app che usa le categorie personali.
-- L'app già pubblicata non legge la tabella nuova, quindi lanciarlo prima non rompe niente.

begin;

-- =====================================================================================
-- Eton — categorie di spesa personali: l'elenco delle categorie che uno spazio aggiunge a
-- quelle fisse del client, e la rinomina che porta con sé spese, ricorrenti e budget.
-- Idempotente e rieseguibile, additiva: il client già pubblicato non legge la nuova tabella.
--
-- Dipende da 20260811000000_initial_schema.sql, da cui riusa senza modificarle
-- is_space_member() e is_space_owner(): la visibilità segue l'appartenenza allo spazio.
-- Dipende da 20261024000000_budget.sql per category_budgets e per il suo trigger
-- handle_category_budget_update(), che qui si ridefinisce, e da 20261207010000_limiti_campi.sql
-- per i tetti di lunghezza (40 caratteri come expenses_category_lunghezza).
-- Le spese, le ricorrenti e i budget continuano a salvare la categoria come testo.
-- =====================================================================================

-- ---------- expense_categories ----------
create table if not exists public.expense_categories (
    -- L'id lo genera il client, per poter ritentare un inserimento dopo un errore di rete.
    id           uuid primary key default gen_random_uuid(),
    space_id     uuid not null references public.spaces (id) on delete cascade,

    -- L'autore serve a distinguere chi può togliere o rinominare la categoria.
    created_by   uuid not null default auth.uid()
                    references auth.users (id) on delete cascade,
    name         text not null,
    created_at   timestamptz not null default now(),

    -- I nomi dei vincoli sono letti dal client per tradurre l'errore (come in limiti_campi).
    constraint expense_categories_name_lunghezza check (length(name) between 1 and 40),
    -- Niente spazi in testa o in coda (il client salva la categoria con Trim()), niente virgole
    -- (il filtro della tabella spese separa le categorie con la virgola), niente caratteri di controllo.
    constraint expense_categories_name_forma
        check (name = btrim(name) and position(',' in name) = 0 and name !~ '[[:cntrl:]]')
);

-- Il nome di una personale non può essere quello di una fissa, altrimenti rinominandola un membro
-- cambierebbe la categoria delle spese altrui. La lista duplica CategorieSpesa.Elenco ed Entrate, e
-- un test (Eton.Tests) controlla che restino uguali; il vincolo vale anche per la rinomina, che passa dall'update.
alter table public.expense_categories drop constraint if exists expense_categories_name_non_fissa;
alter table public.expense_categories add constraint expense_categories_name_non_fissa
    check (lower(name) not in ('spesa', 'casa', 'trasporti', 'ristoranti', 'salute', 'svago', 'abbigliamento',
                               'istruzione', 'regali', 'altro', 'stipendio', 'rimborso', 'regalo', 'vendita'));

-- Due categorie che differiscono solo per le maiuscole nello stesso spazio non si possono avere.
-- Non parziale e con space_id in testa: serve anche la lettura per spazio e il conteggio del tetto.
create unique index if not exists expense_categories_nome_uq
    on public.expense_categories (space_id, lower(name));

-- ---------- tetto: al più 50 categorie per spazio ----------
-- Security definer perché il lock sulla riga dello spazio non spetta a chi inserisce. Il lock mette
-- in fila due inserimenti paralleli che leggerebbero lo stesso conteggio (come create_space).
create or replace function public.expense_categories_tetto()
returns trigger language plpgsql security definer
set search_path = public as $$
declare
    c_massimo constant int := 50;
begin
    perform 1 from spaces where id = new.space_id for update;
    if (select count(*) from expense_categories where space_id = new.space_id) >= c_massimo then
        raise exception 'Puoi avere al massimo % categorie in uno spazio: per aggiungerne un''altra togline una che non usi più.', c_massimo;
    end if;
    return new;
end;
$$;

-- Una funzione trigger non serve a nessuno da chiamare: l'EXECUTE si controlla solo alla create trigger.
revoke all on function public.expense_categories_tetto() from public, anon, authenticated;

drop trigger if exists expense_categories_before_insert on public.expense_categories;
create trigger expense_categories_before_insert
    before insert on public.expense_categories
    for each row execute function public.expense_categories_tetto();

-- =====================================================================================
-- RLS
-- =====================================================================================
alter table public.expense_categories enable row level security;

-- Tutti i membri leggono le categorie dello spazio, come i budget.
drop policy if exists expense_categories_select on public.expense_categories;
create policy expense_categories_select on public.expense_categories
    for select using (public.is_space_member(space_id));

-- Un membro può creare solo categorie intestate a se stesso.
drop policy if exists expense_categories_insert on public.expense_categories;
create policy expense_categories_insert on public.expense_categories
    for insert with check (public.is_space_member(space_id) and created_by = auth.uid());

-- Autore e proprietario possono toglierla. Nessuna policy di update: il nome cambia solo da
-- rename_expense_category(), così la rinomina porta sempre con sé spese e budget.
drop policy if exists expense_categories_delete on public.expense_categories;
create policy expense_categories_delete on public.expense_categories
    for delete using (public.is_space_member(space_id)
                      and (created_by = auth.uid() or public.is_space_owner(space_id)));

-- =====================================================================================
-- Privilegi: la RLS filtra, non concede; senza GRANT la query fallisce prima delle policy.
-- =====================================================================================
revoke all on public.expense_categories from anon, authenticated;
grant select, delete on public.expense_categories to authenticated;
-- Nessun grant di update: né sul nome né su space_id/created_by.
grant insert (id, space_id, created_by, name) on public.expense_categories to authenticated;
grant all on public.expense_categories to service_role;

-- ---------- il trigger dei budget lascia passare la rinomina ----------
-- Identica a 20261024000000_budget.sql tranne la riga della categoria. Il trigger esistente punta
-- già a questa funzione e non va ricreato. Non SECURITY DEFINER, come l'originale.
create or replace function public.handle_category_budget_update()
returns trigger language plpgsql
set search_path = public as $$
begin
    new.version    := old.version + 1;
    new.updated_at := now();

    -- Ultima riga di difesa: identità e periodo iniziale si decidono solo alla creazione.
    new.created_by := old.created_by;
    new.space_id   := old.space_id;
    new.created_at := old.created_at;
    -- La categoria la cambia solo rename_expense_category (security definer, gira come proprietario
    -- della tabella); dal client resta bloccata dal privilegio di colonna e, per ultima, da qui.
    if current_user in ('authenticated', 'anon') then
        new.category := old.category;
    end if;
    new.starts_on  := old.starts_on;

    return new;
end;
$$;

-- ---------- rinomina ----------
-- Cambia il nome e lo porta, nello stesso spazio, su spese, ricorrenti e budget: tutto o niente.
-- Le entrate (kind = 'income') non si toccano: le categorie personali sono solo di spesa.
create or replace function public.rename_expense_category(p_id uuid, p_name text)
returns void language plpgsql security definer
set search_path = public as $$
declare
    v_space   uuid;
    v_vecchio text;
    v_nuovo   text;
begin
    if auth.uid() is null then
        raise exception 'non autenticato';
    end if;

    select space_id, name into v_space, v_vecchio
      from expense_categories
     where id = p_id
       and is_space_member(space_id)
       and (created_by = auth.uid() or is_space_owner(space_id))
       for update;
    -- Stesso messaggio se non esiste o non spetta: non si rivela se l'id esiste.
    if not found then
        raise exception 'Categoria non trovata, o non puoi rinominarla: può farlo chi l''ha creata o chi possiede lo spazio.';
    end if;

    v_nuovo := btrim(p_name);
    if v_nuovo = v_vecchio then
        return;
    end if;

    -- Rinominando le due categorie i due budget si unirebbero: il vincolo category_budgets_no_overlap
    -- darebbe un errore tecnico, qui si dice la ragione.
    if exists (select 1 from category_budgets where space_id = v_space and category = v_nuovo) then
        raise exception 'C''è già un budget sulla categoria «%»: rinominando le due categorie si unirebbero. Scegli un altro nome.', v_nuovo;
    end if;

    -- I vincoli e l'indice unico della tabella valgono anche qui: se falliscono si annulla tutto.
    update expense_categories set name = v_nuovo where id = p_id;

    update expenses set category = v_nuovo
     where space_id = v_space and category = v_vecchio and kind = 'expense';
    update recurring_expenses set category = v_nuovo
     where space_id = v_space and category = v_vecchio and kind = 'expense';
    update category_budgets set category = v_nuovo
     where space_id = v_space and category = v_vecchio;
end;
$$;

revoke all on function public.rename_expense_category(uuid, text) from public, anon;
grant execute on function public.rename_expense_category(uuid, text) to authenticated;

commit;
