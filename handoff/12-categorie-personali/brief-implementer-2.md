# Brief 2 — servizi C#: categorie personali nel modello, nel repository e nei calcoli

PROGETTO: nessun CLAUDE.md di progetto; convenzioni in `README.md` («Com'è fatto») e nei file omologhi citati. Commenti e nomi in italiano come nel resto di `Services/`.
WORKTREE: G:\Sviluppo\Eton\.unita\12-categorie-personali

## Contesto
Lo spazio avrà una tabella `public.expense_categories` (colonne `id uuid`, `space_id uuid`, `created_by uuid`, `name text`, `created_at timestamptz`; RLS: legge ogni membro, inserisce un membro con `created_by` = sé, cancella l'autore o il proprietario dello spazio; nessun UPDATE dal client) e una funzione `public.rename_expense_category(p_id uuid, p_name text) returns void` che rinomina e porta il nome nuovo su spese, ricorrenti e budget dello spazio. Tetti del database: nome 1-40 caratteri, senza spazi in testa/coda, senza virgole né caratteri di controllo; unico per spazio ignorando le maiuscole; al più 50 per spazio (rifiuto P0001 col testo per l'utente). La migration la scrive un altro brief in parallelo: tu non tocchi `supabase/`.
Le categorie personali valgono **solo per le spese** (non per le entrate). Spese, ricorrenti e budget continuano a salvare la categoria come testo.

## File da toccare
- NUOVO `Models/ExpenseCategory.cs` — come `Models/CategoryBudget.cs` (attributi `Table`, `PrimaryKey("id", true)`, `Column(..., ignoreOnUpdate: true)` per space_id/created_by/name, `created_at` con `ignoreOnInsert: true, ignoreOnUpdate: true`).
- NUOVO `Services/ExpenseCategoryRepository.cs` — come `Services/BudgetRepository.cs` (client ripreso in ogni metodo, commento di classe di una riga). Metodi, firme esatte:
  - `public async Task<IReadOnlyList<ExpenseCategory>> ElencaAsync(Guid spazioId)` — ordinate per `name` crescente.
  - `public async Task<IReadOnlyList<string>> NomiAsync(Guid spazioId)` — i soli nomi, stesso ordine (serve a sei pagine che vogliono solo l'elenco).
  - `public async Task<ExpenseCategory> CreaAsync(Guid spazioId, Guid autore, string nome)` — `Id = Guid.NewGuid()`, `Name = nome.Trim()`; come `BudgetRepository.CreaAsync` (`Services/BudgetRepository.cs:28-40`).
  - `public async Task RinominaAsync(Guid categoriaId, string nome)` — `client.Rpc<object?>("rename_expense_category", new Dictionary<string, object> { ["p_id"] = categoriaId.ToString(), ["p_name"] = nome.Trim() })`; forma della chiamata come `Services/SpaceRepository.cs:49-53` e `Services/AuthStateService.cs:99`. Le eccezioni risalgono: la pagina mostra il testo dei P0001 con `AuthStateService.MessaggioRifiuto` (`Services/AuthStateService.cs:108`).
  - `public async Task<bool> EliminaAsync(Guid categoriaId)` — identico nella forma a `BudgetRepository.EliminaAsync` (`Services/BudgetRepository.cs:73-81`).
- `Program.cs` — una riga `builder.Services.AddSingleton<ExpenseCategoryRepository>();` accanto a `BudgetRepository` (`Program.cs:23`).
- `Services/CategorieSpesa.cs` — vedi sotto.
- `Services/CalcoliBudget.cs`, `Services/TabellaSpese.cs`, `Services/ExpenseRepository.cs` — vedi sotto.
- Chiamanti nelle pagine (solo il minimo per compilare, vedi «Pagine»).
- Test in `Eton.Tests/`.

## `Services/CategorieSpesa.cs` — firme risultanti (questo è il contratto per il brief successivo, che fa le pagine)
Resta: `Elenco`, `Entrate`. Si aggiorna il commento di classe: oggi dice che le categorie definite dall'utente «sono una tabella in più» (`:13-14`); ora la tabella c'è, `expense_categories`, e l'elenco offerto per le spese è quello fisso più le personali dello spazio.
```csharp
public const int NomeMassimo = 40;          // expenses_category_lunghezza e expense_categories_name_lunghezza
public const int MassimoPerSpazio = 50;     // il tetto del trigger su expense_categories

// Spesa: Elenco senza "Altro", poi le personali (nell'ordine ricevuto, senza quelle uguali, a parità ordinale, a una fissa), poi "Altro".
// Entrata: Entrate, le personali si ignorano.
public static IReadOnlyList<string> Di(string tipo, IReadOnlyList<string> personali)

// Di(Spesa, personali) seguito dalle Entrate non già presenti (a parità ordinale). Sostituisce il campo statico Tutte, che si toglie.
public static IReadOnlyList<string> Tutte(IReadOnlyList<string> personali)

// Come oggi (ordinale, sensibile alle maiuscole), ma contro Di(tipo, personali).
public static bool Conosciuta(string? categoria, string tipo, IReadOnlyList<string> personali)

// Un nome che può stare in un indirizzo o arrivare da un budget: non vuoto, uguale al proprio Trim, al più NomeMassimo caratteri, senza ',' né caratteri di controllo (char.IsControl).
public static bool NomeBenFormato(string? testo)

// Il messaggio per l'utente se il nome di una categoria nuova o rinominata non va, altrimenti null.
// Si controlla sul nome già passato da Trim(). Messaggi, nell'ordine dei controlli:
//   vuoto                                  → "Scrivi il nome della categoria."
//   più di NomeMassimo caratteri           → "Il nome può avere al massimo 40 caratteri."
//   contiene ',' o un carattere di controllo → "Il nome non può contenere virgole."
//   uguale, ignorando le maiuscole (StringComparer.OrdinalIgnoreCase), a una di Tutte([]) o a una di altrePersonali
//                                          → $"Esiste già la categoria «{esistente}»."  (esistente = il nome come è scritto nell'elenco)
// altrePersonali sono le personali dello spazio, esclusa quella che si sta rinominando.
public static string? ErroreNome(string nome, IEnumerable<string> altrePersonali)
```
Le firme vecchie `Di(string)`, `Conosciuta(string?, string)` e il campo `Tutte` **si tolgono**, non restano come overload: il compilatore deve trovare ogni chiamante.

## Gli altri servizi
- `CalcoliBudget.CategorieDisponibili(IEnumerable<CategoryBudget> budget, IReadOnlyList<string> personali)` — come oggi (`Services/CalcoliBudget.cs:38-42`) ma su `CategorieSpesa.Di(TipoMovimento.Spesa, personali)`. `DelMese` non cambia (le personali finiscono dopo le fisse, in ordine ordinale: è già il `GetValueOrDefault(..., int.MaxValue)` di `:28-31`).
- `TabellaSpese.Applica(Expense spesa, string colonna, string testo, DateTime oggi, IReadOnlyList<string> personali)` — l'ultimo parametro va a `CategorieSpesa.Conosciuta(testo, spesa.Kind, personali)` a `Services/TabellaSpese.cs:292`; il resto identico.
- `VistaTabella.DaQuery` (`Services/TabellaSpese.cs:104`): una categoria del parametro `cat` si tiene se `CategorieSpesa.NomeBenFormato(token)`, non più se sta nell'elenco fisso (le personali la pagina le conosce solo dopo aver letto il database; una categoria che nessuna spesa ha filtra a vuoto, e la pagina la mostra fra i filtri attivi). `InQuery` (`:130`): le categorie scelte in ordine — prima quelle di `CategorieSpesa.Tutte([])` nel loro ordine, poi le altre in ordine ordinale — così due viste uguali danno lo stesso indirizzo.
- `ExpenseRepository.TipiAmmessi(string categoria, IReadOnlyList<string> personali)` e `CambiaCategoriaAsync(IReadOnlyCollection<Guid> ids, string categoria, IReadOnlyList<string> personali)` (`Services/ExpenseRepository.cs:346-388`): il parametro nuovo passa a `Conosciuta`; il resto identico. Nel commento di `CambiaCategoriaAsync` la frase «la categoria sceglie da un elenco chiuso» resta vera (elenco dello spazio): non la riscrivere oltre il necessario.

## Pagine: solo il minimo per compilare
Ogni chiamata a una firma cambiata nelle pagine (`Pages/RicorrenteEdit.razor:221,226,384`, `Pages/SpesaEdit.razor:140,150`, `Pages/Spese.razor:279`, `Pages/SpeseTabella.razor:128,197,663,676` e dove la pagina chiama `TabellaSpese.Applica`, `Pages/BudgetEdit.razor:243`, `Shared/PannelloSpesa.razor:59,250,318`) riceve come `personali` una lista vuota `[]`, **nient'altro**: niente lettura dal database, niente markup nuovo. Il brief successivo sostituirà quei `[]` con l'elenco vero. In `Pages/Spese.razor:279` sostituisci `CategorieSpesa.Conosciuta(Categoria, TipoMovimento.Spesa)` con `CategorieSpesa.NomeBenFormato(Categoria)` (una categoria personale che arriva da un budget deve aprire il pannello come una fissa). Usa `references`/`find_symbol` di Synapse per non perderne nessuna.

## Test
TEST NUOVO: Eton.Tests/CategorieSpesaTests.cs — `Le_personali_stanno_fra_le_fisse_e_Altro`, `Una_personale_e_conosciuta_solo_come_spesa`, `Una_personale_uguale_a_una_fissa_non_si_ripete`, `ErroreNome_rifiuta_vuoto_lungo_virgola_e_doppioni_senza_maiuscole` (Theory con i casi), `ErroreNome_accetta_un_nome_nuovo`, `NomeBenFormato_rifiuta_spazi_virgole_e_nomi_lunghi` (Theory)
TEST NUOVO: Eton.Tests/CalcoliBudgetTests.cs — `Le_categorie_disponibili_comprendono_le_personali_senza_budget_aperto`
TEST NUOVO: Eton.Tests/TabellaSpeseTests.cs — `Una_categoria_personale_nell_indirizzo_si_conserva` (DaQuery → InQuery → DaQuery con «Pranzo lavoro» e «Casa»: entrambe tenute, Casa prima nell'indirizzo), `Applica_accetta_una_categoria_personale_solo_per_le_spese`
TEST NUOVO: Eton.Tests/ExpenseRepositoryTests.cs — `TipiAmmessi_comprende_le_personali_solo_per_le_spese`

Ordine obbligato (§1 del protocollo): scrivi **prima** i test nuovi, che usano firme nuove, e lancia `mcp__synapse__test` (root=G:\Sviluppo\Eton\.unita\12-categorie-personali) **prima di toccare qualunque file di produzione**: il fallimento di compilazione è il rosso. Nel tuo `VERIFICA` una riga per test nuovo:
`test rosso  <nome del test>: <riga d'errore del compilatore ricopiata dall'uscita di mcp__synapse__test>`
(se più test cadono sullo stesso errore, la stessa riga per ciascuno). Poi scrivi la produzione, adegua i test esistenti alle firme nuove (`CategorieSpesaTests.cs:11-52`, `CalcoliBudgetTests.cs:62`, `TabellaSpeseTests.cs:63,67` e le altre chiamate di `Applica`, `ExpenseRepositoryTests.cs:140-144` con `[]`; `TabellaSpeseTests.cs:384-389`: con la regola nuova «Inesistente» è ben formata e resta fra i filtri — aggiorna l'atteso a `["Inesistente", "Casa"]` e aggiungi nella stessa stringa un token mal formato, per esempio `%20Casa` (spazio in testa), che deve sparire) e rilancia fino al verde.

## Budget di complessità
Al più 2 tipi nuovi (`ExpenseCategory`, `ExpenseCategoryRepository`). Nessuna astrazione nuova, nessun servizio con cache, nessun evento. `NomiAsync` è l'unico metodo di comodo ammesso.

NON TOCCARE: `supabase/`, `docs/`, `handoff/` (salvo il tuo riporto), il riepilogo in testa a Spese e Home (`Pages/Spese.razor` lo tocchi solo alla riga 279), `Services/LimitiCampi.cs`, qualunque `.css`.

verifica: `mcp__synapse__diagnostics` sui file toccati, poi `mcp__synapse__build`/`test` (in un worktree con `root=<worktree>`); `dotnet build|test` in shell lo nega `hooks/build-via-synapse.ps1`, e solo se il tool synapse fallisce si rilancia con `SYNAPSE_DOWN=1` davanti (PowerShell: `$env:SYNAPSE_DOWN=1;`), detto nel resoconto.
