UNITÀ: 35 — API per l'agente: chiavi, contesto, movimenti e configurazione (solo database)
CAPO: COORIDNATORE ETON

OBIETTIVO: con una chiave generata da Eton, un agente IA può via HTTP registrare spese ed entrate e fare la prima
configurazione. Parole dell'utente (2026-12-21, chat): «sarebbe comodo fornire delle chiamate api da fornire ad un
agente ia in modo da fargli registrare le spese […] sarebbe molto utile per le persone che lo scaricano inizialmente
dicono all'agente di fare tutte le configurazioni». Questa unità fa le funzioni SQL; lo schermo è la 36.

COSA DEVE ESSERE VERO:
- Funzioni chiamate con POST `/rest/v1/rpc/…`, chiave pubblica nell'intestazione `apikey` e chiave personale nel corpo.
  Nessuna Edge Function. Si riusano `assistant_keys` e `assistant_calls` con colonne aggiunte; `assistant_add_expense`,
  mai andata in produzione, si toglie e si sostituisce.
- Chiavi: più d'una per persona (tetto 5 attive), con etichetta e permessi scelti alla creazione (`lettura`,
  `movimenti`, `configurazione`), scadenza a 90 giorni, revoca immediata, legate SOLO allo spazio Personale. Il segreto
  si restituisce una volta e nel database sta solo la sua impronta.
- Lettura: nome dello spazio, data di oggi a Roma, carte attive (id, nome, tipo, principale, se è un fondo), categorie,
  budget aperti con la loro carta, ricorrenti attive, voci rimaste oggi. NIENTE saldi, elenco spese, altri membri.
- Movimenti: spesa o entrata, con carta facoltativa; restano 30 al giorno per chiave e 500 € per voce. Ripetere la
  stessa richiesta (`p_request_id`) non duplica. Una spesa su una carta che è un fondo segue la regola dei fondi.
- Configurazione: crea categoria, carta di pagamento (con saldo iniziale e data), budget (con carta), ricorrente
  mensile. Chi ha già quel nome risponde «già presente». Tetto 40 creazioni al giorno per chiave, 20 carte attive.
- NO a modifiche, cancellazioni, archiviazioni, trasferimenti, sezioni, passaggi automatici.
- Ogni chiamata, anche rifiutata dove possibile, lascia una riga di registro. Messaggi d'errore utili all'agente e che
  non rivelano se una chiave esiste.
- Trappole note: per `anon` `auth.uid()` è nullo, quindi autore e pagante si scrivono dal titolare della chiave; la carta
  deve essere dello stesso spazio, attiva e non nascosta (unità 31); un ex membro o un account eliminato perde l'accesso.

CONTRATTI (li consuma la 36; i nomi non si cambiano):
- `public.agent_create_key(p_label text, p_scopes text[]) returns jsonb` → `{"id","key","expires_at"}` — solo `authenticated`
- `public.agent_list_keys() returns table(id uuid, label text, scopes text[], created_at timestamptz, expires_at timestamptz, revoked_at timestamptz, last_used_at timestamptz, calls_today integer)` — solo `authenticated`, solo le proprie
- `public.agent_revoke_key(p_id uuid) returns boolean` — solo `authenticated`, solo le proprie
- `public.agent_context(p_key text) returns jsonb` — `anon`
- `public.agent_add_movement(p_key text, p_request_id text, p_kind text, p_amount numeric, p_description text, p_category text, p_spent_on date default null, p_card_id uuid default null) returns jsonb` — `anon`; `p_kind` = `expense` | `income`
- `public.agent_create_category`, `agent_create_card`, `agent_create_budget`, `agent_create_recurring` — `anon`, primo
  parametro `p_key text`, ritorno jsonb `{"esito":"creata"|"gia_presente","id"}`; le firme esatte le decidi tu e le
  scrivi in `CONTRATTI` del resoconto.

PERIMETRO: una migration nuova in `supabase/migrations/` con timestamp `20261221900000` (l'ultima della notte: la guardia
finale sui permessi pubblici elenca le sole porte ammesse) ·
`docs/sql/2026-12-21_api-agente_in_produzione-supabase.sql` (deve creare anche le tabelle del 14 dicembre, che in
produzione mancano; prima riga e controllo dei prerequisiti come nelle unità 25-29; NON contiene chiavi) · test in
`Eton.Tests/` · `handoff/35-api-agente/` con lo script di verifica. Un file fuori elenco che serve davvero va dichiarato
in `SCOSTAMENTI`.
NON TOCCARE: `Pages/`, `Shared/`, `Services/`, le migration esistenti, `docs/sql/2026-12-14_chiave-assistente…`,
`handoff/PIANO.md`, `handoff/CODA.md`. Non scrivere nel database di produzione, non generare chiavi vere.

STATO: unità 30-32 unite su main prima del tuo lancio. Precedenti: `handoff/11-accesso-assistente/resoconto.md`,
`handoff/22-guardia-carte/resoconto.md`, `handoff/consenso-2026-12-14/esito.md`, `handoff/consenso-2026-12-18/esito.md`.
`threat-hunter` è dovuto: sono porte aperte a internet.

GATE: `mcp__synapse__test` verde (il numero che trovi su main, più i nuovi). Sul Supabase locale, se
`docker exec supabase_db_Eton psql -U postgres -c "select 1"` risponde: migration due volte e verifica coi rifiuti attesi
(chiave falsa, scaduta, revocata, senza permesso; carta di un altro spazio, archiviata, nascosta; tetti; doppia
richiesta), righe tutte «ok». Se Docker non risponde non accenderlo: `SCOSTAMENTI` dice «prove SQL locali non fatte:
Docker spento». | BUDGET: 5 M tok_eq
RESOCONTO IN: G:\Sviluppo\Eton\.unita\35-api-agente\handoff\35-api-agente\resoconto.md
PARTI COMUNI: prima di cominciare, e di nuovo dopo ogni compaction, leggi per intero con Read
C:\Users\Andre!\.claude\architettura-sessioni\cartella-unita.md. La sua sezione «Le parti comuni del
mandato» — la domanda al capo, il lavoro nuovo, la forma del resoconto — vale come scritta in
questo mandato, e non è facoltativa.
