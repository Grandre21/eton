-- database: produzione (Supabase), da incollare nel SQL Editor di Supabase; da lanciare dopo 2026-12-19_passaggi-due-settimane e PRIMA di pubblicare l'app nuova
-- copia di supabase/migrations/20261219500000_spiccioli.sql del 2026-12-19
-- =====================================================================================
-- Eton — gli spiccioli: arrotondare all'euro una spesa fatta con una carta, e mandare la differenza
-- (con un trasferimento) in una sezione della carta stessa. Una colonna nuova su cards,
-- roundup_to_id, dice quale sezione la riceve (null = nessuna), e il database garantisce che sia una
-- sezione attiva, figlia della carta e dello stesso spazio.
-- Idempotente e rieseguibile, additiva: il client già pubblicato non legge la colonna nuova e ogni
-- carta esistente resta senza spiccioli. Nessuna riga di dati inserita o riscritta.
--
-- Dipende da 20261219000000_sezioni_carte.sql per cards.kind e cards.parent_id (le sezioni), e da
-- 20261217000000_revoca_anon.sql per la regola che nessuna funzione di public è eseguibile da anon
-- (con l'eccezione dell'assistente).
-- Va eseguito dopo 2026-12-19_passaggi-due-settimane (20261219400000_passaggi_ogni_due_settimane.sql):
-- non ne usa nulla, ma è l'ordine di lancio deciso per gli script del 2026-12-19, e il controllo dei
-- prerequisiti lo fa rispettare.
--
-- Ordine di pubblicazione: l'app nuova legge e scrive cards.roundup_to_id, quindi questo script va
-- lanciato PRIMA di pubblicarla; il client già pubblicato non la nomina (la select * la riceve e la
-- ignora).
-- =====================================================================================

-- ---------- prerequisiti ----------
-- Con le migration di Supabase l'ordine è garantito dal nome del file; con lo script incollato a mano
-- no. check_card_roundup legge cards.parent_id (e il check sotto cards.kind) e plpgsql lega i nomi solo a runtime:
-- senza questo controllo lo script passerebbe anche senza quello delle sezioni, e poi ogni update di
-- roundup_to_id fallirebbe. Il secondo controllo fa rispettare l'ordine di lancio dopo i passaggi
-- ogni due settimane (vedi l'intestazione).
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
         where table_schema = 'public' and table_name = 'card_transfer_rules' and column_name = 'interval_weeks'
    ) then
        raise exception 'Manca lo script dei passaggi ogni due settimane (2026-12-19_passaggi-due-settimane): lancialo prima di questo.';
    end if;
end;
$$;

-- ---------- cards.roundup_to_id ----------
-- La sezione della carta in cui vanno gli spiccioli. on delete set null: se la sezione sparisce
-- (una carta non si cancella dal client, solo con service_role o con la cancellazione dello spazio) la
-- carta resta, senza spiccioli. Senza references qui: la FK si ricrea sotto, così il database dove una
-- versione precedente è già stata applicata si corregge.
alter table public.cards add column if not exists roundup_to_id uuid null;
alter table public.cards drop constraint if exists cards_roundup_to_id_fkey;
alter table public.cards
    add constraint cards_roundup_to_id_fkey
    foreign key (roundup_to_id) references public.cards (id) on delete set null;

-- Gli spiccioli li ha una carta di pagamento: una sezione non ne ha.
alter table public.cards drop constraint if exists cards_spiccioli_solo_pagamento;
alter table public.cards
    add constraint cards_spiccioli_solo_pagamento
    check (roundup_to_id is null or kind = 'pagamento');

-- Nessun check "roundup_to_id diverso da id": la carta non può puntare a se stessa perché il trigger chiede una figlia, e una carta non è madre di sé (cards_madre_diversa). Il drop corregge il database dove una versione precedente l'aveva creato.
alter table public.cards drop constraint if exists cards_spiccioli_diversa;

-- Serve al controllo della FK (cancellazione della sezione collegata).
create index if not exists cards_roundup_idx on public.cards (roundup_to_id) where roundup_to_id is not null;

-- ---------- la sezione degli spiccioli è valida ----------
-- Non SECURITY DEFINER, come check_card_section: la lettura passa dalla RLS di chi scrive, che è
-- membro dello spazio e vede le sue carte. La sezione deve essere figlia della carta stessa, dello
-- stesso spazio e non archiviata. Basta s.parent_id = new.id per escludere le carte di pagamento: una
-- riga con madre non è mai di pagamento (cards_sezione_con_madre).
-- Il controllo vale quando il collegamento nasce o cambia: una sezione poi archiviata o spostata
-- lascia il valore com'è (il client la tratta come «nessuna», e il trasferimento la rifiuta comunque
-- da check_card_transfer se archiviata).
create or replace function public.check_card_roundup()
returns trigger language plpgsql
set search_path = public as $$
begin
    if new.roundup_to_id is not null
       and (tg_op = 'INSERT' or new.roundup_to_id is distinct from old.roundup_to_id) then
        perform 1 from public.cards s
         where s.id = new.roundup_to_id
           and s.parent_id = new.id
           and s.space_id = new.space_id
           and not s.archived;
        if not found then
            raise exception 'La sezione degli spiccioli non c''è più, è archiviata o non è una sezione di questa carta: scegline un''altra.'
                using errcode = '23503';
        end if;
    end if;
    return new;
end;
$$;

revoke all on function public.check_card_roundup() from public, anon, authenticated;

drop trigger if exists cards_spiccioli_validi on public.cards;
create trigger cards_spiccioli_validi
    before insert or update of roundup_to_id on public.cards
    for each row execute function public.check_card_roundup();

-- ---------- privilegi ----------
-- Aggiuntivo: i grant di 20261218000000_carte.sql e di 20261219000000_sezioni_carte.sql restano. La
-- sezione degli spiccioli si sceglie e si cambia con un update; niente grant di insert, perché il
-- client non la manda in creazione.
grant update (roundup_to_id) on public.cards to authenticated;

-- ---------- verifica ----------
-- Se dopo la migration una funzione di public che non appartiene a un'estensione è eseguibile da
-- anon (assistant_add_expense esclusa), o un client può chiamare la funzione trigger nuova, o anon
-- ha un privilegio sulla colonna nuova, la migration si annulla per intero: sono le condizioni del
-- 17 dicembre.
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

    if has_column_privilege('anon', 'public.cards', 'roundup_to_id', 'SELECT,INSERT,UPDATE') then
        raise exception 'anon ha un privilegio su public.cards.roundup_to_id';
    end if;

    if has_function_privilege('authenticated', 'public.check_card_roundup()', 'EXECUTE') then
        raise exception 'funzione eseguibile da authenticated: public.check_card_roundup()';
    end if;
end;
$$;
