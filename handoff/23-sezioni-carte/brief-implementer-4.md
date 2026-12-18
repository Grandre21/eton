# Brief D — seconda correzione (unità 23)

PROGETTO: nessun CLAUDE.md di progetto; contesto nei brief 1-3 di questa cartella e nel codice già nell'albero.
Nessun valore visivo nuovo. WCAG: 2.1 AA (provvisoria).

## File (solo questi)
`supabase/migrations/20261219000000_sezioni_carte.sql` · `docs/sql/2026-12-19_sezioni-carte_in_produzione-supabase.sql`
(rigenerata: le sue due righe d'intestazione + la migration identica) · `Shared/PannelloCarta.razor` ·
`Services/CalcoliCarte.cs` · `Services/CarteRepository.cs` · `Pages/Budget.razor` · `Eton.Tests/CalcoliCarteTests.cs`.
NON TOCCARE tutto il resto (in particolare `Services/LimitiCampi.cs` e le migration esistenti).

## 1. Gara fra archiviazione della madre e nuova sezione (rilievo fondato)
`check_card_section()`, lettura della madre (oggi righe 83-88): aggiungi `for share` in coda alla `perform`. Commento
di due righe: chi crea, sposta o riattiva una sezione tiene la madre bloccata fino al suo commit, così un'archiviazione
concorrente della madre aspetta e poi vede la sezione (e la rifiuta), o arriva prima e la sezione trova la madre
archiviata; il lock richiede anche la policy di update di cards, che per un membro è la stessa della select. Precedente
nello stesso stile: `supabase/migrations/20261215000000_categorie_personali.sql:56`. Non aggiungere lock altrove.

## 2. Leggibilità della funzione (rilievo `backend-expert`, bassa)
Nella stessa funzione: `declare archivia boolean := tg_op = 'UPDATE' and new.archived and not old.archived;` e
`solo_archivia boolean := archivia and new.kind = old.kind and new.parent_id is not distinct from old.parent_id;`
(attenzione: in PL/pgSQL l'inizializzazione in `declare` legge `old` anche all'insert; se all'insert `old` è null la
`and` dà null o false — verifica sul Supabase locale che un insert di sezione continui a controllare la madre: la prova
10 e le prove 03-06 lo coprono). Poi `if new.parent_id is not null and not coalesce(solo_archivia, false)` e
`if archivia then`. Stesso comportamento.

## 3. Rifiuto del database nel pannello (rilievo fondato)
`Shared/PannelloCarta.razor`, `Esegui`: prima del `catch (Exception ex)` generico un
`catch (PostgrestException ex) when (ex.Content?.Contains("\"23503\"") == true)` (guarda come `LimitiCampi.Messaggio`
legge `code` dal JSON del corpo, `Services/LimitiCampi.cs:36-58`, e usa lo stesso modo di leggerlo, senza toccare quel
file; se serve un helper locale, privato e nel pannello): `Diagnostica.ErroreGestito(...)` come gli altri rami,
`errore = "Non si può: la carta o le sue sezioni sono cambiate nel frattempo. Ho riletto i dati: controlla e riprova."`,
e `await OnSalvata.InvokeAsync()` perché la pagina rilegga (e il pulsante si disabiliti col motivo). Il testo del database
non va mai all'utente.

## 4. Firma di `MotivoArchiviazioneBloccata` (rilievo `backend-expert`, bassa)
Diventa `MotivoArchiviazioneBloccata(Guid cartaId, IReadOnlyList<VoceCarta> elenco)`, con la ricerca in
`ConSezioni(elenco)` dentro la funzione (null se la carta non c'è), come la sorella `PuoDiventareSezione` cerca da sé.
Aggiorna `Pages/Budget.razor` (`cartaInGestione is { } c ? CalcoliCarte.MotivoArchiviazioneBloccata(c.Id, voci) : null`)
e il test `Archiviabile_solo_senza_sezioni_attive` (si passano gli Id; togli gli aiuti diventati inutili). È un
adattamento di firma di un test esistente, non un test nuovo.

## 5. Nome del parametro (rilievo `backend-expert`, bassa)
`CarteRepository.AggiornaAsync(..., (string Tipo, Guid? Madre)? sezione)` → `cambioTipo`, e la variabile omonima in
`PannelloCarta.Aggiorna`. Un solo pattern `is { } x` per volta, con un nome che dice cosa contiene.

## Prova
Applica la migration due volte al Supabase locale e lancia `handoff/23-sezioni-carte/verifica-sezioni.sql` (comandi
nella sua intestazione, Bash, path assoluti; contenitore `supabase_db_Eton` acceso e scrivibile): tutte le righe «ok».
Rigenera la copia `docs/sql` e controlla con `diff` che dalla riga 3 sia identica. La gara non si prova con uno script
(servono due sessioni): non scriverne uno.

## Budget di complessità
Nessun tipo, metodo pubblico o componente nuovo. Al più un helper privato nel pannello per leggere il codice d'errore.

## Verifica
verifica: `mcp__synapse__diagnostics` sui file toccati, poi `mcp__synapse__build`/`test` (in un worktree con
`root=<worktree>`); `dotnet build|test` in shell lo nega `hooks/build-via-synapse.ps1`, e solo se il tool synapse
fallisce si rilancia con `SYNAPSE_DOWN=1` davanti (PowerShell: `$env:SYNAPSE_DOWN=1;`), detto nel resoconto.
Alla fine `mcp__synapse__test` senza filtro, tutto verde. Non avviare l'app e non aprire browser.

## Risposta
`FATTO / DEVIAZIONI / VERIFICA / NOTE`, oppure `BLOCKED:`. In `VERIFICA`: le ultime righe dei due lanci della
migration, la tabella degli esiti, l'esito del `diff`, la riga di sintesi del test finale.
