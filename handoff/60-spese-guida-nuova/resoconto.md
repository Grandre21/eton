UNITÀ: 60 — ESITO: FATTO

GATE: mcp__synapse__test root=G:\Sviluppo\Eton\.claude\worktrees\nice-northcutt-29ae04 → test: 0 failed, 1196 passed, 0 skipped (terza riapertura del 23/12: stesso codice del commit ea02086)

COMMIT (terza riapertura, sette punti): ea0208667a45af9a9c0036a7d106b434647f4f9b. Nessun push. Passi di riprova: da 45 a 51.

COMMIT (seconda riapertura, già in main con e015bd5): b95a12fa6e27a3885cc8108f36f7331cde710d73 spese · 41bc26345c9fd5aaecc550e82106eda239ee8845 altre pagine · 309f052a5300adb30898f9f240013c8361b4dceb due residui (conferma di «Elimina», ritorno dai limiti). Nessun push.

COMMIT precedenti, già in main: 612c4cc8760a824abf271e00f4906d1fb92e1ccb su `SYS/nice-northcutt-29ae04`. Il 23/12: 6886877 unione di main (4d0b38b) · 03d17f1 nove scritte · 612c4cc «In <spazio>» solo su schermo largo · 932419d brief. Il 22/12: 0d18c09 area spese, preceduto da efa8232 `app.css` · 9a01378 `Icona.razor` · 3d5ddfd `Richiudibile.razor.css` · e65b695 `SegnaSpesa.cs`. Nessun push.

FATTO per codice e test. **Io non ho visto le correzioni della seconda riapertura in un browser**, la riprova è del coordinatore: i passi sono in `SCOSTAMENTI`, «Prova nel browser».

**Unione con main fatta nel ramo** (main a 4d0b38b; ora main è a 05f2a47, che aggiunge solo file in `handoff/prova-59-62`). In `Shared/Icona.razor` resta una sola icona «indietro», quella della 61 (`:105`), usata anche dai collegamenti di Categorie e Impostazioni delle spese. In `wwwroot/css/app.css` la fascia di fondo vale per `.testa-registro` e `.rich-sezione` (`:785`, `:791`). `PIANO.md` e `CODA.md` sono quelli di main. Nessun'altra regola CSS doppia con valori diversi; gli effetti fra le due unità da guardare a schermo sono i passi 28-32.

## TOCCATI

File comuni con la 61, in commit separati: `wwwroot/css/app.css` +133/−22 · `Shared/Icona.razor` +25/−4 · `Shared/Richiudibile.razor.css` +16/−16 · `Shared/SegnaSpesa.cs` +4/−4 (con `Eton.Tests/SegnaSpesaTests.cs` +4/−4).

Pagine: `Pages/Spese.razor` +152/−151 · `Pages/Spese.razor.css` +64/−18 · `Pages/SpeseTabella.razor` +21/−7 · `Pages/SpeseTabella.razor.css` +47/−15 · `Pages/SpeseImpostazioni.razor` +173/−0 (nuovo) · `Pages/SpeseImpostazioni.razor.css` +44/−0 (nuovo) · `Pages/SpesaEdit.razor` +18/−14 · `Pages/Budget.razor` +177/−399 · `Pages/Budget.razor.css` +25/−49 · `Pages/BudgetEdit.razor` +40/−37 · `Pages/Ricorrenti.razor` +156/−97 · `Pages/Ricorrenti.razor.css` +69/−42 · `Pages/RicorrenteEdit.razor` +44/−47 · `Pages/Categorie.razor` +7/−5

Componenti: `Shared/BloccoLimiti.razor` +283/−0 (nuovo) · `Shared/BloccoLimiti.razor.css` +27/−0 (nuovo) · `Shared/BancaComprende.razor` +10/−16 · `Shared/ChipFiltro.razor` +11/−5 · `Shared/ChipFiltro.razor.css` +35/−48 · `Shared/DettaglioSpesa.razor` +6/−4 · `Shared/DettaglioSpesa.razor.css` +24/−27 · `Shared/Griglia.razor` +12/−8 · `Shared/Griglia.razor.css` +65/−46 · `Shared/NavigazioneSpese.razor` +8/−15 · `Shared/NavigazioneSpese.razor.css` +12/−19 · `Shared/PannelloAllineaTutto.razor` +42/−29 · `Shared/PannelloAllineamento.razor` +48/−24 · `Shared/PannelloAllineamento.razor.css` +1/−20 · `Shared/PannelloCarta.razor` +34/−28 · `Shared/PannelloPassaggio.razor` +43/−35 · `Shared/PannelloSpesa.razor` +150/−119 · `Shared/PannelloTrasferimento.razor` +47/−37 · `Shared/PannelloValore.razor` +32/−21 · `Shared/RiepilogoPeriodo.razor` +8/−5 · `Shared/RiepilogoPeriodo.razor.css` +16/−16 · `Shared/SchedaCarta.razor` +88/−80 · `Shared/SchedaCarta.razor.css` +14/−0

Calcoli e testi: `Services/CalcoliCarte.cs` +32/−18 · `Services/CalcoliPassaggi.cs` +11/−11 · `Services/CalcoliRicorrenti.cs` +2/−2 · `Services/TabellaSpese.cs` +2/−2 · `wwwroot/js/pannelli.js` +6/−0
Test: `Eton.Tests/CalcoliCarteTests.cs` +31/−13 · `Eton.Tests/CalcoliPassaggiTests.cs` +22/−22 · `Eton.Tests/CartaRicorrentiTests.cs` +2/−2 · `Eton.Tests/SchedaCartaTests.cs` +9/−2

Riapertura del 23/12, oltre all'unione. Scritte: `Pages/Home.razor` +2/−2 · `Pages/SpaceDetail.razor` +1/−1 · `Services/PrimiPassi.cs` +2/−2 · `Shared/InvitoPrimiPassi.razor` +1/−1 · `Shared/PannelloPrimiPassi.razor` +3/−3 · `Eton.Tests/PrimiPassiTests.cs` +1/−1. «In <spazio>»: `wwwroot/css/app.css` +4/−0 · `Pages/Budget.razor`, `Categorie`, `Ricorrenti`, `Spese`, `SpeseImpostazioni`, `SpeseTabella` +1/−1 ciascuna.

Seconda riapertura del 23/12, spese: `wwwroot/css/app.css` +65/−10 · `Shared/TestataPagina.razor` +5/−3 · `Shared/Griglia.razor.css` +9/−2 · `Shared/Icona.razor` +1/−2 · `Pages/BudgetEdit.razor` +143/−139 (quasi tutto rientro di riga) · `Pages/Categorie.razor` +1/−5 · `Pages/SpeseImpostazioni.razor` +1/−9 · `Pages/Spese.razor` +2/−4 · `Pages/Spese.razor.css` +0/−34 · `Pages/SpeseTabella.razor` +7/−9 · `Pages/SpeseTabella.razor.css` +0/−34.
Altre pagine: `wwwroot/js/pannelli.js` · `wwwroot/js/tastiera.js` +14/−0 · `Shared/Navigazione.razor` · `Shared/CampoInput.razor` +8/−4 · `Pages/Spaces.razor` +11/−3 · `Pages/SpaceDetail.razor` +19/−1 · `Pages/Home.razor` +3/−3 · `Pages/Privacy.razor` +4/−1 · `Pages/Privacy.razor.css` +2/−0 · `Pages/NoteEdit.razor` +1/−1 · `Pages/NoteEdit.razor.css` +1/−1 · `Pages/CollectionEdit.razor` +6/−5 · `Pages/ItemEdit.razor` +7/−4 · `Services/MarkdownRenderer.cs` +6/−1 · `Eton.Tests/MarkdownRendererTests.cs` +13/−0.
Due residui (309f052): `Pages/BudgetEdit.razor` 31 righe · `Pages/SpesaEdit.razor` +2/−1 · `Pages/SpeseTabella.razor` +2/−1 · `Shared/BloccoLimiti.razor` +3/−3.
Terza riapertura (ea02086, 23 file, 119 insertions(+), 48 deletions(-)), righe cambiate: `Shared/ConfermaAzione.razor` 25 · `wwwroot/css/app.css` 20 · `Shared/NuovaChiaveAgente.razor` 12 · `Shared/TestataPagina.razor` 12 · `Pages/Categorie.razor` 9 · `wwwroot/js/tastiera.js` 9 · `Pages/RicorrenteEdit.razor` 8 · `Pages/BudgetEdit.razor`, `Pages/NoteEdit.razor`, `Shared/PannelloCarta.razor`, `Shared/PannelloPassaggio.razor`, `Shared/SezioneAgenti.razor` 7 ciascuno · `Pages/CollectionEdit.razor`, `Pages/ItemEdit.razor`, `Pages/SpesaEdit.razor`, `Shared/RecensioniElemento.razor`, `Shared/Richiudibile.razor.css` 5 ciascuno · `Pages/SpaceDetail.razor` 4 · `Eton.Tests/ChiaveAgenteTests.cs` 3 · `Shared/SchedaCarta.razor` 2 · `Models/ChiaveAgente.cs`, `Pages/Benvenuto.razor.css`, `Pages/Categorie.razor.css` (nuovo) 1 ciascuno.

## REVIEW

    review: tutta l'area spese (brief 1-6) — 46 files changed, 2269 insertions(+), 1521 deletions(-) · 4 create mode · 0 dichiarazioni/endpoint
      bug-hunter      RILIEVI: 4   (pagine: BH1-BH4)
                      NON VERIFICABILE — per live-testing/ui-critic: nella Griglia, ora che la casella sta in una label, Maiusc+clic sull'area della label fuori dalla casella deve ancora selezionare l'intervallo, senza selezionare testo.
      bug-hunter      RILIEVI: 3   (pannelli: BH5-BH7)
                      NON VERIFICABILE — per live-testing/ui-critic: il nuovo ascoltatore `click` di wwwroot/js/pannelli.js:116-118 scorre il corpo anche al clic su un `select` sopra il riquadro `aria-live` (controllare che la tendina non si chiuda); titoli lunghi e «Segna …, e poi ogni mese» a tastiera aperta.
      conformity      RILIEVI: 8
                      NON VERIFICABILE — per live-testing/ui-critic: se l'interruttore Elenco/Tabella cambia misura passando da una pagina all'altra.
      threat-hunter   RILIEVI: 0
      backend-expert  RILIEVI: 5
      test rosso      InvestimentiDi_e_NelleSezioni_danno_lo_stesso_valore_quando_si_versa_dopo_il_valore_segnato: Assert.Equal() Failure: Values differ Expected: 270 Actual:   230
      checker         VERDETTI: fondati 10 · infondati 0 · fuori scope 1 · non verificabili 0
                      FIX (7 rilievi corretti + BE3, BE5, X1, X2): risolti 11 · non risolti 0 · non verificabili 0 (BE1=BH2, non ricontato)
                      ROSSO: confermati 1 · non confermati 0 · non verificabili 0

    review: correzioni (brief 7 e 8) — cumulativo 46 files changed, 2269 insertions(+), 1521 deletions(-) → 51 files changed, 2352 insertions(+), 1605 deletions(-)
      revisori        non lanciati: il mandato chiede un solo giro di revisori e una verifica delle correzioni; le correzioni le ha verificate il checker, voce qui sopra

    review: riapertura (brief 9, 10 e 11) — 13 files changed, 20 insertions(+), 16 deletions(-), più la risoluzione dei conflitti
      revisori        non lanciati: il coordinatore chiede un solo `checker` e «Nessun altro revisore»
      checker         VERDETTI: risolti 4 · non risolti 1 · non verificabili 0 — C1 fondato
                      (non risolto: le nove scritte sono giuste, ma «budget» si legge ancora in Privacy e Profilo, fuori dal perimetro: vedi FUORI SCOPE)

    review: seconda riapertura, spese e altre pagine (brief 12-16)
      revisori        non lanciati: il coordinatore chiede «un solo giro di `checker` su tutto» e nessun altro revisore
      test rosso      Il_testo_semplice_perde_i_segni_delle_caselle: Assert.DoesNotContain() Failure: Sub-string found ↓ (pos 0) String: "[ ] prima\n[x] seconda\n"
      checker         VERDETTI: risolti 18 · non risolti 1 · non verificabili 0 · claim: fondati 1, infondati 2
                      ROSSO: confermati 0 · non confermati 0 · non verificabili 1
                      (non risolto e claim fondato sono lo stesso difetto: C1 qui sotto. Corretto dopo il giro col brief 16, riletto dall'esecutore e non dal checker)
                      (la prova rossa, non verificabile in quel giro, è confermata in quello qui sotto)

    review: due residui (brief 17) — 4 files changed, 24 insertions(+), 19 deletions(-)
      revisori        non lanciati: vale il «Nessun altro revisore» del coordinatore, correzione piccola
      checker         VERDETTI: risolti 2 · non risolti 1 · non verificabili 0 · claim: infondati 1
                      ROSSO: confermati 1 · non confermati 0 · non verificabili 0
                      (non risolto: solo il numero nella domanda della Tabella con spese altrui, R2 in ADJUDICA)

    review: terza riapertura, sette punti (brief 18 e 19) — file e righe in TOCCATI · 1 create mode (Pages/Categorie.razor.css, una regola)
      revisori        non lanciati: vale il «Nessun altro revisore» del coordinatore
      test rosso      La_chiave_creata_si_legge_dalla_risposta: Eton.Tests/ChiaveAgenteTests.cs:42:82  error CS1061: 'ChiaveCreata' does not contain a definition for 'Id' and no accessible extension method 'Id' accepting a first argument of type 'ChiaveCreata' could be found (are you missing a using directive or an assembly reference?) [Eton.Tests]
      checker         VERDETTI: risolti 6 · non risolti 1 · non verificabili 0 · claim: fondati 0, infondati 1
                      ROSSO: confermati 1 · non confermati 0 · non verificabili 0
                      (non risolto: «Salva» della rinomina in Categorie, F5 in ADJUDICA; corretto dopo il giro, riletto dall'esecutore e non dal checker)

`backend-expert`, `conformity` e `threat-hunter` hanno letto l'intero diff; i due `bug-hunter` se lo sono diviso fra pagine e pannelli.

## CONTRATTI

- `public decimal? ValoreOggi { get; init; }` in `VoceCarta` — `Services/CalcoliCarte.cs:44`: il valore di oggi di un investimento, null se non segnato. Per 63-66.
- `private static decimal? ValoreCon(Card c, DatiCarte dati, decimal saldo)` — `Services/CalcoliCarte.cs`: la formula, una volta sola.
- `public Task Rileggi() => RileggiERidisegna();` — `Shared/BloccoLimiti.razor:264`: chi scrive dati da Movimenti senza passare dal pannello della spesa deve chiamarlo.
- `<BloccoLimiti />` — nessun parametro, sta in `Pages/Spese.razor`.
- Rotte nuove: `expenses/settings`, `expenses/settings/limits`. Tutte le vecchie restano; `expenses/budgets` ora è la pagina «Carte».

## ADJUDICA

- bug-hunter BH1: fondato → corretto — dopo «Primi passi» i limiti restavano quelli di prima — `if (bloccoLimiti is not null) await bloccoLimiti.Rileggi();` — verificato: risolto — Pages/Spese.razor:477
- bug-hunter BH2: fondato → corretto — per il giorno 8 e 11 il titolo usciva «Il8 marzo» — `{ } d => Maiuscola(IlGiorno(d, (d - oggi).Days > 300))` — verificato: risolto — Pages/Ricorrenti.razor:177
- bug-hunter BH3: fondato → corretto — cinque messaggi d'errore senza lo spazio dopo «:» o «,» — «si può solo far finire, altrimenti» — verificato: risolto — Pages/RicorrenteEdit.razor:983
- bug-hunter BH4: fuori scope — testi di Home e Primi passi che rimandano a nomi vecchi — `«Primi passi» è in fondo a «Carte e budget».` (il 23/12 il coordinatore li ha messi nel perimetro: le nove scritte sono corrette in 03d17f1)
- bug-hunter BH5: fondato → corretto — «È la prima proposta» era falso — `Te la propongo quando segni una spesa, se non ne hai usata un'altra di recente.` — verificato: risolto — Shared/PannelloCarta.razor:94
- bug-hunter BH6: fondato → corretto — frasi con «archivia/riattiva» sotto «Nascondi»/«Rimetti in uso» — `"È nascosta: rimettila in uso per allinearla."` — verificato: risolto — Services/CalcoliCarte.cs:200
- bug-hunter BH7: fondato → corretto — stesso difetto di BH3 — verificato: risolto — Pages/RicorrenteEdit.razor:983
- conformity CF1: fuori scope — stesso difetto di BH4
- conformity CF2: fondato → corretto — stesso difetto di BH6 in altri file — verificato: risolto — Services/CalcoliCarte.cs:200
- conformity CF3: fondato → corretto — «budget» e «ricorrente» ancora leggibili — `"registrata · ogni mese"` — verificato: risolto — Services/TabellaSpese.cs:336
- conformity CF4: fondato → corretto — stesso difetto di BH3 — verificato: risolto — Pages/RicorrenteEdit.razor:983
- conformity CF5: fondato → non corretto (pulizia, in FUORI SCOPE) — `class="btn chiudi-dtt"`
- conformity CF6: fondato → non corretto (pulizia, in FUORI SCOPE) — `grid-template-columns: 44px minmax(0, 1fr) auto;`
- conformity CF7: fondato → non corretto (pulizia, in FUORI SCOPE) — `.azioni-c { display: flex; flex-wrap: wrap; … }`
- conformity CF8: fondato → corretto — «+» in due testate su quattro — `<span aria-hidden="true">+</span> Segna una spesa` — verificato: risolto — Pages/Spese.razor:19
- backend-expert BE1: fondato → corretto — stesso difetto di BH2 — verificato: risolto — Pages/Ricorrenti.razor:177
- backend-expert BE2: fondato → non corretto (struttura, in FUORI SCOPE) — `private bool Limiti => Navigazione.ToBaseRelativePath(…)`
- backend-expert BE3: fondato → corretto — la formula degli investimenti era scritta due volte — `var valore = investimenti.Sum(v => v.ValoreOggi ?? v.Saldo);` — verificato: risolto — Services/CalcoliCarte.cs:293
- backend-expert BE4: fondato → non corretto (struttura, in FUORI SCOPE) — `@if (previste.Contains(spesa.Id))`
- backend-expert BE5: fondato → corretto — ricerca rifatta a mano — `var scelta = PagataCon.Voce(corrente, VociSceglibili);` — verificato: risolto — Shared/PannelloSpesa.razor:63

Nessun rilievo infondato, quindi nessuna riverifica a campione. Due correzioni mie, senza rilievo: dopo una spesa segnata da un limite si resta in Movimenti (verificato: risolto — Pages/Spese.razor:468); la fascia di fondo dietro le sezioni richiudibili (verificato: risolto — wwwroot/css/app.css ~719).

Seconda riapertura, difetto trovato dal `checker` (C1): fondato → corretto — aprendo Spazi, Profilo o Informativa dal foglio «Altro» il fuoco tornava su «Altro» invece di restare sul titolo — `Shared/Navigazione.razor`, `Chiudi()` — verificato: solo a lettura dall'esecutore, il giro di `checker` era uno.

Due residui, rilievo del `checker` (R2): fondato → non corretto, in FUORI SCOPE — in Tabella la domanda conta le righe selezionate, che in uno spazio condiviso possono comprendere spese altrui — `Selezionabile="@(r => r.Stato == StatoSpesa.Registrata)"` — Pages/SpeseTabella.razor:252. La selezione era già così; si può cancellare meno di quanto detto, mai di più, e l'esito dice quante «non erano tue».

Terza riapertura, rilievi del `checker`: F5 fondato → corretto — in Categorie, togliendone una mentre se ne rinomina un'altra, era «Salva» a dire «Salvo…» (il mio brief l'aveva escluso a torto) — `Pages/Categorie.razor:107` — riletto dall'esecutore. EXTRA fondato → corretto — revocando una chiave, «Annulla» tornava premibile durante la rilettura dell'elenco — `Shared/ConfermaAzione.razor`, `Coppia` — riletto dall'esecutore.

I dieci punti delle spese: 1-9 corretti; 10 lasciato com'è, voluto nel codice. I dieci delle altre pagine: 1-9 corretti; 10 non corretto, vedi FUORI SCOPE.

## FUORI SCOPE

**Seconda riapertura:**
- **Il tasto fisso «+ Segna spesa» sopra «Vacanze» (altre pagine, punto 10)**: in fondo alla pagina lo spazio sotto l'ultimo elemento c'è già (`wwwroot/css/app.css:2929`), e dopo le carte vengono altri pulsanti. Il tasto copre una riga solo a metà scorrimento, come ogni tasto fisso. Da rimisurare in fondo alla pagina; evitarlo del tutto è una scelta di disegno.
- **Tabella in uno spazio condiviso: la domanda può dire un numero più alto del vero.** Si possono spuntare anche le spese degli altri, ma chi non è proprietario dello spazio elimina solo le proprie: «Eliminando 5 movimenti…» e poi ne spariscono 3, con l'esito che lo spiega. Per correggerlo la domanda deve contare solo quelle eliminabili, o la spunta mancare sulle altre (`Pages/SpeseTabella.razor:222`, `:252`).
- **Indietro del browser dopo «Salva» di un limite** riapre il limite appena salvato (`Pages/BudgetEdit.razor:446`).
- **«Avanti» sulla tastiera** agisce solo con la tastiera del telefono aperta: su un tablet largo, o da un campo data, Invio salva ancora.
- **Telefoni con un Safari vecchio** (prima del 17.4, a memoria): `checkVisibility` manca, quindi «Avanti» non passa al campo dopo. Il codice dei pannelli lo usava già.

**Chiusi il 23/12**: le nove scritte con i nomi vecchi (03d17f1) e «In <spazio>» doppio sul telefono (612c4cc).

**Parole vecchie ancora leggibili, trovate dal `checker` fuori dal perimetro.** Non rimandano a pagine che hanno cambiato nome:
- `Pages/Privacy.razor:38` «le spese, le spese ricorrenti e i budget» → «le spese, le voci di ogni mese e i limiti». È l'informativa: il testo va deciso con l'utente.
- `Pages/Profile.razor:92` «note, collezioni, voti, spese e budget» → «… spese e limiti».
- `Shared/PannelloAllineamento.razor:43` «Manca la data dell'allineamento.», e la nota predefinita «Allineamento» (`:142`, `:196`, `Shared/PannelloAllineaTutto.razor:446`), mentre i pulsanti dicono «Controlla». La nota finisce nei dati salvati: prima di cambiarla va visto chi la legge.

**Un difetto del mandato che non sta in questi file**: il tocco che si perde durante «Salva» è in `Pages/NoteEdit.razor` (`if (occupato && spunteInCorso == 0) return false;`), pagina della 61. Nei pannelli spese, a lettura, non c'è: durante il salvataggio i campi sono spenti, velo ed Esc non chiudono e il pulsante dice «Salvo…».

**Ciò che la pagina di riferimento mostra e l'app non sa fare: non è finto, manca** (63-66): la cifra «Puoi ancora spendere»; la carta su cui arriva un'entrata; gli obiettivi; «Ti aiuto io» e le procedure guidate; la spesa salvata toccando la categoria; il riquadro «È arrivata / L'ho pagata»; «Finisce dopo quante volte» e «Ricarica una tessera» nel modulo di ogni mese; la scelta del mese da cui parte un limite; il filtro per carta; le icone di categoria; i disegni negli stati vuoti; «Altrove»; «li tengo a parte» automatico; il dettaglio aperto dalla tabella.

**Pulizia rimandata**: `SpeseImpostazioni` contiene due pagine in un componente e il menu legge i limiti senza mostrarli (BE2); le righe delle ultime spese sono scritte due volte, in `BloccoLimiti` e `Budget` (BE4); la «×» del dettaglio ha un disegno suo (CF5); `.riga-imp` e `.voce-mese` rifanno la riga comune (CF6); `.azioni-c`, `.fuori` copiate (CF7); `Services/DopoSegna.cs` non è più usato dall'app, solo da `Eton.Tests/DopoSegnaTests.cs` (non cancellati: non li ho creati io); la lettura di `/expenses?categoria=` in `Spese.razor` non è più raggiunta da nessun collegamento; `Shared/PannelloAllineamento.razor.css` quasi vuoto; `--dettaglio-largo` in `app.css` senza usi; commenti che dicono ancora «Archivia/Riattiva/Trasferisci».

**Testo impreciso accettato**: «È anche quella da cui parte «Sposta soldi»» (`PannelloCarta.razor:94`) non vale aprendo da un salvadanaio di un'altra carta o dalla principale stessa.

**Pacchetto con vulnerabilità nota (gravità alta, avviso di NuGet)**: `Microsoft.Extensions.Validation` 10.0.10, preesistente. Aggiornarlo è una dipendenza: la decide l'utente.

## SCOSTAMENTI

- **Terza riapertura, 23/12/2026**, due messaggi fra sessioni dello stesso coordinatore: quattro difetti delle altre pagine (guida del «?», chiave revocata, carattere di «Entra con Google», margini di «Non più attive»), poi tre delle spese (attività sul tasto premuto, stacco in Categorie, scorrimento di «Prendili da»).
- **Attività sul tasto premuto: 309f052 non l'aveva risolto.** La correzione sta nel pulsante di conferma comune, quindi vale in tutta l'app e non solo per spesa, limite e Tabella. Per questo il diff tocca anche note, collezioni, elementi, spazi, recensioni, ogni mese e due pannelli: senza, lì si sarebbe letto «Elimino…» e «Salvo…» insieme.
- **«Prendili da» a 390x430: la causa è dedotta dal codice, non vista in un browser.** Non risulta essere lo scorrimento di `pannelli.js`, che col puntatore non parte (`if (premuto) return;`, `:84`), ma `tastiera.js`: sotto 560 px di altezza il campo «Quanto» col fuoco tiene il pannello in forma compatta; passando alla tendina, che non è un campo di testo, la forma compatta si spegneva e testata e piede crescevano. Torna con «solo il primo clic» e «a 1280 no». Ora resta compatta finché il fuoco è nello stesso pannello. Il passo 51 è la prova.
- Limite dello stesso punto: su un telefono vero, quando la tastiera si chiude lo schermo torna alto e il pannello riprende comunque la misura piena. E su iPhone il tocco su una tessera o un pulsante di solito non prende il fuoco (a memoria), quindi lì vale il comportamento di prima.
- La guida del «?» ora si può raggiungere con Tab (`tabindex="0"`), così si scorre anche da tastiera: contiene solo testo.
- **Seconda riapertura, 23/12/2026**, due messaggi fra sessioni dal coordinatore `local_60dd27d5-940a-47dc-9bd1-5ab5e7cc403c`: i dieci punti di `handoff/prova-59-62/esito-spese.md` più il ritorno uniforme, poi quelli di `esito-altre-pagine.md`.
- Fuori dal `PERIMETRO` del mandato, col secondo messaggio: «Dopo le correzioni delle spese fai anche quelle delle altre pagine: la 61 è chiusa e il suo perimetro passa a te per questi punti.» I file sono in TOCCATI, «Altre pagine». Il segnaposto dell'Informativa non è toccato.
- **Prova rossa fatta dopo la correzione**, al «via ai test»: `Il_testo_semplice_perde_i_segni_delle_caselle` era stato scritto mentre i test erano vietati. Lanciata su un worktree temporaneo fermo a b95a12f, con il solo file di test nuovo: 1 fallito (quello), 78 passati. Il worktree temporaneo è già tolto.
- **Due residui, 23/12/2026**, altri due messaggi dello stesso coordinatore: «Elimina» di una spesa con lo stesso riquadro dei limiti; dopo «Salva» o «Elimina» di un limite si torna da dove lo si è aperto; poi il via ai test. Suite su 9e28793 lanciata anche da lui: 0 failed, 1196 passed.
- **La mia segnalazione sui limiti era inesatta**: andava a Movimenti solo salvando un limite nuovo o eliminandolo; salvandone uno esistente si restava nella pagina con «Salvato.». Ho seguito la richiesta alla lettera: ora si torna indietro anche lì (vedi DA RATIFICARE).
- **Totale in testa a Carte (spese, punto 10): voluto, non cambiato.** `Services/CalcoliCarte.cs:380` dice «per un investimento il versato, non il valore segnato»; lo stesso criterio è nel test `Eton.Tests/CalcoliCarteTests.cs:1369` (che prova l'avviso di archiviazione, non il totale); viene dall'unità 55, commit a267dd6. È una scelta tecnica: non ho trovato una decisione dell'utente. Per cambiarla servono `Pages/Budget.razor:219`, l'avviso di archiviazione e il suo test.
- **Riaperta il 23/12/2026** dal coordinatore `local_60dd27d5-940a-47dc-9bd1-5ab5e7cc403c` con un messaggio fra sessioni, dopo il FATTO del 22/12: unire main (4d0b38b) nel ramo, correggere le nove scritte, nascondere «In <spazio>» sotto 900px. Durante la riapertura la prima riga di questo file è rimasta `FATTO` invece di tornare `in corso`.
- Fuori dal `PERIMETRO` del mandato, per quelle sole righe e con lo stesso messaggio («Questi file ora sono nel tuo perimetro per quelle sole righe»): `Pages/Home.razor`, `Pages/SpaceDetail.razor`, `Shared/PannelloPrimiPassi.razor`, `Shared/InvitoPrimiPassi.razor`, `Services/PrimiPassi.cs`, più `Eton.Tests/PrimiPassiTests.cs`. Gli altri file nuovi del ramo arrivano da main con l'unione.
- File comuni con la 61 toccati: `app.css` (stili comuni dei pannelli, tasto fisso, tastiera, fascia di fondo), `Icona.razor` (sei icone), `Richiudibile.razor.css`, `SegnaSpesa.cs` (solo parole).- `Services/CalcoliPassaggi.cs`, `CalcoliRicorrenti.cs`, `TabellaSpese.cs`: cambiano solo le frasi che si leggono, nessun calcolo. L'unico calcolo cambiato è il valore degli investimenti, con il suo test.
- «N in corso» nei limiti è chiuso all'apertura anche su schermo largo: `Richiudibile` non sa aprirsi in base alla larghezza senza JavaScript.
- I test hanno avuto due giri rossi durante le correzioni (5 poi 3 falliti): solo spazi mancanti nelle frasi attese di `CalcoliPassaggiTests.cs`, corretti dall'autore.
- LAVORO NUOVO parcheggiato, da `local_60dd27d5-940a-47dc-9bd1-5ab5e7cc403c` (coordinatore) per messaggio fra sessioni: «Un solo ritocco, se sei ancora nelle correzioni: la 61 mette in cima a ogni pagina, sotto 900px, una striscia con lo spazio in uso (`Shared/StrisciaTelefono.razor`), quindi «In <spazio>» sotto il titolo delle pagine spese diventa un doppione sul telefono. Toglilo sotto 900px se è una riga di stile; se hai già chiuso il giro, scrivilo solo fra i residui. L'elenco delle parole vecchie rimaste in Home e Primi passi mettilo nel resoconto, file per file: lo porto a 63 e 65.» Il giro era chiuso: fatto il 23/12, alla riapertura.

### Prova nel browser (la fa il capo)

Salvo dove dico altro, ogni passo si fa a 390 px e a 1280 px, in Luce, Sera e Colori (Profilo → Aspetto). In tutti: nessun testo illeggibile, nessuno scorrimento laterale della pagina, fuoco sempre visibile con Tab.

Movimenti (`/expenses`)
1. Apri la pagina → tre voci: «Movimenti», «Carte», «Ogni mese». Dall'alto: i limiti, il riepilogo su fondo colorato, i filtri, le spese divise per giorno. Nessuna cifra «Puoi ancora spendere».
2. 1280: in alto «+ Segna una spesa» e «Impostazioni», niente tasto fisso in basso. 390: il contrario, tasto fisso in basso e nessun pulsante doppio in testata.
3. Tocca «Cerca o filtra» → a 390 si apre un foglio dal basso, a 1280 un riquadro sotto il pulsante; scegli una categoria → l'elenco si restringe; Esc chiude e il fuoco torna sul pulsante.
4. A 900 px di larghezza apri il filtro del periodo → «Dal» e «Al» si vedono interi, niente li copre.
5. A 1280 confronta i bordi di limiti e riepilogo → stesso allineamento e stesso spazio sopra e sotto; le righe del riepilogo hanno margini uguali fra loro.
6. Apri «N in corso» nei limiti → si vedono i limiti con barra e quanto resta. Premi «Segna una spesa» su uno → il pannello ha già la categoria; salva → resti in Movimenti e la cifra del limite è aggiornata.
7. Tocca una spesa → il dettaglio si apre (di fianco a 1280, sopra la pagina a 390); chiudilo → il fuoco torna sulla riga.
8. Spazio senza limiti: fai «Primi passi» mettendo un limite → chiuso il pannello, il limite compare subito senza ricaricare.

Tabella (`/expenses/table`)
9. Passa da «Elenco» a «Tabella» e ritorno (da 640 px) → l'interruttore non cambia misura né posto.
10. 1280: spunta una riga, poi Maiusc+clic su un'altra, anche appena fuori dal quadratino → si seleziona l'intervallo e nessun testo si evidenzia.
11. Una spesa nata da una voce di ogni mese ha stato «registrata · ogni mese».

Carte (`/expenses/budgets`)
12. Apri la pagina → titolo «Carte», nessun limite qui; su ogni carta «Segna una spesa» e «Altro»; sotto «Altro» ci sono tutte le azioni di prima (modifica, sposta soldi, controlla il saldo, spostamenti automatici, nascondi).
13. Investimento con un valore segnato e un versamento fatto dopo: la cifra in Carte e quella nel controllo del saldo della carta che lo contiene sono uguali (esempio: valore 230 segnato il 10, versati 40 il 12 → 270 in tutti e due).
14. «Controlla il saldo», a 1280x800: scrivi il saldo vero, esci dal campo, tornaci → la riga «Differenza» resta tutta visibile sopra il pulsante.
15. Stesso pannello col saldo identico e la data di oggi → il pulsante dice «Torna: è giusto così»; premilo → si chiude, il saldo non cambia, la carta risulta controllata oggi.
16. «Controlla tutti i saldi, uno alla volta», in fondo alla pagina (dopo 30 giorni senza controlli anche «Controlla i saldi» nell'avviso in alto) → passa le carte una alla volta e alla fine lo dice.
17. Carta con un salvadanaio in uso: «Altro» → «Modifica» → «Nascondi» è spento e la frase parla di «salvadanai» e di «nascondili», mai di archiviare o di sezioni.

Ogni mese (`/expenses/recurring`)
18. Apri la pagina → voci in ordine di giorno e «Quanto fa al mese». Una voce che cade l'8 o l'11 → il titolo è «L'8 …» / «L'11 …».
19. Apri una voce, cambia l'importo, salva → «Salvo…» sul pulsante, poi l'elenco aggiornato; a 390 il tasto fisso non copre il modulo.

Impostazioni (`/expenses/settings`)
20. Dal pulsante «Impostazioni» → cinque righe (Carte, Limiti, Spostamenti automatici, Arrotonda e metti da parte, Categorie), ognuna porta alla pagina giusta.
21. «Limiti» → elenco, tocca una riga, cambiala, salva; in tutto il giro si legge «limite» e mai «budget».
22. «Categorie» → rinominane una, poi torna → si torna alle impostazioni.

Pannelli con la tastiera aperta (telefono vero, o 390x430 px)
23. In ciascuno dei pannelli — spesa, carta, sposta soldi, spostamento automatico, controlla il saldo, controlla i saldi, valore — tocca ogni campo → il campo resta visibile e si arriva sempre al pulsante che salva.
24. Pannello della spesa con «Ogni mese» e una descrizione lunga → il pulsante «Segna …, e poi ogni mese» non esce dallo schermo.
25. Nel pannello «Sposta soldi» e negli altri con una tendina: clic sulla tendina → si apre e resta aperta.
26. Durante «Salvo…» tocca fuori dal pannello e premi Esc → non si chiude, e i campi sono spenti.
27. Solo tastiera, 1280: Tab e Maiusc+Tab su Movimenti, Carte, Ogni mese, Impostazioni, Tabella → ordine naturale, fuoco visibile, nessun punto dove si resta bloccati.

Dopo l'unione con la 61
28. 390, sei pagine (Movimenti, Tabella, Carte, Ogni mese, Impostazioni, Categorie) → lo spazio in uso si legge solo nella striscia in cima, non sotto il titolo, e il contenuto non è attaccato al titolo. 1280: «In <spazio>» c'è.
29. 1280 e oltre: le pagine spese ora arrivano a 1120 px invece di 860 → righe e cifre si leggono ancora bene, soprattutto in Ogni mese, Categorie e Impostazioni, che restano a una colonna.
30. Fra 900 e 1000 px, Movimenti, Carte e Ogni mese → i due pulsanti della testata non schiacciano il titolo («Ogni mese» su una riga).
31. Impostazioni e Categorie → la freccia dei collegamenti per tornare è quella con l'asta, allineata al testo.
32. Profilo, sezione degli agenti, «Non più attive» (se c'è) → margini interni regolari.

Riprova dopo la seconda riapertura (oltre ai passi che la prova non ha potuto fare, elencati nei due esiti)
33. 640, 768, 900, 1024, 1100: ogni pagina con pulsanti in testata (Tabella per prima) → titolo intero, mai spezzato in una parola; i pulsanti vanno a capo sotto. A 390 e 900 «Ogni mese» sta su una riga e i pulsanti sono allineati.
34. «Salvo…» su un pulsante primario, uno secondario e uno rosso, col puntatore sopra e mentre si preme → si legge, nei tre aspetti.
35. Tabella a 640 e 900 → scorre solo il riquadro della tabella, non la pagina. Interruttore Elenco/Tabella largo uguale nelle due pagine.
36. Impostazioni → Limiti → apri un limite → in alto c'è «Limiti» e ci torna; a 390 i campi stanno nella fascia; «Elimina» apre il riquadro con la domanda. Categorie e Impostazioni hanno il ritorno sopra il titolo.
37. 390, foglio «Altro» aperto: Tab e Maiusc+Tab girano solo dentro il foglio; Esc lo chiude. Allarga oltre 900 px col foglio aperto → Tab si muove nella pagina.
38. 390, dal foglio «Altro»: apri Spazi, Profilo, Informativa → il fuoco è sul titolo della pagina nuova. Stando in Spazi, tocca di nuovo Spazi → il fuoco è su «Altro».
39. «Passa a questo» nell'elenco e nella pagina di uno spazio → il fuoco è sulla riga, o sul titolo, mai su `body`.
40. Telefono vero (o 390x430): collezione ed elemento → «Avanti» porta al campo dopo senza salvare, sull'ultimo «Fatto» salva come prima. Nota: niente fascia vuota a sinistra di «Fatto».
41. Home «Gestisci questo spazio» e Informativa «Segnala un problema» → alti almeno 44 px. Anteprima di una nota con caselle → nessuna parentesi quadra. Titoli «Nuova nota», «Nuova collezione», «Nuovo elemento».
42. 390, Carte, in fondo alla pagina → l'ultimo elemento resta sopra il tasto «+ Segna spesa».
43. «Elimina» di una spesa e di un'entrata nel modulo, poi in Tabella con 1 riga e con 3 → si apre il riquadro con la frase su cosa succede, in Tabella dice quante; «Annulla» non elimina nulla. In Tabella il riquadro sta su una riga sua e non esce dallo schermo, a 640 e a 1280.
44. Limite aperto da Impostazioni → Limiti: dopo «Salva» (nuovo ed esistente) e dopo «Elimina» si torna a Limiti. Aperto da Movimenti: si torna a Movimenti. Il collegamento in alto dice sempre lo stesso posto in cui si torna (il passo 36 vale aprendo da Impostazioni).

Riprova dopo la terza riapertura
45. Guida del «?» in Movimenti, Profilo e nella pagina di uno spazio, a 390x844, 375x667, 390x430 e 1280x800 → sta tutta nello schermo coi margini, si legge dalla prima frase, scorre al suo interno (dito, rotella, Tab e frecce). La «×» si vede sempre, è almeno 44 px e chiude; chiudono anche Esc e il tocco fuori.
46. Profilo, chiavi degli agenti: crea una chiave e, con «Copia adesso le istruzioni» aperto, revocane un'altra → il blocco resta. Revoca quella appena creata → il blocco sparisce.
47. Benvenuto «Entra con Google» e il pulsante «?» → carattere Inter.
48. «Non più attive» (Profilo) e «N in corso» (limiti) col puntatore sopra → il fondo ha 8 px di margine per lato, la freccia non tocca il bordo, testo e freccia non si spostano, nessuno scorrimento laterale a 390.
49. Elimina una spesa, un limite, poi righe in Tabella (con la rete rallentata) → il tasto rosso dice «Elimino…» e «Salva» resta «Salva». «Chiudi a fine mese» di un limite → «Chiudo…», e «Elimina» accanto non cambia testo.
50. Categorie → 24 px fra «Aggiungi» e «Categorie tue e dello spazio». Togline una mentre ne rinomini un'altra → «Tolgo…» sul tasto premuto, «Salva» non cambia.
51. 390x430, «Sposta soldi»: «Quanto» col fuoco, poi primo clic vero su «Prendili da» → il pannello non cambia misura e non scorre, la tendina resta aperta; anche al secondo clic. Chiudi il pannello → la barra in basso torna. Su un telefono vero lo stesso giro: la tendina non si richiude.

## DECISIONI DELL'UTENTE QUI

nessuna

## DA RATIFICARE

- Salvando un limite già esistente si esce dalla pagina e si torna da dove lo si è aperto; «Salvato.» non compare più. Raccomando di tenerlo: è come si comporta un limite nuovo; si annulla rimettendo il caso `Salvata` in `SalvaCon` (`Pages/BudgetEdit.razor`).
- Sotto 1100 px l'intestazione della tabella non resta più ferma in alto mentre si scorre: è il prezzo del riquadro che scorre da solo. Raccomando di tenerlo; si annulla togliendo una regola in `Shared/Griglia.razor.css`.
- Nell'elenco Spazi, uno spazio creato da te dice «l'hai creato tu, puoi invitare altri», anche se altri ci sono già: contare le persone chiederebbe una lettura in più. Raccomando di tenerlo; si annulla cambiando una riga in `Pages/Spaces.razor`.
- «Torna: è giusto così» quando il saldo è già giusto: segna la carta come controllata oggi, senza movimenti. Raccomando di tenerlo (è nella pagina di riferimento); si annulla rimettendo il pulsante spento con differenza 0.
- Dopo una spesa segnata da un limite si resta in Movimenti, dove ora stanno i limiti. Raccomando di tenerlo; si annulla rimettendo la navigazione in `SuSegnata`.
- Su schermo largo il tasto fisso sparisce dove la testata ha già «Segna una spesa». Raccomando di tenerlo; è una regola sola in `app.css`.
- Restano due note che la pagina di riferimento non ha: «Da spendere nei limiti» e «Carta principale» nel riepilogo, per non perdere informazioni. Raccomando di tenerle fino alla 63.
- «N in corso» dei limiti chiuso all'apertura anche su schermo largo. Raccomando di decidere dopo averlo visto.

## SEGNALAZIONI

STATO: aperta
DA: unità 60 di Eton, side session in un worktree
INNESCO: fine turno di una sessione-unità mentre in `handoff/PIANO.md` della radice un'altra unità è ancora IN CORSO con resoconto FATTO
Cosa è successo: l'avviso chiede all'unità di aggiornare `handoff/PIANO.md`, che è del capo e sta nel NON TOCCARE del suo mandato.
Perché: l'hook non distingue il capo da una sessione-unità aperta come side.
Proposta: farlo scattare solo per la sessione che è il capo di quel piano.

NOTE: nessuna — i fatti da ricordare sono già scritti nel codice o si leggono dal diff e dal resoconto.
