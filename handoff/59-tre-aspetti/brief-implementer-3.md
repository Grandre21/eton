# Brief 3 — avvio, script, servizio

Leggi prima `handoff/59-tre-aspetti/brief-comune.md`. FILE: `wwwroot/index.html`, `wwwroot/404.html`, `wwwroot/manifest.webmanifest`, `wwwroot/js/aspetto.js` (nuovo),
`wwwroot/js/tastiera.js` (nuovo), `wwwroot/js/sfondo-neurale.js`, `Shared/SfondoNeurale.razor`, `Shared/SfondoNeurale.razor.css`, `Services/Aspetto.cs` (nuovo), `Program.cs`.
I test che devono passare sono in `Eton.Tests/AspettiTests.cs`: leggili, non modificarli.

## Aspetto
- `js/aspetto.js`: script classico, piccolo, eseguito nell'`<head>` prima dei fogli di stile. Tabella
  `luce: { sfondo: "#EDF3FA", schema: "light" }`, `sera: { … "dark" }`, `colori: { sfondo: "#FFF6DB", schema: "light" }` (Sera: `--sfondo` della pagina approvata).
  Legge `localStorage` `eton.aspetto` in `try/catch`; un valore che non è una chiave propria della tabella (`Object.hasOwn`: «toString» o «__proto__» non passano) o la memoria
  negata = `colori`. Applica `data-aspetto`, il `meta theme-color` e il `meta name="color-scheme"` (dice al browser che tela usare prima del CSS). Espone
  `window.etonAspetto = { attuale(), scegli(nome) }`: `scegli` ignora i nomi sconosciuti, applica subito, poi salva in un `try/catch` suo: se la memoria è negata l'aspetto cambia lo stesso.
- `index.html`: `<html lang="it" data-aspetto="colori">`; `interactive-widget=resizes-content` nel viewport; i due meta (theme-color `#FFF6DB`, color-scheme `light`) PRIMA dello script e lo
  script dopo `<base>` e prima del primo foglio di stile; via il preload di Plex Mono col suo commento; aggiungi `<script type="module" src="js/tastiera.js"></script>` accanto a
  `pannelli.js`; aggiorna il commento del theme-color. Non toccare lo script del rimbalzo, l'importmap e il service worker.
- `404.html`: solo `<style>html{background:#FFF6DB}</style>` prima dello script, con una riga di commento. `manifest.webmanifest`: i due colori `#FFF6DB`.
- `Services/Aspetto.cs`: sul modello di `Services/UltimaCarta.cs` (IJSInProcessRuntime, `Diagnostica.ErroreGestito`, non lancia mai). `string Attuale()` (ripiego `"colori"`) e
  `void Scegli(string nome)`: chiamano `etonAspetto.attuale` e `etonAspetto.scegli`. Nessuna validazione doppia: la fa lo script. Il commento di classe dice che NON si cancella
  all'uscita, a differenza di `UltimaCarta`. Registrato in `Program.cs` accanto a `UltimaCarta` (riga 30), stessa forma.

## Sfondo neurale
Riscrivi il disegno come nella pagina approvata (righe 844-1045): stessi numeri, `clearRect`, niente vignetta, niente luce additiva, 30 fotogrammi, dpr massimo 1.5. Resta modulo ES con
`export function avvia(tela)` che ritorna `{ ferma() }` (il contratto con `SfondoNeurale.razor`), e `ferma` stacca TUTTI gli ascoltatori. Tinte da `--neurale-tinta` e
`--neurale-impulso` di `:root`, rilette quando cambia `data-aspetto` con un `MutationObserver` su `documentElement` (filtro sull'attributo), disconnesso in `ferma`. Il valore di ripiego
di un colore illeggibile è `--testo-tenue`, non un colore a mano. Tieni ciò che il file di oggi fa per robustezza e la pagina no (contesto 2D assente, misure a zero, tela staccata). Il
canvas ha un generatore di numeri con seme nella pagina: copialo. CSS e commenti di `SfondoNeurale`: via i riferimenti al nero.

## Tastiera (pagina, righe 1605-1750: solo la misura, non la tastiera finta, non Invio, non le regole di una pagina)
`js/tastiera.js`, modulo senza esportazioni, ascoltatori unici su `document` come `pannelli.js`. Un punto solo decide: larghezza < 900, il fuoco è in un campo di testo (`input` di testo e `textarea`, non
checkbox, radio, date, month, range, file, color, button…), e `k > 80` da `visualViewport` (con `scale === 1`), oppure `alto massimo - h > 120`, oppure `h < 560`. Accende `con-tastiera` su `body`; scrive
`--tastiera` e `--alto-visibile` su `<html>` solo con `k > 80`, altrimenti le toglie.
- **Finché un dito è giù non cambia niente**: `pointerdown` in cattura mette giù; si rialza con `pointerup`, `touchend`, `touchcancel`; `pointercancel` conta solo se non è `touch` (uno scorrimento lo manda col
  dito ancora giù). Con più dita si rialza solo quando non ne resta nessuno (`touches.length`). Dopo: misura a 120ms. Lo stesso dopo `focusout`.
- Si misura anche su `focusin`, `resize`, `visualViewport` `resize` e `scroll`. All'accensione, o cambiando campo a tastiera aperta, il campo va in vista
  (`closest(".campo, .scelta") ?? campo`, `scrollIntoView({ block: "nearest" })`), se non è già visibile per intero; mai con un dito giù.
- `pannelli.js` resta com'è e deve continuare a valere: leggilo (il suo `mostraEsito` usa già `visualViewport`).
- Un campo che sparisce col fuoco dentro (Blazor chiude il pannello) non manda sempre `focusout`: la classe non deve restare accesa. Copri il caso senza un timer continuo.

BUDGET: `aspetto.js` sotto 45 righe, `tastiera.js` sotto 90, `Aspetto.cs` sotto 55; un solo tipo nuovo (`Aspetto`); nessuna astrazione oltre.
