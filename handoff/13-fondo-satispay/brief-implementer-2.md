# Brief 2 — modelli, repository e calcoli: le spese pagate da un fondo, e il residuo del fondo

PROGETTO: nessun CLAUDE.md di progetto; convenzioni in `README.md` («Com'è fatto», «Sviluppo») e nei file vicini citati sotto. Commenti in italiano, brevi, dicono il perché.
WORKTREE: G:\Sviluppo\Eton\.unita\13-fondo-satispay (path relativi a questa cartella).

## Il contesto
L'utente ricarica Satispay ogni mese con una spesa ricorrente e poi spende da Satispay. Una spesa ricorrente si può marcare come **fondo** (`recurring_expenses.is_fund`, bool); una spesa segnata a mano può dire di essere stata **pagata da un fondo** (`expenses.fund_id`, uuid nullo). La colonna e i privilegi li crea un altro brief, in parallelo (`supabase/migrations/20261216100000_fondi.sql`): grant INSERT e UPDATE su `is_fund` e su `fund_id`.
Le regole di dominio (decise dall'unità):
- La ricarica resta una spesa normale e conta nel mese come oggi.
- Una spesa con `FundId` non nullo **non entra** nel totale del mese, nelle categorie, nel confronto col mese prima, nei budget né nel bilancio della tabella: quei soldi sono già usciti con la ricarica. Conta il solo `FundId`, non il fatto che la regola sia ancora un fondo: una regola spenta lascia le sue spese collegate e fuori dai totali.
- Il residuo del fondo si porta da un periodo all'altro (i soldi restano su Satispay) e può andare sotto zero (si mostra, non si blocca).

## File da toccare (solo questi)
- `Models/Expense.cs`, `Models/RecurringExpense.cs`
- `Services/CalcoliSpese.cs`, `Services/CalcoliBudget.cs` (solo il commento di `DelMese`, righe 25-26, se serve a dire che lo speso esclude le spese da fondo perché le esclude già `PerMese`)
- `Services/ExpenseRepository.cs`, `Services/RecurringExpenseRepository.cs`
- `Services/CalcoliFondo.cs` (nuovo)
- i tre call-site delle firme cambiate, **solo la riga della chiamata**: `Pages/SpesaEdit.razor:384`, `Pages/SpeseTabella.razor:562` e `:639`, `Shared/PannelloSpesa.razor:415` (v. sotto cosa passare). Nient'altro di quei file: la UI la fa il brief successivo.
- test: `Eton.Tests/CalcoliSpeseTests.cs`, `Eton.Tests/CalcoliBudgetTests.cs`, `Eton.Tests/RecurringExpenseRepositoryTests.cs`, `Eton.Tests/CalcoliFondoTests.cs` (nuovo).
NON TOCCARE: le migration e gli script SQL, `handoff/PIANO.md`, `handoff/CODA.md`, ogni altro file. Nessuna dipendenza nuova.

## 1. Modelli
- `Expense`: dopo `RecurringPeriod` (`Models/Expense.cs:37-38`) `[Column("fund_id")] public Guid? FundId { get; set; }` — **senza** ignoreOnInsert/ignoreOnUpdate: si scrive alla creazione e si cambia dall'editor. Commento di 2-3 righe: cosa vuol dire, che esclude la spesa dai totali (`CalcoliSpese`), che il trigger `expenses_fondo_valido` controlla che sia un fondo dello stesso spazio. `OccorrenzaRicorrente` (`Services/ExpenseRepository.cs:443-452`) **non** prende la colonna: un'occorrenza non esce da un fondo, e `FusioneRicorrentiTests.Il_modello_di_scrittura_non_omette_nessuna_colonna` deve restare verde com'è.
- `RecurringExpense`: dopo `PlanTotal` (`Models/RecurringExpense.cs:39-40`) `[Column("is_fund")] public bool IsFund { get; set; }`, senza flag ignore, con una riga di commento.
`Eton.Tests/PrivilegiInsertTests.cs` confronta le colonne inviate in INSERT con i grant delle migration: passa solo quando c'è anche la migration dell'altro brief. Se a fine lavoro la migration non è ancora nella cartella e quel test è rosso **solo** per `fund_id`/`is_fund`, scrivilo nelle DEVIAZIONI e non toccare il test.

## 2. Calcoli dei totali (`Services/CalcoliSpese.cs`)
- `BilancioDi` (righe 36-45): una spesa con `FundId` non nullo non si somma a `spese` (le entrate restano come sono).
- `PerMese` (righe 75-104): `speseDelMese` e `totalePrecedente` escludono le righe con `FundId` non nullo. Così escono dal totale, dalle categorie (e quindi dai budget, che leggono `riepilogo.Categorie`, `Services/CalcoliBudget.cs:24-34`) e dal confronto. Un solo predicato privato (per esempio `private static bool ContaNelMese(Expense s) => s.Kind != TipoMovimento.Entrata && s.FundId is null;`) usato nei due punti di `PerMese` e in `BilancioDi`, al posto di ripetere la condizione. Aggiorna il `<summary>` di `RiepilogoMese` (righe 15-16) e di `PerMese` con mezza riga: «le spese pagate da un fondo non contano: sono già uscite con la ricarica».

## 3. Il residuo del fondo (`Services/CalcoliFondo.cs`, nuovo, statico e puro come `CalcoliBudget`)
```csharp
/// <summary>Il fondo nel periodo della ricarica in corso: dal giorno dell'ultima ricarica (Dal) al giorno prima della
/// prossima (Al, null se il fondo è terminato). Riporto = ricariche meno spese prima di Dal; può essere negativo.</summary>
public sealed record StatoFondo(DateTime Dal, DateTime? Al, decimal Riporto, decimal Ricaricato, decimal Speso,
    IReadOnlyList<Expense> SpeseDelPeriodo)
{
    public decimal Rimasto => Riporto + Ricaricato - Speso;
}

public static class CalcoliFondo
{
    public static StatoFondo? Stato(RecurringExpense fondo, IEnumerable<Expense> movimenti, DateTime oggi);
    public static IReadOnlyList<RecurringExpense> Scegliibili(IEnumerable<RecurringExpense> regole, Guid? attuale);
}
```
`Stato`:
- Il periodo: le date di ricarica sono quelle di `CalcoliRicorrenti.Dovuti(fondo.StartsOn, fondo.EndsOn, fondo.EveryMonths, fondo.DayOfMonth, materializzatoFinoA: null, fondo.StartsOn, oggi)` (`Services/CalcoliRicorrenti.cs:47-87`); `Dal` = la data dell'ultima (≤ oggi); se non ce n'è nessuna (la prima ricarica è nel futuro) → `null`. `Al` = `CalcoliRicorrenti.Prossima(fondo, oggi)` meno un giorno, `null` se `Prossima` è null.
- Dei `movimenti` contano solo quelli di tipo spesa con `RecurringId == fondo.Id` (le ricariche) o `FundId == fondo.Id` (le spese dal fondo); gli altri si ignorano.
- Una riga con `SpentOn.Date < Dal` va nel riporto (ricarica +, spesa −); una con `SpentOn.Date >= Dal` va nel periodo: `Ricaricato` (somma delle ricariche) e `Speso` (somma delle spese dal fondo). Nessun taglio in alto: una spesa dal fondo con data futura sta nel periodo corrente.
- `SpeseDelPeriodo`: le spese dal fondo del periodo, dalla più recente (`SpentOn` desc, poi `Id` desc).
- Il risultato non dipende da `fondo.IsFund`: un fondo spento ha ancora il suo stato (decide la pagina se mostrarlo).
`Scegliibili`: le regole con `IsFund && Kind == TipoMovimento.Spesa`, più quella con `Id == attuale` anche se non è più un fondo (così l'editor della spesa la mostra ancora scelta), ordinate per `SchemaCampi.ChiaveConfronto(Description)` con `StringComparer.Ordinal` e poi per `Id`, come `CalcoliRicorrenti.Raggruppa` (`Services/CalcoliRicorrenti.cs:274`).

## 4. Repository
`Services/RecurringExpenseRepository.cs`:
- `DatiRegola` (riga 10): nuovo parametro in coda `bool Fondo = false`; nel `<summary>` mezza riga «Fondo: la regola fa da fondo (v. CalcoliFondo)».
- `NuovaRegola` (righe 59-74): `IsFund = dati.Fondo`.
- `SalvaAsync` (righe 84-102): `.Set(r => r.IsFund, dati.Fondo)` insieme agli altri `Set` (sempre: chi salva dall'editor decide il valore).
`Services/ExpenseRepository.cs`:
- `CreaAsync` (riga 220): nuovo ultimo parametro `Guid? fondo`, scritto in `FundId` (solo se `tipo == TipoMovimento.Spesa`, altrimenti null: un'entrata non esce da un fondo).
- `SalvaAsync` (riga 269): nuovo ultimo parametro `Guid? fondo`, con `.Set(e => e.FundId!, fondo)` — verifica con `Grep` come il file e `RecurringExpenseRepository.cs:98-100` scrivono una colonna annullabile con `.Set` (`r => r.EndsOn!`) e fai lo stesso; se `.Set` con un valore `null` lancia (Postgrest 4.4.0, `Table.Set(Expression, object?)`), riportalo in DEVIAZIONI con il messaggio e usa la forma che funziona, senza inventare.
- metodo nuovo `public async Task<IReadOnlyList<Expense>> MovimentiDelFondoAsync(RecurringExpense fondo)`: le spese vere dello spazio del fondo con `recurring_id = fondo.Id` più quelle con `fund_id = fondo.Id`, due letture con `LeggiABlocchiAsync` (righe 35-44) e l'ordine `spent_on desc, id desc` di `ElencaAsync` (righe 109-121), filtro `.Filter("recurring_id"|"fund_id", Constants.Operator.Equals, fondo.Id.ToString())` più `Where(e => e.SpaceId == fondo.SpaceId)`; poi le ricariche previste e non ancora scritte con `CalcoliRicorrenti.Fondi(vere, [fondo], fondo.StartsOn, oggi, oggi).Righe` (`Services/CalcoliRicorrenti.cs:226-255`), con `oggi = DateTime.Today`. Restituisce quelle righe. `<summary>` di 3-4 righe: perché non passa da `ElencaConPrevisteAsync` (serve tutta la storia del fondo, non un intervallo) e che non materializza.
- Call-site delle firme cambiate, solo la chiamata: `Shared/PannelloSpesa.razor:415` passa `null`; `Pages/SpesaEdit.razor:384` passa `spesa!.FundId`; `Pages/SpeseTabella.razor:562` e `:639` passano `nuova.FundId` (la cella cambia importo, descrizione, categoria o data, il fondo resta com'è).

## 5. Test — si scrivono e si vedono fallire PRIMA del codice di produzione
TEST NUOVO: CalcoliSpeseTests — `Una_spesa_dal_fondo_non_entra_nel_totale_ne_nelle_categorie` (una spesa normale 30 «Svago», una ricarica 50 «Altro» con `RecurringId`, una spesa 20 «Ristoranti» con `FundId`: `Totale` 80, categorie solo «Altro» e «Svago», quote a 100), `Una_spesa_dal_fondo_non_entra_nel_mese_precedente`, `Il_bilancio_della_tabella_esclude_le_spese_dal_fondo`.
TEST NUOVO: CalcoliBudgetTests — `Lo_speso_del_budget_esclude_le_spese_dal_fondo` (budget «Ristoranti» 100, una spesa 40 normale e una 25 dal fondo nella stessa categoria: `Speso` 40, passando da `CalcoliSpese.PerMese` come fa `Pages/Budget.razor:153-154`).
TEST NUOVO: CalcoliFondoTests (file nuovo) — almeno: residuo nel periodo (ricarica 50 il 5 del mese, due spese dal fondo 12 e 8 dopo il 5: Ricaricato 50, Speso 20, Rimasto 30, Dal/Al giusti); riporto dal periodo prima (avanzo di 10 più la ricarica nuova); residuo negativo; spesa dal fondo prima di Dal finisce nel riporto; righe di altre regole o senza collegamento ignorate; nessuna ricarica ancora avvenuta → null; fondo terminato → `Al` null; fondo spento (`IsFund = false`) → lo stato si calcola uguale; `Scegliibili` esclude entrate e regole non fondo, include la regola `attuale` spenta, ordina per descrizione.
TEST NUOVO: RecurringExpenseRepositoryTests — `NuovaRegola_porta_il_fondo` (`Dati with { Fondo = true }` → `IsFund` true; il default resta false).
Per ogni test nuovo: scrivi prima i test (si compilano contro le firme nuove? allora i soli modelli/firme vuote non bastano: il giro dei test si lancia sul codice di produzione di prima, e il fallimento è l'errore del compilatore — va bene, è il «test rosso» del protocollo), lancia `mcp__synapse__test` con `root=G:\Sviluppo\Eton\.unita\13-fondo-satispay` prima di toccare la produzione, e nel tuo VERIFICA ricopia una riga per test nuovo nella forma fissa
`test rosso  <nome del test>: <riga di fallimento ricopiata dall'output>`
Poi scrivi il codice di produzione e rilancia fino al verde.

## Budget di complessità
Al più due tipi nuovi (`StatoFondo`, `CalcoliFondo`); nessuna astrazione nuova oltre a quelle; un helper con un solo call-site va inline (eccezione: il predicato di §2, che ha tre call-site). Nessuna modifica a `CalcoliRicorrenti`.

verifica: `mcp__synapse__diagnostics` sui file toccati, poi `mcp__synapse__build`/`test` con `root=G:\Sviluppo\Eton\.unita\13-fondo-satispay`; `dotnet build|test` in shell lo nega `hooks/build-via-synapse.ps1`, e solo se il tool synapse fallisce si rilancia con `SYNAPSE_DOWN=1` davanti (PowerShell: `$env:SYNAPSE_DOWN=1;`), detto nel resoconto.
