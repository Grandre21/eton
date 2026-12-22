UNITÀ: 40 — ESITO: FATTO

TOCCATI:
- Eton.Tests/CalcoliRegistroTests.cs → +19/−0
- Eton.Tests/CartaRicorrentiTests.cs → +11/−0
- Eton.Tests/PrimiPassiTests.cs → +5/−1
- Eton.Tests/SegnaSpesaTests.cs → +19/−0
- Pages/RicorrenteEdit.razor → +2/−1
- Pages/Spese.razor → +29/−21
- Services/CalcoliRicorrenti.cs → +3/−0
- Services/PrimiPassi.cs → +3/−3
- Shared/ConfermaAzione.razor → +34/−3
- Shared/NuovaChiaveAgente.razor → +21/−6
- Shared/PannelloPrimiPassi.razor → +10/−10
- Shared/PannelloSpesa.razor → +33/−17
- Shared/SegnaSpesa.cs → +2/−0
- Shared/SezioneAgenti.razor → +23/−4
- wwwroot/css/app.css → +11/−2

REVIEW:
review: 1 — giro di soli test, e 2A/2B/2C — le correzioni (una review sola, vedi SCOSTAMENTI)
  bug-hunter      RILIEVI: 1
                  NON VERIFICABILE — per live-testing/ui-critic: (1) larghezza reale di `/expenses/table` con 7-8 colonne a 640-1000px di viewport: se supera il contenuto, il rilievo sopra è confermato; (2) ombre e anelli di fuoco di elementi a filo del bordo destro o sinistro di `.area-contenuto`, che `clip` taglia; (3) l'altezza reale della barra in basso contro il valore di `scroll-padding-bottom` (`--s8 + --s4`) su un telefono con safe-area.
  conformity      RILIEVI: 3
  threat-hunter   RILIEVI: 0
  backend-expert  RILIEVI: 4
                  NON VERIFICABILE: lo spazio `<text> </text>` fra entrate e uscite può essere tolto da Razor (parafrasi; ora è `@(" ")`)
  test rosso      AvvisoCarta_con_la_carta_eliminata_dice_eliminata_e_non_archiviata: Assert.Equal() Failure: Strings differ ↓ (pos 12) Expected: "«Revolut» è stata eliminata: le spese nas"···
  test rosso      Un_passo_saltato_resta_scritto_nel_riepilogo: Assert.Equal() Failure: Collections differ ↓ (pos 2) Expected: string[] ["Carta", "Ogni mese", "Budget"]
  test rosso      Una_riga_libera_senza_nome_dice_quale_riga: Assert.Equal() Failure: Strings differ ↓ (pos 8) Expected: "Un'altra spesa o entrata: scrivi il nome."
  test rosso      Spiega_di_una_carta_eliminata_non_nomina_il_saldo: Assert.Equal() Failure: Strings differ ↓ (pos 26) Expected: ···"nel mese come sempre. «Revolut» è stata e"···
  test rosso      Etichetta_di_una_carta_eliminata_dice_eliminata_e_non_archiviata: Assert.Equal() Failure: Strings differ ↓ (pos 9) Expected: "Revolut (eliminata)"
  checker         VERDETTI: fondati 3 · infondati 0 · fuori scope 1 · non verificabili 0
                  ROSSO: confermati 5 · non confermati 0 · non verificabili 0
review: 3 — correzioni dei rilievi
  checker         VERDETTI: risolti 4 · non risolti 0 · non verificabili 0 (la sola resa nel browser di BH1 resta NON VERIFICABILE, come dichiarato)

CONTRATTI: il mandato non ne fissa. Firme nuove o cambiate:
- `public void TogliErroreCreazione()` — Shared/NuovaChiaveAgente.razor:140
- `private void Concludi(EsitoSegna esito)` — Shared/PannelloSpesa.razor:470
- `private RenderFragment Totale(string etichetta, decimal entrate, decimal uscite)` — Pages/Spese.razor:704

ADJUDICA:
- bug-hunter BH1: fondato → corretto — il taglio orizzontale permanente nascondeva le colonne a destra della tabella; ora vale solo nei 200 ms dell'ingresso pagina — `to   { opacity: 1; transform: none; overflow-x: clip; }`
  verificato: risolto — app.css:601
- conformity CC1: fondato → corretto — totale duplicato, ora un metodo solo; la riga importo resta, non è un duplicato esatto di quella di `Riga` — `@Totale("Totale: ", totaleInArrivo.Entrate, totaleInArrivo.Uscite)`
  verificato: risolto — Spese.razor:703-725
- conformity CC2: fondato → non corretto — il ripristino dei campi ripete i valori iniziali; un metodo a parte li ripeterebbe lo stesso, perché i campi devono comunque nascere con un valore — `numeroRate = 3;`
- conformity CC3: fuori scope — i nomi interni «Tetto» c'erano già; il mandato chiede solo i testi — `importoTetto = "", cartaTetto = "";`
- backend-expert BE1: fondato → corretto — stesso difetto di CC1 — `private RenderFragment Totale(string etichetta, decimal entrate, decimal uscite)`
  verificato: risolto — Spese.razor:703-725
- backend-expert BE2: fondato → corretto — variabile superflua — `nuovaChiave?.TogliErroreCreazione();`
  verificato: risolto — SezioneAgenti.razor:124
- backend-expert BE3: fondato → corretto — sequenza duplicata — `if (domanda is null) Concludi(esito);`
  verificato: risolto — PannelloSpesa.razor:470
- backend-expert BE4: fuori scope — TIPO: progetto, il blocco che sposta il fuoco è ripetuto in 14 punti di 13 file — `catch (JSException)`
Nessun rilievo infondato, quindi nessun campione da riverificare.

FUORI SCOPE:
- BE4 (all'utente): un metodo comune per spostare il fuoco al posto dei blocchi ripetuti. Raccomandazione: farlo in un'unità a parte, non cambia nulla per chi usa l'app.
- CC2: valori iniziali del pannello spesa scritti due volte.
- CC3: nomi interni «Tetto» nel codice dei Primi passi.
- R1, R2, R3 e la frase della Home: vedi SCOSTAMENTI.

GATE: mcp__synapse__test root=G:\Sviluppo\Eton\.unita\40-difetti-prova → test: 0 failed, 853 passed, 0 skipped — 13.0s (847 di prima più 6 nuovi, lanciato sul codice poi committato)

SCOSTAMENTI:
- **P3, correzione generale**: vale per tutta l'app, come il mandato chiede di dire. Lo spazio riservato in basso sta su `html`
  in `app.css`, e tiene conto anche del tasto «segna»; da 900px, dove la barra è a sinistra, si toglie.
- **C4, origine diversa da quella scritta**: eliminare una carta stacca sempre le ricorrenti (`delete_card` mette
  `card_id = null`), quindi la pagina della ricorrente non può mostrarla. Le frasi viste vengono dalla pagina della
  spesa nata dalla ricorrente (`SpesaEdit.razor:151,165`). Corretti i testi condivisi: ora dicono «(eliminata)» e che il
  saldo non si vede più. I dati bastano a distinguere i due casi. Corretta per coerenza anche la frase delle ricorrenti.
- **P1**: il calcolo esisteva già in un servizio (`CalcoliRegistro.Riepilogo`), quindi il suo test è di caratterizzazione,
  verde da subito. Nessun altro segno fisso trovato nell'app.
- **P6 è un'ipotesi letta nel codice, non riprodotta**: durante l'animazione d'ingresso i pannelli chiusi fuori schermo
  allargano la pagina. L'animazione dura 200 ms, la prova parlava di 1-2 secondi: se lo scorrimento si vede ancora, la
  causa è un'altra.
- **File fuori perimetro**, da accettare prima del merge:
  - `Shared/ConfermaAzione.razor`: è lì che si perde il fuoco di P2. È usato in circa 18 punti, quindi il comportamento
    nuovo vale ovunque ci sia una conferma.
  - `Shared/NuovaChiaveAgente.razor`: contiene il modulo di P4 e il messaggio di P5.
  - `Shared/SegnaSpesa.cs`: contiene i testi di C4.
- **Review unica** per i brief 2A, 2B e 2C, sul diff intero e con tutti e quattro i revisori, invece di una per brief. Il giro
  di soli test non ha avuto una review sua: il `checker` ne ha confermato i cinque rossi.
- §7 al capo. NON VERIFICABILE qui, da provare nel browser:
  - P1: «In arrivo» con entrate e uscite insieme, segni, colore e spazio fra i due importi.
  - P2: dopo «Revoca» il fuoco è su «Annulla»; dopo «Annulla» torna su «Revoca»; dopo «Sì, revoca» va sul titolo «Agenti».
  - P2 altrove: una conferma in un'altra pagina, per esempio l'eliminazione di una nota o di una spesa.
  - P3: Tab e Maiusc+Tab a 390, anche su un telefono con la barra di sistema in basso.
  - P4: invio senza nome, senza permessi, senza spunta. P5: messaggio del limite dopo una revoca.
  - P6: Home a 1280 durante il caricamento.
  - BH1: `/expenses/table` fra 640 e 1000px si deve poter ancora scorrere fino all'ultima colonna.
  - C1: budget > «Segna una spesa» > Esc > «+». C2: la data nella pagina del fondo.
  - C3: a 390, l'avviso compare solo dopo la risposta agli spiccioli (sì, no, Esc).
  - C4: la pagina di una spesa pagata con una carta poi eliminata.
  - Testi dei quattro Primi passi.
- Lavoro nuovo parcheggiato, non eseguito (cartella-unita.md, «Lavoro nuovo»). Arrivato il 2026-12-22 come messaggio
  fra sessioni da COORIDNATORE ETON, a brief già rientrati; avvisato il capo, col consiglio di aprire l'unità nuova dopo
  il merge di questa. Verbatim:
  «Dal capo, unità 40: tre difetti in più nel tuo mandato, tutti nel pannello della carta. Il perimetro si allarga a `Shared/PannelloCarta.razor*`, agli altri `Shared/Pannello*.razor` per il solo R2 e a `Services/CalcoliPassaggi.cs` per le frasi di R3.
  - R1 bassa: «Archivia la carta»/«Riattiva la carta» tocca la riga sopra e la frase sotto (0 px, blocco `.pannello-staccato`): serve un po' di spazio, coi valori già usati negli altri pannelli.
  - R2 media: a pannello aperto, Tab dopo «Salva» o Maiusc+Tab prima di «Chiudi» porta il fuoco dietro il pannello, e da lì Esc non chiude. PannelloSpesa trattiene già il fuoco: riusa lo stesso modo, e se manca anche negli altri pannelli mettilo dove costa una riga; se no elencali in FUORI SCOPE.
  - R3 bassa: a carta attiva le frasi parlano come se fosse già archiviata («Si ferma il passaggio…», «resta collegato a questa carta archiviata»). Devono dire che accade se la archivi, per esempio «Se la archivi, si ferma…» e «Il budget «Svago» resterà collegato…». Aggiorna i test.
  - Da capire leggendo, senza correggere alla cieca: nel contenuto nascosto della Home c'era «Non riesco a leggere questo spazio adesso», mai visto a schermo. Se può comparire a torto è un difetto, se no scrivi perché.
  Se sei già oltre i brief, fanne uno in più. Nel resoconto usa i codici R1, R2, R3.»

DECISIONI DELL'UTENTE QUI: nessuna

DA RATIFICARE:
- Quando si chiede conferma di un'azione che non si annulla, il fuoco va su «Annulla» e non su «Sì»: così un Invio premuto due
  volte non conferma da solo. Raccomandazione: tenerlo. Si annulla puntando il fuoco sul «Sì» in `ConfermaAzione.razor`.
- Il «+» generico, dopo un pannello aperto da budget, carta o fondo e chiuso senza salvare, cancella anche importo e
  descrizione già scritti («come a pagina ricaricata»). Raccomandazione: tenerlo. Si annulla togliendo due righe in
  `PannelloSpesa.AllApertura`.

SEGNALAZIONI: nessuna

NOTE: confermaazione-dopo-il-primo-clic-il-fuo-347191a8, overflow-x-clip-va-sui-fotogrammi-di-pag-c1284fdf
(valgono solo su questo PC: non hanno file nel commit)

COMMIT: c921a55ea52a3ed8d2016f09ee7a0d0fc15fd669 (branch 40-difetti-prova)
