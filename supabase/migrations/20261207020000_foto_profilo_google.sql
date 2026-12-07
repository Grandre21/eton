-- =====================================================================================
-- Eton — la foto del profilo si accetta solo dagli indirizzi delle foto degli account Google.
-- La foto arriva dal profilo di un altro utente e il browser di chi apre lo spazio la scarica: con
-- qualunque https un membro sceglierebbe il server da contattare; con solo Google non lo sceglie
-- più nessuno (S5 di docs/superpowers/specs/2026-11-12-analisi-sicurezza.md).
-- Idempotente e rieseguibile.
-- Dipende da: 20261207000000_inviti_sicuri.sql (profiles_avatar_url_forma e handle_new_user nella
-- forma con i tetti).
-- =====================================================================================

-- ---------- 1. Profilo: la foto solo da Google ----------
-- Prima si svuotano le foto esistenti fuori regola, altrimenti il vincolo non si potrebbe aggiungere.
update public.profiles set avatar_url = null
 where avatar_url is not null
   and not (avatar_url ~ '^https://lh[0-9]+\.googleusercontent\.com/' and length(avatar_url) <= 2000);

-- Stesso nome del vincolo di inviti_sicuri, di proposito: lo sostituisce.
alter table public.profiles drop constraint if exists profiles_avatar_url_forma;
alter table public.profiles add constraint profiles_avatar_url_forma
    check (avatar_url is null or (avatar_url ~ '^https://lh[0-9]+\.googleusercontent\.com/' and length(avatar_url) <= 2000));

-- handle_new_user come in inviti_sicuri, cambia solo la regola della foto. Una foto fuori regola
-- diventa null (il case non ha else), mai un errore: la registrazione non deve mai bloccarsi, e un
-- errore qui farebbe fallire il trigger e con lui la creazione stessa dell'utente.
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
            case when (new.raw_user_meta_data ->> 'avatar_url') ~ '^https://lh[0-9]+\.googleusercontent\.com/'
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
