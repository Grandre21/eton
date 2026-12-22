-- Solo Supabase locale: due mesi di dati finti e realistici per giro-rosa.
begin;
do $$
declare
  u uuid; s uuid; conto uuid := gen_random_uuid(); sat uuid := gen_random_uuid(); mensa uuid := gen_random_uuid();
  vac uuid := gen_random_uuid(); f uuid := gen_random_uuid(); c uuid := gen_random_uuid();
  m date := date_trunc('month', current_date)::date; p date := (date_trunc('month', current_date) - interval '1 month')::date;
begin
  select id into strict u from auth.users where email = 'giro-rosa@example.com';
  select id into strict s from public.spaces where owner_id = u and is_personal;
  insert into public.recurring_expenses(id,space_id,paid_by,amount,description,category,day_of_month,starts_on,is_fund)
    values (f,s,u,160,'Buoni pasto','Spesa',1,m,true);
  insert into public.cards(id,space_id,created_by,name,opening_balance,opening_balance_on,is_primary,kind) values
    (conto,s,u,'Conto corrente',1850,p,true,'pagamento'), (sat,s,u,'Satispay',150,p,false,'pagamento');
  insert into public.cards(id,space_id,created_by,name,opening_balance_on,kind,fund_id) values (mensa,s,u,'Tessera mensa',m,'pagamento',f);
  insert into public.cards(id,space_id,created_by,name,opening_balance,opening_balance_on,kind,parent_id) values (vac,s,u,'Vacanze',200,p,'risparmio',conto);
  update public.cards set roundup_to_id = vac where id = conto;
  insert into public.recurring_expenses(space_id,paid_by,amount,description,category,day_of_month,starts_on,kind)
    values (s,u,1450,'Pensione','Stipendio',1,m,'income');
  insert into public.recurring_expenses(space_id,paid_by,amount,description,category,day_of_month,starts_on,card_id) values
    (s,u,480,'Affitto','Casa',5,m,conto),(s,u,12.99,'Netflix','Svago',28,m,conto),(s,u,62.40,'Bolletta luce','Casa',27,m,conto);
  insert into public.expenses(space_id,paid_by,amount,description,category,spent_on,card_id) values
    (s,u,38.70,'Supermercato','Spesa',p+2,conto),(s,u,52.10,'Supermercato','Spesa',p+9,conto),(s,u,24.30,'Mercato','Spesa',p+16,sat),
    (s,u,45.00,'Benzina','Trasporti',p+11,conto),(s,u,14.00,'Pizza','Ristoranti',p+13,sat),(s,u,22.50,'Farmacia','Salute',p+19,conto),
    (s,u,480.00,'Affitto novembre','Casa',p+4,conto),(s,u,9.00,'Cinema','Svago',p+22,sat),
    (s,u,43.20,'Supermercato','Spesa',m+2,conto),(s,u,51.30,'Supermercato','Spesa',m+8,conto),(s,u,28.60,'Mercato','Spesa',m+12,sat),
    (s,u,12.00,'Pizza','Ristoranti',m+3,sat),(s,u,9.50,'Panino al bar','Ristoranti',m+10,sat),(s,u,11.00,'Pranzo','Ristoranti',m+16,sat),
    (s,u,40.00,'Benzina','Trasporti',m+7,conto),(s,u,18.00,'Farmacia','Salute',m+14,conto),(s,u,2.50,'Autobus','Trasporti',m+15,sat),
    (s,u,65.00,'Maglione','Abbigliamento',m+17,conto),(s,u,35.00,'Regalo Anna','Regali',m+19,conto),(s,u,35.00,'Regalo Anna','Regali',m+19,conto);
  insert into public.category_budgets(space_id,created_by,category,amount,starts_on,description,card_id) values
    (s,u,'Ristoranti',120,m,'',sat),(s,u,'Spesa',300,m,'',null);
  insert into public.card_transfer_rules(space_id,created_by,from_card_id,to_card_id,mode,amount,cadence,weekday,starts_on)
    values (s,u,conto,sat,'rabbocco',100,'settimanale',1,current_date + 1);
  insert into public.notes(space_id,owner_id,title,body) values (s,u,'Lista della spesa',E'- [ ] latte\n- [x] pane\n- [ ] caffè'),
    (s,u,'Numero idraulico','Mario, 333 0000000 (numero finto)');
  insert into public.collections(id,space_id,owner_id,name,rating_max) values (c,s,u,'Pizzerie',5);
  insert into public.collection_items(collection_id,space_id,added_by,name) values (c,s,u,'Da Gino'),(c,s,u,'Bella Napoli');
end $$;
commit;
