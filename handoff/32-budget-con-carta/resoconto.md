UNITÀ: 32 — ESITO: FATTO

GATE: mcp__synapse__test root=G:\Sviluppo\Eton\.unita\32-budget-con-carta → test: 0 failed, 754 passed, 0 skipped — 13.5s — root: G:/Sviluppo/Eton/.unita/32-budget-con-carta   (solo C#: l'SQL non è mai stato eseguito, vedi SCOSTAMENTI)

TOCCATI:
- Eton.Tests/CalcoliBudgetTests.cs → +80/−2
- Models/CategoryBudget.cs → +2/−0
- Pages/Budget.razor → +18/−2
- Pages/BudgetEdit.razor → +107/−6
- Services/BudgetRepository.cs → +5/−4
- Services/CalcoliBudget.cs → +21/−0
- Shared/PannelloSpesa.razor → +46/−15
- docs/sql/2026-12-21_budget-con-carta_in_produzione-supabase.sql → +126/−0 (nuovo)
- supabase/migrations/20261221200000_budget_con_carta.sql → +124/−0 (nuovo)
- handoff/32-budget-con-carta/verifica-budget-con-carta.sql → +364/−0 (nuovo), più i quattro brief

REVIEW:

    review: 1-3 — test, app, SQL (il brief 1 è di soli test)
      bug-hunter      RILIEVI: 0
                      NON VERIFICABILE — per live-testing/ui-critic: il pulsante «Segna una spesa» nella scheda del budget (rispetto a «Vedi tutte» e «Modifica il budget») e il campo «Pagato di solito con» in BudgetEdit, cioè resa, ordine e ritorno del fuoco.
      conformity      RILIEVI: 3
      threat-hunter   RILIEVI: 0
      backend-expert  RILIEVI: 3
      test rosso      La_carta_del_budget_si_trova_per_categoria: Eton.Tests/CalcoliBudgetTests.cs:238:45  error CS0117: 'CalcoliBudget' does not contain a definition for 'CartaDelBudget' [Eton.Tests]
      test rosso      Un_budget_senza_carta_non_propone_niente: :248:35  error CS0117: 'CalcoliBudget' does not contain a definition for 'CartaDelBudget'
      test rosso      Una_carta_non_usabile_non_si_propone_e_la_scheda_lo_dice: :265:39  error CS0117: 'CalcoliBudget' does not contain a definition for 'CartaDelBudget'
      test rosso      La_scheda_dice_la_carta_usabile: :275:52  error CS0117: 'CalcoliBudget' does not contain a definition for 'TestoCarta'
      test rosso      La_carta_del_budget_vale_solo_nei_mesi_del_budget: :286:38  error CS0117: 'CalcoliBudget' does not contain a definition for 'CartaDelBudget'
      test rosso      Una_carta_che_non_c_e_piu_non_si_propone: :296:35  error CS0117: 'CalcoliBudget' does not contain a definition for 'CartaDelBudget'
      checker         VERDETTI: fondati 3 · infondati 0 · fuori scope 0 · non verificabili 0
                      ROSSO: confermati 6 · non confermati 0 · non verificabili 0

    review: 4 — correzioni dalla review
      bug-hunter      RILIEVI: 0
      conformity      RILIEVI: 0
      threat-hunter   RILIEVI: 0
      backend-expert  non lanciato — 5 files changed, 22 insertions(+), 10 deletions(-)
                      · 0 create mode · 0 dichiarazioni/endpoint
      checker         VERDETTI: risolti 4 · non risolti 0 · non verificabili 0

CONTRATTI (il mandato non ne fissava; firme risultanti):
- `[Column("card_id")] public Guid? CardId { get; set; }` — Models/CategoryBudget.cs:22
- `public static Card? CartaDelBudget(IEnumerable<CategoryBudget> budget, IEnumerable<Card> carte, string categoria, DateTime data)` — Services/CalcoliBudget.cs:122
- `public static string? TestoCarta(CategoryBudget b, IEnumerable<Card> carte)` — Services/CalcoliBudget.cs:131
- `public static string NomeCarta(Card c)` — Services/CalcoliBudget.cs:140
- `CreaAsync(…, DateTime? ultimoMese, Guid? carta)` e `SalvaAsync(Guid budgetId, int versioneLetta, decimal importo, string descrizione, Guid? carta)` — Services/BudgetRepository.cs:28 e :42
- database: `category_budgets.card_id uuid`, `foreign key (card_id) references public.cards (id) on delete set null`, trigger `category_budgets_carta_valida` sulla funzione già esistente `check_expense_card()` — supabase/migrations/20261221200000_budget_con_carta.sql:62-80

ADJUDICA:
- conformity CO1: fondato → corretto — «(non più disponibile)» composto in tre punti, ora in `NomeCarta` — `public static string NomeCarta(Card c) => CalcoliRicorrenti.CartaUsabile(c) ? c.Name : …` — verificato: risolto — Services/CalcoliBudget.cs:140
- conformity CO2: fondato → corretto — l'intestazione SQL descriveva una funzione che l'app non ha — «quella che l'app propone in «Pagata con»…» — verificato: risolto — supabase/migrations/20261221200000_budget_con_carta.sql:3-5 e la copia in docs/sql
- conformity CO3: fondato → corretto — indicizzatore fragile; l'errore non risultava raggiungibile (il dizionario si svuota solo al cambio di spazio, quando le schede spariscono: l'ho riletto io) — `pulsantiBudget.TryGetValue(id, out var r) ? r : null` — verificato: risolto — Pages/Budget.razor:662
- backend-expert BE1: fuori scope — il campo carta è scritto quasi uguale in BudgetEdit e RicorrenteEdit; un componente comune toccherebbe RicorrenteEdit, fuori perimetro — `private IReadOnlyList<Card> Sceglibili => …`
- backend-expert BE2: fondato → corretto — come CO1 — verificato: risolto — Pages/BudgetEdit.razor:150 e :159
- backend-expert BE3: fondato → corretto — separatori ripetuti in linea, ora `Unisci` e `ConCarta` — verificato: risolto — Pages/Budget.razor:664
- nessun rilievo infondato, quindi nessun campione da riverificare.

FUORI SCOPE:
- BE1 (TIPO: progetto): un componente condiviso `CampoCarta` per budget e ricorrenti, circa 40 righe oggi doppie. Raccomandazione: non farlo ora, solo se un terzo modulo avrà lo stesso campo.

SCOSTAMENTI:
- Prove SQL locali non fatte: Docker spento (provato due volte, l'ultima a fine lavoro: «error during connect»). Migration e verifica sono state solo lette, mai eseguite: prima di consegnare lo script all'utente il capo lancia sul Supabase locale la migration due volte e poi `handoff/32-budget-con-carta/verifica-budget-con-carta.sql` (prove 01-12, tutte «ok» attese; i comandi sono in testa al file).
- Ordine: dopo `2026-12-21_elimina-carte`, e PRIMA di pubblicare l'app nuova. L'app nuova manda `card_id` a ogni salvataggio di un budget: senza la colonna, creare o modificare un budget fallisce.
- «Carta o sezione spendibile»: si offrono solo le carte. Le sezioni (salvadanai, investimenti) il database le rifiuta già per ogni spesa (`check_expense_card`).
- Il comando «Segna una spesa» sulla scheda del budget non esisteva: è stato aggiunto.
- §7 NON VERIFICABILE qui, alla sessione con l'utente. Da guardare, dopo la migration:
  1. creare un budget con carta e modificarne uno mettendo, cambiando e togliendo la carta; la scheda dice «con Satispay»;
  2. «Segna una spesa» dalla scheda: categoria e carta già scelte, e alla chiusura il fuoco torna al pulsante;
  3. dal pannello generico: scegliere la categoria propone la carta; se «Pagata con» è già stata toccata, anche su «Nessuna», non cambia;
  4. salvata la spesa, il saldo della carta scende e gli spiccioli funzionano come sempre;
  5. carta archiviata e carta eliminata: il budget si apre e si salva, senza errori;
  6. un membro che non può modificare il budget vede la carta in sola lettura;
  7. giro di Tab e Maiusc+Tab su «Carte e budget», pagina del budget e pannello; resa e ordine dei pulsanti anche su telefono.

DECISIONI DELL'UTENTE QUI: nessuna

DA RATIFICARE:
- Regola della carta proposta: finché «Pagata con» non è stata toccata, vale la carta del budget di quella categoria valido nel mese della data della spesa. Cambiando categoria o data la proposta segue, e torna «Nessuna» se il budget non ha carta. Una scelta a mano resta, anche «Nessuna». Aprire il pannello da un fondo o da una carta conta come scelta; aprirlo da un budget riparte dalla carta del budget. Passare a «Entrata», cambiare spazio o salvare azzera la scelta. Raccomandazione: tenerla. Per annullarla: revert di `Shared/PannelloSpesa.razor`.
- «Segna una spesa» sulla scheda del budget c'è solo nel mese corrente, perché il pannello segna con la data di oggi. Raccomandazione: tenerla.
- Una carta archiviata resta scritta sul budget come «(non più disponibile)» e non viene proposta, invece di sparire; se è cancellata davvero il budget torna senza carta. Raccomandazione: tenerla, così si capisce perché la carta non è più scelta.
- Il salvataggio di una spesa aspetta la fine della lettura delle carte e dei budget, altrimenti un salvataggio velocissimo perderebbe la carta proposta. Raccomandazione: tenerla.

SEGNALAZIONI: nessuna

NOTE: pannellospesa-sceltapagatacon-null-non-t-eb57dbb1, check-expense-card-condivisa-da-spese-ri-03fbfb46   (solo su questo PC, non nel commit)

COMMIT: 75db260
