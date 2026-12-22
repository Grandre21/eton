UNITÀ: 49 — ESITO: FATTO

Il codice è finito e i test sono verdi; nessuna delle quattro cose è ancora stata vista in un browser: è il §7, che il mandato
affida al capo (elenco in `SCOSTAMENTI`).

- M3: il layout (`Layout/MainLayout.razor:57`) ha un `@key` sul percorso, quindi a ogni cambio di indirizzo la pagina viene distrutta e
  ricreata. La 47 teneva la frase in un campo della pagina vecchia, e la frase spariva con lei. Ora passa alla pagina nuova, legata
  all'indirizzo di arrivo e usata una volta sola.
- M4: premere «Salva» non toglie più il fuoco dal campo, quindi il riquadro dell'errore non sparisce e il pulsante non si sposta prima
  del clic. Vale nelle tre pagine; il messaggio vecchio se ne va col salvataggio.
- M5: quando l'elemento non c'è più, la recensione avvisa la pagina, che toglie «Salvato.», e il fuoco va al messaggio.
- M6: una nota esistente svuotata spegne «Salva» e mostra «Scrivi il titolo o il testo della nota per poterla salvare.»

TOCCATI:
- Eton.Tests/PagineEditorTests.cs → +219/−0 (nuovo)
- Pages/CollectionEdit.razor → +23/−27
- Pages/ItemEdit.razor → +28/−19
- Pages/NoteEdit.razor → +41/−40
- Shared/PaginaEditor.cs → +23/−13
- Shared/RecensioniElemento.razor → +46/−16

REVIEW:

    review: test e correzione (brief 1 e 2, rivisti insieme)
      bug-hunter      RILIEVI: 0
                      NON VERIFICABILE — per live-testing/ui-critic: in un browser vero, con il calendario nativo del campo data aperto, il clic su «Salva» con il mousedown fermato deve chiudere il calendario e salvare al primo clic. Da controllare anche che dopo il salvataggio il fuoco passi all'esito. Chrome, Firefox e Safari iOS possono comportarsi diversamente.
      conformity      RILIEVI: 4
                      NON VERIFICABILE — per live-testing/ui-critic: tabindex="-1" con fuoco programmatico sul riquadro errore di RecensioniElemento (scorrimento, anello di fuoco) e il comportamento di @onmousedown:preventDefault su «Salva» con il campo data. Non ho potuto provarli senza browser.
      threat-hunter   RILIEVI: 0
      backend-expert  RILIEVI: 3
      test rosso      La_conferma_di_una_creazione_arriva_alla_pagina_nuova: Assert.NotNull() Failure: Value is null
      test rosso      Una_conferma_non_compare_su_un_altra_pagina: Assert.NotNull() Failure: Value is null
      test rosso      Premere_Salva_non_toglie_il_fuoco_dal_campo(NoteEdit): il pulsante «Salva» deve fermare il mousedown
      test rosso      Premere_Salva_non_toglie_il_fuoco_dal_campo(CollectionEdit): il pulsante «Salva» deve fermare il mousedown
      test rosso      Premere_Salva_non_toglie_il_fuoco_dal_campo(ItemEdit): il pulsante «Salva» deve fermare il mousedown
      test rosso      Una_nota_svuotata_chiede_titolo_o_testo: «Salva» deve essere spento
      test rosso      Un_ridisegno_della_pagina_non_cancella_la_bozza_della_recensione: Assert.Equal() Failure: Values differ
      checker         VERDETTI: fondati 4 · infondati 0 · fuori scope 0 · non verificabili 0
                      ROSSO: confermati 7 · non confermati 0 · non verificabili 0

    review: correzioni dopo la review (brief 3)
      checker         fix: risolti 6 · non risolti 0 · non verificabili 0

`live-testing` e `ui-critic` non lanciati: il §7 è del capo.

CONTRATTI:
- `protected void Esci(string uri, bool replace = false, string? conferma = null)` — Shared/PaginaEditor.cs:56 (parametro nuovo facoltativo: gli altri editor non cambiano)
- `protected string? RitiraConferma()` — Shared/PaginaEditor.cs:105
- `[Parameter] public EventCallback OnElementoSparito { get; set; }` — Shared/RecensioniElemento.razor:161

ADJUDICA:
- conformity CF1: fuori scope — il commento di Shared/ConfermaAzione.razor:14-16 cita una frase tolta da NoteEdit e dà per vero che la pagina venga riusata; file fuori perimetro — `stessa istanza a ogni cambio di rotta") riusano la STESSA istanza di questo componente passando`
- conformity CF2: fondato → corretto — stessa premessa falsa nei commenti di NoteEdit e CollectionEdit — `// un'altra — Blazor riusa questa istanza e 'nota' contiene ancora quella precedente —`
  verificato: risolto — Pages/NoteEdit.razor:328-329, Pages/CollectionEdit.razor:427-428
- conformity CF3: fondato → corretto — il parametro evento segue ora la forma On* di Shared/ — `[Parameter] public EventCallback OnElementoSparito { get; set; }`
  verificato: risolto — Shared/RecensioniElemento.razor:161
- conformity CF4: fondato → corretto — commento d'intestazione dei test diventato falso — `// Le pagine si guidano per reflection perché lo stato e i servizi iniettati sono privati e non c'è bUnit.`
  verificato: risolto — Eton.Tests/PagineEditorTests.cs:16
- backend-expert BE1: fondato → corretto — la guardia sull'elemento già caricato era superflua: si carica una volta sola — `protected override Task OnInitializedAsync() => Carica();`
  verificato: risolto — Shared/RecensioniElemento.razor:220
- backend-expert BE2: fondato → corretto — nei test una sottoclasse di prova al posto degli aiuti per reflection — `private sealed class PaginaProva : PaginaEditor`
  verificato: risolto — Eton.Tests/PagineEditorTests.cs:34
- backend-expert BE3: fondato → corretto nel solo commento — le guardie `generazione` di NoteEdit e CollectionEdit oggi non si attivano; toglierle è una decisione di progetto, in `FUORI SCOPE` — `// 'generazione' sono una difesa nel caso un caricamento riparta sulla stessa istanza, cosa che`
  verificato: risolto — Pages/NoteEdit.razor:269-271, Pages/CollectionEdit.razor:397-399

FUORI SCOPE:
- Commenti che dicono ancora che la pagina viene riusata al cambio di indirizzo: Shared/ConfermaAzione.razor:14-16, e circa alle righe
  SpesaEdit 362, RicorrenteEdit 612, BudgetEdit 275, SpaceDetail 182. Solo commenti, nessun effetto per chi usa l'app.
- Le guardie `generazione` di NoteEdit e CollectionEdit si potrebbero togliere (BE3, decisione di progetto). Raccomandazione: tenerle,
  costano poco.
- Lo stesso spostamento del pulsante corretto in M4 resta possibile, dedotto dal codice e non provato, su «Salva recensione»,
  «Sovrascrivi» e «Chiudi» premuti uscendo da un campo data.
- In un elemento, con una data nuova scritta a metà e nient'altro di cambiato, «Salva» è spento finché non si esce dal campo (dedotto dal
  codice): il primo clic cade su un pulsante spento.

GATE: `mcp__synapse__test root=G:\Sviluppo\Eton\.unita\49-conferme-salvataggio` → test: 0 failed, 1018 passed, 0 skipped — 14.1s

SCOSTAMENTI:
- NON VERIFICABILE qui, da provare nel browser sul database locale:
  1. M3: creare una nota, un elemento e una collezione. Si legge «Salvata.»/«Salvato.», il fuoco è sull'esito, «Non c'è niente da
     salvare» non compare.
  2. M4, elemento: data lasciata a metà → «Salva» → errore → svuotare la data → un solo clic su «Salva» salva e il messaggio vecchio
     sparisce. Se la data era vuota anche prima e non c'è altro di cambiato, «Salva» si spegne senza salvare. Un clic solo anche su
     nota e collezione con un errore a schermo.
  3. M4, col calendario del campo data aperto: il clic su «Salva» lo chiude e salva al primo colpo.
  4. M5: con «Salvato.» a schermo, eliminare l'elemento da un'altra scheda e salvare la recensione. «Salvato.» sparisce, il fuoco va al
     messaggio, nessun anello di fuoco fuori posto.
  5. M5: la bozza della recensione resta mentre si scrive nei campi dell'elemento; «Riprova» delle recensioni ricarica ancora.
  6. M6: nota esistente svuotata: frase e «Salva» spento; anche con un conflitto e con la nota persa.
  7. Tastiera: giro di Tab e Maiusc+Tab nelle tre pagine.
- I due test sulla conferma sono stati riscritti nella forma (BE2) dopo essere stati visti rossi: nomi e asserzioni sul comportamento
  invariati, confermato dal checker.
- `Un_ridisegno_della_pagina_non_cancella_la_bozza_della_recensione`, dopo BE1, protegge solo dal ritorno del caricamento a ogni
  ridisegno; che la bozza resti davvero lo dice la prova 5.
- `mcp__synapse__diagnostics` non utilizzabile in questo worktree (riferimenti del framework non risolti): ha fatto fede la build
  dentro `mcp__synapse__test`.
- Nessuna domanda al capo. Nessun file fuori perimetro toccato. Nessuna scrittura su database.

DECISIONI DELL'UTENTE QUI: nessuna

DA RATIFICARE:
- Il fuoco va al messaggio per ogni errore di «Salva recensione», non solo quando l'elemento non c'è più. Raccomandazione: tenere.
- Con la nota svuotata si spengono anche «Sovrascrivi» e «Salva come nota nuova». Raccomandazione: tenere.

SEGNALAZIONI: nessuna

NOTE: commenti-con-premessa-falsa-blazor-riusa-980dde67 (nota solo di questo PC, non nel commit)

COMMIT: e915b1e
