UNITÀ: 42 — ESITO: FATTO

I difetti S1-S9 sono chiusi nel codice; la prova nel browser (§7) resta al capo, coi punti elencati in `SCOSTAMENTI`.

TOCCATI:
- Eton.Tests/ChiaveAgenteTests.cs → +11/−0
- Eton.Tests/SegnaSpesaTests.cs → +3/−3
- Models/ChiaveAgente.cs → +3/−0
- Pages/Ricorrenti.razor → +1/−1
- Pages/SpesaEdit.razor → +1/−1
- Pages/Spese.razor → +4/−1
- Shared/ConfermaAzione.razor → +9/−6
- Shared/ConfermaAzione.razor.css → +7/−0
- Shared/DettaglioSpesa.razor → +14/−11
- Shared/NuovaChiaveAgente.razor → +23/−10
- Shared/NuovaChiaveAgente.razor.css → +10/−0
- Shared/PannelloPrimiPassi.razor → +2/−2
- Shared/RiepilogoPeriodo.razor → +3/−3
- Shared/SchedaCarta.razor → +1/−1
- Shared/SegnaSpesa.cs → +2/−2
- Shared/SezioneAgenti.razor → +4/−3
- wwwroot/css/app.css → +6/−6

REVIEW:

    review: 1 — S1-S9 (test, 2A spese e testi, 2B agenti e conferma)
      bug-hunter      RILIEVI: 1
                      NON VERIFICABILE — per live-testing/ui-critic: negli altri call-site di ConfermaAzione fuori da `.azioni` (Categorie riga 120, SpeseTabella 212, PannelloCarta 126, RecensioniElemento 79, SchedaCarta 101) il `<span class="conferma-coppia">` è `display:flex`. Se il genitore non è un contenitore flex, la coppia «Sì»/«Annulla» va su una riga propria a tutta larghezza invece di restare in linea. Va guardato a 390px e a desktop.
      conformity      RILIEVI: 2
                      NON VERIFICABILE — per live-testing/ui-critic: l'anello `:focus` su fieldset, checkbox e «Crea la chiave» dopo un clic del mouse, e la coppia «Sì»/«Annulla» in `.conferma-coppia` con `margin-left: auto` quando va a capo (resa e misure).
      threat-hunter   RILIEVI: 0
      backend-expert  RILIEVI: 4
                      NON VERIFICABILE — per live-testing/ui-critic: come va a capo `.conferma-coppia` negli schermi stretti (anche accanto a «Salva» e «Chiudi»), e se l'anello `:focus` si vede su fieldset, casella e pulsante dopo un clic del mouse.
      test rosso      EsitoSegna_spiccioli_dice_la_spesa_e_gli_spiccioli: Assert.Equal() Failure: Strings differ ↓ (pos 1) Expected: "Segnata"
      test rosso      Il_limite_di_chiavi_attive_e_quello_della_migration: Eton.Tests/ChiaveAgenteTests.cs:94:72  error CS0117: 'ChiaveAgente' does not contain a definition for 'MassimoAttive'
      checker         VERDETTI: fondati 3 · infondati 0 · fuori scope 0 · non verificabili 0
                      ROSSO: confermati 2 · non confermati 0 · non verificabili 0

    review: 2 — correzioni dei rilievi (6 files changed, 13 insertions(+), 19 deletions(-))
      checker         VERDETTI: risolti 6 · non risolti 0 · non verificabili 0

CONTRATTI: il mandato non ne fissava. Firme cambiate o nuove:
- `public const int MassimoAttive = 5;` — Models/ChiaveAgente.cs:13
- `public static EsitoSegna Spiccioli(EsitoSegna spesa, decimal importo, string sezione)` (firma invariata, testo diverso) — Shared/SegnaSpesa.cs:157
- `[Parameter] public VoceCarta? PagataConVoce { get; set; }` (al posto di `NomeFondo` e `NomeCarta`) — Shared/DettaglioSpesa.razor:80
- `[Parameter] public bool AlLimite { get; set; }` — Shared/NuovaChiaveAgente.razor:112

ADJUDICA:
- bug-hunter BH1: fondato → corretto — la coppia armata perdeva gli 8px sopra «I trasferimenti già fatti restano.» — `.pannello-staccato > .btn, .pannello-staccato > .conferma-coppia { margin-bottom: var(--s2); }`
  verificato: risolto — wwwroot/css/app.css:2973
- conformity CC1: fondato → corretto — chiavi attive calcolate due volte nello stesso render — `var attive = chiavi?.Where(c => c.Attiva(adesso)).ToList() ?? [];`
  verificato: risolto — Shared/SezioneAgenti.razor:11-12, 18
- conformity CC2: fondato → non corretto (bassa, sotto soglia) — in comune con SpesaEdit ci sono solo le due ricerche, la logica è diversa, e un helper comune sarebbe un'astrazione nuova — `var fondoSd = fondi.FirstOrDefault(x => x.Id == sd?.FundId);`
- backend-expert BE1: fondato → corretto — `VoceDi` aveva un solo uso ed è ora inline — `var cartaSd = carte.FirstOrDefault(x => x.Id == sd?.CardId);`
  verificato: risolto — Pages/Spese.razor:274-277
- backend-expert BE2: fondato → corretto — stesso rilievo di CC1 — `AlLimite="@(attive.Count >= ChiaveAgente.MassimoAttive)"`
  verificato: risolto — Shared/SezioneAgenti.razor:11-12, 18
- backend-expert BE3: fondato → corretto — `spostaFuoco = true` ripetuto nei tre esiti, ora una volta nel `finally` — `spostaFuoco = true;`
  verificato: risolto — Shared/NuovaChiaveAgente.razor:220-225
- backend-expert BE4: fondato → corretto — il segno del saldo lo mette `Cifra`, come nelle righe vicine — `@(Saldo > 0 ? "+" : null)<Cifra Valore="Saldo" />`
  verificato: risolto — Shared/RiepilogoPeriodo.razor:6
- Nessun rilievo infondato, quindi nessun campione da riverificare. Il sesto «risolto» del checker è il dubbio di bug-hunter sulla coppia fuori da un contenitore flex: ora è `display: inline-flex` (Shared/ConfermaAzione.razor.css:27); la resa resta da guardare.

FUORI SCOPE:
- conformity CC2 (qui sopra): la ricerca di carta e fondo di una spesa è scritta sia in Pages/Spese.razor sia in Pages/SpesaEdit.razor. Nessun effetto visibile.

GATE: mcp__synapse__test root=G:\Sviluppo\Eton\.unita\42-ultimi-ritocchi → test: 0 failed, 854 passed, 0 skipped (erano 853: un test nuovo; un altro è stato riscritto e rinominato)

SCOSTAMENTI:
- Quattro file fuori perimetro, tutti con una o poche righe: `Models/ChiaveAgente.cs` (il numero massimo di chiavi, S2); `Shared/RiepilogoPeriodo.razor`, `Shared/SchedaCarta.razor`, `Pages/Ricorrenti.razor` (S5 chiede «ovunque si scriva un totale», e i totali stanno lì).
- S1, nessun test rosso: il testo condiviso era già giusto e coperto (`Spiega_di_una_carta_eliminata_non_nomina_il_saldo`); il difetto era la frase scritta a mano nel markup. Cercata altrove: resta solo la spiegazione generale di Pages/Ricorrenti.razor:21, che è corretta.
- I due test rossi li ha lanciati questa sessione e non l'`implementer`, perché il mandato riserva la build alla sessione. Il checker li ha confermati, con un'avvertenza: il primo fallisce sul titolo, quindi la riga del test sul testo completo dell'avviso non è mai stata vista fallire sul codice di prima. Il suo testo atteso è poi cambiato negli spazi davanti a «€» (spazio che non va a capo, come nel resto degli avvisi).
- Una review sola per i brief dei test, 2A e 2B: diff unico. Sul giro di correzioni è ripassato solo il `checker`.
- §7 al capo. NON VERIFICABILE qui, da provare nel browser sul database locale:
  - S1: dettaglio dal Registro di una spesa pagata con carta eliminata, con carta archiviata, con carta attiva, con un fondo.
  - S2: con 5 chiavi attive c'è l'avviso al posto di «Nuova chiave»; revocandone una il pulsante torna; creata la quinta e chiuso il riquadro, il fuoco va sull'avviso.
  - S3: dopo un errore di creazione (rete spenta, oppure limite raggiunto da un'altra scheda) il fuoco è su «Crea la chiave».
  - S4: invio col clic del mouse e dati mancanti: l'anello si vede su permessi, spunta e «Crea la chiave».
  - S5: Registro col filtro testo senza uscite, e senza entrate; scheda di una carta condivisa; totali di Ricorrenti.
  - S6: la frase sul tipo, in modifica di una spesa e di un'entrata.
  - S7: conferma a 390 e 360 in modifica spesa, nota, Agenti, Profilo; fuori da `.azioni` anche Categorie, tabella delle spese, carta, recensioni; nel pannello di un passaggio, lo stacco sopra «I trasferimenti già fatti restano.».
  - S8: l'avviso degli spiccioli a 390: è più lungo di prima, controllare che ci stia e che si faccia in tempo a leggerlo.
  - S9: passo 2 dei Primi passi, la frase e l'elenco con «Entra» / «Esce».
  - Tastiera (Tab e Maiusc+Tab) sulle schermate toccate.
- Nessuna domanda al capo, nessun lavoro nuovo arrivato.

DECISIONI DELL'UTENTE QUI: nessuna

DA RATIFICARE:
- Con 5 chiavi attive «Nuova chiave» sparisce e al suo posto c'è la frase che dice di revocarne una, invece di un pulsante spento. Raccomandazione: tenerla così. Si annulla ripristinando il pulsante in Shared/NuovaChiaveAgente.razor:16-25.
- L'avviso dopo gli spiccioli si intitola «Segnata», non più «Spiccioli», e dice per esempio «Pane · 3,10 € e 0,90 € di spiccioli in Investimenti». Raccomandazione: tenerlo così. Si annulla in Shared/SegnaSpesa.cs:158.

SEGNALAZIONI: nessuna

NOTE: anello-di-fuoco-app-css-lo-toglie-a-ogni-32bd45f4 (solo su questo PC, non entra nel commit)

COMMIT: c2e772236909b838ae2db615b7c422424268e42c
