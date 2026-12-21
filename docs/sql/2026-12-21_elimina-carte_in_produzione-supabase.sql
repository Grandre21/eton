-- database: produzione (Supabase), da incollare nel SQL Editor di Supabase; da lanciare dopo 2026-12-19_investimenti-valore e PRIMA di pubblicare l'app nuova
-- copia di supabase/migrations/20261221100000_elimina_carte.sql del 2026-12-21
-- =====================================================================================
-- Eton — eliminare una carta archiviata. Una carta si archivia da sempre; ora una carta archiviata si
-- può anche eliminare. L'eliminazione è una sola funzione, delete_card, che decide da sé come: se la
-- carta (o una sua sezione) non ha mai avuto spese, trasferimenti o regole di passaggio la cancella
-- davvero; altrimenti la nasconde (cards.deleted_at) e lascia tutto com'è, perché cancellarla
-- porterebbe via i trasferimenti e cambierebbe il saldo della carta dall'altra parte. Una carta
-- nascosta resta archiviata per sempre: non si riattiva e nessun controllo già esistente la accetta.
-- Idempotente e rieseguibile, additiva: il client già pubblicato non legge la colonna nuova né chiama
-- la funzione, e la select * la riceve e la ignora. Nessuna riga di dati inserita o riscritta.
--
-- Dipende da 20261218000000_carte.sql per cards, card_transfers e le regole che rifiutano una carta
-- archiviata, da 20261219000000_sezioni_carte.sql per le sezioni (cards.parent_id), da
-- 20261219100000_passaggi_ricorrenti.sql per card_transfer_rules, da 20261219200000_carta_ricorrenti.sql
-- per recurring_expenses.card_id, da 20261216100000_fondi.sql per recurring_expenses.is_fund, da
-- 20261219600000_investimenti_valore.sql per l'ordine di lancio e da 20261217000000_revoca_anon.sql per
-- la regola che nessuna funzione di public è eseguibile da anon (con l'eccezione dell'assistente).
-- Va eseguito dopo 2026-12-19_investimenti-valore (20261219600000_investimenti_valore.sql): non ne
-- usa nulla, ma è l'ordine di lancio, e il controllo dei prerequisiti lo fa rispettare.
--
-- Ordine di pubblicazione: l'app nuova legge cards.deleted_at e chiama public.delete_card, quindi
-- questo script va lanciato PRIMA di pubblicarla; il client già pubblicato non li nomina. Per un browser
-- con l'app vecchia ancora aperta una carta nascosta è una normale archiviata, e «Riattiva» gli viene
-- rifiutato: si risolve ricaricando l'app.
-- =====================================================================================

-- ---------- prerequisiti ----------
-- Con le migration di Supabase l'ordine è garantito dal nome del file; con lo script incollato a mano
-- no. delete_card legge card_transfer_rules e plpgsql lega i nomi solo a runtime: senza questo
-- controllo lo script passerebbe anche senza quello dei passaggi ricorrenti, e poi ogni eliminazione
-- fallirebbe. Il controllo su market_value fa rispettare l'ordine di lancio dopo gli investimenti (vedi
-- l'intestazione).
do $$
begin
    if not exists (
        select 1 from information_schema.columns
         where table_schema = 'public' and table_name = 'cards' and column_name = 'market_value'
    ) then
        raise exception 'Manca lo script del valore degli investimenti (2026-12-19_investimenti-valore): lancialo prima di questo.';
    end if;

    if to_regclass('public.card_transfer_rules') is null then
        raise exception 'Manca lo script dei passaggi ricorrenti fra carte (2026-12-19_passaggi-ricorrenti): lancialo prima di questo.';
    end if;
end;
$$;

-- ---------- cards.deleted_at ----------
-- Quando la carta è stata eliminata, se è rimasta nascosta. Null per ogni carta esistente.
alter table public.cards add column if not exists deleted_at timestamptz null;

-- Una carta eliminata resta archiviata per sempre, e tutti i controlli già esistenti (spese,
-- trasferimenti, passaggi, sezioni, occorrenze delle ricorrenti) rifiutano una carta archiviata: quindi
-- non servono controlli nuovi, e una carta nascosta non si riattiva.
alter table public.cards drop constraint if exists cards_eliminata_archiviata;
alter table public.cards
    add constraint cards_eliminata_archiviata
    check (deleted_at is null or archived);

-- ---------- eliminare una carta ----------
-- SECURITY DEFINER perché nessun client ha il delete su cards (una carta si archivia) né l'update su
-- deleted_at: la funzione è l'unica strada, e controlla da sé chi la chiama (auth.uid() e is_space_member).
-- Stesso messaggio se la carta non esiste, non è di uno spazio del chiamante o è già nascosta: non si
-- rivela se l'id esiste.
-- Tutta la famiglia insieme: la carta e le sue sezioni si cancellano o si nascondono come un'unica cosa.
-- Cancellare la madre porta via le sezioni per la FK (on delete cascade), e una madre nascosta con una
-- sezione cancellata (o il contrario) lascerebbe un pezzo che non si spiega.
-- Nascondere invece di cancellare: la FK dei trasferimenti e delle regole è on delete cascade, quindi
-- cancellare la carta porterebbe via i trasferimenti, e il saldo della carta dall'altra parte cambierebbe
-- da solo. Le spese invece sono on delete set null e resterebbero, ma senza carta: anche quelle si
-- lasciano com'erano.
-- La gara con un movimento in corso: chi inserisce una spesa, un trasferimento o una regola su questa
-- carta tiene, con la sua FK, un lock sulla riga della carta, e il for update qui sotto lo aspetta; i
-- conteggi si leggono dopo, quindi vedono il movimento già confermato. Se il movimento arriva dopo, la
-- carta è già archiviata e i controlli di chi inserisce lo rifiutano.
create or replace function public.delete_card(p_card uuid)
returns text language plpgsql security definer
set search_path = public as $$
declare
    v_archiviata boolean;
    v_fondo      uuid;
    v_spazio     uuid;
    v_famiglia   uuid[];
    v_movimenti  boolean;
begin
    if auth.uid() is null then
        raise exception 'non autenticato';
    end if;

    select archived, fund_id, space_id into v_archiviata, v_fondo, v_spazio
      from cards
     where id = p_card
       and is_space_member(space_id)
       and deleted_at is null
       for update;
    if not found then
        raise exception 'Carta non trovata, o già eliminata.'
            using errcode = '23503';
    end if;

    if not v_archiviata then
        raise exception 'Prima archivia la carta: solo una carta archiviata si può eliminare.'
            using errcode = '23503';
    end if;

    -- Spegnere un fondo di un'altra persona lo può fare solo chi lo paga o il proprietario dello spazio: è la
    -- regola dell'update di recurring_expenses (20260922000000_ricorrenti.sql:172), che una funzione security
    -- definer salterebbe. Conta solo un fondo ancora acceso: uno già spento non cambia. Prima di ogni scrittura.
    if v_fondo is not null
       and exists (select 1 from recurring_expenses
                    where id = v_fondo and is_fund and paid_by is distinct from auth.uid())
       and not is_space_owner(v_spazio) then
        raise exception 'Questa carta è collegata a un fondo di un''altra persona: può eliminarla chi paga il fondo o il proprietario dello spazio.'
            using errcode = '23503';
    end if;

    -- Le sezioni si bloccano prima di contarle: nessuna si sposta o si riattiva mentre si decide.
    perform 1 from cards where parent_id = p_card for update;

    select array_agg(id) into v_famiglia
      from cards
     where id = p_card or parent_id = p_card;

    -- Le ricorrenti che uscivano da queste carte: è quello che farebbe la FK (on delete set null) se la
    -- carta si cancellasse davvero, e le loro spese nascevano già senza carta. Qui lo si fa sempre, anche
    -- quando la carta resta nascosta, perché la ricorrente non deve puntare a una carta che non si vede più.
    -- Si staccano anche le ricorrenti di altre persone: è l'effetto della FK, quindi è permesso.
    update recurring_expenses set card_id = null where card_id = any(v_famiglia);

    -- Il fondo che alimentava la carta si spegne: altrimenti, rimasto senza carta, ricomparirebbe da solo
    -- in Home e in «Carte e budget». La ricorrente e le spese già collegate restano: è lo stesso effetto di
    -- spegnere il fondo dalla sua pagina.
    if v_fondo is not null then
        update recurring_expenses set is_fund = false where id = v_fondo and is_fund;
    end if;

    select exists (select 1 from expenses where card_id = any(v_famiglia))
        or exists (select 1 from card_transfers
                    where from_card_id = any(v_famiglia) or to_card_id = any(v_famiglia))
        or exists (select 1 from card_transfer_rules
                    where from_card_id = any(v_famiglia) or to_card_id = any(v_famiglia))
      into v_movimenti;

    if v_movimenti then
        update cards
           set deleted_at = coalesce(deleted_at, now()),
               fund_id    = null
         where id = any(v_famiglia);
        return 'nascosta';
    end if;

    -- Le sezioni vanno con la madre per la FK.
    delete from cards where id = p_card;
    return 'cancellata';
end;
$$;

-- Dal 17 dicembre le funzioni non nascono eseguibili: la chiama solo un utente autenticato.
revoke all on function public.delete_card(uuid) from public, anon, authenticated;
grant execute on function public.delete_card(uuid) to authenticated;

-- ---------- privilegi ----------
-- Nessun grant su deleted_at: il client la legge con la select di tabella (il grant di select di
-- 20261218000000_carte.sql è sulla tabella intera), non la scrive; la scrive solo delete_card.

-- ---------- verifica ----------
-- Se dopo la migration una funzione di public che non appartiene a un'estensione è eseguibile da
-- anon (assistant_add_expense esclusa), o anon ha un privilegio sulla colonna nuova, o authenticated
-- non può chiamare delete_card, o un client può scrivere deleted_at o cancellare una carta, la
-- migration si annulla per intero: sono le condizioni del 17 dicembre.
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

    if has_column_privilege('anon', 'public.cards', 'deleted_at', 'SELECT,INSERT,UPDATE') then
        raise exception 'anon ha un privilegio su public.cards.deleted_at';
    end if;

    if not has_function_privilege('authenticated', 'public.delete_card(uuid)', 'EXECUTE') then
        raise exception 'funzione non eseguibile da authenticated: public.delete_card(uuid)';
    end if;

    if has_column_privilege('authenticated', 'public.cards', 'deleted_at', 'INSERT,UPDATE') then
        raise exception 'authenticated può scrivere public.cards.deleted_at';
    end if;

    if has_table_privilege('authenticated', 'public.cards', 'DELETE') then
        raise exception 'authenticated può cancellare da public.cards';
    end if;
end;
$$;
