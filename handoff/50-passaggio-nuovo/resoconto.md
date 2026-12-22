UNITÀ: 50 — ESITO: FATTO

TOCCATI:
- Eton.Tests/CalcoliCarteTests.cs → +17/−0
- Eton.Tests/CalcoliPassaggiTests.cs → +31/−2
- Eton.Tests/SchedaCartaTests.cs → +111/−0 (nuovo)
- Pages/Budget.razor → +3/−2
- Pages/Spese.razor → +3/−3
- Services/CalcoliCarte.cs → +7/−1
- Services/CalcoliPassaggi.cs → +15/−3
- Shared/PannelloCarta.razor → +3/−3
- Shared/PannelloPrimiPassi.razor → +1/−1 (fuori perimetro, v. SCOSTAMENTI)
- Shared/PannelloSpesa.razor → +35/−4
- Shared/SchedaCarta.razor → +2/−1
- wwwroot/js/pannelli.js → +7/−0

Cosa cambia per chi usa l'app:
- M7: un passaggio automatico appena aggiunto si apre dal suo pulsante. Causa confermata: Blazor scrive il `@ref` solo quando
  l'elemento nasce, e senza `@key` un pulsante riusato restava registrato sotto la regola di prima. Lo stesso errore era possibile in
  Budget, con i fondi ancora senza stato (corretto). In Spese non c'era errore, ma dopo un cambio di filtro il fuoco poteva
  tornare alla riga sbagliata (corretto). Gli altri `@ref` di Budget stanno in elementi che hanno già una chiave.
- M8: gli avvisi dicono «di 40,00 €» o «fino a 200,00 €»; due passaggi uguali danno una frase sola che li conta.
- M9: il nome della carta si salva con uno spazio solo fra le parole; un nome vecchio non modificato resta com'è.
- M1: Invio in Importo e in Descrizione chiama lo stesso salvataggio del pulsante, che si ferma da sé se è occupato o se il modulo non è valido.
- M2: dopo Indietro col pannello aperto, il fuoco va al titolo della pagina nuova.

REVIEW:
review: unità 50 (brief 1-3; il brief 4 corregge i due rilievi)
  bug-hunter      RILIEVI: 0
                  NON VERIFICABILE — per live-testing: l'ordine reale nel browser fra FocusOnNavigate e RendiFuocoAsync dopo Indietro con pannello aperto, cioè se l'h1 riceve davvero il fuoco quando la pagina smette di essere inert. Il codice non permette di stabilirlo.
  conformity      RILIEVI: 0
  threat-hunter   RILIEVI: 0
  backend-expert  RILIEVI: 2
  test rosso      Un_passaggio_aggiunto_davanti_a_quello_che_c_era_si_apre_dal_suo_pulsante: System.Collections.Generic.KeyNotFoundException : The given key '96ca5e3f-1ac6-4ee9-a85e-deb2c9640e71' was not present in the dictionary.
  test rosso      Archiviando_gli_avvisi_distinguono_due_passaggi_verso_la_stessa_carta: Assert.Contains() Failure: Item not found in collection
  test rosso      Due_passaggi_uguali_danno_una_frase_sola_che_li_conta: Assert.Single() Failure: The collection contained 2 items
  test rosso      Nome_da_salvare_ha_uno_spazio_solo_fra_le_parole_e_non_tocca_quello_gia_salvato: error CS0117: 'CalcoliCarte' does not contain a definition for 'NomeDaSalvare'
  checker         VERDETTI: risolti 2 · non risolti 0 · non verificabili 0
                  ROSSO: confermati 4 · non confermati 0 · non verificabili 0

CONTRATTI: nessuno condiviso con altre unità. Unica firma pubblica nuova:
`public static string NomeDaSalvare(string scritto, string? salvato = null)` — Services/CalcoliCarte.cs:406

ADJUDICA:
- backend-expert BE1: fondato → corretto — il ramo del titolo appesantiva `RendiFuocoAsync` — `if (PaginaAttuale != paginaDiApertura && await FuocoAlTitoloAsync()) return;`
  verificato: risolto — Shared/PannelloSpesa.razor:528
- backend-expert BE2: fondato → corretto — lambda lunga nell'intestazione del `foreach`; non adottato l'helper in più che proponeva — `foreach (var gruppo in regole.GroupBy(Descrizione))`
  verificato: risolto — Services/CalcoliPassaggi.cs:190

FUORI SCOPE: nessuno

GATE: mcp__synapse__test root=G:\Sviluppo\Eton\.unita\50-passaggio-nuovo → test: 0 failed, 1014 passed, 0 skipped (lanciato dopo l'ultima modifica)

SCOSTAMENTI:
- Fuori perimetro: `Shared/PannelloPrimiPassi.razor`, una riga. È l'unico altro punto che crea una carta: senza, da «Primi passi» un nome con spazi doppi si sarebbe ancora salvato così.
- `wwwroot/js/pannelli.js`: un Invio tenuto premuto non fa più scattare a ripetizione i pulsanti, in tutta l'app e non solo nel pannello della spesa. Senza, dopo il salvataggio da tastiera avrebbe premuto da solo «Sì, mettili» o riaperto il pannello. Un Invio nuovo vale come prima.
- Test automatici: M7 per la scheda della carta ne ha uno, sul motore vero di Blazor e senza dipendenze nuove; M8 e M9 li hanno sul calcolo. Non ne hanno Budget e Spese (pagine con molti servizi), M1 e M2 (tasti e fuoco reali nel browser).
- I test rossi li ha lanciati questa sessione e non l'implementer, perché il GATE gli vieta la build. Il checker ha confermato che i giri 1 e 2 erano di soli test. Il brief 2 (solo il test di M9) è stato dato in chat e non ha un file.
- I revisori hanno letto il diff prima del brief 4, che è di sola leggibilità: lo hanno coperto il checker e la suite.
- NON VERIFICABILE qui, per il §7 del capo (nessuno di questi punti è stato visto in un browser):
  1. M7: aggiungere un passaggio a una carta che ne ha già uno e aprire subito sia il nuovo sia il vecchio.
  2. M7 in Budget: con due fondi ancora senza stato, «Gestisci» su ciascuno; chiuso il pannello, il fuoco torna al pulsante giusto.
  3. M7 in Spese: cambiare filtro di categoria, aprire una riga e chiudere; il fuoco torna su quella riga.
  4. M1: Invio in Importo e in Descrizione salva una volta sola; con «Salva» spento non succede niente; dopo, il fuoco torna al pulsante che ha aperto.
  5. M1: Invio tenuto premuto, anche quando compare la domanda degli spiccioli: non deve rispondere da solo né salvare due volte.
  6. M2: Indietro col pannello aperto, arrivando a Home, Spese e Budget: il fuoco sta sul titolo della pagina (il dubbio di bug-hunter).
  7. M8: gli avvisi in «Gestisci» con due passaggi verso la stessa carta, uguali e diversi.
  8. M9: nome con spazi doppi da «Nuova carta», «Gestisci» e «Primi passi»; un nome vecchio con spazi doppi, salvando altro, resta com'è.
  9. Scenario tastiera (Tab e Maiusc+Tab) sulle schermate toccate; `ui-critic` non lanciato qui, segue il §7.

DECISIONI DELL'UTENTE QUI: nessuna

DA RATIFICARE:
- L'Invio tenuto premuto fermato su tutti i pulsanti dell'app. Raccomandazione: tenerlo; si annulla togliendo l'ultimo blocco di `wwwroot/js/pannelli.js`.

SEGNALAZIONI: nessuna

NOTE: nessuna — i fatti non ovvi sono già nei commenti del codice e in questo resoconto

COMMIT: 5b1e41b25a39c73ffdd85311459aa5e7114bf8f0 (ramo `50-passaggio-nuovo`, locale, non inviato)
