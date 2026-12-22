UNITÀ: 57 — I soldi tornano: ricorrenti con la carta, saldi allineati senza contare due volte
CAPO: COORIDNATORE ETON

OBIETTIVO: una spesa ricorrente nasce con la carta scelta; allineare un saldo non sbaglia più quando la cifra della banca comprende i
salvadanai; dopo «Salva» si legge con quale carta si è pagato. Parole dell'utente (2026-12-22, chat, alla proposta che elencava «carta
anche sulle spese ricorrenti, salvadanai mostrati quando allinei il saldo, carta scritta nella conferma e ultima carta ricordata»):
«Procedi con entrambi».

COSA DEVE ESSERE VERO:
1. Nel pannello della spesa, scegliendo «Ricorrente» (una spesa, non un'entrata), «Pagata con» resta e la regola creata porta quella
   carta; le voci che ne nascono la ereditano, come già fanno. «Contanti o altro» resta possibile: è una scelta visibile, non un
   effetto nascosto. Oggi la scelta sparisce per decisione rimasta nel codice, non per svista: la decisione è cambiata. Verifica anche
   il piano a rate: se lì la carta manca allo stesso modo, si corregge uguale; se è voluto per un motivo valido, lo scrivi.
2. «Allinea saldo», su una carta con salvadanai o investimenti: il pannello dice quale cifra chiede, mostra quanto c'è nei salvadanai
   accanto al disponibile e permette di dire che la cifra della banca li comprende. Se li comprende, si confronta col disponibile più
   salvadanai; se no, col solo disponibile, come oggi. Senza salvadanai il pannello resta com'è.
3. «Allinea tutto»: stessa cosa, e nessun soldo si conta due volte quando poi chiede i salvadanai uno per uno. Se la cifra della carta
   li comprende, dalla carta si toglie ciò che i salvadanai hanno dopo le risposte date nella stessa procedura.
4. La conferma dopo una spesa nomina la carta («… con Satispay»), senza perdere ciò che dice oggi.
5. Ultima carta usata ricordata su questo dispositivo, per spazio. Ordine con cui si propone la carta, deciso dal capo: carta da cui si è
   partiti; carta del budget della categoria; ultima usata; principale. Una carta scelta a mano non cambia più. Una carta ricordata
   che non c'è più, è archiviata o è di un altro spazio si ignora. All'uscita dall'account il ricordo non passa a un'altra persona.
I calcoli dei punti 2, 3 e 5 stanno in metodi puri provati con test: disponibile 100 e salvadanai 50, banca 150 comprensiva → nessuna
correzione; banca 130 comprensiva → meno 20; banca 130 non comprensiva → più 30.

PERIMETRO: `Shared/PannelloSpesa.razor`, `Shared/PannelloAllineamento.razor` (e `.css`), `Shared/PannelloAllineaTutto.razor`,
`Shared/SegnaSpesa.cs`, i servizi in `Services/` di carte, spese e ricorrenti, `Eton.Tests/`, `handoff/57-soldi-giusti/`. Le pagine che
aprono quei pannelli solo se una firma cambia. Un file fuori elenco che serve davvero va dichiarato in `SCOSTAMENTI`.
NON TOCCARE: `supabase/`, `docs/`, `storico/`, `Pages/Home.razor`, le note, `handoff/PIANO.md`, `handoff/CODA.md`. Nessuna migration,
nessuna dipendenza, nessun ridisegno: la Home e il modo di segnare si stanno riprogettando a parte. Nessuna lettura né scrittura
sulla produzione.

CONTRATTI: nessuna firma decisa dal capo. GUIDA: `docs/direzione-visiva.md` e `docs/direzione-visiva-area-spese.md`.
STATO: unità 30-56 unite e pubblicate, 1063 test verdi. Fatti di partenza in
`handoff/direzione-visiva/prova-utenti/giro-1-2026-12-22.md`, «Controllo nel codice», e `handoff/direzione-visiva/proposta-giro-2.md`.
Lavori nella cartella principale, su `main`: committi lì, solo i tuoi file. **Nessun push**: spingere su main pubblica l'app.

PROVA NEL BROWSER: la fa il capo dopo la 58, in una volta sola, perché Docker non si riavvia senza comandi dell'utente. Non avviare
Docker né l'app. In `SCOSTAMENTI` scrivi che il §7 è da fare e l'elenco esatto dei passi da provare, con cifre e risultato atteso.
Prima delle prove nel browser l'unità non si pubblica.

GATE: `mcp__synapse__test` verde. La build la lancia solo la tua sessione, non gli implementer.
BUDGET: 0,3 M tok_eq
RESOCONTO IN: G:\Sviluppo\Eton\handoff\57-soldi-giusti\resoconto.md
PARTI COMUNI: prima di cominciare, e di nuovo dopo ogni compaction, leggi per intero con Read
C:\Users\Andre!\.claude\architettura-sessioni\cartella-unita.md. La sua sezione «Le parti comuni del
mandato» — la domanda al capo, il lavoro nuovo, la forma del resoconto — vale come scritta in
questo mandato, e non è facoltativa.
