-- Solo Supabase locale: spazi per la prova della 65. Si lancia una volta, dopo prepara_65.py.
-- Ad Anna e Bruno: sei spazi vuoti, uno con dati senza carte, uno con una carta, uno condiviso con Carla.
begin;
do $$
declare
  u uuid; carla uuid; s uuid; posta text; i int; m date := date_trunc('month', current_date)::date;
begin
  select id into strict carla from auth.users where email = 'prova65-c@example.com';
  foreach posta in array array['prova65-a@example.com', 'prova65-b@example.com'] loop
    select id into strict u from auth.users where email = posta;
    for i in 1..6 loop
      insert into public.spaces(name,owner_id,is_personal) values ('Vuoto ' || i,u,false) returning id into s;
      insert into public.space_members(space_id,user_id) values (s,u) on conflict do nothing;
    end loop;

    insert into public.spaces(name,owner_id,is_personal) values ('Senza carte',u,false) returning id into s;
    insert into public.space_members(space_id,user_id) values (s,u) on conflict do nothing;
    insert into public.recurring_expenses(space_id,paid_by,amount,description,category,day_of_month,starts_on)
      values (s,u,15,'Giornale','Svago',29,m);

    insert into public.spaces(name,owner_id,is_personal) values ('Con carta',u,false) returning id into s;
    insert into public.space_members(space_id,user_id) values (s,u) on conflict do nothing;
    insert into public.cards(space_id,created_by,name,opening_balance,opening_balance_on,is_primary,kind)
      values (s,u,'Conto',300,current_date - 10,true,'pagamento');

    insert into public.spaces(name,owner_id,is_personal) values ('Condiviso',carla,false) returning id into s;
    insert into public.space_members(space_id,user_id) values (s,carla),(s,u) on conflict do nothing;
    insert into public.recurring_expenses(space_id,paid_by,amount,description,category,day_of_month,starts_on)
      values (s,carla,700,'Affitto o mutuo','Casa',28,m);
  end loop;
end $$;
commit;
