UNITÀ: 21 — ESITO: FATTO
TOCCATI:
  Pages/Budget.razor → +269/−78
  Pages/Budget.razor.css → +6/−3
  Shared/SchedaCarta.razor (nuovo) → +150/−0
  Shared/SchedaCarta.razor.css (nuovo) → +14/−0
  Shared/PannelloCarta.razor (nuovo) → +310/−0
  Shared/PannelloTrasferimento.razor (nuovo) → +212/−0
  Shared/SegnaSpesa.cs → +57/−2
  Shared/PannelloSpesa.razor → +46/−34
  Pages/SpesaEdit.razor → +80/−49
  Pages/Spese.razor → +68/−2
  Shared/DettaglioSpesa.razor → +9/−1
  Services/ExpenseRepository.cs → +7/−17
  Pages/SpeseTabella.razor → +2/−2
  Services/LimitiCampi.cs → +3/−0
  Pages/Home.razor → +1/−1
  Shared/NavigazioneSpese.razor → +1/−1
  wwwroot/css/app.css → +2/−0
  Eton.Tests/LimitiCampiTests.cs → +13/−2
  Eton.Tests/SegnaSpesaTests.cs → +54/−0
  handoff/21-schermo-carte/brief-implementer-1..7.md (nuovi)

REVIEW:
review: 1 — test rossi (LimitiCampi delle carte, SegnaSpesa.Apri con la carta, PagataCon)
  bug-hunter      RILIEVI: 2
  conformity      RILIEVI: 1
  threat-hunter   RILIEVI: 0
  backend-expert  RILIEVI: 2
  test rosso      I_vincoli_delle_carte_hanno_una_frase: LimitiCampiTests.cs:42 … Assert.NotNull() Failure: Value is null
  test rosso      La_forma_del_nome_della_carta_dice_cosa_manca: LimitiCampiTests.cs:46 Assert.Contains() Failure: Sub-string not found String: null Not found: "nome"
  test rosso      Eton.Tests/SegnaSpesaTests.cs: SegnaSpesaTests.cs:44:26 error CS1739: The best overload for 'Apri' does not have a parameter named 'carta' [Eton.Tests]
  checker         VERDETTI: fondati 3 · infondati 0 · fuori scope 0 · non verificabili 0
                  ROSSO: confermati 3 · non confermati 0 · non verificabili 0

review: 3 — «Pagata con», SalvaAsync unica, registro e dettaglio
  bug-hunter      RILIEVI: 3
  conformity      RILIEVI: 1
  threat-hunter   RILIEVI: 0
  backend-expert  RILIEVI: 5
  checker         VERDETTI: fondati 1 · infondati 0 · fuori scope 3 · non verificabili 0

review: 2 — pagina «Carte e budget», PannelloCarta, PannelloTrasferimento
  bug-hunter      RILIEVI: 5
  conformity      RILIEVI: 4
  threat-hunter   RILIEVI: 0
  backend-expert  RILIEVI: 5
  checker         VERDETTI: fondati 9 · infondati 0 · fuori scope 0 · non verificabili 0

review: 4 — correzioni del giro 3
  bug-hunter      RILIEVI: 1
  conformity      RILIEVI: 2
  threat-hunter   RILIEVI: 0
  backend-expert  non lanciato — 4 files changed, 109 insertions(+), 63 deletions(-)
                  · 0 create mode · 0 dichiarazioni/endpoint
  checker         VERDETTI: risolti 8 · non risolti 0 · non verificabili 0
  checker         VERDETTI: fondati 1 · infondati 0 · fuori scope 2 · non verificabili 0

review: 5 — correzioni del giro 2 (SchedaCarta)
  bug-hunter      RILIEVI: 2
  conformity      RILIEVI: 1
  threat-hunter   RILIEVI: 0
  backend-expert  RILIEVI: 3
                  NON VERIFICABILE — per live-testing/ui-critic: due link alla stessa pagina nelle note di riepilogo su mobile
                  NON VERIFICABILE — per live-testing/ui-critic: pillola dentro `.bf-nome` su larghezze strette
                  NON VERIFICABILE — per live-testing/ui-critic: `.carta-persone` con due valori
                  NON VERIFICABILE — per live-testing/ui-critic: resa del CSS di SchedaCarta con `::deep`
                  NON VERIFICABILE — per live-testing/ui-critic: testo d'errore mentre si scrive solo «-» nel saldo iniziale
  checker         VERDETTI: fondati 3 · infondati 0 · fuori scope 0 · non verificabili 0

review: 6 — correzioni del giro 4 (registro, PagataCon.Opzioni)
  bug-hunter      RILIEVI: 0
  conformity      non lanciato — 4 files changed, 22 insertions(+), 9 deletions(-)
  threat-hunter   RILIEVI: 0
  backend-expert  non lanciato — 4 files changed, 22 insertions(+), 9 deletions(-)
                  · 0 create mode · 0 dichiarazioni/endpoint
  checker         VERDETTI: risolti 17 · non risolti 0 · non verificabili 0

review: 7 — correzioni del giro 5
  bug-hunter      RILIEVI: 0
  conformity      RILIEVI: 0
  threat-hunter   RILIEVI: 0
  backend-expert  non lanciato — 5 files changed, 34 insertions(+), 50 deletions(-)
                  · 0 create mode · 0 dichiarazioni/endpoint
  checker         VERDETTI: risolti 6 · non risolti 0 · non verificabili 0
  ui-critic       non lanciato — §7 alla sessione con l'utente (mandato, GATE)
  live-testing    non lanciato — §7 alla sessione con l'utente (mandato, GATE)

CONTRATTI:
  Shared/SegnaSpesa.cs:33  public void Apri(ElementReference? invocante, string? categoria = null, Guid? fondo = null, Guid? carta = null)
  Shared/SegnaSpesa.cs:55  public static class PagataCon
  Shared/SegnaSpesa.cs:62  public static string Valore(Guid? fondo, Guid? carta)   (ArgumentException se entrambi)
  Shared/SegnaSpesa.cs:72  public static string Valore(VoceCarta voce)   (un fondo vince sulla carta collegata)
  Shared/SegnaSpesa.cs:75  public static (Guid? Fondo, Guid? Carta) Leggi(string? valore)
  Shared/SegnaSpesa.cs:88  public static string Etichetta(VoceCarta v)
  Shared/SegnaSpesa.cs:95  public static List<VoceCarta> Opzioni(Guid spazioId, IReadOnlyList<Card> carte, IReadOnlyList<RecurringExpense> regole)
  Shared/SegnaSpesa.cs:100 public static string Spiega(VoceCarta v)
  Services/ExpenseRepository.cs:329  public async Task<RisultatoSalvataggio<Expense>> SalvaAsync(Guid speseId, int versioneLetta, decimal importo, string descrizione, string categoria, DateTime data, Guid? fondo, Guid? carta)
      — l'unica rimasta: scrive SEMPRE fondo e carta. Tolti l'overload a 7 argomenti e SalvaCorpoAsync (contratto dell'unità 19 cambiato, come chiedeva il PERIMETRO: «solo per fondere le due SalvaAsync»).
  Shared/SchedaCarta.razor:70-89  [Parameter] VoceCarta Voce, DatiCarte Dati, Func<Guid?, string?> NomeDi, bool Condiviso, bool Fermo, EventCallback<ElementReference> OnTrasferisci/OnSegna/OnGestisci, EventCallback OnCambiata
  Shared/PannelloCarta.razor:84-95  [Parameter] bool Aperto, Guid SpazioId, string NomeSpazio, Card? Carta (null = nuova), bool CiSonoAltre, ElementReference? Invocante, EventCallback OnChiudi, EventCallback OnSalvata (= «rileggi la pagina», non chiude)
  Shared/PannelloTrasferimento.razor:88-102  [Parameter] bool Aperto, Guid SpazioId, string NomeSpazio, IReadOnlyList<VoceCarta> Voci, Guid? Verso, Guid? Da (null = «Da fuori»), ElementReference? Invocante, EventCallback OnChiudi, EventCallback OnSalvato
  Servizi dell'unità 19 (CalcoliCarte, CarteRepository), Models/, CalcoliSpese, CalcoliBudget: non toccati.

ADJUDICA:
- bug-hunter BH1-1: fondato → corretto (errore del brief) — l'array delle migrazioni in Ogni_vincolo_tradotto_esiste_nella_migrazione non leggeva la migration delle carte — `"20261218000000_carte.sql"` aggiunto
  verificato: risolto (checker giro 4, VERDETTI: risolti 8) — Eton.Tests/LimitiCampiTests.cs
- conformity CO1-1: fondato → corretto (errore del brief) — stesso punto di BH1-1
  verificato: risolto (checker giro 4) — Eton.Tests/LimitiCampiTests.cs
- bug-hunter BH2-1: fondato → corretto — InlineData dei valori non nostri (`fondo:non-un-guid`, `carta:`) — Eton.Tests/SegnaSpesaTests.cs, Leggi_un_valore_che_non_e_nostro_da_nessuno
  verificato: risolto (checker giro 4) — Eton.Tests/SegnaSpesaTests.cs
- backend-expert BE1-1: fondato → corretto — overload `Valore(VoceCarta)` — `public static string Valore(VoceCarta voce)`
  verificato: risolto — Shared/SegnaSpesa.cs:72
- backend-expert BE2-1: fuori scope — PagataCon in un file suo: un .cs nuovo in Shared non è un componente, resta in SegnaSpesa.cs — `public static class PagataCon`
- bug-hunter BH1-3: fondato → corretto — un fondo con carta collegata archiviata spariva dalle opzioni — `voci = CalcoliCarte.Elenco(spazio.Value, new DatiCarte(carte, regole, [], []), conArchiviate: true).Where(v => …`
  verificato: risolto — Shared/PannelloSpesa.razor:439
- bug-hunter BH2-3: fondato → corretto (errore del brief) — nomi delle carte nel registro letti a ogni lettura, saldo solo quando serve — `var carte = await Carte.ElencaAsync(attivo.Id);`
  verificato: risolto — Pages/Spese.razor:557-558
- bug-hunter BH3-3: fondato → corretto (errore del brief) — «non letti» esteso alle carte bloccava il campo — `private bool NonLetti => regoleNonLette || (carteNonLette && spesa?.CardId is not null);`
  verificato: risolto — Pages/SpesaEdit.razor:259
- conformity CO1-3: fuori scope — Pages/RicorrenteEdit.razor:28 dice ancora «Pagata da»: file fuori perimetro — `Pagata da`
- backend-expert BE1-3: fondato → corretto — condizioni di Opzioni con al più due fatti — `if (fondoAttuale is not null && voci.All(v => v.Fondo?.Id != fondoAttuale.Id)) voci.Add(new VoceCarta(null, fondoAttuale, 0));`
  verificato: risolto — Pages/SpesaEdit.razor:273
- backend-expert BE2-3: fondato → corretto — frasi duplicate portate in PagataCon.Spiega — `public static string Spiega(VoceCarta v) => v.Fondo is not null`
  verificato: risolto — Shared/SegnaSpesa.cs:94-96
- backend-expert BE3-3: fondato → corretto — una sola chiamata a Elenco — `principale = CalcoliCarte.Elenco(attivo.Id, dati).FirstOrDefault(v => v.Principale);`
  verificato: risolto — Pages/Spese.razor:577
- backend-expert BE4-3: fondato → corretto — costanti dei prefissi — `if (valore.StartsWith(PrefissoFondo, StringComparison.Ordinal) && Guid.TryParse(valore.AsSpan(PrefissoFondo.Length …`
  verificato: risolto — Shared/SegnaSpesa.cs:79
- backend-expert BE5-3: fondato → corretto — nomi dei campi che dicono cosa (`regoleNonLette`, `carteNonLette`) — `private bool NonLetti => regoleNonLette || …`
  verificato: risolto — Pages/SpesaEdit.razor:259
- bug-hunter BH1-4: fondato → corretto — una lettura in volo riscriveva la cache del saldo dopo SuSegnata — contatore `generazioneSaldo`
  verificato: risolto — Pages/Spese.razor:582
- conformity CO1-4: fondato → corretto (errore del brief) — FirstOrDefault al posto dell'helper Principale — `principale = CalcoliCarte.Principale(CalcoliCarte.Elenco(attivo.Id, dati));`
  verificato: risolto — Pages/Spese.razor:584
- conformity CO2-4: fondato → corretto (errore del brief) — regola delle opzioni scritta due volte — `public static List<VoceCarta> Opzioni(…)`
  verificato: risolto — Shared/SegnaSpesa.cs:95
- bug-hunter BH1-2: fondato → corretto — su Conflitto la versione aggiornata era scartata — EsitoScrittura prende `risultato.Aggiornata`
  verificato: risolto — Shared/PannelloCarta.razor:266
- bug-hunter BH2-2: fondato → corretto — il bool di ScegliPrincipaleAsync non era controllato — `if (!await Carte.ScegliPrincipaleAsync(SpazioId, cartaId))`
  verificato: risolto — Shared/PannelloCarta.razor:238
- bug-hunter BH3-2: fondato → corretto — il saldo iniziale rifiutava 0 e importi negativi — verifica sul testo senza «-»
  verificato: risolto — Shared/PannelloCarta.razor:131
- bug-hunter BH4-2: fondato → corretto — «Trasferisci» su un fondo con carta archiviata — `@if (voce.Carta is not null && !voce.Archiviata)`
  verificato: risolto — Pages/Budget.razor:485
- bug-hunter BH5-2: fondato → corretto — «Riprova» mancava con i soli fondi non letti — `@if (fondiNonLetti)`
  verificato: risolto — Pages/Budget.razor:90
- conformity CO1-2: fondato → corretto — l'etichetta delle opzioni del trasferimento non usava PagataCon.Etichetta — `<option value=…>@PagataCon.Etichetta(v)</option>`
  verificato: risolto — Shared/PannelloTrasferimento.razor:27
- conformity CO2-2: fondato → corretto — la pagina non rileggeva dopo una scrittura riuscita seguita da un errore — `await OnSalvata.InvokeAsync();`
  verificato: risolto — Shared/PannelloCarta.razor:219
- conformity CO3-2: fondato → corretto — TestaScheda torna alla firma di HEAD più `pillole = null` — `private RenderFragment TestaScheda(string …`
  verificato: risolto — Pages/Budget.razor:447
- conformity CO4-2: fondato → corretto — `.si-ripete` riusata fuori senso: classe nuova `.pannello-staccato` — `<div class="pannello-staccato">`
  verificato: risolto — Shared/PannelloCarta.razor:65
- backend-expert BE1-2: fondato → corretto — il corpo della scheda carta diventa il componente SchedaCarta con il suo stato
  verificato: risolto — Shared/SchedaCarta.razor.css:1-32 (poi ridotto a `.carta-persone` dal giro 7, BE3-5)
- backend-expert BE2-2: fondato → corretto — TestaCarta e Pillole a sé, SottoFondo inline — `private RenderFragment TestaCarta(VoceCarta v) => …`
  verificato: risolto — Pages/Budget.razor:455
- backend-expert BE3-2: fondato → corretto — distinzione carta / fondo con stato / fondo senza stato una volta nel foreach — `else if (fondi.FirstOrDefault(…`
  verificato: risolto — Pages/Budget.razor:108
- backend-expert BE4-2: fuori scope — TIPO progetto: un guscio comune per i pannelli laterali (PannelloSpesa, PannelloCarta, PannelloTrasferimento) è una decisione di progetto per l'utente
- backend-expert BE5-2: fondato → non corretto (bassa) — bind di un `Guid?` su select con valore "" non verificato senza browser; va nel §7
- bug-hunter BH1-5: fondato → corretto — «Trasferisci» e «Gestisci» del fondo passavano il pulsante di «Segna» come invocante — `@ref="pulsantiFondo[(fondo.Id, PulsanteTrasferisci)]"`
  verificato: risolto — Pages/Budget.razor:489
- bug-hunter BH2-5: fondato → corretto — due fonti per la carta in gestione — `<h2 id="@idTitolo">@(Carta is null ? "Nuova carta" : corrente?.Name)</h2>`
  verificato: risolto — Shared/PannelloCarta.razor:15
- conformity CO1-5: fondato → corretto — prefisso di log — `Diagnostica.ErroreGestito($"[Carte] Trasferimento non annullato: {ex.Message}");`
  verificato: risolto — Shared/SchedaCarta.razor:121
- backend-expert BE1-5: fondato → corretto — stesso punto di BH2-5, guardia semplice in OnParametersSet — `if (!Aperto || eraAperto) return;`
  verificato: risolto — Shared/PannelloCarta.razor:140-143
- backend-expert BE2-5: fondato → corretto — scritture dentro condizioni in corto circuito — `var principaleDaCambiare = !corrente.Archived && principale != corrente.IsPrimary;`
  verificato: risolto — Shared/PannelloCarta.razor:225-233
- backend-expert BE3-5: fondato → corretto — copie CSS in SchedaCarta sostituite da `.griglia-bf ::deep` — `.griglia-bf ::deep .bf-azioni { … }`
  verificato: risolto — Pages/Budget.razor.css:45-46,64-65,67-68
  (nota di backend-expert fuori mandato, Movimenti a ogni render → calcolati in OnParametersSet: verificato: risolto — Shared/SchedaCarta.razor:98)
  Campione sugli infondati: nessun infondato in tutta l'unità.

FUORI SCOPE:
  - Pages/RicorrenteEdit.razor:28 dice ancora «Pagata da» (CO1-3): fuori perimetro; da rinominare in «Pagata con» in un'unità che lo tocchi.
  - Il chip del filtro «Pagata da» in Pages/Spese.razor:153: è il filtro per persona (chi ha pagato), non la carta; lasciato com'è.
  - Home, scheda Fondi con le carte: non fatto. La scheda di Home è un elenco compatto che oggi legge solo le regole; mostrare le carte vuol dire leggere i dati delle carte (LeggiDatiAsync) anche in Home, con il ripiego per la tabella che non c'è: non «costa poco». In Home è cambiato solo il testo del link.
  - BE4-2 (TIPO progetto): guscio comune dei pannelli laterali, decisione per l'utente.
  - BE5-2 (bassa): select con `Guid?` e valore "" in PannelloTrasferimento, da guardare al §7.
  - «Importa da Satispay come oggi»: in Pages/Budget.razor di HEAD non esiste nessuna azione di import Satispay; «come oggi» = assente, non aggiunta.

GATE: mcp__synapse__build root=G:\Sviluppo\Eton\.unita\21-schermo-carte → build: succeeded — 0 errors, 4 warnings — 3.2s — root: G:/Sviluppo/Eton/.unita/21-schermo-carte (warning preesistenti: NU1903 su Microsoft.Extensions.Validation e xUnit2029 in CarteSchemaTests)
GATE: mcp__synapse__test root=G:\Sviluppo\Eton\.unita\21-schermo-carte → test: 0 failed, 641 passed, 0 skipped — 11.0s — root: G:/Sviluppo/Eton/.unita/21-schermo-carte

§7 PER IL COORDINATORE (con l'utente, a 390 e a 1280 px), /expenses/budgets e registro:
  1. Senza la migration delle carte applicata: la sezione «Carte» mostra i fondi come carte con la frase «Le carte non si leggono ancora: qui vedi i fondi.»; la pagina non si rompe; «Riprova» c'è.
  2. Con la migration: «Nuova carta» (nome, saldo iniziale vuoto/0/-50, principale sì/no) → la scheda nasce chiusa, col saldo grande e la pillola «principale»; un secondo «Nuova carta» con principale sposta la pillola.
  3. Scheda aperta: ultimi tre movimenti con chi; «Vedi tutti i movimenti» espande; in uno spazio condiviso il totale per persona (`.carta-persone`, anche con due valori a 390 px).
  4. «Trasferisci»: da principale preselezionata o «Da fuori», importo, data, nota; poi annulla dal movimento (conferma in due tempi). Il select con «Da fuori» (BE5-2) salva davvero senza origine.
  5. «Gestisci»: rinomina, archivia/riattiva, cambia principale; mostra/nascondi archiviate; la pillola «archiviata».
  6. Scheda di un fondo: riporto, avvertenza sotto il 20%, «Segna una spesa dal fondo», e il fuoco che torna sul pulsante giusto chiudendo ciascun pannello (Trasferisci / Segna / Gestisci).
  7. «Pagata con» in Segna spesa e nella modifica di una spesa: elenco unico carte + fondi, la preselezione da una carta, la frase sotto; un fondo con carta archiviata c'è ancora.
  8. Registro: la riga «Carta principale «X»: saldo … · Vedi le carte» sotto il riepilogo (due link alla stessa pagina a 390 px), «· carta» nella seconda riga di una spesa, «Pagata con» nel dettaglio.
  9. Le cinque righe NON VERIFICABILE del tracciato (giro 5), compreso il messaggio d'errore mentre nel saldo iniziale c'è solo «-».
  10. Pillole, barra laterale e menu dicono «Carte e budget»; giro di Tab e Maiusc+Tab sulla pagina e nei due pannelli.

SCOSTAMENTI:
  - Test esistente modificato: Eton.Tests/LimitiCampiTests.cs, Ogni_vincolo_tradotto_esiste_nella_migrazione, l'array delle migrazioni lette ora include "20261218000000_carte.sql" (senza, i vincoli nuovi delle carte non si potevano verificare). Non è solo l'etichetta rinominata che il GATE ammetteva.
  - Contratto dell'unità 19 cambiato: le due SalvaAsync sono fuse in una (ammesso dal PERIMETRO); chi salva una spesa ora deve passare la carta che ha, o la azzera.
  - «Vedi tutte» delle carte è un'espansione dentro la scheda («Vedi tutti i movimenti»), non una pagina a parte: non esiste una pagina dei movimenti.
  - L'annullamento di un trasferimento chiama OnCambiata anche quando fallisce: una rilettura in più, innocua.
  - Con fondi non letti e nessuna carta compaiono insieme l'avviso d'errore e «Ancora nessuna carta».
  - Il bug-hunter del giro 4 ha dichiarato di aver compilato (il brief diceva di non farlo); nessun implementer era attivo in quel momento.
  - Nessuna domanda al capo. Nessun lavoro nuovo arrivato. Nessuna scrittura in database.
  - Le righe NON VERIFICABILE restano nel tracciato: le prova il coordinatore al §7 (mandato, GATE).

DECISIONI DELL'UTENTE QUI: nessuna

DA RATIFICARE:
  - Nome della pagina «Carte e budget» (pillole, barra laterale, menu, titolo): deviazione dalla guida chiesta dal mandato. Raccomando di tenerlo.
  - «principale» e «archiviata» usano la pillola esistente `.stato-pill`, nessun valore visivo nuovo. Raccomando di tenerlo.
  - Classe nuova `.pannello-staccato` in app.css (bordo in alto e margine, stessi valori di `.si-ripete`) per le azioni di archiviazione nel pannello. Raccomando di tenerla.
  - Il saldo iniziale ammette zero e importi negativi (un conto in rosso). Raccomando di tenerlo.
  - «Vedi tutte» diventa «Vedi tutti i movimenti» dentro la scheda. Raccomando di tenerlo finché non serve una pagina dei movimenti.
  - Home: la scheda Fondi non mostra le carte (FUORI SCOPE, col perché). Raccomando un passo a sé se l'utente le vuole lì.
  - Le schede delle carte nascono chiuse: il saldo si vede già nella testa. Annullabile cambiando lo stato iniziale di Richiudibile.

SEGNALAZIONI: nessuna
NOTE: salvaasync-scrive-sempre-fondo-e-carta-c-fdb4b96b, allapertura-assegna-pagatacon-dopo-leggi-36f5e537 (ritirate le superate salvaasync-a-7-argomenti-non-tocca-card--b0abe82e e allapertura-assegna-il-fondo-preselezion-a4766012)
COMMIT: 411fbe0f82fdd0e70d96e696c3ed9573b1e77e5b (branch 21-schermo-carte; push non fatto: lo fa il capo)
