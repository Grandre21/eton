-- database: Supabase di produzione (progetto Eton), da incollare nel SQL Editor del sito di Supabase - copia di supabase/migrations/20261218000000_carte.sql
-- Lanciare PRIMA di pubblicare il client delle carte. Idempotente: provata due volte sul database locale il 2026-12-18, 41 controlli ok; corretta lo stesso giorno perché passi anche senza la funzione dell'assistente, che in produzione non c'è.

-- =====================================================================================
-- Eton — carte: i contenitori dove stanno i soldi (conto, carta, Satispay), con un saldo
-- iniziale e i trasferimenti fra l'una e l'altra; una spesa può dire con quale carta è stata pagata.
-- Idempotente e rieseguibile, additiva: il client già pubblicato non legge né le tabelle né la
-- colonna nuove. Nessuna riga di dati inserita o riscritta.
--
-- Dipende da 20260811000000_initial_schema.sql per is_space_member() e is_space_owner(), da
-- 20260824000000_spese.sql per expenses e i suoi privilegi di colonna, da 20261216100000_fondi.sql
-- per recurring_expenses.is_fund e expenses.fund_id, e da 20261217000000_revoca_anon.sql per la
-- regola che nessuna funzione di public è eseguibile da anon (con l'eccezione dell'assistente).
-- =====================================================================================

-- ---------- cards ----------
-- Di proposito nessun campo per numeri di carta, IBAN o scadenze: Eton tiene il saldo, non i dati
-- che servirebbero a pagare.
create table if not exists public.cards (
    id                  uuid primary key default gen_random_uuid(),
    space_id            uuid not null references public.spaces (id) on delete cascade,

    -- set null e non cascade: una carta di uno spazio condiviso non sparisce con l'account di chi
    -- l'ha creata, che può andarsene mentre gli altri membri la usano.
    created_by          uuid null default auth.uid()
                           references auth.users (id) on delete set null,
    name                text not null,

    -- Il saldo a una data: da lì si sommano entrate, spese e trasferimenti. Può essere negativo.
    opening_balance     numeric(12,2) not null default 0,
    opening_balance_on  date not null default current_date
                           check (opening_balance_on between '2000-01-01' and '2999-12-31'),
    is_primary          boolean not null default false,
    archived            boolean not null default false,

    -- La ricorrente-fondo che alimenta la carta (la ricarica mensile di Satispay): il suo saldo è
    -- quello del fondo, per questo non ha un saldo iniziale proprio.
    fund_id             uuid null references public.recurring_expenses (id) on delete set null,
    version             integer not null default 1,
    created_at          timestamptz not null default now(),
    updated_at          timestamptz not null default now(),

    constraint cards_principale_non_archiviata check (not (is_primary and archived)),
    constraint cards_fondo_senza_saldo_iniziale check (fund_id is null or opening_balance = 0)
);

-- Come in 20261207010000_limiti_campi.sql: length(btrim(name)) between 1 and N non limita gli spazi in coda,
-- quindi forma e lunghezza sono due vincoli. I nomi _lunghezza sono quelli che il client tradurrà in
-- Services/LimitiCampi.cs (lo farà l'unità 21).
alter table public.cards drop constraint if exists cards_name_forma;
alter table public.cards add constraint cards_name_forma check (length(btrim(name)) >= 1);
alter table public.cards drop constraint if exists cards_name_lunghezza;
alter table public.cards add constraint cards_name_lunghezza check (length(name) <= 40);

create index if not exists cards_space_idx on public.cards (space_id);
-- Al più una carta principale per spazio; archiviarla (o toglierle il flag) permette di sceglierne un'altra.
create unique index if not exists cards_principale_uq on public.cards (space_id) where is_primary;
-- Un fondo alimenta al più una carta.
create unique index if not exists cards_fondo_uq on public.cards (fund_id) where fund_id is not null;

-- ---------- versione e data di modifica ----------
-- Non SECURITY DEFINER: come handle_category_budget_update(), il BEFORE scrive NEW senza grant di colonna.
create or replace function public.handle_card_update()
returns trigger language plpgsql
set search_path = public as $$
begin
    new.version    := old.version + 1;
    new.updated_at := now();

    -- Ultima riga di difesa: spazio, data di creazione e saldo iniziale si decidono solo alla creazione.
    -- created_by e fund_id non si rimettono a old: le due FK sono on delete set null e l'azione referenziale
    -- passa da questo trigger, rimetterle a old annullerebbe il set null lasciando un riferimento pendente.
    -- Le protegge già il grant di colonna (update solo su name, is_primary, archived).
    new.space_id           := old.space_id;
    new.created_at         := old.created_at;
    new.opening_balance    := old.opening_balance;
    new.opening_balance_on := old.opening_balance_on;

    -- Archiviare toglie anche la principale, in un passo solo: il vincolo resta vero.
    if new.archived then
        new.is_primary := false;
    end if;

    -- Chi sceglie una carta come principale toglie la vecchia nello stesso UPDATE, prima che la riga nuova entri
    -- nell'indice cards_principale_uq; l'UPDATE interno gira coi privilegi e la RLS di chi scrive (membro,
    -- colonna is_primary concessa) e non ricorre (sulle altre righe new.is_primary è false).
    -- Da provare: verifica-carte.sql, sezione prove.
    if new.is_primary and not old.is_primary then
        update public.cards set is_primary = false
         where space_id = new.space_id and is_primary and id <> new.id;
    end if;

    return new;
end;
$$;

revoke all on function public.handle_card_update() from public, anon, authenticated;

drop trigger if exists cards_before_update on public.cards;
create trigger cards_before_update
    before update on public.cards
    for each row execute function public.handle_card_update();

-- ---------- il fondo collegato è valido ----------
-- Non SECURITY DEFINER, come check_expense_fund: la lettura passa dalla RLS di chi scrive, che è
-- membro dello spazio. Il fondo di una carta si sceglie solo alla creazione (il grant di update non
-- include fund_id): all'INSERT nessuna spesa può già puntare alla carta, quindi non c'è doppio conteggio.
create or replace function public.check_card_fund()
returns trigger language plpgsql
set search_path = public as $$
begin
    if new.fund_id is not null then
        perform 1 from public.recurring_expenses r
         where r.id = new.fund_id and r.space_id = new.space_id and r.is_fund;
        if not found then
            raise exception 'Il fondo scelto non c''è più, o non è più un fondo di questo spazio: scegline un altro.'
                using errcode = '23503';
        end if;
    end if;
    return new;
end;
$$;

revoke all on function public.check_card_fund() from public, anon, authenticated;

drop trigger if exists cards_fondo_valido on public.cards;
create trigger cards_fondo_valido
    before insert on public.cards
    for each row execute function public.check_card_fund();

-- ---------- card_transfers ----------
-- I trasferimenti non sono spese e non contano mai nel mese: spostano soldi fra due contenitori
-- (o li fanno entrare da fuori, con from_card_id null) senza cambiare quanto si è speso.
-- Un trasferimento non si modifica: si annulla cancellandolo, quindi niente version né trigger di update.
create table if not exists public.card_transfers (
    id              uuid primary key default gen_random_uuid(),
    space_id        uuid not null references public.spaces (id) on delete cascade,
    from_card_id    uuid null references public.cards (id) on delete cascade,
    to_card_id      uuid not null references public.cards (id) on delete cascade,
    amount          numeric(12,2) not null check (amount > 0),
    transferred_on  date not null default current_date
                       check (transferred_on between '2000-01-01' and '2999-12-31'),
    note            text null,

    -- Chi l'ha fatto; set null come per cards.created_by.
    created_by      uuid null default auth.uid()
                       references auth.users (id) on delete set null,
    created_at      timestamptz not null default now(),

    constraint card_transfers_carte_diverse check (from_card_id is distinct from to_card_id)
);

alter table public.card_transfers drop constraint if exists card_transfers_note_lunghezza;
alter table public.card_transfers add constraint card_transfers_note_lunghezza check (note is null or length(note) <= 200);

create index if not exists card_transfers_space_idx on public.card_transfers (space_id, transferred_on desc);
create index if not exists card_transfers_to_idx on public.card_transfers (to_card_id);
create index if not exists card_transfers_from_idx on public.card_transfers (from_card_id) where from_card_id is not null;

-- ---------- le carte del trasferimento sono valide ----------
-- Non SECURITY DEFINER: chi scrive è membro dello spazio e vede le sue carte.
create or replace function public.check_card_transfer()
returns trigger language plpgsql
set search_path = public as $$
begin
    perform 1 from public.cards c
     where c.id = new.to_card_id and c.space_id = new.space_id and not c.archived;
    if not found then
        raise exception 'La carta di arrivo non c''è più, è archiviata o non è di questo spazio: scegline un''altra.'
            using errcode = '23503';
    end if;

    if new.from_card_id is not null then
        perform 1 from public.cards c
         where c.id = new.from_card_id and c.space_id = new.space_id and not c.archived;
        if not found then
            raise exception 'La carta di partenza non c''è più, è archiviata o non è di questo spazio: scegline un''altra.'
                using errcode = '23503';
        end if;
    end if;
    return new;
end;
$$;

revoke all on function public.check_card_transfer() from public, anon, authenticated;

drop trigger if exists card_transfers_carte_valide on public.card_transfers;
create trigger card_transfers_carte_valide
    before insert on public.card_transfers
    for each row execute function public.check_card_transfer();

-- ---------- expenses.card_id ----------
-- on delete set null: se una carta sparisce la spesa resta, senza carta. Senza references qui: la FK
-- si ricrea sotto, così il database dove una versione precedente è già stata applicata si corregge.
alter table public.expenses add column if not exists card_id uuid;
alter table public.expenses drop constraint if exists expenses_card_id_fkey;
alter table public.expenses
    add constraint expenses_card_id_fkey
    foreign key (card_id) references public.cards (id) on delete set null;

-- Serve al controllo della FK e alla lettura delle spese di una carta.
create index if not exists expenses_card_idx on public.expenses (card_id) where card_id is not null;

-- O un fondo o una carta, mai entrambi.
alter table public.expenses drop constraint if exists expenses_carta_o_fondo;
alter table public.expenses
    add constraint expenses_carta_o_fondo
    check (card_id is null or fund_id is null);

-- Un'entrata non si paga con una carta. Un'occorrenza di una ricorrente sì: un abbonamento pagato
-- con la carta, o la ricarica del fondo pagata dalla principale.
alter table public.expenses drop constraint if exists expenses_carta_solo_spese;
alter table public.expenses
    add constraint expenses_carta_solo_spese
    check (card_id is null or kind = 'expense');

-- ---------- la carta della spesa è valida ----------
-- Non SECURITY DEFINER, come check_expense_fund. Scatta solo quando il collegamento nasce o cambia:
-- una spesa già pagata con una carta poi archiviata si salva ancora e il collegamento resta.
-- Una carta-fondo si usa col fondo (expenses.fund_id), non con la carta: con la carta la spesa
-- conterebbe due volte, una nella ricarica del fondo e una da sé.
create or replace function public.check_expense_card()
returns trigger language plpgsql
set search_path = public as $$
declare
    v_fondo boolean;
begin
    if new.card_id is not null
       and (tg_op = 'INSERT' or new.card_id is distinct from old.card_id) then
        select (c.fund_id is not null) into v_fondo
          from public.cards c
         where c.id = new.card_id and c.space_id = new.space_id and not c.archived;
        if not found then
            raise exception 'La carta scelta non c''è più, è archiviata o non è di questo spazio: scegline un''altra.'
                using errcode = '23503';
        end if;
        if v_fondo then
            raise exception 'Questa carta è alimentata da un fondo: la spesa si assegna al fondo, non alla carta.'
                using errcode = '23503';
        end if;
    end if;
    return new;
end;
$$;

revoke all on function public.check_expense_card() from public, anon, authenticated;

drop trigger if exists expenses_carta_valida on public.expenses;
create trigger expenses_carta_valida
    before insert or update of card_id on public.expenses
    for each row execute function public.check_expense_card();

-- La carta di una spesa si cambia: chi ha sbagliato la corregge.
grant insert (card_id) on public.expenses to authenticated;
grant update (card_id) on public.expenses to authenticated;

-- =====================================================================================
-- RLS
-- =====================================================================================
alter table public.cards enable row level security;
alter table public.card_transfers enable row level security;

-- ---------- cards ----------
drop policy if exists cards_select on public.cards;
create policy cards_select on public.cards
    for select using (public.is_space_member(space_id));

-- Un membro crea solo carte intestate a se stesso.
drop policy if exists cards_insert on public.cards;
create policy cards_insert on public.cards
    for insert with check (public.is_space_member(space_id) and created_by = auth.uid());

-- Una carta dello spazio la gestisce ogni membro, non solo chi l'ha creata: decisione del 18
-- dicembre, «ogni persona la muove». Nessuna policy di delete: una carta si archivia.
drop policy if exists cards_update on public.cards;
create policy cards_update on public.cards
    for update using      (public.is_space_member(space_id))
              with check  (public.is_space_member(space_id));

-- ---------- card_transfers ----------
drop policy if exists card_transfers_select on public.card_transfers;
create policy card_transfers_select on public.card_transfers
    for select using (public.is_space_member(space_id));

drop policy if exists card_transfers_insert on public.card_transfers;
create policy card_transfers_insert on public.card_transfers
    for insert with check (public.is_space_member(space_id) and created_by = auth.uid());

-- Come le spese: lo annulla chi l'ha fatto o il proprietario dello spazio. Nessuna policy di update.
drop policy if exists card_transfers_delete on public.card_transfers;
create policy card_transfers_delete on public.card_transfers
    for delete using (public.is_space_member(space_id) and (created_by = auth.uid() or public.is_space_owner(space_id)));

-- =====================================================================================
-- Privilegi: la RLS filtra, non concede; senza GRANT la query fallisce prima delle policy.
-- =====================================================================================
revoke all on public.cards from anon, authenticated;
grant select on public.cards to authenticated;
-- id lo genera il client, per poter ritentare un inserimento dopo un errore di rete.
-- Saldo iniziale e fondo si decidono alla creazione; mai version/created_at/updated_at: li scrive il trigger.
grant insert (id, space_id, created_by, name, opening_balance, opening_balance_on, fund_id) on public.cards to authenticated;
-- Si aggiornano solo nome, principale e archiviazione. Nessun delete: una carta si archivia.
grant update (name, is_primary, archived) on public.cards to authenticated;
grant all on public.cards to service_role;

revoke all on public.card_transfers from anon, authenticated;
grant select, delete on public.card_transfers to authenticated;
grant insert (id, space_id, from_card_id, to_card_id, amount, transferred_on, note, created_by) on public.card_transfers to authenticated;
grant all on public.card_transfers to service_role;

-- ---------- verifica ----------
-- Se dopo la migration una funzione di public che non appartiene a un'estensione è eseguibile da
-- anon (assistant_add_expense esclusa), o anon tocca le tabelle nuove, o un client può chiamare le
-- funzioni trigger nuove, la migration si annulla per intero: sono le condizioni del 17 dicembre.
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

    if has_table_privilege('anon', 'public.cards', 'SELECT,INSERT,UPDATE,DELETE')
       or has_any_column_privilege('anon', 'public.cards', 'SELECT,INSERT,UPDATE')
       or has_table_privilege('anon', 'public.card_transfers', 'SELECT,INSERT,UPDATE,DELETE')
       or has_any_column_privilege('anon', 'public.card_transfers', 'SELECT,INSERT,UPDATE') then
        raise exception 'anon ha un privilegio su public.cards o public.card_transfers';
    end if;

    foreach v_funzione in array array[
        'public.handle_card_update()',
        'public.check_card_fund()',
        'public.check_card_transfer()',
        'public.check_expense_card()'
    ] loop
        if has_function_privilege('authenticated', v_funzione, 'EXECUTE') then
            raise exception 'funzione eseguibile da authenticated: %', v_funzione;
        end if;
    end loop;
end;
$$;
