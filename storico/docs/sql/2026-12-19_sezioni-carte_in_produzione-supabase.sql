-- database: produzione (Supabase), da incollare nel SQL Editor di Supabase
-- copia di supabase/migrations/20261219000000_sezioni_carte.sql del 2026-12-19
-- =====================================================================================
-- Eton — sezioni sotto una carta: salvadanai e investimenti, che stanno dentro una carta di
-- pagamento e hanno un loro saldo. Due colonne nuove su cards (kind, parent_id) e le regole che le
-- rendono sicure. Idempotente e rieseguibile, additiva: il client già pubblicato non legge le
-- colonne nuove e ogni carta esistente resta una carta di pagamento senza madre. Nessuna riga di
-- dati inserita o riscritta. Le carte-fondo (Satispay, Hype) restano come sono.
-- Una carta con sezioni non archiviate non si archivia, e una sezione non si riattiva sotto una
-- madre archiviata: archiviare una sezione resta sempre possibile.
-- Il conteggio del mese non cambia: i soldi che vanno dalla madre a una sezione, e ritorno, sono
-- card_transfers, che non sono spese e non contano mai nel mese.
--
-- Dipende da 20261218000000_carte.sql per cards, card_transfers, check_expense_card() e
-- expenses.card_id, e da 20261217000000_revoca_anon.sql per la regola che nessuna funzione di
-- public è eseguibile da anon (con l'eccezione dell'assistente).
-- =====================================================================================

-- ---------- cards.kind e cards.parent_id ----------
-- kind dice che cosa è la carta: 'pagamento' (conto, carta, Satispay: quello che c'era finora) o una
-- sezione, 'risparmio' (salvadanaio) o 'investimento'. parent_id è la carta di pagamento che la
-- contiene. on delete cascade, come le FK di card_transfers: una carta non si cancella dal client
-- (nessuna policy di delete), solo con service_role o con la cancellazione dello spazio, e in quel
-- caso le sezioni vanno con la madre.
alter table public.cards add column if not exists kind text not null default 'pagamento';
alter table public.cards add column if not exists parent_id uuid null;
alter table public.cards drop constraint if exists cards_parent_id_fkey;
alter table public.cards
    add constraint cards_parent_id_fkey
    foreign key (parent_id) references public.cards (id) on delete cascade;

alter table public.cards drop constraint if exists cards_kind_valori;
alter table public.cards
    add constraint cards_kind_valori
    check (kind in ('pagamento', 'risparmio', 'investimento'));

-- Una sezione ha sempre la madre, una carta di pagamento mai.
alter table public.cards drop constraint if exists cards_sezione_con_madre;
alter table public.cards
    add constraint cards_sezione_con_madre
    check ((kind = 'pagamento') = (parent_id is null));

-- La carta principale è quella con cui si paga: una sezione non lo è.
alter table public.cards drop constraint if exists cards_sezione_non_principale;
alter table public.cards
    add constraint cards_sezione_non_principale
    check (kind = 'pagamento' or not is_primary);

-- Un fondo alimenta una carta di pagamento (la ricarica di Satispay): una sezione non ne ha uno.
alter table public.cards drop constraint if exists cards_sezione_senza_fondo;
alter table public.cards
    add constraint cards_sezione_senza_fondo
    check (kind = 'pagamento' or fund_id is null);

alter table public.cards drop constraint if exists cards_madre_diversa;
alter table public.cards
    add constraint cards_madre_diversa
    check (parent_id is distinct from id);

-- Serve al controllo della FK (cancellazione della madre) e alla lettura delle sezioni di una carta.
create index if not exists cards_parent_idx on public.cards (parent_id) where parent_id is not null;

-- ---------- la madre è valida, una carta con spese o sezioni non diventa sezione, una madre con sezioni attive non si archivia ----------
-- Non SECURITY DEFINER, come check_card_fund e check_expense_card: la lettura passa dalla RLS di chi
-- scrive, che è membro dello spazio e vede le sue carte e le sue spese. Un solo livello: la madre è
-- una carta di pagamento dello stesso spazio, non archiviata e non alimentata da un fondo. Il
-- controllo della madre vale all'inserimento, a ogni cambio di kind o parent_id e quando una sezione
-- si riattiva (una sezione attiva sotto una madre archiviata non può esistere); archiviare una
-- sezione resta sempre possibile e non lo guarda.
-- Archiviare una carta che ha sezioni non archiviate è rifiutato: le sezioni resterebbero attive sotto
-- una carta che non si vede più. Il trigger cards_before_update (handle_card_update, alfabeticamente
-- prima di questo) scatta già prima e quando archivia toglie is_primary: le due cose non si pestano,
-- questo non guarda is_primary e quello non guarda le sezioni.
-- La gara fra una spesa nuova su una carta e la conversione di quella stessa carta in sezione nello
-- stesso istante non è coperta (il controllo delle spese legge, non blocca): è accettata, la
-- conversione la fa una persona dall'interfaccia e il danno sarebbe una spesa su una sezione, che
-- il client mostra comunque.
create or replace function public.check_card_section()
returns trigger language plpgsql
set search_path = public as $$
declare
    archivia boolean := tg_op = 'UPDATE' and new.archived and not old.archived;
    solo_archivia boolean := archivia and new.kind = old.kind and new.parent_id is not distinct from old.parent_id;
begin
    if new.parent_id is not null and not coalesce(solo_archivia, false) then
        -- Chi crea, sposta o riattiva una sezione tiene la madre bloccata fino al suo commit: un'archiviazione
        -- concorrente della madre aspetta e poi vede la sezione (e la rifiuta), o arriva prima e la sezione trova la madre archiviata.
        -- Il lock richiede anche la policy di update di cards, che per un membro è la stessa della select.
        perform 1 from public.cards c
         where c.id = new.parent_id
           and c.space_id = new.space_id
           and c.kind = 'pagamento'
           and not c.archived
           and c.fund_id is null
           for share;
        if not found then
            raise exception 'La carta madre non c''è più, è archiviata, è di un altro spazio, è un fondo o è già una sezione: scegline un''altra.'
                using errcode = '23503';
        end if;
    end if;

    if archivia then
        perform 1 from public.cards c where c.parent_id = new.id and not c.archived;
        if found then
            raise exception 'Questa carta ha delle sezioni attive: archivia prima quelle, o spostale in un''altra carta.'
                using errcode = '23503';
        end if;
    end if;

    -- Solo una conversione (un update): a un insert nessuna riga può già puntare a new.id, né come
    -- carta di una spesa né come madre (le due FK).
    if tg_op = 'UPDATE' and old.kind = 'pagamento' and new.kind <> 'pagamento' then
        perform 1 from public.expenses e where e.card_id = new.id;
        if found then
            raise exception 'Questa carta ha già delle spese: una sezione non ne accetta.'
                using errcode = '23503';
        end if;

        perform 1 from public.cards c where c.parent_id = new.id;
        if found then
            raise exception 'Questa carta ha delle sezioni: non può diventare a sua volta una sezione.'
                using errcode = '23503';
        end if;
    end if;
    return new;
end;
$$;

revoke all on function public.check_card_section() from public, anon, authenticated;

drop trigger if exists cards_sezione_valida on public.cards;
create trigger cards_sezione_valida
    before insert or update of kind, parent_id, archived on public.cards
    for each row execute function public.check_card_section();

-- ---------- una spesa non si paga con una sezione ----------
-- Stessa funzione di 20261218000000_carte.sql, ricopiata per intero, più il rifiuto di una carta che
-- non è di pagamento. Il trigger expenses_carta_valida esiste già e chiama questa funzione.
create or replace function public.check_expense_card()
returns trigger language plpgsql
set search_path = public as $$
declare
    v_fondo boolean;
    v_kind  text;
begin
    if new.card_id is not null
       and (tg_op = 'INSERT' or new.card_id is distinct from old.card_id) then
        select (c.fund_id is not null), c.kind into v_fondo, v_kind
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
        if v_kind <> 'pagamento' then
            raise exception 'Questa è una sezione (salvadanaio o investimento): una spesa si paga con la carta, non con la sezione.'
                using errcode = '23503';
        end if;
    end if;
    return new;
end;
$$;

revoke all on function public.check_expense_card() from public, anon, authenticated;

-- ---------- privilegi ----------
-- Aggiuntivi: i grant di 20261218000000_carte.sql restano. Una carta esistente si può agganciare a
-- una madre (e farla tornare di pagamento) con un update: kind e parent_id sono le sole colonne nuove.
grant insert (kind, parent_id) on public.cards to authenticated;
grant update (kind, parent_id) on public.cards to authenticated;

-- ---------- verifica ----------
-- Se dopo la migration una funzione di public che non appartiene a un'estensione è eseguibile da
-- anon (assistant_add_expense esclusa), o un client può chiamare le funzioni trigger toccate qui,
-- la migration si annulla per intero: sono le condizioni del 17 dicembre.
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

    foreach v_funzione in array array[
        'public.check_card_section()',
        'public.check_expense_card()'
    ] loop
        if has_function_privilege('authenticated', v_funzione, 'EXECUTE') then
            raise exception 'funzione eseguibile da authenticated: %', v_funzione;
        end if;
    end loop;
end;
$$;
