# Brief 2: quanto serve ed entro quando, «Qualcosa di nuovo», ritocchi a «Carte»

PROGETTO: nessun CLAUDE.md nella radice; convenzioni: i file vicini. Radice: `G:\Sviluppo\Eton\.claude\worktrees\62-dati-entrate-obiettivi-7662eb`. Path assoluti, niente `cd`.
SPECIFICA-UI: guida approvata il 2026-12-22 | docs/direzione-visiva.md
WCAG: 2.1 AA
I test (già scritti, rossi, da NON modificare): `Eton.Tests/CalcoliObiettivoTests.cs`, `Eton.Tests/CalcoliCarteTests.cs`. Frasi e casi esatti sono lì e in `brief-implementer-1.md`.

FILE: `Services/CalcoliObiettivo.cs`, `Services/CalcoliCarte.cs`, `Shared/CampiObiettivo.razor` (nuovo), `Shared/PannelloCarta.razor`, `Shared/PannelloTrasferimento.razor`, `Shared/PannelloTrasferimento.razor.css` (nuovo), `Shared/SchedaCarta.razor`, `Pages/Budget.razor`, `Pages/Budget.razor.css`.
NON TOCCARE: ogni altro file; in particolare `wwwroot/css/app.css`, `Services/CarteRepository.cs`, `Shared/SegnaSpesa.cs`, `Pages/Home*`, `Pages/Spese*`, `supabase/`, `docs/`.
BUDGET: un solo componente nuovo, nessun tipo nuovo, nessuna astrazione. Commenti solo dove il perché non si vede.

## A. `Services/CalcoliObiettivo.cs` (calcoli puri, accanto a `Stato`, che non cambia)
- `ErroreImporto(string importo, DateTime? entro)`: testo vuoto con una data → la frase del test; altrimenti `Testi.MessaggioImporto(Denaro.Verifica(importo, out _))`.
- `Leggi(string importo)`: `Denaro.Prova` o null.
- `Mesi(DateTime oggi, DateTime? attuale)`: l'ultimo giorno di ognuno dei 36 mesi dopo quello di oggi; `attuale` prende il posto del suo mese o, se non c'è, si aggiunge in ordine (una data già salvata non cambia da sé).
- `Traguardo(Card)`, `AChePunto(Card, saldo, oggi)` (usa `Stato`, non ricalcola), `Quota(obiettivo, saldo)` (intero per difetto, fra 0 e 100). Nome del mese: `CalcoliSpese.NomeMese`. Cifre: `Denaro.Testo` + `\u00a0€`.

## B. `Services/CalcoliCarte.cs`, vicino a `Madri` (:344)
`public static VoceCarta? MadrePerNuovo(IReadOnlyList<VoceCarta> voci, Guid? da)`: fra `Madri(voci, null)`, quella di partenza, o la madre se si parte da una sezione; altrimenti `Principale(madri)`, altrimenti la prima; null se nessuna.

## C. `Shared/CampiObiettivo.razor` (senza contenitore: i figli restano diretti di `.campi-ricorrente`, da cui app.css prende le distanze)
Parametri: `string Importo`, `EventCallback<string> ImportoChanged`, `DateTime? Entro`, `EventCallback<DateTime?> EntroChanged`, `DateTime? EntroSalvato` (per `Mesi`).
- `label.campo` «Quanto ti serve <small>facoltativo</small>» (forma di `PannelloTrasferimento.razor:82`), `input class="dato" type="text" inputmode="decimal" enterkeyhint="done" placeholder="0,00"`, su `oninput`.
- sotto, `<p class="errore-campo" id=…>` con `ErroreImporto(Importo, Entro)` se non null; il campo porta `aria-invalid`/`aria-describedby` come `Shared/CampoInput.razor:32`.
- `label.campo` «Entro quando <small>facoltativo</small>», `select`: prima opzione vuota «Non lo so», poi `Mesi(DateTime.Today, EntroSalvato)`; valore `yyyy-MM-dd` (invariante), testo «Giugno 2027» con l'iniziale maiuscola.

## D. `Shared/PannelloCarta.razor`
- Stato `obiettivo` (string) ed `entro` (DateTime?), caricati in `OnParametersSet` e nel ramo `Conflitto` da `Obiettivo` (con `Denaro.TestoDigitabile`, controlla la firma; vuoto se null) e `ObiettivoEntro?.Date`.
- `CampiObiettivo` con `tipo == TipoCarta.Risparmio`, subito dopo il blocco `@if (Carta is null)` (:61-86); `EntroSalvato="@corrente?.ObiettivoEntro?.Date"`.
- `ModuloValido`: in più, se il tipo è Risparmio, `ErroreImporto` null.
- `ScriviObiettivo(Guid id)` → `Carte.AggiornaObiettivoAsync(id, Leggi(obiettivo), entro)`; se true `OnSalvata` e true; se false `errore` = «Quanto ti serve non è stato salvato: forse il salvadanaio non c'è più, o non puoi cambiarlo. Ho riletto i dati.», `OnSalvata`, false.
- `Crea`: dopo il blocco `creata`, se `creata.Kind` è Risparmio e `Leggi(obiettivo)` non è null, `ScriviObiettivo(creata.Id)`; se false esci con false.
- `Aggiorna`: dopo il blocco nome/tipo/spiccioli, se `corrente.Kind` è Risparmio e cifra o data sono diverse da quelle di `corrente`, `ScriviObiettivo(corrente.Id)`. Va per ultima: la scrittura aumenta `Version` e non la restituisce. Se il tipo cambia, l'obiettivo lo toglie il trigger del database: nessun codice.

## E. `Shared/PannelloTrasferimento.razor`: «Qualcosa di nuovo»
- Parametri nuovi: `Guid? MioId`, `IReadOnlyList<Card> CarteDelloSpazio` (come in `PannelloCarta.razor:184-189`).
- `private const string Nuovo = "nuovo";` valore di `verso`. Ultima tessera dello stesso `fieldset`, solo se `MadreDelNuovo` (= `CalcoliCarte.MadrePerNuovo(Voci, …da…)`) non è null: stessa `label.tessera` con radio, classe in più `nuova`, testo `<span><span aria-hidden="true">+</span> Qualcosa di nuovo</span>` su una riga sola, a tutta larghezza (`PannelloTrasferimento.razor.css`: `grid-column: 1 / -1`; attenzione al `display: grid` di `.tessera > span`).
- Con `verso == Nuovo`, dopo il fieldset e l'errore «due carte diverse»: `label.campo` «Per che cosa metti da parte?» (input testo, maxlength 40, autocomplete off, placeholder «Vacanze, regali…», `disabled` se `creata` non è null); sotto, se c'è già una carta con quel nome (`CalcoliCarte.CartaColNome(nome, MioId, creata?.Id, CarteDelloSpazio)`), `errore-campo` «Hai già {ConIndeterminativo(Kind)} con questo nome: scegline uno diverso.»; poi `CampiObiettivo` (EntroSalvato null); poi `<p class="spiega">Nasce come salvadanaio dentro «{madre}». Qui lo segni soltanto: in banca i soldi li sposti tu.</p>`.
- `ModuloValido`: con `Nuovo` servono nome 1..40, nessun omonimo, `ErroreImporto` null, madre non null.
- `Salva`: `Guid.TryParse(verso)` non può più stare nella guardia iniziale. Con `Nuovo`, prima dello spostamento: se `creata` è null, `Carte.CreaAsync(SpazioId, autore, CalcoliCarte.NomeDaSalvare(nome), 0, <la data scelta, o oggi se è dopo oggi>, tipo: TipoCarta.Risparmio, madre: …)` e subito `OnSalvato`. La data è quella perché uno spostamento prima del saldo iniziale non conterebbe. Poi, se c'è una cifra, `AggiornaObiettivoAsync(creata.Id, …)`: se false, `errore` = «Quanto ti serve non è stato salvato, e i soldi non sono ancora segnati: riprova.» e si esce. Infine `verso = creata.Id.ToString(); creata = null;`: da lì è uno spostamento normale, e un secondo tentativo non crea un doppione.
- I campi nuovi si azzerano in `OnParametersSet` all'apertura.

## F. `Pages/Budget.razor` e `.css`, `Shared/SchedaCarta.razor`
1. `SchedaCarta.razor:17` e `:32`, `Budget.razor:428`: via `primario` (class="btn compatto"). Resta principale solo quello in testata.
2. `Budget.razor.css`, media 1100px: `gap: var(--s5)` su `.griglia-carte`.
3. `Budget.razor:49`: aggiungi la classe `fuori` a `sottotitolo in-spazio`.
4. Righe dei salvadanai (`:374-377`): il `<small>` dice `CalcoliObiettivo.Traguardo(s.Carta) ?? "salvadanaio"` (l'investimento resta com'è). Se c'è un obiettivo, dopo `.tot`: `<span class="obiettivo-c"><span class="barra" aria-hidden="true"><span class="riempimento" style="width: N%"></span></span><small>{AChePunto(s.Carta, s.Saldo, DateTime.Today)}</small></span>`, N da `Quota`. Solo elementi di frase: sta in un `<button>` a griglia di 3 colonne (`Richiudibile.razor.css`). Css in `Budget.razor.css`: `grid-column: 2 / -1; display: grid; gap: var(--s1)`, barra senza margine sotto, small `var(--t-sm)`, line-height 1.4, `var(--testo-tenue)`.
5. `<PannelloTrasferimento>`: passa `MioId` e `CarteDelloSpazio` come a `PannelloCarta`.
6. `CorpoFondo` (:431-443): dopo «Sposta soldi», stessa condizione, pulsante «Spostamento automatico» che chiama `ApriPassaggio(voce, (null, <riferimento>))`; costante nuova `PulsantePassaggio = 3` (:182) e commenti (:181, :411-412) aggiornati. «Controlla il saldo» NO: il saldo è quello del fondo (`CalcoliCarte.MotivoAllineamentoBloccato`): scrivilo in quel commento.

Testi: frasi brevi, mai un genere per chi usa l'app, niente colori scritti a mano.
VERIFICA: `mcp__synapse__diagnostics` sui file toccati con `root=<radice>`; `mcp__synapse__build`/`test` li lancia la sessione, NON tu; `dotnet` in shell è negato.
Ritorno: FATTO / DEVIAZIONI / VERIFICA / NOTE. Se qualcosa qui è impossibile: `BLOCKED:`.
