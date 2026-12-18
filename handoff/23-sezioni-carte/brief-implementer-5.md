# Brief E — ultimo giro (unità 23)

PROGETTO: nessun CLAUDE.md di progetto; contesto nei brief 1-4 di questa cartella e nel codice già nell'albero.
Nessun valore visivo nuovo.

## File (solo questi)
`Services/CalcoliCarte.cs` · `Shared/PannelloCarta.razor` · `Eton.Tests/CalcoliCarteTests.cs` ·
`handoff/23-sezioni-carte/verifica-sezioni.sql`. NON TOCCARE la migration, la copia in `docs/sql`, né altro.

## TEST PRIMA
TEST NUOVO: Rifiuto_delle_regole_delle_carte — `CalcoliCarte.RifiutoDelleRegole(string? corpo)`: vero per
`{"code":"23503","message":"…"}`; falso per null, "", "   ", testo non JSON, un array JSON, `{"code":23503}` (numero),
`{"code":"23514"}`, `{"message":"23503"}`. Casi sullo stampo di `Eton.Tests/CalcoliBudgetTests.cs:186-193`.
Esegui `mcp__synapse__test filter=FullyQualifiedName~CalcoliCarteTests` prima della produzione: deve fallire (la funzione
non esiste). In `VERIFICA` la riga `test rosso  Rifiuto_delle_regole_delle_carte: <riga d'errore ricopiata dall'uscita>`.

## 1. Lettura del codice d'errore fuori dal pannello (rilievo fondato di conformity)
- `Services/CalcoliCarte.cs`: `public static bool RifiutoDelleRegole(string? corpo)` sulla forma di
  `Services/CalcoliBudget.cs:88-103` (`RifiutoPerSovrapposizione`): `JsonDocument`, oggetto, `code` stringa uguale a
  `"23503"`, `catch (JsonException) => false`. Commento: 23503 è il codice dei rifiuti dei trigger delle carte
  (`check_card_section`, `check_expense_card`) e delle chiavi esterne; il testo del database non va mai all'utente.
- `Shared/PannelloCarta.razor`: il `catch` diventa `when (CalcoliCarte.RifiutoDelleRegole(ex.Content))`; togli l'helper
  privato `CodiceErrore`. Nient'altro cambia nel ramo.

## 2. Prova col ruolo dell'app (la verifica finora girava come amministratore)
In `verifica-sezioni.sql`, prima del `rollback`, una prova 17 «accettata: sezione creata col ruolo authenticated» e una 18
«rifiutata: col ruolo authenticated, sezione sotto una madre di uno spazio di cui non si è membri»: dentro un blocco,
`set local role authenticated;` e `set local request.jwt.claims = '{"sub":"<id dell'utente di prova>","role":"authenticated"}';`
(controlla come `auth.uid()` legge l'identità nella versione locale: `select pg_get_functiondef('auth.uid'::regproc)`),
poi l'insert della sezione con `created_by` dell'utente di prova sotto una madre del suo spazio; serve che la lettura
`for share` della madre passi coi privilegi e la RLS del ruolo. Torna a `postgres` (`reset role`) prima di scrivere in
`esiti` se il ruolo non può scriverci (la tabella temporanea è dell'utente postgres: verifica, e se serve concedi
`insert` su `esiti` ad `authenticated` dentro la transazione). Per la 18 serve uno spazio di un altro utente: crealo come
postgres prima di cambiare ruolo. Gli esiti seguono la forma dei blocchi esistenti (messaggio atteso nel `like`: per la 18
il rifiuto può venire dalla RLS dell'insert, «new row violates row-level security policy», o dal trigger: accetta il
primo che scatta e scrivi quale nel commento della prova).
Lancia la verifica sul Supabase locale (comando nell'intestazione del file, Bash, path assoluto; contenitore
`supabase_db_Eton` acceso): tutte le righe «ok». La migration non cambia: non rilanciarla.

## Budget di complessità
Una funzione pubblica nuova con un chiamante e il suo test; un helper privato in meno.

## Verifica
verifica: `mcp__synapse__diagnostics` sui file toccati, poi `mcp__synapse__build`/`test` (in un worktree con
`root=<worktree>`); `dotnet build|test` in shell lo nega `hooks/build-via-synapse.ps1`, e solo se il tool synapse
fallisce si rilancia con `SYNAPSE_DOWN=1` davanti (PowerShell: `$env:SYNAPSE_DOWN=1;`), detto nel resoconto.
Alla fine `mcp__synapse__test` senza filtro, tutto verde. Non avviare l'app e non aprire browser.

## Risposta
`FATTO / DEVIAZIONI / VERIFICA / NOTE`, oppure `BLOCKED:`. In `VERIFICA`: la riga `test rosso`, la tabella degli esiti
della verifica, la riga di sintesi del test finale.
