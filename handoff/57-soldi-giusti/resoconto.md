UNITÀ: 57 — ESITO: PARZIALE
Motivo: i cinque punti del mandato sono scritti e i test sono verdi, ma a un test nuovo manca la prova di fallimento propria (vedi SCOSTAMENTI, 1). Il §7 nel browser è da fare.

TOCCATI:
- Eton.Tests/CalcoliCarteTests.cs → +152/−3
- Eton.Tests/SegnaSpesaTests.cs → +101/−0
- Eton.Tests/UltimaCartaTests.cs (nuovo) → +61/−0
- Program.cs → +1/−0
- Services/AuthStateService.cs → +5/−1
- Services/CalcoliCarte.cs → +53/−5
- Services/UltimaCarta.cs (nuovo) → +85/−0
- Shared/BancaComprende.razor (nuovo) → +57/−0
- Shared/PannelloAllineaTutto.razor → +89/−27
- Shared/PannelloAllineamento.razor → +40/−6
- Shared/PannelloSpesa.razor → +45/−24
- Shared/SegnaSpesa.cs → +39/−19

REVIEW:

review: brief 1 e 4 — test (revisionati insieme, a fine unità: 3 files changed, 316 insertions(+), 3 deletions(-))
  bug-hunter      RILIEVI: 1
  conformity      RILIEVI: 0
  threat-hunter   RILIEVI: 0
  backend-expert  RILIEVI: 2
  test rosso      Con_la_cifra_della_banca_che_comprende_i_salvadanai_non_c_e_niente_da_correggere: CalcoliCarteTests.cs:563:110 error CS1739
  test rosso      Una_cifra_comprensiva_piu_bassa_toglie_solo_la_differenza_vera: CalcoliCarteTests.cs:571:112 error CS1739
  test rosso      Una_cifra_non_comprensiva_si_confronta_col_solo_disponibile: CalcoliCarteTests.cs:579:111 error CS1739
  test rosso      NelleSezioni_conta_salvadanai_e_valore_degli_investimenti_a_quella_data: CalcoliCarteTests.cs:600:34 error CS0117
  test rosso      NelleSezioni_ignora_archiviate_eliminate_e_altre_carte: CalcoliCarteTests.cs:625:67 error CS0117
  test rosso      Dopo_aver_allineato_il_salvadanaio_la_carta_toglie_il_saldo_nuovo: CalcoliCarteTests.cs:641:89 error CS1739
  test rosso      PassiAllineamento_sezioni_poi_carta_senza_fondi_ne_archiviate: riga mancante (SCOSTAMENTI, 1)
  test rosso      L_esito_nomina_la_carta: SegnaSpesaTests.cs:207:34 error CS1501
  test rosso      L_ultima_carta_usata_vince_sulla_principale_ma_non_sul_budget_ne_su_chi_apre: SegnaSpesaTests.cs:455:67 error CS1501
  test rosso      Una_scelta_a_mano_vince_sull_ultima_usata: SegnaSpesaTests.cs:467:67 error CS1501
  test rosso      Un_ultima_usata_sparita_archiviata_o_collegata_a_un_fondo_si_ignora: SegnaSpesaTests.cs:482:42 error CS1501
  test rosso      Per_una_ricorrente_e_a_rate_si_scelgono_solo_carte_usabili: SegnaSpesaTests.cs:500:38 error CS0117
  test rosso      SpiegaRicorrente_dice_quali_volte_scalano_il_saldo: SegnaSpesaTests.cs:510:96 error CS0117
  test rosso      Passando_a_ricorrente_il_fondo_lasciato_si_dice: SegnaSpesaTests.cs:521:23 error CS1501
  test rosso      La_carta_ricordata_si_ritrova_per_il_suo_spazio: UltimaCartaTests.cs:19:24 error CS0103
  test rosso      Il_ricordo_di_una_persona_non_passa_a_un_altra: UltimaCartaTests.cs:36:24 error CS0103
  test rosso      Un_archivio_vuoto_o_rovinato_non_da_niente: UltimaCartaTests.cs:53:22 error CS0103
  test rosso      I_soldi_spostati_dopo_il_valore_segnato_non_diventano_un_movimento_finto: CalcoliCarteTests.cs:656 Assert.Equal() Failure: Values differ Expected: 600 Actual:   1000
  test rosso      Il_totale_non_si_confronta_prima_del_saldo_iniziale_di_una_sezione: CalcoliCarteTests.cs:690:35  error CS0117: 'CalcoliCarte' does not contain a definition for 'MotivoTotaleBloccato'
  checker         brief 1 — ROSSO: confermati 16 · non confermati 1 · non verificabili 0
                  brief 4 — ROSSO: confermati 2 · non confermati 0 · non verificabili 0

review: brief 2 — spesa, ricorrente, ultima carta
  bug-hunter      RILIEVI: 0
  conformity      RILIEVI: 2
  threat-hunter   RILIEVI: 0
  backend-expert  RILIEVI: 2
  checker         VERDETTI: fondati 5 · infondati 0 · fuori scope 2 · non verificabili 0   (una sola istruttoria per i brief 2 e 3)

review: brief 3 — i due pannelli di allineamento
  bug-hunter      RILIEVI: 3
  conformity      RILIEVI: 2
                  NON VERIFICABILE — per live-testing/ui-critic: la spaziatura di dl.allineamento e fieldset.scelta-forma come figli diretti di .campi-ricorrente nei due pannelli (BancaComprende non aggiunge un contenitore).
  threat-hunter   RILIEVI: 0
  backend-expert  RILIEVI: 4
  checker         VERDETTI: fondati 5 · infondati 0 · fuori scope 2 · non verificabili 0   (la stessa istruttoria del brief 2)

review: brief 5 — correzioni dopo la prima revisione
  bug-hunter      RILIEVI: 1
  conformity      RILIEVI: 2
  threat-hunter   RILIEVI: 0
  backend-expert  non lanciato — 6 files changed, 91 insertions(+), 64 deletions(-)
                  · 0 create mode · 0 dichiarazioni/endpoint
  checker         VERDETTI: risolti 11 · non risolti 0 · non verificabili 0

review: brief 6 — blocco del totale anche in «Allinea tutto»
  bug-hunter      RILIEVI: 0
  conformity      non lanciato — 2 files changed, 10 insertions(+), 4 deletions(-)
  threat-hunter   RILIEVI: 0
  backend-expert  non lanciato — 2 files changed, 10 insertions(+), 4 deletions(-)
                  · 0 create mode · 0 dichiarazioni/endpoint
  checker         VERDETTI: fondati 2 · infondati 0 · fuori scope 1 · non verificabili 0

review: brief 7 — due test più precisi
  bug-hunter      RILIEVI: 0
  conformity      non lanciato — 2 files changed, 15 insertions(+), 17 deletions(-)
  threat-hunter   RILIEVI: 0
  backend-expert  non lanciato — 2 files changed, 15 insertions(+), 17 deletions(-)
                  · 0 create mode · 0 dichiarazioni/endpoint
  checker         VERDETTI: fondati 3 · infondati 0 · fuori scope 0 · non verificabili 0

live-testing e ui-critic: non lanciati, la prova nel browser è del capo (mandato). C'è un file .razor nuovo con markup, quindi dopo live-testing verde ui-critic è dovuto.

CONTRATTI (nessuna firma decisa dal capo; queste sono quelle risultanti):
- `public static (decimal? Salvadanai, decimal? Investimenti) NelleSezioni(Guid cartaId, DatiCarte dati, DateTime data)` — Services/CalcoliCarte.cs:144
- `public static decimal DifferenzaAllineamento(Guid cartaId, DatiCarte dati, DateTime data, decimal saldoVero, bool comprendeSezioni = false)` — Services/CalcoliCarte.cs:165
- `public static string? MotivoTotaleBloccato(Guid cartaId, DatiCarte dati, DateTime data)` — Services/CalcoliCarte.cs:193
- `public static string SoldiDaParte((decimal? Salvadanai, decimal? Investimenti) nelle)` — Services/CalcoliCarte.cs:504
- `public static string Corrente(string? aMano, string? daChiApre, IReadOnlyList<VoceCarta> voci, Card? dalBudget, Guid? ultimaUsata = null)` — Shared/SegnaSpesa.cs:127
- `public static EsitoSegna Ricorrente(Guid spazioId, string tipo, DatiRegola dati, string? pagataCon = null)` — Shared/SegnaSpesa.cs:239 (stesso parametro nuovo in `Singola` e `Piano`)
- `public static Guid? Cerca(string? archivio, string utenteId, Guid spazio)` — Services/UltimaCarta.cs:28
Nessuna pagina che apre i pannelli è cambiata.

ADJUDICA:
- bug-hunter BH1: fondato → corretto — un investimento col valore segnato e poi soldi spostati dava un movimento finto; codice aperto anche da me — `? valore + SaldoAFineDi(c.Id, dati, data) - SaldoAFineDi(c.Id, dati, al)` — verificato: risolto — Services/CalcoliCarte.cs:154
- bug-hunter BH2: fondato → corretto — «Dopo la conferma è cambiato…» compariva anche durante la rilettura — `if (!occupato && totali.TryGetValue(…)` — verificato: risolto — Shared/PannelloAllineaTutto.razor:116
- bug-hunter BH3: fondato → corretto — col totale e una data prima del saldo iniziale di una sezione il confronto era sbagliato — `|| MotivoTotale is not null)` — verificato: risolto — Shared/PannelloAllineamento.razor:164
- bug-hunter BH4: fondato → corretto — con un saldo iniziale nel futuro «Allinea tutto» accettava la cifra che «Allinea saldo» rifiutava; codice aperto anche da me — `&& (comprende != true || CalcoliCarte.MotivoTotaleBloccato(carta.Id, Dati, DateTime.Today) is null));` — verificato: risolto — Shared/PannelloAllineaTutto.razor:265
- bug-hunter BH5: fondato → corretto — il test dell'archivio rovinato non arrivava mai a leggere una carta illeggibile — `$"{UtenteA}\n{Casa} non-un-guid"` — verificato: risolto — Eton.Tests/UltimaCartaTests.cs:55
- conformity CC1: fuori scope — Pages/Privacy.razor:31 non nomina il ricordo dell'ultima carta
- conformity CC2: fuori scope — Pages/RicorrenteEdit.razor:360 usa `Spiega` e non le frasi per ciò che si ripete
- conformity CC3: fondato → corretto — parole riscritte a mano — `var salvadanaio = CalcoliCarte.ConIndeterminativo(TipoCarta.Risparmio);` — verificato: risolto — Shared/PannelloAllineaTutto.razor:118
- conformity CC4: fondato → corretto — frase in un metodo statico di un .razor — `public static string SoldiDaParte(…)` — verificato: risolto — Services/CalcoliCarte.cs:504
- conformity CC5: fuori scope — il pannello e la pagina Budget possono mostrare cifre diverse per lo stesso investimento; qui è solo dichiarato nel commento — `/// tipo. Vale solo per il confronto col totale della banca…` — Services/CalcoliCarte.cs:143
- conformity CC6: fondato → corretto — nome della sezione senza virgolette — `? $"«{sezione.Name}» ha un saldo iniziale del …"` — verificato: risolto — Services/CalcoliCarte.cs:195
- backend-expert BE1: fondato → corretto — commento fuori posto — verificato: risolto — Services/AuthStateService.cs:78
- backend-expert BE2: fondato → corretto — due frasi gemelle — `private static string SpiegaRipetuta(…)` — verificato: risolto — Shared/SegnaSpesa.cs:190
- backend-expert BE3: fondato → corretto — condizioni annidate — `else if (differenza == 0)` — verificato: risolto — Shared/PannelloAllineaTutto.razor:94
- backend-expert BE4: fondato → corretto — condizione ripetuta — `private bool ChiedeScelta => …` — verificato: risolto — Shared/PannelloAllineamento.razor:151
- backend-expert BE5: fondato → corretto — segno scritto a mano attorno a `Cifra`, solo nelle righe nuove (TIPO: progetto, il resto in FUORI SCOPE) — verificato: risolto — Shared/Cifra.razor:3
- backend-expert BE6: fondato → corretto — sezioni ricalcolate — `var haSezioni = nelle is not (null, null);` — verificato: risolto — Shared/PannelloAllineaTutto.razor:53
- backend-expert BE7: fondato → corretto — campioni ridondanti, stesso punto di BH5 — verificato: risolto — Eton.Tests/UltimaCartaTests.cs:55
- backend-expert BE8: fondato → corretto — test che modificava e ripristinava lo stesso oggetto — verificato: risolto — Eton.Tests/CalcoliCarteTests.cs:688
Infondati: nessuno, quindi nessun campione da riverificare. Le righe di PannelloAllineaTutto per BH2, BE3 e CC3 sono quelle lette dal checker prima del brief 6, che le ha spostate di 5: oggi sono 121, 99 e 123.

FUORI SCOPE:
- CC1: l'informativa sulla privacy non dice che l'ultima carta usata resta nel browser (non nomina nemmeno `eton.profilo`). Da decidere prima di pubblicare.
- CC2: la pagina di modifica di una ricorrente spiega la carta con la frase di una spesa singola.
- CC5: dopo aver spostato soldi da un investimento, «Allinea» conta valore segnato più movimenti, la pagina Budget mostra il solo valore segnato.
- BE5: restano righe di prima col segno scritto a mano attorno a `Cifra` nei due pannelli.
- Trovato dal checker, già presente prima: con un saldo iniziale nel futuro la carta stessa dice «scegli quel giorno o uno dopo» (Services/CalcoliCarte.cs:187), ma quel giorno non si può scegliere.

GATE: mcp__synapse__test → test: 0 failed, 1081 passed, 0 skipped — 8.9s — root: G:/Sviluppo/Eton

SCOSTAMENTI:
1. `PassiAllineamento_sezioni_poi_carta_senza_fondi_ne_archiviate` non ha la riga rossa propria: il progetto di test non compilava per le firme nuove degli altri test, e questo non ne usa. Il codice non si ripristina per rifarla (protocollo §1). A lettura sarebbe fallito: prima la carta veniva prima delle sezioni. Per questo l'esito è PARZIALE.
2. File fuori dall'elenco del perimetro: `Services/UltimaCarta.cs` (il ricordo), `Services/AuthStateService.cs` (lo cancella all'uscita), `Program.cs` (una riga di registrazione), `Shared/BancaComprende.razor` (la domanda, comune ai due pannelli).
3. Piano a rate: la carta c'era già, niente da correggere.
4. I test dei brief 1 e 4 sono passati dai revisori solo a fine unità, non appena scritti.
5. Il commit 80b501d «unita 57: esito» contiene per errore il resoconto ancora «in corso» (scrittura rifiutata, commit partito lo stesso): vale il commit successivo.
6. Il budget di 0,3 M tok_eq non l'ho misurato; è probabile che sia stato superato.
7. §7 DA FARE, dal capo dopo la 58. Prima di queste prove l'unità non si pubblica. Dati di partenza: carta «Prova» con disponibile 100 e salvadanaio «Vacanze» con 50, una seconda carta «Altra», un secondo spazio con una carta sua. Ripartire dai dati iniziali a ogni gruppo e a ogni prova del gruppo C.
   A. Spesa
   - A1. Spesa, «Ricorrente», 10 €, «Pagata con» Prova, Salva → la conferma dice «con Prova»; la ricorrente aperta in modifica ha Prova; la voce che ne nasce ha Prova.
   - A2. Come A1 con «Contanti o altro» → nessuna carta nella ricorrente, nessun «con …» nella conferma.
   - A3. «Una volta», scegli un fondo, passa a «Ricorrente» → una frase dice che il fondo non si può usare e cosa c'è al suo posto.
   - A4. «A rate», 30 € in 3, Prova → conferma «con Prova», come prima per il resto. Un'entrata ricorrente resta com'era.
   - A5. Spesa singola 5 € con Prova → la conferma dice importo e «con Prova», e tutto ciò che diceva prima.
   B. Ultima carta
   - B1. Spesa con Altra, riapri il pannello → propone Altra (se la categoria non ha una carta nel budget). Una categoria col budget su Prova propone Prova.
   - B2. Scegli una carta a mano, poi cambia categoria → la carta scelta resta.
   - B3. Nell'altro spazio → non propone Altra. Torna nel primo → la propone ancora.
   - B4. Archivia Altra → propone la principale.
   - B5. Esci ed entra con un altro account sullo stesso browser → nessun ricordo del primo.
   C. «Allinea saldo» su Prova (100 + 50)
   - C1. 150, «Sì, è il totale» → niente da correggere.
   - C2. 130, «Sì, è il totale» → −20, disponibile 80 dopo il salvataggio.
   - C3. 130, «No, è solo il disponibile» → +30, disponibile 130.
   - C4. Cifra scritta senza scelta → «Manca solo la scelta…», Salva spento.
   - C5. «Sì» con una data prima del saldo iniziale di Vacanze ma non di quello di Prova → frase d'errore, Salva spento; con «No» si può salvare. Vacanze deve avere i 50 come saldo iniziale.
   - C6. Una carta senza salvadanai → pannello identico a prima, nessuna domanda.
   D. «Allinea tutto»
   - D1. Vacanze viene chiesto prima di Prova: scrivi 60 (+10). Su Prova scrivi 150, «Sì» → −10, «disponibile da 100 a 90».
   - D2. Poi «Indietro» fino a Vacanze, scrivi 70, conferma → su Prova si ritrovano 150 e «Sì», differenza −10, frase «Dopo la conferma è cambiato un salvadanaio…». La frase non deve lampeggiare durante «Salvo…».
   - D3. Carta senza altri salvadanai: investimento con valore 1000 segnato ieri e 400 spostati oggi da lì alla carta, che ne aveva 100 (ora 500). Saltato il passo dell'investimento, totale 1100, «Sì» → niente da correggere.
   - D4. Salvadanaio con saldo iniziale 50 datato nel futuro: sulla carta «Sì» → frase d'errore, Conferma spento; «No» e «Salta» funzionano.
   E. Aspetto e tastiera
   - E1. Spaziatura del riepilogo e delle due scelte nei due pannelli, anche a larghezza telefono (dubbio di conformity, brief 3).
   - E2. Tab e Maiusc+Tab nei tre pannelli toccati, frecce sulle due scelte, Escape chiude.

DECISIONI DELL'UTENTE QUI: nessuna

DA RATIFICARE:
- «La cifra della banca comprende anche…?» non ha una risposta già scelta: si deve rispondere ogni volta. Raccomandazione: tenerla così, una risposta sbagliata già pronta crea un movimento falso.
- «Allinea tutto» chiede salvadanai e investimenti prima della carta. Raccomandazione: tenerlo, è ciò che evita di contare due volte. Limite: chi torna indietro, cambia un salvadanaio e poi chiude deve riconfermare la carta.
- Un investimento vale il valore segnato più i soldi entrati o usciti nei giorni dopo; senza valore, il versato. Raccomandazione: tenerlo, e allineare la pagina Budget in un lavoro a parte.
- Col totale della banca, l'allineamento è bloccato se la data è prima del saldo iniziale di un salvadanaio o investimento. Raccomandazione: tenerlo.
- L'ultima carta si ricorda per spese singole, a rate e ricorrenti; fondi e contanti non si ricordano. Raccomandazione: tenerlo.
- Su una ricorrente un fondo non si può scegliere (lo vieta il database) e una frase lo dice. Raccomandazione: tenerlo.
Per annullarle: revert del commit qui sotto.

SEGNALAZIONI: nessuna

NOTE: nessuna — i fatti non ovvi sono già scritti nei commenti del codice o in una nota esistente.

COMMIT: 25f2c33 (su main, locale, nessun push)

## Ritocco dopo la prova nel browser

Chiesto dal capo il 2026-12-22, fatto dalla sessione dell'unità 58. Commit `d2bc1d5`, su main, locale, nessun push. Calcoli e salvataggi non toccati.
La resa non è misurata qui: la prova nel browser è del capo.

Toccati:
- Shared/PannelloAllineaTutto.razor → +14/−10: prima «Saldo vero», poi la domanda sul totale della banca; per un saldo iniziale nel futuro «Il saldo iniziale parte dal {data}: potrai farlo da quel giorno, per ora salta questo passo.»
- wwwroot/css/app.css → +9/−0: contorno sui radio, spazi attorno all'esito e alla domanda
- wwwroot/js/pannelli.js → +24/−0: dopo una cifra, una scelta o un cambio di campo il pannello scorre in giù finché l'esito si vede
- Eton.Tests/PagineEditorTests.cs → +56/−0
- handoff/57-soldi-giusti/ → brief 8, 9 e 10

    review: 8+9 — test e ritocchi dei pannelli
      bug-hunter      RILIEVI: 1
                      NON VERIFICABILE — per live-testing/ui-critic: con la tastiera del telefono aperta, se il contenuto di .pannello-corpo non trabocca (per esempio «Aggiorna il valore» o il passo investimento su uno schermo alto) scrollTop non ha corsa e l'esito può restare coperto; va provato su un dispositivo, iOS compreso.
      conformity      RILIEVI: 0
                      NON VERIFICABILE — per live-testing/ui-critic: scorrimento di mostraEsito (anche con la tastiera del telefono), spazi attorno al blocco aria-live e a BancaComprende, anello di fuoco sui radio. Le regole aria-live di app.css:2892-2894 valgono anche per PannelloAllineamento e PannelloValore: vanno guardati anche quelli.
      threat-hunter   RILIEVI: 0
      backend-expert  non lanciato — 4 files changed, 102 insertions(+), 10 deletions(-)
                      · 0 create mode · 0 dichiarazioni/endpoint
      test rosso      In_Allinea_tutto_un_saldo_iniziale_futuro_dice_di_saltare_il_passo: Assert.True() Failure Expected: True Actual:   False
      test rosso      In_Allinea_tutto_il_saldo_vero_viene_prima_della_scelta: «Saldo vero» deve venire prima della scelta
      checker         VERDETTI: fondati 1 · infondati 0 · fuori scope 0 · non verificabili 0 · risolti 1 · non risolti 0
                      ROSSO: confermati 2 · non confermati 0 · non verificabili 0

    review: 10 — la cima della parte visibile
      bug-hunter      RILIEVI: 0
                      NON VERIFICABILE — per live-testing/ui-critic: posizione reale di campo ed esito su Safari iOS con la tastiera aperta e con zoom a due dita.
      conformity      non lanciato — cumulativo 4 files changed, 102 insertions(+), 10 deletions(-) → 4 files changed, 103 insertions(+), 10 deletions(-)
      threat-hunter   RILIEVI: 0
      backend-expert  non lanciato — cumulativo 4 files changed, 102 insertions(+), 10 deletions(-) → 4 files changed, 103 insertions(+), 10 deletions(-)
                      · 0 create mode · 0 dichiarazioni/endpoint

Adjudica:
- bug-hunter BH1: fondato → corretto — con la tastiera del telefono aperta lo scorrimento poteva portare il campo in uso sopra la parte visibile — `const cima = Math.max(area.top, vista ? vista.offsetTop : area.top) + stacco;`
  verificato: risolto — wwwroot/js/pannelli.js:103

Test dopo l'ultima modifica: `mcp__synapse__test` → `test: 0 failed, 1133 passed, 0 skipped — 17.6s — root: G:/Sviluppo/Eton`.

Da guardare nel browser, valori attesi dal codice:
1. Radio raggiunto col Tab: contorno di 2 px nel colore d'accento, staccato di 2 px. Vale per tutte le `.scelta`: guardare anche il pannello della spesa, quello della carta e la nuova chiave agente.
2. A 390×844 e a 1280×800, scritta la cifra o toccata la scelta: il bordo inferiore di «Differenza» non supera quello del corpo del pannello; il fuoco resta dov'era e il campo in uso si vede. Se è già in vista, non scorre niente a ogni tasto.
3. 16 px fra un blocco e l'altro, 8 fra il riepilogo e la frase d'aiuto; l'esito vuoto resta nella pagina senza lasciare spazio; la legenda non ha i 2 px di rientro.
4. «Allinea tutto», carta con salvadanai o investimenti: «Saldo vero», poi la domanda. Senza, tutto com'era. Con un saldo iniziale futuro compare la frase nuova, solo qui.
5. «Aggiorna il valore» prende gli stessi spazi e lo stesso scorrimento.
6. Telefono vero con la tastiera aperta, iPhone compreso: le tre righe NON VERIFICABILE qui sopra.

Scostamenti:
- `wwwroot/js/pannelli.js` non era nel perimetro nominato: lo scorrimento si può fare solo lì. Non lo copre nessun test né la build: solo revisione e prova nel browser.
- `Shared/PannelloAllineamento.razor` e il suo `.razor.css` non sono serviti: ordine già giusto, il resto arriva dal CSS comune.
- Se il campo in uso e l'esito non stanno insieme nella parte visibile, resta visibile il campo.
- Lo scorrimento non controlla quale campo ha il fuoco: su Safari un radio toccato non lo prende (a memoria, non provato su un dispositivo).

Da ratificare:
- In «Allinea tutto» prima il saldo e poi la domanda, deciso dal capo. Raccomandazione: tenerlo, è lo stesso ordine di «Allinea saldo». Si annulla rimettendo la domanda sopra il campo.

Note di memoria: mostraesito-su-input-non-controlla-docum-ee87f7e9 (salvata solo su questo PC)

COMPLETATO d2bc1d5
