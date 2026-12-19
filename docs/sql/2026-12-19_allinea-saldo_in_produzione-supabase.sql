-- database: produzione (Supabase), da incollare nel SQL Editor di Supabase; da lanciare dopo 2026-12-19_carta-ricorrenti
-- copia di supabase/migrations/20261219300000_allinea_saldo.sql del 2026-12-19
-- =====================================================================================
-- Eton — allinea saldo: un trasferimento può uscire da una carta verso «fuori» (to_card_id null),
-- come già può entrare da fuori (from_card_id null). Serve all'«allinea saldo»: se il saldo vero è
-- più basso di quello di Eton, la differenza esce verso fuori. Almeno una delle due carte c'è sempre.
-- Un passaggio automatico (rule_id) non va mai da o verso fuori, nemmeno per service_role.
-- Idempotente e rieseguibile, additiva. Nessuna riga di dati inserita o riscritta.
--
-- Dipende da 20261218000000_carte.sql per card_transfers e check_card_transfer(), da
-- 20261219100000_passaggi_ricorrenti.sql per card_transfers.rule_id e rule_period (e per la policy
-- restrittiva card_transfers_insert_regola, che già rifiuta un trasferimento di regola verso fuori:
-- r.to_card_id = card_transfers.to_card_id con null non è vero), e da
-- 20261217000000_revoca_anon.sql per la regola che nessuna funzione di public è eseguibile da anon
-- (con l'eccezione dell'assistente).
-- Va eseguito dopo 2026-12-19_carta-ricorrenti (20261219200000_carta_ricorrenti.sql): non ne usa
-- nulla, ma è l'ordine di lancio deciso per gli script del 2026-12-19, e il controllo dei
-- prerequisiti lo fa rispettare.
--
-- Ordine di pubblicazione: il client già pubblicato legge to_card_id come sempre presente, quindi un
-- trasferimento verso fuori farebbe fallire la sua lettura. Questo script va lanciato PRIMA di
-- pubblicare l'app nuova: finché l'app nuova non c'è, nessuno può creare trasferimenti verso fuori
-- (solo l'app nuova li crea), e il client già pubblicato continua a leggere solo righe con
-- to_card_id valorizzato.
-- =====================================================================================

-- ---------- prerequisiti ----------
-- Con le migration di Supabase l'ordine è garantito dal nome del file; con lo script incollato a mano
-- no. Il controllo fa rispettare l'ordine di lancio dopo lo script delle carte sulle ricorrenti.
do $$
begin
    if not exists (
        select 1 from information_schema.columns
         where table_schema = 'public' and table_name = 'recurring_expenses' and column_name = 'card_id'
    ) then
        raise exception 'Manca lo script delle carte sulle spese ricorrenti (2026-12-19_carta-ricorrenti): lancialo prima di questo.';
    end if;
end;
$$;

-- ---------- card_transfers.to_card_id può essere null ----------
alter table public.card_transfers alter column to_card_id drop not null;

-- Un trasferimento ha sempre almeno una carta: da fuori verso fuori non ha senso. La coppia (null, null)
-- la rifiuta già anche card_transfers_carte_diverse: questo vincolo esiste per dire il motivo col suo nome.
alter table public.card_transfers drop constraint if exists card_transfers_almeno_una_carta;
alter table public.card_transfers
    add constraint card_transfers_almeno_una_carta check (from_card_id is not null or to_card_id is not null);

-- Un passaggio automatico va sempre fra due carte, mai da o verso fuori. La policy
-- card_transfers_insert_regola lo impedisce a chi scrive col ruolo authenticated; il vincolo vale
-- anche per service_role, che la RLS non la passa.
alter table public.card_transfers drop constraint if exists card_transfers_regola_fra_carte;
alter table public.card_transfers
    add constraint card_transfers_regola_fra_carte
    check (rule_id is null or (from_card_id is not null and to_card_id is not null));

-- L'indice card_transfers_to_idx (to_card_id) resta com'è: un indice su una colonna ora nullable
-- indicizza anche i null, senza danno.

-- ---------- le carte del trasferimento sono valide ----------
-- Non SECURITY DEFINER: chi scrive è membro dello spazio e vede le sue carte.
-- Due cose cambiano rispetto a 20261218000000_carte.sql. La carta di arrivo si controlla solo se c'è
-- (to_card_id null = il trasferimento esce verso fuori). E un trasferimento verso fuori non può
-- partire da una carta-fondo: il suo saldo è quello del fondo, un'uscita non lo farebbe scendere.
-- Il «da fuori» verso una carta-fondo resta permesso come prima.
create or replace function public.check_card_transfer()
returns trigger language plpgsql
set search_path = public as $$
declare
    v_fondo uuid;
begin
    if new.to_card_id is not null then
        perform 1 from public.cards c
         where c.id = new.to_card_id and c.space_id = new.space_id and not c.archived;
        if not found then
            raise exception 'La carta di arrivo non c''è più, è archiviata o non è di questo spazio: scegline un''altra.'
                using errcode = '23503';
        end if;
    end if;

    if new.from_card_id is not null then
        select c.fund_id into v_fondo
          from public.cards c
         where c.id = new.from_card_id and c.space_id = new.space_id and not c.archived;
        if not found then
            raise exception 'La carta di partenza non c''è più, è archiviata o non è di questo spazio: scegline un''altra.'
                using errcode = '23503';
        end if;

        if new.to_card_id is null and v_fondo is not null then
            raise exception 'Questa carta è alimentata da un fondo: il suo saldo è quello del fondo, non si allinea.'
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

-- ---------- verifica ----------
-- Se dopo la migration una funzione di public che non appartiene a un'estensione è eseguibile da
-- anon (assistant_add_expense esclusa), o anon ha un privilegio su card_transfers, o un client può
-- chiamare la funzione trigger, la migration si annulla per intero: sono le condizioni del 17 dicembre.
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

    if has_table_privilege('anon', 'public.card_transfers', 'SELECT,INSERT,UPDATE,DELETE')
       or has_any_column_privilege('anon', 'public.card_transfers', 'SELECT,INSERT,UPDATE') then
        raise exception 'anon ha un privilegio su public.card_transfers';
    end if;

    if has_function_privilege('authenticated', 'public.check_card_transfer()', 'EXECUTE') then
        raise exception 'funzione eseguibile da authenticated: public.check_card_transfer()';
    end if;
end;
$$;
