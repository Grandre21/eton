-- database: produzione (Supabase), da incollare nel SQL Editor di Supabase; da lanciare dopo 2026-12-19_sezioni-carte
-- copia di supabase/migrations/20261219100000_passaggi_ricorrenti.sql del 2026-12-19
-- =====================================================================================
-- Eton — passaggi ricorrenti fra carte: una regola che sposta soldi da una carta a un'altra (o a una
-- sua sezione) a ogni periodo, mensile o settimanale. Il client genera i trasferimenti dovuti
-- come righe di card_transfers legate alla regola; il database impedisce di generare due volte lo
-- stesso periodo. Due modi d'importo: 'fisso' (amount è la cifra) e 'rabbocco' (amount è la cifra
-- fino a cui riempire la carta di arrivo: l'importo vero lo calcola il client).
-- Idempotente e rieseguibile, additiva: il client già pubblicato non legge né la tabella né le
-- colonne nuove. Nessuna riga di dati inserita o riscritta. I trasferimenti restano trasferimenti:
-- non sono spese e non contano mai nel mese.
--
-- Dipende da 20261218000000_carte.sql per cards e card_transfers, da
-- 20261219000000_sezioni_carte.sql per cards.parent_id, da 20260811000000_initial_schema.sql per
-- is_space_member() e is_space_owner(), e da 20261217000000_revoca_anon.sql per la regola che
-- nessuna funzione di public è eseguibile da anon (con l'eccezione dell'assistente).
-- =====================================================================================

-- ---------- card_transfer_rules ----------
create table if not exists public.card_transfer_rules (
    id                    uuid primary key default gen_random_uuid(),
    space_id              uuid not null references public.spaces (id) on delete cascade,

    -- set null e non cascade: come cards.created_by, la regola di uno spazio condiviso non sparisce
    -- con l'account di chi l'ha creata.
    created_by            uuid null default auth.uid()
                             references auth.users (id) on delete set null,

    -- on delete cascade, come le FK di card_transfers: una carta non si cancella dal client (si
    -- archivia), solo con service_role o con la cancellazione dello spazio.
    from_card_id          uuid not null references public.cards (id) on delete cascade,
    to_card_id            uuid not null references public.cards (id) on delete cascade,

    -- 'fisso': amount è la cifra da spostare. 'rabbocco': amount è la cifra fino a cui riempire la
    -- carta di arrivo; l'importo di ogni passaggio lo calcola il client.
    mode                  text not null,
    amount                numeric(12,2) not null check (amount > 0),

    -- mensile: day_of_month (1..31). settimanale: weekday (1..7, ISO: 1 = lunedì). Il vincolo
    -- card_transfer_rules_giorno_coerente li tiene accoppiati.
    cadence               text not null,
    day_of_month          smallint null check (day_of_month between 1 and 31),
    weekday               smallint null check (weekday between 1 and 7),
    starts_on             date not null default current_date
                             check (starts_on between '2000-01-01' and '2999-12-31'),
    note                  text null,

    -- L'inizio dell'ultimo periodo già generato: il primo del mese per una regola mensile, il lunedì
    -- della settimana per una settimanale. Lo scrive il client dopo aver generato i trasferimenti.
    materialized_through  date null,
    version               integer not null default 1,
    created_at            timestamptz not null default now(),
    updated_at            timestamptz not null default now(),

    constraint card_transfer_rules_carte_diverse check (from_card_id <> to_card_id)
);

-- Un vincolo per volta con drop/add, come in 20261218000000_carte.sql, così il database dove una
-- versione precedente è già stata applicata si corregge.
alter table public.card_transfer_rules drop constraint if exists card_transfer_rules_mode_valori;
alter table public.card_transfer_rules
    add constraint card_transfer_rules_mode_valori check (mode in ('fisso', 'rabbocco'));

alter table public.card_transfer_rules drop constraint if exists card_transfer_rules_cadence_valori;
alter table public.card_transfer_rules
    add constraint card_transfer_rules_cadence_valori check (cadence in ('mensile', 'settimanale'));

-- Una regola mensile ha il giorno del mese e mai il giorno della settimana, e viceversa.
alter table public.card_transfer_rules drop constraint if exists card_transfer_rules_giorno_coerente;
alter table public.card_transfer_rules
    add constraint card_transfer_rules_giorno_coerente
    check (((cadence = 'mensile') = (day_of_month is not null))
       and ((cadence = 'settimanale') = (weekday is not null)));

-- Il client antepone «Automatico · » alla nota: 150 più il prefisso restano dentro i 200 di
-- card_transfers.note.
alter table public.card_transfer_rules drop constraint if exists card_transfer_rules_note_lunghezza;
alter table public.card_transfer_rules
    add constraint card_transfer_rules_note_lunghezza check (note is null or length(note) <= 150);

create index if not exists card_transfer_rules_space_idx on public.card_transfer_rules (space_id);
create index if not exists card_transfer_rules_from_idx on public.card_transfer_rules (from_card_id);
create index if not exists card_transfer_rules_to_idx on public.card_transfer_rules (to_card_id);

-- ---------- versione e data di modifica ----------
-- Non SECURITY DEFINER, come handle_recurring_expense_update() e handle_card_update(): il BEFORE
-- scrive NEW senza grant di colonna. Spazio, data di creazione e carte si decidono solo alla
-- creazione (le carte non sono nemmeno nel grant di update). created_by non si rimette a old: la FK è
-- on delete set null e l'azione referenziale passa da questo trigger, rimetterlo a old annullerebbe
-- il set null lasciando un riferimento pendente.
create or replace function public.handle_card_transfer_rule_update()
returns trigger language plpgsql
set search_path = public as $$
begin
    new.version    := old.version + 1;
    new.updated_at := now();

    new.space_id     := old.space_id;
    new.created_at   := old.created_at;
    new.from_card_id := old.from_card_id;
    new.to_card_id   := old.to_card_id;

    return new;
end;
$$;

revoke all on function public.handle_card_transfer_rule_update() from public, anon, authenticated;

drop trigger if exists card_transfer_rules_before_update on public.card_transfer_rules;
create trigger card_transfer_rules_before_update
    before update on public.card_transfer_rules
    for each row execute function public.handle_card_transfer_rule_update();

-- ---------- le carte della regola sono valide ----------
-- Non SECURITY DEFINER, come check_card_transfer: chi scrive è membro dello spazio e vede le sue carte.
-- Entrambe nello stesso spazio e non archiviate. L'arrivo non è una carta-fondo: il suo saldo è
-- quello del fondo, un trasferimento ci sposterebbe soldi che il saldo non vedrebbe. Da una sezione
-- i soldi tornano solo alla carta che la contiene. Solo all'INSERT, come cards_fondo_valido in
-- 20261218000000_carte.sql: le carte di una regola si scelgono alla creazione (non sono nel grant di
-- update, e il trigger di update le rimette a old).
create or replace function public.check_card_transfer_rule()
returns trigger language plpgsql
set search_path = public as $$
declare
    v_madre uuid;
    v_fondo uuid;
begin
    select c.parent_id into v_madre
      from public.cards c
     where c.id = new.from_card_id and c.space_id = new.space_id and not c.archived;
    if not found then
        raise exception 'La carta di partenza non c''è più, è archiviata o non è di questo spazio: scegline un''altra.'
            using errcode = '23503';
    end if;

    select c.fund_id into v_fondo
      from public.cards c
     where c.id = new.to_card_id and c.space_id = new.space_id and not c.archived;
    if not found then
        raise exception 'La carta di arrivo non c''è più, è archiviata o non è di questo spazio: scegline un''altra.'
            using errcode = '23503';
    end if;
    if v_fondo is not null then
        raise exception 'Questa carta è alimentata da un fondo: un passaggio automatico non può andarci.'
            using errcode = '23503';
    end if;

    if v_madre is not null and new.to_card_id is distinct from v_madre then
        raise exception 'Da una sezione i soldi tornano solo alla carta che la contiene.'
            using errcode = '23503';
    end if;
    return new;
end;
$$;

revoke all on function public.check_card_transfer_rule() from public, anon, authenticated;

drop trigger if exists card_transfer_rules_carte_valide on public.card_transfer_rules;
create trigger card_transfer_rules_carte_valide
    before insert on public.card_transfer_rules
    for each row execute function public.check_card_transfer_rule();

-- ---------- card_transfers: provenienza dalla regola che li ha generati ----------
-- on delete set null e non no action: una regola si elimina, e i trasferimenti già fatti restano come
-- trasferimenti normali. Senza references qui: la FK si ricrea sotto, così il database dove una
-- versione precedente è già stata applicata si corregge.
alter table public.card_transfers add column if not exists rule_id uuid;
alter table public.card_transfers add column if not exists rule_period date;
alter table public.card_transfers drop constraint if exists card_transfers_rule_id_fkey;
alter table public.card_transfers
    add constraint card_transfers_rule_id_fkey
    foreign key (rule_id) references public.card_transfer_rules (id) on delete set null;

-- Risponde a «questo periodo è già stato generato?» e arbitra le corse fra due schede che tentano di
-- generare lo stesso periodo: il client scrive con on conflict (rule_id, rule_period) do nothing,
-- quindi il conflict target DEVE coincidere esattamente con queste colonne. NULL sono distinti in un
-- vincolo unique, quindi i trasferimenti a mano (rule_id null) non collidono mai fra loro.
alter table public.card_transfers drop constraint if exists card_transfers_rule_period_uq;
alter table public.card_transfers
    add constraint card_transfers_rule_period_uq unique (rule_id, rule_period);

-- Un rule_id senza rule_period sfuggirebbe al vincolo unique qui sopra. Non la coppia simmetrica
-- di ricorrenti: eliminando la regola il set null toglie solo rule_id, e il periodo resta.
alter table public.card_transfers drop constraint if exists card_transfers_rule_con_periodo;
alter table public.card_transfers
    add constraint card_transfers_rule_con_periodo
    check (rule_id is null or rule_period is not null);

-- Serve al controllo della FK (eliminazione della regola) e alla lettura dei trasferimenti di una regola.
create index if not exists card_transfers_rule_idx on public.card_transfers (rule_id) where rule_id is not null;

-- =====================================================================================
-- RLS
-- =====================================================================================
alter table public.card_transfer_rules enable row level security;

drop policy if exists card_transfer_rules_select on public.card_transfer_rules;
create policy card_transfer_rules_select on public.card_transfer_rules
    for select using (public.is_space_member(space_id));

-- Un membro crea solo regole intestate a se stesso.
drop policy if exists card_transfer_rules_insert on public.card_transfer_rules;
create policy card_transfer_rules_insert on public.card_transfer_rules
    for insert with check (public.is_space_member(space_id) and created_by = auth.uid());

-- Una regola dello spazio la gestisce ogni membro, come le carte: decisione del 18 dicembre, «ogni
-- persona la muove».
drop policy if exists card_transfer_rules_update on public.card_transfer_rules;
create policy card_transfer_rules_update on public.card_transfer_rules
    for update using      (public.is_space_member(space_id))
              with check  (public.is_space_member(space_id));

-- Come i trasferimenti: la elimina chi l'ha creata o il proprietario dello spazio.
drop policy if exists card_transfer_rules_delete on public.card_transfer_rules;
create policy card_transfer_rules_delete on public.card_transfer_rules
    for delete using (public.is_space_member(space_id) and (created_by = auth.uid() or public.is_space_owner(space_id)));

-- ---------- card_transfers: l'insert, con la regola ----------
-- Una policy restrittiva si somma in AND alla policy permissiva di 20261218000000_carte.sql, che resta
-- la sola definizione di card_transfers_insert (membro dello spazio e created_by = auth.uid()).
-- Chiunque dello spazio genera il passaggio di una regola (le carte le muove ogni membro, decisione del
-- 18 dicembre), ma solo un trasferimento che corrisponde alla regola: stesso spazio, stessa carta di
-- partenza, stessa carta di arrivo.
drop policy if exists card_transfers_insert_regola on public.card_transfers;
create policy card_transfers_insert_regola on public.card_transfers
    as restrictive
    for insert with check (
        rule_id is null
        or exists (select 1 from public.card_transfer_rules r
                    where r.id = card_transfers.rule_id
                      and r.space_id = card_transfers.space_id
                      and r.from_card_id = card_transfers.from_card_id
                      and r.to_card_id = card_transfers.to_card_id)
    );

-- =====================================================================================
-- Privilegi: la RLS filtra, non concede; senza GRANT la query fallisce prima delle policy.
-- =====================================================================================
revoke all on public.card_transfer_rules from anon, authenticated;
grant select, delete on public.card_transfer_rules to authenticated;
-- id lo genera il client, per poter ritentare un inserimento dopo un errore di rete. Mai
-- materialized_through, version, created_at, updated_at alla creazione: li scrivono il client dopo e il trigger.
grant insert (id, space_id, created_by, from_card_id, to_card_id, mode, amount, cadence, day_of_month, weekday, starts_on, note) on public.card_transfer_rules to authenticated;
-- Le carte e lo spazio non si cambiano: una regola con carte diverse è un'altra regola.
grant update (mode, amount, cadence, day_of_month, weekday, starts_on, note, materialized_through) on public.card_transfer_rules to authenticated;
grant all on public.card_transfer_rules to service_role;

-- Aggiuntivo: i grant di 20261218000000_carte.sql restano. Un trasferimento non si modifica, quindi
-- nessun update.
grant insert (rule_id, rule_period) on public.card_transfers to authenticated;

-- ---------- verifica ----------
-- Se dopo la migration una funzione di public che non appartiene a un'estensione è eseguibile da
-- anon (assistant_add_expense esclusa), o anon tocca la tabella nuova, o un client può chiamare le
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

    if has_table_privilege('anon', 'public.card_transfer_rules', 'SELECT,INSERT,UPDATE,DELETE')
       or has_any_column_privilege('anon', 'public.card_transfer_rules', 'SELECT,INSERT,UPDATE') then
        raise exception 'anon ha un privilegio su public.card_transfer_rules';
    end if;

    foreach v_funzione in array array[
        'public.handle_card_transfer_rule_update()',
        'public.check_card_transfer_rule()'
    ] loop
        if has_function_privilege('authenticated', v_funzione, 'EXECUTE') then
            raise exception 'funzione eseguibile da authenticated: %', v_funzione;
        end if;
    end loop;
end;
$$;
