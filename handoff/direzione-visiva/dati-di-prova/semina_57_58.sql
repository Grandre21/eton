-- Solo Supabase locale: riporta ai dati di partenza gli utenti prova58-uno e prova58-due.
-- Rilanciabile: cancella solo ciò che sta negli spazi di questi due utenti finti.
begin;
do $$
declare
  u1 uuid; u2 uuid; s uuid; casa uuid; p date := current_date - 40;
  prova uuid := gen_random_uuid(); m date := date_trunc('month', current_date)::date;
begin
  select id into strict u1 from auth.users where email = 'prova58-uno@example.com';
  select id into strict u2 from auth.users where email = 'prova58-due@example.com';
  delete from public.spaces where owner_id in (u1, u2) and not is_personal;
  select id into strict s from public.spaces where owner_id = u1 and is_personal;
  delete from public.expenses where space_id = s;
  delete from public.recurring_expenses where space_id = s and not is_fund;
  delete from public.category_budgets where space_id = s;
  delete from public.card_transfers where space_id = s;
  delete from public.card_transfer_rules where space_id = s;
  delete from public.cards where space_id = s and parent_id is not null;
  delete from public.cards where space_id = s;
  delete from public.recurring_expenses where space_id = s;
  delete from public.notes where space_id = s;

  insert into public.cards(id,space_id,created_by,name,opening_balance,opening_balance_on,is_primary,kind)
    values (prova,s,u1,'Prova',100,p,true,'pagamento'),(gen_random_uuid(),s,u1,'Altra',200,p,false,'pagamento');
  insert into public.cards(space_id,created_by,name,opening_balance,opening_balance_on,kind,parent_id)
    values (s,u1,'Vacanze',50,p + 10,'risparmio',prova);
  insert into public.category_budgets(space_id,created_by,category,amount,starts_on,description,card_id)
    values (s,u1,'Ristoranti',120,m,'',prova);
  insert into public.notes(space_id,owner_id,title,body) values
    (s,u1,'Spesa',E'Da prendere\n\n- [ ] latte\n- [ ] pane\n- [ ] pane\n- [x] caffè\n\nFine.'),
    (s,u1,'Con codice',E'```\n- [ ] x\n```\n\n- [ ] vera dopo il codice');

  -- Spazio condiviso: di «due», «uno» è membro e non può modificare la nota di «due».
  insert into public.spaces(name,owner_id,is_personal) values ('Casa di prova',u2,false) returning id into casa;
  insert into public.space_members(space_id,user_id) values (casa,u1),(casa,u2) on conflict do nothing;
  insert into public.cards(space_id,created_by,name,opening_balance,opening_balance_on,is_primary,kind)
    values (casa,u2,'Comune',300,p,true,'pagamento');
  insert into public.notes(space_id,owner_id,title,body) values
    (casa,u2,'Nota di due',E'- [ ] prima\n- [x] seconda'), (casa,u1,'Nota di uno',E'- [ ] alfa\n- [ ] beta');
end $$;
commit;
