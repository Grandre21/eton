-- database: Supabase locale (postgres, porta 54322 o quella configurata) - da lanciare dopo la migration 20261219100000_passaggi_ricorrenti.sql
-- Senza accenti per attraversare il terminale Windows e psql nel container Linux.
-- Scrive solo dentro una transazione che finisce in rollback: nessun dato resta. Ogni riga e "controllo | esito": tutte devono dire ok.
-- Come si esegue (sul database locale, senza reset: la migration e idempotente):
-- docker exec -i supabase_db_Eton psql -U postgres -d postgres -v ON_ERROR_STOP=1 -f - < supabase/migrations/20261219100000_passaggi_ricorrenti.sql
-- docker exec -i supabase_db_Eton psql -U postgres -d postgres -v ON_ERROR_STOP=1 -f - < handoff/24-passaggi-ricorrenti/verifica-passaggi.sql
-- Gira come postgres (salta la RLS, ma vincoli e trigger scattano) tranne le prove 30-36, che girano col ruolo authenticated.
-- Un rifiuto e "ok" solo se il messaggio e quello atteso.

begin;

create temp table esiti (controllo text, esito text);

-- Due utenti (il trigger su auth.users crea da solo lo spazio personale di ciascuno), tre spazi: b1 e b2 del primo, b3 del secondo.
insert into auth.users (id, email) values
    ('00000000-0000-0000-0024-0000000000a1', 'verifica-passaggi@example.invalid'),
    ('00000000-0000-0000-0024-0000000000a2', 'verifica-passaggi-altro@example.invalid');
insert into public.spaces (id, name, owner_id) values
    ('00000000-0000-0000-0024-0000000000b1', 'Prova uno', '00000000-0000-0000-0024-0000000000a1'),
    ('00000000-0000-0000-0024-0000000000b2', 'Prova due', '00000000-0000-0000-0024-0000000000a1'),
    ('00000000-0000-0000-0024-0000000000b3', 'Prova altrui', '00000000-0000-0000-0024-0000000000a2');
insert into public.space_members (space_id, user_id)
values ('00000000-0000-0000-0024-0000000000b1', '00000000-0000-0000-0024-0000000000a1')
on conflict do nothing;
insert into public.recurring_expenses (id, space_id, paid_by, amount, description, category, day_of_month, starts_on, is_fund)
values ('00000000-0000-0000-0024-0000000000f1', '00000000-0000-0000-0024-0000000000b1',
        '00000000-0000-0000-0024-0000000000a1', 10, 'Fondo di prova', 'Altro', 1, '2026-01-01', true);

-- c1 madre; c2 archiviata; c3 carta-fondo; c9 pulita; c7 in un altro spazio (b2); c8 e c6 nello spazio altrui (b3).
insert into public.cards (id, space_id, name, archived, fund_id) values
    ('00000000-0000-0000-0024-0000000000c1', '00000000-0000-0000-0024-0000000000b1', 'Madre', false, null),
    ('00000000-0000-0000-0024-0000000000c2', '00000000-0000-0000-0024-0000000000b1', 'Archiviata', true, null),
    ('00000000-0000-0000-0024-0000000000c3', '00000000-0000-0000-0024-0000000000b1', 'Fondo', false, '00000000-0000-0000-0024-0000000000f1'),
    ('00000000-0000-0000-0024-0000000000c9', '00000000-0000-0000-0024-0000000000b1', 'Pulita', false, null),
    ('00000000-0000-0000-0024-0000000000c7', '00000000-0000-0000-0024-0000000000b2', 'Altro spazio', false, null),
    ('00000000-0000-0000-0024-0000000000c8', '00000000-0000-0000-0024-0000000000b3', 'Altrui uno', false, null),
    ('00000000-0000-0000-0024-0000000000c6', '00000000-0000-0000-0024-0000000000b3', 'Altrui due', false, null);
-- d1 e d2: sezioni di c1.
insert into public.cards (id, space_id, name, kind, parent_id) values
    ('00000000-0000-0000-0024-0000000000d1', '00000000-0000-0000-0024-0000000000b1', 'Salvadanaio', 'risparmio', '00000000-0000-0000-0024-0000000000c1'),
    ('00000000-0000-0000-0024-0000000000d2', '00000000-0000-0000-0024-0000000000b1', 'Investimento', 'investimento', '00000000-0000-0000-0024-0000000000c1');

-- 01. accettata: regola mensile fissa da carta a carta.
do $$ begin
    insert into public.card_transfer_rules (id, space_id, from_card_id, to_card_id, mode, amount, cadence, day_of_month)
    values ('00000000-0000-0000-0024-0000000000e1', '00000000-0000-0000-0024-0000000000b1',
            '00000000-0000-0000-0024-0000000000c1', '00000000-0000-0000-0024-0000000000c9', 'fisso', 50, 'mensile', 5);
    insert into esiti values ('01 accettata: regola mensile fissa da carta a carta', 'ok');
exception when others then
    insert into esiti values ('01 accettata: regola mensile fissa da carta a carta', 'KO: ' || sqlerrm);
end $$;

-- 02. accettata: regola settimanale da carta a una sua sezione.
do $$ begin
    insert into public.card_transfer_rules (id, space_id, from_card_id, to_card_id, mode, amount, cadence, weekday)
    values ('00000000-0000-0000-0024-0000000000e2', '00000000-0000-0000-0024-0000000000b1',
            '00000000-0000-0000-0024-0000000000c1', '00000000-0000-0000-0024-0000000000d1', 'rabbocco', 300, 'settimanale', 1);
    insert into esiti values ('02 accettata: regola settimanale da carta a una sua sezione', 'ok');
exception when others then
    insert into esiti values ('02 accettata: regola settimanale da carta a una sua sezione', 'KO: ' || sqlerrm);
end $$;

-- 03. accettata: regola da una sezione alla sua madre.
do $$ begin
    insert into public.card_transfer_rules (id, space_id, from_card_id, to_card_id, mode, amount, cadence, day_of_month, note)
    values ('00000000-0000-0000-0024-0000000000e3', '00000000-0000-0000-0024-0000000000b1',
            '00000000-0000-0000-0024-0000000000d1', '00000000-0000-0000-0024-0000000000c1', 'fisso', 20, 'mensile', 31, 'Ritorno');
    insert into esiti values ('03 accettata: regola da una sezione alla sua madre', 'ok');
exception when others then
    insert into esiti values ('03 accettata: regola da una sezione alla sua madre', 'KO: ' || sqlerrm);
end $$;

-- 04. rifiutata: arrivo archiviato.
do $$ begin
    insert into public.card_transfer_rules (space_id, from_card_id, to_card_id, mode, amount, cadence, day_of_month)
    values ('00000000-0000-0000-0024-0000000000b1', '00000000-0000-0000-0024-0000000000c1',
            '00000000-0000-0000-0024-0000000000c2', 'fisso', 10, 'mensile', 1);
    insert into esiti values ('04 rifiutata: arrivo archiviato', 'KO: accettata');
exception when others then
    insert into esiti values ('04 rifiutata: arrivo archiviato',
        case when sqlerrm like 'La carta di arrivo%' then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- 05. rifiutata: partenza archiviata.
do $$ begin
    insert into public.card_transfer_rules (space_id, from_card_id, to_card_id, mode, amount, cadence, day_of_month)
    values ('00000000-0000-0000-0024-0000000000b1', '00000000-0000-0000-0024-0000000000c2',
            '00000000-0000-0000-0024-0000000000c1', 'fisso', 10, 'mensile', 1);
    insert into esiti values ('05 rifiutata: partenza archiviata', 'KO: accettata');
exception when others then
    insert into esiti values ('05 rifiutata: partenza archiviata',
        case when sqlerrm like 'La carta di partenza%' then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- 06. rifiutata: arrivo carta-fondo.
do $$ begin
    insert into public.card_transfer_rules (space_id, from_card_id, to_card_id, mode, amount, cadence, day_of_month)
    values ('00000000-0000-0000-0024-0000000000b1', '00000000-0000-0000-0024-0000000000c1',
            '00000000-0000-0000-0024-0000000000c3', 'fisso', 10, 'mensile', 1);
    insert into esiti values ('06 rifiutata: arrivo carta-fondo', 'KO: accettata');
exception when others then
    insert into esiti values ('06 rifiutata: arrivo carta-fondo',
        case when sqlerrm like '%alimentata da un fondo%' then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- 07. rifiutata: arrivo in un altro spazio.
do $$ begin
    insert into public.card_transfer_rules (space_id, from_card_id, to_card_id, mode, amount, cadence, day_of_month)
    values ('00000000-0000-0000-0024-0000000000b1', '00000000-0000-0000-0024-0000000000c1',
            '00000000-0000-0000-0024-0000000000c7', 'fisso', 10, 'mensile', 1);
    insert into esiti values ('07 rifiutata: arrivo in un altro spazio', 'KO: accettata');
exception when others then
    insert into esiti values ('07 rifiutata: arrivo in un altro spazio',
        case when sqlerrm like 'La carta di arrivo%' then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- 08. rifiutata: partenza sezione verso una carta che non e la madre (una carta di pagamento, e l'altra sezione).
do $$ begin
    insert into public.card_transfer_rules (space_id, from_card_id, to_card_id, mode, amount, cadence, day_of_month)
    values ('00000000-0000-0000-0024-0000000000b1', '00000000-0000-0000-0024-0000000000d1',
            '00000000-0000-0000-0024-0000000000c9', 'fisso', 10, 'mensile', 1);
    insert into esiti values ('08a rifiutata: da una sezione a una carta che non e la madre', 'KO: accettata');
exception when others then
    insert into esiti values ('08a rifiutata: da una sezione a una carta che non e la madre',
        case when sqlerrm like 'Da una sezione%' then 'ok' else 'KO: ' || sqlerrm end);
end $$;
do $$ begin
    insert into public.card_transfer_rules (space_id, from_card_id, to_card_id, mode, amount, cadence, day_of_month)
    values ('00000000-0000-0000-0024-0000000000b1', '00000000-0000-0000-0024-0000000000d1',
            '00000000-0000-0000-0024-0000000000d2', 'fisso', 10, 'mensile', 1);
    insert into esiti values ('08b rifiutata: da una sezione a un''altra sezione', 'KO: accettata');
exception when others then
    insert into esiti values ('08b rifiutata: da una sezione a un''altra sezione',
        case when sqlerrm like 'Da una sezione%' then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- 09. rifiutata: from = to.
do $$ begin
    insert into public.card_transfer_rules (space_id, from_card_id, to_card_id, mode, amount, cadence, day_of_month)
    values ('00000000-0000-0000-0024-0000000000b1', '00000000-0000-0000-0024-0000000000c1',
            '00000000-0000-0000-0024-0000000000c1', 'fisso', 10, 'mensile', 1);
    insert into esiti values ('09 rifiutata: carta di partenza uguale a quella di arrivo', 'KO: accettata');
exception when others then
    insert into esiti values ('09 rifiutata: carta di partenza uguale a quella di arrivo',
        case when sqlerrm like '%card_transfer_rules_carte_diverse%' then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- 10. rifiutata: mensile senza day_of_month.
do $$ begin
    insert into public.card_transfer_rules (space_id, from_card_id, to_card_id, mode, amount, cadence)
    values ('00000000-0000-0000-0024-0000000000b1', '00000000-0000-0000-0024-0000000000c1',
            '00000000-0000-0000-0024-0000000000c9', 'fisso', 10, 'mensile');
    insert into esiti values ('10 rifiutata: mensile senza day_of_month', 'KO: accettata');
exception when others then
    insert into esiti values ('10 rifiutata: mensile senza day_of_month',
        case when sqlerrm like '%card_transfer_rules_giorno_coerente%' then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- 11. rifiutata: settimanale con day_of_month.
do $$ begin
    insert into public.card_transfer_rules (space_id, from_card_id, to_card_id, mode, amount, cadence, weekday, day_of_month)
    values ('00000000-0000-0000-0024-0000000000b1', '00000000-0000-0000-0024-0000000000c1',
            '00000000-0000-0000-0024-0000000000c9', 'fisso', 10, 'settimanale', 1, 5);
    insert into esiti values ('11 rifiutata: settimanale con day_of_month', 'KO: accettata');
exception when others then
    insert into esiti values ('11 rifiutata: settimanale con day_of_month',
        case when sqlerrm like '%card_transfer_rules_giorno_coerente%' then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- 12. rifiutata: weekday 8.
do $$ begin
    insert into public.card_transfer_rules (space_id, from_card_id, to_card_id, mode, amount, cadence, weekday)
    values ('00000000-0000-0000-0024-0000000000b1', '00000000-0000-0000-0024-0000000000c1',
            '00000000-0000-0000-0024-0000000000c9', 'fisso', 10, 'settimanale', 8);
    insert into esiti values ('12 rifiutata: weekday 8', 'KO: accettata');
exception when others then
    insert into esiti values ('12 rifiutata: weekday 8',
        case when sqlerrm like '%weekday%' then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- 13. rifiutata: mode 'altro'.
do $$ begin
    insert into public.card_transfer_rules (space_id, from_card_id, to_card_id, mode, amount, cadence, day_of_month)
    values ('00000000-0000-0000-0024-0000000000b1', '00000000-0000-0000-0024-0000000000c1',
            '00000000-0000-0000-0024-0000000000c9', 'altro', 10, 'mensile', 1);
    insert into esiti values ('13 rifiutata: mode altro', 'KO: accettata');
exception when others then
    insert into esiti values ('13 rifiutata: mode altro',
        case when sqlerrm like '%card_transfer_rules_mode_valori%' then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- 14. rifiutata: amount 0.
do $$ begin
    insert into public.card_transfer_rules (space_id, from_card_id, to_card_id, mode, amount, cadence, day_of_month)
    values ('00000000-0000-0000-0024-0000000000b1', '00000000-0000-0000-0024-0000000000c1',
            '00000000-0000-0000-0024-0000000000c9', 'fisso', 0, 'mensile', 1);
    insert into esiti values ('14 rifiutata: amount 0', 'KO: accettata');
exception when others then
    insert into esiti values ('14 rifiutata: amount 0',
        case when sqlerrm like '%amount%' then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- 15. rifiutata: note di 151 caratteri (150 sono accettati: prova 03 a parte, qui il limite esatto).
do $$ begin
    insert into public.card_transfer_rules (space_id, from_card_id, to_card_id, mode, amount, cadence, day_of_month, note)
    values ('00000000-0000-0000-0024-0000000000b1', '00000000-0000-0000-0024-0000000000c1',
            '00000000-0000-0000-0024-0000000000c9', 'fisso', 10, 'mensile', 1, repeat('x', 151));
    insert into esiti values ('15a rifiutata: nota di 151 caratteri', 'KO: accettata');
exception when others then
    insert into esiti values ('15a rifiutata: nota di 151 caratteri',
        case when sqlerrm like '%card_transfer_rules_note_lunghezza%' then 'ok' else 'KO: ' || sqlerrm end);
end $$;
do $$ begin
    insert into public.card_transfer_rules (space_id, from_card_id, to_card_id, mode, amount, cadence, day_of_month, note)
    values ('00000000-0000-0000-0024-0000000000b1', '00000000-0000-0000-0024-0000000000c1',
            '00000000-0000-0000-0024-0000000000c9', 'fisso', 10, 'mensile', 2, repeat('x', 150));
    insert into esiti values ('15b accettata: nota di 150 caratteri', 'ok');
exception when others then
    insert into esiti values ('15b accettata: nota di 150 caratteri', 'KO: ' || sqlerrm);
end $$;

-- 16. update: cambiare from_card_id non lo cambia (resta il vecchio), e version sale di 1.
do $$
declare
    v_prima integer;
    v_from uuid;
    v_dopo integer;
begin
    select version into v_prima from public.card_transfer_rules where id = '00000000-0000-0000-0024-0000000000e1';
    update public.card_transfer_rules
       set from_card_id = '00000000-0000-0000-0024-0000000000d1', amount = 60
     where id = '00000000-0000-0000-0024-0000000000e1';
    select from_card_id, version into v_from, v_dopo from public.card_transfer_rules where id = '00000000-0000-0000-0024-0000000000e1';
    insert into esiti values ('16a update: from_card_id non cambia',
        case when v_from = '00000000-0000-0000-0024-0000000000c1' then 'ok' else 'KO: ' || v_from end);
    insert into esiti values ('16b update: version sale di 1',
        case when v_dopo = v_prima + 1 then 'ok' else 'KO: ' || v_prima || ' -> ' || v_dopo end);
exception when others then
    insert into esiti values ('16 update', 'KO: ' || sqlerrm);
end $$;

-- 20. card_transfers: un trasferimento con rule_id e rule_period accettato.
do $$ begin
    insert into public.card_transfers (id, space_id, from_card_id, to_card_id, amount, rule_id, rule_period)
    values ('00000000-0000-0000-0024-000000000101', '00000000-0000-0000-0024-0000000000b1',
            '00000000-0000-0000-0024-0000000000c1', '00000000-0000-0000-0024-0000000000c9', 50,
            '00000000-0000-0000-0024-0000000000e1', '2026-12-01');
    insert into esiti values ('20 accettata: trasferimento con rule_id e rule_period', 'ok');
exception when others then
    insert into esiti values ('20 accettata: trasferimento con rule_id e rule_period', 'KO: ' || sqlerrm);
end $$;

-- 21. lo stesso (rule_id, rule_period) con on conflict do nothing non aggiunge righe.
do $$
declare
    v_righe integer;
    v_tocca integer;
begin
    insert into public.card_transfers (space_id, from_card_id, to_card_id, amount, rule_id, rule_period)
    values ('00000000-0000-0000-0024-0000000000b1', '00000000-0000-0000-0024-0000000000c1',
            '00000000-0000-0000-0024-0000000000c9', 50,
            '00000000-0000-0000-0024-0000000000e1', '2026-12-01')
    on conflict (rule_id, rule_period) do nothing;
    get diagnostics v_tocca = row_count;
    select count(*) into v_righe from public.card_transfers where rule_id = '00000000-0000-0000-0024-0000000000e1';
    insert into esiti values ('21 on conflict (rule_id, rule_period) do nothing: resta una riga',
        case when v_righe = 1 and v_tocca = 0 then 'ok' else 'KO: righe ' || v_righe || ', inserite ' || v_tocca end);
exception when others then
    insert into esiti values ('21 on conflict (rule_id, rule_period) do nothing: resta una riga', 'KO: ' || sqlerrm);
end $$;

-- 22. rifiutato: rule_id senza rule_period.
do $$ begin
    insert into public.card_transfers (space_id, from_card_id, to_card_id, amount, rule_id)
    values ('00000000-0000-0000-0024-0000000000b1', '00000000-0000-0000-0024-0000000000c1',
            '00000000-0000-0000-0024-0000000000c9', 50, '00000000-0000-0000-0024-0000000000e1');
    insert into esiti values ('22 rifiutato: rule_id senza rule_period', 'KO: accettato');
exception when others then
    insert into esiti values ('22 rifiutato: rule_id senza rule_period',
        case when sqlerrm like '%card_transfers_rule_con_periodo%' then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- 23. eliminare la regola lascia il trasferimento con rule_id null (e rule_period com'era).
do $$
declare
    v_rule uuid;
    v_periodo date;
    v_trovato boolean;
begin
    delete from public.card_transfer_rules where id = '00000000-0000-0000-0024-0000000000e1';
    select true, rule_id, rule_period into v_trovato, v_rule, v_periodo
      from public.card_transfers where id = '00000000-0000-0000-0024-000000000101';
    insert into esiti values ('23 eliminare la regola lascia il trasferimento con rule_id null',
        case when v_trovato and v_rule is null and v_periodo = date '2026-12-01' then 'ok'
             else 'KO: trovato=' || coalesce(v_trovato::text, 'no') || ' rule_id=' || coalesce(v_rule::text, 'null') end);
exception when others then
    insert into esiti values ('23 eliminare la regola lascia il trasferimento con rule_id null', 'KO: ' || sqlerrm);
end $$;

-- Prove 30-36: col ruolo dell'app (authenticated, con la RLS), non come amministratore. L'identita la legge auth.uid()
-- da request.jwt.claims. Il ruolo torna a postgres prima di scrivere in esiti (la tabella temporanea e sua), e nel ramo
-- d'errore lo riporta il rollback del blocco. L'utente di prova e membro di b1, non di b3.

-- 30. accettata: regola nel proprio spazio.
do $$ begin
    set local role authenticated;
    set local request.jwt.claims = '{"sub":"00000000-0000-0000-0024-0000000000a1","role":"authenticated"}';
    insert into public.card_transfer_rules (id, space_id, created_by, from_card_id, to_card_id, mode, amount, cadence, day_of_month)
    values ('00000000-0000-0000-0024-0000000000e4', '00000000-0000-0000-0024-0000000000b1', '00000000-0000-0000-0024-0000000000a1',
            '00000000-0000-0000-0024-0000000000c1', '00000000-0000-0000-0024-0000000000c9', 'fisso', 40, 'mensile', 10);
    reset role;
    reset request.jwt.claims;
    insert into esiti values ('30 accettata: regola nel proprio spazio col ruolo authenticated', 'ok');
exception when others then
    reset role;
    insert into esiti values ('30 accettata: regola nel proprio spazio col ruolo authenticated', 'KO: ' || sqlerrm);
end $$;

-- 31. rifiutata: regola in uno spazio non suo. Scatta il trigger (before insert, prima della RLS): non vede le carte di b3 e dice
-- «La carta di partenza...». Solo quel messaggio e ok: un rifiuto per un'altra ragione non prova niente.
do $$ begin
    set local role authenticated;
    set local request.jwt.claims = '{"sub":"00000000-0000-0000-0024-0000000000a1","role":"authenticated"}';
    insert into public.card_transfer_rules (space_id, created_by, from_card_id, to_card_id, mode, amount, cadence, day_of_month)
    values ('00000000-0000-0000-0024-0000000000b3', '00000000-0000-0000-0024-0000000000a1',
            '00000000-0000-0000-0024-0000000000c8', '00000000-0000-0000-0024-0000000000c6', 'fisso', 40, 'mensile', 10);
    reset role;
    reset request.jwt.claims;
    insert into esiti values ('31 rifiutata: regola in uno spazio non suo', 'KO: accettata');
exception when others then
    reset role;
    insert into esiti values ('31 rifiutata: regola in uno spazio non suo',
        case when sqlerrm like 'La carta di partenza%' then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- 36. rifiutata dalla RLS: regola nel proprio spazio (carte visibili e valide) ma con created_by di un altro utente.
do $$ begin
    set local role authenticated;
    set local request.jwt.claims = '{"sub":"00000000-0000-0000-0024-0000000000a1","role":"authenticated"}';
    insert into public.card_transfer_rules (space_id, created_by, from_card_id, to_card_id, mode, amount, cadence, day_of_month)
    values ('00000000-0000-0000-0024-0000000000b1', '00000000-0000-0000-0024-0000000000a2',
            '00000000-0000-0000-0024-0000000000c1', '00000000-0000-0000-0024-0000000000c9', 'fisso', 40, 'mensile', 11);
    reset role;
    reset request.jwt.claims;
    insert into esiti values ('36 rifiutata: regola nel proprio spazio con created_by di un altro utente', 'KO: accettata');
exception when others then
    reset role;
    insert into esiti values ('36 rifiutata: regola nel proprio spazio con created_by di un altro utente',
        case when sqlerrm like '%row-level security%' then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- 32. rifiutato dalla policy: trasferimento con rule_id ma from_card_id diverso da quello della regola.
do $$ begin
    set local role authenticated;
    set local request.jwt.claims = '{"sub":"00000000-0000-0000-0024-0000000000a1","role":"authenticated"}';
    insert into public.card_transfers (space_id, created_by, from_card_id, to_card_id, amount, rule_id, rule_period)
    values ('00000000-0000-0000-0024-0000000000b1', '00000000-0000-0000-0024-0000000000a1',
            '00000000-0000-0000-0024-0000000000c9', '00000000-0000-0000-0024-0000000000c1', 40,
            '00000000-0000-0000-0024-0000000000e4', '2026-12-01');
    reset role;
    reset request.jwt.claims;
    insert into esiti values ('32 rifiutato: trasferimento con rule_id e carta di partenza diversa dalla regola', 'KO: accettato');
exception when others then
    reset role;
    insert into esiti values ('32 rifiutato: trasferimento con rule_id e carta di partenza diversa dalla regola',
        case when sqlerrm like '%row-level security%' then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- 33. accettato: trasferimento con rule_id di una regola esistente e carte giuste.
do $$ begin
    set local role authenticated;
    set local request.jwt.claims = '{"sub":"00000000-0000-0000-0024-0000000000a1","role":"authenticated"}';
    insert into public.card_transfers (space_id, created_by, from_card_id, to_card_id, amount, rule_id, rule_period)
    values ('00000000-0000-0000-0024-0000000000b1', '00000000-0000-0000-0024-0000000000a1',
            '00000000-0000-0000-0024-0000000000c1', '00000000-0000-0000-0024-0000000000c9', 40,
            '00000000-0000-0000-0024-0000000000e4', '2026-12-01');
    reset role;
    reset request.jwt.claims;
    insert into esiti values ('33 accettato: trasferimento che corrisponde alla regola', 'ok');
exception when others then
    reset role;
    insert into esiti values ('33 accettato: trasferimento che corrisponde alla regola', 'KO: ' || sqlerrm);
end $$;

-- 34. rifiutato: update di version (privilegio di colonna).
do $$ begin
    set local role authenticated;
    set local request.jwt.claims = '{"sub":"00000000-0000-0000-0024-0000000000a1","role":"authenticated"}';
    update public.card_transfer_rules set version = 99 where id = '00000000-0000-0000-0024-0000000000e4';
    reset role;
    reset request.jwt.claims;
    insert into esiti values ('34 rifiutato: update di version col ruolo authenticated', 'KO: accettato');
exception when others then
    reset role;
    insert into esiti values ('34 rifiutato: update di version col ruolo authenticated',
        case when sqlerrm like 'permission denied%' then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- 35. accettato: update di materialized_through (e la riga cambia davvero).
do $$
declare
    v_righe integer;
begin
    set local role authenticated;
    set local request.jwt.claims = '{"sub":"00000000-0000-0000-0024-0000000000a1","role":"authenticated"}';
    update public.card_transfer_rules set materialized_through = date '2026-12-01'
     where id = '00000000-0000-0000-0024-0000000000e4';
    get diagnostics v_righe = row_count;
    reset role;
    reset request.jwt.claims;
    insert into esiti values ('35 accettato: update di materialized_through col ruolo authenticated',
        case when v_righe = 1 then 'ok' else 'KO: righe aggiornate ' || v_righe end);
exception when others then
    reset role;
    insert into esiti values ('35 accettato: update di materialized_through col ruolo authenticated', 'KO: ' || sqlerrm);
end $$;

-- Catalogo.
insert into esiti
select 'vincolo ' || v.nome,
       case when exists (select 1 from pg_constraint k
                          where k.conrelid = 'public.card_transfer_rules'::regclass and k.conname = v.nome and k.contype = 'c' and k.convalidated)
            then 'ok' else 'KO' end
  from (values ('card_transfer_rules_mode_valori'), ('card_transfer_rules_cadence_valori'), ('card_transfer_rules_giorno_coerente'),
               ('card_transfer_rules_note_lunghezza'), ('card_transfer_rules_carte_diverse')) as v (nome);

insert into esiti
select 'vincolo card_transfers_rule_con_periodo',
       case when exists (select 1 from pg_constraint k
                          where k.conrelid = 'public.card_transfers'::regclass and k.conname = 'card_transfers_rule_con_periodo'
                            and k.contype = 'c' and k.convalidated)
            then 'ok' else 'KO' end;

insert into esiti
select 'vincolo unico card_transfers_rule_period_uq su (rule_id, rule_period)',
       case when exists (select 1 from pg_constraint k
                          where k.conrelid = 'public.card_transfers'::regclass and k.conname = 'card_transfers_rule_period_uq'
                            and k.contype = 'u'
                            and (select array_agg(a.attname::text order by o.ord)
                                   from unnest(k.conkey) with ordinality o (attnum, ord)
                                   join pg_attribute a on a.attrelid = k.conrelid and a.attnum = o.attnum)
                                = array['rule_id', 'rule_period'])
            then 'ok' else 'KO' end;

insert into esiti
select 'FK card_transfers_rule_id_fkey con on delete set null',
       case when exists (select 1 from pg_constraint k
                          where k.conrelid = 'public.card_transfers'::regclass and k.conname = 'card_transfers_rule_id_fkey'
                            and k.contype = 'f' and k.confdeltype = 'n'
                            and k.confrelid = 'public.card_transfer_rules'::regclass)
            then 'ok' else 'KO' end;

insert into esiti
select 'indice ' || v.nome,
       case when exists (select 1 from pg_indexes i
                          where i.schemaname = 'public' and i.indexname = v.nome and i.tablename = v.tabella)
            then 'ok' else 'KO' end
  from (values ('card_transfer_rules_space_idx', 'card_transfer_rules'), ('card_transfer_rules_from_idx', 'card_transfer_rules'),
               ('card_transfer_rules_to_idx', 'card_transfer_rules'), ('card_transfers_rule_idx', 'card_transfers')) as v (nome, tabella);

insert into esiti
select 'trigger card_transfer_rules_carte_valide: before insert soltanto',
       case when exists (select 1 from pg_trigger t
                          where t.tgrelid = 'public.card_transfer_rules'::regclass and t.tgname = 'card_transfer_rules_carte_valide'
                            and (t.tgtype & 2) = 2 and (t.tgtype & 4) = 4 and (t.tgtype & 16) = 0
                            and pg_get_triggerdef(t.oid) not like '%UPDATE%')
            then 'ok' else 'KO' end;

insert into esiti
select 'policy card_transfers_insert_regola: restrittiva, per insert',
       case when exists (select 1 from pg_policies p
                          where p.schemaname = 'public' and p.tablename = 'card_transfers'
                            and p.policyname = 'card_transfers_insert_regola' and p.permissive = 'RESTRICTIVE' and p.cmd = 'INSERT')
            then 'ok' else 'KO' end;

insert into esiti
select 'policy card_transfers_insert: ancora quella di carte.sql (senza card_transfer_rules)',
       case when exists (select 1 from pg_policies p
                          where p.schemaname = 'public' and p.tablename = 'card_transfers'
                            and p.policyname = 'card_transfers_insert' and p.permissive = 'PERMISSIVE'
                            and p.with_check not like '%card_transfer_rules%')
            then 'ok' else 'KO' end;

insert into esiti
select 'trigger card_transfer_rules_before_update: before update',
       case when exists (select 1 from pg_trigger t
                          where t.tgrelid = 'public.card_transfer_rules'::regclass and t.tgname = 'card_transfer_rules_before_update'
                            and (t.tgtype & 2) = 2 and (t.tgtype & 16) = 16)
            then 'ok' else 'KO' end;

insert into esiti
select 'funzione ' || f.nome || ' non eseguibile da anon ne da authenticated',
       case when not has_function_privilege('anon', 'public.' || f.nome || '()', 'EXECUTE')
             and not has_function_privilege('authenticated', 'public.' || f.nome || '()', 'EXECUTE')
            then 'ok' else 'KO' end
  from (values ('handle_card_transfer_rule_update'), ('check_card_transfer_rule')) as f (nome);

insert into esiti
select 'anon senza privilegi su card_transfer_rules',
       case when not has_table_privilege('anon', 'public.card_transfer_rules', 'SELECT,INSERT,UPDATE,DELETE')
             and not has_any_column_privilege('anon', 'public.card_transfer_rules', 'SELECT,INSERT,UPDATE')
            then 'ok' else 'KO' end;

insert into esiti
select 'authenticated: privilegi di colonna su card_transfers e card_transfer_rules',
       case when has_column_privilege('authenticated', 'public.card_transfers', 'rule_id', 'INSERT')
             and has_column_privilege('authenticated', 'public.card_transfers', 'rule_period', 'INSERT')
             and not has_column_privilege('authenticated', 'public.card_transfers', 'rule_id', 'UPDATE')
             and has_column_privilege('authenticated', 'public.card_transfer_rules', 'materialized_through', 'UPDATE')
             and not has_column_privilege('authenticated', 'public.card_transfer_rules', 'materialized_through', 'INSERT')
             and not has_column_privilege('authenticated', 'public.card_transfer_rules', 'from_card_id', 'UPDATE')
             and not has_column_privilege('authenticated', 'public.card_transfer_rules', 'version', 'UPDATE')
            then 'ok' else 'KO' end;

select controllo, esito from esiti order by 1;

rollback;
