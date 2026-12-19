-- database: produzione (Supabase), da incollare nel SQL Editor di Supabase; da lanciare dopo lo script personale delle azioni (handoff/analisi-2026-12-18/2026-12-19_azioni…); è una PROVA: alla fine annulla tutto
-- Se dopo questa prova il lancio successivo dice "current transaction is aborted", ricarica la pagina del SQL Editor e rilancia: la prova finisce con un errore voluto, e niente è stato salvato.
-- =====================================================================================
-- Eton — conversione dello storico, PROVA. Fa per intero la conversione di Satispay e Hype da fondi a
-- carte vere (carte nuove, ricariche come trasferimenti dalla Mediolanum, spese dei fondi sulle carte
-- nuove, sezioni Salvadanaio e Investimenti sotto Satispay, azioni come trasferimenti verso Investimenti,
-- sei passaggi automatici), poi legge l'esito e ANNULLA tutto: l'esito compare come messaggio d'errore
-- che comincia con «PROVA — niente è stato salvato», e il database resta com'era.
-- Il corpo è identico a quello dello script vero (2026-12-19_conversione): cambiano solo questa testa e la coda.
--
-- Cosa guardare nell'esito, righe «sezione | voce | prima | dopo»:
--   mese      il totale che l'app conta in ogni mese, prima e dopo
--   carta     il saldo di ogni carta e fondo, prima e dopo; per una carta nuova il prima è il saldo che
--             l'app mostra oggi per il suo fondo (le sezioni nuove non hanno il prima)
--   righe     quante righe ha toccato ogni tipo di modifica
--   tolte, ci pensa il passaggio automatico   ogni ricarica datata dal saldo iniziale della Mediolanum in poi:
--             tolta senza trasferimento; dice se il passaggio automatico la rifà quel giorno o se va
--             sistemata con «Allinea saldo»
--   controllo «saldo Mediolanum invariato», «saldo Satispay = riporto del fondo − ricariche tolte − azioni» e
--             «saldo Hype = riporto del fondo − ricariche tolte» devono dire ok
--
-- Dipende dagli script del 2026-12-19: sezioni-carte, passaggi-ricorrenti, carta-ricorrenti,
-- allinea-saldo, passaggi-due-settimane, più lo script personale delle azioni (tabella
-- conversione_d1_azioni): ognuno si controlla qui sotto, con il suo nome.
-- Non tocca le migration né l'app. Nessun dato personale in questo file: le righe si trovano dalla
-- struttura (fondo, ricorrente-fondo, carta).
-- =====================================================================================

begin;

-- ===== passo 0: pulizia di ciò che una prova precedente di questa sessione può aver lasciato =====
-- Gli oggetti temporanei sono della sessione, non del database: servono solo a questo script.
drop table if exists pg_temp.cd1_esito;
drop table if exists pg_temp.cd1_saldi_dopo;
drop table if exists pg_temp.cd1_mesi_dopo;
drop table if exists pg_temp.cd1_saldi_prima;
drop table if exists pg_temp.cd1_mesi_prima;
drop table if exists pg_temp.cd1_fondi;
drop table if exists pg_temp.cd1_ctx;
drop function if exists pg_temp.cd1_foto(uuid);
drop function if exists pg_temp.cd1_saldo(uuid, uuid);
drop function if exists pg_temp.cd1_riserva(text, text, uuid, jsonb);

-- ===== passo 0: prerequisiti =====
-- Con lo script incollato a mano l'ordine non è garantito dal nome del file: ogni script che serve
-- si controlla qui, con il suo nome.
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

    if not exists (
        select 1 from information_schema.columns
         where table_schema = 'public' and table_name = 'recurring_expenses' and column_name = 'card_id'
    ) then
        raise exception 'Manca lo script delle carte sulle spese ricorrenti (2026-12-19_carta-ricorrenti): lancialo prima di questo.';
    end if;

    if not exists (
        select 1 from pg_constraint
         where conrelid = to_regclass('public.card_transfers') and conname = 'card_transfers_almeno_una_carta'
    ) then
        raise exception 'Manca lo script dell''allinea saldo (2026-12-19_allinea-saldo): lancialo prima di questo.';
    end if;

    if not exists (
        select 1 from information_schema.columns
         where table_schema = 'public' and table_name = 'card_transfer_rules' and column_name = 'interval_weeks'
    ) then
        raise exception 'Manca lo script dei passaggi ogni due settimane (2026-12-19_passaggi-due-settimane): lancialo prima di questo.';
    end if;

    if to_regclass('public.conversione_d1_azioni') is null then
        raise exception 'Manca lo script personale delle azioni (handoff/analisi-2026-12-18/2026-12-19_azioni…): lancialo prima di questo.';
    end if;
end;
$$;

-- ===== passo 1: la conversione è già stata fatta? =====
-- Una riserva con almeno una riga dice che c'è già stata: rifarla duplicherebbe le carte nuove.
do $$
begin
    -- Due if annidati: la tabella può non esserci, e la seconda condizione non deve nemmeno essere preparata.
    if to_regclass('public.conversione_d1_riserva') is not null then
        if exists (select 1 from public.conversione_d1_riserva) then
            raise exception 'La conversione è già stata fatta (c''è la tabella conversione_d1_riserva): nulla è cambiato.';
        end if;
    end if;
end;
$$;

-- ===== passo 2: lo spazio =====
-- È quello con la carta principale non archiviata di nome Mediolanum: deve essercene una sola.
-- cd1_ctx è il contesto dello script: oggi (il giorno italiano), lo spazio (s), la Mediolanum (m), il
-- proprietario, il saldo iniziale della Mediolanum (m_dal); le carte nuove (sat, hype) e le sezioni
-- (inv, salv) si scrivono qui quando nascono.
create temp table cd1_ctx (oggi date, s uuid, m uuid, proprietario uuid, m_dal date,
                           sat uuid, hype uuid, inv uuid, salv uuid);

do $$
declare
    v_n int;
begin
    insert into pg_temp.cd1_ctx (oggi, s, m, proprietario, m_dal)
    select (now() at time zone 'Europe/Rome')::date, c.space_id, c.id, sp.owner_id, c.opening_balance_on
      from public.cards c
      join public.spaces sp on sp.id = c.space_id
     where c.is_primary and not c.archived and c.name = 'Mediolanum';
    get diagnostics v_n = row_count;
    if v_n <> 1 then
        raise exception 'Serve una sola carta principale non archiviata di nome Mediolanum: ne ho trovate %. Nulla è cambiato.', v_n;
    end if;
end;
$$;

-- ===== passo 3: i fondi dello spazio =====
-- Un fondo è una ricorrente con is_fund, o una a cui punta una spesa (expenses.fund_id) o una carta
-- (cards.fund_id). Il nome è quello della carta collegata, anche archiviata; senza carta, quello che
-- dice la descrizione. Ne servono due, Satispay e Hype, uno ciascuno. v è la carta-fondo vecchia (se c'è).
create temp table cd1_fondi (fondo uuid primary key, nome text, v uuid, c uuid);

do $$
declare
    v_totale int;
    v_senza_nome int;
    v_satispay int;
    v_hype int;
begin
    insert into pg_temp.cd1_fondi (fondo, v, nome)
    select r.id, k.id,
           case lower(btrim(coalesce(k.name,
                    case when r.description ilike '%satispay%' then 'Satispay'
                         when r.description ilike '%hype%' then 'Hype' end)))
                when 'satispay' then 'Satispay'
                when 'hype' then 'Hype'
           end
      from public.recurring_expenses r
      left join public.cards k on k.fund_id = r.id and k.space_id = r.space_id
     where r.space_id = (select s from pg_temp.cd1_ctx)
       and (r.is_fund
            or exists (select 1 from public.expenses e where e.fund_id = r.id and e.space_id = r.space_id)
            or exists (select 1 from public.cards c2 where c2.fund_id = r.id and c2.space_id = r.space_id));

    select count(*), count(*) filter (where nome is null),
           count(*) filter (where nome = 'Satispay'), count(*) filter (where nome = 'Hype')
      into v_totale, v_senza_nome, v_satispay, v_hype
      from pg_temp.cd1_fondi;
    if v_totale <> 2 or v_senza_nome <> 0 or v_satispay <> 1 or v_hype <> 1 then
        raise exception 'I fondi da convertire devono essere due, Satispay e Hype, uno ciascuno: ne ho trovati % (senza un nome riconosciuto: %, Satispay: %, Hype: %). Nulla è cambiato.',
            v_totale, v_senza_nome, v_satispay, v_hype;
    end if;

    -- La conversione non sa dove mettere le sezioni di una carta-fondo, né i passaggi automatici e le
    -- spese ricorrenti che la usano.
    if exists (select 1 from public.cards s where s.parent_id in (select v from pg_temp.cd1_fondi where v is not null)) then
        raise exception 'Una carta-fondo ha delle sezioni: la conversione non le sposta. Nulla è cambiato.';
    end if;
    if exists (select 1 from public.card_transfer_rules t
                where t.from_card_id in (select v from pg_temp.cd1_fondi where v is not null)
                   or t.to_card_id in (select v from pg_temp.cd1_fondi where v is not null)) then
        raise exception 'Una carta-fondo è usata da un passaggio automatico: la conversione non lo sposta. Nulla è cambiato.';
    end if;
    if exists (select 1 from public.recurring_expenses r where r.card_id in (select v from pg_temp.cd1_fondi where v is not null)) then
        raise exception 'Una spesa ricorrente esce da una carta-fondo: la conversione non la sposta. Nulla è cambiato.';
    end if;
end;
$$;

-- ===== passo 4: la foto «prima» =====
-- Per ogni mese il totale che l'app conta (le spese senza fondo: CalcoliSpese.ContaNelMese), e il
-- saldo di ogni carta (archiviate comprese) e di ogni fondo senza carta, con la regola di
-- CalcoliCarte.MovimentiDi riscritta qui in una funzione temporanea.
create function pg_temp.cd1_saldo(p_carta uuid, p_fondo uuid)
returns numeric language plpgsql as $$
declare
    v_apertura numeric := 0;
    v_dal date;
    v_saldo numeric;
begin
    if p_carta is not null then
        select c.opening_balance, c.opening_balance_on into v_apertura, v_dal
          from public.cards c where c.id = p_carta;
    end if;

    if p_fondo is not null then
        -- Con un fondo (di una carta collegata o senza carta): le ricariche (+), le spese pagate dal fondo (-)
        -- e, se c'è la carta, i suoi trasferimenti senza filtro di data.
        v_saldo := v_apertura
            + coalesce((select sum(e.amount) from public.expenses e where e.recurring_id = p_fondo and e.kind = 'expense'), 0)
            - coalesce((select sum(e.amount) from public.expenses e where e.fund_id = p_fondo and e.kind = 'expense'), 0);
        if p_carta is not null then
            v_saldo := v_saldo
                + coalesce((select sum(t.amount) from public.card_transfers t where t.to_card_id = p_carta), 0)
                - coalesce((select sum(t.amount) from public.card_transfers t where t.from_card_id = p_carta), 0);
        end if;
    else
        -- Carta normale: spese e trasferimenti dalla data del saldo iniziale.
        v_saldo := v_apertura
            + coalesce((select sum(t.amount) from public.card_transfers t
                         where t.to_card_id = p_carta and t.transferred_on >= v_dal), 0)
            - coalesce((select sum(t.amount) from public.card_transfers t
                         where t.from_card_id = p_carta and t.transferred_on >= v_dal), 0)
            - coalesce((select sum(e.amount) from public.expenses e
                         where e.card_id = p_carta and e.kind = 'expense' and e.spent_on >= v_dal), 0);
    end if;
    return v_saldo;
end;
$$;

-- Una riga per ogni carta dello spazio e per ogni fondo senza carta. La chiave è il fondo se la carta
-- ne ha uno (così Hype, prima fondo senza carta e dopo carta segnaposto, resta la stessa riga), la carta
-- altrimenti. Le sezioni si chiamano «madre > sezione».
create function pg_temp.cd1_foto(p_spazio uuid)
returns table (chiave uuid, nome text, saldo numeric) language plpgsql as $$
begin
    return query
    select coalesce(c.fund_id, c.id),
           case when c.parent_id is null then c.name
                else (select p.name from public.cards p where p.id = c.parent_id) || ' > ' || c.name end,
           pg_temp.cd1_saldo(c.id, c.fund_id)
      from public.cards c
     where c.space_id = p_spazio
    union all
    select r.id, f.nome, pg_temp.cd1_saldo(null, r.id)
      from public.recurring_expenses r
      join pg_temp.cd1_fondi f on f.fondo = r.id
     where r.space_id = p_spazio
       and not exists (select 1 from public.cards c where c.fund_id = r.id);
end;
$$;

create temp table cd1_mesi_prima as
select to_char(e.spent_on, 'YYYY-MM') as mese,
       coalesce(sum(e.amount) filter (where e.kind = 'expense' and e.fund_id is null), 0) as totale
  from public.expenses e
 where e.space_id = (select s from pg_temp.cd1_ctx)
 group by 1;

create temp table cd1_saldi_prima as
select * from pg_temp.cd1_foto((select s from pg_temp.cd1_ctx));

-- ===== passo 5: la riserva =====
-- Ogni modifica dei passi seguenti scrive prima qui com'era la riga (prima = la riga intera; null
-- per le righe create): lo script «indietro» legge questa tabella. Nessuna policy e nessun privilegio
-- ai client: la legge solo chi lancia lo script.
create table if not exists public.conversione_d1_riserva (
    n         bigserial primary key,
    tipo      text not null,
    tabella   text not null,
    id        uuid not null,
    prima     jsonb null,
    creata_il timestamptz not null default now()
);
alter table public.conversione_d1_riserva enable row level security;
revoke all on public.conversione_d1_riserva from anon, authenticated;
revoke all on sequence public.conversione_d1_riserva_n_seq from anon, authenticated;

create function pg_temp.cd1_riserva(p_tipo text, p_tabella text, p_id uuid, p_prima jsonb)
returns void language plpgsql as $$
begin
    insert into public.conversione_d1_riserva (tipo, tabella, id, prima)
    values (p_tipo, p_tabella, p_id, p_prima);
end;
$$;

-- ===== passo 6: per ogni fondo, la carta vera =====
-- Per ogni fondo F (nome N, carta-fondo vecchia V se c'è): una carta nuova C; V si archivia (se non c'è,
-- una segnaposto archiviata collegata a F, perché l'elenco non mostri più F come fondo a sé); le ricariche
-- diventano trasferimenti dalla Mediolanum a C; le spese di F e i trasferimenti di V passano a C; F finisce.
-- C parte da zero nel giorno più vecchio fra la prima ricarica di F, la prima spesa di F e il primo
-- trasferimento di V (senza nessuna di queste date, oggi): per una carta senza fondo l'app conta spese e
-- trasferimenti solo dal giorno del saldo iniziale (CalcoliCarte.cs:219 e :225), così il saldo di C
-- coincide col riporto del fondo di oggi e la scheda della carta mostra tutto lo storico.
-- Le ricariche dal saldo iniziale della Mediolanum in poi si tolgono senza trasferimento (ci pensa il passaggio automatico).
do $$
declare
    ctx record;
    rec_f record;
    rec_o record;
    rec_x record;
    v_d date;
    v_ultima date;
    v_c uuid;
    v_seg uuid;
    v_t uuid;
begin
    select * into ctx from pg_temp.cd1_ctx;

    -- Le ricariche datate dal giorno del saldo iniziale della Mediolanum in poi non diventano trasferimenti: dalla
    -- Mediolanum cambierebbero il suo saldo di oggi. Si tolgono dalle spese con la riga intera in riserva
    -- ('ricarica_tolta'); al loro posto ci pensa il passaggio automatico del passo 9, dal suo giorno d'inizio.
    for rec_o in select o.*
                   from public.expenses o
                   join pg_temp.cd1_fondi f on f.fondo = o.recurring_id
                  where o.space_id = ctx.s and o.spent_on >= ctx.m_dal
                  order by o.spent_on, o.id loop
        perform pg_temp.cd1_riserva('ricarica_tolta', 'expenses', rec_o.id, to_jsonb(rec_o));
        delete from public.expenses where id = rec_o.id;
    end loop;

    -- Rete: dopo il giro qui sopra nessuna ricarica resta dal saldo iniziale della Mediolanum in poi.
    if exists (select 1
                 from public.expenses o
                 join pg_temp.cd1_fondi f on f.fondo = o.recurring_id
                where o.space_id = ctx.s and o.spent_on >= ctx.m_dal) then
        raise exception 'Una ricarica è datata dal giorno del saldo iniziale della Mediolanum in poi: la conversione cambierebbe il suo saldo di oggi. Nulla è cambiato.';
    end if;

    for rec_f in select * from pg_temp.cd1_fondi order by nome loop
        -- Il giorno d'inizio; l'ultima ricarica serve a far finire il fondo.
        select coalesce(least(
                   (select min(e.spent_on) from public.expenses e
                     where e.recurring_id = rec_f.fondo or e.fund_id = rec_f.fondo),
                   (select min(t.transferred_on) from public.card_transfers t
                     where t.from_card_id = rec_f.v or t.to_card_id = rec_f.v)), ctx.oggi),
               (select max(e.spent_on) from public.expenses e where e.recurring_id = rec_f.fondo)
          into v_d, v_ultima;

        insert into public.cards (space_id, created_by, name, opening_balance, opening_balance_on, kind)
        values (ctx.s, ctx.proprietario, rec_f.nome, 0, v_d, 'pagamento')
        returning id into v_c;
        perform pg_temp.cd1_riserva('carta_nuova', 'cards', v_c, null);
        update pg_temp.cd1_fondi set c = v_c where fondo = rec_f.fondo;
        update pg_temp.cd1_ctx
           set sat = case when rec_f.nome = 'Satispay' then v_c else sat end,
               hype = case when rec_f.nome = 'Hype' then v_c else hype end;

        if rec_f.v is null then
            insert into public.cards (space_id, created_by, name, opening_balance, opening_balance_on, archived, fund_id)
            values (ctx.s, ctx.proprietario, rec_f.nome, 0, v_d, true, rec_f.fondo)
            returning id into v_seg;
            perform pg_temp.cd1_riserva('carta_segnaposto', 'cards', v_seg, null);
        elsif exists (select 1 from public.cards k where k.id = rec_f.v and not k.archived) then
            perform pg_temp.cd1_riserva('carta_archiviata', 'cards', rec_f.v,
                                        (select to_jsonb(k) from public.cards k where k.id = rec_f.v));
            update public.cards set archived = true where id = rec_f.v;
        end if;

        -- Ogni ricarica diventa un trasferimento dalla Mediolanum alla carta nuova, e sparisce dalle spese.
        for rec_o in select * from public.expenses where recurring_id = rec_f.fondo order by spent_on, id loop
            perform pg_temp.cd1_riserva('spesa_tolta', 'expenses', rec_o.id, to_jsonb(rec_o));
            insert into public.card_transfers (space_id, from_card_id, to_card_id, amount, transferred_on, note, created_by)
            values (ctx.s, ctx.m, v_c, rec_o.amount, rec_o.spent_on, 'Ricarica', rec_o.paid_by)
            returning id into v_t;
            perform pg_temp.cd1_riserva('trasferimento_nuovo', 'card_transfers', v_t, null);
            delete from public.expenses where id = rec_o.id;
        end loop;

        -- Le spese pagate dal fondo passano alla carta nuova.
        for rec_x in select * from public.expenses where fund_id = rec_f.fondo order by spent_on, id loop
            perform pg_temp.cd1_riserva('spesa_spostata', 'expenses', rec_x.id, to_jsonb(rec_x));
            update public.expenses set fund_id = null, card_id = v_c where id = rec_x.id;
        end loop;

        -- I trasferimenti della carta-fondo vecchia passano alla carta nuova (card_transfers non ha trigger di update).
        for rec_x in select * from public.card_transfers
                      where from_card_id = rec_f.v or to_card_id = rec_f.v order by transferred_on, id loop
            perform pg_temp.cd1_riserva('trasferimento_spostato', 'card_transfers', rec_x.id, to_jsonb(rec_x));
            update public.card_transfers
               set from_card_id = case when from_card_id = rec_f.v then v_c else from_card_id end,
                   to_card_id   = case when to_card_id   = rec_f.v then v_c else to_card_id end
             where id = rec_x.id;
        end loop;

        -- Il fondo finisce nell'ultimo giorno in cui ha ricaricato (is_fund resta com'è).
        perform pg_temp.cd1_riserva('ricorrente_finita', 'recurring_expenses', rec_f.fondo,
                                    (select to_jsonb(r) from public.recurring_expenses r where r.id = rec_f.fondo));
        update public.recurring_expenses set ends_on = coalesce(v_ultima, ctx.oggi - 1) where id = rec_f.fondo;
    end loop;
end;
$$;

-- ===== passo 7: le sezioni sotto la nuova Satispay =====
-- Salvadanaio (risparmio) e Investimenti (investimento), con saldo zero dal giorno d'inizio di Satispay.
do $$
declare
    ctx record;
    v_id uuid;
begin
    select * into ctx from pg_temp.cd1_ctx;

    insert into public.cards (space_id, created_by, name, opening_balance, opening_balance_on, kind, parent_id)
    select ctx.s, ctx.proprietario, 'Salvadanaio', 0, k.opening_balance_on, 'risparmio', k.id
      from public.cards k where k.id = ctx.sat
    returning id into v_id;
    perform pg_temp.cd1_riserva('carta_nuova', 'cards', v_id, null);
    update pg_temp.cd1_ctx set salv = v_id;

    insert into public.cards (space_id, created_by, name, opening_balance, opening_balance_on, kind, parent_id)
    select ctx.s, ctx.proprietario, 'Investimenti', 0, k.opening_balance_on, 'investimento', k.id
      from public.cards k where k.id = ctx.sat
    returning id into v_id;
    perform pg_temp.cd1_riserva('carta_nuova', 'cards', v_id, null);
    update pg_temp.cd1_ctx set inv = v_id;
end;
$$;

-- ===== passo 8: gli acquisti di azioni =====
-- Per ogni descrizione di conversione_d1_azioni, la spesa dello spazio con quella descrizione
-- (maiuscole e spazi non contano) deve essere una sola. Diventa un trasferimento da Satispay a
-- Investimenti, con la descrizione come nota (resta nel database, non negli script), e la spesa sparisce.
do $$
declare
    ctx record;
    rec_a record;
    rec_e record;
    v_t uuid;
begin
    select * into ctx from pg_temp.cd1_ctx;

    for rec_a in select descrizione from public.conversione_d1_azioni order by descrizione loop
        begin
            select * into strict rec_e
              from public.expenses e
             where e.space_id = ctx.s and e.kind = 'expense'
               and lower(btrim(e.description)) = lower(btrim(rec_a.descrizione));
        exception when no_data_found or too_many_rows then
            raise exception 'Una delle spese indicate come azioni non c''è o non è unica: nulla è cambiato.';
        end;

        perform pg_temp.cd1_riserva('spesa_tolta', 'expenses', rec_e.id, to_jsonb(rec_e));
        insert into public.card_transfers (space_id, from_card_id, to_card_id, amount, transferred_on, note, created_by)
        values (ctx.s, ctx.sat, ctx.inv, rec_e.amount, rec_e.spent_on, rec_e.description, rec_e.paid_by)
        returning id into v_t;
        perform pg_temp.cd1_riserva('trasferimento_nuovo', 'card_transfers', v_t, null);
        delete from public.expenses where id = rec_e.id;
    end loop;
end;
$$;

-- ===== passo 9: i passaggi automatici veri =====
-- Sei regole, tutte con inizio oggi (nessun arretrato: l'app genera da oggi in avanti). Quella di
-- Hype è ogni due sabati e il ritmo lo fissa il sabato 2026-12-05: l'inizio è il primo giorno di quella
-- serie (a passi di 14 giorni) che cade oggi o dopo.
do $$
declare
    ctx record;
    rec_r record;
    v_id uuid;
begin
    select * into ctx from pg_temp.cd1_ctx;

    for rec_r in
        select * from (values
            (ctx.m,   ctx.sat,  'rabbocco', 200::numeric, 'mensile',     13::smallint, null::smallint, 1::smallint, null::text,       ctx.oggi),
            (ctx.m,   ctx.sat,  'fisso',     60::numeric, 'mensile',     15::smallint, null::smallint, 1::smallint, null::text,       ctx.oggi),
            (ctx.sat, ctx.inv,  'fisso',     30::numeric, 'mensile',     16::smallint, null::smallint, 1::smallint, 'Balanced',       ctx.oggi),
            (ctx.sat, ctx.inv,  'fisso',     30::numeric, 'mensile',     16::smallint, null::smallint, 1::smallint, 'Global Equity',  ctx.oggi),
            (ctx.sat, ctx.salv, 'fisso',     10::numeric, 'settimanale', null::smallint, 1::smallint,  1::smallint, null::text,       ctx.oggi),
            (ctx.m,   ctx.hype, 'fisso',    175::numeric, 'settimanale', null::smallint, 6::smallint,  2::smallint, null::text,
                (date '2026-12-05' + 14 * greatest(0, ceil((ctx.oggi - date '2026-12-05')::numeric / 14))::int))
        ) as t (da_carta, a_carta, modo, importo, cadenza, giorno_mese, giorno_settimana, intervallo, nota, inizio)
    loop
        insert into public.card_transfer_rules
            (space_id, created_by, from_card_id, to_card_id, mode, amount, cadence, day_of_month, weekday, interval_weeks, starts_on, note)
        values
            (ctx.s, ctx.proprietario, rec_r.da_carta, rec_r.a_carta, rec_r.modo, rec_r.importo, rec_r.cadenza,
             rec_r.giorno_mese, rec_r.giorno_settimana, rec_r.intervallo, rec_r.inizio, rec_r.nota)
        returning id into v_id;
        perform pg_temp.cd1_riserva('regola_nuova', 'card_transfer_rules', v_id, null);
    end loop;
end;
$$;

-- ===== passo 10: la foto «dopo» e l'esito =====
-- Le stesse funzioni di prima, e una tabella di esito: mesi, carte (per una carta nuova il prima è il
-- saldo del suo fondo di oggi), righe toccate per tipo di riserva, e tre controlli sui saldi.
create temp table cd1_mesi_dopo as
select to_char(e.spent_on, 'YYYY-MM') as mese,
       coalesce(sum(e.amount) filter (where e.kind = 'expense' and e.fund_id is null), 0) as totale
  from public.expenses e
 where e.space_id = (select s from pg_temp.cd1_ctx)
 group by 1;

create temp table cd1_saldi_dopo as
select * from pg_temp.cd1_foto((select s from pg_temp.cd1_ctx));

create temp table cd1_esito (n serial primary key, sezione text, voce text, prima text, dopo text);

insert into pg_temp.cd1_esito (sezione, voce, prima, dopo)
select 'mese', coalesce(p.mese, d.mese),
       to_char(coalesce(p.totale, 0), 'FM999999990.00'),
       to_char(coalesce(d.totale, 0), 'FM999999990.00')
  from pg_temp.cd1_mesi_prima p
  full join pg_temp.cd1_mesi_dopo d on d.mese = p.mese
 order by 2;

insert into pg_temp.cd1_esito (sezione, voce, prima, dopo)
select 'carta',
       q.nome || coalesce(
           (select case r.tipo when 'carta_nuova' then ' (nuova)'
                               when 'carta_segnaposto' then ' (segnaposto)'
                               else ' (archiviata)' end
              from public.conversione_d1_riserva r
              join public.cards k on k.id = r.id
             where r.tabella = 'cards'
               and r.tipo in ('carta_nuova', 'carta_segnaposto', 'carta_archiviata')
               and coalesce(k.fund_id, k.id) = q.chiave
             limit 1), ''),
       coalesce(to_char(q.prima, 'FM999999990.00'), ''),
       coalesce(to_char(q.dopo, 'FM999999990.00'), '')
  from (select coalesce(d.chiave, p.chiave) as chiave,
               coalesce(d.nome, p.nome) as nome,
               coalesce(p.saldo, (select pp.saldo from pg_temp.cd1_saldi_prima pp join pg_temp.cd1_fondi f on f.fondo = pp.chiave where f.c = d.chiave)) as prima,
               d.saldo as dopo
          from pg_temp.cd1_saldi_prima p
          full join pg_temp.cd1_saldi_dopo d on d.chiave = p.chiave) q
 order by 2;

insert into pg_temp.cd1_esito (sezione, voce, prima, dopo)
select 'righe', t.tipo, '', (select count(*) from public.conversione_d1_riserva r where r.tipo = t.tipo)::text
  from (values ('carta_nuova'), ('carta_archiviata'), ('carta_segnaposto'), ('ricorrente_finita'),
               ('spesa_tolta'), ('ricarica_tolta'), ('spesa_spostata'), ('trasferimento_nuovo'),
               ('trasferimento_spostato'), ('regola_nuova')) as t (tipo);

-- Le ricariche tolte senza trasferimento: data e importo, e se il passaggio automatico nuovo verso la stessa carta
-- cade quel giorno (dal suo inizio, con la regola di CalcoliPassaggi.Date). Se no, va sistemata con «Allinea saldo».
insert into pg_temp.cd1_esito (sezione, voce, prima, dopo)
select 'tolte, ci pensa il passaggio automatico',
       f.nome || ' ' || to_char(q.giorno, 'YYYY-MM-DD'),
       to_char(q.importo, 'FM999999990.00'),
       case when exists (select 1
                           from public.card_transfer_rules g
                          cross join lateral (select g.starts_on
                                 + ((g.weekday - extract(isodow from g.starts_on)::int + 7) % 7) as primo) s
                          where g.to_card_id = f.c   -- carta nata al passo 6: le sue regole sono quelle del passo 9
                            and q.giorno >= g.starts_on
                            and ((g.cadence = 'mensile'
                                  and extract(day from q.giorno)
                                      = least(g.day_of_month,
                                              extract(day from (date_trunc('month', q.giorno) + interval '1 month - 1 day'))))
                              or (g.cadence = 'settimanale'
                                  and q.giorno >= s.primo
                                  and (q.giorno - s.primo) % (7 * g.interval_weeks) = 0)))
            then 'il passaggio automatico la rifà quel giorno'
            else 'nessun passaggio automatico quel giorno: sistemala con Allinea saldo' end
  from (select r.n, (r.prima ->> 'recurring_id')::uuid as fondo, (r.prima ->> 'spent_on')::date as giorno,
               (r.prima ->> 'amount')::numeric as importo
          from public.conversione_d1_riserva r where r.tipo = 'ricarica_tolta') q
  join pg_temp.cd1_fondi f on f.fondo = q.fondo
 order by q.n;

insert into pg_temp.cd1_esito (sezione, voce, prima, dopo)
select 'controllo', t.voce, '', case when coalesce(t.ok, false) then 'ok' else 'KO' end
  from pg_temp.cd1_ctx x,
       lateral (values
           ('saldo Mediolanum invariato',
            (select p.saldo from pg_temp.cd1_saldi_prima p where p.chiave = x.m)
              = (select d.saldo from pg_temp.cd1_saldi_dopo d where d.chiave = x.m)),
           ('saldo Satispay = riporto del fondo − ricariche tolte − azioni',
            (select d.saldo from pg_temp.cd1_saldi_dopo d where d.chiave = x.sat)
              = (select p.saldo from pg_temp.cd1_saldi_prima p join pg_temp.cd1_fondi f on f.fondo = p.chiave where f.c = x.sat)
                - (select coalesce(sum((r.prima ->> 'amount')::numeric), 0)
                     from public.conversione_d1_riserva r
                     join pg_temp.cd1_fondi f on f.fondo = (r.prima ->> 'recurring_id')::uuid
                    where r.tipo = 'ricarica_tolta' and r.prima ->> 'kind' = 'expense' and f.c = x.sat)
                - (select coalesce(sum(t2.amount), 0) from public.card_transfers t2 where t2.to_card_id = x.inv)),
           ('saldo Hype = riporto del fondo − ricariche tolte',
            (select d.saldo from pg_temp.cd1_saldi_dopo d where d.chiave = x.hype)
              = (select p.saldo from pg_temp.cd1_saldi_prima p join pg_temp.cd1_fondi f on f.fondo = p.chiave where f.c = x.hype)
                - (select coalesce(sum((r.prima ->> 'amount')::numeric), 0)
                     from public.conversione_d1_riserva r
                     join pg_temp.cd1_fondi f on f.fondo = (r.prima ->> 'recurring_id')::uuid
                    where r.tipo = 'ricarica_tolta' and r.prima ->> 'kind' = 'expense' and f.c = x.hype))
       ) as t (voce, ok);
-- ===== fine del corpo comune =====

-- ===== coda della prova: legge l'esito e annulla tutto =====
-- L'eccezione garantisce l'annullamento anche se l'editor non rispettasse il rollback.
do $$
declare
    v_testo text;
begin
    select 'PROVA — niente è stato salvato, il database è com''era.' || E'\n'
           || string_agg(e.sezione || ' | ' || e.voce || ' | ' || e.prima || ' | ' || e.dopo, E'\n' order by e.n)
      into v_testo
      from pg_temp.cd1_esito e;
    raise exception '%', v_testo;
end;
$$;

rollback;
