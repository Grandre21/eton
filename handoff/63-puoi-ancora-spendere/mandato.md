UNITÀ: 63 — «Puoi ancora spendere» e la spesa in due gesti
CAPO: local_60dd27d5-940a-47dc-9bd1-5ab5e7cc403c (coordinatore di Eton)

OBIETTIVO: chi apre Eton legge subito quanto può ancora spendere, e segna una spesa in due gesti. Parole dell'utente (2026-12-22, chat), al
prototipo che lo mostrava: «si in generale va moolto bene»; poi «ho bisogno di finire in fretta».

COSA DEVE ESSERE VERO:
1. La Home è quella della pagina di riferimento: la cifra «Puoi ancora spendere X € fino al …», la sottrazione che la spiega toccandola,
   «saldo controllato il …», le fisse «non contate» perché senza carta, i limiti, cosa deve uscire. Sotto zero dice quanto manca. Senza
   carte non mostra nessuna cifra inventata ma l'invito a cominciare. La cifra viene dal calcolo della 62, non da una seconda copia.
2. Tutto ciò che la Home mostra oggi (note e collezioni comprese) resta raggiungibile, sotto la prima vista.
3. Segnare una spesa: importo, poi il tocco sulla categoria salva. Nessuna categoria già accesa. «Pagata con X · Cambia» in vista; conferma con
   carta, categoria, «Correggi» e «Annulla», che toglie davvero ciò che è stato scritto, spiccioli compresi. Un doppio tocco scrive una spesa sola.
4. «Ogni mese» e «A rate» seguono la tabella del §5 della guida: giorno chiesto subito, «Questo mese è già uscito?» se è passato, e il pulsante
   dice che cosa succede.
5. Un'entrata chiede dove arriva: «Arriva su X · Cambia», con la principale già scelta e «nessuna carta» possibile. Anche in modifica e nelle
   ricorrenti la carta di un'entrata si vede, si cambia e non si perde. Per le entrate niente domanda sugli spiccioli, niente carta presa da
   un limite, e la carta scelta non diventa l'«ultima usata» delle spese. Spariscono i testi che dicono che un'entrata non cambia il saldo.
   I punti esatti da cambiare sono nel resoconto della 62. Anche `wwwroot/agente/istruzioni.md` (due punti) dice che un'entrata non si collega a
   una carta: ora l'agente può indicarla. La sottrazione dice che i soldi con data futura non sono contati, quando ce ne sono.
6. Rilievi del giudizio sull'aspetto del 23/12, dalla guida:
   a. Il tasto fisso «+ Segna spesa» sparisce ovunque (guida §9, «Tasto "+" che galleggia — tolta»: copre le righe): sul telefono «Segna una spesa»
      sta nel corpo di Home e di Movimenti, raggiungibile subito. Nelle altre pagine spese decidi dalla pagina di riferimento. Il fondo delle
      pagine torna quello senza tasto (96px a 390). `Layout/MainLayout.razor*` è tuo per questo.
   b. Un solo pulsante principale per schermata (guida §4): «Segna una spesa» dentro i limiti, «Nuova nota» e «Nuova collezione» in Home diventano secondari.
   c. «Vedi le carte» nel riepilogo di Movimenti è alto 19px: almeno 48.
   d. In Home il blocco «Fondi» sta sul disegno dello sfondo senza scheda, con barra da 8px: scheda e barra da 12px. Le righe «In <spazio>» sotto il
      titolo e la spiegazione di «Ogni mese» vogliono la striscia di sfondo che ha già `.riepilogo-nota` (guida §2). `Pages/Ricorrenti.razor` e
      `Pages/SpeseImpostazioni.razor` sono tuoi per questo; in `Pages/Budget.razor` lo fa la 64.
   e. La guida del «?» (il pannello `.aiuto-pannello`, tuo per questo), riaperta, riparte da dove si era scorsi invece che dalla prima frase; e col
      Tab, a guida aperta, il fuoco va sui controlli coperti dietro. Atteso: riparte dall'inizio, e il Tab non esce dal pannello.

PERIMETRO: `wwwroot/agente/istruzioni.md`, `Pages/Home*`, `Pages/SpesaEdit.razor`, `Pages/RicorrenteEdit.razor`, `Shared/PannelloSpesa.razor`, `Shared/SegnaSpesa.cs`, `Shared/DettaglioSpesa*`,
componenti nuovi in file propri, `Services/` di spese e ricorrenti, `Eton.Tests/`, `handoff/63-puoi-ancora-spendere/`. Non i pannelli delle carte,
di passaggi e trasferimenti, né `Pages/Budget*`: sono della 64, che lavora adesso in un altro worktree.
Sono tuoi anche `Pages/Spese.razor*`, `Shared/BloccoLimiti*`, `Shared/InvitoPrimiPassi*` e, per la sola parola «budget», `Pages/Profile.razor`.
CONTRATTI: firme dei calcoli e campi in `handoff/62-dati-entrate-obiettivi/resoconto.md`; ciò che la 60 ha aggiunto (rotte, `VoceCarta.ValoreOggi`,
`BloccoLimiti.Rileggi`) in `handoff/60-spese-guida-nuova/resoconto.md`, «CONTRATTI». Dopo la 60 i limiti stanno in cima a Movimenti
(`Shared/BloccoLimiti.razor`) e `Pages/Budget.razor` è la pagina «Carte»: per i limiti in Home riusa quel componente o i suoi calcoli.
`Services/CalcoliCarte.cs` lo tocca la 64: se ti serve cambiarlo, chiedi al CAPO.
NON TOCCARE: `supabase/`, `docs/`, `storico/`, `handoff/PIANO.md`, `handoff/CODA.md`, `Services/MarkdownRenderer.cs`. Nessuna migration, nessuna dipendenza.
Un file fuori elenco che serve davvero va dichiarato in `SCOSTAMENTI`.
GUIDA: `docs/direzione-visiva.md`, da leggere per intero, e `docs/direzione-visiva.html`, la pagina approvata: se differiscono valgono i valori
della pagina. Tono dei testi §7, divieti §8, tastiera §6. Tutto si legge in Luce, Sera e Colori.
PULIZIA, commit a sé: togliere da `:root` in `wwwroot/css/app.css` gli alias vecchi delle variabili, sostituendo gli ultimi usi (60 e
61 hanno smesso di usarli; la 64 lascia stare gli alias).
STATO: main contiene 59, 60, 61 e 62 (b34c58f e successivi) con le correzioni della prova nel browser. Lavori in un worktree tuo, sul tuo branch; committi lì, solo i tuoi file. **Nessun push, nessuna unione in
main**: le fa il capo.

PROVA NEL BROWSER: la fa il capo con l'app di prova. Non avviare Docker né l'app. In `SCOSTAMENTI` l'elenco esatto dei passi col
risultato atteso, a 390 e 1280 px, nei tre aspetti.
GATE: `mcp__synapse__test` verde sul tuo worktree. La build la lancia solo la tua sessione, non gli implementer.
BUDGET: 0,6 M tok_eq
RESOCONTO IN: `handoff/63-puoi-ancora-spendere/resoconto.md` nel tuo worktree, committato; il testo di chiusura anche con SendMessage al CAPO.
PARTI COMUNI: prima di cominciare, e di nuovo dopo ogni compaction, leggi per intero con Read
C:\Users\Andre!\.claude\architettura-sessioni\cartella-unita.md. La sua sezione «Le parti comuni del
mandato» — la domanda al capo, il lavoro nuovo, la forma del resoconto — vale come scritta in
questo mandato, e non è facoltativa.
