UNITÀ: 63 — ESITO: FATTO

GATE: mcp__synapse__test root=G:\Sviluppo\Eton\.claude\worktrees\mystifying-greider-839fab → test: 0 failed, 1212 passed, 0 skipped (sul commit 58e5556)

COMMIT: 869bab6c832c9f74ac24a6fbdf4d3817e4a26a99 lavoro · 58e5556bbc58a766f20835990c8da7a924ddc978 pulizia dei nomi vecchi in `:root`. Ramo `SYS/stoic-nash-fa8d83`. Nessun push, nessuna unione. `git merge-tree` col main locale del 23/12 non segnala conflitti di testo; build e test sull'unione non li ho lanciati.

FATTO per codice e test. **Nessuno ha ancora visto queste schermate in un browser**: i passi sono in `SCOSTAMENTI`, «Prova nel browser».

## TOCCATI

Lavoro (869bab6: 50 files changed, 2733 insertions(+), 828 deletions(-)):

- Test: `Eton.Tests/CalcoliSpendibileTests.cs` +71/−1 · `Eton.Tests/CartaRicorrentiTests.cs` +10/−0 · `Eton.Tests/IstruzioniAgenteTests.cs` +10/−0 · `Eton.Tests/PianiARateTests.cs` +13/−0 · `Eton.Tests/PrimaVoltaTests.cs` +59/−0 (nuovo) · `Eton.Tests/RecurringExpenseRepositoryTests.cs` +10/−0 · `Eton.Tests/SegnaSpesaTests.cs` +57/−53 · `Eton.Tests/TestiSegnaTests.cs` +96/−0 (nuovo)
- Pagine: `Layout/MainLayout.razor` +5/−27 · `Layout/MainLayout.razor.css` +0/−5 (eliminato) · `Pages/Home.razor` +368/−100 · `Pages/Home.razor.css` +50/−1 · `Pages/Profile.razor` +1/−1 · `Pages/RicorrenteEdit.razor` +17/−15 · `Pages/Ricorrenti.razor` +8/−19 · `Pages/Ricorrenti.razor.css` +3/−2 · `Pages/SpesaEdit.razor` +12/−10 · `Pages/Spese.razor` +17/−20 · `Pages/Spese.razor.css` +13/−0 · `Pages/SpeseTabella.razor` +2/−2
- Calcoli e dati: `Services/CalcoliBudget.cs` +11/−4 · `Services/CalcoliRicorrenti.cs` +13/−9 · `Services/CalcoliSpendibile.cs` +35/−9 · `Services/CarteRepository.cs` +4/−3 · `Services/ExpenseRepository.cs` +47/−29 · `Services/PrimaVolta.cs` +34/−0 (nuovo) · `Services/RecurringExpenseRepository.cs` +11/−2 · `Services/SpaceRepository.cs` +7/−1 · `Services/Testi.cs` +12/−0
- Componenti nuovi: `Shared/AvvisoSegna.razor` +334/−0 · `Shared/AvvisoSegna.razor.css` +82/−0 · `Shared/ComeCiArrivo.razor` +161/−0 · `Shared/ComeCiArrivo.razor.css` +8/−0 · `Shared/RiquadroCifra.razor` +65/−0 · `Shared/RiquadroCifra.razor.css` +53/−0 · `Shared/PannelloSpesa.razor.css` +113/−0 · `Shared/TestiSegna.cs` +129/−0 · `Shared/Uscita.cs` +27/−0
- Componenti cambiati: `Shared/PannelloSpesa.razor` +544/−376 · `Shared/SegnaSpesa.cs` +35/−34 · `Shared/BloccoLimiti.razor` +2/−2 · `Shared/BloccoLimiti.razor.css` +0/−3 · `Shared/DettaglioSpesa.razor` +3/−3 · `Shared/Disegno.razor` +70/−1 · `Shared/Disegno.razor.css` +15/−0 · `Shared/InvitoPrimiPassi.razor` +34/−6 · `Shared/TestataPagina.razor` +2/−3
- `wwwroot/agente/istruzioni.md` +2/−2 · `wwwroot/css/app.css` +46/−83 · `wwwroot/js/pannelli.js` +12/−2

Pulizia (58e5556): `wwwroot/css/app.css` +0/−23 · `Shared/SfondoNeurale.razor.css` +1/−1

## REVIEW

    review: C+D (modifica, ricorrenti, aspetto) — 19 files changed, 135 insertions(+), 170 deletions(-)
      bug-hunter      RILIEVI: 3
                      NON VERIFICABILE — per live-testing/ui-critic: resa della striscia di sfondo (`.in-spazio`, `.introduzione`) rispetto a testata, schede e anello del fuoco; bersaglio di «Vedi le carte» con margini negativi; fondo pagina a 390px.
      conformity      RILIEVI: 3
      threat-hunter   RILIEVI: 0
      backend-expert  RILIEVI: 3
      checker         VERDETTI C+D: fondati 5 · infondati 0 · fuori scope 1 · non verificabili 0 | correzioni: risolti 3 · non risolti 0 · in lavorazione 2 (i 2 poi verificati risolti nel giro di B)

    review: A (Home e cifra) — 11 files changed, 929 insertions(+), 116 deletions(-)
      bug-hunter      RILIEVI: 2
      conformity      RILIEVI: 8
                      NON VERIFICABILE — per live-testing/ui-critic: tinta del blocco limiti nei tre aspetti, allineamento degli importi di «Come ci arrivo».
      threat-hunter   RILIEVI: 0
      backend-expert  RILIEVI: 5
                      NON VERIFICABILE — ordine di `.btn.link` rispetto alle altre varianti.
      checker         VERDETTI A: fondati 10 · infondati 0 · fuori scope 0 · non verificabili 0 | correzioni: risolti 8 · non risolti 2 (seconda verifica: risolti 10 · non risolti 0)

    review: B (pannello e avviso) — 11 files changed, 1306 insertions(+), 487 deletions(-)
      bug-hunter      RILIEVI: 7
      conformity      RILIEVI: 8
                      NON VERIFICABILE — per live-testing/ui-critic: resa dell'avviso sopra la barra e delle tessere a tastiera aperta.
      threat-hunter   RILIEVI: 0
      backend-expert  RILIEVI: 5
      bug-hunter      RILIEVI: 1   (solo sulle correzioni: BH2-1)
      checker         VERDETTI: fondati 15 · infondati 0 · fuori scope 0 · non verificabili 0 — correzioni: risolti 14 · non risolti 1 (n.13) · non verificabili 0

    review: pulizia dei nomi vecchi (58e5556) — solo checker, sostituzione meccanica di 21 nomi
      checker         Alias tolti: risolti tutti e 21; SfondoNeurale: equivalente

      test rosso      PrimaVoltaTests e TestiSegnaTests: Eton.Tests/TestiSegnaTests.cs:13:20  error CS0246: The type or namespace name 'PrimaVolta' could not be found
      test rosso      L_annullamento_non_e_una_regola: Eton.Tests/SegnaSpesaTests.cs:14:32  error CS0117: 'EsitoSegna' does not contain a definition for 'Annullata'
      test rosso      L_entrata_alza_il_saldo_della_carta: Eton.Tests/SegnaSpesaTests.cs:368:93  error CS1501: No overload for method 'SpiegaEntrata' takes 2 arguments
      test rosso      Per_un_entrata_si_sceglie_solo_una_carta_usabile: Eton.Tests/SegnaSpesaTests.cs:393:83  error CS1739: The best overload for 'Sceglibili' does not have a parameter named 'entrata'
      test rosso      NonArrivate_dice_quanto_e_lasciato_fuori_dalla_cifra: Eton.Tests/CalcoliSpendibileTests.cs:436:30  error CS1061: 'Spendibile' does not contain a definition for 'NonArrivate'
      test rosso      AvvisoCarta_per_un_entrata_parla_di_entrate: Eton.Tests/CartaRicorrentiTests.cs:119:64  error CS1739: The best overload for 'AvvisoCarta' does not have a parameter named 'entrata'
      test rosso      Una_spesa_futura_con_carta_sta_fra_le_fisse_e_la_cifra_non_cambia: Assert.Equal() Failure: Values differ Expected: 995 Actual:   965
      test rosso      Una_spesa_futura_senza_carta_sta_fra_le_non_contate: Assert.Equal() Failure: Collections differ ↓ (pos 0) Expected: <generated>                         ["movimento", "Affitto"]
      test rosso      Le_istruzioni_dicono_che_un_entrata_puo_avere_la_carta: Assert.DoesNotContain() Failure: Sub-string found ↓ (pos 5803) String: ···"me a `p_card_id`.\n- Un'entrata non si col"···
      test rosso      Stato_conta_l_ultima_rata_di_un_piano_del_31: Assert.Equal() Failure: Values differ Expected: 2 Actual:   1
                      ROSSO: confermati 10 · non confermati 0 · non verificabili 0

Gli ultimi tre prima di `Stato_conta…` li ho visti rossi a lavoro finito, rimettendo la cartella sul codice di prima (a7e3293) coi soli test nuovi: è una prova fatta dopo, non prima, della modifica. `Stato_conta_l_ultima_rata_di_un_piano_del_31` l'ho visto rosso e poi verde io, il checker non l'ha contato nei 10.

## CONTRATTI

- `Services/CalcoliSpendibile.cs:29` `public static Spendibile? Calcola(Guid spazioId, DatiCarte dati, DateTime oggi, IReadOnlyList<Expense>? righeMese = null)`; campi nuovi `Carte` (:10), `NonArrivate` (:12), `SpeseFutureRimesse` (:14).
- `Services/CalcoliBudget.cs:24` `public static IReadOnlyList<CategoryBudget> PartonoDopo(IEnumerable<CategoryBudget> budget, DateTime oggi)` · `:120` `public static IReadOnlyList<Expense> UltimeSpese(IEnumerable<Expense> righe, string? categoria = null, int quante = 3)`
- `Services/SpaceRepository.cs:12` `public static string? Pagante(IEnumerable<Membro> membri, Expense spesa, Guid? mioId)`
- `Services/ExpenseRepository.cs:255` `public async Task PrimaOccorrenzaAsync(RecurringExpense regola, DateTime periodo, DateTime data)`
- `Services/RecurringExpenseRepository.cs:171` `public async Task<bool> EliminaConOccorrenzeAsync(Guid regolaId)`
- `Services/CarteRepository.cs:184` `public async Task<CardTransfer> TrasferisciAsync(Guid spazioId, Guid autore, Guid? daCarta, Guid aCarta, decimal importo, DateTime data, string? nota, Guid? id = null)` (nuovo solo l'ultimo parametro, facoltativo)
- `Services/CalcoliRicorrenti.cs:192` `public static string? AvvisoCarta(Card carta, bool entrata = false)` · `:229` `public static DateTime FinePiano(DateTime inizio, int rate, int? giorno = null)`
- `Services/PrimaVolta.cs:22` `public static PrimaVolta? Di(int giorno, DateTime oggi, bool? giaUscito)`
- `Services/Testi.cs:95` `public static string IlGiorno(DateTime giorno, bool al = false, bool? conAnno = null)`
- `Shared/SegnaSpesa.cs:165` `public static IReadOnlyList<VoceCarta> Sceglibili(IReadOnlyList<VoceCarta> voci, FormaSpesa forma, bool entrata = false)` · `:170` `public static string Spiega(VoceCarta v, DateTime? data = null, bool entrata = false)`; `SpiegaEntrata`, `TastoIn`, `FondoIn`, `FondoDellaPagina` non esistono più.
- Attributo `data-segna` sui pulsanti «Segna una spesa»: chiuso il pannello, se il pulsante di partenza non c'è più il fuoco va al primo visibile con quell'attributo (`Shared/PannelloSpesa.razor:681`).

## ADJUDICA

Parte C+D:
- bug-hunter BH1: fondato → corretto — i test usavano membri tolti da `SegnaSpesa.cs` — `=> Assert.Equal(atteso, SegnaSpesa.TastoIn(percorso));`
  verificato: risolto — nessun uso di TastoIn, FondoIn, FondoDellaPagina
- bug-hunter BH2: fondato → corretto — il pannello cercava classi sparite — `foreach (var selettore in new[] { ".tasto-segna", ".segna-largo" })`
  verificato: risolto — Shared/PannelloSpesa.razor:681
- bug-hunter BH3: fuori scope — «Carte» sul telefono non ha un «Segna una spesa» generale — `Pages/Budget.razor:15`, della 64
- conformity CC1: fondato → corretto — `.segna-corpo` rifaceva `.solo-stretto` — `.segna-corpo { display: none; }`
  verificato: risolto — Pages/Spese.razor:41
- conformity CC2: fondato → corretto — striscia di sfondo riscritta — `box-shadow: 0 0 10px 10px var(--sfondo);`
  verificato: risolto — wwwroot/css/app.css:790 (dopo la pulizia è la :778)
- conformity CC3: fondato → corretto — spazio mancante e condizione superflua — `!fondo &&!carteNonLette && (`
  verificato: risolto — Pages/RicorrenteEdit.razor:498
- backend-expert BE1: fondato → corretto — stesso punto di CC2 — `.testata, .barra-elenco, .testa-registro, .vuoto, .rich-sezione, .in-spazio, .introduzione {`
- backend-expert BE2: fondato → corretto — condizioni sempre vere e commento su un caso impossibile — `private bool CampoPagataConVisibile => spesa!.FundId is not null || spesa.CardId is not null || Opzioni.Count > 0;` (Pages/SpesaEdit.razor:288)
- backend-expert BE3: fondato → corretto — due metodi per un verbo — `public static string Spiega(VoceCarta v, DateTime? data = null, bool entrata = false)` (Shared/SegnaSpesa.cs:170)

Parte A:
- bug-hunter BH4: fondato → corretto — una rilettura vecchia poteva sovrascrivere la nuova — `if (mia != generazione) return;`
  verificato: risolto — Pages/Home.razor:702 e :669
- bug-hunter BH5: fondato → corretto — in attesa o in errore mancava «Segna una spesa» — `<button type="button" class="btn primario pieno" data-segna @ref="segna" …`
  verificato: risolto — Pages/Home.razor:75 (oggi in `TastoSegna()`, :807, anche in caricamento :39-41)
- conformity CC4: fondato → corretto — secondo `IlGiorno` e `Maiuscola` ricopiata — `public static string IlGiorno(DateTime giorno, bool al = false)`
  verificato: risolto — Services/Testi.cs:95
- conformity CC5: fondato → corretto — «I tuoi limiti» senza tinta — `<section class="scheda" aria-labelledby="home-limiti">`
  verificato: risolto — Pages/Home.razor:90
- conformity CC6: fondato → corretto — lettura fallita senza «Riprova» — `<p class="spiega">Non sono riuscito a leggere i limiti.</p>`
  verificato: risolto — Pages/Home.razor:98 e :171
- conformity CC7: fondato → corretto — ultime spese, `Pagante` e filtro dei limiti riscritti in Home — `private string? Pagante(Expense s) => …`
  verificato: risolto — Services/SpaceRepository.cs:12, Services/CalcoliBudget.cs:24
- conformity CC8: fondato → corretto — metà della regola «non contate» nella pagina — `var senzaCarta = (righeMese ?? []).Where(…)`
  verificato: risolto — Services/CalcoliSpendibile.cs:58
- conformity CC9: fondato → corretto — `.btn.link` e `.capo-riga` doppi — `gap: var(--s2) var(--s3)`
  verificato: risolto — wwwroot/css/app.css:731 (dopo la pulizia è la :708)
- conformity CC10: fondato → corretto — voci mancanti in «Non è compreso» — `if (HaLimiti) fuori.Add("i tuoi limiti, che sono solo un promemoria");`
  verificato: risolto — Shared/ComeCiArrivo.razor:38
- conformity CC11: fondato → corretto — misure diverse dalla pagina approvata — `.somma.fine { margin: var(--s5) 0 0; padding: var(--s4); …`
  verificato: risolto — Shared/ComeCiArrivo.razor.css:6
- backend-expert BE4: fondato → corretto — markup troppo annidato in Home — `@foreach (var s in mostrati)`, ora `Mattone` e `RigaSpesa`
- backend-expert BE5: fondato → corretto — stesso punto di CC4 — `public static string IlGiorno(…)` in `Services/Testi.cs:95`
- backend-expert BE6: fondato → corretto — totale ricavato per sottrazione — `public decimal SpeseFutureRimesse { get; init; }`
- backend-expert BE7: fondato → corretto — il modello della riga stava dentro un pannello — `public static Uscita Di(Expense e, DateTime oggi, bool nonContata = false)` (Shared/Uscita.cs:10)
  verificato: risolto — usata in Pages/Home.razor e Shared/ComeCiArrivo.razor
- backend-expert BE8: fondato → corretto — stesso punto di CC9, `.btn.link` una volta sola in `app.css`

Parte B:
- bug-hunter BH6: fondato → corretto — modificando un piano si perdeva il giorno scelto — `CalcoliRicorrenti.DatiPiano(t, rate, descrizione, categoria, inizio!.Value) with { Carta = CartaDaSalvare }`
  verificato: risolto — Pages/RicorrenteEdit.razor:823
- bug-hunter BH7: fondato → corretto — lo stato di un piano del 31 perdeva l'ultima rata — `FinePiano(r.StartsOn, r.Installments.Value)`
  verificato: risolto — Services/CalcoliRicorrenti.cs:246
- bug-hunter BH8: fondato → corretto — «Annulla» si bloccava se la rilettura falliva — `if (!await Carte.AnnullaTrasferimentoAsync(trasferimento))`
  verificato: risolto — Shared/AvvisoSegna.razor:292, :300-302
- bug-hunter BH9: fondato → corretto — una lettura fallita cancellava regola e movimento già scritti — `var scritte = await client.From<Expense>()`
  verificato: risolto — Services/ExpenseRepository.cs:263
- bug-hunter BH10: fondato → corretto — «Annulla» non conosceva un trasferimento con risposta persa — `a.Trasferimento = trasferimento.Id;`
  verificato: risolto — Shared/AvvisoSegna.razor:236
- bug-hunter BH11: fondato → corretto — «Correggi» e «×» attivi durante «Annulla» — `<button type="button" @onclick="Correggi">Correggi</button>`
  verificato: risolto — Shared/AvvisoSegna.razor:45, :130
- bug-hunter BH12: fondato → corretto — la carta di un'entrata restava scelta per le spese — `var daRicordare = !entrata && scelta == sceltaPagataCon ? carta : null;`
  verificato: risolto — Shared/PannelloSpesa.razor:760
- bug-hunter BH2-1: fondato → corretto — un avviso rimpiazzato perdeva il proprio errore — `if (avviso != a) return;`
  verificato: risolto — Shared/AvvisoSegna.razor:180
- conformity CC12: fondato → corretto — la carta sulla tessera non seguiva la guida — `.tessera-tocco small { font-weight: 400; color: var(--testo-tenue); }`
  verificato: risolto — Shared/PannelloSpesa.razor:475 (resa da guardare)
- conformity CC13: fondato → corretto — pulsante spento con l'aspetto di uno acceso — `aria-disabled="@(Pronto ? null : "true")"`
  verificato: risolto — Shared/PannelloSpesa.razor.css:68
- conformity CC14: fondato → corretto — tessere senza la misura ridotta a tastiera aperta — `min-height: 64px;`
  verificato: risolto — Shared/PannelloSpesa.razor.css:84-88 (resa da guardare)
- conformity CC15: fondato → corretto — seconda definizione della fine del piano — `private static DateTime UltimaRata(DatiRegola dati, int rate)`
  verificato: risolto — Services/RecurringExpenseRepository.cs:72
- conformity CC16: fondato → corretto — la guida delle categorie non era collegata — `<fieldset class="scelta-categoria tessere" tabindex="-1" @ref="zonaCategorie">`
  verificato: risolto — Shared/PannelloSpesa.razor:202
- conformity CC17: fondato, corretto in parte — «l'8 / l'11» scritto in più punti — `(giorno is 8 or 11 ? "dell'" : "del ") + giorno`
  verificato: non risolto (parziale) — tolta la copia nel markup; restano Shared/TestiSegna.cs:126-128, Services/Testi.cs:97, Services/CalcoliRicorrenti.cs:141-148
- conformity CC18: fondato → corretto — l'avviso si scostava dalla guida — `<p class="avviso-testo">@mostrato.Testo(mostrato.Resta)</p>`
  verificato: risolto — Shared/AvvisoSegna.razor:74, :22
- conformity CC19: fondato → corretto — testi e ordine diversi dalla pagina — `Più dettagli`
  verificato: risolto — Shared/PannelloSpesa.razor:264, :59, :132-141; Shared/AvvisoSegna.razor:275
- backend-expert BE9: fondato → corretto — stesso punto di CC15 — `FinePiano(dati.Inizio, n, dati.Giorno)`
- backend-expert BE10: fondato → corretto — `Salva` faceva cinque lavori — ora `ControllaAsync` (:1046), `RateValide` (:1077), `CreaRipetizioneAsync` (:1100)
  verificato: tiene
- backend-expert BE11: fondato → corretto — due interfacce in un componente — `Shared/AvvisoSegna.razor`, nuovo
  verificato: tiene
- backend-expert BE12: fondato → corretto — stato senza nome — `public bool AncoraDaUscire => SegnaSubito > Inizio;` (Services/PrimaVolta.cs:11)
  verificato: tiene
- backend-expert BE13: fondato → corretto — il markup cercava il giorno dentro il testo — `public static string TestaRipetizione(int giorno)` (Shared/TestiSegna.cs:52)
  verificato: tiene

## FUORI SCOPE

- `Pages/Budget.razor:15` (64): sul telefono la pagina «Carte» non ha «Segna una spesa» nel corpo, che la pagina di riferimento ha (`docs/direzione-visiva.html:1363`), e al pulsante manca `data-segna`. Due ritocchi.
- `agent_create_recurring` (`supabase/migrations/20261221900000_api_agente.sql`, da riga 1031) rifiuta ancora una carta su un'entrata ricorrente. Serve una migration; fino ad allora `wwwroot/agente/istruzioni.md:159` resta com'è, perché è vero.
- `Shared/PannelloPrimiPassi.razor:137` dice ancora che le entrate «non cambiano il suo saldo: lo correggi tu». Lì è vero, perché la guida iniziale crea lo stipendio senza carta (`Services/PrimiPassi.cs:93`): testo e comportamento vanno cambiati insieme, nella 65. **È l'unico punto dell'app in cui quella frase resta (punto 5 del mandato).**
- CC17: l'elisione «l'8 / l'11» in più punti.
- Se un «Sì» agli spiccioli viene scritto ma si perdono sia la risposta sia la rilettura, «No» lascia il trasferimento; «Annulla» lo toglie (`Shared/AvvisoSegna.razor:270-277`).
- Tre copie vecchie della striscia di sfondo: `Pages/Spese.razor.css:11`, `.h-giorno`, `.fuori` di Budget. Raccoglierle è una scelta dell'utente.
- `Microsoft.Extensions.Validation` 10.0.10 ha una vulnerabilità nota segnalata dalla build; c'era già, non ho toccato le dipendenze.
- Senza test: `righeMese` di `Calcola`, la conservazione del giorno in `RicorrenteEdit`, il comportamento di `AvvisoSegna`.

## SCOSTAMENTI

File fuori dal perimetro, toccati perché servivano:
- `Pages/SpeseTabella.razor`, `Pages/Ricorrenti.razor.css`: tasto fisso e striscia di sfondo.
- `wwwroot/js/pannelli.js`: guida del «?» (punto 6e).
- `Shared/Disegno.razor` e `.css`: disegno della Home senza carte.
- `wwwroot/css/app.css` oltre agli alias: strisce, barra dei Fondi, margini di fondo, `.btn.link`, `.capo-riga`.
- `Services/Testi.cs`, `Services/CalcoliBudget.cs`, `Services/SpaceRepository.cs`: una sola copia di regole che Home avrebbe riscritto.
- `Services/CarteRepository.cs`: solo l'identificativo facoltativo in `TrasferisciAsync`, per poter annullare gli spiccioli. La 64 usa lo stesso metodo: le sue chiamate restano valide.
- `Shared/SfondoNeurale.razor.css`: ultimo uso di un alias.

Diverso dal mandato o dalla pagina di riferimento:
- «Deve ancora uscire» non compare quando non c'è la cifra; le ultime spese vengono dal mese corrente e dal precedente; il promemoria di ricontrollare il saldo c'è solo senza cifra.
- «Sposta soldi» porta alla pagina «Carte» (`expenses/budgets`).
- Aprire la Home usa `LeggiDatiAsync`, che scrive i passaggi dovuti, come già le pagine delle spese.
- «A rate» è nascosto per un'entrata; dal pannello sono usciti «Ogni quanto» e «Dal».
- In «Ogni mese» non c'è più il pulsante in testata: la pagina di riferimento non ce l'ha (`docs/direzione-visiva.html:1376-1378`).
- Modificando una ricorrente di entrata senza carta la principale non viene proposta: resta «nessuna carta» finché non la si sceglie.
- Le categorie nelle ultime spese hanno l'iniziale: icone per categoria non esistono.
- `Shared/BloccoLimiti`: quando la riga del titolo va a capo, lo spazio fra le righe passa da 8px a 0.
- Il margine sotto l'avviso resta anche a tastiera aperta.
- Il test vecchio `Un_entrata_non_ancora_arrivata_non_si_conta` è aggiornato: il saldo è 110 e la cifra resta 106, perché la spesa futura ora sta fra le fisse.
- Una revisione sola per C e D.
- Richiesta del CAPO sul commento di `Pages/SpesaEdit.razor:286`: ricontrollato, descrive bene il codice attuale; il caso impossibile era nella versione vecchia, già corretta. Nessuna modifica.
- Messaggi del CAPO: «PC libero: parti con build e test» (seguito). Nessuna domanda al capo aperta.
- Per la prova rossa la cartella è stata qualche minuto su un commit staccato, non raggiungibile da alcun ramo; il ramo non lo contiene.

### Prova nel browser (la fa il capo)

Dati: uno spazio con una carta principale con saldo iniziale, una seconda carta, un salvadanaio con gli spiccioli accesi, almeno due limiti, una ricorrente con carta e una senza, e uno spazio vuoto senza carte. Il database è quello di prova.

Home:
1. 390, Home dello spazio con carte → in alto «Puoi ancora spendere», la cifra, «fino al 31 …», «Saldo di <carta> controllato il …», poi «+ Segna una spesa» come unico pulsante pieno e «Sposta soldi» secondario. Nessun tasto che galleggia.
2. 390, tocco sulla cifra (e poi su «Come ci arrivo») → si apre la sottrazione: «Quanto c'è adesso», «Deve ancora uscire entro il …», totale uguale alla cifra della Home. Rifare la somma a mano: torna.
3. 390, stesso pannello → la ricorrente senza carta sta sotto «Non contate, perché non hanno una carta»; toccandola si apre la sua modifica.
4. 390, segnare un'entrata di 50 € con data di domani sulla carta, riaprire la sottrazione → «50,00 € con una data futura non sono contati: entreranno quel giorno.», e la cifra è quella di prima.
5. 390, segnare una spesa con carta più grande della cifra → il titolo diventa «Ti mancano» con quanto manca «per arrivare al …». Poi annullarla.
6. 390, spazio senza carte → nessuna cifra: disegno, «Quanto puoi ancora spendere?», «Partiamo insieme» o «Dimmi quanto hai adesso», «Segna una spesa» secondario.
7. 390, scorrere la Home → nell'ordine «I tuoi limiti», «Deve ancora uscire», «Ultime spese», poi striscia delle spese, Fondi, Note, Collezioni. «Nuova nota» e «Nuova collezione» sono secondari; Fondi sta in una scheda con barra alta 12px.
8. 390, tocco su un limite in Home → il pannello si apre con «Categoria <X>, dal limite che hai toccato · Cambia» e si salva col pulsante.
9. 390, spegnere la rete e cambiare spazio → compare «Riprova» e resta «Segna una spesa»; riaccesa, «Riprova» carica.
10. 1280, Home → stesso contenuto, nessun pulsante doppio, un solo pulsante pieno, niente scorrimento orizzontale.

Una spesa:
11. 390, «Segna una spesa» → nessuna categoria accesa, «Pagata con <carta> · Cambia» in vista, «Scrivi l'importo, poi tocca una categoria: la spesa si segna subito.»
12. 390, tocco su una categoria senza importo → non salva e il fuoco va sull'importo.
13. 390, scrivere 12 → «Tocca una categoria: 12,00 € si segnano subito.»; tocco su una categoria → il pannello si chiude e l'avviso dice «Segnati 12,00 € in <categoria>, con <carta>.», con «Correggi» e «Annulla», sopra la barra in basso e senza coprirla.
14. 390, doppio tocco veloce sulla categoria → una spesa sola nei Movimenti.
15. 390, «Annulla» → «Annullato: tutto come prima.»; la spesa non c'è più nei Movimenti e il saldo è quello di prima.
16. 390, spesa di 12,50 con gli spiccioli accesi → «Metti anche 0,50 € in <salvadanaio>?»; «Sì» → «Messi 0,50 € in …»; «Annulla» → spariscono spesa e spiccioli, entrambi i saldi tornano com'erano. Ripetere con «No» → «Va bene. La spesa è segnata.» e nessun passaggio di soldi.
17. 390, «Correggi» → si apre la modifica di quella spesa.
18. 390, lasciare l'avviso → sparisce dopo circa 10 secondi; se il puntatore o il fuoco ci sta sopra, resta.
19. 390, «Aggiungi dettagli», poi scegliere una categoria → non salva da solo: salva il pulsante, con la data e la descrizione scelte.
20. 390, tastiera del telefono aperta sull'importo → le categorie restano raggiungibili e più basse, il pulsante non è coperto.
21. 1280, stesso giro solo con la tastiera → Tab raggiunge importo, carta e categorie; Invio su una categoria salva; chiuso il pannello, il fuoco torna su un «Segna una spesa» visibile.

Ogni mese e a rate (con oggi 23 dicembre):
22. 390, «Ogni mese», giorno 28 → nessuna domanda; il pulsante dice «Comincia dal 28 dicembre».
23. 390, «Ogni mese», giorno 5 → «Questo mese è già uscito?» e finché non si risponde il pulsante chiede «È già uscito?»; «Sì, già uscito» → «Segna X €, e poi ogni mese»; «No, non ancora» → «Metti fra quelle da pagare».
24. 390, salvare con «Sì» → nei Movimenti una sola spesa del 5 dicembre, in «Ogni mese» una regola col prossimo il 5 gennaio. «Annulla» → spariscono tutte e due.
25. 390, salvare con «No» → il movimento di questo mese sta in «Deve ancora uscire» con data 31 dicembre, e la cifra della Home scende di quell'importo.
26. 390, «A rate», 100 € in 3 rate → «3 rate: due da 33,33 € e poi l'ultima da 33,34 €, una al mese.»; dopo il salvataggio il piano ne conta 3.
27. 390, piano a rate col giorno 31, aprirlo in modifica e salvare senza cambiare niente → il giorno resta 31 e il numero di rate non cambia.

Entrate:
28. 390, «Aggiungi dettagli», «Entrata» → «Arriva su <principale> · Cambia»; «A rate» sparisce; con «Cambia» si può scegliere «nessuna carta».
29. 390, segnare un'entrata di 100,50 sulla seconda carta → «Segnata un'entrata di 100,50 € su <carta>.», il saldo di quella carta sale, nessuna domanda sugli spiccioli. Riaprire il pannello per una spesa → la carta proposta non è diventata la seconda.
30. 390, aprire l'entrata in modifica → la carta si vede; salvare senza toccarla → resta. Cambiarla → i due saldi si spostano.
31. 390, entrata «Ogni mese» con carta, riaprirla da «Ogni mese» → la carta si vede e resta dopo il salvataggio.
32. 1280, dettaglio dell'entrata in Movimenti → dice che alza il saldo della carta.

Aspetto:
33. 390, Movimenti → «Segna una spesa» nel corpo, sotto le schede, visibile senza scorrere; nessun tasto fisso; il fondo della pagina ha 96px; l'ultima riga non è coperta.
34. 390, Movimenti → «Vedi le carte» alto almeno 48px, senza sovrapporsi a ciò che ha intorno. In «I tuoi limiti» «Segna una spesa» è secondario.
35. 390, «Ogni mese» → la spiegazione e, a 1280, «In <spazio>» si leggono sopra il disegno dello sfondo, con la loro striscia, senza bordi netti.
36. 390 e 1280, «?» → scorrere la guida fino in fondo, chiudere, riaprire → riparte dalla prima frase; con Tab e Maiusc+Tab il fuoco resta nel pannello; Esc chiude e il fuoco torna al «?».
37. 390 e 1280, passi 1, 2, 6, 13, 23, 33 e 35 in Luce, Sera e Colori → testi leggibili, scheda dei limiti tinta, disegno della Home senza carte coi colori dell'aspetto, importi della sottrazione allineati a destra.
38. 1280, lo sfondo animato e i passaggi del mouse in tutte le pagine dopo la pulizia dei nomi → uguali a prima.

## DECISIONI DELL'UTENTE QUI

nessuna

## DA RATIFICARE

- «No, non ancora» scrive il movimento di questo mese con data di fine mese (domani, se oggi è l'ultimo giorno), così la cifra lo toglie subito. Raccomandazione: tenerlo. Per annullare: la data in `Services/PrimaVolta.cs`.
- «Correggi» apre la pagina di modifica invece di riaprire il pannello. Raccomandazione: tenerlo, è una schermata che già si conosce.
- Gli spiccioli si chiedono nell'avviso dopo il salvataggio; se non si risponde vale «No», e non c'è un «non chiedermelo più». Raccomandazione: tenerlo e aggiungere il «mai» solo se dà fastidio.
- I centesimi che avanzano dalle rate vanno nell'ultima, mentre la guida li mette nella prima. Raccomandazione: tenere l'ultima, è così che le rate vengono già scritte, e correggere la frase della guida.

## SEGNALAZIONI

nessuna

## NOTE

agent-create-recurring-rifiuta-ancora-la-b89d6e46 (problema aperto, solo su questa macchina: non è nel repository; da ritirare quando cambia `agent_create_recurring`)

Da ricordare prima di pubblicare: l'intestazione di `supabase/migrations/20261222200000_entrate_su_carta.sql` dice che va lanciata sul database di produzione prima di mettere online l'app nuova.
