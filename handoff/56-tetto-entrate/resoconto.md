UNITÀ: 56 — ESITO: FATTO

TOCCATI:
- Eton.Tests/ApiAgenteTests.cs → +39/−59
- Eton.Tests/ChiaveAgenteTests.cs → +15/−21
- Eton.Tests/IstruzioniAgenteTests.cs → +19/−37
- Eton.Tests/MigrationAgente.cs → +86/−0 (nuovo)
- Models/ChiaveAgente.cs → +1/−1
- docs/sql/2026-12-22_tetto-entrate-agente_in_produzione-supabase.sql → +181/−0 (nuovo)
- handoff/35-api-agente/verifica-api-agente.sql → +22/−14
- handoff/56-tetto-entrate/brief-implementer-1.md → +78/−0 (nuovo)
- handoff/56-tetto-entrate/brief-implementer-2.md → +18/−0 (nuovo)
- supabase/migrations/20261222100000_tetto_entrate_agente.sql → +179/−0 (nuovo)
- wwwroot/agente/istruzioni.md → +1/−1

REVIEW:

    review: tetto delle entrate (brief 1, correzioni nel brief 2)
      bug-hunter      RILIEVI: 0
      conformity      RILIEVI: 1
      threat-hunter   RILIEVI: 0
      backend-expert  RILIEVI: 4
      test rosso      ChiaveAgenteTests.I_massimi_scritti_nel_permesso_movimenti_sono_quelli_della_funzione: Costante c_spesa_max non trovata in agent_add_movement
      test rosso      IstruzioniAgenteTests.I_massimi_scritti_per_i_movimenti_sono_quelli_della_funzione: Costante c_spesa_max non trovata in agent_add_movement
      test rosso      ApiAgenteTests.Il_tetto_delle_entrate_cambia_solo_gli_importi_della_funzione: Assert.NotEqual() Failure: Collections are equal
      checker         VERDETTI: risolti 6 · non risolti 0 · non verificabili 0
                      ROSSO: confermati 3 · non confermati 0 · non verificabili 0
      ui-critic       non lanciato — tabella §7 riga 1 — 9 files changed, 543 insertions(+), 133 deletions(-)

CONTRATTI:
- firma invariata, supabase/migrations/20261222100000_tetto_entrate_agente.sql:30: `public.agent_add_movement(p_key text, p_request_id text, p_kind text, p_amount numeric, p_description text, p_category text, p_spent_on date default null, p_card_id uuid default null, p_no_card boolean default false) returns jsonb`
- massimi, stesso file :46-47: `c_spesa_max   constant numeric := 500;` · `c_entrata_max constant numeric := 10000;`
- messaggio di rifiuto, stesso file :87: `importo non valido: deve essere fra 0,01 e % euro, con al massimo due decimali` (con 500 o 10.000 al posto di %)

ADJUDICA:
- conformity CO1: fondato → corretto — il nome della migration di partenza era riscritto invece di usare la costante — `var prima = Righe(MigrationAgente.Prima);` — verificato: risolto — Eton.Tests/ApiAgenteTests.cs:100
- backend-expert BE1: fondato → corretto — la lettura dei parametri della firma era duplicata in due test — `var attesi = MigrationAgente.Parametri(funzione);` — verificato: risolto — Eton.Tests/MigrationAgente.cs:52
- backend-expert BE2: fondato → corretto — il confronto si sarebbe rotto alla prossima migration della funzione; ora confronta due file fissi — `var dopo = Righe("20261222100000_tetto_entrate_agente.sql");` — verificato: risolto — Eton.Tests/ApiAgenteTests.cs:92
- backend-expert BE3: fondato → corretto — formattazione ridondante — `Assert.Contains("fino a 500 €", spiegazione);` — verificato: risolto — Eton.Tests/ChiaveAgenteTests.cs:83
- backend-expert BE4: fondato → corretto — variabile di stato inutile — `return candidato;` — verificato: risolto — Eton.Tests/MigrationAgente.cs:10

FUORI SCOPE: nessun rilievo aperto. Due osservazioni, non corrette: `wwwroot/agente/istruzioni.md:65` («Lo stipendio è un'entrata che si ripete, non un movimento») può far esitare un agente a cui si chiede di registrare uno stipendio come movimento singolo (vedi DA RATIFICARE); la build segnala l'avviso xUnit2000 su Eton.Tests/ChiaveAgenteTests.cs:77, argomenti nello stesso ordine che aveva la riga vecchia.

GATE: mcp__synapse__test → test: 0 failed, 1063 passed, 0 skipped

Verifica SQL sul Supabase locale di Eton: script di produzione finale applicato due volte, poi verifica due volte.
Comando: `docker exec -i supabase_db_Eton psql -U postgres -d postgres -v ON_ERROR_STOP=1 -q -At -f - < handoff/35-api-agente/verifica-api-agente.sql`
Esito: `verifica 1 ok=142 KO=0` · `verifica 2 ok=142 KO=0`

SCOSTAMENTI:
- Eccezione al divieto su `wwwroot/`: la riga 83 di `istruzioni.md` nominava il massimo, ma il mandato vietava la cartella. Domanda al capo alle 09:30, risposta alle 09:31 circa del 2026-12-22: «Sì, cambia la riga 83 di `wwwroot/agente/istruzioni.md` col testo che proponi: il divieto su `wwwroot/` nel mandato era troppo largo, colpa mia. Il resto di `wwwroot/` non si tocca, e la riga 65 resta com'è.»
- Su main c'erano già 2 test rossi (1056 verdi, non 1058): cercavano in `docs/sql/` lo script del 21/12 spostato in `storico/` dal commit 4a694d4. Corretti su richiesta del capo: gli script si trovano ora in entrambe le cartelle, quindi anche quello del 22/12 si può spostare dopo il lancio senza rompere i test.
- File nuovo `Eton.Tests/MigrationAgente.cs`: legge la definizione in vigore, cioè l'ultima fra le migration.
- I test rossi li ha lanciati questa sessione, non l'implementer, perché il mandato gli vieta la build. Il rosso di `Il_tetto_delle_entrate_cambia_solo_gli_importi_della_funzione` è della prima stesura: la versione finale, che confronta due file fissi (BE2), non è stata vista rossa; il checker deduce che su HEAD fallirebbe per file mancante.
- I revisori hanno letto il diff del brief 1; le correzioni del brief 2 le ha verificate il checker, senza rilanciare i revisori.
- §7 non fatto: nessun `.razor` né `.css` toccato, cambia solo il testo del permesso «movimenti». La frase nuova non è stata guardata nel browser.
- Docker avviato dopo il via del capo e dopo aver verificato che `dockerInference` non c'era più. A prove finite fermati il Supabase di Eton (dati conservati) e Docker Desktop. All'avvio di Docker erano ripartiti da soli container di altri progetti (`pihole`, `supabase_*_Andre_`): si sono fermati con lo spegnimento di Docker.
- Produzione non toccata. Lo script `docs/sql/2026-12-22_tetto-entrate-agente_in_produzione-supabase.sql` lo deve lanciare l'utente nel SQL Editor di Supabase, PRIMA di pubblicare l'app nuova. Rilanciare dopo quello del 21/12 riporterebbe le entrate a 500 €.

DECISIONI DELL'UTENTE QUI: nessuna

DA RATIFICARE: `wwwroot/agente/istruzioni.md:65` lasciata com'è per decisione del capo; raccomandazione: tenerla, e chiarirla solo se un agente rifiuta di registrare uno stipendio singolo.

SEGNALAZIONI: nessuna

NOTE: agent-add-movement-in-vigore-qui-la-sua--298edb23

(la nota resta solo su questo PC, non è nel commit)

COMMIT: fd63ae03f9963952d362048454dec6dc19cdfcae

COMPLETATO fd63ae0
