UNITÀ: 18 — ESITO: FATTO
TOCCATI:
  wwwroot/css/app.css → +6/−2
  Shared/ChipFiltro.razor.css → +21/−7
  Shared/RiepilogoPeriodo.razor.css → +2/−0
  Pages/Spese.razor.css → +2/−0
  .synapse/memory/pitfall/pagina-entra-fill-mode-both-forwards-ren-5be1ee14.md → nuovo (nota di annotatore)
  handoff/18-correzioni-spese/ → app.md, sette screenshot di live-testing, questo resoconto
REVIEW:
  review: A — fill-mode, scroll-padding, chip-box flex
    bug-hunter      RILIEVI: 1
    threat-hunter   RILIEVI: 0
    conformity      non lanciato — 3 files changed, 10 insertions(+), 3 deletions(-)
    backend-expert  non lanciato — 3 files changed, 10 insertions(+), 3 deletions(-)
                    · 0 create mode · 0 dichiarazioni/endpoint
    checker         VERDETTI: fondati 1 · infondati 0 · fuori scope 0 · non verificabili 0
    checker         VERDETTI: risolti 1 · non risolti 0 · non verificabili 0   (sul FIX di BH1, giro B: cumulativo 3 files changed, 10 insertions(+), 3 deletions(-) → 3 files changed, 16 insertions(+), 6 deletions(-))
  review: C — popover sotto 600px ancorato alla riga dei filtri (difetto di live-testing, prima corsa)
    bug-hunter      RILIEVI: 2
    threat-hunter   RILIEVI: 0
    conformity      non lanciato — cumulativo 3 files changed, 16 insertions(+), 6 deletions(-) → 4 files changed, 24 insertions(+), 7 deletions(-)
    backend-expert  non lanciato — cumulativo 3 files changed, 16 insertions(+), 6 deletions(-) → 4 files changed, 24 insertions(+), 7 deletions(-)
                    · 0 create mode · 0 dichiarazioni/endpoint
    checker         VERDETTI: fondati 2 · infondati 0 · fuori scope 0 · non verificabili 0
    checker         VERDETTI: risolti 2 · non risolti 0 · non verificabili 0 (modo fix)   (sul FIX di BH1-3 e BH2-3, giro D: cumulativo → 4 files changed, 28 insertions(+), 7 deletions(-))
    ui-critic       RILIEVI: 4
                    PAVIMENTO: misurati 360px (scrollWidth 360 = innerWidth 360), moto, contrasto, nomi (0 controlli senza nome); sotto soglia contrasto (bordo del campo di ricerca, rilievo 1) e moto (0 regole `prefers-reduced-motion` su 21 `@keyframes`: non è un rilievo, è la scelta dell'utente del 2026-08-24 registrata in memoria).
    checker         VERDETTI: risolti 3 · non risolti 0 · non verificabili 0   (sul FIX di UC2-UC4, giro E: cumulativo → 4 files changed, 31 insertions(+), 9 deletions(-))
  live-testing    prima corsa ESITO: difetti (popover «Periodo» a 390px copriva il chip; aperto il giro C) · seconda corsa ESITO: verde, SCENARI 4/4, SCENARIO tastiera a 390 ok
  annotatore      NOTE: pagina-entra-fill-mode-both-forwards-ren-5be1ee14
CONTRATTI: nessuno
ADJUDICA:
- bug-hunter BH1: fondato → corretto — velo `.fuori` a z 11 sotto `.nav-app` 20: il clic sulla barra non chiudeva il popover, che è proprio il sintomo del mandato — `.fuori { position: fixed; inset: 0; z-index: 22; }`
  verificato: risolto — Shared/ChipFiltro.razor.css:41
- bug-hunter BH1-3: fondato → corretto — sotto 600px il popover ancorato al fondo dell'intera riga stava lontano dal proprio chip quando la riga va a capo — `.popover { position: absolute; left: 0; right: auto; width: min(320px, 100%); top: auto; bottom: auto; margin-top: 8px; ... }`
  verificato: risolto — Shared/ChipFiltro.razor.css:71-75
- bug-hunter BH2-3: fondato → corretto — digitando in «Testo» la riga cresceva e il popover scendeva; ora segue il chip (+6px misurati quando «Togli i filtri» entra nella stessa riga) — stessa riga di BH1-3
  verificato: risolto — Shared/ChipFiltro.razor.css:75
- ui-critic UC1: fuori scope — bordo del campo di ricerca 1,21:1 sul fondo del popover (WCAG 1.4.11 vuole 3:1); è `TIPO: progetto` sul colore della guida (`--bordo`, e anche `#333333` della guida resta sotto soglia): decisione dell'utente — `border: 1px solid var(--bordo);`
- ui-critic UC2: fondato → corretto — a 390px popover largo 358,4 oltre i 240-320px della guida — `width: min(320px, 100%)`
  verificato: risolto — Shared/ChipFiltro.razor.css:76
- ui-critic UC3: fondato → corretto (bassa, corretta nel brief aperto da UC2) — popover «Periodo» usciva di 4,3px dalla finestra — `max-height: min(60vh, 368px);`
  verificato: risolto — Shared/ChipFiltro.razor.css:51
- ui-critic UC4: fondato → corretto (bassa, corretta nel brief aperto da UC2) — raggio 6px fuori scala — `border-radius: var(--raggio-s);`
  verificato: risolto — Shared/ChipFiltro.razor.css:88
FUORI SCOPE:
- ui-critic UC1 (bordo dei campi sotto 3:1): decisione dell'utente — scurire/schiarire il bordo dei campi (ui-critic propone `#6b6b6b`, 3,4:1 su `#121212`) oppure deroga scritta nella guida. Fino alla risposta resta il colore della guida.
- Dettaglio laterale aperto non misurato: entrambi gli spazi del login di collaudo sono vuoti e i dati sono di produzione. Misurato da chiuso: `position: fixed`, top 16, altezza 768 = finestra − 32, nessun antenato con transform: il blocco contenitore è la finestra.
- A 1280px il velo è largo 1264,8 e non 1280: `html` ha `scrollbar-gutter: stable`, e un fixed con inset 0 non copre la striscia riservata alla barra di scorrimento (15,2px a destra, dove un clic non chiude il popover). Per lo stesso motivo il dettaglio aperto starà a x 824,8-1248,8 (dedotto) invece dei 840-1264 del mandato: è a 16px dal bordo dell'area utile.
- A 390px il popover di un chip della prima riga copre i chip della seconda riga finché è aperto (il chip che l'ha aperto resta libero, come chiede il mandato).
- Console del browser integrato: «Failed to register a ServiceWorker» a ogni caricamento; `/service-worker.js` risponde 200: limite del browser integrato, non dell'app.
GATE: mcp__synapse__build restart=true → build: succeeded — 0 errors, 0 warnings — 4.6s — root: G:/Sviluppo/Eton
GATE: mcp__synapse__test restart=true → test: 0 failed, 609 passed, 0 skipped — 6.0s — root: G:/Sviluppo/Eton
GATE: mcp__synapse__app_errors since=2026-12-18T17:59:00 → app_errors: eton (running) — 0 errors since 17:59:00 — root: G:/Sviluppo/Eton
SCOSTAMENTI:
- Difetto 3 (popover a 4px): il CSS diceva già `top: calc(100% + 8px)`; i 4px della prova del 18 erano con ogni probabilità una misura a metà dell'animazione d'ingresso del popover (parte da −4px), perché nel browser integrato le animazioni avanzano solo prendendo uno screenshot. Rimisurato a riposo: 8,0px a 390 e 1280.
- Il mandato chiedeva di controllare gli altri fixed dentro `.pagina-entra`: tasto «+», barre, pannello rapido e banner stanno fuori dalla pagina animata (Layout/MainLayout.razor:26 e 62-66); dentro ci sono solo dettaglio e velo/popover dei chip.
- Oltre ai tre difetti del mandato: sotto 600px il popover non è più un foglio fisso in basso ma sta sotto il proprio chip (era la causa vera di «Periodo copre il chip» a 390px, con una lista lunga anche a finestra corretta), e velo/popover sono saliti sopra barra e tasto (BH1). Tutto dentro `Shared/ChipFiltro.razor.css` e `Pages/Spese.razor.css`, nel perimetro.
- Lavoro nella cartella condivisa su main, senza worktree; app avviata e fermata da questa sessione (handoff/18-correzioni-spese/app.md).
DECISIONI DELL'UTENTE QUI: nessuna
DA RATIFICARE:
- Sotto 600px il popover dei filtri si apre sotto il proprio chip (largo al più 320px) invece che come foglio fisso in basso. Raccomandazione: tenerlo, è ciò che dice la guida («8px sotto»); annullabile tornando alla regola `position: fixed; bottom: …` di Shared/ChipFiltro.razor.css.
- Con un popover aperto il velo copre anche la barra di navigazione e il tasto «Segna spesa»: il primo clic lì chiude solo il popover, serve un secondo clic per navigare. Raccomandazione: tenerlo (è il comportamento chiesto dal mandato); annullabile riportando il velo sotto 20.
SEGNALAZIONI: nessuna
NOTE: pagina-entra-fill-mode-both-forwards-ren-5be1ee14 (il repository non è fra i fidati di Synapse su questo PC: la nota non torna in automatico finché `G:\Sviluppo\Eton` non entra in `memory.trustedRepos`)
COMMIT: 99c12bf
