-- database: produzione (Supabase), da incollare nel SQL Editor di Supabase; da lanciare dopo 2026-12-22_entrate-su-carta e PRIMA di pubblicare l'app nuova
-- copia di supabase/migrations/20261222300000_obiettivi_da_parte.sql del 2026-12-22
-- =====================================================================================
-- Eton — gli obiettivi di ciò che si mette da parte: un salvadanaio (una riga di cards con
-- kind = 'risparmio') può avere una cifra da raggiungere (goal_amount) e, se si vuole, il giorno
-- entro cui raggiungerla (goal_on).
-- Idempotente e rieseguibile, additiva: il client già pubblicato non legge le colonne nuove e ogni
-- carta esistente resta senza obiettivo. Nessuna riga di dati inserita o riscritta.
--
-- Dipende da 20261219000000_sezioni_carte.sql per cards.kind (le sezioni) e da
-- 20261219600000_investimenti_valore.sql per l'ordine di lancio.
-- Va eseguito dopo 2026-12-19_investimenti-valore: non ne usa nulla, ma è l'ordine di lancio, e il
-- controllo dei prerequisiti lo fa rispettare.
--
-- Ordine di pubblicazione: l'app nuova legge e scrive cards.goal_amount e goal_on, quindi questo
-- script va lanciato PRIMA di pubblicarla; il client già pubblicato non le nomina (la select * le
-- riceve e le ignora).
-- =====================================================================================

-- ---------- prerequisiti ----------
-- Con le migration di Supabase l'ordine è garantito dal nome del file; con lo script incollato a mano
-- no. market_value è l'ultima colonna aggiunta a cards: se manca, gli script precedenti non sono
-- stati lanciati tutti.
do $$
begin
    if not exists (
        select 1 from information_schema.columns
         where table_schema = 'public' and table_name = 'cards' and column_name = 'market_value'
    ) then
        raise exception 'Manca lo script del valore degli investimenti (2026-12-19_investimenti-valore): lancialo prima di questo.';
    end if;
end;
$$;

-- ---------- cards.goal_amount, goal_on ----------
-- La cifra da raggiungere e il giorno entro cui. Tutte null per le carte esistenti.
alter table public.cards add column if not exists goal_amount numeric(12,2) null;
alter table public.cards add column if not exists goal_on date null;

-- L'obiettivo lo ha solo un salvadanaio.
alter table public.cards drop constraint if exists cards_obiettivo_solo_risparmio;
alter table public.cards
    add constraint cards_obiettivo_solo_risparmio
    check (goal_amount is null or kind = 'risparmio');

-- Il massimo scarta anche NaN, che per numeric è maggiore di ogni numero.
alter table public.cards drop constraint if exists cards_obiettivo_positivo;
alter table public.cards
    add constraint cards_obiettivo_positivo
    check (goal_amount is null or (goal_amount > 0 and goal_amount < 10000000000));

-- Una data senza cifra non dice niente; la cifra senza data sì.
alter table public.cards drop constraint if exists cards_obiettivo_data_con_importo;
alter table public.cards
    add constraint cards_obiettivo_data_con_importo
    check (goal_on is null or goal_amount is not null);

-- Gli stessi estremi di opening_balance_on (20261218000000_carte.sql): un anno impossibile non entra.
alter table public.cards drop constraint if exists cards_obiettivo_data_valida;
alter table public.cards
    add constraint cards_obiettivo_data_valida
    check (goal_on is null or goal_on between '2000-01-01' and '2999-12-31');

-- ---------- l'obiettivo di un salvadanaio che cambia tipo ----------
-- Non SECURITY DEFINER, come handle_card_value: non legge altre tabelle, lavora solo sulla riga.
create or replace function public.handle_card_goal()
returns trigger language plpgsql
set search_path = public as $$
begin
    -- Il client già pubblicato converte un salvadanaio in investimento o in carta senza conoscere le colonne, e il vincolo
    -- cards_obiettivo_solo_risparmio lo bloccherebbe. Solo quando il kind cambia: un obiettivo scritto su una carta che non
    -- è un salvadanaio deve arrivare al vincolo e venire rifiutato, non sparire in silenzio.
    if new.kind <> 'risparmio' and new.kind is distinct from old.kind then
        new.goal_amount := null;
        new.goal_on     := null;
    end if;
    return new;
end;
$$;

revoke all on function public.handle_card_goal() from public, anon, authenticated;

drop trigger if exists cards_obiettivo on public.cards;
create trigger cards_obiettivo
    before update on public.cards
    for each row execute function public.handle_card_goal();

-- ---------- privilegi ----------
-- Aggiuntivo: i grant precedenti su cards restano. L'obiettivo si scrive con un update; niente grant
-- di insert, perché una carta nuova nasce senza obiettivo. Le policy di cards non cambiano: scrive chi
-- può già modificare quella carta.
grant update (goal_amount, goal_on) on public.cards to authenticated;

-- ---------- verifica ----------
-- Se dopo la migration un client può chiamare la funzione trigger nuova, o anon ha un privilegio sulle
-- colonne nuove, la migration si annulla per intero. Qui non si controllano tutte le funzioni di public
-- eseguibili da anon: le otto dell'API per l'agente lo sono di proposito.
do $$
declare
    v_colonna text;
    v_ruolo text;
begin
    foreach v_colonna in array array['goal_amount', 'goal_on'] loop
        if has_column_privilege('anon', 'public.cards', v_colonna, 'SELECT,INSERT,UPDATE') then
            raise exception 'anon ha un privilegio su public.cards.%', v_colonna;
        end if;
    end loop;

    foreach v_ruolo in array array['authenticated', 'anon'] loop
        if has_function_privilege(v_ruolo, 'public.handle_card_goal()', 'EXECUTE') then
            raise exception 'funzione eseguibile da %: public.handle_card_goal()', v_ruolo;
        end if;
    end loop;
end;
$$;
