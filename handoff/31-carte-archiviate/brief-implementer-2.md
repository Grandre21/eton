# Brief 2 — SQL: eliminare una carta archiviata

PROGETTO: nessuno (il repository non ha un CLAUDE.md di progetto)
RADICE: G:\Sviluppo\Eton\.unita\31-carte-archiviate

FILE DA CREARE (tutti e soli):
- A. `supabase/migrations/20261221100000_elimina_carte.sql`
- B. `docs/sql/2026-12-21_elimina-carte_in_produzione-supabase.sql`
- C. `handoff/31-carte-archiviate/verifica-elimina-carte.sql`

NON TOCCARE: le migration esistenti, qualunque altro file. Non lanciare SQL su nessun database (Docker è spento, non
accenderlo).

PATTERN DA RISPECCHIARE, da leggere prima:
- struttura, tono dei commenti, prerequisiti, privilegi e verifica finale: `supabase/migrations/20261219600000_investimenti_valore.sql` (tutto);
- funzione chiamata dal client: `rename_expense_category` in `supabase/migrations/20261215000000_categorie_personali.sql:128-180`
  (`security definer`, `set search_path = public`, controllo di `auth.uid()`, stesso messaggio se la riga non esiste o non spetta);
- le tabelle: `20261218000000_carte.sql`, `20261219000000_sezioni_carte.sql`, `20261219100000_passaggi_ricorrenti.sql`,
  `20261219200000_carta_ricorrenti.sql`, `20261216100000_fondi.sql`;
- intestazione della copia di produzione: le prime due righe di
  `storico/docs/sql/2026-12-19_investimenti-valore_in_produzione-supabase.sql`;
- script di verifica: `handoff/29-investimenti-e-allineamento/verifica-investimenti.sql` (tutto).

## A. La migration

Intestazione (cosa fa, idempotente, da cosa dipende, ordine di pubblicazione: PRIMA dell'app nuova, che chiama la funzione).
Prerequisiti con `raise exception` parlante: `cards.market_value` c'è (script investimenti-valore) e `card_transfer_rules` c'è.

1. `alter table public.cards add column if not exists deleted_at timestamptz null;`
2. Vincolo `cards_eliminata_archiviata` (drop if exists + add): `check (deleted_at is null or archived)`. Commento: una
   carta eliminata resta archiviata per sempre, e tutti i controlli già esistenti (spese, trasferimenti, passaggi, sezioni,
   occorrenze delle ricorrenti) rifiutano una carta archiviata; quindi non servono controlli nuovi, e non si riattiva.
3. Funzione `public.delete_card(p_card uuid) returns text`, `plpgsql security definer set search_path = public`:
   - `auth.uid()` null → `raise exception 'non autenticato'`;
   - legge la carta `where id = p_card and is_space_member(space_id) and deleted_at is null for update`; se non c'è,
     errore unico (non dice se esiste) con `errcode = '23503'`;
   - se non `archived` → errore «prima archivia la carta», `errcode = '23503'`;
   - blocca le sezioni (`perform 1 from cards where parent_id = p_card for update`), poi raccoglie in `uuid[]` la famiglia:
     la carta e le sue sezioni;
   - stacca le ricorrenti: `update recurring_expenses set card_id = null where card_id = any(famiglia)` (la stessa cosa che
     fa la FK quando la carta si cancella davvero: le spese nascevano già senza carta);
   - se la carta ha `fund_id`: `update recurring_expenses set is_fund = false where id = <fund_id> and is_fund`. Commento:
     altrimenti il fondo, rimasto senza carta, ricomparirebbe da solo in Home e in «Carte e budget»; la ricorrente e le
     spese già collegate restano, è lo stesso effetto di spegnere il fondo dalla sua pagina;
   - se una carta della famiglia ha almeno una spesa (`expenses.card_id`), un trasferimento (da o verso) o una regola
     (`card_transfer_rules`, da o verso) → `update cards set deleted_at = coalesce(deleted_at, now()), fund_id = null where
     id = any(famiglia)`, ritorna `'nascosta'`;
   - altrimenti `delete from cards where id = p_card` (le sezioni vanno con la madre per la FK), ritorna `'cancellata'`.
   Commenti da scrivere: perché definer (nessun client ha delete su cards né update su deleted_at); perché tutta la famiglia
   insieme; perché nascondere (la cascata dei trasferimenti cambierebbe il saldo della carta dall'altra parte); la gara
   con un movimento in corso (la FK di chi inserisce tiene un lock sulla riga della carta che il `for update` aspetta, e i
   conteggi si leggono dopo).
4. `revoke all on function public.delete_card(uuid) from public, anon, authenticated;` e
   `grant execute on function public.delete_card(uuid) to authenticated;` (dal 17 dicembre le funzioni non nascono eseguibili).
   Nessun grant su `deleted_at`: il client la legge con la select di tabella, non la scrive.
5. Verifica finale `do $$`: il blocco «funzioni eseguibili da anon» copiato identico; anon senza privilegi su
   `cards.deleted_at`; `authenticated` esegue `delete_card(uuid)`; `authenticated` non ha INSERT/UPDATE su `deleted_at` né
   DELETE su `public.cards`.

Una seconda esecuzione deve riuscire e non cambiare nulla.

## B. La copia di produzione

Due righe di testa come nel modello (`-- database: produzione (Supabase), da incollare nel SQL Editor di Supabase; da lanciare
dopo 2026-12-19_investimenti-valore e PRIMA di pubblicare l'app nuova`, poi `-- copia di supabase/migrations/… del 2026-12-21`),
poi il testo di A identico, byte per byte (copia il file con `cp`/`cat`, non riscriverlo).

## C. La verifica

Stessa forma del modello: senza accenti, transazione con `rollback`, tabella temporanea `esiti`, una riga «controllo | esito»
per prova, un rifiuto è ok solo col messaggio o il vincolo atteso, comandi di lancio in testa, uuid col segmento `0031`.
`now()` è costante nella transazione. Due utenti, due spazi; il primo utente è membro solo del primo. Le chiamate a
`delete_card` girano col ruolo `authenticated` e `request.jwt.claims` del primo utente, come nelle prove 20-25 del modello.
Le carte si creano attive, si popolano, poi si archiviano (i trigger rifiutano movimenti su carte archiviate).

Prove:
- 01 carta archiviata senza movimenti → `'cancellata'`, riga sparita
- 02 carta archiviata con una spesa → `'nascosta'`, `deleted_at` valorizzata, la spesa resta con il suo `card_id`
- 03 carta archiviata con un trasferimento da un'altra carta → `'nascosta'`; il saldo dell'altra (saldo iniziale + entrate
  − uscite − spese, calcolato in SQL prima e dopo) non cambia, e il trasferimento c'è ancora
- 04 carta archiviata con la sola regola di passaggio → `'nascosta'`
- 05 madre archiviata senza movimenti con sezione vuota archiviata → `'cancellata'`, sparite tutte e due
- 06 madre archiviata senza movimenti propri con una sezione che ha un trasferimento da fuori → `'nascosta'`, `deleted_at` su tutte e due
- 07 sezione archiviata con movimenti sotto una madre attiva → `'nascosta'`, la madre resta attiva col suo saldo
- 08 carta-fondo archiviata senza movimenti propri → `'cancellata'`, la ricorrente c'è ancora con `is_fund` false
- 09 ricorrente che usciva dalla carta nascosta → `card_id` null
- 10 rifiutato: carta attiva (messaggio dell'archiviazione), la carta resta
- 11 rifiutato: carta di un altro spazio (messaggio unico), la carta resta
- 12 rifiutato: carta già nascosta, chiamata una seconda volta
- 13 rifiutato: senza utente (claims vuoti) → «non autenticato»
- 14 rifiutato: spesa nuova sulla carta nascosta, col ruolo authenticated
- 15 rifiutato: trasferimento verso e da la carta nascosta, col ruolo authenticated (due righe)
- 16 rifiutato: regola di passaggio verso la carta nascosta, col ruolo authenticated
- 17 rifiutato: riattivare la carta nascosta (`archived = false`) col ruolo authenticated → vincolo `cards_eliminata_archiviata`
- 18 rifiutato: `update cards set deleted_at` e `delete from cards` col ruolo authenticated → `permission denied` (due righe)
- 30 privilegi: anon non esegue `delete_card`, authenticated sì; anon senza privilegi su `deleted_at`

BUDGET DI COMPLESSITÀ: una sola funzione nuova, nessun trigger, nessuna policy.

VERIFICA: `cmp` fra A e B tolte le due righe di testa di B (`tail -n +3`). Rileggi i nomi di colonne e vincoli contro le
migration citate. Nel ritorno scrivi che l'SQL non è stato eseguito.
