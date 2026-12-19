-- database: produzione (Supabase), da incollare nel SQL Editor di Supabase; da lanciare dopo 2026-12-19_allinea-saldo
-- copia di supabase/migrations/20261219400000_passaggi_ogni_due_settimane.sql del 2026-12-19
-- =====================================================================================
-- Eton — passaggi ogni due settimane: una regola di passaggio settimanale può ripetersi ogni
-- settimana o ogni due. Una colonna nuova su card_transfer_rules, interval_weeks (1 o 2); con la
-- cadenza mensile vale sempre 1. Per la cadenza settimanale il ritmo lo fissa starts_on: la prima
-- occorrenza è il primo giorno >= starts_on con quel giorno della settimana, poi ogni 7 × interval_weeks
-- giorni. Idempotente e rieseguibile, additiva: il client già pubblicato non legge la colonna e ogni
-- regola esistente resta com'è (interval_weeks = 1). Nessuna riga di dati inserita o riscritta.
--
-- Dipende da 20261219100000_passaggi_ricorrenti.sql per card_transfer_rules, da
-- 20261219300000_allinea_saldo.sql per il vincolo card_transfers_almeno_una_carta (l'ordine di lancio
-- deciso per gli script del 2026-12-19), e da 20261217000000_revoca_anon.sql per la regola che
-- nessuna funzione di public è eseguibile da anon (con l'eccezione dell'assistente).
--
-- Ordine di pubblicazione: l'app nuova scrive e legge interval_weeks, quindi questo script va
-- lanciato PRIMA di pubblicarla.
-- =====================================================================================

-- ---------- prerequisiti ----------
-- Con le migration di Supabase l'ordine è garantito dal nome del file; con lo script incollato a mano
-- no. Il controllo fa rispettare l'ordine di lancio dopo lo script dell'allinea saldo.
do $$
begin
    if to_regclass('public.card_transfer_rules') is null then
        raise exception 'Manca lo script dei passaggi ricorrenti fra carte (2026-12-19_passaggi-ricorrenti): lancialo prima di questo.';
    end if;

    if not exists (
        select 1 from pg_constraint
         where conrelid = to_regclass('public.card_transfers')
           and conname = 'card_transfers_almeno_una_carta'
    ) then
        raise exception 'Manca lo script dell''allinea saldo (2026-12-19_allinea-saldo): lancialo prima di questo.';
    end if;
end;
$$;

-- ---------- card_transfer_rules.interval_weeks ----------
-- Il default 1 lascia ogni regola esistente com'è: una settimanale resta ogni settimana, una mensile
-- ha il suo 1 che non guarda nessuno.
alter table public.card_transfer_rules add column if not exists interval_weeks smallint not null default 1;

-- Un vincolo per volta con drop/add, come in 20261219100000_passaggi_ricorrenti.sql, così il database
-- dove una versione precedente è già stata applicata si corregge.
alter table public.card_transfer_rules drop constraint if exists card_transfer_rules_intervallo_valori;
alter table public.card_transfer_rules
    add constraint card_transfer_rules_intervallo_valori check (interval_weeks in (1, 2));

-- Solo una regola settimanale può saltare una settimana: una mensile ha sempre 1.
alter table public.card_transfer_rules drop constraint if exists card_transfer_rules_intervallo_solo_settimanale;
alter table public.card_transfer_rules
    add constraint card_transfer_rules_intervallo_solo_settimanale
    check (cadence = 'settimanale' or interval_weeks = 1);

-- ---------- privilegi ----------
-- Aggiuntivi: i grant di 20261219100000_passaggi_ricorrenti.sql restano. L'intervallo si sceglie alla
-- creazione e si cambia, come la cadenza.
grant insert (interval_weeks) on public.card_transfer_rules to authenticated;
grant update (interval_weeks) on public.card_transfer_rules to authenticated;

-- ---------- verifica ----------
-- Se dopo la migration una funzione di public che non appartiene a un'estensione è eseguibile da
-- anon (assistant_add_expense esclusa), o anon tocca la tabella o la colonna nuova, la migration si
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

    if has_table_privilege('anon', 'public.card_transfer_rules', 'SELECT,INSERT,UPDATE,DELETE')
       or has_any_column_privilege('anon', 'public.card_transfer_rules', 'SELECT,INSERT,UPDATE') then
        raise exception 'anon ha un privilegio su public.card_transfer_rules';
    end if;
end;
$$;
