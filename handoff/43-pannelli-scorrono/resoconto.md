UNITÀ: 43 — ESITO: FATTO

Il codice è finito e i test sono verdi. Che i pannelli scorrano davvero, e gli altri effetti nel browser, non è ancora
provato: è il §7 che il mandato affida al capo (elenco in SCOSTAMENTI).

TOCCATI:
- Eton.Tests/PannelliTests.cs (nuovo) → +36/−0
- Pages/Budget.razor → +19/−6
- Shared/PannelloAllineaTutto.razor → +2/−2
- Shared/PannelloAllineamento.razor → +2/−2
- Shared/PannelloCarta.razor → +11/−6
- Shared/PannelloPassaggio.razor → +2/−2
- Shared/PannelloPrimiPassi.razor → +2/−2
- Shared/PannelloSpesa.razor → +2/−2
- Shared/PannelloTrasferimento.razor → +2/−2
- Shared/PannelloValore.razor → +2/−2
- wwwroot/css/app.css → +17/−1
- wwwroot/js/pannelli.js → +19/−0

Cosa cambia:
- D1: il corpo degli otto pannelli è un `div` che scorre, con dentro il `fieldset` che spegne i campi. Vale anche per il
  riquadro degli spiccioli, che era già un `div`. Sotto i 900 px, a pannello aperto, la pagina dietro è bloccata.
- D2: se «Gestisci» non esiste più, il fuoco va su «Mostra/Nascondi le archiviate»; senza archiviate, su «Nuova carta».
- D3: dipendeva dal nostro codice, quindi è corretto. Il fuoco dato da script a una data va sempre sul giorno; ora si
  parte da un elemento temporaneo in fondo al pannello e il Maiusc+Tab lo esegue il browser.

REVIEW:
    review: pannelli (test + correzione, un diff solo)
      bug-hunter      RILIEVI: 0
                      NON VERIFICABILE — per live-testing/ui-critic: che Chromium parta dallo span col fuoco assegnato durante il keydown e che un Maiusc+Tab predefinito entri nel segmento anno della data
                      NON VERIFICABILE — per live-testing/ui-critic: `html { overflow: hidden }` sul telefono: pagina dietro ferma, barra degli indirizzi, iOS Safari
                      NON VERIFICABILE — per live-testing/ui-critic: pannello chiuso scorso in fondo e riaperto: `.pannello-corpo` mantiene lo `scrollTop`, l'etichetta sopra il primo campo potrebbe restare fuori vista
                      NON VERIFICABILE — per live-testing/ui-critic: che il corpo scorra davvero, e che il bordo del focus ai lati dei campi non venga tagliato da `overflow-y:auto`
      conformity      RILIEVI: 2
      threat-hunter   RILIEVI: 0
      backend-expert  RILIEVI: 3
      test rosso      Il_corpo_di_ogni_pannello_scorre_in_un_div_e_non_nel_fieldset: Pannelli il cui corpo non è un div con dentro il fieldset: PannelloAllineamento.razor, PannelloAllineaTutto.razor, PannelloCarta.razor, PannelloPassaggio.razor, PannelloPrimiPassi.razor, PannelloSpesa.razor, PannelloTrasferimento.razor, PannelloValore.razor
      checker         VERDETTI: fondati 2 · infondati 0 · fuori scope 0 · non verificabili 0
                      ROSSO: confermati 1 · non confermati 0 · non verificabili 0
      checker         VERDETTI: risolti 2 · non risolti 0 · non verificabili 0   (sulle due correzioni)

CONTRATTI:
- `[Parameter] public EventCallback OnInvocantePerso { get; set; }` — Shared/PannelloCarta.razor:176
- `private async Task FuocoDopoLaCarta()` — Pages/Budget.razor:741, unico uso a Pages/Budget.razor:295
- Forma del corpo di un pannello: `<div class="pannello-corpo"><fieldset disabled="@occupato">`; la controlla PannelliTests

ADJUDICA:
- conformity CF1: fuori scope — la guida dice solo 92vh, il codice ora ha anche 92dvh; `docs/` è in NON TOCCARE — `max-height: 92dvh;` (wwwroot/css/app.css:2883)
- conformity CF2: fondato → corretto — il numero fisso di pannelli farebbe fallire un nono pannello giusto — `Assert.NotEmpty(file);`
  verificato: risolto — Eton.Tests/PannelliTests.cs:22
- backend-expert BE1: fuori scope — di progetto: il guscio del pannello è copiato in 8 file — `<div class="pannello-corpo"><fieldset disabled="@occupato">`
- backend-expert BE2: fondato → corretto — `eraAperto` scritto in due punti dello stesso metodo — `var appenaChiuso = eraAperto && !Aperto;`
  verificato: risolto — Shared/PannelloCarta.razor:275-276
- backend-expert BE3: fuori scope — di progetto: la ricerca della radice del repo è copiata in 8 classi di test — `for (var dir = new DirectoryInfo(partenza); …)`

FUORI SCOPE:
- CF1: in docs/direzione-visiva.md:186 aggiungere «92dvh dove il browser lo conosce». Una riga, serve il sì di chi può toccare `docs/`.
- BE1 (decisione dell'utente): scrivere una volta sola la cornice dei pannelli (sfondo scuro, testa, «Chiudi», corpo, piede), oggi
  copiata in otto file. Per chi usa Eton non cambia nulla; il prossimo ritocco si farebbe in un posto solo. Raccomandazione:
  sì, ma in un'unità a parte, dopo la prova nel browser.
- BE3 (decisione dell'utente): un aiuto comune ai test che leggono i file del progetto. Raccomandazione: bassa priorità.

GATE: mcp__synapse__test root=G:\Sviluppo\Eton\.unita\43-pannelli-scorrono → test: 0 failed, 855 passed, 0 skipped

SCOSTAMENTI:
- Aggiunto `max-height: 92dvh` dopo `92vh`: con la barra degli indirizzi a vista 92vh supera lo schermo e può coprire «Chiudi».
- Lo stesso ripiego del fuoco copre anche «Elimina la carta», che il mandato non nominava.
- Test e correzione in due brief con un diff solo; il test rosso l'ha lanciato questa sessione, perché gli implementer non compilano.
- Il contenuto dei pannelli non è stato reindentato: avrebbe toccato centinaia di righe senza cambiare nulla.
- Le due correzioni dopo la review sono state verificate dal `checker`, senza un secondo giro di revisori.
- La nota di memoria è rimasta solo su questo PC, non nel commit.
- `live-testing` e `ui-critic` non lanciati qui: §7 al capo. Metro: guida approvata il 2026-12-06, docs/direzione-visiva.md:185-190.
- NON VERIFICABILE, da provare nel browser sul database locale:
  1. A 390×844 e 360×740, col dito e con la rotella: ogni campo degli otto pannelli e del riquadro spiccioli si raggiunge, il piede con «Salva» resta fermo.
  2. La pagina dietro non si muove, anche trascinando testa, piede o sfondo scuro e a fine corsa; chiuso il pannello, torna a scorrere dallo stesso punto.
  3. Tab e Maiusc+Tab portano ogni campo in vista, mai sotto il piede; il bordo del fuoco non è tagliato ai lati.
  4. Pannello scorso fino in fondo, chiuso e riaperto: si riparte con il primo campo e la sua etichetta in vista. Lo stesso passando da un passo all'altro in Primi passi.
  5. Durante il salvataggio i campi sono spenti.
  6. A 900 px e a 1280×800 tutto come prima.
  7. Fuoco dopo «Archivia», «Riattiva» ed «Elimina la carta», con le archiviate mostrate e nascoste.
  8. «Aggiorna il valore» con «Salva» spento: Maiusc+Tab da «Chiudi» entra sull'anno, poi mese e giorno. Se il browser non lo fa, il fuoco va sul giorno come prima.
  9. Il giro completo del fuoco della 41 sugli otto pannelli, compresi Esc e il ritorno sul pulsante di partenza.
  10. Un telefono vero, soprattutto iPhone: blocco della pagina dietro e barra degli indirizzi.

DECISIONI DELL'UTENTE QUI: nessuna

DA RATIFICARE:
- Dopo aver archiviato, riattivato o eliminato una carta il fuoco va sul pulsante delle archiviate, perché dice dove è finita la carta. Raccomandazione: tenerlo; si annulla cambiando una riga in Pages/Budget.razor (`FuocoDopoLaCarta`).

SEGNALAZIONI: nessuna

NOTE: eventcallback-in-onafterrenderasync-ridi-6155d52d
COMMIT: 579b14c0f935b44879da2b62510b02d2036c42dd
