UNITÀ: 64 — ESITO: FATTO

I sei punti sono scritti nel codice e coperti dai test dove sono calcoli. **Nulla è stato visto in un browser né provato su un database**: il §7 è del capo, coi passi in SCOSTAMENTI.

TOCCATI:
- Eton.Tests/CalcoliCarteTests.cs → +30/−0
- Eton.Tests/CalcoliObiettivoTests.cs → +80/−0
- Pages/Budget.razor → +16/−6
- Pages/Budget.razor.css → +8/−1
- Services/CalcoliCarte.cs → +13/−0
- Services/CalcoliObiettivo.cs → +47/−0
- Shared/CampiObiettivo.razor → +49/−0 (nuovo)
- Shared/PannelloCarta.razor → +58/−7
- Shared/PannelloTrasferimento.razor → +84/−2
- Shared/PannelloTrasferimento.razor.css → +4/−0 (nuovo)
- Shared/SchedaCarta.razor → +2/−2
- handoff/64-obiettivi-da-parte/brief-implementer-1.md, -2.md, -3.md (nuovi)
- Seguito del 2026-12-23, chiesto dal capo dopo l'unione di 63 e 64 (brief-implementer-4.md, nuovo): Pages/Budget.razor → +15/−3, Pages/Budget.razor.css → +3/−0, Shared/SchedaCarta.razor → +1/−1
- Seguito del 2026-12-23, dopo la prova nel browser (brief-implementer-5.md, nuovo): Shared/PannelloCarta.razor → +7/−6, Shared/PannelloTrasferimento.razor → +16/−6, wwwroot/css/app.css → +3/−0 (una regola nuova, `.bloccato`, permessa dal capo)

REVIEW:

    review: brief 1 e 2 — test, poi obiettivi, «Qualcosa di nuovo», ritocchi a «Carte»
      bug-hunter      RILIEVI: 5
      conformity      RILIEVI: 3
      threat-hunter   RILIEVI: 0
      backend-expert  RILIEVI: 3
                      NON VERIFICABILE — per live-testing/ui-critic: con la riscrittura del terzo rilievo, che «Non lo so» torni selezionato quando `Entro` passa da una data a null.
      test rosso      CalcoliObiettivoTests.Un_valore_sbagliato_ha_la_sua_frase: Eton.Tests/CalcoliObiettivoTests.cs:63:38  error CS0117: 'CalcoliObiettivo' does not contain a definition for 'ErroreImporto'
      test rosso      CalcoliObiettivoTests.I_mesi_da_scegliere_partono_dal_prossimo_e_tengono_quello_gia_scelto: Eton.Tests/CalcoliObiettivoTests.cs:83:37  error CS0117: 'CalcoliObiettivo' does not contain a definition for 'Mesi'
      test rosso      CalcoliObiettivoTests.Il_traguardo_dice_la_cifra_e_il_mese: Eton.Tests/CalcoliObiettivoTests.cs:106:38  error CS0117: 'CalcoliObiettivo' does not contain a definition for 'Traguardo'
      test rosso      CalcoliObiettivoTests.A_che_punto_lo_dice_con_calma: Eton.Tests/CalcoliObiettivoTests.cs:117:38  error CS0117: 'CalcoliObiettivo' does not contain a definition for 'AChePunto'
      test rosso      CalcoliObiettivoTests.La_quota_sta_fra_zero_e_cento: Eton.Tests/CalcoliObiettivoTests.cs:135:49  error CS0117: 'CalcoliObiettivo' does not contain a definition for 'Quota'
      test rosso      CalcoliCarteTests.Il_salvadanaio_nuovo_nasce_nella_carta_da_cui_si_prendono_i_soldi: Eton.Tests/CalcoliCarteTests.cs:1412:45  error CS0117: 'CalcoliCarte' does not contain a definition for 'MadrePerNuovo'
      checker         VERDETTI: fondati 7 · infondati 0 · fuori scope 1 · non verificabili 0
                      ROSSO: confermati 6 · non confermati 0 · non verificabili 0

    review: brief 3 — correzioni dopo la revisione
      bug-hunter      RILIEVI: 0
      conformity      RILIEVI: 0
                      NON VERIFICABILE — per live-testing/ui-critic: in `Shared\PannelloCarta.razor:23` il nome passa a `readonly`. Va visto se, dopo l'errore, il nome bloccato si distingue da un campo modificabile, e se i campi spenti di `:35`, `:47`, `:65` e `:76` si leggono come spenti.
      threat-hunter   RILIEVI: 0
      backend-expert  non lanciato — 3 files changed, 67 insertions(+), 34 deletions(-)
                      · 0 create mode · 0 dichiarazioni/endpoint
      checker         VERDETTI: risolti 8 · non risolti 0 · non verificabili 0

    review: brief 4 — «Segna una spesa» nel corpo di «Carte» e `data-segna`
      bug-hunter      RILIEVI: 0
      threat-hunter   RILIEVI: 0
      conformity      non lanciato — 3 files changed, 19 insertions(+), 4 deletions(-)
      backend-expert  non lanciato — 3 files changed, 19 insertions(+), 4 deletions(-)
                      · 0 create mode · 0 dichiarazioni/endpoint
      checker         nessuna istruttoria

    review: brief 5 — quattro ritocchi dopo la prova nel browser
      bug-hunter      RILIEVI: 0
                      NON VERIFICABILE — per live-testing/ui-critic: che i cinque campi bloccati abbiano davvero lo stesso aspetto, in particolare il campo data e i `select` disabilitati.
      conformity      RILIEVI: 0
                      NON VERIFICABILE — per live-testing/ui-critic: se `.bloccato` rende davvero uguali `input` readonly, `select` e `date` disabilitati, soprattutto su iOS, e se l'opzione accorciata entra in 390 px.
      threat-hunter   RILIEVI: 0
      backend-expert  non lanciato — 3 files changed, 26 insertions(+), 12 deletions(-)
                      · 0 create mode · 0 dichiarazioni/endpoint
      checker         nessuna istruttoria

CONTRATTI:
- `public async Task<bool> AggiornaObiettivoAsync(Guid cartaId, decimal? obiettivo, DateTime? entro)` — Services/CarteRepository.cs:243 (della 62, invariata, usata dai due pannelli)
- `public static StatoObiettivo? Stato(Card carta, decimal saldo, DateTime oggi)` — Services/CalcoliObiettivo.cs:12 (della 62, invariata; le frasi nuove la usano e non ricalcolano)
- `public static string? ErroreImporto(string importo, DateTime? entro)` — Services/CalcoliObiettivo.cs:29
- `public static decimal? Leggi(string importo)` — Services/CalcoliObiettivo.cs:34
- `public static IReadOnlyList<DateTime> Mesi(DateTime oggi, DateTime? attuale)` — Services/CalcoliObiettivo.cs:38
- `public static string? Traguardo(Card carta)` — Services/CalcoliObiettivo.cs:51
- `public static string? AChePunto(Card carta, decimal saldo, DateTime oggi)` — Services/CalcoliObiettivo.cs:60
- `public static int Quota(decimal obiettivo, decimal saldo)` — Services/CalcoliObiettivo.cs:72
- `public static VoceCarta? MadrePerNuovo(IReadOnlyList<VoceCarta> voci, Guid? da)` — Services/CalcoliCarte.cs:350
- `public static bool NomeValido(string nome)` — Services/CalcoliCarte.cs:545

ADJUDICA:
- bug-hunter BH1: fondato → corretto — salvadanaio creato e obiettivo no: si poteva scegliere una data prima del suo inizio senza avviso — `verso = nuova.Id.ToString();` — verificato: risolto — Shared/PannelloTrasferimento.razor:291
- bug-hunter BH2: fondato → corretto — frase con la madre sbagliata, pulsante che restava spento — `(verso != Nuovo || NuovoValido)` — verificato: risolto — Shared/PannelloTrasferimento.razor:177
- bug-hunter BH3: fondato → corretto — obiettivo scritto e spostamento fallito: la pagina non rileggeva — `await OnSalvato.InvokeAsync();` — verificato: risolto — Shared/PannelloTrasferimento.razor:307
- bug-hunter BH4: fondato → corretto — il nuovo salvadanaio poteva essere origine e destinazione — `@if (da != "" && da == verso)` — verificato: risolto — Shared/PannelloTrasferimento.razor:62
- bug-hunter BH5: fondato → corretto — il secondo «Crea» scartava in silenzio i campi cambiati — `readonly="@(creata is not null)"` — verificato: risolto — Shared/PannelloCarta.razor:23
- conformity CF1: fondato → corretto — mancava il ramo del rifiuto del database con rilettura — `catch (PostgrestException ex) when (CalcoliCarte.RifiutoDelleRegole(ex.Content))` — verificato: risolto — Shared/PannelloTrasferimento.razor:265
- conformity CF2: fuori scope — «Giugno 2027» si scrive già in `EtichettaMese`, privata in Pages/Spese.razor (della 63) — `return $"{char.ToUpperInvariant(nome[0])}{nome[1..]} {data.Year}";`
- conformity CF3: fondato → corretto — regola del nome (1-40) copiata — `public static bool NomeValido(string nome) => nome.Trim().Length is > 0 and <= 40;` — verificato: risolto — Services/CalcoliCarte.cs:545
- backend-expert BE1: fuori scope — TIPO struttura: creare il salvadanaio con l'obiettivo in una scrittura sola chiede una migration — `if (CalcoliObiettivo.Leggi(obiettivo) is { } cifra)`
- backend-expert BE2: fondato → corretto — `Salva` faceva due lavori — `if (verso == Nuovo && !await CreaIlNuovo(autore)) return;` — verificato: risolto — Shared/PannelloTrasferimento.razor:251
- backend-expert BE3: fondato → non corretto (bassa) — `@bind:format` accorcerebbe il select dei mesi, ma nel progetto non è mai usato e il ritorno a «Non lo so» non era provato: tenuta la forma esplicita — `<select @bind:get="Valore(Entro)" @bind:set="CambiaEntro">`

FUORI SCOPE:
- Creazione e obiettivo sono due scritture, perché `goal_amount` e `goal_on` non hanno il permesso di inserimento (supabase/migrations/20261222300000_obiettivi_da_parte.sql:87-88). Se cade la rete fra le due, il salvadanaio nasce senza obiettivo e un messaggio lo dice. Per farne una sola servono una migration (il solo `grant insert` sulle due colonne) e un ritocco a `Card.cs` e `CreaAsync`.
- `EtichettaMese` di Pages/Spese.razor da spostare in `CalcoliSpese`, a 63 chiusa.
- Se dopo la creazione anche la rilettura delle carte fallisce, in «Sposta soldi» il pulsante resta acceso senza una destinazione visibile (lo spostamento andrebbe comunque al salvadanaio giusto). Servono due guasti di fila.
- La scheda di un fondo non elenca gli spostamenti automatici che ne partono: si vedono e si modificano dalla scheda della carta di arrivo.

GATE: mcp__synapse__test root=G:\Sviluppo\Eton\.claude\worktrees\62-dati-entrate-obiettivi-7662eb → test: 0 failed, 1222 passed, 0 skipped
(dopo il brief 5, sul ramo portato a d1a48d9; stesso esito dopo il brief 4; prima dell'unione erano 1206)

SCOSTAMENTI:
- Punto 6, «Altro» del fondo (buoni pasto). «Controlla il saldo» manca **per un motivo**: il saldo di quella carta è quello del fondo, e il database rifiuta di allinearlo (`check_card_transfer`, 20261219300000_allinea_saldo.sql; `CalcoliCarte.MotivoAllineamentoBloccato`). Non aggiunto; il motivo è ora nel commento. «Spostamento automatico» mancava **senza motivo**: il database rifiuta un fondo solo come carta di arrivo (20261219100000_passaggi_ricorrenti.sql:134-144). Aggiunto, solo se il fondo ha una carta non archiviata.
- Togliere un obiettivo quando il salvadanaio cambia tipo lo fa già il trigger `handle_card_goal`: nessun codice.
- Il giro di soli test è stato lanciato dalla sessione, non dall'`implementer` (build parallele vietate in questo progetto).
- `mcp__synapse__diagnostics` e `impact` riportano un «workspace error» di MSBuild su `Microsoft.Extensions.Validation` 10.0.10 (messaggio troncato), presente già prima delle modifiche; build e test passano.
- `coverage`, `live-testing` e `ui-critic` non lanciati: spettano al capo.
- Nessuna domanda al capo.
- Brief 4, in più rispetto alla richiesta: nella pagina senza carte «Segna una spesa» non si mostra, né in testata né nel corpo, perché lì il pulsante pieno è già «Aggiungi una carta o un salvadanaio»; così fa anche la pagina approvata (docs/direzione-visiva.html:1359-1360). Prima in testata c'era, da 900px.
- Brief 4, `data-segna` anche sui «Segna una spesa» delle schede (carta e fondo), non solo in testata e nel corpo.
- Brief 4, limite noto: aprendo il pannello durante il caricamento in uno spazio senza carte, a lettura finita il pulsante sparisce e alla chiusura il fuoco non ha dove tornare. Finestra molto stretta, non corretto.
- Variabili di stile tolte dalla 63 (58e5556): nessun css o razor le usa più. Restano senza definizione nei css solo `--alto-visibile` e `--tastiera`, che non sono fra quelle tolte.
- `mcp__synapse__diagnostics` ha dato 0 errori su un tag rotto (`<aclass`), poi visto dalla build e corretto: qui fa fede solo la build.
- Brief 5, punto 1: la voce ora è «Conto, carta o contanti: ci pago». La pagina approvata (docs/direzione-visiva.html:2443) ha ancora la frase lunga: `docs/` non è nel mio perimetro.
- Brief 5, punto 4: in «Sposta soldi» la carta scelta in «Prendili da» non compare in «Mettili in»; se era lei la destinazione, la scelta si svuota e sotto c'è «Scegli dove metterli.», senza rosso. Non se ne propone un'altra: i soldi andrebbero dove la persona non ha detto.
- Visti e non corretti, fuori dalla richiesta: `Shared/PannelloPassaggio.razor:58-60` ha ancora «Scegli due carte diverse.» coi suoi due menu; il nome già usato in «Nuova carta» (`Shared/PannelloCarta.razor`) non ha `aria-invalid`; in «Sposta soldi», se la destinazione sparisce dall'elenco a pannello aperto (rilettura fallita, carta nascosta da altri), nessuna tessera è scelta ma il pulsante resta acceso (c'era già prima).

**Passi per riprovare il brief 5** (a 390 px)
a. «Aggiungi una carta o un salvadanaio»: «Che cos'è» mostra per intero «Conto, carta o contanti: ci pago».
b. Lì, tipo «Un salvadanaio», nome e cifra in «Quanto ti serve», con la sola PATCH su `cards` bloccata in rete: dopo «Crea» i cinque campi (nome, «Che cos'è», «Dentro quale carta», «Quanto c'è adesso?», «Alla data») hanno lo stesso fondo spento e lo stesso testo tenue, leggibile, in Luce, Sera e Colori. «Quanto ti serve» ed «Entro quando» restano normali.
c. «Sposta soldi» → «Qualcosa di nuovo», col nome di un salvadanaio già tuo: il campo ha il bordo d'errore e `aria-invalid="true"`, e `aria-describedby` porta alla frase sotto. Cambiando nome spariscono tutti e tre.
d. «Sposta soldi» dalla scheda di una carta, poi in «Prendili da» scegli la stessa carta di «Mettili in»: la sua tessera sparisce, nessuna è scelta, si legge «Scegli dove metterli.» e il pulsante è spento. Scegli una tessera: la frase sparisce e, con una cifra, il pulsante si accende. Rimetti «Da fuori»: la tessera torna.

**Passi per la prova nel browser** (dati di prova su uno spazio di sviluppo con un conto principale, un fondo con carta e almeno 200 € sul conto). I passi 1-12 a 390 px, aspetto Colori; poi il passo 13.
1. «Carte»: c'è un solo pulsante pieno, «Segna una spesa», a tutta larghezza sotto le voci di navigazione; da 900px sta invece in testata e quello del corpo sparisce. Aprilo e chiudilo con Esc: il fuoco torna lì. In uno spazio senza carte non c'è, e il pulsante pieno è «Aggiungi una carta o un salvadanaio». Dentro le schede, «Segna una spesa» e «Sposta soldi» sono secondari. «In <spazio>» ha dietro la striscia di sfondo.
2. Nuova carta → «Un salvadanaio»: compaiono «Quanto ti serve» ed «Entro quando», facoltativi. Scegliendo un'altra voce spariscono.
3. Scrivi `abc` in «Quanto ti serve»: la frase d'errore è sotto quel campo, il pulsante è spento, nome e saldo restano. Svuota il campo e scegli «Giugno 2027»: «Con una data serve anche la cifra: scrivila, oppure scegli «Non lo so» qui sotto.»
4. Salva «Prova A», saldo 0, 600, Giugno 2027 (**salvataggio di un obiettivo**): la riga dice «di 600,00 €, entro giugno 2027», barra vuota, «Mancano 600,00 €: servirebbero 100,00 € al mese.» (cifra valida fino al 30/12/2026). Ricarica la pagina: è uguale.
5. «Modifica» su «Prova A»: i campi portano 600 e Giugno 2027. Metti «Non lo so» e salva: «di 600,00 €» e «Mancano 600,00 €.»
6. «Modifica»: svuota la cifra con «Non lo so» e salva (**rimozione dell'obiettivo**): la riga torna «salvadanaio», senza barra né frase. Ricarica: resta così. Riapri «Modifica»: i due campi sono vuoti.
7. «Modifica»: cambia insieme il nome in «Prova B» e la cifra in 100; salva: valgono entrambi, nessun avviso di conflitto. Riapri subito e rinomina ancora: nessun falso «Qualcuno l'ha appena cambiato».
8. Sposta 100 € su «Prova B»: barra piena, «Ci sei: c'è tutto quello che ti serve.» Con la cifra 300: un terzo di barra, «Mancano 200,00 €.»
9. Data passata: non si può scegliere dall'interfaccia. Solo se il database di sviluppo si può scrivere, metti `goal_on` a un mese fa: «Mancano … . La data scelta è passata: se vuoi, cambiala da «Modifica».», e in «Modifica» quel mese è ancora fra le scelte. Altrimenti lo coprono i test.
10. «Sposta soldi» dal conto: ultima scelta di «Mettili in» è «+ Qualcosa di nuovo», su una riga sola a tutta larghezza. Sceglila: nome, i due campi e «Nasce come salvadanaio dentro «<conto>». Qui lo segni soltanto: in banca i soldi li sposti tu.» Col nome di un salvadanaio esistente: «Hai già … con questo nome». Con «Vacanze prova», 600, Giugno 2027 e 150 €: il pannello si chiude, il salvadanaio nasce dentro il conto con 150 €, barra a un quarto, «Mancano 450,00 €: servirebbero 75,00 € al mese.», il conto scende di 150 €.
11. Errore a metà (facoltativo, bloccando in rete la sola PATCH su `cards`): «Il salvadanaio c'è, ma quanto ti serve non è stato salvato…», la destinazione è già il salvadanaio nuovo; premendo di nuovo i soldi si spostano e non nasce un doppione. Lo stesso da «Nuova carta»: nome, tipo, carta, saldo e data sono bloccati; guardare se **si vede** che sono bloccati.
12. Fondo → «Altro»: c'è «Spostamento automatico», che apre il pannello con quel fondo in «Prendili da»; chiudendo, il fuoco torna sul pulsante. «Controlla il saldo» non c'è.
13. A 1280 px: le schede sono su due colonne, a 24 px (`gap` di `.griglia-carte`; a 390 px resta 16). Ripeti a colpo d'occhio i passi 1, 4 e 10 nei tre aspetti Luce, Sera e Colori, a 390 e a 1280 px: frase e barra leggibili, nessun testo tagliato nella riga del salvadanaio.
14. Tastiera sul pannello «Sposta soldi» con «Qualcosa di nuovo»: Tab e Maiusc+Tab passano da tutti i campi, le frecce cambiano destinazione, il fuoco si vede sempre.
15. Pulizia: elimina «Prova B» e «Vacanze prova».

DECISIONI DELL'UTENTE QUI: nessuna

DA RATIFICARE:
- «Entro quando» si sceglie per mese (i prossimi 36), non per giorno, come nella pagina approvata; si intende la fine del mese. Raccomandazione: tenere. Si annulla cambiando `CampiObiettivo.razor`.
- «Qualcosa di nuovo» crea sempre un salvadanaio, dentro la carta da cui si prendono i soldi (se non può, dentro la principale); non chiede dove. Raccomandazione: tenere, è un passaggio in meno e si cambia da «Modifica».
- Il salvadanaio nuovo parte da zero alla data dello spostamento, mai dopo oggi, altrimenti lo spostamento non conterebbe. Raccomandazione: tenere.

SEGNALAZIONI: nessuna

NOTE: nessuna — ciò che non è ovvio è già scritto nei commenti del codice o nel tuo resoconto.
NOTE (brief 4): mcp-synapse-diagnostics-pu-dare-0-errori-7229aec0 (solo su questo PC)
NOTE (brief 5): nessuna — i due fatti non ovvi sono già commentati nel CSS e nel codice

COMMIT: 09917e69b71cc2aba2eda77e3a26244ec5a05abc, poi 84fe664f35b1d354adfdf70720dba64d389a2ab3 (brief 4) e 2f59a38afd041857ecbf128db8af0a8adc8faa56 (brief 5)
