-- database: produzione (Supabase), da incollare nel SQL Editor di Supabase; da lanciare dopo 2026-12-21_api-agente (già lanciato) e PRIMA di pubblicare l'app nuova
-- copia di supabase/migrations/20261222100000_tetto_entrate_agente.sql del 2026-12-22
-- =====================================================================================
-- Eton — API per l'agente: l'agente registra un'entrata fino a 10.000 € (a 500 € resta fuori uno
-- stipendio); le spese restano a 500 €. Ridefinisce solo agent_add_movement, con la stessa firma.
-- Idempotente e rieseguibile.
--
-- Dipende da 20261221900000_api_agente.sql. Rilanciare DOPO questo lo script del 2026-12-21 riporta le
-- entrate a 500 €: in quel caso va rilanciato anche questo.
-- =====================================================================================

-- ---------- prerequisiti ----------
do $$
begin
    if to_regprocedure('public.agent_add_movement(text,text,text,numeric,text,text,date,uuid,boolean)') is null then
        raise exception 'Manca lo script dell''API per l''agente (2026-12-21_api-agente): lancialo prima di questo.';
    end if;
end;
$$;

-- ---------- agent_add_movement: una spesa o un'entrata ----------
-- p_request_id lo sceglie l'agente per ogni voce: rimandato, non crea un secondo movimento. Il doppione
-- si riconosce prima di ogni altro controllo, così un rinvio non diventa un errore se nel frattempo
-- i dati o il tetto sono cambiati. Una carta-fondo non si usa con la carta: la spesa si scrive sul
-- fondo (expenses_carta_o_fondo vieta entrambi), come fa l'app.
-- La carta di una spesa si decide così: p_card_id indicato (con p_no_card è un rifiuto); altrimenti p_no_card
-- vero vuol dire nessuna carta; altrimenti la carta del budget della categoria che vale nel mese della data,
-- poi la principale, poi nessuna, purché usabili (di pagamento, attive, senza fondo). È la stessa precedenza
-- del pannello «Segna» dell'app (PagataCon.Corrente), e il nome della categoria si confronta come lì,
-- per uguaglianza esatta. Un'entrata non ha carta. Le risposte creata e gia_registrata dicono la carta del
-- movimento com'è ora (agent_movement_card), così l'agente sa dove è finita la spesa.
create or replace function public.agent_add_movement(
    p_key         text,
    p_request_id  text,
    p_kind        text,
    p_amount      numeric,
    p_description text,
    p_category    text,
    p_spent_on    date default null,
    p_card_id     uuid default null,
    p_no_card     boolean default false
)
returns jsonb
language plpgsql security definer volatile
set search_path = pg_catalog, public, pg_temp as $$
declare
    c_azione      constant text    := 'agent_add_movement';
    c_spesa_max   constant numeric := 500;
    c_entrata_max constant numeric := 10000;

    v_key         public.assistant_keys;
    v_exp         uuid;
    v_desc        text := btrim(p_description);
    v_cat         text;
    v_oggi        date := (now() at time zone 'Europe/Rome')::date;
    v_data        date;
    v_carta       uuid;
    v_fondo       uuid;
    v_nuova       uuid;
    v_max         numeric := case when p_kind = 'income' then c_entrata_max else c_spesa_max end;
begin
    v_key := public.agent_key(p_key);

    begin
        if not ('movimenti' = any (v_key.scopes)) then
            raise exception 'questa chiave non ha il permesso «movimenti»';
        end if;

        if p_request_id is null or length(btrim(p_request_id)) = 0 or length(p_request_id) > 100 then
            raise exception 'request_id mancante o troppo lungo: da 1 a 100 caratteri';
        end if;

        -- Doppione: non crea nulla e non tocca il movimento esistente (id null se è stato cancellato).
        select c.expense_id into v_exp
          from public.assistant_calls c
         where c.key_id = v_key.id and c.request_id = p_request_id;
        if found then
            return public.agent_reply(v_key.id, c_azione, 'gia_registrata', v_exp)
                || jsonb_build_object('carta', public.agent_movement_card(v_exp));
        end if;

        if p_kind is null or p_kind not in ('expense', 'income') then
            raise exception 'tipo non valido: expense (spesa) o income (entrata)';
        end if;

        -- Da 0,01 al massimo del tipo (v_max), al massimo due decimali (numeric(12,2) arrotonderebbe in silenzio).
        -- Anche NaN e Infinity escono qui: per numeric sono maggiori di ogni numero.
        if p_amount is null or p_amount < 0.01 or p_amount > v_max or p_amount <> round(p_amount, 2) then
            raise exception 'importo non valido: deve essere fra 0,01 e % euro, con al massimo due decimali', replace(to_char(v_max, 'FM999,999'), ',', '.');
        end if;

        if v_desc is null or length(v_desc) = 0 or length(v_desc) > 200 or v_desc ~ '[[:cntrl:]]' then
            raise exception 'descrizione non valida: da 1 a 200 caratteri, senza a capo né caratteri di controllo';
        end if;

        -- La categoria si cerca senza badare alle maiuscole e si salva col nome dell'elenco.
        select a.nome into v_cat
          from public.agent_categories(v_key.space_id, p_kind) as a(nome)
         where lower(a.nome) = lower(btrim(p_category))
         limit 1;
        if not found then
            if p_kind = 'income' then
                raise exception 'categoria di entrata non trovata: usane una di quelle di agent_context';
            end if;
            raise exception 'categoria non trovata: usane una di quelle di agent_context, o creala con agent_create_category';
        end if;

        -- Al più 31 giorni fa, al più domani (il fuso della persona può essere avanti di un giorno su Roma).
        v_data := coalesce(p_spent_on, v_oggi);
        if v_data > v_oggi + 1 or v_data < v_oggi - 31 then
            raise exception 'data non valida: al più 31 giorni fa e al più domani';
        end if;

        if p_card_id is not null then
            if p_kind = 'income' then
                raise exception 'un''entrata non si collega a una carta: lascia vuota la carta';
            end if;
            if coalesce(p_no_card, false) then
                raise exception 'o una carta o p_no_card: non tutti e due';
            end if;

            v_fondo := public.agent_card_fund(v_key.space_id, p_card_id);
            if v_fondo is null then
                v_carta := p_card_id;
            else
                perform 1 from public.recurring_expenses r
                 where r.id = v_fondo and r.space_id = v_key.space_id and r.is_fund;
                if not found then
                    raise exception 'questa carta è alimentata da un fondo che non è più attivo: scegli un''altra carta';
                end if;
            end if;
        elsif p_kind = 'expense' and not coalesce(p_no_card, false) then
            -- Il budget della categoria nel mese della data (al più uno: category_budgets_no_overlap); la sua carta, se è usabile, altrimenti la principale.
            select c.id into v_carta
              from public.category_budgets b
              join public.cards c on c.id = b.card_id
             where b.space_id = v_key.space_id and b.category = v_cat
               and b.starts_on <= v_data
               and (b.ends_on is null or b.ends_on >= date_trunc('month', v_data::timestamp)::date)
               and c.space_id = v_key.space_id and c.kind = 'pagamento'
               and not c.archived and c.deleted_at is null and c.fund_id is null;

            if v_carta is null then
                select c.id into v_carta
                  from public.cards c
                 where c.space_id = v_key.space_id and c.is_primary and c.kind = 'pagamento'
                   and not c.archived and c.deleted_at is null and c.fund_id is null;
            end if;
        end if;

        if public.agent_remaining_today(v_key.id, 'movimenti') <= 0 then
            raise exception 'tetto giornaliero dei movimenti raggiunto per questa chiave: riprova domani';
        end if;

        insert into public.expenses (space_id, paid_by, amount, description, category, spent_on, kind, card_id, fund_id)
        values (v_key.space_id, v_key.user_id, p_amount, v_desc, v_cat, v_data, p_kind, v_carta, v_fondo)
        returning id into v_nuova;
    exception when integrity_constraint_violation or raise_exception then
        return public.agent_reply(v_key.id, c_azione, 'rifiutata', null, sqlerrm);
    end;

    return public.agent_reply(v_key.id, c_azione, 'creata', v_nuova, null, p_request_id)
        || jsonb_build_object('carta', public.agent_movement_card(v_nuova));
end;
$$;

revoke all on function public.agent_add_movement(text, text, text, numeric, text, text, date, uuid, boolean) from public, anon, authenticated;
grant execute on function public.agent_add_movement(text, text, text, numeric, text, text, date, uuid, boolean) to anon;

-- ---------- guardia ----------
-- create or replace tiene i permessi che trova: qui si controlla che siano quelli voluti.
do $$
begin
    if not has_function_privilege('anon', 'public.agent_add_movement(text,text,text,numeric,text,text,date,uuid,boolean)', 'EXECUTE') then
        raise exception 'funzione non eseguibile da anon: agent_add_movement';
    end if;
    if has_function_privilege('authenticated', 'public.agent_add_movement(text,text,text,numeric,text,text,date,uuid,boolean)', 'EXECUTE') then
        raise exception 'funzione eseguibile da authenticated: agent_add_movement';
    end if;
end;
$$;
