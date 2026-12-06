BRIEF 1 — Voce 1: le rate dicono quando finiscono

Worktree (radice di tutto): G:\Sviluppo\Eton\.unita\04-semplificazioni
PROGETTO: nessuno (il repo non ha un CLAUDE.md di progetto; convenzioni: commenti e testi in italiano, nessuna astrazione nuova)
SPECIFICA-UI: guida approvata il 2026-12-06 | docs/direzione-visiva.md — qui si usano solo classi esistenti (`dato`, `spiega`, `meta`), nessuno stile nuovo.
WCAG: 2.1 AA
TEST NUOVO: PianiARateTests.Stato_ultima_rata_e_quante_restano

## Obiettivo osservabile
Nella pagina «Spese ricorrenti», sulla riga di un piano a rate, e nel dettaglio del piano (RicorrenteEdit), si legge
«4 pagate su 10» al posto di «rata 5/10», e «Ultima rata: 18/05/2027 · ne restano 6».

## File da toccare (solo questi)
1. `Services/CalcoliRicorrenti.cs`
2. `Eton.Tests/PianiARateTests.cs`
3. `Pages/Ricorrenti.razor`
4. `Pages/RicorrenteEdit.razor`

## 1. Test PRIMA del fix (Eton.Tests/PianiARateTests.cs)
Aggiungi il test `Stato_ultima_rata_e_quante_restano`, nello stile di `Stato_prossima_rata_e_residuo` (PianiARateTests.cs:82-98),
che usa l'helper `Regola` (PianiARateTests.cs:128-134) modificandone i campi:
- caso A: `Regola(new DateTime(2026, 10, 15))` (3 rate, EndsOn 2026-12-15), oggi 2026-10-20 → `Pagate == 1`, `Restano == 2`,
  `Ultima == new DateTime(2026, 12, 15)`.
- caso B (quello della prova utenti): StartsOn 2026-08-18, DayOfMonth 18, Installments 10, PlanTotal 1000, Amount 100,
  EndsOn = StartsOn.AddMonths(9); oggi 2026-11-20 → `Prossima == 5`, `Pagate == 4`, `Restano == 6`, `Ultima == 2027-05-18`.
- caso C (piano fermato prima): come B ma EndsOn = 2027-01-31 → `Ultima == 2027-01-18`, `Restano == 2`, `Pagate == 4`.
Lancia il test sul codice di prima: non compilerà (proprietà mancanti). Ricopia nel tuo VERIFICA la riga
`test rosso  PianiARateTests.Stato_ultima_rata_e_quante_restano: <prima riga d'errore del compilatore, ricopiata dall'uscita di mcp__synapse__test o build>`.

## 2. Fix (Services/CalcoliRicorrenti.cs)
- `StatoPiano` (riga 23) diventa:
  `public sealed record StatoPiano(int Prossima, int Rate, decimal Residuo, DateTime Ultima, int Restano)` con in più
  `{ public int Pagate => Prossima - 1; }`. Aggiorna il summary di riga 22 in una riga: Ultima = data dell'ultima rata
  che il piano segnerà, Restano = rate ancora da segnare, prossima compresa; Pagate = rate già passate.
- `Stato` (righe 196-203): dopo aver calcolato `k` e `residuo`, calcola le rate da qui alla fine con
  `Dovuti(r.StartsOn, r.EndsOn, 1, r.DayOfMonth, materializzatoFinoA: null, prossima, FinePiano(r.StartsOn, r.Installments.Value))`
  (`Dovuti` è a riga 48, `FinePiano` a riga 186; `Dovuti` taglia già a `EndsOn`, quindi un piano fermato prima dà meno rate).
  `Ultima` = data dell'ultimo elemento, `Restano` = numero di elementi. Se la lista è vuota (piano incoerente), `Ultima = prossima`, `Restano = 1`.
  Nessun metodo nuovo, nessun overload nuovo.

## 3. Riga della lista (Pages/Ricorrenti.razor:100-104)
Dentro `@if (CalcoliRicorrenti.Stato(r, oggi) is { } piano)` sostituisci la riga 102
(`<span>rata <span class="dato">@piano.Prossima/@piano.Rate</span></span>`) con:
- `<span><span class="dato">@piano.Pagate</span> pagate su <span class="dato">@piano.Rate</span></span>`
- `<span>Ultima rata: <span class="dato">@Testi.DataSola(piano.Ultima)</span> · @(piano.Restano == 1 ? "ne resta" : "ne restano") <span class="dato">@piano.Restano</span></span>`
La riga del residuo (103) e «prossima:» (99) restano come sono.

## 4. Dettaglio del piano (Pages/RicorrenteEdit.razor)
Dentro il ramo `@if (Piano)` (righe 86-117), subito dopo il blocco `@if (Denaro.Prova(totaleTesto, out var totale)) { … }`
(chiude a riga 116), aggiungi:
```
@if (CalcoliRicorrenti.Stato(conflitto ?? regola!, DateTime.Today) is { } statoPiano)
{
    <p class="spiega">@statoPiano.Pagate pagate su @statoPiano.Rate · Ultima rata: <span class="dato">@Testi.DataSola(statoPiano.Ultima)</span> · @(statoPiano.Restano == 1 ? "ne resta" : "ne restano") @statoPiano.Restano</p>
}
```
(`conflitto ?? regola!` è la stessa forma di RicorrenteEdit.razor:268.) Un piano terminato non ha Stato: non mostra niente, già detto
da «Concluso il …» a riga 282.

## NON toccare
- `CalcoliRicorrenti.Occorrenza` e il suffisso « · rata k/N» delle spese segnate (è testo salvato nel database).
- Ogni altro file; `wwwroot/css/app.css`; nessun `.razor.css`.

## Budget di complessità
Nessuna astrazione nuova, nessun tipo nuovo oltre ai due campi e alla proprietà calcolata del record; nessun helper.

## Verifica
verifica: `mcp__synapse__diagnostics` sui file toccati, poi `mcp__synapse__build`/`test` (in un worktree con
`root=G:\Sviluppo\Eton\.unita\04-semplificazioni`); `dotnet build|test` in shell lo nega `hooks/build-via-synapse.ps1`, e solo se il tool
synapse fallisce si rilancia con `SYNAPSE_DOWN=1` davanti (PowerShell: `$env:SYNAPSE_DOWN=1;`), detto nel resoconto.
Sei l'unico implementer autorizzato a compilare in questo giro (un altro lavora in parallelo senza compilare).
Rispondi nel formato FATTO / DEVIAZIONI / VERIFICA / NOTE.
