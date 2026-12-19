-- database: produzione (Supabase), da incollare nel SQL Editor di Supabase; da lanciare dopo 2026-12-19_spiccioli e PRIMA di pubblicare l'app nuova
-- copia di supabase/migrations/20261219600000_investimenti_valore.sql del 2026-12-19
-- =====================================================================================
-- Eton — il valore degli investimenti e l'ultimo allineamento. Una sezione «investimento» (una riga
-- di cards con kind = 'investimento') tiene, oltre al versato (che resta il saldo, fatto di
-- trasferimenti), il valore di mercato scritto a mano (market_value) con il giorno a cui si riferisce
-- (market_value_on). Ogni carta tiene anche l'ultima volta che è stata allineata (aligned_at: saldo o
-- valore), che serve al promemoria dei 30 giorni. L'ora dell'allineamento la scrive il database, mai
-- il client.
-- Idempotente e rieseguibile, additiva: il client già pubblicato non legge le colonne nuove e ogni
-- carta esistente resta senza valore e mai allineata. Nessuna riga di dati inserita o riscritta.
--
-- Dipende da 20261219000000_sezioni_carte.sql per cards.kind (le sezioni), da
-- 20261219500000_spiccioli.sql per l'ordine di lancio e da 20261217000000_revoca_anon.sql per la
-- regola che nessuna funzione di public è eseguibile da anon (con l'eccezione dell'assistente).
-- Va eseguito dopo 2026-12-19_spiccioli (20261219500000_spiccioli.sql): non ne usa nulla, ma è
-- l'ordine di lancio deciso per gli script del 2026-12-19, e il controllo dei prerequisiti lo fa
-- rispettare.
--
-- Ordine di pubblicazione: l'app nuova legge e scrive cards.market_value, market_value_on e
-- aligned_at, quindi questo script va lanciato PRIMA di pubblicarla; il client già pubblicato non le
-- nomina (la select * le riceve e le ignora).
-- =====================================================================================

-- ---------- prerequisiti ----------
-- Con le migration di Supabase l'ordine è garantito dal nome del file; con lo script incollato a mano
-- no. handle_card_value legge cards.kind e plpgsql lega i nomi solo a runtime: senza questo controllo
-- lo script passerebbe anche senza quello delle sezioni, e poi ogni update fallirebbe. Il controllo
-- su roundup_to_id fa rispettare l'ordine di lancio dopo gli spiccioli (vedi l'intestazione).
do $$
begin
    if not exists (
        select 1 from information_schema.columns
         where table_schema = 'public' and table_name = 'cards' and column_name = 'kind'
    ) then
        raise exception 'Manca lo script delle sezioni delle carte (2026-12-19_sezioni-carte): lancialo prima di questo.';
    end if;

    if not exists (
        select 1 from information_schema.columns
         where table_schema = 'public' and table_name = 'cards' and column_name = 'roundup_to_id'
    ) then
        raise exception 'Manca lo script degli spiccioli (2026-12-19_spiccioli): lancialo prima di questo.';
    end if;
end;
$$;

-- ---------- cards.market_value, market_value_on, aligned_at ----------
-- Il valore di mercato e il giorno a cui si riferisce (insieme o nessuno dei due), e l'ultimo
-- allineamento. Tutte null per le carte esistenti.
alter table public.cards add column if not exists market_value numeric(12,2) null;
alter table public.cards add column if not exists market_value_on date null;
alter table public.cards add column if not exists aligned_at timestamptz null;

-- Il valore di mercato lo ha solo un investimento.
alter table public.cards drop constraint if exists cards_valore_solo_investimento;
alter table public.cards
    add constraint cards_valore_solo_investimento
    check (market_value is null or kind = 'investimento');

alter table public.cards drop constraint if exists cards_valore_non_negativo;
alter table public.cards
    add constraint cards_valore_non_negativo
    check (market_value is null or market_value >= 0);

-- Il valore senza il giorno (o il giorno senza il valore) non dice niente.
alter table public.cards drop constraint if exists cards_valore_con_data;
alter table public.cards
    add constraint cards_valore_con_data
    check ((market_value is null) = (market_value_on is null));

-- Gli stessi estremi di opening_balance_on (20261218000000_carte.sql): un anno impossibile non entra.
alter table public.cards drop constraint if exists cards_valore_data_valida;
alter table public.cards
    add constraint cards_valore_data_valida
    check (market_value_on is null or market_value_on between '2000-01-01' and '2999-12-31');

-- ---------- il valore e l'allineamento ----------
-- Non SECURITY DEFINER, come check_card_roundup: non legge altre tabelle, lavora solo sulla riga.
-- Scatta dopo cards_before_update, cards_sezione_valida e cards_spiccioli_validi (ordine alfabetico
-- dei trigger before) e non pesta nessuno dei tre: tocca solo le sue tre colonne.
create or replace function public.handle_card_value()
returns trigger language plpgsql
set search_path = public as $$
begin
    -- Un investimento che diventa salvadanaio o carta perde il valore: il vincolo cards_valore_solo_investimento lo rifiuterebbe,
    -- e il valore di un titolo non ha senso su un salvadanaio. Solo quando il kind cambia: un valore scritto su una carta che
    -- non è un investimento deve arrivare al vincolo e venire rifiutato, non sparire in silenzio.
    if new.kind <> 'investimento' and new.kind is distinct from old.kind then
        new.market_value    := null;
        new.market_value_on := null;
    end if;
    -- L'ora dell'allineamento la scrive il database: il client manda un valore qualunque solo per dire «segnala adesso».
    -- Anche segnare un valore (diverso o di un altro giorno) è un allineamento.
    if new.aligned_at is distinct from old.aligned_at
       or (new.market_value is not null
           and (new.market_value is distinct from old.market_value or new.market_value_on is distinct from old.market_value_on)) then
        new.aligned_at := now();
    end if;
    return new;
end;
$$;

revoke all on function public.handle_card_value() from public, anon, authenticated;

drop trigger if exists cards_valore_e_allineamento on public.cards;
create trigger cards_valore_e_allineamento
    before update on public.cards
    for each row execute function public.handle_card_value();

-- ---------- privilegi ----------
-- Aggiuntivo: i grant di 20261218000000_carte.sql, di 20261219000000_sezioni_carte.sql e di
-- 20261219500000_spiccioli.sql restano. Il valore e l'allineamento si scrivono con un update; niente
-- grant di insert, perché una carta nuova nasce senza valore e mai allineata.
grant update (market_value, market_value_on, aligned_at) on public.cards to authenticated;

-- ---------- verifica ----------
-- Se dopo la migration una funzione di public che non appartiene a un'estensione è eseguibile da
-- anon (assistant_add_expense esclusa), o un client può chiamare la funzione trigger nuova, o anon
-- ha un privilegio sulle colonne nuove, la migration si annulla per intero: sono le condizioni del
-- 17 dicembre.
do $$
declare
    v_nomi text;
    v_colonna text;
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

    foreach v_colonna in array array['market_value', 'market_value_on', 'aligned_at'] loop
        if has_column_privilege('anon', 'public.cards', v_colonna, 'SELECT,INSERT,UPDATE') then
            raise exception 'anon ha un privilegio su public.cards.%', v_colonna;
        end if;
    end loop;

    if has_function_privilege('authenticated', 'public.handle_card_value()', 'EXECUTE') then
        raise exception 'funzione eseguibile da authenticated: public.handle_card_value()';
    end if;
end;
$$;
