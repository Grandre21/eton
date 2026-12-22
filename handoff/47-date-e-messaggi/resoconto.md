UNITÀ: 47 — ESITO: FATTO

TOCCATI:
- Eton.Tests/CampoInputTests.cs → +75/−0 (nuovo)
- Eton.Tests/MarkdownRendererTests.cs → +37/−1
- Eton.Tests/ValoriElementoTests.cs → +46/−0
- Pages/CollectionEdit.razor → +72/−54
- Pages/ItemEdit.razor → +74/−40
- Pages/NoteEdit.razor → +68/−45
- Services/MarkdownRenderer.cs → +14/−9
- Services/ValoriElemento.cs → +36/−7
- Shared/CampoInput.razor → +42/−7
- Shared/PaginaEditor.cs → +39/−0
- Shared/RecensioniElemento.razor → +36/−1
- Shared/SchedaConflitto.razor → +1/−1

REVIEW:
```
review: 47 — date, messaggi, numeri, collegamenti
  bug-hunter      RILIEVI: 0
                  NON VERIFICABILE — per live-testing/ui-critic: (1) in Chrome, cancellando solo il giorno di una data già salvata parte un `change` con "" e `@bind:get/set` non riscrive il campo, quindi mese e anno restano e `badInput` resta vero. (2) Il contenitore `tabindex="-1"` preso con `FocusAsync` può mostrare un anello di fuoco indesiderato e scorre in vista sul telefono. (3) L'ordine in cui Blazor applica `type` e `value` con `type="@TipoData"` va confermato da un browser reale.
  conformity      RILIEVI: 4
                  NON VERIFICABILE — per live-testing/ui-critic: `role="alert"` aggiunto in SchedaConflitto dentro un contenitore che riceve il fuoco potrebbe far leggere due volte lo stesso messaggio a uno screen reader. Resa dello scorrimento sul telefono e comportamento di `@bind:get/set` con `type="@TipoData"` in un browser reale.
  threat-hunter   RILIEVI: 0
  backend-expert  RILIEVI: 5
  test rosso      Un_link_neutralizzato_diventa_testo_semplice: Assert.DoesNotContain() Failure: Sub-string found ↓ (pos 3) String: "<p><a href="#">premi <strong>qui</strong>"···
  test rosso      Un_immagine_neutralizzata_lascia_solo_il_testo_alternativo: Assert.DoesNotContain() Failure: Sub-string found ↓ (pos 3) String: "<p><img src="#" alt="foto" /></p>\n"
  test rosso      Un_autolink_fra_parentesi_angolari_con_schema_pericoloso_viene_neutralizzato: Assert.DoesNotContain() Failure: Sub-string found ↓ (pos 3) String: "<p><a href="#">#</a></p>\n"
  test rosso      Un_immagine_neutralizzata_dentro_un_link_valido_non_rompe_il_link: Assert.DoesNotContain() Failure: Sub-string found ↓ (pos 32) String: ···"https://esempio.it"><img src="#" alt="fot"···
  test rosso      Un_numero_con_le_migliaia_e_la_virgola_si_legge: Assert.Equal() Failure: Values differ Expected: 1500.5 Actual:   null
  test rosso      Un_punto_seguito_da_tre_cifre_e_ambiguo_e_si_ferma: Assert.Null() Failure: Value is not null Expected: null Actual:   1.5
  checker         VERDETTI: fondati 3 · infondati 1 · fuori scope 0 · non verificabili 0
                  ROSSO: confermati 6 · non confermati 0 · non verificabili 0
```
`ui-critic` e `live-testing` non lanciati: il §7 lo fa il capo, da mandato.

CONTRATTI: nessuno nel mandato. Firme condivise nate qui: `protected void PortaAllEsito()` (Shared/PaginaEditor.cs:103); `[Parameter] public EventCallback Invio { get; set; }` e `public static bool EInvio(KeyboardEventArgs e)` (Shared/CampoInput.razor).

ADJUDICA:
- conformity CF1: fondato → corretto — il commento di `Uscita` diceva il falso — Shared/CampoInput.razor:115-117 — verificato: risolto
- conformity CF2: fondato → corretto — il campo `esito` era nascosto da variabili locali omonime, ora è `riquadroEsito` — Shared/PaginaEditor.cs:94 — verificato: risolto
- conformity CF3: fuori scope — fondato: la regex `Migliaia` somiglia a quella privata di Services/Denaro.cs:52, file fuori perimetro e con decimali diversi — vedi FUORI SCOPE
- conformity CF4: infondato — `catch (Exception)` serve: un riferimento mai reso lancia InvalidOperationException — Shared/PaginaEditor.cs:119-122
- backend-expert BE1: fondato → corretto — guardia ripetuta in sei `finally`, ora sta in `PortaAllEsito()` — Shared/PaginaEditor.cs:103-106 — verificato: risolto
- backend-expert BE2: fondato → corretto — come CF2 — Shared/PaginaEditor.cs:94 — verificato: risolto
- backend-expert BE3: fondato → corretto — `!SolaLettura` ridondante — Pages/ItemEdit.razor:269-270 — verificato: risolto
- backend-expert BE4: fondato → corretto — come CF1 — Shared/CampoInput.razor:115-117 — verificato: risolto
- backend-expert BE5: fondato → corretto — copia inutile di `ElementoId` — Shared/RecensioniElemento.razor:543-546 — verificato: risolto

FUORI SCOPE:
- CF3: due regex simili per le migliaia, in Services/ValoriElemento.cs e Services/Denaro.cs:52; il rimando nel commento c'è solo nella prima. Per unirle va toccato Denaro.cs.

GATE: mcp__synapse__test root=G:\Sviluppo\Eton\.unita\47-date-e-messaggi → test: 0 failed, 984 passed, 0 skipped — 7.5s — root: G:/Sviluppo/Eton/.unita/47-date-e-messaggi

SCOSTAMENTI:
- Nessun file fuori perimetro, nessuna domanda al capo, nessun lavoro nuovo ricevuto.
- `Shared/SchedaConflitto.razor` ha ora `role="alert"` anche nelle pagine di spese, ricorrenti e budget che la usano: cambia solo l'annuncio ai lettori di schermo.
- La prova rossa l'ha lanciata questa sessione, non l'implementer (il mandato le riserva la build). Il test sul campo data è di caratterizzazione, scritto dopo la correzione: fissa il meccanismo, non è stato visto rosso.
- H4, esito dell'indagine: non dipendeva dalla prova. Invio non salvava mai, perché la pagina non aveva né un form né un gestore dei tasti. Ora salva quando il pulsante «Salva» è acceso; esclusi i menu a tendina.
- NON VERIFICABILE qui, da provare al §7 sul database locale:
  - H1: con una data salvata, togliere solo il giorno, solo il mese, solo l'anno: il resto resta a schermo e «Salva» si ferma. Lo stesso con altre modifiche insieme. Svuotando tutto il campo la data si toglie. «Salvato.» sparisce alla prima modifica.
  - H2: «Salva recensione» su un elemento eliminato e su uno spazio non più accessibile.
  - H3, H5: a 390 px, in nota, elemento e collezione, con conflitto, eliminata, non più membro, campi da correggere: messaggio in vista, fuoco lì, niente doppia lettura, nessun anello di fuoco indesiderato; giro di Tab e Maiusc+Tab.
  - H4: Invio nei campi dell'elemento, anche subito dopo la prima modifica.
  - H6: clic su un collegamento neutralizzato e su uno «#sezione»: non succede niente.
  - H7: dopo «Salvata.»/«Salvato.» niente «Non c'è niente da salvare»; conferma visibile anche dopo una creazione, nelle tre pagine.
  - H8: «1.500» si ferma con la frase, «1.500,5» e «1.5» si salvano; un valore già salvato si risalva senza toccarlo.

DECISIONI DELL'UTENTE QUI: nessuna

DA RATIFICARE (raccomandazione per tutte: tenere; si annullano con un revert locale):
- Invio salva in tutti i campi a riga singola dell'elemento, non in nota e collezione.
- Il fuoco va all'esito anche quando il salvataggio riesce e dopo «Ricarica».
- La conferma «Salvata.»/«Salvato.» si vede anche dopo una creazione; prima no.
- In una nota, un indirizzo non ammesso fra parentesi angolari si legge come testo invece di diventare «#».

SEGNALAZIONI: nessuna

NOTE: nessuna — il fatto non ovvio (perché il campo data usa il bind) è nei commenti del codice e fissato da Eton.Tests/CampoInputTests.cs

COMMIT: b0c64e8
