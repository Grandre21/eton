UNITÀ: 23 — ESITO: FATTO

TOCCATI:
- supabase/migrations/20261219000000_sezioni_carte.sql (nuovo)
- docs/sql/2026-12-19_sezioni-carte_in_produzione-supabase.sql (nuovo, copia della migration con due righe di intestazione)
- handoff/23-sezioni-carte/verifica-sezioni.sql (nuovo), brief-implementer-1…5.md
- Models/Card.cs · Services/CalcoliCarte.cs · Services/CarteRepository.cs
- Pages/Budget.razor · Pages/Budget.razor.css · Shared/SchedaCarta.razor · Shared/PannelloCarta.razor
- Eton.Tests/CalcoliCarteTests.cs
Tutti nel PERIMETRO. Services/LimitiCampi.cs non è servito.

REVIEW:
review: A — database: bug-hunter RILIEVI: 1 · conformity RILIEVI: 0 · threat-hunter RILIEVI: 0 · backend-expert RILIEVI: 3 — 3 files changed, 586 insertions(+) · 3 create mode
review: B — app: bug-hunter RILIEVI: 2 · conformity RILIEVI: 1 · threat-hunter RILIEVI: 0 · backend-expert RILIEVI: 3 — 8 files changed, 293 insertions(+), 22 deletions(-) · 1 dichiarazione
  test rosso ×5: "Eton.Tests/CalcoliCarteTests.cs:13:89  error CS0103: The name 'TipoCarta' does not exist in the current context [Eton.Tests]"
  checker VERDETTI: fondati 3 · infondati 1 · fuori scope 0 · non verificabili 0 / ROSSO: confermati 5 · non confermati 0 · non verificabili 0
review: C — correzioni di A e B: bug-hunter RILIEVI: 2 · conformity RILIEVI: 0 · threat-hunter RILIEVI: 0 · backend-expert RILIEVI: 3 — 9 files changed, 211 insertions(+), 46 deletions(-) · 0 dichiarazioni
  test rosso: "Eton.Tests/CalcoliCarteTests.cs:311:42  error CS0117: 'CalcoliCarte' does not contain a definition for 'PuoDiventareSezione'"; "Eton.Tests/CalcoliCarteTests.cs:335:37  error CS0117: 'CalcoliCarte' does not contain a definition for 'MotivoArchiviazioneBloccata'"
  checker correzioni VERDETTI: risolti 3 · non risolti 0 · non verificabili 0 / ROSSO: confermati 2
  checker rilievi C VERDETTI: fondati 2 · infondati 0 · fuori scope 0 · non verificabili 0
review: D — seconda correzione: bug-hunter RILIEVI: 0 · conformity RILIEVI: 1 · threat-hunter RILIEVI: 0 · backend-expert non lanciato — 7 files changed, 67 insertions(+), 31 deletions(-) · 0 create mode · 0 dichiarazioni/endpoint
  checker correzioni VERDETTI: risolti 2 · non risolti 0 · non verificabili 0 (gara provata con due sessioni psql sul database locale: in entrambi gli ordini la seconda è rifiutata)
  checker D-CF1 VERDETTI: fondati 1 · infondati 0 · fuori scope 0 · non verificabili 0
review: E — ultimo giro: bug-hunter RILIEVI: 0 · conformity RILIEVI: 1 · threat-hunter RILIEVI: 0 · backend-expert non lanciato — 4 files changed, 81 insertions(+), 19 deletions(-) · 0 create mode · 0 dichiarazioni/endpoint
  test rosso: "Eton.Tests/CalcoliCarteTests.cs:355:34  error CS0117: 'CalcoliCarte' does not contain a definition for 'RifiutoDelleRegole' [Eton.Tests]"
  checker VERDETTI: risolti 1 · non risolti 0 · non verificabili 0 / ROSSO: confermati 1
  checker E-CF1 VERDETTI: fondati 1 · infondati 0 · fuori scope 0 · non verificabili 0
review: F — using System.Text.Json: nessuna — formattazione/rinomina meccanica (Services/CalcoliCarte.cs)
  checker correzione VERDETTI: risolti 1 · non risolti 0 · non verificabili 0
review: §7 — live-testing e ui-critic non lanciati: l'app locale punta al Supabase di produzione e ogni prova scrive dati (mandato); i punti sono in SCOSTAMENTI come NON VERIFICABILE.

CONTRATTI:
- Database: cards.kind text not null default 'pagamento', valori pagamento | risparmio | investimento; cards.parent_id uuid → cards(id) on delete cascade; una sezione ha sempre la madre, una carta di pagamento mai. Grant insert/update (kind, parent_id) ad authenticated.
- Rifiuti delle regole: codice 23503 con frase in italiano (trigger check_card_section e check_expense_card).
- Models/Card.cs:45 TipoCarta.Pagamento / Risparmio / Investimento.
- Services/CalcoliCarte.cs:52 Elenco (solo carte senza madre, sezioni dentro VoceCarta.Sezioni) · :84 ConSezioni · :88 Madri · :93 PuoDiventareSezione · :101 MotivoArchiviazioneBloccata · :169 RifiutoDelleRegole.
- Services/CarteRepository.cs:39 CreaAsync(…, tipo, madre) · :60 AggiornaAsync(cartaId, versioneLetta, nome, cambioTipo): sostituisce RinominaAsync e CambiaTipoAsync con un solo UPDATE versionato.

ADJUDICA:
- bug-hunter A-BH1: fondato — archiviare la madre con sezioni attive passava — corretto in C (trigger: «Questa carta ha delle sezioni attive: archivia prima quelle, o spostale in un'altra carta.»); verificato: risolto
- backend-expert A-BE1: fuori scope — il blocco di controllo sui permessi di anon è copiato in ogni migration, e già divergente in 20261217 — decisione di progetto, va all'utente (FUORI SCOPE)
- backend-expert A-BE2: fondato — impalcatura della verifica — non corretto: forma dettata dal brief, script di handoff
- backend-expert A-BE3: fondato — ramo INSERT morto nel controllo di conversione — corretto in C; verificato: risolto
- bug-hunter B-BH1: fondato — test che dipendeva dall'ordine dei Guid — corretto in C; verificato: fondato, poi risolto
- bug-hunter B-BH2: fondato — madre archiviata con sezioni attive esclusa da saldo totale e trasferimenti — corretto in C (ConSezioni); verificato: fondato, poi risolto
- conformity B-CF1: infondato — l'helper indicato serve solo TipoMovimento, i testi sono diversi; verificato: infondato
- backend-expert B-BE1: fondato — nome e tipo in due UPDATE — unificati in AggiornaAsync in C
- backend-expert B-BE2: fondato — parametro Sezione doppio in SchedaCarta — corretto in C
- backend-expert B-BE3: fondato — PuoDiventareSezione nel componente — spostato in CalcoliCarte con test in C
- bug-hunter C-BH1: fondato — gara fra archiviazione della madre e nuova sezione — corretto in D con `for share` sulla lettura della madre; verificato: risolto (provato con due sessioni psql)
- bug-hunter C-BH2: fondato — il 23503 finiva sul messaggio generico — corretto in D; verificato: risolto
- backend-expert C-BE1…3: fondati, bassa — nomi delle variabili, firma con Guid, `cambioTipo` — corretti in D
- conformity D-CF1: fondato — lettura del JSON dell'errore dentro il .razor — spostata in CalcoliCarte.RifiutoDelleRegole in E; verificato: risolto
- conformity E-CF1: fondato — System.Text.Json scritto per esteso — corretto in F; verificato: risolto

FUORI SCOPE:
- A-BE1: il controllo sui permessi di anon ripetuto in coda a ogni migration, con due forme già diverse. Proposta: una funzione di verifica unica in una migration futura. Decide l'utente.

GATE: mcp__synapse__test → test: 0 failed, 649 passed, 0 skipped — 4.8s — root: G:/Sviluppo/Eton
GATE: docker exec -i supabase_db_Eton psql -U postgres -d postgres -v ON_ERROR_STOP=1 -f - < G:/Sviluppo/Eton/supabase/migrations/20261219000000_sezioni_carte.sql 2>&1 | tail -1 → DO (lanciata due volte di fila, due volte DO)
GATE: docker exec -i supabase_db_Eton psql -U postgres -d postgres -v ON_ERROR_STOP=1 -f - < G:/Sviluppo/Eton/handoff/23-sezioni-carte/verifica-sezioni.sql 2>&1 | tail -3 → (31 rows) (tutte «ok»: l'unica riga senza «| ok» è l'intestazione; chiude con ROLLBACK)
GATE: diff <(tail -n +3 docs/sql/2026-12-19_sezioni-carte_in_produzione-supabase.sql) supabase/migrations/20261219000000_sezioni_carte.sql && echo IDENTICHE → IDENTICHE

SCOSTAMENTI:
- Le sezioni dentro la scheda usano Richiudibile Livello 3, non 4: il componente non supporta il 4.
- La verifica SQL ha due prove in più rispetto al mandato, girate col ruolo dell'utente (authenticated) e non da amministratore: sezione accettata, madre di uno spazio non suo rifiutata.
- Ordine in produzione: lo script delle carte del 2026-12-18 va lanciato prima di 2026-12-19_sezioni-carte (questo aggiunge colonne a cards).
- Docker avviato per le prove e spento a fine lavoro (docker desktop stop).
- §7 NON VERIFICABILE (app locale su dati di produzione), da provare dopo lo script:
  1. «Nuova carta» con tipo Salvadanaio e Investimento e scelta della carta madre; nella lista delle madri non compaiono fondi, archiviate, sezioni.
  2. «Gestisci» su una carta di pagamento senza spese né sezioni: si converte in sezione; con spese o sezioni l'opzione non c'è.
  3. Pulsante «Archivia» disattivato con il motivo, su una madre con sezioni attive e su una sezione con madre archiviata.
  4. Testata della carta: «€ disponibili» e la riga «messo da parte»; sotto, i gruppi «Salvadanai» e «Investimenti · versato».
  5. Su una sezione non c'è «Segna una spesa con la carta»; il trasferimento parte dalla madre.
  6. Messaggio «Non si può: la carta o le sue sezioni sono cambiate nel frattempo…» se il database rifiuta.
  7. Resa: grandezza del numero nelle sezioni (.bf-sezioni .bf-rimasto), gerarchia dei titoli annidati, voce «La carta di adesso» nel menu della madre.

DECISIONI DELL'UTENTE QUI: nessuna

DA RATIFICARE:
- Testi: «€ disponibili», «messo da parte X €», gruppi «Salvadanai» e «Investimenti · versato», «€ da parte» per un salvadanaio e «€ versati» per un investimento, tipi «Salvadanaio (dentro una carta)» e «Investimento (dentro una carta)», campo «Dentro la carta», saldo «Già da parte oggi» / «Già versato oggi», riga d'aiuto sulle sezioni. Si cambiano in Pages/Budget.razor e Shared/PannelloCarta.razor.
- Il saldo totale della pagina comprende le sezioni (sono soldi tuoi). Per toglierle: ConSezioni → Elenco in Budget.razor.
- «Gestisci» permette di trasformare una carta di pagamento esistente in sezione, se non ha spese né sezioni. Per toglierlo: nascondere il campo Tipo in modifica.
- Una madre non si archivia finché ha sezioni attive; una sezione non si riattiva sotto una madre archiviata. Si toglie con una migration.
- Spese su una sezione: rifiutate anche dal database (non solo nascoste nell'interfaccia).

SEGNALAZIONI: nessuna

NOTE: nessuna — il repository non è abilitato alle note di Synapse (synapse_status), e i fatti utili stanno nei commenti della migration.

COMMIT: 4c83df1

COMPLETATO 4c83df1
