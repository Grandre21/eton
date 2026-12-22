# Brief 5 — correzioni dopo la revisione

PROGETTO: nessuno (non c'è un CLAUDE.md di progetto). Commenti e testi in italiano, stile dei file vicini.
SPECIFICA-UI: guida approvata il 2026-12-06 | docs/direzione-visiva.md. Nessun elemento nuovo: `p.errore-campo` e `p.spiega` già usati. Nessun CSS.
WCAG: 2.1 AA
FILE: `Services/CalcoliCarte.cs`, `Shared/BancaComprende.razor`, `Shared/PannelloAllineamento.razor`, `Shared/PannelloAllineaTutto.razor`, `Shared/SegnaSpesa.cs`,
`Services/AuthStateService.cs`. NON TOCCARE: `Eton.Tests/` (i test ci sono già), `Pages/`, `supabase/`, `docs/`, `handoff/`.

1. `CalcoliCarte.NelleSezioni` (BH1). Un investimento col valore segnato entro `data` vale: valore + (`SaldoAFineDi` a `data` − `SaldoAFineDi` al giorno di `ValoreAl`).
   Così i soldi entrati o usciti dopo il giorno del valore si contano; quelli dello stesso giorno sono già dentro il valore segnato. Il `<summary>` lo dice.
2. `CalcoliCarte.MotivoTotaleBloccato(Guid cartaId, DatiCarte dati, DateTime data)` → `string?` (BH3), accanto a `MotivoAllineamentoBloccato`: la prima sezione non
   archiviata e non eliminata, con `OpeningBalance` diverso da 0 e `PrimaDelSaldoIniziale` vero, dà la frase: «{Nome} ha un saldo iniziale del {data}: prima di quel giorno il
   totale non si può confrontare. Scegli quel giorno o uno dopo.» (`Testi.DataSola`); altrimenti null. Quali sezioni contano si scrive una volta sola, per questo metodo e
   per `NelleSezioni`. In `PannelloAllineamento`, con `comprende == true` e quel motivo non null: `p.errore-campo` con la frase sotto `BancaComprende`, `Riepilogo()` null e
   «Salva» spento. In `PannelloAllineaTutto` non serve: la data è oggi.
3. `CalcoliCarte.SoldiDaParte((decimal? Salvadanai, decimal? Investimenti) nelle)` accanto a `ConIndeterminativo` (CC4): è il `Parola` statico di `BancaComprende.razor`, che si
   toglie. Aggiorna i richiami. In `PannelloAllineaTutto` la frase «Dopo la conferma è cambiato…» usa `ConIndeterminativo` per le parole (CC3).
4. `PannelloAllineaTutto`: la frase «Dopo la conferma è cambiato…» compare solo con `!occupato` (BH2): durante la rilettura i dati sono ancora quelli di prima. Una riga di commento.
5. `PannelloAllineaTutto`, passo di una carta: `haSezioni` da `nelle is not (null, null)`; il riepilogo diventa una catena piatta `if` manca la scelta / `else if` differenza 0 /
   `else if` differenza, con `decimal? differenza` calcolata sopra, come in `PannelloAllineamento`.
6. `PannelloAllineamento`: `private bool ChiedeScelta => HaSezioni && DataRagionevole && Motivo is null;` usata nelle due condizioni del markup (r. 51 e 59).
7. Solo nelle righe AGGIUNTE da questa unità (`BancaComprende` tre righe, «In Eton adesso, in tutto»): `<Cifra Valore="x" />` senza segno né `Math.Abs`, perché `Cifra` scrive già
   il «−». Le righe che c'erano prima non si toccano.
8. `SegnaSpesa.cs`: `SpiegaRate` e `SpiegaRicorrente` chiamano un privato comune `SpiegaRipetuta(v, prima, "rata", "Le rate")` / `("volta", "Quelle")`. Testi identici a oggi.
9. `AuthStateService.cs` r. 70-78: la riga sull'ultima carta va in coda al `<summary>`, in un `<para>`; il paragrafo sull'impronta torna com'era prima (`git show HEAD:Services/AuthStateService.cs`).

Budget: nessun tipo nuovo, un helper privato per le sezioni che contano e `SpiegaRipetuta`; nient'altro.

verifica: `mcp__synapse__diagnostics` sui file toccati. Build e test NON li lanci: li lancia la sessione (mandato). Nessun git che scriva.
