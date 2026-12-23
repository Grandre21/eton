-- Solo Supabase locale: altri spazi vuoti («Vuoto 7»-«Vuoto 14») ad Anna e Bruno, per riprovare le correzioni della 65.
do $$
declare u uuid; s uuid; i int;
begin
  for u in select id from auth.users where email in ('prova65-a@example.com', 'prova65-b@example.com') loop
    for i in 7..14 loop
      insert into public.spaces(name,owner_id,is_personal) values ('Vuoto ' || i,u,false) returning id into s;
      insert into public.space_members(space_id,user_id) values (s,u) on conflict do nothing;
    end loop;
  end loop;
end $$;
