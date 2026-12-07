BRIEF implementer 1 — unità 07: un tetto su tutto ciò che una persona scrive nel database (S4)

PROGETTO: nessuno (il progetto non ha un CLAUDE.md; le convenzioni sono quelle dei file omologhi citati qui sotto)
ROOT: G:\Sviluppo\Eton\.unita\07-limiti-campi (worktree: lavora solo qui, path assoluti)

PERCHÉ: chiunque abbia un account Google entra; alcune colonne non hanno un tetto in byte, e un solo account può
riempire il database del piano gratuito. Si mette un tetto su ogni colonna di testo/jsonb scrivibile dall'utente che
oggi non ce l'ha, e un massimo di 50 spazi creati per persona.

Ricognizione già fatta (non rifarla): le colonne con `check (length(btrim(x)) between 1 and N)` limitano solo il
testo SENZA gli spazi in testa e in coda: `'a' || repeat(' ', 1000000)` passa. Quindi anche quelle vanno chiuse.

TEST NUOVO: Eton.Tests/LimitiCampiTests.cs

## Ordine di lavoro (§1 del protocollo: test prima del fix)
1. GIRO DI SOLI TEST: scrivi `Eton.Tests/LimitiCampiTests.cs` (sotto) PRIMA di qualunque altro file, lancia
   `mcp__synapse__test root=G:\Sviluppo\Eton\.unita\07-limiti-campi filter=FullyQualifiedName~LimitiCampiTests`
   e ricopia nel VERIFICA la riga `test rosso  LimitiCampiTests (tutti): <prima riga d'errore del compilatore>`.
2. Poi tutto il resto, poi la verifica finale.

## 1. supabase/migrations/20261207010000_limiti_campi.sql (NUOVO)
Forma e stile: come `supabase/migrations/20261207000000_inviti_sicuri.sql` (testata con «Idempotente e
rieseguibile.» e «Dipende da:», sezioni numerate `-- ---------- N. titolo ----------`, commenti in italiano che dicono
il perché). Ogni vincolo: `alter table … drop constraint if exists <nome>;` poi `alter table … add constraint <nome>
check (…);` (pattern: inviti_sicuri.sql:254-259). NON toccare le migrazioni esistenti.

Vincoli, con questi nomi esatti (li usa il client per tradurre l'errore):
- spaces_name_lunghezza                    check (length(name) <= 60)
- collections_name_lunghezza               check (length(name) <= 100)
- collection_items_name_lunghezza          check (length(name) <= 200)
- expenses_description_lunghezza           check (length(description) <= 200)
- expenses_category_lunghezza              check (length(category) <= 40)
- recurring_expenses_description_lunghezza check (length(description) <= 200)
- recurring_expenses_category_lunghezza    check (length(category) <= 40)
- category_budgets_category_lunghezza      check (length(category) <= 40)
- collection_items_data_dimensione         check (octet_length(data::text) <= 200000)
  (perché 200000 byte: un elemento ha al più 40 campi; un testo libero ≤ 500 caratteri, un url ≤ 2000
  (Shared/CampoInput.razor:9,13), quindi l'uso onesto sta sotto ~90 KB anche con caratteri da 4 byte; in più `data`
  conserva i valori dei campi tolti dalla collezione (Pages/ItemEdit.razor:335-339), per questo il margine è largo.
  Stesso ordine di grandezza di notes.body ≤ 100000 caratteri.)
- collections_campo_dimensione             check (public.campi_entro_dimensione(fields))
  con una funzione nuova:
      create or replace function public.campi_entro_dimensione(p_fields jsonb)
      returns boolean language sql immutable
      set search_path = pg_catalog as $$
          select coalesce(bool_and(octet_length(e::text) <= 16000), true)
            from jsonb_array_elements(case when jsonb_typeof(p_fields) = 'array' then p_fields else '[]'::jsonb end) as e;
      $$;
  (perché 16000 byte per elemento: etichetta ≤ 60, chiave ≤ 40, ≤ 40 opzioni da ≤ 60 caratteri
  (Services/SchemaCampi.cs:31,88,102; Pages/CollectionEdit.razor:154,174): ~10 KB nel caso peggiore con caratteri da
  4 byte. Il CASE come in collections.sql:41-46, per lo stesso motivo.)
  ⚠️ NON revocare EXECUTE di questa funzione ad `authenticated` né a `public`: il CHECK si valuta coi privilegi di chi
  scrive, e senza EXECUTE ogni insert/update di collections fallirebbe. Scrivilo in un commento.
  La funzione va creata PRIMA del vincolo che la usa.

create_space (ultima definizione: inviti_sicuri.sql:70-91): ricopiala IDENTICA, con in più, subito dopo il controllo
`auth.uid() is null`:
      -- Due create_space in parallelo della stessa persona leggerebbero lo stesso conteggio: il lock
      -- sulla riga del profilo le mette in fila.
      perform 1 from profiles where id = auth.uid() for update;
      if (select count(*) from spaces where owner_id = auth.uid() and not is_personal) >= 50 then
          raise exception 'Puoi avere al massimo 50 spazi tuoi: per crearne un altro eliminane uno che non usi più.';
      end if;
Firma e ritorno invariati (`create_space(p_name text) returns uuid`). In coda le stesse due righe di privilegi di
inviti_sicuri.sql:346-347 (revoke from public, anon; grant execute to authenticated).

## 2. docs/sql/2026-12-07_limiti-campi_in_produzione-supabase.sql (NUOVO)
Forma: come `docs/sql/2026-12-07_inviti-sicuri_in_produzione-supabase.sql` (leggi le prime 6 righe e la coda): prima
riga IDENTICA nella forma
  `-- Database: postgres del progetto Supabase di produzione · Connessione DBeaver: produzione-supabase`
poi 3-4 righe che dicono cosa fa, che si lancia con «Esegui script» (Alt+X), che è rieseguibile, e che se il controllo
iniziale trova righe fuori tetto si ferma senza cambiare niente. Poi `begin;`.
Poi, PRIMA della migrazione:
  (a) una select che mostra una riga per tetto: nome del vincolo e numero di righe di produzione che lo violerebbero
      (union all; per collections_campo_dimensione scrivi la condizione in linea, la funzione ancora non c'è:
      `exists (select 1 from jsonb_array_elements(case when jsonb_typeof(fields)='array' then fields else '[]'::jsonb end) e where octet_length(e::text) > 16000)`),
      più una riga informativa «persone con più di 50 spazi propri (non blocca)»;
  (b) un blocco `do $$ … $$;` che rifà gli stessi conteggi (senza la riga informativa) e, se la somma è > 0, fa
      `raise exception` con un testo che dice quali vincoli hanno righe fuori tetto e che nulla è stato cambiato.
      Commento sopra: dentro `begin;` l'errore lascia la transazione annullata, quindi tutto ciò che segue fallisce e il
      `commit` finale diventa un rollback.
Poi la copia IDENTICA della migrazione (testata compresa), poi `commit;`.

## 3. supabase/verifica-rls.sql — sezione nuova `20. Limiti di dimensione`
Inseriscila subito prima di `\echo '=== FINE ==='` (oggi riga 346). Il file è SENZA accenti (v. testata righe 19-20):
niente accenti nemmeno nei testi nuovi. Stile: ogni caso è `\echo '--- <cosa> (atteso: …) ---'` + blocco
`begin; set local role authenticated; set local request.jwt.claims = :'claims_alice'; … commit;` come le sezioni
16-18 (righe 214-295). Identità: Alice `11111111-…`, Bruno `22222222-…` (righe 30-32). Casi:
- come postgres: lo spazio personale di Alice in una variabile (`\gset`);
- Alice crea una collezione nel suo spazio personale con un campo normale (atteso: INSERT 1, id in variabile);
- Alice mette in fields un elemento con etichetta di 16001 caratteri (atteso: ERRORE check collections_campo_dimensione);
- Alice inserisce un elemento con `data = jsonb_build_object('nota', repeat('a', 200000))` (atteso: ERRORE check
  collection_items_data_dimensione) e poi uno con data piccola (atteso: INSERT 1);
- Alice rinomina il suo spazio condiviso in `'a' || repeat(' ', 100)` (atteso: ERRORE check spaces_name_lunghezza)
  — usa una variabile di spazio già presente nello script (es. `:'spazio_svapo'`, riga 182) solo se Alice ne è
  ancora proprietaria a quel punto; altrimenti prendine uno suo con una select come postgres;
- Alice inserisce una spesa con descrizione `'a' || repeat(' ', 300)` (atteso: ERRORE check
  expenses_description_lunghezza) — colonne in supabase/migrations/20260824000000_spese.sql:12-41 e grant a :144;
- come postgres: quanti spazi non personali possiede Alice (`\gset`); Alice ne crea fino ad arrivare a 50 con
  `select count(*) from (select public.create_space('Riempimento ' || g) from generate_series(1, 50 - :n) g) t`
  (atteso: il numero creato) e poi uno in più (atteso: ERRORE «Puoi avere al massimo 50 spazi tuoi…»);
- come postgres: i nove vincoli esistono (select da pg_constraint per conname in (…); atteso: 9 righe).

## 4. Services/LimitiCampi.cs (NUOVO) — solo traduzione dell'errore
Pattern da rispecchiare: `AuthStateService.MessaggioRifiuto` (Services/AuthStateService.cs:103-127: JsonDocument,
`ValueKind`, try/catch JsonException → null) e `CalcoliBudget.RifiutoPerSovrapposizione` (Services/CalcoliBudget.cs:88-103).
    public static class LimitiCampi
    {
        internal static readonly IReadOnlyDictionary<string, string> Vincoli = …;   // nome vincolo → frase
        public static string? Messaggio(string? corpo);
    }
`Messaggio` restituisce la frase solo se il corpo è un oggetto JSON con `code` == "23514" e `message` contiene uno
dei nomi di `Vincoli` fra virgolette doppie (`"\"" + nome + "\""`); altrimenti null (anche per JSON rotto, vuoto, null).
Frasi:
- collection_items_data_dimensione: «I valori di questo elemento sono troppo grandi per essere salvati: accorcia i testi più lunghi e riprova. Quello che hai scritto è ancora qui.»
- collections_campo_dimensione: «Uno dei campi è troppo grande per essere salvato: accorcia l'etichetta o le opzioni e riprova. Quello che hai scritto è ancora qui.»
- gli otto `*_lunghezza`: «Un testo è più lungo del consentito: accorcialo e riprova. Quello che hai scritto è ancora qui.»
Il tetto degli spazi NON passa da qui: è un `raise exception` (P0001) e lo legge già `AuthStateService.MessaggioRifiuto`.

## 5. Pagine — solo il catch, nessun markup
In ognuno di questi quattro try, aggiungi PRIMA del `catch (Exception ex)` esistente:
    catch (PostgrestException ex) when (LimitiCampi.Messaggio(ex.Content) is { } leggibile)
    {
        Diagnostica.ErroreGestito($"[<come nel catch accanto>] <stessa frase del catch accanto>: {ex.Message}");
        errore = leggibile;
    }
- Pages/ItemEdit.razor: Salva (catch a :379) e Sovrascrivi (catch a :498)
- Pages/CollectionEdit.razor: salvataggio (catch a :623) e Sovrascrivi (catch a :730)
Pages/Spaces.razor, Crea (catch a :134): prima del catch generico
    catch (PostgrestException ex) when (AuthStateService.MessaggioRifiuto(ex.Content) is { } leggibile)
con `Diagnostica.ErroreGestito(...)` come accanto ed `errore = leggibile;`.
Pattern: Pages/Profile.razor:113-118. Lo `using` di PostgrestException: copialo da Pages/Profile.razor (o da
_Imports se c'è già). Nessun altro cambiamento nelle pagine: i `maxlength` esistenti coincidono già coi tetti.

## 6. Eton.Tests/LimitiCampiTests.cs (NUOVO)
Pattern: Eton.Tests/EliminazioneAccountTests.cs (corpi JSON in raw string) e Eton.Tests/PolicyScritturaTests.cs:16-48
(lettura della cartella supabase/migrations risalendo da AppContext.BaseDirectory). Casi:
- corpo 23514 con `message` = `new row for relation \"collection_items\" violates check constraint \"collection_items_data_dimensione\"` → la frase dei dati;
- idem per collections_campo_dimensione e per uno dei `*_lunghezza` → la frase giusta;
- 23514 con un vincolo non nostro (`reviews_non_vuota`) → null;
- codice diverso (P0001, 23505) col nostro nome nel message → null;
- null, "", "   ", "non json", "[]" → null;
- ogni chiave di `LimitiCampi.Vincoli` compare come `add constraint <nome>` nella migrazione
  20261207010000_limiti_campi.sql (un caso per vincolo con [Theory]/MemberData, o un solo test che elenca le mancanti).

## NON TOCCARE
le migrazioni esistenti, docs/sql/2026-12-07_inviti-sicuri_in_produzione-supabase.sql, wwwroot/css/, Layout/,
handoff/PIANO.md, handoff/CODA.md, qualunque altro file di Services/ oltre a LimitiCampi.cs, il markup delle pagine.

## BUDGET DI COMPLESSITÀ
Un solo tipo nuovo (LimitiCampi). Nessuna astrazione nuova, nessun helper oltre a quelli scritti qui. Nessun
cambiamento a firme pubbliche esistenti.

## Ritorno
FATTO / DEVIAZIONI / VERIFICA / NOTE, con nel VERIFICA la riga `test rosso` del passo 1, i file creati (path) e l'esito
finale di build e test.

verifica: `mcp__synapse__diagnostics` sui file toccati, poi `mcp__synapse__build`/`test` (in un worktree con
`root=G:\Sviluppo\Eton\.unita\07-limiti-campi`); `dotnet build|test` in shell lo nega `hooks/build-via-synapse.ps1`, e
solo se il tool synapse fallisce si rilancia con `SYNAPSE_DOWN=1` davanti (PowerShell: `$env:SYNAPSE_DOWN=1;`), detto
nel resoconto.
