-- Solo Supabase locale: dati in più per la prova di 63 e 64. Si lancia dopo pulisci_rosa.sql, semina_rosa.sql,
-- semina_57_58.sql (coi nomi prova57) e semina_59_62.sql.
begin;
do $$
declare
  u uuid; u1 uuid; s uuid; s1 uuid; f uuid := gen_random_uuid(); vuoto uuid;
  m date := date_trunc('month', current_date)::date;
begin
  -- Rosa: una ricorrente senza carta (deve finire fra le «non contate») e uno spazio vuoto, senza carte.
  select id into strict u from auth.users where email = 'giro-rosa@example.com';
  select id into strict s from public.spaces where owner_id = u and is_personal;
  insert into public.recurring_expenses(space_id,paid_by,amount,description,category,day_of_month,starts_on)
    values (s,u,15,'Giornale','Svago',29,m);
  insert into public.spaces(name,owner_id,is_personal) values ('Spazio vuoto',u,false) returning id into vuoto;
  insert into public.space_members(space_id,user_id) values (vuoto,u) on conflict do nothing;

  -- prova57-uno: più soldi sulla carta principale e un fondo di buoni pasto con la sua carta.
  select id into strict u1 from auth.users where email = 'prova57-uno@example.com';
  select id into strict s1 from public.spaces where owner_id = u1 and is_personal;
  update public.cards set opening_balance = 800 where space_id = s1 and name = 'Prova';
  insert into public.recurring_expenses(id,space_id,paid_by,amount,description,category,day_of_month,starts_on,is_fund)
    values (f,s1,u1,160,'Buoni pasto','Spesa',1,m,true);
  insert into public.cards(space_id,created_by,name,opening_balance_on,kind,fund_id)
    values (s1,u1,'Tessera mensa',m,'pagamento',f);
end $$;
commit;
