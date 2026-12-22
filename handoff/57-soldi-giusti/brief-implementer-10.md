# Brief 10 — `mostraEsito`: anche la cima è quella visibile (BH1)

PROGETTO: nessuno. FILE: `wwwroot/js/pannelli.js`. NON TOCCARE altro.

In `mostraEsito` (~94-106) il fondo tiene conto di `visualViewport`, la cima no: con la visuale spostata (Safari iOS con la tastiera, zoom a due dita) il campo attivo può finire sopra la
parte visibile. Aggiungi accanto a `fondo`:
`const cima = Math.max(area.top, vista ? vista.offsetTop : area.top) + stacco;`
e misura `margine` come `… .getBoundingClientRect().top - cima`. Nient'altro cambia; il commento sopra la funzione resta vero, adattalo solo se serve.

Budget: una riga in più. Nessun build, test, browser, né git che scriva. Ritorno: FATTO / DEVIAZIONI / VERIFICA / NOTE.
