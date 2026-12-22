UNITÀ: 46 — Carte e investimenti: niente che sparisce, niente di tagliato
CAPO: COORIDNATORE ETON

OBIETTIVO: ciò che si registra su carte e investimenti si ritrova, si annulla e non cancella altro in silenzio; i pannelli
si leggono interi. Parole dell'utente (2026-12-21, chat): «voglio che finiamo di sistemare i problemi che ci sono sul progetto».

FONTE: `handoff/prove-app-2026-12-22.md`, sezioni «Carte, budget, investimenti…» (codici F) e «Pannelli a misura di telefono»
(codici G).

COSA DEVE ESSERE VERO:
- F1: un trasferimento con data precedente all'inizio di una o di entrambe le carte lo dice prima di salvare (quale saldo non
  cambia e perché) e, una volta salvato, si vede nello storico delle carte e si può annullare. Vale anche per quelli già salvati. Le
  regole dei saldi non cambiano.
- F2: un passaggio automatico appena creato si modifica al primo colpo, anche se la creazione ha già segnato un movimento. L'avviso
  di conflitto resta quando qualcun altro l'ha cambiato davvero.
- F3: «Aggiorna il valore» con una data più vecchia di quella registrata avvisa prima di salvare che prende il posto del valore
  più recente, dicendo quale. Resta possibile, perché serve a correggere una data sbagliata.
- F4: Profilo a 390×844 e 360×740: la conferma di «Elimina l'account» si apre coi due pulsanti in vista, sopra la barra in basso.
- F6: creando o rinominando una carta con il nome di un'altra carta attiva della stessa persona (maiuscole e spazi a parte), l'app
  chiede un nome diverso. Le carte già uguali continuano a funzionare e si possono modificare in tutto il resto.
- F7: la conferma per annullare un trasferimento non usa «Annulla» con due significati.
- F8: il riepilogo finale dei Primi passi distingue entrate da uscite, come già fa l'elenco del passo 2.
- G1: nei tre pannelli la prima riga della spiegazione si legge intera.
- G5: il bordo del fuoco si vede intero ai lati in tutti gli otto pannelli, senza restringere i campi in modo visibile.
- G6: un campo raggiunto a ritroso si porta in vista con la sua etichetta.
- Lo scorrimento e il giro del fuoco dei pannelli (41 e 43) continuano a funzionare.

PERIMETRO: `Pages/Budget.razor*`, `Pages/Profile.razor*`, `Shared/ConfermaAzione.razor*`, `Shared/SchedaCarta.razor*`,
`Shared/Pannello*.razor*` tranne `PannelloSpesa.razor`, `Services/CarteRepository.cs`, `Services/PassaggiRepository.cs`,
`Services/CalcoliCarte.cs`, `Services/CalcoliPassaggi.cs`, `Services/PrimiPassi.cs`, `Models/` di carte e passaggi, `wwwroot/css/app.css` (solo le
regole dei pannelli e delle conferme), `wwwroot/js/pannelli.js` · test in `Eton.Tests/` · `handoff/46-carte-ultimi-errori/`. Un file
fuori elenco che serve davvero va dichiarato in `SCOSTAMENTI`.
NON TOCCARE: `Shared/PannelloSpesa.razor`, `Shared/SegnaSpesa.cs`, `Shared/DettaglioSpesa*`, `Pages/Spes*`, `Pages/Categorie*`,
`Pages/Ricorrent*`, `Services/Denaro.cs`, `Services/Testi.cs` (li tocca la 45, viva insieme a te); note, collezioni e spazi (la 44); `supabase/`,
`docs/`, `Program.cs`, `handoff/direzione-visiva/`, `handoff/PIANO.md`, `handoff/CODA.md`. Nessuna dipendenza, nessuna migration, nessuna direzione
grafica nuova. Non scrivere nel database di produzione.

STATO: unità 30-43 unite su main, 855 test verdi; 44 e 45 in corso.

GATE: `mcp__synapse__test` verde. La build la lancia solo la tua sessione, non gli implementer. §7: lo fa il capo nel
browser subito dopo, sul database locale; i punti da provare in `SCOSTAMENTI` come NON VERIFICABILE.
BUDGET: 800 k tok_eq
RESOCONTO IN: G:\Sviluppo\Eton\.unita\46-carte-ultimi-errori\handoff\46-carte-ultimi-errori\resoconto.md
PARTI COMUNI: prima di cominciare, e di nuovo dopo ogni compaction, leggi per intero con Read
C:\Users\Andre!\.claude\architettura-sessioni\cartella-unita.md. La sua sezione «Le parti comuni del
mandato» — la domanda al capo, il lavoro nuovo, la forma del resoconto — vale come scritta in
questo mandato, e non è facoltativa.
