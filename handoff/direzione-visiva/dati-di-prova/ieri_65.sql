-- Solo Supabase locale: fa risultare creato ieri il conto degli spazi «Vuoto 6» di Anna e Bruno (passo 65.12).
-- Il trigger cards_before_update rimette la data di partenza com'era: si spegne solo dentro questa transazione.
begin;
alter table public.cards disable trigger cards_before_update;
update public.cards c set opening_balance_on = current_date - 1
from public.spaces s join auth.users u on u.id = s.owner_id
where c.space_id = s.id and s.name = 'Vuoto 6' and u.email in ('prova65-a@example.com', 'prova65-b@example.com');
alter table public.cards enable trigger cards_before_update;
commit;
select s.name, c.name, c.opening_balance, c.opening_balance_on from public.cards c join public.spaces s on s.id = c.space_id
  join auth.users u on u.id = s.owner_id where s.name = 'Vuoto 6' and u.email like 'prova65-%';
