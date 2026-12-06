UNITÀ: 01/02 (lotto 1) — Inviti sicuri: codice al solo proprietario, ex membro senza scrittura, una migrazione

OBIETTIVO: chiudere S1 e S3 del check-up in una sola migrazione nuova in `supabase/migrations/`, con le parti di app che
la usano. Osservabile: (1) il codice d'invito di uno spazio lo legge e lo rigenera (rotazione) solo il proprietario; un
membro non lo vede in `Pages/SpaceDetail.razor`; (2) chi esce o viene rimosso da uno spazio non può più scrivere
note, collezioni, elementi, spese, ricorrenti, recensioni di quello spazio, e non rientra col vecchio codice; (3) la
stessa migrazione aggiunge un vincolo di forma su `profiles.avatar_url` (solo https, lunghezza massima) e l'app non
mostra una foto profilo con indirizzo non https; (4) la stessa migrazione crea la funzione `public.delete_my_account()`
del contratto qui sotto, che l'unità 02 chiamerà. Lo script da lanciare sul database vero lo prepari per DBeaver.

FONTI: `handoff/consenso-2026-12-06/esito.md` voce 01 (punti 4-6); `handoff/check-up/2026-12-06/rapporto.md` (S1 e
rilievi foto profilo); `handoff/analisi-2026-12-06/prestazioni-costi-sicurezza.md` (S1, S3, S4). La ricognizione dello
scout dice che le policy di scrittura delle tabelle figlie controllano solo autore o proprietario e non l'appartenenza
allo spazio, e che sulle `spaces` l'update ha il grant di colonna sul solo `name`: verificalo tu. S4 (limiti di
dimensione) entra solo per `profiles.display_name`/`avatar_url`, se non allarga la migrazione; il resto di S4 no.

PERIMETRO: `supabase/migrations/<nuovo file>.sql` (uno solo, data 20261207000000) · `supabase/verifica-rls*.sql` ·
`docs/sql/2026-12-07_inviti-sicuri_in_<connessione DBeaver di produzione>.sql` (lo stesso contenuto della migrazione,
prima riga col database e la connessione; se non conosci il nome della connessione usa `produzione-supabase` e
scrivilo in `DA RATIFICARE`) · `Services/SpaceRepository.cs` · `Models/Space.cs` · `Pages/SpaceDetail.razor` (e il suo
`.razor.css` se c'è) · `Pages/Spaces.razor` · testi sul codice in `Pages/Home.razor` e `Pages/Benvenuto.razor` solo se
cambiano di significato · `Eton.Tests/` (test nuovi) · `handoff/01-inviti-sicuri/`.
NON TOCCARE: `Pages/Profile.razor`, `Services/AuthStateService.cs`, `Shared/Navigazione.razor`, `wwwroot/css/app.css`,
`Layout/`, ogni migrazione esistente, `handoff/PIANO.md`, `handoff/CODA.md`, `docs/direzione-visiva.*`.

CAPO: ETON COORD 01
CONTRATTI: la funzione SQL che crei e che l'unità 02 chiamerà via RPC, con questo nome e questa forma esatti:
  `create or replace function public.delete_my_account() returns void language plpgsql security definer set search_path = public`
  Cancella l'utente `auth.uid()` (null → eccezione), i suoi spazi personali e ciò che possiede, poi la riga in
  `auth.users`; uno spazio condiviso di cui è proprietario con altri membri: decidi tu (passaggio di proprietà al membro
  più anziano oppure eccezione con messaggio leggibile) e scrivilo in `CONTRATTI` del resoconto con l'eventuale testo
  d'errore. `grant execute ... to authenticated`, `revoke ... from public, anon`. Chiamata lato client:
  `Rpc("delete_my_account", null)`.
STATO: primo lotto della notte del 2026-12-07; gira insieme all'unità 02 (`handoff/02-informativa-account/`), a file
disgiunti. Il goal 2.5 è chiuso; guida visiva approvata in `docs/direzione-visiva.md` (le modifiche di markup usano i
valori lì, ma questa unità non fa grafica: solo ciò che serve alle funzioni).
GATE: `mcp__synapse__build` e `mcp__synapse__test` verdi. Il database NON si tocca: i `db_*` sono negati di notte e lo
script lo lancia l'utente; Docker e il Supabase locale non si avviano. La correttezza delle policy la provi con test
unitari dove si può e con lo script `supabase/verifica-rls*.sql` aggiornato (da lanciare dall'utente), dichiarandolo in
`SCOSTAMENTI` come non eseguito sul database. §7 alla sessione con l'utente. | BUDGET: 15 M tok_eq
RESOCONTO IN: G:\Sviluppo\Eton\.unita\01-inviti-sicuri\handoff\01-inviti-sicuri\resoconto.md
PARTI COMUNI: prima di cominciare, e di nuovo dopo ogni compaction, leggi per intero con Read
C:\Users\Andre!\.claude\architettura-sessioni\cartella-unita.md. La sua sezione «Le parti comuni del
mandato» — la domanda al capo, il lavoro nuovo, la forma del resoconto — vale come scritta in
questo mandato, e non è facoltativa.
