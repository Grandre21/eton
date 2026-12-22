-- database: produzione (Supabase), da incollare nel SQL Editor di Supabase; da lanciare dopo tutti gli altri script del 2026-12-21 e PRIMA di pubblicare l'app nuova
-- copia di supabase/migrations/20261221900000_api_agente.sql del 2026-12-21
-- =====================================================================================
-- Eton — API per l'agente: otto funzioni che l'assistente esterno chiama con la sua chiave (leggere il
-- contesto, aggiungere un movimento, creare una categoria, una carta, un salvadanaio, un budget, una
-- ricorrente, un passaggio automatico fra carte) e
-- tre che la persona usa dall'app per creare, elencare e revocare le chiavi. Sostituisce
-- assistant_add_expense, che si limitava a una spesa.
-- Idempotente e rieseguibile.
--
-- Come per la funzione di prima, l'agente non è una persona: ha la chiave pubblica del progetto (ruolo
-- anon) più un segreto generato da Eton, legato a UNA persona e al suo spazio Personale, con un elenco di
-- permessi (lettura, movimenti, configurazione). Del segreto si salva solo l'impronta sha256. Ogni
-- chiamata passa dalla verifica della chiave e dal controllo del permesso; ogni risposta, anche un
-- rifiuto, è una riga del registro (assistant_calls), che serve anche ai doppioni e ai tetti del giorno.
-- Nessuna risposta contiene un importo: nemmeno saldi, budget o stipendi escono verso l'agente.
--
-- Dipende da 20260811000000_initial_schema.sql (spaces, space_members, profiles, pgcrypto nello schema
-- extensions), 20260824000000_spese.sql e 20261020000000_rate_entrate.sql (expenses con kind),
-- 20260922000000_ricorrenti.sql (recurring_expenses), 20261207010000_limiti_campi.sql (i tetti sui
-- testi), 20261214000000_accesso_assistente.sql (le due tabelle e la funzione che qui si sostituisce),
-- 20261215000000_categorie_personali.sql, 20261216100000_fondi.sql, 20261218000000_carte.sql,
-- 20261219000000_sezioni_carte.sql (kind e parent_id: i salvadanai), 20261219100000_passaggi_ricorrenti.sql
-- (card_transfer_rules), 20261219200000_carta_ricorrenti.sql, 20261219400000_passaggi_ogni_due_settimane.sql
-- (interval_weeks), 20261221100000_elimina_carte.sql (cards.deleted_at) e 20261221200000_budget_con_carta.sql.
-- Va lanciato dopo tutti gli altri script del 2026-12-21 e prima di pubblicare l'app nuova. Dopo questo,
-- rilanciare uno script precedente si ferma sulla sua guardia finale, che ammette la sola
-- assistant_add_expense: è voluto, la funzione non esiste più.
-- =====================================================================================

-- ---------- prerequisiti ----------
-- Con le migration di Supabase l'ordine è garantito dal nome del file; con lo script incollato a mano
-- no, e plpgsql lega i nomi solo a runtime: senza questo controllo lo script passerebbe e le funzioni
-- fallirebbero alla prima chiamata. Per i salvadanai e i passaggi automatici non serve un controllo in più:
-- lo script dell'eliminazione delle carte, richiesto qui sotto, richiede quello del valore degli investimenti,
-- che richiede gli spiccioli, che richiedono le sezioni e i passaggi ogni due settimane.
do $$
begin
    if not exists (
        select 1 from information_schema.columns
         where table_schema = 'public' and table_name = 'category_budgets' and column_name = 'card_id'
    ) then
        raise exception 'Manca lo script della carta sul budget (2026-12-21_budget-con-carta): lancialo prima di questo.';
    end if;

    if not exists (
        select 1 from information_schema.columns
         where table_schema = 'public' and table_name = 'cards' and column_name = 'deleted_at'
    ) then
        raise exception 'Manca lo script dell''eliminazione delle carte (2026-12-21_elimina-carte): lancialo prima di questo.';
    end if;

    if to_regclass('public.expense_categories') is null then
        raise exception 'Manca lo script delle categorie personali (2026-12-14_categorie-personali): lancialo prima di questo.';
    end if;

    if not exists (
        select 1 from information_schema.columns
         where table_schema = 'public' and table_name = 'expenses' and column_name = 'fund_id'
    ) then
        raise exception 'Manca lo script dei fondi (2026-12-14_fondi): lancialo prima di questo.';
    end if;
end;
$$;

-- ---------- assistant_keys: le chiavi ----------
-- Identica a 20261214000000_accesso_assistente.sql: in produzione la tabella non c'è ancora. user_id è il
-- titolare e diventa paid_by di ciò che l'agente crea; la FK composita su space_members fa perdere la
-- chiave a chi esce dallo spazio. Il segreto vale al più 90 giorni e non si rinnova: se ne crea un altro.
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

-- ---------- assistant_calls: il registro delle chiamate ----------
-- Serve ai doppioni (un request_id rimandato non crea un secondo movimento: lo decide il registro e non
-- il movimento, che la persona può aver corretto o cancellato) e ai tetti del giorno.
create table if not exists public.assistant_calls (
    id          uuid primary key default gen_random_uuid(),
    key_id      uuid not null references public.assistant_keys (id) on delete cascade,
    request_id  text not null check (length(request_id) between 1 and 100),
    -- Null se il movimento è stato cancellato dopo: la riga resta, così il doppione continua a essere
    -- riconosciuto e il tetto del giorno non si libera cancellando.
    expense_id  uuid references public.expenses (id) on delete set null,
    created_at  timestamptz not null default now(),
    unique (key_id, request_id)
);

create index if not exists assistant_calls_key_date_idx
    on public.assistant_calls (key_id, created_at);

-- RLS accesa e nessuna policy: nessun client le legge né le scrive, le toccano solo le funzioni qui sotto
-- (security definer) e il service_role. Le revoche sono esplicite perché Supabase può concedere privilegi
-- di default sulle tabelle nuove.
alter table public.assistant_keys  enable row level security;
alter table public.assistant_calls enable row level security;

revoke all on public.assistant_keys  from anon, authenticated;
revoke all on public.assistant_calls from anon, authenticated;
grant all on public.assistant_keys  to service_role;
grant all on public.assistant_calls to service_role;

-- ---------- colonne nuove ----------
-- I permessi della chiave. Una chiave nata prima di questa migration resta senza permessi: non può fare nulla.
alter table public.assistant_keys add column if not exists scopes text[] not null default '{}';
alter table public.assistant_keys drop constraint if exists assistant_keys_scopes_valori;
alter table public.assistant_keys
    add constraint assistant_keys_scopes_valori
    check (scopes <@ array['lettura', 'movimenti', 'configurazione']::text[]);

-- Il request_id si scrive solo su un movimento accettato: una richiesta rifiutata si può correggere e
-- rimandare con lo stesso id, e le altre chiamate non hanno un id.
alter table public.assistant_calls alter column request_id drop not null;

-- Cosa è stato chiamato e com'è andata. I default valgono per le righe nate prima (movimenti creati).
alter table public.assistant_calls add column if not exists action text not null default 'agent_add_movement';
alter table public.assistant_calls add column if not exists outcome text not null default 'creata';
alter table public.assistant_calls drop constraint if exists assistant_calls_outcome_valori;
alter table public.assistant_calls
    add constraint assistant_calls_outcome_valori
    check (outcome in ('creata', 'gia_registrata', 'gia_presente', 'letta', 'rifiutata'));
alter table public.assistant_calls add column if not exists error text null;
-- Cosa ha creato una configurazione (categoria, carta o salvadanaio, budget, ricorrente, passaggio): senza FK, le cinque tabelle sono diverse.
alter table public.assistant_calls add column if not exists created_id uuid null;

-- ---------- le funzioni di prima ----------
-- Con parametri in più create or replace crea un'altra funzione, non sostituisce: le firme di una versione
-- precedente di questo file, se c'erano, vanno tolte, o resterebbero eseguibili da anon accanto alle nuove.
drop function if exists public.assistant_add_expense(text, text, numeric, text, text, date);
drop function if exists public.agent_add_movement(text, text, text, numeric, text, text, date, uuid);
drop function if exists public.agent_create_recurring(text, text, numeric, text, text, integer, uuid);

-- =====================================================================================
-- Funzioni d'appoggio. Non sono security definer: le chiamano solo le funzioni definer qui sotto, che
-- girano come proprietario. Nessun client può chiamarle.
-- =====================================================================================

-- ---------- agent_key: la verifica della chiave ----------
-- Tutti i rifiuti di chiave sono UN solo errore, sempre lo stesso (28000): chi prova a indovinare non
-- deve distinguere una chiave inesistente da una scaduta, revocata o di un membro uscito. Il valore di
-- p_key non compare mai in un messaggio. Lo spazio deve essere il Personale del titolare: una chiave non
-- apre mai uno spazio condiviso. for update: mette in fila le chiamate parallele della stessa chiave,
-- altrimenti due leggerebbero lo stesso conteggio dei tetti o inserirebbero lo stesso doppione.
-- Il tetto delle 200 righe di registro al giorno è un errore e non una risposta, di proposito: una
-- riga di registro per ogni chiamata respinta permetterebbe di riempire la tabella.
create or replace function public.agent_key(p_key text)
returns public.assistant_keys
language plpgsql
set search_path = pg_catalog, public, pg_temp as $$
declare
    c_chiamate_giorno constant integer := 200;

    v_key     public.assistant_keys;
    v_valida  boolean := false;
begin
    if p_key is not null and length(p_key) <= 200 then
        select k.* into v_key
          from public.assistant_keys k
          join public.spaces s on s.id = k.space_id
         where k.key_hash = extensions.digest(p_key, 'sha256')
           and k.revoked_at is null
           and k.expires_at > now()
           and s.is_personal and s.owner_id = k.user_id
           and exists (select 1 from public.space_members m
                        where m.space_id = k.space_id and m.user_id = k.user_id)
           for update of k;
        v_valida := found;
    end if;
    if not v_valida then
        raise exception 'chiave non valida' using errcode = '28000';
    end if;

    if (select count(*) from public.assistant_calls c
         where c.key_id = v_key.id
           and c.created_at >= date_trunc('day', now(), 'Europe/Rome')) >= c_chiamate_giorno then
        raise exception 'troppe chiamate oggi con questa chiave: riprova domani';
    end if;

    return v_key;
end;
$$;

revoke all on function public.agent_key(text) from public, anon, authenticated;

-- ---------- agent_reply: la riga di registro e la risposta ----------
-- Ogni uscita delle funzioni di scrittura passa di qui. Un'eccezione che uscisse dalla funzione annullerebbe
-- anche la riga di registro che la racconta: i rifiuti sono eccezioni solo dentro il blocco delle funzioni
-- di scrittura, che le prende, annulla solo il proprio interno e lascia scrivere la riga qui, dopo.
-- Il movimento riempie expense_id, le configurazioni created_id.
create or replace function public.agent_reply(
    p_key_id     uuid,
    p_action     text,
    p_outcome    text,
    p_id         uuid default null,
    p_error      text default null,
    p_request_id text default null
)
returns jsonb
language plpgsql
set search_path = pg_catalog, public, pg_temp as $$
begin
    insert into public.assistant_calls (key_id, request_id, action, outcome, error, expense_id, created_id)
    values (p_key_id, p_request_id, p_action, p_outcome, p_error,
            case when p_action = 'agent_add_movement' then p_id end,
            case when p_action <> 'agent_add_movement' then p_id end);

    if p_outcome = 'rifiutata' then
        return jsonb_build_object('esito', p_outcome, 'errore', p_error);
    end if;
    return jsonb_build_object('esito', p_outcome, 'id', p_id);
end;
$$;

revoke all on function public.agent_reply(uuid, text, text, uuid, text, text) from public, anon, authenticated;

-- ---------- agent_remaining_today: quanto resta oggi ----------
-- I due tetti stanno solo qui. Contano le voci create oggi (giorno di Roma) di quel tipo, anche quelle poi
-- cancellate: i doppioni, le letture e i rifiuti non consumano nulla. Mai sotto zero.
create or replace function public.agent_remaining_today(p_key_id uuid, p_scope text)
returns integer
language plpgsql
set search_path = pg_catalog, public, pg_temp as $$
declare
    c_movimenti      constant integer := 30;
    c_configurazione constant integer := 40;

    v_fatte integer;
begin
    select count(*) into v_fatte
      from public.assistant_calls c
     where c.key_id = p_key_id
       and c.outcome = 'creata'
       and (c.action = 'agent_add_movement') = (p_scope = 'movimenti')
       and c.created_at >= date_trunc('day', now(), 'Europe/Rome');

    return greatest(case when p_scope = 'movimenti' then c_movimenti else c_configurazione end - v_fatte, 0);
end;
$$;

revoke all on function public.agent_remaining_today(uuid, text) from public, anon, authenticated;

-- ---------- agent_categories: le categorie di uno spazio per un tipo ----------
-- Per una spesa: le fisse nell'ordine dell'app e poi le personali dello spazio per nome; per un'entrata:
-- le sole fisse delle entrate. L'app mostra le personali prima di «Altro» (CategorieSpesa.Di); qui stanno in
-- fondo, perché per l'agente l'ordine non conta. Le due liste duplicano CategorieSpesa.Elenco ed Entrate (Services/), e
-- un test (Eton.Tests/ApiAgenteTests.cs) controlla che restino uguali, come per
-- expense_categories_name_non_fissa.
create or replace function public.agent_categories(p_space uuid, p_kind text)
returns setof text
language sql stable
set search_path = pg_catalog, public, pg_temp as $$
    select t.nome
      from (
            select f.nome, 0 as gruppo, f.ord
              from unnest(array['Spesa', 'Casa', 'Trasporti', 'Ristoranti', 'Salute', 'Svago', 'Abbigliamento',
                                'Istruzione', 'Regali', 'Altro']) with ordinality as f(nome, ord)
             where p_kind = 'expense'
            union all
            select e.nome, 0, e.ord
              from unnest(array['Stipendio', 'Rimborso', 'Regalo', 'Vendita', 'Altro']) with ordinality as e(nome, ord)
             where p_kind = 'income'
            union all
            select c.name, 1, 0
              from public.expense_categories c
             where c.space_id = p_space and p_kind = 'expense'
           ) t
     order by t.gruppo, t.ord, t.nome;
$$;

revoke all on function public.agent_categories(uuid, text) from public, anon, authenticated;

-- ---------- agent_card_fund: la carta di pagamento attiva di uno spazio ----------
-- Cerca la carta attiva (non archiviata né eliminata) dello spazio e restituisce il suo fund_id: null per una carta
-- normale. Un solo messaggio per ogni causa di «non trovata» (id inesistente, di un altro spazio, archiviata,
-- eliminata). Ripete la regola di check_expense_card per dare all'agente un messaggio utile prima del trigger,
-- che resta l'ultima parola. Il rifiuto è un'eccezione: lo prende il blocco della funzione che chiama.
create or replace function public.agent_card_fund(p_space uuid, p_card uuid)
returns uuid
language plpgsql stable
set search_path = pg_catalog, public, pg_temp as $$
declare
    v_tipo  text;
    v_fondo uuid;
begin
    select c.kind, c.fund_id into v_tipo, v_fondo
      from public.cards c
     where c.id = p_card and c.space_id = p_space and not c.archived and c.deleted_at is null;
    if not found then
        raise exception 'carta non trovata fra quelle attive: leggi gli id con agent_context';
    end if;
    if v_tipo <> 'pagamento' then
        raise exception 'questa è una sezione (salvadanaio o investimento), non una carta di pagamento: scegli una carta di pagamento';
    end if;
    return v_fondo;
end;
$$;

revoke all on function public.agent_card_fund(uuid, uuid) from public, anon, authenticated;

-- ---------- agent_movement_card: la carta di un movimento ----------
-- {"id", "nome"} della carta della spesa com'è ora, o null se non ne ha una o se la spesa non c'è più. Una
-- spesa su una carta-fondo ha il fondo e non la carta: la carta è quella collegata a quel fondo (cards_fondo_uq
-- ne ammette una sola). Non guarda se la carta è archiviata: dice dov'è finita la spesa, non dove si può scrivere.
create or replace function public.agent_movement_card(p_expense uuid)
returns jsonb
language sql stable
set search_path = pg_catalog, public, pg_temp as $$
    select jsonb_build_object('id', c.id, 'nome', c.name)
      from public.expenses e
      join public.cards c on c.space_id = e.space_id and (c.id = e.card_id or c.fund_id = e.fund_id)
     where e.id = p_expense
     limit 1;
$$;

revoke all on function public.agent_movement_card(uuid) from public, anon, authenticated;

-- =====================================================================================
-- Funzioni della persona: chiamate dall'app con la sua sessione, mai dall'agente.
-- =====================================================================================

-- ---------- agent_create_key ----------
-- Restituisce il segreto una volta sola: nel database resta solo l'impronta, quindi non si recupera.
-- Il lock sulla riga del profilo mette in fila due creazioni parallele della stessa persona, che
-- leggerebbero lo stesso conteggio (come create_space). Spazio e titolare non si scelgono: è lo spazio
-- Personale di chi chiama.
create or replace function public.agent_create_key(p_label text, p_scopes text[])
returns jsonb
language plpgsql security definer volatile
set search_path = pg_catalog, public, pg_temp as $$
declare
    c_massimo_chiavi constant integer := 5;

    v_user    uuid := auth.uid();
    v_label   text := btrim(p_label);
    v_scopes  text[];
    v_space   uuid;
    v_secret  text;
    v_id      uuid;
    v_scade   timestamptz;
begin
    if v_user is null then
        raise exception 'non autenticato';
    end if;

    if v_label is null or length(v_label) = 0 or length(v_label) > 60 then
        raise exception 'Dai alla chiave un nome da 1 a 60 caratteri.';
    end if;

    if p_scopes is null or cardinality(p_scopes) = 0
       or exists (select 1 from unnest(p_scopes) as u(valore)
                   where u.valore is null
                      or u.valore not in ('lettura', 'movimenti', 'configurazione')) then
        raise exception 'Scegli almeno un permesso fra lettura, movimenti e configurazione.';
    end if;
    select array_agg(d.valore order by d.valore) into v_scopes
      from (select distinct u.valore from unnest(p_scopes) as u(valore)) d;

    perform 1 from public.profiles p where p.id = v_user for update;
    if (select count(*) from public.assistant_keys k
         where k.user_id = v_user and k.revoked_at is null and k.expires_at > now()) >= c_massimo_chiavi then
        raise exception 'Puoi avere al massimo % chiavi attive: revocane una che non usi più.', c_massimo_chiavi;
    end if;

    select s.id into v_space
      from public.spaces s
      join public.space_members m on m.space_id = s.id and m.user_id = v_user
     where s.owner_id = v_user and s.is_personal;
    if v_space is null then
        raise exception 'Non trovo il tuo spazio Personale: la chiave non si può creare.';
    end if;

    v_secret := 'eton_ak_' || encode(extensions.gen_random_bytes(32), 'hex');

    insert into public.assistant_keys (user_id, space_id, key_hash, label, scopes)
    values (v_user, v_space, extensions.digest(v_secret, 'sha256'), v_label, v_scopes)
    returning id, expires_at into v_id, v_scade;

    return jsonb_build_object('id', v_id, 'key', v_secret, 'expires_at', v_scade);
end;
$$;

revoke all on function public.agent_create_key(text, text[]) from public, anon, authenticated;
grant execute on function public.agent_create_key(text, text[]) to authenticated;

-- ---------- agent_list_keys ----------
-- Solo le chiavi di chi chiama, mai l'impronta. Le attive prima, poi dalla più recente.
create or replace function public.agent_list_keys()
returns table (
    id           uuid,
    label        text,
    scopes       text[],
    created_at   timestamptz,
    expires_at   timestamptz,
    revoked_at   timestamptz,
    last_used_at timestamptz,
    calls_today  integer
)
language sql security definer stable
set search_path = pg_catalog, public, pg_temp as $$
    select k.id, k.label, k.scopes, k.created_at, k.expires_at, k.revoked_at,
           (select max(c.created_at) from public.assistant_calls c where c.key_id = k.id),
           (select count(*)::integer from public.assistant_calls c
             where c.key_id = k.id
               and c.outcome = 'creata'
               and c.created_at >= date_trunc('day', now(), 'Europe/Rome'))
      from public.assistant_keys k
     where k.user_id = auth.uid()
     order by (k.revoked_at is null and k.expires_at > now()) desc, k.created_at desc;
$$;

revoke all on function public.agent_list_keys() from public, anon, authenticated;
grant execute on function public.agent_list_keys() to authenticated;

-- ---------- agent_revoke_key ----------
-- True se ha revocato una chiave propria e ancora attiva; false per una chiave altrui, inesistente o già revocata.
create or replace function public.agent_revoke_key(p_id uuid)
returns boolean
language plpgsql security definer volatile
set search_path = pg_catalog, public, pg_temp as $$
declare
    v_toccate integer;
begin
    update public.assistant_keys k
       set revoked_at = now()
     where k.id = p_id and k.user_id = auth.uid() and k.revoked_at is null;
    get diagnostics v_toccate = row_count;
    return v_toccate > 0;
end;
$$;

revoke all on function public.agent_revoke_key(uuid) from public, anon, authenticated;
grant execute on function public.agent_revoke_key(uuid) to authenticated;

-- =====================================================================================
-- Funzioni dell'agente: eseguibili da anon, e solo da anon. Ordine in ciascuna: chiave, permesso,
-- controlli dei dati, già presente, tetto del giorno, inserimento, risposta. Nelle sette di scrittura tutto
-- ciò che segue la verifica della chiave sta in un solo blocco begin ... exception: ogni rifiuto è un
-- raise exception, e il blocco (che prende anche le violazioni dei vincoli del database, e restituisce il solo
-- messaggio, mai il DETAIL, che riporterebbe la riga rifiutata) lo trasforma in una risposta 'rifiutata'. Il
-- blocco annulla solo il proprio interno: la riga di registro si scrive dopo, in agent_reply. gia_registrata e
-- gia_presente restano risposte dentro il blocco. agent_context ha un solo rifiuto e resta com'è.
-- =====================================================================================

-- ---------- agent_context: cosa c'è nello spazio ----------
-- Gli id e i nomi che servono per scrivere (carte e salvadanai, categorie, budget, ricorrenti, passaggi
-- automatici) e quanto resta oggi. Nessun importo, da nessuna parte: né saldi, né budget, né stipendi, né
-- l'importo di un passaggio. Gli array vuoti sono [], mai null.
create or replace function public.agent_context(p_key text)
returns jsonb
language plpgsql security definer volatile
set search_path = pg_catalog, public, pg_temp as $$
declare
    c_azione constant text := 'agent_context';

    v_key        public.assistant_keys;
    v_oggi       date := (now() at time zone 'Europe/Rome')::date;
    v_mese       date := date_trunc('month', (now() at time zone 'Europe/Rome'))::date;
    v_spazio     text;
    v_carte      jsonb;
    v_spese      jsonb;
    v_entrate    jsonb;
    v_budget     jsonb;
    v_ricorrenti jsonb;
    v_passaggi   jsonb;
begin
    v_key := public.agent_key(p_key);
    if not ('lettura' = any (v_key.scopes)) then
        return public.agent_reply(v_key.id, c_azione, 'rifiutata', null, 'questa chiave non ha il permesso «lettura»');
    end if;

    select s.name into v_spazio from public.spaces s where s.id = v_key.space_id;

    -- Carte attive di ogni tipo, la principale per prima. carta_madre_id: null per una carta di pagamento, la
    -- carta che contiene un salvadanaio o un investimento.
    select coalesce(jsonb_agg(jsonb_build_object(
               'id', c.id, 'nome', c.name, 'tipo', c.kind, 'principale', c.is_primary, 'fondo', c.fund_id is not null,
               'carta_madre_id', c.parent_id)
               order by c.is_primary desc, c.name), '[]'::jsonb)
      into v_carte
      from public.cards c
     where c.space_id = v_key.space_id and not c.archived and c.deleted_at is null;

    select coalesce(jsonb_agg(a.nome order by a.ord), '[]'::jsonb) into v_spese
      from public.agent_categories(v_key.space_id, 'expense') with ordinality as a(nome, ord);
    select coalesce(jsonb_agg(a.nome order by a.ord), '[]'::jsonb) into v_entrate
      from public.agent_categories(v_key.space_id, 'income') with ordinality as a(nome, ord);

    -- La carta di un budget o di una ricorrente è null se non è più attiva.
    select coalesce(jsonb_agg(jsonb_build_object(
               'id', b.id, 'categoria', b.category, 'descrizione', b.description,
               'carta_id', (select c.id from public.cards c
                             where c.id = b.card_id and c.space_id = b.space_id
                               and not c.archived and c.deleted_at is null))
               order by b.category), '[]'::jsonb)
      into v_budget
      from public.category_budgets b
     where b.space_id = v_key.space_id and (b.ends_on is null or b.ends_on >= v_mese);

    select coalesce(jsonb_agg(jsonb_build_object(
               'id', r.id, 'descrizione', r.description, 'tipo', r.kind, 'categoria', r.category,
               'giorno', r.day_of_month, 'ogni_mesi', r.every_months, 'fondo', r.is_fund,
               'carta_id', (select c.id from public.cards c
                             where c.id = r.card_id and c.space_id = r.space_id
                               and not c.archived and c.deleted_at is null))
               order by r.description, r.id), '[]'::jsonb)
      into v_ricorrenti
      from public.recurring_expenses r
     where r.space_id = v_key.space_id and (r.ends_on is null or r.ends_on >= v_oggi);

    -- I passaggi automatici le cui due carte sono attive, mai l'importo né la nota.
    select coalesce(jsonb_agg(jsonb_build_object(
               'id', t.id, 'da_carta_id', t.from_card_id, 'a_carta_id', t.to_card_id, 'modo', t.mode,
               'cadenza', t.cadence, 'giorno_mese', t.day_of_month, 'giorno_settimana', t.weekday,
               'ogni_settimane', t.interval_weeks)
               order by t.created_at, t.id), '[]'::jsonb)
      into v_passaggi
      from public.card_transfer_rules t
     where t.space_id = v_key.space_id
       and exists (select 1 from public.cards c
                    where c.id = t.from_card_id and c.space_id = t.space_id and not c.archived and c.deleted_at is null)
       and exists (select 1 from public.cards c
                    where c.id = t.to_card_id and c.space_id = t.space_id and not c.archived and c.deleted_at is null);

    perform public.agent_reply(v_key.id, c_azione, 'letta');

    return jsonb_build_object(
        'esito', 'letta',
        'spazio', v_spazio,
        'oggi', v_oggi,
        'permessi', to_jsonb(v_key.scopes),
        'carte', v_carte,
        'categorie', jsonb_build_object('spese', v_spese, 'entrate', v_entrate),
        'budget', v_budget,
        'ricorrenti', v_ricorrenti,
        'passaggi', v_passaggi,
        'rimaste_oggi', jsonb_build_object(
            'movimenti', public.agent_remaining_today(v_key.id, 'movimenti'),
            'configurazione', public.agent_remaining_today(v_key.id, 'configurazione')));
end;
$$;

revoke all on function public.agent_context(text) from public, anon, authenticated;
grant execute on function public.agent_context(text) to anon;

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
    c_importo_max constant numeric := 500;

    v_key         public.assistant_keys;
    v_exp         uuid;
    v_desc        text := btrim(p_description);
    v_cat         text;
    v_oggi        date := (now() at time zone 'Europe/Rome')::date;
    v_data        date;
    v_carta       uuid;
    v_fondo       uuid;
    v_nuova       uuid;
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

        -- Da 0,01 a c_importo_max, al massimo due decimali (numeric(12,2) arrotonderebbe in silenzio).
        -- Anche NaN e Infinity escono qui: per numeric sono maggiori di ogni numero.
        if p_amount is null or p_amount < 0.01 or p_amount > c_importo_max or p_amount <> round(p_amount, 2) then
            raise exception 'importo non valido: deve essere fra 0,01 e % euro, con al massimo due decimali', c_importo_max;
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

-- ---------- agent_create_category: una categoria di spesa personale ----------
-- Le regole del nome sono quelle di expense_categories (forma e lunghezza). Una categoria già presente,
-- fissa o personale, non è un errore: si risponde con quella che c'è.
create or replace function public.agent_create_category(p_key text, p_name text)
returns jsonb
language plpgsql security definer volatile
set search_path = pg_catalog, public, pg_temp as $$
declare
    c_azione constant text := 'agent_create_category';

    v_key    public.assistant_keys;
    v_nome   text := btrim(p_name);
    v_id     uuid;
    v_nuova  uuid;
begin
    v_key := public.agent_key(p_key);

    begin
        if not ('configurazione' = any (v_key.scopes)) then
            raise exception 'questa chiave non ha il permesso «configurazione»';
        end if;

        -- Due chiavi della stessa persona non creano due volte lo stesso nome né superano insieme il tetto.
        perform 1 from public.spaces s where s.id = v_key.space_id for no key update;

        if v_nome is null or length(v_nome) = 0 or length(v_nome) > 40
           or position(',' in v_nome) > 0 or v_nome ~ '[[:cntrl:]]' then
            raise exception 'nome non valido: da 1 a 40 caratteri, senza virgole né caratteri di controllo';
        end if;

        perform 1 from public.agent_categories(v_key.space_id, 'expense') as a(nome) where lower(a.nome) = lower(v_nome);
        if found then
            -- Id della personale; null se è una fissa.
            select c.id into v_id
              from public.expense_categories c
             where c.space_id = v_key.space_id and lower(c.name) = lower(v_nome);
            return public.agent_reply(v_key.id, c_azione, 'gia_presente', v_id);
        end if;

        -- Le fisse delle spese sono già escluse qui sopra: ciò che resta fra le entrate è solo delle entrate,
        -- e il vincolo expense_categories_name_non_fissa lo vieta fra le categorie di spesa.
        perform 1 from public.agent_categories(v_key.space_id, 'income') as a(nome) where lower(a.nome) = lower(v_nome);
        if found then
            raise exception 'questo nome è una categoria fissa delle entrate e non può essere una categoria di spesa: scegline un altro';
        end if;

        if public.agent_remaining_today(v_key.id, 'configurazione') <= 0 then
            raise exception 'tetto giornaliero della configurazione raggiunto per questa chiave: riprova domani';
        end if;

        insert into public.expense_categories (space_id, created_by, name)
        values (v_key.space_id, v_key.user_id, v_nome)
        returning id into v_nuova;
    exception when integrity_constraint_violation or raise_exception then
        return public.agent_reply(v_key.id, c_azione, 'rifiutata', null, sqlerrm);
    end;

    return public.agent_reply(v_key.id, c_azione, 'creata', v_nuova);
end;
$$;

revoke all on function public.agent_create_category(text, text) from public, anon, authenticated;
grant execute on function public.agent_create_category(text, text) to anon;

-- ---------- agent_create_card: una carta di pagamento ----------
-- Solo carte di pagamento: i fondi si creano dall'app, i salvadanai con agent_create_savings, gli investimenti
-- dall'app. La principale è la prima dello spazio, come fa l'app (Shared/PannelloCarta.razor).
create or replace function public.agent_create_card(
    p_key                text,
    p_name               text,
    p_opening_balance    numeric default 0,
    p_opening_balance_on date default null
)
returns jsonb
language plpgsql security definer volatile
set search_path = pg_catalog, public, pg_temp as $$
declare
    c_azione         constant text    := 'agent_create_card';
    c_saldo_max      constant numeric := 1000000;
    c_massimo_carte  constant integer := 20;

    v_key       public.assistant_keys;
    v_nome      text := btrim(p_name);
    v_oggi      date := (now() at time zone 'Europe/Rome')::date;
    v_data      date;
    v_id        uuid;
    v_principale boolean;
    v_nuova     uuid;
begin
    v_key := public.agent_key(p_key);

    begin
        if not ('configurazione' = any (v_key.scopes)) then
            raise exception 'questa chiave non ha il permesso «configurazione»';
        end if;

        -- Due chiavi della stessa persona non creano due volte lo stesso nome né superano insieme il tetto delle carte.
        perform 1 from public.spaces s where s.id = v_key.space_id for no key update;

        if v_nome is null or length(v_nome) = 0 or length(v_nome) > 40 or v_nome ~ '[[:cntrl:]]' then
            raise exception 'nome non valido: da 1 a 40 caratteri, senza a capo né caratteri di controllo';
        end if;

        -- Anche NaN e Infinity escono qui: per numeric sono fuori da ogni intervallo.
        if p_opening_balance is null or p_opening_balance < -c_saldo_max or p_opening_balance > c_saldo_max
           or p_opening_balance <> round(p_opening_balance, 2) then
            raise exception 'saldo iniziale non valido: deve essere fra -% e % euro, con al massimo due decimali', c_saldo_max, c_saldo_max;
        end if;

        v_data := coalesce(p_opening_balance_on, v_oggi);
        if v_data < date '2000-01-01' or v_data > v_oggi + 1 then
            raise exception 'data del saldo non valida: dal 2000-01-01 a domani';
        end if;

        select c.id into v_id
          from public.cards c
         where c.space_id = v_key.space_id and c.kind = 'pagamento' and not c.archived and c.deleted_at is null
           and lower(c.name) = lower(v_nome)
         limit 1;
        if found then
            return public.agent_reply(v_key.id, c_azione, 'gia_presente', v_id);
        end if;

        if (select count(*) from public.cards c
             where c.space_id = v_key.space_id and c.kind = 'pagamento'
               and not c.archived and c.deleted_at is null) >= c_massimo_carte then
            raise exception 'troppe carte: al massimo % carte di pagamento attive in uno spazio', c_massimo_carte;
        end if;

        if public.agent_remaining_today(v_key.id, 'configurazione') <= 0 then
            raise exception 'tetto giornaliero della configurazione raggiunto per questa chiave: riprova domani';
        end if;

        v_principale := not exists (select 1 from public.cards c where c.space_id = v_key.space_id and c.is_primary);

        insert into public.cards (space_id, created_by, name, opening_balance, opening_balance_on, is_primary)
        values (v_key.space_id, v_key.user_id, v_nome, p_opening_balance, v_data, v_principale)
        returning id into v_nuova;
    exception when integrity_constraint_violation or raise_exception then
        return public.agent_reply(v_key.id, c_azione, 'rifiutata', null, sqlerrm);
    end;

    return public.agent_reply(v_key.id, c_azione, 'creata', v_nuova);
end;
$$;

revoke all on function public.agent_create_card(text, text, numeric, date) from public, anon, authenticated;
grant execute on function public.agent_create_card(text, text, numeric, date) to anon;

-- ---------- agent_create_savings: un salvadanaio dentro una carta ----------
-- Una carta con kind = 'risparmio' e parent_id = la carta madre, che è di pagamento, attiva e senza fondo (il
-- trigger check_card_section ripete la regola, ultima parola). Il saldo di una carta non comprende i suoi
-- salvadanai. Non è mai la principale. Nome, saldo e data seguono le regole di agent_create_card.
create or replace function public.agent_create_savings(
    p_key                text,
    p_card_id            uuid,
    p_name               text,
    p_opening_balance    numeric default 0,
    p_opening_balance_on date default null
)
returns jsonb
language plpgsql security definer volatile
set search_path = pg_catalog, public, pg_temp as $$
declare
    c_azione             constant text    := 'agent_create_savings';
    c_saldo_max          constant numeric := 1000000;
    c_massimo_salvadanai constant integer := 20;

    v_key       public.assistant_keys;
    v_nome      text := btrim(p_name);
    v_oggi      date := (now() at time zone 'Europe/Rome')::date;
    v_data      date;
    v_id        uuid;
    v_nuova     uuid;
begin
    v_key := public.agent_key(p_key);

    begin
        if not ('configurazione' = any (v_key.scopes)) then
            raise exception 'questa chiave non ha il permesso «configurazione»';
        end if;

        -- Due chiavi della stessa persona non creano due volte lo stesso nome né superano insieme il tetto.
        perform 1 from public.spaces s where s.id = v_key.space_id for no key update;

        if v_nome is null or length(v_nome) = 0 or length(v_nome) > 40 or v_nome ~ '[[:cntrl:]]' then
            raise exception 'nome non valido: da 1 a 40 caratteri, senza a capo né caratteri di controllo';
        end if;

        if p_opening_balance is null or p_opening_balance < -c_saldo_max or p_opening_balance > c_saldo_max
           or p_opening_balance <> round(p_opening_balance, 2) then
            raise exception 'saldo iniziale non valido: deve essere fra -% e % euro, con al massimo due decimali', c_saldo_max, c_saldo_max;
        end if;

        v_data := coalesce(p_opening_balance_on, v_oggi);
        if v_data < date '2000-01-01' or v_data > v_oggi + 1 then
            raise exception 'data del saldo non valida: dal 2000-01-01 a domani';
        end if;

        if public.agent_card_fund(v_key.space_id, p_card_id) is not null then
            raise exception 'questa carta è alimentata da un fondo: un salvadanaio sta in una carta senza fondo';
        end if;

        select c.id into v_id
          from public.cards c
         where c.space_id = v_key.space_id and c.kind = 'risparmio' and c.parent_id = p_card_id
           and not c.archived and c.deleted_at is null
           and lower(c.name) = lower(v_nome)
         limit 1;
        if found then
            return public.agent_reply(v_key.id, c_azione, 'gia_presente', v_id);
        end if;

        if (select count(*) from public.cards c
             where c.space_id = v_key.space_id and c.kind = 'risparmio'
               and not c.archived and c.deleted_at is null) >= c_massimo_salvadanai then
            raise exception 'troppi salvadanai: al massimo % salvadanai attivi in uno spazio', c_massimo_salvadanai;
        end if;

        if public.agent_remaining_today(v_key.id, 'configurazione') <= 0 then
            raise exception 'tetto giornaliero della configurazione raggiunto per questa chiave: riprova domani';
        end if;

        insert into public.cards (space_id, created_by, name, opening_balance, opening_balance_on, kind, parent_id, is_primary)
        values (v_key.space_id, v_key.user_id, v_nome, p_opening_balance, v_data, 'risparmio', p_card_id, false)
        returning id into v_nuova;
    exception when integrity_constraint_violation or raise_exception then
        return public.agent_reply(v_key.id, c_azione, 'rifiutata', null, sqlerrm);
    end;

    return public.agent_reply(v_key.id, c_azione, 'creata', v_nuova);
end;
$$;

revoke all on function public.agent_create_savings(text, uuid, text, numeric, date) from public, anon, authenticated;
grant execute on function public.agent_create_savings(text, uuid, text, numeric, date) to anon;

-- ---------- agent_create_budget: il budget mensile di una categoria di spesa ----------
-- Parte dal primo giorno del mese corrente e non ha fine, come un budget creato dall'app senza chiusura.
-- La carta, se c'è, è quella con cui si paga di solito: attiva, di pagamento e senza fondo (la stessa
-- regola del trigger category_budgets_carta_valida, controllata qui per dare un messaggio chiaro).
create or replace function public.agent_create_budget(
    p_key         text,
    p_category    text,
    p_amount      numeric,
    p_card_id     uuid default null,
    p_description text default ''
)
returns jsonb
language plpgsql security definer volatile
set search_path = pg_catalog, public, pg_temp as $$
declare
    c_azione      constant text    := 'agent_create_budget';
    c_importo_max constant numeric := 10000;

    v_key         public.assistant_keys;
    v_cat         text;
    v_desc        text := btrim(coalesce(p_description, ''));
    v_mese        date := date_trunc('month', (now() at time zone 'Europe/Rome'))::date;
    v_id          uuid;
    v_nuovo       uuid;
begin
    v_key := public.agent_key(p_key);

    begin
        if not ('configurazione' = any (v_key.scopes)) then
            raise exception 'questa chiave non ha il permesso «configurazione»';
        end if;

        -- Due chiavi della stessa persona non creano due volte lo stesso budget.
        perform 1 from public.spaces s where s.id = v_key.space_id for no key update;

        select a.nome into v_cat
          from public.agent_categories(v_key.space_id, 'expense') as a(nome)
         where lower(a.nome) = lower(btrim(p_category))
         limit 1;
        if not found then
            raise exception 'categoria di spesa non trovata: usane una di quelle di agent_context, o creala con agent_create_category';
        end if;

        if p_amount is null or p_amount < 0.01 or p_amount > c_importo_max or p_amount <> round(p_amount, 2) then
            raise exception 'importo non valido: deve essere fra 0,01 e % euro, con al massimo due decimali', c_importo_max;
        end if;

        if length(v_desc) > 200 or v_desc ~ '[[:cntrl:]]' then
            raise exception 'descrizione non valida: al massimo 200 caratteri, senza a capo né caratteri di controllo';
        end if;

        if p_card_id is not null then
            if public.agent_card_fund(v_key.space_id, p_card_id) is not null then
                raise exception 'questa carta è alimentata da un fondo: un budget si collega a una carta senza fondo';
            end if;
        end if;

        -- Già presente: un budget della categoria ancora aperto o che arriva a questo mese.
        select b.id into v_id
          from public.category_budgets b
         where b.space_id = v_key.space_id and b.category = v_cat
           and (b.ends_on is null or b.ends_on >= v_mese)
         limit 1;
        if found then
            return public.agent_reply(v_key.id, c_azione, 'gia_presente', v_id);
        end if;

        if public.agent_remaining_today(v_key.id, 'configurazione') <= 0 then
            raise exception 'tetto giornaliero della configurazione raggiunto per questa chiave: riprova domani';
        end if;

        insert into public.category_budgets (space_id, created_by, category, amount, starts_on, description, card_id)
        values (v_key.space_id, v_key.user_id, v_cat, p_amount, v_mese, v_desc, p_card_id)
        returning id into v_nuovo;
    exception when integrity_constraint_violation or raise_exception then
        return public.agent_reply(v_key.id, c_azione, 'rifiutata', null, sqlerrm);
    end;

    return public.agent_reply(v_key.id, c_azione, 'creata', v_nuovo);
end;
$$;

revoke all on function public.agent_create_budget(text, text, numeric, uuid, text) from public, anon, authenticated;
grant execute on function public.agent_create_budget(text, text, numeric, uuid, text) to anon;

-- ---------- agent_create_recurring: una spesa o un'entrata che si ripete ----------
-- Ogni 1, 2, 3, 6 o 12 mesi (le cadenze del selettore dell'app), dal giorno d'inizio, senza fine, mai un
-- fondo e mai a rate: sono le sole forme semplici. Per una cadenza sopra il mese conta il mese di
-- starts_on: un'assicurazione annuale di marzo parte da marzo. L'inizio non è mai nel passato: i mesi
-- passati non si riempiono. Pagata dalla persona titolare della chiave, come i movimenti.
create or replace function public.agent_create_recurring(
    p_key          text,
    p_kind         text,
    p_amount       numeric,
    p_description  text,
    p_category     text,
    p_day_of_month integer,
    p_card_id      uuid default null,
    p_every_months integer default 1,
    p_starts_on    date default null
)
returns jsonb
language plpgsql security definer volatile
set search_path = pg_catalog, public, pg_temp as $$
declare
    c_azione      constant text    := 'agent_create_recurring';
    c_importo_max constant numeric := 10000;

    v_key         public.assistant_keys;
    v_desc        text := btrim(p_description);
    v_cat         text;
    v_oggi        date := (now() at time zone 'Europe/Rome')::date;
    v_cadenza     integer := coalesce(p_every_months, 1);
    v_inizio      date := coalesce(p_starts_on, v_oggi);
    v_id          uuid;
    v_nuova       uuid;
begin
    v_key := public.agent_key(p_key);

    begin
        if not ('configurazione' = any (v_key.scopes)) then
            raise exception 'questa chiave non ha il permesso «configurazione»';
        end if;

        -- Due chiavi della stessa persona non creano due volte la stessa ricorrente.
        perform 1 from public.spaces s where s.id = v_key.space_id for no key update;

        if p_kind is null or p_kind not in ('expense', 'income') then
            raise exception 'tipo non valido: expense (spesa) o income (entrata)';
        end if;

        if p_amount is null or p_amount < 0.01 or p_amount > c_importo_max or p_amount <> round(p_amount, 2) then
            raise exception 'importo non valido: deve essere fra 0,01 e % euro, con al massimo due decimali', c_importo_max;
        end if;

        if v_desc is null or length(v_desc) = 0 or length(v_desc) > 200 or v_desc ~ '[[:cntrl:]]' then
            raise exception 'descrizione non valida: da 1 a 200 caratteri, senza a capo né caratteri di controllo';
        end if;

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

        if p_day_of_month is null or p_day_of_month < 1 or p_day_of_month > 31 then
            raise exception 'giorno del mese non valido: da 1 a 31';
        end if;

        if v_cadenza not in (1, 2, 3, 6, 12) then
            raise exception 'cadenza non valida: ogni 1, 2, 3, 6 o 12 mesi';
        end if;

        if v_inizio < v_oggi or v_inizio > (v_oggi + interval '1 year')::date then
            raise exception 'data d''inizio non valida: da oggi a un anno da oggi';
        end if;

        if p_card_id is not null then
            if p_kind = 'income' then
                raise exception 'un''entrata non si collega a una carta: lascia vuota la carta';
            end if;

            if public.agent_card_fund(v_key.space_id, p_card_id) is not null then
                raise exception 'questa carta è alimentata da un fondo: una ricorrente si collega a una carta senza fondo';
            end if;
        end if;

        -- Già presente: una ricorrente non terminata dello stesso tipo e con la stessa descrizione.
        select r.id into v_id
          from public.recurring_expenses r
         where r.space_id = v_key.space_id and r.kind = p_kind
           and lower(btrim(r.description)) = lower(v_desc)
           and (r.ends_on is null or r.ends_on >= v_oggi)
         limit 1;
        if found then
            return public.agent_reply(v_key.id, c_azione, 'gia_presente', v_id);
        end if;

        if public.agent_remaining_today(v_key.id, 'configurazione') <= 0 then
            raise exception 'tetto giornaliero della configurazione raggiunto per questa chiave: riprova domani';
        end if;

        insert into public.recurring_expenses
            (space_id, paid_by, amount, description, category, every_months, day_of_month, starts_on, kind, is_fund, card_id)
        values
            (v_key.space_id, v_key.user_id, p_amount, v_desc, v_cat, v_cadenza, p_day_of_month, v_inizio, p_kind, false, p_card_id)
        returning id into v_nuova;
    exception when integrity_constraint_violation or raise_exception then
        return public.agent_reply(v_key.id, c_azione, 'rifiutata', null, sqlerrm);
    end;

    return public.agent_reply(v_key.id, c_azione, 'creata', v_nuova);
end;
$$;

revoke all on function public.agent_create_recurring(text, text, numeric, text, text, integer, uuid, integer, date) from public, anon, authenticated;
grant execute on function public.agent_create_recurring(text, text, numeric, text, text, integer, uuid, integer, date) to anon;

-- ---------- agent_create_transfer_rule: un passaggio automatico fra due carte ----------
-- Fisso (amount è la cifra da spostare) o rabbocco (amount è la cifra a cui riempire la carta di arrivo), ogni
-- mese in un giorno o ogni una o due settimane in un giorno della settimana. Le carte si leggono qui con due
-- select e non con agent_card_fund, che rifiuta le sezioni: una sezione può stare da una parte o dall'altra.
-- Gli investimenti restano all'app. check_card_transfer_rule (20261219100000) resta l'ultima parola: i
-- controlli di qui servono a dare un messaggio utile. Gli importi non escono mai verso l'agente.
create or replace function public.agent_create_transfer_rule(
    p_key             text,
    p_from_card_id    uuid,
    p_to_card_id      uuid,
    p_amount          numeric,
    p_mode            text default 'fisso',
    p_cadence         text default 'mensile',
    p_day_of_month    integer default null,
    p_weekday         integer default null,
    p_interval_weeks  integer default 1,
    p_starts_on       date default null,
    p_note            text default null
)
returns jsonb
language plpgsql security definer volatile
set search_path = pg_catalog, public, pg_temp as $$
declare
    c_azione      constant text    := 'agent_create_transfer_rule';
    c_importo_max constant numeric := 10000;

    v_key         public.assistant_keys;
    v_modo        text    := coalesce(p_mode, 'fisso');
    v_cadenza     text    := coalesce(p_cadence, 'mensile');
    v_settimane   integer := coalesce(p_interval_weeks, 1);
    v_nota        text    := nullif(btrim(p_note), '');
    v_oggi        date    := (now() at time zone 'Europe/Rome')::date;
    v_inizio      date    := coalesce(p_starts_on, v_oggi);
    v_da_tipo     text;
    v_da_madre    uuid;
    v_a_tipo      text;
    v_a_fondo     uuid;
    v_id          uuid;
    v_nuovo       uuid;
begin
    v_key := public.agent_key(p_key);

    begin
        if not ('configurazione' = any (v_key.scopes)) then
            raise exception 'questa chiave non ha il permesso «configurazione»';
        end if;

        -- Due chiavi della stessa persona non creano due volte lo stesso passaggio.
        perform 1 from public.spaces s where s.id = v_key.space_id for no key update;

        select c.kind, c.parent_id into v_da_tipo, v_da_madre
          from public.cards c
         where c.id = p_from_card_id and c.space_id = v_key.space_id and not c.archived and c.deleted_at is null;
        if not found then
            raise exception 'carta di partenza non trovata fra quelle attive: leggi gli id con agent_context';
        end if;

        select c.kind, c.fund_id into v_a_tipo, v_a_fondo
          from public.cards c
         where c.id = p_to_card_id and c.space_id = v_key.space_id and not c.archived and c.deleted_at is null;
        if not found then
            raise exception 'carta di arrivo non trovata fra quelle attive: leggi gli id con agent_context';
        end if;

        if p_from_card_id = p_to_card_id then
            raise exception 'la carta di partenza e quella di arrivo devono essere diverse';
        end if;

        if v_da_tipo = 'investimento' or v_a_tipo = 'investimento' then
            raise exception 'i passaggi con un investimento si creano in Eton';
        end if;

        if v_a_fondo is not null then
            raise exception 'la carta di arrivo è alimentata da un fondo: un passaggio automatico non può andarci';
        end if;

        if v_da_madre is not null and p_to_card_id <> v_da_madre then
            raise exception 'da un salvadanaio i soldi tornano solo alla carta che lo contiene';
        end if;

        if p_amount is null or p_amount < 0.01 or p_amount > c_importo_max or p_amount <> round(p_amount, 2) then
            raise exception 'importo non valido: deve essere fra 0,01 e % euro, con al massimo due decimali', c_importo_max;
        end if;

        if v_modo not in ('fisso', 'rabbocco') then
            raise exception 'modo non valido: fisso o rabbocco';
        end if;

        if v_cadenza not in ('mensile', 'settimanale') then
            raise exception 'cadenza non valida: mensile o settimanale';
        end if;

        if v_cadenza = 'mensile' then
            if p_day_of_month is null or p_day_of_month < 1 or p_day_of_month > 31 then
                raise exception 'giorno del mese non valido: da 1 a 31';
            end if;
            if p_weekday is not null then
                raise exception 'un passaggio mensile non ha il giorno della settimana: lascia vuoto p_weekday';
            end if;
            if v_settimane <> 1 then
                raise exception 'un passaggio mensile non si ripete ogni due settimane: p_interval_weeks resta 1';
            end if;
        else
            if p_weekday is null or p_weekday < 1 or p_weekday > 7 then
                raise exception 'giorno della settimana non valido: da 1 (lunedì) a 7 (domenica)';
            end if;
            if p_day_of_month is not null then
                raise exception 'un passaggio settimanale non ha il giorno del mese: lascia vuoto p_day_of_month';
            end if;
            if v_settimane not in (1, 2) then
                raise exception 'ogni quante settimane non valido: 1 o 2';
            end if;
        end if;

        if v_inizio < v_oggi or v_inizio > (v_oggi + interval '1 year')::date then
            raise exception 'data d''inizio non valida: da oggi a un anno da oggi';
        end if;

        if v_nota is not null and (length(v_nota) > 150 or v_nota ~ '[[:cntrl:]]') then
            raise exception 'nota non valida: al massimo 150 caratteri, senza a capo né caratteri di controllo';
        end if;

        -- Già presente: stesse carte, stessa cadenza, stesso giorno e stesso ritmo. Importo, modo, nota e inizio non contano.
        select r.id into v_id
          from public.card_transfer_rules r
         where r.space_id = v_key.space_id
           and r.from_card_id = p_from_card_id and r.to_card_id = p_to_card_id
           and r.cadence = v_cadenza
           and r.day_of_month is not distinct from p_day_of_month
           and r.weekday is not distinct from p_weekday
           and r.interval_weeks = v_settimane
         order by r.created_at, r.id
         limit 1;
        if found then
            return public.agent_reply(v_key.id, c_azione, 'gia_presente', v_id);
        end if;

        if public.agent_remaining_today(v_key.id, 'configurazione') <= 0 then
            raise exception 'tetto giornaliero della configurazione raggiunto per questa chiave: riprova domani';
        end if;

        insert into public.card_transfer_rules
            (space_id, created_by, from_card_id, to_card_id, mode, amount, cadence,
             day_of_month, weekday, interval_weeks, starts_on, note)
        values
            (v_key.space_id, v_key.user_id, p_from_card_id, p_to_card_id, v_modo, p_amount, v_cadenza,
             p_day_of_month::smallint, p_weekday::smallint, v_settimane::smallint, v_inizio, v_nota)
        returning id into v_nuovo;
    exception when integrity_constraint_violation or raise_exception then
        return public.agent_reply(v_key.id, c_azione, 'rifiutata', null, sqlerrm);
    end;

    return public.agent_reply(v_key.id, c_azione, 'creata', v_nuovo);
end;
$$;

revoke all on function public.agent_create_transfer_rule(text, uuid, uuid, numeric, text, text, integer, integer, integer, date, text) from public, anon, authenticated;
grant execute on function public.agent_create_transfer_rule(text, uuid, uuid, numeric, text, text, integer, integer, integer, date, text) to anon;

-- ---------- la guardia finale ----------
-- Se dopo la migration le funzioni di public non appartenenti a un'estensione eseguibili da anon non sono
-- esattamente le otto dell'agente, o una delle otto è eseguibile da authenticated, o le tre della persona
-- non sono eseguibili da authenticated (o lo sono da anon), o un client può chiamare una delle sei
-- d'appoggio, o anon e authenticated hanno un privilegio sulle due tabelle, o assistant_add_expense esiste
-- ancora, la migration si annulla per intero. Il cast ::regprocedure va bene qui: le funzioni le crea
-- questo file.
do $$
declare
    v_agente  oid[] := array[
        'public.agent_context(text)'::regprocedure::oid,
        'public.agent_add_movement(text,text,text,numeric,text,text,date,uuid,boolean)'::regprocedure::oid,
        'public.agent_create_category(text,text)'::regprocedure::oid,
        'public.agent_create_card(text,text,numeric,date)'::regprocedure::oid,
        'public.agent_create_savings(text,uuid,text,numeric,date)'::regprocedure::oid,
        'public.agent_create_budget(text,text,numeric,uuid,text)'::regprocedure::oid,
        'public.agent_create_recurring(text,text,numeric,text,text,integer,uuid,integer,date)'::regprocedure::oid,
        'public.agent_create_transfer_rule(text,uuid,uuid,numeric,text,text,integer,integer,integer,date,text)'::regprocedure::oid];
    v_persona oid[] := array[
        'public.agent_create_key(text,text[])'::regprocedure::oid,
        'public.agent_list_keys()'::regprocedure::oid,
        'public.agent_revoke_key(uuid)'::regprocedure::oid];
    v_appoggio oid[] := array[
        'public.agent_key(text)'::regprocedure::oid,
        'public.agent_reply(uuid,text,text,uuid,text,text)'::regprocedure::oid,
        'public.agent_remaining_today(uuid,text)'::regprocedure::oid,
        'public.agent_categories(uuid,text)'::regprocedure::oid,
        'public.agent_card_fund(uuid,uuid)'::regprocedure::oid,
        'public.agent_movement_card(uuid)'::regprocedure::oid];
    v_nomi    text;
    v_oid     oid;
    v_ruolo   text;
    v_tabella text;
begin
    select string_agg(p.oid::regprocedure::text, ', ' order by p.oid::regprocedure::text)
      into v_nomi
      from pg_proc p
      join pg_namespace n on n.oid = p.pronamespace
     where n.nspname = 'public'
       and not exists (select 1 from pg_depend d where d.objid = p.oid and d.deptype = 'e')
       and has_function_privilege('anon', p.oid, 'EXECUTE')
       and p.oid <> all (v_agente);
    if v_nomi is not null then
        raise exception 'funzioni di public ancora eseguibili da anon: %', v_nomi;
    end if;

    foreach v_oid in array v_agente loop
        if not has_function_privilege('anon', v_oid, 'EXECUTE') then
            raise exception 'funzione non eseguibile da anon: %', v_oid::regprocedure;
        end if;
        if has_function_privilege('authenticated', v_oid, 'EXECUTE') then
            raise exception 'funzione eseguibile da authenticated: %', v_oid::regprocedure;
        end if;
    end loop;

    foreach v_oid in array v_persona loop
        if not has_function_privilege('authenticated', v_oid, 'EXECUTE') then
            raise exception 'funzione non eseguibile da authenticated: %', v_oid::regprocedure;
        end if;
        if has_function_privilege('anon', v_oid, 'EXECUTE') then
            raise exception 'funzione eseguibile da anon: %', v_oid::regprocedure;
        end if;
    end loop;

    foreach v_oid in array v_appoggio loop
        if has_function_privilege('authenticated', v_oid, 'EXECUTE') then
            raise exception 'funzione eseguibile da authenticated: %', v_oid::regprocedure;
        end if;
    end loop;

    foreach v_ruolo in array array['anon', 'authenticated'] loop
        foreach v_tabella in array array['public.assistant_keys', 'public.assistant_calls'] loop
            if has_table_privilege(v_ruolo, v_tabella, 'SELECT,INSERT,UPDATE,DELETE')
               or has_any_column_privilege(v_ruolo, v_tabella, 'SELECT,INSERT,UPDATE') then
                raise exception '% ha un privilegio su %', v_ruolo, v_tabella;
            end if;
        end loop;
    end loop;

    if to_regprocedure('public.assistant_add_expense(text,text,numeric,text,text,date)') is not null then
        raise exception 'assistant_add_expense esiste ancora';
    end if;
end;
$$;
