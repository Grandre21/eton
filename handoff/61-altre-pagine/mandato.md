UNITÀ: 61 — Le altre pagine alla guida nuova
CAPO: local_60dd27d5-940a-47dc-9bd1-5ab5e7cc403c (coordinatore di Eton)

OBIETTIVO: note, collezioni, spazi, profilo, benvenuto e il resto hanno la grafica nuova, nei tre aspetti. Parole dell'utente (2026-12-22,
chat): «servirebbe magari rifare la grafica in generale per renderla un po piu morbida e accogliente»; «nel layout da telefono
considera che quando devi scrivere si alza la tastiera»; «ho bisogno di finire in fretta».

COSA DEVE ESSERE VERO:
1. Le pagine del perimetro corrispondono alla pagina di riferimento per struttura, componenti e testi (§4, §7), usano solo le variabili e si
   leggono in Luce, Sera e Colori. La vetrina (Benvenuto) compresa: il grafo usa luce additiva, che su fondo chiaro sparisce.
2. Nessuna funzione di oggi si perde. Intervista e procedure guidate le fanno la 65 e la 66: non anticiparle né fingerle.
3. La Home la rifà la 63: qui solo ciò che serve perché sia coerente e leggibile. Lo stesso per i primi passi, che rifà la 65.
4. Con la tastiera aperta ogni campo e il suo pulsante di salvataggio restano raggiungibili (§6), con lo stato della 59.
5. Risolti questi difetti già noti: dopo una spunta fallita si legge «Non c'è niente da salvare»; nel titolo grande di una nota con casella
   il testo è 11 px più in là; dopo «Esci» restano nel browser `eton.tutorial.spese-tabella` e `eton.primi-passi`; l'informativa non
   cita `eton.profilo`. L'aspetto scelto invece resta dopo «Esci».

PERIMETRO: `Pages/` tranne quelle dell'area spese (`Spese*`, `SpesaEdit`, `Budget*`, `Ricorrent*`, `RicorrenteEdit`, `Categorie`); `Layout/`;
`Shared/` tranne i file dell'area spese elencati sotto; `wwwroot/js/grafo-spazio.js`; `Services/` solo per la pulizia all'uscita;
`Eton.Tests/`; `handoff/61-altre-pagine/`.
NON TOCCARE: le pagine dell'area spese, `Shared/Pannello*` (tranne `PannelloPrimiPassi`), `SchedaCarta*`, `DettaglioSpesa*`, `NavigazioneSpese*`,
`RiepilogoPeriodo*`, `ChipFiltro*`, `Guadagno`, `BancaComprende`, `Griglia*`, `wwwroot/js/pannelli.js`: sono della 60, che lavora adesso in un altro
worktree. `supabase/`, `docs/`, `storico/`, `handoff/PIANO.md`, `handoff/CODA.md`. Nessuna migration, nessuna dipendenza.
`Services/MarkdownRenderer.cs` è codice di sicurezza e non si tocca. `wwwroot/css/app.css` e i componenti comuni sono condivisi con
la 60: cambiali solo quanto serve, in commit piccoli e separati, e elencali nel resoconto. Lo stile di una pagina sta nel suo `.razor.css`.
CONTRATTI: variabili, attributo dell'aspetto e stato «tastiera aperta» sono quelli della 59 (`handoff/59-tre-aspetti/resoconto.md`, che porta
anche l'elenco di ciò che resta da rifare).
GUIDA: `docs/direzione-visiva.md`, da leggere per intero, e `docs/direzione-visiva.html`, la pagina approvata: se differiscono valgono i valori
della pagina. Le guide in `storico/` non valgono più. Tono dei testi §7, divieti §8.
DALLA 59, a te: l'elenco «Resto dell'app (61)» del suo resoconto, tranne `Pages/Categorie.razor` che è della 60; i residui 1, 2, 3 (con
`ConfermaAzione`), 6 e 7. `Shared/Richiudibile*` è della 60. «Ti aiuto io» è della 66. Gli alias vecchi in `:root` non si tolgono, la 60 li
usa ancora: smetti solo di usarli. Il grafo di Benvenuto è tuo solo per i colori (punto 1): la polvere usa ancora un grigio fisso.
STATO: 59 chiusa (2aca850) e 62 unita in main (7954387), test verdi. Parti dalla punta di main. Lavori in un worktree tuo, sul tuo branch; committi lì, solo i tuoi file. **Nessun push,
nessuna unione in main**: le fa il capo, e 59, 60 e 61 si pubblicano insieme.

PROVA NEL BROWSER: la fa il capo con l'app di prova. Non avviare Docker né l'app. In `SCOSTAMENTI` l'elenco esatto dei passi col
risultato atteso, a 390 e 1280 px, nei tre aspetti.
GATE: `mcp__synapse__test` verde sul tuo worktree. La build la lancia solo la tua sessione, non gli implementer.
BUDGET: 0,6 M tok_eq
RESOCONTO IN: `handoff/61-altre-pagine/resoconto.md` nel tuo worktree, committato; il suo testo di chiusura anche con SendMessage al CAPO.
PARTI COMUNI: prima di cominciare, e di nuovo dopo ogni compaction, leggi per intero con Read
C:\Users\Andre!\.claude\architettura-sessioni\cartella-unita.md. La sua sezione «Le parti comuni del
mandato» — la domanda al capo, il lavoro nuovo, la forma del resoconto — vale come scritta in
questo mandato, e non è facoltativa.
