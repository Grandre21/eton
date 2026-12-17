# Brief 3 — classi comuni, sotto-navigazione a pillole, ricorrenti a schede

PROGETTO: nessun CLAUDE.md di progetto. Convenzioni: Blazor WebAssembly .NET 10; commenti e testi in italiano; CSS isolato `*.razor.css` per pagina/componente, classi comuni in `wwwroot/css/app.css`; variabili della guida già in `wwwroot/css/app.css` (`--curva-colore`, `--durata-rapida`, `--alt-pillola`, `--riga-spesa`, `--hover-riga`, `--accento`, `--accento-tenue`, `--superficie-alta`, `--raggio-s`, `--raggio-pieno`, `--bordo-forte`, `--testo-tenue`, `--testo-fioco`, `--errore`, `--secondario`, `--t-xs`, `--t-sm`, `--t-md`, `--f-num`, `--prosa`, `--s1..--s7`). Worktree: `G:\Sviluppo\Eton\.unita\16-registro-schede`; path relativi a lì.

SPECIFICA-UI: guida approvata il 2026-12-17 | `docs/direzione-visiva-area-spese.md` (prevale) e `docs/direzione-visiva.md`; pagina di riferimento `docs/direzione-visiva.html` (regole CSS: righe 781-787 pillole, 827-887 schede/righe/ricorrenti, 929-936 rimasto e avvertenza; markup delle ricorrenti: funzioni `schedaRic` e `PAGINE.ricorrenti`, righe 1932-1960).
WCAG: 2.1 AA

**Non compilare**: un altro implementer lavora in parallelo sullo stesso worktree; la build la fa l'orchestratore a fine giro. Usa solo `mcp__synapse__diagnostics` se ti serve un controllo.

## A. Classi comuni in `wwwroot/css/app.css` (spostamento + aggiunte)

Aggiungi una sezione nuova in fondo ad app.css, intitolata `/* --- area spese: righe-scheda, rimasto, avvertenza (guida area spese 2026-12-17) --- */`, con:

1. **Spostate** da `Pages/Budget.razor.css` (righe da `.rimasto` a `.segno-fondo`, ~74-128, e `.riempimento.oltre` a :46) senza cambiare un valore: `.riempimento.oltre`, `.rimasto`, `.rimasto.zero`, `.rimasto.neg`, `.avvertenza` (SENZA `margin` e `padding`, che restano nelle pagine), `.avvertenza svg`, `.avvertenza b`, `.righe-s`, `.righe-s li + li`, `.riga-s`, `a.riga-s:hover, a.riga-s:focus-visible`, `.riga-s .voce`, `.riga-s .n`, `.riga-s .sotto`, `.riga-s .importo`, `.riga-s .importo.dal-fondo`, `.riga-s.prevista`, `.riga-s.prevista .n`, `.segno-fondo`.
   - In `Pages/Budget.razor.css` togli quelle regole; dell'avvertenza resta solo `.avvertenza { margin: 0 0 var(--s3); padding: 0 var(--s2); }`.
   - In `Pages/Home.razor.css` togli `.riempimento.oltre`, `.rimasto*`, `.avvertenza svg`; dell'avvertenza resta `.avvertenza { margin: var(--s2) 0 0; }`.
   - Le due pagine devono rendersi identiche a prima: il CSS isolato ha specificità più alta del globale, quindi i margini rimasti nelle pagine vincono. Verifica a mano, regola per regola, che ogni proprietà tolta da una pagina ci sia identica in app.css.
2. **Aggiunte** (valori della guida, `docs/direzione-visiva.html` righe 858-875 e area spese §2 «Riga-scheda»):
   - `button.riga-s` azzerato: `width: 100%; border: 0; background: transparent; font: inherit; text-align: left; cursor: pointer;` e l'hover `button.riga-s:hover, button.riga-s:focus-visible { background: var(--hover-riga); }` (aggiungilo al selettore dell'hover esistente).
   - `.riga-s.con-icona { grid-template-columns: 36px minmax(0, 1fr) auto; }`
   - `.ico-cat { display: grid; place-items: center; width: 36px; height: 36px; border-radius: var(--raggio-s); background: var(--superficie-alta); color: var(--testo-tenue); font: 500 var(--t-sm)/1 var(--prosa); }` (contiene l'iniziale della categoria: il progetto non ha icone per categoria).
   - `.riga-s .importo.entrata { color: var(--secondario); }`
   - `.riga-s.scelta, .riga-s.scelta:hover { background: rgba(255, 255, 255, .06); box-shadow: inset 2px 0 0 var(--accento); }`
   - `.stato-pill { display: inline-flex; align-items: center; height: 20px; padding: 0 8px; border: 1px solid var(--bordo-forte); border-radius: var(--raggio-pieno); font: 500 var(--t-xs)/1 var(--prosa); color: var(--testo-tenue); white-space: nowrap; }`
3. **Togli** da app.css le regole `.sotto-nav`, `.sotto-nav a`, `.sotto-nav a.attiva` (righe ~2832-2865, col loro commento): la sotto-navigazione passa al CSS isolato del suo componente (punto C). `.sotto-nav` non è usata altrove (verificalo con Grep prima di togliere).

## B. `Shared/Icona.razor`: icona «avviso»

Aggiungi un `case "avviso":` con il triangolo già usato inline in `Pages/Budget.razor:180`: `<path d="M12 3 2.5 20h19L12 3z" /><path d="M12 10v4M12 17.5v.01" />`. Non toccare Budget.razor né Home.razor (fuori perimetro: il loro SVG inline resta).

## C. `Shared/NavigazioneSpese.razor` e `.razor.css`: pillole

- Voci, in quest'ordine: Registro (`expenses`), Ricorrenti (`expenses/recurring`), Budget e fondi (`expenses/budgets`), Categorie (`expenses/categories`), Vista tabella (`expenses/table`, resta `SoloLargo: true` col suo commento, ora «Vista tabella»). Aggiorna il commento del `<summary>` e quello in testa se nominano «Tabella».
- Markup invariato nella forma (`<nav class="sotto-nav" aria-label="Sezioni delle spese">` con `<a ... aria-current>`); classe `pill-nav` su ogni `<a>` oltre a quelle che già calcola.
- CSS nel `.razor.css` (tieni le tre regole `solo-largo` esistenti), valori della guida righe 782-787: `.sotto-nav { display: flex; flex-wrap: wrap; gap: var(--s2) var(--s1); padding: 6px 0; margin: 0 0 var(--s5); }`; sotto 900px `flex-wrap: nowrap; overflow-x: auto; scrollbar-width: none; margin-left/right: calc(var(--s4) * -1); padding-left/right: var(--s4);`. `.pill-nav { position: relative; flex: none; display: inline-flex; align-items: center; height: var(--alt-pillola); padding: 0 14px; border-radius: var(--raggio-pieno); color: var(--testo-tenue); font: 500 var(--t-sm)/1 var(--prosa); white-space: nowrap; text-decoration: none; transition: background-color var(--durata-rapida) var(--curva-colore), color var(--durata-rapida) var(--curva-colore), box-shadow var(--durata-rapida) var(--curva-colore); }`, `.pill-nav::after { content: ""; position: absolute; inset: -6px -2px; }` (area di tocco 44px), `.pill-nav:hover { color: var(--testo); background: rgba(255,255,255,.05); }`, `.pill-nav[aria-current="page"] { color: var(--testo); background: var(--accento-tenue); box-shadow: inset 0 0 0 1px var(--accento); }`. La regola `.sotto-nav a.solo-largo.attiva { display: flex; }` diventa `display: inline-flex`, e così quella del media 40rem.
- Attenzione: la guida mette un margine alto negativo (`calc(var(--s3) * -1)`); qui NO, margine alto 0, perché la testata dell'app è diversa.

## D. `Pages/Ricorrenti.razor` e `Pages/Ricorrenti.razor.css`: schede in sezioni richiudibili

Riscrivi il ramo «ci sono regole» (oggi `Pages/Ricorrenti.razor:72-120`) e i dati di `@code`. Resta tutto il resto: testata, Aiuto, NavigazioneSpese, scheletro, errori, vuoto, sottotitolo, il paragrafo della quota (`.quota`).

Dati: `@inject ExpenseRepository Spese` in più. In `Leggi`: `gruppi` diventa `IReadOnlyList<SezioneDiRicorrenti> sezioni = SezioniRicorrenti.Raggruppa(regole, oggi)` — contratto dal brief 1, firme esatte:
`public enum SezioneRicorrenti { Fondi, UsciteFisse, Entrate, Rate, Terminate }`, `public sealed record SezioneDiRicorrenti(SezioneRicorrenti Sezione, IReadOnlyList<RecurringExpense> Regole, decimal? TotaleMensile)`, `SezioniRicorrenti.Raggruppa(IReadOnlyList<RecurringExpense> regole, DateTime oggi)` in `Services/SezioniRicorrenti.cs` (lo scrive un altro agente in parallelo: se il file non c'è ancora, usa queste firme). `quota` resta `CalcoliRicorrenti.QuotaDaAccantonare(regole, oggi)`. Poi, in un **try separato** (un errore dei fondi non nasconde le ricorrenti; stesso schema dei try separati di `Pages/Spese.razor:424-434`), `stati = (await Spese.StatiDeiFondiAsync(attivo.Id)).Where(x => x.Stato is not null).ToDictionary(x => x.Fondo.Id, x => x.Stato!)` (`Services/ExpenseRepository.cs:152`); nel catch `Diagnostica.ErroreGestito($"[Ricorrenti] Stato dei fondi non disponibile: {ex.Message}")`. Azzera `stati` in testa a `Leggi` come gli altri campi.

Markup, per ogni sezione: `Shared/Richiudibile.razor` con `Forma="FormaRichiudibile.Sezione" Livello="2" ApertaAllInizio="@(s.Sezione != SezioneRicorrenti.Terminate)"` e `@key="s.Sezione"` (le sezioni restano aperte o chiuse come le lascia la persona dopo una rilettura). Esempio d'uso: `Pages/Budget.razor:66-87`. Testa:
`<span class="t"><b>@Titolo(s.Sezione)</b><small>@Testi.Conteggio(s.Regole.Count, "voce", "voci")</small></span>` e, se `TotaleMensile` non è null, `<span class="tot"><span class="@(entrate ? "verde" : null)">@(entrate ? "+" : "−")<Cifra Valore="..." /></span> <span class="fioco">€ al mese</span></span>` (Cifra: `Shared/Cifra.razor`, mette lei il «−» sui negativi: passale il valore assoluto e scrivi tu il segno). Titoli: Fondi, Uscite fisse, Entrate, Rate, Terminate. `.verde { color: var(--secondario) }` e `.fioco { color: var(--testo-fioco) }` nel `.razor.css` della pagina con `::deep` (la testa è renderizzata dentro Richiudibile).

Corpo: `<ul class="griglia-ric">` con un `<li>` per regola, e dentro un `<a class="scheda-voce @(terminata ? "terminata" : null)" href="expenses/recurring/@r.Id">` (la destinazione di oggi) con:
- `<span class="ico-cat" aria-hidden="true">@Iniziale(r.Category)</span>` (prima lettera maiuscola della categoria, `?` se vuota);
- `<span class="t"><b>@r.Description</b><small>…</small></span>`, dove small contiene in ordine (span separati):
  - fondo (`r.IsFund`): `<span class="pill-fondo">fondo</span>` e, se c'è lo stato, `<span>rimasti <span class="num rimasto @Classe(stato.Rimasto)"><Cifra Valore="stato.Rimasto" />&#160;€</span></span>`, e se `stato.SottoSoglia` `<span class="sotto-soglia"><Icona Nome="avviso" /> sotto il 20%</span>`;
  - piano (`CalcoliRicorrenti.Stato(r, oggi) is { } piano`): `<span class="pill-rata">rata @piano.Pagate/@piano.Rate</span><span>prossima il @Testi.DataSola(prossima)@(piano.Restano == 1 ? ", l'ultima" : "")</span>`;
  - altrimenti, se attiva: `<span>@(entrata ? "prossimo accredito" : "prossimo addebito") il @Testi.DataSola(prossima)</span><span>· @CalcoliRicorrenti.Cadenza(r.EveryMonths, r.DayOfMonth, r.StartsOn)</span>`;
  - terminata (`CalcoliRicorrenti.Prossima(r, oggi) is null`): `<span>terminata</span>`;
- `<span class="imp @(entrata ? "verde" : null)">@(entrata ? "+" : "−")<Cifra Valore="r.Amount" />&#160;€` e dentro, per un piano, `<small>al mese, restano <Cifra Valore="piano.Residuo" />&#160;€</small>`, per un fondo `<small>ricarica</small>`; `</span>`;
- per un piano: `<span class="barra"><span class="riempimento" style="width: @(quota)%"></span></span>` con `quota = (int)Math.Round(piano.Pagate * 100m / piano.Rate)`.
`Classe(decimal)` → `"neg"` se < 0, `"zero"` se == 0, altrimenti null (come `ClasseRimasto` di `Pages/Budget.razor`; qui è una funzione privata della pagina).

CSS della pagina (`Pages/Ricorrenti.razor.css`; tieni `.quota` e `.quota strong`, togli `.gruppo-ricorrenti` e `.totale`), valori della guida righe 877-887:
`.griglia-ric { list-style: none; margin: 0; padding: 0; display: grid; gap: var(--s2); grid-template-columns: minmax(0, 1fr); }`, da 1100px `repeat(2, minmax(0, 1fr))`; `.scheda-voce { display: grid; grid-template-columns: 36px minmax(0, 1fr) auto; align-items: center; gap: var(--s3); min-height: 64px; padding: var(--s3) var(--s4); background: var(--sfondo-alt); border: 1px solid var(--bordo); border-radius: var(--raggio); color: var(--testo); text-decoration: none; transition: background-color var(--durata-rapida) var(--curva-colore), border-color var(--durata-rapida) var(--curva-colore); }`, `.scheda-voce:hover, .scheda-voce:focus-visible { background: var(--superficie); border-color: var(--bordo-forte); }`, `.scheda-voce .t { display: grid; gap: 2px; min-width: 0; }`, `.t b { font-weight: 500; overflow-wrap: anywhere; }`, `.t small { display: flex; flex-wrap: wrap; gap: 2px var(--s2); align-items: center; font-size: var(--t-xs); line-height: 1.4; color: var(--testo-fioco); }`, `.imp { font: 400 var(--t-md)/1.2 var(--f-num); font-variant-numeric: tabular-nums; white-space: nowrap; text-align: right; }`, `.imp.verde { color: var(--secondario); }`, `.imp small { display: block; font: 400 var(--t-xs)/1.4 var(--prosa); color: var(--testo-fioco); }`, `.scheda-voce .barra { grid-column: 2 / -1; height: 2px; margin: var(--s1) 0 0; border-radius: 0; background: var(--bordo-forte); }`, `.pill-fondo { padding: 0 6px; border: 1px dashed var(--bordo-forte); border-radius: var(--raggio-pieno); color: var(--testo-tenue); }`, `.pill-rata { padding: 0 6px; border: 1px solid var(--bordo-forte); border-radius: var(--raggio-pieno); color: var(--testo-tenue); }`, `.sotto-soglia { display: inline-flex; align-items: center; gap: 4px; color: var(--testo); }` e `.sotto-soglia ::deep svg { width: 14px; height: 14px; color: var(--errore); }` (o senza ::deep se l'svg è nel markup della pagina: Icona è un componente, quindi serve `::deep` con un contenitore della pagina), `.scheda-voce.terminata { color: var(--testo-tenue); }`. Le regole che colpiscono markup dentro `Richiudibile` (tutto il corpo, perché ChildContent è renderizzato dal componente figlio) vanno scritte con `::deep` sotto un contenitore della pagina: avvolgi l'elenco delle sezioni in `<div class="sezioni-ric">` e scrivi `.sezioni-ric ::deep .griglia-ric`, ecc. Verifica come fa `Pages/Budget.razor.css:9` (`.griglia-bf ::deep .testa-rich`) e come `Pages/Budget.razor` avvolge.

Aggiorna l'Aiuto solo se una frase non è più vera (le entrate restano «in un gruppo a sé»: ok).

## NON toccare

`Pages/Budget.razor`, `Pages/Home.razor` (markup), `Pages/Spese.razor` e i componenti nuovi del registro (li scrive un altro agente in parallelo), `Shared/Richiudibile.razor*`, `Shared/Cifra.razor*`, `Services/*` (salvo leggere), `supabase/`, `Pages/SpeseTabella.razor`.

## Budget di complessità

Nessun componente nuovo in questo brief; nessun tipo nuovo; funzioni private di pagina al più due (`Titolo`, `Classe`, `Iniziale` contano: tre ammesse).

verifica: `mcp__synapse__diagnostics` sui file toccati; NON lanciare `mcp__synapse__build`/`test` (lo fa l'orchestratore: un altro implementer scrive in parallelo). `dotnet build|test` in shell lo nega `hooks/build-via-synapse.ps1`.

Formato del ritorno: `FATTO / DEVIAZIONI / VERIFICA / NOTE`, oppure `BLOCKED: <domanda>`.
