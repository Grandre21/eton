UNITÀ: 48 — Il pannello della spesa: ultimi errori
CAPO: COORIDNATORE ETON

OBIETTIVO: segnando una spesa niente cambia di nascosto (data, carta) e da tastiera non ci si perde. Parole dell'utente
(2026-12-21, chat): «voglio che finiamo di sistemare i problemi che ci sono sul progetto».

FONTE: `handoff/prove-app-2026-12-22.md`: L1-L4 («Riprova dell'area spese»), F5 («Carte, budget, investimenti…»), G2 e G3
(«Pannelli a misura di telefono»).

COSA DEVE ESSERE VERO:
- L1: «Segna spesa» non propone mai una data futura che la persona non ha scelto in quel momento. Ricordare una data passata, per chi
  segna più scontrini di seguito, resta se oggi è voluto (verifica nel codice e nei test), purché la data si veda.
- L2: passando ad «A rate» con un fondo scelto, il pannello dice che a rate si paga solo con una carta e quale ha scelto.
- L3: «Salvata.» sparisce alla prima modifica successiva, in spesa e ricorrente.
- L4: se l'ultima rata è diversa, il pannello e l'avviso dopo il salvataggio lo dicono con l'importo.
- F5: partendo da una carta e passando a «Entrata», una riga dice che l'entrata non cambia il saldo della carta. Tornando a
  «Spesa» la carta di partenza è di nuovo scelta.
- G2: chiuso con Esc il riquadro degli spiccioli, il fuoco va dove va dopo gli altri modi di chiuderlo («Segna una spesa»).
- G3: salvata con Invio una spesa senza spiccioli, il fuoco torna sul pulsante che ha aperto il pannello, o su uno che esiste.

PERIMETRO: `Shared/PannelloSpesa.razor`, `Shared/SegnaSpesa.cs`, `Shared/PaginaRegistro.cs`, `Services/SegnaVeloce.cs`,
`Services/DopoSegna.cs`, `Services/Testi.cs`, `Services/CalcoliRicorrenti.cs`, `Pages/Spes*.razor*`, `Pages/RicorrenteEdit.razor`, `Pages/Home.razor` · test in
`Eton.Tests/` · `handoff/48-pannello-spesa/`. Un file fuori elenco che serve davvero va dichiarato in `SCOSTAMENTI`.
NON TOCCARE: `Pages/Budget.razor`, `Pages/Profile.razor`, gli altri `Shared/Pannello*`, `Shared/ConfermaAzione.razor`, `Shared/SchedaCarta*`,
`wwwroot/css/app.css`, `wwwroot/js/pannelli.js` (li tocca la 46); note, collezioni, `Shared/PaginaEditor.cs` (li tocca la 47): sono vive insieme a
te. `supabase/`, `docs/`, `Program.cs`, `handoff/direzione-visiva/`, `handoff/PIANO.md`, `handoff/CODA.md`. Nessuna dipendenza, nessuna migration, nessuna
direzione grafica nuova. Non scrivere nel database di produzione.

STATO: unità 30-45 unite su main, 958 test verdi; 46 e 47 in corso.

GATE: `mcp__synapse__test` verde. La build la lancia solo la tua sessione, non gli implementer. §7: lo fa il capo nel
browser subito dopo, sul database locale; i punti da provare in `SCOSTAMENTI` come NON VERIFICABILE.
BUDGET: 600 k tok_eq
RESOCONTO IN: G:\Sviluppo\Eton\.unita\48-pannello-spesa\handoff\48-pannello-spesa\resoconto.md
PARTI COMUNI: prima di cominciare, e di nuovo dopo ogni compaction, leggi per intero con Read
C:\Users\Andre!\.claude\architettura-sessioni\cartella-unita.md. La sua sezione «Le parti comuni del
mandato» — la domanda al capo, il lavoro nuovo, la forma del resoconto — vale come scritta in
questo mandato, e non è facoltativa.
