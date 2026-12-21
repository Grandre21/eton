# Brief 4 — correzioni dopo la review

PROGETTO: nessuno (il repository non ha un CLAUDE.md di progetto)
RADICE: G:\Sviluppo\Eton\.unita\32-budget-con-carta
SPECIFICA-UI: guida approvata il 2026-12-17 | docs/direzione-visiva-area-spese.md — nessun valore visivo cambia: il testo a schermo resta identico.
WCAG: 2.1 AA
FILE DA TOCCARE: `Services/CalcoliBudget.cs`, `Pages/BudgetEdit.razor`, `Pages/Budget.razor`,
`supabase/migrations/20261221200000_budget_con_carta.sql`, `docs/sql/2026-12-21_budget-con-carta_in_produzione-supabase.sql`.
NON TOCCARE: test, altri file. Non lanciare build né test (li lancia la sessione), né niente contro un database.

1. (CO1, BE2) `Services/CalcoliBudget.cs`: `public static string NomeCarta(Card c)` = `CalcoliRicorrenti.CartaUsabile(c) ? c.Name : $"{c.Name} (non più disponibile)"`,
   con un summary di una riga. `TestoCarta` la usa («con {NomeCarta(carta)}»), stesso comportamento di oggi.
   `Pages/BudgetEdit.razor`: l'opzione fuori elenco (riga 150 circa) e la sola lettura (riga 159) usano `CalcoliBudget.NomeCarta`; via il ternario annidato.
2. (BE3) `Pages/Budget.razor`: due metodi privati in `@code`,
   `private static string Unisci(params string?[] pezzi) => string.Join(" · ", pezzi.Where(p => !string.IsNullOrEmpty(p)));` e
   `private string? ConCarta(CategoryBudget b) => CalcoliBudget.TestoCarta(b, datiCarte?.Carte ?? []);`
   usati nella riga `sotto` della scheda (232: carta, descrizione, periodo) e nella `meta` di «In arrivo» (276: carta, periodo). Se `Unisci` esiste già con un
   altro nome nel progetto, riusa quello e dillo.
3. (CO3) `Pages/Budget.razor:250`: il pulsante chiama un metodo `SegnaDalBudget(Guid id, string categoria)` accanto a `SegnaDalFondo` (riga 659), con lo stesso
   `TryGetValue(...) ? r : null`.
4. (CO2) Intestazione della migration, righe 3-4: togli «l'app usa per mostrare quanto resta sulla carta rispetto a ciò che il budget prevede» e scrivi che la carta
   è quella che l'app propone in «Pagata con» quando si segna una spesa della categoria, e che nomina nella scheda del budget. Stessa modifica identica nella copia
   in `docs/sql/`, che dalla terza riga in poi resta identica byte per byte alla migration: verificalo con `tail -n +3 <copia> | diff - <migration>` e riporta l'uscita.

BUDGET DI COMPLESSITÀ: nessun tipo né file nuovo; solo i metodi nominati qui.
verifica: la build e i test li lancia la sessione con `mcp__synapse__test root=G:\Sviluppo\Eton\.unita\32-budget-con-carta`.
