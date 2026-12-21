UNITÀ: 30 — ESITO: FATTO

COSA È CAMBIATO
- Home → fondo: si arriva ancora alla pagina della ricorrente (causa del mandato confermata), dove il blocco del fondo ora sta
  in cima e si apre con «Segna una spesa», che apre il pannello col fondo già scelto.
- «Carte e budget»: «Segna una spesa» è il pulsante principale di ogni carta e fondo, e le azioni stanno in cima alla scheda.
  Accanto «Trasferisci» e «Allinea saldo»; dietro «Altro» il resto: passaggio automatico, tutti i movimenti, «Vedi tutte» del
  fondo, «Gestisci». Nelle sezioni il comando non c'è.
- «+ Segna spesa» fisso in tutte le pagine dell'area spese; nella pagina di un fondo preseleziona quel fondo.

TOCCATI:
- Eton.Tests/SegnaSpesaTests.cs → +34/−0
- Layout/MainLayout.razor → +11/−7
- Layout/MainLayout.razor.css (nuovo) → +5/−0
- Pages/Budget.razor → +21/−13
- Pages/RicorrenteEdit.razor → +108/−70 (in gran parte la sezione del fondo spostata)
- Pages/Ricorrenti.razor → +51/−9
- Pages/SpeseTabella.razor → +34/−4
- Shared/SchedaCarta.razor → +35/−27
- Shared/SegnaSpesa.cs → +14/−3

REVIEW:

    review: 1 e 2 — test, comando su carte e fondi, tasto fisso
      bug-hunter      RILIEVI: 1
                      NON VERIFICABILE — per live-testing/ui-critic: resa del tasto fisso a ≥900px nelle pagine dell'area spese (posizione, `bottom: var(--s5)`, padding in fondo alla pagina) e disposizione dei pulsanti «Altro» nelle schede.
      conformity      RILIEVI: 2
                      NON VERIFICABILE — per live-testing/ui-critic: resa del tasto fisso a 900px o più nelle pagine dell'area spese diverse da Home e Spese (posizione `right/bottom` e padding in fondo con `con-tasto-largo`), e a capo della riga `bf-azioni` con «Altro» aperto su telefono.
      threat-hunter   RILIEVI: 0
      backend-expert  RILIEVI: 2
                      NON VERIFICABILE — per live-testing/ui-critic: da 900px, nelle pagine dell'area spese diverse da Home e Spese, il tasto fisso a `right/bottom: var(--s5)` (Layout\MainLayout.razor.css) e il `padding-bottom: calc(56px + var(--s7))` di `.app-layout.con-tasto-largo`: che il tasto non copra l'ultima riga né altri elementi fissi, e che la regola di componente prevalga su `.tasto-segna { display: none; }` di wwwroot\css\app.css:3068.
      test rosso      Il_tasto_fisso_c_e_in_Home_e_in_tutta_l_area_spese: Eton.Tests/SegnaSpesaTests.cs:68:44  error CS0117: 'SegnaSpesa' does not contain a definition for 'TastoIn' [Eton.Tests]
      test rosso      Il_fondo_della_pagina_vale_solo_sulla_sua_pagina: Eton.Tests/SegnaSpesaTests.cs:77:27  error CS1061: 'SegnaSpesa' does not contain a definition for 'FondoIn' and no accessible extension method 'FondoIn' accepting a first argument of type 'SegnaSpesa' could be found
      checker         VERDETTI: fondati 1 · infondati 0 · fuori scope 2 · non verificabili 0
                      ROSSO: confermati 2 · non confermati 0 · non verificabili 0

    review: 3 — correzione di BH1 in Ricorrenti
      checker         VERDETTI: risolti 1 · non risolti 0 · non verificabili 0
      bug-hunter      RILIEVI: 0
      threat-hunter   RILIEVI: 0
      conformity      RILIEVI: 0
      backend-expert  non lanciato — cumulativo 9 files changed, 280 insertions(+), 121 deletions(-) → 9 files changed, 313 insertions(+), 133 deletions(-)
                      · nessun create mode in più · 0 dichiarazioni/endpoint

    review: 4 — SpeseTabella
      review: nessuna — commenti: Pages/SpeseTabella.razor

    ui-critic         non lanciato — il §7 è della sessione con l'utente (vedi SCOSTAMENTI)

CONTRATTI:
- Shared/SegnaSpesa.cs:44 — `public void Apri(ElementReference? invocante, string? categoria = null, Guid? fondo = null, Guid? carta = null)` (invariata)
- Aggiunte: :16 `public static bool TastoIn(string percorso)` · :20 `public Guid? FondoDellaPagina { get; set; }` · :23 `public Guid? FondoIn(string percorso)`

ADJUDICA:
- bug-hunter BH1: fondato → corretto — segnando una spesa da Ricorrenti la pagina mostrava per un attimo «Ancora nessuna spesa ricorrente qui» e riapriva o richiudeva i blocchi — `if (attivo.Id != spazioLetto)`
  verificato: risolto — Pages/Ricorrenti.razor:217
- conformity CC1: fuori scope — aggancio all'avviso «spesa segnata» uguale in più pagine: è il pattern esistente, prescritto dal brief — `if (esito.SpazioId != spazioMostrato) return;`
- conformity CC2: fuori scope — il commento di wwwroot/css/app.css:2990 dice ancora «solo sotto 900px», ma `wwwroot/` non è nel perimetro — `/* Il tasto fisso, solo sotto 900px`
- backend-expert BE1: fondato → non corretto — SpeseTabella tiene due segnali per la stessa rilettura (`rileggo`, `rileggendo`); unificarli è un rifacimento di una pagina fuori perimetro. `bug-hunter` non ci trova letture perse; riallineati i soli commenti — `await RileggiInCoda();`
- backend-expert BE2: fuori scope — `TIPO: progetto`, stesso fatto di CC1: spostare l'aggancio in `PaginaRegistro`

FUORI SCOPE:
- BE1: un solo segnale di rilettura in SpeseTabella, come in Spese.
- BE2/CC1: l'aggancio a «spesa segnata» in `Shared/PaginaRegistro.cs`, circa 40 righe in meno (stima del revisore).
- CC2: una riga di commento in app.css.
- Già presente prima, visto leggendo il pannello: se si salva prima che carte e fondi siano letti, o se quella lettura fallisce al
  primo uso, «Pagata con» non compare e la spesa si segna senza fondo né carta, senza avviso (`CampoPagataConVisibile` in
  Shared/PannelloSpesa.razor). Ora che si parte dal fondo pesa di più: conviene bloccare «Salva» o avvisare.
- Un fondo senza ancora una ricarica in «Carte e budget» resta una frase senza comandi, com'era; il comando c'è nella sua pagina.

GATE: mcp__synapse__test root=G:\Sviluppo\Eton\.unita\30-segna-dalla-carta → test: 0 failed, 739 passed, 0 skipped — 12.4s (725 di main più 14 nuovi)

SCOSTAMENTI:
- File fuori perimetro: `Pages/Ricorrenti.razor` e `Pages/SpeseTabella.razor`. Il tasto fisso ora c'è anche lì, e senza rilettura
  la spesa appena segnata non comparirebbe e i «rimasti» dei fondi resterebbero vecchi.
- «Allinea saldo» non c'è sui fondi: non c'era prima, e non è stato aggiunto.
- §7 non eseguito, come da mandato: né `live-testing` né `ui-critic`. Resa e uso sono NON VERIFICABILI in questa unità.
  Da provare con l'utente:
  1. Home → un fondo: «Segna una spesa» si vede senza scorrere e il pannello ha il fondo in «Pagata con».
  2. Da quella pagina, dopo aver salvato una spesa, «restano X €» si aggiorna e le modifiche non salvate del modulo restano.
  3. Carte e budget, su telefono: i pulsanti vanno a capo bene, anche con «Altro» aperto; carta e fondo giusti nel pannello.
  4. Una carta con «Spiccioli verso»: la domanda compare ancora dopo il salvataggio.
  5. Da 900px in su, Ricorrenti, Categorie, Carte e budget, Vista tabella e le pagine di modifica: il tasto in basso a destra
     non copre l'ultima riga né «Salva».
  6. Ricorrenti e Vista tabella mostrano la spesa segnata dal tasto fisso senza ricaricare.
  7. Tastiera: Tab fino ad «Altro», apertura, e ritorno del fuoco al pulsante alla chiusura del pannello.
- `mcp__synapse__diagnostics` inutilizzabile per l'implementer nel worktree (riferimenti Blazor non risolti): la verifica è la build dei test.
- Ramo non pubblicato in remoto: l'unione è del capo.

DECISIONI DELL'UTENTE QUI: nessuna

DA RATIFICARE:
- Le azioni stanno in cima alla scheda di carte e fondi, prima dei movimenti (la guida le mette dopo). Raccomandazione: tenerle in cima, altrimenti con molti movimenti il comando finisce in fondo. Annullare: spostare il blocco `bf-azioni` in SchedaCarta e in Budget.
- Il tasto fisso c'è anche su schermo largo, nelle pagine senza il pulsante in testata (la guida lo vuole solo sotto 900px). Raccomandazione: tenerlo, o al computer quelle pagine restano senza comando. Annullare: togliere `Layout/MainLayout.razor.css`.
- Il pulsante dice «Segna una spesa» e basta, non più «dal fondo» o «con la carta». Raccomandazione: tenerlo, la scheda dice già quale. Annullare: ripristinare i due testi.
- Nella pagina della ricorrente il blocco del fondo sta prima del modulo. Raccomandazione: tenerlo, è ciò per cui si arriva dalla Home. Annullare: riportarlo sotto «Salva».

SEGNALAZIONI: nessuna

NOTE: leggi-non-deve-svuotare-i-campi-a-ogni-r-974f2047 (salvata solo su questo PC)

COMMIT: 4c17ae7
