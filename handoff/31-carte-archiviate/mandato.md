UNITÀ: 31 — Le carte archiviate spariscono dalla Home e si possono eliminare
CAPO: COORIDNATORE ETON

OBIETTIVO: l'utente ha carte archiviate che non usa più, che lo confondono perché compaiono in Home, e non le può
eliminare. Parole dell'utente (2026-12-21, chat): «vedo che ho delle carte archiviate che non mi servono e mi mandano
in confusione perche appaiono in home, non possiamo eliminarle». Dopo questa unità le archiviate non compaiono più in
Home e da «Gestisci» di una carta archiviata si può eliminarla, senza cambiare il saldo di nessun'altra carta.

COSA DEVE ESSERE VERO:
- In Home una carta archiviata non compare mai (elenchi, saldi, promemoria, conteggi). Trova tu dove compare oggi.
  Nella pagina «Carte e budget» le archiviate restano raggruppate e chiuse in fondo come oggi (o come trovi), non in
  mezzo alle attive.
- Su una carta archiviata c'è «Elimina la carta», con la conferma delle azioni distruttive già usata nell'app
  (`Shared/ConfermaAzione.razor`). Una carta attiva non si elimina: prima si archivia.
- **Il saldo delle altre carte non deve cambiare.** Oggi le chiavi esterne cancellerebbero a cascata i trasferimenti
  da e verso la carta (e quindi cambierebbero il saldo della carta dall'altra parte), mentre le spese perderebbero la
  carta (`set null`). Regola: se la carta (o una sua sezione) non ha né spese né trasferimenti né regole di passaggio,
  si cancella davvero; se ne ha, si nasconde per sempre (una colonna nuova, per esempio `deleted_at`, o il nome che
  scegli) e sparisce da ogni elenco, anche da quello delle archiviate, mentre i suoi movimenti restano e i saldi delle
  altre carte non cambiano. All'utente il comando è uno solo, «Elimina», e il testo della conferma dice cosa succede.
  Le sezioni figlie seguono la madre. Scrivi in `DA RATIFICARE` la regola scelta.
- La cancellazione o il nascondimento passa da una funzione SQL o da una policy coi controlli di spazio (solo un membro
  dello spazio della carta, solo carte archiviate), con lo stesso stile delle migration delle unità 19-29, compreso il
  controllo finale dei permessi pubblici e il `grant` esplicito alla funzione (dal 2026-12-14 le funzioni nuove non
  nascono eseguibili da tutti).
- Una carta nascosta non può più ricevere spese, trasferimenti o passaggi (vincolo o controllo nella funzione).

PERIMETRO: `Models/Card.cs`, `Services/CarteRepository.cs`, `Services/CalcoliCarte.cs`, `Shared/PannelloCarta.razor`,
`Pages/Home.razor` e il suo `.css`, `Pages/Budget.razor` (solo dove elenca le archiviate), `Services/LimitiCampi.cs` se
serve · test in `Eton.Tests/` · una migration nuova in `supabase/migrations/` con timestamp `20261221100000` ·
`docs/sql/2026-12-21_elimina-carte_in_produzione-supabase.sql` (copia della migration, prima riga: database di
produzione, SQL Editor di Supabase, da lanciare PRIMA di pubblicare l'app nuova, con in testa il controllo dei
prerequisiti come nelle unità 25-29) · uno script di verifica in `handoff/31-carte-archiviate/` ·
`handoff/31-carte-archiviate/`. Un file fuori elenco che serve davvero va dichiarato in `SCOSTAMENTI`.
NON TOCCARE: `Services/CalcoliSpese.cs`, `Services/CalcoliBudget.cs`, `Services/CalcoliFondo.cs`, le migration già
esistenti, `docs/sql/2026-12-14_chiave-assistente…`, `handoff/PIANO.md`, `handoff/CODA.md`. Non scrivere nel database
di produzione e non chiedere all'utente di lanciare nulla: lo script lo consegna il coordinatore.

STATO: unità 30 (segna dalla carta) unita su main prima del tuo lancio: resoconto in
`handoff/30-segna-dalla-carta/resoconto.md`. Unità 19-29: carte, sezioni, passaggi, spiccioli, investimenti.

GATE: `mcp__synapse__test` verde (il numero che lascia la 30, più i nuovi: carta senza movimenti → cancellata; con
movimenti → nascosta; saldo dell'altra carta invariato; carta attiva → rifiutata). Sul Supabase locale, se il
contenitore `supabase_db_Eton` risponde (`docker exec supabase_db_Eton psql -U postgres -c "select 1"`): migration due
volte e lo script di verifica coi rifiuti attesi (carta attiva, carta di un altro spazio, spesa su carta nascosta),
anche col ruolo dell'utente, tutte le righe «ok». Se Docker non risponde, non accenderlo e non riavviarlo
(segnalazione `2026-12-19-docker-si-chiude-per-il-socket-dockerinference`): scrivi in `SCOSTAMENTI` «prove SQL locali
non fatte: Docker spento», e il capo le rigioca. §7 alla sessione con l'utente: punti in `SCOSTAMENTI` come NON
VERIFICABILE. Build: solo la tua sessione, non gli implementer. | BUDGET: 4 M tok_eq
RESOCONTO IN: G:\Sviluppo\Eton\.unita\31-carte-archiviate\handoff\31-carte-archiviate\resoconto.md
PARTI COMUNI: prima di cominciare, e di nuovo dopo ogni compaction, leggi per intero con Read
C:\Users\Andre!\.claude\architettura-sessioni\cartella-unita.md. La sua sezione «Le parti comuni del
mandato» — la domanda al capo, il lavoro nuovo, la forma del resoconto — vale come scritta in
questo mandato, e non è facoltativa.
