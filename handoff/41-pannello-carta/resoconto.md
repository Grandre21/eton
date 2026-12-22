UNITÀ: 41 — ESITO: FATTO
TOCCATI:
- Eton.Tests/CalcoliPassaggiTests.cs → +5/−5
- Services/CalcoliPassaggi.cs → +2/−2
- wwwroot/css/app.css → +4/−1
- wwwroot/index.html → +2/−0 (fuori perimetro: vedi SCOSTAMENTI)
- wwwroot/js/pannelli.js → +45/−0 (nuovo)

REVIEW:
review: 41 — fuoco, frasi, spazio (brief 1 di soli test + brief 2, un diff solo)
  bug-hunter      RILIEVI: 0
                  NON VERIFICABILE — per live-testing/ui-critic: la resa di `.pannello-staccato` (`padding-top` e `> .btn { margin-bottom }`) in PannelloCarta e in PannelloPassaggio, dove `ConfermaAzione` senza Titolo mette i pulsanti direttamente sotto il contenitore, anche in stato armato con «Sì» e «Annulla».
                  NON VERIFICABILE — per live-testing: il Tab fra i segmenti di `input[type=date]` e la ricaduta di `focusin`, perché dipendono dal comportamento reale di Chrome, Firefox e Safari.
  conformity      RILIEVI: 1
                  NON VERIFICABILE — per live-testing/ui-critic: la resa dello stacco sotto il filetto di `.pannello-staccato` e del gap tra pulsante e aiuto in PannelloCarta e PannelloPassaggio. Verifica anche che Tab e Maiusc+Tab restino nel pannello con `pannelli.js` attivo.
  threat-hunter   RILIEVI: 0
  backend-expert  RILIEVI: 0
  test rosso      Due_budget_della_stessa_categoria_danno_un_solo_avviso: Assert.Equal() Failure: Collections differ
  test rosso      Archiviando_una_carta_attiva_gli_avvisi_dicono_i_passaggi_che_si_fermano: Assert.Contains() Failure: Item not found in collection
  test rosso      Un_budget_ancora_aperto_collegato_alla_carta_da_un_avviso_e_uno_finito_prima_di_questo_mese_no: Assert.Contains() Failure: Item not found in collection
  checker         VERDETTI: fondati 0 · infondati 0 · fuori scope 1 · non verificabili 0
                  ROSSO: confermati 3 · non confermati 0 · non verificabili 0

CONTRATTI: nessuna firma cambiata. `public static IReadOnlyList<string> AvvisiArchiviazione(Guid cartaId, DatiCarte dati, IReadOnlyList<CategoryBudget> budget, DateTime oggi)` — Services/CalcoliPassaggi.cs:158

ADJUDICA:
- conformity CC1: fuori scope — «Se l'archivi» invece di «Se la archivi»: la forma non elisa è quella scritta nel mandato (R3), quindi resta — `avvisi.Add($"Se la archivi, si ferma il passaggio automatico {verso} ({Cadenza(r)}).");`

FUORI SCOPE:
- CC1 (bassa): se si preferisce «Se l'archivi», cambiano due frasi (CalcoliPassaggi.cs:177 e :184) e cinque attese nei test.

GATE: mcp__synapse__test root=G:\Sviluppo\Eton\.unita\41-pannello-carta → test: 0 failed, 853 passed, 0 skipped

SCOSTAMENTI:
- R2, modo diverso da `PannelloSpesa`: quel pannello trattiene il fuoco perché sta nel layout, che rende inerte tutto il resto
  (Layout/MainLayout.razor:27, 35, 65). Gli altri sette stanno dentro la pagina: renderla inerte spegnerebbe anche loro. Il fuoco
  lo tiene quindi un modulo solo, `wwwroot/js/pannelli.js`, per ogni pannello aperto, senza toccare i `.razor`. Nessun pannello
  resta fuori. Cambia poco anche quello della spesa: Tab dopo l'ultimo comando torna a «Chiudi» invece di passare al browser.
- File fuori elenco: `wwwroot/index.html`, una riga che carica il modulo. Alternativa: importarlo da un componente, meno chiaro.
- R1: la regola è condivisa, quindi prende spazio anche «Elimina il passaggio» in `PannelloPassaggio`, che aveva lo stesso difetto.
- «Non riesco a leggere questo spazio adesso» (Shared/PannelloPrimiPassi.razor:36): nessuna modifica. È il pannello «Primi passi»
  che la Home tiene sempre nel DOM, chiuso. Mai aperto, non ha dati e non sta leggendo, quindi il testo è quello del ramo «lettura
  fallita», ma il pannello è nascosto e inerte. All'apertura `Leggi()` segna «sto leggendo» prima del primo disegno e si vede
  «Leggo cosa c'è già…»; la frase si vede solo dopo una lettura fallita davvero. Dedotto dal codice, non provato nel browser.
- §7 non eseguito, lo fa il capo nel browser. NON VERIFICABILE qui, da provare:
  1. pannello della carta: Tab dopo «Salva» va a «Chiudi», Maiusc+Tab da «Chiudi» va all'ultimo comando attivo; la pagina dietro
     non scorre;
  2. clic su una parte vuota del pannello, poi Esc: si chiude; poi Tab (a pannello riaperto): il fuoco rientra;
  3. lo stesso giro di Tab su trasferimento, passaggio, allineamento, valore, allinea tutto, primi passi e spesa;
  4. pannelli con la data e «Salva» spento: Tab passa fra giorno, mese e anno, e poi resta nel pannello;
  5. chiuso il pannello, il fuoco torna al pulsante che l'ha aperto; da «Primi passi» a «Segna la prima spesa» va al pannello della spesa;
  6. carta attiva con un passaggio e un budget: frasi «Se la archivi, …»; carta archiviata: frase di prima;
  7. spazio di 16px sopra e 8px sotto «Archivia»/«Riattiva la carta»; lo stesso in «Elimina il passaggio», anche con «Sì, eliminalo» e «Annulla».
- `ui-critic` non lanciato: viene dopo `live-testing`, che è del capo.

DECISIONI DELL'UTENTE QUI: nessuna
DA RATIFICARE: il fuoco si tiene con un modulo JavaScript unico caricato da `index.html` — raccomandato: copre tutti i pannelli, anche futuri; si annulla togliendo la riga e il file.
SEGNALAZIONI: nessuna
NOTE: fuoco-nei-pannelli-pannellospesa-usa-l-i-9d601809 (salvata solo su questo PC, non nel repo)
COMMIT: b5d5d34
