# Brief 2 — il foglio di stile comune

Leggi prima `handoff/59-tre-aspetti/brief-comune.md`, poi la guida §2, §3, §4, §6, §8 e la pagina approvata righe 16-389 (salta la 15).
FILE: `wwwroot/css/app.css`, nient'altro. Mantieni i nomi delle classi: il markup resta quello di oggi (tranne le classi nuove elencate sotto).

## Variabili
1. Tre blocchi `.ant-X, :root[data-aspetto="X"]` con TUTTE le variabili della pagina (righe 25-68), nomi e valori identici, `color-scheme` compreso.
   Se un componente comune ha bisogno di un colore che la guida non ha, componilo con quelli che ci sono; niente nomi nuovi di colore.
2. `:root`: scale del §2 coi valori della guida (`--t-*`, `--t-cifra` 3.25rem e 4rem da 480px, `--s1`-`--s7`, `--tocco`, `--nav-h` 72px, `--raggio*`, `--moto`, `--breve`,
   `--calmo`, `--ombra-su`), `--nav-larga: 264px`. `accent-color: var(--premi)`. Via `color-scheme: dark`.
3. Alias dei nomi vecchi nello stesso `:root`: `--superficie`→`--scheda`; `--superficie-alta`, `--sfondo-alt`→`--scheda-2`; `--bordo`, `--bordo-forte`→`--filo`;
   `--testo-fioco`→`--testo-tenue`; `--accento`→`--premi-testo` (quasi ovunque è testo o icona; dove è un FONDO in app.css scrivi `--premi`);
   `--accento-scuro`→`--premi-su`; `--accento-tenue`→`--premi-tenue`; `--su-accento`→`--su-premi`; `--secondario`→`--bene`; `--secondario-tenue`→`--bene-tenue`;
   `--errore-sfondo`→`--errore-tenue`; `--errore-bordo`→`--errore`; `--mono`, `--serif`, `--f-titolo`, `--f-num`, `--f-cifra`→`var(--prosa)`; `--p-titolo` 700;
   curve e durate vecchie→`--moto`/`--breve`/`--calmo`; `--chip-*`, `--hover-riga`, `--velo-passaggio`, `--velo-attivo`, `--nav-sfondo`→ruoli nuovi
   (`--scheda`, `--bordo-campo`, `--premi-tenue`, `--scheda-2`); `--ombra-accento`, `--ombra-flottante`→`--ombra-alta`; `--luce-*`→`0 0 0 transparent`;
   `--sch-*` così che `.scheda` diventi una scheda piena (`--scheda`, `--raggio`, `--ombra`, padding 20px, 24px da 600px, senza bordo in alto, distanza `--s5`).
   Attenzione: `--accento` usato come fondo pieno in altri file oggi è `Pages/Benvenuto.razor.css:356` (`.azione.primaria`, testo `--su-accento`): lo cambia il brief 4.
   Un alias non più usato da nessuno (Grep in tutto il progetto, `.razor` e `js` compresi) si toglie, non si tiene.
4. Togli i due `@font-face` di Plex Mono (i file restano su disco). Cifre: `font-variant-numeric: tabular-nums`.

## Componenti (§4 della guida, righe 63-389 della pagina)
- Base: `html` con `--sfondo`, `body` resta TRASPARENTE (il canvas sta a z-index -1). Titoli 700, `-.02em`, 1.2. `:focus-visible` 3px `--fuoco` staccato 3px.
  Resta la riga `[tabindex="-1"]:focus-visible { outline: none }`. Campi: contorno 3px `--fuoco` a 1px, senza alone. Radio, spunte e range tengono un fuoco visibile.
- `.btn`: secondario per default (`--premi-tenue`/`--premi-testo`, pillola, `--tocco`), `.primario`, `.rosso` (bordo e testo `--errore`, fondo nullo; pieno solo dentro
  `.conferma-coppia`), `.pieno` alto 54px, `.piccolo` non sotto `--tocco`, `.compatto`. Spento, `.occupato` compreso: `--spento`/`--testo-tenue`, `not-allowed`, opacità 1, nessuna
  animazione. Via `.ruota`, `respiro-pulsante` e i loro `@keyframes`: lo `<span class="ruota">` lo toglie dal markup il brief 4. Un `.btn` dentro `.conferma-coppia` o `.errore`
  deve restare distinguibile dal riquadro `--errore-tenue`.
- Campi: 52px, 1.5px `--bordo-campo`, `--raggio-m`, fondo `--scheda`; `[aria-invalid="true"]` 2px `--errore`; `label.campo` col nome in 600; `.errore-campo` col segno «!» in
  cerchio (`::before`, contenuto con testo alternativo vuoto: `content: "!" / ""`, preceduto da `content: "!"`), solo se non è vuoto. Il cambio di spessore del bordo non deve spostare niente.
- `.errore` riquadro `--errore-tenue`, testo `--errore`, senza bordo; `.avviso` riquadro `--premi-tenue`, testo `--testo`.
- `.avviso-scomparsa`, `#aggiornamento-pwa`, `#blazor-error-ui`: avviso in basso, fondo `--testo`, testo `--sfondo`, raggio `--raggio`, `--ombra-alta`; pulsanti e link dentro
  leggibili su quel fondo, anche il grassetto e il fuoco (`outline-color: var(--sfondo)`).
- Navigazione: telefono `--nav-h`, fondo `--scheda`, angoli alti `--raggio`, `--ombra-su`, icona 24px in pillola; attiva `--premi-testo`, pillola `--premi-tenue`, 600. Le voci restano
  le cinque di oggi. Da 900px colonna `--nav-larga`, voci a pillola da 52px, hover `--scheda-2`. Tutte le distanze che oggi valgono 60/76/128px o `--s8` per
  stare sopra la barra si ricalcolano da `--nav-h` (padding della pagina, `scroll-padding`, `.tasto-segna`, `.avviso-scomparsa`, `#aggiornamento-pwa`).
- `.scheda`, `.registro`, `.riga` (niente filetti: fondo al passaggio `--premi-tenue`, `--raggio-m`, senza barra d'accento a sinistra), `.riga-nuova` (`--bene-tenue` che sfuma in 1.8s),
  `.pastiglia` (premuta come il principale), `.interruttore`, `.modulo-spesa`, `.markdown`, `.aiuto-pannello` (con `--velo` dietro), `.schede-testo`, `.barra`/`.riempimento` (12px,
  `--barra` su `--barra-fondo`, oltre in `--errore`), `.stato-pill`, `.riga-s`, `.ico-cat` (44px tonda, `--ico-spese`), `.vuoto`, `.avvio`, scheletro, `.velo-pannello`. Via gli `text-shadow`.
  Un campo o un riquadro che stava su `--sfondo` dentro una scheda si vede ancora: usa `--scheda-2`. Miniature e avatar vuoti: `--scheda-2`/`--ico-parte`.
- Pannelli (`.pannello-spesa`, `.pannello-testa`, `.pannello-corpo`, `.pannello-piede`): telefono dal basso, 28px in alto, `--ombra-alta`, entrata .34s `--moto`; da 900px 480px, staccati 16px
  dai bordi, 28px. Resta la struttura di oggi (il corpo scorre in un `div` che contiene il `fieldset`, testa e piede fermi: `Eton.Tests/PannelliTests.cs`).
- `.tasto-segna`: principale, pillola. `.scelta`: fuoco visibile. `.testata`: senza filetto, frase tenue, `--t-xl`, `--t-2xl` da 900px. Ciò che sta fuori dalle schede e ha testo
  (`.testata`, `.barra-elenco`, `.vuoto`) ha dietro il fondo sfumato della pagina, righe 140-142 dello stile letto col primo numero a 7 (cerca `.velato`).
- Ingresso `.42s` sfalsato di 45ms per schede e righe d'elenco; `pagina-entra` resta con `overflow-x: clip` sui fotogrammi: toglierlo rompe le barre `sticky`.
- Classi NUOVE da creare, dalla pagina: `.tessera` (label con `input` radio invisibile che copre la tessera, e uno `span` che la disegna; scelta = bordo interno 3px `--premi` e
  `--premi-tenue`; fuoco sullo `span`) e `.conferma` se serve al riquadro `--errore-tenue`.
- La vetrina: `.vetrina-layout .etichetta-piccola` senza maiuscole né mono.

## Tastiera aperta (§6; pagina, righe `.con-tastiera`)
Con `body.con-tastiera`: spariscono `.nav-app` (sotto 900px), `.tasto-segna`, `.avviso-scomparsa`, `#aggiornamento-pwa`, i disegni degli stati vuoti; il pannello ha
`bottom: var(--tastiera, 0px)` e `max-height: calc(var(--alto-visibile, 100dvh) - 10px)`, testa e piede più bassi, titolo `1.125rem`; la pagina ha
`padding-bottom` e `scroll-padding-bottom` da `--tastiera`. `.maniglia` nascosta. **Nessuna regola con `:focus`/`:focus-within` può cambiare
misure, posizioni o ordine**: solo contorni e colori. Se in `app.css` ne esiste una, toglila e dillo nel ritorno.

## Da non rompere
`inert`, `popover`, `.solo-lettori`, `.solo-stretto`/`.segna-largo`, `z-index` di oggi, `touch-action`, `[hidden]`, `overflow: hidden` su `html` a pannello aperto, casella delle note (`.casella`, bersaglio e geometria).

BUDGET: nessun file nuovo, nessun `!important` nuovo tranne `[hidden]`; il file non deve crescere: i commenti sulla grafica vecchia se ne vanno con lei.
Nel ritorno: l'elenco degli alias rimasti con quante volte li usa chi, e dei file fuori da `app.css` in cui hai visto una combinazione con `--ombra` o `--barra`.
