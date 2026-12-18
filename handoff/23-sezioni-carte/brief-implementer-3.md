# Brief C — correzioni dopo la revisione (unità 23)

PROGETTO: nessun CLAUDE.md di progetto; convenzioni = i brief A e B in questa cartella (`brief-implementer-1.md`,
`brief-implementer-2.md`: leggili, il codice che hanno prodotto è già nell'albero) e i file vicini.
SPECIFICA-UI: guida approvata il 2026-12-17 | `docs/direzione-visiva-area-spese.md` — nessun valore visivo nuovo: solo
un pulsante disabilitato con una `<p class="spiega">`, come quelle già in `Shared/PannelloCarta.razor`.
WCAG: 2.1 AA (provvisoria).

## File (solo questi)
`supabase/migrations/20261219000000_sezioni_carte.sql` · `docs/sql/2026-12-19_sezioni-carte_in_produzione-supabase.sql`
(rigenerata: le sue due righe d'intestazione + la migration identica) · `handoff/23-sezioni-carte/verifica-sezioni.sql`
· `Services/CalcoliCarte.cs` · `Services/CarteRepository.cs` · `Pages/Budget.razor` · `Shared/SchedaCarta.razor` ·
`Shared/PannelloCarta.razor` · `Eton.Tests/CalcoliCarteTests.cs`.
NON TOCCARE: tutto il resto (in particolare le migration esistenti, `Services/CalcoliSpese.cs`, `CalcoliBudget.cs`,
`CalcoliFondo.cs`, `Shared/SegnaSpesa.cs`, `handoff/PIANO.md`, `handoff/CODA.md`).

## TEST PRIMA (prima di ogni modifica di produzione)
TEST NUOVO: Puo_diventare_sezione_solo_una_carta_di_pagamento_libera — `CalcoliCarte.PuoDiventareSezione(carta, elenco, spese)`
vero per una carta di pagamento senza fondo, non principale, senza sezioni e senza spese; falso in ciascuno dei quattro
casi (principale, con fondo, con una sezione, con una spesa `CardId == carta.Id`) e per una carta che è già una sezione.
TEST NUOVO: Archiviabile_solo_senza_sezioni_attive — `CalcoliCarte.MotivoArchiviazioneBloccata(voce, elenco)`: per una madre
non archiviata con una sezione non archiviata restituisce una frase (non null); con la sola sezione archiviata null; per una
sezione non archiviata null; per una sezione archiviata la cui madre è archiviata (riattivazione) una frase; per una sezione
archiviata con madre attiva null.
Esegui `mcp__synapse__test filter=FullyQualifiedName~CalcoliCarteTests` prima della produzione: deve fallire (le due funzioni
non esistono). In `VERIFICA` una riga per test, forma fissa `test rosso  <nome>: <riga d'errore ricopiata dall'uscita>`.
Nello stesso giro correggi il test `Le_madri_sono_carte_di_pagamento_attive_senza_fondo`: oggi confronta
`[altra.Id, m.Id]` con una sequenza ordinata per Guid casuali, quindi passa una volta su due; confronta in modo che
l'ordine non conti (ordina anche l'atteso, o `Assert.Equivalent`).

## 1. Database — archiviazione di madri e sezioni (rilievo fondato)
Oggi una madre con sezioni non archiviate si archivia, e la sezione resta attiva sotto una carta che non si vede più.
Regola nuova, in `check_card_section()` e nel suo trigger, che diventa `before insert or update of kind, parent_id, archived`:
- in un update che archivia una carta (`new.archived and not old.archived`), se esiste una carta con
  `parent_id = new.id and not archived` → `raise exception 'Questa carta ha delle sezioni attive: archivia prima quelle, o spostale in un''altra carta.' using errcode = '23503'`;
- il controllo della madre già presente (madre di pagamento, stesso spazio, non archiviata, senza fondo) vale ora anche
  quando la sezione viene riattivata (`old.archived and not new.archived`): riattivare una sezione sotto una madre
  archiviata è rifiutato. Archiviare una sezione resta sempre possibile: non far scattare il controllo della madre
  quando l'update archivia (`new.archived and not old.archived`) e non cambia `kind` né `parent_id`.
- Semplificazione dal `backend-expert`: i controlli «ha già spese / ha delle sezioni» valgono solo per una conversione,
  che è un update: condizione `tg_op = 'UPDATE' and old.kind = 'pagamento' and new.kind <> 'pagamento'`, con il commento
  che all'insert nessuna riga può già puntare a `new.id` (le due FK).
- Aggiorna i commenti della funzione e dell'intestazione. Il trigger `cards_before_update` (alfabeticamente prima) scatta
  già prima: nota che quando archivia toglie `is_primary`, e che le due cose non si pestano.
`verifica-sezioni.sql`: aggiungi le prove 13 rifiutata «archiviare una madre con una sezione attiva», 14 rifiutata
«riattivare una sezione sotto una madre archiviata» (archivia prima la sezione, poi la madre, poi prova a riattivare la
sezione), 15 accettata «archiviare una madre dopo aver archiviato le sue sezioni», 16 accettata «archiviare una sezione»;
la riga di catalogo del trigger deve ora riconoscere anche `archived` fra le colonne. Mantieni la forma attuale dei blocchi.
Applica la migration due volte al Supabase locale e lancia la verifica (comandi nell'intestazione di `verifica-sezioni.sql`,
con Bash e path assoluti; il contenitore `supabase_db_Eton` è acceso e si può scrivere): tutte le righe «ok». Rigenera la
copia `docs/sql` e controlla con `diff` che dalla riga 3 sia identica.

## 2. App
- `Services/CalcoliCarte.cs`: due funzioni pure nuove, accanto a `Madri`:
  `public static bool PuoDiventareSezione(Card carta, IReadOnlyList<VoceCarta> elenco, IEnumerable<Expense> spese)` (la regola
  che oggi sta nella proprietà `PuoDiventareSezione` di `Pages/Budget.razor`, spostata qui) e
  `public static string? MotivoArchiviazioneBloccata(VoceCarta voce, IReadOnlyList<VoceCarta> elenco)` — la frase che
  spiega perché «Archivia/Riattiva» non si può usare, o null: madre attiva con sezioni non archiviate → «Ha delle sezioni
  attive: archiviale prima, o spostale in un'altra carta.»; sezione archiviata la cui madre è archiviata → «La carta che
  la contiene è archiviata: riattiva prima quella.». `elenco` è quello con le archiviate (`Elenco(..., true)`).
- `Services/CarteRepository.cs` (rilievo `backend-expert`, struttura): `RinominaAsync` e `CambiaTipoAsync` diventano un solo
  `AggiornaAsync(Guid cartaId, int versioneLetta, string nome, (string Tipo, Guid? Madre)? sezione)` — un solo UPDATE con
  filtro di versione; `Set` di `Kind` e `ParentId` solo se `sezione` non è null (il trigger scatta se la colonna è nel SET
  anche a valore invariato), con le stesse guardie (`ControllaTipo`). Forma del `Set` condizionale:
  `Services/RecurringExpenseRepository.cs:89-105`. Togli i due metodi vecchi se non hanno altri chiamanti (controlla con
  `mcp__synapse__references`).
- `Shared/PannelloCarta.razor`: `Aggiorna` usa `AggiornaAsync` una volta (nome e, se cambiati, tipo e madre insieme),
  poi la principale come oggi. Parametro nuovo `string? MotivoArchiviazioneBloccata`: se non null il pulsante
  «Archivia la carta» / «Riattiva la carta» è `disabled` e sotto, al posto della spiega di oggi, c'è il motivo in
  `<p class="spiega">`.
- `Shared/SchedaCarta.razor` (rilievo `backend-expert`, bassa): togli il parametro `Sezione` e usa `Voce.Sezione`;
  togli `Sezione="true"` da `Pages/Budget.razor`.
- `Pages/Budget.razor`: `PuoDiventareSezione` chiama `CalcoliCarte.PuoDiventareSezione`; al `PannelloCarta` passa
  `MotivoArchiviazioneBloccata` calcolato con `CalcoliCarte.MotivoArchiviazioneBloccata` sulla voce di `cartaInGestione`
  (cercata in `CalcoliCarte.ConSezioni(voci)`; null se non c'è). Non serve altro: con la regola del database non può più
  esistere una sezione attiva sotto una madre archiviata, quindi `TotaleSaldi`, `vociTrasferibili` e `ApriTrasferimento`
  restano come sono.

## Budget di complessità
Nessun tipo nuovo. Due funzioni pure nuove in `CalcoliCarte`, ciascuna con un chiamante e i suoi test; un metodo di
repository al posto di due. Nessun componente nuovo.

## Verifica
verifica: `mcp__synapse__diagnostics` sui file toccati, poi `mcp__synapse__build`/`test` (in un worktree con
`root=<worktree>`); `dotnet build|test` in shell lo nega `hooks/build-via-synapse.ps1`, e solo se il tool synapse
fallisce si rilancia con `SYNAPSE_DOWN=1` davanti (PowerShell: `$env:SYNAPSE_DOWN=1;`), detto nel resoconto.
Alla fine `mcp__synapse__test` senza filtro, tutto verde. Non avviare l'app e non aprire browser.

## Risposta
`FATTO / DEVIAZIONI / VERIFICA / NOTE`, oppure `BLOCKED:`. In `VERIFICA`: le righe `test rosso`, le ultime righe dei due
lanci della migration, la tabella degli esiti della verifica, l'esito del `diff`, la riga di sintesi del test finale.
