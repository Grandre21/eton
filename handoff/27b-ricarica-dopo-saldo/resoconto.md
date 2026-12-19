UNITÀ: 27b — ESITO: FATTO
TOCCATI:
- docs/sql/2026-12-19_conversione_in_produzione-supabase.sql → +57/−8
- docs/sql/2026-12-19_conversione-prova_in_produzione-supabase.sql → +58/−8
- docs/sql/2026-12-19_conversione-indietro_in_produzione-supabase.sql → +1/−1
- handoff/27-conversione-storico/stato-finto.sql → +15/−3
- handoff/27-conversione-storico/verifica-conversione.sql → +30/−8
- handoff/27b-ricarica-dopo-saldo/brief-implementer-1.md, brief-implementer-2.md (i brief, nuovi)

REVIEW:
review: 1 — ricariche dal saldo iniziale della Mediolanum tolte
  bug-hunter      RILIEVI: 1
  conformity      RILIEVI: 2
  threat-hunter   RILIEVI: 0
  backend-expert  RILIEVI: 4
  checker         VERDETTI: fondati 3 · infondati 0 · fuori scope 0 · non verificabili 0

review: 2 — correzioni
  bug-hunter      RILIEVI: 0
  threat-hunter   RILIEVI: 0
  conformity      non lanciato — 4 files changed, 28 insertions(+), 26 deletions(-)
  backend-expert  non lanciato — 4 files changed, 28 insertions(+), 26 deletions(-)
                  · 0 create mode · 0 dichiarazioni/endpoint
  checker         VERDETTI: risolti 5 · non risolti 0 · non verificabili 0

CONTRATTI:
- riserva: tipo nuovo 'ricarica_tolta' (tabella 'expenses', prima = la riga intera), scritto al passo 6 dello script vero/prova, prima del giro dei fondi — `perform pg_temp.cd1_riserva('ricarica_tolta', 'expenses', rec_o.id, to_jsonb(rec_o));`
- indietro: `elsif rec_r.tipo in ('spesa_tolta', 'ricarica_tolta') then` (docs/sql/2026-12-19_conversione-indietro_in_produzione-supabase.sql:56)
- esito: sezione `'tolte, ci pensa il passaggio automatico'`, voce «<fondo> <data>», prima = importo, dopo = «il passaggio automatico la rifà quel giorno» oppure «nessun passaggio automatico quel giorno: sistemala con Allinea saldo»
- controlli: «saldo Satispay = riporto del fondo − ricariche tolte − azioni», «saldo Hype = riporto del fondo − ricariche tolte»; «saldo Mediolanum invariato» com'era

ADJUDICA:
- bug-hunter BH1-1: fondato → corretto — commento ed etichetta di 04b/04c con il riporto vecchio — `select '04b saldo carta nuova Satispay = 268.20 (riporto del fondo 468.20 - azioni 200)',`
  verificato: risolto — handoff/27-conversione-storico/verifica-conversione.sql:182
- conformity CF1-1: fondato → corretto — la testa del vero non diceva le ricariche tolte — `-- saldo delle carte nuove è quello che l'app mostra oggi per i fondi (meno le azioni, per Satispay).`
  verificato: risolto — docs/sql/2026-12-19_conversione_in_produzione-supabase.sql:16
- conformity CF2-1: fondato → corretto — stesso difetto di BH1-1 — `-- Hype: riporto del fondo, ricariche 240 - spese 22.60.`
  verificato: risolto — handoff/27-conversione-storico/verifica-conversione.sql:179-188
- backend-expert BE1-1: fondato → corretto — il primo giorno settimanale scritto due volte e un join inutile con la riserva — `and q.giorno >= g.starts_on + ((g.weekday - extract(isodow from g.starts_on)::int + 7) % 7)`
  verificato: risolto — docs/sql/2026-12-19_conversione_in_produzione-supabase.sql:530
- backend-expert BE2-1: infondato — il nome della sezione «tolte, ci pensa il passaggio automatico» lo fissa il mandato parola per parola; il verdetto per riga sta nella colonna dopo — `select 'tolte, ci pensa il passaggio automatico',`
- backend-expert BE3-1: infondato — il mandato chiede che il controllo resti; dopo il giro di rimozione non può più scattare (vedi SCOSTAMENTI) — `-- Rete: dopo il giro qui sopra nessuna ricarica resta dal saldo iniziale della Mediolanum in poi.`
- backend-expert BE4-1: fondato → corretto — due rami OR da sette condizioni uguali salvo i valori — `and ((r.id = '00000000-0000-0000-0027-000000000e0e' and x.id = r.id and x.amount = 150`
  verificato: risolto — handoff/27-conversione-storico/verifica-conversione.sql:126
FUORI SCOPE: nessuno

GATE: P $D/2026-12-19_conversione-prova_in_produzione-supabase.sql > "$G/prova.txt" 2>&1; echo "prova EXIT=$?" → prova EXIT=3 (uscita voluta: «PROVA — niente è stato salvato, il database è com'era.», tre controlli ok, la sezione delle tolte con Satispay 2026-12-12 «nessun passaggio automatico quel giorno» e Hype 2026-12-19 «la rifà quel giorno»; stato finto e azioni finte rilanciati subito prima)
GATE: P $H/istantanea.sql > "$G/B.txt"; cmp -s "$G/A.txt" "$G/B.txt" && echo "A=B IDENTICHE" → A=B IDENTICHE (la prova lascia il database com'era)
GATE: P $D/2026-12-19_conversione_in_produzione-supabase.sql > "$G/vero.txt" 2>&1; echo "vero EXIT=$?" → vero EXIT=0 (tre controlli ok)
GATE: P $H/verifica-conversione.sql > "$G/V1.txt" 2>&1; echo "verifica EXIT=$?" → verifica EXIT=0
GATE: grep -c '| ok$' "$G/V1.txt"; grep -c 'KO' "$G/V1.txt" → 30 (e 0 KO; 29 della 27 più il nuovo 02g)
GATE: grep -E '02g|04b|04c' "$G/V1.txt" → 02g le ricariche dal saldo iniziale della Mediolanum in poi (e0e, e0f): sparite da expenses, in riserva come ricarica_tolta con la riga intera, senza trasferimento | ok
GATE: P $D/2026-12-19_conversione-indietro_in_produzione-supabase.sql > "$G/indietro.txt" 2>&1; echo "indietro EXIT=$?" → indietro EXIT=0 (ricarica_tolta: 2 in riserva, 2 rimesse)
GATE: P $H/istantanea.sql > "$G/C.txt"; cmp -s "$G/A.txt" "$G/C.txt" && echo "A=C IDENTICHE" → A=C IDENTICHE (l'annullamento rimette lo stato di partenza, ricariche tolte comprese)
GATE: diff <(sed -n '/^begin;/,/fine del corpo comune/p' G:/Sviluppo/Eton/docs/sql/2026-12-19_conversione-prova_in_produzione-supabase.sql) <(sed -n '/^begin;/,/fine del corpo comune/p' G:/Sviluppo/Eton/docs/sql/2026-12-19_conversione_in_produzione-supabase.sql) && echo CORPO-IDENTICO → CORPO-IDENTICO

SCOSTAMENTI:
- La sequenza GATE è stata girata due volte, dopo il brief 1 e dopo il brief 2, verde entrambe; le righe qui sopra sono della seconda. P è `docker exec -i supabase_db_Eton psql -U postgres -d postgres -v ON_ERROR_STOP=1 -f - < "$1"`, $H la cartella 27-conversione-storico, $D docs/sql, $G lo scratchpad della sessione.
- Il controllo «Una ricarica è datata dal giorno del saldo iniziale della Mediolanum in poi» resta, come chiede il mandato, ma sta dopo il giro che toglie proprio quelle ricariche, con lo stesso filtro: non può più scattare. Il mandato dice che resta «per le altre ricariche, quelle prima del saldo iniziale»: una ricarica prima del saldo iniziale non tocca il saldo di oggi della Mediolanum, quindi non c'è un caso che il controllo possa ancora fermare. Se il capo voleva un controllo diverso, va detto cosa deve fermare.
- Una ricarica tolta datata prima di oggi non viene mai rifatta dal passaggio automatico: le regole nuove partono da oggi (passo 9, nessun arretrato). L'esito la mostra col testo «sistemala con Allinea saldo». In produzione l'unica riga nota è datata oggi, 19/12, nel ritmo Hype.
- Lo stato finto usa per e0f la data 2026-12-19, cioè un giorno del ritmo Hype già scritto negli script (05/12 + 14 giorni), perché è l'unico giorno in cui il ramo «la rifà quel giorno» si può provare oggi; l'importo (120) è inventato. Rilanciata un altro giorno, la prova dirà «nessun passaggio» anche per e0f, e la verifica resta ok (02g non guarda l'esito).
- Il database locale resta con lo stato finto ricreato e la conversione annullata, come dopo l'unità 27. Docker non è stato toccato.
- Nessuna lettura né scrittura sul database di produzione.

DECISIONI DELL'UTENTE QUI: nessuna

DA RATIFICARE:
- (decisione del coordinatore, dal mandato) Le occorrenze delle ricorrenti-fondo datate dal saldo iniziale della Mediolanum in poi non diventano trasferimenti: si tolgono, con la riga intera in riserva, e ci pensa il passaggio automatico nuovo (Hype parte oggi se oggi è nel ritmo); una ricarica tolta in un giorno senza passaggio non viene sostituita e si sistema con «Allinea saldo». Raccomandazione: tenere.
- Le ricariche tolte hanno un tipo di riserva loro, 'ricarica_tolta', distinto da 'spesa_tolta': così l'esito e i controlli le riconoscono, e la verifica 02c continua a contare solo le ricariche convertite. Raccomandazione: tenere.
- «Saldo Mediolanum invariato» resta severo: se una ricarica tolta fosse stata pagata dalla Mediolanum (card_id sulla Mediolanum), toglierla alzerebbe il saldo e lo script si fermerebbe senza salvare. In produzione la riga nota ha card_id null. Raccomandazione: tenere.

SEGNALAZIONI: nessuna
NOTE: nessuna — script SQL una tantum: i fatti non ovvi stanno nei commenti degli script e in questo resoconto
COMMIT: ffe915f
