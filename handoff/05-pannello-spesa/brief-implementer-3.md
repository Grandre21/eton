# Brief implementer 3 — tre ritocchi

PROGETTO: nessun CLAUDE.md di progetto; contesto nei brief 1 e 2 della stessa cartella. Worktree G:\Sviluppo\Eton\.unita\05-pannello-spesa. File: `Pages/Spese.razor`, `wwwroot/css/app.css` (solo la sezione del pannello in fondo). Nient'altro: `Pages/SpeseTabella.razor`, `Pages/Budget.razor`, `Shared/PaginaRegistro.cs` NON si toccano.
SPECIFICA-UI e WCAG come nel brief 1.

## D1 — Rimettere in Spese la guardia sul cambio di spazio (conformity CF1-2)
Il brief 2 aveva tolto da `Pages/Spese.razor` l'override `ScartaCambioSpazio`: era ridondante, ma `Pages/SpeseTabella.razor:320` («v. il commento sopra ScartaCambioSpazio lì») e `Pages/Budget.razor:139` («Stessa esclusione delle letture di Spese.razor») rimandano a lui, e quei file sono fuori perimetro. Lo si rimette, per tenere una convenzione sola nelle tre pagine.
Al posto del commento attuale sopra `PrimaDiRicaricare` (Spese.razor:~353-356), metti il commento e l'override qui sotto, poi `PrimaDiRicaricare` resta com'è:
```
// Riprova, le due frecce e la rilettura dopo un salvataggio dal pannello passano tutti da RileggiMese,
// che alza rileggoMese come ultima istruzione sincrona prima di entrare in Carica(): da lì in poi è
// inCaricamento (Shared/PaginaRegistro.cs) a scartare un cambio di spazio, e questa guardia oggi non
// aggiunge una finestra in più. Resta per tenere la stessa convenzione di Pages/SpeseTabella.razor e
// Pages/Budget.razor, che rimandano a questo commento e alzano il loro flag prima del primo await: chi
// aggiunge un percorso che fa un await prima di Carica() deve alzare rileggoMese prima di quell'await.
// rileggoMese serve anche al markup (scheletro, pulsanti spenti) e a mettere in coda una rilettura
// chiesta mentre un'altra è in volo (rileggiAncora).
protected override bool ScartaCambioSpazio() => rileggoMese;
```

## D2 — Ridisegno prima della rilettura messa in coda (bug-hunter BH1-2)
In `OnAfterRenderAsync` (Spese.razor:~289-293) sostituisci
```
await RileggiMese();
StateHasChanged();
```
con la stessa forma di `SuSegnata` (Spese.razor:~315-317):
```
var rilettura = RileggiMese();
StateHasChanged();
await rilettura;
StateHasChanged();
```
Commento di una riga: senza il primo ridisegno scheletro e pulsanti spenti non comparirebbero durante la lettura.

## D3 — La regione dell'avviso senza `display: contents`
In `wwwroot/css/app.css:3021` togli la regola `.regione-avviso { display: contents; }`: su alcuni browser `display: contents` fa perdere il ruolo `status` ai lettori di schermo, e il div non ne ha bisogno (il figlio `.avviso-scomparsa` è `position: fixed`, quindi la regione resta un blocco vuoto alto zero). Lascia la classe nel markup.

## Budget di complessità
Nessun tipo, helper o file nuovo.

## Verifica
verifica: `mcp__synapse__diagnostics` sui file toccati, poi `mcp__synapse__build`/`test` con `root=G:\Sviluppo\Eton\.unita\05-pannello-spesa`; `dotnet build|test` in shell lo nega `hooks/build-via-synapse.ps1`, e solo se il tool synapse fallisce si rilancia con `SYNAPSE_DOWN=1` davanti, detto nel resoconto. Niente browser. Ritorno `FATTO / DEVIAZIONI / VERIFICA / NOTE` con file:line per D1-D3.
