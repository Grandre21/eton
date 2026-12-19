# Brief B — app: regole dei passaggi ricorrenti, calcolo e generazione

PROGETTO: nessun CLAUDE.md di progetto; convenzioni = quelle dei file vicini citati sotto (commenti italiani che dicono il
perché, `<summary>` brevi, nomi italiani, nessun accesso a rete nelle classi `Calcoli*`). Blazor WebAssembly .NET,
client Supabase.Postgrest 4.4.0.

## Obiettivo
Il client conosce le regole «passaggio ricorrente» (tabella `card_transfer_rules`, creata dal brief A in parallelo: il
contratto è qui sotto) e, ogni volta che legge le carte, genera i trasferimenti dovuti fino a oggi, legati alla regola,
senza doppioni. Due modi: `fisso` (passa `Amount`) e `rabbocco` (passa `Amount − saldo della carta di arrivo
all'inizio del giorno dovuto`; se il risultato è ≤ 0 non passa niente, ma il periodo conta come fatto). Due cadenze:
`mensile` (giorno 1..31, troncato all'ultimo del mese come `CalcoliRicorrenti.Dovuti`, Services/CalcoliRicorrenti.cs:76)
e `settimanale` (weekday ISO 1 = lunedì … 7 = domenica).

## Contratto del database (dal brief A, non cambiarlo)
`card_transfer_rules`: id uuid · space_id uuid · created_by uuid null · from_card_id uuid · to_card_id uuid · mode text
('fisso'|'rabbocco') · amount numeric(12,2) > 0 · cadence text ('mensile'|'settimanale') · day_of_month smallint null
(solo mensile) · weekday smallint null (solo settimanale) · starts_on date · note text null (≤ 150) ·
materialized_through date null (inizio dell'ultimo periodo generato) · version int · created_at · updated_at.
Grant insert: (id, space_id, created_by, from_card_id, to_card_id, mode, amount, cadence, day_of_month, weekday,
starts_on, note). Grant update: (mode, amount, cadence, day_of_month, weekday, starts_on, note, materialized_through).
`card_transfers` ha due colonne nuove: `rule_id uuid null` (FK on delete set null) e `rule_period date null`, vincolo
unico `(rule_id, rule_period)`; grant insert (rule_id, rule_period). Periodo = primo del mese (mensile) o il lunedì
della settimana della data (settimanale).

## File
1. NUOVO `Models/CardTransferRule.cs` — modello `[Table("card_transfer_rules")]`, forma di `Models/Card.cs` (leggilo):
   colonne sopra; `SpaceId`, `CreatedBy`, `FromCardId`, `ToCardId` con `ignoreOnUpdate: true`; `MaterializedThrough`
   (`DateTime?`) con `ignoreOnInsert: true`; `Version`, `CreatedAt`, `UpdatedAt` con entrambi gli ignore;
   `DayOfMonth` e `Weekday` `int?`; `Note` `string?`; date come `DateTime` (commento come in Card.cs:22). Nello stesso
   file due classi di costanti come `TipoCarta` (Card.cs:45-50): `ModoPassaggio { Fisso = "fisso", Rabbocco = "rabbocco" }`
   e `CadenzaPassaggio { Mensile = "mensile", Settimanale = "settimanale" }`.
2. `Models/CardTransfer.cs` — due proprietà in più, `RuleId` (`Guid?`, "rule_id") e `RulePeriod` (`DateTime?`,
   "rule_period"), entrambe `ignoreOnInsert: true, ignoreOnUpdate: true`: il trasferimento a mano non le invia (così
   resta valido anche prima che lo script di produzione sia lanciato), quello generato le scrive con un modello a parte.
3. `Services/CalcoliCarte.cs`:
   - `DatiCarte` (riga 8) riceve una proprietà `public IReadOnlyList<CardTransferRule> Passaggi { get; init; } = [];`
     (init e non parametro posizionale: le chiamate esistenti `new DatiCarte(…)` in Pages/Spese.razor:561,
     Shared/SegnaSpesa.cs:96 e nei test non cambiano).
   - NUOVO metodo pubblico `public static decimal SaldoPrimaDi(Guid cartaId, DatiCarte dati, DateTime data)`: il saldo
     della carta (saldo iniziale + movimenti di `MovimentiDi`, riga 133, con lo stesso fondo che le assegna `Elenco`,
     riga 68) contando solo i movimenti con `Data.Date < data.Date`. 0 se la carta non è fra `dati.Carte`. È «il calcolo
     che già dà il saldo di una carta»: non riscriverne un altro.
4. NUOVO `Services/CalcoliPassaggi.cs` — classe statica pura (forma di `Services/CalcoliRicorrenti.cs`, nessun accesso
   a rete), con:
   - `public sealed record PassaggioDovuto(CardTransferRule Regola, DateTime Periodo, DateTime Data, decimal Importo);`
     (Importo 0 = periodo da segnare come fatto senza trasferimento)
   - `public static DateTime Periodo(CardTransferRule r, DateTime data)` — primo del mese, o il lunedì della settimana.
   - `public static IReadOnlyList<DateTime> Date(CardTransferRule r, DateTime da, DateTime a)` — le date dovute in
     `[max(da, StartsOn), a]`, crescenti. Lancia `ArgumentOutOfRangeException` per un giorno/weekday fuori intervallo o
     incoerente con la cadenza (stesso motivo di Dovuti, CalcoliRicorrenti.cs:44-58).
   - `public static string? MotivoFermo(CardTransferRule r, IReadOnlyList<Card> carte)` — perché la regola non genera,
     o null. Nell'ordine: partenza assente o archiviata → `"Fermo: la carta di partenza è archiviata o non c'è più."`;
     arrivo assente o archiviato → `"Fermo: la carta di arrivo è archiviata o non c'è più."`; arrivo con `FundId` →
     `"Fermo: la carta di arrivo è alimentata da un fondo."`; partenza sezione (`ParentId` non null) e arrivo diverso
     dalla madre → `"Fermo: da una sezione i soldi tornano solo alla carta che la contiene."`.
   - `public static IReadOnlyList<PassaggioDovuto> Dovuti(Guid spazioId, DatiCarte dati, DateTime oggi)` — per ogni
     regola di `dati.Passaggi` dello spazio e senza `MotivoFermo`, le date da `StartsOn` a `oggi` il cui periodo è dopo
     `MaterializedThrough` e per cui `dati.Trasferimenti` non ha già un trasferimento con quello stesso
     `(RuleId, RulePeriod)`. Tutte insieme in ordine di data e poi di `Regola.Id`, e **in sequenza**: l'importo di un
     rabbocco si calcola con `SaldoPrimaDi(ToCardId, copia, data)` dove `copia` è `dati with { Trasferimenti = … }` a cui
     sono già stati aggiunti (in memoria) i trasferimenti dovuti calcolati prima nella stessa chiamata. Rabbocco:
     `Math.Max(0, Amount - saldo)`; fisso: `Amount`.
   - `public static string Cadenza(CardTransferRule r)` — mensile: `CalcoliRicorrenti.Cadenza(1, r.DayOfMonth!.Value, r.StartsOn)`
     (es. «ogni mese, il 13»); settimanale: «ogni lunedì», «ogni martedì», … «ogni domenica».
   - `public static string NotaGenerata(CardTransferRule r)` — `"Automatico"` oppure `"Automatico · " + nota` (nota trimmed).
5. NUOVO `Services/PassaggiRepository.cs` — forma di `Services/RecurringExpenseRepository.cs` (leggilo: client ripreso a
   ogni metodo, nessun controllo di autorizzazione, `Esito` a zero righe Sparita/Conflitto/Rifiutata alle righe 130-143):
   - `public sealed record DatiPassaggio(Guid DaCarta, Guid ACarta, string Modo, decimal Importo, string Cadenza, int? Giorno, int? GiornoSettimana, DateTime Inizio, string? Nota);`
   - `ElencaAsync(Guid spazioId)`; `LeggiAsync(Guid id)`;
     `CreaAsync(Guid spazioId, Guid autore, DatiPassaggio dati)` (id con Guid.NewGuid(), nota trimmed o null se vuota,
     data con `ExpenseRepository.PerIlDatabase`; DaCarta/ACarta uguali → ArgumentException; giorno incoerente con la
     cadenza → ArgumentException);
     `SalvaAsync(Guid id, int versioneLetta, DatiPassaggio dati)` (Set di mode, amount, cadence, day_of_month,
     weekday — uno dei due null —, starts_on, note; le carte NON si cambiano: ignora DaCarta/ACarta; filtro di versione
     come RecurringExpenseRepository.SalvaAsync, righe 86-108);
     `EliminaAsync(Guid id)` (forma di RecurringExpenseRepository.EliminaAsync, righe 154-165).
   - `public async Task<IReadOnlyList<CardTransfer>> GeneraAsync(Guid spazioId, DatiCarte dati, DateTime oggi)` — chiama
     `CalcoliPassaggi.Dovuti`; l'autore è l'utente corrente letto come in ExpenseRepository.MaterializzaAsync
     (Services/ExpenseRepository.cs:189-191; se non c'è, ritorna vuoto). Per regola, in un try/catch ciascuna (riga
     195-239, stesso schema): upsert delle righe con Importo > 0 tramite un modello interno `TrasferimentoGenerato`
     (`[Table("card_transfers")]`, nessun flag ignore, colonne id, space_id, from_card_id, to_card_id, amount,
     transferred_on, note, created_by, rule_id, rule_period: stesso motivo di `OccorrenzaRicorrente`,
     ExpenseRepository.cs:497-516 — leggi quel commento) con `OnConflict = "rule_id,rule_period"`,
     `IgnoreDuplicates`, `Returning = Minimal`; poi avanza `materialized_through` al periodo dell'ultimo dovuto della
     regola (anche se il suo importo era 0), senza filtro di versione (come AvanzaWatermarkAsync, righe 167-179), e
     aggiorna `MaterializedThrough` sull'oggetto in memoria. Ritorna i trasferimenti scritti come `CardTransfer`
     (RuleId e RulePeriod valorizzati) per aggiungerli ai dati senza rileggere. `Diagnostica.ErroreGestito("[Passaggi] …")` nei catch.
6. `Services/CarteRepository.cs` — il costruttore riceve anche `PassaggiRepository`. `LeggiDatiAsync` (righe 169-182):
   dopo le letture attuali legge le regole in un try/catch proprio (se la tabella non esiste ancora, cioè prima dello
   script di produzione, le regole sono vuote e le carte si leggono come oggi: `Diagnostica.ErroreGestito`), poi chiama
   `GeneraAsync` con `DateTime.Today` e restituisce `DatiCarte` con `Passaggi` = regole e `Trasferimenti` = letti + generati.
7. `Program.cs` — registra `builder.Services.AddSingleton<PassaggiRepository>();` accanto agli altri repository.
8. NUOVO `Eton.Tests/CalcoliPassaggiTests.cs` (forma di `Eton.Tests/CalcoliCarteTests.cs`, righe 1-45 per gli helper).
   Controlla con Grep che nessun test costruisca `new CarteRepository(`; se qualcuno lo fa, adegualo.

NON TOCCARE: `Services/CalcoliSpese.cs`, `Services/CalcoliBudget.cs`, `Services/CalcoliFondo.cs`, ogni migration, ogni
file `.razor`, `handoff/PIANO.md`, `handoff/CODA.md`.

## Test
TEST NUOVO: Eton.Tests/CalcoliPassaggiTests.cs
Scrivi PRIMA il file di test (che usa le firme nuove), lancialo con `mcp__synapse__test` sul codice di prima (non
compila: ricopia la prima riga d'errore del compilatore), poi scrivi il codice e rilancia. Casi, ognuno un [Fact]:
- rabbocco fino a 200 con la carta di arrivo a 3,50 all'inizio del giorno → un dovuto di 196,50
- rabbocco fino a 200 con 200 → nessun trasferimento (Importo 0 o nessun dovuto con importo > 0)
- rabbocco fino a 200 con 250 → nessun trasferimento
- rabbocco che non conta una spesa fatta lo stesso giorno dovuto (saldo all'inizio del giorno)
- due mesi dovuti di seguito con rabbocco: il secondo tiene conto del trasferimento generato per il primo
- fisso mensile il 31 in un mese di 30 giorni → il 30
- settimanale il lunedì su un mese con cinque lunedì (giugno 2026: 1, 8, 15, 22, 29) → cinque date, periodi = quei lunedì
- la rigenerazione non duplica: con `MaterializedThrough` al periodo dell'ultimo → nessun dovuto; e con il trasferimento
  già presente in `Trasferimenti` (RuleId e RulePeriod uguali) ma watermark indietro → nessun dovuto per quel periodo
- regola con carta di arrivo archiviata → MotivoFermo non null e nessun dovuto
- regola verso una carta con fondo → fermo
- da sezione verso una carta che non è la madre → fermo; verso la madre → genera
- SaldoPrimaDi esclude i movimenti del giorno stesso e quelli dopo
- Cadenza: «ogni mese, il 13» e «ogni lunedì»
- Date lancia per cadenza mensile senza giorno

Budget di complessità: tipi nuovi al più questi — CardTransferRule, ModoPassaggio, CadenzaPassaggio, PassaggioDovuto,
CalcoliPassaggi, PassaggiRepository, DatiPassaggio, TrasferimentoGenerato. Nessuna interfaccia, nessuna astrazione;
un helper con un solo call-site va inline.

verifica: `mcp__synapse__diagnostics` sui file toccati, poi `mcp__synapse__build`/`test`; `dotnet build|test` in shell
lo nega `hooks/build-via-synapse.ps1`, e solo se il tool synapse fallisce si rilancia con `SYNAPSE_DOWN=1` davanti
(PowerShell: `$env:SYNAPSE_DOWN=1;`), detto nel resoconto. Oggi la suite ha 649 test verdi.
