# Brief implementer 1 — calcoli, lettura dei fondi dello spazio, apertura del pannello sul fondo

Worktree: G:\Sviluppo\Eton\.unita\15-budget-e-fondi (tutti i path sono relativi a questa radice).
PROGETTO: nessun CLAUDE.md di progetto; convenzioni: commenti e nomi in italiano, calcoli puri in `Services/Calcoli*.cs`
(nessun accesso a rete o stato), test xUnit in `Eton.Tests/` con helper privati statici come in `Eton.Tests/CalcoliFondoTests.cs:10-23`.

Contesto: la pagina dei budget diventerà «Budget e fondi» e mostrerà una scheda per ogni fondo (una regola ricorrente
con `IsFund`), con rimasto, riporto e un'avvertenza quando il rimasto scende sotto il 20%. Questo brief fa SOLO la parte
non grafica; le pagine le fa un brief successivo. Le regole di calcolo esistenti NON cambiano: le spese con `FundId`
restano fuori dal totale del mese e dai budget (`Services/CalcoliSpese.cs:37`).

## Ordine obbligatorio (test prima)

1. Scrivi i test nuovi (sotto) PRIMA di qualunque modifica di produzione, lancia `mcp__synapse__test` con
   `root=G:\Sviluppo\Eton\.unita\15-budget-e-fondi` e `filter=FullyQualifiedName~CalcoliFondoTests|FullyQualifiedName~CalcoliBudgetTests|FullyQualifiedName~SegnaSpesaTests`
   sul codice di prima: non compileranno (membri nuovi). Ricopia nel tuo VERIFICA, per ogni test nuovo, una riga
   `test rosso  <nome del test>: <riga d'errore del compilatore ricopiata dall'uscita del tool>` (la stessa riga
   d'errore può valere per più test se è lo stesso membro mancante: scrivila per ciascuno).
2. Poi scrivi la produzione e rilancia fino al verde; poi l'intera suite `mcp__synapse__test root=…` senza filtro.

TEST NUOVO: Eton.Tests/CalcoliFondoTests.cs — Sotto_soglia_quando_il_rimasto_e_meno_del_20_per_cento_di_riporto_piu_ricaricato
TEST NUOVO: Eton.Tests/CalcoliFondoTests.cs — Non_sotto_soglia_col_rimasto_esattamente_al_20_per_cento
TEST NUOVO: Eton.Tests/CalcoliFondoTests.cs — Sotto_soglia_col_rimasto_negativo
TEST NUOVO: Eton.Tests/CalcoliBudgetTests.cs — Ultime_spese_del_budget_escludono_entrate_spese_dal_fondo_e_altre_categorie
TEST NUOVO: Eton.Tests/CalcoliBudgetTests.cs — Ultime_spese_del_budget_sono_le_piu_recenti_al_massimo_tre
TEST NUOVO: Eton.Tests/CalcoliBudgetTests.cs — L_indirizzo_delle_spese_della_categoria_filtra_mese_tipo_e_categoria
TEST NUOVO: Eton.Tests/SegnaSpesaTests.cs — Apri_dal_fondo_porta_il_fondo_e_una_riapertura_senza_lo_toglie
TEST DI CARATTERIZZAZIONE: Eton.Tests/CalcoliFondoTests.cs — Una_spesa_dal_fondo_scala_il_fondo_e_resta_fuori_dal_mese_e_dal_budget
  (passa già: fissa l'esclusione invariata; niente riga `test rosso` per questo)

## Cosa scrivere

### `Services/CalcoliFondo.cs`
- Nel record `StatoFondo` (riga 7-16) aggiungi:
  ```csharp
  /// <summary>La soglia dell'avvertenza: il rimasto sotto questa parte di riporto + ricaricato.</summary>
  public const decimal SogliaAvvertenza = 0.2m;

  /// <summary>Il rimasto è sotto il 20% del disponibile (riporto + ricaricato). Vero anche col rimasto negativo.</summary>
  public bool SottoSoglia => Rimasto < Disponibile * SogliaAvvertenza;
  ```
  Nient'altro in questo file.

### `Services/CalcoliBudget.cs`
- Aggiungi in fondo alla classe, accanto a `IndirizzoSpeseDelMese` (riga 112-116), due metodi:
  ```csharp
  /// <summary>Le ultime <paramref name="quante"/> spese della categoria fra le righe del mese, le più recenti prima:
  /// solo quelle che consumano il budget, cioè spese (non entrate) non pagate da un fondo, come CalcoliSpese.PerMese.</summary>
  public static IReadOnlyList<Expense> UltimeSpese(IEnumerable<Expense> righe, string categoria, int quante = 3)
  ```
  filtro: `s.Kind != TipoMovimento.Entrata && s.FundId is null && StringComparer.Ordinal.Equals(s.Category, categoria)`
  (la stessa condizione di `CalcoliSpese.ContaNelMese`, `Services/CalcoliSpese.cs:37`, più la categoria; NON toccare
  CalcoliSpese), ordine `OrderByDescending(SpentOn).ThenByDescending(Id)`, `Take(quante)`, `ToList()`.
  ```csharp
  /// <summary>La tabella delle spese del mese filtrata sulla categoria del budget: il «Vedi tutte» della scheda.</summary>
  public static string IndirizzoSpeseDellaCategoria(int anno, int mese, string categoria)
  ```
  stessa forma di `IndirizzoSpeseDelMese` (riga 113-116) ma con
  `FiltriSpese.Nessuno with { Tipo = TipoMovimento.Spesa, Categorie = new HashSet<string>(StringComparer.Ordinal) { categoria } }`.
  Verifica in `Services/TabellaSpese.cs:100-140` come `InQuery` scrive le categorie (`cat=`), e scrivi il test di
  conseguenza: il test fa il giro `VistaTabella.DaQuery(<la query dell'indirizzo senza "expenses/table">)` e controlla
  che periodo libero, date del mese, tipo Spesa e la sola categoria tornino identici (usa una categoria fissa, es. "Casa").

### `Services/ExpenseRepository.cs`
- Aggiungi subito dopo `MovimentiDelFondoAsync` (riga 132-147):
  ```csharp
  /// <summary>I fondi di spesa dello spazio (stesso elenco e ordine di <see cref="CalcoliFondo.Sceglibili"/>) col loro
  /// stato a <paramref name="oggi"/>; Stato è null se la prima ricarica deve ancora arrivare. Una lettura per fondo,
  /// in sequenza: i fondi di uno spazio sono pochi.</summary>
  public async Task<IReadOnlyList<(RecurringExpense Fondo, StatoFondo? Stato)>> StatiDeiFondiAsync(Guid spazioId, DateTime oggi)
  ```
  corpo: `var fondi = CalcoliFondo.Sceglibili(await _ricorrenti.ElencaAsync(spazioId), null);` poi per ogni fondo
  `CalcoliFondo.Stato(fondo, await MovimentiDelFondoAsync(fondo), oggi)`. Nessun try/catch: l'errore lo gestisce la pagina.
  Nessun test (è I/O).

### `Shared/SegnaSpesa.cs`
- `Apri(ElementReference? invocante, string? categoria = null, Guid? fondo = null)`: aggiungi la proprietà
  `/// <summary>Il fondo da preselezionare in «Pagata da», arrivando da una scheda di fondo; null altrimenti.</summary>
  public Guid? Fondo { get; private set; }` e in `Apri` assegna `Fondo = fondo;` accanto a `Categoria = categoria;`
  (riga 31). Le chiamate esistenti (`Pannello.Apri(pulsanteSegna)`, `Pannello.Apri(null, Categoria)`) restano valide.
  Test: apri con un fondo → `Fondo` è quello; chiudi, riapri senza → `Fondo` è null. Pattern: `Eton.Tests/SegnaSpesaTests.cs:10-23`.

### `Shared/PannelloSpesa.razor`
- In `AllApertura` (riga ~284-303): se `Stato.Fondo is { } idFondo`, il modulo passa a spesa di una volta sola
  (`nuovoTipo = TipoMovimento.Spesa; forma = FormaSpesa.UnaVolta;`) e, **dopo** la riga `_ = LeggiFondiAsync();`,
  `fondoScelto = idFondo.ToString();`. Deve stare dopo perché `LeggiFondiAsync` (riga ~403-425), prima del suo primo
  `await`, azzera `fondoScelto` quando lo spazio cambia o al primo giro; dopo la lettura lo tiene se il fondo è fra
  quelli letti (riga ~423). Scrivi un commento di una riga che lo dice. Il ramo della categoria resta com'è; il fondo
  non tocca la categoria. Nient'altro nel pannello.

## Test (in `Eton.Tests/`)
- CalcoliFondoTests: usa gli helper `Fondo`, `Ricarica`, `DalFondo` esistenti. Per la soglia costruisci uno stato con
  riporto: fondo da agosto, `Ricarica(fondo, 8, 30)` senza spese in agosto → riporto 30, poi `Ricarica(fondo, 9, 70)`
  → disponibile 100; con spese dal fondo a settembre per 81 → rimasto 19 → `SottoSoglia` vero (e controlla anche
  `Riporto == 30`, `Rimasto == 19`); con 80 → rimasto 20 → falso; con speso oltre il disponibile → rimasto negativo → vero.
- La caratterizzazione: una spesa da 25 «Ristoranti» con `FundId = fondo.Id` e una normale da 40 «Ristoranti» nello
  stesso mese: `CalcoliSpese.PerMese(...).Totale == 40`, `CalcoliBudget.DelMese([budget Ristoranti], riepilogo, …)` speso 40,
  e `CalcoliFondo.Stato(...)` con la ricarica ha `Speso == 25`. Guarda gli helper di `Eton.Tests/CalcoliBudgetTests.cs:8-13`
  per il budget (copiali come helper privati nel file dei fondi se servono; non renderli condivisi).
- CalcoliBudgetTests: per `UltimeSpese` cinque righe Casa con date diverse + un'entrata Casa + una spesa Casa con
  FundId + una spesa Svago: tornano le 3 Casa più recenti, in ordine decrescente.

## NON toccare
`supabase/`, `Services/CalcoliSpese.cs`, ogni `Pages/*.razor`, `wwwroot/`, `Shared/` salvo i due file nominati,
`handoff/PIANO.md`, `handoff/CODA.md`. Nessuna dipendenza nuova.

## Budget di complessità
Nessuna astrazione nuova; nessun tipo nuovo (la tupla con nome è voluta); al massimo 3 membri pubblici nuovi nei
servizi più la proprietà `Fondo` e la costante. Nessun helper con un solo call-site fuori dai test.

verifica: `mcp__synapse__diagnostics` sui file toccati, poi `mcp__synapse__build`/`test` (in un worktree con
`root=G:\Sviluppo\Eton\.unita\15-budget-e-fondi`); `dotnet build|test` in shell lo nega `hooks/build-via-synapse.ps1`, e solo se il tool synapse
fallisce si rilancia con `SYNAPSE_DOWN=1` davanti (PowerShell: `$env:SYNAPSE_DOWN=1;`), detto nel resoconto.

Rispondi nel formato FATTO / DEVIAZIONI / VERIFICA / NOTE.
