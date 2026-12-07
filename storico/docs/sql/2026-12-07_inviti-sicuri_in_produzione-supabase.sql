-- Database: postgres del progetto Supabase di produzione · Connessione DBeaver: produzione-supabase
-- Inviti sicuri: il codice invito lo vede e lo cambia solo il proprietario, e cambia da solo a ogni uscita o rimozione;
-- chi non è più membro non scrive più nello spazio; vincoli su avatar e nome del profilo; funzione delete_my_account().
-- È la copia di supabase/migrations/20261207000000_inviti_sicuri.sql: si lancia tutto con «Esegui script» (Alt+X).
-- È rieseguibile. Cambia il codice d'invito di ogni spazio condiviso: chi aspettava di entrare col vecchio codice ne riceve uno nuovo dal proprietario.
begin;

-- =====================================================================================
-- Eton — inviti sicuri: il codice invito lo legge e lo cambia solo il proprietario (S1), chi non
-- è più membro non scrive più nelle righe di uno spazio (S3), vincoli sul profilo (S4 ridotto),
-- e delete_my_account() per la cancellazione dell'account.
-- Idempotente e rieseguibile.
-- Dipende da: 20260811000000_initial_schema.sql (spaces, space_members, is_space_member,
-- is_space_owner, generate_invite_code, create_space, join_space, handle_new_user) e dalle
-- migrazioni delle sette tabelle di cui si ricreano le policy di scrittura (note, collezioni,
-- recensioni, spese, ricorrenti, budget).
-- =====================================================================================

-- ---------- 1. space_invites: dove sta il codice ----------
-- Il codice stava in spaces.invite_code, leggibile da ogni membro (spaces_select più il privilegio
-- di select): anche da chi era già uscito o era stato rimosso, e un espulso poteva rientrare.
-- Ora sta in una tabella a parte, con la RLS accesa e NESSUNA policy, di proposito: nessun client
-- la legge, la raggiungono solo le funzioni SECURITY DEFINER qui sotto. Lo spazio personale non
-- ha riga: non si condivide.
create table if not exists public.space_invites (
    space_id uuid primary key references public.spaces (id) on delete cascade,
    code     text not null unique
);
alter table public.space_invites enable row level security;

-- ---------- 2. generate_invite_code ----------
-- Come in initial_schema, con un solo cambio: la collisione si cerca in space_invites.
-- 'extensions' entra nel search_path perché è lì che Supabase installa pgcrypto.
create or replace function public.generate_invite_code()
returns text language plpgsql security definer
set search_path = public, extensions as $$
declare
    alfabeto constant text := 'ABCDEFGHJKMNPQRSTUVWXYZ23456789';  -- 31 caratteri
    base     constant int  := 31;
    limite   constant int  := 248;   -- 31 * 8, il massimo multiplo di 31 sotto 256
    tentativo text;
    b int;
begin
    loop
        tentativo := '';
        while length(tentativo) < 8 loop
            b := get_byte(gen_random_bytes(1), 0);
            -- Campionamento con rifiuto: scartare i byte da 248 in su elimina il bias.
            continue when b >= limite;
            tentativo := tentativo || substr(alfabeto, 1 + (b % base), 1);
        end loop;
        exit when not exists (select 1 from space_invites where code = tentativo);
    end loop;
    return tentativo;
end;
$$;

-- ---------- 3. Un codice nuovo a ogni spazio condiviso esistente ----------
-- I codici vecchi li hanno visti tutti i membri, compresi quelli già usciti o rimossi: quindi non
-- si copiano. Alla prima esecuzione ogni spazio condiviso riceve un codice nuovo; rieseguita,
-- non cambia nulla (on conflict do nothing). Un insert per giro, così generate_invite_code vede
-- i codici già inseriti e non ne ripete uno.
do $$
declare r record;
begin
    for r in select id from public.spaces where not is_personal loop
        insert into public.space_invites (space_id, code)
        values (r.id, public.generate_invite_code())
        on conflict (space_id) do nothing;
    end loop;
end;
$$;

-- ---------- 4. create_space e join_space ----------
-- Le due scritture (spazio + membership) devono riuscire insieme: v. il commento di
-- initial_schema. Ora si scrive anche il codice, nella tabella a parte.
create or replace function public.create_space(p_name text)
returns uuid language plpgsql security definer
set search_path = public as $$
declare v_space uuid;
begin
    if auth.uid() is null then
        raise exception 'non autenticato';
    end if;

    insert into spaces (name, owner_id, is_personal)
    values (btrim(p_name), auth.uid(), false)
    returning id into v_space;

    insert into space_invites (space_id, code)
    values (v_space, generate_invite_code());

    insert into space_members (space_id, user_id)
    values (v_space, auth.uid());

    return v_space;
end;
$$;

create or replace function public.join_space(p_code text)
returns uuid language plpgsql security definer
set search_path = public as $$
declare v_space uuid;
begin
    if auth.uid() is null then
        raise exception 'non autenticato';
    end if;

    select s.id into v_space
      from space_invites i
      join spaces s on s.id = i.space_id
     where i.code = upper(btrim(p_code)) and not s.is_personal;

    if v_space is null then return null; end if;

    insert into space_members (space_id, user_id)
    values (v_space, auth.uid())
    on conflict (space_id, user_id) do nothing;

    return v_space;
end;
$$;

-- ---------- 5. Si toglie la colonna ----------
-- Il codice ora sta in space_invites, che nessun client legge; la colonna era leggibile da ogni
-- membro (spaces_select più il privilegio di select sulla tabella).
alter table public.spaces drop column if exists invite_code;

-- ---------- 6. Lettura e cambio del codice, solo proprietario ----------
-- invite_code_of restituisce null a chi non è proprietario e per lo spazio personale, senza
-- distinguere i due casi: di proposito, per non rivelare nulla.
create or replace function public.invite_code_of(p_space uuid)
returns text language sql security definer stable
set search_path = public as $$
    select code from space_invites
     where space_id = p_space and public.is_space_owner(p_space);
$$;

create or replace function public.rotate_invite_code(p_space uuid)
returns text language plpgsql security definer
set search_path = public as $$
declare v_code text;
begin
    if auth.uid() is null then raise exception 'non autenticato'; end if;
    if not public.is_space_owner(p_space) then
        raise exception 'solo chi possiede lo spazio puo cambiare il codice' using errcode = '42501';
    end if;
    -- Crea la riga se manca (uno spazio nato da una create_space vecchia mentre la migrazione
    -- girava): così il proprietario può sempre rimediare da «Cambia codice».
    insert into space_invites (space_id, code)
    select p_space, generate_invite_code() from spaces where id = p_space and not is_personal
    on conflict (space_id) do update set code = excluded.code
    returning code into v_code;
    if v_code is null then raise exception 'questo spazio non ha un codice invito'; end if;
    return v_code;
end;
$$;

-- ---------- 7. Il codice cambia a ogni uscita o rimozione ----------
-- Chi esce o viene rimosso conosceva il codice, quindi il codice cambia sempre. Sullo spazio
-- personale non c'è riga in space_invites e l'update non tocca nulla; nella cancellazione a
-- cascata di uno spazio la riga di space_invites sparisce con lo spazio.
create or replace function public.handle_space_member_delete()
returns trigger language plpgsql security definer
set search_path = public as $$
begin
    update space_invites set code = generate_invite_code() where space_id = old.space_id;
    return null;
end;
$$;

drop trigger if exists space_members_after_delete on public.space_members;
create trigger space_members_after_delete
    after delete on public.space_members
    for each row execute function public.handle_space_member_delete();

-- ---------- 8. Chi scrive deve essere ancora membro (S3) ----------
-- Le policy di SELECT già pretendono l'appartenenza, ma un UPDATE o un DELETE senza filtro non
-- legge colonne e quindi non le attraversa: chi è stato rimosso poteva ancora modificare o
-- cancellare le righe che risultavano sue. Si aggiunge is_space_member davanti alla condizione di
-- prima, in using e in with check. Il proprietario è sempre membro (la sua riga non si rimuove),
-- quindi per lui nulla cambia. Le policy di INSERT e di SELECT non si toccano.

-- ---------- notes ----------
drop policy if exists notes_update on public.notes;
create policy notes_update on public.notes
    for update using      (public.is_space_member(space_id) and (owner_id = auth.uid() or public.is_space_owner(space_id)))
              with check  (public.is_space_member(space_id) and (owner_id = auth.uid() or public.is_space_owner(space_id)));

drop policy if exists notes_delete on public.notes;
create policy notes_delete on public.notes
    for delete using (public.is_space_member(space_id) and (owner_id = auth.uid() or public.is_space_owner(space_id)));

-- ---------- collections ----------
drop policy if exists collections_update on public.collections;
create policy collections_update on public.collections
    for update using      (public.is_space_member(space_id) and (owner_id = auth.uid() or public.is_space_owner(space_id)))
              with check  (public.is_space_member(space_id) and (owner_id = auth.uid() or public.is_space_owner(space_id)));

drop policy if exists collections_delete on public.collections;
create policy collections_delete on public.collections
    for delete using (public.is_space_member(space_id) and (owner_id = auth.uid() or public.is_space_owner(space_id)));

-- ---------- collection_items ----------
drop policy if exists collection_items_update on public.collection_items;
create policy collection_items_update on public.collection_items
    for update using      (public.is_space_member(space_id) and (added_by = auth.uid() or public.is_space_owner(space_id)))
              with check  (public.is_space_member(space_id) and (added_by = auth.uid() or public.is_space_owner(space_id)));

drop policy if exists collection_items_delete on public.collection_items;
create policy collection_items_delete on public.collection_items
    for delete using (public.is_space_member(space_id) and (added_by = auth.uid() or public.is_space_owner(space_id)));

-- ---------- expenses ----------
drop policy if exists expenses_update on public.expenses;
create policy expenses_update on public.expenses
    for update using      (public.is_space_member(space_id) and (paid_by = auth.uid() or public.is_space_owner(space_id)))
              with check  (public.is_space_member(space_id) and (paid_by = auth.uid() or public.is_space_owner(space_id)));

drop policy if exists expenses_delete on public.expenses;
create policy expenses_delete on public.expenses
    for delete using (public.is_space_member(space_id) and (paid_by = auth.uid() or public.is_space_owner(space_id)));

-- ---------- recurring_expenses ----------
drop policy if exists recurring_expenses_update on public.recurring_expenses;
create policy recurring_expenses_update on public.recurring_expenses
    for update using      (public.is_space_member(space_id) and (paid_by = auth.uid() or public.is_space_owner(space_id)))
              with check  (public.is_space_member(space_id) and (paid_by = auth.uid() or public.is_space_owner(space_id)));

drop policy if exists recurring_expenses_delete on public.recurring_expenses;
create policy recurring_expenses_delete on public.recurring_expenses
    for delete using (public.is_space_member(space_id) and (paid_by = auth.uid() or public.is_space_owner(space_id)));

-- ---------- category_budgets ----------
drop policy if exists category_budgets_update on public.category_budgets;
create policy category_budgets_update on public.category_budgets
    for update using      (public.is_space_member(space_id) and (created_by = auth.uid() or public.is_space_owner(space_id)))
              with check  (public.is_space_member(space_id) and (created_by = auth.uid() or public.is_space_owner(space_id)));

drop policy if exists category_budgets_delete on public.category_budgets;
create policy category_budgets_delete on public.category_budgets
    for delete using (public.is_space_member(space_id) and (created_by = auth.uid() or public.is_space_owner(space_id)));

-- ---------- reviews ----------
drop policy if exists reviews_update on public.reviews;
create policy reviews_update on public.reviews
    for update using      (public.is_space_member(space_id) and (user_id = auth.uid()))
              with check  (public.is_space_member(space_id) and (user_id = auth.uid()));

drop policy if exists reviews_delete on public.reviews;
create policy reviews_delete on public.reviews
    for delete using (public.is_space_member(space_id) and (user_id = auth.uid()));

-- ---------- 9. Profilo: forma di avatar e nome (S4 ridotto) ----------
-- Prima si riportano a norma le righe esistenti, altrimenti il vincolo non si potrebbe aggiungere.
update public.profiles set avatar_url = null
 where avatar_url is not null and not (avatar_url ~ '^https://' and length(avatar_url) <= 2000);
update public.profiles set display_name = left(display_name, 200)
 where length(display_name) > 200;

alter table public.profiles drop constraint if exists profiles_avatar_url_forma;
alter table public.profiles add constraint profiles_avatar_url_forma
    check (avatar_url is null or (avatar_url ~ '^https://' and length(avatar_url) <= 2000));
alter table public.profiles drop constraint if exists profiles_display_name_lunghezza;
alter table public.profiles add constraint profiles_display_name_lunghezza
    check (display_name is null or length(display_name) <= 200);

-- handle_new_user come in initial_schema (stesso trigger, non si ricrea), cambiano solo i valori
-- del profilo: senza questo, un avatar http nei metadati farebbe fallire il vincolo qui sopra, e
-- con lui il trigger e quindi la creazione stessa dell'utente.
create or replace function public.handle_new_user()
returns trigger language plpgsql security definer
set search_path = public as $$
declare v_space uuid;
begin
    insert into profiles (id, display_name, avatar_url)
    values (new.id,
            left(coalesce(new.raw_user_meta_data ->> 'full_name',
                          new.raw_user_meta_data ->> 'name',
                          new.email), 200),
            case when (new.raw_user_meta_data ->> 'avatar_url') ~ '^https://'
                      and length(new.raw_user_meta_data ->> 'avatar_url') <= 2000
                 then new.raw_user_meta_data ->> 'avatar_url'
            end)
    on conflict (id) do nothing;

    insert into spaces (name, owner_id, is_personal)
    values ('Personale', new.id, true)
    on conflict do nothing
    returning id into v_space;

    if v_space is not null then
        insert into space_members (space_id, user_id)
        values (v_space, new.id)
        on conflict (space_id, user_id) do nothing;
    end if;

    return new;
end;
$$;

-- ---------- 10. delete_my_account ----------
-- Cancella l'account di chi la chiama. Sparisce: il profilo, lo spazio personale, gli spazi
-- condivisi dove era solo, e per cascata su auth.users ogni nota, collezione, elemento,
-- recensione, spesa, ricorrente e budget scritti a suo nome, anche negli spazi altrui: tutte le
-- FK verso auth.users sono on delete cascade. Uno spazio condiviso con altri membri passa al
-- membro entrato per primo (joined_at, poi user_id), che da lì vede il codice e lo può cambiare;
-- il codice cambia comunque da solo quando la membership del cancellato sparisce. Una sola
-- istruzione per spazio, quindi il vincolo no action di expenses.recurring_id è rispettato (spesa
-- e regola dello stesso pagante cadono nella stessa istruzione).
create or replace function public.delete_my_account()
returns void language plpgsql security definer
set search_path = public as $$
declare
    v_uid   uuid := auth.uid();
    r       record;
    v_erede uuid;
begin
    if v_uid is null then raise exception 'non autenticato'; end if;

    for r in select id from spaces where owner_id = v_uid and not is_personal loop
        -- select into senza righe assegna null
        select user_id into v_erede from space_members
         where space_id = r.id and user_id <> v_uid
         order by joined_at, user_id limit 1;
        if v_erede is not null then
            update spaces set owner_id = v_erede where id = r.id;
        end if;
    end loop;

    delete from spaces where owner_id = v_uid;   -- lo spazio personale e i condivisi dove era solo
    delete from auth.users where id = v_uid;
end;
$$;

-- =====================================================================================
-- Privilegi (v. il commento di initial_schema: la RLS filtra, non concede).
-- =====================================================================================

-- space_invites: nessun client la tocca; solo service_role, per il pannello.
revoke all on public.space_invites from anon, authenticated;
grant all on public.space_invites to service_role;

-- Le funzioni per l'utente autenticato; il trigger e il generatore non si chiamano da fuori.
revoke all on function public.invite_code_of(uuid) from public, anon;
grant execute on function public.invite_code_of(uuid) to authenticated;
revoke all on function public.rotate_invite_code(uuid) from public, anon;
grant execute on function public.rotate_invite_code(uuid) to authenticated;
revoke all on function public.delete_my_account() from public, anon;
grant execute on function public.delete_my_account() to authenticated;
revoke all on function public.handle_space_member_delete() from public, anon, authenticated;
revoke all on function public.generate_invite_code() from public, anon, authenticated;
revoke all on function public.create_space(text) from public, anon;
grant execute on function public.create_space(text) to authenticated;
revoke all on function public.join_space(text) from public, anon;
grant execute on function public.join_space(text) to authenticated;

commit;
