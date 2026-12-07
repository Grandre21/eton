# Brief implementer 2 — correzioni del brief 1

PROGETTO: nessun CLAUDE.md di progetto; convenzioni come nel brief 1 (`handoff/05-pannello-spesa/brief-implementer-1.md`, leggilo per il contesto). SPECIFICA-UI e WCAG come nel brief 1.
Worktree: G:\Sviluppo\Eton\.unita\05-pannello-spesa. File: `Pages/Spese.razor`, `Pages/Home.razor`, `Shared/PannelloSpesa.razor`, `Shared/SegnaSpesa.cs`, `wwwroot/css/app.css` (solo la sezione nuova in fondo, quella del brief 1), `Eton.Tests/SegnaSpesaTests.cs`. Nient'altro.

## C1 — Spese: la rilettura dopo un salvataggio non corre in parallelo col caricamento (bug-hunter BH1)
Oggi `RileggiMese` (`Pages/Spese.razor:~321`) guarda solo `rileggoMese`, ma il `Carica()` iniziale di `PaginaRegistro.OnInitializedAsync` e quello di `SuCambioSpazio` girano con `caricato == false` e `rileggoMese == false`, e il pulsante «Segna spesa» c'è già. Correzione:
- in `RileggiMese`: `if (rileggoMese || !caricato) { rileggiAncora = true; return; }`;
- in `OnAfterRender` → diventa `OnAfterRenderAsync`: oltre all'apertura da budget già presente, `if (rileggiAncora && caricato && !rileggoMese) { await RileggiMese(); StateHasChanged(); }` — chi arriva mentre la pagina carica ancora rilegge appena il caricamento in volo è finito, e la lettura nuova parte dopo che la spesa esiste.
- Commento breve che dice questo (il perché: il pannello vive nel layout e può salvare mentre la pagina sta ancora caricando).

## C2 — Spese: `ScartaCambioSpazio` ridondante (backend-expert BE1)
`RileggiMese` entra in `Carica()` senza `await` in mezzo, quindi a ogni punto di sospensione `rileggoMese` implica l'`inCaricamento` di `Shared/PaginaRegistro.cs`. Togli l'override `protected override bool ScartaCambioSpazio() => rileggoMese;` e sostituisci il commento lungo sopra di esso (~30 righe) con:
```
// Riprova, le due frecce e la rilettura dopo un salvataggio dal pannello passano tutti da RileggiMese,
// che entra in Carica() senza await in mezzo: da lì in poi è inCaricamento (Shared/PaginaRegistro.cs)
// a scartare un cambio di spazio. rileggoMese serve al markup (scheletro, pulsanti spenti) e a
// mettere in coda una rilettura chiesta mentre un'altra è in volo (rileggiAncora).
```

## C3 — Spese: l'avviso del piano si toglie al salvataggio successivo (BH4)
In `SuSegnata`: `avvisoPiano = esito.Regola ? $"{esito.Titolo}: {esito.Dettaglio}." : null;` e `spazioDelPiano` solo con una regola. Era il comportamento del vecchio `Segna()`, che azzerava l'avviso a ogni salvataggio.

## C4 — Home: una lettura vecchia non sovrascrive il totale riletto (BH5)
Contatore dedicato alla striscia, NON `generazione` (incrementarla in `SuSegnata` annullerebbe un `CaricaDettagli` in volo, il cui `finally` mette `caricato = true` solo se `mia == generazione`: la Home resterebbe su «Caricamento…»).
- `private int generazioneStriscia;`
- in `CaricaDettagli`, subito prima di `await LeggiRiepilogo(...)`: `var miaStriscia = ++generazioneStriscia;` e dopo, oltre al controllo su `generazione` già presente, `if (miaStriscia != generazioneStriscia) return;` prima di assegnare `riepilogoSpese` (attenzione: quel `return` sta dentro il try interno del riepilogo; verifica che il `finally` esterno metta comunque `caricato = true` — se il `return` lo salterebbe, usa un `if` che salta solo l'assegnazione).
- in `SuSegnata`: `var miaStriscia = ++generazioneStriscia;` prima della lettura e `if (mia != generazione || miaStriscia != generazioneStriscia) return;` dopo. Aggiorna il commento: vince la lettura del totale partita per ultima.

## C5 — Pannello: il fuoco torna dentro dopo un salvataggio non riuscito (BH2)
Nel `finally` di `Salva()`: `if (Stato.Aperto) mettiFuocoImporto = true;` (con `occupato = false` prima). `OnAfterRenderAsync` già rimette il fuoco sul campo importo quando `mettiFuocoImporto && Stato.Aperto`. Commento: durante il salvataggio il fieldset disabilita il campo che aveva il fuoco, che cade su `body`; il resto è inerte e Esc, ascoltato sull'`<aside>`, non arriverebbe.
Verifica che la stessa cosa valga per i due `return` con errore («Serve uno spazio attivo…», «La sessione non è più valida…»): passano dal `finally`, quindi sì.

## C6 — Pannello: un cambio di pagina non chiude il pannello mentre salva (BH3)
`SuNavigazione`: `_ = InvokeAsync(() => { if (!occupato) Stato.Chiudi(); });` — commento: chiuso durante il salvataggio, un errore finirebbe in un pannello chiuso e verrebbe azzerato alla riapertura; resta aperto e si chiude da sé se il salvataggio riesce.

## C7 — Pannello: `Salva()` senza la validazione ripetuta (BE2)
Riscrittura di backend-expert:
```
// ModuloValido ha già detto che l'importo si legge: Prova qui serve solo a ottenerlo.
if (occupato || !ModuloValido || !Denaro.Prova(nuovoImporto, out var importo)) return;
occupato = true;
errore = null;
try { … attivo, pagante, switch su forma, reset dei campi, MostraAvviso, Stato.Chiudi, Stato.Annuncia … }
catch (…) { … } finally { occupato = false; if (Stato.Aperto) mettiFuocoImporto = true; }
```
Togli le cinque guardie ripetute dentro il `try`. Il `occupato = false` prima di `MostraAvviso` resta solo se serve al render (pulsante non più in attesa mentre il pannello si chiude): in quel caso un commento di una riga, altrimenti toglilo.

## C8 — Avviso a scomparsa con un'animazione CSS invece del timer (BE3)
In `Shared/PannelloSpesa.razor`:
```razor
<div class="regione-avviso" role="status" aria-live="polite">
    @if (avviso is not null)
    {
        <div class="avviso-scomparsa" @key="avvisoNumero"><b>@avviso.Titolo</b>: @avviso.Dettaglio</div>
    }
</div>
```
`private EsitoSegna? avviso; private int avvisoNumero;` `MostraAvviso(e) { avviso = e; avvisoNumero++; }`. Spariscono `avvisoTitolo`, `avvisoDettaglio`, `avvisoSu`, `avvisoTimer`, `NascondiAvviso` e il suo annullamento in `Dispose`. La `@key` ricrea il nodo a ogni avviso, quindi l'animazione riparte (stesso meccanismo di `.pagina-entra` in `Layout/MainLayout.razor`).
In app.css, nella sezione del pannello: `.regione-avviso` senza stile proprio (o `display: contents`); `.avviso-scomparsa` tiene posizione, fondo, bordo, ombra già scritti, toglie `transition`, `opacity: 0` iniziale e la regola `.su`, e prende
```
animation: avviso-entra var(--durata-ingresso) var(--curva-moto) both,
           avviso-esce var(--durata-passaggio) var(--curva-dissolvenza) 2800ms forwards;
@keyframes avviso-entra { from { opacity: 0; transform: translate(-50%, 12px); } to { opacity: 1; transform: translate(-50%, 0); } }
@keyframes avviso-esce { to { opacity: 0; transform: translate(-50%, 12px); } }
```
`pointer-events: none` resta. I valori (12px, 2800ms, curve) sono quelli della guida §4/§6.

## C9 — `DatiRicorrente` in linea (BE4, conformity CF2)
Togli `SegnaSpesa.DatiRicorrente`. Nel ramo `Ricorrente` di `Salva()`:
```
var dal = nuovaData!.Value;
// Il 31 vale «ultimo giorno del mese», come in Pages/RicorrenteEdit.razor: Day va bene così.
var dati = new DatiRegola(importo, nuovaDescrizione, nuovaCategoria, ogniMesi, dal.Day, dal, Kind: nuovoTipo);
```
Nei test togli il caso `DatiRicorrente`; il test dell'esito della ricorrente costruisce il `DatiRegola` direttamente.

## C10 — `EsitoSegna.Regola` derivato (BE5)
`public sealed record EsitoSegna(Guid SpazioId, Expense? Creata, string Tipo, string Titolo, string Dettaglio)` con `public bool Regola => Creata is null;` (commento: è nata una regola fra le ricorrenti, non una spesa). Factory e test adeguati; i chiamanti in Spese restano uguali.

## C11 — `compatto` sul pulsante di testata (conformity CF1)
In `Pages/Home.razor` e `Pages/Spese.razor`: `class="btn primario compatto segna-largo"`, come i pulsanti di testata di `Pages/Budget.razor:12`, `Pages/Notes.razor:16`, `Pages/Collections.razor:14` (`.btn.compatto`, `app.css:921-928`).

## Budget di complessità
Nessun tipo nuovo, nessun helper nuovo oltre ai due campi contatore/flag citati. Nessun JS.

## Verifica
verifica: `mcp__synapse__diagnostics` sui file toccati, poi `mcp__synapse__build`/`test` con `root=G:\Sviluppo\Eton\.unita\05-pannello-spesa`; `dotnet build|test` in shell lo nega `hooks/build-via-synapse.ps1`, e solo se il tool synapse fallisce si rilancia con `SYNAPSE_DOWN=1` davanti (PowerShell: `$env:SYNAPSE_DOWN=1;`), detto nel resoconto. Niente browser, niente app avviata.

Ritorno `FATTO / DEVIAZIONI / VERIFICA / NOTE`, con per ogni Cn il `file:line` della correzione.
