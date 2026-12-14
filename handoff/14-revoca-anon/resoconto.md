UNITÀ: 14 — ESITO: FATTO
TOCCATI:
- supabase/migrations/20261217000000_revoca_anon.sql → +256/−0 (nuovo)
- supabase/verifica-revoca-anon.sql → +194/−0 (nuovo)
- supabase/verifica-accesso-assistente.sql → +5/−11 (sezione 1c: atteso 1 riga invece di 16)
- docs/sql/2026-12-14_revoca-anon_in_produzione-supabase.sql → +265/−0 (nuovo)
- docs/superpowers/specs/2026-11-12-analisi-sicurezza.md → +31/−1
- Eton.Tests/PrivilegiInsertTests.cs → +1/−1 (fuori perimetro, autorizzato dal capo: vedi SCOSTAMENTI)
- .synapse/memory/pitfall/anon-esegue-16-funzioni-di-public-per-i--8bd32cdb.md → +2/−1 (ritirata: non più vera)
- .synapse/memory/pitfall/privilegiinserttests-lancia-su-ogni-gran-099f2f29.md, revocare-execute-a-una-funzione-usata-in-4be2e164.md → nuove (annotatore, §8)
- handoff/14-revoca-anon/brief-implementer-1.md, -2.md, -3.md → nuovi
REVIEW:
review: migration 12 e 13 (mandato: solo threat-hunter, senza modificarle)
  threat-hunter   RILIEVI: 1
review: brief 1 — migration, verifica, sezione 1c
  bug-hunter      RILIEVI: 1
  conformity      RILIEVI: 1
  threat-hunter   RILIEVI: 0
  backend-expert  RILIEVI: 3
  checker         VERDETTI: fondati 2 · infondati 0 · fuori scope 0 · non verificabili 0
  checker         VERDETTI: risolti 5 · non risolti 0 · non verificabili 0
review: brief 2 — default per le funzioni future, correzioni, script di produzione
  bug-hunter      RILIEVI: 1
  conformity      RILIEVI: 0
  threat-hunter   RILIEVI: 0
  backend-expert  RILIEVI: 3
  checker         VERDETTI: fondati 1 · infondati 0 · fuori scope 0 · non verificabili 0
review: brief 3 — ultime correzioni
  bug-hunter      RILIEVI: 0
  conformity      non lanciato — 2 files changed, 9 insertions(+), 8 deletions(-)
  threat-hunter   RILIEVI: 0
  backend-expert  non lanciato — 2 files changed, 9 insertions(+), 8 deletions(-)
                  · 0 create mode · 0 dichiarazioni/endpoint
  checker         VERDETTI: risolti 3 · non risolti 0 · non verificabili 0
CONTRATTI:
- supabase/migrations/20261217000000_revoca_anon.sql:29-38 `create or replace function public.assistant_add_expense(p_key text, p_request_id text, p_amount numeric, p_description text, p_category text, p_spent_on date default null) returns jsonb language plpgsql security definer volatile` — firma identica al contratto (stessi nomi, tipi, default e ritorno); due rifiuti nuovi, entrambi errcode 22023: «descrizione non valida: da 1 a 200 caratteri», «categoria non valida: da 1 a 40 caratteri».
ADJUDICA:
- threat-hunter TH1: fondato → corretto — sulla migration 12: expense_categories_tetto (BEFORE INSERT, security definer) scatta prima della with check, e a un non membro rivelava con il messaggio del tetto che uno spazio altrui esiste ed è pieno — 20261215000000_categorie_personali.sql:56 `perform 1 from spaces where id = new.space_id for update;`. Corretto nella migration nuova (le vecchie non si toccano), aperto e letto da me.
  verificato: risolto — supabase/verifica-revoca-anon.sql sezione 6: il non membro riceve `new row violates row-level security policy for table "expense_categories"`, il membro alla 51a il messaggio del tetto (esito dell'implementer; rilanciato da me: 11 errori su 11)
- bug-hunter BH1: fondato → corretto — service_role perdeva EXECUTE su campi_entro_dimensione, che sta nel vincolo collections_campo_dimensione: un insert come service_role falliva (provato dal checker) — migration:176 `revoke all on function public.campi_entro_dimensione(jsonb) from public, anon;`
  verificato: risolto — supabase/migrations/20261217000000_revoca_anon.sql:179
- conformity CF1: fondato → corretto — la verifica non chiudeva con la riga «QUESTO SCRIPT DEVE PRODURRE ESATTAMENTE N ERRORI» — verifica-revoca-anon.sql:173 `\echo '=== FINE. Riepilogo di cosa doveva succedere ==='`
  verificato: risolto — supabase/verifica-revoca-anon.sql:194
- backend-expert BE1: fondato → corretto — condizioni del passo 4b ridondanti, forma diversa dal passo 2 — migration:91 `if p_description is null or length(btrim(p_description)) not between 1 and 200 or length(p_description) > 200 then`
  verificato: risolto — supabase/migrations/20261217000000_revoca_anon.sql:91
- backend-expert BE2: fondato → corretto — commento posizionale «le prime sei» su un blocco unico di 30 righe — migration:162 `-- Chiamate dall'app o dentro policy e vincoli: authenticated sì, anon e PUBLIC no. Le prime sei`
  verificato: risolto — supabase/migrations/20261217000000_revoca_anon.sql:164
- backend-expert BE3: fondato → corretto — atteso della sezione 4 in ordine diverso dall'output — verifica:87 `\echo '=== 4. I trigger scattano senza EXECUTE (atteso: setup 2 utenti; poi 1 riga inserita, 1 aggiornata, profili 1) ==='`
  verificato: risolto — supabase/verifica-revoca-anon.sql:100
- bug-hunter BH1-2: fondato → corretto — il pattern del test accettava qualunque `alter default privileges`, anche sulle tabelle, che così sfuggivano al controllo — PrivilegiInsertTests.cs:24 `...|alter\s+default\s+privileges\s)";`
  verificato: risolto — Eton.Tests/PrivilegiInsertTests.cs:24
- backend-expert BE1-2: infondato — proponeva di spostare il corpo nuovo del tetto nello script di produzione della 12 e togliere il «va rilanciato»: lo script della 12 smetterebbe di essere la copia della sua migration, e per l'assistente (lo script di produzione della migration 11 non esiste ancora) il rilancio resterebbe comunque necessario; la forma condizionale è quella che regge qualunque ordine di lancio — docs/sql/2026-12-14_revoca-anon_in_produzione-supabase.sql:22 `-- l'app usa oggi. VA RILANCIATO dopo ognuno degli script delle unità 11 (assistente), 12`
- backend-expert BE2-2: fondato → corretto — grant a service_role pilotato da un confronto su stringa dentro il ciclo — docs/sql:220 `if r.firma = 'public.campi_entro_dimensione(jsonb)' then`
  verificato: risolto — docs/sql/2026-12-14_revoca-anon_in_produzione-supabase.sql:232
- backend-expert BE3-2: fondato → corretto — criteri diversi per le due ridefinizioni (tabella contro funzione) — docs/sql:42 `if to_regclass('public.assistant_keys') is not null then`
  verificato: risolto — docs/sql/2026-12-14_revoca-anon_in_produzione-supabase.sql:42
Riverificati da me: la migration intera e lo script di produzione (sicurezza e dati), TH1 sul codice della migration 12; l'unico infondato (BE1-2) è una mia decisione motivata qui sopra.
FUORI SCOPE:
- Osservazione di threat-hunter sulla migration 12, non un rilievo: rename_expense_category permette a chi ha creato una categoria di rinominare il campo category anche di spese e ricorrenti di altri membri dello stesso spazio, che la policy di update consentirebbe solo al pagante o al proprietario. Dichiarato nella migration 12 (righe 87-88, 129-130), resta dentro lo spazio: è una decisione di prodotto per l'utente.
- Possibile rischio non verificabile da qui: se la produzione avesse un'estensione installata nello schema public, le sue funzioni resterebbero aperte ad anon senza che la guardia lo veda (le migration installano le estensioni nello schema extensions). La select finale dello script di produzione mostra comunque l'elenco.
GATE: build: succeeded — 0 errors, 4 warnings — 4.5s — root: G:/Sviluppo/Eton/.unita/14-revoca-anon
GATE: test: 0 failed, 574 passed, 0 skipped — 7.4s — root: G:/Sviluppo/Eton/.unita/14-revoca-anon
GATE: supabase db reset 2>&1 | grep Finished → Finished supabase db reset on branch main.
GATE: docker exec -i supabase_db_Eton psql -U postgres -d postgres -f - < "$f" 2>&1 | grep -c 'ERROR:' → supabase/verifica-revoca-anon.sql → ERROR: 11 (ESATTAMENTE 11) (con un reset prima di ogni script; gli altri: accesso-assistente 20/20, budget-periodo 4/4, categorie-personali 17/17, fondi 8/8, rls-budget 14/14, rls-rate-entrate 11/11, rls-ricorrenti 10/10, rls-spese 7/7; senza totale dichiarato rls-collezioni 9, rls-note 8, rls-recensioni 11, rls-voto-al-buio 1, rls 13, tutti di tipo atteso: gli unici «permission denied for function» sono review_counts e delete_my_account chiamate da anon, già previsti da quegli script)
GATE: docker exec -i supabase_db_Eton psql -U postgres -d postgres -f - < docs/sql/2026-12-14_revoca-anon_in_produzione-supabase.sql 2>&1 | grep -E 'ERROR|rows\)|\| t ' → (29 rows) (nessun ERROR; unica riga anon t: assistant_add_expense; lanciato tre volte di fila sul locale, poi reset finale)
SCOSTAMENTI:
- Domanda al capo, inviata alle 21:4x circa del 2026-12-14 (prima dell'ora letta alle 21:47), risposta arrivata alle 21:47: «il default per le funzioni future richiede di aggiungere `alter default privileges` a una migration, che il test Eton.Tests/PrivilegiInsertTests.cs rifiuta; allargo il perimetro a una riga del test (A) o rinuncio al default (B)?». Risposta di ETON COORD 01: «(A). Perimetro allargato a Eton.Tests/PrivilegiInsertTests.cs, solo per aggiungere a PatternNonPertinente l'alternativa per `alter default privileges`; il resto del test resta invariato. Metti il default nella migration nuova e nello script di produzione. Nella sezione di verifica aggiungi un caso: una funzione creata dopo la migration nasce non eseguibile da anon e da authenticated. Nel resoconto scrivi in DA RATIFICARE che, da qui in poi, ogni funzione chiamata dall'app richiede un grant esplicito.» Il caso di verifica l'ho fatto (sezione 2b): è la prova del default stesso, non lavoro nuovo.
- File fuori perimetro: Eton.Tests/PrivilegiInsertTests.cs (una riga, autorizzato dal capo come sopra); le tre note in .synapse/memory (§8 del protocollo).
- Lo script di produzione NON è la copia della migration: in produzione mancano le migration 11, 12 e 13, e una copia fallirebbe. È condizionale (salta le funzioni che non trovano) e va rilanciato dopo ciascuno degli script di quelle unità.
- Docker e Supabase locale erano già accesi; lasciati accesi, database ripulito con l'ultimo reset.
DECISIONI DELL'UTENTE QUI: nessuna
DA RATIFICARE:
- Da qui in poi ogni funzione nuova creata dal ruolo postgres nasce eseguibile dal solo proprietario: ogni funzione che l'app chiama vuole un `grant execute ... to authenticated` esplicito nella sua migration (scelta del capo). Raccomandazione: tenere. Si annulla con `alter default privileges for role postgres grant execute on functions to public;`.
- service_role non esegue più le funzioni di public, tranne campi_entro_dimensione (sta in un vincolo di collections); prima le eseguiva tramite PUBLIC. L'app non lo usa. Raccomandazione: tenere. Si annulla con un grant per funzione.
- Lo script di produzione è condizionale e va rilanciato dopo gli script delle unità 11, 12 e 13 (per l'11: rimetterebbe la versione dell'assistente senza la validazione). Raccomandazione: lanciarlo subito, e di nuovo in coda a ciascuno di quegli script.
- Il tetto delle categorie salta il controllo per un utente autenticato non membro (che la policy rifiuta subito dopo); con auth.uid() nullo (postgres, funzioni definer) il tetto vale. Raccomandazione: tenere.
SEGNALAZIONI: nessuna
NOTE: privilegiinserttests-lancia-su-ogni-gran-099f2f29, revocare-execute-a-una-funzione-usata-in-4be2e164 (ritirata: anon-esegue-16-funzioni-di-public-per-i--8bd32cdb; il repo non è fra i trustedRepos di Synapse su questo PC, quindi le note non vengono richiamate in automatico)
COMMIT: d26cf37
