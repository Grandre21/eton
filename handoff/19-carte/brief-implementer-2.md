# Brief 2 — carte: modelli, calcolo, repository, test (solo C#)

Worktree: `G:\Sviluppo\Eton\.unita\19-carte` (nei comandi Bash path assoluti; per Synapse `root=G:\Sviluppo\Eton\.unita\19-carte`).
PROGETTO: nessun CLAUDE.md di progetto; convenzioni = i file omologhi citati (commenti e nomi in italiano, modelli in
inglese con `[Table]`/`[Column]`, servizi puri `static class` in `Services/`, repository che riprendono il client a ogni metodo).

In parallelo a te un altro implementer scrive `supabase/migrations/20261218000000_carte.sql` (tabelle `cards`,
`card_transfers`, colonna `expenses.card_id`). Non toccarlo. Finché non c'è, il test esistente
`PrivilegiInsertTests.Le_tabelle_senza_grant_insert_sono_esattamente_spaces_e_space_members` può fallire per le due
tabelle nuove: è atteso, non toccarlo e non provare a ripararlo; dillo nel riporto.

## TEST NUOVO: Eton.Tests/CalcoliCarteTests.cs
## TEST NUOVO: Eton.Tests/CarteSchemaTests.cs
Ordine obbligatorio: (1) scrivi i due file di test PRIMA di qualunque file di produzione; (2) lancia
`mcp__synapse__test` con `root=G:\Sviluppo\Eton\.unita\19-carte` e `filter=FullyQualifiedName~Carte`; non compila
(firme nuove): nel tuo VERIFICA ricopia, per ciascuno dei due test nuovi, una riga
`test rosso  <nome del file di test>: <prima riga d'errore del compilatore ricopiata dall'uscita del comando>`;
(3) poi scrivi la produzione e rilancia fino al verde.

## File (solo questi)
Nuovi: `Models/Card.cs`, `Models/CardTransfer.cs`, `Services/CalcoliCarte.cs`, `Services/CarteRepository.cs`,
`Eton.Tests/CalcoliCarteTests.cs`, `Eton.Tests/CarteSchemaTests.cs`.
Modificati: `Models/Expense.cs` (solo la proprietà nuova), `Services/ExpenseRepository.cs`, `Services/TabellaSpese.cs`
(solo `Copia`, riga 307-313), `Program.cs` (una riga di registrazione).

## NON TOCCARE
`Pages/`, `Shared/`, `Layout/`, `wwwroot/`, `Services/CalcoliSpese.cs`, `Services/CalcoliBudget.cs`,
`Services/CalcoliFondo.cs` (solo riuso), `supabase/`, ogni test esistente in `Eton.Tests/` (nessuna riga cambiata).
Nessun pacchetto nuovo.

## Modelli
`Models/Card.cs` — rispecchia `Models/CategoryBudget.cs:1-26` e i commenti di `Models/Expense.cs:23,54-59,61-68`:
```csharp
[Table("cards")]
public class Card : BaseModel
{
    [PrimaryKey("id", true)] public Guid Id { get; set; }
    [Column("space_id", ignoreOnUpdate: true)] public Guid SpaceId { get; set; }
    [Column("created_by", ignoreOnUpdate: true)] public Guid? CreatedBy { get; set; }   // null se l'account non c'è più
    [Column("name")] public string Name { get; set; } = "";
    [Column("opening_balance", ignoreOnUpdate: true)] public decimal OpeningBalance { get; set; }
    [Column("opening_balance_on", ignoreOnUpdate: true)] public DateTime OpeningBalanceOn { get; set; }
    [Column("is_primary", ignoreOnInsert: true)] public bool IsPrimary { get; set; }
    [Column("archived", ignoreOnInsert: true)] public bool Archived { get; set; }
    [Column("fund_id", ignoreOnUpdate: true)] public Guid? FundId { get; set; }
    // version/created_at/updated_at come Expense: ignoreOnInsert e ignoreOnUpdate
}
```
Commento di classe: solo il nome della carta, di proposito nessun numero, IBAN o scadenza.

`Models/CardTransfer.cs`:
```csharp
[Table("card_transfers")]
public class CardTransfer : BaseModel
{
    [PrimaryKey("id", true)] public Guid Id { get; set; }
    [Column("space_id", ignoreOnUpdate: true)] public Guid SpaceId { get; set; }
    [Column("from_card_id", ignoreOnUpdate: true)] public Guid? FromCardId { get; set; }  // null = soldi da fuori
    [Column("to_card_id", ignoreOnUpdate: true)] public Guid ToCardId { get; set; }
    [Column("amount", ignoreOnUpdate: true)] public decimal Amount { get; set; }
    [Column("transferred_on", ignoreOnUpdate: true)] public DateTime TransferredOn { get; set; }
    [Column("note", ignoreOnUpdate: true)] public string? Note { get; set; }
    [Column("created_by", ignoreOnUpdate: true)] public Guid? CreatedBy { get; set; }
    [Column("created_at", ignoreOnInsert: true, ignoreOnUpdate: true)] public DateTime CreatedAt { get; set; }
}
```
`Models/Expense.cs`: dopo `FundId` (riga 44) aggiungi, con un commento di 3-4 righe nello stile di quello di FundId,
`[Column("card_id")] public Guid? CardId { get; set; }` — la carta con cui è stata pagata; conta nel mese come ogni
spesa; mai insieme a FundId (vincolo `expenses_carta_o_fondo`); il trigger `expenses_carta_valida` vuole una carta
dello stesso spazio, non archiviata, non collegata a un fondo.
`Services/TabellaSpese.cs:312`: aggiungi `CardId = s.CardId` a `Copia`.

## Servizio puro `Services/CalcoliCarte.cs` (accanto a `Services/CalcoliFondo.cs`, stesso stile: record in testa, `public static class`)
```csharp
public sealed record DatiCarte(IReadOnlyList<Card> Carte, IReadOnlyList<RecurringExpense> Regole,
    IReadOnlyList<CardTransfer> Trasferimenti, IReadOnlyList<Expense> Spese);

public enum TipoMovimentoCarta { Spesa, Ricarica, TrasferimentoEntrata, TrasferimentoUscita }

/// Importo con segno: positivo entra nella carta, negativo esce. Chi = PaidBy della spesa o CreatedBy del trasferimento.
public sealed record MovimentoCarta(Guid Id, DateTime Data, decimal Importo, TipoMovimentoCarta Tipo, Guid? Chi, string Descrizione);

/// Chiave = Carta.Id, oppure Fondo.Id per un fondo senza riga in cards. Carta e Fondo: almeno uno non null.
public sealed record VoceCarta(Guid Chiave, Card? Carta, RecurringExpense? Fondo, string Nome, bool Principale, bool Archiviata, decimal Saldo);

public sealed record TotalePersona(Guid? Chi, decimal Entrate, decimal Uscite) { public decimal Netto => Entrate - Uscite; }

public static class CalcoliCarte
{
    public static IReadOnlyList<VoceCarta> Elenco(Guid spazioId, DatiCarte dati, DateTime oggi, bool conArchiviate = false);
    public static VoceCarta? Principale(IReadOnlyList<VoceCarta> elenco);
    public static IReadOnlyList<MovimentoCarta> Movimenti(VoceCarta voce, DatiCarte dati);
    public static IReadOnlyList<TotalePersona> PerPersona(IEnumerable<MovimentoCarta> movimenti);
}
```
Regole (ognuna va nel `<summary>` del metodo, in italiano, breve):
- **Elenco**: (a) ogni `Card` con `SpaceId == spazioId`, esclusa se `Archived` e non `conArchiviate`; (b) ogni fondo
  dello spazio senza riga: le regole di `CalcoliFondo.Sceglibili(dati.Regole, null)` (riuso, `CalcoliFondo.cs:67-71`)
  con `SpaceId == spazioId` e il cui `Id` non è il `FundId` di nessuna `Card` (archiviate comprese) — Nome = `Description`,
  Principale e Archiviata false. Una regola senza `IsFund` non compare. Ordine: la principale prima, poi
  `SchemaCampi.ChiaveConfronto(Nome)` ordinale, poi `Chiave` (come `Sceglibili`).
- **Saldo di una carta-fondo** (riga con `FundId` la cui regola è in `dati.Regole`, oppure fondo senza riga):
  `(CalcoliFondo.Stato(fondo, dati.Spese, oggi)?.Rimasto ?? 0)` + trasferimenti in entrata − trasferimenti in uscita
  di quella riga (tutti, senza filtro di data; un fondo senza riga non ha trasferimenti). Le spese con `CardId` non
  entrano (il database non le ammette su una carta-fondo).
- **Saldo di una carta normale**: `OpeningBalance` + trasferimenti con `ToCardId == Id` − trasferimenti con
  `FromCardId == Id` − spese con `CardId == Id` e `Kind == TipoMovimento.Spesa`, contando solo i movimenti con data
  (`TransferredOn.Date` / `SpentOn.Date`) **>= `OpeningBalanceOn.Date`**: il saldo iniziale già comprende ciò che è
  successo prima. Nessun limite superiore di data (come `CalcoliFondo`, che tiene le spese future nel periodo).
  Una riga con `FundId` la cui regola non è in `dati.Regole` si calcola come carta normale.
- Un trasferimento o una spesa di una carta di un altro spazio non tocca nessuna voce (si filtra per `Id` della carta, e
  le carte sono già filtrate per spazio).
- **Principale**: la prima voce con `Principale`, o `null`.
- **Movimenti**: gli stessi elementi che entrano nel saldo, uno per riga, in ordine `Data` desc poi `Id` desc. Carta
  normale: spese (−Amount, `Spesa`, Chi = PaidBy, Descrizione = Description), trasferimenti (`TrasferimentoEntrata` +,
  `TrasferimentoUscita` −, Chi = CreatedBy, Descrizione = Note ?? ""), col filtro di data del saldo iniziale.
  Carta-fondo: le spese di `dati.Spese` con `RecurringId == fondo.Id` e `Kind == Spesa` (`Ricarica`, +Amount) e con
  `FundId == fondo.Id` e `Kind == Spesa` (`Spesa`, −Amount), più i trasferimenti della riga se c'è. Nessun saldo
  iniziale fra i movimenti.
- **PerPersona**: raggruppa per `Chi`; Entrate = somma degli importi positivi, Uscite = somma dei valori assoluti dei
  negativi; ordine Uscite desc, poi Chi (null in fondo).
Budget: nessun'altra classe o interfaccia; helper privati solo se usati da almeno due metodi.

## `Services/ExpenseRepository.cs`
1. Generalizza la lettura a blocchi **senza cambiare la firma esistente** (la usano i test di
   `Eton.Tests/ExpenseRepositoryTests.cs`): aggiungi
   `internal static async Task<IReadOnlyList<T>> LeggiABlocchiAsync<T>(Func<int, int, Task<IReadOnlyList<T>>> blocco, Func<T, Guid> chiave)`
   con il corpo di oggi (righe 37-46) e `DistinctBy(chiave)`; la versione per `Expense` diventa
   `=> LeggiABlocchiAsync(blocco, e => e.Id);`. Il commento di righe 34-36 resta sulla generica.
2. `CreaAsync` (riga 255): aggiungi in coda `Guid? carta = null`. Se `fondo` e `carta` sono entrambi non null →
   `throw new ArgumentException(...)` prima della rete. `CardId = tipo == TipoMovimento.Spesa ? carta : null` (come FundId).
3. `SalvaAsync` (riga 306): **la firma di oggi resta, senza parametro nuovo**, e il suo comportamento sulla carta è:
   non tocca `card_id`, salvo quando `fondo` non è null, nel qual caso scrive anche `card_id = null` (o fondo o carta).
   Aggiungi l'overload `SalvaAsync(Guid speseId, int versioneLetta, decimal importo, string descrizione, string categoria, DateTime data, Guid? fondo, Guid? carta)`
   che scrive sempre sia `fund_id = fondo` sia `card_id = carta` (null toglie la carta), con `ArgumentException` se
   entrambi non null. Motivo da scrivere nel `<summary>`: la tabella delle spese salva con la firma di oggi
   (`Pages/SpeseTabella.razor:562,639`) e non deve togliere la carta in silenzio. Le due firme condividono un unico
   corpo privato (niente copia della logica di rilettura righe 318-335); costruisci la query con `Set` condizionale
   (la variabile della query è `IPostgrestTable<Expense>` o il tipo che restituisce `Set`; verificalo con
   `mcp__synapse__symbol_info`, non a memoria).
4. Nuovo `public async Task<IReadOnlyList<Expense>> SpeseDelleCarteAsync(Guid spazioId, IReadOnlyCollection<Guid> carte)`:
   lista vuota senza rete se `carte` è vuota; altrimenti `LeggiABlocchiAsync` con `.Where(e => e.SpaceId == spazioId)`,
   `.Filter("card_id", Constants.Operator.In, carte.Cast<object>().ToList())` (forma di riga 415), ordine come
   `MovimentiDelFondoAsync` (righe 135-141), `Get(default, Constants.CountType.Exact)`.

## `Services/CarteRepository.cs` (nuovo) — rispecchia `Services/BudgetRepository.cs:1-82`
Costruttore `(SupabaseService supabase, ExpenseRepository spese, RecurringExpenseRepository ricorrenti)`.
```csharp
public async Task<IReadOnlyList<Card>> ElencaAsync(Guid spazioId)                 // tutte, archiviate comprese, per created_at
public async Task<Card?> LeggiAsync(Guid cartaId)
public async Task<Card> CreaAsync(Guid spazioId, Guid autore, string nome, decimal saldoIniziale, DateTime dataSaldo, Guid? fondo = null)
        // ArgumentException se fondo != null e saldoIniziale != 0; Id = Guid.NewGuid(); Name = nome.Trim();
        // OpeningBalanceOn = ExpenseRepository.PerIlDatabase(dataSaldo)
public async Task<RisultatoSalvataggio<Card>> RinominaAsync(Guid cartaId, int versioneLetta, string nome)
public async Task<RisultatoSalvataggio<Card>> ArchiviaAsync(Guid cartaId, int versioneLetta, bool archiviata)
        // archiviare toglie anche la principale: lo fa il trigger, il client scrive solo archived
public async Task<bool> ScegliPrincipaleAsync(Guid spazioId, Guid? cartaId)
        // prima toglie is_primary alle altre carte dello spazio che ce l'hanno (Where SpaceId && IsPrimary, e Id != cartaId),
        // poi, se cartaId non è null, mette is_primary = true su quella (e non archiviata); true se la riga è stata toccata
        // (cartaId null: true). L'indice unico vieta due principali: l'ordine dei due passi conta, scrivilo nel commento.
public async Task<IReadOnlyList<CardTransfer>> TrasferimentiAsync(Guid spazioId)
        // ExpenseRepository.LeggiABlocchiAsync(..., t => t.Id), ordine transferred_on desc, id desc
public async Task<CardTransfer> TrasferisciAsync(Guid spazioId, Guid autore, Guid? daCarta, Guid aCarta, decimal importo, DateTime data, string? nota)
        // ArgumentException se importo <= 0 o daCarta == aCarta; nota vuota/spazi -> null, altrimenti Trim()
public async Task<bool> AnnullaTrasferimentoAsync(Guid trasferimentoId)            // come BudgetRepository.EliminaAsync
public async Task<DatiCarte> LeggiDatiAsync(Guid spazioId)
        // carte = ElencaAsync; regole = ricorrenti.ElencaAsync(spazioId); trasferimenti = TrasferimentiAsync;
        // spese = SpeseDelleCarteAsync(ids delle carte) + per ogni regola che è in CalcoliFondo.Sceglibili(regole, null)
        //   OPPURE è il FundId di una carta: spese.MovimentiDelFondoAsync(regola); unite e DistinctBy(Id)
        //   (la ricarica di un fondo pagata con la principale sta in entrambe le letture).
```
`Esito(...)` privato come `BudgetRepository.cs:61-70`. `Program.cs:24`: dopo `ExpenseCategoryRepository` aggiungi
`builder.Services.AddSingleton<CarteRepository>();`.

## Test (file nuovi, xUnit, stile `Eton.Tests/CalcoliFondoTests.cs:1-60`: helper statici che costruiscono i modelli)
`Eton.Tests/CalcoliCarteTests.cs`, almeno questi fatti, uno per `[Fact]`:
1. Nessun doppio conteggio: carta normale con saldo iniziale 0 dal 1/9; trasferimento di 200 dalla carta X (null, da
   fuori) il 2/9; spese con quella carta per 150 a settembre. `CalcoliSpese.PerMese(spese, 2026, 9).Totale == 150` e il
   saldo della voce == 50.
2. Spesa con carta conta nel mese come una spesa senza carta (stesso `PerMese(...).Totale`).
3. Saldo iniziale con spese anteriori alla sua data: saldo iniziale 300 al 10/9, spesa di 40 il 5/9 e di 25 il 12/9 →
   saldo 275; i Movimenti non contengono la spesa del 5/9.
4. Trasferimento dalla principale: principale (iniziale 1000) → carta B (iniziale 0) 200: principale 800, B 200,
   `Principale(elenco)` è la principale ed è la prima dell'elenco.
5. Nessuna principale → `Principale` null.
6. Carta archiviata: assente da `Elenco` di default, presente con `conArchiviate: true` con `Archiviata` true.
7. Carta di un altro spazio: non compare, e le sue spese/trasferimenti non cambiano i saldi dello spazio.
8. Fondo senza riga: compare come voce con `Carta == null`, `Chiave == fondo.Id`, saldo == `CalcoliFondo.Stato(...)!.Rimasto`.
9. Fondo collegato a una riga: una sola voce (quella con `Carta`), saldo == Rimasto del fondo + trasferimento in entrata.
10. Regola ricorrente non fondo: non compare.
11. Movimenti con chi: due persone (Guid diversi) su una carta condivisa; `PerPersona` dà per ciascuna entrate e uscite
    giuste, e l'ordine `Data` desc dei `Movimenti`.
`Eton.Tests/CarteSchemaTests.cs`:
- `Card` e `CardTransfer` non hanno colonne (`ColumnAttribute.ColumnName`) che contengono `number`, `iban`, `expir`,
  `cvv`, `pan`, `numero`, `scadenza` (case-insensitive; `pan` come parola intera o prefisso di segmento `_`).
- `Expense` ha `card_id` nullable.
Non scrivere test che leggono la migration: lo fanno già `PrivilegiInsertTests` (coprirà `cards` e `card_transfers` in
automatico) e `PolicyScritturaTests`.

## Verifica
verifica: `mcp__synapse__diagnostics` sui file toccati, poi `mcp__synapse__build`/`test` (in un worktree con
`root=<worktree>`); `dotnet build|test` in shell lo nega `hooks/build-via-synapse.ps1`, e solo se il tool synapse
fallisce si rilancia con `SYNAPSE_DOWN=1` davanti (PowerShell: `$env:SYNAPSE_DOWN=1;`), detto nel resoconto.
Lancia la suite intera alla fine e ricopia la riga di riepilogo; l'unico rosso tollerato è quello di
`PrivilegiInsertTests` descritto in testa, solo se la migration non c'è ancora.

## Riporto
`FATTO / DEVIAZIONI / VERIFICA / NOTE`, con le righe `test rosso` nel VERIFICA e le firme pubbliche finali (file:line).
