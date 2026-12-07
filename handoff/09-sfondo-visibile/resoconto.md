UNITÀ: 09 — ESITO: in corso
TOCCATI:
- wwwroot/css/app.css → +17/−3 (blocco «sfondo neurale»: --neurale-intensita .24, --neurale-impulso #729842, commento col tetto di luminanza)
- wwwroot/js/sfondo-neurale.js → +26/−21 (fili alpha .3+i×.23 spessore 1.25; nodi alpha .45+.55k raggio .7+1.8k; impulsi senza "lighter", scia 1.5, bagliore r 6+12k stop .45/.45; ripiego luce [114,152,66]; intestazione riscritta)
- docs/direzione-visiva.md → +8/−5 (§5 valori nuovi con fonte Eton, paragrafo «Deroga al prototipo», §7 regola 4)
- handoff/09-sfondo-visibile/app.md → +1 (porta e pid dell'app)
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
FUORI SCOPE:
- UC1: coprire con fondo pieno .testa-registro, .zona-elimina, .vuoto e i link del profilo, oppure lasciarli sul fondo (oggi a 4,60:1 o più). Decisione dell'utente; tocca pagine.
- UC2: interruttore «Sfondo animato» nel Profilo (WCAG 2.2.2, livello A). Decisione di progetto dell'utente.
- UC3: sfondo anche sulla vetrina e su /privacy, oppure eccezione dichiarata nella guida §5.
- Il margine sul testo fioco è di 0,10 (4,60 contro 4,5): lo sfondo non può diventare più visibile alzando i valori di disegno; servirebbe coprire i testi (UC1).
GATE: mcp__synapse__test restart=true → test: 0 failed, 520 passed, 0 skipped — 4.6s — root: G:/Sviluppo/Eton
SCOSTAMENTI:
- L'intensità è .24 e non più alta: il tetto viene dal contrasto del testo fioco sul fondo, non dal vecchio «.18». La visibilità viene da fili e nodi più pieni nel JS (leva ammessa dal mandato); gli impulsi non sono più in luce additiva (bivio sentito da tech-advisor: senza, il contrasto non si garantisce).
- docs/direzione-visiva.md: il mandato ammetteva solo il valore dell'intensità; aggiornati anche impulso, fili e il paragrafo di deroga perché la guida non dicesse il falso (rilievo CF1).
- SCENARIO: tastiera — ok (20 elementi a fuoco, fuoco visibile su tutti, il canvas non lo riceve).
- NON PROVATO da live-testing: vetrina pubblica (fuori account), pannello «Segna spesa».
- Riga NON VERIFICABILE del bug-hunter (brief 2): provata da live-testing e ui-critic, esito nei rilievi UC1.
- coverage non lanciato: dentro un'unità non si lancia.
- L'utente non ha ancora guardato la resa: il GATE «l'utente guarda e approva» è aperto. App locale lasciata avviata (handoff/09-sfondo-visibile/app.md) per la prova.
DECISIONI DELL'UTENTE QUI: nessuna
DA RATIFICARE:
- Impulsi in source-over con verde #729842 invece del lampo in luce additiva: l'impulso diventa un alone, non più un lampo. Raccomandazione: tenerlo, è ciò che garantisce il contrasto; annullare con la deroga in guida §5.
SEGNALAZIONI: nessuna
COMMIT: 8b0fb49
