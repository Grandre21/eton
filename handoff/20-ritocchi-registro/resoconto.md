UNITÀ: 20 — ESITO: FATTO
TOCCATI:
- Shared/ChipFiltro.razor.css → +19/−10
- Pages/Spese.razor.css → +0/−2
- .synapse/memory/pitfall/popover-chip-sotto-600px-a-capo-con-marg-af0ff5d1.md → +12 (nota nuova)
REVIEW:
review: brief implementer — popover dei chip in flusso sotto 600px
  bug-hunter      RILIEVI: 0
                  NON VERIFICABILE — per live-testing/ui-critic: la resa reale a 390px e a 599px, cioè il margine percentuale su una riga con più chip, l'altezza della riga del chip senza `togli` e gli 8px misurati.
  conformity      RILIEVI: 0
  threat-hunter   RILIEVI: 0
  backend-expert  non lanciato — 2 files changed, 19 insertions(+), 12 deletions(-)
                  · 0 create mode · 0 dichiarazioni/endpoint
  checker         nessuna istruttoria
  live-testing    non lanciato — §7 alla sessione con l'utente per mandato (GATE)
  ui-critic       non lanciato — §7 alla sessione con l'utente per mandato (GATE); la tabella §7 direbbe sì (.css toccato, SPECIFICA-UI)
CONTRATTI: nessuno
ADJUDICA: nessun rilievo
FUORI SCOPE:
- Punto 1 del mandato, la striscia di 15px a destra (decisione del capo, opzione A). `html { scrollbar-gutter: stable; }` (wwwroot/css/app.css:399) riserva la striscia della barra; il velo `.fuori` (Shared/ChipFiltro.razor.css:41) e `.velo-dtt` (Shared/DettaglioSpesa.razor.css:3) con `inset: 0` non ci arrivano, e il dettaglio laterale (DettaglioSpesa.razor.css:120, `right: var(--s4)`) sta a 16px dal bordo della striscia, non della finestra. Secondo tech-advisor — NON VERIFICATO, A MEMORIA (doc-checker senza rete) — in Chrome 145+ `100vw` sottrae la gutter quando la radice ha gutter stabile (csswg-drafts #6026; articolo di Bramus «100vw is now scrollbar-aware»), e la gutter della radice è fuori dall'area di ritaglio: un elemento fisso con `right` negativo o `width: 100vw` non ci viene dipinto, nemmeno a pagina corta. Quindi nessun ritocco CSS la copre. Danno oggi: striscia nera accanto a pagina nera; a 1280 `.velo-dtt` è nascosto, e l'unico effetto è che un clic nella striscia non chiude il popover; il dettaglio sta a 16px dalla barra quando la pagina scorre. Strada strutturale, se l'utente la vuole: html e body senza scorrimento e un contenitore interno che scorre con la sua gutter; tocca la barra dell'indirizzo sul telefono, il ripristino dello scorrimento fra le pagine, gli elementi sticky e la PWA, quindi va fatta in un'unità sua, non in un ritocco.
GATE: mcp__synapse__build root=G:\Sviluppo\Eton\.unita\20-ritocchi-registro → build: succeeded — 0 errors, 4 warnings — 31.4s — root: G:/Sviluppo/Eton/.unita/20-ritocchi-registro
GATE: mcp__synapse__test root=G:\Sviluppo\Eton\.unita\20-ritocchi-registro → test: 0 failed, 609 passed, 0 skipped — 5.8s — root: G:/Sviluppo/Eton/.unita/20-ritocchi-registro
SCOSTAMENTI:
- Domanda al capo (inviata verso le 19:50, ora dedotta; risposta letta alle 19:56 del 2026-12-18): «il punto 1 si può fare solo in CSS, o lo lascio com'è?», con opzioni A lascio e metto in FUORI SCOPE, B il capo verifica i claim col web, C altro. Risposta di ETON COORD 01: «vale la tua opzione A. Lascia la striscia di 15px com'è e mettila in FUORI SCOPE con la spiegazione e la strada strutturale […] Segna come "non verificato, a memoria" i due claim di tech-advisor […] è una mia scelta da ratificare, non una verifica. Non serve un'estensione negativa e non toccare scrollbar-gutter. Continua col punto 2.»
- doc-checker sui due claim di tech-advisor (caso 3): «BLOCKED: nessuna rete»; il capo non li ha verificati, restano non verificati.
- §7 (live-testing e ui-critic) non fatto qui: per mandato lo fa il coordinatore con l'utente. Cosa guardare:
  · Punto 2, finestra larga 390px, pagina Spese, aprire il chip «Periodo» (il primo): il popover sta su una riga sua, con il bordo alto a 8px (`gap: var(--s2)` = .5rem di `.chip-riga`, Pages/Spese.razor.css) sotto il bordo basso del chip; è allineato al bordo sinistro della riga; è largo min(320px, larghezza della riga), cioè 320px a 390px se la riga è larga almeno 320; tutti i chip che seguono «Periodo» (anche quelli che prima stavano sulla sua stessa riga) stanno sotto il popover, a 8px dal suo bordo basso; nessun chip è coperto. Ripetere con l'ultimo chip della prima riga e con «Testo». Il popover lungo (Periodo) resta al più min(60vh, 368px) alto e scorre dentro (ChipFiltro.razor.css:51). Un clic fuori lo chiude ancora. A 599px stesso comportamento; a 600px il popover torna a galleggiare sotto il chip (`top: calc(100% + 8px)`, invariato).
  · Punto 1: nessun cambiamento atteso. A 1280px il velo `.fuori` resta largo 1264,8px e il dettaglio aperto sta a destra con il bordo destro a 1248,8px (16px dalla striscia).
- Rischio accettato del punto 2: aprendo un chip che non è l'ultimo della sua riga, i chip dopo di lui scendono sotto il popover (la riga si ricompone), e la lista sotto scende dell'altezza del popover finché resta aperto.
DECISIONI DELL'UTENTE QUI: nessuna
DA RATIFICARE:
- Sotto 600px il popover dei chip entra nel flusso e spinge giù i chip che seguono, invece di galleggiare sopra di loro: è l'unico modo, solo CSS, di tenerlo a 8px sotto il suo chip senza coprire gli altri. Raccomandazione: tenerlo; si annulla ripristinando il blocco `@media (max-width: 599px)` di Shared/ChipFiltro.razor.css e `position: relative` di `.chip-riga` dal commit precedente.
- (del capo) Punto 1 lasciato com'è sulla base di due claim di tech-advisor non verificati. Raccomandazione: tenerlo, e farlo verificare nel browser al §7 con una cattura (un elemento fisso con `right: -16px` e fondo acceso su una pagina corta: se il colore compare nella striscia, la correzione CSS diventa possibile).
SEGNALAZIONI:
STATO: aperta
DA: unità 20 (Eton)
INNESCO: doc-checker lanciato per il caso 3 di CLAUDE.md
Cosa è successo: doc-checker è tornato «BLOCKED: nessuna rete» perché nel suo profilo ha solo Read, Glob e Grep, mentre la descrizione dell'agente lo dichiara con WebSearch e WebFetch.
Perché: il caso 3 (tech-advisor «VERIFICATO: nulla, a memoria») non può mai chiudersi con una verifica, e anche tech-advisor ha dichiarato di non avere strumenti web in questa sessione.
Proposta: controllare perché i due agenti, lanciati da una sessione-unità, non ricevono WebSearch/WebFetch (permessi del profilo o disallowedTools), e allinearlo con la description.
NOTE: popover-chip-sotto-600px-a-capo-con-marg-af0ff5d1
COMMIT: 864adaa
