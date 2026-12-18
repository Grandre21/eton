# Brief 3 — correzioni dopo la review (migration + C#)

Worktree: `G:\Sviluppo\Eton\.unita\19-carte` (nei comandi Bash path assoluti; per Synapse `root=G:\Sviluppo\Eton\.unita\19-carte`).
PROGETTO: nessun CLAUDE.md di progetto; convenzioni nei file citati. Sei l'unico autore attivo: puoi compilare e testare.

## File (solo questi)
`supabase/migrations/20261218000000_carte.sql`, `handoff/19-carte/verifica-carte.sql`, `Services/CalcoliCarte.cs`,
`Services/CarteRepository.cs`, `Eton.Tests/CalcoliCarteTests.cs` (solo aggiunte, è un file nuovo di questa unità).
NON TOCCARE: `Pages/`, `Shared/`, `Services/ExpenseRepository.cs`, `Services/LimitiCampi.cs`, `Services/CalcoliFondo.cs`,
le altre migration, i test esistenti prima di questa unità. Nessun database, nessun pacchetto.

## TEST NUOVO: Il_fondo_con_spese_prima_della_prima_ricarica_ha_saldo_negativo
Prima di toccare la produzione aggiungi in `Eton.Tests/CalcoliCarteTests.cs` questo `[Fact]`: un fondo senza riga in
`cards` la cui prima ricarica cade dopo `oggi` (quindi `CalcoliFondo.Stato` restituisce null), con una spesa
`FundId = fondo.Id` di 12 prima di `oggi`: la voce dell'elenco ha `Saldo == -12`. Lancialo con `mcp__synapse__test`
`filter=FullyQualifiedName~Il_fondo_con_spese_prima_della_prima_ricarica` sul codice di adesso: deve fallire (oggi il
saldo è 0). Nel VERIFICA: `test rosso  Il_fondo_con_spese_prima_della_prima_ricarica_ha_saldo_negativo: <riga di fallimento ricopiata>`.

## Correzioni nella migration `supabase/migrations/20261218000000_carte.sql`
1. **`handle_card_update`** (righe ~52-74): togli i due reset `new.created_by := old.created_by;` e
   `new.fund_id := old.fund_id;`. Motivo, in un commento di due righe: le due FK sono `on delete set null` e
   l'azione referenziale passa da questo trigger; rimetterle a `old` annullerebbe il set null lasciando un riferimento
   pendente. Le protegge già il grant di colonna (update solo su name, is_primary, archived). Gli altri reset restano.
2. **Principale in un passo solo**, nello stesso `handle_card_update`, dopo il blocco `if new.archived`:
   ```sql
   if new.is_primary and not old.is_primary then
       update public.cards set is_primary = false
        where space_id = new.space_id and is_primary and id <> new.id;
   end if;
   ```
   Commento: chi sceglie una carta come principale toglie la vecchia nello stesso UPDATE, prima che la riga nuova entri
   nell'indice `cards_principale_uq`; l'UPDATE interno gira coi privilegi e la RLS di chi scrive (membro, colonna
   is_primary concessa) e non ricorre (sulle altre righe `new.is_primary` è false). Va provato sul database locale:
   scrivilo nel commento come «da provare: verifica-carte.sql, sezione prove».
3. **`check_card_fund` solo in creazione**: il fondo di una carta si sceglie solo alla creazione (grant di update senza
   `fund_id`). Togli il ramo `tg_op = 'INSERT' or ... is distinct from old.fund_id` (resta `if new.fund_id is not null`)
   e il controllo «carta con spese già pagate» (irraggiungibile: all'INSERT nessuna spesa può puntare a una carta che
   non esiste ancora). Il trigger diventa `before insert on public.cards`. Aggiorna i commenti di conseguenza.
4. **Vincoli di lunghezza con nome**, come `supabase/migrations/20261207010000_limiti_campi.sql:11-50` (leggi le righe
   11-17 per il perché: `length(btrim(x)) between 1 and N` non limita gli spazi in coda):
   - `cards.name`: nella `create table` togli il check inline; dopo la tabella, con `drop constraint if exists` + `add constraint`:
     `cards_name_forma check (length(btrim(name)) >= 1)` e `cards_name_lunghezza check (length(name) <= 40)`.
   - `card_transfers.note`: togli il check inline; aggiungi `card_transfers_note_lunghezza check (note is null or length(note) <= 200)`.
   Un commento dice che i nomi `_lunghezza` sono quelli che il client tradurrà in `Services/LimitiCampi.cs` (lo farà
   l'unità 21, non questa).
   Attenzione al parser di `Eton.Tests/PrivilegiInsertTests.cs`: niente parole `grant`/`revoke` in questi statement.

## Correzioni in `handoff/19-carte/verifica-carte.sql`
5. Solo ASCII in tutto il file (niente accenti, «», trattini lunghi: «ne», «e», «-»), come `supabase/verifica-fondi.sql:19`;
   aggiungi in testa la riga `-- Senza accenti per attraversare il terminale Windows e psql nel container Linux.` e il comando
   d'esecuzione nella forma di `supabase/verifica-fondi.sql` (leggi le sue prime 25 righe e copiane la forma).
6. Il controllo «nessuna funzione di public eseguibile da anon oltre l'assistente» usa lo stesso predicato della
   guardia della migration: `p.oid <> 'public.assistant_add_expense(text,text,numeric,text,text,date)'::regprocedure`
   e l'esclusione delle funzioni di estensione (`pg_depend ... deptype = 'e'`), non `p.proname <> ...`.
7. Aggiorna i controlli dei vincoli con i nomi nuovi (punto 4) e quello sul trigger `cards_fondo_valido` (ora solo insert).
8. In fondo, una sezione `-- PROVE (dentro una transazione annullata)`: `begin;` ... `rollback;` che, come utente
   postgres, crea uno spazio di prova? NO: niente scritture di dati nemmeno annullate in questo file. Scrivi invece,
   come commento, i passi manuali per provare la principale in un passo solo dall'app locale (crea due carte, scegli
   la seconda come principale, controlla con una select che ce ne sia una sola). Solo commenti, nessuno statement.

## Correzioni nel C#
9. `Services/CarteRepository.cs` — `ScegliPrincipaleAsync(Guid spazioId, Guid? cartaId)`: con il punto 2 un solo UPDATE.
   - `cartaId` null: togli la principale dello spazio (`Where SpaceId`, `Filter("is_primary", Equals, "true")`,
     `Set IsPrimary false`), ritorna true.
   - altrimenti: un solo `Update` con `Where(c => c.Id == carta && c.SpaceId == spazioId)`,
     `Filter("archived", Equals, "false")`, `Set(c => c.IsPrimary, true)`; ritorna `risposta.Models.Count > 0`.
     Se la carta scelta non va bene niente è stato scritto, e la vecchia principale resta.
   Aggiorna il `<summary>`: la vecchia principale la toglie il trigger `handle_card_update` nello stesso UPDATE.
   Una sola variabile di pattern (non `scelta` e `nuova`).
10. `Services/CalcoliCarte.cs`:
   - **Un solo saldo**: saldo di ogni voce = `(carta?.OpeningBalance ?? 0) + MovimentiDi(carta, fondo, dati).Sum(m => m.Importo)`.
     Togli il ramo con `CalcoliFondo.Stato` e il parametro `oggi` di `Elenco`, che non serve più (le ricariche previste
     sono già tagliate a oggi da `ExpenseRepository.MovimentiDelFondoAsync`): firma
     `Elenco(Guid spazioId, DatiCarte dati, bool conArchiviate = false)`. Aggiorna i `<summary>`: il saldo di una carta-fondo
     è ricariche meno spese col fondo più i trasferimenti, la stessa somma di `CalcoliFondo.Stato(...).Rimasto` quando la
     prima ricarica è arrivata; prima della prima ricarica le spese già fatte lo portano sotto zero.
     Se `CalcoliFondo` non è più usato nel file, resta solo `Sceglibili`.
   - **`VoceCarta`** diventa `public sealed record VoceCarta(Card? Carta, RecurringExpense? Fondo, decimal Saldo)` con
     `Chiave => Carta?.Id ?? Fondo!.Id`, `Nome => Carta?.Name ?? Fondo!.Description`, `Principale => Carta?.IsPrimary ?? false`,
     `Archiviata => Carta?.Archived ?? false`. Aggiorna i due punti di costruzione.
11. `Eton.Tests/CalcoliCarteTests.cs`: aggiorna le chiamate a `Elenco` alla firma nuova (togli l'argomento `oggi`, se
    serve ancora per costruire i dati resta nel test) e le costruzioni di `VoceCarta` se ce ne sono. Le asserzioni
    esistenti di questa unità non cambiano valore atteso. Il fatto 8 (saldo == `Stato(...)!.Rimasto`) resta: vale
    ancora quando la prima ricarica è arrivata.

## Budget
Nessun tipo nuovo, nessun helper nuovo. La migration cresce di al più ~15 righe nette.

## Verifica
verifica: `mcp__synapse__diagnostics` sui file toccati, poi `mcp__synapse__build`/`test` (in un worktree con
`root=<worktree>`); `dotnet build|test` in shell lo nega `hooks/build-via-synapse.ps1`, e solo se il tool synapse
fallisce si rilancia con `SYNAPSE_DOWN=1` davanti (PowerShell: `$env:SYNAPSE_DOWN=1;`), detto nel resoconto.
Suite intera alla fine, riga di riepilogo ricopiata (deve essere tutta verde: la migration ora c'è).

## Riporto
`FATTO / DEVIAZIONI / VERIFICA / NOTE`, con la riga `test rosso` e le firme pubbliche cambiate (file:line).
