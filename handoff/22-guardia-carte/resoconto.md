handoff/22-guardia-carte/resoconto.md — lo scrive la sessione-unità
UNITÀ: 22 — ESITO: FATTO
TOCCATI:
- supabase/migrations/20261218000000_carte.sql → +2/−1
- handoff/19-carte/verifica-carte.sql → +2/−1
- docs/sql/2026-12-18_carte_in_produzione-supabase.sql → +3/−2
- .synapse/memory/pitfall/nelle-migration-non-usare-il-cast-regpro-37b67001.md → +12/−0 (nota dell'annotatore, §8)
REVIEW:
review:
  bug-hunter      RILIEVI: 0
  threat-hunter   RILIEVI: 0
  conformity      non lanciato — 3 files changed, 7 insertions(+), 4 deletions(-)
  backend-expert  non lanciato — 3 files changed, 7 insertions(+), 4 deletions(-)
                  · 0 create mode · 0 dichiarazioni/endpoint
  checker         nessuna istruttoria
CONTRATTI: nessun contratto fra unità. La riga corretta, testuale:
  supabase/migrations/20261218000000_carte.sql:325 `       and p.oid is distinct from to_regprocedure('public.assistant_add_expense(text,text,numeric,text,text,date)');`
  handoff/19-carte/verifica-carte.sql:86 `                   and p.oid is distinct from to_regprocedure('public.assistant_add_expense(text,text,numeric,text,text,date)'))`
ADJUDICA: nessun rilievo.
FUORI SCOPE: nessuno.
GATE: mcp__synapse__test → test: 0 failed, 641 passed, 0 skipped — 14.3s
GATE: docker exec -i supabase_db_Eton psql -U postgres -d postgres -v ON_ERROR_STOP=1 -q -At -f - → migration passata senza assistente (simulazione della produzione: begin; drop function public.assistant_add_expense; migration corretta; rollback; in un solo psql, EXIT=0. Con la migration di HEAD prima della correzione la stessa simulazione dà «ERROR: function "public.assistant_add_expense(text,text,numeric,text,text,date)" does not exist», EXIT=3: è l'errore di produzione, quindi la simulazione è fedele)
GATE: docker exec -i supabase_db_Eton psql -U postgres -d postgres -v ON_ERROR_STOP=1 -q -At -f - → script passato senza assistente (stessa simulazione con docs/sql/2026-12-18_carte_in_produzione-supabase.sql, EXIT=0)
GATE: docker exec -i supabase_db_Eton psql -U postgres -d postgres -v ON_ERROR_STOP=1 -q -f - → EXIT=0 (migration applicata sul locale normale)
GATE: docker exec -i supabase_db_Eton psql -U postgres -d postgres -v ON_ERROR_STOP=1 -At -f - → righe: 41 · ok: 41 · non ok: (verifica-carte.sql, nessuna riga diversa da ok)
SCOSTAMENTI:
- Punto 2 del mandato (altri riferimenti che in produzione potrebbero mancare): nella migration le sole occorrenze di oggetti dell'assistente sono il commento a riga 310 e la riga 325 corretta; nessun riferimento ad assistant_keys, assistant_calls né ad altri oggetti di Muse o dell'unità 11, nessun altro cast ::reg*. Gli altri oggetti da cui dipende (is_space_member, is_space_owner, spaces, expenses, recurring_expenses.is_fund, expenses.fund_id) vengono dalle migration nominate nell'intestazione. Nient'altro corretto.
- Da sapere prima del lancio in produzione (bug-hunter, non un difetto): la guardia annulla la migration se in produzione è rimasta una qualunque funzione di public eseguibile da anon; la revoca del 17 dicembre risulta lanciata (storico/docs/sql/2026-12-14_revoca-anon_in_produzione-supabase.sql). Se si fermasse lì, l'errore elenca le funzioni.
- Nota del threat-hunter: supabase/migrations/20261217000000_revoca_anon.sql riga 251 usa ancora il cast ::regprocedure, ma crea la funzione prima, quindi lì non può fallire. Non toccata (fuori perimetro).
- File fuori perimetro: la nota di memoria .synapse/memory/pitfall/nelle-migration-non-usare-il-cast-regpro-37b67001.md, scritta dall'annotatore come vuole il §8 del protocollo ed entrata nel commit.
- Docker: a prova finita l'ho spento come diceva il mandato (docker desktop stop, 18 dic verso le 20:13); subito dopo è arrivato il messaggio del capo ETON COORD 01, verbatim in parte: «Docker Desktop non partiva (file dockerInference rimasto); l'utente l'ha sistemato e ora Docker è verde, «Engine running». […] A fine prova NON spegnere Docker: lo lascia acceso l'utente.» La prova era già chiusa (Docker era partito dopo qualche minuto d'attesa); l'ho riacceso con docker desktop start (uscita 0).
DECISIONI DELL'UTENTE QUI: nessuna
DA RATIFICARE: nessuna
SEGNALAZIONI: nessuna
NOTE: nelle-migration-non-usare-il-cast-regpro-37b67001
COMMIT: 7c43870
