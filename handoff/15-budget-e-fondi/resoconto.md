UNITÀ: 15 — ESITO: FATTO

TOCCATI:
- Eton.Tests/CalcoliBudgetTests.cs → +39/−16
- Eton.Tests/CalcoliFondoTests.cs → +51/−0
- Eton.Tests/SegnaSpesaTests.cs → +14/−0
- Pages/Budget.razor → +340/−77
- Pages/Budget.razor.css (nuovo) → +121/−0
- Pages/Home.razor → +79/−13
- Pages/Home.razor.css → +36/−0
- Services/CalcoliBudget.cs → +13/−3
- Services/CalcoliFondo.cs → +6/−0
- Services/ExpenseRepository.cs → +14/−0
- Shared/Cifra.razor (nuovo) → +11/−0
- Shared/Cifra.razor.css (nuovo) → +1/−0
- Shared/FormaRichiudibile.cs (nuovo) → +9/−0
- Shared/PannelloSpesa.razor → +8/−0
- Shared/Richiudibile.razor (nuovo) → +46/−0
- Shared/Richiudibile.razor.css (nuovo) → +81/−0
- Shared/SegnaSpesa.cs → +5/−1
- wwwroot/css/app.css → +19/−0 (solo variabili aggiunte)
- .synapse/memory/pitfall/allapertura-assegna-il-fondo-preselezion-a4766012.md, .synapse/memory/issue/budget-con-una-rilettura-in-volo-un-camb-41845a7f.md (note, nuove)
- handoff/15-budget-e-fondi/brief-implementer-{1,2,3,4}.md, resoconto.md

REVIEW:
review: 1 — calcoli, lettura dei fondi, pannello sul fondo
  bug-hunter      RILIEVI: 1
  conformity      RILIEVI: 3
  threat-hunter   RILIEVI: 0
  backend-expert  RILIEVI: 4
  test rosso      Sotto_soglia_quando_il_rimasto_e_meno_del_20_per_cento_di_riporto_piu_ricaricato: Eton.Tests/CalcoliFondoTests.cs:190:27  error CS1061: 'StatoFondo' does not contain a definition for 'SottoSoglia'
  test rosso      Non_sotto_soglia_col_rimasto_esattamente_al_20_per_cento: Eton.Tests/CalcoliFondoTests.cs:199:28  error CS1061: 'StatoFondo' does not contain a definition for 'SottoSoglia'
  test rosso      Sotto_soglia_col_rimasto_negativo: Eton.Tests/CalcoliFondoTests.cs:208:27  error CS1061: 'StatoFondo' does not contain a definition for 'SottoSoglia'
  test rosso      Ultime_spese_del_budget_escludono_entrate_spese_dal_fondo_e_altre_categorie: Eton.Tests/CalcoliBudgetTests.cs:48:36  error CS0117: 'CalcoliBudget' does not contain a definition for 'UltimeSpese'
  test rosso      Ultime_spese_del_budget_sono_le_piu_recenti_al_massimo_tre: Eton.Tests/CalcoliBudgetTests.cs:59:36  error CS0117: 'CalcoliBudget' does not contain a definition for 'UltimeSpese'
  test rosso      L_indirizzo_delle_spese_della_categoria_filtra_mese_tipo_e_categoria: Eton.Tests/CalcoliBudgetTests.cs:67:39  error CS0117: 'CalcoliBudget' does not contain a definition for 'IndirizzoSpeseDellaCategoria'
  test rosso      Apri_dal_fondo_porta_il_fondo_e_una_riapertura_senza_lo_toglie: Eton.Tests/SegnaSpesaTests.cs:30:26  error CS1739: The best overload for 'Apri' does not have a parameter named 'fondo'
  checker         VERDETTI: fondati 3 · infondati 0 · fuori scope 1 · non verificabili 0
                  ROSSO: confermati 7 · non confermati 0 · non verificabili 0

review: 2 — «Budget e fondi» a schede, scheda «Fondi» in Home
  bug-hunter      RILIEVI: 5
                  NON VERIFICABILE — per live-testing/ui-critic: `.richiudi > div { overflow: hidden }` ritaglia il focus ring dei pulsanti e dei link dentro il corpo aperto delle schede, e l'animazione `grid-template-rows` 0fr→1fr con corpo `inert`.
                  NON VERIFICABILE — per live-testing/ui-critic: la resa dei decimali a `max(12px, .73em)` dentro `.bf-rimasto` e `.tot`, e l'allineamento verticale di `<small>€ rimasti</small>`.
  conformity      RILIEVI: 2
                  NON VERIFICABILE — per live-testing/ui-critic: resa della testa a tre colonne di `Richiudibile` con `::deep .t`/`.tot`, e dell'override `.griglia-bf ::deep .testa-rich` a due colonne: la specificità fra il CSS isolato di Richiudibile e quello di Budget si giudica solo a schermo.
                  NON VERIFICABILE — per live-testing/ui-critic: animazione `grid-template-rows 0fr→1fr` con `inert`, e barra a 2px con angoli vivi (`.bf-testa .barra` sovrascrive la `.barra` globale da 8px).
  threat-hunter   RILIEVI: 0
  backend-expert  RILIEVI: 5
  checker         VERDETTI: fondati 5 · infondati 0 · fuori scope 2 · non verificabili 0

review: 3 — correzioni dei brief 1 e 2
  checker         VERDETTI: risolti 11 · non risolti 0 · non verificabili 0
  bug-hunter      RILIEVI: 2
                  NON VERIFICABILE — per live-testing/ui-critic: con la rilettura sullo stesso mese le schede restano a schermo e quelle aperte restano aperte (@key). Dopo un cambio di mese le schede aperte si richiudono, perché lo scheletro le smonta. Va visto a schermo che sia il comportamento voluto.
                  NON VERIFICABILE — per live-testing/ui-critic: il markup della testa scheda (TestaScheda) e del pulsante di Richiudibile è dichiarato identico a prima, ma la resa, in particolare gli spazi fra gli span, va confrontata a schermo.
  conformity      RILIEVI: 0
                  NON VERIFICABILE — per live-testing/ui-critic: la rilettura di Budget dopo un salvataggio deve lasciare aperte le schede, ora che c'è `@key` e lo scheletro compare solo se il mese cambia.
  threat-hunter   RILIEVI: 0
  backend-expert  RILIEVI: 4
                  NON VERIFICABILE — per live-testing/ui-critic: che, tolte le tre `@key` fisse, le sezioni «Budget del mese», «Fondi» e «In arrivo» restino aperte o chiuse come le ha lasciate la persona dopo una rilettura (salvataggio dal pannello, Riprova) e quando la sezione «Fondi» compare o scompare.
  checker         VERDETTI: fondati 2 · infondati 0 · fuori scope 0 · non verificabili 0

review: 4 — ultime correzioni della rilettura
  bug-hunter      RILIEVI: 0
                  NON VERIFICABILE — per live-testing/ui-critic: durante una rilettura per cambio di spazio, la sezione «Fondi» sparisce e poi ricompare a lettura finita, quindi le schede dei fondi si ricreano chiuse. Se la resa a schermo è accettabile lo giudica solo chi la guarda.
  conformity      RILIEVI: 0
  threat-hunter   RILIEVI: 0
  backend-expert  non lanciato — 4 files changed, 40 insertions(+), 36 deletions(-)
                  · 0 create mode · 0 dichiarazioni/endpoint
  checker         VERDETTI: risolti 5 · non risolti 1 · non verificabili 0
  ui-critic       non lanciato — §7 alla sessione con l'utente (GATE del mandato): live-testing e ui-critic li lancia lei

CONTRATTI:
- `Shared/Richiudibile.razor` — il blocco richiudibile, per l'unità 16. Parametri: Shared/Richiudibile.razor:31 `[Parameter, EditorRequired] public RenderFragment Testa { get; set; } = default!;` · :32 `[Parameter] public RenderFragment? ChildContent { get; set; }` · :33 `[Parameter] public FormaRichiudibile Forma { get; set; } = FormaRichiudibile.Scheda;` · :34 `[Parameter] public bool ApertaAllInizio { get; set; }` (letto solo alla creazione: poi lo stato è della persona) · :37 `[Parameter] public int Livello { get; set; } = 3;` (2 → h2, altrimenti h3) · :38 `[Parameter] public string? Classe { get; set; }`. Enum: Shared/FormaRichiudibile.cs:5 `public enum FormaRichiudibile` { Sezione, Scheda }.
  Markup e classi: Shared/Richiudibile.razor:18 `<section class="rich rich-sezione|rich-scheda [aperta] [Classe]">`, :21/:25 `<h2|h3 class="rich-h">`, :13 `<button type="button" class="testa-rich" aria-expanded aria-controls>` con `svg.freccia` e la Testa, :27 `<div class="richiudi" id="rc-…"><div inert><div class="rich-corpo">`. La Testa sta dentro un `<button>`: solo elementi di frase; classi stilate dal componente con `::deep`: `.t` (con `b` titolo e `small` riga sotto) e `.tot` (totale a destra). Per cambiare la testa da fuori, il genitore avvolge il componente in un suo elemento e usa `::deep .testa-rich` (esempio: `.griglia-bf ::deep .testa-rich` in Pages/Budget.razor.css).
- `Shared/Cifra.razor:6` `[Parameter] public decimal Valore { get; set; }` — importo con vero «−», parte intera e `<span class="dec">,NN</span>` a `max(12px, var(--decimali))`; senza «€».
- `Shared/SegnaSpesa.cs:30` `public void Apri(ElementReference? invocante, string? categoria = null, Guid? fondo = null)` e :19 `public Guid? Fondo { get; private set; }` — con `fondo` il pannello si apre su «Pagata da» = quel fondo.
- `Services/ExpenseRepository.cs:152` `public async Task<IReadOnlyList<(RecurringExpense Fondo, StatoFondo? Stato)>> StatiDeiFondiAsync(Guid spazioId)`.
- `Services/CalcoliFondo.cs:11` `public const decimal SogliaAvvertenza = 0.2m;` e :16 `public bool SottoSoglia => Rimasto < Disponibile * SogliaAvvertenza;`.
- `Services/CalcoliBudget.cs:114` `public static IReadOnlyList<Expense> UltimeSpese(IEnumerable<Expense> righe, string categoria, int quante = 3)` e :106 `public static string IndirizzoSpeseDelMese(int anno, int mese, string categoria)` (la categoria ora è obbligatoria).
- Variabili nuove in `wwwroot/css/app.css` (guida area spese §1): `--curva-colore`, `--durata-rapida`, `--durata-richiudi`, `--alt-pillola`, `--riga-spesa` (44px da 900px), `--chip-fondo`, `--chip-bordo`, `--chip-bordo-aperto`, `--chip-spessore`, `--ombra-flottante`, `--dettaglio-largo`, `--decimali`, `--hover-riga`.
- Le righe-scheda (`ul.righe-s`, `.riga-s`), `.rimasto`/`.zero`/`.neg`, `.avvertenza` e `.riempimento.oltre` sono CSS isolato di Pages/Budget.razor.css (e in parte di Home.razor.css): non sono condivise. L'unità 16 deve copiarle o portarle in un posto comune (vedi FUORI SCOPE).

ADJUDICA:
- bug-hunter BH1-1: fondato → corretto — il pannello aperto dal fondo passava a Spesa lasciando una categoria di entrata — `nuovoTipo = TipoMovimento.Spesa;`
  verificato: risolto — Shared/PannelloSpesa.razor:306
- conformity CF1-1: fuori scope per il checker, corretto lo stesso con backend-expert BE2-1 (la duplicazione l'aveva chiesta il mio brief) — `IndirizzoSpeseDellaCategoria` ripeteva `IndirizzoSpeseDelMese`
  verificato: risolto — Services/CalcoliBudget.cs:107
- conformity CF2-1: fondato → corretto — helper `SpesaDelGiorno` quasi identico a `Spesa` e fuori posto — `private static Expense SpesaDelGiorno(...)`
  verificato: risolto — Eton.Tests/CalcoliBudgetTests.cs:58
- conformity CF3-1: fondato → corretto — `StatoConDisponibile100` in mezzo ai test — `private static StatoFondo StatoConDisponibile100(decimal speso)`
  verificato: risolto — Eton.Tests/CalcoliFondoTests.cs:25
- backend-expert BE1-1: fondato → fuori scope (TIPO media, struttura) — il filtro di `UltimeSpese` ripete `CalcoliSpese.ContaNelMese` (private); renderlo `internal` tocca CalcoliSpese.cs, che il mandato esclude insieme alla regola d'esclusione — `s.Kind != TipoMovimento.Entrata && s.FundId is null && ...`
- backend-expert BE2-1: fondato → corretto — due metodi pubblici quasi identici per l'indirizzo della tabella — `IndirizzoSpeseDellaCategoria(int anno, int mese, string categoria)`
  verificato: risolto — Services/CalcoliBudget.cs:107
- backend-expert BE3-1: fondato → corretto — `StatiDeiFondiAsync(…, oggi)` con due «oggi» — `StatiDeiFondiAsync(Guid spazioId, DateTime oggi)`
  verificato: risolto — Services/ExpenseRepository.cs:152
- backend-expert BE4-1: fondato → corretto — il test dell'ordine asseriva sugli importi legati ai giorni — `Assert.Equal([15m, 9m, 7m], ultime.Select(s => s.Amount));`
  verificato: risolto — Eton.Tests/CalcoliBudgetTests.cs:58
- bug-hunter BH1-2: fondato → corretto — SuSegnata scartava esiti e poteva lanciare due Carica() in parallelo — `if (esito.SpazioId != spazioMostrato || rileggoMese) return;`
  verificato: risolto — Pages/Budget.razor:388-409
- bug-hunter BH2-2: fondato → corretto — Leggi azzerava i dati e le schede richiudibili si ricreavano chiuse — `fondi = [];`
  verificato: risolto — Pages/Budget.razor:280-323
- bug-hunter BH3-2: fondato → corretto — in Home il return della striscia saltava la rilettura dei fondi — `if (mia != generazione || miaStriscia != generazioneStriscia) return;`
  verificato: risolto — Pages/Home.razor:580-582
- bug-hunter BH4-2: fondato → corretto — la Home aspettava i fondi per mostrarsi — `var letti = await ExpenseRepository.StatiDeiFondiAsync(spazio.Id, DateTime.Today);`
  verificato: risolto — Pages/Home.razor:520-523
- bug-hunter BH5-2: fondato → corretto — riferimenti stantii nel dizionario dei pulsanti — `=> Pannello.Apri(pulsantiFondo.TryGetValue(id, out var r) ? r : null, null, id);`
  verificato: risolto — Pages/Budget.razor:280-323
- conformity CF1-2: fuori scope per il checker (l'aveva chiesto il mio brief), corretto lo stesso — `.num` ridefinita in Budget.razor.css — `.num { font-variant-numeric: tabular-nums; }`
  verificato: risolto — Pages/Budget.razor.css (regola tolta; resta `.bf-riporto .num` a :61)
- conformity CF2-2: fuori scope — `.rimasto*`, `.riempimento.oltre`, `.avvertenza` e l'SVG d'avviso scritti in Budget e in Home; il posto comune è app.css, dove il mandato ammette solo variabili — `.riempimento.oltre { background: var(--errore); }`
- backend-expert BE1-2: fondato → corretto — testa della scheda scritta due volte, annidamento profondo — `@if (stato.SottoSoglia)`
  verificato: risolto — Pages/Budget.razor:326
- backend-expert BE2-2: fondato → corretto — quattro copie di «alza, Carica, abbassa» — `private void SuSegnata(EsitoSegna esito) => _ = InvokeAsync(async () =>`
  verificato: risolto — Pages/Budget.razor:388-409
- backend-expert BE3-2: fuori scope — stessa duplicazione CSS/SVG di conformity CF2-2 — `.riempimento.oltre { background: var(--errore); }`
- backend-expert BE4-2: fondato → corretto — pulsante di Richiudibile scritto due volte — `<button type="button" class="testa-rich" ...>`
  verificato: risolto — Shared/Richiudibile.razor:13-16
- backend-expert BE5-2: fondato → corretto — rilettura dei fondi in Home duplicata e dietro il return della striscia — `if (esito.Creata?.FundId is not null)`
  verificato: risolto — Pages/Home.razor:528-541
- bug-hunter BH1-3: fondato → corretto — dopo un errore, Riprova dello stesso mese mostrava «Nessun budget» invece dello scheletro — `budget = []; ... SegnalaNonLetti(ex);`
  verificato: risolto — Budget.razor:320-321
- bug-hunter BH2-3: fondato → corretto in parte — con una rilettura in volo un cambio di spazio lasciava il nome nuovo coi dati vecchi — `protected override bool ScartaCambioSpazio() => rileggoMese;`
  verificato: non risolto — Budget.razor:283 (il secondo giro di Carica ora azzera e mostra lo scheletro; resta la finestra del primo giro, che si chiude solo in Shared/PaginaRegistro.cs: in FUORI SCOPE)
- backend-expert BE1-3: fondato → fuori scope (TIPO progetto) — la rilettura in coda (rileggiAncora, RileggiMese, OnAfterRenderAsync) è copiata uguale in Spese.razor e Budget.razor; il posto giusto è Shared/PaginaRegistro.cs — `if (rileggoMese || !caricato)`
- backend-expert BE2-3: fondato → corretto — categoria facoltativa senza chiamanti di produzione — `string? categoria = null`
  verificato: risolto — Services/CalcoliBudget.cs:106
- backend-expert BE3-3: fondato → corretto — spazio dichiarato fuori dal try con guardia sempre falsa — `if (mia != generazione || spazio is null) return;`
  verificato: risolto — Pages/Home.razor:446
- backend-expert BE4-3: fondato → corretto — `@key` fissi superflui sulle tre sezioni — `<Richiudibile @key='"sezione-budget"' ...>`
  verificato: risolto — Pages/Budget.razor:66

FUORI SCOPE:
- bug-hunter BH2-3 (residuo): con una rilettura in volo (freccia, Riprova, salvataggio dal pannello) un cambio di spazio lo scarta `PaginaRegistro` (`if (inCaricamento) return;`, Shared/PaginaRegistro.cs:180) e il primo giro di `Carica` finisce senza azzerare. Il secondo giro ora azzera e mostra lo scheletro, ma nel primo restano i dati del vecchio spazio. Dedotto, non provato: Blazor ridisegna la pagina solo alla fine dell'intera rilettura, quindi a schermo la finestra dovrebbe essere vuota. Si chiude in `PaginaRegistro`, che vale anche per Spese. Nota di memoria aperta: budget-con-una-rilettura-in-volo-un-camb-41845a7f.
- backend-expert BE1-3 (TIPO progetto, per l'utente): unire in `Shared/PaginaRegistro.cs` la rilettura in coda di Spese e Budget (circa 30 righe uguali); tocca Spese.razor e la base, fuori dal perimetro.
- backend-expert BE1-1: `CalcoliSpese.ContaNelMese` da `private` a `internal`, perché `UltimeSpese` lo riusi invece di ricopiarne la condizione.
- conformity CF2-2 / backend-expert BE3-2: portare `.rimasto*`, `.riempimento.oltre`, `.avvertenza`, l'icona d'avviso (in `Shared/Icona.razor`) e la classe del rimasto in un posto comune. Conviene farlo nell'unità 16, che altrimenti ne farebbe una terza copia.

GATE: mcp__synapse__test root=G:\Sviluppo\Eton\.unita\15-budget-e-fondi → test: 0 failed, 581 passed, 0 skipped
GATE: mcp__synapse__build root=G:\Sviluppo\Eton\.unita\15-budget-e-fondi → build: succeeded — 0 errors, 4 warnings (gli avvisi sono NU1903 sul pacchetto Microsoft.Extensions.Validation 10.0.10, c'erano già)

SCOSTAMENTI:
- File fuori perimetro: `Shared/SegnaSpesa.cs` (+5/−1) e `Shared/PannelloSpesa.razor` (+8/−0). Servono a «Segna una spesa dal fondo (apre l'inserimento con «Pagata da» già sul fondo)», chiesto dall'OBIETTIVO: il pannello vive nel layout e senza un parametro nuovo non si può preselezionare il fondo. Il cambio è un parametro facoltativo: le chiamate esistenti non cambiano.
- `wwwroot/css/app.css`: aggiunte le 13 variabili della guida area spese §1 (tutte, non solo quelle usate qui: l'unità 16 userà chip, pillole e scheda del dettaglio).
- Tolto il test `La_scorciatoia_apre_la_tabella_sul_mese_tipo_spesa_senza_categoria` (Eton.Tests/CalcoliBudgetTests.cs). Provava il link «Spese del mese» delle vecchie righe di budget, che la pagina non ha più (la guida per la scheda di budget dà solo «Vedi tutte» e «Modifica il budget»). Il conteggio dei test passa da 582 a 581.
- Nella scheda di budget non c'è più «Registra una spesa» (che apriva il registro col pannello sulla categoria): la guida approvata non lo prevede. `DopoSegna.TornaAiBudget` e il parametro `?categoria=` di Spese restano, ma dalla pagina dei budget non ci si arriva più.
- Barra delle schede a 2px, angoli vivi, fondo `--bordo-forte`, come la guida §4 «Budget»: la `.barra` globale di app.css resta a 8px e la si sovrascrive solo in Budget e nella scheda «Fondi» di Home.
- Le righe-scheda delle ultime spese non hanno la colonna dell'icona di categoria (36px) della guida: il progetto non ha un'icona per categoria.
- Fra «Budget del mese» e «Fondi» c'è anche una terza sezione richiudibile «In arrivo» (i budget futuri, già sulla pagina prima): la guida non la mostra, e ho tenuto il contenuto di oggi.
- «Importa da Satispay» non c'è, come dice il mandato.
- §7 non fatto qui, come dice il GATE del mandato («§7 alla sessione con l'utente»). Righe NON VERIFICABILE da passare al brief di live-testing e di ui-critic, insieme alla SPECIFICA-UI (`docs/direzione-visiva-area-spese.md`, pagine «Budget e fondi» e Home di `docs/direzione-visiva.html`):
  1. focus ring dei pulsanti e dei link dentro il corpo aperto delle schede, forse ritagliato da `.richiudi > div { overflow: hidden }`;
  2. apertura e chiusura dei blocchi (`grid-template-rows` 0fr→1fr in .2s) e corpo chiuso inerte (Tab non ci entra);
  3. decimali a `max(12px, .73em)` dentro il rimasto grande e il totale della sezione; allineamento di «€ rimasti»;
  4. testa a tre colonne delle sezioni (titolo serif 20px, totale a destra) e testa a due colonne delle schede (`.griglia-bf ::deep .testa-rich`);
  5. barra a 2px ad angoli vivi nelle schede e nella scheda «Fondi» di Home;
  6. dopo «Segna una spesa dal fondo»: il pannello si apre con «Pagata da» sul fondo; a salvataggio fatto la scheda del fondo resta aperta e mostra la spesa nuova, e il fuoco torna sul pulsante;
  7. con le frecce del mese le schede dei budget si richiudono (lo scheletro le smonta), le sezioni e le schede dei fondi no: decidere se va bene;
  8. le sezioni restano aperte o chiuse come le lascia la persona, anche quando «Fondi» compare o scompare;
  9. durante una rilettura per cambio di spazio la sezione «Fondi» sparisce e ricompare con le schede chiuse;
  10. spazi fra gli span della testa delle schede (TestaScheda) e del pulsante di Richiudibile.
  Scenario tastiera (WCAG: 2.1 AA, nessuna deroga): Tab e Maiusc+Tab su «Budget e fondi» e sulla scheda «Fondi» di Home.
- Il workspace di Synapse non carica Eton.csproj in questo worktree («Package 'Microsoft.Extensions.Validation' 10.0.10 has a known high severity vulnerability»): `diagnostics` e `impact` hanno lavorato senza il workspace completo. Build e test invece sono verdi.

DECISIONI DELL'UTENTE QUI: nessuna

DA RATIFICARE:
- Il «Vedi tutte» di un fondo porta alla pagina della sua ricorrente (`expenses/recurring/{id}`), che mostra già lo stato e le spese del periodo. La guida ha una pagina «Fondo» a sé, che non esiste ancora. Raccomandazione: tenerlo così finché l'unità 16 o una successiva non fa la pagina del fondo.
- Il rimasto di un fondo è calcolato sul periodo della ricarica in corso (dall'ultima ricarica alla prossima), non sul mese di calendario come nella pagina di riferimento: sono le regole di `CalcoliFondo.Stato` già esistenti, che il mandato dice di non cambiare. Raccomandazione: tenerlo; la scheda dice il periodo («Periodo dal … al …»).
- Le frecce del mese cambiano solo la sezione «Budget del mese»; i fondi non dipendono dal mese mostrato. Raccomandazione: tenerlo.
- Il fondo la cui prima ricarica non è ancora arrivata non ha una scheda: compare una riga «la prima ricarica arriva il …». Raccomandazione: tenerlo.

SEGNALAZIONI: nessuna

NOTE: allapertura-assegna-il-fondo-preselezion-a4766012, budget-con-una-rilettura-in-volo-un-camb-41845a7f

COMMIT: 4c8f017 (branch 15-budget-e-fondi; 25 files changed, 1594 insertions(+), 110 deletions(-)); non pushato, il merge lo fa il capo
