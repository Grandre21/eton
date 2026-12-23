-- Solo Supabase locale: dati in più per la prova di 59-62. Si lancia dopo aver riportato ai dati di partenza
-- giro-rosa (pulisci_rosa.sql, poi semina_rosa.sql) e prova57-uno/due (semina_57_58.sql con i nomi prova57).
begin;
do $$
declare
  u uuid; u1 uuid; u2 uuid; s uuid; s1 uuid; casa uuid; conto uuid; inv uuid := gen_random_uuid();
  c uuid := gen_random_uuid(); i1 uuid := gen_random_uuid(); lunga text;
  m date := date_trunc('month', current_date)::date;
begin
  -- Rosa: investimento (230 segnato il 10, 40 versati il 12: deve dare 270), obiettivo, entrata su carta, voci dell'8 e dell'11.
  select id into strict u from auth.users where email = 'giro-rosa@example.com';
  select id into strict s from public.spaces where owner_id = u and is_personal;
  select id into strict conto from public.cards where space_id = s and name = 'Conto corrente';
  insert into public.cards(id,space_id,created_by,name,opening_balance,opening_balance_on,kind,parent_id,market_value,market_value_on)
    values (inv,s,u,'Fondo prudente',200,m,'investimento',conto,230,m + 9);
  insert into public.card_transfers(space_id,from_card_id,to_card_id,amount,transferred_on,note,created_by)
    values (s,conto,inv,40,m + 11,'Versamento',u);
  update public.cards set goal_amount = 900, goal_on = (m + interval '7 months')::date where space_id = s and name = 'Vacanze';
  insert into public.expenses(space_id,paid_by,amount,description,category,spent_on,card_id,kind)
    values (s,u,120,'Rimborso visita','Salute',m + 13,conto,'income');
  insert into public.recurring_expenses(space_id,paid_by,amount,description,category,day_of_month,starts_on,card_id) values
    (s,u,29.90,'Palestra','Svago',8,m,conto),(s,u,19.90,'Telefono','Casa',11,m,conto);

  -- prova57-uno: note di vario tipo e una collezione col voto al buio nello spazio condiviso.
  select id into strict u1 from auth.users where email = 'prova57-uno@example.com';
  select id into strict u2 from auth.users where email = 'prova57-due@example.com';
  select id into strict s1 from public.spaces where owner_id = u1 and is_personal;
  select id into strict casa from public.spaces where owner_id = u2 and name = 'Casa di prova';
  select string_agg('Riga ' || n || ' di una nota lunga, per vedere come si legge e come si scorre.', E'\n\n') into lunga
    from generate_series(1, 40) n;
  insert into public.notes(space_id,owner_id,title,body) values
    (s1,u1,'Caselle in colonna',E'- # [ ] titolo\n- [ ] voce'),
    (s1,u1,'Nota lunga',lunga);
  insert into public.collections(id,space_id,owner_id,name,icon,rating_max,blind) values (c,casa,u2,'Pizzerie','🍕',5,true);
  insert into public.collection_items(id,collection_id,space_id,added_by,name) values (i1,c,casa,u2,'Da Gino');
  insert into public.collection_items(collection_id,space_id,added_by,name) values (c,casa,u1,'Bella Napoli');
  insert into public.reviews(item_id,space_id,user_id,rating,comment) values (i1,casa,u2,4,'Buona, un po'' lenti');
end $$;
commit;
