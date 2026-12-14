# Brief implementer 2 — unità 14: default per le funzioni future, correzioni della review, script di produzione

WORKTREE: G:\Sviluppo\Eton\.unita\14-revoca-anon (path assoluti; `git -C <worktree>`).
PROGETTO: nessun CLAUDE.md di progetto; convenzioni nelle intestazioni di migration, verifiche e script in `docs/sql/`.
Parte dal lavoro del brief 1 (non committato, è nell'albero): `supabase/migrations/20261217000000_revoca_anon.sql`,
`supabase/verifica-revoca-anon.sql`, `supabase/verifica-accesso-assistente.sql`. Leggi `brief-implementer-1.md` nella
stessa cartella per il contesto.

## File da toccare (e nient'altro)
1. `supabase/migrations/20261217000000_revoca_anon.sql`
2. `supabase/verifica-revoca-anon.sql`
3. `Eton.Tests/PrivilegiInsertTests.cs` — UNA riga, la costante `PatternNonPertinente` (righe 23-24). Autorizzato dal capo solo per questo.
4. NUOVO `docs/sql/2026-12-14_revoca-anon_in_produzione-supabase.sql`

## 1. Il test: `Eton.Tests/PrivilegiInsertTests.cs:23-24`
Oggi:

    private const string PatternNonPertinente =
        @"^(?:grant|revoke)\s+.+?\s+on\s+(?:schema|function|all\s|sequence)";

Diventa (aggiunge solo l'alternativa per `alter default privileges`, che non tocca tabelle):

    private const string PatternNonPertinente =
        @"^(?:(?:grant|revoke)\s+.+?\s+on\s+(?:schema|function|all\s|sequence)|alter\s+default\s+privileges\s)";

Nient'altro nel file.

## 2. La migration
a. **Default per le funzioni future** — subito prima della guardia finale, con un commento che spiega: una funzione
   creata senza ACL esplicito nasce eseguibile da PUBLIC per il default globale di Postgres; il default per schema di
   postgres in public, sul locale, è già solo `{postgres=X}`; le due istruzioni valgono per le funzioni che crea il ruolo
   postgres (quello delle migration e del SQL Editor), non per quelle interne di Supabase (di supabase_admin e degli
   altri ruoli di servizio); da qui in poi ogni funzione che l'app chiama vuole un `grant execute ... to authenticated`
   esplicito nella sua migration.

       alter default privileges for role postgres revoke execute on functions from public;
       alter default privileges for role postgres in schema public revoke execute on functions from anon, authenticated;

   (La seconda non cambia nulla sul locale; in produzione toglie un eventuale default per schema più largo.)
b. **BH1**: dopo `grant execute on function public.campi_entro_dimensione(jsonb) to authenticated;` aggiungi
   `grant execute on function public.campi_entro_dimensione(jsonb) to service_role;` e correggi il commento di testa dei
   privilegi (oggi righe 157-160): service_role non riceve grant **tranne** campi_entro_dimensione, perché sta dentro il
   vincolo `collections_campo_dimensione` e Postgres controlla EXECUTE anche lì: senza, la chiave amministrativa non
   potrebbe più scrivere su collections (provato dal checker con un insert come service_role: permission denied).
c. **BE1** (riga 91 e 94): stessa forma del passo 2 della stessa funzione, comportamento identico:

       if p_description is null or length(btrim(p_description)) = 0 or length(p_description) > 200 then
       ...
       if p_category is null or length(btrim(p_category)) = 0 or length(p_category) > 40 then

d. **BE2** (righe 162-195): spezza il gruppo in due blocchi con un commento ciascuno, stesse istruzioni nello stesso
   ordine: primo blocco le sei «finora aperte ad anon, valutate col ruolo di chi interroga» (is_space_member …
   campi_entro_dimensione, con il grant a service_role del punto b), riga vuota, secondo blocco «Già a posto: si
   ribadiscono perché la produzione potrebbe divergere» (create_space … rename_expense_category). Niente commenti
   posizionali («le prime sei»).

## 3. La verifica `supabase/verifica-revoca-anon.sql`
a. **Sezione nuova** (dopo la 2, rinumera o chiamala 2b): una funzione creata dopo la migration nasce non eseguibile.
   In una transazione annullata come postgres: `begin; create function public.zz_verifica_default() returns int language
   sql as 'select 1'; select has_function_privilege('anon', 'public.zz_verifica_default()', 'EXECUTE') as anon,
   has_function_privilege('authenticated', 'public.zz_verifica_default()', 'EXECUTE') as authenticated; rollback;`
   Atteso: f f. In più la riga di `pg_default_acl` di postgres a livello globale (`defaclnamespace = 0`, tipo `f`):
   atteso `{postgres=X/postgres}`.
b. **BE3** (riga 87): l'echo della sezione 4 nell'ordine dell'output: `(atteso: setup 2 utenti; profili 1; poi 1 riga inserita, 1 aggiornata)`.
c. **CF1**: ultima riga del file `\echo 'QUESTO SCRIPT DEVE PRODURRE ESATTAMENTE 11 ERRORI: ...'` con l'elenco per
   sezione, come `supabase/verifica-fondi.sql:262`.
d. La sezione 1: service_role ora è t su campi_entro_dimensione; aggiorna l'atteso dell'echo e il riepilogo.

## 4. Lo script di produzione `docs/sql/2026-12-14_revoca-anon_in_produzione-supabase.sql`
Si lancia nel SQL Editor di Supabase (sito web) incollandolo per intero. Prima riga come
`docs/sql/2026-12-14_fondi_in_produzione-supabase.sql:1`; poi «Cosa fa» in parole semplici (anon, la chiave pubblica
del sito, potrà eseguire solo la funzione dell'assistente, se c'è; le funzioni nuove nasceranno chiuse), «Quando»,
rieseguibile, dentro begin/commit.

⚠️ **Fatto che cambia la forma**: in produzione oggi NON ci sono le migration delle unità 11 (assistente: tabelle
`assistant_keys`/`assistant_calls` e `assistant_add_expense`), 12 (`expense_categories`, `expense_categories_tetto`,
`rename_expense_category`) e 13 (`check_expense_fund`): i loro script stanno in `docs/sql/` non ancora lanciati
(`storico/docs/sql/` ha solo quelli del 2026-12-07), e la 11 andrà in produzione più avanti. Una copia identica della
migration fallirebbe (`revoke ... on function` di una funzione che non esiste; `create or replace` di
`assistant_add_expense` con `%rowtype` di una tabella che non c'è). Quindi lo script **non è la copia della
migration**, ed è scritto in modo da funzionare con qualunque sottoinsieme di 11-12-13 già lanciato:
- le due `alter default privileges` così come sono;
- un blocco `do` che scorre un elenco `(values ('public.is_space_member(uuid)', 'app'), ..., ('public.handle_new_user()', 'trigger'), ..., ('public.assistant_add_expense(text,text,numeric,text,text,date)', 'assistente'))` con le stesse 29 firme e gli stessi tre gruppi della migration, e per ogni firma con `to_regprocedure(firma) is not null` esegue con `execute format(...)` (`%s` con la firma già risolta da `to_regprocedure(...)::text`, mai testo libero) le stesse istruzioni della migration: gruppo app → revoca a public, anon e grant ad authenticated (più service_role per campi_entro_dimensione); trigger → revoca a public, anon, authenticated; assistente → revoca a public, anon, authenticated e grant ad anon. Questo file NON è letto dal test C#: qui il SQL dinamico va bene;
- la ridefinizione di `expense_categories_tetto()` solo se `to_regprocedure('public.expense_categories_tetto()') is not null`, e quella di `assistant_add_expense` solo se `to_regclass('public.assistant_keys') is not null`: dentro un blocco `do`, `execute` del `create or replace` completo (corpo identico alla migration, quotato con un dollar-quote diverso da quello del `do`, es. `$fn$ ... $fn$` dentro `$do$ ... $do$`), seguito dalla revoca/concessione del suo gruppo;
- la guardia finale identica alla migration;
- `commit;` e DOPO il commit una sola `select` finale (lo SQL Editor mostra il risultato dell'ultima istruzione): ogni funzione di public non di estensione con le colonne anon, authenticated; atteso nel commento: anon t solo su assistant_add_expense, se esiste, altrimenti nessuna.
Nell'intestazione: **va rilanciato dopo ognuno degli script delle unità 11, 12 e 13** (quelli ricreano le loro funzioni con le revoche di allora, e lo script dell'11 rimetterebbe la versione dell'assistente senza la validazione dei testi); rilanciarlo non cambia nulla se è già a posto. Se la guardia si ferma, l'errore elenca le funzioni che anon può ancora eseguire e nulla è stato cambiato.

**Prova locale dello script** (obbligatoria): dopo `supabase db reset` lancialo sul locale con
`docker exec -i supabase_db_Eton psql -U postgres -d postgres -f - < G:/Sviluppo/Eton/.unita/14-revoca-anon/docs/sql/2026-12-14_revoca-anon_in_produzione-supabase.sql`
→ nessun ERROR, la select finale con anon t su una riga sola. Poi lancialo una seconda volta (rieseguibile). Poi prova
il caso «11-12-13 assenti» in una transazione annullata NON serve: basta che il blocco salti le firme inesistenti;
provalo così: `begin; drop function public.check_expense_fund() cascade; ` e poi il corpo dello script fino a prima del
`commit` incollato in un file temporaneo nel `tmp` del job (`C:\Users\Andre!\.claude\jobs\651d178e\tmp\`), `rollback;`
— se ti complica troppo, salta questa terza prova e dillo in DEVIAZIONI.

## Verifica
- `supabase db reset` → `Finished supabase db reset`.
- tutti gli script `supabase/verifica-*.sql` come nel giro 1, **con un `supabase db reset` prima di ciascuno** (gli
  script condividono utenti finti): una riga per file, errori ottenuti / attesi.
- lo script di produzione come sopra.
- `mcp__synapse__test root=G:/Sviluppo/Eton/.unita/14-revoca-anon` e `mcp__synapse__build root=...`.
- ultimo `supabase db reset`. Non spegnere Docker. Non committare.

BUDGET DI COMPLESSITÀ: nessuna funzione nuova nel database; nello script di produzione due blocchi `do` al massimo più la guardia.

Restituisci `FATTO / DEVIAZIONI / VERIFICA / NOTE` oppure `BLOCKED:`; in VERIFICA le righe stampate dai comandi.
