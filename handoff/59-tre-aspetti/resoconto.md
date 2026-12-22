UNITÀ: 59 — ESITO: FATTO

GATE: mcp__synapse__test → test: 0 failed, 1139 passed, 0 skipped (dopo l'ultima correzione, stesso codice del commit)

COMMIT: 2aca8504c88839476327d324c237dda14762a910 su `main`, locale, non pubblicato.

FATTO per codice e test. **Nessuno ha ancora visto il risultato in un browser**: i passi sono in `SCOSTAMENTI`, «Prova nel browser».

## TOCCATI

`Eton.Tests/AspettiTests.cs` +166/−0 · `Layout/MainLayout.razor.css` +1/−1 · `Layout/VetrinaLayout.razor.css` +2/−12 · `Pages/Benvenuto.razor.css` +17/−127 · `Pages/Privacy.razor` +6/−4 ·
`Pages/Privacy.razor.css` +9/−14 · `Pages/Profile.razor` +4/−1 · `Pages/Profile.razor.css` +4/−14 · `Program.cs` +1/−0 · `Services/Aspetto.cs` +42/−0 · `Shared/CampoInput.razor` +1/−1 ·
`Shared/ChipFiltro.razor.css` +30/−35 · `Shared/Cifra.razor.css` +1/−1 · `Shared/ConfermaAzione.razor` +25/−14 · `Shared/ConfermaAzione.razor.css` +10/−14 · `Shared/DettaglioSpesa.razor.css` (48 righe) ·
`Shared/Griglia.razor.css` +10/−14 · `Shared/Icona.razor` +6/−1 · `Shared/InvitoPrimiPassi.razor.css` +2/−2 · `Shared/Navigazione.razor.css` +1/−1 · `Shared/NavigazioneSpese.razor.css` +5/−9 ·
`Shared/NuovaChiaveAgente.razor.css` +4/−5 · otto `Shared/Pannello*.razor` (via la rotella dal pulsante) · `Shared/PannelloAllineamento.razor.css` +1/−1 · `Shared/PannelloPrimiPassi.razor.css` +0/−1 ·
`Shared/Richiudibile.razor.css` +18/−19 · `Shared/RiepilogoPeriodo.razor.css` +6/−6 · `Shared/SceltaAspetto.razor` +40/−0 · `Shared/SceltaAspetto.razor.css` +69/−0 · `Shared/SezioneAgenti.razor.css` +0/−4 ·
`Shared/SfondoNeurale.razor` e `.css` +1/−1 ciascuno · `Shared/Tutorial.razor.css` +3/−3 · `Shared/VotoInput.razor` +1/−1 · `wwwroot/404.html` +2/−0 · `wwwroot/css/app.css` (2101 righe) ·
`wwwroot/index.html` +10/−12 · `wwwroot/js/aspetto.js` +34/−0 · `wwwroot/js/grafo-spazio.js` +4/−3 · `wwwroot/js/sfondo-neurale.js` +78/−178 · `wwwroot/js/tastiera.js` +72/−0 ·
`wwwroot/manifest.webmanifest` +2/−2 · gli otto brief e il comune in `handoff/59-tre-aspetti/`.

## REVIEW

    review: B — avvio, script, servizio (brief 1, 3)
      bug-hunter      RILIEVI: 1
      conformity      RILIEVI: 0
      threat-hunter   RILIEVI: 0
      backend-expert  RILIEVI: 4
      test rosso      Nessun_colore_a_mano_nei_componenti_comuni: Colori scritti a mano: wwwroot/css/app.css:663, wwwroot/css/app.css:664, …
      test rosso      I_tre_aspetti_definiscono_le_stesse_variabili: In app.css manca il blocco .ant-luce, :root[data-aspetto="luce"]
      test rosso      L_app_parte_con_Colori: In app.css manca il blocco .ant-colori, :root[data-aspetto="colori"]
      test rosso      Il_colore_della_barra_del_browser_e_lo_sfondo_dell_aspetto: File non trovato: wwwroot/js/aspetto.js
      test rosso      L_aspetto_si_decide_prima_del_foglio_di_stile: index.html non carica js/aspetto.js con uno script classico e senza attributi
      checker         VERDETTI: fondati 1 (BH1 sul codice di prima) · infondati 0 · fuori scope 0 · non verificabili 0
                      in modo fix: risolti 4 · non risolti 0 · non verificabili 0
                      ROSSO: confermati 5 · non confermati 0 · non verificabili 0

    review: A+C — foglio di stile e componenti (brief 2, 4, 5)
      bug-hunter      RILIEVI: 2   (foglio di stile)
      bug-hunter      RILIEVI: 3   (componenti)
                      NON VERIFICABILE — per live-testing/ui-critic: `.rich-sezione` ora ha un fondo `--sfondo` ma nessuno spazio laterale
      conformity      RILIEVI: 8
                      NON VERIFICABILE — per live-testing/ui-critic: resa di «Annulla» nelle conferme dentro le schede e spazio della textarea della nota a tastiera aperta.
      threat-hunter   RILIEVI: 0
      backend-expert  RILIEVI: 5
      checker         VERDETTI: fondati 13 · infondati 0 · fuori scope 0 · non verificabili 0
                      FIX: risolti 16 · non risolti 2 · non verificabili 0

    review: correzioni (brief 6, 7 e tre ritocchi a app.css) — 13 files changed, 260 insertions(+), 219 deletions(-)
      bug-hunter      RILIEVI: 1
                      NON VERIFICABILE — per live-testing/ui-critic: `.rich-sezione` ora ha `position: relative` e un'ombra di fondo di circa 15-20px
      conformity      RILIEVI: 5
      threat-hunter   RILIEVI: 0
      backend-expert  RILIEVI: 4
      checker         VERDETTI: fondati 6 · infondati 0 · fuori scope 0 · non verificabili 0
                      FIX: risolti 5 · non risolti 0 · non verificabili 0

    review: ultime correzioni (brief 8) — 4 files changed, 19 insertions(+), 8 deletions(-)
      revisori        non lanciati: su richiesta del capo (v. SCOSTAMENTI); le righe corrette le ha verificate il checker, voce qui sopra

`Ogni_variabile_usata_esiste` è un test di caratterizzazione: passava già.

## CONTRATTI

- `wwwroot/css/app.css:123-124, 164-165, 205-206`: `.ant-luce, :root[data-aspetto="luce"]`, idem `sera` e `colori`, 37 variabili ciascuno coi valori della pagina approvata. `.ant-*` colora le anteprime.
- `wwwroot/index.html:2`: `<html lang="it" data-aspetto="colori">`. Chiave del dispositivo: `eton.aspetto`.
- `wwwroot/js/aspetto.js:22`: `window.etonAspetto = { attuale, scegli(nome) }`.
- `Services/Aspetto.cs`: `public string Attuale()` e `public void Scegli(string nome)`, registrato in `Program.cs:31`.
- `wwwroot/js/tastiera.js`: `body.con-tastiera`; a tastiera sovrapposta anche `--tastiera` e `--alto-visibile` su `<html>`. **60 e 61 usano questa classe e non ne creano un'altra.**
- Classi e misure nuove per 60 e 61: `.conferma` (app.css:802), `.tessera`, `--sopra-nav`, `--sopra-tasto`, `--tasto-alto` (59-61), `--durata-pannello`, `--raggio-pannello`, `--nav-larga: 264px`.
- I nomi vecchi delle variabili sono alias in `:root`: si tolgono quando 60 e 61 hanno finito. Un alias si risolve sulla radice, quindi dentro `.ant-*` prende i colori dell'aspetto della pagina.

## ADJUDICA

- bug-hunter BH1: fondato → corretto — `offsetTop` spegneva «tastiera aperta» su iOS quando la vista scorre — `const ridotta = vista?.scale === 1 ? Math.round(altezza - vista.height) : 0;`
  verificato: risolto — wwwroot/js/tastiera.js:20
- backend-expert BE1: fondato → corretto — condizione illeggibile, ora tre nomi — `const copre = ridotta > 80;`
  verificato: risolto — tastiera.js:13,21-23
- backend-expert BE2: fondato → corretto — variabile `era` ridondante — `if (su && campo !== attivo)`
  verificato: risolto — tastiera.js:34
- backend-expert BE3: fuori scope — TIPO progetto: quarta registrazione con lo stesso cast a `IJSInProcessRuntime` — `Program.cs:31`
- backend-expert BE4: fondato → corretto — stato duplicato — `attuale: () => document.documentElement.dataset.aspetto,`
  verificato: risolto — aspetto.js:25
- bug-hunter BH2: fondato → corretto — pulsante spento col puntatore sopra illeggibile proprio mentre dice «Salvo…» — `.btn.primario:where(:not(:disabled, a:not([href]))):hover`
  verificato: risolto — app.css:797
- bug-hunter BH3: fondato → corretto — «Annulla» senza fondo visibile nelle schede — `.conferma .btn:where(:not(.primario, .rosso)),`
  verificato: risolto — app.css:814
- bug-hunter BH4: fondato → corretto — nomi del grafo grigi illeggibili sui fondi chiari — `ctx.fillStyle = rgba(grigioNomi, (.85 + el.caldo * .15) * vCose);`
  verificato: risolto — grafo-spazio.js:408
- bug-hunter BH5: fondato → corretto — l'informativa taceva le guide già viste — `Restano invece, finché non cancelli i dati del sito dal browser, …`
  verificato: risolto — Privacy.razor:34
- bug-hunter BH6: fondato → corretto — il test non guardava `color-scheme` — `script.Index > schema`
  verificato: risolto — AspettiTests.cs:75
- conformity CC1: fondato → corretto — testo di base a 16px — `body { font-size: var(--t-md); }`
  verificato: risolto — app.css:298
- conformity CC2: fondato → corretto — pulsanti fuori dal riquadro della conferma — `<div class="conferma">`
  verificato: risolto — ConfermaAzione.razor:85
- conformity CC3: fondato → corretto — etichette dei campi — `font-size: var(--t-sm);`
  verificato: risolto — app.css:413
- conformity CC4: fondato → corretto — bersagli sotto 48px — `height: var(--tocco);`
  verificato: risolto — ChipFiltro.razor.css:9
- conformity CC5: fondato → corretto — importo, nota e testata a tastiera aperta — `body.con-tastiera input.importo-spesa { min-height: 54px; … }`
  verificato: risolto — app.css:2878
- conformity CC6: fondato → corretto in due giri — misure dei pannelli e del dettaglio — `padding: 0 20px var(--s3);`
  verificato: risolto — Shared/DettaglioSpesa.razor.css:53
- conformity CC7: fondato → corretto — centesimi a 12px — `.dec { font-size: max(13px, var(--decimali)); }`
  verificato: risolto — Cifra.razor.css:1
- conformity CC8: fondato → corretto — scarti minori, interruttore a leva compreso — `padding: 0 var(--s5);`
  verificato: risolto — app.css:2191
- backend-expert BE5: fondato → corretto in due giri — distanze dal fondo ripetute — `min-height: var(--tasto-alto);`
  verificato: risolto — app.css:2672
- backend-expert BE6: fondato → corretto — durata e raggio dei pannelli — `transition: transform var(--durata-pannello) var(--moto), …`
  verificato: risolto — app.css:2550
- backend-expert BE7: fondato → corretto nella forma minima — ordine del foglio — `.riempimento.oltre { background: var(--errore); }`
  verificato: risolto (forma minima) — app.css:2030
- backend-expert BE8: fondato → corretto — avviso in basso scritto tre volte — `#blazor-error-ui, #aggiornamento-pwa, .avviso-scomparsa`
  verificato: risolto — app.css:515-517
- backend-expert BE9: fondato → corretto — ricerca dei colori nel test — `trovati.AddRange(Regex.Matches(testo, …`
  verificato: risolto — AspettiTests.cs:96
- bug-hunter BH7: fondato → corretto — la leva spariva col contrasto elevato di Windows — `appearance: auto;`
  verificato: risolto — wwwroot/css/app.css:1199
- conformity CC9: fondato → corretto — «Voto» più piccolo di «Commento» nella recensione — `<label class="etichetta-campo" for="@idCursore">Voto</label>`
  verificato: risolto — Shared/VotoInput.razor:4
- conformity CC12: fondato → corretto — un 56px rimasto a mano — `calc(var(--tasto-alto) + var(--s5) + var(--s4))`
  verificato: risolto — wwwroot/css/app.css:2750
- backend-expert BE13: fondato → corretto — stessa riga di CC12
  verificato: risolto — wwwroot/css/app.css:2750
- conformity CC10, CC11, CC13 e backend-expert BE10, BE11, BE12: v. le righe qui sotto
- conformity CC10: fondato → non corretto (residuo) — `.conferma-elimina { margin: 0 }` ripete `.conferma p`
- conformity CC11: fondato → non corretto (residuo) — `.etichetta-campo` ridefinita dopo la regola unita
- conformity CC13: fondato → non corretto (residuo) — `.rich-sezione` riscrive il velo comune
- backend-expert BE10: fondato → non corretto (residuo) — guardia sull'hover ridondante in tre regole su quattro
- backend-expert BE11: fondato → non corretto (residuo) — il testo della conferma è in tre fogli
- backend-expert BE12: fondato → non corretto (residuo) — stessa cosa di CC11

Nessun rilievo infondato, quindi nessun campione da riaprire.

## FUORI SCOPE

Residui di sola pulizia, senza effetto su ciò che si vede (da portare nei mandati successivi, come chiesto dal capo):
1. `app.css:788, 792, 797`: togliere `:where(:not(:disabled, …))`; serve solo a 819 (`.conferma-coppia .btn.rosso`), perché lo spento `.btn.btn:is(…)` vince già.
2. Conferma: togliere `.conferma-perdita`, `.conferma-elimina` e `.conferma p + p`; riunire `.conferma .conferma-coppia` (app.css:811 e `ConfermaAzione.razor.css`); il Profilo può passare `Perdita` invece di `Avvertenza`;
   il commento «resterebbe senza stile» in `ConfermaAzione.razor:25-29` non è più vero.
3. `app.css:395-417`: dichiarare `.etichetta-campo` una volta sola e correggere il commento «stesso aspetto».
4. `Shared/Richiudibile.razor.css:64`: portare `.rich-sezione` nel selettore comune di `app.css:713-719` (raggio 8px).

Altro, trovato e non toccato:
5. BE3, decisione di progetto: le quattro registrazioni di `Program.cs` che ripetono il cast a `IJSInProcessRuntime` potrebbero diventare una.
6. L'aiuto del Profilo dice che eliminare l'account cancella «tutto, su ogni dispositivo», ma l'aspetto scelto e il segno delle guide restano nel browser. Testo fuori dal mandato.
7. L'informativa non nomina `eton.rotta-richiesta` (la pagina chiesta prima dell'accesso, sparisce con la scheda). Era già così.
8. I due caratteri `plex-mono-*.woff2` e la loro licenza in `wwwroot/fonts/` non li usa più nessuno: cancellarli lo decide l'utente.

### Cosa resta da rifare, file per file (base di 60 e 61)

**Area spese (60)**
- `Shared/NavigazioneSpese.razor`: cinque pillole che vanno a capo, la guida ne vuole tre.
- `Shared/ChipFiltro.razor`: filtri non ancora raccolti in «Cerca o filtra».
- `Shared/RiepilogoPeriodo.razor`: tre schede invece di un blocco su `--tinta-spese`, cifre a `--t-lg` invece di `--t-xl`.
- `Shared/DettaglioSpesa.razor.css`: larghezza 424px invece di 480: a 900px di finestra resterebbero 140px alla lista, va cambiato insieme a `Pages/Spese.razor.css`.
- `Shared/Griglia.razor.css`: resa provvisoria, righe da 38px. `Shared/PannelloAllineamento.razor`, `Shared/SchedaCarta.razor`: righe da 44px.
- `Pages/Budget.razor.css:35`: centesimi ancora a 12px. `Pages/Spese*.razor.css`, `SpeseTabella`: nomi vecchi (`--accento*`, superfici).
- `Pages/Ricorrenti` e `Pages/Home`: usano ancora `--f-num`. `.stato-pill` è verde anche per stati neutri: da guardare.
- `Shared/Richiudibile.razor.css`: spazi interni.

**Resto dell'app (61)**
- `Pages/Profile.razor`: mancano foto e frase in testa; collegamenti ed «Elimina» fuori da una scheda. `Pages/Privacy.razor`: testo senza scheda.
- `Pages/Benvenuto.razor.css`: cambiati solo i colori; restano alias vecchi, `--s8`, `--t-base`, `.occhiello` sfumato, opacità .6 al posto dello spento. Il grafo è della 65: la polvere usa ancora il grigio fisso.
- `Shared/InvitoPrimiPassi`, `PannelloPrimiPassi`, `SezioneAgenti`: margini di prima. `Shared/RecensioniElemento.razor:66`: commento «alone verde».
- `Pages/Categorie.razor:109` e `Pages/SpaceDetail.razor:103`: «Salva» fisso, senza «Salvo…».
- Telefono: pannello «Altro», fascia in alto, «Ti aiuto io», `enterkeyhint`, larghezze di pagina. `.testa-registro` senza fondo sfumato.
- A lavoro finito: togliere gli alias vecchi da `:root`.

## SCOSTAMENTI

**§7 da fare, al capo.** `live-testing` e `ui-critic` non lanciati, come da mandato.

### Prova nel browser

Riavviare il server di sviluppo prima di cominciare. Per ogni aspetto, a 390 e a 1280 px.

1. **Prima apertura**, senza `eton.aspetto` nei dati del sito: Colori. Fondo crema dal primo istante, mai nero, bianco o altro colore; barra del browser crema.
2. **Profilo → «Aspetto»**: tre tessere con anteprima, ognuna coi suoi colori; «In uso» solo sulla scelta. Un tocco su Sera cambia subito pagina, menu, sfondo animato e barra del browser, senza «Salva» e senza ricaricare. Lo stesso con Luce e Colori.
3. **Tastiera sul blocco**: Tab entra una volta sola, le frecce cambiano scelta e aspetto, Tab esce. Contorno del fuoco sempre visibile. Il lettore di schermo dice nome e «selezionato».
4. **Apertura a freddo** in Luce, Sera e Colori: scegliere, chiudere la scheda, riaprire. Nessun lampo di un altro aspetto, neppure nella schermata di caricamento. Ripetere da icona sul telefono: lì il primo schermo del sistema è sempre crema (il manifest non cambia), poi l'aspetto scelto.
5. **Resta la scelta**: «Esci» e nuovo accesso, l'aspetto è lo stesso. Con un valore inventato in `eton.aspetto`: Colori, e l'app parte.
6. **Giro delle pagine** (Home, Note, Collezioni, un elemento, Spese, Tabella, Budget, Ricorrenti, Categorie, Carte, Spazi, Profilo, Informativa, Benvenuto): in ogni aspetto tutto si legge, nessun testo chiaro su chiaro o scuro su scuro, nessuno scorrimento di lato a 390 px. Resa imperfetta ammessa.
7. **Pannello con un campo in basso, telefono**: «Segna spesa», toccare la nota o l'ultimo campo. La tastiera sale, il campo resta in vista, «Salva» resta raggiungibile, barra in basso e tasto «Segna» spariscono. Toccare «Salva» a tastiera aperta: il primo tocco funziona, niente si sposta sotto il dito. Chiusa la tastiera torna tutto. Provare anche su iPhone, se c'è.
8. **Nota lunga** sul telefono: scrivere in fondo, la riga che si scrive resta visibile e la pagina non salta.
9. **Attesa**: salvando una spesa il pulsante è spento, dice «Salvo…» e si legge col puntatore sopra.
10. **Conferme**: «Elimina» in una scheda (Budget, chiave agente) e nel Profilo, **premendo solo «Annulla»**: riquadro tenue che contiene domanda e pulsanti, «Annulla» si vede come pulsante, il fuoco è su «Annulla».
11. **Interruttori** («Voto al buio», «Fa da fondo»): leva 52×32, acceso, spento e disattivato si distinguono; Spazio la cambia. Col contrasto elevato di Windows torna la casella normale.
12. **Da guardare**: sezioni richiudibili in Ricorrenti e Budget (il fondo sfumato non copre testo o pulsanti vicini); nomi nel grafo di Benvenuto leggibili nei tre aspetti; sullo sfondo, nessun salto quando la barra degli indirizzi di Android compare o sparisce.
13. **Scenario tastiera**, Tab e Maiusc+Tab su Profilo, Home e pannello «Segna spesa»: ordine sensato, fuoco sempre visibile, il contenuto non si sposta quando cambia il fuoco.

### Differenze dal mandato

- **File fuori perimetro**: `wwwroot/404.html` (solo il fondo crema, senza il quale lampeggia bianco passando di lì) e `Pages/Privacy.razor.css` (serviva all'informativa). `Pages/Benvenuto.razor.css`: solo colori, con la caduta degli effetti legati al nero.
- `tastiera.js` si scosta dalla pagina approvata (righe 1640-1641): non usa `offsetTop`, che su iOS spegneva lo stato a tastiera aperta.
- `viewport` ora ha `interactive-widget=resizes-content`.
- Brief 2, 4 e 5 revisionati insieme, con due `bug-hunter`: foglio e componenti si leggono solo insieme. Il brief 1 è un giro di soli test.
- Il primo `implementer` (soli test) è partito prima della rilettura di `protocollo.md`, fatta subito dopo.
- Messaggio di `local_60dd27d5-940a-47dc-9bd1-5ab5e7cc403c` arrivato durante il giro di correzioni (verbatim): «Dal coordinatore: questo è l'ultimo giro di correzioni della 59, poi test, commit e resoconto. L'utente ha fretta e 60 e 61 aspettano il tuo commit. Dopo il brief finale niente terzo giro di revisori:
  basta la verifica prevista dal protocollo sulle righe corrette. I rilievi che non cambiano comportamento, aspetto o sicurezza, se non sono già in lavorazione, scrivili nel resoconto come residui: li porto io nei mandati successivi. Un difetto vero si corregge comunque.» Applicato: brief 8 senza revisori, sei rilievi lasciati come residui.
- **Budget**: 0,6 M tok_eq quasi certamente superati, spesa non misurata qui: il reale lo dà `misure.ps1`.

DECISIONI DELL'UTENTE QUI: nessuna

## DA RATIFICARE

- Il carattere a spaziatura fissa è sparito anche dalla scrittura delle note e dai blocchi di codice: ora è tutto Inter. Raccomandazione: tenerlo, è ciò che dice la guida. Si annulla ridando un carattere fisso a `.corpo-nota` e `.markdown code`.

## SEGNALAZIONI

nessuna nuova. All'avvio il PC segnalava, per l'utente: il plugin `piano-banda@mods-locali` mai approvato, quattro segnalazioni di configurazione aperte, `~/.claude` con modifiche non committate da 10 giorni.

NOTE: un-alias-di-root-che-punta-a-una-variabi-ccf8771f, ombra-vale-none-in-sera-e-colori-in-una--e5f0701d (salvate solo su questo PC)
