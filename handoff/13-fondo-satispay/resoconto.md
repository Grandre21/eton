UNITÀ: 13 — ESITO: FATTO

TOCCATI:
- .synapse/memory/fact/una-spesa-con-fund-id-non-conta-nel-mese-971d6d4e.md → +12/−0 (nuovo)
- .synapse/memory/pitfall/ogni-nuova-propriet-di-expense-va-aggiun-462b9412.md → +12/−0 (nuovo)
- Eton.Tests/CalcoliBudgetTests.cs → +9/−0
- Eton.Tests/CalcoliFondoTests.cs → +186/−0 (nuovo)
- Eton.Tests/CalcoliSpeseTests.cs → +39/−0
- Eton.Tests/RecurringExpenseRepositoryTests.cs → +7/−0
- Eton.Tests/TabellaSpeseTests.cs → +16/−0
- Models/Expense.cs → +6/−0
- Models/RecurringExpense.cs → +3/−0
- Pages/RicorrenteEdit.razor → +139/−4
- Pages/Ricorrenti.razor → +5/−0
- Pages/SpesaEdit.razor → +72/−2
- Pages/Spese.razor → +5/−0
- Pages/SpeseTabella.razor → +2/−2
- Services/CalcoliBudget.cs → +1/−1 (solo commento)
- Services/CalcoliFondo.cs → +66/−0 (nuovo)
- Services/CalcoliSpese.cs → +8/−4
- Services/ExpenseRepository.cs → +27/−3
- Services/RecurringExpenseRepository.cs → +5/−2
- Services/TabellaSpese.cs → +1/−1
- Shared/PannelloSpesa.razor → +59/−1
- docs/sql/2026-12-14_fondi_in_produzione-supabase.sql → +105/−0 (nuovo)
- supabase/migrations/20261216100000_fondi.sql → +84/−0 (nuovo)
- supabase/verifica-fondi.sql → +262/−0 (nuovo)
- handoff/13-fondo-satispay/brief-implementer-1..6.md → +72, +78, +76, +27, +22, +27 (nuovi)
  (totale: 30 files changed, 1433 insertions(+), 20 deletions(-))

REVIEW:
review: brief 1 — migration, verifica e script di produzione
  bug-hunter      RILIEVI: 1
  conformity      RILIEVI: 0
  threat-hunter   RILIEVI: 1
  backend-expert  RILIEVI: 1
  checker         VERDETTI: fondati 1 · infondati 0 · fuori scope 0 · non verificabili 0

review: brief 4 — FK on delete set null (correzione di BH1)
  checker         VERDETTI: risolti 1 · non risolti 0 · non verificabili 0

review: brief 2 — modelli, calcoli, repository, test
  bug-hunter      RILIEVI: 1
  conformity      RILIEVI: 0
  threat-hunter   RILIEVI: 1
  backend-expert  RILIEVI: 2
  test rosso      Una_spesa_dal_fondo_non_entra_nel_totale_ne_nelle_categorie: Eton.Tests/CalcoliSpeseTests.cs:87:18 error CS1061: 'Expense' does not contain a definition for 'FundId'
  test rosso      Una_spesa_dal_fondo_non_entra_nel_mese_precedente: Eton.Tests/CalcoliSpeseTests.cs:100:18 error CS1061: 'Expense' does not contain a definition for 'FundId'
  test rosso      Il_bilancio_della_tabella_esclude_le_spese_dal_fondo: Eton.Tests/CalcoliSpeseTests.cs:112:18 error CS1061: 'Expense' does not contain a definition for 'FundId'
  test rosso      Lo_speso_del_budget_esclude_le_spese_dal_fondo: Eton.Tests/CalcoliBudgetTests.cs:33:18 error CS1061: 'Expense' does not contain a definition for 'FundId'
  test rosso      NuovaRegola_porta_il_fondo: Eton.Tests/RecurringExpenseRepositoryTests.cs:55:89 error CS0117: 'DatiRegola' does not contain a definition for 'Fondo'
  test rosso      CalcoliFondoTests (12 test): Eton.Tests/CalcoliFondoTests.cs:31:21 error CS0103: The name 'CalcoliFondo' does not exist in the current context
  checker         VERDETTI: fondati 1 · infondati 0 · fuori scope 0 · non verificabili 0
                  ROSSO: confermati 6 · non confermati 0 · non verificabili 0

review: brief 5 — correzioni del brief 2
  test rosso      Una_modifica_di_cella_tiene_il_fondo: Eton.Tests/TabellaSpeseTests.cs:235 … Assert.Equal() Failure: Values differ Expected: efafa206-… Actual: null
  checker         VERDETTI: risolti 1 · non risolti 0 · non verificabili 0
                  ROSSO: confermati 1 · non confermati 0 · non verificabili 0

review: brief 3 — pagine e componenti
  bug-hunter      RILIEVI: 1
                  NON VERIFICABILE — per live-testing/ui-critic: la resa di `<select>` dentro `div.campi-spesa` (altezza 48px, etichetta `etichetta-campo`) e del markup `ul.barre-categorie` con il `div.azioni` dentro il `li` nella sezione del fondo
  conformity      RILIEVI: 1
  threat-hunter   RILIEVI: 0
  backend-expert  RILIEVI: 4
                  NON VERIFICABILE — per live-testing/ui-critic: con `Guid? fondoScelto` … che il `<select>` torni su «I tuoi soldi…»
  checker         VERDETTI: fondati 1 · infondati 1 · fuori scope 0 · non verificabili 0
  live-testing    non lanciato — §7 alla sessione con l'utente (GATE del mandato)
  ui-critic       non lanciato — §7 alla sessione con l'utente (dovuto dopo live-testing: c'è un metro, SPECIFICA-UI guida approvata)

review: brief 6 — correzioni del brief 3
  test rosso      La_quota_e_lo_speso_sul_disponibile: Eton.Tests/CalcoliFondoTests.cs:150:33 error CS1061: 'StatoFondo' does not contain a definition for 'Disponibile'
  test rosso      Senza_disponibile_la_quota_e_piena: Eton.Tests/CalcoliFondoTests.cs:159:33 error CS1061: 'StatoFondo' does not contain a definition for 'Quota'
  checker         VERDETTI: risolti 3 · non risolti 0 · non verificabili 0
                  ROSSO: confermati 2 · non confermati 0 · non verificabili 0

CONTRATTI: nessuno (il mandato non ne dichiara).

ADJUDICA:
- bug-hunter BH1: fondato → corretto — la FK no action su expenses.fund_id bloccava delete_my_account quando un altro membro aveva una spesa sul fondo; diventa on delete set null (brief 4)
  verificato: risolto — supabase/migrations/20261216100000_fondi.sql:36-39
- threat-hunter TH1: infondato — usare il fondo di un altro membro dello spazio è la scelta di dominio (il fondo è dello spazio); il blocco alla cancellazione della regola sparisce comunque con la FK set null
- backend-expert BE1: fuori scope — TIPO: progetto, UUID di prova ripetuti come letterali nello script di verifica: va all'utente
- threat-hunter TH1-2: fondato → corretto — stesso difetto di BH1 (cascata dell'account bloccata dalla FK), corretto dallo stesso brief 4
  verificato: risolto — supabase/migrations/20261216100000_fondi.sql:36-39
- bug-hunter BH1-2: fondato → corretto — TabellaSpese.Copia non copiava FundId, e ogni modifica di cella staccava la spesa dal fondo (brief 5, con test)
  verificato: risolto — Services/TabellaSpese.cs:312
- backend-expert BE1-2: fondato → corretto — due query in MovimentiDelFondoAsync diverse solo per la colonna: funzione locale Leggi(colonna)
  verificato: risolto — Services/ExpenseRepository.cs (C1 OK, checker brief 5)
- backend-expert BE2-2: fondato → corretto — refuso Scegliibili → Sceglibili
  verificato: risolto — Services/CalcoliFondo.cs (C2 OK, checker brief 5)
- bug-hunter BH1-3: fondato → corretto — il residuo non si rileggeva dopo «Ricarica» e «Termina» (brief 6)
  verificato: risolto — Pages/RicorrenteEdit.razor:739 e :785
- conformity C1-3: infondato — nomi RepositorySpese/RepositoryRegole: nessuna collisione e i nomi delle iniezioni sono già misti nel progetto (riverificato a campione da me: Spese.razor usa SpaziRepository/Ricorrenti, Budget.razor usa Spese)
- backend-expert BE1-3: fondato → corretto — Disponibile e Quota calcolati nella pagina invece che nel record, come StatoBudget.Quota (brief 6, con test)
  verificato: risolto — Services/CalcoliFondo.cs:10
- backend-expert BE2-3: infondato — legare il select a Guid? invece che a una stringa: la stringa tiene deterministica la voce «I tuoi soldi» (resa del null non verificata, riga NON VERIFICABILE)
- backend-expert BE3-3: fuori scope — TIPO: progetto, copie dei campi ripetute in ogni editor: va all'utente
- backend-expert BE4-3: fondato → corretto — azzeramento morto in SalvaCon prima di CaricaFondoAsync (brief 6)
  verificato: risolto — Pages/RicorrenteEdit.razor:701-703

FUORI SCOPE:
- BE1 (progetto): gli UUID di prova nello script di verifica sono letterali ripetuti; decisione dell'utente se introdurre variabili psql.
- BE3-3 (progetto): la copia dei campi della spesa è ripetuta in ogni editor; decisione dell'utente se unificarla.
- Proposta: il segno «dal fondo» anche nella tabella delle spese (SpeseTabella), oggi solo nell'elenco.

GATE: mcp__synapse__build root=G:\Sviluppo\Eton\.unita\13-fondo-satispay → build: succeeded — 0 errors, 4 warnings — 2.8s (avvisi NU1903 preesistenti)
GATE: mcp__synapse__test root=G:\Sviluppo\Eton\.unita\13-fondo-satispay → test: 0 failed, 574 passed, 0 skipped — 4.6s
GATE: docker exec -i supabase_db_Eton psql -U postgres -d postgres -f - < /g/Sviluppo/Eton/.unita/13-fondo-satispay/supabase/migrations/20261216100000_fondi.sql 2>&1 | grep -c "ERROR:" → 0
GATE: docker exec -i supabase_db_Eton psql -U postgres -d postgres -f - < /g/Sviluppo/Eton/.unita/13-fondo-satispay/supabase/verifica-fondi.sql > "$CLAUDE_JOB_DIR/tmp/verifica.txt" 2>&1; grep -c "ERROR:" "$CLAUDE_JOB_DIR/tmp/verifica.txt" → 8 (attesi 8: sezioni 4a-4g e 4i)
GATE: diff fra il corpo di docs/sql/2026-12-14_fondi_in_produzione-supabase.sql e la migration → IDENTICO

SCOSTAMENTI:
- File fuori dal perimetro letterale, toccati con un motivo: Pages/SpeseTabella.razor (due call-site, :562 e :639, della firma cambiata di ExpenseRepository.SalvaAsync); Services/TabellaSpese.cs (correzione di BH1-2: senza, la tabella staccava le spese dal fondo); Pages/Ricorrenti.razor e Pages/Spese.razor (segni «fondo» e «dal fondo» negli elenchi).
- I revisori non sono stati rilanciati sui brief di correzione 4, 5 e 6: ogni correzione è verificata dal checker (righe sopra).
- §7 non fatto qui: va alla sessione con l'utente, come dice il GATE del mandato. Tocca SpesaEdit, PannelloSpesa, RicorrenteEdit, Ricorrenti, Spese; c'è un metro (SPECIFICA-UI, guida approvata docs/direzione-visiva.md), quindi dopo live-testing verde è dovuto anche ui-critic. Le due righe NON VERIFICABILE del brief 3 entrano nel brief di live-testing.
- Migration applicata al Supabase locale con psql, senza reset; Docker lasciato acceso.
- Nessuna domanda al capo.
- Synapse diagnostics segnala un «workspace error» sul pacchetto vulnerabile Microsoft.Extensions.Validation 10.0.10 (preesistente, non toccato).
- In produzione lo script docs/sql/2026-12-14_fondi_in_produzione-supabase.sql va eseguito nel SQL Editor di Supabase PRIMA di pubblicare l'app: il client nuovo manda fund_id e is_fund.

DECISIONI DELL'UTENTE QUI: nessuna

DA RATIFICARE:
- Modello: recurring_expenses.is_fund (solo su una regola di spesa semplice, non entrate né rate) ed expenses.fund_id (solo su spese inserite a mano). Raccomandazione: tenere; annullabile con una migration che toglie le due colonne.
- Il fondo è dello spazio: qualunque membro può pagarci una spesa. Raccomandazione: tenere, è il caso Satispay di coppia.
- Il residuo si riporta da un periodo di ricarica al successivo e può andare sotto zero (mostrato come tale, barra piena). Raccomandazione: tenere, nessun dato si perde.
- Spegnere «Fa da fondo» lascia le spese collegate fuori dai totali (restano del fondo). Raccomandazione: tenere, la ricarica le ha già contate.
- Cancellare la regola o l'account di chi la paga stacca le spese (fund_id nullo) e tornano a contare nel mese. Raccomandazione: tenere, le ricariche spariscono con loro e nulla conta due volte.
- Nel pannello rapido la scelta «Pagata da» torna su «I tuoi soldi» dopo ogni salvataggio. Raccomandazione: tenere, evita di caricare per sbaglio il fondo.
- Il campo del fondo compare solo sulle spese singole (non sulle entrate né sulle occorrenze delle ricorrenti). Raccomandazione: tenere, coincide coi vincoli del database.

SEGNALAZIONI: nessuna

NOTE: una-spesa-con-fund-id-non-conta-nel-mese-971d6d4e, ogni-nuova-propriet-di-expense-va-aggiun-462b9412

COMMIT: 2ec0391
