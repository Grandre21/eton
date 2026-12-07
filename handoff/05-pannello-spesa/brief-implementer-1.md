# Brief implementer 1 — pannello «Segna una spesa»

PROGETTO: nessun CLAUDE.md di progetto. Convenzioni da rispecchiare: commenti in italiano che spiegano il PERCHÉ (come in `Pages/Spese.razor`), testi dell'interfaccia in italiano semplice, stili globali in `wwwroot/css/app.css` con le variabili di `:root` (non toccare `:root`).
SPECIFICA-UI: guida approvata il 2026-12-06 | `docs/direzione-visiva.md` §4 «Pannello «Segna una spesa»», «Tasto «+»», «Pulsanti», «Campi», §6 «Movimento». Valori copiati qui sotto.
WCAG: 2.1 AA — il pannello è un dialogo modale: si chiude con Esc, il resto della pagina è inerte mentre è aperto, il fuoco entra nel primo campo all'apertura e torna al tasto che l'ha aperto alla chiusura.

## Obiettivo
Oggi il modulo per segnare una spesa sta in linea in cima a `Pages/Spese.razor` (righe 61-164 di markup, `Segna()` alle 414-502). Diventa un pannello sopra la pagina, unico, ospitato da `Layout/MainLayout.razor`, che si apre:
- sotto 900px dal tasto fisso «+ Segna spesa» (in `MainLayout`, solo sulle rotte `""` e `expenses`);
- da 900px dal pulsante «+ Segna spesa» nella testata di Home e di Spese (slot `Azione` di `Shared/TestataPagina.razor`).
Al salvataggio: pulsante in attesa («Salvo…» + rotella), campi disabilitati, secondo clic senza effetto, poi il pannello si chiude e compare l'avviso a scomparsa «Segnata: …». «A rate» e «Ricorrente» stanno in una riga chiusa «Si ripete o è a rate?».

## File (tutti e soli questi)
1. NUOVO `Shared/SegnaSpesa.cs`
2. NUOVO `Shared/PannelloSpesa.razor`
3. `Layout/MainLayout.razor`
4. `Pages/Spese.razor`
5. `Pages/Home.razor`
6. `wwwroot/css/app.css` — solo una sezione nuova in fondo al file, nessuna regola esistente modificata, `:root` intatto.
7. NUOVO `Eton.Tests/SegnaSpesaTests.cs`

NON TOCCARE: `Pages/SpesaEdit.razor` (la modifica di una spesa esistente resta la sua pagina, invariata), `Pages/Budget.razor`, `Pages/RicorrenteEdit.razor`, `Services/**`, `Program.cs`, `Shared/Icona.razor`, `Shared/TestataPagina.razor`, ogni altro file.

## TEST NUOVO: Eton.Tests/SegnaSpesaTests.cs
Ordine obbligatorio: scrivi PRIMA il file di test, lancialo con `mcp__synapse__test root=G:\Sviluppo\Eton\.unita\05-pannello-spesa filter=FullyQualifiedName~SegnaSpesaTests` sul codice di prima (non compila: `SegnaSpesa` non esiste) e ricopia nel tuo VERIFICA la riga `test rosso  SegnaSpesaTests: <prima riga d'errore del compilatore, ricopiata dall'uscita>`. Solo dopo scrivi il codice di produzione. Casi (xUnit, stile di `Eton.Tests/DopoSegnaTests.cs`):
- `Apri` porta `Aperto` a true e solleva `Cambiato` una volta; un secondo `Apri` a pannello aperto non solleva nulla e non cambia `Categoria`.
- `Chiudi` porta `Aperto` a false e solleva `Cambiato`; `Chiudi` a pannello chiuso non solleva nulla.
- `Annuncia` consegna l'esito a chi è iscritto a `Segnata`.
- `DatiRicorrente(12.5m, "Affitto", "Casa", 1, new DateTime(2026,12,5), TipoMovimento.Spesa)` → `OgniMesi 1`, `Giorno 5`, `Inizio 2026-12-05`, `Rate null`, `Kind` = spesa.
- `EsitoSegna` dei tre casi: `Singola` → Titolo "Segnata", Dettaglio "Pane · 3,50 €" (con `Denaro.Testo` e lo spazio non separabile `\u00a0` prima di €, come nel resto dell'app), `Regola` false; `Piano(spazio, 100m, 3)` → Titolo "Piano a rate creato", Dettaglio "3 rate da 33,33 €", `Regola` true; `Ricorrente(...)` → Titolo "Ricorrente creata", Dettaglio "Affitto, ogni mese, il 5" (la cadenza viene da `CalcoliRicorrenti.Cadenza`, `Services/CalcoliRicorrenti.cs:115`: verifica tu la forma esatta che restituisce e usala nell'asserzione).

## 1. `Shared/SegnaSpesa.cs` (namespace `Eton.Shared`)
Al più tre tipi nuovi in tutto il brief, tutti qui: `SegnaSpesa`, `EsitoSegna`, `FormaSpesa`.
```csharp
/// Il ponte fra chi apre il pannello (tasto «+» del layout, testata di Home e Spese) e il pannello stesso,
/// che vive una volta sola in MainLayout e passa alle pagine come CascadingValue.
public sealed class SegnaSpesa
{
    public bool Aperto { get; private set; }
    public string? Categoria { get; private set; }          // preselezione arrivando da un budget
    public ElementReference? Invocante { get; private set; } // dove torna il fuoco alla chiusura
    public event Action? Cambiato;                           // MainLayout (inert, tasto) e PannelloSpesa
    public event Action<EsitoSegna>? Segnata;                // Home e Spese, per rileggere

    public void Apri(ElementReference? invocante, string? categoria = null) { if (Aperto) return; Invocante = invocante; Categoria = categoria; Aperto = true; Cambiato?.Invoke(); }
    public void Chiudi() { if (!Aperto) return; Aperto = false; Cambiato?.Invoke(); }
    public void Annuncia(EsitoSegna esito) => Segnata?.Invoke(esito);

    public static DatiRegola DatiRicorrente(decimal importo, string descrizione, string categoria, int ogniMesi, DateTime dal, string tipo)
        => new(importo, descrizione, categoria, ogniMesi, dal.Day, dal, Kind: tipo);
}

public enum FormaSpesa { UnaVolta, Ricorrente, ARate }

/// Regola = è nata una regola fra le ricorrenti (piano o ricorrente), non una spesa: Creata è null.
public sealed record EsitoSegna(Guid SpazioId, Expense? Creata, string Tipo, bool Regola, string Titolo, string Dettaglio)
{
    public static EsitoSegna Singola(Guid spazioId, Expense creata) => ...   // "Segnata", $"{Description} · {Denaro.Testo(Amount)}\u00a0€"
    public static EsitoSegna Piano(Guid spazioId, decimal totale, int rate) => ... // Tipo spesa, "Piano a rate creato", $"{rate} rate da {Denaro.Testo(CalcoliRicorrenti.ImportoRata(totale, rate))}\u00a0€"
    public static EsitoSegna Ricorrente(Guid spazioId, string tipo, DatiRegola dati) => ... // "Ricorrente creata", $"{dati.Descrizione.Trim()}, {CalcoliRicorrenti.Cadenza(dati.OgniMesi, dati.Giorno, dati.Inizio)}"
}
```
`DatiRegola` è in `Services/RecurringExpenseRepository.cs:10`. Il giorno 31 vale «ultimo giorno del mese» come in `Pages/RicorrenteEdit.razor:192`, quindi `dal.Day` va bene così.

## 2. `Shared/PannelloSpesa.razor`
Parametro: `[Parameter, EditorRequired] public SegnaSpesa Stato { get; set; }`. `@implements IDisposable`. Inject: `ExpenseRepository Repository`, `RecurringExpenseRepository Ricorrenti`, `SpaceStateService Spazi`, `AuthStateService AuthState`, `NavigationManager Navigation`.

Il pannello è SEMPRE nel DOM (serve all'animazione d'uscita), chiuso con la classe e `inert`. Markup (ordine):
```razor
<div class="velo-pannello @(Stato.Aperto ? "aperto" : null)" @onclick="ChiudiSeLibero"></div>
<aside class="pannello-spesa @(Stato.Aperto ? "aperto" : null)" role="dialog" aria-modal="true"
       aria-labelledby="pannello-spesa-titolo" inert="@(!Stato.Aperto)" @onkeydown="Tasto">
    <div class="maniglia" aria-hidden="true"></div>
    <div class="pannello-testa">
        <div>
            <p class="pannello-etichetta">@(Spazi.Attivo is { } s ? $"In {s.Name}" : "Nuova voce")</p>
            <h2 id="pannello-spesa-titolo">@(nuovoTipo == TipoMovimento.Entrata ? "Segna un'entrata" : "Segna una spesa")</h2>
        </div>
        <button type="button" class="btn compatto" @onclick="ChiudiSeLibero" disabled="@occupato">Chiudi</button>
    </div>
    <fieldset class="pannello-corpo" disabled="@occupato"> ...campi... </fieldset>
    <div class="pannello-piede">
        @if (errore is not null) { <div class="errore" role="alert">@errore</div> }
        <button type="button" class="btn primario pieno @(occupato ? "occupato" : null)" aria-busy="@(occupato ? "true" : null)"
                @onclick="Salva" disabled="@(occupato || !ModuloValido)">
            <span class="ruota" aria-hidden="true"></span>@(occupato ? "Salvo…" : "Salva")
        </button>
    </div>
</aside>
<div class="avviso-scomparsa @(avvisoSu ? "su" : null)" role="status" aria-live="polite">
    @if (avvisoTitolo is not null) { <b>@avvisoTitolo</b><text>: @avvisoDettaglio</text> }
</div>
```
`<b>` in verde: `--secondario` (verde = constatare).

Campi dentro `.pannello-corpo`, nell'ordine del prototipo, riusando markup e classi di `Pages/Spese.razor:65-155` (sposta lì da Spese, non riscrivere da zero: commenti compresi, adattando i nomi):
1. «Tipo» — il fieldset di pastiglie Spesa/Entrata (`Spese.razor:67-74`) con `ScegliTipo` (`Spese.razor:336-344`; il ramo `daBudget` diventa: se `categoriaDaBudget` non è null e si torna a Spesa, si riprende quella).
2. Importo: etichetta «Totale» se `forma == ARate`, altrimenti «Importo»; `@ref="campoImporto"`, NIENTE `autofocus` (il fuoco lo mette il codice all'apertura). Messaggio d'errore come `Spese.razor:82-85`.
3. Descrizione: `maxlength` 187 (`CalcoliRicorrenti.DescrizioneMassimaPiano`) solo con `ARate`, altrimenti 200; errore come `Spese.razor:92-95`.
4. Categoria: fieldset di pastiglie (`Spese.razor:148-155`).
5. Data: etichetta «Prima rata» con `ARate`, «Dal» con `Ricorrente`, altrimenti «Quando»; min/max e i due messaggi come `Spese.razor:97-112`; stessa `DataRagionevole` (`Spese.razor:361`).
6. La riga chiusa:
```razor
<details class="si-ripete" open="@(forma != FormaSpesa.UnaVolta)">
    <summary>Si ripete o è a rate?</summary>
    <fieldset class="scelta-forma">
        <legend class="etichetta-campo">Come la segni</legend>
        <label class="scelta"> <input type="radio" name="forma-spesa" checked="@(forma == FormaSpesa.UnaVolta)" @onchange="() => ScegliForma(FormaSpesa.UnaVolta)" />
            <span class="testi"><span class="titolo">Una volta sola</span></span></label>
        <label class="scelta"> ...Ricorrente... <span class="titolo">Ricorrente</span><span class="spiega">Si ripete ogni mese, o con la cadenza che scegli.</span></label>
        @if (nuovoTipo == TipoMovimento.Spesa) { <label class="scelta"> ...A rate... <span class="titolo">A rate</span><span class="spiega">La paghi in più volte: una rata al mese.</span></label> }
    </fieldset>
    @if (forma == FormaSpesa.Ricorrente) { select «Ogni quanto» con le cinque opzioni di `Pages/RicorrenteEdit.razor:165-171` (1,2,3,6,12) legato a `ogniMesi`; sotto, se la data è ragionevole, `<p class="spiega">@CalcoliRicorrenti.Cadenza(ogniMesi, nuovaData!.Value.Day, nuovaData.Value)</p>` }
    @if (forma == FormaSpesa.ARate) { select «Numero di rate» 2..60 e anteprima/errore della rata, spostati da `Spese.razor:122-144` }
    @if (forma != FormaSpesa.UnaVolta && nuovaData is { } d && d.Date < DateTime.Today) { <p class="spiega">La data è già passata: i mesi trascorsi si segnano da soli. Controlla che sia quella giusta.</p> }
</details>
```
Perché `open` legato a `forma != UnaVolta`: Blazor riscrive l'attributo solo quando il valore cambia, quindi l'apertura a mano della persona resta finché non sceglie, e il ritorno a «Una volta sola» dopo un salvataggio richiude la riga. Scrivilo in un commento.

Stato (campi spostati da Spese: `nuovoImporto`, `nuovaDescrizione`, `nuovaCategoria`, `nuovoTipo`, `nuovaData`, `numeroRate = 3`, coi loro commenti `Spese.razor:315-365`), più: `FormaSpesa forma`, `int ogniMesi = 1`, `bool occupato`, `string? errore`, `string? categoriaDaBudget`, `bool eraAperto`, `bool mettiFuocoImporto`, `ElementReference campoImporto`, avviso (`avvisoTitolo`, `avvisoDettaglio`, `bool avvisoSu`, `CancellationTokenSource? avvisoTimer`).

`ModuloValido`: quello di `Spese.razor:363-365` con `aRate` → `forma == FormaSpesa.ARate`.

`ScegliForma(f)`: `forma = f`. `ScegliTipo`: con Entrata, se `forma == ARate` torna `UnaVolta` (Ricorrente resta: un'entrata può ripetersi, come in RicorrenteEdit che salva `Kind: tipo`).

Ciclo di vita:
- `OnInitialized`: `Stato.Cambiato += SuCambiato; Navigation.LocationChanged += SuNavigazione;` e applica subito lo stato (se `Stato.Aperto` è già vero all'avvio, trattalo come un'apertura).
- `SuCambiato` → `InvokeAsync(...)`: se passa da chiuso ad aperto: `errore = null`; se `Stato.Categoria` è una categoria di spesa conosciuta (`CategorieSpesa.Conosciuta(c, TipoMovimento.Spesa)`): `nuovoTipo = Spesa; forma = UnaVolta; nuovaCategoria = c; categoriaDaBudget = c;` altrimenti `categoriaDaBudget = null` (il resto del modulo resta com'era: chiudere per sbaglio non perde quello che si è scritto); `mettiFuocoImporto = true`. Poi `StateHasChanged()`.
- `OnAfterRenderAsync`: se `mettiFuocoImporto && Stato.Aperto` → `mettiFuocoImporto = false; await campoImporto.FocusAsync();`. Se il pannello è appena passato da aperto a chiuso (`eraAperto && !Stato.Aperto`) e `Stato.Invocante is { } r` → `try { await r.FocusAsync(); } catch (JSException) { }` (l'invocante può non esserci più, o essere nascosto a quella larghezza: commentalo). Aggiorna `eraAperto = Stato.Aperto` a fine metodo.
- `Tasto(KeyboardEventArgs e)`: `if (e.Key == "Escape") ChiudiSeLibero();`
- `ChiudiSeLibero()`: `if (!occupato) Stato.Chiudi();`
- `SuNavigazione`: `InvokeAsync(Stato.Chiudi)` — un cambio di pagina (anche il tasto Indietro del browser) chiude il pannello, che altrimenti resterebbe sopra la pagina nuova.
- `Dispose`: disiscrive entrambi, `avvisoTimer?.Cancel()`.

`Salva()` — viene da `Spese.Segna()` (`Spese.razor:414-502`), senza `rileggoMese`, `Carica()`, `Navigation` né `rimettiFuocoImporto`:
```
if (occupato || !ModuloValido) return;   // il secondo clic: commento
occupato = true; errore = null;
try {
   le guardie di Spese.razor:431-435 (aRate → forma == ARate);
   attivo = await Spazi.AssicuraCaricatoAsync(); null → errore "Serve uno spazio attivo per segnare una spesa."; return;
   pagante (Spese.razor:444-448);
   EsitoSegna esito = forma switch:
     ARate      → await Ricorrenti.CreaAsync(attivo.Id, pagante, CalcoliRicorrenti.DatiPiano(importo, numeroRate, nuovaDescrizione, nuovaCategoria, nuovaData!.Value)); EsitoSegna.Piano(attivo.Id, importo, numeroRate)
     Ricorrente → var dati = SegnaSpesa.DatiRicorrente(importo, nuovaDescrizione, nuovaCategoria, ogniMesi, nuovaData!.Value, nuovoTipo); await Ricorrenti.CreaAsync(attivo.Id, pagante, dati); EsitoSegna.Ricorrente(attivo.Id, nuovoTipo, dati)
     UnaVolta   → var creata = await Repository.CreaAsync(attivo.Id, pagante, importo, nuovaDescrizione, nuovaCategoria, nuovaData!.Value, nuovoTipo); EsitoSegna.Singola(attivo.Id, creata)
   // come oggi: importo e descrizione si svuotano, data/categoria/tipo restano; dopo una regola la data torna a oggi (commento di Spese.razor:461, 476-478)
   nuovoImporto = ""; nuovaDescrizione = ""; if (forma != UnaVolta) nuovaData = DateTime.Today; forma = UnaVolta; ogniMesi = 1;
   occupato = false;
   MostraAvviso(esito);
   Stato.Chiudi();
   Stato.Annuncia(esito);
} catch (Exception ex) { stesso Diagnostica e stesso testo di Spese.razor:494-495 }
finally { occupato = false; }
```
In caso d'errore il pannello resta aperto, i campi si riabilitano e ciò che è scritto resta: è la promessa del messaggio.

`MostraAvviso(esito)`: imposta titolo/dettaglio, `avvisoSu = true`, `StateHasChanged()`, cancella il timer precedente, ne crea uno nuovo e dopo `Task.Delay(2800, token)` → `avvisoSu = false` + `StateHasChanged()` via `InvokeAsync` (cattura `TaskCanceledException`). 2800ms: guida §6 «Avviso a scomparsa».

## 3. `Layout/MainLayout.razor`
- Campo `private readonly SegnaSpesa pannello = new();` Inject `SpaceStateService Spazi`. `@implements IDisposable`.
- Dentro `<AuthRedirect>`, avvolgi TUTTO il contenuto attuale (`<Navigazione />` e `.area-contenuto`) in `<CascadingValue Value="pannello" IsFixed="true">`, e dopo `.area-contenuto` (ancora dentro il CascadingValue) aggiungi:
```razor
@if (ConTastoSegna)
{
    <button type="button" class="tasto-segna" @ref="tastoSegna" @onclick="() => pannello.Apri(tastoSegna)"><span aria-hidden="true">+</span> Segna spesa</button>
}
<PannelloSpesa Stato="pannello" />
```
- Inerte mentre il pannello è aperto: `<Navigazione />` va avvolta in `<div inert="@pannello.Aperto">` (un div senza classe: verifica in app.css che `.nav-app` sia `position: fixed` — lo è, `app.css:704-707` — quindi il wrapper non cambia la disposizione), e `.area-contenuto` riceve `inert="@pannello.Aperto"`; anche il tasto `.tasto-segna` riceve `inert="@pannello.Aperto"`.
- `.app-layout` riceve in più la classe `con-tasto-segna` quando `ConTastoSegna` (spazio in fondo perché il tasto non copra l'ultima riga: semplificazione, «Difetti tecnici del prototipo»).
- `private bool ConTastoSegna => Spazi.Attivo is not null && PercorsoSenzaQuery() is "" or "expenses";` — rotte di Home (`Pages/Home.razor:1`) e Spese (`Pages/Spese.razor:1`).
- `OnInitialized`: `pannello.Cambiato += Ridisegna; Spazi.Cambiato += Ridisegna;` con `Ridisegna() => InvokeAsync(StateHasChanged)`; `Dispose` le toglie. Commenta perché `Spazi.Cambiato`: il tasto compare solo quando c'è uno spazio, che si carica dopo il primo disegno.
- Non toccare il resto del layout né i suoi commenti.

## 4. `Pages/Spese.razor`
- Togli la `<section class="modulo-spesa">` (righe 61-164) TRANNE l'avviso del piano: il blocco `@if (avvisoPiano is not null) { <div class="avviso" role="status">… <a href="expenses/recurring">Vai alle ricorrenti</a></div> }` resta, nella stessa posizione (dopo la riga `.spiega` degli spazi condivisi).
- Togli da `@code` tutto ciò che è passato al pannello: `nuovoImporto`, `aRate`, `numeroRate`, `campoImporto`, `rimettiFuocoImporto`, `nuovaDescrizione`, `nuovaCategoria`, `nuovoTipo`, `ScegliTipo`, `nuovaData`, `DataRagionevole`, `ModuloValido`, `OnAfterRenderAsync` attuale, `Segna()`; `occupato` se non resta usato. Restano `avvisoPiano`, `spazioDelPiano`, `ultimaSpesaCreataId`, `daBudget`, `Categoria`, `ultimaCategoria`.
- Testata: `<TestataPagina Titolo="Spese">` riceve `<Azione>` con, solo se `Spazi.Attivo is not null`, `<button type="button" class="btn primario solo-largo" @ref="pulsanteSegna" @onclick="() => Pannello.Apri(pulsanteSegna)"><span aria-hidden="true">+</span> Segna spesa</button>`. Verifica in app.css che `.solo-largo` esista; se no usa la classe nuova `.segna-largo` della sezione CSS qui sotto (nascosta sotto 900px).
- Aiuto della testata: aggiungi una riga `<p>«+ Segna spesa» apre il pannello per segnare una spesa o un'entrata; da «Si ripete o è a rate?» la fai diventare ricorrente o un piano a rate.</p>`.
- `[CascadingParameter] public SegnaSpesa Pannello { get; set; } = default!;`
- `OnInitializedAsync`: prima di `base.OnInitializedAsync()`, `Pannello.Segnata += SuSegnata;`. Override di `Dispose()` (è `virtual` in `Shared/PaginaRegistro.cs`): toglie l'iscrizione e chiama `base.Dispose()`.
- `OnParametersSet` (`Spese.razor:387-398`): resta la rilevazione del cambio di `Categoria`; al posto delle assegnazioni ai campi del modulo, `apriDaBudget = daBudget;`.
- `OnAfterRender`: `if (apriDaBudget && caricato && Spazi.Attivo is not null) { apriDaBudget = false; Pannello.Apri(null, Categoria); }` — l'arrivo da «Registra una spesa» di un budget (`Pages/Budget.razor:100`, `/expenses?categoria=X`) apre il pannello con la categoria scelta: l'indirizzo continua a funzionare.
- Rilettura unica per i quattro percorsi (Riprova, frecce del mese, dopo un salvataggio): un helper
```csharp
private bool rileggiAncora;
private async Task RileggiMese()
{
    if (rileggoMese) { rileggiAncora = true; return; }
    rileggoMese = true;
    try { do { rileggiAncora = false; await Carica(); } while (rileggiAncora); }
    finally { rileggoMese = false; }
}
```
  `Riprova`, `MesePrecedente`, `MeseSuccessivo` lo usano al posto del loro try/finally (le assegnazioni a mese/anno/`ultimaSpesaCreataId` restano prima). Aggiorna i commenti che parlano di `Segna()` (righe 298-306, 409-413, 417-425, 504-533, 605-609) perché descrivano il nuovo percorso: il salvataggio ora avviene nel pannello, e la pagina rilegge solo dopo `Segnata`; il motivo di `rileggiAncora` è che un esito può arrivare mentre una lettura è già in volo, partita prima che la spesa esistesse.
- `SuSegnata(EsitoSegna esito) => _ = InvokeAsync(async () => { ... StateHasChanged(); })`:
  `if (DopoSegna.TornaAiBudget(daBudget, esito.Tipo, esito.Regola)) { Navigation.NavigateTo("expenses/budgets"); return; }` (`Services/DopoSegna.cs`: con una regola si resta qui, per l'avviso);
  `if (esito.Regola) { avvisoPiano = $"{esito.Titolo}: {esito.Dettaglio}."; spazioDelPiano = esito.SpazioId; }`
  `ultimaSpesaCreataId = esito.Creata?.Id;` poi `await RileggiMese();`
- `ScartaCambioSpazio() => rileggoMese` resta.

## 5. `Pages/Home.razor`
- Testata (`Home.razor:52`): `<Azione>` con lo stesso pulsante di Spese (solo se `Spazi.Attivo is not null`, `@ref="pulsanteSegna"`).
- `[CascadingParameter] public SegnaSpesa Pannello`; `OnInitializedAsync`: `Pannello.Segnata += SuSegnata;`; `Dispose`: toglie.
- Estrai la lettura del riepilogo (blocco `try` sulle spese dentro `CaricaDettagli`, `Home.razor:~430-445`) in `private async Task<RiepilogoMese> LeggiRiepilogo(Guid spazioId)` che restituisce `CalcoliSpese.PerMese(...)`; `CaricaDettagli` la usa con le sue guardie di generazione invariate.
- `SuSegnata(EsitoSegna esito) => _ = InvokeAsync(async () => { var spazio = Spazi.Attivo; if (spazio is null || spazio.Id != spazioMostrato || esito.SpazioId != spazio.Id) return; var mia = generazione; try { var r = await LeggiRiepilogo(spazio.Id); if (mia != generazione) return; riepilogoSpese = r; } catch (Exception ex) { Diagnostica.ErroreGestito($"[Home] Totale del mese non riletto: {ex.Message}"); } StateHasChanged(); });` — non incrementa `generazione`: una rilettura completa partita nel frattempo vince (commento).

## 6. `wwwroot/css/app.css` — sezione nuova in fondo, `/* ------------------------------------------- pannello «Segna una spesa» --- */`
Valori della guida (§4, §6) con le variabili esistenti:
- `.velo-pannello`: `position: fixed; inset: 0; z-index: 40; background: rgba(0,0,0,.72); opacity: 0; pointer-events: none; transition: opacity var(--durata-pannello) var(--curva-dissolvenza);` `.aperto` → `opacity: 1; pointer-events: auto;`
- `.pannello-spesa`: `position: fixed; z-index: 41; left: 0; right: 0; bottom: 0; max-height: 92vh; display: flex; flex-direction: column; background: var(--superficie); border-top: 1px solid var(--bordo-forte); border-radius: 16px 16px 0 0; box-shadow: none; padding: var(--s3) var(--s4) 0; transform: translateY(100%); visibility: hidden; transition: transform var(--durata-pannello) var(--curva-moto), visibility 0s linear var(--durata-pannello);` `.aperto` → `transform: none; visibility: visible; transition: transform var(--durata-pannello) var(--curva-moto), visibility 0s;`
- `.pannello-spesa .maniglia`: `width: 44px; height: 5px; border-radius: 999px; background: rgba(255,255,255,.22); margin: 0 auto var(--s3); flex: none;`
- `.pannello-testa`: `display: flex; align-items: flex-start; gap: var(--s3); margin-bottom: var(--s5); flex: none;` il `div` `flex: 1; min-width: 0;` `.pannello-etichetta`: `font: var(--p-etichetta) var(--t-etichetta)/1.3 var(--f-etichetta); color: var(--col-etichetta); margin: 0;` `h2`: `margin: var(--s1) 0 0; font: var(--p-titolo) var(--t-titolo-sezione)/1.15 var(--f-titolo); letter-spacing: var(--sp-titolo);`
- `.pannello-corpo`: `flex: 1 1 auto; min-height: 0; overflow-y: auto; overscroll-behavior: contain; margin: 0; padding: 0 0 var(--s4); border: 0; min-width: 0;` — scorre il corpo, non il pannello: è ciò che tiene «Salva» sempre a vista.
- `.pannello-piede`: `flex: none; padding: var(--s3) 0 calc(var(--s4) + env(safe-area-inset-bottom)); border-top: 1px solid var(--bordo); background: var(--superficie);` `.btn.pieno` (se non esiste già una regola `.pieno` in app.css): `width: 100%;`
- Rotella: `.ruota { display: none; width: 16px; height: 16px; border: 1.5px solid rgba(4,18,46,.3); border-top-color: var(--su-accento); border-radius: 50%; animation: ruota 900ms linear infinite; } .occupato .ruota { display: inline-block; } @keyframes ruota { to { transform: rotate(360deg); } }` — verifica con un Grep che `.ruota` e `@keyframes ruota` non esistano già; se esistono, usa quelli.
- `.si-ripete`: `border-top: 1px solid var(--bordo); margin-top: var(--s4);` `summary`: `min-height: var(--tocco); display: flex; align-items: center; cursor: pointer; font-weight: 500;` `.scelta-forma` `border: 0; padding: 0; margin: 0 0 var(--s3);` `.scelta`: `display: grid; grid-template-columns: 24px minmax(0,1fr); gap: var(--s3); align-items: start; min-height: var(--tocco); padding: var(--s3) 0; cursor: pointer;` `.scelta input { width: 20px; height: 20px; margin: 2px 0 0; accent-color: var(--accento); }` `.scelta .titolo { display: block; font-weight: 500; } .scelta .spiega { display: block; margin-top: 2px; }`
- `.tasto-segna` (solo sotto 900px): `position: fixed; z-index: 21; right: var(--s4); bottom: calc(76px + env(safe-area-inset-bottom)); min-height: 56px; padding: 0 var(--s5); display: inline-flex; align-items: center; gap: var(--s2); border: 0; border-radius: var(--raggio); background: var(--accento); color: var(--su-accento); font: 600 var(--t-md)/1 var(--prosa); box-shadow: 0 8px 24px rgba(0,0,0,.6); cursor: pointer;` `span` `font-size: 24px; line-height: 1;` fuoco `:focus-visible { outline: 2px solid var(--accento); outline-offset: 2px; }`. Con la scritta e non solo icona: semplificazione voce 5 (contenuto), da 56×56 diventa largo quanto serve.
- `.app-layout.con-tasto-segna`: sotto 900px `padding-bottom: calc(76px + 56px + var(--s5) + env(safe-area-inset-bottom));`.
- `.avviso-scomparsa`: `position: fixed; z-index: 50; left: 50%; bottom: calc(128px + env(safe-area-inset-bottom)); max-width: calc(100vw - 32px); transform: translate(-50%, 12px); opacity: 0; pointer-events: none; padding: var(--s3) var(--s4); background: var(--superficie-alta); border: 1px solid var(--bordo-forte); border-radius: var(--raggio-s); color: var(--testo); font-size: var(--t-sm); box-shadow: 0 12px 40px rgba(0,0,0,.7); transition: opacity var(--durata-passaggio) var(--curva-dissolvenza), transform var(--durata-ingresso) var(--curva-moto);` `.su` → `opacity: 1; transform: translate(-50%, 0);` `b { color: var(--secondario); font-weight: 500; }`
- `@media (min-width: 900px)`: `.pannello-spesa { left: auto; top: 0; right: 0; bottom: 0; width: min(440px, calc(100vw - 48px)); max-height: none; border-top: 0; border-left: 1px solid var(--bordo-forte); border-radius: 0; padding: 64px var(--s5) 0; transform: translateX(calc(100% + 4px)); } .pannello-spesa .maniglia { display: none; } .pannello-piede { padding-bottom: var(--s6); } .tasto-segna { display: none; } .app-layout.con-tasto-segna { padding-bottom: var(--s7); } .avviso-scomparsa { bottom: var(--s5); left: calc(50% + var(--barra) / 2); }` e la classe `.segna-largo` (se serve, v. sopra) visibile solo qui.
- `z-index`: la barra di navigazione è 20 (`app.css:707`), il banner PWA 30 (`app.css:647`): velo 40 e pannello 41 stanno sopra entrambi.

## Budget di complessità
Al più tre tipi nuovi (quelli di `SegnaSpesa.cs`). Nessun JavaScript nuovo, nessun file `.js`. Nessuna astrazione oltre a quelle elencate; un helper con un solo call-site va inline, tranne `LeggiRiepilogo` (due call-site) e `RileggiMese` (quattro). Niente blocco `prefers-reduced-motion` (decisione del proprietario, guida §6).

## Verifica
verifica: `mcp__synapse__diagnostics` sui file toccati, poi `mcp__synapse__build`/`test` con `root=G:\Sviluppo\Eton\.unita\05-pannello-spesa`; `dotnet build|test` in shell lo nega `hooks/build-via-synapse.ps1`, e solo se il tool synapse fallisce si rilancia con `SYNAPSE_DOWN=1` davanti (PowerShell: `$env:SYNAPSE_DOWN=1;`), detto nel resoconto. Non aprire il browser e non avviare l'app.

Ritorno nel formato `FATTO / DEVIAZIONI / VERIFICA / NOTE`, con la riga `test rosso` nel VERIFICA.
