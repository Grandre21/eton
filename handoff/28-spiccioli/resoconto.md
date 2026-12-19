UNITÀ: 28 — ESITO: FATTO
TOCCATI:
- Eton.Tests/CalcoliCarteTests.cs → +103/−1 (circa)
- Eton.Tests/SegnaSpesaTests.cs → +14
- Models/Card.cs → +4
- Pages/Budget.razor → +1 (fuori perimetro, vedi SCOSTAMENTI)
- Services/CalcoliCarte.cs → +25
- Services/CarteRepository.cs → +5/−2
- Shared/PannelloCarta.razor → +34/−4
- Shared/PannelloSpesa.razor → +230/−158 (in gran parte reindentazione del modulo dentro un `else`; `git diff -w` è piccolo)
- Shared/SegnaSpesa.cs → +4
- supabase/migrations/20261219500000_spiccioli.sql → +139 (nuovo)
- docs/sql/2026-12-19_spiccioli_in_produzione-supabase.sql → +141 (nuovo: copia della migration con due righe in testa)
- handoff/28-spiccioli/verifica-spiccioli.sql → +403 (nuovo)
- handoff/28-spiccioli/brief-implementer-1..4.md (nuovi)
- .synapse/memory/fact/pannellospesa-con-spiccioli-verso-l-annu-cd5b6b0f.md, .synapse/memory/pitfall/check-card-roundup-controlla-solo-se-rou-ada32db0.md (nuove)
Cumulativo dei file di lavoro: 12 files changed, 1104 insertions(+), 163 deletions(-)

REVIEW:
review: brief-implementer-2 — database (migration, copia di produzione, verifica)
  bug-hunter      RILIEVI: 4
  conformity      RILIEVI: 0
  threat-hunter   RILIEVI: 0
  backend-expert  RILIEVI: 3
  checker         VERDETTI: fondati 2 · infondati 2 · fuori scope 0 · non verificabili 0
review: brief-implementer-1 — codice C#
  bug-hunter      RILIEVI: 2
                  NON VERIFICABILE — per live-testing/ui-critic: l'ordine reale di render e fuoco sul «Sì» dopo il salvataggio, e l'effetto della regione-avviso (fuori dall'aside modale) mentre la domanda è aperta
  conformity      RILIEVI: 4
                  NON VERIFICABILE — per live-testing/ui-critic: resa del pannello con la domanda, cioè due pulsanti pieno impilati nel pannello-piede (spaziatura fra «Sì, mettili» e «No», fuoco sul «Sì» dopo il render)
  threat-hunter   RILIEVI: 0
  backend-expert  RILIEVI: 4
  test rosso      Spiccioli_e_quanto_manca_all_euro_superiore: Eton.Tests/CalcoliCarteTests.cs:489:55 error CS0117: 'CalcoliCarte' does not contain a definition for 'Spiccioli'
  test rosso      Spiccioli_rifiuta_un_importo_nullo_negativo_o_con_tre_decimali: Eton.Tests/CalcoliCarteTests.cs:496:74 error CS0117: 'CalcoliCarte' does not contain a definition for 'Spiccioli'
  test rosso      DomandaSpiccioli_senza_impostazione_non_chiede_niente: Eton.Tests/CalcoliCarteTests.cs:512:34 error CS0117: 'CalcoliCarte' does not contain a definition for 'DomandaSpiccioli'
  test rosso      DomandaSpiccioli_con_sezione_valida_porta_sezione_e_importo: Eton.Tests/CalcoliCarteTests.cs:520:36 error CS0117: 'CalcoliCarte' does not contain a definition for 'DomandaSpiccioli'
  test rosso      DomandaSpiccioli_con_importo_tondo_non_chiede_niente: Eton.Tests/CalcoliCarteTests.cs:532:34 error CS0117: 'CalcoliCarte' does not contain a definition for 'DomandaSpiccioli'
  test rosso      DomandaSpiccioli_con_sezione_archiviata_non_chiede_niente: Eton.Tests/CalcoliCarteTests.cs:541:34 error CS0117: 'CalcoliCarte' does not contain a definition for 'DomandaSpiccioli'
  test rosso      DomandaSpiccioli_con_sezione_di_un_altra_carta_non_chiede_niente: Eton.Tests/CalcoliCarteTests.cs:552:34 error CS0117: 'CalcoliCarte' does not contain a definition for 'DomandaSpiccioli'
  test rosso      DomandaSpiccioli_con_carta_archiviata_non_chiede_niente: Eton.Tests/CalcoliCarteTests.cs:561:34 error CS0117: 'CalcoliCarte' does not contain a definition for 'DomandaSpiccioli'
  test rosso      DomandaSpiccioli_con_carta_che_non_e_fra_le_carte_non_chiede_niente: Eton.Tests/CalcoliCarteTests.cs:569:34 error CS0117: 'CalcoliCarte' does not contain a definition for 'DomandaSpiccioli'
  test rosso      DomandaSpiccioli_con_importo_a_tre_decimali_non_lancia_e_non_chiede: Eton.Tests/CalcoliCarteTests.cs:577:34 error CS0117: 'CalcoliCarte' does not contain a definition for 'DomandaSpiccioli'
  test rosso      EsitoSegna_spiccioli_cambia_solo_il_testo_dell_avviso: Eton.Tests/SegnaSpesaTests.cs:98:32 error CS0117: 'EsitoSegna' does not contain a definition for 'Spiccioli'
  checker         VERDETTI: fondati 3 · infondati 0 · fuori scope 3 · non verificabili 0
                  ROSSO: confermati 11 · non confermati 0 · non verificabili 0
review: correzioni (brief-implementer-3 SQL, brief-implementer-4 C#)
  checker         VERDETTI: risolti 10 · non risolti 0
  ui-critic       non lanciato — §7 alla sessione con l'utente, e il mandato esclude la prova nel browser (l'app locale punta al Supabase di produzione): vedi SCOSTAMENTI
  live-testing    non lanciato — stesso motivo

CONTRATTI:
- Models/Card.cs: `[Column("roundup_to_id", ignoreOnInsert: true)] public Guid? SpiccioliVerso { get; set; }`
- Services/CalcoliCarte.cs: `public static decimal Spiccioli(decimal importo)` · `public static (Card Sezione, decimal Importo)? DomandaSpiccioli(Guid cartaId, IReadOnlyList<Card> carte, decimal importo)`
- Shared/SegnaSpesa.cs: `public static EsitoSegna Spiccioli(EsitoSegna spesa, decimal importo, string sezione)`
- Services/CarteRepository.cs:62: `AggiornaAsync(Guid cartaId, int versioneLetta, string nome, (string Tipo, Guid? Madre)? cambioTipo, Guid? spiccioliVerso)` — scrive sempre roundup_to_id nello stesso UPDATE
- Shared/PannelloCarta.razor: `[Parameter] public IReadOnlyList<VoceCarta> Sezioni` (le sezioni della carta in gestione, archiviate comprese)
- Database: `cards.roundup_to_id uuid null` FK → cards(id) on delete set null; check `cards_spiccioli_solo_pagamento`; trigger `cards_spiccioli_validi` → `check_card_roundup()` (la sezione deve essere figlia della carta, dello stesso spazio, non archiviata; controlla solo se il valore cambia); `grant update (roundup_to_id)` ad authenticated, nessun grant di insert.

ADJUDICA:
- bug-hunter BH1: fondato → corretto — la prova 08 non esercitava la guardia del trigger; aggiunte 08b e 35 — `update public.cards set name = 'Carta uno di nuovo', roundup_to_id = '…e2'`
  verificato: risolto — handoff/28-spiccioli/verifica-spiccioli.sql:151 e :324
- bug-hunter BH2: fondato → corretto — i check non erano provati nel comportamento; prova 12 col trigger spento — `alter table public.cards disable trigger cards_spiccioli_validi;`
  verificato: risolto — handoff/28-spiccioli/verifica-spiccioli.sql:209-217
- bug-hunter BH3: infondato — il commento dice già «se archiviata»; per la sezione spostata la protezione è il client — `|| sezione.ParentId != carta.Id || sezione.SpaceId != carta.SpaceId …`
- bug-hunter BH4: infondato — il client azzera roundup_to_id nello stesso UPDATE quando la carta diventa sezione — `Guid? spiccioliScelti = IsSezione ? null : …`
- backend-expert BE1: fuori scope — il controllo dei prerequisiti che impone l'ordine di lancio è la forma chiesta dal mandato («come nelle unità 25-27»); TIPO progetto, va all'utente — `raise exception 'Manca lo script dei passaggi ogni due settimane …'`
- backend-expert BE2: fondato → corretto — `cards_spiccioli_diversa` e `s.kind <> 'pagamento'` erano irraggiungibili — `alter table public.cards drop constraint if exists cards_spiccioli_diversa;`
  verificato: risolto — supabase/migrations/20261219500000_spiccioli.sql:63
- backend-expert BE3: fuori scope — la ripetizione dei blocchi «rifiutato» è lo schema di tutte le verifiche del progetto — `do $$ begin update public.cards set roundup_to_id = …`
- bug-hunter BH1-2: fondato → corretto — dopo un Conflitto si azzerava la scelta altrui; ora si scrive solo se la persona tocca il select — `spiccioliToccato ? (…) : corrente.SpiccioliVerso`
  verificato: risolto — Shared/PannelloCarta.razor:317
- bug-hunter BH2-2: fuori scope — il «Sì» ritentato dopo una risposta persa può creare un secondo trasferimento; lo schema c'è già in PannelloTrasferimento.razor:190 — `Id = Guid.NewGuid(), SpaceId = spazioId, …`
- conformity CF1: fondato → corretto — importi dei Theory come stringhe — `decimal.Parse(atteso, CultureInfo.InvariantCulture)`
  verificato: risolto — Eton.Tests/CalcoliCarteTests.cs:490
- conformity CF2: fondato → corretto — la regola dell'importo scritta una volta — `private static bool InCentesimi(decimal importo)`
  verificato: risolto — Services/CalcoliCarte.cs:163
- conformity CF3: fondato → corretto (il checker lo dava fuori scope perché lo chiedeva il mio brief; la decisione di correggerlo è dell'esecutore) — «No» chiama ChiudiSeLibero
  verificato: risolto — Shared/PannelloSpesa.razor:211
- conformity CF4: fondato → corretto (come CF3) — il messaggio del rifiuto dice di scegliere «No»
  verificato: risolto — Shared/PannelloSpesa.razor:411
- backend-expert BE1-2: fondato → corretto — un solo indicatore di fuoco — `if (mettiFuoco && Stato.Aperto)`
  verificato: risolto — Shared/PannelloSpesa.razor:351
- backend-expert BE2-2: fondato → corretto — come CF3
  verificato: risolto — Shared/PannelloSpesa.razor:211
- backend-expert BE3-2: fondato → corretto — come CF2
  verificato: risolto — Services/CalcoliCarte.cs:163
- backend-expert BE4-2: fondato → corretto — ramo irraggiungibile di SuCambiato tolto
  verificato: risolto — Shared/PannelloSpesa.razor:305
Riverificato a campione fra gli infondati: BH4 — ho letto `PannelloCarta.Aggiorna` (riga 317: con `IsSezione` il valore scritto è null) e `CarteRepository.AggiornaAsync` (scrive la colonna sempre): confermato infondato per l'app.

FUORI SCOPE:
- Il «Sì» ritentato dopo un errore di rete può mettere gli spiccioli due volte, se il primo inserimento era riuscito e la risposta si è persa. Lo stesso vale per ogni trasferimento dell'app (PannelloTrasferimento.razor:190). Il rimedio è annullare il trasferimento in più dalla scheda della carta. Per toglierlo bisogna che l'id del trasferimento nasca una volta sola e sia riusato nel nuovo tentativo: è un lavoro a sé.
- backend-expert BE1 (SQL, TIPO progetto), da decidere con l'utente: ogni script blocca il lancio se manca lo script precedente, anche quando non ne usa niente, quindi la catena si allunga a ogni unità. L'alternativa è il registro delle migration di Supabase (`supabase db push`), citato dal revisore a memoria e non verificato.
- backend-expert BE3 (SQL): le verifiche ripetono lo stesso blocco di 8 righe per ogni rifiuto, in tutti i 7 file `verifica-*.sql`; una funzione temporanea le accorcerebbe.

GATE: mcp__synapse__test → test: 0 failed, 712 passed, 0 skipped — 6.3s — root: G:/Sviluppo/Eton (696 + 16 nuovi)
GATE: docker exec -i supabase_db_Eton psql -q -U postgres -d postgres -v ON_ERROR_STOP=1 -f - < supabase/migrations/20261219500000_spiccioli.sql → migration giro 2 EXIT=0 (lanciata due volte di seguito, giro 1 EXIT=0)
GATE: docker exec -i supabase_db_Eton psql -U postgres -d postgres -v ON_ERROR_STOP=1 -f - < handoff/28-spiccioli/verifica-spiccioli.sql → verifica EXIT=0 (28 righe, tutte «ok», prove col ruolo authenticated comprese)

SCOSTAMENTI:
- `Pages/Budget.razor` è fuori perimetro: una riga, il parametro `Sezioni` passato a PannelloCarta, che altrimenti non conosce le sezioni della carta da proporre in «Spiccioli verso».
- NON VERIFICABILE (§7, l'app locale punta al Supabase di produzione: nessuna prova nel browser che scriva dati). Da provare a mano dopo la pubblicazione:
  1. «Gestisci» della Satispay: compare «Spiccioli verso» con «Nessuna» e le sezioni attive; scelta «Investimenti» e salvataggio, riaprendo resta scelta.
  2. «Segna spesa» con Satispay da 1,10 €: il pannello resta aperto col titolo «Spiccioli» e «Metti 0,90 € di spiccioli in Investimenti?»; il fuoco è su «Sì, mettili».
  3. «Sì»: avviso «Spiccioli: 0,90 € in Investimenti», trasferimento visibile nella scheda della carta con nota «Spiccioli», il totale del mese non cambia per gli spiccioli.
  4. «No», Esc, «Chiudi», clic fuori: la spesa resta, nessun trasferimento.
  5. Spesa da 2,00 €, spesa con un'altra carta, spesa dal fondo, entrata, ricorrente, a rate: nessuna domanda.
  6. Da «Segna una spesa con la carta» della scheda Satispay: stessa domanda.
  7. Da Spese con un budget (che dopo il salvataggio torna ai budget): la domanda resta finché non si risponde.
  8. Rinominare una carta di pagamento e convertire una carta vuota in sezione funzionano come prima (la scrittura di roundup_to_id con null, schema già usato per parent_id, non è provata dal vivo).
  9. Resa del pannello con la domanda: spaziatura fra «Sì, mettili» e «No», ordine e fuoco.
- Docker non è stato riavviato né spento; solo `docker exec` sul contenitore supabase_db_Eton.

DECISIONI DELL'UTENTE QUI: nessuna

DA RATIFICARE:
- Testo e aspetto della domanda: titolo del pannello «Spiccioli»; «Metti 0,90 € di spiccioli in Investimenti?»; sotto, in piccolo: «La spesa è segnata. Gli spiccioli arrotondano la spesa all'euro e passano dalla carta a Investimenti con un trasferimento, che non conta nel mese.»; pulsanti «Sì, mettili» (blu, primario) e «No» (secondario), larghi quanto il pannello. Avviso dopo il sì: «Spiccioli: 0,90 € in Investimenti». Raccomandazione: tenere. Si annulla cambiando i testi in Shared/PannelloSpesa.razor e Shared/SegnaSpesa.cs.
- La domanda vive nello stesso pannello della spesa, che resta aperto dopo il salvataggio, e l'aggiornamento delle pagine parte alla risposta. Chiudere in qualunque modo vale «No». Raccomandazione: tenere: è la forma accessibile senza un dialogo nuovo.
- Il mandato: modificare una spesa esistente non chiede niente e non sistema gli spiccioli già messi. Raccomandazione: tenere.
- Un collegamento a una sezione poi archiviata o spostata resta nel database: l'app non chiede niente, e «Gestisci» mostra «Nessuna» finché la persona non sceglie. Se la sezione si riattiva, gli spiccioli tornano a essere chiesti. Raccomandazione: tenere. Si annulla con un trigger che azzera il collegamento all'archiviazione.
- La scelta «Spiccioli verso» compare solo in «Gestisci» di una carta che ha almeno una sezione attiva, e non nella creazione di una carta, che non ha ancora sezioni. Raccomandazione: tenere.
- Errore del «Sì»: «La spesa è segnata, gli spiccioli no: …» con «Scegli «No»…»; la spesa resta sempre salvata. Raccomandazione: tenere.

SEGNALAZIONI: nessuna

NOTE: check-card-roundup-controlla-solo-se-rou-ada32db0, pannellospesa-con-spiccioli-verso-l-annu-cd5b6b0f

COMMIT: 0f70e90

Per il coordinatore: lo script per la produzione è docs/sql/2026-12-19_spiccioli_in_produzione-supabase.sql, da incollare nel SQL Editor di Supabase dopo 2026-12-19_passaggi-due-settimane e PRIMA di pubblicare l'app. Con l'app nuova senza la colonna, salvare una carta da «Gestisci» fallirebbe. Sulla Satispay «Spiccioli verso = Investimenti» va impostato da «Gestisci» a lavoro pubblicato.

COMPLETATO 0f70e90
