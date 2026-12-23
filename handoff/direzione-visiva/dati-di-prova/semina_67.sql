-- Solo Supabase locale: spazio «Saldi di oggi» di Anna (prova65-a), con movimenti di oggi e di una data futura. Rilanciabile.
begin;
do $$
declare
  u uuid; s uuid; m date := date_trunc('month', current_date)::date; poi date := current_date + 8;
  conto uuid := gen_random_uuid(); vac uuid := gen_random_uuid(); inv uuid := gen_random_uuid(); f uuid := gen_random_uuid(); mensa uuid := gen_random_uuid();
begin
  select id into strict u from auth.users where email = 'prova65-a@example.com';
  delete from public.spaces where owner_id = u and name = 'Saldi di oggi';
  insert into public.spaces(name,owner_id,is_personal) values ('Saldi di oggi',u,false) returning id into s;
  insert into public.space_members(space_id,user_id) values (s,u) on conflict do nothing;
  insert into public.cards(id,space_id,created_by,name,opening_balance,opening_balance_on,is_primary,kind)
    values (conto,s,u,'Conto',930,m,true,'pagamento');
  insert into public.cards(space_id,created_by,name,opening_balance,opening_balance_on,kind) values (s,u,'Altra',200,m,'pagamento');
  insert into public.cards(id,space_id,created_by,name,opening_balance,opening_balance_on,kind,parent_id,goal_amount,goal_on)
    values (vac,s,u,'Vacanze',100,m,'risparmio',conto,500,(m + interval '7 months')::date);
  insert into public.cards(id,space_id,created_by,name,opening_balance,opening_balance_on,kind,parent_id,market_value,market_value_on)
    values (inv,s,u,'Fondo prudente',200,m,'investimento',conto,230,m + 9);
  insert into public.recurring_expenses(id,space_id,paid_by,amount,description,category,day_of_month,starts_on,is_fund)
    values (f,s,u,160,'Buoni pasto','Spesa',1,m,true);
  insert into public.cards(id,space_id,created_by,name,opening_balance_on,kind,fund_id) values (mensa,s,u,'Tessera mensa',m,'pagamento',f);
  -- Conto: 930 - 30 di oggi = 900 oggi; con 1.100 e -200 futuri, -50 e -40 spostati dopo: 1.710.
  insert into public.expenses(space_id,paid_by,amount,description,category,spent_on,card_id,kind) values
    (s,u,30,'Spesa di oggi','Spesa',current_date,conto,'expense'),
    (s,u,1100,'Rimborso in arrivo','Altro',poi,conto,'income'),
    (s,u,200,'Bolletta di fine mese','Casa',poi,conto,'expense');
  insert into public.expenses(space_id,paid_by,amount,description,category,spent_on,card_id,fund_id,kind)
    values (s,u,10,'Pranzo di fine mese','Spesa',poi,mensa,f,'expense');
  insert into public.card_transfers(space_id,from_card_id,to_card_id,amount,transferred_on,note,created_by) values
    (s,conto,vac,50,poi,'Per le vacanze',u),(s,conto,inv,40,poi,'Versamento',u);
end $$;
commit;
