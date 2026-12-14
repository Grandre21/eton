# Brief 4 — correzioni al database dopo la review del brief 1

PROGETTO: nessun CLAUDE.md di progetto; README.md e le migration in supabase/migrations/.
WORKTREE: G:\Sviluppo\Eton\.unita\12-categorie-personali
Contesto: leggi `handoff/12-categorie-personali/brief-implementer-1.md` (il brief originale) e i tre file che ne sono nati. In parallelo un altro implementer lavora su pagine `.razor`: tu tocchi solo i tre file SQL qui sotto, e **non lanci build né test .NET**.

## File da toccare (solo questi)
- `supabase/migrations/20261215000000_categorie_personali.sql`
- `supabase/verifica-categorie-personali.sql`
- `docs/sql/2026-12-14_categorie-personali_in_produzione-supabase.sql` — resta la copia identica della migration dentro `begin;`/`commit;`: alla fine rigenerala dalla migration e conferma con `diff` che il corpo coincide.

## Correzioni
1. **Un ex membro non deve poter rinominare né togliere** (review: un autore rimosso dallo spazio passava il controllo `created_by = auth.uid()`). Nella select di `rename_expense_category` (oggi righe 136-140) e nella policy `expense_categories_delete` (oggi righe 84-85) la condizione diventa `public.is_space_member(space_id) and (created_by = auth.uid() or public.is_space_owner(space_id))` — forma identica a `supabase/migrations/20261207000000_inviti_sicuri.sql:233-235` (`category_budgets_delete`). Il messaggio d'errore della rinomina non cambia.
2. **Il nome di una categoria personale non può essere quello di una fissa** (review: un membro poteva creare via API una categoria «Ristoranti» e rinominarla, cambiando la categoria delle spese altrui). Nuovo vincolo con nome, aggiunto in modo rieseguibile come in `supabase/migrations/20261207010000_limiti_campi.sql:22-24` (`alter table ... drop constraint if exists ...; alter table ... add constraint ...`), dopo la `create table`:
   `expense_categories_name_non_fissa` check `(lower(name) not in (<le 14 categorie fisse in minuscolo>))`. Le fisse sono quelle di `Services/CategorieSpesa.cs` (`Elenco` ed `Entrate`, senza ripetere «altro»): spesa, casa, trasporti, ristoranti, salute, svago, abbigliamento, istruzione, regali, altro, stipendio, rimborso, regalo, vendita. Leggi tu il file C# e copia la lista da lì. Commento di due righe: la lista duplica `CategorieSpesa.Elenco` ed `Entrate`, e un test (`Eton.Tests`, aggiunto in un brief successivo) controlla che le due restino uguali; il vincolo vale anche per la rinomina, perché passa dall'update della tabella.
3. **Un indice di troppo**: togli `expense_categories_space_idx` (righe 34-36): l'indice unico `expense_categories_nome_uq (space_id, lower(name))`, non parziale, ha già `space_id` in testa e serve la lettura per spazio e il conteggio del tetto. Aggiorna il commento dell'indice unico in una riga che lo dica. Sul database locale, dove l'indice esiste già, toglilo a mano una volta: `docker exec -i supabase_db_Eton psql -U postgres -d postgres -c "drop index if exists public.expense_categories_space_idx;"`.

## Verifica
Aggiungi allo script di verifica, nelle sezioni giuste e con l'atteso in `\echo`:
- un membro rimosso dallo spazio (togli Bruno da `space_members` come proprietario, oppure aggiungi un utente apposito e poi rimuovilo) prova a rinominare la propria categoria → ERRORE col messaggio della rinomina; prova a cancellarla → 0 righe, nessun errore, la categoria resta;
- inserimento di «Ristoranti» e di «casa» → due ERRORI sul vincolo `expense_categories_name_non_fissa`;
- rinomina di una categoria personale in «Svago» → ERRORE sullo stesso vincolo, spese invariate.
Aggiorna in testa il numero di errori attesi e l'elenco delle sezioni. Poi, senza reset: migration lanciata due volte (`docker exec -i supabase_db_Eton psql -U postgres -d postgres -f - < <path assoluto>`), script di verifica lanciato due volte, `grep -c 'ERROR:'` uguale all'atteso entrambe le volte; script di produzione lanciato una volta sul locale (deve dare BEGIN … COMMIT senza ERROR).

## Budget di complessità
Nessun oggetto nuovo oltre al vincolo. Nessun cambiamento ad altre parti della migration.

## Riporto
`FATTO / DEVIAZIONI / VERIFICA / NOTE`; in VERIFICA il numero di ERROR atteso e ottenuto per i due lanci, l'esito delle sezioni nuove, l'esito del `diff` fra migration e script di produzione.

verifica: nessuna build né test .NET in questo brief (solo SQL); `dotnet build|test` in shell lo nega `hooks/build-via-synapse.ps1`.
