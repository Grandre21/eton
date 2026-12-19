# Brief B — spiccioli, database (unità 28)

PROGETTO: G:\Sviluppo\Eton\CLAUDE.md (se esiste) · convenzioni SQL: quelle delle migration del 2026-12-19 (intestazione che spiega cosa e perché, prerequisiti, sezioni `-- ---------- … ----------`, blocco di verifica finale). Messaggi d'errore in italiano, per l'utente.

## Obiettivo
Una colonna nuova su `public.cards`: `roundup_to_id uuid null` = la sezione della carta in cui mettere gli spiccioli (null = nessuna). Il database garantisce che sia una sezione attiva **figlia della carta stessa e dello stesso spazio**.

## File da creare (solo questi)
1. `supabase/migrations/20261219500000_spiccioli.sql` — sul modello di `supabase/migrations/20261219200000_carta_ricorrenti.sql` (intestazione 1-22, prerequisiti 24-43, verifica 119-155) e di `supabase/migrations/20261219000000_sezioni_carte.sql` (colonna + FK ricreata 23-28, check 35-56, trigger non SECURITY DEFINER 76-132, grant 171-172).
   - Intestazione: cosa fa (gli spiccioli: arrotondamento all'euro di una spesa con la carta, la differenza va con un trasferimento in una sezione della carta; la colonna dice quale), idempotente e rieseguibile, additiva, nessuna riga di dati scritta; dipende da `20261219000000_sezioni_carte.sql` (kind, parent_id) e da `20261217000000_revoca_anon.sql`; va eseguito dopo `2026-12-19_passaggi-due-settimane`; ordine di pubblicazione: l'app nuova legge e scrive `roundup_to_id`, quindi lo script va lanciato PRIMA di pubblicarla; il client già pubblicato non la nomina (la select `*` la riceve e la ignora).
   - Prerequisiti (blocco `do $$`): `cards.kind` esiste (messaggio come riga 36 di carta_ricorrenti) e `card_transfer_rules.interval_weeks` esiste (altrimenti `'Manca lo script dei passaggi ogni due settimane (2026-12-19_passaggi-due-settimane): lancialo prima di questo.'`).
   - Colonna: `alter table public.cards add column if not exists roundup_to_id uuid null;` poi FK ricreata `cards_roundup_to_id_fkey` → `public.cards (id) on delete set null`.
   - Check `cards_spiccioli_solo_pagamento`: `roundup_to_id is null or kind = 'pagamento'` (drop if exists + add). Check `cards_spiccioli_diversa`: `roundup_to_id is distinct from id`.
   - Indice parziale `cards_roundup_idx on public.cards (roundup_to_id) where roundup_to_id is not null` (serve al controllo della FK).
   - Funzione `public.check_card_roundup()` returns trigger, plpgsql, `set search_path = public`, **non** SECURITY DEFINER (come `check_card_section`): se `new.roundup_to_id is not null and (tg_op = 'INSERT' or new.roundup_to_id is distinct from old.roundup_to_id)` → `perform 1 from public.cards s where s.id = new.roundup_to_id and s.parent_id = new.id and s.space_id = new.space_id and s.kind <> 'pagamento' and not s.archived;` se `not found` → `raise exception 'La sezione degli spiccioli non c''è più, è archiviata o non è una sezione di questa carta: scegline un''altra.' using errcode = '23503';`. Commento: il controllo vale quando il collegamento nasce o cambia; una sezione poi archiviata o spostata lascia il valore com'è (il client la tratta come «nessuna», e il trasferimento la rifiuta comunque da check_card_transfer se archiviata). `revoke all on function public.check_card_roundup() from public, anon, authenticated;`
   - Trigger `cards_spiccioli_validi` `before insert or update of roundup_to_id on public.cards for each row execute function public.check_card_roundup();` (drop if exists prima).
   - Grant: `grant update (roundup_to_id) on public.cards to authenticated;` — **niente** grant di insert: il client non la manda in creazione.
   - Verifica finale come righe 119-155 di carta_ricorrenti: nessuna funzione di public eseguibile da anon (con l'eccezione `assistant_add_expense` via `to_regprocedure`), anon senza privilegi su `cards.roundup_to_id` (`has_column_privilege('anon','public.cards','roundup_to_id','SELECT,INSERT,UPDATE')`), `check_card_roundup()` non eseguibile da authenticated.
2. `docs/sql/2026-12-19_spiccioli_in_produzione-supabase.sql` — copia identica della migration con due righe in testa, come `storico/docs/sql/2026-12-19_passaggi-due-settimane_in_produzione-supabase.sql` righe 1-2:
   `-- database: produzione (Supabase), da incollare nel SQL Editor di Supabase; da lanciare dopo 2026-12-19_passaggi-due-settimane e PRIMA di pubblicare l'app nuova`
   `-- copia di supabase/migrations/20261219500000_spiccioli.sql del 2026-12-19`
   Il resto byte per byte uguale alla migration (verificabile con `diff <(tail -n +3 docs/sql/…) supabase/migrations/…`).
3. `handoff/28-spiccioli/verifica-spiccioli.sql` — sul modello di `handoff/25-carta-sulle-ricorrenti/verifica-carta-ricorrenti.sql` (tutto il file: intestazione senza accenti, transazione con rollback, tabella temporanea `esiti`, un blocco `do $$` per prova, prove col ruolo authenticated con `set local role` e `request.jwt.claims`, catalogo in fondo, `select controllo, esito from esiti order by 1;`). Uuid col segmento `0028`. Dati: utente a1 membro di b1, utente a2 con b3; spazio b2 del primo utente senza membership aggiuntiva (come nel modello). Carte: c1 pagamento in b1 con sezioni s1 (risparmio) e s2 (investimento); c2 pagamento in b1 con sezione s3; s4 sezione archiviata di c1; c7 pagamento in b2 con sezione s7; c8 in b3.
   Prove (ognuna «ok» solo col messaggio o vincolo atteso):
   - 01 accettato: update c1.roundup_to_id = s1, e il valore resta scritto.
   - 02 rifiutato: c1 → s3 (sezione di un'altra carta), messaggio `La sezione degli spiccioli%`.
   - 03 rifiutato: c1 → s4 (sezione archiviata), stesso messaggio.
   - 04 rifiutato: c1 → s7 (sezione di una carta di un altro spazio), stesso messaggio.
   - 05 rifiutato: c1 → c2 (una carta di pagamento, non una sezione), stesso messaggio.
   - 06 rifiutato: una sezione con roundup_to_id (s1 → s2), messaggio del trigger o vincolo `cards_spiccioli_solo_pagamento` (accetta l'uno o l'altro, scrivendo quale nel commento).
   - 07 accettato: c1 → null (togliere l'impostazione).
   - 08 accettato: con c1 → s2 impostato, archiviare s2 riesce (il collegamento non blocca l'archiviazione) e un update del solo nome di c1 dopo passa.
   - 09 accettato: insert di un trasferimento c1 → s1 importo 0.90 nota 'Spiccioli' (le regole dei trasferimenti di oggi).
   - 10 rifiutato: trasferimento c1 → s4 (archiviata), messaggio `La carta di arrivo%`.
   - 11 cancellare la sezione collegata (come postgres) lascia roundup_to_id null (on delete set null).
   - 30-34 col ruolo authenticated come utente a1: 30 accettato c1 → s1; 31 rifiutato sezione di un'altra carta; 32 rifiutato sezione archiviata; 33 rifiutato carta di uno spazio non suo (update di c8: zero righe toccate per la RLS, quindi «ok» se il valore di c8 resta null — spiegalo nel commento); 34 rifiutato insert di una carta nuova con roundup_to_id (manca il grant di insert: messaggio `permission denied%`).
   - Catalogo: FK con `confdeltype = 'n'` verso cards; i due check convalidati; indice parziale; trigger before insert e update of roundup_to_id con `check_card_roundup`; funzione non eseguibile da anon né authenticated; authenticated ha UPDATE e non INSERT su roundup_to_id; anon nessun privilegio sulla colonna.
   Intestazione con i due comandi esatti:
   `docker exec -i supabase_db_Eton psql -U postgres -d postgres -v ON_ERROR_STOP=1 -f - < supabase/migrations/20261219500000_spiccioli.sql`
   `docker exec -i supabase_db_Eton psql -U postgres -d postgres -v ON_ERROR_STOP=1 -f - < handoff/28-spiccioli/verifica-spiccioli.sql`

## Cosa NON fare
Non lanciare nulla sul database (né locale né altro): le prove le lancia la sessione. Non toccare migration esistenti, `docs/sql/2026-12-14_chiave-assistente…`, `handoff/PIANO.md`, `handoff/CODA.md`, nessun file C#. Docker: nessun comando.

## Budget di complessità
Un solo trigger e una sola funzione nuovi; nessuna modifica a funzioni esistenti (`check_card_section`, `check_card_transfer`, `check_expense_card` restano come sono).

verifica: rileggi i tre file; il `diff` fra la copia di produzione (dalla terza riga) e la migration deve essere vuoto.
