# Brief 3 — correzioni dopo la review

Radice W = `G:\Sviluppo\Eton\.claude\worktrees\62-dati-entrate-obiettivi-7662eb`. Lavora solo lì. Path assoluti nei comandi.
PROGETTO: nessuno (non c'è un CLAUDE.md; le convenzioni sono quelle dei file vicini).

FILE DA TOCCARE, e solo questi:
- `Eton.Tests/CalcoliSpendibileTests.cs`
- `Services/CalcoliSpendibile.cs`
- `Models/Card.cs` (un commento)
- `Eton.Tests/ApiAgenteTests.cs` (un test)

NON TOCCARE: ogni altro file, `.razor`, `wwwroot/`, SQL, `handoff/`. Nessun commit, nessun `git stash`, nessun `git checkout`.

BUDGET: nessun tipo nuovo, nessuna firma pubblica cambiata, una sola funzione locale nuova.

## Ordine obbligatorio
Prima i test nuovi (punto A), poi `mcp__synapse__test root=W filter=FullyQualifiedName~CalcoliSpendibileTests` sul codice di
produzione com'è adesso, e ricopi le righe rosse; solo dopo i punti B, C, D.

TEST NUOVO: Una_ricarica_di_fondo_scaduta_e_non_scritta_sta_fra_le_non_contate
TEST NUOVO: Un_trasferimento_futuro_che_porta_soldi_da_fuori_dalle_carte_contate_non_si_conta
TEST DI CARATTERIZZAZIONE: Una_ricarica_di_fondo_gia_scritta_non_si_ripropone

## A — Test in `CalcoliSpendibileTests.cs`
Nella fabbrica `Movimento` (riga 22) valorizza `CreatedAt` con la data del movimento: una riga vera del database ce l'ha sempre,
una prevista no.
1. `Una_ricarica_di_fondo_scaduta_e_non_scritta_sta_fra_le_non_contate`: fondo (`IsFund`) che cade prima di `Oggi`, mai scritto;
   in `Spese` metti la ricarica prevista come la mette davvero `ExpenseRepository.MovimentiDelFondoAsync`
   (`Services/ExpenseRepository.cs:149`): le `Righe` di
   `CalcoliRicorrenti.Fondi([], [fondo], fondo.StartsOn, Oggi, Oggi)`. Atteso: quella ricarica compare in `NonContate` una volta
   sola, insieme a quelle in arrivo del mese se ce ne sono; `Cifra` non cambia.
2. `Una_ricarica_di_fondo_gia_scritta_non_si_ripropone`: la stessa occorrenza, ma scritta davvero (con `CreatedAt`,
   `RecurringId`, `RecurringPeriod`) e con `MaterializedThrough` ancora null: non sta in `NonContate`.
3. `Un_trasferimento_futuro_che_porta_soldi_da_fuori_dalle_carte_contate_non_si_conta`: data dopo `Oggi`; da fuori
   (`FromCardId` null) e da un salvadanaio verso una carta contata → `Saldi` non li comprende. Nello stesso test o in uno
   accanto: fra due carte contate la somma non cambia; un trasferimento con data di oggi si conta; uno futuro in uscita verso un
   salvadanaio resta tolto.

## B — `Services/CalcoliSpendibile.cs`
1. Funzione locale, usata da entrate, trasferimenti, fisse e passaggi al posto della condizione ripetuta:
```csharp
// Prima del saldo iniziale un movimento, anche una volta scritto, non tocca il saldo.
bool ToccaISaldi(Guid? cartaId, DateTime data)
    => cartaId is { } id && carte.TryGetValue(id, out var c) && !CalcoliCarte.PrimaDelSaldoIniziale(c, data);
```
2. `nonArrivate` = entrate future con `ToccaISaldi(s.CardId, s.SpentOn)` + trasferimenti futuri (`dati.Trasferimenti`,
   `TransferredOn.Date > oggi.Date`) con `ToccaISaldi(t.ToCardId, t.TransferredOn) && !ToccaISaldi(t.FromCardId, t.TransferredOn)`.
   Commento: i soldi con una data futura sono già nel saldo ma non ci sono ancora; fra due carte contate la somma non cambia.
3. A `CalcoliRicorrenti.Fondi` non passare le previste senza carta:
   `dati.Spese.Where(e => e.CreatedAt != default || e.CardId is not null).ToList()`.
   Commento col perché: `LeggiDatiAsync` mette fra le spese anche le ricariche previste dei fondi, e `Fondi` le prenderebbe per
   già scritte. Le previste non hanno `CreatedAt` (`CalcoliRicorrenti.cs`, commento dentro `Fondi`). Una prevista CON carta
   invece resta: è già tolta dal saldo di quella carta, e rimetterla fra le fisse la toglierebbe due volte.
   Per questo serve anche un test di caratterizzazione, `Una_prevista_con_carta_gia_nel_saldo_non_si_toglie_due_volte`: regola di
   spesa non fondo, con carta contata, scaduta e non scritta, la cui prevista (`CreatedAt` default, `CardId` valorizzato) sta già
   in `dati.Spese`: la `Cifra` scende dell'importo una volta sola. Aggiungilo nel punto A.
4. `fisse` e `nonContate` diventano due `Where` su `occorrenze`: `ToccaISaldi(e.CardId, e.SpentOn)` e
   `e.CardId is not { } id || !carte.ContainsKey(id)`. Una fissa prima del saldo iniziale resta fuori da tutte e due, come oggi.

## C — `Models/Card.cs:8`
«da saldo iniziale, trasferimenti e spese» → «da saldo iniziale, trasferimenti, spese ed entrate». Nient'altro.

## D — `Eton.Tests/ApiAgenteTests.cs`, `La_carta_sulle_entrate_cambia_solo_il_ramo_della_carta`
Togli l'aritmetica sugli indici: unisci le righe con `"\n"`, applica al testo di prima due `Replace` (il blocco tolto → vuoto; il
ramo `elsif` nuovo inserito dopo la riga che lo precede davvero nella migration) e fai un solo `Assert.Equal(atteso, dopo)`.
Aggiungi `Assert.NotEqual(prima, dopo)`. I testi si ricopiano dalle due migration.

## Verifica
`mcp__synapse__test` (con `root=W`) sui filtri `CalcoliSpendibileTests` e `ApiAgenteTests`, poi il giro completo; `dotnet` in shell
è negato. Ritorno: FATTO / DEVIAZIONI / VERIFICA (con le righe `test rosso  <nome>: <riga>`) / NOTE.
