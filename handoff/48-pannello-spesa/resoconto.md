UNITÀ: 48 — ESITO: FATTO

TOCCATI:
- Eton.Tests/PianiARateTests.cs → +11/−0
- Eton.Tests/SegnaSpesaTests.cs → +56/−1
- Eton.Tests/SegnaVeloceTests.cs → +28/−0
- Pages/RicorrenteEdit.razor → +9/−5
- Pages/SpesaEdit.razor → +6/−1
- Services/CalcoliRicorrenti.cs → +10/−0
- Services/SegnaVeloce.cs → +5/−0
- Shared/PaginaRegistro.cs → +8/−0
- Shared/PannelloSpesa.razor → +84/−14
- Shared/SegnaSpesa.cs → +41/−4

REVIEW:

    review: 1 e 2 — test nuovi, poi le correzioni (i revisori hanno avuto i due diff insieme)
      bug-hunter      RILIEVI: 2
                      NON VERIFICABILE — per live-testing: se in Chrome un pulsante disabilitato mentre ha il fuoco lo perde (focus fixup) o resta `activeElement`, e quindi come si comporta `:has(:focus)` in `SuFuocoDaRendere` subito dopo il ripristino; l'ordine reale fra il ripiego del pannello e `FocusOnNavigate` dopo un cambio pagina.
      conformity      RILIEVI: 2
      threat-hunter   RILIEVI: 0
      backend-expert  RILIEVI: 2
      test rosso      Una_data_futura_ricordata_torna_a_oggi: Eton.Tests/SegnaVeloceTests.cs:88:43  error CS0117: 'SegnaVeloce' does not contain a definition for 'DataAllApertura' [Eton.Tests]
      test rosso      Una_data_passata_ricordata_resta: Eton.Tests/SegnaVeloceTests.cs:97:45  error CS0117: 'SegnaVeloce' does not contain a definition for 'DataAllApertura' [Eton.Tests]
      test rosso      Una_data_futura_resta_finche_la_voce_e_una_bozza: Eton.Tests/SegnaVeloceTests.cs:105:45  error CS0117: 'SegnaVeloce' does not contain a definition for 'DataAllApertura' [Eton.Tests]
      test rosso      Una_data_vuota_resta_vuota: Eton.Tests/SegnaVeloceTests.cs:110:36  error CS0117: 'SegnaVeloce' does not contain a definition for 'DataAllApertura' [Eton.Tests]
      test rosso      TestoRate_dice_l_ultima_quando_e_diversa: Eton.Tests/PianiARateTests.cs:162:82  error CS0117: 'CalcoliRicorrenti' does not contain a definition for 'TestoRate' [Eton.Tests]
      test rosso      TestoRate_con_rate_uguali_non_nomina_l_ultima: Eton.Tests/PianiARateTests.cs:168:64  error CS0117: 'CalcoliRicorrenti' does not contain a definition for 'TestoRate' [Eton.Tests]
      test rosso      Dopo_un_annuncio_la_pagina_pronta_rende_il_fuoco_una_volta_sola: Eton.Tests/SegnaSpesaTests.cs:120:15  error CS1061: 'SegnaSpesa' does not contain a definition for 'FuocoDaRendere' and no accessible extension method 'FuocoDaRendere' accepting a first argument of type 'SegnaSpesa' could be found (are you missing a using directive or an assembly reference?) [Eton.Tests]
      test rosso      Riaprire_o_cambiare_pagina_scorda_il_fuoco: Eton.Tests/SegnaSpesaTests.cs:138:15  error CS1061: 'SegnaSpesa' does not contain a definition for 'FuocoDaRendere' and no accessible extension method 'FuocoDaRendere' accepting a first argument of type 'SegnaSpesa' could be found (are you missing a using directive or an assembly reference?) [Eton.Tests]
      test rosso      Passando_a_rate_il_fondo_lasciato_si_dice_con_la_carta_scelta: Eton.Tests/SegnaSpesaTests.cs:311:23  error CS0117: 'PagataCon' does not contain a definition for 'FondoLasciato' [Eton.Tests]
      test rosso      Un_entrata_dice_che_il_saldo_non_cambia: Eton.Tests/SegnaSpesaTests.cs:321:101  error CS0117: 'PagataCon' does not contain a definition for 'SpiegaEntrata' [Eton.Tests]
      checker         VERDETTI: fondati 3 · infondati 1 · fuori scope 0 · non verificabili 0
                      ROSSO: confermati 8 · non confermati 0 · non verificabili 0
      doc-checker     chiamato su CF1: «confermato (JS) / parziale (C#)»

    review: 3 — correzione dei rilievi (2 files changed, 19 insertions(+), 12 deletions(-))
      checker         VERDETTI: risolti 5 · non risolti 0 · non verificabili 0
      ui-critic       non lanciato — §7 al capo, come da mandato — 10 files changed, 258 insertions(+), 25 deletions(-)

Il `ROSSO: 8` conta le otto righe che il checker ha ricevuto; le altre due della data (105 e 110) le ha confermate nelle sue note, con lo stesso errore.
La correzione del brief 3 l'ha vista solo il `checker`, non di nuovo `bug-hunter` e `threat-hunter`.

CONTRATTI: il mandato non ne chiede. Firme nuove che altre unità possono incontrare:
- `[CascadingParameter] protected SegnaSpesa? PonteSpesa { get; set; }` — Shared/PaginaRegistro.cs:31 (la ereditano Budget, Ricorrenti, Spese, SpeseTabella)
- `public event Action? FuocoDaRendere;` — Shared/SegnaSpesa.cs:48
- `public void PaginaPronta()` — Shared/SegnaSpesa.cs:79
- `public static string TestoRate(decimal totale, int rate)` — Services/CalcoliRicorrenti.cs:210
- `public static DateTime? DataAllApertura(DateTime? ricordata, DateTime oggi, bool bozza)` — Services/SegnaVeloce.cs:30

ADJUDICA:
- bug-hunter BH1: fondato → corretto — con la domanda degli spiccioli aperta, un cambio pagina rialzava la richiesta di fuoco e poteva toglierlo alla pagina nuova — `if (await JS.InvokeAsync<bool>("document.body.matches", ":has(:focus:not([aria-labelledby='pannello-spesa-titolo'] *))")) return;` — verificato: risolto — Shared/PannelloSpesa.razor:514
- bug-hunter BH2: fondato → corretto — il ripiego su «Segna spesa» non guardava dove fosse già il fuoco — stesso controllo, prima dell'invocante e del ripiego — verificato: risolto — Shared/PannelloSpesa.razor:514
- conformity CF1: infondato — l'elemento non diventa `{}`: per IJSObjectReference il runtime installato crea il riferimento — `case m.JSObjectReference:return b(e)` (blazor.webassembly.js 10.0.10). Riaperto da me sul codice del pannello e sulla citazione del doc-checker: tiene
- conformity CF2: fondato → corretto — due catch vuoti invece di uno — `catch (Exception ex) when (ex is JSException or InvalidOperationException)` — verificato: risolto — Shared/PannelloSpesa.razor:528
- backend-expert BE1: fondato → corretto — il commento di `TogliAvviso` citava un avviso che in quella pagina non c'è; il meccanismo resta, perché legandolo a `Cambiata` «Salvata.» ricomparirebbe — verificato: risolto — Pages/SpesaEdit.razor:338
- backend-expert BE2: fuori scope — `PonteSpesa` e `Pannello` sono la stessa cosa in quattro pagine; per unirle va tolta una riga da Budget.razor, che è della 46 — `[CascadingParameter] protected SegnaSpesa? PonteSpesa { get; set; }`

FUORI SCOPE:
- BE2: a 46 unita, spostare `Pannello` in PaginaRegistro e toglierlo da Budget, Ricorrenti, Spese e SpeseTabella. Nessun effetto per chi usa l'app.
- Passando a «Ricorrente» il campo «Pagata con» sparisce senza una spiegazione, come succedeva per «A rate». Non era fra i punti del mandato.

GATE: mcp__synapse__test root=G:\Sviluppo\Eton\.unita\48-pannello-spesa → test: 0 failed, 969 passed, 0 skipped — 13.9s (prima dell'unità erano 958; lanciato sul codice poi committato)

SCOSTAMENTI:
- L1 ha un'eccezione: se la persona ha scritto importo o descrizione, ha scelto una data futura e chiude senza salvare, alla riapertura ritrova anche la data. Vedi DA RATIFICARE.
- Nessun file fuori perimetro. Nessuna domanda al capo.
- Il fuoco (G2, G3) e la scomparsa di «Salvata.» (L3) non hanno una prova di comportamento: i test coprono solo la logica del ponte, il resto è letto nel codice. Li conferma il §7.
- Del riferimento al pulsante restituito da `document.querySelector` è verificato il lato JavaScript di Blazor 10.0.10, non quello C#: lo copre il punto 4 qui sotto.
- NON VERIFICABILE qui, da provare nel browser (§7 del capo, database locale):
  1. G2: da «Carte e budget», spesa con una carta che ha «Spiccioli verso»; chiudere la domanda con Esc, con «No» e con «Sì». Ogni volta il fuoco torna al pulsante che ha aperto il pannello.
  2. G3: da «Carte e budget», spesa senza spiccioli salvata con Invio. Il fuoco torna al pulsante di partenza quando la pagina ha finito di rileggere.
  3. Pulsante disabilitato mentre ha il fuoco: dopo la rilettura il fuoco non resta perso.
  4. Pannello aperto dall'invito di «Primi passi», che dopo il salvataggio sparisce: il fuoco va a «Segna spesa».
  5. Tasto Indietro col pannello aperto, anche con la domanda degli spiccioli: il fuoco sta sul titolo della pagina nuova e non salta su «Segna spesa».
  6. L1: segnare una spesa con data futura e riaprire: la data è oggi. Con una data passata: resta.
  7. L2: fondo scelto, poi «A rate»: compare la frase con il fondo lasciato e la carta scelta (o «Contanti o altro»).
  8. L4: 100 € in 3 rate: «3 rate da 33,33 €, l'ultima da 33,34 €» nel pannello, nell'avviso e nella pagina della ricorrente.
  9. F5: da una carta, «Entrata»: compare la riga sul saldo. Tornando a «Spesa» la carta è di nuovo scelta.
  10. L3: in spesa e ricorrente, dopo «Salvata.» toccare importo, data, categoria, «Pagata con» e «Fa da fondo»: l'avviso sparisce ogni volta.
  11. Giro di Tab e Maiusc+Tab nel pannello e nelle due pagine di modifica.

DECISIONI DELL'UTENTE QUI: nessuna

DA RATIFICARE:
- Una data futura resta alla riapertura se la spesa è cominciata e non salvata. Raccomandato: tenerla, perché cambiarla di nascosto è lo stesso difetto al contrario. Per annullare: `bozza: false` in `AllApertura` di Shared/PannelloSpesa.razor.
- Passando a «Entrata» e tornando a «Spesa» resta anche la carta scelta a mano, non solo quella da cui si è partiti. Raccomandato: tenerla. Per annullare: rimettere `sceltaPagataCon = null` in `ScegliTipo`.

SEGNALAZIONI: nessuna

NOTE: nessuna — la causa dei difetti di fuoco (pulsanti disabilitati durante la rilettura, quindi il fuoco si rende a rilettura finita) è già spiegata nei commenti di PaginaRegistro.OnAfterRenderAsync e PannelloSpesa.RendiFuocoAsync

COMMIT: c2e50e9239e6eb50bb08dbe4d67b172146e88170
