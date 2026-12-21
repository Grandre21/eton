UNITÀ: 35 — ESITO: FATTO

TOCCATI:
- supabase/migrations/20261221900000_api_agente.sql → +1049/−0 (nuovo)
- docs/sql/2026-12-21_api-agente_in_produzione-supabase.sql → +1051/−0 (nuovo: due righe di testa, poi la migration identica)
- Eton.Tests/ApiAgenteTests.cs → +111/−0 (nuovo, 13 casi)
- handoff/35-api-agente/verifica-api-agente.sql → +1415/−0 (nuovo, 94 prove)
- handoff/35-api-agente/brief-implementer-1.md, -2.md, -3.md → +161, +50, +56

REVIEW:
review: 1 — migration, script di produzione, test (con il brief 2, lo script di verifica)
  bug-hunter      RILIEVI: 1
  conformity      RILIEVI: 1
  threat-hunter   RILIEVI: 0
  backend-expert  RILIEVI: 4
  test rosso      I_parametri_di_una_funzione_concessa_sono_quelli_del_contratto: supabase/migrations/20261221900000_api_agente.sql non trovato risalendo da G:\Sviluppo\Eton\.unita\35-api-agente\Eton.Tests\bin\Debug\net10.0\
  test rosso      Le_funzioni_concesse_ad_anon_e_ad_authenticated_sono_quelle_del_contratto: supabase/migrations/20261221900000_api_agente.sql non trovato risalendo da G:\Sviluppo\Eton\.unita\35-api-agente\Eton.Tests\bin\Debug\net10.0\
  test rosso      Le_categorie_fisse_della_migration_coincidono_con_quelle_di_C_sharp: supabase/migrations/20261221900000_api_agente.sql non trovato risalendo da G:\Sviluppo\Eton\.unita\35-api-agente\Eton.Tests\bin\Debug\net10.0\
  test rosso      Lo_script_di_produzione_e_la_migration_con_due_righe_in_testa: docs/sql/2026-12-21_api-agente_in_produzione-supabase.sql non trovato risalendo da G:\Sviluppo\Eton\.unita\35-api-agente\Eton.Tests\bin\Debug\net10.0\
  test rosso      Ne_la_migration_ne_lo_script_di_produzione_contengono_una_chiave: supabase/migrations/20261221900000_api_agente.sql non trovato risalendo da G:\Sviluppo\Eton\.unita\35-api-agente\Eton.Tests\bin\Debug\net10.0\
  checker         VERDETTI: fondati 2 · infondati 0 · fuori scope 0 · non verificabili 0
                  ROSSO: confermati 5 · non confermati 0 · non verificabili 0
review: 3 — correzioni dopo la revisione
  bug-hunter      RILIEVI: 0
  conformity      RILIEVI: 0
  threat-hunter   RILIEVI: 0
  backend-expert  RILIEVI: 1
  checker         VERDETTI: risolti 5 · non risolti 0 · non verificabili 0
review: 3 bis — ritocco di agent_add_movement (BE5)
  bug-hunter      RILIEVI: 0
  threat-hunter   RILIEVI: 0
  conformity      non lanciato — 2 files changed, 6 insertions(+), 10 deletions(-)
  backend-expert  non lanciato — 2 files changed, 6 insertions(+), 10 deletions(-)
  checker         VERDETTI: risolti 1 · non risolti 0 · non verificabili 0

CONTRATTI (supabase/migrations/20261221900000_api_agente.sql, riga della dichiarazione):
Per la persona, solo `authenticated`:
- :313 `public.agent_create_key(p_label text, p_scopes text[]) returns jsonb` → `{"id","key","expires_at"}`. Rifiuta con un'eccezione
  la cui frase si può mostrare alla persona («Puoi avere al massimo 5 chiavi attive: revocane una che non usi più.»).
- :374 `public.agent_list_keys() returns table (id uuid, label text, scopes text[], created_at timestamptz, expires_at timestamptz, revoked_at timestamptz, last_used_at timestamptz, calls_today integer)`:
  prima le attive, poi dalla più recente. `calls_today` conta le voci CREATE oggi, non le letture né i rifiuti; `last_used_at` è l'ultima riga di registro.
- :403 `public.agent_revoke_key(p_id uuid) returns boolean`: false se non è propria, non esiste o è già revocata.
Per l'agente, solo `anon`:
- :434 `public.agent_context(p_key text) returns jsonb` (permesso `lettura`) → `{"esito":"letta","spazio","oggi","permessi":[],
  "carte":[{"id","nome","tipo","principale","fondo"}],"categorie":{"spese":[],"entrate":[]},"budget":[{"id","categoria","descrizione","carta_id"}],
  "ricorrenti":[{"id","descrizione","tipo","categoria","giorno","ogni_mesi","fondo","carta_id"}],"rimaste_oggi":{"movimenti","configurazione"}}`. Nessun importo.
- :518 `public.agent_add_movement(p_key text, p_request_id text, p_kind text, p_amount numeric, p_description text, p_category text, p_spent_on date default null, p_card_id uuid default null) returns jsonb`
  (permesso `movimenti`) → `esito` `creata` | `gia_registrata` | `rifiutata`.
- :634 `public.agent_create_category(p_key text, p_name text) returns jsonb`: solo categorie di spesa; per una fissa `gia_presente` con `id` null.
- :698 `public.agent_create_card(p_key text, p_name text, p_opening_balance numeric default 0, p_opening_balance_on date default null) returns jsonb`
- :784 `public.agent_create_budget(p_key text, p_category text, p_amount numeric, p_card_id uuid default null, p_description text default '') returns jsonb`
- :868 `public.agent_create_recurring(p_key text, p_kind text, p_amount numeric, p_description text, p_category text, p_day_of_month integer, p_card_id uuid default null) returns jsonb`
Le quattro `agent_create_*` vogliono il permesso `configurazione` e rispondono `creata` | `gia_presente` | `rifiutata`.
Risposte: `{"esito","id"}`; un rifiuto dopo la chiave è una risposta riuscita `{"esito":"rifiutata","errore":"<frase>"}`, NON un errore HTTP: la
guida per l'agente nella 36 deve dirlo. Sono errori HTTP solo «chiave non valida» (codice 28000, identico per ogni causa) e
«troppe chiamate oggi con questa chiave: riprova domani» (200 righe di registro al giorno).

ADJUDICA:
- bug-hunter BH1: fondato → corretto — descrizioni e nome della carta fatti di soli a capo o tab passavano — `v_desc := btrim(p_description)` toglie solo gli spazi. verificato: risolto — supabase/migrations/20261221900000_api_agente.sql:575
- conformity CO1: fondato → corretto — le categorie personali stanno dopo «Altro», nell'app prima; per l'agente non cambia nulla, quindi si dichiara nel commento. verificato: risolto — supabase/migrations/20261221900000_api_agente.sql:248
- backend-expert BE1: fondato → corretto — 41 rifiuti ripetevano la chiamata al registro: ora `raise` in un blocco solo. verificato: risolto — supabase/migrations/20261221900000_api_agente.sql:622
- backend-expert BE2: fondato → corretto — la regola della carta era scritta tre volte: ora `agent_card_fund`. verificato: risolto — supabase/migrations/20261221900000_api_agente.sql:281
- backend-expert BE3: fondato → corretto — il filtro «oggi» non usava l'indice: `date_trunc('day', now(), 'Europe/Rome')`. verificato: risolto — supabase/migrations/20261221900000_api_agente.sql:179
- backend-expert BE4: fuori scope — la ricerca di un file del repository è copiata in cinque classi di test (TIPO: progetto) — Eton.Tests/ApiAgenteTests.cs:15
- backend-expert BE5: fondato → corretto — `v_fondo_carta` era una copia di `v_fondo`. verificato: risolto — supabase/migrations/20261221900000_api_agente.sql:601
Il codice di sicurezza (chiave, registro, permessi, guardia finale) l'ha riletto la sessione. Nessun rilievo infondato da ricontrollare.

FUORI SCOPE:
- BE4: un solo aiutante per i test che leggono file del repository, al posto di cinque copie. Decisione dell'utente.
- `supabase/verifica-accesso-assistente.sql` e `supabase/verifica-revoca-anon.sql` provano la funzione tolta: sono superati, da archiviare.
- `docs/sql/2026-12-14_chiave-assistente…` non va più lanciato in produzione: lo sostituisce lo script di questa unità.

GATE: mcp__synapse__test root=G:\Sviluppo\Eton\.unita\35-api-agente → test: 0 failed, 767 passed, 0 skipped (754 di prima più 13 nuovi)

SCOSTAMENTI:
- prove SQL locali non fatte: Docker spento. Cioè non sul Supabase locale. Al loro posto, prove su un Postgres 18 usa e getta: i
  programmi erano già installati su questo PC, i dati stavano nella cartella temporanea del job, su localhost:55435, ora fermo. Ruoli e schema `auth` di
  Supabase erano imitati a mano, e Supabase usa la versione 17. Lì: tutte le migration esistenti entrano; quella nuova entra due volte; lo script di
  produzione entra due volte anche dove mancano le tabelle del 14 dicembre, e si ferma col suo messaggio se manca un prerequisito; verifica-api-agente.sql
  dà 94 righe «ok» su 94.
- Chiamate simultanee, provate a mano sullo stesso Postgres e non salvate in uno script: 8 con lo stesso `p_request_id` → una spesa; 8 creazioni della
  stessa carta con due chiavi → una carta; 6 creazioni di chiave con 2 già attive → 5 attive.
- Non provata la chiamata HTTP vera (`/rest/v1/rpc/…`): serve il Supabase locale o la produzione.
- «Ogni chiamata lascia una riga di registro»: non quelle con chiave non valida (non c'è una chiave a cui legarla) né quelle oltre le 200 al giorno.
- Dopo questo script, uno script di produzione precedente rilanciato si ferma sulla propria guardia finale: è voluto. Va lanciato per ultimo.
- La nota di memoria è rimasta solo su questo PC (scelta di Synapse), quindi non è nel commit.
- Due avvisi di diagnostica su Microsoft.Extensions.Validation 10.0.10 (vulnerabilità nota), preesistenti: riferiti dall'implementer, non approfonditi.

DECISIONI DELL'UTENTE QUI: nessuna

DA RATIFICARE:
- Il tetto di 500 € per voce vale anche per le entrate, come dice il mandato: uno stipendio l'agente non può registrarlo come movimento, solo come
  ricorrente. Raccomandazione: alzarlo per le sole entrate (per esempio 10.000 €), se l'utente è d'accordo. Oggi resta 500.
- Budget e ricorrenti creati dall'agente: al massimo 10.000 € l'uno. Raccomandazione: tenere. Si cambia in due costanti.
- Al massimo 200 chiamate al giorno per chiave, letture e rifiuti compresi. Raccomandazione: tenere, impedisce di riempire il registro.
- Una ricorrente creata dall'agente parte da oggi, ogni mese, senza arretrati e senza fine. Raccomandazione: tenere.
- La prima carta creata dall'agente diventa la principale, come nell'app. Raccomandazione: tenere.
- I testi con un a capo o un tab in mezzo sono rifiutati con un messaggio chiaro. Raccomandazione: tenere.

SEGNALAZIONI: nessuna

NOTE: api-agente-un-rifiuto-lascia-la-riga-di--3aa435ea
COMMIT: 45f54aa
