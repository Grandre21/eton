UNITÀ: 66 — «Ti aiuto io»
CAPO: local_60dd27d5-940a-47dc-9bd1-5ab5e7cc403c (coordinatore di Eton)

OBIETTIVO: tre procedure guidate, una domanda per volta, per chi non sa dove mettere le mani. Parole dell'utente (2026-12-22, chat): «inoltre
metterei delle procedure guidate».

COSA DEVE ESSERE VERO:
1. «Ti aiuto io» sta in Altro e nella colonna a sinistra, con le tre voci del §5 della guida: il saldo non torna (porta a «Il saldo non è
   giusto?», senza una seconda copia), spendere meno in qualcosa, mettere da parte per qualcosa.
2. «Spendere meno» si apre anche da «Aggiungi un limite» in Home e in Spese; «Mettere da parte» anche da «Sposta soldi» con «Qualcosa di nuovo».
3. Le stesse due procedure sono il passo «Vuoi che ti aiuti anche con…?» dell'intervista.
4. Il riepilogo dice che cosa cambia nella cifra della Home, o che non cambia; all'ultimo passo «Salta» dice che cosa si perde. Niente
   scritture doppie. Chiudere a metà non scrive niente di incompleto.
5. La proposta da sé (30 giorni senza controllare il saldo) è una alla volta e si chiude.
6. Commit a sé, difetti lievi della prova del 23/12 (`handoff/prova-63-64/esito.md`, «Difetti della passata generale», 1-9): «Impostazioni delle
   spese» copre il bordo del «?» (390); pulsante di «Sposta soldi» 15 px a destra dei campi (1280); «Carte» di «Fondi» sulla riga sotto; «Riprova»
   dopo un cambio di spazio senza rete ricarica anche membri, note e collezioni; con la tastiera aperta almeno la prima fila di categorie si vede
   senza scorrere; «I tuoi limiti» in Luce secondo la guida; una bozza riaperta si riconosce; tondi da 44 px in «Come ci arrivo»; in «Ultime spese» a 390 il nome della carta si legge. Ciò che si
   rivela più grande di un ritocco si lascia e si scrive nel resoconto. Per questo sono tuoi anche i file di quei punti.
   Dalla prova della 65: l'invito dice «Eri a «Ciao!» Quello che hai scritto è al suo posto.» se si torna al saluto senza aver scritto niente;
   negli errori di eliminazione «il database ha rifiutato la cancellazione» diventa una frase in parole normali;
   in uno spazio condiviso «Quello che ho capito» mostra la spesa di un altro membro senza dire di chi è, e quella riga non si tocca benché sopra
   ci sia scritto «Tocca una riga per correggerla»;
   dopo «Segna la prima spesa» in fondo all'intervista il fuoco resta sul body: va su «Quanto», come da «Segna una spesa» della Home (visto due
   volte nel browser, sempre riproducibile, la 65 non ne ha trovato la causa); dopo «Lascia perdere questa voce» il fuoco va su «+ Altro» in
   fondo, non sulla voce lasciata.
   Dalla prova della 67 (`handoff/prova-67/esito.md`): nei movimenti di una carta la nota «per dopo, non ancora contato» manda «· tu» da solo a
   capo (390 e 1280); in «Spese» a 390 «Vedi le carte» resta da solo fra il saldo e la riga «per dopo».
7. Lo stipendio detto nell'intervista resta raggiungibile dove la 65 lo ha messo (terzo passo): le due procedure gli si aggiungono, non lo tolgono.

PERIMETRO: componenti nuovi, `Shared/Navigazione*`, i punti d'ingresso in `Pages/Home*`, `Pages/Spese*`, `Pages/Budget*`, `Shared/PannelloTrasferimento.razor`,
il passo dell'intervista, `Eton.Tests/`, `handoff/66-ti-aiuto-io/`.
CONTRATTI: la cornice della 65 si riusa com'è; calcoli della 62; firme nei loro resoconti.
NON TOCCARE: `supabase/`, `docs/`, `storico/`, `handoff/PIANO.md`, `handoff/CODA.md`, `Services/MarkdownRenderer.cs`. Nessuna migration, nessuna dipendenza.
Un file fuori elenco che serve davvero va dichiarato in `SCOSTAMENTI`.
GUIDA: `docs/direzione-visiva.md`, da leggere per intero, e `docs/direzione-visiva.html`, la pagina approvata: se differiscono valgono i valori
della pagina. Tono dei testi §7, divieti §8, tastiera §6. Tutto si legge in Luce, Sera e Colori.
STATO: 65 e 67 unite e pubblicate (e949505), 1319 test verdi su main. Leggi i loro resoconti e `handoff/prova-65/esito.md`, `handoff/prova-67/esito.md`; la 65 consiglia di dividere `Shared/Intervista.razor` prima di aggiungervi molto. Lavori in un worktree tuo, sul tuo branch; committi lì, solo i tuoi file. **Nessun push, nessuna unione in
main**: le fa il capo.

PROVA NEL BROWSER: la fa il capo con l'app di prova. Non avviare Docker né l'app. In `SCOSTAMENTI` l'elenco esatto dei passi col
risultato atteso, a 390 e 1280 px, nei tre aspetti.
GATE: `mcp__synapse__test` verde sul tuo worktree. La build la lancia solo la tua sessione, non gli implementer.
BUDGET: 0,6 M tok_eq
RESOCONTO IN: `handoff/66-ti-aiuto-io/resoconto.md` nel tuo worktree, committato; il testo di chiusura anche con SendMessage al CAPO.
PARTI COMUNI: prima di cominciare, e di nuovo dopo ogni compaction, leggi per intero con Read
C:\Users\Andre!\.claude\architettura-sessioni\cartella-unita.md. La sua sezione «Le parti comuni del
mandato» — la domanda al capo, il lavoro nuovo, la forma del resoconto — vale come scritta in
questo mandato, e non è facoltativa.
