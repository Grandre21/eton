UNITÀ: 38 — ESITO: FATTO

TOCCATI:
- supabase/migrations/20261221900000_api_agente.sql → +368/−31
- docs/sql/2026-12-21_api-agente_in_produzione-supabase.sql → +368/−31 (due righe di testa più la migration identica, verificato con `diff`)
- wwwroot/agente/istruzioni.md → +80/−11
- Models/ChiaveAgente.cs → +3/−3 (solo le tre spiegazioni dei permessi)
- Eton.Tests/ApiAgenteTests.cs → +30/−4
- Eton.Tests/IstruzioniAgenteTests.cs → +1/−1
- handoff/35-api-agente/verifica-api-agente.sql → +716/−47
- handoff/38-agente-completo/ → contratto, tre brief, questo resoconto
`Services/IstruzioniAgente.cs` era nel perimetro e non è servito toccarlo.

REVIEW:

    review: brief 1 e 2 — test, migration, istruzioni (revisionati insieme: il brief 1 è di soli test)
      bug-hunter      RILIEVI: 0
      conformity      RILIEVI: 2
      threat-hunter   RILIEVI: 0
      backend-expert  RILIEVI: 2
      test rosso      ApiAgenteTests.I_parametri_di_una_funzione_concessa_sono_quelli_del_contratto (agent_create_recurring): Assert.Equal() Failure: Collections differ ↓ (pos 7) Expected: string[] [···, "p_category", "p_day_of_month", "p_card_id", "p_every_months", "p_starts_on"]
      test rosso      ApiAgenteTests.I_parametri_di_una_funzione_concessa_sono_quelli_del_contratto (agent_add_movement): Assert.Equal() Failure: Collections differ ↓ (pos 8) Expected: string[] [···, "p_description", "p_category", "p_spent_on", "p_card_id", "p_no_card"]
      test rosso      ApiAgenteTests.I_parametri_di_una_funzione_concessa_sono_quelli_del_contratto (agent_create_transfer_rule): Funzione agent_create_transfer_rule non trovata nella migration
      test rosso      ApiAgenteTests.I_parametri_di_una_funzione_concessa_sono_quelli_del_contratto (agent_create_savings): Funzione agent_create_savings non trovata nella migration
      test rosso      ApiAgenteTests.Le_funzioni_concesse_ad_anon_e_ad_authenticated_sono_quelle_del_contratto: Assert.Equal() Failure: Collections differ ↓ (pos 6) Expected: [···, "agent_create_card", "agent_create_category", "agent_create_recurring", "agent_create_savings", "agent_create_transfer_rule"]
      test rosso      ApiAgenteTests.Le_cadenze_delle_ricorrenti_sono_quelle_dell_app: Elenco numerico 'not in (...)' non trovato in agent_create_recurring
      test rosso      IstruzioniAgenteTests.Ogni_esempio_ha_i_parametri_della_funzione: Assert.Equal() Failure: Values differ Expected: 8 Actual: 6
      checker         VERDETTI: fondati 1 · infondati 1 · fuori scope 0 · non verificabili 0
                      ROSSO: confermati 7 · non confermati 0 · non verificabili 0

    review: brief 3 — correzioni
      bug-hunter      RILIEVI: 0
      threat-hunter   RILIEVI: 0
      conformity      non lanciato — 3 files changed, 21 insertions(+), 25 deletions(-)
      backend-expert  non lanciato — 3 files changed, 21 insertions(+), 25 deletions(-)
                      · 0 create mode · 0 dichiarazioni/endpoint
      checker         VERDETTI: risolti 3 · non risolti 0 · non verificabili 0

CONTRATTI: (tutte in supabase/migrations/20261221900000_api_agente.sql; regole per esteso in `contratto.md`)
- :568 `agent_add_movement(p_key text, p_request_id text, p_kind text, p_amount numeric, p_description text, p_category text, p_spent_on date default null, p_card_id uuid default null, p_no_card boolean default false)`: nuovo solo l'ultimo parametro. `creata` e `gia_registrata` hanno in più `carta`: `{"id","nome"}` oppure null.
- :857 `agent_create_savings(p_key text, p_card_id uuid, p_name text, p_opening_balance numeric default 0, p_opening_balance_on date default null)`: nuova.
- :1031 `agent_create_recurring(p_key text, p_kind text, p_amount numeric, p_description text, p_category text, p_day_of_month integer, p_card_id uuid default null, p_every_months integer default 1, p_starts_on date default null)`: nuovi gli ultimi due.
- :1150 `agent_create_transfer_rule(p_key text, p_from_card_id uuid, p_to_card_id uuid, p_amount numeric, p_mode text default 'fisso', p_cadence text default 'mensile', p_day_of_month integer default null, p_weekday integer default null, p_interval_weeks integer default 1, p_starts_on date default null, p_note text default null)`: nuova.
- :460 `agent_context(p_key text)`: in più `carta_madre_id` su ogni carta e l'elenco `passaggi`, senza importi né note.
- :316 `agent_movement_card(p_expense uuid) returns jsonb`: d'appoggio, nessun client la può eseguire.
- I contratti usati da `Services/ChiaviAgenteRepository.cs` non sono cambiati.

ADJUDICA:
- conformity CO1: infondato — la colonna dei passaggi ogni due settimane è garantita dalla catena degli script (riaperto anche da me): elimina-carte richiede investimenti-valore, che richiede spiccioli, che la controlla — 20261219500000_spiccioli.sql:38 `column_name = 'interval_weeks'`. Il commento saltava due anelli ed è stato chiarito; verificato: risolto — supabase/migrations/20261221900000_api_agente.sql:33-34
- conformity CO2: fondato → corretto — la prima carta è principale solo se lo spazio non ne ha già una — `v_principale := not exists (select 1 from public.cards c where c.space_id = v_key.space_id and c.is_primary);` — verificato: risolto — wwwroot/agente/istruzioni.md (sezione `agent_create_card` e passo 5)
- backend-expert BE1: fuori scope — `TIPO: progetto`: le funzioni `agent_create_*` ripetono gli stessi controlli — :1260 (alla revisione) `if v_inizio < v_oggi or v_inizio > (v_oggi + interval '1 year')::date then`
- backend-expert BE2: fondato → corretto — il vincolo `category_budgets_no_overlap` ammette un solo budget per categoria e mese, quindi `order by … limit 1` era inutile — verificato: risolto — supabase/migrations/20261221900000_api_agente.sql:667-675

FUORI SCOPE:
- BE1, decisione dell'utente. Oggi permesso, importo, data d'inizio e nome sono controllati con le stesse righe in 2-6 funzioni. Raccomandazione: lasciare così adesso; raccogliere i controlli in funzioni d'appoggio se si aggiunge un'altra `agent_create_*`.
- La regola «quale carta» vive sia in C# (`PagataCon.Corrente`, `CalcoliBudget.CartaDelBudget`) sia in SQL (`agent_add_movement`). Sono uguali oggi, ma nessun test le confronta fra loro.

GATE: `mcp__synapse__test root=G:\Sviluppo\Eton\.unita\38-agente-completo` → test: 0 failed, 827 passed, 0 skipped (824 di prima più 3; lanciato dopo le ultime correzioni)

Prove SQL, su un Postgres 18 usa e getta costruito dalle migration del repository, dopo le ultime correzioni:
- migration lanciata due volte e script di produzione due volte: uscita 0 tutte e quattro. Prima delle correzioni era passata anche sopra la versione dell'unità 35.
- `verifica-api-agente.sql`: 142 prove «ok» su 142. Sulla migration di prima, 22 risultavano KO.
- otto chiamate simultanee, prima delle correzioni: un solo salvadanaio, un solo passaggio, una sola spesa; la stessa carta in tutte e otto le risposte.

SCOSTAMENTI:
- §7 (prova nel browser) NON VERIFICABILE qui: va alla sessione con l'utente, come da mandato. Da guardare: i tre testi dei permessi in Profilo, Agenti, e il testo copiato delle istruzioni.
- Prove SQL su Postgres 18 locale con un'imitazione minima di Supabase (ruoli e `auth.uid()`), non sul Supabase locale, perché Docker non si accende. La chiamata HTTP vera, attraverso PostgREST, non è stata provata.
- La prova di simultaneità è stata fatta a mano: non c'è uno script nel repository, e non è stata ripetuta dopo le correzioni, che non toccano blocchi né tetti.
- Le prove SQL nuove sono state scritte mentre la migration era già in lavorazione, non prima (lo ha rilevato il `checker`). Il rosso SQL è stato visto dopo, lanciandole sulla versione precedente. I test C# invece sono stati visti fallire prima.
- Il brief 1 ha toccato solo test e prove, confermato dal `checker`.
- Il classificatore dei permessi ha negato la lettura del transcript della sessione 35, da cui volevo riprendere la preparazione di Postgres. Non l'ho aggirato: l'ambiente è stato rifatto da zero.
- La migration contiene due `drop function if exists` per le firme vecchie di `agent_add_movement` e `agent_create_recurring`: senza, resterebbero due versioni della stessa funzione.
- La nota di memoria è salvata solo su questo PC, quindi non è nel commit.
- `Pages/` non è stata toccata: la legge soltanto il test sulle cadenze.

DECISIONI DELL'UTENTE QUI: nessuna

DA RATIFICARE:
- La risposta a una spesa dice il nome della carta anche a una chiave senza il permesso di lettura. Raccomandazione: tenerlo, il testo del permesso lo dichiara.
- Le ricorrenti hanno anche una data d'inizio, da oggi a un anno, mai nel passato (non era nel mandato). Raccomandazione: tenerla, senza non si può dire in quale mese cade un'assicurazione annuale.
- Al massimo 20 salvadanai attivi creati dall'agente. Raccomandazione: tenerlo, è lo stesso tetto delle carte.
- Un passaggio automatico creato dall'agente sposta al massimo 10.000 €. Raccomandazione: tenerlo, è il tetto di budget e ricorrenti.
- L'agente non crea passaggi da o verso un investimento. Raccomandazione: tenerlo, gli investimenti restano in Eton.
- Un passaggio con le stesse carte, la stessa cadenza e lo stesso giorno conta come già presente, anche con un importo diverso. Raccomandazione: tenerlo, evita doppioni; due passaggi così si creano in Eton.
- La nota di un passaggio non viene mai riletta dall'agente. Raccomandazione: tenerlo, può contenere fatti privati.
Per annullarne una basta cambiare la migration, che non è ancora in produzione.

SEGNALAZIONI: nessuna

NOTE: regola-pagata-con-duplicata-in-c-e-sql-a-e25d42cc

COMMIT: d7c0439d19fe2f13bcb68ac884a87c0c7a20dd79
