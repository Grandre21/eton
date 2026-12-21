# Brief 1 — soli test: la carta del budget

PROGETTO: nessuno (il repository non ha un CLAUDE.md di progetto)
RADICE: G:\Sviluppo\Eton\.unita\32-budget-con-carta
FILE DA TOCCARE: solo `Eton.Tests/CalcoliBudgetTests.cs`. Nessun file di produzione: le firme qui sotto non esistono ancora, e il
file non deve compilare. Non lanciare build né test: li lancia la sessione, che ricopia la riga rossa.

FIRME ATTESE (le scriverà il brief 2):
- `CategoryBudget.CardId` (`Guid?`)
- `public static Card? CalcoliBudget.CartaDelBudget(IEnumerable<CategoryBudget> budget, IEnumerable<Card> carte, string categoria, DateTime data)`
  — la carta del budget di quella categoria che vale nel mese di `data`; null se non c'è un budget, se il budget non ha carta, se la
  carta non è fra `carte` o non è usabile (archiviata, collegata a un fondo, sezione).
- `public static string? CalcoliBudget.TestoCarta(CategoryBudget b, IEnumerable<Card> carte)` — «con Satispay»;
  «con Satispay (non più disponibile)» se la carta non è usabile; null senza carta o se la carta non è fra `carte`.

TEST NUOVO: La_carta_del_budget_si_trova_per_categoria (due budget con carte diverse; ogni categoria dà la sua; una categoria senza budget dà null)
TEST NUOVO: Un_budget_senza_carta_non_propone_niente (CartaDelBudget e TestoCarta null)
TEST NUOVO: Una_carta_non_usabile_non_si_propone_e_la_scheda_lo_dice (archiviata, eliminata = archiviata con `EliminataIl`, sezione)
TEST NUOVO: La_carta_del_budget_vale_solo_nei_mesi_del_budget (budget chiuso a ottobre con la carta A e budget da novembre con la carta B, stessa
  categoria: ottobre dà A, novembre dà B, settembre dà null)
TEST NUOVO: Una_carta_che_non_c_e_piu_non_si_propone (id non presente fra le carte: CartaDelBudget e TestoCarta null)

PATTERN: helper `Budget(...)` in testa alla classe (`CalcoliBudgetTests.cs:8`), a cui aggiungere un parametro facoltativo in coda
`Guid? carta = null`; per le carte un helper privato come `Eton.Tests/CartaRicorrentiTests.cs:14`, solo coi parametri che usi.
BUDGET DI COMPLESSITÀ: nessun tipo nuovo; circa 70 righe.
Lingua: italiano con gli accenti giusti nei commenti; i nomi dei test come quelli vicini.
