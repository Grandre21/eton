# Brief 5 — correzioni dei rilievi sui brief 2 e 3

PROGETTO: nessun CLAUDE.md di progetto; convenzioni come nei brief 2 e 3 (`handoff/16-registro-schede/brief-implementer-2.md`, `-3.md`). Worktree `G:\Sviluppo\Eton\.unita\16-registro-schede`, path relativi a lì. Sei l'unico agente che scrive: puoi compilare e lanciare i test.
SPECIFICA-UI: guida approvata il 2026-12-17 | `docs/direzione-visiva-area-spese.md`. WCAG: 2.1 AA

**Fatto di Blazor da tenere presente** (precedente nel progetto: `Pages/Budget.razor.css:3,63` stila `.griglia-bf` e `.bf-azioni` che stanno dentro `<Richiudibile><ChildContent>` in `Pages/Budget.razor:107,126` senza `::deep`): l'isolamento CSS marca gli elementi per il file in cui sono **scritti**. Il markup scritto in una pagina dentro `<Testa>`/`<ChildContent>` di un figlio porta lo scope della pagina: non serve `::deep`. `::deep` serve solo per elementi scritti nel `.razor` di un componente figlio (l'`svg` di `Icona`, `.testa-rich` di `Richiudibile`).

## 1. `Services/CalcoliRegistro.cs` + test: `Iniziale` unica e sicura con le emoji

TEST NUOVO: Iniziale_prende_il_primo_carattere_intero_anche_con_un_emoji

Scrivi prima il test in `Eton.Tests/CalcoliRegistroTests.cs` (casi: «casa» → «C»; «  svago» → «S»; «» e null → «?»; «🏠 Casa» → «🏠»), lancialo con `mcp__synapse__test` sul codice di prima (non compilerà: `CalcoliRegistro.Iniziale` non esiste) e ricopia nel VERIFICA la riga `test rosso  Iniziale_prende_il_primo_carattere_intero_anche_con_un_emoji: <riga d'errore ricopiata dall'uscita>`. Poi aggiungi a `CalcoliRegistro`:
`public static string Iniziale(string? categoria)` → «?» se vuota o di soli spazi, altrimenti il primo elemento di testo dopo `Trim()` (`System.Globalization.StringInfo.GetNextTextElement(testo)` o `new StringInfo(testo).SubstringByTextElements(0, 1)`), con `ToUpperInvariant()`. Una riga di commento: un'emoji è due `char`, prenderne uno solo dà un glifo rotto. Poi in `Pages/Spese.razor` e `Pages/Ricorrenti.razor` togli le due copie private di `Iniziale` e usa `CalcoliRegistro.Iniziale(...)`.

## 2. `Pages/Spese.razor`

a. **Il dettaglio non sfarfalla durante una rilettura** (bug-hunter: `Leggi` svuota `speseDelMese` prima dell'await, `SpesaDelDettaglio` diventa null e la scheda si chiude e riapre rubando il fuoco). Tieni la spesa mostrata in un campo `Expense? spesaDelDettaglio`: la imposta `ApriDettaglio`, la azzera `ChiudiDettaglio`, e `Leggi` la aggiorna **solo a lettura riuscita** (trovata in `speseDelMese` → la nuova istanza; non trovata → null insieme a `dettaglioId`; nel catch di errore → resta com'è? No: in errore chiudi come oggi). Il markup passa quel campo a `DettaglioSpesa`. Dichiara una sola variabile locale per i quattro parametri (oggi `SpesaDelDettaglio` è valutato quattro volte con nomi `sd`/`sp`): con il campo il problema sparisce.
b. **Il giorno di una spesa appena segnata si apre**: la `@key` della scheda del giorno diventa `(g.Giorno, filtri.Attivi, ContieneNuova(g))` e `ApertaAllInizio` = `CalcoliRegistro.ApertoAllInizio(...) || ContieneNuova(g)`, dove `ContieneNuova(g)` = `ultimaSpesaCreataId is { } id && g.Movimenti.Any(m => m.Id == id)` (inline se è un'espressione sola, o un metodo privato di una riga). Commento: così il lampo verde di `riga-nuova` si vede anche su un giorno più vecchio di ieri.
c. **`righe` (dizionario dei riferimenti) si svuota** in testa a `Leggi` (`righe.Clear()`), come `pulsantiFondo` in `Pages/Budget.razor:292`.
d. **Una lettura sola del mese** (backend-expert: il mese precedente si leggeva solo per il confronto, che non c'è più). Come `Pages/Budget.razor:300-304`: `da = primo del mese`, `a = ultimo del mese`; `speseDelMese = periodo.Righe` (senza filtro per mese); togli il campo `riepilogo` e il suo azzeramento; in `Leggi` `var stati = CalcoliBudget.DelMese(budget, CalcoliSpese.PerMese(speseDelMese, anno, mese), anno, mese);`. Aggiorna i commenti che parlano di due mesi.
e. **La riga di un movimento esce dal markup** (annidamento a 7 livelli): un metodo `private RenderFragment Riga(Expense s)` in `@code`, nella forma di `Opzione` già nella pagina; nel markup resta `@foreach (var s in g.Movimenti) { @Riga(s) }`. Markup della riga identico a oggi.
f. **Aiuto** in testata: le frasi su «Sotto il saldo» e «cambiando mese cambiano il totale e le categorie» non sono più vere. Riscrivile: «In testa, uscite, entrate e saldo del periodo scelto; con un filtro attivo contano solo i movimenti filtrati.»; «Le spese pagate da un fondo restano nel registro col segno «dal fondo», ma non contano nelle uscite: sono già nella ricarica.»; «Il periodo si sceglie dal filtro «Periodo».»; tieni le altre frasi che restano vere.
g. **Annuncio**: togli `aria-live` dal `<dl>` di `Shared/RiepilogoPeriodo.razor` (col filtro «Testo» annuncerebbe tre cifre a ogni tasto); metti `role="status"` sullo `<span class="chip-conta">` in `Pages/Spese.razor`.

## 3. CSS senza `::deep` dove non serve

- `Pages/Ricorrenti.razor.css`: togli il prefisso `.sezioni-ric ::deep` da tutte le regole; resta `::deep` solo per l'`svg` di `Icona` (`.sotto-soglia ::deep svg`). Togli il `<div class="sezioni-ric">` da `Pages/Ricorrenti.razor` se non serve più ad altro (le sezioni restano in sequenza come oggi). Togli la regola `.pill-fondo` e usa nel markup la classe comune `segno-fondo` (app.css); togli `.imp.verde` (la copre `.verde`).
- `Pages/Spese.razor.css`: le regole `::deep` sotto `.registro-pagina` che colpiscono markup scritto in `Spese.razor` (`.tot .verde`, `.tot .fioco`) diventano normali; `.in-arrivo .testa-rich .tot` resta `::deep` (`.testa-rich` è di `Richiudibile`) nella forma `.registro-pagina ::deep .in-arrivo .testa-rich .tot`. Verifica ogni regola di quel file con lo stesso criterio.

## 4. `Pages/Ricorrenti.razor`

- `Classe` diventa `ClasseRimasto` (stesso nome di `Pages/Budget.razor:261`).
- Ramo del fondo meno annidato: `var stato = stati.GetValueOrDefault(r.Id);` (solo i fondi hanno uno stato: `StatiDeiFondiAsync` elenca solo regole `IsFund`), poi tre `@if` in sequenza al primo livello dentro `small`: `r.IsFund` → `<span class="segno-fondo">fondo</span>`; `stato is not null` → rimasti; `stato is { SottoSoglia: true }` → sotto il 20%.

## 5. `Shared/NavigazioneSpese.razor` e `.razor.css`

Un solo segno per la voce attiva: `<a href="@v.Rotta" class="pill-nav @(v.SoloLargo ? "solo-largo" : null)" aria-current="@(attiva ? "page" : null)">`; via lo switch a quattro rami e la classe `attiva`; nel CSS `.sotto-nav a.solo-largo.attiva` diventa `.sotto-nav a.solo-largo[aria-current="page"]`.

## 6. `wwwroot/css/app.css`

Togli `.riga-terminata` e il suo commento («Terminata = spenta…», ~:2831-2833): non ha più usi (verificalo con Grep).

## NON toccare

`Pages/Budget.razor*`, `Pages/Home.razor*`, `Shared/Richiudibile.razor*`, `Shared/Cifra.razor*`, `Shared/PannelloSpesa.razor`, `Layout/*`, `Services/*` salvo `CalcoliRegistro.cs`, `supabase/`, `Pages/SpeseTabella.razor`.

## Budget di complessità

Nessun tipo nuovo, nessun componente nuovo; un metodo pubblico nuovo (`Iniziale`), un metodo privato di render (`Riga`), al più un helper di una riga (`ContieneNuova`).

verifica: `mcp__synapse__diagnostics` sui file toccati, poi `mcp__synapse__build`/`test` con `root=G:\Sviluppo\Eton\.unita\16-registro-schede`; `dotnet build|test` in shell lo nega `hooks/build-via-synapse.ps1`, e solo se il tool synapse fallisce si rilancia con `SYNAPSE_DOWN=1` davanti (PowerShell: `$env:SYNAPSE_DOWN=1;`), detto nel resoconto.

Formato del ritorno: `FATTO / DEVIAZIONI / VERIFICA / NOTE`, oppure `BLOCKED: <domanda>`.
