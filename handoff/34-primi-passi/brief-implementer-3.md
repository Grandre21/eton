# Brief 3 — «Primi passi»: l'invito e le tre pagine

PROGETTO: nessuno (il repository non ha un CLAUDE.md di progetto)
RADICE: G:\Sviluppo\Eton\.unita\34-primi-passi
FILE DA CREARE: `Shared/InvitoPrimiPassi.razor`, `Shared/InvitoPrimiPassi.razor.css`. FILE DA MODIFICARE: `Pages/Home.razor`, `Pages/Spese.razor`, `Pages/Budget.razor`.
Un altro implementer crea insieme a te `Services/PrimiPassi.cs` e `Shared/PannelloPrimiPassi.razor(.css)`: non toccarli, usa solo le firme qui sotto.
NON TOCCARE: `Eton.Tests/`, i repository, `Services/Calcoli*.cs`, `wwwroot/css/app.css`, `Shared/Tutorial.razor`. Nessuna build, nessun test, nessun commit: li fa la sessione.

SPECIFICA-UI: guida approvata il 2026-12-06 | docs/direzione-visiva.md (e 2026-12-17 | docs/direzione-visiva-area-spese.md). Riquadro discreto coi token di app.css: fondo
`var(--superficie)`, bordo 1px `var(--bordo)`, raggio dal token che usano le altre schede, spazi `--s3`/`--s4`; testo `--testo` e `.spiega`; pulsanti `.btn`. Bersagli
almeno 44px, nessun testo sotto 12px, nessun colore nuovo, nessuna animazione, nessun blocco `prefers-reduced-motion`.
WCAG: 2.1 AA

FIRME:
- `PrimiPassi.SiOffre(IReadOnlyList<Card>? carte, IReadOnlyList<RecurringExpense>? regole, IReadOnlyList<string>? categorieUsate)` → bool (`Services/PrimiPassi.cs`; null = lettura mancata → false)
- `<PannelloPrimiPassi Aperto SpazioId NomeSpazio Invocante OnChiudi OnSalvato />` (bool, Guid, string, ElementReference?, EventCallback, EventCallback)
- `CarteRepository.ElencaAsync(Guid)`, `RecurringExpenseRepository.ElencaAsync(Guid)`, `ExpenseRepository.CategorieUsateAsync(Guid)`

## 1. `Shared/InvitoPrimiPassi.razor`
Parametri: `SpazioId` (Guid), `NomeSpazio` (string), `Vuoto` (bool: la pagina non ha niente da mostrare), `OnSalvato` (EventCallback). Le pagine lo mettono con `@key` sullo
spazio: `SpazioId` non cambia nella vita del componente.
- La prima volta che `Vuoto` è vero (in `OnParametersSetAsync`, una volta sola) legge il ricordo `eton.primi-passi` in `localStorage` (come `Shared/Tutorial.razor:71`: se è
  illeggibile non si offre, con `Diagnostica.ErroreGestito`) e, solo se non c'è, le tre letture; `offre = PrimiPassi.SiOffre(…)`. Un errore di lettura → non si offre, e va in
  `Diagnostica`. Uno spazio già in uso non paga niente: con `Vuoto` falso non si legge nulla.
- Se `Vuoto && offre`: un riquadro con «È la prima volta qui? In quattro passi imposti il minimo e parti da oggi: il passato non serve.», il pulsante `btn primario`
  «Comincia» (`@ref`, apre il pannello) e «Non mostrarmelo più» (`btn compatto`). Quest'ultimo scrive `localStorage.setItem` con valore `"nascosto"` (errore gestito come
  `Shared/Tutorial.razor:113`) e al posto del riquadro lascia, `role="status"`, «Va bene. Se ci ripensi, «Primi passi» è in fondo a «Carte e budget».»
- `<PannelloPrimiPassi>` sta **fuori** da quella condizione, sempre nel DOM: dopo la prima conferma lo spazio non è più vuoto e il riquadro sparisce, ma la procedura deve
  restare aperta. Si apre solo col pulsante, mai da sola.
- `OnSalvato` del pannello: prima avvisa la pagina (`await OnSalvato.InvokeAsync()`), poi ricalcola `offre` con le tre letture (un salvataggio fallito può non aver creato niente).

## 2. `Pages/Home.razor`
Subito dopo la chiusura del blocco `@if (riepilogoSpese is not null) { <a class="striscia-spese"…> }` (righe 125-182), **fuori** dall'`@if` e dal link:
`<InvitoPrimiPassi @key="Spazi.Attivo.Id" … Vuoto="@(riepilogoSpese is { Totale: 0m, Entrate: 0m })" OnSalvato="RileggiSpese" />`.
In `SuSegnata` (riga 586) la rilettura del totale e quella dei fondi si estraggono in un metodo che serve a entrambi: `RileggiSpese()` senza parametri per
l'invito rilegge totale, fondi e promemoria e chiama `StateHasChanged`; `SuSegnata` conserva la sua guardia sullo spazio dell'esito e la condizione
`esito.Creata?.FundId is not null` per i fondi. I contatori di generazione e i loro commenti restano validi: stessa logica, un posto solo.

## 3. `Pages/Spese.razor`
Subito dopo la catena `@if (rileggendo) … else …` che contiene il `.vuoto` «Ancora nessuna spesa qui.» (righe 177-189 e il suo `else` finale), **fuori** dalla catena:
`<InvitoPrimiPassi @key=…  Vuoto="@(!rileggendo && speseDelMese.Count == 0 && inArrivo.Count == 0)" OnSalvato="…" />`. Se la catena finisce molto più in basso e con lo stato
vuoto non c'è niente in mezzo, va bene lì. `OnSalvato`: come `SuSegnata` (riga 435) per il saldo della principale — `datiCartePer = null; generazioneSaldo++;` — e `await RileggiERidisegna()`.

## 4. `Pages/Budget.razor`
Dopo il `<p class="spiega legenda-bf">` (riga 286) un pulsante discreto `btn compatto` «Primi passi», disattivato con `rileggendo` come gli altri; `<PannelloPrimiPassi @key="Spazi.Attivo.Id" …>`
insieme agli altri pannelli (righe 288-307), con un campo `pannelloPrimiPassiAperto` trattato **come `pannelloAllineaTuttoAperto` in tutti i punti** (dichiarazione, azzeramento
al cambio di spazio alla riga 416, Apri e Chiudi), `OnSalvato="SuSalvato"`. Qui resta sempre, anche dopo «Non mostrarmelo più». Se `Pages/Budget.razor.css` serve per il margine, due righe al massimo.

BUDGET DI COMPLESSITÀ: nessun tipo nuovo; circa 110 righe per l'invito, 25 di CSS, 25 in Home, 12 in Spese, 12 in Budget. Commenti brevi in italiano con gli accenti giusti.
