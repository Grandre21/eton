# Brief 3 — SQL: card_id su category_budgets

PROGETTO: nessuno (il repository non ha un CLAUDE.md di progetto)
RADICE: G:\Sviluppo\Eton\.unita\32-budget-con-carta
FILE DA CREARE (solo questi):
- `supabase/migrations/20261221200000_budget_con_carta.sql`
- `docs/sql/2026-12-21_budget-con-carta_in_produzione-supabase.sql`
- `handoff/32-budget-con-carta/verifica-budget-con-carta.sql`
NON TOCCARE: ogni migration esistente, C#, Razor. Non lanciare niente contro un database, non avviare Docker.

MODELLO: `supabase/migrations/20261219200000_carta_ricorrenti.sql` (colonna, FK ricreata, indice, trigger, grant, blocco di verifica) e
`supabase/migrations/20261221100000_elimina_carte.sql` (intestazione, prerequisiti). Idempotente, rieseguibile, additiva, nessuna riga di dati riscritta.

1. Migration:
   - intestazione: cosa fa, da cosa dipende, ordine di lancio (dopo 2026-12-21_elimina-carte, e PRIMA di pubblicare l'app nuova, che scrive `card_id`; il client
     già pubblicato non lo nomina).
   - prerequisiti in un `do $$` con messaggi in chiaro: `category_budgets.description` (script 2026-11-20 budget periodo), `cards.kind` (sezioni delle carte),
     `cards.deleted_at` (elimina carte; solo per l'ordine di lancio), funzione `public.check_expense_card()` (`to_regprocedure`).
   - `alter table public.category_budgets add column if not exists card_id uuid;` e FK `category_budgets_card_id_fkey` → `public.cards (id) on delete set null`,
     con drop-if-exists e add.
   - indice parziale `category_budgets_card_idx on (card_id) where card_id is not null`.
   - trigger `category_budgets_carta_valida before insert or update of card_id ... execute function public.check_expense_card()`: la stessa regola di una spesa
     (stesso spazio, non archiviata, senza fondo, di pagamento), senza una funzione nuova. La funzione legge solo new.card_id, old.card_id, new.space_id e tg_op,
     che la tabella ha. Scatta solo quando il collegamento nasce o cambia: un budget la cui carta è stata poi archiviata si salva ancora.
   - `grant insert (card_id)` e `grant update (card_id)` a `authenticated`. Nessun altro grant.
   - commento: `delete_card` che nasconde una carta (perché ha movimenti) lascia il collegamento, e l'app la mostra come non più disponibile; quando la cancella, la FK
     lo mette a null.
   - verifica finale in `do $$`, come il modello: nessuna funzione di public eseguibile da anon (stessa eccezione dell'assistente), anon senza privilegi su
     `category_budgets.card_id`, `check_expense_card()` non eseguibile da authenticated, authenticated con INSERT e UPDATE su `card_id`.
2. Copia di produzione: due righe di testa nella forma di `docs/sql/2026-12-21_elimina-carte_in_produzione-supabase.sql:1-2` («da lanciare dopo 2026-12-21_elimina-carte
   e PRIMA di pubblicare l'app nuova»), poi la migration identica byte per byte. Verificalo con `diff` e riporta l'uscita.
3. Verifica, nella forma di `handoff/31-carte-archiviate/verifica-elimina-carte.sql` (transazione con rollback, tabella `esiti`, ruolo `authenticated` coi claims,
   niente accenti, id finti con `0032` nel quarto gruppo, comandi in testa con la migration da lanciare **due volte**). Un rifiuto è «ok» solo col messaggio atteso.
   Da a1, membro di b1 e non di b3:
   01 insert di un budget senza carta: ok, card_id null · 02 insert con una carta di b1 · 03 update che mette, cambia e toglie la carta · 04 rifiutato: insert con la carta
   di b3 · 05 rifiutato: update verso la carta di b3 · 06 rifiutati: carta archiviata, carta-fondo, sezione · 07 carta archiviata dopo il collegamento: l'importo si salva
   ancora, anche ripetendo lo stesso card_id nel SET, e il collegamento resta · 08 delete_card su una carta archiviata senza movimenti: budget ancora lì, card_id null ·
   09 delete_card su una carta con una spesa: nascosta, il budget resta con la carta e l'importo si salva · 10 a2, membro di b1 ma non autore né proprietario: update di
   card_id su un budget di a1 tocca zero righe · 11 privilegi (anon nessuno su card_id; authenticated insert e update).
   Rispetta i vincoli di category_budgets (`20261024000000_budget.sql`, `20261120000000_budget_periodo.sql`): starts_on primo del mese, una categoria per budget aperto.
   Come postgres prova anche 12: insert con una carta di un altro spazio rifiutato (il trigger non dipende dalla RLS).

BUDGET DI COMPLESSITÀ: nessuna funzione nuova nella migration.
