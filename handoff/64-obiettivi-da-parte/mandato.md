UNITÀ: 64 — Quanto serve ed entro quando
CAPO: local_60dd27d5-940a-47dc-9bd1-5ab5e7cc403c (coordinatore di Eton)

OBIETTIVO: chi mette da parte dei soldi dice, se vuole, quanto gli serve ed entro quando, e vede a che punto è. Parole dell'utente
(2026-12-22, chat): «metterei delle procedure guidate»; «ho bisogno di finire in fretta».

COSA DEVE ESSERE VERO:
1. Creando o modificando ciò che si mette da parte si possono dire quanto serve ed entro quando. Sono facoltativi, si tolgono, e un valore
   sbagliato si spiega accanto al campo senza perdere il resto.
2. Dove si vede quel salvadanaio si legge a che punto è, quanto manca e, se c'è una data non passata, quanto servirebbe al mese. Raggiunto, o
   con la data passata, lo dice con calma, senza rimproveri. Senza obiettivo resta com'è.
3. «Sposta soldi» offre «Qualcosa di nuovo», che crea al volo ciò per cui si mette da parte. La frase dice che in banca il gesto lo fa la persona.
4. I calcoli e la scrittura sono quelli della 62, non una seconda copia. La scrittura di un obiettivo, e soprattutto il toglierlo, non è mai stata
   provata su un database: mettila fra i passi per il browser.
5. Rilievi del giudizio sull'aspetto del 23/12, dalla guida, nella pagina «Carte»:
   a. Un solo pulsante principale per schermata (guida §4): «Segna una spesa» e «Sposta soldi» dentro le schede diventano secondari (oggi sei pieni insieme).
   b. Da 1100px le schede delle carte distano 24px, non 16 (guida §2).
   c. «In <spazio>» sotto il titolo vuole la striscia di sfondo che ha già `.riepilogo-nota` (guida §2).
   Il tasto fisso «+ Segna spesa» lo toglie la 63: non contarci e non toccarlo.
6. Da capire e scrivere nel resoconto: «Altro» della carta dei buoni pasto non ha «Controlla il saldo» né «Spostamento automatico». Se non c'è un motivo, aggiungili.

PERIMETRO: `Pages/Budget*`, `Shared/PannelloCarta.razor`, `PannelloPassaggio.razor`, `PannelloTrasferimento.razor`, `SchedaCarta*`, componenti nuovi in file
propri, `Services/` delle carte, `Eton.Tests/`, `handoff/64-obiettivi-da-parte/`. Non `Pages/Home*`, `PannelloSpesa`, `SegnaSpesa`, `SpesaEdit`,
`RicorrenteEdit`, `DettaglioSpesa`: sono della 63, che lavora adesso in un altro worktree.
Non tuoi nemmeno `Pages/Spese.razor*` e `Shared/BloccoLimiti*` (63). `wwwroot/css/app.css` lo riscrive in parte la 63: gli stili nuovi mettili nei
file dei tuoi componenti.
CONTRATTI: firme dei calcoli e campi in `handoff/62-dati-entrate-obiettivi/resoconto.md`; ciò che la 60 ha aggiunto (rotte, `VoceCarta.ValoreOggi`)
in `handoff/60-spese-guida-nuova/resoconto.md`, «CONTRATTI». Dopo la 60 `Pages/Budget.razor` è la pagina «Carte» e i limiti stanno altrove.
NON TOCCARE: `supabase/`, `docs/`, `storico/`, `handoff/PIANO.md`, `handoff/CODA.md`, `Services/MarkdownRenderer.cs`. Nessuna migration, nessuna dipendenza.
Un file fuori elenco che serve davvero va dichiarato in `SCOSTAMENTI`.
GUIDA: `docs/direzione-visiva.md`, da leggere per intero, e `docs/direzione-visiva.html`, la pagina approvata: se differiscono valgono i valori
della pagina. Tono dei testi §7, divieti §8, tastiera §6. Tutto si legge in Luce, Sera e Colori.
STATO: main contiene 59, 60, 61 e 62 (b34c58f e successivi) con le correzioni della prova nel browser. Lavori in un worktree tuo, sul tuo branch; committi lì, solo i tuoi file. **Nessun push, nessuna unione in
main**: le fa il capo.

PROVA NEL BROWSER: la fa il capo con l'app di prova. Non avviare Docker né l'app. In `SCOSTAMENTI` l'elenco esatto dei passi col
risultato atteso, a 390 e 1280 px, nei tre aspetti.
GATE: `mcp__synapse__test` verde sul tuo worktree. La build la lancia solo la tua sessione, non gli implementer.
BUDGET: 0,6 M tok_eq
RESOCONTO IN: `handoff/64-obiettivi-da-parte/resoconto.md` nel tuo worktree, committato; il testo di chiusura anche con SendMessage al CAPO.
PARTI COMUNI: prima di cominciare, e di nuovo dopo ogni compaction, leggi per intero con Read
C:\Users\Andre!\.claude\architettura-sessioni\cartella-unita.md. La sua sezione «Le parti comuni del
mandato» — la domanda al capo, il lavoro nuovo, la forma del resoconto — vale come scritta in
questo mandato, e non è facoltativa.
