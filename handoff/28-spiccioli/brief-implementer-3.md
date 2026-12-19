# Brief 3 — correzioni al database degli spiccioli (unità 28)

PROGETTO: come brief-implementer-2.md (leggilo per il contesto). File da toccare, solo questi: `supabase/migrations/20261219500000_spiccioli.sql`, `docs/sql/2026-12-19_spiccioli_in_produzione-supabase.sql` (resta la copia identica dalla terza riga), `handoff/28-spiccioli/verifica-spiccioli.sql`. Nessun comando su database o docker, nessuna build.

## 1. Togli il vincolo morto (backend-expert BE2)
Nella migration togli il check `cards_spiccioli_diversa` (righe ~62-65): al suo posto `alter table public.cards drop constraint if exists cards_spiccioli_diversa;` (così un database dove è già stato applicato si corregge), con un commento di una riga: la carta non può puntare a se stessa perché il trigger chiede una figlia, e una carta non è madre di sé (`cards_madre_diversa`). In `check_card_roundup` togli `and s.kind <> 'pagamento'` e scrivi nel commento della funzione perché basta `s.parent_id = new.id` (una riga con madre non è mai di pagamento: `cards_sezione_con_madre`). `cards_spiccioli_solo_pagamento` resta.
Nella verifica togli la voce di catalogo di `cards_spiccioli_diversa` e aggiungine una che controlli che **non** esista più.

## 2. La prova 08 deve esercitare la guardia del trigger (bug-hunter BH1)
Oggi la 08 (righe ~125-141) fa `update … set name = …`, che non fa scattare il trigger. Aggiungi dopo la 08:
- **08b accettato**: con c1.roundup_to_id = s2 e s2 archiviata (lo stato lasciato dalla 08), `update public.cards set name = 'Carta uno di nuovo', roundup_to_id = '<s2>' where id = '<c1>'` passa e il valore resta s2 (è ciò che fa l'app: AggiornaAsync riscrive sempre la colonna).
- **35 accettato, ruolo authenticated** (utente a1): la stessa scrittura «stesso valore stantio» con un altro nome passa. Se lo stato di c1 a quel punto non è più quello, preparalo come postgres prima del blocco, dicendolo nel commento.

## 3. Il vincolo rimasto, provato nel comportamento (bug-hunter BH2)
Prova **12 rifiutato**: dentro un blocco, `alter table public.cards disable trigger cards_spiccioli_validi;` poi `update public.cards set roundup_to_id = '<s2 o un'altra sezione figlia>' where id = '<s1>'` (una sezione con roundup_to_id) → atteso il nome `cards_spiccioli_solo_pagamento` nel messaggio; in tutti i rami (successo ed eccezione) `alter table … enable trigger cards_spiccioli_validi;` prima di scrivere l'esito. Aggiungi al catalogo una voce che controlli che il trigger sia abilitato (`pg_trigger.tgenabled = 'O'`) alla fine.
La prova 06 resta, ma accetta solo il messaggio del trigger (`La sezione degli spiccioli%`).

## Verifica
Rileggi i tre file; `diff <(tail -n +3 docs/sql/2026-12-19_spiccioli_in_produzione-supabase.sql) supabase/migrations/20261219500000_spiccioli.sql` vuoto; la verifica resta solo ASCII.
