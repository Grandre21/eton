# Brief 2 — i test delle firme nuove (solo test)

ROOT: G:\Sviluppo\Eton\.unita\39-riattiva-carta (worktree). PROGETTO: nessuno.
FILE DA TOCCARE: `Eton.Tests/CalcoliPassaggiTests.cs`, `Eton.Tests/CarteRepositoryTests.cs` (nuovo). Nessun file di
produzione: le firme qui sotto non esistono ancora, i test non compilano, ed è voluto. NON lanciare build né test.

## Firme (le scriverà il brief 3)
```csharp
// CalcoliPassaggi
public static IReadOnlyList<(CardTransferRule Regola, DateTime Periodo)> DaSaltare(Guid cartaId, IReadOnlyList<CardTransferRule> regole, IReadOnlyList<Card> carte, DateTime oggi)
public static IReadOnlyList<string> AvvisiArchiviazione(Guid cartaId, DatiCarte dati, IReadOnlyList<CategoryBudget> budget, DateTime oggi)
// CarteRepository
internal static Task<RisultatoSalvataggio<Card>> DopoAverSaltato(int versioneLetta, Func<Task<Card?>> leggi, Func<Card, Task> salta, Func<Task<RisultatoSalvataggio<Card>>> scrivi)
```
`DaSaltare`: le regole ferme (`MotivoFermo` non null) che partono da `cartaId` o ci arrivano, ciascuna col periodo dell'ultima
data fino a `oggi` compreso; fuori quelle senza date passate e quelle il cui watermark è già lì o oltre.
`DopoAverSaltato`: legge la carta; null → Sparita; versione diversa → Conflitto con la carta letta; altrimenti `salta`, poi
`scrivi` e ne ritorna l'esito. Se `salta` lancia, l'eccezione risale e `scrivi` non parte.
`AvvisiArchiviazione`: frasi, una per voce, valutate come se la carta fosse attiva; vuoto se la carta non c'è.
- carta attiva, per ogni regola che oggi genera: `Si ferma il passaggio automatico verso «Casa» (ogni mese, il 13).`, oppure
  `da «Conto»` al posto di `verso «Casa»` se la carta è quella di arrivo;
- carta attiva, per ogni categoria (una volta sola) di un budget con `CardId` = la carta e non finito prima del mese di `oggi`:
  `Il budget «Spesa» resta collegato a questa carta archiviata: puoi sceglierne un'altra nel budget.`;
- carta archiviata, se almeno una regola riprenderebbe (l'altra carta è attiva), una frase sola:
  `I passaggi automatici riprendono dalla prossima data: quelli saltati non si recuperano.`

## Test
TEST NUOVO: CalcoliPassaggiTests (casi elencati)
- `Riattivata_la_carta_i_periodi_trascorsi_da_ferma_non_si_generano` (già scritto): fra il punto 2 e il 3, a carta ancora
  archiviata, chiama `DaSaltare(a.Id, …, 2026-12-05)` e scrivi il `Periodo` in `Regola.MaterializedThrough`, come fa il
  repository. Il resto non cambia. Nella `Theory` o in un secondo caso, lo stesso con archiviata la carta di partenza.
- La data di oggi è saltata: settimanale dello stesso giorno di `oggi` → il periodo è quello di oggi, la data dopo si genera.
- Ogni due settimane: dopo il salto la prossima data mantiene il ritmo da `StartsOn`.
- Restano fuori da `DaSaltare`: una regola di altre carte anche se ferma; una regola attiva della carta con arretrati, che
  `Dovuti` genera ancora; una regola con inizio futuro; una col watermark già oltre (mai indietro).
- Sezione spostata sotto un'altra carta: la sua regola verso la madre di prima è ferma e sta in `DaSaltare`.
- `AvvisiArchiviazione`: attiva con una regola in partenza e una in arrivo (testi esatti); regola già ferma per l'altra
  carta → niente; budget aperto, budget finito prima di questo mese (niente), due budget della stessa categoria (una frase);
  archiviata con regola che riprende (frase unica) e con l'altra carta archiviata (niente); nessuna regola né budget → vuoto.

TEST NUOVO: CarteRepositoryTests (stile di `Eton.Tests/RecurringExpenseRepositoryTests.cs:71-110`, delegate e contatori)
- carta assente → Sparita, né `salta` né `scrivi`; versione diversa → Conflitto con la carta letta, né `salta` né `scrivi`;
- `salta` lancia → l'eccezione risale e `scrivi` non è chiamato; tutto bene → `salta` prima di `scrivi`, esito di `scrivi`.

BUDGET: nessun helper nuovo oltre a quelli del file, se non per un `CategoryBudget` di prova. Verifica: rileggi il diff.
