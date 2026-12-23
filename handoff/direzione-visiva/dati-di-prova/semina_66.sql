-- Solo Supabase locale: spazi della prova 66 per Anna e Bruno (prova65-a, prova65-b). Rilanciabile: ricrea da zero i suoi spazi.
begin;
alter table public.cards disable trigger cards_before_update;
alter table public.cards disable trigger cards_valore_e_allineamento;
do $$
declare
  u record; n text; s uuid; conto uuid; altro uuid; m date := date_trunc('month', current_date)::date; inizio date;
begin
  for u in select id from auth.users where email in ('prova65-a@example.com', 'prova65-b@example.com') loop
    delete from public.spaces where owner_id = u.id
      and name in ('Aiuto 1', 'Aiuto 2', 'Aiuto un conto', 'Aiuto senza conti', 'Aiuto fermo');
    foreach n in array array['Aiuto 1', 'Aiuto 2', 'Aiuto un conto', 'Aiuto senza conti', 'Aiuto fermo'] loop
      insert into public.spaces(name,owner_id,is_personal) values (n,u.id,false) returning id into s;
      insert into public.space_members(space_id,user_id) values (s,u.id) on conflict do nothing;
      continue when n = 'Aiuto senza conti';
      inizio := case when n = 'Aiuto fermo' then current_date - 45 else m end;
      conto := gen_random_uuid();
      insert into public.cards(id,space_id,created_by,name,opening_balance,opening_balance_on,is_primary,kind)
        values (conto,s,u.id,'Conto',1000,inizio,true,'pagamento');
      if n <> 'Aiuto un conto' then
        altro := gen_random_uuid();
        insert into public.cards(id,space_id,created_by,name,opening_balance,opening_balance_on,kind)
          values (altro,s,u.id,'Secondo conto',300,inizio,'pagamento');
        if n = 'Aiuto fermo' then
          insert into public.cards(space_id,created_by,name,opening_balance,opening_balance_on,kind)
            values (s,u.id,'Contanti',50,inizio,'pagamento');
        end if;
      end if;
      insert into public.expenses(space_id,paid_by,amount,description,category,spent_on,card_id,kind) values
        (s,u.id,60,'Supermercato','Spesa',m + 2,conto,'expense'),
        (s,u.id,40,'Cena fuori','Ristoranti',m + 4,conto,'expense');
      insert into public.category_budgets(space_id,created_by,category,amount,starts_on) values (s,u.id,'Spesa',300,m);
    end loop;
  end loop;
  update public.cards c set aligned_at = now() - interval '45 days', created_at = now() - interval '45 days'
    from public.spaces sp where sp.id = c.space_id and sp.name = 'Aiuto fermo';
end $$;
alter table public.cards enable trigger cards_before_update;
alter table public.cards enable trigger cards_valore_e_allineamento;
commit;
select au.email, s.name, c.name, c.opening_balance, c.opening_balance_on, c.aligned_at::date
  from public.spaces s join auth.users au on au.id = s.owner_id left join public.cards c on c.space_id = s.id where s.name like 'Aiuto%' order by 1,2,3;
