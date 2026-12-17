# Brief 1 — la parte pura del registro a schede e delle ricorrenti a sezioni

PROGETTO: nessun CLAUDE.md di progetto. Convenzioni: nomi e commenti in italiano; calcoli puri in `Services/Calcoli*.cs` (classi `static`, record `sealed`), test xUnit in `Eton.Tests/` con un helper privato `Spesa(...)` come `Eton.Tests/CalcoliSpeseTests.cs:8-19`. Worktree: `G:\Sviluppo\Eton\.unita\16-registro-schede` (tutti i path sono relativi a lì).

## Cosa

Due file nuovi di calcolo puro, più i loro test. Nessun file esistente cambia.

### 1. `Services/CalcoliRegistro.cs` (nuovo)

Namespace `Eton.Services`, `using Eton.Models;`. Contenuto esatto delle firme:

```csharp
/// I filtri del registro. Fondo e SoloPropri si escludono a vicenda (lo garantisce la pagina).
public sealed record FiltriRegistro(string? Categoria = null, Guid? Pagante = null, bool SoloPropri = false,
    Guid? Fondo = null, string Testo = "")
{
    public bool Attivi => Categoria is not null || Pagante is not null || SoloPropri || Fondo is not null
        || !string.IsNullOrWhiteSpace(Testo);
}

/// Un giorno del registro: i movimenti nell'ordine ricevuto, e i totali. Uscite NON contiene le spese pagate da un fondo né le entrate.
public sealed record GiornoDelRegistro(DateTime Giorno, IReadOnlyList<Expense> Movimenti, decimal Uscite, decimal Entrate, decimal DalFondo);

/// Il riepilogo del periodo: Uscite senza le spese dal fondo; DalFondo a parte.
public sealed record RiepilogoRegistro(decimal Uscite, decimal Entrate, decimal DalFondo)
{
    public decimal Saldo => Entrate - Uscite;
}

public static class CalcoliRegistro
{
    public static IReadOnlyList<Expense> Filtra(IEnumerable<Expense> movimenti, FiltriRegistro filtri);
    public static IReadOnlyList<GiornoDelRegistro> PerGiorno(IEnumerable<Expense> movimenti);
    public static RiepilogoRegistro Riepilogo(IEnumerable<Expense> movimenti);
    public static bool ApertoAllInizio(DateTime giorno, DateTime oggi, bool filtriAttivi);
    public static string TestaGiorno(DateTime giorno, DateTime oggi);
    public static IReadOnlyList<(int Anno, int Mese)> MesiSceglibili(DateTime oggi, int quanti = 24);
}
```

Regole:
- `Filtra`: tiene i movimenti che rispettano TUTTI i filtri non nulli. Categoria: uguaglianza `string.Equals(..., StringComparison.Ordinal)`. Pagante: `PaidBy == Pagante`. SoloPropri: `FundId is null`. Fondo: `FundId == Fondo`. Testo: dopo `Trim()`, se non vuoto, `Description.Contains(testo, StringComparison.OrdinalIgnoreCase)`. Mantiene l'ordine d'ingresso.
- `PerGiorno`: raggruppa per `SpentOn.Date`; i giorni in ordine **decrescente** di data; dentro un giorno i movimenti nell'ordine d'ingresso (non riordinare). Totali: `Uscite` ed `Entrate` vengono da `CalcoliSpese.BilancioDi(movimentiDelGiorno)` (`Services/CalcoliSpese.cs:39`: `.Spese` e `.Entrate`) — riusalo, non riscrivere la regola d'esclusione; `DalFondo` = somma di `Amount` dei movimenti con `FundId is not null` e `Kind != TipoMovimento.Entrata`.
- `Riepilogo`: stessa cosa su tutta la raccolta (`BilancioDi` per Uscite/Entrate, DalFondo come sopra).
- `ApertoAllInizio`: vero se `filtriAttivi`, oppure se `giorno.Date == oggi.Date` o `giorno.Date == oggi.Date.AddDays(-1)`.
- `TestaGiorno`: «Oggi», «Ieri» (stesse due condizioni), altrimenti il giorno della settimana in italiano con l'iniziale maiuscola («Lunedì», «Martedì», «Mercoledì», «Giovedì», «Venerdì», «Sabato», «Domenica» — array proprio indicizzato da `DayOfWeek`, perché il progetto gira con InvariantGlobalization: vedi il commento in `Services/CalcoliSpese.cs:60-64`); seguito da `", "` + giorno senza zero iniziale + `" "` + `CalcoliSpese.NomeMese(mese)`. Es.: «Oggi, 17 dicembre», «Martedì, 15 dicembre». Se l'anno di `giorno` è diverso da quello di `oggi`, aggiungi `" "` + anno («Mercoledì, 31 dicembre 2025»).
- `MesiSceglibili`: dal mese di `oggi` all'indietro, `quanti` mesi, il primo è il mese corrente.

### 2. `Services/SezioniRicorrenti.cs` (nuovo)

```csharp
/// Le sezioni della pagina Ricorrenti a schede (guida area spese, 2026-12-17). L'ordine di dichiarazione è l'ordine in pagina.
public enum SezioneRicorrenti { Fondi, UsciteFisse, Entrate, Rate, Terminate }

/// TotaleMensile è null per le Terminate.
public sealed record SezioneDiRicorrenti(SezioneRicorrenti Sezione, IReadOnlyList<RecurringExpense> Regole, decimal? TotaleMensile);

public static class SezioniRicorrenti
{
    public static SezioneRicorrenti Sezione(RecurringExpense r, DateTime oggi);
    public static IReadOnlyList<SezioneDiRicorrenti> Raggruppa(IReadOnlyList<RecurringExpense> regole, DateTime oggi);
}
```

- `Sezione`, in quest'ordine di precedenza: `CalcoliRicorrenti.Gruppo(r, oggi) == GruppoRicorrenti.Terminate` → Terminate; `r.Kind == TipoMovimento.Entrata` → Entrate; `r.Installments is not null` → Rate; `r.IsFund` → Fondi; altrimenti UsciteFisse.
- `Raggruppa`: rispecchia `CalcoliRicorrenti.Raggruppa` (`Services/CalcoliRicorrenti.cs:270-281`): sezioni vuote assenti, sezioni in ordine dell'enum, regole ordinate con `.OrderBy(r => SchemaCampi.ChiaveConfronto(r.Description), StringComparer.Ordinal).ThenBy(r => r.Id)`, totale = `Math.Round(somma di r.Amount / r.EveryMonths, 2, MidpointRounding.AwayFromZero)` (la stessa quota mensile di `CalcoliRicorrenti.QuotaMensile`, che è privata: un commento di una riga lo dice), null per Terminate.

## Test (file nuovi)

TEST NUOVO: Eton.Tests/CalcoliRegistroTests.cs
TEST NUOVO: Eton.Tests/SezioniRicorrentiTests.cs

Scrivi i test PRIMA del codice di produzione, lanciali sul codice di prima (non compileranno: va bene) e ricopia nel tuo VERIFICA una riga per test nel formato fisso `test rosso  <nome del test>: <riga di errore ricopiata dall'uscita di mcp__synapse__test>`. Poi scrivi i due file e rilancia fino al verde.

Casi minimi (nomi a tua scelta, in italiano con `_`):
- PerGiorno: i giorni escono in ordine decrescente; dentro il giorno l'ordine d'ingresso resta; Uscite del giorno esclude una spesa con `FundId` e un'entrata, `DalFondo` la conta, `Entrate` conta l'entrata; un'entrata con `FundId` (caso assurdo) non va in DalFondo.
- ApertoAllInizio: oggi vero, ieri vero, l'altro ieri falso, l'altro ieri con filtri attivi vero; ieri a cavallo di mese (oggi 1 gennaio, giorno 31 dicembre) vero.
- Filtra: un test per criterio (categoria, pagante, solo propri, fondo, testo senza maiuscole e con spazi intorno), e uno che combina due criteri.
- FiltriRegistro.Attivi: falso coi default, falso col solo testo di spazi, vero con un criterio.
- Riepilogo: Uscite senza fondo, Saldo = Entrate − Uscite.
- TestaGiorno: «Oggi, 17 dicembre», «Ieri, 16 dicembre», un giorno della settimana, un anno diverso.
- MesiSceglibili: il primo è il mese corrente, attraversa l'anno (oggi febbraio 2027 → gennaio 2027, dicembre 2026), conta `quanti`.
- SezioniRicorrenti: un'entrata ricorrente va in Entrate anche se fosse IsFund; un piano a rate in Rate; un fondo in Fondi; una mensile normale in UsciteFisse; una terminata (EndsOn nel passato) in Terminate con totale null; ordine delle sezioni; totale = quota mensile (un'annuale da 120 → 10,00 al mese). Per costruire una regola guarda come lo fanno `Eton.Tests/GruppiRicorrentiTests.cs` e `Eton.Tests/CalcoliFondoTests.cs` e rispecchiali.

## NON toccare

Nessun file esistente: né `Services/CalcoliSpese.cs`, né `Services/CalcoliRicorrenti.cs`, né pagine, né `supabase/`.

## Budget di complessità

Due file di produzione nuovi, nessun altro tipo oltre a quelli elencati; nessun helper con un solo chiamante fuori dalle firme date; nessuna astrazione.

verifica: `mcp__synapse__diagnostics` sui file toccati, poi `mcp__synapse__build`/`test` con `root=G:\Sviluppo\Eton\.unita\16-registro-schede`; `dotnet build|test` in shell lo nega `hooks/build-via-synapse.ps1`, e solo se il tool synapse fallisce si rilancia con `SYNAPSE_DOWN=1` davanti (PowerShell: `$env:SYNAPSE_DOWN=1;`), detto nel resoconto.

Formato del ritorno: `FATTO / DEVIAZIONI / VERIFICA / NOTE`, oppure `BLOCKED: <domanda>`.
