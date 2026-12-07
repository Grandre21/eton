UNITÀ: 09 — ESITO: FATTO
TOCCATI:
- wwwroot/css/app.css → +17/−3 (blocco «sfondo neurale»: --neurale-intensita .24, --neurale-impulso #729842, commento col tetto di luminanza)
- wwwroot/js/sfondo-neurale.js → +174/−76 (disegno «dentro la rete» scelto dall'utente: 320 nodi, camera dentro il volume, nebbia e dissolvenza dei vicini, fili Bézier in 8 fasce, viaggiatori verdi, pulviscolo con parallasse, vignetta, scroll smorzato, resize senza salti; solo source-over)
- docs/direzione-visiva.md → +12/−10 (§5 valori Eton con fonte, paragrafo «Deroga al prototipo», §7 regola 4)
- handoff/09-sfondo-visibile/ → app.md +1, specifica-ui-sly.md +40, brief-implementer-4/5/6.md +80/+25/+33
REVIEW:
review: brief 1 — intensità .4
  bug-hunter      RILIEVI: 1
  threat-hunter   RILIEVI: 0
  conformity      non lanciato — 3 files changed, 9 insertions(+), 4 deletions(-)
  backend-expert  non lanciato — 3 files changed, 9 insertions(+), 4 deletions(-)
                  · 0 create mode · 0 dichiarazioni/endpoint
  checker         VERDETTI: fondati 1 · infondati 0 · fuori scope 0 · non verificabili 0
review: brief 2 — contrasto garantito (correzione di BH1)
  bug-hunter      RILIEVI: 1
                  NON VERIFICABILE — per live-testing/ui-critic: se nel browser lo sfondo a .24 con fili alpha fino a .99 e nodi pieni risulti davvero più visibile senza disturbare il testo piccolo (.testa-registro, occhielli della vetrina).
  conformity      RILIEVI: 1
  threat-hunter   RILIEVI: 0
  backend-expert  non lanciato — cumulativo 3 files changed, 9 insertions(+), 4 deletions(-) → 3 files changed, 44 insertions(+), 26 deletions(-)
                  · 0 create mode · 0 dichiarazioni/endpoint
  checker         VERDETTI: risolti 1 · non risolti 0 · non verificabili 0
  checker         VERDETTI: fondati 2 · infondati 0 · fuori scope 0 · non verificabili 0
review: brief 3 — ripiego e deroga nella guida
  bug-hunter      RILIEVI: 1
  threat-hunter   RILIEVI: 0
  conformity      non lanciato — cumulativo 3 files changed, 44 insertions(+), 26 deletions(-) → 3 files changed, 50 insertions(+), 29 deletions(-)
  backend-expert  non lanciato — cumulativo 3 files changed, 44 insertions(+), 26 deletions(-) → 3 files changed, 50 insertions(+), 29 deletions(-)
                  · 0 create mode · 0 dichiarazioni/endpoint
  checker         VERDETTI: risolti 2 · non risolti 0 · non verificabili 0
  checker         VERDETTI: risolti 1 · non risolti 0 · non verificabili 0
  live-testing    ESITO: verde
  ui-critic       RILIEVI: 3
                  PAVIMENTO: misurati 360px (scrollWidth 360 = innerWidth 360 su 6 rotte), contrasto (ogni testo sul canvas, 6 rotte × 3 larghezze × 6 fotogrammi: minimo 4.60:1, «2 note» 12px #8a8a8a a 360 px; nessuno < 4.5), nomi (46 controlli in Home, 0 senza nome), moto (0 regole `prefers-reduced-motion`, 0 controlli di pausa); fuoco non rimisurato (scenario `tastiera` di live-testing ok); sotto soglia: moto (rilievo 2; scelta registrata in guida §6:241)
review: brief 4 — quattro varianti temporanee (0/A/B/C)
  nessuna revisione: codice temporaneo per la scelta dell'utente, sostituito per intero dal brief 5 (vedi SCOSTAMENTI)
review: brief 5 — sola variante B
  bug-hunter      RILIEVI: 2
                  NON VERIFICABILE — per live-testing/ui-critic: il salto delle particelle e il lampeggio al resize su telefono vero, la resa dei nodi vicini alla camera e il contrasto del testo fioco sul fondo.
  conformity      RILIEVI: 3
  threat-hunter   RILIEVI: 0
  backend-expert  RILIEVI: 5
                  NON VERIFICABILE — per live-testing/ui-critic: `generaCampo()` è chiamata a ogni evento `resize` (r.157) e prosegue la sequenza del seme senza ripartire, quindi le particelle cambiano posizione a ogni passo del ridimensionamento; se a schermo si vede come uno sfarfallio durante il trascinamento del bordo della finestra va guardato dal vivo. Non è un rilievo di design e non conta in RILIEVI.
  checker         VERDETTI: fondati 5 · infondati 0 · fuori scope 0 · non verificabili 0
  checker         VERDETTI: risolti 5 · non risolti 0 · non verificabili 0
  live-testing    ESITO: verde
  ui-critic       non lanciato — si lancia una volta per schermata e per unità (§7), già lanciato al brief 3 — 2 files changed, 181 insertions(+), 86 deletions(-)
CONTRATTI: nessuno
ADJUDICA:
- bug-hunter BH1: fondato → corretto — a .4 il nodo dava 4,48:1 e gli impulsi in luce additiva ~2,2-2,9:1 per --testo-tenue — `--neurale-intensita: .4;`
  verificato: risolto — wwwroot/css/app.css:287-289 (`--neurale-intensita: .24;` … `--neurale-impulso: #729842;`; pixel più chiaro 4,60:1 con #8a8a8a)
- bug-hunter BH2: fondato → corretto — ripiego `luce` rimasto #b6f36a, sopra il tetto se la variabile non si legge — `let tinta = [76, 141, 255], luce = [182, 243, 106];`
  verificato: risolto — wwwroot/js/sfondo-neurale.js:45 (`let tinta = [76, 141, 255], luce = [114, 152, 66];`)
- conformity CF1: fondato → corretto — celle della §5 con storia in prosa e righe del solo prototipo, regola 4 ancora sulla luce additiva — `| Intensità (opacità del canvas) in D | `.24` (`--neurale-intensita`; era .12 con tetto .18, …`
  verificato: risolto — docs/direzione-visiva.md:208-218, :248
- bug-hunter BH3: fondato → corretto — la deroga non elencava la scia dell'impulso 1.2 → 1.5 — `cx.lineWidth = 1.5;`
  verificato: risolto — docs/direzione-visiva.md:218
- ui-critic UC1: fuori scope — testi piccoli fuori dalle schede (.testa-registro, .zona-elimina, .vuoto, link del profilo) hanno i fili sotto; contrasto minimo 4,60:1, sopra soglia; coprirli tocca regole di pagina fuori perimetro e toglie visibilità allo sfondo — `.zona-elimina { margin-top: var(--s7); … }`
- ui-critic UC2: fuori scope — TIPO: progetto, va all'utente: lo sfondo si muove senza comando di pausa (WCAG 2.2.2); l'animazione sempre attiva è una scelta dell'utente (guida §6), un interruttore sarebbe lavoro nuovo — `const yaw = t * .03 + par.x * .3 + (window.scrollY || 0) * .00035;`
- ui-critic UC3: fondato → non corretto (bassa, sotto soglia) — /privacy (VetrinaLayout) non ha lo sfondo; il layout è fuori perimetro — `<main class="vetrina-layout">`
- bug-hunter BH4: fondato → corretto — ogni resize azzerava il bitmap e rigenerava le particelle anche a misure invariate (barra dell'indirizzo sul telefono) — `tela.width = Math.round(W * dpr);`
  verificato: risolto — wwwroot/js/sfondo-neurale.js:142 (`if (w === W && h === H && d === dpr) return;`; solo altezza → y scalate :160; `ultimo = 0` :153)
- bug-hunter BH5: fondato → corretto — i nodi vicinissimi sparivano di colpo a prof < .3 (alpha minimo .5) — `const a = .5 + .5 * n.k;`
  verificato: risolto — wwwroot/js/sfondo-neurale.js:250 (`const a = (.5 + .5 * n.k) * n.h;`)
- conformity CF2: fondato → corretto — riga «Impulsi» della guida attribuiva «in source-over» al prototipo — `… (primo dopo 1.4 s), in source-over; in Eton non ci sono …`
  verificato: risolto — docs/direzione-visiva.md:211
- conformity CF3: fondato → corretto — deroga senza rimandi di riga per nodi, alone, particelle, vignetta — `Eton, disegno B «dentro la rete» (`wwwroot/js/sfondo-neurale.js`): …`
  verificato: risolto — docs/direzione-visiva.md:218
- conformity CF4: fondato → corretto — `quanti2` e seme scritto due volte — `const quanti2 = Math.min(caso() < .5 ? 1 : 2, massimo - tot);`
  verificato: risolto — wwwroot/js/sfondo-neurale.js:39 (`const SEME = 20261206;`), :120 (`const sulFilo = …`)
- backend-expert BE1: fondato → corretto — `disegna(dt)` helper con un solo call-site, confine arbitrario con `frame` — `function disegna(dt) {` (adjudicato sulla RISCRITTURA; corpo rientrato in `frame`, sfondo-neurale.js:180-291)
- backend-expert BE2: fondato → corretto — `controllo()` scriveva il risultato in variabili della chiusura — `controllo(l[j], p, q);` (adjudicato sulla RISCRITTURA; `e.kx/e.ky` sull'arco, sfondo-neurale.js:226-228)
- backend-expert BE3: fondato → corretto — vignetta come cache pigra con invalidazione — `if (!vig) {` (adjudicato sulla RISCRITTURA; creata in `misura()`, sfondo-neurale.js:154-158)
- backend-expert BE4: fondato → corretto — 8 fasce e seme senza nome — `const fi = Math.min(7, Math.floor(Math.min(p.k, q.k) * 8));` (adjudicato sulla RISCRITTURA; `FASCE`, `SEME` a sfondo-neurale.js:38-39)
- backend-expert BE5: fondato → corretto — `quanti2` e massimo telefono come coppia posizionale — `const massimo = VIAGGIATORI[telefono ? 1 : 0];` (adjudicato sulla RISCRITTURA; `VIAGGIATORI`, `VIAGGIATORI_TEL`, `sulFilo`)
FUORI SCOPE:
- UC1: coprire con fondo pieno .testa-registro, .zona-elimina, .vuoto e i link del profilo, oppure lasciarli sul fondo (oggi a 4,60:1 o più). Decisione dell'utente; tocca pagine.
- UC2: interruttore «Sfondo animato» nel Profilo (WCAG 2.2.2, livello A). Decisione di progetto dell'utente.
- UC3: sfondo anche sulla vetrina e su /privacy, oppure eccezione dichiarata nella guida §5.
- Il margine sul testo fioco resta stretto (pixel più chiaro 4,61:1 contro 4,5): lo sfondo non può diventare più luminoso alzando i valori di disegno; servirebbe coprire i testi (UC1).
- I fotogrammi al secondo reali non sono misurati (pannello del browser nascosto durante la prova); costo JS misurato 0,6 ms per fotogramma, nessun longtask. Da guardare su un telefono vero dopo la pubblicazione.
GATE: mcp__synapse__test restart=true → test: 0 failed, 520 passed, 0 skipped — 4.9s — root: G:/Sviluppo/Eton
SCOSTAMENTI:
- L'intensità è .24 e non più alta: il tetto viene dal contrasto del testo fioco sul fondo, non dal vecchio «.18». La visibilità viene dal disegno nel JS (leva ammessa dal mandato); niente luce additiva (bivio sentito due volte da tech-advisor: senza, il contrasto non si garantisce; misure di SLY in specifica-ui-sly.md: lì l'additivo è solo su fili ad alpha .07).
- Dopo la prima prova l'utente ha chiesto un 3D migliore dai riferimenti (DECISIONI qui sotto): letto come giudizio del «decide lui se basta» del mandato, dentro obiettivo e perimetro (il modulo JS è nel perimetro), non come lavoro nuovo. Il disegno di sfondo-neurale.js è stato riscritto (brief 4-6).
- Brief 4 (quattro varianti con un bottone temporaneo) non revisionato: era codice da buttare, servito solo alla scelta dell'utente nell'app; la versione finale (brief 5) ha avuto la revisione completa.
- ui-ricognizione di SLY: il plugin Chrome non era collegato; misurato nel browser integrato (sito pubblico, senza accesso).
- docs/direzione-visiva.md: il mandato ammetteva solo il valore dell'intensità; aggiornate anche le righe del disegno e il paragrafo di deroga perché la guida non dicesse il falso (CF1, CF2, CF3).
- ui-critic non rilanciato sul disegno finale (una volta per schermata e per unità, §7): il contrasto e la tastiera li ha rimisurati live-testing al brief 5 — testo peggiore sul fondo 4,87:1 («Collezioni recenti», #8a8a8a), pixel più chiaro L 0,016027 (#8a8a8a 4,61:1).
- SCENARIO: tastiera — ok (brief 3 e brief 5: 20 elementi a fuoco, fuoco visibile su tutti, il canvas non lo riceve).
- NON PROVATO da live-testing: vetrina pubblica (fuori account), pannello «Segna spesa», trascinamento continuo del bordo della finestra (provato a salti), fotogrammi al secondo reali.
- coverage non lanciato: dentro un'unità non si lancia.
- app_errors dall'avvio: 0 errori.
- App locale ancora avviata (handoff/09-sfondo-visibile/app.md), scade da sola col suo ttl.
DECISIONI DELL'UTENTE QUI:
- 2026-12-07 utente (chat, sessione unità 09), visto lo sfondo a .24: «ci siamo quasi, diciamo che potresti fare di meglio con il 3d secondo me, abbiamo deciso dei riferimenti grafici per l'app usali per creare un bello sfondo». Letto come giudizio sul «se basta» del mandato (non basta ancora), dentro l'obiettivo e il perimetro: si rifà il disegno 3D in sfondo-neurale.js dai riferimenti SLY e thewatch.
- 2026-12-07 utente (chat, sessione unità 09), viste le varianti 0/A/B/C nell'app locale: «Tieni B».
DA RATIFICARE:
- Impulsi sostituiti da «viaggiatori» verdi #729842 sui fili, in source-over invece che in luce additiva. Raccomandazione: tenerli, è ciò che garantisce il contrasto; annullare con la deroga in guida §5.
- Il GATE «l'utente guarda e approva» è considerato chiuso dal «Tieni B»: la versione finale differisce da quella vista solo per le correzioni dei revisori (dissolvenza dei vicini, resize senza salti). Raccomandazione: uno sguardo sull'app pubblicata dopo il merge.
SEGNALAZIONI: nessuna
COMMIT: 1ccf0b3
