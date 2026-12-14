# Brief implementer 1 — unità 14: anon esegue una sola funzione

WORKTREE: G:\Sviluppo\Eton\.unita\14-revoca-anon (path assoluti in ogni comando; `git -C <worktree>`).
PROGETTO: nessun CLAUDE.md di progetto; le convenzioni sono nelle intestazioni delle migration e degli script di verifica citati qui sotto.

## Perché
Oggi il ruolo pubblico `anon` può eseguire 16 funzioni dello schema `public`: `assistant_add_expense` (voluta) più 15
che nessuno ha mai revocato, perché una funzione creata senza ACL esplicito è eseguibile da PUBLIC (misurato sul
database locale: `proacl` null). Si vuole: anon ne esegue **una sola**, `assistant_add_expense`.
Misure prese da me sul locale (dopo `supabase db reset`): anon non ha alcun privilegio sulle tabelle di public; le
policy RLS sono `to public` ma anon non arriva mai a valutarle (gli manca il privilegio sulla tabella).

## File da creare / toccare (e nient'altro)
1. NUOVO `supabase/migrations/20261217000000_revoca_anon.sql`
2. NUOVO `supabase/verifica-revoca-anon.sql`
3. `supabase/verifica-accesso-assistente.sql` — solo la sezione 1c (righe 60-74) e l'intestazione (righe 17-21) se il conteggio degli errori cambia.

NON TOCCARE: le migration esistenti, i file C#, `docs/`, `handoff/` (salvo il tuo esito, che restituisci a me, non su file).

## 1. La migration `20261217000000_revoca_anon.sql`
Intestazione a commento nello stile di `supabase/migrations/20261214000000_accesso_assistente.sql:1-17`: cosa fa,
perché, idempotente e rieseguibile, «Dipende da» (le migration che hanno creato le funzioni). Con accenti, come le altre migration.

### 1a. `assistant_add_expense` ridefinita con la validazione dei testi
`create or replace` con **la stessa firma, identica** (contratto):
`create or replace function public.assistant_add_expense(p_key text, p_request_id text, p_amount numeric, p_description text, p_category text, p_spent_on date default null) returns jsonb`
(stessa forma multilinea di `20261214000000_accesso_assistente.sql:85-94`, stessi `language plpgsql security definer volatile` e `set search_path = pg_catalog, public, pg_temp`).
Corpo: **copia identica** di `20261214000000_accesso_assistente.sql:95-174` con UNA modifica: subito dopo il passo 4
(importo, righe 138-143) e prima del passo 5 (data), un passo nuovo che valida descrizione e categoria con le stesse
regole dei vincoli di `expenses` (misurati: `expenses_description_check` = `length(btrim(description))` fra 1 e 200,
`expenses_description_lunghezza` = `length(description) <= 200`; `expenses_category_check` = `length(btrim(category))`
fra 1 e 40, `expenses_category_lunghezza` = `length(category) <= 40`; entrambe `not null`):

    -- 4b. Testi: le stesse regole dei vincoli di expenses, controllate qui perché l'errore di un vincolo
    -- riporterebbe la riga rifiutata (con spazio e pagante della chiave) a chi chiama.
    if p_description is null or length(btrim(p_description)) not between 1 and 200 or length(p_description) > 200 then
        raise exception 'descrizione non valida: da 1 a 200 caratteri' using errcode = '22023';
    end if;
    if p_category is null or length(btrim(p_category)) not between 1 and 40 or length(p_category) > 40 then
        raise exception 'categoria non valida: da 1 a 40 caratteri' using errcode = '22023';
    end if;

Il messaggio non contiene mai il valore ricevuto. Aggiorna il commento del passo 7 (oggi dice «Description e category
passano così come sono: i vincoli di expenses li rifiutano»): ora sono già validate al 4b, e i vincoli restano come
seconda difesa. Nient'altro cambia nel corpo.

### 1b. I privilegi, funzione per funzione
Elenco **esplicito**, una istruzione per funzione, nella forma già usata (`20261207000000_inviti_sicuri.sql:338-349`):
`revoke all on function public.<nome>(<tipi>) from public, anon;` e `grant execute on function ... to authenticated;`.
⚠️ Vincolo duro: il test `Eton.Tests/PrivilegiInsertTests.cs:23-24,66-88` legge ogni migration, spezza sui `;` (tolti i
commenti `--`) e lancia un'eccezione se un pezzo che contiene la parola `grant` o `revoke` non comincia con
`grant|revoke ... on function|schema|all |sequence`. Quindi: **niente `alter default privileges`, niente blocchi
`do` né SQL dinamico che contengano quelle due parole** (anche dentro una stringa). Fuori dai commenti `--`, le parole
grant/revoke compaiono solo all'inizio di un'istruzione `grant|revoke ... on function ...`.

Tre gruppi, con un commento per gruppo che dice perché:
- **Chiamate dall'app o dentro policy e vincoli → authenticated sì, anon e PUBLIC no** (`revoke all ... from public, anon;` + `grant execute ... to authenticated;`):
  `is_space_member(uuid)`, `is_space_owner_of(uuid, uuid)`, `is_space_owner(uuid)`, `space_is_personal(uuid)`,
  `shares_space_with(uuid)` (usate nelle policy RLS valutate col ruolo di chi interroga),
  `campi_entro_dimensione(jsonb)` (dentro il vincolo `collections_campo_dimensione`: Postgres controlla EXECUTE anche lì),
  e — già a posto, si ribadiscono perché la produzione potrebbe divergere — `create_space(text)`, `join_space(text)`,
  `invite_code_of(uuid)`, `rotate_invite_code(uuid)`, `delete_my_account()`, `item_is_blind(uuid)`,
  `has_reviewed(uuid)`, `review_counts(uuid)`, `rename_expense_category(uuid, text)`.
- **Funzioni trigger e d'appoggio → nessuno** (`revoke all ... from public, anon, authenticated;`, nessun grant): il
  trigger le esegue senza controllare EXECUTE (lo provano già `expense_categories_tetto` e `check_expense_fund`, revocate
  ad authenticated e verdi nelle loro verifiche):
  `handle_new_user()`, `handle_note_update()`, `handle_collection_update()`, `handle_collection_item_update()`,
  `handle_review_update()`, `handle_expense_update()`, `handle_recurring_expense_update()`, `handle_expense_insert()`,
  `handle_category_budget_update()`, `handle_space_member_delete()`, `expense_categories_tetto()`,
  `check_expense_fund()`, `generate_invite_code()`.
- **`assistant_add_expense(text, text, numeric, text, text, date)`**: `revoke all ... from public, anon, authenticated;` poi `grant execute ... to anon;` (identico a `20261214000000_accesso_assistente.sql:188-191`). Va DOPO il `create or replace` del 1a.

Nessun grant a `service_role` (oggi lo aveva solo tramite PUBLIC sulle 15; bypassa la RLS e l'app non lo usa): dillo
in un commento di una riga.

### 1b-bis. Correzione di un rilievo di threat-hunter sull'unità 12 (TH1)
`expense_categories_tetto()` (`supabase/migrations/20261215000000_categorie_personali.sql:50-62`) è un trigger BEFORE
INSERT security definer: scatta PRIMA della `with check` della policy di insert, quindi un autenticato NON membro che
inserisce con lo `space_id` di uno spazio altrui prende il lock della riga dello spazio e, se lo spazio ha già 50
categorie, riceve il messaggio del tetto invece dell'errore RLS (così sa che quello spazio esiste ed è pieno).
Nella migration nuova (non nella vecchia, che non si tocca): `create or replace function public.expense_categories_tetto()`
con firma, `language plpgsql security definer`, `set search_path = public`, costante e messaggio **identici** alle righe
50-62, e in testa al corpo:

    -- Un non membro esce subito: la with check della policy di insert lo rifiuterà con l'errore RLS di sempre,
    -- senza lock sulla riga dello spazio e senza sapere quante categorie ha. Con auth.uid() null (postgres, una
    -- funzione definer) il tetto vale comunque.
    if auth.uid() is not null and not public.is_space_member(new.space_id) then
        return new;
    end if;

Il `create or replace` mantiene il trigger esistente (non ricrearlo). La revoca di questa funzione sta già nel
gruppo trigger di 1b: mettila dopo il `create or replace`.

### 1c. La guardia finale
Un blocco `do $$ ... $$;` in fondo che **solleva un'eccezione** (e quindi annulla tutta la migration) se, dopo le
revoche, esiste in `public` una funzione che non appartiene a un'estensione (`not exists (select 1 from pg_depend d
where d.objid = p.oid and d.deptype = 'e')`) ed è eseguibile da anon (`has_function_privilege('anon', p.oid,
'EXECUTE')`) diversa da `public.assistant_add_expense(text,text,numeric,text,text,date)`. Il messaggio elenca i nomi
(`string_agg(p.oid::regprocedure::text, ', ')`). Serve in produzione, dove potrebbero esistere funzioni che il
repository non conosce. Il blocco NON deve contenere le parole grant/revoke (vincolo del test, sopra).

## 2. `supabase/verifica-revoca-anon.sql` (nuovo)
Stile e meccanica di `supabase/verifica-fondi.sql:1-40` e `supabase/verifica-accesso-assistente.sql:1-135`:
intestazione con «QUESTO SCRIPT DEVE PRODURRE ESATTAMENTE N ERRORI» e l'elenco per sezione, come si esegue
(`docker exec -i supabase_db_Eton psql -U postgres -d postgres -f - < supabase/verifica-revoca-anon.sql`), senza
accenti, `\set ON_ERROR_STOP off`, utenti finti con UUID propri diversi da quelli degli altri script (es.
`a1400000-...-0001`, `a2400000-...-0002`), pulizia in testa (`delete from auth.users where id in (...)`), ogni
errore in una transazione sua con `rollback` o `commit`. Sezioni:
1. **L'elenco**: ogni funzione di public non di estensione, con colonne `anon`, `authenticated`, `service_role` =
   `has_function_privilege(<ruolo>, p.oid, 'EXECUTE')` e `trigger` (`p.prorettype = 'trigger'::regtype`), ordinato per
   nome. Atteso nell'`\echo`: 29 righe; anon t solo su assistant_add_expense; authenticated t sulle 14 del primo
   gruppo e f su trigger/d'appoggio e su assistant_add_expense.
2. **Il conteggio**: `select count(*) ... where has_function_privilege('anon', ...)` e `string_agg` dei nomi
   (atteso: 1, assistant_add_expense). Più: numero di funzioni che restituiscono `trigger` eseguibili da authenticated
   (atteso 0).
3. **anon chiama le funzioni booleane e quelle d'appoggio** → ERRORE permission denied per ciascuna di: `is_space_member`,
   `space_is_personal`, `shares_space_with`, `campi_entro_dimensione('{}'::jsonb)` (con `set local role anon`, uuid
   qualsiasi). 4 errori.
4. **I trigger scattano senza EXECUTE**: setup di un utente (insert in auth.users come gli altri script; il
   personale lo crea handle_new_user), poi come authenticated con i suoi claims: insert di una spesa nel suo personale
   (scatta handle_expense_insert e check_expense_fund) e update dell'importo (scatta handle_expense_update). Atteso: 1
   riga inserita e 1 aggiornata, nessun errore; più `select count(*) from public.profiles where id = <utente>` = 1
   (handle_new_user ha girato — nota nell'echo che qui gira come postgres, proprietario: la prova senza EXECUTE sta
   negli altri due).
5. **La validazione dell'assistente**: crea una chiave per quell'utente sul suo personale come fa
   `verifica-accesso-assistente.sql:101-124` (segreto in variabile psql con `\gset`, mai stampato), poi come anon:
   description di soli spazi, description di 201 caratteri (`repeat('x', 201)`), description null, category di 41,
   category di soli spazi → 5 ERRORI col messaggio nuovo; l'echo dice che nessun messaggio deve contenere `Failing row`
   né l'id dello spazio. Poi una chiamata valida → esito creata.
6. **Il tetto delle categorie non risponde a un non membro**: un secondo utente finto (non membro del personale del
   primo); come postgres inserisci 50 categorie nel personale del primo (`insert into public.expense_categories
   (space_id, created_by, name) select <personale>, <primo>, 'cat' || g from generate_series(1, 50) g;`); poi, come
   authenticated col secondo utente, insert di una categoria con quello `space_id` e `created_by` = se stesso →
   ERRORE atteso `new row violates row-level security policy` (NON il messaggio «Puoi avere al massimo 50
   categorie»); poi come authenticated col primo utente una 51a → ERRORE atteso col messaggio del tetto. 2 errori.
   Guarda le colonne vere di expense_categories alle righe 15-32 della migration 20261215000000 prima di scrivere l'insert.
7. **Pulizia finale** degli utenti finti.

## 3. `supabase/verifica-accesso-assistente.sql`
Sezione 1c (righe 60-74): l'atteso diventa «1 riga: assistant_add_expense» e il commento spiega che le altre 15 le
ha revocate `20261217000000_revoca_anon.sql`. La query resta com'è. L'intestazione righe 17-21: il numero di errori
resta 20 (cambia solo il testo dei messaggi della sezione 6): verifica e lascia, oppure aggiorna se cambia.

## Verifica (la fai tu, in quest'ordine)
- `supabase db reset` dalla radice del worktree (Bash: `cd` non serve, il comando gira nella cartella di lavoro della
  sessione; se esce dalla cartella sbagliata dimmelo) → deve finire con `Finished supabase db reset`.
- `docker exec -i supabase_db_Eton psql -U postgres -d postgres -f - < G:/Sviluppo/Eton/.unita/14-revoca-anon/supabase/verifica-revoca-anon.sql`
  e conta gli `ERROR:` con grep: devono essere quelli dichiarati in testa.
- Lo stesso per **tutti** gli script `supabase/verifica-*.sql` (14 file): per ognuno, il numero di `ERROR:` uguale a
  quello dichiarato nella sua intestazione (cercalo con grep `-i 'ERRORI'` nelle prime 30 righe); riportami una riga
  per file: nome → errori ottenuti / attesi. Nessun `permission denied for function` nuovo.
- `mcp__synapse__test root=G:/Sviluppo/Eton/.unita/14-revoca-anon` (in particolare PrivilegiInsertTests) e
  `mcp__synapse__build root=...`. `dotnet build|test` in shell lo nega `hooks/build-via-synapse.ps1`; solo se il tool
  synapse fallisce si rilancia con `SYNAPSE_DOWN=1` davanti, detto nel resoconto.
- Alla fine un ultimo `supabase db reset` per lasciare pulito il database locale. Non spegnere Docker.

BUDGET DI COMPLESSITÀ: nessuna funzione nuova oltre al blocco `do` di guardia; nessun SQL dinamico; elenco esplicito.
Non committare: committo io.

Restituisci: `FATTO / DEVIAZIONI / VERIFICA / NOTE`, oppure `BLOCKED:`. In VERIFICA le righe stampate dai comandi (la
riga finale del reset, i conteggi ERROR per file, la riga di sintesi di test e build), non descrizioni.
