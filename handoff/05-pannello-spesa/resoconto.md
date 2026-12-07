UNITÀ: 05 — ESITO: FATTO

COSA CAMBIA PER CHI USA L'APP:
- In Home e in Spese «+ Segna spesa» (con la scritta) apre un pannello sopra la pagina: dal basso sotto 900px (tasto fisso in basso a destra), da destra sopra i 900px (pulsante in testata). La pagina non cambia.
- Il pannello ha tipo, importo, descrizione, categoria e data; «Salva» sta fisso in fondo e resta a vista mentre il resto scorre.
- Al salvataggio il pulsante dice «Salvo…» con la rotella, tutti i campi si spengono, un secondo clic non fa niente; poi il pannello si chiude e compare per 2,8 secondi l'avviso «Segnata: Pane · 3,50 €» («Piano a rate creato: …», «Ricorrente creata: …»). Se il salvataggio fallisce il pannello resta aperto con quello che si è scritto e il messaggio d'errore.
- «A rate» e «Ricorrente» stanno nella riga chiusa «Si ripete o è a rate?», con una frase ciascuno («Si ripete ogni mese, o con la cadenza che scegli.», «La paghi in più volte: una rata al mese.»). «Ricorrente» è nuovo in questo modulo (prima si creava solo da Ricorrenti): cadenza da «Ogni quanto», giorno dalla data.
- Esc, il velo e «Chiudi» chiudono il pannello; il fuoco torna al tasto che l'ha aperto; il resto della pagina non si raggiunge mentre è aperto.
- Intatti: la pagina di modifica di una spesa (`/expenses/{id}`, non toccata), ogni indirizzo (`/expenses?categoria=X` da «Registra una spesa» di un budget apre il pannello con la categoria scelta e, salvata la spesa, torna ai budget), l'avviso del piano con «Vai alle ricorrenti» in Spese, il lampo verde sulla riga appena aggiunta, entrate e piani a rate.

TOCCATI:
Eton.Tests/SegnaSpesaTests.cs (nuovo) → +86/−0
Layout/MainLayout.razor → +45/−4
Pages/Home.razor → +66/−10
Pages/Spese.razor → +118/−312
Shared/PannelloSpesa.razor (nuovo) → +417/−0
Shared/SegnaSpesa.cs (nuovo) → +65/−0
wwwroot/css/app.css → +221/−0 (solo sezione nuova in fondo, `:root` intatto)
handoff/05-pannello-spesa/brief-implementer-1.md, -2.md, -3.md (nuovi) → +231, +90, +43

REVIEW:
review: brief 1 — pannello (brief-implementer-1.md)
  bug-hunter      RILIEVI: 5
                  NON VERIFICABILE — per live-testing/ui-critic: il focus() sul campo importo mentre il pannello fa ancora la transizione translateY (possibile scorrimento indesiderato del corpo), e la resa del `<details open>` quando la persona lo richiude a mano con forma già impostata su Ricorrente/A rate (resta la forma scelta con la riga chiusa).
  conformity      RILIEVI: 3
  threat-hunter   RILIEVI: 0
  backend-expert  RILIEVI: 5
                  NON VERIFICABILE — per live-testing/ui-critic: la riscrittura del terzo rilievo (avviso a scomparsa con animazione CSS al posto del timer) va provata a schermo prima di adottarla: entrata, permanenza di 2,8 s, uscita, ripartenza su un secondo salvataggio ravvicinato e annuncio del lettore di schermo; da qui non si può confermare che la resa sia identica a quella attuale con la classe `.su`.
  test rosso      SegnaSpesaTests: Eton.Tests/SegnaSpesaTests.cs:12:25  error CS0246: The type or namespace name 'SegnaSpesa' could not be found (are you missing a using directive or an assembly reference?) [Eton.Tests]
  checker         VERDETTI: fondati 5 · infondati 0 · fuori scope 3 · non verificabili 0
                  ROSSO: confermati 1 · non confermati 0 · non verificabili 0
review: brief 2 — correzioni (brief-implementer-2.md)
  bug-hunter      RILIEVI: 1
                  NON VERIFICABILE — per live-testing/ui-critic: (a) `.regione-avviso { display: contents }` con `role="status" aria-live="polite"`: in alcuni browser `display: contents` può far perdere il ruolo al lettore di schermo, quindi va verificato che l'avviso venga annunciato. (b) Dopo l'animazione il nodo `.avviso-scomparsa` resta nel DOM con opacity 0 e `animation-fill-mode: forwards`, e il lettore di schermo può ancora leggerlo.
  conformity      RILIEVI: 1
                  NON VERIFICABILE — per live-testing/ui-critic: `.regione-avviso { display: contents; }` su un elemento con role="status" aria-live="polite" (PannelloSpesa.razor:170, app.css:3021). Alcuni browser e lettori di schermo hanno perso il ruolo di un elemento con display: contents. Va provato che l'annuncio dell'avviso arrivi comunque. Inoltre l'avviso resta nel DOM con opacity 0 dopo l'uscita: da controllare che non venga riletto o intercetti il fuoco.
  threat-hunter   RILIEVI: 0
  backend-expert  non lanciato — 6 files changed, 85 insertions(+), 120 deletions(-)
                  · 0 create mode · 0 dichiarazioni/endpoint
  checker         VERDETTI: risolti 11 · non risolti 0 · non verificabili 0   (sulle correzioni del brief 1)
  checker         VERDETTI: fondati 2 · infondati 0 · fuori scope 0 · non verificabili 0
review: brief 3 — ritocchi (brief-implementer-3.md)
  bug-hunter      RILIEVI: 0
  threat-hunter   RILIEVI: 0
  conformity      non lanciato — 2 files changed, 13 insertions(+), 6 deletions(-)
  backend-expert  non lanciato — 2 files changed, 13 insertions(+), 6 deletions(-)
                  · 0 create mode · 0 dichiarazioni/endpoint
  checker         VERDETTI: risolti 3 · non risolti 0 · non verificabili 0   (sulle correzioni del brief 2)
  live-testing    non lanciato — il §7 spetta alla sessione con l'utente (GATE del mandato)
  ui-critic       non lanciato — il §7 spetta alla sessione con l'utente; per la tabella §7 è dovuto (riga 3: `.razor` nuovo con markup, `.css` toccato e metro SPECIFICA-UI) — 7 files changed, 1025 insertions(+), 305 deletions(-) (brief 1)
Misure del brief 1 (dopo `git add -N`): 7 files changed, 1025 insertions(+), 305 deletions(-); 3 create mode; 4 dichiarazioni/endpoint.

CONTRATTI: nessuno con l'unità 06 (file disgiunti). Firme nuove, interne all'unità:
- Shared/SegnaSpesa.cs: `public sealed class SegnaSpesa` con `public void Apri(ElementReference? invocante, string? categoria = null)`, `public void Chiudi()`, `public void Annuncia(EsitoSegna esito)`, `public event Action? Cambiato`, `public event Action<EsitoSegna>? Segnata`; `public enum FormaSpesa { UnaVolta, Ricorrente, ARate }`; `public sealed record EsitoSegna(Guid SpazioId, Expense? Creata, string Tipo, string Titolo, string Dettaglio)` con `public bool Regola => Creata is null;` (:55).
- Il ponte arriva alle pagine come `[CascadingParameter] public SegnaSpesa Pannello` dal `<CascadingValue Value="pannello" IsFixed="true">` di Layout/MainLayout.razor.

ADJUDICA:
- bug-hunter BH1: fondato → corretto — una rilettura dopo il salvataggio poteva correre in parallelo col caricamento iniziale di Spese — `if (rileggoMese || !caricato)` (Pages/Spese.razor:332) + rilettura in coda in OnAfterRenderAsync
  verificato: risolto — Pages/Spese.razor:332 `if (rileggoMese || !caricato)`
- bug-hunter BH2: fondato → corretto — dopo un errore il fuoco cadeva su body e Esc non chiudeva — `if (Stato.Aperto) mettiFuocoImporto = true;`
  verificato: risolto — Shared/PannelloSpesa.razor:400 `if (Stato.Aperto) mettiFuocoImporto = true;`
- bug-hunter BH3: fondato → corretto — un cambio di pagina chiudeva il pannello durante il salvataggio — `if (!occupato) Stato.Chiudi();`
  verificato: risolto — Shared/PannelloSpesa.razor:270 `if (!occupato) Stato.Chiudi();`
- bug-hunter BH4: fondato → corretto — l'avviso del piano restava dopo una spesa singola — `avvisoPiano = esito.Regola ? … : null;`
  verificato: risolto — Pages/Spese.razor:309 `avvisoPiano = esito.Regola ? $"{esito.Titolo}: {esito.Dettaglio}." : null;`
- bug-hunter BH5: fondato → corretto — una lettura vecchia poteva sovrascrivere il totale di Home — contatore `generazioneStriscia`
  verificato: risolto — Pages/Home.razor:456 `if (mia != generazione || miaStriscia != generazioneStriscia) return;`
- conformity CF1: fondato → corretto — il checker lo dava fuori scope perché nato dal brief, ma l'errore era del brief e il file è nel perimetro — `class="btn primario compatto segna-largo"`
  verificato: risolto — Pages/Home.razor:63 `<button type="button" class="btn primario compatto segna-largo" …`
- conformity CF2: fondato → corretto — stesso punto di backend-expert BE4, risolto mettendo `new DatiRegola(...)` in linea nel pannello — `var dati = new DatiRegola(importo, nuovaDescrizione, nuovaCategoria, ogniMesi, dal.Day, dal, Kind: nuovoTipo);`
  verificato: risolto — Shared/PannelloSpesa.razor:359
- conformity CF3: fuori scope — le opzioni di «Ogni quanto» sono copiate da Pages/RicorrenteEdit.razor, che è fuori perimetro: una sorgente unica richiede di toccarlo — `<option value="2">ogni 2 mesi</option>`
- backend-expert BE1: fondato → non corretto — la guardia `ScartaCambioSpazio` in Spese è ridondante (C2 l'aveva tolta), ma SpeseTabella e Budget, fuori perimetro, rimandano a lei: rimessa nel brief 3 con un commento che dice che è ridondante e perché resta — `protected override bool ScartaCambioSpazio() => rileggoMese;`
- backend-expert BE2: fondato → corretto — validazione ripetuta in Salva — guardia unica
  verificato: risolto — Shared/PannelloSpesa.razor:328 `if (occupato || !ModuloValido || !Denaro.Prova(nuovoImporto, out var importo)) return;`
- backend-expert BE3: fondato → corretto — avviso con timer a mano — animazione CSS con `@key`
  verificato: risolto — Shared/PannelloSpesa.razor:173 `<div class="avviso-scomparsa" @key="avvisoNumero">`
- backend-expert BE4: fondato → corretto — helper con un solo call-site — in linea (v. CF2)
  verificato: risolto — Shared/PannelloSpesa.razor:359
- backend-expert BE5: fondato → corretto — `Regola` memorizzato ma derivabile — `public bool Regola => Creata is null;`
  verificato: risolto — Shared/SegnaSpesa.cs:55
- bug-hunter BH1-2: fondato → corretto — la rilettura in coda partiva senza ridisegno — `var rilettura = RileggiMese(); StateHasChanged(); await rilettura;`
  verificato: risolto — Pages/Spese.razor:292
- conformity CF1-2: fondato → corretto — togliere l'override lasciava pendenti i rimandi di SpeseTabella.razor:320 e Budget.razor:139 — override rimesso
  verificato: risolto — Pages/Spese.razor:364 `protected override bool ScartaCambioSpazio() => rileggoMese;`
Infondati: nessuno, quindi nessun campione riverificato.

FUORI SCOPE:
- conformity CF3 (duplicazione delle opzioni di «Ogni quanto» con RicorrenteEdit): serve toccare Pages/RicorrenteEdit.razor.
- Shared/PaginaRegistro.cs:13-17, 62-66 dice che solo Spese usa `ScartaCambioSpazio`: era già falso prima (lo usano anche SpeseTabella e Budget), file fuori perimetro.
- Voce 7 della semplificazione («Elimina» lontano da «Salva») sulla pagina di modifica della spesa: non è nel mandato, Pages/SpesaEdit.razor non toccata.
- Il tasto Indietro del telefono con il pannello aperto cambia pagina (e chiude il pannello) invece di chiudere solo il pannello, come fa il prototipo con la cronologia: serve un pezzo di JavaScript o un indirizzo in più, non previsto.

GATE: mcp__synapse__build → build: succeeded — 0 errors, 0 warnings — 2.8s — root: G:/Sviluppo/Eton/.unita/05-pannello-spesa
GATE: mcp__synapse__test → test: 0 failed, 493 passed, 0 skipped — 4.6s — root: G:/Sviluppo/Eton/.unita/05-pannello-spesa

SCOSTAMENTI:
- Perimetro: oltre al componente `Shared/PannelloSpesa.razor` c'è `Shared/SegnaSpesa.cs`, la piccola classe-ponte fra chi apre il pannello e il pannello. Sta in `Shared/` accanto al componente; serve perché Program.cs (dove andrebbe un servizio) è fuori perimetro. Nessun file fuori dal PERIMETRO toccato; `Pages/SpesaEdit.razor` era nel perimetro e non è servito toccarla.
- §7 alla sessione con l'utente, come dice il GATE: live-testing e ui-critic non lanciati qui. Da guardare nel browser, oltre agli scenari normali (aprire dal tasto in basso e dalla testata, salvare spesa/entrata/ricorrente/a rate, errore di rete, Esc, fuoco che torna, Tab che resta nel pannello, `/expenses?categoria=Spesa` da Budget che apre il pannello e poi torna ai budget): le righe NON VERIFICABILE del tracciato. Quella su `display: contents` è già stata tolta nel brief 3; restano il fuoco durante la transizione d'ingresso, il `<details>` richiuso a mano con una forma scelta, l'avviso che resta nel DOM trasparente dopo l'uscita, l'annuncio dell'avviso da parte del lettore di schermo, e l'avviso a 2,8 s anche su un secondo salvataggio ravvicinato.
- Per la prova nel browser il server di sviluppo va riavviato prima (memoria «Il server di sviluppo si congela sui manifest»).
- Nessuna domanda al capo.

DECISIONI DELL'UTENTE QUI: nessuna

DA RATIFICARE:
- Nessuna attesa minima: il pannello si chiude appena il database risponde. Il prototipo simula 1,2 s di attesa (guida §4); aggiungerla rallenterebbe ogni salvataggio. Raccomandazione: tenere così. Annullare: un `Task.Delay` fino a 1200 ms in `Salva()`.
- «Ricorrente» si può scegliere anche per un'entrata (lo stipendio), «A rate» solo per una spesa; il prototipo nascondeva entrambi per le entrate. Raccomandazione: tenere, è ciò che permette già la pagina delle ricorrenti.
- Una ricorrente creata arrivando da un budget resta su Spese (come già il piano a rate) per mostrare l'avviso con «Vai alle ricorrenti», invece di tornare ai budget. Raccomandazione: tenere.
- Il tasto in basso ha la scritta «+ Segna spesa» ed è più largo del quadrato 56×56 della guida: lo chiede la semplificazione voce 5. Raccomandazione: tenere.
- Chiudere il pannello senza salvare conserva ciò che si è scritto fino alla riapertura (nessuna domanda «vuoi uscire?»). Raccomandazione: tenere.
- Arrivando da un budget la data non torna più a oggi (prima il modulo in linea la rimetteva): resta l'ultima usata, che all'apertura dell'app è oggi. Raccomandazione: tenere; annullare in una riga in `AllApertura` del pannello.
- Dalla prima apertura del pannello il primo campo è l'importo e prende il fuoco; prima l'importo aveva `autofocus` nella pagina. Raccomandazione: tenere.

SEGNALAZIONI: nessuna

COMMIT: 53d9113
