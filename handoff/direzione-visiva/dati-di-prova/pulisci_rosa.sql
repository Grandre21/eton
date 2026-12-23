-- Solo Supabase locale: svuota lo spazio personale di giro-rosa (utente finto), prima di semina_rosa.sql.
begin;
do $$
declare u uuid; s uuid;
begin
  select id into strict u from auth.users where email = 'giro-rosa@example.com';
  delete from public.spaces where owner_id = u and not is_personal;
  select id into strict s from public.spaces where owner_id = u and is_personal;
  delete from public.expenses where space_id = s;
  delete from public.category_budgets where space_id = s;
  delete from public.card_transfers where space_id = s;
  delete from public.card_transfer_rules where space_id = s;
  update public.cards set roundup_to_id = null where space_id = s;
  delete from public.cards where space_id = s and parent_id is not null;
  delete from public.cards where space_id = s;
  delete from public.recurring_expenses where space_id = s;
  delete from public.notes where space_id = s;
  delete from public.collections where space_id = s;
end $$;
commit;
