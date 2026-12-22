UNITÀ: 60 — ESITO: FATTO

GATE: mcp__synapse__test root=G:\Sviluppo\Eton\.claude\worktrees\nice-northcutt-29ae04 → test: 0 failed, 1189 passed, 0 skipped (dopo l'ultima correzione, stesso codice del commit)

COMMIT: 0d18c09cfd2952c18301b69fe70d7ae631d84d4d su `SYS/nice-northcutt-29ae04` (area spese), preceduto dai file comuni: efa8232 `app.css` · 9a01378 `Icona.razor` · 3d5ddfd `Richiudibile.razor.css` · e65b695 `SegnaSpesa.cs`. Nessun push.

FATTO per codice e test. **Nessuno ha ancora visto il risultato in un browser**: i passi sono in `SCOSTAMENTI`, «Prova nel browser».

**Per l'unione in main, da guardare prima**: la 60 e la 61 hanno aggiunto tutte e due un'icona `case "indietro"` in `Shared/Icona.razor` (60: solo la punta; 61: freccia con l'asta, per il link sopra il titolo). Tenerle entrambe non compila (etichetta doppia nello `switch`): si tiene quella della 61 e si toglie la mia, che serve solo ai collegamenti «Movimenti» e «Impostazioni delle spese» di `Pages/SpeseImpostazioni.razor`. **Git non lo segnala come conflitto**: si vede solo compilando.
I conflitti che git segnala, provando l'unione in sola lettura con main a 1321250, sono tre e si risolvono tenendo entrambe le parti: in `wwwroot/css/app.css` i due selettori della fascia di fondo (la 60 aggiunge `.rich-sezione`, la 61 `.testa-registro`), in `Shared/Icona.razor` il commento `<summary>` di `Nome`.

## TOCCATI

File comuni con la 61, in commit separati: `wwwroot/css/app.css` +133/−22 · `Shared/Icona.razor` +25/−4 · `Shared/Richiudibile.razor.css` +16/−16 · `Shared/SegnaSpesa.cs` +4/−4 (con `Eton.Tests/SegnaSpesaTests.cs` +4/−4).

Pagine: `Pages/Spese.razor` +152/−151 · `Pages/Spese.razor.css` +64/−18 · `Pages/SpeseTabella.razor` +21/−7 · `Pages/SpeseTabella.razor.css` +47/−15 · `Pages/SpeseImpostazioni.razor` +173/−0 (nuovo) · `Pages/SpeseImpostazioni.razor.css` +44/−0 (nuovo) · `Pages/SpesaEdit.razor` +18/−14 · `Pages/Budget.razor` +177/−399 · `Pages/Budget.razor.css` +25/−49 · `Pages/BudgetEdit.razor` +40/−37 · `Pages/Ricorrenti.razor` +156/−97 · `Pages/Ricorrenti.razor.css` +69/−42 · `Pages/RicorrenteEdit.razor` +44/−47 · `Pages/Categorie.razor` +7/−5

Componenti: `Shared/BloccoLimiti.razor` +283/−0 (nuovo) · `Shared/BloccoLimiti.razor.css` +27/−0 (nuovo) · `Shared/BancaComprende.razor` +10/−16 · `Shared/ChipFiltro.razor` +11/−5 · `Shared/ChipFiltro.razor.css` +35/−48 · `Shared/DettaglioSpesa.razor` +6/−4 · `Shared/DettaglioSpesa.razor.css` +24/−27 · `Shared/Griglia.razor` +12/−8 · `Shared/Griglia.razor.css` +65/−46 · `Shared/NavigazioneSpese.razor` +8/−15 · `Shared/NavigazioneSpese.razor.css` +12/−19 · `Shared/PannelloAllineaTutto.razor` +42/−29 · `Shared/PannelloAllineamento.razor` +48/−24 · `Shared/PannelloAllineamento.razor.css` +1/−20 · `Shared/PannelloCarta.razor` +34/−28 · `Shared/PannelloPassaggio.razor` +43/−35 · `Shared/PannelloSpesa.razor` +150/−119 · `Shared/PannelloTrasferimento.razor` +47/−37 · `Shared/PannelloValore.razor` +32/−21 · `Shared/RiepilogoPeriodo.razor` +8/−5 · `Shared/RiepilogoPeriodo.razor.css` +16/−16 · `Shared/SchedaCarta.razor` +88/−80 · `Shared/SchedaCarta.razor.css` +14/−0

Calcoli e testi: `Services/CalcoliCarte.cs` +32/−18 · `Services/CalcoliPassaggi.cs` +11/−11 · `Services/CalcoliRicorrenti.cs` +2/−2 · `Services/TabellaSpese.cs` +2/−2 · `wwwroot/js/pannelli.js` +6/−0
Test: `Eton.Tests/CalcoliCarteTests.cs` +31/−13 · `Eton.Tests/CalcoliPassaggiTests.cs` +22/−22 · `Eton.Tests/CartaRicorrentiTests.cs` +2/−2 · `Eton.Tests/SchedaCartaTests.cs` +9/−2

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
- bug-hunter BH4: fuori scope — testi di Home e Primi passi che rimandano a nomi vecchi — `«Primi passi» è in fondo a «Carte e budget».` (elenco in FUORI SCOPE)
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

## FUORI SCOPE

**Parole vecchie rimaste, file per file (per 63 e 65).** I numeri di riga sono del mio ramo, senza la 61:
- `Pages/Home.razor:188` «giorni dall'ultimo allineamento» e pulsante «Allinea tutto» → il pulsante in Carte è «Controlla i saldi».
- `Pages/Home.razor:197` collegamento «Carte e budget» → «Carte».
- `Shared/PannelloPrimiPassi.razor:201` «apri «Carte e budget» e premi «Allinea tutto»» → «Carte», «Controlla tutti i saldi, uno alla volta».
- `Shared/PannelloPrimiPassi.razor:260` «Vuoi un budget per qualcosa?» → «limite».
- `Shared/PannelloPrimiPassi.razor:526` «C'è già un budget per …» → «limite».
- `Shared/InvitoPrimiPassi.razor:22` ««Primi passi» è in fondo a «Carte e budget»» → «Carte».
- `Services/PrimiPassi.cs:87` «cambiala dalla pagina Ricorrenti» → «Ogni mese».
- `Services/PrimiPassi.cs:123` etichetta «Budget» → «Limiti».
- `Pages/SpaceDetail.razor:146` «le spese, i budget e le ricorrenti» → «i limiti e le voci di ogni mese».

**Ritocco chiesto dal coordinatore a giro chiuso, non fatto**: «In <spazio>» sotto il titolo, doppione sul telefono con la striscia della 61. È sempre `<p class="sottotitolo">In <strong>…`: `Pages/Spese.razor:63`, `Pages/Budget.razor:49`, `Pages/Ricorrenti.razor:52`, `Pages/SpeseTabella.razor:74`, `Pages/Categorie.razor:44`, `Pages/SpeseImpostazioni.razor:66`. La classe `.sottotitolo` è usata anche in Benvenuto, Home, Note e Collezioni (sul mio ramo, prima della 61): nasconderla sotto 900px in `app.css` tocca anche quelle.

**Un difetto del mandato che non sta in questi file**: il tocco che si perde durante «Salva» è in `Pages/NoteEdit.razor` (`if (occupato && spunteInCorso == 0) return false;`), pagina della 61. Nei pannelli spese, a lettura, non c'è: durante il salvataggio i campi sono spenti, velo ed Esc non chiudono e il pulsante dice «Salvo…».

**Ciò che la pagina di riferimento mostra e l'app non sa fare: non è finto, manca** (63-66): la cifra «Puoi ancora spendere»; la carta su cui arriva un'entrata; gli obiettivi; «Ti aiuto io» e le procedure guidate; la spesa salvata toccando la categoria; il riquadro «È arrivata / L'ho pagata»; «Finisce dopo quante volte» e «Ricarica una tessera» nel modulo di ogni mese; la scelta del mese da cui parte un limite; il filtro per carta; le icone di categoria; i disegni negli stati vuoti; «Altrove»; «li tengo a parte» automatico; il dettaglio aperto dalla tabella.

**Pulizia rimandata**: `SpeseImpostazioni` contiene due pagine in un componente e il menu legge i limiti senza mostrarli (BE2); le righe delle ultime spese sono scritte due volte, in `BloccoLimiti` e `Budget` (BE4); la «×» del dettaglio ha un disegno suo (CF5); `.riga-imp` e `.voce-mese` rifanno la riga comune (CF6); `.interruttore-vista`, `.azioni-c`, `.fuori` copiate (CF7); `Services/DopoSegna.cs` non è più usato dall'app, solo da `Eton.Tests/DopoSegnaTests.cs` (non cancellati: non li ho creati io); la lettura di `/expenses?categoria=` in `Spese.razor` non è più raggiunta da nessun collegamento; `Shared/PannelloAllineamento.razor.css` quasi vuoto; `--dettaglio-largo` in `app.css` senza usi; commenti che dicono ancora «Archivia/Riattiva/Trasferisci».

**Testo impreciso accettato**: «È anche quella da cui parte «Sposta soldi»» (`PannelloCarta.razor:94`) non vale aprendo da un salvadanaio di un'altra carta o dalla principale stessa.

**Pacchetto con vulnerabilità nota (gravità alta, avviso di NuGet)**: `Microsoft.Extensions.Validation` 10.0.10, preesistente. Aggiornarlo è una dipendenza: la decide l'utente.

## SCOSTAMENTI

- File comuni con la 61 toccati: `app.css` (stili comuni dei pannelli, tasto fisso, tastiera, fascia di fondo), `Icona.razor` (sei icone), `Richiudibile.razor.css`, `SegnaSpesa.cs` (solo parole). Vedi l'avviso sull'icona «indietro» in testa.
- `Services/CalcoliPassaggi.cs`, `CalcoliRicorrenti.cs`, `TabellaSpese.cs`: cambiano solo le frasi che si leggono, nessun calcolo. L'unico calcolo cambiato è il valore degli investimenti, con il suo test.
- «N in corso» nei limiti è chiuso all'apertura anche su schermo largo: `Richiudibile` non sa aprirsi in base alla larghezza senza JavaScript.
- I test hanno avuto due giri rossi durante le correzioni (5 poi 3 falliti): solo spazi mancanti nelle frasi attese di `CalcoliPassaggiTests.cs`, corretti dall'autore.
- LAVORO NUOVO parcheggiato, da `local_60dd27d5-940a-47dc-9bd1-5ab5e7cc403c` (coordinatore) per messaggio fra sessioni: «Un solo ritocco, se sei ancora nelle correzioni: la 61 mette in cima a ogni pagina, sotto 900px, una striscia con lo spazio in uso (`Shared/StrisciaTelefono.razor`), quindi «In <spazio>» sotto il titolo delle pagine spese diventa un doppione sul telefono. Toglilo sotto 900px se è una riga di stile; se hai già chiuso il giro, scrivilo solo fra i residui. L'elenco delle parole vecchie rimaste in Home e Primi passi mettilo nel resoconto, file per file: lo porto a 63 e 65.» Il giro era chiuso: è fra i residui, con i punti esatti; l'elenco è in FUORI SCOPE.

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

## DECISIONI DELL'UTENTE QUI

nessuna

## DA RATIFICARE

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
