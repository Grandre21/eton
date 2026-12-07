UNITÀ: 03 — ESITO: FATTO

TOCCATI:
- wwwroot/css/app.css → +300/−201
- wwwroot/js/sfondo-neurale.js → +245/−0 (nuovo)
- Shared/SfondoNeurale.razor → +84/−0 (nuovo)
- Shared/SfondoNeurale.razor.css → +15/−0 (nuovo)
- Layout/MainLayout.razor → +5/−0
- Layout/VetrinaLayout.razor.css → +6/−0
- Shared/Navigazione.razor.css → +2/−2
- Pages/Privacy.razor.css → +1/−1 (solo il corpo .95em portato a max(var(--t-xs), .95em))
- handoff/03-grafica-base/brief-implementer-1..4.md → nuovi

REVIEW:
review: brief-implementer-1 — fogli di stile e navigazione
  bug-hunter      RILIEVI: 2
                  NON VERIFICABILE — per live-testing/ui-critic: resa del titolo serif a 36px in .testata a 360–416px; ellissi e nowrap delle etichette della barra in basso a 360px; visibilità dello sfondo neurale attraverso .area-contenuto, .app-layout e le righe senza fondo proprio; resa della .scheda senza padding laterale
  conformity      RILIEVI: 5
                  NON VERIFICABILE — per live-testing/ui-critic: resa della barra in basso e di quella laterale a 900px; nomi delle voci coi puntini a 360px; riga blu della voce attiva
  threat-hunter   RILIEVI: 0
  backend-expert  RILIEVI: 5
  checker         VERDETTI: fondati 4 (BH1, BH2, CF1, CF3) · infondati 1 (CF2) · fuori scope 2 (CF4, CF5) · non verificabili 0
  ui-critic       non lanciato — §7 alla sessione con l'utente (mandato, riga GATE) — 8 files changed, 658 insertions(+), 204 deletions(-)
review: brief-implementer-2 — sfondo neurale 3D
  bug-hunter      RILIEVI: 1
                  NON VERIFICABILE — per live-testing/ui-critic: l'intensità reale (.12), la nitidezza del canvas con dpr ≤ 1,5, e se il canvas fixed con height:100% coincide con innerHeight sui telefoni con barra URL dinamica
  conformity      RILIEVI: 2
  threat-hunter   RILIEVI: 0
  backend-expert  RILIEVI: 5
                  NON VERIFICABILE — per live-testing/ui-critic: che il canvas a z-index: -1 si veda davvero dietro il contenuto in tutte le pagine di MainLayout, e che l'opacità .12 renda come nel prototipo
  checker         VERDETTI: fondati 2 · infondati 0 · fuori scope 1 · non verificabili 0
  ui-critic       non lanciato — §7 alla sessione con l'utente (mandato, riga GATE) — 8 files changed, 658 insertions(+), 204 deletions(-)
review: brief-implementer-3 e brief-implementer-4 — correzioni
  checker         VERDETTI: risolti 12 · non risolti 0 · non verificabili 0

CONTRATTI: nessuno con l'unità 04. Nessuna classe globale né variabile di :root rinominata o tolta (vincolo dei brief 1 e 4); le classi nuove sono solo .num (wwwroot/css/app.css, nessun .razor la usa ancora) e .sfondo-neurale (Shared/SfondoNeurale.razor.css, isolata).

ADJUDICA:
- bug-hunter BH1-1: fondato → corretto — il banner «versione nuova» restava a 64rem e tra 900 e 1023px copriva il fondo della barra laterale — `#aggiornamento-pwa {` dentro `@media (min-width: 64rem)`
  verificato: C BH1-A wwwroot/css/app.css | fix | risolto | wwwroot/css/app.css:2711-2716 | Il banner è nel blocco `@media (min-width: 900px)` (riga 2558). Il blocco 64rem (riga 2723) ora ha solo .griglia-due.
- bug-hunter BH2-1: fondato → corretto — gli occhielli della vetrina perdevano mono maiuscolo spaziato — `.occhiello` ridichiara solo display, gap, margin e colore
  verificato: C BH2-A wwwroot/css/app.css | fix | risolto | wwwroot/css/app.css:509-515 | La regola ha mono, 600, .12em, uppercase e --testo-fioco.
- conformity CF1-1: fondato → corretto — il commento di .etichetta-piccola diceva peso e colore «dai ruoli» mentre erano letterali; tenuti i letterali (è l'etichetta di campo della guida, 12px) e corretto il commento — `font-weight: 500;`
  verificato: C CF1-A wwwroot/css/app.css | fix | risolto | wwwroot/css/app.css:488-490 | Non afferma più che peso e colore vengano dai ruoli.
- conformity CF2-1: infondato — .scheda fornisce ancora sfondo, bordo, raggio, ombra e padding tramite --sch-*; riverificato da me a campione (wwwroot/css/app.css, commento «Il riepilogo del mese è una .scheda»): la frase sul padding vale ora solo in verticale ma la regola che ne discende regge — `.riepilogo-mese .testa-registro { padding: 0 0 var(--s4); }`
- conformity CF3-1: fondato → corretto — .nome-grande scriveva -.02em accanto a --sp-titolo — `letter-spacing: -.02em;`
  verificato: C CF3-A wwwroot/css/app.css | fix | risolto | wwwroot/css/app.css:480 | --sp-titolo è definito a riga 156 (-.02em).
- conformity CF4-1: fuori scope — --sch-sfondo e --nav-sfondo scrivono #000 come chiede la guida (token distinti da --sfondo) — `--sch-sfondo: #000;`
- conformity CF5-1: fuori scope — commento falso in Pages/Benvenuto.razor.css («In mono maiuscolo spaziato, come ogni micro-etichetta dell'applicazione»), file fuori perimetro; con BH2-1 corretto l'aspetto torna vero, resta il rimando a .etichetta-piccola — `titolo. In mono maiuscolo spaziato, come ogni micro-etichetta dell'applicazione`
- threat-hunter: nessun rilievo (brief 1).
- backend-expert BE1-1: fondato → corretto — nel blocco 900px otto dichiarazioni ripetevano la base, e un commento descriveva un filtro «ereditato» inesistente; border-radius: 0 tenuto apposta per :focus-visible — `backdrop-filter: none;`
  verificato: C BE1-A wwwroot/css/app.css | fix | risolto | wwwroot/css/app.css:2611-2637 | Il motivo di border-radius: 0 è vero: esiste `:focus-visible` con `border-radius: var(--raggio-s)` (righe 376-379).
- backend-expert BE2-1: fondato → corretto — stesso fatto di CF1-1 (ruoli letti a metà), risolto con CF1-1 e CF3-1 — `color: var(--testo-tenue);`
  verificato: C CF1-A wwwroot/css/app.css | fix | risolto | wwwroot/css/app.css:488-490
- backend-expert BE3-1: fuori scope (TIPO: progetto, va all'utente) — 14 token di :root senza lettore; corretti solo i due commenti falsi e raggruppati i token sotto «riservati» — `--t-etichetta: 14px;`
  verificato: C BE3-A wwwroot/css/app.css | fix | risolto | wwwroot/css/app.css:248-267 | Il gruppo «riservati» ha 14 token … Nessuno compare in un `var(...)`.
- backend-expert BE4-1: fondato → corretto — .scheda h2 ridichiarava famiglia, peso e spaziatura già date da h1, h2, h3 — `font: var(--p-titolo) var(--t-titolo-sezione)/1.15 var(--f-titolo);`
  verificato: C BE4-A wwwroot/css/app.css | fix | risolto | wwwroot/css/app.css:792-796 | La regola contiene solo font-size, line-height e margin.
- backend-expert BE5-1: infondato — commenti che raccontano la storia della modifica: è la convenzione di fatto del file (lo dice il revisore stesso); i commenti falsi sono coperti da BE1-1, CF1-1, BE3-1 — `non è più un riquadro rialzato`
- bug-hunter BH1-2: fondato → corretto — smontaggio durante l'import: istanza null, ferma() mai chiamata, ciclo e ascoltatori vivi per sempre — `istanza = await modulo.InvokeAsync<IJSObjectReference>("avvia", tela);`
  verificato: C BH1-B (dopo avvia) | fix | risolto | Shared/SfondoNeurale.razor:42-47 | Nessun percorso in cui avvia completa e ferma non viene chiamata.
- conformity CF1-2: fondato → corretto — modulo senza banner // e senza JSDoc su avvia, a differenza di grafo-spazio.js — `export function avvia(tela) {`
  verificato: C CF1-B wwwroot/js/sfondo-neurale.js | fix | risolto | wwwroot/js/sfondo-neurale.js:1,23-28 | JSDoc su avvia … identico a grafo-spazio.js:20-26.
- conformity CF2-2: fuori scope — leggiRgb lasca, ma è la logica del prototipo che il brief chiedeva di portare fedelmente, e oggi i due valori sono #rrggbb — `const n = parseInt(h, 16);`
- threat-hunter: nessun rilievo (brief 2).
- backend-expert BE1-2: fuori scope (TIPO: progetto, va all'utente) — il ciclo di vita del modulo JS è ora copiato in tre componenti (GrafoSpazio, Griglia, SfondoNeurale) — `modulo = await JS.InvokeAsync<IJSObjectReference>("import", "./js/sfondo-neurale.js");`
- backend-expert BE2-2: infondato — appiattire genera() allontana il codice dal prototipo riga per riga, che è il modo con cui si verifica il porto fedele — `for (let dx = -1; dx <= 1; dx++) for (let dy = -1; dy <= 1; dy++) for (let dz = -1; dz <= 1; dz++) {`
- backend-expert BE3-2: infondato — stessa ragione di BE2-2 per dividere frame() — `function frame(ora) {`
- backend-expert BE4-2: fondato → corretto — il flag finito difendeva da un caso impossibile (un ascoltatore tolto non viene più invocato) — `let finito = false;`
  verificato: C BE4-B wwwroot/js/sfondo-neurale.js | fix | risolto | wwwroot/js/sfondo-neurale.js:237-243 | Grep "finito" dà 0 occorrenze.
- backend-expert BE5-2: fondato → corretto — terne di ripiego scritte due volte — `tinta = leggiRgb(cs.getPropertyValue("--neurale-tinta"), [76, 141, 255]);`
  verificato: C BE5-B wwwroot/js/sfondo-neurale.js | fix | risolto | wwwroot/js/sfondo-neurale.js:38 | Le terne sono dichiarate una volta sola.

FUORI SCOPE:
- backend-expert BE1-2 (progetto, per l'utente): il caricamento del modulo JS, l'avvio e lo spegnimento sono scritti tre volte uguali (Shared/GrafoSpazio.razor, Shared/Griglia.razor, Shared/SfondoNeurale.razor). Le altre due copie hanno ancora lo stesso difetto corretto qui (BH1-2): se la pagina si chiude mentre il modulo si carica, l'animazione resta accesa. Proposta: un tipo unico usato dai tre componenti, in un'unità a parte.
- backend-expert BE3-1 (progetto, per l'utente): 14 valori della guida (etichetta da 14px, cifre, durate di ingresso e pannello) sono dichiarati in :root ma nessuna regola li legge ancora; stanno sotto «riservati». Tenerli per le unità della grafica che seguono, o toglierli finché non servono.
- conformity CF2-2: la lettura dei colori dello sfondo accetta forme che dovrebbero far scattare il ripiego (oggi non raggiungibile).
- conformity CF4-1: --sch-sfondo e --nav-sfondo potrebbero valere var(--sfondo).
- conformity CF5-1: commento falso in Pages/Benvenuto.razor.css sopra .occhiello (rimanda a .etichetta-piccola come se fosse ancora mono maiuscola); fuori perimetro.
- guida §7 regola 4 (niente bagliori colorati), fuori dalla navigazione: .btn.primario ha ancora un'ombra blu scritta a mano, .riga:hover un bordo interno blu, i voti grandi un alone di testo verde. Non erano nel mandato.
- README.md dice ancora che la barra diventa colonna «da 64rem in su»: fuori perimetro.
- Shared/SfondoNeurale.razor: se avvia o ferma lanciano un'eccezione, il catch registra l'errore ma non libera istanza né modulo (caso limite, nessuna corsa).
- wwwroot/css/app.css: il commento del gruppo «riservati» dice «tre etichette da 14px» ma i token di etichetta sono quattro.

GATE: mcp__synapse__test root=G:\Sviluppo\Eton\.unita\03-grafica-base → test: 0 failed, 486 passed, 0 skipped — 14.3s — root: G:/Sviluppo/Eton/.unita/03-grafica-base (il test compila prima: la build è dentro; lanciato dopo l'ultima correzione)

SCOSTAMENTI:
- §7 NON fatto in questa unità, come da mandato: va alla sessione con l'utente. Schermate da guardare, ognuna a 360px, a 899px, a 900px e a 1024px (non sono state viste da nessuno in questa unità):
  1. Home: barra in basso (nomi delle cinque voci leggibili a 12px, puntini a 360px, voce attiva con riga blu di 2px in alto, nessuna pastiglia); a 900px la barra laterale con marchio serif, voci a 48px, voce attiva con riga blu a sinistra e velo; il selettore dello spazio in testa solo sotto 900px.
  2. Una pagina con .scheda (Spazi, Dettaglio spazio, Modifica collezione, Profilo): sezioni nere ad angoli vivi con filetto in cima, titolo del blocco serif 26px, nessun padding laterale; scheda «Elimina lo spazio» col filetto rosato.
  3. Note e Collezioni: testata con titolo serif 400 a 36px, filetto sotto, «?» allineato alla prima riga; a 360px «Collezioni» + «Nuova collezione» non devono spezzarsi (il titolo scende a 26px sotto 416px).
  4. Spese e Budget: riepilogo del mese dentro .scheda nera, etichette dei campi a 12px in prosa minuscola, nessun testo sotto 12px.
  5. Sfondo neurale: visibile solo nei margini, intensità .12, mai sotto le cifre (le sezioni sono nere piene), non intercetta clic né tocchi, si ferma a scheda nascosta; dentro la vetrina (Benvenuto, Privacy) non c'è.
  6. Vetrina (Benvenuto, Privacy): titoli e occhielli invariati rispetto a prima (Inter; occhielli mono maiuscoli), salvo i corpi a 12px.
  7. Banner «versione nuova» fra 900 e 1023px: a destra, non sopra la barra laterale.
  8. Tastiera: Tab e Maiusc+Tab su barra laterale e barra in basso (contorno blu di 2px, voci squadrate).
- wwwroot/index.html non toccato: il modulo si carica con un import dinamico, come wwwroot/js/grafo-spazio.js; nessun riferimento serve.
- Shared/Navigazione.razor e Shared/TestataPagina.razor non toccati: nomi delle voci già nel markup (testo visibile, «Profilo» per i lettori di schermo nel piede), «?» già con aria-label; tutto il resto è CSS.
- Il canvas sta a z-index -1 (prototipo: 0) con html nero e body trasparente: con 0 sarebbe servito un contesto di sovrapposizione su .area-contenuto, che avrebbe messo il tutorial (z-index 90) sotto la barra (z-index 20).
- Correzione del brief 3 ripresa una volta sullo stesso brief (caso residuo segnalato dall'implementer: smontaggio mentre avvia è in volo), non un giro nuovo.
- doc-checker non lanciato: nessuna dipendenza nuova, nessuna API esterna nuova (canvas 2D e import dinamico sono già usati in wwwroot/js/grafo-spazio.js e Shared/GrafoSpazio.razor).
- Nessuna domanda al capo.

DECISIONI DELL'UTENTE QUI: nessuna

DA RATIFICARE:
- La vetrina (Benvenuto, Privacy) resta in Inter, con gli occhielli mono maiuscoli: la guida D si applica all'app. Raccomandazione: tenerla così finché non si decide sulla vetrina. Annullare: togliere le regole .vetrina-layout in Layout/VetrinaLayout.razor.css e in wwwroot/css/app.css.
- Lo sfondo neurale è solo nell'app (Layout/MainLayout.razor), non nella vetrina, che ha già la sua animazione del grafo. Raccomandazione: tenerlo così. Annullare: aggiungere <SfondoNeurale /> in Layout/VetrinaLayout.razor.
- Le etichette dei campi (.etichetta-piccola, .etichetta-campo) sono a 12px, come la guida §4 «Campi»; i 14px del mandato sono il ruolo dell'etichetta sopra il titolo di pagina, dichiarato in :root e ancora inutilizzato. Raccomandazione: tenerlo così. Annullare: font-size: var(--t-etichetta) su quella regola.
- Sotto 416px il titolo di pagina resta a 26px (ramo già esistente), mentre la guida dice 36px a ogni larghezza: senza, «Collezioni» accanto a «Nuova collezione» si spezza a 360px. Raccomandazione: tenerlo, e farlo verificare nel §7. Annullare: togliere il ramo @media (max-width: 26rem) di .testata.
- .scheda è diventata la sezione della guida D su tutte le pagine dell'app: nero pieno, angoli vivi, filetto in cima, nessun padding laterale, titolo serif 26px. Raccomandazione: tenerla, è ciò che tiene le cifre fuori dallo sfondo. Annullare: git revert del commit del lavoro sulla regola .scheda.
- Il serif dei titoli è il ripiego di sistema della guida (ui-serif, Georgia, "Times New Roman"): nessun file di carattere nuovo. Raccomandazione: tenerlo.
- La luce blu nei campi a fuoco e nella voce attiva è spenta (--luce-accento a zero), e il banner «versione nuova» ha ora un'ombra neutra invece dell'alone blu (guida §7 regola 4). Raccomandazione: tenerlo. Annullare: ridare i valori di prima a --luce-accento e --ombra-accento.

SEGNALAZIONI: nessuna

COMMIT: 1fdba5f
