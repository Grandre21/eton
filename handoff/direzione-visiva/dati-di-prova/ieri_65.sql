-- Solo Supabase locale: fa risultare creato ieri il conto degli spazi «Vuoto 6» di Anna e Bruno (passo 65.12).
update public.cards c set opening_balance_on = current_date - 1
from public.spaces s join auth.users u on u.id = s.owner_id
where c.space_id = s.id and s.name = 'Vuoto 6' and u.email in ('prova65-a@example.com', 'prova65-b@example.com')
returning s.name, c.name, c.opening_balance, c.opening_balance_on;
