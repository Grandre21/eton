# Brief 9 — ritocco dei due pannelli «Allinea» dopo la prova nel browser

PROGETTO: nessuno (non c'è un CLAUDE.md di progetto). Commenti e testi in italiano, stile dei file vicini.
SPECIFICA-UI: guida approvata il 2026-12-17 | storico/docs/direzione-visiva-2026-12-17.md (`docs/direzione-visiva.md:14-15`: le correzioni all'app di oggi seguono ancora questa)
WCAG: 2.1 AA
FILE: `Shared/PannelloAllineaTutto.razor`, `wwwroot/css/app.css`, `wwwroot/js/pannelli.js`.
NON TOCCARE: ogni altro file (`BancaComprende.razor`, `PannelloAllineamento.razor`, `CalcoliCarte.cs`, i test), calcoli, salvataggi, colori, caratteri.

## 1. `wwwroot/css/app.css` — fuoco dei radio
Accanto a `.scelta input` (~3051): `.scelta input:focus-visible { outline: 2px solid var(--accento); outline-offset: 2px; }`, con un commento di una o due righe che rimandi al motivo già
scritto per il range (~2183-2189): `input:focus { outline: none }` batte la regola generale.

## 2. `wwwroot/css/app.css` — spazi (16 px fra i blocchi, 8 per l'aiuto)
Il gap di `.campi-spesa` è `--s4` (16). Regole nuove, con un solo commento breve sul perché:
- `.allineamento + .scelta-forma { margin-bottom: 0; }` e `.allineamento + .scelta-forma > legend { padding: 0; }`: accanto a `.scelta-forma` (~3037). Il selettore prende solo
  `Shared/BancaComprende.razor`; le altre `.scelta-forma` (PannelloSpesa, NuovaChiaveAgente) restano come sono.
- accanto a `.campi-ricorrente > p.spiega` (~2886-2890):
  - `.campi-ricorrente > [aria-live] > p.spiega { margin: 0; }`
  - `.campi-ricorrente > [aria-live] > .allineamento + p.spiega { margin-top: var(--s2); }`
  - `.campi-ricorrente > [aria-live]:not(:has(> *)) { margin-top: calc(-1 * var(--s4)); }`: il blocco vuoto resta nel DOM (deve esserci prima dell'annuncio) ma non prende il suo stacco.
Niente `display: none` e niente markup nuovo per gli spazi.

## 3. `Shared/PannelloAllineaTutto.razor` — ordine (righe 57-86)
In una carta con sezioni l'ordine diventa quello di `Shared/PannelloAllineamento.razor:24-60`: «Saldo vero», errore dell'importo, `motivo`, poi `<BancaComprende …/>` con `motivoTotale` subito
sotto, poi il blocco `aria-live`. Senza sezioni non cambia niente: il `dl` «In Eton adesso» resta sopra il campo.

## 4. `Shared/PannelloAllineaTutto.razor:51` — la frase del saldo iniziale futuro
Qui la data è sempre oggi e non si sceglie. Quando la carta non è di un fondo, non è archiviata e `CalcoliCarte.PrimaDelSaldoIniziale(carta, DateTime.Today)`, `motivo` diventa
`$"Il saldo iniziale parte dal {Testi.DataSola(carta.OpeningBalanceOn)}: potrai farlo da quel giorno, per ora salta questo passo."`; in ogni altro caso resta `CalcoliCarte.MotivoAllineamentoBloccato(carta, DateTime.Today)`.
Espressione sul posto, con una riga di commento. `PuoConfermare` (261-265) non cambia.

## 5. `wwwroot/js/pannelli.js` — l'esito in vista
Oggi con saldo e «Sì» la riga «Differenza» nasce sotto il bordo del corpo che scorre. Una funzione `mostraEsito(campo)`, chiamata:
- da un nuovo ascoltatore `input` su `document` (vale anche per radio e date), dentro `requestAnimationFrame`, cioè dopo che Blazor ha ridisegnato;
- alla fine del `requestAnimationFrame` del `focusin` che c'è già (76-88), dopo lo `scrollIntoView`: copre il passo che si riapre già compilato, dove nessuno scrive.

```js
function mostraEsito(campo) {
    const corpo = campo.closest(".pannello-corpo");
    const esito = corpo?.querySelector("[aria-live]");
    // Solo dai campi che stanno prima dell'esito: scrivendo la nota, che sta sotto, non si torna su.
    if (!esito?.firstElementChild || !(campo.compareDocumentPosition(esito) & Node.DOCUMENT_POSITION_FOLLOWING)) return;
    const area = corpo.getBoundingClientRect();
    const stacco = parseFloat(getComputedStyle(corpo).scrollPaddingTop) || 0;
    const vista = window.visualViewport;
    const fondo = Math.min(area.bottom, vista ? vista.offsetTop + vista.height : area.bottom) - stacco;
    const manca = esito.getBoundingClientRect().bottom - fondo;
    const margine = (campo.closest(".campo, .scelta") ?? campo).getBoundingClientRect().top - area.top - stacco;
    if (manca > 0 && margine > 0) corpo.scrollTop += Math.min(manca, margine);
}
```
Scorre solo in giù, solo se l'esito non è già tutto in vista, e mai oltre il punto in cui il campo attivo uscirebbe dall'alto: il fuoco non si sposta. `visualViewport` tiene conto della
tastiera del telefono, che copre il corpo senza rimpicciolirlo. Il commento sopra la funzione dice questo in due o tre righe; aggiorna l'intestazione del file (righe 1-6) con una riga.
L'ascoltatore `input` la richiama sempre: Safari non dà il fuoco a un radio toccato (corretto dopo il primo giro).

Budget: una funzione JS, nessun tipo, nessun helper C#.
verifica: `mcp__synapse__diagnostics` su `Shared/PannelloAllineaTutto.razor`. Build e test NON li lanci: li lancia la sessione. Nessun git che scriva, nessun browser.
Ritorno: FATTO / DEVIAZIONI / VERIFICA / NOTE.
