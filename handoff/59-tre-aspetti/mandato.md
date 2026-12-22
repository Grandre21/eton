UNITÀ: 59 — Tre aspetti: Luce, Sera e Colori
CAPO: local_60dd27d5-940a-47dc-9bd1-5ab5e7cc403c (coordinatore di Eton)

OBIETTIVO: l'app ha le fondamenta della grafica nuova e chi la usa sceglie fra tre aspetti dal Profilo. Parole dell'utente
(2026-12-22, chat): «servirebbe magari rifare la grafica in generale per renderla un po piu morbida e accogliente»; alla domanda
«Quale aspetto scegli per Eton: Luce, Sera o Colori?»: «ma teniamole tutte no»; «nel layout da telefono considera che quando devi
scrivere si alza la tastiera».

COSA DEVE ESSERE VERO:
1. Le variabili per ruolo del §3 della guida esistono nei tre aspetti coi valori della guida, e si cambia aspetto dalla radice della pagina.
   Scale di testo, spazi, raggi, ombre e movimento sono quelle del §2.
2. Nel Profilo c'è il blocco «Aspetto» come nella pagina di riferimento: tre tessere con l'anteprima, «In uso», un tocco cambia subito tutta
   l'app senza «Salva». Vale solo su quel dispositivo e resta dopo chiusura, uscita dall'account e nuovo accesso. È una scelta sola: frecce
   da tastiera, nome e stato leggibili dal lettore di schermo.
3. Chi non ha scelto vede Colori. Un valore salvato che non si riconosce, o la memoria del browser non disponibile, vale come nessuna scelta:
   l'app parte lo stesso.
4. All'apertura, anche dall'icona sul telefono, mai un lampo dell'aspetto sbagliato: né nero, né bianco, né un altro dei tre. Vale anche per
   la schermata di caricamento prima che parta Blazor, per la barra del browser e per i campi e i menu disegnati dal browser. Il manifest
   non può cambiare con la scelta: usa i colori della partenza.
5. I componenti comuni a tutta l'app (navigazione, testate, schede, pulsanti, campi, tessere, pannelli, conferme, avvisi, stati vuoti,
   attesa) seguono il §4 e usano solo le variabili. Un colore scritto a mano in questi non resta. Attesa del salvataggio: pulsante
   spento con «Salvo…».
6. Lo sfondo neurale segue il §2 e cambia tinta insieme all'aspetto, senza ricaricare la pagina e senza vignetta nera.
7. Lo stato «tastiera aperta» del §6 esiste una volta sola, per tutta l'app, e i componenti comuni lo rispettano. Nessuna regola legata al
   fuoco di un campo sposta il contenuto, e finché il dito è giù niente si muove (§8, punto 12): nel prototipo quel difetto faceva perdere
   il tocco in silenzio.
8. Le pagine che questa unità non rifà restano usabili e leggibili nei tre aspetti: nessun testo chiaro su chiaro o scuro su scuro. La resa
   imperfetta è ammessa, la illeggibile no. L'elenco di ciò che resta da rifare, file per file, va nel resoconto: è la base della 60 e della 61.
9. L'informativa sulla privacy dice che l'aspetto scelto resta in questo browser, solo ciò che il codice fa davvero.

FATTI DI PARTENZA (da uno `scout`, letti prima della 58: le righe possono essersi spostate):
- variabili di oggi in `wwwroot/css/app.css:98-189, 288-289`, `color-scheme: dark` a 328; veli bianchi e neri a 1310, 1473, 2887, 2926,
  3049, 3077, 3149, 3196;
- il nero è scritto anche in `wwwroot/index.html:50` e in `wwwroot/manifest.webmanifest:11-12`;
- colori a mano in 33 file: i più carichi `app.css` 24, `Pages/Benvenuto.razor.css` 17, `Pages/Budget.razor` 16, `RicorrenteEdit` 6, `Home` 6;
- `wwwroot/js/sfondo-neurale.js` legge i colori una volta sola (`colori()` a 174, chiamata a 328), vignetta nera a 156-158;
- `wwwroot/js/grafo-spazio.js:289` usa luce additiva, che su fondo chiaro sparisce: è solo in Benvenuto, che tocca alla 61 e poi alla 65;
- `Services/UltimaCarta.cs` è il precedente di una preferenza tenuta sul dispositivo, ma si cancella all'uscita dall'account: l'aspetto no;
- `wwwroot/js/pannelli.js` dal 2026-12-22 (d2bc1d5) fa scorrere il pannello perché l'esito resti in vista e guarda `visualViewport`: è
  l'unico posto che lo fa, lo stato «tastiera aperta» del punto 7 ne tiene conto e non lo rompe. `Pages/Benvenuto.razor` non è stato letto;
- il contorno del fuoco sui radio `.scelta` (d2bc1d5) resta visibile nei tre aspetti; l'alone del fuoco dei campi oggi è al 14%, quasi
  invisibile: vale la guida;
- `Services/MarkdownRenderer.cs` è codice di sicurezza e non si tocca: chi scrive una nota non sceglie classi né attributi (b2dacba).

PERIMETRO: `wwwroot/css/`, `wwwroot/js/`, `wwwroot/index.html`, `wwwroot/manifest.webmanifest`, `Shared/`, `Layout/`, `Services/` (solo il servizio
dell'aspetto e la sua registrazione, più `Program.cs`), `Pages/Profile.razor` e `.css`, `Pages/Privacy.razor`, `Eton.Tests/`,
`handoff/59-tre-aspetti/`. Nelle altre `Pages/` solo la sostituzione di un colore a mano con una variabile, quando serve al punto 8. Se un
nome qui sopra non corrisponde al progetto vale quello vero. Un file fuori elenco che serve davvero va dichiarato in `SCOSTAMENTI`.
NON TOCCARE: `supabase/`, `docs/`, `storico/`, `handoff/PIANO.md`, `handoff/CODA.md`. Nessuna migration, nessuna dipendenza, nessun testo o
flusso cambiato oltre a «Aspetto», l'informativa e «Salvo…». Le pagine dell'area spese le rifà la 60, le altre la 61: non anticiparle.
Le procedure guidate e l'intervista del §5 non sono qui: 65 e 66.

CONTRATTI: i nomi delle variabili sono quelli del §3 e del §2 della guida, e l'attributo è `data-aspetto` con `luce`, `sera`, `colori`. Se la
pagina di riferimento usa altri valori, valgono quelli della pagina. Tutto il resto lo decidi tu, compreso come far convivere i
nomi vecchi delle variabili con quelli nuovi finché la 60 e la 61 non hanno finito.
GUIDA: `docs/direzione-visiva.md`, da leggere per intero, e `docs/direzione-visiva.html`, la pagina approvata. Le guide in `storico/` non valgono più.
STATO: 57 e 58 chiuse, provate nel browser e pubblicate il 2026-12-22 (e7a207f). Lavori nella cartella principale, su `main`:
committi lì, solo i tuoi file. **Nessun push**: spingere su main pubblica l'app, e 59, 60 e 61 si pubblicano insieme.

PROVA NEL BROWSER: la fa il capo con l'app di prova. Non avviare Docker né l'app. In `SCOSTAMENTI` scrivi che il §7 è da
fare e l'elenco esatto dei passi, col risultato atteso: i tre aspetti a 390 e 1280 px, l'apertura a freddo in ognuno, il cambio dal
Profilo, un pannello con un campo in basso sul telefono.

GATE: `mcp__synapse__test` verde. La build la lancia solo la tua sessione, non gli implementer. Almeno un test controlla che i tre aspetti
definiscano le stesse variabili, così un colore aggiunto in uno solo fa fallire la prova.
BUDGET: 0,6 M tok_eq
RESOCONTO IN: G:\Sviluppo\Eton\handoff\59-tre-aspetti\resoconto.md
PARTI COMUNI: prima di cominciare, e di nuovo dopo ogni compaction, leggi per intero con Read
C:\Users\Andre!\.claude\architettura-sessioni\cartella-unita.md. La sua sezione «Le parti comuni del
mandato» — la domanda al capo, il lavoro nuovo, la forma del resoconto — vale come scritta in
questo mandato, e non è facoltativa.
