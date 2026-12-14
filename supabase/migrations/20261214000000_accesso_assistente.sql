-- =====================================================================================
-- Eton — accesso per un assistente esterno (Muse): una chiave, uno spazio, una sola funzione.
-- Idempotente e rieseguibile.
--
-- L'assistente non è una persona di Eton e non ha un account: ha la chiave pubblica del progetto
-- (quella dentro il JavaScript, che chiunque scarica) più un segreto generato da Eton e legato a
-- UNA persona e a UN suo spazio. Con quei due valori può chiamare una sola funzione, che crea
-- spese in quello spazio e basta: niente letture, niente modifiche, niente cancellazioni, nessun
-- altro spazio. Il segreto non è mai salvato: nel database c'è solo la sua impronta sha256 (il
-- segreto è casuale a 256 bit, quindi l'impronta senza sale basta e permette di cercare la riga
-- con un indice).
--
-- Dipende da: 20260811000000_initial_schema.sql (spaces, space_members, pgcrypto nello schema
-- extensions), 20260824000000_spese.sql e 20261020000000_rate_entrate.sql (expenses con kind),
-- 20261207010000_limiti_campi.sql (i tetti su description e category, che qui valgono come per
-- chiunque).
-- =====================================================================================

-- ---------- assistant_keys: le chiavi ----------
-- user_id è il titolare: diventa paid_by delle spese create, quindi le spese dell'assistente
-- risultano pagate da una persona vera e seguono le sue stesse regole di visibilità e modifica.
-- La FK composita su space_members fa sì che un membro rimosso dallo spazio perda la chiave, e la
-- FK su auth.users che chi cancella l'account la perda; la FK su spaces che uno spazio eliminato
-- porti via le sue chiavi. Il segreto vale al più 90 giorni e non si rinnova: se ne crea un altro.
create table if not exists public.assistant_keys (
    id          uuid primary key default gen_random_uuid(),
    user_id     uuid not null references auth.users (id) on delete cascade,
    space_id    uuid not null references public.spaces (id) on delete cascade,
    foreign key (space_id, user_id)
        references public.space_members (space_id, user_id) on delete cascade,

    -- sha256 del segreto: 32 byte esatti. Unique perché è anche la chiave di ricerca.
    key_hash    bytea not null unique check (octet_length(key_hash) = 32),

    label       text not null default 'Assistente'
                    check (length(btrim(label)) between 1 and 60 and length(label) <= 60),
    created_at  timestamptz not null default now(),
    expires_at  timestamptz not null default now() + interval '90 days',
    revoked_at  timestamptz,                       -- null = attiva

    check (expires_at > created_at and expires_at <= created_at + interval '90 days')
);

-- ---------- assistant_calls: il registro delle scritture accettate ----------
-- Serve a due cose: i doppioni (l'assistente manda un request_id per ogni voce, e lo stesso
-- request_id rimandato non crea una seconda spesa) e il tetto giornaliero. È qui, e non sulla
-- spesa, che si decide il doppione: se la persona corregge o cancella la spesa, rimandare la
-- stessa voce non deve né ricrearla né sovrascrivere la correzione.
-- Le voci dell'assistente si riconoscono da questo registro: nessuna colonna nuova su expenses
-- (scelta del capo).
create table if not exists public.assistant_calls (
    id          uuid primary key default gen_random_uuid(),
    key_id      uuid not null references public.assistant_keys (id) on delete cascade,
    request_id  text not null check (length(request_id) between 1 and 100),
    -- Null se la spesa è stata cancellata dopo: la riga del registro resta, così il doppione
    -- continua a essere riconosciuto e il tetto del giorno non si libera cancellando.
    expense_id  uuid references public.expenses (id) on delete set null,
    created_at  timestamptz not null default now(),
    unique (key_id, request_id)
);

create index if not exists assistant_calls_key_date_idx
    on public.assistant_calls (key_id, created_at);

-- RLS accesa e nessuna policy: nessun client le legge né le scrive. Le tocca solo la funzione
-- qui sotto (security definer) e il service_role. Le revoche sono esplicite perché Supabase può
-- concedere privilegi di default sulle tabelle nuove.
alter table public.assistant_keys  enable row level security;
alter table public.assistant_calls enable row level security;

revoke all on public.assistant_keys  from anon, authenticated;
revoke all on public.assistant_calls from anon, authenticated;
grant all on public.assistant_keys  to service_role;
grant all on public.assistant_calls to service_role;

-- ---------- assistant_add_expense ----------
-- L'unica porta. Non ha parametri per spazio, pagante o tipo: li decide la chiave (spazio e
-- pagante) e il codice (tipo 'expense'). Tutti i rifiuti di chiave sono UN solo errore, sempre
-- lo stesso (28000, 'chiave non valida'): chi prova a indovinare non deve distinguere una chiave
-- inesistente da una scaduta, revocata o di un membro uscito. Il valore di p_key non compare mai
-- in un messaggio.
-- for update sulla riga della chiave: mette in fila le chiamate concorrenti della stessa chiave,
-- altrimenti due chiamate parallele leggerebbero lo stesso conteggio del tetto o inserirebbero lo
-- stesso doppione.
create or replace function public.assistant_add_expense(
    p_key         text,
    p_request_id  text,
    p_amount      numeric,
    p_description text,
    p_category    text,
    p_spent_on    date default null
)
returns jsonb language plpgsql security definer volatile
set search_path = pg_catalog, public, pg_temp as $$
declare
    -- Valore scelto dal capo il 2026-12-14, da ratificare.
    c_importo_max  constant numeric := 500;
    -- Valore scelto dal capo il 2026-12-14, da ratificare.
    c_tetto_giorno constant integer := 30;

    v_key     public.assistant_keys%rowtype;
    v_valida  boolean := false;
    v_exp     uuid;
    v_oggi    date;
    v_data    date;
    v_nuova   uuid;
begin
    -- 1. La chiave. Un solo punto solleva l'errore, raggiunto da ogni caso di rifiuto.
    if p_key is not null and length(p_key) <= 200 then
        select k.* into v_key
          from public.assistant_keys k
         where k.key_hash = extensions.digest(p_key, 'sha256')
           and k.revoked_at is null
           and k.expires_at > now()
           and exists (select 1 from public.space_members m
                        where m.space_id = k.space_id and m.user_id = k.user_id)
           for update of k;
        v_valida := found;
    end if;
    if not v_valida then
        raise exception 'chiave non valida' using errcode = '28000';
    end if;

    -- 2. L'id della voce, scelto dall'assistente.
    if p_request_id is null or length(btrim(p_request_id)) = 0 or length(p_request_id) > 100 then
        raise exception 'request_id mancante o troppo lungo' using errcode = '22023';
    end if;

    -- 3. Doppione: prima di tetto e importo, così un rinvio al tetto non è un errore. Non crea
    -- nulla e non tocca la spesa esistente, che può essere stata corretta o cancellata.
    select c.expense_id into v_exp
      from public.assistant_calls c
     where c.key_id = v_key.id and c.request_id = p_request_id;
    if found then
        return jsonb_build_object('esito', 'gia_registrata', 'spesa', v_exp);
    end if;

    -- 4. Importo: da 0,01 a c_importo_max, al massimo due decimali (numeric(12,2) arrotonderebbe in silenzio).
    if p_amount is null or p_amount <= 0 or p_amount > c_importo_max
       or p_amount <> round(p_amount, 2) then
        raise exception 'importo non valido: deve essere fra 0,01 e % euro, con al massimo due decimali', c_importo_max
            using errcode = '22023';
    end if;

    -- 5. Data: al più 31 giorni fa, al più domani (il fuso dell'utente può essere avanti di un
    -- giorno rispetto a Roma), calcolata a Roma come fa il resto di Eton.
    v_oggi := (now() at time zone 'Europe/Rome')::date;
    v_data := coalesce(p_spent_on, v_oggi);
    if v_data > v_oggi + 1 or v_data < v_oggi - 31 then
        raise exception 'data non valida: al più 31 giorni fa e al più domani'
            using errcode = '22023';
    end if;

    -- 6. Tetto giornaliero: conta le voci accettate oggi, anche quelle poi cancellate.
    if (select count(*) from public.assistant_calls c
         where c.key_id = v_key.id
           and (c.created_at at time zone 'Europe/Rome')::date = v_oggi) >= c_tetto_giorno then
        raise exception 'tetto giornaliero raggiunto: al massimo % spese al giorno per chiave', c_tetto_giorno
            using errcode = '54000';
    end if;

    -- 7. Inserimento. Description e category passano così come sono: i vincoli di expenses li
    -- rifiutano con la loro violazione, null compreso.
    insert into public.expenses (space_id, paid_by, amount, description, category, spent_on, kind)
    values (v_key.space_id, v_key.user_id, p_amount, p_description, p_category, v_data, 'expense')
    returning id into v_nuova;

    -- 8. Registro.
    insert into public.assistant_calls (key_id, request_id, expense_id)
    values (v_key.id, p_request_id, v_nuova);

    -- 9.
    return jsonb_build_object('esito', 'creata', 'spesa', v_nuova);
end;
$$;

-- ---------- privilegi della funzione ----------
-- È la PRIMA eccezione alla regola di initial_schema («anon non può nulla»): la funzione è
-- eseguibile da anon, e solo da anon. Anon perché l'assistente ha soltanto la chiave pubblica del
-- progetto e il suo segreto, non una sessione di persona: chiama /rest/v1/rpc/assistant_add_expense
-- con quella chiave. Authenticated no, di proposito: una persona autenticata ha già le sue strade
-- (le policy di expenses), e non deve poter usare un segreto altrui con la propria sessione né
-- aggirare i tetti. Il danno massimo di una chiave rubata è limitato da questi vincoli, tutti
-- provati da supabase/verifica-accesso-assistente.sql: scrive in un solo spazio e come un solo
-- pagante, al massimo 500 euro per voce e 30 voci al giorno (valori delle costanti c_importo_max
-- e c_tetto_giorno), nessuna lettura, scade in 90 giorni
-- e si revoca con una riga.
revoke all on function public.assistant_add_expense(text, text, numeric, text, text, date)
    from public, anon, authenticated;
grant execute on function public.assistant_add_expense(text, text, numeric, text, text, date)
    to anon;
