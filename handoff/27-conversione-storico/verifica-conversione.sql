-- database: Supabase locale (contenitore supabase_db_Eton) - da lanciare DOPO lo script vero della conversione (docs/sql/2026-12-19_conversione_in_produzione-supabase.sql) sullo stato finto
-- Senza accenti per attraversare il terminale Windows e psql nel container Linux.
-- Scrive solo dentro una transazione che finisce in rollback: nessun dato resta. Ogni riga e "controllo | esito": tutte devono dire ok.
-- docker exec -i supabase_db_Eton psql -U postgres -d postgres -v ON_ERROR_STOP=1 -f - < G:/Sviluppo/Eton/handoff/27-conversione-storico/verifica-conversione.sql
-- Si puo lanciare due volte di fila: da' lo stesso esito.
-- Ids dello stato finto (stato-finto.sql): spazio b1, utente a1, Mediolanum c1, carta-fondo Satispay c2,
-- fondi f1 (Satispay) e f2 (Hype), trasferimento da fuori d01, spese e01..e0f.

begin;

create temp table esiti (controllo text, esito text);

do $$
begin
    if to_regclass('public.conversione_d1_riserva') is null then
        raise exception 'Lancia prima lo script vero della conversione sullo stato finto: manca conversione_d1_riserva.';
    end if;
end;
$$;

-- Le carte nuove e le sezioni, trovate dalla struttura.
create temp table k as
select (select c.id from public.cards c where c.space_id = '00000000-0000-0000-0027-0000000000b1'
           and c.name = 'Satispay' and not c.archived and c.fund_id is null and c.parent_id is null order by c.id limit 1) as sat,
       (select c.id from public.cards c where c.space_id = '00000000-0000-0000-0027-0000000000b1'
           and c.name = 'Hype' and not c.archived and c.fund_id is null and c.parent_id is null order by c.id limit 1) as hype,
       (now() at time zone 'Europe/Rome')::date as oggi;
alter table k add column inv uuid, add column salv uuid;
update k set inv = (select c.id from public.cards c where c.parent_id = k.sat and c.name = 'Investimenti' order by c.id limit 1),
             salv = (select c.id from public.cards c where c.parent_id = k.sat and c.name = 'Salvadanaio' order by c.id limit 1);

-- ---------- punto 1: le carte ----------
insert into esiti
select '01a carta nuova Satispay: una sola, attiva, senza fondo, saldo 0 dal giorno piu vecchio (2026-08-25, il trasferimento da fuori)',
       case when (select count(*) from public.cards c where c.space_id = '00000000-0000-0000-0027-0000000000b1'
                     and c.name = 'Satispay' and not c.archived and c.fund_id is null and c.parent_id is null
                     and c.opening_balance = 0 and c.opening_balance_on = '2026-08-25') = 1
            then 'ok' else 'KO' end;

insert into esiti
select '01b carta nuova Hype: una sola, attiva, senza fondo, saldo 0 dal giorno piu vecchio (2026-09-30, la spesa del fondo)',
       case when (select count(*) from public.cards c where c.space_id = '00000000-0000-0000-0027-0000000000b1'
                     and c.name = 'Hype' and not c.archived and c.fund_id is null and c.parent_id is null
                     and c.opening_balance = 0 and c.opening_balance_on = '2026-09-30') = 1
            then 'ok' else 'KO' end;

insert into esiti
select '01c vecchia carta-fondo Satispay: archiviata, non cancellata, ancora sul suo fondo',
       case when exists (select 1 from public.cards c where c.id = '00000000-0000-0000-0027-0000000000c2'
                            and c.archived and c.fund_id = '00000000-0000-0000-0027-0000000000f1')
            then 'ok' else 'KO' end;

insert into esiti
select '01d Hype: carta segnaposto archiviata col fund_id',
       case when (select count(*) from public.cards c where c.fund_id = '00000000-0000-0000-0027-0000000000f2'
                     and c.archived and c.name = 'Hype') = 1
            then 'ok' else 'KO' end;

insert into esiti
select '01e le due ricorrenti-fondo: ends_on valorizzato (all''ultima ricarica) e is_fund ancora true',
       case when (select count(*) from public.recurring_expenses r
                   where r.is_fund
                     and ((r.id = '00000000-0000-0000-0027-0000000000f1' and r.ends_on = '2026-11-27')
                       or (r.id = '00000000-0000-0000-0027-0000000000f2' and r.ends_on = '2026-11-14'))) = 2
            then 'ok' else 'KO' end;

-- ---------- punto 2: ricariche, spese dei fondi, trasferimento manuale ----------
insert into esiti
select '02a nessuna occorrenza delle ricorrenti-fondo resta in expenses',
       case when not exists (select 1 from public.expenses e where e.recurring_id in
                (select r.id from public.recurring_expenses r where r.is_fund and r.space_id = '00000000-0000-0000-0027-0000000000b1'))
            then 'ok' else 'KO' end;

insert into esiti
select '02b trasferimenti Mediolanum -> carta nuova: 3 per Satispay e 2 per Hype',
       case when (select count(*) from public.card_transfers t where t.from_card_id = '00000000-0000-0000-0027-0000000000c1'
                     and t.to_card_id = (select sat from k) and t.note = 'Ricarica') = 3
             and (select count(*) from public.card_transfers t where t.from_card_id = '00000000-0000-0000-0027-0000000000c1'
                     and t.to_card_id = (select hype from k) and t.note = 'Ricarica') = 2
            then 'ok' else 'KO' end;

-- Stesse date e importi delle occorrenze tolte, lette dalla riserva (in entrambi i versi).
insert into esiti
with tolte as (
    select (r.prima ->> 'spent_on')::date as giorno, (r.prima ->> 'amount')::numeric as importo,
           case (r.prima ->> 'recurring_id')::uuid
               when '00000000-0000-0000-0027-0000000000f1' then (select sat from k)
               else (select hype from k) end as carta
      from public.conversione_d1_riserva r
     where r.tipo = 'spesa_tolta' and r.prima ->> 'recurring_id' is not null),
trasf as (
    select t.transferred_on as giorno, t.amount as importo, t.to_card_id as carta
      from public.card_transfers t
     where t.from_card_id = '00000000-0000-0000-0027-0000000000c1' and t.note = 'Ricarica')
select '02c trasferimenti di ricarica = occorrenze tolte (stesse date e importi)',
       case when (select count(*) from (select * from tolte except select * from trasf) a) = 0
             and (select count(*) from (select * from trasf except select * from tolte) b) = 0
             and (select count(*) from tolte) = 5
            then 'ok' else 'KO' end;

insert into esiti
select '02d nessuna spesa con fund_id nello spazio',
       case when not exists (select 1 from public.expenses e where e.space_id = '00000000-0000-0000-0027-0000000000b1' and e.fund_id is not null)
            then 'ok' else 'KO' end;

insert into esiti
select '02e le quattro spese dei fondi hanno la carta nuova (Satispay e06 e07, Hype e08 e09)',
       case when (select count(*) from public.expenses e
                   where (e.id in ('00000000-0000-0000-0027-000000000e06', '00000000-0000-0000-0027-000000000e07') and e.card_id = (select sat from k))
                      or (e.id in ('00000000-0000-0000-0027-000000000e08', '00000000-0000-0000-0027-000000000e09') and e.card_id = (select hype from k))) = 4
            then 'ok' else 'KO' end;

insert into esiti
select '02f il trasferimento manuale da fuori punta alla nuova Satispay',
       case when exists (select 1 from public.card_transfers t where t.id = '00000000-0000-0000-0027-000000000d01'
                            and t.from_card_id is null and t.to_card_id = (select sat from k))
            then 'ok' else 'KO' end;

insert into esiti
select '02g le ricariche dal saldo iniziale della Mediolanum in poi (e0e, e0f): sparite da expenses, in riserva come ricarica_tolta con la riga intera, senza trasferimento',
       case when not exists (select 1 from public.expenses e
                              where e.id in ('00000000-0000-0000-0027-000000000e0e', '00000000-0000-0000-0027-000000000e0f'))
             and (select count(*) from public.conversione_d1_riserva r where r.tipo = 'ricarica_tolta') = 2
             and (select count(*) from public.conversione_d1_riserva r
                   cross join lateral jsonb_populate_record(null::public.expenses, r.prima) x
                  join (values ('00000000-0000-0000-0027-000000000e0e'::uuid, 150::numeric, date '2026-12-12',
                                '00000000-0000-0000-0027-0000000000f1'::uuid, 'Satispay'),
                               ('00000000-0000-0000-0027-000000000e0f'::uuid, 120::numeric, date '2026-12-19',
                                '00000000-0000-0000-0027-0000000000f2'::uuid, 'Hype'))
                       as a (id, importo, giorno, fondo, descrizione)
                    on a.id = r.id and x.id = a.id and x.amount = a.importo and x.spent_on = a.giorno
                   and x.recurring_id = a.fondo and x.description = a.descrizione
                  where r.tipo = 'ricarica_tolta' and x.recurring_period = '2026-12-01'
                    and x.paid_by = '00000000-0000-0000-0027-0000000000a1') = 2
             and not exists (select 1 from public.card_transfers t
                              where t.space_id = '00000000-0000-0000-0027-0000000000b1'
                                and t.transferred_on >= '2026-12-10' and t.note = 'Ricarica')
            then 'ok' else 'KO' end;

-- ---------- punto 3: sezioni e azioni ----------
insert into esiti
select '03a sezioni Salvadanaio (risparmio) e Investimenti (investimento) sotto la nuova Satispay, saldo 0 dal suo giorno',
       case when (select count(*) from public.cards c, public.cards m
                   where m.id = (select sat from k) and c.parent_id = m.id and not c.archived
                     and c.opening_balance = 0 and c.opening_balance_on = m.opening_balance_on
                     and ((c.name = 'Salvadanaio' and c.kind = 'risparmio') or (c.name = 'Investimenti' and c.kind = 'investimento'))) = 2
            then 'ok' else 'KO' end;

insert into esiti
select '03b le due azioni non sono piu in expenses',
       case when not exists (select 1 from public.expenses e where e.description in ('Azione finta alfa', 'Azione finta beta'))
            then 'ok' else 'KO' end;

insert into esiti
select '03c due trasferimenti Satispay -> Investimenti con le date e gli importi delle azioni',
       case when (select count(*) from public.card_transfers t
                   where t.from_card_id = (select sat from k) and t.to_card_id = (select inv from k)
                     and ((t.transferred_on = '2026-11-10' and t.amount = 117 and t.note = 'Azione finta alfa')
                       or (t.transferred_on = '2026-11-17' and t.amount = 83 and t.note = 'Azione finta beta'))) = 2
             and (select count(*) from public.card_transfers t where t.to_card_id = (select inv from k)) = 2
            then 'ok' else 'KO' end;

-- ---------- punto 4: i saldi ----------
-- Il saldo e calcolato come CalcoliCarte.MovimentiDi (carta senza fondo: spese e trasferimenti dal giorno del saldo iniziale).
create function pg_temp.saldo_carta(p_carta uuid) returns numeric language sql as $$
    select c.opening_balance
         + coalesce((select sum(t.amount) from public.card_transfers t where t.to_card_id = c.id and t.transferred_on >= c.opening_balance_on), 0)
         - coalesce((select sum(t.amount) from public.card_transfers t where t.from_card_id = c.id and t.transferred_on >= c.opening_balance_on), 0)
         - coalesce((select sum(e.amount) from public.expenses e where e.card_id = c.id and e.kind = 'expense' and e.spent_on >= c.opening_balance_on), 0)
      from public.cards c where c.id = p_carta
$$;

-- Mediolanum: 1000 al 2026-12-10 e la sola spesa sulla carta (28.40 il 2026-12-13). Le ricariche nuove sono datate
-- prima del saldo iniziale e non lo toccano.
insert into esiti
select '04a saldo Mediolanum = 971.60 (come prima della conversione)',
       case when pg_temp.saldo_carta('00000000-0000-0000-0027-0000000000c1') = 971.60 then 'ok' else 'KO' end;

-- Satispay: riporto del fondo 618.20 (ricariche 600 - spese 18.20 + trasferimento da fuori 36.40), meno la ricarica
-- tolta e0e (150) e le azioni (117 + 83).
insert into esiti
select '04b saldo carta nuova Satispay = 268.20 (riporto del fondo 618.20 - ricarica tolta e0e 150 - azioni 200)',
       case when pg_temp.saldo_carta((select sat from k)) = 268.20 then 'ok' else 'KO' end;

-- Hype: riporto del fondo 337.40 (ricariche 360 - spese 22.60), meno la ricarica tolta e0f (120).
insert into esiti
select '04c saldo carta nuova Hype = 217.40 (riporto del fondo 337.40 - ricarica tolta e0f 120)',
       case when pg_temp.saldo_carta((select hype from k)) = 217.40 then 'ok' else 'KO' end;

-- ---------- punto 5: le sei regole ----------
insert into esiti
select '05a le regole dello spazio sono sei',
       case when (select count(*) from public.card_transfer_rules r where r.space_id = '00000000-0000-0000-0027-0000000000b1') = 6
            then 'ok' else 'KO' end;

insert into esiti
select '05b Mediolanum -> Satispay, rabbocco 200, mensile il 13, inizio oggi',
       case when exists (select 1 from public.card_transfer_rules r
                          where r.from_card_id = '00000000-0000-0000-0027-0000000000c1' and r.to_card_id = (select sat from k)
                            and r.mode = 'rabbocco' and r.amount = 200 and r.cadence = 'mensile' and r.day_of_month = 13
                            and r.weekday is null and r.interval_weeks = 1 and r.starts_on = (select oggi from k)
                            and r.note is null and r.materialized_through is null)
            then 'ok' else 'KO' end;

insert into esiti
select '05c Mediolanum -> Satispay, fisso 60, mensile il 15, inizio oggi',
       case when exists (select 1 from public.card_transfer_rules r
                          where r.from_card_id = '00000000-0000-0000-0027-0000000000c1' and r.to_card_id = (select sat from k)
                            and r.mode = 'fisso' and r.amount = 60 and r.cadence = 'mensile' and r.day_of_month = 15
                            and r.weekday is null and r.interval_weeks = 1 and r.starts_on = (select oggi from k)
                            and r.note is null and r.materialized_through is null)
            then 'ok' else 'KO' end;

insert into esiti
select '05d Satispay -> Investimenti, fisso 30, mensile il 16, nota Balanced e nota Global Equity',
       case when (select count(*) from public.card_transfer_rules r
                   where r.from_card_id = (select sat from k) and r.to_card_id = (select inv from k)
                     and r.mode = 'fisso' and r.amount = 30 and r.cadence = 'mensile' and r.day_of_month = 16
                     and r.weekday is null and r.interval_weeks = 1 and r.starts_on = (select oggi from k)
                     and r.note in ('Balanced', 'Global Equity') and r.materialized_through is null) = 2
             and (select count(distinct r.note) from public.card_transfer_rules r
                   where r.from_card_id = (select sat from k) and r.to_card_id = (select inv from k)) = 2
            then 'ok' else 'KO' end;

insert into esiti
select '05e Satispay -> Salvadanaio, fisso 10, settimanale il lunedi, ogni settimana, inizio oggi',
       case when exists (select 1 from public.card_transfer_rules r
                          where r.from_card_id = (select sat from k) and r.to_card_id = (select salv from k)
                            and r.mode = 'fisso' and r.amount = 10 and r.cadence = 'settimanale' and r.weekday = 1
                            and r.day_of_month is null and r.interval_weeks = 1 and r.starts_on = (select oggi from k)
                            and r.note is null and r.materialized_through is null)
            then 'ok' else 'KO' end;

-- Hype: ogni due settimane, sabato; l'inizio e il primo giorno della serie 2026-12-05 + 14 k che cade oggi o dopo.
insert into esiti
select '05f Mediolanum -> Hype, fisso 175, settimanale il sabato ogni 2 settimane, inizio in ritmo con 2026-12-05',
       case when exists (select 1 from public.card_transfer_rules r
                          where r.from_card_id = '00000000-0000-0000-0027-0000000000c1' and r.to_card_id = (select hype from k)
                            and r.mode = 'fisso' and r.amount = 175 and r.cadence = 'settimanale' and r.weekday = 6
                            and r.day_of_month is null and r.interval_weeks = 2
                            and r.starts_on >= (select oggi from k) and r.starts_on - 14 < (select oggi from k)
                            and (r.starts_on - date '2026-12-05') % 14 = 0
                            and extract(isodow from r.starts_on) = 6
                            and r.note is null and r.materialized_through is null)
            then 'ok' else 'KO' end;

insert into esiti
select '05g nessun trasferimento nato da una regola (nessun arretrato)',
       case when not exists (select 1 from public.card_transfers t where t.rule_id is not null and t.space_id = '00000000-0000-0000-0027-0000000000b1')
            then 'ok' else 'KO' end;

-- ---------- punto 6: il totale contato di ogni mese ----------
-- dopo = prima - occorrenze dei fondi del mese + spese dei fondi del mese - azioni del mese. Il prima si
-- ricostruisce dalla riserva: le spese di adesso che non sono in riserva, piu quelle spostate e quelle tolte
-- com'erano. Le occorrenze sono le tolte con recurring_id (spesa_tolta e ricarica_tolta), le azioni le spesa_tolta senza.
insert into esiti
with ora as (
    select e.id, e.amount, e.kind, e.fund_id, e.spent_on from public.expenses e
     where e.space_id = '00000000-0000-0000-0027-0000000000b1'),
in_riserva as (
    select r.tipo, (jsonb_populate_record(null::public.expenses, r.prima)).* from public.conversione_d1_riserva r
     where r.tipo in ('spesa_spostata', 'spesa_tolta', 'ricarica_tolta')),
prima as (
    select id, amount, kind, fund_id, spent_on from ora where id not in (select id from in_riserva)
    union all select id, amount, kind, fund_id, spent_on from in_riserva),
mesi as (
    select to_char(spent_on, 'YYYY-MM') as mese from ora union select to_char(spent_on, 'YYYY-MM') from prima),
conto as (
    select m.mese,
           coalesce((select sum(p.amount) from prima p where to_char(p.spent_on, 'YYYY-MM') = m.mese and p.kind = 'expense' and p.fund_id is null), 0) as p_prima,
           coalesce((select sum(o.amount) from ora o where to_char(o.spent_on, 'YYYY-MM') = m.mese and o.kind = 'expense' and o.fund_id is null), 0) as p_dopo,
           coalesce((select sum(i.amount) from in_riserva i where to_char(i.spent_on, 'YYYY-MM') = m.mese and i.tipo in ('spesa_tolta', 'ricarica_tolta') and i.recurring_id is not null), 0) as occorrenze,
           coalesce((select sum(i.amount) from in_riserva i where to_char(i.spent_on, 'YYYY-MM') = m.mese and i.tipo = 'spesa_spostata'), 0) as dei_fondi,
           coalesce((select sum(i.amount) from in_riserva i where to_char(i.spent_on, 'YYYY-MM') = m.mese and i.tipo = 'spesa_tolta' and i.recurring_id is null), 0) as azioni
      from mesi m)
select '06 totale contato di ogni mese: dopo = prima - occorrenze + spese dei fondi - azioni (' || (select count(*) from conto) || ' mesi)',
       case when (select count(*) from conto) >= 4
             and not exists (select 1 from conto where p_dopo <> p_prima - occorrenze + dei_fondi - azioni)
            then 'ok' else 'KO' end;

-- ---------- col ruolo dell'utente (authenticated, con la RLS) ----------
-- L'identita la legge auth.uid() da request.jwt.claims. Il ruolo torna a postgres prima di scrivere in esiti (la tabella
-- temporanea e sua), e nel ramo d'errore lo riporta il rollback del blocco. Nessun blocco legge la tabella temporanea k.
do $$
declare
    v_carte int;
    v_sezioni int;
    v_regole int;
begin
    set local role authenticated;
    set local request.jwt.claims = '{"sub":"00000000-0000-0000-0027-0000000000a1","role":"authenticated"}';
    select count(*) into v_carte from public.cards c
     where c.space_id = '00000000-0000-0000-0027-0000000000b1' and c.name in ('Satispay', 'Hype')
       and not c.archived and c.fund_id is null and c.parent_id is null;
    select count(*) into v_sezioni from public.cards c
     where c.space_id = '00000000-0000-0000-0027-0000000000b1' and c.name in ('Salvadanaio', 'Investimenti')
       and not c.archived and c.parent_id is not null;
    select count(*) into v_regole from public.card_transfer_rules r
     where r.space_id = '00000000-0000-0000-0027-0000000000b1';
    reset role;
    reset request.jwt.claims;
    insert into esiti values ('07 col ruolo dell''utente: vede le due carte nuove, le due sezioni e le sei regole',
        case when v_carte = 2 and v_sezioni = 2 and v_regole = 6 then 'ok'
             else 'KO: carte=' || v_carte || ' sezioni=' || v_sezioni || ' regole=' || v_regole end);
exception when others then
    reset role;
    insert into esiti values ('07 col ruolo dell''utente: vede le due carte nuove, le due sezioni e le sei regole', 'KO: ' || sqlerrm);
end;
$$;

do $$
begin
    set local role authenticated;
    set local request.jwt.claims = '{"sub":"00000000-0000-0000-0027-0000000000a1","role":"authenticated"}';
    perform count(*) from public.conversione_d1_riserva;
    reset role;
    reset request.jwt.claims;
    insert into esiti values ('08a col ruolo dell''utente: conversione_d1_riserva non si legge', 'KO: letta');
exception when insufficient_privilege then
    reset role;
    insert into esiti values ('08a col ruolo dell''utente: conversione_d1_riserva non si legge', 'ok');
when others then
    reset role;
    insert into esiti values ('08a col ruolo dell''utente: conversione_d1_riserva non si legge', 'KO: ' || sqlerrm);
end;
$$;

do $$
begin
    set local role authenticated;
    set local request.jwt.claims = '{"sub":"00000000-0000-0000-0027-0000000000a1","role":"authenticated"}';
    perform count(*) from public.conversione_d1_azioni;
    reset role;
    reset request.jwt.claims;
    insert into esiti values ('08b col ruolo dell''utente: conversione_d1_azioni non si legge', 'KO: letta');
exception when insufficient_privilege then
    reset role;
    insert into esiti values ('08b col ruolo dell''utente: conversione_d1_azioni non si legge', 'ok');
when others then
    reset role;
    insert into esiti values ('08b col ruolo dell''utente: conversione_d1_azioni non si legge', 'KO: ' || sqlerrm);
end;
$$;

-- Privilegi: anon non tocca le due tabelle della conversione.
insert into esiti
select '09 anon e authenticated senza privilegi su riserva, azioni e la sequenza della riserva',
       case when not has_table_privilege('anon', 'public.conversione_d1_riserva', 'SELECT,INSERT,UPDATE,DELETE')
             and not has_table_privilege('authenticated', 'public.conversione_d1_riserva', 'SELECT,INSERT,UPDATE,DELETE')
             and not has_table_privilege('anon', 'public.conversione_d1_azioni', 'SELECT,INSERT,UPDATE,DELETE')
             and not has_table_privilege('authenticated', 'public.conversione_d1_azioni', 'SELECT,INSERT,UPDATE,DELETE')
             and not has_sequence_privilege('anon', 'public.conversione_d1_riserva_n_seq', 'USAGE,SELECT,UPDATE')
             and not has_sequence_privilege('authenticated', 'public.conversione_d1_riserva_n_seq', 'USAGE,SELECT,UPDATE')
            then 'ok' else 'KO' end;

select controllo, esito from esiti order by 1;

rollback;
