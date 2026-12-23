UNITÀ: 65 — ESITO: PARZIALE

Il lavoro è completo: gli 8 punti sono scritti e i test sono verdi, anche con main locale (11680f2) dentro. `PARZIALE` per due motivi:
1. la regola delle prove rosse (protocollo §4, regola 6): per due prove della prima stesura manca la riga di fallimento sul codice di prima (`SCOSTAMENTI`, 1);
2. le correzioni agli otto difetti che il capo ha trovato nel browser (commit 749928e) sono verificate solo sul codice: vanno riprovate coi passi da 65.29.

Gli otto difetti:
- 1 (testo perso con Esc o ricaricando), 2 («Lascia perdere questa voce» sotto la barra), 3 (fuoco dopo l'uscita), 4 («è salvato» senza niente di scritto),
  5 (sottotitoli) e 8 (spunta verde su un salvataggio fallito): corretti.
- 6 («Riprendi» premuto prima dell'evento di chiusura): era un difetto vero, la chiusura tardiva faceva tornare indietro l'apertura nuova. Corretto.
- 7 (fuoco dopo «Segna la prima spesa»): nessuna modifica. L'intervista aspetta di essere chiusa del tutto prima di aprire il pannello, e dopo non tocca più il fuoco
  (Shared/Intervista.razor, `Avanti` e `Chiudi(ridaiFuoco: false)`). La causa di ciò che si è visto non è stata trovata. Resta il passo 65.37.

TOCCATI (commit bbe17f0, punto 8):
- Pages/CollectionEdit.razor → +4/−2
- Pages/ItemEdit.razor → +4/−2
- Pages/NoteEdit.razor → +3/−1
- Pages/SpaceDetail.razor → +20/−2

TOCCATI (commit 56ce32d, intervista):
- Eton.Tests/InformativaTests.cs → +1/−0
- Eton.Tests/IntervistaTests.cs → +489/−0
- Eton.Tests/PrimiPassiTests.cs → +0/−217
- Eton.Tests/RicordiGuideTests.cs → +10/−0
- Eton.Tests/RicordoIntervistaTests.cs → +119/−0
- Eton.Tests/ScrittoreIntervistaTests.cs → +616/−0
- Pages/Budget.razor → +3/−15
- Pages/Home.razor → +10/−11
- Pages/Privacy.razor → +3/−3
- Pages/Spese.razor → +1/−18
- Program.cs → +2/−0
- Services/ArchivioIntervista.cs → +43/−0
- Services/Intervista.cs → +205/−0
- Services/PrimaVolta.cs → +9/−5
- Services/PrimiPassi.cs → +0/−126
- Services/RicordiGuide.cs → +3/−3
- Services/RicordoIntervista.cs → +87/−0
- Services/ScrittoreIntervista.cs → +236/−0
- Shared/BloccoLimiti.razor → +0/−3
- Shared/CorniceGuidata.razor → +230/−0
- Shared/CorniceGuidata.razor.css → +132/−0
- Shared/Disegno.razor → +9/−1
- Shared/Disegno.razor.css → +2/−0
- Shared/Icona.razor → +22/−1
- Shared/Intervista.razor → +789/−0
- Shared/Intervista.razor.css → +64/−0
- Shared/InvitoIntervista.razor → +126/−0
- Shared/InvitoIntervista.razor.css → +30/−0
- Shared/InvitoPrimiPassi.razor → +0/−131
- Shared/InvitoPrimiPassi.razor.css → +0/−19
- Shared/PannelloPrimiPassi.razor → +0/−605
- Shared/PannelloPrimiPassi.razor.css → +0/−20
- Shared/PannelloSpesa.razor → +9/−3
- Shared/RiquadroCifra.razor → +22/−9
- Shared/TestiSegna.cs → +1/−1
- Shared/VoceOgniMese.razor → +168/−0
- Shared/VoceOgniMese.razor.css → +47/−0
- handoff/65-intervista/contratti.md → +221/−0
- wwwroot/css/app.css → +1/−1
- wwwroot/js/cornice.js → +111/−0

Commit e1ae99a: porta main locale (11680f2) nel ramo, nessun conflitto.

TOCCATI (commit 749928e, difetti trovati nel browser; 92 righe aggiunte e 18 tolte in tutto):
- Shared/CorniceGuidata.razor → 6 righe
- Shared/Intervista.razor → 72 righe
- Shared/PannelloSpesa.razor → 2 righe (un commento)
- Shared/VoceOgniMese.razor → 22 righe
- wwwroot/js/cornice.js → 8 righe

Commit f0a8594: porta main locale (9dd53cf) nel ramo, nessun conflitto.

REVIEW:

    review: P — punto 8
      bug-hunter      RILIEVI: 0
      conformity      RILIEVI: 1
      threat-hunter   RILIEVI: 0
      backend-expert  non lanciato — 4 files changed, 30 insertions(+), 7 deletions(-)
                      · 0 create mode · 0 dichiarazioni/endpoint
      checker         VERDETTI: risolti 1 · non risolti 0 · non verificabili 0

    review: L+U+I — intervista iniziale
      bug-hunter      RILIEVI: 8
      conformity      RILIEVI: 8
      threat-hunter   RILIEVI: 1
      backend-expert  RILIEVI: 5
      test rosso      IntervistaTests: IntervistaTests.cs(36,20): error CS0246: The type or namespace name 'DatiIntervista' could not be found
      test rosso      ScrittoreIntervistaTests: ScrittoreIntervistaTests.cs(13,42): error CS0246: The type or namespace name 'IArchivioIntervista' could not be found
      checker         VERDETTI: fondati 16 · infondati 0 · fuori scope 0 · non verificabili 0
                      ROSSO: confermati 2 · non confermati 2 · non verificabili 0
      test rosso      Una_voce_appena_segnata_come_uscita_si_toglie_col_suo_movimento: Assert.Empty() Failure: Collection was not empty
      test rosso      Riprovando_dopo_il_doppio_guasto_il_movimento_passato_diventa_quello_di_fine_mese: Assert.Equal() Failure: Values differ
      test rosso      Una_regola_omonima_non_mensile_o_a_rate_non_si_lega (2 casi): Assert.Null() Failure: Value of type 'Nullable<Guid>' has a value
      test rosso      Se_la_risposta_del_conto_si_perde_riprovando_il_giorno_dopo_si_riprende: Assert.Equal() Failure: Values differ
      test rosso      Cambiare_il_si_in_no_lascia_una_regola_col_solo_movimento_a_fine_mese: Assert.Equal() Failure: Values differ
      test rosso      Se_non_si_riesce_nemmeno_a_togliere_la_regola_esce_il_primo_errore: Assert.Contains() Failure: Sub-string not found
      test rosso      Cio_che_e_gia_salvato_non_lascia_importi_ne_nomi_sul_dispositivo: Assert.DoesNotContain() Failure: Sub-string found
      test rosso      Una_regola_non_partita_prende_la_carta_principale_restando_la_stessa: Assert.Equal() Failure: Values differ
      test rosso      La_regola_omonima_di_un_altro_pagante_non_si_lega: IntervistaTests.cs(342,20): error CS1501: No overload for method 'Riallinea' takes 5 arguments
      test rosso      Una_scheda_senza_carta_si_ricollega_al_conto_con_lo_stesso_nome_e_saldo_iniziale: IntervistaTests.cs(356,20): error CS1501: No overload for method 'Riallinea' takes 5 arguments
      test rosso      Una_voce_uguale_a_una_regola_gia_data_ne_crea_un_altra: ScrittoreIntervistaTests.cs(456,19): error CS1729: 'ScrittoreIntervista' does not contain a constructor that takes 2 arguments
      test rosso      Una_regola_non_scritta_dall_intervista_non_prende_la_carta_principale: ScrittoreIntervistaTests.cs(475,14): error CS1061: 'VoceMensile' does not contain a definition for 'Creata'
      test rosso      La_voce_che_crea_la_regola_si_segna_creata: ScrittoreIntervistaTests.cs(491,26): error CS1061: 'VoceMensile' does not contain a definition for 'Creata'
      test rosso      Una_regola_non_scritta_dall_intervista_non_si_cancella_se_la_voce_resta_a_meta: Assert.Empty() Failure: Collection was not empty Collection: ["TogliRegolaAsync"]
      checker         VERDETTI: risolti 18 · non risolti 3 · non verificabili 0
                      ROSSO: confermati 14 · non confermati 0 · non verificabili 0
                      NON VERIFICABILE — per live-testing: resa della classe .d-g nel disegno del mese; fuoco dopo la X dell'invito
      bug-hunter      RILIEVI: 4   (sulle correzioni; ID BH2-1…BH2-4)
      test rosso      Una_regola_annuale_a_rate_o_fondo_non_si_riprende_come_identica (4 casi): Assert.Equal() Failure: Values differ Expected: 2 Actual:   1
      test rosso      Se_il_movimento_fallisce_una_regola_ripresa_non_si_toglie: Assert.Equal() Failure: Values differ Expected: 0 Actual:   1
      test rosso      Rifare_una_regola_tiene_la_sua_carta_e_la_sua_categoria: Assert.Equal() Failure: Values differ (atteso "Svago", trovato "Casa")
      test rosso      Una_regola_creata_in_questa_apertura_resta_correggibile: IntervistaTests.cs:363:20 error CS1501: No overload for method 'Riallinea' takes 6 arguments
      checker         VERDETTI: fondati 4 · infondati 0 · risolti 5 · non risolti 1 · non verificabili 0
                      ROSSO: confermati 4 · non confermati 0 · non verificabili 0

    review: C — correzioni dopo la prova nel browser (difetti 1-6)
      bug-hunter      RILIEVI: 1
                      NON VERIFICABILE — per live-testing/ui-critic: che a 375x812 `scrollIntoView` su tutta la .g-domanda (cornice.js:72) mostri «Lascia perdere questa voce» sopra il piede, e l'ordine reale tra Esc, change e chiusura del dialog.
      conformity      RILIEVI: 3
                      NON VERIFICABILE — per live-testing/ui-critic: se la domanda «già uscito?» resta davvero tutta in vista sopra il piede dopo `scrollIntoView` (cornice.js:72), su schermo basso.
      threat-hunter   RILIEVI: 0
      backend-expert  non lanciato — 4 files changed, 73 insertions(+), 17 deletions(-)
                      · 0 create mode · 0 dichiarazioni/endpoint
      checker         VERDETTI: fondati 4 · infondati 0 · fuori scope 0 · non verificabili 0

    review: D — spunta, fuoco dopo il salvataggio, tre ritocchi (difetto 8 e rilievi di C)
      bug-hunter      RILIEVI: 1
                      NON VERIFICABILE — per live-testing: se `dialog.close()` rende il fuoco all'elemento di prima, nell'apertura automatica questo può essere l'`h1` messo da `FocusOnNavigate`.
      conformity      RILIEVI: 0
      threat-hunter   RILIEVI: 0
      backend-expert  non lanciato — 3 files changed, 27 insertions(+), 9 deletions(-)
                      · 0 create mode · 0 dichiarazioni/endpoint
      checker         VERDETTI: risolti 4 · non risolti 0 · non verificabili 0
      checker         VERDETTI: fondati 1 · infondati 0 · fuori scope 0 · non verificabili 0

CONTRATTI (per la 66; il resto in `contratti.md`, dove la sezione «Correzioni dopo le revisioni» vale su ciò che la precede):
- Shared/CorniceGuidata.razor:79-106 — la cornice, da riusare com'è: `Aperta`, `NomeAvanzamento`, `Passo`, `Passi`, `Titolo`, `Frase`, `Disegno`,
  `Centrata`, `Occupato`, `TestoAvanti`, `MostraIndietro`, `MostraSalta`, `MostraBasta`, `TestoSalta`, `OnAvanti`, `OnIndietro`, `OnSalta`, `OnBasta`,
  `OnChiudi`, `Func<Task<bool>>? OnIndietroTelefono`, `Errore`, `ChildContent`; `IdErrore = "guida-errore"`; metodi `ChiudiAsync()` e `Fuoco(selettore)`.
- Shared/Intervista.razor:286 — `public Task ApriAsync(ElementReference? invocante, PassoIntervista? passo = null)`
- Services/Intervista.cs:87 — `public static string Titolo(PassoIntervista passo)`
- Services/Intervista.cs:62,108 — `record Mancanza(string Frase, string? Campo = null)`; `static Mancanza? ErroreConto(ContoScritto c, Guid? autore, IReadOnlyList<Card> carte)`
- Services/Intervista.cs:145 — `static void Riallinea(StatoIntervista s, Guid spazioId, Guid autore, DatiIntervista dati, DateTime oggi, IReadOnlySet<Guid>? create = null)`
- Services/Intervista.cs:203 — `static bool SpazioVuoto(DatiIntervista dati, bool haCategorieUsate)`
- Services/ScrittoreIntervista.cs:27 — `class ScrittoreIntervista(IArchivioIntervista archivio, IEnumerable<Guid> legate)`
- Shared/InvitoIntervista.razor:28-50 — `SpazioId`, `Spendibile`, `CifraLetta`, `OnSalvato`, `EventCallback<(InvitoHome? Invito, string? Punto)> OnInvito`; `Task ApriDa(ElementReference da)`
- Le due voci della 66 entrano nel terzo passo, «Vuoi che ti aiuti anche con…?» (Shared/Intervista.razor, passo `Aiuto`), accanto allo stipendio.

ADJUDICA:
(CO1 è il rilievo del punto 8, CO1-2 il primo di conformity sull'intervista; BH1…BH8 sono della prima passata, BH2-1…BH2-4 della seconda.)
- conformity CO1: fondato → corretto — punto 8, il fuoco sull'errore falliva in silenzio
  verificato: risolto — Pages/SpaceDetail.razor:506-509
- bug-hunter BH1: fondato → corretto — le voci pronte si legavano a regole altrui, annuali, a rate o fondi
  verificato: risolto — Services/Intervista.cs:169
- bug-hunter BH2: fondato → corretto — due voci uguali dopo una riapertura finivano sulla stessa regola
  verificato: risolto — Services/ScrittoreIntervista.cs:32
- bug-hunter BH3: fondato → corretto — se la risposta alla creazione del conto si perdeva, riprovando si restava bloccati
  verificato: risolto — Shared/Intervista.razor:370
- bug-hunter BH4: fondato → corretto — un salvataggio fallito non aggiornava il ricordo sul dispositivo
  verificato: risolto — Shared/Intervista.razor:609
- bug-hunter BH5: fondato → corretto — «Sì» cambiato in «No», e «Togli», lasciavano il movimento già scritto
  verificato: risolto — Services/ScrittoreIntervista.cs:204
- bug-hunter BH6: fondato → corretto — il saldo mostrato contava anche i movimenti futuri
  verificato: risolto — Shared/Intervista.razor:753
- bug-hunter BH7: fondato → corretto — lo stipendio lasciato a metà non compariva fra le risposte mancanti
  verificato: risolto — Shared/Intervista.razor:104
- bug-hunter BH8: fondato → corretto in parte — ramo (b), «Togli» con rilettura fallita: risolto, Shared/Intervista.razor:713; ramo (a) in `FUORI SCOPE`
  verificato: non risolto (solo il ramo (a), limite accettato)
- bug-hunter BH2-1: fondato → corretto — la «regola identica» poteva essere annuale, a rate, un fondo o di un altro inizio
  verificato: risolto — Services/ScrittoreIntervista.cs:134
- bug-hunter BH2-2: fondato → corretto — con la rete caduta si cancellava una regola che esisteva già
  verificato: risolto — Services/ScrittoreIntervista.cs:154
- bug-hunter BH2-3: fondato → corretto — cambiando passo, una voce appena scritta non si poteva più correggere del tutto
  verificato: risolto — Services/Intervista.cs:181
- bug-hunter BH2-4: fondato → corretto in parte — rifacendo una regola si perdevano carta e categoria; ora restano (:119, :139), salvo dopo un guasto (`FUORI SCOPE`)
  verificato: non risolto (solo nella riprova dopo un guasto, limite accettato) — Services/ScrittoreIntervista.cs:81
- conformity CO1-2: fondato → corretto — articolo del giorno riscritto invece di usare `TestiSegna`
  verificato: risolto — Shared/VoceOgniMese.razor:57
- conformity CO2: fondato → corretto — data del «non ancora uscito» calcolata in due posti
  verificato: risolto — Services/PrimaVolta.cs:21
- conformity CO3: fondato → corretto — titoli dei passi scritti due volte
  verificato: risolto — Services/Intervista.cs:87
- conformity CO4: fondato → corretto — resti dei primi passi
  verificato: risolto — Pages/Budget.razor:179
- conformity CO5: fondato → non corretto (bassa) — in `FUORI SCOPE`
- conformity CO6: fondato → corretto — un annullo fallito copriva l'errore vero
  verificato: risolto — Services/ScrittoreIntervista.cs:159
- conformity CO7: fondato → corretto — segno meno riscritto invece di riusare quello che c'è
  verificato: risolto — Shared/Intervista.razor:754
- conformity CO8: fondato → corretto — stile scritto dentro il disegno
  verificato: risolto — Shared/Disegno.razor:51
- threat-hunter TH1: fondato → corretto — nomi e importi già salvati restavano in chiaro nella memoria del browser
  verificato: risolto — Services/RicordoIntervista.cs:29
- backend-expert BE1: fondato → corretto — salvataggio della voce in un metodo solo, troppo lungo
  verificato: risolto — Services/ScrittoreIntervista.cs:81
- backend-expert BE2: fondato → corretto — un errore solo tenuto in tre variabili
  verificato: risolto — Shared/Intervista.razor:216
- backend-expert BE3: fondato → non corretto — spezzare Intervista.razor; in `FUORI SCOPE`
- backend-expert BE4: fondato → corretto — due funzioni dicevano quasi la stessa cosa sull'invito
  verificato: risolto — Shared/InvitoIntervista.razor:11
- backend-expert BE5: fondato → corretto — titoli e articoli doppi
  verificato: risolto — Services/Intervista.cs:89
- bug-hunter BH3-1: fondato → corretto — chiudendo, il fuoco andava su un pulsante che la Home toglieva a salvataggio finito
  verificato: risolto — Shared/Intervista.razor:358
- conformity CO3-1: fondato → corretto — «Scrivi … che giorno», ma il giorno si sceglie da un elenco
  verificato: risolto — Shared/VoceOgniMese.razor:129
- conformity CO3-2: fondato → corretto — `string.Empty` dove il progetto scrive `""`
  verificato: risolto — Shared/Intervista.razor:62 (e :71)
- conformity CO3-3: fondato → corretto — commento che non nominava il chiamante nuovo
  verificato: risolto — Shared/PannelloSpesa.razor:686
- bug-hunter BH4-1: fondato → non corretto (bassa) — la spunta durante un salvataggio in corso; in `FUORI SCOPE`
Riaperto da me nel codice, in questo giro: BH3-1 (concorrenza). Nessun infondato.
Trovati da me e corretti: il fuoco dopo la X dell'invito (Shared/InvitoIntervista.razor:121); una regola scritta a mano cancellata se la voce restava a metà (con test).
Riaperti da me nel codice: TH1, BH1, BH3, BH4, BH5 e i quattro BH2-x. Nessun infondato da riverificare.

FUORI SCOPE:
- BH8 (a): se falliscono sia la scrittura del movimento sia l'annullo della regola, e si chiude senza riprovare, alla lettura dopo il movimento nasce al giorno già passato.
- Se si perde la risposta alla creazione di una regola con «No, non ancora» a un giorno già passato, il movimento può nascere al giorno passato e non a fine mese.
- Se si perde quella risposta e si riprova il mese dopo, può nascere una seconda regola uguale.
- BH2-4: una regola spostata a mano su un'altra carta, rifatta dall'intervista mentre cade la rete, alla riprova può tornare sul conto principale e sulla categoria della voce.
- «Togli» riuscito con la rilettura fallita: la voce può riallinearsi una volta sui dati vecchi.
- «Salta» su un conto ritrovato ma non ancora principale lo lascia non principale.
- BE3: Shared/Intervista.razor è di 789 righe; se la 66 vi aggiunge molto, conviene dividerlo prima.
- CO5: le classi `.riga-imp` e `.somma` somigliano a stili già in app.css.
- BH4-1: correggendo una voce già salvata, la spunta resta accesa sul valore nuovo finché il salvataggio non finisce; se fallisce si spegne. Se intanto si è chiuso, l'errore non si vede.
- Su un conto o una voce già salvati, il testo lasciato a metà non sopravvive a un ricaricamento della pagina: resta il valore salvato. È voluto: sul dispositivo non si tengono nomi e importi già salvati.
- Un salvataggio che finisce mentre si scrive in un campo riscrive il ricordo senza il testo a metà, fino al tasto dopo: conta solo se si ricarica proprio in quell'attimo.
- La chiusura aspetta l'evento «indietro» del browser al massimo un secondo. Se arriva dopo, passa al resto dell'app, che lo legge come un cambio di pagina e chiude «Segna una spesa».
- Pages/SpaceDetail.razor:228: un altro errore del fuoco ignorato in silenzio, che c'era già.
- Avviso che c'era già: il pacchetto Microsoft.Extensions.Validation 10.0.10 ha una vulnerabilità nota.

GATE: mcp__synapse__test root=G:\Sviluppo\Eton\.claude\worktrees\nice-northcutt-29ae04 limit=30 → test: 0 failed, 1314 passed, 0 skipped (su f0a8594, con main locale 9dd53cf dentro)

SCOSTAMENTI:
1. Prove rosse mancanti: `RicordoIntervistaTests` (prima stesura) non ha una riga nel log di compilazione, e
   `RicordiGuideTests.All_uscita_sparisce_il_ricordo_dell_intervista` non è mai stato eseguito sul codice di prima. Il codice era già scritto: non si ripristina.
2. Le tre parti (L, U e I) sono state revisionate insieme e non una per una, perché accoppiate.
3. File fuori elenco: Program.cs (registrazioni); Services/RicordiGuide.cs («Esci» cancella il ricordo); Services/PrimaVolta.cs (una data
   calcolata una volta sola); Pages/Spese.razor e Pages/Budget.razor (via i primi passi); Shared/RiquadroCifra.razor (l'invito senza cifra);
   Shared/Icona.razor e Disegno.razor(.css) (icone e disegni della guida); Shared/BloccoLimiti.razor (metodo rimasto senza chiamanti);
   Shared/TestiSegna.cs (un metodo reso pubblico); Shared/PannelloSpesa.razor (il fuoco su «Segna una spesa» estratto per riusarlo);
   wwwroot/css/app.css (un commento). Nuovi: wwwroot/js/cornice.js e i servizi dell'intervista.
4. Le categorie «Bollette» e «Abbonamenti» della guida non esistono nell'app: usate «Casa» e «Svago».
5. Messaggi del capo, eseguiti: «Tieni il diff di Home stretto all'invito e ai primi passi tolti. Prima del tuo COMPLETATO porta nel tuo ramo main
   locale, dove avrò unito 63 e 64, e rilancia build e test lì. Se il merge tocca le stesse righe tue, valgono i ritocchi della 63 più il tuo invito.» e «In main
   locale ci sono ora tutti i ritocchi di 63 e 64 (d48568a, 1227 test verdi): puoi portarlo nel tuo ramo quando ti torna comodo, prima di chiudere. […]»
6. Scritto a memoria, da provare: in Chrome su Android l'indietro del telefono arriva al dialogo come un «cancel» senza tasto Esc. Chrome può anche saltare la voce
   di cronologia creata senza un tocco: tocca il caso dell'apertura automatica (passo 65.13).
7. §7 (live-testing, ui-critic) al capo, come da mandato.
8. Unità riaperta dal capo dopo l'unione (d75d686), con due messaggi di sessione del 23 dicembre 2026, eseguiti: i difetti 1-6 («La 65 è unita in main (d75d686). Lavora sul tuo stesso ramo, porta dentro
   main locale prima di chiudere. Nessun push, nessuna unione in main. […]») e i difetti 7-8 («Altri due difetti lievi della 65 da aggiungere alla stessa consegna. […] non aspettarli, chiudi pure appena sei pronto.»).
9. Nessuna prova automatica nuova per questi difetti: sono comportamenti del browser, e nel progetto non c'è uno strumento che li esegua.

PASSI PER LA PROVA NEL BROWSER. Ogni passo a 390 e a 1280 px; 65.1, 65.3, 65.5, 65.8, 65.10 e 65.11 anche nei tre aspetti (Luce, Sera, Colori). Giorni e importi
valgono per una prova fatta il 23 dicembre; in un altro giorno scegliere un giorno già passato al posto del 5 e del 10, e uno futuro al posto del 28.
Da 65.1 a 65.11 è un percorso solo, in uno spazio del tutto vuoto. 65.12-65.21 chiedono uno spazio vuoto nuovo dove è scritto; 65.22 uno con dati già scritti.
- 65.1 Entra nello spazio vuoto → l'intervista si apre da sola: «Ciao» col nome, un disegno, «Cominciamo», «Guardo prima in giro»; nessun «Indietro».
- 65.2 «Guardo prima in giro» → Home con un invito solo, «Partiamo insieme». Ricarica: l'intervista non si riapre da sola.
- 65.3 «Partiamo insieme», «Cominciamo» → «1 di 3», «Dove tieni i soldi che usi di più?». «Avanti» a vuoto → «Tocca dove li tieni.» col fuoco sul primo nome.
- 65.4 «Conto in banca», quanto 850, poi «Avanti» toccato due volte in fretta → «2 di 3», «Cosa esce ogni mese, di sicuro?» (non «3 di 3»). In «Quello che ho capito» c'è un conto solo, da 850,00 €.
- 65.5 «Affitto o mutuo», 600, giorno 5 → «Questo mese è già uscito?» con «Il 5 è già passato: finché non rispondi non la segno.»
- 65.6 Senza rispondere, «Avanti» → si resta lì, la domanda è evidenziata: «Il 5 è già passato: dimmi solo questo, oppure lasciala perdere.», col pulsante «Lascia perdere questa voce».
- 65.7 «Sì, già uscito» → «Allora non lo tolgo: riparto dal 5 gennaio.» Cambia in «No, non ancora» → «Allora lo tolgo da quello che puoi spendere.» In «Quello che ho capito» c'è un solo affitto.
- 65.8 «Telefono», 10, giorno 28 → nessuna domanda sul «già uscito». «Altro», «Palestra», 30, giorno 28 → compare in «Quello che ho capito»; «Togli questa voce» → sparisce.
- 65.9 Tocca la riga del conto in «Quello che ho capito» → «Correggi e torna dov'eri»; scrivi 900, «Conferma» → torna a «2 di 3»; il conto è ancora uno solo, da 900,00 €.
- 65.10 «Avanti» → «3 di 3», «Vuoi che ti aiuti anche con…?», col solo Stipendio e senza «Salta». Aprilo: «Arriva su Conto in banca». 1500, giorno 10, «Sì, già arrivato» →
  «Allora non lo aggiungo: riparto dal 10 gennaio.»; il saldo resta 900,00 €. «No, non ancora» → «Allora lo segno a fine mese.»
- 65.11 «Vediamo da dove parti» → «Ecco da dove parti»: «Puoi ancora spendere» 290,00 € (900 − 600 − 10), «Hai adesso» 900,00 €, «Devono ancora uscire» 610,00 €. «Vai alla Home» →
  la stessa cifra, nessun invito. In «Carte» un conto solo, principale; fra le spese che si ripetono un solo affitto e un solo telefono, nessuna palestra.
- 65.12 Lo stipendio che alza il saldo: si prova solo dal giorno dopo aver creato il conto. Spazio nuovo: scrivi il conto e chiudi con la X al terzo passo. Il giorno dopo
  «Riprendi», stipendio 1500 col giorno di oggi, «Sì, già arrivato» → «Allora lo aggiungo a quello che hai.», e il saldo del conto sale di 1500,00 €. Qui lo copre un test (`Uno_stipendio_arrivato_oggi_alza_il_saldo_della_carta`).
- 65.13 Spazio nuovo, su un telefono Android vero: apertura automatica, poi subito l'indietro del telefono → si chiude l'intervista, non l'app. Riaprila: da «2 di 3» l'indietro torna a «1 di 3»,
  da «1 di 3» al saluto, dal saluto chiude.
- 65.14 Spazio nuovo, col conto scritto: a «2 di 3» scrivi solo l'importo di una voce e premi Esc → si chiude; in Home la scheda «Riprendiamo da dove eri?» dice «Eri a «Cosa esce ogni mese, di sicuro?»».
  «Riprendi» → stesso passo, aprendo la voce l'importo c'è ancora, niente è doppio. Ripeti con la X → uguale, e il fuoco torna su «Riprendi». Ripeti ricaricando la pagina → uguale.
- 65.15 La X «Chiudi questa proposta» → la scheda sparisce e non torna ricaricando; il fuoco va a «Segna una spesa».
- 65.16 Spazio nuovo, col conto e una voce lasciata a metà: «Basta così» → «Ecco da dove parti», «Non ho segnato (nome): manca ancora una risposta.»; «Rispondi adesso» riporta a «2 di 3».
- 65.17 Spazio nuovo: «Salta» al primo passo, vai fino in fondo → «Per dirti quanto puoi spendere mi manca una cosa sola: quanto hai adesso.»; «Scrivi quanto hai» porta a «1 di 3». Con «Vai alla Home», l'invito è «Dimmi quanto hai adesso».
- 65.18 All'ultimo passo «Segna la prima spesa» → l'intervista si chiude e si apre «Segna una spesa»; chiuso quello, la Home risponde ai tocchi e l'indietro funziona come sempre.
- 65.19 A intervista aperta stacca la rete e scrivi una voce completa → «Non è stato possibile salvare: riprova fra un momento. Quello che hai scritto è ancora qui.» Riattiva la rete, «Avanti» → si va avanti, la voce c'è una volta sola.
- 65.20 Interrompi a metà, «Esci», entra con un altro account nello stesso browser → nessun «Riprendiamo»; nella memoria del browser `eton.intervista` non ha più i dati del primo.
- 65.21 Durante l'intervista guarda `eton.intervista` nella memoria del browser → di ciò che è già salvato non ci sono né nomi né importi.
- 65.22 Spazio con dati già scritti e nessun ricordo sul dispositivo → l'intervista non si apre da sola; con una carta di pagamento nessun invito, senza carte «Dimmi quanto hai adesso», che apre a «1 di 3».
- 65.23 Spazio condiviso dove un altro membro ha già «Affitto o mutuo» fra le spese che si ripetono → nella tua intervista la voce «Affitto o mutuo» è vuota, e la sua non cambia.
- 65.24 Tastiera: Tab e Maiusc+Tab restano dentro l'intervista e il fuoco si vede sempre. A 390×430 (tastiera del telefono aperta) «Avanti» si raggiunge.
- 65.25 «Spese» e «Budget» non mostrano più i primi passi. L'informativa nomina `eton.intervista`.
- 65.26 Punto 8: elemento di una collezione senza campi → «… ancora campi. Aggiungine.», con lo spazio fra le due frasi.
- 65.27 Punto 8: elimina una collezione, senza confermare → la domanda finisce con «Non si può annullare».
- 65.28 Punto 8: con la rete staccata elimina una nota, un elemento, una collezione e uno spazio → il fuoco va sull'errore, e un vecchio «Salvato.» non resta.

Passi per le correzioni del commit 749928e. Il primo va fatto per primo: se fallisce, gli altri non contano.
- 65.29 In ogni campo di testo dell'intervista (saldo, «Un altro nome», «Quanto», «Che cos'è», stipendio) scrivi un carattere alla volta, piano → il campo non si svuota e il cursore non salta.
- 65.30 «2 di 3», «Telefono», 45 in «Quanto», Esc senza uscire dal campo, «Riprendi», riapri «Telefono» → 45. Uguale per il saldo, «Un altro nome», «Altro» con «Che cos'è», lo stipendio.
- 65.31 Come 65.30 ma con l'indietro del telefono dal campo (torna alla domanda prima; poi «Avanti») → il testo c'è. Poi 60 in «Luce e gas», mai salvata, e ricarica col cursore nel campo → «Riprendi»: 60.
- 65.32 Voce già salvata a 10: scrivi 20 ed Esc dal campo → in «Quello che ho capito», riaprendo, 20,00 € e una riga sola.
- 65.33 A 375×812 e a 390×844, «Avanti» senza rispondere a «già uscito?» → «Lascia perdere questa voce» si vede intero sopra la barra.
- 65.34 «Guardo prima in giro» e «Vai alla Home» → il fuoco è sul pulsante da cui si era aperta, se c'è ancora, altrimenti su «Segna una spesa»; dopo l'apertura automatica può essere sul titolo della pagina. Mai sul body.
  Uguale con Esc dal saldo appena scritto, in uno spazio senza conti: quando la cifra compare, il fuoco non cade sul body.
- 65.35 Spazio vuoto, salta tutto → il riepilogo non dice «Quello che hai scritto è salvato.»; con una voce scritta e nessun conto lo dice.
- 65.36 Sottotitoli: voce chiusa «Tocca se ce l'hai»; aperta «Scrivi quanto e scegli che giorno»; «Altro» appena aggiunto «Scrivi che cos'è e quanto, e scegli che giorno»; stipendio «Arriva ogni mese, e lo segno io».
- 65.37 Da «2 di 3», Esc e subito «Riprendi» → resta «2 di 3», e poi l'indietro torna a «1 di 3». All'ultimo passo «Segna la prima spesa» → fuoco su «Quanto»; se è sul body, guardare se succede anche in un
  browser normale, a finestra visibile.
- 65.38 Rete staccata, voce nuova completa → errore sotto e nessuna spunta verde sulla riga. Riattiva la rete, «Avanti», torna indietro → la spunta c'è.

DECISIONI DELL'UTENTE QUI: nessuna

DA RATIFICARE:
- Chiudendo l'intervista (Esc, X), una risposta già completa si salva davvero, anche senza «Avanti»; una incompleta resta solo nel ricordo sul dispositivo. Consiglio: tenerlo, è il salvataggio immediato già scelto. Per annullarlo: togliere `FinisciDiScrivere()` da `Chiudi`, ma con Esc si perderebbe di nuovo il testo.
- Lo stipendio sta nel terzo passo, «Vuoi che ti aiuti anche con…?». Consiglio: tenerlo; la 66 vi aggiunge le sue due voci.
- «Sì, già uscito» riparte dal mese prossimo senza scrivere un movimento; lo scrive solo se il giorno viene dopo la data del saldo. «No» lo segna a fine mese, o domani se oggi è l'ultimo. Consiglio: tenerlo.
- «Luce e gas» e «Telefono» vanno in «Casa», «Abbonamenti» in «Svago». Consiglio: tenerlo, non esistono categorie più vicine.
- «Togli» compare per un conto solo se non è il principale e non ha niente sopra. Consiglio: tenerlo, evita di cancellare movimenti.
- L'intervista si apre da sola una volta sola, e solo su uno spazio del tutto vuoto. Consiglio: tenerlo.
- L'indietro del telefono torna alla domanda prima; Esc e X chiudono. Consiglio: tenerlo.
- Di una spesa che si ripete già partita, l'intervista corregge le volte future e non i movimenti già scritti. Consiglio: tenerlo.
- «Togli questa voce» elimina anche una regola scritta a mano, se non è ancora partita; svuotare un campo no. Consiglio: tenerlo, è un gesto esplicito.
- La X dell'invito non mostra un avviso né rimanda a «Ti aiuto io», che ancora non c'è. Consiglio: rivederlo con la 66.
- Frasi scritte qui perché la guida non le aveva: «Un momento…», «Non riesco a leggere i tuoi dati», «Riprova fra un momento.», «Scrivi che cos'è, per esempio Palestra.», «Scrivi quanto, per esempio 12,90.», «Scegli che giorno.» Consiglio: tenerle.

SEGNALAZIONI: nessuna

NOTE: intervista-persa-la-risposta-di-creazion-84e23b74 (solo su questo PC; ripete il secondo punto di `FUORI SCOPE`, si può ritirare), con-esc-la-finestra-guidata-si-ridisegna-01f926b4 (solo su questo PC)

COMMIT: bbe17f0 (punto 8), 56ce32d (intervista), e1ae99a (main locale nel ramo), 749928e (difetti trovati nel browser), f0a8594 (main locale nel ramo)
