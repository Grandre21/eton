# Brief implementer 2 — «Budget e fondi» a schede richiudibili, scheda «Fondi» in Home

Worktree: G:\Sviluppo\Eton\.unita\15-budget-e-fondi (path relativi a questa radice).
PROGETTO: nessun CLAUDE.md di progetto; convenzioni: commenti e testi in italiano; CSS isolato per componente
(`X.razor.css`), variabili globali in `wwwroot/css/app.css` `:root`; cifre con `Denaro.Testo` (`Services/Denaro.cs:123`),
classe globale `.solo-lettori` (`wwwroot/css/app.css:2799`) per il testo solo per i lettori di schermo.
SPECIFICA-UI: guida approvata il 2026-12-17 | `docs/direzione-visiva-area-spese.md` (prevale) e `docs/direzione-visiva.md`;
valori copiati qui sotto dalla pagina di riferimento `docs/direzione-visiva.html` (regole CSS alle righe 827-960 di
quel file, markup JS `PAGINE.budget` e `fondiHome`). Uno scostamento da questi valori è un errore.
WCAG: 2.1 AA

**NON compilare e NON lanciare test**: compila la sessione a fine giro (altre build in parallelo corrompono `obj/`).
Usa solo `mcp__synapse__diagnostics` sui file che tocchi, a fine lavoro.

## Già pronto (brief 1, non toccarlo)
- `StatoFondo` (`Services/CalcoliFondo.cs`): `Dal`, `Al`, `Riporto`, `Ricaricato`, `Speso`, `SpeseDelPeriodo`,
  `Disponibile`, `Rimasto`, `Quota` (0-100), **`SottoSoglia`** (rimasto sotto il 20% di riporto + ricaricato).
- `ExpenseRepository.StatiDeiFondiAsync(Guid spazioId, DateTime oggi)` →
  `IReadOnlyList<(RecurringExpense Fondo, StatoFondo? Stato)>` (Stato null = prima ricarica non ancora arrivata).
- `CalcoliBudget.UltimeSpese(IEnumerable<Expense> righe, string categoria, int quante = 3)`.
- `CalcoliBudget.IndirizzoSpeseDellaCategoria(int anno, int mese, string categoria)` (link alla tabella filtrata).
- `SegnaSpesa.Apri(ElementReference? invocante, string? categoria = null, Guid? fondo = null)`: con `fondo` il pannello
  si apre con «Pagata da» già sul fondo.
- `CalcoliRicorrenti.Prossima(RecurringExpense r, DateTime oggi)` → `DateTime?`; `CalcoliRicorrenti.Cadenza(int ogniMesi, int giorno, DateTime inizio)` → «ogni mese, il 5»;
  `Testi.DataSola(DateTime)` → «05/10/2026»; `CalcoliSpese.NomeMese(int)`.

## File da creare / toccare (solo questi)
1. `wwwroot/css/app.css` — SOLO aggiunte: in fondo al primo blocco `:root` (quello con `--curva-moto` a riga ~262),
   le variabili della guida area spese §1, con un commento «area spese, guida del 2026-12-17»:
   `--curva-colore: cubic-bezier(.25,.46,.45,.94); --durata-rapida: 150ms; --durata-richiudi: 200ms; --alt-pillola: 32px;
   --riga-spesa: 56px; --chip-fondo: rgba(255,255,255,.06); --chip-bordo: rgba(255,255,255,.2);
   --chip-bordo-aperto: rgba(255,255,255,.36); --chip-spessore: .8px;
   --ombra-flottante: inset 0 0 0 1px rgba(255,255,255,.08), 0 12px 32px #000; --dettaglio-largo: 424px;
   --decimali: .73em; --hover-riga: rgba(255,255,255,.03);` e subito dopo quel blocco
   `@media (min-width: 900px) { :root { --riga-spesa: 44px; } }`. Prima controlla con Grep che nessuno di questi nomi
   esista già; se uno esiste, non ridefinirlo e dillo in DEVIAZIONI. Nient'altro in app.css.

2. **Nuovo** `Shared/Richiudibile.razor` + `Shared/Richiudibile.razor.css` — il blocco richiudibile condiviso (lo
   riuserà l'unità del registro: nome, parametri e classi sono un contratto, non cambiarli).
   - Parametri: `[Parameter, EditorRequired] RenderFragment Testa`, `[Parameter] RenderFragment? ChildContent`,
     `[Parameter] FormaRichiudibile Forma` (default `Scheda`), `[Parameter] bool ApertaAllInizio`,
     `[Parameter] int Livello = 3` (livello del titolo, 2 o 3), `[Parameter] string? Classe`.
     `public enum FormaRichiudibile { Sezione, Scheda }` nello stesso file (in `@code`, o in un blocco `@code` fuori
     dalla classe non si può: dichiaralo in un file `Shared/FormaRichiudibile.cs`, namespace `Eton.Shared`).
   - Stato interno `aperta`, inizializzato da `ApertaAllInizio` in `OnInitialized` (poi è della persona: un nuovo valore
     del parametro non lo sovrascrive). Id del corpo unico per istanza: `"rc-" + Guid.NewGuid().ToString("N")`.
   - Markup (copia della funzione `richiudibile` della guida, `docs/direzione-visiva.html` riga ~1438):
     ```
     <section class="rich @(Forma == Sezione ? "rich-sezione" : "rich-scheda") @(aperta ? "aperta" : null) @Classe">
       <h2|h3 class="rich-h">   (scelto da Livello con @if: h2 se 2, altrimenti h3)
         <button type="button" class="testa-rich" aria-expanded="@(aperta ? "true" : "false")" aria-controls="@idCorpo" @onclick="Inverti">
           <svg class="freccia" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true" focusable="false"><path d="M9 6l6 6-6 6"/></svg>
           @Testa
         </button>
       </h2|h3>
       <div class="richiudi" id="@idCorpo"><div inert="@(!aperta)"><div class="rich-corpo">@ChildContent</div></div></div>
     </section>
     ```
     Il corpo chiuso è inerte (`inert` booleano: Blazor lo omette quando è false). Dentro il `<button>` solo elementi
     di frase (`span`, `b`, `small`): lo scrivi in un commento in testa, perché `Testa` lo deve rispettare.
   - Contratto delle classi di `Testa` (le stila questo componente con `::deep`): `.t` (contenitore del titolo) con
     dentro `b` (titolo) e `small` (riga sotto); `.tot` (totale a destra).
   - CSS (valori della guida, `docs/direzione-visiva.html` righe ~827-853):
     - `.rich { min-width: 0; }`
     - `.rich-scheda { background: var(--sfondo-alt); border: 1px solid var(--bordo); border-radius: var(--raggio); }` (nessuna ombra)
     - `.rich-h { margin: 0; font: inherit; border-radius: inherit; }`
     - `.testa-rich { display: grid; grid-template-columns: 20px minmax(0,1fr) auto; align-items: center; gap: var(--s1) var(--s3); width: 100%; min-height: 56px; padding: var(--s2) var(--s4); border: 0; border-radius: inherit; background: transparent; color: var(--testo); text-align: left; font: inherit; cursor: pointer; transition: background-color var(--durata-rapida) var(--curva-colore); }`
       e `@media (min-width: 900px) { .testa-rich { min-height: 48px; } }`; `.testa-rich:hover { background: var(--hover-riga); }`
     - `.freccia { width: 18px; height: 18px; color: var(--testo-tenue); transition: transform var(--durata-rapida) var(--curva-colore); }` e `.aperta > .rich-h > .testa-rich > .freccia { transform: rotate(90deg); }`
     - `.testa-rich ::deep .t { display: grid; gap: 2px; min-width: 0; }`, `.testa-rich ::deep .t b { font-weight: 500; font-size: var(--t-md); overflow-wrap: anywhere; }`,
       `.testa-rich ::deep .t small { font-size: var(--t-xs); line-height: 1.4; color: var(--testo-fioco); }`,
       `.testa-rich ::deep .tot { font: 400 var(--t-md)/1.2 var(--f-num); font-variant-numeric: tabular-nums; white-space: nowrap; text-align: right; color: var(--testo); }`
     - `.richiudi { display: grid; grid-template-rows: 0fr; transition: grid-template-rows var(--durata-richiudi) var(--curva-moto); }`, `.aperta > .richiudi { grid-template-rows: 1fr; }`, `.richiudi > div { min-height: 0; overflow: hidden; }`
     - `.rich-corpo { padding: 0 var(--s2) var(--s2); }`
     - Sezione: `.rich-sezione { background: var(--sch-sfondo); }`, `.rich-sezione + .rich-sezione { margin-top: var(--s5); }` (24px),
       `.rich-sezione > .rich-h > .testa-rich { padding: var(--s2) 0; border-top: 1px solid var(--bordo-forte); border-radius: 0; }`,
       `.rich-sezione > .rich-h .testa-rich ::deep .t b { font: var(--p-titolo) var(--t-lg)/1.2 var(--f-titolo); letter-spacing: var(--sp-titolo); }`,
       `.rich-sezione > .richiudi .rich-corpo { padding: var(--s2) 0; }`
     - Nessuna regola `prefers-reduced-motion` (scelta del progetto, `wwwroot/css/app.css:413`).

3. **Nuovo** `Shared/Cifra.razor` + `Shared/Cifra.razor.css` — un importo con i decimali ridotti (guida area spese §1
   `--decimali`, §4 «Decimali»). Parametro `[Parameter] decimal Valore`. Rende, in una riga sola senza spazi bianchi
   fra i pezzi: `−` (U+2212, vero segno meno) se `Valore < 0`, poi la parte intera di `Denaro.Testo(Math.Abs(Valore))`
   fino all'ultima virgola, poi `<span class="dec">,NN</span>`. Niente «€» (lo mette chi la usa). CSS:
   `.dec { font-size: max(12px, var(--decimali)); }`.

4. `Pages/Budget.razor` e **nuovo** `Pages/Budget.razor.css` — la pagina diventa «Budget e fondi».
   Stato attuale: `Pages/Budget.razor:1-185` (leggilo per intero). Cosa cambia:
   - `<PageTitle>Budget e fondi — Eton</PageTitle>`, `TestataPagina Titolo="Budget e fondi"`; nell'`Aiuto` aggiungi in
     fondo: `<p>Un fondo è una ricorrente che si ricarica da sola, come Satispay: le spese pagate dal fondo lo scalano e non contano di nuovo nel mese né nei budget. Quello che resta passa al periodo dopo.</p>`
   - I rami iniziali (`!caricato`, errore senza spazio, nessuno spazio) restano. Nel ramo con lo spazio restano
     l'errore, il sottotitolo e la frase `spiega`; il ramo `datiNonLetti` resta com'è (prima delle sezioni).
   - Il mese: la riga col nome del mese e i due pulsanti ‹ › (oggi righe 56-62) resta identica, ma fuori da ogni
     sezione, in un `<div class="mese-bf">` prima delle sezioni (stessi pulsanti, stessi `aria-label`).
   - **Sezione «Budget del mese»**: `<Richiudibile Forma="FormaRichiudibile.Sezione" ApertaAllInizio="true" Livello="2">`.
     Testa: `<span class="t"><b>Budget del mese</b><small>@N budget · speso <Cifra X/> di <Cifra Y/> €</small></span>`
     (senza budget nel mese: solo «nessun budget in <mese>») e, se ci sono budget,
     `<span class="tot"><span class="solo-lettori">Rimasti: </span><span class="rimasto @ClasseRimasto(Y - X)"><Cifra Valore="Y - X"/></span> €</span>`
     dove X = somma di `Speso`, Y = somma di `Budget.Amount` degli stati del mese.
     Corpo: `rileggoMese` → `<Scheletro Righe="2" />`; `senzaBudget` → il blocco `vuoto` di oggi (righe 69-74);
     `stati.Count == 0` → `<p class="testo-tenue">Nessun budget in questo mese.</p>`; altrimenti
     `<div class="griglia-bf">` con una **scheda per budget**: `<Richiudibile Forma="FormaRichiudibile.Scheda" Livello="3">` (chiusa).
       - Testa (solo span): `<span class="bf-testa">`
         `<span class="bf-nome"><span>@categoria</span><small>@(descrizione + " · ")@CalcoliBudget.TestoPeriodo(...)</small></span>`
         `<span class="bf-rimasto"><span class="rimasto @Classe"><Cifra Valore="s.Residuo"/></span> <small>€ @(s.Residuo < 0 ? "oltre" : "rimasti")</small></span>`
         `<span class="bf-di">speso <span class="num"><Cifra Valore="s.Speso"/></span> di <span class="num"><Cifra Valore="s.Budget.Amount"/></span> €</span>`
         `<span class="barra"><span class="riempimento @(s.Residuo < 0 ? "oltre" : null)" style="width: @(s.Quota)%"></span></span>`
         `</span>`.
       - Corpo: le ultime spese `CalcoliBudget.UltimeSpese(righe, categoria)` (righe = `periodo.Righe` del mese, da tenere
         in un campo insieme a `periodo.Previste`) come righe-scheda (sotto), oppure
         `<p class="bf-vuoto">Nessuna spesa ancora in @NomeMese.</p>`; poi
         `<div class="bf-azioni"><a class="btn compatto" href="@CalcoliBudget.IndirizzoSpeseDellaCategoria(anno, mese, categoria)">Vedi tutte</a><a class="btn compatto" href="expenses/budgets/@s.Budget.Id">Modifica il budget</a></div>`.
         I link «Registra una spesa» e «Spese del mese» delle righe di oggi spariscono (la guida dà solo questi due).
   - **Sezione «In arrivo»** (i budget futuri, oggi righe 109-126): stessa condizione e stesso elenco `ul.registro` di
     oggi, ma dentro `<Richiudibile Forma="FormaRichiudibile.Sezione" ApertaAllInizio="true" Livello="2">` con Testa
     `<span class="t"><b>In arrivo</b><small>budget che partono nei prossimi mesi</small></span>`. Va dopo «Fondi».
   - **Sezione «Fondi»**, fra «Budget del mese» e «In arrivo», mostrata se `fondi.Count > 0 || fondiNonLetti`:
     `<Richiudibile Forma="FormaRichiudibile.Sezione" ApertaAllInizio="true" Livello="2">`. Testa:
     `<span class="t"><b>Fondi</b><small>@N fondo/fondi · le spese da qui non contano nei budget</small></span>` e, se
     almeno un fondo ha uno stato, `<span class="tot"><span class="solo-lettori">Rimasti: </span><span class="rimasto …"><Cifra Valore="somma dei Rimasto"/></span> €</span>`.
     Corpo: `fondiNonLetti` → `<p class="bf-vuoto">Non sono riuscito a leggere i fondi di questo spazio.</p><button class="btn compatto" @onclick="Riprova" disabled="@rileggoMese">Riprova</button>`;
     altrimenti `<div class="griglia-bf">` e per ogni `(fondo, stato)`:
       - `stato is null` → `<p class="bf-vuoto">«@fondo.Description»: la prima ricarica arriva il @Testi.DataSola(prossima).</p>` (prossima = `CalcoliRicorrenti.Prossima(fondo, DateTime.Today)`; se null ometti la frase finale: «… non ha ricariche in corso.»).
       - altrimenti una **scheda di fondo** `<Richiudibile Forma="FormaRichiudibile.Scheda" Livello="3">` (chiusa):
         Testa: come quella del budget, con nome `@fondo.Description`, `small` = `ricarica <Cifra Valore="fondo.Amount"/> € @CalcoliRicorrenti.Cadenza(fondo.EveryMonths, fondo.DayOfMonth, fondo.StartsOn)` più `· sotto il 20%` se `stato.SottoSoglia`;
         rimasto = `stato.Rimasto` («€ oltre» se negativo, altrimenti «€ rimasti»); «speso X di Y €» con X = `stato.Speso`, Y = `stato.Disponibile`; barra `stato.Quota`, `oltre` se `Rimasto < 0`.
         Corpo, in quest'ordine:
         `<div class="bf-riporto"><span>Riporto dal periodo prima</span><span class="num"><Cifra Valore="stato.Riporto"/> €</span></div>`;
         `<p class="bf-periodo">Periodo dal @DataSola(stato.Dal)@(stato.Al is { } al ? " al " + DataSola(al) : "")</p>`;
         se `stato.SottoSoglia`: `<p class="avvertenza"><svg …icona d'avviso 16px…/><span>Resta meno del 20% del fondo: <b class="num"><Cifra Valore="stato.Rimasto"/> €</b> su <span class="num"><Cifra Valore="stato.Disponibile"/> €</span>.@(prossima ? " La prossima ricarica arriva il " + DataSola(prossima) + "." : "")</span></p>`
         (icona: un triangolo con «!» in SVG inline, `aria-hidden="true"`, stroke currentColor);
         le ultime 3 di `stato.SpeseDelPeriodo` come righe-scheda dal fondo, oppure `<p class="bf-vuoto">Nessuna spesa dal fondo in questo periodo.</p>`;
         `<div class="bf-azioni">` con
         `<button type="button" class="btn compatto primario" @ref="pulsantiFondo[fondo.Id]" @onclick="() => SegnaDalFondo(fondo.Id)">Segna una spesa dal fondo</button>`
         e `<a class="btn compatto" href="expenses/recurring/@fondo.Id">Vedi tutte</a>`. **Niente «Importa da Satispay»**.
         `pulsantiFondo` è un `Dictionary<Guid, ElementReference>`; `SegnaDalFondo(id)` chiama
         `Pannello.Apri(pulsantiFondo.TryGetValue(id, out var r) ? r : null, null, id)`.
   - In fondo: `<p class="spiega legenda-bf">Tocca una scheda per vederne le ultime spese.</p>`.
   - **Righe-scheda** (ultime spese, in budget e fondo): `<ul class="righe-s">` di `<li>` con dentro
     `<a class="riga-s" href="expenses/@s.Id">` (oppure `<span class="riga-s prevista">` se `previste.Contains(s.Id)`:
     le previste non hanno pagina) con `<span class="voce"><span class="n">@s.Description</span><span class="sotto">@Testi.DataSola(s.SpentOn)@(prevista ? " · prevista" : "")</span></span>`
     e `<span class="importo num"><Cifra Valore="-s.Amount"/> €</span>`; per le righe del fondo la `sotto` aggiunge
     `<span class="segno-fondo">dal fondo</span>` e l'importo ha anche la classe `dal-fondo`. Nessuna icona di
     categoria (il progetto non ha un'icona per categoria): la colonna da 36px non c'è.
   - `@code`: aggiungi i campi `righe` (`IReadOnlyList<Expense>`), `previste` (`IReadOnlySet<Guid>`), `fondi`
     (`IReadOnlyList<(RecurringExpense Fondo, StatoFondo? Stato)>`), `fondiNonLetti`, `pulsantiFondo`.
     In `Leggi`: azzera anche `righe`, `previste`, `fondi`, `fondiNonLetti` in testa; dopo la lettura di oggi salva
     `righe = periodo.Righe; previste = periodo.Previste;`. Poi, **in un try separato** dopo quello di oggi (un fallimento
     dei fondi non deve far sparire i budget), `fondi = await Spese.StatiDeiFondiAsync(attivo.Id, DateTime.Today);`,
     e nel catch `Diagnostica.ErroreGestito($"[Budget] Fondi non letti: {ex.Message}"); fondi = []; fondiNonLetti = true;`.
     Il pannello: `[CascadingParameter] public SegnaSpesa Pannello { get; set; } = default!;` come in
     `Pages/Home.razor:329`; iscrizione `Pannello.Segnata += SuSegnata;` in un override di `OnInitializedAsync` che poi
     chiama `await base.OnInitializedAsync();`, e `public override void Dispose() { Pannello.Segnata -= SuSegnata; base.Dispose(); }`
     (pattern: `Pages/Spese.razor:266-277`). `SuSegnata(EsitoSegna esito) => _ = InvokeAsync(async () => { if (esito.SpazioId != spazioMostrato || rileggoMese) return; rileggoMese = true; try { await Carica(); } finally { rileggoMese = false; } StateHasChanged(); });`
     — così la scheda del fondo si aggiorna dopo «Segna una spesa dal fondo».
     `ClasseRimasto(decimal r) => r < 0 ? "neg" : r == 0 ? "zero" : null`.
   - `Pages/Budget.razor.css` (valori della guida, `docs/direzione-visiva.html` righe ~912-948):
     - `.mese-bf` = la riga del mese: riusa le classi globali `testa-registro` e `navigazione-mese` dentro, e aggiungi solo `.mese-bf { margin: 0 0 var(--s3); }`.
     - `.griglia-bf { display: grid; gap: var(--s3); grid-template-columns: minmax(0,1fr); }` e
       `@media (min-width: 1100px) { .griglia-bf { grid-template-columns: repeat(2, minmax(0,1fr)); align-items: start; } }`
     - Testa delle schede: `.griglia-bf ::deep .testa-rich { grid-template-columns: 20px minmax(0,1fr); align-items: start; padding: var(--s4); }` e `.griglia-bf ::deep .testa-rich > .freccia { margin-top: 3px; }`
     - `.bf-testa { display: grid; gap: var(--s1); min-width: 0; }`
     - `.bf-nome { display: flex; flex-wrap: wrap; justify-content: space-between; align-items: baseline; gap: var(--s1) var(--s3); font-weight: 500; font-size: var(--t-md); overflow-wrap: anywhere; }`, `.bf-nome small { font-weight: 400; font-size: var(--t-xs); color: var(--testo-fioco); }`
     - `.bf-rimasto { font: var(--p-cifra) var(--t-xl)/1.1 var(--f-cifra); font-variant-numeric: tabular-nums; letter-spacing: -.02em; }`, `.bf-rimasto small { font-size: max(12px, .5em); color: var(--testo-tenue); letter-spacing: 0; font-family: var(--prosa); }`
     - `.bf-di { font-size: var(--t-sm); color: var(--testo-tenue); }`, `.num { font-variant-numeric: tabular-nums; }`
     - Barra della guida (§4 «Budget»: 2px, angoli vivi, fondo `#333333`, verde, rossa se oltre), solo in questa pagina:
       `.bf-testa .barra { display: block; height: 2px; margin: var(--s2) 0 0; border-radius: 0; background: var(--bordo-forte); }` e `.riempimento.oltre { background: var(--errore); }`
     - `.bf-riporto { display: flex; justify-content: space-between; gap: var(--s3); min-height: 44px; align-items: center; padding: 0 var(--s2); margin-bottom: var(--s1); border-radius: var(--raggio-s); background: var(--superficie); font-size: var(--t-sm); color: var(--testo-tenue); }`, `.bf-riporto .num { color: var(--testo); }`
     - `.bf-periodo { margin: 0 0 var(--s2); padding: 0 var(--s2); font-size: var(--t-xs); color: var(--testo-fioco); }`
     - `.bf-azioni { display: flex; flex-wrap: wrap; gap: var(--s2); padding: var(--s3) var(--s2) var(--s2); }`
     - `.bf-vuoto { margin: 0; padding: var(--s2); font-size: var(--t-sm); color: var(--testo-tenue); }`
     - Rimasto (guida area spese §2 «Rimasto»): `.rimasto { color: var(--testo); } .rimasto.zero { color: var(--testo-fioco); } .rimasto.neg { color: var(--errore); }`
     - Avvertenza (§2 «Avvertenza del fondo»): `.avvertenza { display: flex; align-items: flex-start; gap: var(--s2); margin: 0 0 var(--s3); padding: 0 var(--s2); font-size: var(--t-sm); color: var(--testo); }`, `.avvertenza svg { flex: none; width: 16px; height: 16px; margin-top: 2px; color: var(--errore); }`, `.avvertenza b { font-weight: 500; }`
     - Righe-scheda (§2 «Riga-scheda di spesa», senza colonna dell'icona): `.righe-s { list-style: none; margin: 0; padding: 0; display: grid; }`, `.righe-s li + li { border-top: 1px solid rgba(255,255,255,.05); }`,
       `.riga-s { display: grid; grid-template-columns: minmax(0,1fr) auto; align-items: center; column-gap: var(--s3); min-height: var(--riga-spesa); padding: 6px var(--s2); border-radius: var(--raggio-s); color: var(--testo); text-decoration: none; transition: background-color var(--durata-rapida) var(--curva-colore); }`,
       `a.riga-s:hover, a.riga-s:focus-visible { background: var(--hover-riga); }`, `.riga-s .voce { display: grid; min-width: 0; }`, `.riga-s .n { overflow: hidden; text-overflow: ellipsis; white-space: nowrap; }`,
       `.riga-s .sotto { display: flex; flex-wrap: wrap; gap: 0 var(--s2); margin-top: 1px; font-size: var(--t-xs); color: var(--testo-fioco); }`,
       `.riga-s .importo { font-family: var(--f-num); font-variant-numeric: tabular-nums; white-space: nowrap; text-align: right; }`, `.riga-s .importo.dal-fondo { color: var(--testo-tenue); }`,
       `.riga-s.prevista { color: var(--testo-tenue); } .riga-s.prevista .n { font-style: italic; }`,
       `.segno-fondo { padding: 0 6px; border: 1px dashed var(--bordo-forte); border-radius: var(--raggio-pieno); color: var(--testo-tenue); }`
     - `.legenda-bf { margin-top: var(--s5); }`

5. `Pages/Home.razor` e `Pages/Home.razor.css` — **solo** la scheda «Fondi» (guida area spese §6: la Home non cambia
   altrimenti). Riferimento: `fondiHome` in `docs/direzione-visiva.html` (riga ~1693) e CSS righe ~952-962.
   - Campo `private IReadOnlyList<(RecurringExpense Fondo, StatoFondo? Stato)>? fondiHome;` (null = non letti o in lettura:
     la scheda non c'è) e `private int generazioneFondi;`.
   - In `CaricaDettagli` (`Pages/Home.razor:389-482`): azzeralo con gli altri campi (riga ~402-406); dopo il try della
     striscia (riga ~458-471) aggiungi un try **separato** con la stessa forma di quello della striscia:
     `var miaFondi = ++generazioneFondi; var letti = await ExpenseRepository.StatiDeiFondiAsync(spazio.Id, DateTime.Today); if (mia != generazione || miaFondi != generazioneFondi) return; fondiHome = letti;`
     e nel catch `if (mia != generazione) return; Diagnostica.ErroreGestito($"[Home] Fondi non disponibili: {ex.Message}");` (la scheda resta nascosta).
   - In `SuSegnata` (riga ~503-522): dopo la rilettura della striscia, se `esito.Creata?.FundId is not null`, rileggi
     anche i fondi col contatore `generazioneFondi` (stessa guardia, catch con `Diagnostica.ErroreGestito`).
   - Markup: subito dopo la striscia delle spese (dopo il blocco `@if (riepilogoSpese is not null) { … }`, riga ~174) e
     prima di `<div class="griglia-due">`:
     ```
     @if (fondiHome?.Where(f => f.Stato is not null).ToList() is { Count: > 0 } conStato)
     {
         <section class="fondi-home-blocco">
             <div class="testa-registro"><span>Fondi</span><a href="expenses/budgets">Budget e fondi</a></div>
             <ul class="fondi-home">
               per ogni (fondo, stato):
               <li><a class="fondo-voce" href="expenses/recurring/@fondo.Id">
                   <span class="su-riga"><span class="nome">@fondo.Description</span><span class="val rimasto @(stato.Rimasto < 0 ? "neg" : stato.Rimasto == 0 ? "zero" : null)"><Cifra Valore="stato.Rimasto"/> €</span></span>
                   <span class="barra"><span class="riempimento @(stato.Rimasto < 0 ? "oltre" : null)" style="width: @(stato.Quota)%"></span></span>
                   <span class="di">rimasti di <Cifra Valore="stato.Disponibile"/> € · speso @(stato.Quota)%</span>
                   @if (stato.SottoSoglia) { <span class="avvertenza"><svg …stessa icona…/><span>Resta meno del 20% del fondo.@(prossima ? " La prossima ricarica arriva il " + DataSola + "." : "")</span></span> }
               </a></li>
             </ul>
         </section>
     }
     ```
   - `Pages/Home.razor.css` (aggiunte): `.fondi-home-blocco { margin: 0 0 var(--s6); }`,
     `.fondi-home { list-style: none; margin: 0; padding: 0; border-top: 1px solid var(--bordo); }`,
     `.fondo-voce { display: block; min-height: 56px; padding: var(--s3) var(--s2); border-bottom: 1px solid var(--bordo); color: var(--testo); text-decoration: none; transition: background-color var(--durata-rapida) var(--curva-colore); }`, `.fondo-voce:hover, .fondo-voce:focus-visible { background: var(--hover-riga); }`,
     `.fondo-voce .su-riga { display: flex; justify-content: space-between; align-items: baseline; gap: var(--s3); }`, `.fondo-voce .nome { font-weight: 500; overflow-wrap: anywhere; min-width: 0; }`,
     `.fondo-voce .val { font: 400 var(--t-md) var(--f-num); font-variant-numeric: tabular-nums; white-space: nowrap; }`,
     `.fondo-voce .barra { display: block; height: 2px; margin: var(--s2) 0; border-radius: 0; background: var(--bordo-forte); }`, `.riempimento.oltre { background: var(--errore); }`,
     `.fondo-voce .di { display: block; font: 400 var(--t-xs)/1.4 var(--f-num); font-variant-numeric: tabular-nums; color: var(--testo-fioco); }`,
     `.rimasto { color: var(--testo); } .rimasto.zero { color: var(--testo-fioco); } .rimasto.neg { color: var(--errore); }`,
     `.avvertenza { display: flex; align-items: flex-start; gap: var(--s2); margin: var(--s2) 0 0; font-size: var(--t-sm); color: var(--testo); }`, `.avvertenza svg { flex: none; width: 16px; height: 16px; margin-top: 2px; color: var(--errore); }`.
     Nient'altro in Home.

## NON toccare
`supabase/`, `Services/` (tutto: lo ha fatto il brief 1), `Shared/SegnaSpesa.cs`, `Shared/PannelloSpesa.razor`,
`Shared/NavigazioneSpese.*`, `Pages/Spese.razor`, `Pages/Ricorrenti*`, `Pages/RicorrenteEdit.razor`, `Pages/SpeseTabella*`,
`Pages/BudgetEdit.razor`, `Eton.Tests/`, `handoff/PIANO.md`, `handoff/CODA.md`. Nessuna dipendenza nuova, nessun JS.

## Budget di complessità
Tipi nuovi: `Richiudibile`, `Cifra` (componenti) e l'enum `FormaRichiudibile`; nient'altro. Nessun helper con un
solo call-site fuori da quelli nominati; nessun componente per la scheda di budget o di fondo (il markup sta nella
pagina); nessun JS.

verifica: `mcp__synapse__diagnostics` sui file toccati (con `root=G:\Sviluppo\Eton\.unita\15-budget-e-fondi`); **niente
build né test** (li lancia la sessione). Rispondi nel formato FATTO / DEVIAZIONI / VERIFICA / NOTE.
