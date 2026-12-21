# Brief 1 — migration delle funzioni per l'agente, copia per la produzione, test

Radice: `G:\Sviluppo\Eton\.unita\35-api-agente` (worktree). PROGETTO: nessun CLAUDE.md di progetto; le convenzioni sono
quelle dei file omologhi citati qui sotto.

## File (solo questi)
1. `Eton.Tests/ApiAgenteTests.cs` — nuovo, **si scrive e si lancia per primo**.
2. `supabase/migrations/20261221900000_api_agente.sql` — nuovo.
3. `docs/sql/2026-12-21_api-agente_in_produzione-supabase.sql` — nuovo: due righe d'intestazione, poi la copia identica
   della 2.

NON toccare altro: niente `Pages/`, `Shared/`, `Services/`, migration esistenti, `docs/sql/2026-12-14_chiave-assistente…`,
`handoff/`. Non committare. Docker è spento: non provare ad accenderlo né a usarlo.

## Da leggere prima (pattern da rispecchiare)
- `supabase/migrations/20261214000000_accesso_assistente.sql`: le due tabelle (righe 25-74), la funzione di oggi, i commenti.
- `supabase/migrations/20261217000000_revoca_anon.sql:30-138`: la versione vigente di `assistant_add_expense`.
- `supabase/migrations/20261221200000_budget_con_carta.sql`: forma generale (intestazione, prerequisiti, guardia finale).
- `supabase/migrations/20261219000000_sezioni_carte.sql:137-164` (`check_expense_card`), `20261216100000_fondi.sql:61-84`
  (`check_expense_fund`), `20261218000000_carte.sql` (vincoli di `cards`), `20261215000000_categorie_personali.sql`
  (vincoli dei nomi e `expense_categories_tetto`), `20261024000000_budget.sql` + `20261120000000_budget_periodo.sql`,
  `20260922000000_ricorrenti.sql` + `20261020000000_rate_entrate.sql` (colonne e vincoli di `recurring_expenses`).
- `docs/sql/2026-12-21_budget-con-carta_in_produzione-supabase.sql:1-2`: la forma delle due righe d'intestazione.
- `Eton.Tests/PrivilegiInsertTests.cs`: legge TUTTE le migration e lancia su ogni istruzione con le parole intere
  «grant»/«revoke» che non riconosce: non usare quelle parole dentro stringhe o SQL dinamico; ammessi
  `grant|revoke … on function …` e `grant|revoke … on public.<tabella> to|from <ruoli>`. Il parser spezza per `;`.
- `Eton.Tests/CategorieSpesaTests.cs:132-155`: come un test legge una migration risalendo le cartelle.

## Cosa fa la migration, in ordine

Commenti in italiano come negli omologhi (il perché, non il cosa), senza gonfiarli. `set search_path = pg_catalog, public,
pg_temp` e nomi qualificati `public.` in ogni funzione. `extensions.digest` / `extensions.gen_random_bytes` qualificati.

**1. Prerequisiti** (`do $$`, come 20261221200000): `category_budgets.card_id` (manca → «2026-12-21_budget-con-carta»),
`cards.deleted_at` («2026-12-21_elimina-carte»), `expense_categories` («2026-12-14_categorie-personali»),
`expenses.fund_id` («2026-12-14_fondi»). Stesso tono dei messaggi esistenti. Nell'intestazione: va lanciato dopo tutti gli
altri script del 2026-12-21, prima di pubblicare l'app; dopo questo, rilanciare uno script precedente si ferma sulla sua
guardia finale (ammette la sola `assistant_add_expense`), ed è voluto.

**2. Tabelle**: `create table if not exists` di `assistant_keys` e `assistant_calls` con lo stesso contenuto del 14 dicembre
(in produzione mancano), l'indice, la RLS accesa senza policy, le revoche e i grant a service_role. Poi le colonne nuove:
- `assistant_keys.scopes text[] not null default '{}'`, vincolo `assistant_keys_scopes_valori`
  `check (scopes <@ array['lettura','movimenti','configurazione'])`. Una chiave nata prima resta senza permessi.
- `assistant_calls.request_id` perde il not null: si scrive solo su un movimento accettato, così una richiesta rifiutata
  si può correggere e rimandare con lo stesso id.
- `assistant_calls.action text not null default 'agent_add_movement'` (nome della funzione chiamata);
  `outcome text not null default 'creata'`, vincolo `assistant_calls_outcome_valori` su
  `('creata','gia_registrata','gia_presente','letta','rifiutata')`; `error text null`; `created_id uuid null` (cosa ha creato una
  configurazione, senza FK). I default valgono per le righe nate prima.

**3. `drop function if exists public.assistant_add_expense(text, text, numeric, text, text, date);`**

**4. Funzioni d'appoggio**, tutte NON security definer (le chiamano solo le funzioni definer, come proprietario) e revocate a
public, anon, authenticated. Sono queste quattro, nessun'altra:
- `agent_key(p_key text) returns public.assistant_keys` (plpgsql): la verifica della chiave come oggi (null o oltre 200
  caratteri → rifiuto; impronta; non revocata; non scaduta; `for update of k`), più: lo spazio è Personale e del titolare
  (`spaces.is_personal and owner_id = k.user_id`) e il titolare ne è membro. Un solo punto di errore:
  `raise exception 'chiave non valida' using errcode = '28000'`. Poi, se la chiave ha già 200 righe di registro di oggi (giorno di
  Roma), `raise exception 'troppe chiamate oggi con questa chiave: riprova domani'` (senza errcode; niente riga di registro: è il
  tetto che impedisce di riempire la tabella). 200 è una costante `c_chiamate_giorno`.
- `agent_reply(p_key_id uuid, p_action text, p_outcome text, p_id uuid default null, p_error text default null, p_request_id text default null) returns jsonb`:
  scrive la riga di registro (`expense_id` = p_id se l'azione è `agent_add_movement`, altrimenti `created_id` = p_id) e restituisce la
  risposta: `{"esito":p_outcome,"id":p_id}`, oppure `{"esito":"rifiutata","errore":p_error}`. Ogni uscita delle funzioni di scrittura
  passa di qui. Nel commento: un rifiuto è una risposta e non un'eccezione, perché un'eccezione annullerebbe anche la riga di registro.
- `agent_remaining_today(p_key_id uuid, p_scope text) returns integer`: tetto (30 per 'movimenti', 40 per 'configurazione') meno
  le righe di oggi (Roma) con `outcome = 'creata'` di quel tipo (`action = 'agent_add_movement'` = movimenti, il resto
  configurazione), mai sotto zero. I due tetti stanno solo qui.
- `agent_categories(p_space uuid, p_kind text) returns setof text` (sql, stable): per 'expense' le fisse di
  `Services/CategorieSpesa.cs` `Elenco` poi le personali dello spazio per nome; per 'income' solo `Entrate`. Due array
  letterali `array['Spesa', …]` e `array['Stipendio', …]`, nell'ordine del C#. Ordine garantito da un `order by`.

**5. Funzioni della persona** — security definer, `revoke all … from public, anon, authenticated` poi `grant execute … to authenticated`:
- `agent_create_key(p_label text, p_scopes text[]) returns jsonb` → `{"id","key","expires_at"}`. `auth.uid()` null →
  'non autenticato'. Etichetta ripulita con btrim, 1-60 caratteri. Permessi: almeno uno, tutti fra i tre (un null dentro
  l'array è rifiutato; un array null pure), senza doppioni nella riga salvata. Lock sulla riga di `profiles` come `create_space`
  (`20261207010000_limiti_campi.sql:93-95`), poi al massimo 5 chiavi attive (non revocate, non scadute) per persona. Spazio
  Personale della persona, di cui è membro; se manca, errore. Segreto `'eton_ak_' || encode(extensions.gen_random_bytes(32), 'hex')`;
  si salva solo `extensions.digest(…, 'sha256')`. Scadenza: il default della tabella (90 giorni). Errori con frasi
  per una persona («Puoi avere al massimo 5 chiavi attive: revocane una che non usi più.»).
- `agent_list_keys() returns table(id uuid, label text, scopes text[], created_at timestamptz, expires_at timestamptz, revoked_at timestamptz, last_used_at timestamptz, calls_today integer)`
  — `language sql`, solo le proprie; `last_used_at` = ultima riga di registro; `calls_today` = voci create oggi (Roma, `outcome = 'creata'`).
  Ordine: le attive prima, poi dalla più recente. Mai l'impronta.
- `agent_revoke_key(p_id uuid) returns boolean`: mette `revoked_at = now()` se la chiave è propria e non già revocata; true se ha toccato una riga.

**6. Funzioni dell'agente** — security definer, volatile, `revoke all … from public, anon, authenticated` poi `grant execute … to anon`.
Ordine dentro ciascuna: chiave → permesso («questa chiave non ha il permesso «movimenti»», rifiuto registrato) → controlli dei
dati → già presente → tetto del giorno → insert → risposta. Ogni rifiuto dopo la chiave è `return public.agent_reply(… 'rifiutata' …)`.
L'insert sta in un blocco `begin … exception when integrity_constraint_violation or raise_exception then return
public.agent_reply(…, 'rifiutata', …, sqlerrm …)`: i controlli prima bastano, questo copre una corsa con l'app. La
risposta «creata» si costruisce fuori da quel blocco. Mai DETAIL né la riga rifiutata in un messaggio, mai il valore di p_key.
Le quattro `agent_create_*`, dopo il permesso, prendono `perform 1 from public.spaces where id = v_key.space_id for no key update`:
due chiavi della stessa persona non creano due volte lo stesso nome né superano insieme il tetto delle carte.

- `agent_context(p_key text) returns jsonb` — permesso `lettura`. Risposta, e riga di registro 'letta' (scritta con `perform
  public.agent_reply(...)`):
  `{"esito":"letta","spazio":<nome>,"oggi":<data a Roma>,"permessi":[…],
  "carte":[{"id","nome","tipo","principale","fondo"}], "categorie":{"spese":[…],"entrate":[…]},
  "budget":[{"id","categoria","descrizione","carta_id"}],
  "ricorrenti":[{"id","descrizione","tipo","categoria","giorno","ogni_mesi","fondo","carta_id"}],
  "rimaste_oggi":{"movimenti":n,"configurazione":n}}`. Array vuoti `[]`, mai null.
  Carte: non archiviate e `deleted_at is null`, tutte le `kind`, principale prima poi per nome; `fondo` = `fund_id is not null`.
  Budget: `ends_on` null o non prima del primo giorno del mese corrente. Ricorrenti: `ends_on` null o non prima di oggi; `tipo` = kind.
  `carta_id` di budget e ricorrenti null se la carta non è più attiva. **Nessun importo, da nessuna parte** (niente saldi, budget, stipendi).
- `agent_add_movement(p_key text, p_request_id text, p_kind text, p_amount numeric, p_description text, p_category text, p_spent_on date default null, p_card_id uuid default null) returns jsonb`
  — permesso `movimenti`. request_id 1-100 caratteri non solo spazi → doppione (`gia_registrata`, con l'id del movimento o null se
  cancellato, **prima** di ogni altro controllo; la riga di registro del doppione ha request_id null) → kind in ('expense','income') →
  importo 0,01-500 con due decimali (costante) → descrizione 1-200 (si salva con btrim, il limite vale sul testo ripulito) →
  categoria: cercata senza badare a maiuscole fra `agent_categories(spazio, kind)`, si salva il nome com'è nell'elenco; se non c'è,
  rifiuto che dice di usare una di quelle di agent_context o di crearla con agent_create_category →
  data da 31 giorni fa a domani, default oggi (Roma) → carta, se c'è: un'entrata non si collega a una carta; la carta è dello spazio, non
  archiviata, `deleted_at is null`, altrimenti «carta non trovata fra quelle attive: leggi gli id con agent_context» (stesso
  messaggio per ogni causa); non di pagamento → rifiuto che spiega che è una sezione; **se la carta ha `fund_id`, la spesa si scrive
  con `fund_id` = quello e `card_id` null** (vincolo `expenses_carta_o_fondo`), ma se la ricorrente non è più un fondo (`is_fund` falso) → rifiuto chiaro →
  tetto → insert con `paid_by = v_key.user_id`, kind → 'creata' con p_request_id.
- `agent_create_category(p_key text, p_name text)`: nome ripulito, 1-40 caratteri, niente virgole né caratteri di controllo. Già
  presente fra le categorie di spesa (senza badare a maiuscole) → `gia_presente` con l'id della personale, o id null se è una fissa.
  Se è una fissa delle sole entrate → rifiuto che lo dice (il vincolo `expense_categories_name_non_fissa` la vieta).
- `agent_create_card(p_key text, p_name text, p_opening_balance numeric default 0, p_opening_balance_on date default null)`: carta di
  pagamento; nome ripulito 1-40; saldo fra −1.000.000 e 1.000.000 con due decimali (null → rifiuto; NaN deve essere rifiutato);
  data dal 2000-01-01 a domani, default oggi (Roma). Già presente = carta di pagamento attiva con lo stesso nome senza badare a
  maiuscole. Al massimo 20 carte di pagamento attive nello spazio. `is_primary` vero se lo spazio non ha ancora una principale (come fa l'app:
  `Shared/PannelloCarta.razor:249`). `created_by = v_key.user_id`.
- `agent_create_budget(p_key text, p_category text, p_amount numeric, p_card_id uuid default null, p_description text default '')`:
  categoria di spesa come sopra (nome canonico); importo 0,01-10.000, due decimali; descrizione al più 200 (null → ''); parte dal
  primo giorno del mese corrente, senza fine. Già presente = un budget della categoria con `ends_on` null o non prima di questo mese.
  Carta: attiva, di pagamento, senza fondo; una carta-fondo → rifiuto che lo spiega.
- `agent_create_recurring(p_key text, p_kind text, p_amount numeric, p_description text, p_category text, p_day_of_month integer, p_card_id uuid default null)`:
  ogni mese (`every_months = 1`), da oggi, senza fine, non fondo, `paid_by = v_key.user_id`; importo 0,01-10.000; giorno 1-31; categoria e
  carta come sopra (un'entrata senza carta). Già presente = ricorrente non terminata dello stesso tipo con la stessa descrizione
  (ripulita, senza badare a maiuscole).

**7. Guardia finale** (`do $$`): l'elenco delle funzioni di `public` non di estensione eseguibili da anon deve essere esattamente
quello delle sei del punto 6 (una in più → eccezione coi nomi, come negli omologhi; una delle sei non eseguibile da anon, o eseguibile
da authenticated → eccezione). Le tre del punto 5: eseguibili da authenticated, non da anon. Le quattro d'appoggio: non eseguibili da
authenticated. Nessun privilegio di anon o authenticated su `assistant_keys` e `assistant_calls` (tabella e colonne).
Qui il cast `::regprocedure` va bene (le funzioni le crea questo file); `assistant_add_expense` non deve più esistere.

**Budget di complessità**: solo le 13 funzioni nominate, nessun tipo, vista o tabella nuova; niente SQL dinamico. Le carte valide per budget e
ricorrente si controllano in linea nelle due funzioni. Attenzione, in plpgsql, ai nomi di colonna ambigui con parametri e variabili
(prefissi `p_`, `v_`, `c_` e alias di tabella ovunque). Non c'è un database per provare: rileggi ogni funzione due volte per
sintassi, tipi e nomi di colonna, confrontandoli con le migration che creano le tabelle.

## Test
`TEST NUOVO: Eton.Tests/ApiAgenteTests.cs`, classe `ApiAgenteTests`, lettura dei file risalendo le cartelle come gli omologhi:
1. le categorie fisse nella migration (i due array di `agent_categories`) coincidono, in ordine, con `CategorieSpesa.Elenco` e
   `CategorieSpesa.Entrate`;
2. lo script di produzione, tolte le prime due righe, è identico alla migration (normalizza i fine riga);
3. le funzioni concesse ad `anon` nella migration sono esattamente le sei, e quelle concesse ad `authenticated` esattamente le tre;
4. i parametri di ogni funzione concessa sono quelli del contratto (nomi e ordine), una riga di `InlineData` per funzione;
5. né la migration né lo script di produzione contengono una chiave (`eton_ak_` seguito da caratteri esadecimali).
Non aggiungere altri test. Commenti brevi sul perché, come negli omologhi.

Ordine obbligatorio: scrivi il file di test, lancialo con `mcp__synapse__test filter=FullyQualifiedName~ApiAgenteTests` prima di
creare gli altri file, e ricopia in `VERIFICA` una riga per test: `test rosso  <nome>: <riga di fallimento>`. Poi il resto.

La copia per la produzione si fa dal file con un comando di shell (due righe d'intestazione scritte in un file, poi concatenazione),
non riscrivendola. UTF-8 senza BOM, LF o CRLF come gli omologhi.

verifica: `mcp__synapse__diagnostics` sui file toccati, poi `mcp__synapse__build`/`test` (in un worktree con
`root=G:\Sviluppo\Eton\.unita\35-api-agente`); `dotnet build|test` in shell lo nega `hooks/build-via-synapse.ps1`, e solo se il tool
synapse fallisce si rilancia con `SYNAPSE_DOWN=1` davanti (PowerShell: `$env:SYNAPSE_DOWN=1;`), detto nel resoconto. Su main: 754 verdi.
