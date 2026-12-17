# Brief 6 — correzioni dei rilievi sul brief 5

PROGETTO: nessun CLAUDE.md di progetto; convenzioni come nei brief 2, 3 e 5 (`handoff/16-registro-schede/brief-implementer-5.md`). Worktree `G:\Sviluppo\Eton\.unita\16-registro-schede`, path relativi a lì. Sei l'unico agente che scrive: puoi compilare e lanciare i test.
SPECIFICA-UI: guida approvata il 2026-12-17 | `docs/direzione-visiva-area-spese.md`. WCAG: 2.1 AA

## 1. `Pages/Spese.razor` — un campo solo per il dettaglio, chiuso al cambio di spazio

Oggi lo stato del dettaglio sta in due campi, `dettaglioId` (:311) e `spesaDelDettaglio` (:312), tenuti allineati a mano in quattro punti (:539-540, :547-550, :732-733, :738-740). Inoltre, quando si cambia spazio, la scheda del dettaglio resta aperta sulla spesa dello spazio di prima finché la lettura non finisce.

- Togli `dettaglioId`: resta solo `private Expense? spesaDelDettaglio;` (null = chiuso). Aggiorna il commento sopra (:308-310).
- `:34` → `@(spesaDelDettaglio is not null ? "con-dettaglio" : null)`; in `Riga` (:663) → `var scelta = s.Id == spesaDelDettaglio?.Id;`.
- `ApriDettaglio` → `popAperto = null; spesaDelDettaglio = spesa;`. `ChiudiDettaglio` → `fuocoSuRiga = spesaDelDettaglio?.Id; spesaDelDettaglio = null;`.
- In `Leggi`, nel blocco `if (attivo.Id != spazioDeiFiltri)` (:518-523) aggiungi `spesaDelDettaglio = null;`: la spesa è di un altro spazio, e non deve restare a schermo sotto lo Scheletro con il suo link di modifica. Commento di una riga.
- Il catch (:539-540) azzera solo `spesaDelDettaglio`. Il blocco a lettura riuscita (:547-551) diventa:
  ```csharp
  if (spesaDelDettaglio is { } aperta)
      spesaDelDettaglio = speseDelMese.FirstOrDefault(s => s.Id == aperta.Id);
  ```
  e tieni il commento sopra.
- Il blocco `@{ var sd = spesaDelDettaglio; }` (:276-278) resta: il campo, ora unico, è passato a quattro parametri e la variabile locale li tiene corti. Non è un rilievo da correggere.
- Il commento sopra `ScegliMese` (~:607-614) parla ancora di «riepilogo di uno spazio» e di `CaricaUnGiro`: riscrivilo in due o tre righe vere oggi. Leggi azzera `speseDelMese`, e durante la rilettura l'elenco cede il posto allo Scheletro. Il riepilogo in testa può mostrare zero per un istante, ed è una scelta deliberata: tenere i numeri del mese vecchio sotto il mese nuovo sarebbe fuorviante.

## 2. `Pages/Ricorrenti.razor` — la voce esce dal markup

Come `Riga` in `Pages/Spese.razor:658`: un `private RenderFragment Voce(RecurringExpense r)` in `@code`, con le quattro variabili locali (`prossima`, `piano`, `entrata`, `stato`, con i loro commenti) e il `<li>…</li>` di oggi (:95-145), **markup identico**. Nel markup resta:
```razor
<ul class="griglia-ric">
    @foreach (var r in s.Regole) { @Voce(r) }
</ul>
```

## 3. CSS — `verde` e `fioco` classi comuni

- `wwwroot/css/app.css`: nella sezione delle classi comuni del registro aggiunta dall'unità (quella con `.segno-fondo`, ~:3142), aggiungi `.verde { color: var(--secondario); }` e `.fioco { color: var(--testo-fioco); }`, con un commento di una riga («entrata in verde; testo di contorno attenuato»). Prima verifica con Grep che nessun altro `.razor` usi `class="…verde…"` o `fioco` con un altro significato. Il checker ha già cercato e ne ha trovati solo in Ricorrenti, Spese e RiepilogoPeriodo: ripeti la ricerca, e se trovi altro fermati e riportalo in NOTE.
- Togli `.verde` e `.fioco` da `Pages/Ricorrenti.razor.css:6-7` e `.tot .verde`/`.tot .fioco` da `Pages/Spese.razor.css:42,44`.
- `Shared/RiepilogoPeriodo.razor.css:39` (`.riepilogo3 dd.verde`) **resta**: `.riepilogo3 dd` (:30) fissa già un colore, che batterebbe la classe comune.

## NON toccare

`Pages/Budget.razor*`, `Pages/Home.razor*`, `Shared/Richiudibile.razor*`, `Shared/Cifra.razor*`, `Shared/PannelloSpesa.razor`, `Layout/*`, `Services/*`, `supabase/`, `Pages/SpeseTabella.razor`, i test.

## Budget di complessità

Nessun tipo nuovo, nessun componente nuovo, nessun metodo pubblico; un metodo privato di render (`Voce`). Un campo in meno.

verifica: `mcp__synapse__diagnostics` sui file toccati, poi `mcp__synapse__build`/`test` con `root=G:\Sviluppo\Eton\.unita\16-registro-schede`; `dotnet build|test` in shell lo nega `hooks/build-via-synapse.ps1`, e solo se il tool synapse fallisce si rilancia con `SYNAPSE_DOWN=1` davanti (PowerShell: `$env:SYNAPSE_DOWN=1;`), detto nel resoconto.

Formato del ritorno: `FATTO / DEVIAZIONI / VERIFICA / NOTE`, oppure `BLOCKED: <domanda>`.
