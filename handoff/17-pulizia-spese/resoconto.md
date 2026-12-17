UNITÀ: 17 — ESITO: FATTO

Cosa cambia per chi usa l'app: niente, salvo un caso raro, ed è la correzione chiesta (il residuo BH2-3): se si cambia spazio mentre Spese, Budget o la tabella delle spese stanno rileggendo, la pagina mostra il caricamento invece di lasciare per un momento i dati del vecchio spazio sotto il nome del nuovo. Le sei voci del mandato sono chiuse tutte.

TOCCATI:
- Shared/PaginaRegistro.cs → +83/−6
- Pages/Budget.razor → +19/−70
- Pages/Spese.razor → +24/−82
- Pages/Home.razor → +2/−2
- Pages/Ricorrenti.razor → +2/−4
- wwwroot/css/app.css → +2/−1
- Services/CalcoliBudget.cs → +5/−2
- Services/CalcoliRegistro.cs → +0/−7
- Services/CalcoliRicorrenti.cs → +2/−2
- Services/CalcoliSpese.cs → +1/−1
- Services/CategorieSpesa.cs → +7/−0
- Services/SezioniRicorrenti.cs → +1/−4
- Eton.Tests/CalcoliBudgetTests.cs → +8/−0
- Eton.Tests/CalcoliRegistroTests.cs → +0/−10
- Eton.Tests/CategorieSpesaTests.cs → +10/−0
- .synapse/memory/issue/budget-con-una-rilettura-in-volo-un-camb-41845a7f.md → +2/−1 (ritirata)
- .synapse/memory/issue/spesetabella-ha-un-flag-rileggo-gemello--7b3390c9.md, .synapse/memory/pitfall/icona-disegna-a-stroke-width-1-75-una-re-12676417.md → nuove
- handoff/17-pulizia-spese/brief-implementer-1.md, -2.md, -3.md → nuovi

REVIEW:
review: A — Services e test (brief-implementer-1.md)
  bug-hunter      RILIEVI: 0
  conformity      RILIEVI: 1
  threat-hunter   RILIEVI: 0
  backend-expert  non lanciato — 8 files changed, 29 insertions(+), 21 deletions(-)
                  · 0 create mode · 0 dichiarazioni/endpoint
review: B — pagine, PaginaRegistro e CSS (brief-implementer-2.md)
  bug-hunter      RILIEVI: 0
  conformity      RILIEVI: 2
  threat-hunter   RILIEVI: 0
  backend-expert  RILIEVI: 3
                  NON VERIFICABILE — per live-testing/ui-critic: in Budget e Home l'icona d'avviso ora arriva da Shared/Icona.razor (attributo stroke-width="1.75", classe .icona-svg con display:block e 22px); la resa identica a prima dipende da `.avvertenza svg` in wwwroot/css/app.css:3086 (16px e stroke-width: 2 che vince sull'attributo). Letto nel CSS, non visto a schermo.
  checker         VERDETTI: fondati 2 · infondati 0 · fuori scope 1 · non verificabili 0
                  (istruttoria dei 3 rilievi di conformity dei brief A e B)
  conformity      (riga di NON VERIFICABILE, ricopiata) NON VERIFICABILE — per live-testing/ui-critic: la resa di `.avvertenza svg` con la classe `icona-svg` (display:block, width:22px). `.avvertenza svg` ha più specificità e la dimensione dovrebbe restare 16px. Il `display` dell'svg diventa block, ma resta figlio di un contenitore flex, quindi dovrebbe cambiare poco o nulla. Non l'ho verificato a schermo.
  live-testing    rinviato — GATE del mandato: §7 alla sessione con l'utente
  ui-critic       rinviato — tabella §7 riga 3 (app.css toccato): con live-testing, alla sessione con l'utente
review: C — correzioni (brief-implementer-3.md)
  bug-hunter      RILIEVI: 0
  threat-hunter   RILIEVI: 0
  conformity      non lanciato — cumulativo 8 files changed, 29 insertions(+), 21 deletions(-) + 6 files changed, 137 insertions(+), 162 deletions(-) → 15 files changed, 166 insertions(+), 191 deletions(-)
  backend-expert  non lanciato — cumulativo come sopra · 0 create mode · 0 dichiarazioni/endpoint
  checker         VERDETTI: fondati 4 · infondati 0 · fuori scope 0 · non verificabili 0 (fondati = risolti)
                  (istruttoria delle 4 correzioni)

CONTRATTI: nessun contratto nuovo; nomi cambiati o resi riusabili:
- Services/CategorieSpesa.cs:78 `public static string Iniziale(string? categoria)` (era CalcoliRegistro.Iniziale)
- Services/CalcoliBudget.cs:122 `public static string? ClasseRimasto(decimal rimasto) => rimasto < 0 ? "neg" : rimasto == 0 ? "zero" : null;`
- Services/CalcoliSpese.cs:37 `internal static bool ContaNelMese(Expense s) => s.Kind != TipoMovimento.Entrata && s.FundId is null;`
- Services/CalcoliRicorrenti.cs:287 `internal static decimal QuotaMensile(RecurringExpense r) => r.Amount / r.EveryMonths;` e :288 `internal static decimal Arrotonda(decimal importo) => Math.Round(importo, 2, MidpointRounding.AwayFromZero);`
- Shared/PaginaRegistro.cs:51 `protected bool rileggendo;` · :138 `protected async Task RileggiInCoda()` · :167 `protected async Task RileggiERidisegna()` · :178 `protected override async Task OnAfterRenderAsync(bool firstRender)`. Una pagina derivata che sovrascrive OnAfterRenderAsync deve chiamare base (oggi solo Spese, e lo fa).

ADJUDICA:
- conformity CF1-1: fondato → corretto — il test di Iniziale era rimasto in CalcoliRegistroTests dopo lo spostamento del metodo — `Assert.Equal("C", CategorieSpesa.Iniziale("casa"));`
  verificato: risolto — Eton.Tests/CategorieSpesaTests.cs:157 `public void Iniziale_prende_il_primo_carattere_intero_anche_con_un_emoji()`
- conformity CF1-2: fondato → corretto — i summary dicevano che PrimaDiRicaricare la usa solo Spese, ma la sovrascrive anche SpeseTabella — `/// di spazio. Oggi la usa solo Spese.`
  verificato: risolto — Shared/PaginaRegistro.cs (summary di PrimaDiRicaricare) `/// di spazio. Oggi la usano Spese e SpeseTabella.`
- conformity CF2-2: fuori scope — SpeseTabella ha un flag `rileggo` gemello di `rileggendo`; il file non è nel PERIMETRO — `rileggo = true;`
- backend-expert BE1-2: fondato → corretto — guardia di SuCambioSpazio con sette termini su due livelli — `if (inCaricamento || rileggendo || ScartaCambioSpazio())`
  verificato: risolto — Shared/PaginaRegistro.cs (SuCambioSpazio) `if (inCaricamento)` { ramo BH2-3; `return;` } `if (rileggendo || ScartaCambioSpazio()) return;`
- backend-expert BE2-2: fondato → corretto — commenti orfani in Spese.razor dopo lo spostamento della guardia — `// ScartaCambioSpazio: la guardia della rilettura (rileggendo) ora sta in Shared/PaginaRegistro.cs, e`
  verificato: risolto — Pages/Spese.razor:174 `@* Il riepilogo e i chip qui sopra restano a schermo, e solo l'elenco delle spese cede il posto a <Scheletro> (il campo rileggendo: Shared/PaginaRegistro.cs)`
- backend-expert BE3-2: fuori scope — ScartaCambioSpazio resta con un solo override (SpeseTabella), che restituisce un gemello di `rileggendo`; toglierlo tocca Pages/SpeseTabella.razor, fuori perimetro — `protected override bool ScartaCambioSpazio() => rileggo;`
Riverificato a campione: nessun infondato da riverificare (zero infondati). Il rilievo di concorrenza (ramo BH2-3) l'ho riletto io nel codice: il `finally` di Carica rimette caricato = true e il ciclo rilegge finché lo spazio letto non è quello attivo (Shared/PaginaRegistro.cs, Carica).

FUORI SCOPE:
- CF2-2 / BE3-2: Pages/SpeseTabella.razor ha ancora un suo flag `rileggo` e l'unico override di ScartaCambioSpazio, gemelli di `rileggendo` della base. Portarla su `rileggendo` toglierebbe l'ultimo override e il punto di estensione. Costo dichiarato da backend-expert: nelle azioni di massa `rileggendo` coprirebbe anche la scrittura, non solo la rilettura. Nota issue aperta: spesetabella-ha-un-flag-rileggo-gemello--7b3390c9.
- Tratto dell'icona d'avviso: Ricorrenti (in `.sotto-soglia`) la disegna a 1.75, Budget e Home (in `.avvertenza`) a 2, come prima di questa unità. Uniformarlo è un cambio visibile: decisione della guida, non di questa pulizia.

GATE: mcp__synapse__test root=G:\Sviluppo\Eton\.unita\17-pulizia-spese → test: 0 failed, 609 passed, 0 skipped — 5.1s — root: G:/Sviluppo/Eton/.unita/17-pulizia-spese (608 su main + 1 test di caratterizzazione di ClasseRimasto; build compresa)

SCOSTAMENTI:
- §7 (live-testing e ui-critic) non fatto qui: il GATE del mandato lo assegna alla sessione con l'utente, insieme a quello delle unità 15 e 16. Da guardare: (1) Budget e Home, schede di un fondo sotto il 20%: l'icona d'avviso deve avere tratto, misura (16px) e colore di prima; (2) le due righe NON VERIFICABILE del tracciato; (3) cambio di spazio dalla Home mentre Spese o Budget rileggono (per esempio subito dopo aver segnato una spesa): deve comparire il caricamento, poi i dati del nuovo spazio.
- Il ramo BH2-3 sta in PaginaRegistro e vale quindi anche per Pages/SpeseTabella.razor (file non toccato): lì, con un caricamento in volo, un cambio di spazio ora mostra il caricamento invece dei dati del vecchio spazio. È la stessa correzione, non un effetto collaterale.
- Nota di memoria budget-con-una-rilettura-in-volo-un-camb-41845a7f ritirata a correzione fatta, come chiede il mandato.
- Il commento in Pages/Spese.razor sopra PrimaDiRicaricare che apre con «ScartaCambioSpazio:» è tenuto apposta, ridotto a rimando: Pages/SpeseTabella.razor:327 (non toccato) vi rimanda.
- Nessuna domanda al capo.

DECISIONI DELL'UTENTE QUI: nessuna

DA RATIFICARE:
- La regola del rimasto sta in Services/CalcoliBudget.cs (ClasseRimasto), anche se restituisce nomi di classi CSS e serve pure ai fondi: in Services non c'era un precedente, ed è il posto comune già usato da Budget, Home e Ricorrenti. Raccomandazione: tenere; annullabile spostandola in un file di Shared/.
- In app.css `.avvertenza svg` porta `stroke-width: 2` per tenere il tratto di prima ora che l'icona arriva da Icona.razor (che disegna a 1.75). Raccomandazione: tenere finché la guida non decide un tratto unico.
- Nomi nella base: `rileggendo`, `RileggiInCoda`, `RileggiERidisegna` (non `rileggoMese`/`RileggiMese`, perché la base serve anche Note e Collezioni e SpeseTabella ha già `rileggo` e `Rileggi`). Raccomandazione: tenere.

SEGNALAZIONI: nessuna

NOTE: icona-disegna-a-stroke-width-1-75-una-re-12676417, spesetabella-ha-un-flag-rileggo-gemello--7b3390c9

COMMIT: 2ae6469
