-- database: produzione (Supabase), da incollare nel SQL Editor di Supabase; da lanciare dopo 2026-12-21_elimina-carte e PRIMA di pubblicare l'app nuova
-- copia di supabase/migrations/20261221200000_budget_con_carta.sql del 2026-12-21
-- =====================================================================================
-- Eton — carta sul budget: un budget per categoria può dire da quale carta si paga. Il budget resta
-- quello di sempre (categoria, importo, periodo); la carta è un'informazione in più, facoltativa: è
-- quella che l'app propone in «Pagata con» quando si segna una spesa della categoria, e che nomina nella
-- scheda del budget.
-- Idempotente e rieseguibile, additiva. Nessuna riga di dati inserita o riscritta: ogni budget
-- esistente resta senza carta.
--
-- Dipende da 20261120000000_budget_periodo.sql per category_budgets (e la sua colonna description, che
-- segna la versione della tabella su cui questo script si appoggia), da 20261219000000_sezioni_carte.sql
-- per cards.kind e per check_expense_card() nella versione che rifiuta anche le sezioni, da
-- 20261221100000_elimina_carte.sql per cards.deleted_at (solo per l'ordine di lancio: non ne usa
-- nulla) e da 20261217000000_revoca_anon.sql per la regola che nessuna funzione di public è
-- eseguibile da anon (con l'eccezione dell'assistente).
-- Va eseguito dopo 2026-12-21_elimina-carte (20261221100000_elimina_carte.sql): è l'ordine di lancio,
-- e il controllo dei prerequisiti lo fa rispettare.
--
-- Ordine di pubblicazione: il client già pubblicato non nomina category_budgets.card_id. L'app nuova
-- invece lo scrive, quindi questo script va lanciato PRIMA di pubblicarla.
-- =====================================================================================

-- ---------- prerequisiti ----------
-- Con le migration di Supabase l'ordine è garantito dal nome del file; con lo script incollato a mano
-- no. Il trigger sotto esegue check_expense_card, che legge cards.kind, e plpgsql lega i nomi solo a
-- runtime: senza questo controllo lo script passerebbe anche senza quello delle sezioni, e poi ogni
-- budget con una carta fallirebbe.
do $$
begin
    if not exists (
        select 1 from information_schema.columns
         where table_schema = 'public' and table_name = 'category_budgets' and column_name = 'description'
    ) then
        raise exception 'Manca lo script del periodo dei budget (2026-11-20_budget-periodo): lancialo prima di questo.';
    end if;

    if not exists (
        select 1 from information_schema.columns
         where table_schema = 'public' and table_name = 'cards' and column_name = 'kind'
    ) then
        raise exception 'Manca lo script delle sezioni delle carte (2026-12-19_sezioni-carte): lancialo prima di questo.';
    end if;

    if not exists (
        select 1 from information_schema.columns
         where table_schema = 'public' and table_name = 'cards' and column_name = 'deleted_at'
    ) then
        raise exception 'Manca lo script dell''eliminazione delle carte (2026-12-21_elimina-carte): lancialo prima di questo.';
    end if;

    if to_regprocedure('public.check_expense_card()') is null then
        raise exception 'Manca la funzione public.check_expense_card() (2026-12-18_carte e 2026-12-19_sezioni-carte): lancia prima quegli script.';
    end if;
end;
$$;

-- ---------- category_budgets.card_id ----------
-- on delete set null: se una carta viene cancellata il budget resta, senza carta. delete_card, quando
-- la carta ha movimenti, non la cancella ma la nasconde (cards.deleted_at): in quel caso il collegamento
-- resta, e l'app mostra il budget con una carta non più disponibile. Quando delete_card la cancella
-- davvero, questa FK mette card_id a null. Senza references nella colonna: la FK si ricrea sotto, così
-- il database dove una versione precedente è già stata applicata si corregge.
alter table public.category_budgets add column if not exists card_id uuid;
alter table public.category_budgets drop constraint if exists category_budgets_card_id_fkey;
alter table public.category_budgets
    add constraint category_budgets_card_id_fkey
    foreign key (card_id) references public.cards (id) on delete set null;

-- Serve al controllo della FK e alla lettura dei budget di una carta.
create index if not exists category_budgets_card_idx on public.category_budgets (card_id) where card_id is not null;

-- ---------- la carta del budget è valida ----------
-- La regola «su quale carta può stare una spesa» è una sola: quella di check_expense_card, nella
-- versione di 20261219000000_sezioni_carte.sql (stesso spazio, non archiviata, senza fondo, di
-- pagamento). Il trigger la esegue anche sul budget: legge solo new.card_id, old.card_id,
-- new.space_id e tg_op, che category_budgets ha. Scatta solo quando il collegamento nasce o cambia:
-- un budget con una carta poi archiviata si salva ancora (importo, chiusura, descrizione) e il
-- collegamento resta.
drop trigger if exists category_budgets_carta_valida on public.category_budgets;
create trigger category_budgets_carta_valida
    before insert or update of card_id on public.category_budgets
    for each row execute function public.check_expense_card();

-- ---------- privilegi ----------
-- Aggiuntivi: i grant di 20261024000000_budget.sql e di 20261120000000_budget_periodo.sql restano. La
-- carta di un budget si cambia e si toglie: chi ha sbagliato la corregge. Nessun altro grant.
grant insert (card_id) on public.category_budgets to authenticated;
grant update (card_id) on public.category_budgets to authenticated;

-- ---------- verifica ----------
-- Se dopo la migration una funzione di public che non appartiene a un'estensione è eseguibile da
-- anon (assistant_add_expense esclusa), o anon ha un privilegio sulla colonna nuova, o un client può
-- chiamare la funzione trigger, o authenticated non può scrivere la colonna nuova, la migration si
-- annulla per intero: sono le condizioni del 17 dicembre.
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
       -- to_regprocedure e non ::regprocedure: dove l'assistente non è installato (produzione) la funzione non esiste, e il cast fallirebbe.
       and p.oid is distinct from to_regprocedure('public.assistant_add_expense(text,text,numeric,text,text,date)');
    if v_nomi is not null then
        raise exception 'funzioni di public ancora eseguibili da anon: %', v_nomi;
    end if;

    if has_column_privilege('anon', 'public.category_budgets', 'card_id', 'SELECT,INSERT,UPDATE') then
        raise exception 'anon ha un privilegio su public.category_budgets.card_id';
    end if;

    if has_function_privilege('authenticated', 'public.check_expense_card()', 'EXECUTE') then
        raise exception 'funzione eseguibile da authenticated: public.check_expense_card()';
    end if;

    if not has_column_privilege('authenticated', 'public.category_budgets', 'card_id', 'INSERT')
       or not has_column_privilege('authenticated', 'public.category_budgets', 'card_id', 'UPDATE') then
        raise exception 'authenticated non può scrivere public.category_budgets.card_id';
    end if;
end;
$$;
