# Brief 2 — C#: entrate nel saldo, «Puoi ancora spendere», obiettivi

Radice (worktree): `G:\Sviluppo\Eton\.claude\worktrees\62-dati-entrate-obiettivi-7662eb`. Path relativi a lì. Blazor WebAssembly, Supabase.Postgrest, xUnit.
PROGETTO: nessuno
Un altro implementer scrive adesso SQL, `docs/sql/` e `Eton.Tests/ApiAgenteTests.cs`: non toccarli. Lancia i test **con filtro sulle classi di questo brief**; il giro completo lo fa la sessione.

## File
Crea: `Services/CalcoliSpendibile.cs`, `Services/CalcoliObiettivo.cs`, `Eton.Tests/CalcoliSpendibileTests.cs`, `Eton.Tests/CalcoliObiettivoTests.cs`, `Eton.Tests/EntrateSuCartaTests.cs`.
Modifica: `Services/CalcoliCarte.cs`, `Services/CarteRepository.cs`, `Services/ExpenseRepository.cs` (solo un commento), `Models/Card.cs`, `Models/RecurringExpense.cs` e `Models/Expense.cs` (solo commenti che dicono «mai su un'entrata»).
Se un test esistente fissa il comportamento vecchio (un'entrata con carta ignorata dal saldo) aggiornalo e dillo nelle NOTE.
NON toccare: `.razor`, `.razor.css`, `wwwroot/`, `Shared/`, `Layout/`, `Program.cs`, i testi in `Services/SegnaSpesa` o `Shared/SegnaSpesa.cs`.
Budget: i soli tipi nuovi sono quelli elencati qui; nessuna interfaccia, nessuna opzione, nessun helper con un solo uso.
Stile: come i vicini (commenti XML in italiano che dicono il perché, calcoli puri `static`, `DateTime` e non `DateOnly`).

## 1. Un'entrata con carta alza il saldo — `Services/CalcoliCarte.cs:420-424`
Nel ramo senza fondo di `MovimentiDi` cade il filtro `s.Kind == TipoMovimento.Spesa`; l'importo è `s.Kind == TipoMovimento.Entrata ? s.Amount : -s.Amount`. `PrimaDelSaldoIniziale` resta. Il ramo con fondo (righe 412-418) NON cambia.
Il tipo del movimento resta `TipoMovimentoCarta.Spesa` anche per un'entrata: `Shared/SchedaCarta.razor:201-219` con un valore nuovo dell'enum direbbe «Verso un'altra carta», e quel file ora non si tocca. Scrivilo nel commento dell'enum: «Spesa: una riga di expenses, spesa o entrata; il verso lo dice il segno di Importo».
Aggiorna i commenti che ora mentono: `Elenco` (riga ~65), quello sopra `MovimentiDi`, la testata della classe.

## 2. Giorno dell'allineamento — `Services/CalcoliCarte.cs:304`
Estrai da `GiorniDallUltimoAllineamento` la conversione UTC→locale in `internal static DateTime? GiornoAllineamento(Card c)`, usata lì e in `CalcoliSpendibile`.

## 3. `Services/CalcoliSpendibile.cs`
```csharp
/// La sottrazione «Puoi ancora spendere»
public sealed record Spendibile(decimal Saldi, IReadOnlyList<Expense> Fisse, IReadOnlyList<PassaggioDovuto> Passaggi,
    IReadOnlyList<Expense> NonContate, DateTime FinoAl, DateTime SaldoControllatoIl)
{
    public decimal TotaleFisse => …; public decimal TotalePassaggi => …;
    public decimal Cifra => Saldi - TotaleFisse - TotalePassaggi;
    public bool SottoZero => Cifra < 0;
}
public static class CalcoliSpendibile
{
    /// null = nessuna carta di pagamento attiva
    public static Spendibile? Calcola(Guid spazioId, DatiCarte dati, DateTime oggi)
}
```
Regole, tutte da provare:
- Carte: `CalcoliCarte.Elenco(spazioId, dati)` con `Carta` non null e `CalcoliRicorrenti.CartaUsabile(carta)` (fuori: tessere, cioè carte con `FundId`, anche se la regola del fondo non è fra le lette; fondi senza carta; sezioni; archiviate; eliminate). Nessuna → `null`.
- `FinoAl` = ultimo giorno del mese di `oggi`.
- `Saldi` = somma dei `Saldo` delle voci (quelli che la persona vede), **meno** le entrate (`Kind` Entrata) su quelle carte con `SpentOn` dopo `oggi` e non prima del saldo iniziale: sono già nel saldo ma non ancora arrivate, e le entrate future non si aggiungono.
- Occorrenze: `CalcoliRicorrenti.Fondi(vere, regole, da, a, oggi)` con le regole dello spazio di `Kind` Spesa, `a = FinoAl`, `da` = abbastanza indietro da prendere ogni scaduta non ancora scritta (`Dovuti` parte comunque da `StartsOn`); prendi le previste scadute (`Righe` i cui Id stanno in `Previste`) più `InArrivo`. Watermark, doppioni già scritti e rate li gestisce già lui: non riscriverli. Ordine: per data, poi descrizione.
- `Fisse` = occorrenze la cui carta (`CardId`) è una delle carte contate, esclusa quella con data prima del saldo iniziale della carta (`PrimaDelSaldoIniziale`): scritta, non toccherebbe il saldo, e non entra nemmeno in `NonContate`.
- `NonContate` = le altre: senza carta, con una carta archiviata, eliminata, tessera, sezione o non letta (nasceranno senza carta), ricariche di un fondo (`IsFund`) comprese.
- `Passaggi` = `CalcoliPassaggi.Dovuti(spazioId, dati, FinoAl)` con importo > 0, partenza fra le carte contate e data non prima del suo saldo iniziale, arrivo una carta di `Kind` diverso da Pagamento. Quelli fra due carte di pagamento non cambiano la somma. Quelli da un salvadanaio verso la carta non si aggiungono (non sono ancora arrivati).
- `SaldoControllatoIl` = il più vecchio fra le carte contate di `GiornoAllineamento(c) ?? c.OpeningBalanceOn.Date` (mai allineata: vale il giorno del saldo iniziale).
- I limiti di spesa non entrano: scrivilo nel commento.

## 4. `Services/CalcoliObiettivo.cs`
```csharp
public sealed record StatoObiettivo(decimal Manca, decimal? AlMese);
public static class CalcoliObiettivo
{
    /// null se la carta non ha un obiettivo. saldo = quanto c'è già nel salvadanaio
    public static StatoObiettivo? Stato(Card carta, decimal saldo, DateTime oggi)
}
```
- `Manca = Math.Max(0, obiettivo - saldo)`.
- `AlMese` null se non manca niente, se la data manca o se è prima di `oggi`. Altrimenti `Manca / mesi`, arrotondato **per eccesso** al centesimo (per difetto non ci si arriverebbe). `mesi` = i mesi interi da oggi alla data (il numero più alto `n` con `oggi.AddMonths(n) <= entro`), almeno 1. Esempi: 22/12→22/6 = 6; 22/12→10/6 = 5; oggi→oggi = 1.
L'ora di `oggi` non conta (`.Date`).

## 5. `Models/Card.cs`
Dopo `ValoreAl`/`AllineataIl`: `[Column("goal_amount", ignoreOnInsert: true)] public decimal? Obiettivo` e `[Column("goal_on", ignoreOnInsert: true)] public DateTime? ObiettivoEntro`, con commento come `Valore` (solo un salvadanaio; facoltativi; solo in update perché il grant di insert non li comprende). Il commento della classe dice «di proposito nessun … scadenza» della carta fisica: lascialo.

## 6. `Services/CarteRepository.cs`, accanto a `AggiornaValoreAsync` (riga 226)
`public async Task<bool> AggiornaObiettivoAsync(Guid cartaId, decimal? obiettivo, DateTime? entro)`: stesso schema (`.Where(id)`, `.Set`, `Models.Count > 0`, nessun filtro di versione, `ExpenseRepository.PerIlDatabase` sulla data). Lancia `ArgumentOutOfRangeException` se `obiettivo <= 0` e `ArgumentException` se c'è la data senza la cifra (il database le rifiuta). Tutti e due null = obiettivo tolto. Il database lo rifiuta su una carta che non è un salvadanaio.
Prova che i `null` partano davvero nell'UPDATE guardando come i test esistenti lo provano (`Eton.Tests/CarteRepositoryTests.cs`, `ExpenseRepositoryTests.cs`); se lì si prova il metodo con un client finto, aggiungi il caso in `CarteRepositoryTests.cs`.

## 7. `Services/ExpenseRepository.cs:322-323`
L'azzeramento della carta di un'entrata RESTA. Aggiungi solo un commento di una riga: il database ora accetta la carta su un'entrata; si toglie quando i pannelli la chiedono (unità 63).

## Test (prima i test, sul codice di prima, poi il codice)
TEST NUOVO: `EntrateSuCartaTests` — entrata con carta alza il saldo in `Elenco`, `SaldoPrimaDi`, `SaldoAFineDi`; senza carta non cambia niente; prima del saldo iniziale esclusa, nel giorno stesso contata; il movimento ha importo positivo e la descrizione dell'entrata; `PerPersona` la mette nelle entrate; un rabbocco (`CalcoliPassaggi.Dovuti`) vede il saldo alzato di una carta di arrivo; un'entrata non entra nel residuo di un fondo; i totali delle spese del mese (`CalcoliSpese`) non cambiano fra entrata con e senza carta.
TEST NUOVO: `CalcoliSpendibileTests` — un test per ogni regola del punto 3, più: totale con tutto insieme (la sottrazione torna al centesimo); fissa già scritta nel mese (watermark avanzato) non tolta due volte; ultima rata di un piano con i centesimi; regola terminata; scaduta di un mese passato non scritta; 31 del mese e ultimo giorno del mese (oggi = fine mese); regole e carte di un altro spazio ignorate; entrata ricorrente non aggiunta; sotto zero; `null` senza carte; cifra con una carta a saldo negativo.
TEST NUOVO: `CalcoliObiettivoTests` — ogni regola del punto 4, esempi compresi, arrotondamento per eccesso (100 € in 3 mesi = 33,34), obiettivo superato.
Fabbriche di dati: come `Eton.Tests/CalcoliCarteTests.cs:10-55`.
I test che usano tipi nuovi non compilano sul codice di prima: vale l'errore del compilatore, dal comando di test. Per `EntrateSuCartaTests` però lanciali **prima di creare gli altri due file di test**, così si vede il fallimento vero dell'asserzione. Nel VERIFICA una riga per test/file: `test rosso  <nome>: <riga di fallimento ricopiata>`. I casi di `EntrateSuCartaTests` che sul codice di prima passano (senza carta, fondo, totali del mese) sono TEST DI CARATTERIZZAZIONE: dichiarali tali.

verifica: `mcp__synapse__diagnostics` sui file toccati, poi `mcp__synapse__build`/`test` (in un worktree con `root=<worktree>`); `dotnet build|test` in shell lo nega `hooks/build-via-synapse.ps1`, e solo se il tool synapse fallisce si rilancia con `SYNAPSE_DOWN=1` davanti (PowerShell: `$env:SYNAPSE_DOWN=1;`), detto nel resoconto
