# Brief 6 — correzioni dopo la revisione: `wwwroot/css/app.css` (solo questo file)

Valgono `brief-comune.md` e il brief 2. Numeri di riga di adesso. Pagina = `docs/direzione-visiva.html` (mai la riga 15).

1. **Hover su pulsante spento** (riga 784, BH): `.btn.primario:hover` batte `.btn:disabled` sul fondo → testo illeggibile mentre dice «Salvo…». Tutti gli hover e l'`:active` dei pulsanti
   valgono solo da accesi: raccogli la condizione in un `:where(:not(:disabled, a:not([href])))` o equivalente, e verifica che lo spento vinca su `.primario`, `.rosso`, `[aria-pressed]`, conferma, e sull'hover di ognuno.
2. **Conferma** (riga 790): nuova classe `.conferma` coi valori della pagina riga 298 (padding `--s4`, `--raggio-m`, fondo `--errore-tenue`, le azioni a `--s3`; `flex-basis: 100%`). Il fondo `--scheda` per il pulsante secondario vale
   solo in `.conferma` e `.errore`; in `.conferma-coppia` da sola il secondario resta `--premi-tenue`. Dentro `.conferma` `.azione-distruttiva` non ha margine automatico. Il markup lo mette il brief 7:
   `<div class="conferma"><p>…</p><span class="conferma-coppia azione-distruttiva">…</span></div>`.
3. **Testo di base**: `body` a `var(--t-md)`, `html` resta 16px (il rem). Campi, `.dato` e i testi oggi a `--t-base` (righe 428, 874, 1073, 1760) a `--t-md`. `--t-base` resta come nome di prima, perché lo usa Benvenuto.
4. **Etichetta del campo**: `.etichetta-campo` (e `label.campo` col suo nome) `--t-sm`, 600, `--testo`, 6px sotto; `.etichetta-piccola` resta com'è. La parte «facoltativo», se il markup la distingue, 400 e `--testo-tenue`.
5. **Tocco**: `--alt-pillola: 48px`; niente altezze sotto `--tocco` per ciò che si preme in questo file (cerca 44px, 40px, 36px, 32px: correggi dove è un bersaglio, lascia dove è un disegno).
6. **Importo**: `.importo-spesa` 2.5rem/700/`-.04em` (pagina 293); con tastiera 1.75rem in 54px (pagina 364-371); sotto `body.con-tastiera` anche la casella della nota (`max-height: calc(var(--alto-visibile, 100dvh) - 190px)`, `min-height` ridotta) e
   `.intestazione.solo-stretto` nascosta. Attento: la testata nascosta non deve far sparire il campo che ha il fuoco (se dentro c'è un campo, `:not(:focus-within)`).
7. **Pannelli**: titolo 1.375rem, margini laterali 20px (pagina 329-330). `--durata-pannello: .34s` e `--raggio-pannello: 28px` in `:root`, usate qui (e dal brief 7 in `DettaglioSpesa.razor.css`). Il ritardo di `visibility` usa la stessa variabile.
8. **Decimali**: `--decimali: .72em`.
9. **Distanze dal fondo**: in `:root` `--tasto-alto: 56px`, `--sopra-nav: calc(var(--nav-h) + env(safe-area-inset-bottom, 0px))`, `--sopra-tasto: calc(var(--sopra-nav) + var(--s3) + var(--tasto-alto))`; le dieci espressioni che le ripetono le usano. Da 900px la barra in
   basso non c'è: le regole di quel blocco restano giuste. `Layout/MainLayout.razor.css:4` lo cambia il brief 7.
10. **Scarti minori** (pagina alla riga indicata): pastiglia padding `--s5` (166); colonna senza ombra (133), icone in colonna 22px (137); `.vuoto` a sinistra con padding `--s2 0 --s3` (191); `.btn.rosso` senza cambio di fondo al passaggio (160); **interruttore come leva** (296) col markup di oggi: la
    casella `input[type=checkbox]` in `.interruttore` diventa la leva con `appearance: none` (52×32, pallino in `::before`), stati acceso, spento/disabled e fuoco; senza riquadro attorno.
11. **Avviso in basso**: le sette dichiarazioni comuni a `#blazor-error-ui`, `#aggiornamento-pwa`, `.avviso-scomparsa` in un selettore unito.
12. **Ordine del foglio**: sposta `.tessera` accanto alle scelte/interruttori, `.btn.pieno` fra i pulsanti, `.riempimento.oltre` accanto a `.riempimento`; correggi il commento di riga 2182 («chiude il file» non è vero). Niente altri spostamenti.
13. La somma di `.pagina-entra` e dell'ingresso a scaglioni: se le schede sono dentro un contenitore che già entra, l'ingresso della pagina non sposta anche lui (solo opacità), conservando `overflow-x: clip` nei fotogrammi.

Niente build né test, niente git. Alla fine: graffe bilanciate, `var()` tutte dichiarate, nessun `--ombra` in un elenco, nessuna regola di fuoco che cambia misure.
