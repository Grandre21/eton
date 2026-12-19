-- database: produzione (Supabase), da incollare nel SQL Editor di Supabase; solo per disfare la conversione: da lanciare dopo 2026-12-19_conversione, e prima che l'app abbia scritto altro sulle carte nuove
-- =====================================================================================
-- Eton — conversione dello storico, INDIETRO. Rimette com'erano le righe che la conversione ha
-- cambiato o tolto, e toglie quelle che ha creato, leggendo la tabella conversione_d1_riserva; poi
-- toglie la riserva stessa. Il corpo fa un solo giro sulla riserva dall'ultima riga alla prima: ogni
-- modifica si disfa prima di quelle che la precedevano (per esempio una spesa dei fondi finita fra le
-- azioni torna prima com'era dopo il passo 6, poi com'era all'inizio), e le carte nuove si cancellano
-- per ultime, quando nessuna riga punta più a loro.
--
-- ATTENZIONE: le spese o i trasferimenti che l'app ha scritto sulle carte nuove DOPO la conversione
-- vanno persi (le carte nuove si cancellano, e con loro i trasferimenti e i passaggi automatici che le
-- toccano; le spese restano ma senza carta). Disfare subito, prima di usare l'app.
--
-- Non rimette version e updated_at delle righe toccate: i trigger li fanno crescere a ogni update e
-- non c'è modo di tornare indietro. Nessun dato personale in questo file.
-- =====================================================================================

begin;

-- ===== stop se non c'è niente da disfare =====
do $$
begin
    if to_regclass('public.conversione_d1_riserva') is null then
        raise exception 'Non c''è niente da disfare: la conversione non è stata fatta (manca la tabella conversione_d1_riserva).';
    end if;
    if not exists (select 1 from public.conversione_d1_riserva) then
        raise exception 'Non c''è niente da disfare: la riserva della conversione è vuota.';
    end if;
end;
$$;

-- ===== il riepilogo: quante righe in riserva per tipo e quante rimesse a posto =====
drop table if exists pg_temp.cd1_indietro;
create temp table cd1_indietro (tipo text primary key, in_riserva int not null, rimesse int not null default 0);

insert into pg_temp.cd1_indietro (tipo, in_riserva)
select r.tipo, count(*) from public.conversione_d1_riserva r group by r.tipo;

-- ===== il giro all'indietro =====
do $$
declare
    rec_r record;
    v_righe int;
begin
    for rec_r in select * from public.conversione_d1_riserva order by n desc loop
        v_righe := 0;

        if rec_r.tipo = 'spesa_spostata' then
            -- Prima card_id e fund_id insieme da `prima`: il vincolo expenses_carta_o_fondo vale a fine istruzione.
            update public.expenses
               set card_id = (rec_r.prima ->> 'card_id')::uuid,
                   fund_id = (rec_r.prima ->> 'fund_id')::uuid
             where id = rec_r.id;
            get diagnostics v_righe = row_count;

        elsif rec_r.tipo in ('spesa_tolta', 'ricarica_tolta') then
            -- Con tutte le colonne di `prima`: id, version, created_at e updated_at compresi.
            insert into public.expenses
            select (jsonb_populate_record(null::public.expenses, rec_r.prima)).*;
            get diagnostics v_righe = row_count;

        elsif rec_r.tipo = 'trasferimento_spostato' then
            update public.card_transfers
               set from_card_id = (rec_r.prima ->> 'from_card_id')::uuid,
                   to_card_id   = (rec_r.prima ->> 'to_card_id')::uuid
             where id = rec_r.id;
            get diagnostics v_righe = row_count;

        elsif rec_r.tipo = 'ricorrente_finita' then
            update public.recurring_expenses
               set ends_on = (rec_r.prima ->> 'ends_on')::date
             where id = rec_r.id;
            get diagnostics v_righe = row_count;

        elsif rec_r.tipo = 'carta_archiviata' then
            update public.cards
               set archived = (rec_r.prima ->> 'archived')::boolean
             where id = rec_r.id;
            get diagnostics v_righe = row_count;

        elsif rec_r.tipo = 'trasferimento_nuovo' then
            delete from public.card_transfers where id = rec_r.id;
            get diagnostics v_righe = row_count;

        elsif rec_r.tipo = 'regola_nuova' then
            delete from public.card_transfer_rules where id = rec_r.id;
            get diagnostics v_righe = row_count;

        elsif rec_r.tipo in ('carta_nuova', 'carta_segnaposto') then
            -- Le sezioni hanno una riga di riserva più recente della loro madre: spariscono prima.
            delete from public.cards where id = rec_r.id;
            get diagnostics v_righe = row_count;
        end if;

        update pg_temp.cd1_indietro set rimesse = rimesse + v_righe where tipo = rec_r.tipo;
    end loop;
end;
$$;

-- ===== la riserva non serve più =====
drop table public.conversione_d1_riserva;

commit;

-- ===== riepilogo: righe in riserva e righe rimesse a posto, per tipo =====
-- La tabella temporanea sopravvive al commit: il riepilogo si legge dopo che tutto è salvato.
select tipo, in_riserva, rimesse from pg_temp.cd1_indietro order by tipo;
