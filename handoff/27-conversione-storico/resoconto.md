UNITÀ: 27 — ESITO: FATTO
TOCCATI:
- Eton.Tests/CalcoliPassaggiTests.cs → +69/−2
- Models/CardTransferRule.cs → +2/−0
- Services/CalcoliPassaggi.cs → +22/−13
- Services/PassaggiRepository.cs → +7/−5
- Shared/PannelloPassaggio.razor → +24/−2
- supabase/migrations/20261219400000_passaggi_ogni_due_settimane.sql → +86 (nuovo)
- docs/sql/2026-12-19_passaggi-due-settimane_in_produzione-supabase.sql → +88 (nuovo, fuori elenco: vedi SCOSTAMENTI)
- docs/sql/2026-12-19_conversione-prova_in_produzione-supabase.sql → +540 (nuovo)
- docs/sql/2026-12-19_conversione_in_produzione-supabase.sql → +536 (nuovo)
- docs/sql/2026-12-19_conversione-indietro_in_produzione-supabase.sql → +107 (nuovo)
- handoff/27-conversione-storico/stato-finto.sql → +108, verifica-conversione.sql → +336, istantanea.sql → +45, pulizia.sql → +22, azioni-finte.sql → +18 (nuovi, solo dati inventati)
- handoff/27-conversione-storico/brief-implementer-1..5.md (i brief)
- handoff/analisi-2026-12-18/2026-12-19_azioni_in_produzione-supabase.sql (nuovo, escluso da git: contiene le due descrizioni vere delle azioni)

REVIEW:
review: B — cadenza ogni due settimane
  bug-hunter      RILIEVI: 0
  conformity      RILIEVI: 0
  threat-hunter   RILIEVI: 0
  backend-expert  RILIEVI: 1
  test rosso      Ogni_due_settimane_il_ritmo_parte_dalla_data_di_inizio: Eton.Tests/CalcoliPassaggiTests.cs:44:80 error CS0117: 'CardTransferRule' does not contain a definition for 'IntervalWeeks'
  test rosso      Ogni_due_settimane_da_una_data_successiva_mantiene_il_ritmo: Eton.Tests/CalcoliPassaggiTests.cs:44:80 error CS0117: 'CardTransferRule' does not contain a definition for 'IntervalWeeks'
  test rosso      Ogni_due_settimane_con_inizio_fuori_dal_giorno_parte_dal_primo_giorno_utile: Eton.Tests/CalcoliPassaggiTests.cs:44:80 error CS0117: 'CardTransferRule' does not contain a definition for 'IntervalWeeks'
  test rosso      Ogni_due_settimane_non_genera_doppioni_rigenerando: Eton.Tests/CalcoliPassaggiTests.cs:44:80 error CS0117: 'CardTransferRule' does not contain a definition for 'IntervalWeeks'
  test rosso      Cadenza_ogni_due_settimane_dice_il_giorno: Eton.Tests/CalcoliPassaggiTests.cs:44:80 error CS0117: 'CardTransferRule' does not contain a definition for 'IntervalWeeks'
  checker         VERDETTI: fondati 0 · infondati 0 · fuori scope 0 · non verificabili 0
                  ROSSO: confermati 5 · non confermati 0 · non verificabili 0

review: C — correzione BE1-1
  bug-hunter      RILIEVI: 0
  threat-hunter   RILIEVI: 0
  conformity      non lanciato — cumulativo 5 files changed, 116 insertions(+), 16 deletions(-) → 5 files changed, 124 insertions(+), 22 deletions(-)
  backend-expert  non lanciato — cumulativo 5 files changed, 116 insertions(+), 16 deletions(-) → 5 files changed, 124 insertions(+), 22 deletions(-)
                  · 0 create mode · 0 dichiarazioni/endpoint
  checker         VERDETTI: risolti 1 · non risolti 0 · non verificabili 0

review: A — script SQL
  bug-hunter      RILIEVI: 3
                  NON VERIFICABILE — per live-testing/ui-critic: nel SQL Editor di Supabase, se un'eccezione dopo un begin esplicito lascia la sessione «aborted» e se si vede solo l'ultimo risultato
  conformity      RILIEVI: 1
  threat-hunter   RILIEVI: 1
  backend-expert  RILIEVI: 3
  checker         VERDETTI: fondati 3 · infondati 0 · fuori scope 0 · non verificabili 0

review: D — correzioni
  bug-hunter      RILIEVI: 0
  conformity      RILIEVI: 0
  threat-hunter   RILIEVI: 0
  backend-expert  RILIEVI: 1
  checker         VERDETTI: risolti 6 · non risolti 0 · non verificabili 0

review: E — riporto del fondo per id
  bug-hunter      RILIEVI: 0
  threat-hunter   RILIEVI: 0
  conformity      non lanciato — 2 files changed, 10 insertions(+), 16 deletions(-)
  backend-expert  non lanciato — 2 files changed, 10 insertions(+), 16 deletions(-)
                  · 0 create mode · 0 dichiarazioni/endpoint
  checker         VERDETTI: risolti 1 · non risolti 0 · non verificabili 0

CONTRATTI:
- Models/CardTransferRule.cs:32 — `[Column("interval_weeks")] public int IntervalWeeks { get; set; } = 1;`
- Services/PassaggiRepository.cs:12 — `public sealed record DatiPassaggio(string Modo, decimal Importo, string Cadenza, int? Giorno, int? GiornoSettimana, DateTime Inizio, string? Nota, int Settimane = 1);`
- Services/CalcoliPassaggi.cs:31 — `private static int GiornoSettimanaValido(CardTransferRule r)`
- database: `card_transfer_rules.interval_weeks smallint not null default 1`, vincoli `card_transfer_rules_intervallo_valori` (1 o 2) e `card_transfer_rules_intervallo_solo_settimanale`, grant insert/update sulla colonna (supabase/migrations/20261219400000_passaggi_ogni_due_settimane.sql)

ADJUDICA:
- backend-expert BE1-1: fondato → corretto — controllo di giorno e intervallo ripetuto in Date e in Cadenza; ora un solo corpo — `private static int GiornoSettimanaValido(CardTransferRule r)`
  verificato: risolto — Services/CalcoliPassaggi.cs:56 e :130 (chiamate), :31-39 (unico corpo)
- conformity CF1-2: fondato → corretto — il brief A citava le due descrizioni vere delle azioni in un file che va nel repository pubblico; tolte, il brief rimanda all'analisi esclusa da git — brief-implementer-2.md:26
  verificato: risolto (il verdetto del checker non porta file:line)
- threat-hunter TH1-2: fondato → corretto — stesso difetto di CF1-2, stessa correzione — brief-implementer-2.md:26
- bug-hunter BH1-2: fondato → corretto — la carta nuova partiva dalla prima ricarica: spese e trasferimenti più vecchi uscivano dal saldo (CalcoliCarte.cs:219 e :225); ora il minimo fra le date, scelta del coordinatore — `select coalesce(least(`
  verificato: risolto — conversione_in_produzione-supabase.sql:303-309
- bug-hunter BH2-2: fondato → corretto — l'annullamento mostrava il riepilogo prima del commit — `commit;`
  verificato: risolto — indietro.sql:103 e :107
- bug-hunter BH3-2: fondato → corretto — current_date è in UTC; ora la data di Roma — `(now() at time zone 'Europe/Rome')::date`
  verificato: risolto — :109
- backend-expert BE1-2: fondato → corretto — spostare una ricorrente su carta-fondo chiedeva di spegnere i trigger in produzione per uno stato irraggiungibile; ora lo script si ferma — `raise exception`
  verificato: risolto — :167-168
- backend-expert BE2-2: fondato → corretto — predicati ripetuti
  verificato: risolto — :108/:113-114/:404-409
- backend-expert BE3-2: fondato → corretto — ricerche ripetute per nome
  verificato: risolto — :101
- backend-expert BE1-3: fondato → corretto — il riporto del fondo si ricavava in tre punti passando per il nome; ora per il legame fondo → carta nuova — `update pg_temp.cd1_fondi set c = v_c where fondo = rec_f.fondo;`
  verificato: risolto — G:\Sviluppo\Eton\docs\sql\2026-12-19_conversione_in_produzione-supabase.sql:315
FUORI SCOPE: nessuno

GATE: mcp__synapse__test → test: 0 failed, 696 passed, 0 skipped — 4.5s — root: G:/Sviluppo/Eton (691 di prima + 5 nuovi)
GATE: docker exec -i supabase_db_Eton psql -U postgres -d postgres -v ON_ERROR_STOP=1 -f - < G:/Sviluppo/Eton/supabase/migrations/20261219400000_passaggi_ogni_due_settimane.sql; echo "EXIT=$?" → EXIT=0 (lanciata due volte, EXIT=0 entrambe)
GATE: P $H/stato-finto.sql | tail -2 → stato finto creato | 2 | 13 | 2 | 1
GATE: P $D/2026-12-19_conversione-prova_in_produzione-supabase.sql > "$G/prova.txt" 2>&1; echo "prova EXIT=$?" → prova EXIT=3 (uscita voluta: «PROVA — niente è stato salvato, il database è com'era.», tre controlli ok)
GATE: P $H/istantanea.sql > "$G/B.txt"; cmp -s "$G/A.txt" "$G/B.txt" && echo "A=B IDENTICHE" → A=B IDENTICHE (la prova lascia il database com'era)
GATE: P $D/2026-12-19_conversione_in_produzione-supabase.sql > "$G/vero.txt" 2>&1; echo "vero EXIT=$?" → vero EXIT=0 (tre controlli ok)
GATE: grep -c '| ok$' "$G/V1.txt"; grep -c 'KO' "$G/V1.txt" → 29 (e 0 KO; la verifica comprende i controlli col ruolo dell'utente e il divieto sulle tabelle di riserva e azioni)
GATE: P $D/2026-12-19_conversione-indietro_in_produzione-supabase.sql > "$G/indietro.txt" 2>&1; echo "indietro EXIT=$?" → indietro EXIT=0
GATE: P $H/istantanea.sql > "$G/C.txt"; cmp -s "$G/A.txt" "$G/C.txt" && echo "A=C IDENTICHE" → A=C IDENTICHE (l'annullamento rimette lo stato di partenza)
GATE: diff <(sed -n '/^begin;/,/fine del corpo comune/p' G:/Sviluppo/Eton/docs/sql/2026-12-19_conversione-prova_in_produzione-supabase.sql) <(sed -n '/^begin;/,/fine del corpo comune/p' G:/Sviluppo/Eton/docs/sql/2026-12-19_conversione_in_produzione-supabase.sql) && echo CORPO-IDENTICO → CORPO-IDENTICO

SCOSTAMENTI:
- File fuori elenco: `docs/sql/2026-12-19_passaggi-due-settimane_in_produzione-supabase.sql`, copia della migration nuova con due righe d'intestazione, perché l'utente lancia in produzione dal SQL Editor (diff con la migration: IDENTICHE).
- Le descrizioni delle azioni: il mandato lasciava scegliere il modo. Lo script personale `handoff/analisi-2026-12-18/2026-12-19_azioni_in_produzione-supabase.sql` (escluso da git) crea `public.conversione_d1_azioni` (RLS attiva, nessun permesso ai ruoli dell'app); prova e vero la leggono e si fermano se manca. In locale ho usato `azioni-finte.sql` con descrizioni inventate; lo script personale non è stato lanciato da nessuna parte.
- Domanda al capo (2026-12-19, orari esatti non registrati): «saldo iniziale delle carte nuove al giorno della prima ricarica (mandato) o della spesa del fondo più vecchia?». Risposta del coordinatore (2026-12-19): «d'accordo, usa il minimo fra la prima ricarica e la prima spesa del fondo. Il saldo dopo la conversione deve coincidere col riporto del fondo di oggi, tolte le azioni, e la scheda deve mostrare tutto lo storico. Scrivila in DA RATIFICARE come scelta del coordinatore, con il motivo (`CalcoliCarte.cs:219` e `:225`), e fai che la prova mostri, per ogni carta nuova, il riporto del fondo prima e il saldo della carta dopo.» Fatto: nel minimo entra anche il primo trasferimento della carta-fondo vecchia, e la prova mostra riporto prima e saldo dopo per ogni carta nuova.
- «Ricorrenti normali su un fondo prendono la carta nuova» (mandato): in produzione non può esistere. `recurring_expenses.card_id` arriva con lo script dell'unità 25, e il database rifiuta le carte-fondo come carta di una spesa. Se una riga così c'è, lo script si ferma invece di spostarla. Lo stato finto non può contenerla: ho provato lo stop a parte, inserendo la riga a mano.
- Ordine di lancio in produzione, per chi consegna gli script: 1) gli script delle unità 23-26 (allinea-saldo compreso); 2) `2026-12-19_passaggi-due-settimane` (prima di pubblicare l'app: l'app nuova legge e scrive `interval_weeks`); 3) lo script personale delle azioni; 4) la prova; 5) il vero; l'indietro solo per annullare. Prova e vero si fermano se la conversione è già stata fatta o se mancano le migration 23-26.
- §7 NON VERIFICABILE: l'app locale punta alla produzione. Da guardare a mano dopo il lancio: nel pannello del passaggio, «Ogni: Due settimane» e la frase sotto il giorno; sulla scheda «ogni due settimane, il sabato»; le carte Satispay e Hype con le sezioni Salvadanaio e Investimenti; i trasferimenti generati; «Allinea saldo» su Satispay e Hype.
- NON VERIFICABILE (dal tracciato): il comportamento del SQL Editor di Supabase dopo l'eccezione voluta della prova. L'intestazione della prova dice che con «current transaction is aborted» basta ricaricare la pagina.
- Deviazioni degli implementer: lo stato finto usa ricariche al 27 e al 14 e date delle azioni inventate (10/11 e 17/11), scelte per non coincidere con i dati veri; un grep contro i file dell'analisi non trova coincidenze. Un `bash assembla.sh` negato dai permessi non è stato riprovato (il file è stato assemblato con cat).
- I file SQL nuovi hanno fine riga LF (.gitattributes `* text=auto eol=lf`).
- Le righe di `assistant_calls` che puntano a spese tolte perdono il riferimento (on delete set null), e l'annullamento non lo rimette.

DECISIONI DELL'UTENTE QUI: nessuna

DA RATIFICARE:
- (scelta del coordinatore) Le carte nuove partono dal giorno più vecchio fra prima ricarica, prima spesa del fondo e primo trasferimento della carta-fondo, così il saldo coincide col riporto del fondo e la scheda mostra tutto lo storico (CalcoliCarte.cs:219 e :225 contano i movimenti solo da quel giorno). Raccomandazione: tenere.
- Il fondo Hype senza carta riceve una carta archiviata collegata al fondo, altrimenti l'elenco delle carte lo mostrerebbe ancora come fondo. Raccomandazione: tenere; si toglie con lo script indietro.
- I trasferimenti che toccavano la carta-fondo vecchia passano alla carta nuova. Raccomandazione: tenere.
- Il Salvadanaio riceve i 10 € ogni lunedì (dall'analisi non si ricava il giorno). Raccomandazione: tenere, oppure cambiare il giorno dal pannello del passaggio.
- Il passaggio Hype ogni due settimane parte dalla prima data, da oggi in poi, nel ritmo 05/12 + 14 giorni, oggi compreso se è nel ritmo. Raccomandazione: tenere.
- Lo script si ferma se una ricarica è datata dal giorno del saldo iniziale della Mediolanum in poi, perché la conversione cambierebbe il saldo di oggi. Raccomandazione: tenere.
- Nel pannello, la terza voce di «Ogni» si chiama «Due settimane», con una frase che spiega da quando parte il ritmo. Raccomandazione: tenere.
- Una ricorrente normale su una carta-fondo fa fermare lo script invece di essere spostata. Raccomandazione: tenere.
- Le ricariche convertite portano la nota «Ricarica»; le azioni portano come nota la loro descrizione. Raccomandazione: tenere.

SEGNALAZIONI: nessuna
NOTE: nessuna — i fatti non ovvi sono già in una nota esistente (allinea-saldo-bloccato-prima-di-openingb) o nei commenti degli script e in questo resoconto
COMMIT: 4220372
