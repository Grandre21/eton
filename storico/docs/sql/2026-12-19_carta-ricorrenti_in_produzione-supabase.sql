-- database: produzione (Supabase), da incollare nel SQL Editor di Supabase; da lanciare dopo 2026-12-19_passaggi-ricorrenti
-- copia di supabase/migrations/20261219200000_carta_ricorrenti.sql del 2026-12-19
-- =====================================================================================
-- Eton — carta sulle spese ricorrenti: una spesa ricorrente può dire da quale carta esce, e le
-- occorrenze che il client materializza in expenses ricevono quella carta dal database, come già
-- ricevono kind da expenses_before_insert. Se la carta della ricorrente, nel momento in cui
-- l'occorrenza nasce, non è più usabile (archiviata, collegata a un fondo, diventata una sezione,
-- di un altro spazio),
-- l'occorrenza nasce lo stesso senza carta: nessuna spesa si perde.
-- Idempotente e rieseguibile, additiva. Nessuna riga di dati inserita o riscritta.
--
-- Dipende da 20261218000000_carte.sql per cards e expenses.card_id (e per expenses_carta_valida,
-- che controlla la carta dell'occorrenza), da 20261219000000_sezioni_carte.sql per
-- check_expense_card() nella versione che rifiuta anche le sezioni, da 20261020000000_rate_entrate.sql per
-- handle_expense_insert() e recurring_expenses.kind, da 20261216100000_fondi.sql per
-- recurring_expenses.is_fund, e da 20261217000000_revoca_anon.sql per la regola che nessuna
-- funzione di public è eseguibile da anon (con l'eccezione dell'assistente).
-- Va eseguito dopo 20261219100000_passaggi_ricorrenti.sql: non ne usa nulla, ma è l'ordine di lancio
-- deciso per gli script del 2026-12-19, e il controllo dei prerequisiti lo fa rispettare.
--
-- Ordine di pubblicazione: il client già pubblicato non manda card_id per le occorrenze, e il
-- trigger copia la carta anche per lui. Il client nuovo invece scrive recurring_expenses.card_id,
-- quindi questo script va lanciato PRIMA di pubblicare l'app nuova.
-- =====================================================================================

-- ---------- prerequisiti ----------
-- Con le migration di Supabase l'ordine è garantito dal nome del file; con lo script incollato a mano
-- no. handle_expense_card_from_recurring legge cards.kind e plpgsql lega i nomi solo a runtime: senza
-- questo controllo lo script passerebbe anche senza quello delle sezioni, e poi ogni occorrenza
-- ricorrente fallirebbe. Il secondo controllo fa rispettare l'ordine di lancio dopo i passaggi
-- ricorrenti (vedi l'intestazione).
do $$
begin
    if not exists (
        select 1 from information_schema.columns
         where table_schema = 'public' and table_name = 'cards' and column_name = 'kind'
    ) then
        raise exception 'Manca lo script delle sezioni delle carte (2026-12-19_sezioni-carte): lancialo prima di questo.';
    end if;

    if to_regclass('public.card_transfer_rules') is null then
        raise exception 'Manca lo script dei passaggi ricorrenti fra carte (2026-12-19_passaggi-ricorrenti): lancialo prima di questo.';
    end if;
end;
$$;

-- ---------- recurring_expenses.card_id ----------
-- on delete set null: se una carta sparisce la ricorrente resta, senza carta. Senza references qui: la
-- FK si ricrea sotto, così il database dove una versione precedente è già stata applicata si corregge.
alter table public.recurring_expenses add column if not exists card_id uuid;
alter table public.recurring_expenses drop constraint if exists recurring_expenses_card_id_fkey;
alter table public.recurring_expenses
    add constraint recurring_expenses_card_id_fkey
    foreign key (card_id) references public.cards (id) on delete set null;

-- Serve al controllo della FK e alla lettura delle ricorrenti di una carta.
create index if not exists recurring_expenses_card_idx on public.recurring_expenses (card_id) where card_id is not null;

-- Una ricorrente-fondo non esce da una carta (la converte un lavoro successivo), e un'entrata non si
-- paga con una carta.
alter table public.recurring_expenses drop constraint if exists recurring_expenses_carta_solo_spese;
alter table public.recurring_expenses
    add constraint recurring_expenses_carta_solo_spese
    check (card_id is null or (kind = 'expense' and not is_fund));

-- ---------- la carta della ricorrente è valida ----------
-- La regola «su quale carta può stare una spesa» è una sola: quella di check_expense_card, nella
-- versione di 20261219000000_sezioni_carte.sql (stesso spazio, non archiviata, senza fondo, di
-- pagamento). Il trigger la esegue anche sulla ricorrente: legge solo new.card_id, old.card_id,
-- new.space_id e tg_op, che recurring_expenses ha, e l'occorrenza copia poi la stessa carta. Scatta
-- solo quando il collegamento nasce o cambia: una ricorrente con una carta poi archiviata si salva
-- ancora (importo, descrizione) e il collegamento resta.
drop trigger if exists recurring_expenses_carta_valida on public.recurring_expenses;
create trigger recurring_expenses_carta_valida
    before insert or update of card_id on public.recurring_expenses
    for each row execute function public.check_expense_card();

-- Dove una versione precedente di questa migration era già applicata, la funzione dedicata non serve più.
drop function if exists public.check_recurring_card();

-- La carta di una ricorrente si cambia: chi ha sbagliato la corregge.
grant insert (card_id) on public.recurring_expenses to authenticated;
grant update (card_id) on public.recurring_expenses to authenticated;

-- ---------- la carta dell'occorrenza ----------
-- Il client non manda card_id per le occorrenze: la carta della ricorrente la copia il database, come
-- handle_expense_insert copia kind. Si copia la carta solo se check_expense_card la accetterebbe
-- (stesso spazio dell'occorrenza, non archiviata, senza fondo, di pagamento): altrimenti card_id
-- resta null e l'occorrenza nasce lo stesso, invece di fallire sul controllo di expenses_carta_valida
-- (per esempio con una carta archiviata, o diventata una sezione dopo il collegamento).
-- Non è SECURITY DEFINER, come handle_expense_insert: la SELECT passa dalla RLS di chi inserisce, che
-- è il pagante della regola (la policy di insert su expenses lo pretende).
-- Il nome del trigger conta: i trigger BEFORE della stessa tabella scattano in ordine alfabetico, e
-- expenses_carta_dalla_ricorrente viene prima di expenses_carta_valida. Così la carta copiata è già
-- al suo posto quando il controllo la guarda, e una carta non più usabile non è stata copiata.
create or replace function public.handle_expense_card_from_recurring()
returns trigger language plpgsql
set search_path = public as $$
begin
    if new.recurring_id is not null and new.card_id is null then
        select c.id into new.card_id
          from public.recurring_expenses r
          join public.cards c on c.id = r.card_id
         where r.id = new.recurring_id
           and c.space_id = new.space_id
           and not c.archived
           and c.fund_id is null
           and c.kind = 'pagamento';
    end if;
    return new;
end;
$$;

revoke all on function public.handle_expense_card_from_recurring() from public, anon, authenticated;

drop trigger if exists expenses_carta_dalla_ricorrente on public.expenses;
create trigger expenses_carta_dalla_ricorrente
    before insert on public.expenses
    for each row execute function public.handle_expense_card_from_recurring();

-- ---------- verifica ----------
-- Se dopo la migration una funzione di public che non appartiene a un'estensione è eseguibile da
-- anon (assistant_add_expense esclusa), o un client può chiamare le funzioni trigger nuove, o anon
-- ha un privilegio sulla colonna nuova, la migration si annulla per intero: sono le condizioni del
-- 17 dicembre.
do $$
declare
    v_nomi text;
    v_funzione text;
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

    if has_column_privilege('anon', 'public.recurring_expenses', 'card_id', 'SELECT,INSERT,UPDATE') then
        raise exception 'anon ha un privilegio su public.recurring_expenses.card_id';
    end if;

    foreach v_funzione in array array[
        'public.check_expense_card()',
        'public.handle_expense_card_from_recurring()'
    ] loop
        if has_function_privilege('authenticated', v_funzione, 'EXECUTE') then
            raise exception 'funzione eseguibile da authenticated: %', v_funzione;
        end if;
    end loop;
end;
$$;
