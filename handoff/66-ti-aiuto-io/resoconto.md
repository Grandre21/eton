UNITÀ: 66 — ESITO: FATTO

Seconda consegna: le correzioni dopo la prova nel browser del capo sono in «GIRO DI CORREZIONI», qui sotto, coi passi da riprovare. **Le correzioni
non sono ancora state viste in un browser.** Firme condivise: `contratti.md`; disegno dell'interfaccia: `interfaccia.md` (stessa cartella).

## GIRO DI CORREZIONI (sopra 45cc70b; brief: `brief-correzioni-prova.md`, `-2.md`, `-3.md`)

TOCCATI (14 file, 304 inserzioni e 74 cancellazioni, nessun file nuovo): `Eton.Tests/GuidaProceduraTests.cs` +101/−1 · `Eton.Tests/SegnaSpesaTests.cs` +46/−0 ·
`Pages/Budget.razor` +3/−1 · `Shared/CorniceGuidata.razor` +4/−1 (.css +1/−0) · `Shared/FoglioAiuto.razor` +29/−6 · `Shared/GuidaProcedura.cs` +35/−1 ·
`Shared/Intervista.razor` +9/−13 · `Shared/InvitoIntervista.razor` +1/−1 · `Shared/PannelloSpesa.razor` +17/−10 · `Shared/PassoProcedura.razor` +29/−19 ·
`Shared/SegnaSpesa.cs` +11/−9 · `Shared/TiAiuto.cs` +15/−10 · `wwwroot/css/app.css` +3/−2

### Che cosa è stato corretto
1. **Fuoco perso chiudendo il foglio** (Esc, X, tocco fuori): era chiesto prima che menu e pagina tornassero attivi. Ora viene dopo il ridisegno
   (`FoglioAiuto.razor`, `Chiudi`). «Il saldo non è giusto?» aperto da un collegamento non sapeva a chi renderlo: ora va al pulsante di Carte che apre lo stesso pannello.
2. **Doppio tocco su «Cambia»**: il secondo tocco entro 400 ms si scarta, su «Cambia», tessere e pillole (`CorniceGuidata.AppenaCambiato`).
3. **Avviso dopo la X della proposta del saldo**: ora «Va bene. Quando vuoi, trovi tutto in «Ti aiuto io», nel menu.», vero a ogni larghezza.
4. **«Abbigliamento» spezzato a 390**: la parola misura 98 px a 14 px di carattere e 91 a 13, contro 95 disponibili. Ora margine laterale di 2 px,
   carattere da 13 px nelle finestre guidate sotto i 400 px, e a capo con il trattino se ancora non ci sta.
5. **Campo della categoria nuova sotto il piede a 1280x800**: tornando al passo il fuoco andava sul titolo, ora va sul campo, che così scorre in vista.
6. **«Sposta soldi» → «Qualcosa di nuovo» con una procedura a metà.** Su una bozza solo compilata i valori nuovi vincevano già (`TiAiuto.cs:72`). Se però un salvataggio
   si era fermato a metà, la cifra vecchia vinceva in silenzio: **difetto, corretto con tre test**. Ora la metà scritta si toglie, poi valgono cifra e «Da» nuovi
   (`GuidaProcedura.cs:112`); se non si riesce a toglierla lo dice, e la cifra vecchia non si salva (`:127`). Se nel pannello la cifra è vuota, resta quella della bozza e si vede al riepilogo.
7. **Fuoco perso dopo «Mettili da parte» da Carte**: la pagina rilegge e spegne i pulsanti, anche quello appena messo a fuoco. Ora il fuoco si rende di nuovo a rilettura
   finita, a chi ha aperto il foglio o, se non c'è più, al primo «Segna una spesa» visibile (`SegnaSpesa.cs:64`).

**Non toccato: «Sposta soldi» in Home apre Carte senza il pannello.** È un collegamento semplice a Carte (`RiquadroCifra.razor`, `href="expenses/budgets"`), arrivato con la
63 (869bab6) e mai cambiato dalla 66: c'era già.

Scelte lasciate a me:
- **Invio** manda avanti in «Quanto al mese» e in «Come lo chiami», dove il campo è l'unica risposta. Non dove sotto ci sono altre scelte («Quanto metti da parte», «Quanto ti serve»): le salterebbe.
- **Stipendio non salvato**: «Lo stipendio non è ancora salvato: riprova fra un momento. Quello che hai scritto è ancora qui.» Prima la frase non diceva che cosa mancava.

### Passi da riprovare (nessuno è ancora stato visto in un browser)
- R1. 390 e 1280: aprire «Ti aiuto io» e chiudere con Esc, con la X e toccando fuori. → Il fuoco torna su chi l'ha aperto. A 390 si apre da «Altro»: se quella voce non è più visibile, va su «Segna una spesa».
- R2. «Il saldo non è giusto?» dalla Home e dal foglio, anche stando già su Carte, poi Esc. → Il fuoco non si perde.
- R3. Doppio tocco veloce su «Cambia», su una tessera e su una pillola. → Un passo solo. Un tocco normale, passato mezzo secondo, funziona.
- R4. La X della proposta del saldo a 390 e 1280. → L'avviso dice «nel menu».
- R5. «Abbigliamento» a 390, 375 e 360, nel foglio e in «Segna una spesa». → Non si spezza a caso; al più va a capo col trattino. I 2 px valgono anche per le tessere della modifica di una spesa, di «Sposta soldi» e di «La banca comprende…».
- R6. 1280x800: «Scrivi una categoria nuova», avanti, poi «Cambia» sulla categoria. → Il campo è in vista col fuoco dentro. Lo stesso con «Altro» in «Mettere da parte», e riaprendo una bozza ferma lì.
- R7. Invio in «Quanto al mese» e in «Come lo chiami». → Avanti di un passo.
- R8. Senza rete, scrivere lo stipendio e toccare una delle due procedure. → La frase nomina lo stipendio.
- R9. «Mettere da parte» fino al riepilogo con 50; staccare la rete a salvataggio iniziato, così che si fermi a metà; riattaccarla; «Sposta soldi» con 80 e un altro «Da» → «Qualcosa di nuovo». → Per un attimo
  «Un momento…», con la X che non chiude; poi 80 e il conto nuovo. Confermando: una sola copia di salvadanaio e movimento.
- R10. 1280, Carte → «Altro» su un conto → «Sposta soldi» → «Qualcosa di nuovo» → «Mettili da parte». → Il fuoco non finisce su BODY. Lo stesso creando un limite da Home e da Spese.

### Review del giro
review: E — correzioni dopo la prova
  bug-hunter      RILIEVI: 0
                  NON VERIFICABILE — per live-testing/ui-critic: dove finisce il fuoco alla chiusura in un browser vero; campo del passo 1 sopra il piede con tastiera aperta; «Abbigliamento» nella tessera
  conformity      RILIEVI: 1
                  NON VERIFICABILE — per live-testing/ui-critic: se «Abbigliamento» sta nella tessera col padding 2px e come va a capo con `hyphens: auto`, anche nelle tessere del pannello della spesa
  threat-hunter   RILIEVI: 0
  backend-expert  RILIEVI: 1
  test rosso      Tornando_a_un_nome_scritto_a_mano_si_riprende_dal_suo_campo: Eton.Tests/GuidaProceduraTests.cs:142:35  error CS1061: 'GuidaProcedura' does not contain a definition for 'CampoDaRiprendere'
  checker         istruttoria unica con F e G: valgono le righe di G

review: F — rilievi, bozza a metà, fuoco da Carte
  bug-hunter      RILIEVI: 3
  conformity      RILIEVI: 0
  threat-hunter   RILIEVI: 0
  backend-expert  RILIEVI: 3
  test rosso      Sposta_soldi_su_una_bozza_scritta_a_meta_la_disfa_e_porta_la_cifra_nuova: Assert.Equal() Failure: Values differ Expected: Tuple ("80", b32147e6-2836-442f-bf29-ab1576ca2404, 4) Actual:   Tuple ("50", null, 4)
  test rosso      Se_la_meta_scritta_non_si_toglie_la_cifra_vecchia_non_si_salva: Assert.Equal() Failure: Strings differ Expected: "Una parte era già stata scritta e non rie"··· Actual:   null
  test rosso      Chi_annuncia_puo_rendere_il_fuoco_da_se: Eton.Tests/SegnaSpesaTests.cs:125:15  error CS1501: No overload for method 'Annuncia' takes 2 arguments [Eton.Tests]
  checker         istruttoria unica con E e G: valgono le righe di G

review: G — rilievi di F
  bug-hunter      RILIEVI: 0
  conformity      RILIEVI: 0
  threat-hunter   RILIEVI: 0
  backend-expert  non lanciato — 7 files changed, 82 insertions(+), 24 deletions(-)
                  · 0 create mode · 0 dichiarazioni/endpoint
  test rosso      Un_secondo_Sposta_soldi_senza_cifra_tiene_quella_in_attesa: Eton.Tests/GuidaProceduraTests.cs:444 Assert.Equal() Failure: Values differ Expected: Tuple ("80", 18dd9df2-be36-43a6-bb1e-f9815ccb73bf) Actual:   Tuple ("50", 18dd9df2-be36-43a6-bb1e-f9815ccb73bf)
  test rosso      Se_nessuna_pagina_rilegge_il_fuoco_di_chi_annuncia_non_resta_in_sospeso: Eton.Tests/SegnaSpesaTests.cs:154 Assert.Equal() Failure: Values differ Expected: Tuple (0, 0) Actual:   Tuple (1, 0)
  checker         VERDETTI: risolti 8 · non risolti 0 · non verificabili 0
                  ROSSO: confermati 6 · non confermati 0 · non verificabili 0

### Adjudica del giro (6 = E, 7 = F; nessun rilievo infondato)
- conformity CC1-6: fondato → corretto — misura del carattere scritta a mano — verificato: risolto — Shared/CorniceGuidata.razor.css:118
- backend-expert BE1-6: fondato → corretto — due metodi gemelli — verificato: risolto — Shared/PassoProcedura.razor:258
- bug-hunter BH1-7: fondato → corretto — un secondo «Sposta soldi» senza cifra perdeva quella in attesa — verificato: risolto — Shared/TiAiuto.cs:67
- bug-hunter BH2-7: fondato → corretto — il foglio si poteva chiudere mentre toglieva la metà scritta; codice aperto da me — verificato: risolto — Shared/FoglioAiuto.razor:150 (senza test)
- bug-hunter BH3-7: fondato → corretto — su Note e Raccolte il fuoco restava in sospeso — verificato: risolto — Shared/SegnaSpesa.cs:67
- backend-expert BE1-7: fondato → corretto — un metodo «Leggi» che scriveva — verificato: risolto — Shared/GuidaProcedura.cs:118
- backend-expert BE2-7: fondato → corretto — tre campi per un valore solo — verificato: risolto — Shared/TiAiuto.cs:15
- backend-expert BE3-7: fondato → corretto — due campi da tenere allineati — verificato: risolto — Shared/SegnaSpesa.cs:35

### Fuori scope, visto in questo giro (dedotto dal codice)
- Il salvataggio diretto di «Sposta soldi», e forse altri pannelli di Carte, rendono il fuoco a un pulsante che la rilettura può spegnere: stesso difetto del punto 7, c'era già.
- Se non si riesce a **togliere** lo stipendio, la frase resta quella generica.
- Chiudendo il foglio nell'istante in cui si rinnova la sessione, e riaprendolo subito su una procedura a metà, due annullamenti possono ancora sovrapporsi: finestra molto stretta.
- `RicorrenteEdit` ascolta le novità ma non dice quando ha finito di rileggere: lì il fuoco in sospeso si perde alla navigazione. Nessun effetto visibile trovato.

Da qui in giù: il resoconto della prima consegna, con le righe di `CONTRATTI`, il `GATE` e il passo 20 aggiornati.

TOCCATI (contro 7447403; 63 file di codice, 3778 inserzioni e 368 cancellazioni):
- Nuovi, procedure: `Services/Procedure.cs` +257/−0 · `Services/ScrittoreProcedure.cs` +216/−0 · `Services/ArchivioProcedure.cs` +43/−0 ·
  `Shared/GuidaProcedura.cs` +269/−0 · `Shared/TiAiuto.cs` +88/−0 · `Shared/FoglioAiuto.razor` +279/−0 (.css +4/−0) ·
  `Shared/PassoProcedura.razor` +270/−0 (.css +17/−0) · `Shared/SceltaGrande.razor` +23/−0 (.css +21/−0)
- Nuovi, dalla divisione dell'intervista: `Shared/EsitoIntervista.razor` +35/−0 (.css +7/−0) · `Shared/QuelloCheHoCapito.razor` +50/−0 (.css +32/−0)
- Test: `Eton.Tests/GuidaProceduraTests.cs` +347/−0 · `ProcedureTests.cs` +524/−0 · `ScrittoreProcedureTests.cs` +671/−0 · `TestiTests.cs` +9/−0
- Ingressi e intervista: `Shared/Intervista.razor` +128/−83 (.css +1/−44) · `Shared/InvitoIntervista.razor` +83/−11 · `Shared/Navigazione.razor` +14/−4
  (.css +29/−4) · `Shared/PannelloTrasferimento.razor` +15/−79 (.css cancellato, +0/−4) · `Shared/BloccoLimiti.razor` +3/−1 · `Pages/Home.razor` +18/−9
  (.css +0/−3) · `Pages/Budget.razor` +13/−3 · `Pages/SpeseImpostazioni.razor` +13/−0 · `Pages/Categorie.razor` +19/−0 · `Layout/MainLayout.razor` +17/−4
- Servizi e pezzi comuni: `Program.cs` +1/−0 · `Services/ArchivioIntervista.cs` +1/−6 · `Services/BudgetRepository.cs` +2/−2 · `Services/CarteRepository.cs` +10/−2 ·
  `Services/PassaggiRepository.cs` +4/−3 · `Services/Intervista.cs` +10/−0 · `Services/Testi.cs` +7/−0 · `Shared/AvvisoSegna.razor` +27/−11 ·
  `Shared/SegnaSpesa.cs` +11/−1 · `Shared/TestiSegna.cs` +7/−2 · `Shared/Disegno.razor` +10/−1 · `Shared/Icona.razor` +11/−1 · `wwwroot/css/app.css` +53/−1
- Difetti lievi: `Shared/PannelloSpesa.razor` +36/−13 (.css +9/−23) · `Shared/ComeCiArrivo.razor` +8/−9 · `Shared/Uscita.cs` +16/−4 · `Shared/SchedaCarta.razor` +4/−4 ·
  `Shared/RecensioniElemento.razor` +3/−3 · `Shared/RiquadroCifra.razor` +2/−2 · `Pages/BudgetEdit.razor` +4/−4 · `Pages/CollectionEdit.razor` +3/−3 ·
  `Pages/ItemEdit.razor` +3/−3 · `Pages/NoteEdit.razor` +4/−4 · `Pages/RicorrenteEdit.razor` +4/−4 · `Pages/SpaceDetail.razor` +5/−5 · `Pages/Spaces.razor` +2/−2 ·
  `Pages/SpesaEdit.razor` +3/−3 · `Pages/Spese.razor` +1/−1 · `Pages/SpeseTabella.razor` +2/−2

REVIEW:

review: D1 — difetti lievi delle pagine
  bug-hunter      RILIEVI: 0
                  NON VERIFICABILE — per live-testing/ui-critic: resa del «?», piede del pannello, categorie a tastiera aperta (anche con l'avviso di bozza)
  conformity      RILIEVI: 4
  threat-hunter   RILIEVI: 0
  backend-expert  RILIEVI: 5
                  NON VERIFICABILE — per live-testing/ui-critic: `scrollbar-gutter` con `overflow:hidden` sul piede, legenda nascosta a tastiera aperta
  checker         VERDETTI: claim fondati 18 su 18 · risolti 15 · non risolti 2 (CP4, BE5: stessa correzione) · fuori scope 1 (CC3) · non verificabili 0
  checker         VERDETTI: risolti 3 · non risolti 0 · non verificabili 0

review: D2 — difetti lievi dell'intervista e dei testi
  bug-hunter      RILIEVI: 3
  conformity      RILIEVI: 6
  threat-hunter   RILIEVI: 0
  backend-expert  non lanciato — 13 files changed, 54 insertions(+), 41 deletions(-)
                  · 0 create mode · 0 dichiarazioni/endpoint
  checker         istruttoria unica con D1: le due righe qui sopra valgono per tutti e due

review: D — divisione dell'intervista
  bug-hunter      RILIEVI: 0
  conformity      RILIEVI: 0
                  NON VERIFICABILE — per live-testing/ui-critic: che la resa del passo finale e di «Quello che ho capito» (anche a tastiera aperta) sia identica a prima; l'ho verificato solo sul testo dei CSS.
  threat-hunter   RILIEVI: 0
  backend-expert  RILIEVI: 0
  checker         nessuna istruttoria

review: L — logica delle procedure
  bug-hunter      RILIEVI: 5
  conformity      RILIEVI: 4
  threat-hunter   RILIEVI: 0
  backend-expert  RILIEVI: 4
  test rosso      ProcedureTests, ScrittoreProcedureTests (d95c5a6): Eton.Tests/ProcedureTests.cs:35:20  error CS0246: The type or namespace name 'DatiProcedure' could not be found
  checker         VERDETTI: risolti 13 · non risolti 0 · non verificabili 0
                  ROSSO: confermati 3 · non confermati 0 · non verificabili 0 (riga unica per i tre commit di test: L, U, C)

review: U — il motore dei passi e il foglio «Ti aiuto io»
  bug-hunter      RILIEVI: 1
                  NON VERIFICABILE — per live-testing/ui-critic: le tessere, le pillole e «Cambia» di `PassoProcedura` avanzano senza la finestra di 400 ms che `CorniceGuidata.DalPiede` ha per il piede. Va provato se il secondo tocco di un doppio tocco cade su un comando appena comparso (tessera, poi «Cambia»; o «Cambia», poi una tessera); dal codice non si ricavano le posizioni.
  conformity      RILIEVI: 8
                  NON VERIFICABILE — per live-testing/ui-critic: resa della riga «categoria nuova» (se con lo stile ereditato «Usa» va a capo) e allineamento dell'icona aggiunta.
  threat-hunter   RILIEVI: 0
  backend-expert  RILIEVI: 5
  test rosso      GuidaProceduraTests (e816c3d): Eton.Tests/GuidaProceduraTests.cs:55:52  error CS0246: The type or namespace name 'Procedura' could not be found
  checker         VERDETTI: risolti 20 · non risolti 0 · non verificabili 0 (istruttoria unica con I)

review: I — gli ingressi
  bug-hunter      RILIEVI: 3
  conformity      RILIEVI: 7
                  NON VERIFICABILE — per live-testing/ui-critic: la colonna da 900px con «Ti aiuto io» a riga intera sopra selettore e profilo, la voce-pulsante nel foglio «Altro», le tre scelte del terzo passo.
  threat-hunter   RILIEVI: 0
  backend-expert  RILIEVI: 4
  checker         istruttoria unica con U: vale la riga qui sopra

review: C — correzioni di U e I (22 files changed, 276 insertions(+), 256 deletions(-))
  bug-hunter      RILIEVI: 1
                  NON VERIFICABILE — per live-testing/ui-critic: resa delle `SceltaGrande` ora dentro `<section class="scheda">` (Shared/Intervista.razor:113-121).
  conformity      RILIEVI: 3
                  NON VERIFICABILE — per live-testing/ui-critic: la guida (direzione-visiva.html:354) dà a `.g-nomi` `margin: var(--s2) 0 var(--s4)`; la classe comune non lo ha e il margine resta solo in Intervista.razor.css, quindi i nomi in PassoProcedura ne sono privi (com'era prima del diff).
  threat-hunter   RILIEVI: 0
  backend-expert  RILIEVI: 0
                  NON VERIFICABILE — per live-testing/ui-critic: resa di `.tessera-altre.nuova`, `.nuova-categoria` e delle regole `.g-esito`/`.g-nomi`/`.tessera-tocco`, passate da CSS isolato a globale.
  test rosso      «Da fuori», FraseErrore/Selettore, Elenca (32aaede): Eton.Tests/TestiTests.cs:39:39  error CS0117: 'Testi' does not contain a definition for 'Elenca'
  checker         VERDETTI: risolti 3 · non risolti 0 · non verificabili 0

review: C2 — tre ritocchi
  bug-hunter      RILIEVI: 0
  threat-hunter   RILIEVI: 0
  conformity      non lanciato — 4 files changed, 8 insertions(+), 3 deletions(-)
  backend-expert  non lanciato — 4 files changed, 8 insertions(+), 3 deletions(-)
                  · 0 create mode · 0 dichiarazioni/endpoint
  checker         nessuna istruttoria

CONTRATTI:
- `public static Mancanza? Manca(BozzaMeno b, DatiProcedure dati)` — Services/Procedure.cs:77
- `public static Mancanza? Manca(BozzaParte b, Guid spazioId, Guid? autore, DatiProcedure dati)` — Services/Procedure.cs:102
- `public static Card? Partenza(BozzaParte b, Guid spazioId, DatiCarte dati)` — Services/Procedure.cs:150
- `public static (decimal? Prima, decimal? Dopo) Effetto(BozzaParte b, Guid spazioId, DatiProcedure dati, DateTime oggi)` — Services/Procedure.cs:160
- `public Task<Mancanza?> SalvaAsync(Guid spazioId, Guid autore, BozzaMeno b, DateTime oggi)` — Services/ScrittoreProcedure.cs:33 (per `BozzaParte`: :62)
- `public Task<bool> AnnullaAsync(Guid spazioId, BozzaMeno b)` — Services/ScrittoreProcedure.cs:110 (per `BozzaParte`: :121)
- `public async Task<EsitoProcedura?> AvantiAsync(DateTime oggi)` — Shared/GuidaProcedura.cs:121
- `public void Apri(ElementReference? invocante, Procedura? quale = null, string? importo = null, Guid? da = null, bool daFuori = false)` — Shared/TiAiuto.cs:34
- `public event Action? ChiediIntervista;` — Shared/TiAiuto.cs:29
- `[Parameter] public EventCallback<string> Fuoco { get; set; }` — Shared/PassoProcedura.razor:192
- `public event Action<AvvisoSegna.Avviso>? DaMostrare;` — Shared/SegnaSpesa.cs:41 · `public static EsitoSegna DaRileggere(Guid spazioId)` — Shared/SegnaSpesa.cs:243
- `public void Annuncia(EsitoSegna esito, Action? rendiFuoco = null)` — Shared/SegnaSpesa.cs:64 (il secondo argomento è nuovo e facoltativo)
- `public async Task ApriAsync()` — Shared/GuidaProcedura.cs:112 (prima `LeggiAsync`)
- `internal static bool AppenaCambiato(long alle)` — Shared/CorniceGuidata.razor:206 · `internal static async Task<bool> FuocoAltroveAsync(IJSRuntime js, string dentro)` — Shared/PannelloSpesa.razor:702

ADJUDICA (la cifra dopo il trattino dice il gruppo: 1 = L, 2 = D1 e D2, 3 = U, 4 = I, 5 = C):
- bug-hunter BH1-1: fondato → corretto — con una risposta persa «Annulla» rispondeva sì senza togliere, e poi nasceva un doppione — verificato: risolto — Services/ScrittoreProcedure.cs:43
- bug-hunter BH2-1: fondato → corretto — un salvadanaio scelto e sparito non fermava la scrittura — verificato: risolto — Services/Procedure.cs:103
- bug-hunter BH3-1: fondato → corretto — mancavano le spese previste — verificato: risolto — Services/ArchivioProcedure.cs:14
- bug-hunter BH4-1: fondato → corretto — un trasferimento già scritto era contato due volte — verificato: risolto — Services/Procedure.cs:207
- bug-hunter BH5-1: fondato → corretto — ripresa della ripetizione a cavallo di mese — verificato: risolto — Services/ScrittoreProcedure.cs:96
- conformity CC1-1: fondato → corretto — `Speso` rifaceva `PerMese` — verificato: risolto — Services/Procedure.cs:228
- conformity CC2-1: fondato → corretto — data calcolata a mano — verificato: risolto — Services/ScrittoreProcedure.cs:99
- conformity CC3-1: fondato → corretto — `TogliAsync` sta una volta sola — verificato: risolto — Services/CarteRepository.cs:125
- conformity CC4-1: fondato → corretto — l'elenco dei salvadanai parte da `Elenco` — verificato: risolto — Services/Procedure.cs:139
- backend-expert BE1-1: fondato → corretto — metodo troppo lungo — verificato: risolto — Services/ScrittoreProcedure.cs:84
- backend-expert BE2-1: fondato → corretto — passo ripetuto tre volte — verificato: risolto — Services/ScrittoreProcedure.cs:161
- backend-expert BE3-1: fondato → corretto — ternari annidati — verificato: risolto — Services/Procedure.cs:238
- backend-expert BE4-1: fondato → corretto — precedenza senza parentesi — verificato: risolto — Services/Procedure.cs:129
- bug-hunter BH1-2: fondato → corretto — l'invito diceva «Partiamo insieme?» a chi aveva già salvato un conto — verificato: risolto — InvitoIntervista.razor:15
- bug-hunter BH2-2: fondato → corretto — «delle tue righe» era falso con righe di un'altra persona — verificato: risolto — Intervista.razor:164
- bug-hunter BH3-2: fondato → corretto — in `PannelloSpesa` restava un testo con «database» — verificato: risolto — PannelloSpesa.razor:1168
- conformity CC1-2: fondato → corretto — con BH1-2 — verificato: risolto — InvitoIntervista.razor:16
- conformity CC2-2: fondato → corretto — `HaScritto` ora sta in `Services/Intervista.cs` — verificato: risolto — Services/Intervista.cs:211
- conformity CC3-2: fuori scope — la formula «non hai il permesso di farlo» è fissata dal brief — RecensioniElemento.razor:510
- conformity CC4-2: fondato → corretto — `RicorrenteEdit`, stesso testo — verificato: risolto — RicorrenteEdit.razor:987
- conformity CC5-2: fondato → corretto — con BH2-2 — verificato: risolto — Intervista.razor:162
- conformity CC6-2: fondato → corretto — spazio nel commento — verificato: risolto — InvitoIntervista.razor:89
- conformity CP1-2: fondato → corretto — `IconaDellaVoce` è una sola — verificato: risolto — Uscita.cs:19
- conformity CP2-2: fondato → corretto — `RiprovaCifra` riusa `Riprova` — verificato: risolto — Home.razor:759
- conformity CP3-2: fondato → corretto — l'icona è in `Uscita` — verificato: risolto — Uscita.cs:8
- conformity CP4-2: fondato → corretto — riusa i selettori di `.solo-lettori` — verificato: risolto — app.css:2615
- backend-expert BE1-2: fondato → corretto — `aperturaVista` era ridondante — verificato: risolto — PannelloSpesa.razor:571
- backend-expert BE2-2: fondato → corretto — `RicominciaDaCapo` riparte dal contesto di chi ha aperto — verificato: risolto — PannelloSpesa.razor:633
- backend-expert BE3-2: fondato → corretto — con CP3-2 — verificato: risolto — Uscita.cs:27
- backend-expert BE4-2: fondato → corretto — con CP2-2 — verificato: risolto — Home.razor:639
- backend-expert BE5-2: fondato → corretto — con CP4-2 — verificato: risolto — app.css:2615
- bug-hunter BH1-3: fondato → corretto — le pagine dei limiti e delle categorie non si aggiornavano dopo il foglio — verificato: risolto — Pages/Categorie.razor:186, Pages/SpeseImpostazioni.razor:151
- conformity CC1-3: fondato → corretto — riusava una classe globale con un altro aspetto — verificato: risolto — Shared/PassoProcedura.razor:46
- conformity CC2-3: fondato → corretto — l'Invio passa da `CampoInput.EInvio` — verificato: risolto — Shared/PassoProcedura.razor:52
- conformity CC3-3: fondato → corretto — `TestiSegna.Resta` riusata — verificato: risolto — Shared/GuidaProcedura.cs:177
- conformity CC4-3: fondato → corretto — `.tessera-tocco` una volta sola — verificato: risolto — wwwroot/css/app.css:2826
- conformity CC5-3: fondato → corretto — `.g-esito`, `.g-nomi`, `.scelte-grandi` una volta sola — verificato: risolto — wwwroot/css/app.css:2850
- conformity CC6-3: fondato → corretto — accorciamento dei nomi scritto una volta — verificato: risolto — Shared/AvvisoSegna.razor:81
- conformity CC7-3: fondato → corretto — due frasi scritte due volte — verificato: risolto — Services/Procedure.cs:69
- conformity CC8-3: fondato → corretto — mancava l'icona della pagina approvata — verificato: risolto — Shared/PassoProcedura.razor:41
- backend-expert BE1-3: fondato → corretto — `AvantiAsync` diviso — riletto nel secondo giro, 0 rilievi — `return quale == Procedura.Meno ? ConcludiMeno(dati) : ConcludiParte();`
- backend-expert BE2-3: fondato → corretto — `Fuoco` è un `EventCallback` — verificato: risolto — Shared/Intervista.razor:625
- backend-expert BE3-3: fondato → corretto — righe già dette da un iteratore — riletto nel secondo giro, 0 rilievi — `foreach (var r in Risposte(dati).Take(Guida.Numero - 1))`
- backend-expert BE4-3: fondato → corretto — «Annulla» ha un percorso unico — riletto nel secondo giro, 0 rilievi — `var tolto = a.Annullamento is { } indietro ? await indietro()`
- backend-expert BE5-3: fondato → corretto — tre esiti separati in `FoglioAiuto.Avanti` — riletto nel secondo giro, 0 rilievi — `if (Spazi.Attivo?.Id != spazio)`
- bug-hunter BH1-4: fondato → corretto — «Da fuori» si perdeva passando alla procedura e i soldi partivano dalla carta principale; codice aperto da me — verificato: risolto — Services/Procedure.cs:152
- bug-hunter BH2-4: fondato → corretto — uno stipendio non salvato si perdeva in silenzio — verificato: risolto — Shared/Intervista.razor:415
- bug-hunter BH3-4: fondato → corretto — l'invito poteva dire vuoto uno spazio con dati — verificato: risolto — Shared/InvitoIntervista.razor:121
- conformity CC1-4: fondato → corretto — le tre scelte stanno in una scheda — verificato: risolto — Shared/Intervista.razor:113
- conformity CC2-4: fondato → corretto — «Aggiungi un limite» è un collegamento — verificato: risolto — Shared/BloccoLimiti.razor:13
- conformity CC3-4: fondato → corretto — titolo unico della proposta del saldo — verificato: risolto — Shared/InvitoIntervista.razor:32
- conformity CC4-4: fondato → corretto — l'avviso dice dove sta «Ti aiuto io» — verificato: risolto — Shared/InvitoIntervista.razor:186
- conformity CC5-4: fondato → corretto — «Qualcosa di nuovo» come nella pagina — verificato: risolto — Shared/PannelloTrasferimento.razor:54
- conformity CC6-4: fondato → corretto — «Ti aiuto io» accanto a «Riprendi» — verificato: risolto — Shared/InvitoIntervista.razor:25
- conformity CC7-4: fondato → corretto — con BE2-3 e BE1-4 — verificato: risolto — Shared/Intervista.razor:625
- backend-expert BE1-4: fondato → corretto — guardie superflue in `Indietro` — verificato: risolto — Shared/Intervista.razor:494
- backend-expert BE2-4: fondato → corretto — `Salta` con uscite anticipate — riletto nel secondo giro, 0 rilievi — Shared/Intervista.razor:513
- backend-expert BE3-4: fondato → corretto — il pulsante assente lo decide `TestoAvanti` — riletto nel secondo giro, 0 rilievi — `if (SenzaConto) return null;`
- backend-expert BE4-4: fondato → corretto — evento senza argomento — riletto nel secondo giro, 0 rilievi — `public event Action? ChiediIntervista;`
- bug-hunter BH1-5: fondato → corretto — con un conto solo non si tornava a «Da fuori» — verificato: risolto — Shared/PassoProcedura.razor:153
- conformity CC1-5: fondato → corretto — mancava l'effetto al passaggio del mouse — verificato: risolto — wwwroot/css/app.css:2825
- conformity CC2-5: fondato → corretto — «Da fuori…» scritto una volta — verificato: risolto — Services/Testi.cs:22
- conformity CC3-5: fuori scope — `ItemEdit` ricompone «A, B e C» per conto suo; c'era già — Pages/ItemEdit.razor:505
Trovati rileggendo, senza un revisore: a chi si era fermato al saluto l'invito diceva «Eri a «Ciao!»» (risolto, InvitoIntervista.razor:16); al passo «Quanto ti
serve» la frase d'errore usciva due volte (risolto, Shared/GuidaProcedura.cs:76). Nessun rilievo è stato giudicato infondato.

FUORI SCOPE:
- Avviso di compilazione NU1903, uguale prima e dopo l'unità: `Microsoft.Extensions.Validation` 10.0.10 ha una vulnerabilità nota di gravità alta (uscita del
  gate). È una dipendenza: va aggiornata a parte, col sì dell'utente.
- Una bozza di entrata si riapre come spesa (`nuovoTipo = Spesa` in `AllApertura`, c'era già); l'avviso di bozza ora la rende più visibile.
- In Home le «uscite» mostrano ancora l'iniziale; nella pagina approvata c'è l'icona.
- Il secondo fallimento di «Riprova» dice «Spazio caricato, ma non è stato possibile leggerne i dettagli».
- A tastiera aperta le righe `.cambia-riga` tagliano le frasi lunghe.
- `CarteRepository.LeggiDatiAsync` ingoia l'errore di lettura dei passaggi (c'era già): con quella lettura fallita, togliere una ripetizione
  mensile rifiutata dal server risulta riuscito. Combinazione improbabile.
- Un salvadanaio creato da una procedura salvata a metà e poi nascosto a mano non viene richiesto di nuovo: i soldi ci andrebbero lo stesso.
- `SpeseImpostazioni` svuota l'elenco prima di rileggerlo: per un attimo può comparire «Ancora nessun limite.» (dedotto dal codice).
- `ItemEdit.razor:505` può usare `Testi.Elenca` (CC3-5).
- Su un telefono senza `popover` (iOS 16 o precedenti, a memoria) il foglio «Altro» non si apre: lì «Ti aiuto io» si raggiunge solo da Home e Spese.

GATE: mcp__synapse__test root=G:/Sviluppo/Eton/.claude/worktrees/66-ti-aiuto-io-639828 → test: 0 failed, 1471 passed, 0 skipped (codice delle correzioni)

SCOSTAMENTI:
- **Prova rossa lanciata dopo la scrittura del codice**, per istruzione del capo (2026-12-23): build e test erano fermi. Al via libera ho lanciato i test sui
  tre commit di soli test (d95c5a6, e816c3d, 32aaede) in una copia temporanea, poi tolta: tutti e tre rossi perché i tipi non esistevano ancora.
  I test di d488f0d sono stati aggiornati da d95c5a6 e, nella logica, uno è stato adattato al disegno nuovo (`Assert.Null(b.Limite)` → `Assert.False(b.Finita)`).
- I difetti lievi (917355a) sono compilati con la build verde della punta del ramo; quel commit da solo non è stato compilato.
- **File fuori elenco**, tutti necessari: `Program.cs`, `Layout/MainLayout.razor` (il foglio vive lì), `Services/{ArchivioIntervista,BudgetRepository,CarteRepository,PassaggiRepository}.cs`
  (l'id lo decide chi scrive, così una risposta persa non crea doppioni), `Services/{Intervista,Testi}.cs`, `Shared/{AvvisoSegna,InvitoIntervista,BloccoLimiti,ComeCiArrivo,Disegno,Icona,RiquadroCifra}.razor`,
  `Shared/{SegnaSpesa,TestiSegna,Uscita}.cs`, `wwwroot/css/app.css`, `Pages/Categorie.razor` (non si aggiornava dopo il foglio), e le pagine col testo «database»
  oltre a quelle nominate. `Shared/PannelloTrasferimento.razor.css` è cancellato: restava vuoto.
- I difetti 3 (Home, «Carte» di Fondi) e 6 (Luce, «I tuoi limiti») a codice risultano già a posto: nessuna modifica, da guardare nel browser.
- La guida dice che un salvadanaio si ritrova «in Home, in «Messi da parte»»: quella sezione in Eton non c'è. I testi dicono «Carte», dove sta davvero.
- «Salta» nel foglio aperto da solo non c'è, come nella pagina approvata: c'è solo dentro l'intervista.
- `synapse_status` non chiamato: prima del via libera era vietato, dopo non restavano brief da scrivere che ne dipendessero.
- Le note di memoria sono solo su questo PC, quindi non sono nel commit.
- Il messaggio «via libera ai build» è arrivato dal capo il 2026-12-23, prima dei primi lanci delle 16:28.

### Passi per la prova nel browser

Ogni passo a **390 e 1280 px**. L'aspetto (Luce, Sera, Colori) si cambia almeno ai passi 1, 3, 6 e 12: testi leggibili, niente testo tagliato né
pulsanti fuori dai bordi. Serve uno spazio di prova con un conto principale con saldo, un secondo conto e almeno una spesa del mese.

Il foglio
1. 390: «Altro» → «Ti aiuto io». 1280: «Ti aiuto io» in fondo alla colonna a sinistra. → Si apre un foglio «Ti aiuto io · Una domanda alla volta» con «Il saldo non
   torna, o non segno da un po'», «Voglio spendere meno in qualcosa», «Voglio mettere da parte per qualcosa» (più «Partiamo insieme» o «Riprendiamo da dove eri» se
   l'intervista non è finita, altrimenti «Rivedi le domande dell'inizio»). Provare anche 900 px di larghezza: la voce sta su una riga intera, sopra spazio e profilo.
2. Esc, la X, un tocco fuori e il tasto indietro. → Il foglio si chiude e il fuoco torna su chi l'ha aperto. Poi la prima voce. → Si apre «Il saldo non è giusto?»,
   quella che c'è già; ripetere **stando già sulla pagina delle carte**.

Spendere meno
3. Dal foglio, «Voglio spendere meno in qualcosa». → «In cosa vuoi spendere meno?», 1 di 3. Le categorie che hanno già un limite non ci sono. Un tocco su una tessera
   porta avanti da solo.
4. Al passo 2 «Avanti» senza cifra. → Frase d'errore e fuoco sulla cifra; scrivendo la frase sparisce. Con 100,00 → «Va bene così?»: «… al massimo 100,00 € al mese»,
   quanto ne resta questo mese e «La cifra della Home non cambia: resta …», uguale a quella della Home.
5. «Crea il limite» con un doppio tocco. → Un solo limite, il foglio si chiude, avviso con «Annulla». «Annulla» → il limite sparisce e l'avviso dice «Annullato: quello
   che avevi scritto è ancora lì.»; riaprendo la procedura le risposte ci sono ancora.
6. «Scrivi una categoria nuova». → Il pulsante ha il «più» in riga col testo, il campo compare col fuoco dentro e «Usa» sta accanto, senza andare a capo. Invio e «Usa» portano avanti.
7. Aprirla da «Aggiungi un limite» in Home e in Spese. → Stessa procedura. Crearne uno **stando sulla pagina dei limiti**: l'elenco si aggiorna da sé. **Stando su Categorie**,
   con un nome a metà nel campo, crearne uno con una categoria nuova: la categoria compare e il nome a metà resta.

Mettere da parte
8. «Voglio mettere da parte per qualcosa» → «Vacanze» → 600 → 50 «Una volta». → 4 passi; al riepilogo «Vacanze: da parte ci sono 50,00 € dei 600,00 € che servono» e «La cifra
   della Home passa da … a …». Dopo «Mettili da parte» la Home ha quella cifra, e in «Carte» ci sono il salvadanaio e il suo movimento.
9. Al passo 2 una cifra non valida («abc»). → La frase d'errore compare **una volta sola**, accanto al campo, e il fuoco va lì.
10. Senza cifra al passo 3. → Al riepilogo «La cifra della Home non cambia»; il pulsante è «Crea «…»»; nasce il salvadanaio senza movimenti.
11. «Ogni mese», giorno 5. → Oltre a quello di oggi c'è una ripetizione, che comincia dal mese prossimo. «Annulla» toglie tutto, salvadanaio compreso.
12. «Sposta soldi» → importo 80, «Da» = **«Da fuori (stipendio, contanti…)»** → «Qualcosa di nuovo». → La procedura si apre con 80 già scritto e «Da dove li prendi» su «Da fuori».
    Riepilogo: la cifra della Home non cambia. Salvato: nessun conto scende. Con «Ogni mese» → «Per ripeterlo ogni mese scegli da quale carta prenderli.»
    Con **un conto solo**: scelto il conto al posto di «Da fuori», la domanda resta e si può tornare a «Da fuori».
13. Lo stesso con «Da» = il secondo conto. → È quello a scendere, non il principale.
14. In uno spazio senza conti. → «Prima dimmi quanti soldi hai…», pulsante «Scrivi quanto hai» (porta all'intervista), nessun «Avanti».

Chiudere a metà, doppi tocchi, rete
15. Chiudere al riepilogo senza confermare. → Niente di nuovo in Carte e nei limiti; riaprendo le risposte ci sono (finché non si ricarica la pagina).
16. Doppio tocco veloce su una tessera, e su «Cambia». → Un passo solo: il secondo tocco non deve premere ciò che è appena comparso.
17. Staccare la rete e confermare, poi riattaccarla e riprovare. → Frase d'errore, risposte ancora lì; alla fine **una** sola copia di limite, salvadanaio e movimento.

Intervista e proposte
18. Terzo passo dell'intervista. → Le voci di prima, **stipendio compreso**, ci sono ancora; sotto, in una scheda, «Spendere meno in qualcosa», «Mettere da parte per qualcosa», «Per ora
    basta così». Fatta una procedura si torna lì con «Fatto: … Vuoi altro?». All'ultimo passo «Salta» dice «Non creare il limite» o «Non mettere da parte».
19. Senza rete, scrivere lo stipendio e toccare una delle due procedure. → Non si apre: resta la frase che dice che lo stipendio non è salvato.
20. Saldo controllato da almeno 30 giorni, intervista finita. → In Home «Il saldo di A, B e C è fermo da un po'» con «Controlla il saldo», e **una proposta sola** per volta. La X la
    toglie, l'avviso dice «Va bene. Quando vuoi, trovi tutto in «Ti aiuto io», nel menu.» e non torna ricaricando. Con l'intervista a metà c'è solo «Riprendiamo da dove eri?», con
    «Riprendi» e «Ti aiuto io». Chiudere la proposta del saldo in uno spazio con dati e ricaricare: non deve comparire «Partiamo insieme?».
21. Passo finale e «Quello che ho capito». → Uguali a prima, anche a tastiera aperta.

Tastiera
22. Tab e Maiusc+Tab nel foglio e nei passi. → Il fuoco si vede sempre, non esce dal foglio, e a ogni passo va sul titolo o sul campo che serve.

Difetti lievi
23. 390, Limiti e Categorie: «Impostazioni delle spese» non copre il «?». 1280, «Sposta soldi»: il pulsante in fondo è allineato ai campi.
24. Home: «Carte» di «Fondi» non tocca la riga sotto; in Luce «I tuoi limiti» è come nella guida; «Ultime spese» a 390 mostra il nome della carta.
25. Cambio di spazio senza rete, poi rete e «Riprova». → Tornano anche membri, note e collezioni.
26. 390x430, «Segna una spesa»: la prima fila di categorie si vede senza scorrere, e una bozza riaperta dice di esserlo. «Come ci arrivo»: tondi da 44 px.
27. Intervista: tornando al saluto senza aver scritto niente l'invito non dice «Eri a «Ciao!»»; in uno spazio condiviso la riga di un'altra persona dice di chi è; dopo «Segna la prima
    spesa» il fuoco è su «Quanto»; dopo «Lascia perdere questa voce» non finisce su «+ Altro».
28. Un'eliminazione rifiutata: nessuna frase nomina il «database». Movimenti di una carta: «· tu» non va a capo da solo; «Spese» a 390: «Vedi le carte» non resta da solo.

Rischi da tenere d'occhio, dedotti dal codice: il fuoco quando il foglio si chiude mentre si apre «Il saldo non è giusto?», e dopo «Annulla»; la larghezza di «Qualcosa di nuovo».

DECISIONI DELL'UTENTE QUI: nessuna

DA RATIFICARE:
- Le bozze delle due procedure vivono finché l'app è aperta: un ricaricamento le perde. Raccomandazione: tenerle così (per conservarle servirebbe una
  chiave nuova sul dispositivo e una riga nell'informativa).
- Limiti e salvadanai creati nell'intervista non compaiono in «Quello che ho capito»: li dice la frase «Fatto: …». Raccomandazione: tenere così.
- La terza proposta della pagina approvata (Home senza spese → «Ti aiuto io») non è inclusa: il mandato chiede solo quella del saldo fermo.
  Raccomandazione: lasciarla fuori.
- I testi dicono che il salvadanaio si ritrova in «Carte» e non in «Messi da parte», sezione che non esiste. Raccomandazione: tenere così.
- Soldi «da fuori»: non abbassano nessun conto e non si possono ripetere ogni mese. Raccomandazione: tenere così.

SEGNALAZIONI: nessuna
NOTE: segnata-annuncia-anche-limiti-salvadanai-019320dc, fuoco-chiesto-da-un-figlio-di-cornicegui-d7e3f6ee (prima consegna)
NOTE: nessuna — i tre fatti candidati sono già scritti nei commenti del codice (giro di correzioni)
COMMIT: e9c0cc9 (codice: 7035257) · correzioni: ba17f14, 1d011af, 359bc18, e2bee0a
