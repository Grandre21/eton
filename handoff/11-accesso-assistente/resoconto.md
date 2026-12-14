UNITÀ: 11 — ESITO: FATTO
TOCCATI:
- supabase/migrations/20261214000000_accesso_assistente.sql → +191/−0 (nuovo)
- supabase/verifica-accesso-assistente.sql → +440/−0 (nuovo)
- docs/sql/2026-12-14_chiave-assistente_in_produzione-supabase.sql → +56/−0 (nuovo)
- docs/superpowers/specs/2026-11-12-analisi-sicurezza.md → +25/−0
- .synapse/memory/pitfall/anon-esegue-16-funzioni-di-public-per-i--8bd32cdb.md → nuovo (nota dell'annotatore, §8)
- handoff/11-accesso-assistente/brief-implementer-1.md, brief-implementer-2.md → nuovi
REVIEW:
review: brief 1 — migration, verifica, script della chiave
  bug-hunter      RILIEVI: 0
                  NON VERIFICABILE — per live-testing: lo SQL Editor web mostra solo il risultato dell'ultima istruzione, e lo script della chiave finiva con commit
  conformity      RILIEVI: 1
  threat-hunter   RILIEVI: 0
  backend-expert  RILIEVI: 5
  checker         VERDETTI: fondati 0 · infondati 1 · fuori scope 0 · non verificabili 0
review: brief 2 — correzioni dopo la review
  bug-hunter      RILIEVI: 0
  conformity      RILIEVI: 0
  threat-hunter   RILIEVI: 0
  backend-expert  non lanciato — 3 files changed, 32 insertions(+), 53 deletions(-)
                  · 0 create mode · 0 dichiarazioni/endpoint
  checker         VERDETTI: risolti 5 · non risolti 0 · non verificabili 0
CONTRATTI: nessuno (mandato: CONTRATTI nessuno). Firma esposta, per chi collegherà l'assistente:
  supabase/migrations/20261214000000_accesso_assistente.sql:85 `create or replace function public.assistant_add_expense(p_key text, p_request_id text, p_amount numeric, p_description text, p_category text, p_spent_on date default null) returns jsonb` — risposta `{"esito":"creata"|"gia_registrata","spesa":<uuid|null>}`; chiave rifiutata: errore 28000 «chiave non valida».
ADJUDICA:
- conformity CF1: infondato — la prima riga dichiara lo SQL Editor web, ed è la regola della memoria dell'utente (su Eton la produzione si lancia dal web, non da DBeaver) — `-- Database: postgres del progetto Supabase di produzione · Dove: SQL Editor di Supabase (sito web)` (riverificato dal checker: infondato)
- backend-expert BE1: fondato → corretto — messaggi di importo e tetto con 500 e 30 letterali, duplicati delle costanti — migration:141 `raise exception 'importo non valido: deve essere fra 0,01 e % euro, con al massimo due decimali', c_importo_max`
  verificato: risolto — supabase/migrations/20261214000000_accesso_assistente.sql:141 e :158
- backend-expert BE2: fondato → corretto — sezione 1b con cinque blocchi copiati — verifica:54 `from (values ('anon', 'assistant_keys'),`
  verificato: risolto — supabase/verifica-accesso-assistente.sql:54
- backend-expert BE3: fuori scope — TIPO progetto: la cerimonia begin/set local role/commit è la convenzione di tutti gli 11 script di verifica; cambiarla è una decisione per tutti, non di questa unità — `set local role anon;`
- backend-expert BE4: fondato → corretto — id della chiave ricalcolato due volte, spesa_r1 in forma annidata — verifica:124 `select id as kid_alice from public.assistant_keys where key_hash = extensions.digest(:'k_alice', 'sha256') \gset`
  verificato: risolto — supabase/verifica-accesso-assistente.sql:124 e :136
- backend-expert BE5: fondato → corretto — begin/guardia/commit attorno a una sola istruzione; unito al dubbio di bug-hunter: con commit come ultima istruzione lo SQL Editor web poteva non mostrare il segreto (chiave creata e irrecuperabile). Ora una sola istruzione, il resto commentato — docs/sql:27 `with persona as (`
  verificato: risolto — docs/sql/2026-12-14_chiave-assistente_in_produzione-supabase.sql:27-43
- (mio, nessun agente) messaggio della data «non nel futuro» mentre accetta domani → corretto in «al più 31 giorni fa e al più domani»; verificato: risolto — migration:150
Riverificati da me a campione: CF1 (infondato) letto sulla nota di memoria; la migration intera letta da me (tocca sicurezza e dati).
FUORI SCOPE:
- backend-expert BE3 (TIPO progetto, va all'utente): negli script di verifica ogni chiamata ha tre righe di cerimonia (begin, set local role, commit); 297 occorrenze in 11 script. Proposta del revisore: impostare il ruolo una volta per sezione; costo: un reset role dimenticato fa girare come anon i controlli successivi. Raccomandazione: lasciare com'è.
- Fuori dal diff, visto dall'implementer e da threat-hunter: anon può eseguire 15 funzioni già esistenti di public (le 5 booleane note, 9 funzioni trigger handle_*, campi_entro_dimensione), perché Supabase concede l'esecuzione per default e le migration vecchie non la revocano. Le trigger non si chiamano utilmente da fuori; da chiudere in una migration a parte, se l'utente vuole.
- Residuo di threat-hunter, non contato: se l'assistente manda una spesa con dati che violano i vincoli, l'errore di Postgres riporta la riga rifiutata, con l'id dello spazio e della persona titolare della chiave (suoi; non danno accesso). Si toglie validando description e category nella funzione prima dell'insert.
GATE: test: 0 failed, 520 passed, 0 skipped — 6.8s — root: G:/Sviluppo/Eton/.unita/11-accesso-assistente
GATE: build: succeeded — 0 errors, 4 warnings — 2.7s — root: G:/Sviluppo/Eton/.unita/11-accesso-assistente
GATE: supabase db reset 2>&1 | tail -3 → Finished supabase db reset on branch main. (migration del worktree applicata; «main» è l'etichetta del CLI)
GATE: docker exec -i supabase_db_Eton psql -U postgres -d postgres -f - < /g/Sviluppo/Eton/.unita/11-accesso-assistente/supabase/verifica-accesso-assistente.sql → 20 (righe ERROR: contate con grep, attese 20; occorrenze di eton_ak_ nell'output: 0)
  Esiti per sezione (dall'output): 1a anon t, authenticated f · 1b anon e authenticated senza privilegi sulle tabelle (5 righe f) · 4 NOTICE coppie distinte: 1, coppia: 28000 chiave non valida, nessuna scrittura · 5 quattro ERRORI «importo non valido … 500 euro», 500.00 creata · 6 otto ERRORI (description vuota e lunga, category lunga e null, request_id null e lungo, data +2 e −32), −31 creata · 7 doppione dopo cancellazione → gia_registrata, spesa null · 8 doppione dopo correzione → gia_registrata, importo corretto intatto · 9 la 31a → ERRORE «tetto giornaliero raggiunto: al massimo 30 spese al giorno per chiave», doppione al tetto → gia_registrata · 10 cinque ERRORI permission denied (assistant_keys, assistant_calls, expenses ×2, funzione per authenticated) · 11 membro rimosso: chiave in cascata, ERRORE chiave non valida · 12 spazio eliminato: chiave e registro 0 · 13 account eliminato: chiave e registro 0, ERRORE chiave non valida.
  Script della chiave provato in locale dall'implementer con utente finto e output mascherato: una riga col segreto, l'impronta corrisponde, la chiamata come anon con quel segreto risponde creata; email inesistente → zero righe. Database locale ripulito con un ultimo reset.
SCOSTAMENTI:
- `.synapse/memory/pitfall/anon-esegue-16-funzioni-di-public-per-i--8bd32cdb.md` è fuori dal PERIMETRO: è la nota di memoria dell'annotatore, che il §8 del protocollo fa entrare nel commit.
- Supabase locale: era già avviato quando l'unità è partita (non da me); l'ho usato e lasciato acceso, Docker non l'ho toccato.
- Synapse: alias postgres-locale punta a 54321 mentre il locale usa 55322; non usato, verifiche con docker exec.
- Nessuna domanda al capo.
DECISIONI DELL'UTENTE QUI: nessuna
DA RATIFICARE:
- Le chiavi possono essere legate anche a uno spazio condiviso (la funzione non impone il Personale): serve per lo «spazio di prova con dati finti» dell'esito; lo script della chiave crea solo chiavi sul Personale. Raccomandazione: tenere così. Si annulla aggiungendo `and space_is_personal(k.space_id)` alla ricerca della chiave.
- Date ammesse: da 31 giorni fa a domani (fuso di Roma). Raccomandazione: tenere. Si cambia in una riga della funzione.
- Il registro conta solo le scritture accettate (i rifiuti sono errori e non lasciano traccia), e il tetto conta anche le voci poi cancellate. Raccomandazione: tenere.
- La funzione è eseguibile da anon e non da authenticated (una persona collegata non usa la chiave dell'assistente). Raccomandazione: tenere.
- Il request_id (id della voce scelto dall'assistente, 1-100 caratteri) è obbligatorio: senza, i doppioni non si possono riconoscere. Da dire a chi collegherà l'assistente.
SEGNALAZIONI: nessuna
NOTE: anon-esegue-16-funzioni-di-public-per-i--8bd32cdb
COMMIT: 888ff46
