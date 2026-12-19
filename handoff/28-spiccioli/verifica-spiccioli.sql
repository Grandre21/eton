-- database: Supabase locale (postgres, porta 54322 o quella configurata) - da lanciare dopo la migration 20261219500000_spiccioli.sql
-- Senza accenti per attraversare il terminale Windows e psql nel container Linux.
-- Scrive solo dentro una transazione che finisce in rollback: nessun dato resta. Ogni riga e "controllo | esito": tutte devono dire ok.
-- Come si esegue (sul database locale, senza reset: la migration e idempotente):
-- docker exec -i supabase_db_Eton psql -U postgres -d postgres -v ON_ERROR_STOP=1 -f - < supabase/migrations/20261219500000_spiccioli.sql
-- docker exec -i supabase_db_Eton psql -U postgres -d postgres -v ON_ERROR_STOP=1 -f - < handoff/28-spiccioli/verifica-spiccioli.sql
-- Gira come postgres (salta la RLS, ma vincoli e trigger scattano) tranne le prove 30-35, che girano col ruolo authenticated.
-- Un rifiuto e "ok" solo se il messaggio o il vincolo e quello atteso.

begin;

create temp table esiti (controllo text, esito text);

-- Due utenti (il trigger su auth.users crea da solo lo spazio personale di ciascuno), tre spazi: b1 e b2 del primo, b3 del secondo.
-- Come nel modello della verifica 25, l'utente a1 e membro solo di b1: b2 (senza altra membership) e b3 non sono suoi per la RLS.
insert into auth.users (id, email) values
    ('00000000-0000-0000-0028-0000000000a1', 'verifica-spiccioli@example.invalid'),
    ('00000000-0000-0000-0028-0000000000a2', 'verifica-spiccioli-altro@example.invalid');
insert into public.spaces (id, name, owner_id) values
    ('00000000-0000-0000-0028-0000000000b1', 'Prova uno', '00000000-0000-0000-0028-0000000000a1'),
    ('00000000-0000-0000-0028-0000000000b2', 'Prova due', '00000000-0000-0000-0028-0000000000a1'),
    ('00000000-0000-0000-0028-0000000000b3', 'Prova altrui', '00000000-0000-0000-0028-0000000000a2');
insert into public.space_members (space_id, user_id)
values ('00000000-0000-0000-0028-0000000000b1', '00000000-0000-0000-0028-0000000000a1')
on conflict do nothing;

-- Carte di pagamento: c1 e c2 in b1, c7 in b2, c8 in b3.
insert into public.cards (id, space_id, name) values
    ('00000000-0000-0000-0028-0000000000c1', '00000000-0000-0000-0028-0000000000b1', 'Carta uno'),
    ('00000000-0000-0000-0028-0000000000c2', '00000000-0000-0000-0028-0000000000b1', 'Carta due'),
    ('00000000-0000-0000-0028-0000000000c7', '00000000-0000-0000-0028-0000000000b2', 'Altro spazio'),
    ('00000000-0000-0000-0028-0000000000c8', '00000000-0000-0000-0028-0000000000b3', 'Altrui');
-- Sezioni: s1 (risparmio), s2 (investimento), s4 (archiviata) e s5 (da cancellare nella prova 11) sotto c1; s3 sotto c2;
-- s7 sotto c7 (altro spazio); s8 sotto c8 (spazio altrui).
insert into public.cards (id, space_id, name, kind, parent_id, archived) values
    ('00000000-0000-0000-0028-0000000000e1', '00000000-0000-0000-0028-0000000000b1', 'Salvadanaio', 'risparmio', '00000000-0000-0000-0028-0000000000c1', false),
    ('00000000-0000-0000-0028-0000000000e2', '00000000-0000-0000-0028-0000000000b1', 'Investimento', 'investimento', '00000000-0000-0000-0028-0000000000c1', false),
    ('00000000-0000-0000-0028-0000000000e3', '00000000-0000-0000-0028-0000000000b1', 'Salvadanaio due', 'risparmio', '00000000-0000-0000-0028-0000000000c2', false),
    ('00000000-0000-0000-0028-0000000000e4', '00000000-0000-0000-0028-0000000000b1', 'Sezione archiviata', 'risparmio', '00000000-0000-0000-0028-0000000000c1', true),
    ('00000000-0000-0000-0028-0000000000e5', '00000000-0000-0000-0028-0000000000b1', 'Da cancellare', 'risparmio', '00000000-0000-0000-0028-0000000000c1', false),
    ('00000000-0000-0000-0028-0000000000e7', '00000000-0000-0000-0028-0000000000b2', 'Sezione altro spazio', 'risparmio', '00000000-0000-0000-0028-0000000000c7', false),
    ('00000000-0000-0000-0028-0000000000e8', '00000000-0000-0000-0028-0000000000b3', 'Sezione altrui', 'risparmio', '00000000-0000-0000-0028-0000000000c8', false);
-- Nomi degli uuid: s1 = e1, s2 = e2, s3 = e3, s4 = e4, s5 = e5, s7 = e7, s8 = e8.

-- 01. accettato: la carta punta alla sua sezione, e il valore resta scritto.
do $$
declare
    v_sezione uuid;
begin
    update public.cards set roundup_to_id = '00000000-0000-0000-0028-0000000000e1'
     where id = '00000000-0000-0000-0028-0000000000c1';
    select roundup_to_id into v_sezione from public.cards where id = '00000000-0000-0000-0028-0000000000c1';
    insert into esiti values ('01 accettato: c1 punta alla sua sezione s1, il valore resta scritto',
        case when v_sezione = '00000000-0000-0000-0028-0000000000e1' then 'ok' else 'KO: roundup_to_id ' || coalesce(v_sezione::text, 'null') end);
exception when others then
    insert into esiti values ('01 accettato: c1 punta alla sua sezione s1, il valore resta scritto', 'KO: ' || sqlerrm);
end $$;

-- 02. rifiutato: la sezione di un'altra carta (s3 e figlia di c2).
do $$ begin
    update public.cards set roundup_to_id = '00000000-0000-0000-0028-0000000000e3'
     where id = '00000000-0000-0000-0028-0000000000c1';
    insert into esiti values ('02 rifiutato: sezione di un''altra carta', 'KO: accettato');
exception when others then
    insert into esiti values ('02 rifiutato: sezione di un''altra carta',
        case when sqlerrm like 'La sezione degli spiccioli%' then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- 03. rifiutato: una sezione archiviata (s4).
do $$ begin
    update public.cards set roundup_to_id = '00000000-0000-0000-0028-0000000000e4'
     where id = '00000000-0000-0000-0028-0000000000c1';
    insert into esiti values ('03 rifiutato: sezione archiviata', 'KO: accettato');
exception when others then
    insert into esiti values ('03 rifiutato: sezione archiviata',
        case when sqlerrm like 'La sezione degli spiccioli%' then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- 04. rifiutato: la sezione di una carta di un altro spazio (s7 sotto c7, in b2).
do $$ begin
    update public.cards set roundup_to_id = '00000000-0000-0000-0028-0000000000e7'
     where id = '00000000-0000-0000-0028-0000000000c1';
    insert into esiti values ('04 rifiutato: sezione di una carta di un altro spazio', 'KO: accettato');
exception when others then
    insert into esiti values ('04 rifiutato: sezione di una carta di un altro spazio',
        case when sqlerrm like 'La sezione degli spiccioli%' then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- 05. rifiutato: una carta di pagamento (c2), non una sezione.
do $$ begin
    update public.cards set roundup_to_id = '00000000-0000-0000-0028-0000000000c2'
     where id = '00000000-0000-0000-0028-0000000000c1';
    insert into esiti values ('05 rifiutato: una carta di pagamento al posto di una sezione', 'KO: accettato');
exception when others then
    insert into esiti values ('05 rifiutato: una carta di pagamento al posto di una sezione',
        case when sqlerrm like 'La sezione degli spiccioli%' then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- 06. rifiutato: una sezione con roundup_to_id (s1 -> s2). Il trigger before scatta prima dei check e risponde col suo
-- messaggio (s2 non e figlia di s1): si accetta solo quello. Il vincolo cards_spiccioli_solo_pagamento lo prova la 12.
do $$ begin
    update public.cards set roundup_to_id = '00000000-0000-0000-0028-0000000000e2'
     where id = '00000000-0000-0000-0028-0000000000e1';
    insert into esiti values ('06 rifiutato: una sezione con roundup_to_id', 'KO: accettato');
exception when others then
    insert into esiti values ('06 rifiutato: una sezione con roundup_to_id',
        case when sqlerrm like 'La sezione degli spiccioli%' then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- 07. accettato: togliere l'impostazione (c1 torna a null).
do $$
declare
    v_trovata boolean;
    v_sezione uuid;
begin
    update public.cards set roundup_to_id = null where id = '00000000-0000-0000-0028-0000000000c1';
    select true, roundup_to_id into v_trovata, v_sezione from public.cards where id = '00000000-0000-0000-0028-0000000000c1';
    insert into esiti values ('07 accettato: togliere l''impostazione (null)',
        case when v_trovata and v_sezione is null then 'ok'
             else 'KO: trovata=' || coalesce(v_trovata::text, 'no') || ' roundup_to_id=' || coalesce(v_sezione::text, 'null') end);
exception when others then
    insert into esiti values ('07 accettato: togliere l''impostazione (null)', 'KO: ' || sqlerrm);
end $$;

-- 08. accettato: con c1 -> s2 impostato, archiviare s2 riesce (il collegamento non blocca l'archiviazione) e un update del solo nome di c1 passa.
do $$
declare
    v_nome text;
    v_sezione uuid;
begin
    update public.cards set roundup_to_id = '00000000-0000-0000-0028-0000000000e2'
     where id = '00000000-0000-0000-0028-0000000000c1';
    update public.cards set archived = true where id = '00000000-0000-0000-0028-0000000000e2';
    update public.cards set name = 'Carta uno rinominata' where id = '00000000-0000-0000-0028-0000000000c1';
    select name, roundup_to_id into v_nome, v_sezione from public.cards where id = '00000000-0000-0000-0028-0000000000c1';
    insert into esiti values ('08 accettato: archiviare la sezione collegata e rinominare la carta',
        case when v_nome = 'Carta uno rinominata' and v_sezione = '00000000-0000-0000-0028-0000000000e2' then 'ok'
             else 'KO: nome ' || coalesce(v_nome, 'null') || ' roundup_to_id ' || coalesce(v_sezione::text, 'null') end);
exception when others then
    insert into esiti values ('08 accettato: archiviare la sezione collegata e rinominare la carta', 'KO: ' || sqlerrm);
end $$;

-- 08b. accettato: con c1 -> s2 e s2 archiviata (lo stato lasciato dalla 08), riscrivere lo stesso valore insieme a un altro
-- nome passa e il valore resta s2. E cio che fa l'app: AggiornaAsync riscrive sempre la colonna. L'update nomina roundup_to_id,
-- quindi il trigger scatta, ma il valore e uguale al vecchio e la guardia non controlla.
do $$
declare
    v_nome text;
    v_sezione uuid;
begin
    update public.cards set name = 'Carta uno di nuovo', roundup_to_id = '00000000-0000-0000-0028-0000000000e2'
     where id = '00000000-0000-0000-0028-0000000000c1';
    select name, roundup_to_id into v_nome, v_sezione from public.cards where id = '00000000-0000-0000-0028-0000000000c1';
    insert into esiti values ('08b accettato: riscrivere lo stesso valore stantio (sezione archiviata) con un altro nome',
        case when v_nome = 'Carta uno di nuovo' and v_sezione = '00000000-0000-0000-0028-0000000000e2' then 'ok'
             else 'KO: nome ' || coalesce(v_nome, 'null') || ' roundup_to_id ' || coalesce(v_sezione::text, 'null') end);
exception when others then
    insert into esiti values ('08b accettato: riscrivere lo stesso valore stantio (sezione archiviata) con un altro nome', 'KO: ' || sqlerrm);
end $$;

-- 09. accettato: un trasferimento dalla carta alla sezione, importo 0.90, nota Spiccioli (le regole dei trasferimenti di oggi).
do $$
declare
    v_trovato boolean;
begin
    insert into public.card_transfers (id, space_id, from_card_id, to_card_id, amount, note)
    values ('00000000-0000-0000-0028-000000000101', '00000000-0000-0000-0028-0000000000b1',
            '00000000-0000-0000-0028-0000000000c1', '00000000-0000-0000-0028-0000000000e1', 0.90, 'Spiccioli');
    select true into v_trovato from public.card_transfers
     where id = '00000000-0000-0000-0028-000000000101' and amount = 0.90 and note = 'Spiccioli';
    insert into esiti values ('09 accettato: trasferimento c1 -> s1 di 0.90 con nota Spiccioli',
        case when v_trovato then 'ok' else 'KO: riga non trovata' end);
exception when others then
    insert into esiti values ('09 accettato: trasferimento c1 -> s1 di 0.90 con nota Spiccioli', 'KO: ' || sqlerrm);
end $$;

-- 10. rifiutato: trasferimento verso una sezione archiviata (s4).
do $$ begin
    insert into public.card_transfers (space_id, from_card_id, to_card_id, amount, note)
    values ('00000000-0000-0000-0028-0000000000b1', '00000000-0000-0000-0028-0000000000c1',
            '00000000-0000-0000-0028-0000000000e4', 0.90, 'Spiccioli');
    insert into esiti values ('10 rifiutato: trasferimento verso una sezione archiviata', 'KO: accettato');
exception when others then
    insert into esiti values ('10 rifiutato: trasferimento verso una sezione archiviata',
        case when sqlerrm like 'La carta di arrivo%' then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- 11. cancellare la sezione collegata (come postgres) lascia roundup_to_id null (on delete set null).
do $$
declare
    v_trovata boolean;
    v_sezione uuid;
begin
    update public.cards set roundup_to_id = '00000000-0000-0000-0028-0000000000e5'
     where id = '00000000-0000-0000-0028-0000000000c1';
    delete from public.cards where id = '00000000-0000-0000-0028-0000000000e5';
    select true, roundup_to_id into v_trovata, v_sezione from public.cards where id = '00000000-0000-0000-0028-0000000000c1';
    insert into esiti values ('11 cancellare la sezione collegata lascia roundup_to_id null',
        case when v_trovata and v_sezione is null then 'ok'
             else 'KO: trovata=' || coalesce(v_trovata::text, 'no') || ' roundup_to_id=' || coalesce(v_sezione::text, 'null') end);
exception when others then
    insert into esiti values ('11 cancellare la sezione collegata lascia roundup_to_id null', 'KO: ' || sqlerrm);
end $$;

-- 12. rifiutato: il vincolo cards_spiccioli_solo_pagamento nel comportamento. Si spegne il trigger per far arrivare l'update
-- al check: una sezione (s1) con roundup_to_id (s2) deve essere rifiutata con il nome del vincolo. Il trigger si riabilita
-- in tutti i rami (successo ed eccezione) prima di scrivere l'esito.
do $$ begin
    alter table public.cards disable trigger cards_spiccioli_validi;
    update public.cards set roundup_to_id = '00000000-0000-0000-0028-0000000000e2'
     where id = '00000000-0000-0000-0028-0000000000e1';
    alter table public.cards enable trigger cards_spiccioli_validi;
    insert into esiti values ('12 rifiutato: una sezione con roundup_to_id, vincolo cards_spiccioli_solo_pagamento (trigger spento)', 'KO: accettato');
exception when others then
    alter table public.cards enable trigger cards_spiccioli_validi;
    insert into esiti values ('12 rifiutato: una sezione con roundup_to_id, vincolo cards_spiccioli_solo_pagamento (trigger spento)',
        case when sqlerrm like '%cards_spiccioli_solo_pagamento%' then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- Prove 30-35: col ruolo dell'app (authenticated, con la RLS), non come amministratore. L'identita la legge auth.uid()
-- da request.jwt.claims. Il ruolo torna a postgres prima di scrivere in esiti (la tabella temporanea e sua), e nel ramo
-- d'errore lo riporta il rollback del blocco. L'utente di prova e membro di b1, non di b3.

-- 30. accettato: c1 -> s1 (la sezione attiva della carta) col ruolo authenticated.
do $$
declare
    v_sezione uuid;
begin
    set local role authenticated;
    set local request.jwt.claims = '{"sub":"00000000-0000-0000-0028-0000000000a1","role":"authenticated"}';
    update public.cards set roundup_to_id = '00000000-0000-0000-0028-0000000000e1'
     where id = '00000000-0000-0000-0028-0000000000c1';
    select roundup_to_id into v_sezione from public.cards where id = '00000000-0000-0000-0028-0000000000c1';
    reset role;
    reset request.jwt.claims;
    insert into esiti values ('30 accettato: c1 -> s1 col ruolo authenticated',
        case when v_sezione = '00000000-0000-0000-0028-0000000000e1' then 'ok' else 'KO: roundup_to_id ' || coalesce(v_sezione::text, 'null') end);
exception when others then
    reset role;
    insert into esiti values ('30 accettato: c1 -> s1 col ruolo authenticated', 'KO: ' || sqlerrm);
end $$;

-- 31. rifiutato: la sezione di un'altra carta (s3) col ruolo authenticated.
do $$ begin
    set local role authenticated;
    set local request.jwt.claims = '{"sub":"00000000-0000-0000-0028-0000000000a1","role":"authenticated"}';
    update public.cards set roundup_to_id = '00000000-0000-0000-0028-0000000000e3'
     where id = '00000000-0000-0000-0028-0000000000c1';
    reset role;
    reset request.jwt.claims;
    insert into esiti values ('31 rifiutato: sezione di un''altra carta col ruolo authenticated', 'KO: accettato');
exception when others then
    reset role;
    insert into esiti values ('31 rifiutato: sezione di un''altra carta col ruolo authenticated',
        case when sqlerrm like 'La sezione degli spiccioli%' then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- 32. rifiutato: sezione archiviata (s4) col ruolo authenticated.
do $$ begin
    set local role authenticated;
    set local request.jwt.claims = '{"sub":"00000000-0000-0000-0028-0000000000a1","role":"authenticated"}';
    update public.cards set roundup_to_id = '00000000-0000-0000-0028-0000000000e4'
     where id = '00000000-0000-0000-0028-0000000000c1';
    reset role;
    reset request.jwt.claims;
    insert into esiti values ('32 rifiutato: sezione archiviata col ruolo authenticated', 'KO: accettato');
exception when others then
    reset role;
    insert into esiti values ('32 rifiutato: sezione archiviata col ruolo authenticated',
        case when sqlerrm like 'La sezione degli spiccioli%' then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- 33. rifiutato: la carta di uno spazio non suo (c8, in b3). L'update non da errore: la RLS di cards_update non fa vedere
-- la riga a chi non e membro di b3, quindi zero righe toccate e il trigger non scatta. E "ok" se dopo (come postgres) il
-- roundup_to_id di c8 e ancora null: come postgres, senza RLS, la stessa riga si sarebbe aggiornata.
do $$
declare
    v_sezione uuid;
begin
    set local role authenticated;
    set local request.jwt.claims = '{"sub":"00000000-0000-0000-0028-0000000000a1","role":"authenticated"}';
    update public.cards set roundup_to_id = '00000000-0000-0000-0028-0000000000e8'
     where id = '00000000-0000-0000-0028-0000000000c8';
    reset role;
    reset request.jwt.claims;
    select roundup_to_id into v_sezione from public.cards where id = '00000000-0000-0000-0028-0000000000c8';
    insert into esiti values ('33 rifiutato: carta di uno spazio non suo (zero righe toccate, resta null)',
        case when v_sezione is null then 'ok' else 'KO: roundup_to_id ' || v_sezione::text end);
exception when others then
    reset role;
    insert into esiti values ('33 rifiutato: carta di uno spazio non suo (zero righe toccate, resta null)', 'KO: ' || sqlerrm);
end $$;

-- 34. rifiutato: insert di una carta nuova con roundup_to_id. Manca il grant di insert sulla colonna: permission denied.
do $$ begin
    set local role authenticated;
    set local request.jwt.claims = '{"sub":"00000000-0000-0000-0028-0000000000a1","role":"authenticated"}';
    insert into public.cards (space_id, created_by, name, roundup_to_id)
    values ('00000000-0000-0000-0028-0000000000b1', '00000000-0000-0000-0028-0000000000a1', 'Carta con spiccioli',
            '00000000-0000-0000-0028-0000000000e1');
    reset role;
    reset request.jwt.claims;
    insert into esiti values ('34 rifiutato: insert di una carta con roundup_to_id (nessun grant di insert)', 'KO: accettato');
exception when others then
    reset role;
    insert into esiti values ('34 rifiutato: insert di una carta con roundup_to_id (nessun grant di insert)',
        case when sqlerrm like 'permission denied%' then 'ok' else 'KO: ' || sqlerrm end);
end $$;

-- 35. accettato, ruolo authenticated: la stessa scrittura "stesso valore stantio" della 08b, con un altro nome.
-- Dopo la 30 c1 punta a s1, quindi lo stato va preparato come postgres: s2 si riattiva per un attimo, c1 la punta (il trigger
-- la accetta perche attiva), poi s2 si archivia di nuovo. Cosi c1 -> s2 archiviata, come lasciato dalla 08.
update public.cards set archived = false where id = '00000000-0000-0000-0028-0000000000e2';
update public.cards set roundup_to_id = '00000000-0000-0000-0028-0000000000e2' where id = '00000000-0000-0000-0028-0000000000c1';
update public.cards set archived = true where id = '00000000-0000-0000-0028-0000000000e2';

do $$
declare
    v_nome text;
    v_sezione uuid;
begin
    set local role authenticated;
    set local request.jwt.claims = '{"sub":"00000000-0000-0000-0028-0000000000a1","role":"authenticated"}';
    update public.cards set name = 'Carta uno ancora', roundup_to_id = '00000000-0000-0000-0028-0000000000e2'
     where id = '00000000-0000-0000-0028-0000000000c1';
    select name, roundup_to_id into v_nome, v_sezione from public.cards where id = '00000000-0000-0000-0028-0000000000c1';
    reset role;
    reset request.jwt.claims;
    insert into esiti values ('35 accettato: riscrivere lo stesso valore stantio (sezione archiviata) col ruolo authenticated',
        case when v_nome = 'Carta uno ancora' and v_sezione = '00000000-0000-0000-0028-0000000000e2' then 'ok'
             else 'KO: nome ' || coalesce(v_nome, 'null') || ' roundup_to_id ' || coalesce(v_sezione::text, 'null') end);
exception when others then
    reset role;
    insert into esiti values ('35 accettato: riscrivere lo stesso valore stantio (sezione archiviata) col ruolo authenticated', 'KO: ' || sqlerrm);
end $$;

-- Catalogo.
insert into esiti
select 'FK cards_roundup_to_id_fkey su cards con on delete set null',
       case when exists (select 1 from pg_constraint k
                          where k.conrelid = 'public.cards'::regclass and k.conname = 'cards_roundup_to_id_fkey'
                            and k.contype = 'f' and k.confdeltype = 'n'
                            and k.confrelid = 'public.cards'::regclass)
            then 'ok' else 'KO' end;

insert into esiti
select 'vincolo cards_spiccioli_solo_pagamento convalidato',
       case when exists (select 1 from pg_constraint k
                          where k.conrelid = 'public.cards'::regclass and k.conname = 'cards_spiccioli_solo_pagamento'
                            and k.contype = 'c' and k.convalidated)
            then 'ok' else 'KO' end;

insert into esiti
select 'vincolo cards_spiccioli_diversa non esiste piu',
       case when not exists (select 1 from pg_constraint k
                              where k.conrelid = 'public.cards'::regclass and k.conname = 'cards_spiccioli_diversa')
            then 'ok' else 'KO' end;

insert into esiti
select 'indice parziale cards_roundup_idx',
       case when exists (select 1 from pg_indexes i
                          where i.schemaname = 'public' and i.tablename = 'cards' and i.indexname = 'cards_roundup_idx'
                            and i.indexdef like '%(roundup_to_id)%' and i.indexdef like '%WHERE (roundup_to_id IS NOT NULL)%')
            then 'ok' else 'KO' end;

insert into esiti
select 'trigger cards_spiccioli_validi: before, insert e update di roundup_to_id, esegue check_card_roundup',
       case when exists (select 1 from pg_trigger t
                          where t.tgrelid = 'public.cards'::regclass and t.tgname = 'cards_spiccioli_validi'
                            and t.tgfoid = 'public.check_card_roundup'::regproc
                            and (t.tgtype & 2) = 2 and (t.tgtype & 4) = 4 and (t.tgtype & 16) = 16
                            and pg_get_triggerdef(t.oid) like '%UPDATE OF roundup_to_id%')
            then 'ok' else 'KO' end;

insert into esiti
select 'trigger cards_spiccioli_validi abilitato (dopo la prova 12)',
       case when exists (select 1 from pg_trigger t
                          where t.tgrelid = 'public.cards'::regclass and t.tgname = 'cards_spiccioli_validi'
                            and t.tgenabled = 'O')
            then 'ok' else 'KO' end;

insert into esiti
select 'funzione check_card_roundup non eseguibile da anon ne da authenticated',
       case when not has_function_privilege('anon', 'public.check_card_roundup()', 'EXECUTE')
             and not has_function_privilege('authenticated', 'public.check_card_roundup()', 'EXECUTE')
            then 'ok' else 'KO' end;

insert into esiti
select 'authenticated: update si, insert no su cards.roundup_to_id',
       case when has_column_privilege('authenticated', 'public.cards', 'roundup_to_id', 'UPDATE')
             and not has_column_privilege('authenticated', 'public.cards', 'roundup_to_id', 'INSERT')
            then 'ok' else 'KO' end;

insert into esiti
select 'anon: nessun privilegio su cards.roundup_to_id',
       case when not has_column_privilege('anon', 'public.cards', 'roundup_to_id', 'SELECT')
             and not has_column_privilege('anon', 'public.cards', 'roundup_to_id', 'INSERT')
             and not has_column_privilege('anon', 'public.cards', 'roundup_to_id', 'UPDATE')
            then 'ok' else 'KO' end;

select controllo, esito from esiti order by 1;

rollback;
