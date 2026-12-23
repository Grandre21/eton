# Brief 12 — testate, pulsanti spenti, tabella, interruttore, testi piccoli

Leggi prima `brief-comune.md` nella stessa cartella (vincoli e valori). Dove dice chi possiede `app.css`, qui vale questo: `app.css` è tuo.
PROGETTO: nessuno · SPECIFICA-UI: guida approvata il 2026-12-22 | docs/direzione-visiva.md · WCAG: 2.1 AA

File tuoi, e solo questi: `wwwroot/css/app.css`, `Shared/TestataPagina.razor`, `Shared/Griglia.razor.css`, `Pages/Spese.razor`,
`Pages/Spese.razor.css`, `Pages/SpeseTabella.razor`, `Pages/SpeseTabella.razor.css`.
Niente build, test, git, browser. Nessun file nuovo. Commenti brevi, solo il perché. Un altro implementer lavora in parallelo su altri file.

## 1. Testata: i pulsanti vanno a capo prima del titolo
Oggi `.testata-riga` è un flex senza `wrap` e `.testata-azione` è `flex: none`: con tre pulsanti a 900px il titolo scende a larghezza 0.
- `TestataPagina.razor`: `<h1>` e il pulsante `aiuto-apri` vanno dentro `<div class="testata-titolo">`, primo figlio di `.testata-riga`; `.testata-azione` resta suo fratello.
- `app.css` (~1104-1161):
  - `.testata-riga { display: flex; flex-wrap: wrap; align-items: flex-start; gap: var(--s4) var(--s3); }`
  - `.testata-titolo { display: flex; align-items: flex-start; gap: var(--s3); min-width: 0; }` (si restringe solo quando è da solo sulla riga)
  - `.testata h1` resta com'è.
  - `.aiuto-apri, .testata-azione`: `flex: none` resta solo a `.aiuto-apri`; `align-self` e `margin-block` restano a entrambi.
  - `.testata-azione { display: flex; flex-wrap: wrap; justify-content: flex-end; align-items: center; gap: var(--s2); max-width: 100%; margin-left: auto; }`
  - Sotto 900px, dove `.segna-largo` è nascosto, un'azione che ha solo quello (o niente) non deve aprire una riga vuota: in un `@media (max-width: 899.98px)`, `.testata-azione:not(:has(> :not(.segna-largo))) { display: none; }`.
  - Il commento sopra `.aiuto-apri, .testata-azione` resta vero o si corregge dove non lo è più; quello sopra `.testata-riga` dice che l'azione va a capo prima del titolo. Il commento a ~1099 nomina un «ramo max-width: 26rem»: `--corpo-titolo` è ridichiarato solo alla riga 118; correggi il rimando.
- `Pages/Spese.razor:18`: via il `<div class="testa-azioni">` (i figli salgono di un livello) e via `.testa-azioni` dal suo `.razor.css`.
- `Pages/SpeseTabella.razor`: dentro `<Azione>` via il `<div class="azioni">`; `<div class="tabella-larga">` attorno al Tutorial resta.

## 2. «Salvo…» illeggibile appena si preme
Misurato: fondo ancora `--premi`, testo già `--testo-tenue` (1,1:1). La regola `.btn.btn:is(:disabled, a:not([href]))` (~915) vince già su
passaggio e pressione: il difetto è che `.btn` ha `transition: background-color var(--breve)` mentre il colore del testo cambia subito.
Aggiungi `transition: none;` a quella regola, col perché in una riga nel commento sopra. Non cambiare i selettori.
Poi controlla in `app.css`, `Shared/*.razor.css` e `Pages/*.razor.css` che nessun altro selettore `.btn…` con fondo, colore, ombra o transform
batta quella regola (specificità 0-3-1) senza un `:where(:not(:disabled…))`: riportane l'esito in NOTE, coi selettori guardati. Se ne trovi uno
in un file tuo, correggilo.

## 3. Tabella: la pagina non scorre mai di lato
`Griglia.razor.css`, `.tabella-box`: il contenuto è largo circa 667px, e lo spazio è 608 a 640px e 572 a 900px (la barra laterale ne prende 264).
Aggiungi in fondo al file `@media (max-width: 1099.98px)` con
`.tabella-box { width: auto; overflow-x: auto; }` e `.griglia th, .griglia td { padding-inline: 6px; }` (`.griglia .griglia-casella` ha padding 0 e deve tenerlo).
Aggiorna il commento sopra `.tabella-box`: da 1100px nessun overflow, perché la testata resti attaccata in alto; sotto, scorre il riquadro e la testata non si attacca.

## 4. Interruttore Elenco/Tabella: una regola sola
Sposta in `app.css` (con le regole dell'area spese in fondo) il blocco `.interruttore-vista` di `Pages/Spese.razor.css` (~46-76: nascosto sotto
640px, `a` con padding `0 var(--s3)`), identico, e toglilo da entrambi i `.razor.css`, col suo commento. Il markup non cambia.

## 5. Testi piccoli mai sotto 13px
Accanto alle regole base di testo in `app.css` (dopo `a { color: … }`, ~368): `small { font-size: var(--t-xs); }`, col perché: di suo il browser
usa `smaller`, che dentro `--t-sm` fa 12,5px. Le regole più specifiche che danno già un `font-size` ai loro `small` restano.

Consegna: FATTO / DEVIAZIONI / VERIFICA (rileggi ogni punto toccato) / NOTE.
