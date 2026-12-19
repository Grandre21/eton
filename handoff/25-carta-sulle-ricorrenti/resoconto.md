UNITÀ: 25 — ESITO: FATTO

TOCCATI:
- supabase/migrations/20261219200000_carta_ricorrenti.sql (nuovo)
- docs/sql/2026-12-19_carta-ricorrenti_in_produzione-supabase.sql (nuovo, copia della migration)
- handoff/25-carta-sulle-ricorrenti/verifica-carta-ricorrenti.sql (nuovo, 32 controlli)
- Models/RecurringExpense.cs, Services/RecurringExpenseRepository.cs, Services/CalcoliRicorrenti.cs
- Services/CalcoliPassaggi.cs (solo la riga di E-BH1)
- Pages/RicorrenteEdit.razor, Pages/Ricorrenti.razor (nessun CSS toccato)
- Eton.Tests/CartaRicorrentiTests.cs (nuovo), Eton.Tests/CalcoliPassaggiTests.cs
- misura finale: 11 files changed, 1084 insertions(+), 18 deletions(-)

REVIEW (tracciato):

review: A — database (migration, copia, verifica)
  bug-hunter      RILIEVI: 2
  conformity      RILIEVI: 0
  threat-hunter   RILIEVI: 0
  backend-expert  RILIEVI: 4

review: B — modello, repository, calcoli, pagine, test
  bug-hunter      RILIEVI: 1
  conformity      RILIEVI: 2
  threat-hunter   RILIEVI: 0
  backend-expert  RILIEVI: 4
  test rosso      Un_passaggio_di_una_regola_eliminata_oggi_conta_per_il_rabbocco_dello_stesso_giorno: Eton.Tests/CalcoliPassaggiTests.cs:155 Assert.Equal() Failure: Values differ Expected: 150 Actual: 200
  test rosso      CartaRicorrentiTests (file intero): build FAILED — 9 errors; primo: Eton.Tests/CartaRicorrentiTests.cs:23:79 error CS0117: 'RecurringExpense' does not contain a definition for 'CardId'
  checker         VERDETTI: fondati 5 · infondati 0 · fuori scope 0 · non verificabili 0
                  ROSSO: confermati 2 · non confermati 0 · non verificabili 0

review: C+D — correzioni dei rilievi A e B (sezioni rifiutate a monte, ordine dei trigger letto dal catalogo, carta dopo conflitto, riuso di PagataCon, markup)
  bug-hunter      RILIEVI: 2
  conformity      RILIEVI: 1
  threat-hunter   RILIEVI: 0
  backend-expert  RILIEVI: 4
  test rosso      Una_sezione_non_e_usabile_per_una_ricorrente: Eton.Tests/CartaRicorrentiTests.cs:109 Assert.False() Failure Expected: False Actual: True
  checker         VERDETTI: risolti 11 · non risolti 0 · non verificabili 0
                  ROSSO: confermati 1 · non confermati 0 · non verificabili 0
  checker         VERDETTI: fondati 3 · infondati 0 · fuori scope 0 · non verificabili 0

review: E — correzioni dei rilievi C (prerequisiti in testa allo script, etichetta «(non usabile)», helper dei test, forme del modulo)
  bug-hunter      RILIEVI: 0
  conformity      RILIEVI: 3
  threat-hunter   RILIEVI: 0
  backend-expert  non lanciato — 4 files changed, 70 insertions(+), 17 deletions(-)
                  · 0 create mode · 0 dichiarazioni/endpoint
  checker         VERDETTI: risolti 7 · non risolti 0 · non verificabili 0
  checker         VERDETTI: fondati 2 · infondati 0 · fuori scope 1 · non verificabili 0
  checker         VERDETTI: risolti 1 · non risolti 0 · non verificabili 0
  ui-critic       non lanciato — §7 non eseguibile qui (l'app locale punta al database di produzione), vedi SCOSTAMENTI

coverage: non si lancia dentro una sessione-unità (§6).

CONTRATTI:
- recurring_expenses.card_id uuid null, FK verso cards on delete set null; vincolo recurring_expenses_carta_solo_spese
  (carta solo su spese non-fondo); trigger recurring_expenses_carta_valida che riusa public.check_expense_card().
- expenses: trigger BEFORE INSERT expenses_carta_dalla_ricorrente (handle_expense_card_from_recurring), che copia la carta
  della ricorrente solo se usabile; scatta per nome prima di expenses_carta_valida.
- C#: RecurringExpense.CardId; DatiRegola(..., Guid? Carta = null); CalcoliRicorrenti.CartaUsabile, CarteSceglibili,
  AvvisoCarta; Occorrenza porta CardId.

ADJUDICA:
- A-BH1 / A-BE1 (alta) una sezione era accettata come carta della ricorrente e la copia bloccava l'occorrenza → fondato →
  corretto, verificato: risolto (checker C+D); aperto da me su sezioni_carte.sql:157-160.
- A-BH2 / A-BE2 il controllo sull'ordine dei trigger confrontava costanti → fondato → corretto (letto da pg_trigger, prove
  14, 15, 35), verificato: risolto (checker C+D).
- A-BE3 (bit di tgtype negli script di verifica) e A-BE4 (blocco di verifica finale copiato in 4 migration): TIPO progetto
  → FUORI SCOPE, all'utente.
- B-BH1 con le carte non lette, dopo un conflitto si riscriveva la carta vecchia → fondato → corretto
  (`(conflitto ?? regola)?.CardId`), verificato: risolto (checker C+D).
- B-CF1 le frasi non riusavano PagataCon → fondato → corretto, verificato: risolto (checker C+D).
- B-CF2 / B-BE2 proprietà nel markup, annidamento → fondato → corretto, verificato: risolto (checker C+D).
- B-BE1 AvvisoCarta(Card), B-BE3 CartaDaSalvare a blocco, B-BE4 Cambiata senza termini ripetuti → fondati → corretti,
  verificato: risolto (checker C+D).
- C-BH1 (media) senza lo script delle sezioni in produzione ogni occorrenza si sarebbe bloccata → fondato → corretto
  (blocco prerequisiti in testa; provato con cards.kind rinominato in transazione annullata: «ERROR: Manca lo script
  delle sezioni delle carte…»), verificato: risolto (checker E).
- C-BH2 etichetta «(non usabile)», C-CF1 = C-BE4 helper di test col Kind, C-BE1/C-BE2/C-BE3 forme del modulo → fondati
  → corretti, verificato: risolto (checker E).
- E-CF1 (media) il controllo dei passaggi ricorrenti nei prerequisiti non era motivato nell'intestazione → fondato →
  corretto (commenti alle righe 16-17 e 28-29, copia identica), verificato: risolto — supabase/migrations/20261219200000_carta_ricorrenti.sql:16
- E-CF2 (bassa) controllo di esistenza dello schema solo in questa migration → fondato → non corretto (bassa, sotto
  soglia): resta in migration e copia, che per convenzione sono identiche; FUORI SCOPE.
- E-CF3 (bassa) Cambiata a blocco diversa dagli altri editor, ternario dell'etichetta nel markup → fuori scope (forma
  chiesta da backend-expert nel giro B; stile).
- Rilievi infondati: nessuno, quindi nessun campione dovuto.

FUORI SCOPE:
- A-BE3: gli script di verifica leggono l'ordine e il tipo dei trigger da bit numerici di pg_trigger.tgtype; servirebbe
  una funzione di supporto comune. Decisione di progetto, all'utente.
- A-BE4: il blocco di verifica finale («nessuna funzione eseguibile da anon») è copiato in quattro migration. Decisione
  di progetto, all'utente.
- E-CF2: il controllo dei prerequisiti è l'unico nelle migration; se diventa la regola, andrebbe esteso agli altri script
  incollati a mano.

GATE: mcp__synapse__test → test: 0 failed, 683 passed, 0 skipped — 5.7s — root: G:/Sviluppo/Eton
GATE: docker exec -i supabase_db_Eton psql -U postgres -d postgres -v ON_ERROR_STOP=1 -f - < G:/Sviluppo/Eton/supabase/migrations/20261219200000_carta_ricorrenti.sql → EXIT=0 (lanciato due volte di seguito, entrambe EXIT=0)
GATE: docker exec -i supabase_db_Eton psql -U postgres -d postgres -v ON_ERROR_STOP=1 -f - < G:/Sviluppo/Eton/handoff/25-carta-sulle-ricorrenti/verifica-carta-ricorrenti.sql 2>&1 | grep -cE '\| ok$' → 32 (32 controlli su 32)
GATE: diff <(tail -n +3 G:/Sviluppo/Eton/docs/sql/2026-12-19_carta-ricorrenti_in_produzione-supabase.sql) G:/Sviluppo/Eton/supabase/migrations/20261219200000_carta_ricorrenti.sql && echo IDENTICHE → IDENTICHE

SCOSTAMENTI:
- Ordine di pubblicazione: l'app nuova scrive la carta sulle ricorrenti, quindi lo script di produzione va lanciato
  PRIMA di pubblicarla, altrimenti creare o salvare una ricorrente fallisce. Il client già pubblicato invece funziona
  anche con lo script lanciato.
- Lo script dipende anche dalle sezioni delle carte e dai passaggi ricorrenti: in testa c'è un controllo che si ferma con
  un messaggio chiaro se mancano (la riga 1 della copia dice già «dopo 2026-12-19_passaggi-ricorrenti»).
- Hype e Satispay oggi sono carte collegate a un fondo: finché l'unità 27 non le converte, una ricorrente non può
  usarle (il database la rifiuta e il modulo non le propone).
- Le ricorrenti create dal pannello di segnatura di una spesa (Shared/SegnaSpesa, PannelloSpesa) nascono senza carta:
  la carta si sceglie poi nel modulo della ricorrente.
- Il saldo della carta scende quando l'occorrenza viene scritta (materializzazione), non quando è solo prevista.
- Domanda/risposta col CAPO, mittente CAPO (local_60dd27d5…), a lavoro in corso: impedire a monte le sezioni come carta
  di una ricorrente, nel database e nel modulo, con una riga di rifiuto atteso nella verifica. Fatto insieme alla
  correzione di A-BH1 (prove 14, 15, 35); la scelta è in DA RATIFICARE.
- Docker acceso da me con `docker desktop start` per le prove sul Supabase locale e spento a fine prova con
  `docker desktop stop`. L'errore «dockerInference» non è comparso.
- §7 NON VERIFICABILE in questa unità: l'app locale punta al database di produzione e la prova scriverebbe dati.
  Da provare nella sessione con l'utente: scegliere la carta nel modulo di una ricorrente nuova, esistente, a piano e
  Bloccata; campo nascosto per entrate e fondi; una carta archiviata mostrata come «Nome (archiviata)» con l'avviso
  sotto; la riga della pagina Ricorrenti col nome della carta o l'avviso (testo lungo che va a capo); un'occorrenza
  generata che eredita la carta; «Nessuna: i tuoi soldi» che toglie la carta. ui-critic non lanciato per lo stesso
  motivo.
- Nessun file fuori perimetro.

DECISIONI DELL'UTENTE QUI: nessuna (nessun messaggio dell'utente in questa sessione).

DA RATIFICARE:
- Carta della ricorrente non più usabile (archiviata, collegata a un fondo, diventata sezione) al momento in cui nasce
  l'occorrenza: l'occorrenza nasce senza carta, non sulla carta principale. Raccomandazione: tenerla, nessuna spesa si
  perde e non si addebita una carta a caso. Si annulla cambiando la funzione handle_expense_card_from_recurring.
- Scelta del CAPO: le sezioni di una carta non si possono scegliere su una ricorrente (rifiuto nel database e assenza
  dal modulo). Si annulla togliendo il controllo sul tipo.
- Testi nuovi: «Pagata con», «Nessuna: i tuoi soldi», «Nome (archiviata)», «Nome (non usabile)», e gli avvisi del tipo
  ««X» è archiviata: le spese nascono senza carta». Si cambiano in RicorrenteEdit.razor e CalcoliRicorrenti.cs.
- La spesa prevista (non ancora scritta) mostra la carta della ricorrente anche se archiviata; quella scritta no.
- Il controllo della carta di una ricorrente riusa quello della spesa singola, quindi il messaggio d'errore su una carta
  collegata a un fondo è lo stesso della spesa.

SEGNALAZIONI: nessuna nuova. All'avvio c'erano 10 segnalazioni aperte sulla configurazione e ~/.claude non sincronizzato
(un pull e dei commit che spettano all'utente); 4 decisioni da ratificare in PIANO.

NOTE: nessuna — i fatti non ovvi stanno già nei commenti della migration e nella nota esistente su CalcoliPassaggi.

COMMIT: 3bd30b7 (lavoro); questo resoconto nel commit successivo «unita 25: esito». Non pushato: lo gestisce il
coordinatore.

COMPLETATO 3bd30b7
