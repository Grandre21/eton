BRIEF 2 — Voce 8 (budget) e voce 10 (budget già esistente → «Modificalo»)

Worktree (radice di tutto): G:\Sviluppo\Eton\.unita\04-semplificazioni
PROGETTO: nessuno (il repo non ha un CLAUDE.md di progetto; convenzioni: commenti e testi in italiano, nessuna astrazione nuova)
SPECIFICA-UI: guida approvata il 2026-12-06 | docs/direzione-visiva.md — solo classi esistenti (`spiega`, `dato`, `btn compatto`, `errore`, `quota`), nessuno stile nuovo.
WCAG: 2.1 AA

## Obiettivo osservabile
- Pagina Budget: un budget sforato dice «Hai superato di 7,00 € il limite di 200,00 €» al posto di «sforato di 7,00 €».
- Nuovo budget: chi cerca una categoria che ha già un budget trova un collegamento «Modifica il budget di <categoria>»;
  se il salvataggio viene rifiutato perché un budget c'è già, accanto all'errore c'è «Modificalo», che apre quel budget.

- Spese: in cima alla lista dei movimenti «Tocca una spesa per modificarla».
- Home: sotto il totale del mese, il confronto col mese prima in forma corta (freccia, percentuale, differenza) e una frase in parole.

## File da toccare (solo questi)
1. `Pages/Budget.razor`
2. `Pages/BudgetEdit.razor`
3. `Pages/Spese.razor`
4. `Pages/Home.razor`
5. `Pages/Home.razor.css` (NUOVO)

## 1. Pages/Budget.razor:89
Oggi: `<span class="quota dato">@(s.Residuo >= 0 ? "restano" : "sforato di") @Denaro.Testo(Math.Abs(s.Residuo))&#160;€</span>`.
Diventa: se `s.Residuo >= 0` lo stesso testo «restano X €» com'è; altrimenti
`<span class="quota">Hai superato di <span class="dato">@Denaro.Testo(-s.Residuo)&#160;€</span> il limite di <span class="dato">@Denaro.Testo(s.Budget.Amount)&#160;€</span></span>`.
Nient'altro nella pagina.

## 2. Pages/BudgetEdit.razor
a) Dopo il `</fieldset>` delle categorie in creazione (riga 60), i budget aperti che tolgono una categoria dall'elenco:
   le categorie mancanti sono quelle con un budget di `budgetDelloSpazio` con `EndsOn is null`
   (stessa regola di `CalcoliBudget.CategorieDisponibili`, Services/CalcoliBudget.cs:38-42). Se ce n'è almeno uno:
   ```
   <p class="spiega">Le categorie che hanno già un budget non sono nell'elenco: puoi cambiarne l'importo.</p>
   <p class="spiega">@foreach … <a href="expenses/budgets/@b.Id">Modifica il budget di @b.Category</a> (separati da « · ») </p>
   ```
   Ordine: quello di `CategorieSpesa.Elenco` come in `CalcoliBudget.DelMese` (righe 28-31), oppure semplicemente l'ordine
   di lettura se ti costa un helper: niente helper nuovi. La riga 63 «Ogni categoria ha già un budget.» diventa
   «Ogni categoria ha già un budget: puoi modificarne uno qui sopra.»
b) Il rifiuto per sovrapposizione (catch alle righe 275-279): oltre alla frase, cerca il budget che c'è già e offri «Modificalo».
   - campo nuovo `private Guid? esistenteId;`, azzerato all'inizio di `Salva()` e di `OnParametersSetAsync()` come `errore`.
   - nel catch, dopo il log: rileggi `await Repository.ElencaAsync(<id dello spazio attivo>)` dentro un suo try/catch
     (un errore qui lascia `esistenteId` null e la frase di oggi; log con `Diagnostica.ErroreGestito("[Budget] …")`),
     e prendi il primo con `Category` uguale (StringComparer.Ordinal) a `categoria` e
     `CalcoliBudget.ValeNelMese(b, Inizio.Year, Inizio.Month)` oppure `b.EndsOn is null`.
     Lo spazio: `Spazi.Attivo?.Id`; se null non rileggi.
   - testo dell'errore: con `esistenteId` trovato «C'è già un budget per @categoria in quei mesi: forse l'ha appena creato qualcun altro.»;
     senza, la frase di oggi (riga 278) invariata.
   - nel markup, subito dopo `<div class="errore" role="alert">@errore</div>` (riga 134), se `esistenteId is { } eid`:
     `<div class="azioni"><a class="btn compatto" href="expenses/budgets/@eid">Modificalo</a></div>`.
   La guardia d'uscita (`NavigationLock`, riga 39) resta: se il modulo ha dati, chiede conferma come per ogni uscita.

## 3. Pages/Spese.razor — voce 10, aiuto in cima alla lista
Subito dopo `<div class="testa-registro">…@Testi.Conteggio(…)…</div>` (righe 239-241) e prima di `<ul class="registro elenco-spese">`
aggiungi `<p class="spiega">Tocca una spesa per modificarla.</p>`. Nient'altro in Spese.razor (il confronto di Spese, riga 208, resta).

## 4. Pages/Home.razor + Pages/Home.razor.css (file NUOVO) — voce 8, confronto col mese in forma corta
Oggi la striscia del mese in Home (Home.razor:117-145) mostra totale, entrate, saldo e categorie, senza confronto.
a) Lettura (Home.razor:414-425): l'intervallo parte dal primo del mese PRIMA (`primoDelMese.AddMonths(-1)`), fine invariata,
   così `CalcoliSpese.PerMese` (Services/CalcoliSpese.cs:66-92) trova anche il mese precedente e riempie
   `TotalePrecedente` e `VariazionePercentuale`. È la stessa scelta di Spese.razor:545-559. Nessun cambio a `CalcoliSpese`.
   Aggiorna il commento di riga 420 in una riga (due mesi letti per il confronto).
b) Markup, dentro il ramo `else` della striscia (dopo lo span `.cime`, prima di `</a>` a riga 144), un blocco largo quanto la striscia:
   ```
   <span class="confronto">
     ramo 1 — VariazionePercentuale null (mese prima a zero):
        <span class="confronto-frase">Il mese scorso non hai segnato spese: niente da confrontare.</span>
     ramo 2 — VariazionePercentuale == 0:
        <span class="confronto-frase">Hai speso come a <mesePrima>.</span>
     ramo 3 — altrimenti, differenza d = Totale − TotalePrecedente:
        <span class="confronto-corto @(d < 0 ? "sceso" : "salito")">
           <span class="freccia" aria-hidden="true">↓</span>
           <strong>@Math.Abs(variazione)%</strong> <span class="sep">·</span> @Denaro.Testo(Math.Abs(d))&#160;€ su <mesePrima>
        </span>
        <span class="confronto-frase">Hai speso @Denaro.Testo(Math.Abs(d))&#160;€ @(d < 0 ? "in meno" : "in più") di <mesePrima>.</span>
        <span class="confronto-nota">confronto col totale di <mesePrima></span>
   </span>
   ```
   `<mesePrima>` = `CalcoliSpese.NomeMese(...)` del mese precedente a oggi (gennaio → dicembre), calcolato una volta sola.
   La freccia è SEMPRE «↓»: salendo la ruota il CSS di 180° (regola della guida, sotto). Il ramo 3 in una sola espressione
   `@if/else if/else`; nessun metodo nuovo se non uno privato per il nome del mese precedente, se ti serve.
c) `Pages/Home.razor.css`, NUOVO, solo queste regole (valori dalla guida, docs/direzione-visiva.md:130-135, variabili di app.css):
   ```
   .confronto { flex-basis: 100%; display: flex; flex-direction: column; gap: var(--s1); }
   .confronto-corto { font-family: <la stessa famiglia mono di .dato: leggi la regola .dato in wwwroot/css/app.css:417 e usa la sua variabile>;
                      font-size: var(--t-sm); font-weight: 400; line-height: 1.5; font-variant-numeric: tabular-nums; white-space: nowrap; }
   .confronto-corto.sceso { color: var(--secondario); }
   .confronto-corto.salito { color: var(--testo-tenue); }
   .confronto-corto.salito .freccia { display: inline-block; transform: rotate(180deg); }
   .freccia { font-size: .875rem; }   /* 14px */
   .sep { color: var(--testo-fioco); }
   .confronto-frase { color: var(--testo-tenue); font-size: var(--t-sm); }
   .confronto-nota { margin-top: var(--s2); color: var(--testo-fioco); font-size: var(--t-xs); }
   ```
   Nessuna regola su classi globali (`.striscia-spese`, `.dato`, `.totale`…): sono di app.css, che non si tocca.

## NON toccare
- Ogni altro file; la logica di `Salva`/`SalvaCon` fuori dal catch indicato; `CalcoliBudget.cs`; `CalcoliSpese.cs`; `wwwroot/css/app.css`;
  nessun `.razor.css` salvo il nuovo `Pages/Home.razor.css`.
- Il testo «ogni mese, finché non lo chiudo» della durata resta.

## Budget di complessità
Un solo campo nuovo in BudgetEdit (`esistenteId`); al più un metodo privato per la rilettura nel catch e uno per il mese precedente in Home; nessun tipo nuovo.

## Verifica
NON compilare e NON lanciare test: un altro implementer sta compilando nello stesso worktree e `obj/` si corrompe con due build parallele.
Verifica solo con `mcp__synapse__diagnostics` sui due file (root=G:\Sviluppo\Eton\.unita\04-semplificazioni). La build e i test li lancia l'orchestratore.
Rispondi nel formato FATTO / DEVIAZIONI / VERIFICA / NOTE.
