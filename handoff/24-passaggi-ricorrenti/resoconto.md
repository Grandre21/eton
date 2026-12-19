UNITÀ: 24 — ESITO: FATTO

TOCCATI:
- supabase/migrations/20261219100000_passaggi_ricorrenti.sql (nuovo): tabella card_transfer_rules, card_transfers.rule_id e rule_period con unicità per (regola, periodo), policy RESTRICTIVE card_transfers_insert_regola, trigger before insert sulle regole, grant per colonna, verifica finale.
- docs/sql/2026-12-19_passaggi-ricorrenti_in_produzione-supabase.sql (nuovo): copia identica della migration, prima riga «database: produzione (Supabase), da incollare nel SQL Editor di Supabase; da lanciare dopo 2026-12-19_sezioni-carte».
- handoff/24-passaggi-ricorrenti/verifica-passaggi.sql (nuovo): 50 controlli in begin/rollback, compresi i rifiuti attesi col ruolo dell'utente.
- Models/CardTransferRule.cs (nuovo), Models/CardTransfer.cs (RuleId, RulePeriod).
- Services/CalcoliPassaggi.cs (nuovo), Services/PassaggiRepository.cs (nuovo), Services/CalcoliCarte.cs (SaldoPrimaDi, DatiCarte.Passaggi), Services/CarteRepository.cs (legge le regole e genera i dovuti), Services/LimitiCampi.cs, Program.cs.
- Shared/PannelloPassaggio.razor (nuovo), Shared/SchedaCarta.razor, Pages/Budget.razor.
- Eton.Tests/CalcoliPassaggiTests.cs (nuovo, 21 test), Eton.Tests/LimitiCampiTests.cs.
- .synapse/memory: due note (vedi NOTE).
- handoff/24-passaggi-ricorrenti/brief-implementer-1..5.md.

REVIEW:
review: A — database
  bug-hunter      RILIEVI: 2
  conformity      RILIEVI: 0
  threat-hunter   RILIEVI: 0
  backend-expert  RILIEVI: 4
review: B — logica e repository
  bug-hunter      RILIEVI: 2
  conformity      RILIEVI: 4
  threat-hunter   RILIEVI: 0
  backend-expert  RILIEVI: 3
  test rosso      CalcoliPassaggiTests (tutto il file): Eton.Tests/CalcoliPassaggiTests.cs:26:104  error CS0246: The type or namespace name 'CardTransferRule' could not be found (are you missing a using directive or an assembly reference?) [Eton.Tests]
  checker         VERDETTI: fondati 7 · infondati 1 · fuori scope 0 · non verificabili 0
                  ROSSO: confermati 1 · non confermati 0 · non verificabili 0
review: C — interfaccia
  bug-hunter      RILIEVI: 4
  conformity      RILIEVI: 3
  threat-hunter   RILIEVI: 0
  backend-expert  RILIEVI: 5
                  NON VERIFICABILE — per live-testing/ui-critic: leggibilità di «−fino a 200 €» nella riga del passaggio
                  NON VERIFICABILE — per live-testing/ui-critic: aspetto delle righe disabilitate durante il ricaricamento
  checker         VERDETTI: fondati 6 · infondati 0 · fuori scope 1 · non verificabili 0
  ui-critic       non lanciato — §7 non eseguibile (l'app locale punta al database di produzione): vedi SCOSTAMENTI
review: D — correzioni dei giri A, B, C
  bug-hunter      RILIEVI: 1
  conformity      RILIEVI: 0
                  NON VERIFICABILE — per live-testing/ui-critic: resa dei select in modifica con l'opzione aggiunta per la carta assente
  threat-hunter   RILIEVI: 0
  backend-expert  RILIEVI: 2
  test rosso      Due_rabbocchi_verso_la_stessa_carta_nello_stesso_giorno_non_superano_il_tetto: Assert.Equal() Failure: Values differ Expected: 200 Actual: 400
  test rosso      Un_fisso_e_un_rabbocco_nello_stesso_giorno_il_rabbocco_vede_il_fisso: Assert.Equal() Failure: Collections differ ↓ (pos 1) Expected: <generated> [50, 150]
  checker         VERDETTI: risolti 19 · non risolti 0 · non verificabili 0
                  ROSSO: confermati 2 · non confermati 0 · non verificabili 0
  checker         VERDETTI: fondati 1 · infondati 0 · fuori scope 0 · non verificabili 0
review: E — correzioni del giro D
  bug-hunter      RILIEVI: 1
  threat-hunter   RILIEVI: 0
  conformity      non lanciato — cumulativo 11 files changed, 199 insertions(+), 115 deletions(-) → 11 files changed, 215 insertions(+), 115 deletions(-)
  backend-expert  non lanciato — cumulativo 11 files changed, 199 insertions(+), 115 deletions(-) → 11 files changed, 215 insertions(+), 115 deletions(-)
                  · 0 create mode · 1 dichiarazioni/endpoint (la stessa del giro D, nessuna nuova)
  test rosso      Un_passaggio_gia_scritto_oggi_conta_per_il_rabbocco_dello_stesso_giorno: Assert.Equal() Failure: Values differ Expected: 150 Actual:   200
  checker         VERDETTI: risolti 3 · non risolti 0 · non verificabili 0
                  ROSSO: confermati 1 · non confermati 0 · non verificabili 0
  checker         VERDETTI: fondati 1 · infondati 0 · fuori scope 0 · non verificabili 0

Misure dei giri (git diff dalla base del giro, dopo git add -N): A 3 files changed, 1054 insertions(+) · 3 create mode; B 8 files changed, 677 insertions(+), 4 deletions(-) · 4 create mode · 9 dichiarazioni; C 3 files changed, 444 insertions(+), 6 deletions(-) · 1 create mode; base dei giri D ed E `git stash create "brief ABC"` = d4888bffc2b86a034a2b40b98f46c085cb5ad144, D 11 files changed, 199 insertions(+), 115 deletions(-) · 1 dichiarazione.

CONTRATTI:
- CarteRepository ora riceve PassaggiRepository nel costruttore (registrato in Program.cs); LeggiDatiAsync genera i passaggi dovuti e li restituisce fra i trasferimenti.
- DatiCarte.Passaggi (nuovo, default vuoto); CalcoliCarte.SaldoPrimaDi(cartaId, dati, data) nuovo.
- SchedaCarta: parametro nuovo OnPassaggio (EventCallback<(CardTransferRule?, ElementReference)>).
- Database: card_transfers accetta rule_id/rule_period in insert; una riga con rule_id deve avere rule_period e una regola dello stesso spazio con le stesse carte.

ADJUDICA:
- bug-hunter A-BH1 (il database non ricontrolla una regola dopo che una carta viene archiviata): infondato — il client non genera per le regole ferme (MotivoFermo), il trigger copre l'inserimento della regola. Riverificato da me a campione: CalcoliPassaggi.Dovuti filtra `MotivoFermo(r, dati.Carte) is null`.
- bug-hunter A-BH2 (prova 31 della verifica accettava due messaggi; mancava la prova sull'autore falso): fondato → corretto, verificato: risolto — handoff/24-passaggi-ricorrenti/verifica-passaggi.sql:333
- backend-expert A-BE1 (spostare i controlli fondo/sezione su card_transfers, anche per i manuali): fuori scope → FUORI SCOPE.
- backend-expert A-BE2 (non ricreare card_transfers_insert): fondato → corretto, verificato: risolto — supabase/migrations/20261219100000_passaggi_ricorrenti.sql:224
- backend-expert A-BE3 (trigger anche su update inutile): fondato → corretto, verificato: risolto — supabase/migrations/20261219100000_passaggi_ricorrenti.sql:158
- backend-expert A-BE4 (funzione d'appoggio nella verifica SQL): fondato → non corretto, la forma della verifica è quella delle unità precedenti → FUORI SCOPE.
- bug-hunter B-BH1 (ordine di lettura regole/trasferimenti): fondato → corretto, verificato: risolto — Services/CarteRepository.cs:177
- bug-hunter B-BH2 (rabbocco che non vede i passaggi dello stesso giorno): fondato → corretto, verificato: risolto — Services/CalcoliPassaggi.cs:94
- conformity B-CF1 = backend-expert B-BE1 (ciclo mensile copiato da CalcoliRicorrenti): fondato → corretto, verificato: risolto — Services/CalcoliPassaggi.cs:37
- conformity B-CF2 (PrimoDelMese esistente): fondato → corretto, verificato: risolto — Services/CalcoliPassaggi.cs:21
- conformity B-CF3 (errore di calcolo senza Diagnostica): fondato → corretto, verificato: risolto — Services/PassaggiRepository.cs:113
- conformity B-CF4 (riga vuota fra i campi): fondato → corretto, verificato: risolto — Services/CarteRepository.cs:12
- backend-expert B-BE2 (DatiPassaggio con le carte che non si possono cambiare): fondato → corretto, verificato: risolto — Services/PassaggiRepository.cs:43
- backend-expert B-BE3 (TIPO progetto: Esito duplicato in 9 repository): → FUORI SCOPE, all'utente.
- bug-hunter C-BH1 (in modifica la carta archiviata spariva dal select): fondato → corretto, verificato: risolto — Shared/PannelloPassaggio.razor:34
- bug-hunter C-BH2 (conferma di eliminazione armata che sopravviveva alla riapertura): fondato → corretto, verificato: risolto — Shared/PannelloPassaggio.razor:142 (poi semplificato nel giro E, verificato: risolto — Shared/PannelloPassaggio.razor:142)
- bug-hunter C-BH3 (da una sezione «Verso» non proponeva la madre): checker fuori scope perché imposto dal mio brief; corretto lo stesso perché il difetto era del brief, verificato: risolto — Shared/PannelloPassaggio.razor:239
- bug-hunter C-BH4 (regola sezione→madre bloccava la modifica di regole esistenti): fondato → corretto, verificato: risolto — Shared/PannelloPassaggio.razor:213
- conformity C-CF1 = backend-expert C-BE3 (giorni della settimana duplicati): fondato → corretto, verificato: risolto — Services/CalcoliPassaggi.cs:27
- conformity C-CF2 (vincolo della nota non tradotto): fondato → corretto, verificato: risolto — Services/LimitiCampi.cs:32
- conformity C-CF3 = backend-expert C-BE5 (nome carta calcolato in due posti): fondato → corretto, verificato: risolto — Shared/SchedaCarta.razor:174
- backend-expert C-BE1 (stringhe al posto di Guid?/int nei select): fondato → corretto, verificato: risolto — Shared/PannelloPassaggio.razor:181
- backend-expert C-BE2 (TIPO progetto: classe base per i quattro pannelli): → FUORI SCOPE, all'utente.
- backend-expert C-BE4 (nome SezioneVersoMadre a doppia negazione): fondato → corretto, verificato: risolto — Shared/PannelloPassaggio.razor:212
- bug-hunter D-BH1 (passaggio già scritto oggi non contato dal rabbocco): fondato → corretto, verificato: risolto — Services/CalcoliPassaggi.cs:94
- backend-expert D-BE1 (ricerca della sezione di partenza scritta due volte): fondato → corretto, verificato: risolto — Shared/PannelloPassaggio.razor:212
- backend-expert D-BE2 (metà della chiave di conferma ridondante): fondato → corretto, verificato: risolto — Shared/PannelloPassaggio.razor:142
- bug-hunter E-BH1 (un passaggio di una regola eliminata oggi, con rule_id annullato, non conta per un rabbocco creato lo stesso giorno): fondato → non corretto (bassa; richiede eliminazione e nuova regola verso la stessa carta nello stesso giorno; rientra nel limite dichiarato «i movimenti manuali del giorno restano fuori») → FUORI SCOPE, con la correzione pronta: contare anche `t.RulePeriod is not null`.

FUORI SCOPE:
- A-BE1: i controlli «non verso una carta-fondo» e «da una sezione solo verso la madre» valgono oggi solo per le regole; spostarli su card_transfers li applicherebbe anche ai trasferimenti manuali. Decisione dell'utente.
- A-BE4: la verifica SQL ripete lo stesso blocco per ogni prova; una funzione d'appoggio la accorcerebbe, ma cambierebbe la forma usata dalle unità precedenti.
- B-BE3 (progetto): il tipo Esito è ridefinito in 9 repository; unificarlo è un lavoro a sé.
- C-BE2 (progetto): i quattro pannelli (spesa, trasferimento, carta, passaggio) ripetono apertura, fuoco ed errori; una base comune è un lavoro a sé.
- E-BH1: vedi ADJUDICA; correzione di una riga, da fare se l'utente vuole il caso coperto.

GATE: mcp__synapse__test → test: 0 failed, 672 passed, 0 skipped — 7.8s — root: G:/Sviluppo/Eton
GATE: docker exec -i supabase_db_Eton psql -U postgres -d postgres -v ON_ERROR_STOP=1 -f - < G:/Sviluppo/Eton/supabase/migrations/20261219100000_passaggi_ricorrenti.sql → DO (due volte di fila, entrambe DO)
GATE: docker exec -i supabase_db_Eton psql -U postgres -d postgres -v ON_ERROR_STOP=1 -f - < G:/Sviluppo/Eton/handoff/24-passaggi-ricorrenti/verifica-passaggi.sql 2>&1 | grep -cE '\| ok$' → 50 (50 controlli su 50, nessuna riga diversa da «ok», chiusura ROLLBACK)
GATE: diff <(tail -n +3 docs/sql/2026-12-19_passaggi-ricorrenti_in_produzione-supabase.sql) supabase/migrations/20261219100000_passaggi_ricorrenti.sql && echo IDENTICHE → IDENTICHE

SCOSTAMENTI:
- Program.cs (registrazione di PassaggiRepository) e Services/LimitiCampi.cs (traduzione del vincolo della nota) sono fuori dall'elenco esplicito del perimetro: servono al servizio nuovo e al vincolo nuovo. Eton.Tests/LimitiCampiTests.cs ora legge anche la migration nuova, altrimenti il suo test falliva.
- Database locale: la prima versione della migration aveva ricreato card_transfers_insert; per riallinearlo ho rilanciato in locale carte.sql e sezioni_carte.sql prima della migration nuova. Solo database locale.
- Docker avviato per le prove sul database locale e spento a fine lavoro (docker desktop stop).
- §7 NON VERIFICABILE: l'app locale punta al database di produzione, quindi nessuna prova nel browser che scriva dati. Restano da provare, alla sessione con l'utente dopo lo script di produzione: creare, modificare ed eliminare un passaggio dalla scheda della carta; la generazione del rabbocco (Mediolanum→Satispay fino a 200 il 13); la frase «Fermo: …» con una carta archiviata; la leggibilità di «−fino a 200 €»; l'aspetto delle righe disabilitate durante il ricaricamento; i select in modifica con una carta che non c'è più. ui-critic non lanciato per lo stesso motivo.
- Satispay e Hype oggi sono carte-fondo: finché restano tali, una regola verso di loro viene rifiutata dal database (e, se esistesse, risulterebbe «Fermo: la carta di arrivo è alimentata da un fondo»). I casi reali del mandato verso Satispay e Hype funzionano solo quando quelle carte non sono più alimentate da un fondo.
- Ordine in produzione: lo script va lanciato dopo 2026-12-19_sezioni-carte. Prima dello script l'app funziona come oggi: la lettura delle regole fallisce in silenzio e non genera nulla.
- Limite accettato: il rabbocco guarda il saldo all'inizio del giorno dovuto più i passaggi automatici dello stesso giorno; spese e trasferimenti manuali di quel giorno non contano.

DECISIONI DELL'UTENTE QUI: nessuna

DA RATIFICARE:
- Dove si configura: dalla scheda della carta (gruppo «Passaggi automatici» e pulsante «Passaggio automatico» accanto a «Trasferisci»), non dalla pagina delle spese ricorrenti. Si annulla togliendo il pulsante dalla scheda.
- Testi: titoli «Nuovo passaggio automatico» / «Passaggio automatico»; campi «Da», «Verso», «Quanto» con «Una cifra fissa» / «Riempi fino a una cifra», «Fino a», «Ogni» (Mese / Settimana), «Il giorno», «A partire dal», «Nota»; spiegazione «Si fa da solo quando è il giorno, e non conta nel mese. Con «Riempi fino a» passa solo quanto manca alla carta di arrivo per arrivare a quella cifra: se ce l'ha già, non passa niente.»; «Le carte non si cambiano: per cambiarle elimina il passaggio e creane un altro.»; «Elimina il passaggio» / «Sì, eliminalo» / «I trasferimenti già fatti restano.»; nella scheda «Verso X» / «Da X», «ogni mese, il 13» / «ogni lunedì», «fino a N €»; frasi «Fermo: …» per carta archiviata, carta-fondo, sezione verso fuori; nota dei trasferimenti generati «Automatico» o «Automatico · <nota>».
- Il rabbocco si calcola sul saldo all'inizio del giorno dovuto (più i passaggi automatici dello stesso giorno), non a fine giornata.
- I passaggi li genera qualunque membro dello spazio apra l'app, come le spese ricorrenti.
- Niente data di fine: un passaggio si ferma eliminandolo; i trasferimenti già fatti restano (rule_id annullato).
- Le carte di una regola non si cambiano dopo la creazione.
- Una regola ferma (carta archiviata) non avanza: se la carta torna attiva, genera anche i periodi arretrati.

SEGNALAZIONI: nessuna nuova. All'avvio la sessione ha riportato 10 segnalazioni aperte sulla configurazione e ~/.claude non sincronizzato (un commit da scaricare, modifiche non committate da 7 giorni): pull e commit sono gesti dell'utente.

NOTE: upsert-di-postgrest-4-4-0-ignora-le-colo-9c839821, passaggi-ricorrenti-limiti-noti-di-rabbo-4e1276d7 (il repository non è fra i trustedRepos di Synapse su questa macchina: le note non vengono richiamate in automatico finché l'utente non lo aggiunge)

COMMIT: 836dc89

COMPLETATO 836dc89
