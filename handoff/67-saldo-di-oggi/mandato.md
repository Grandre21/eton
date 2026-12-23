UNITÀ: 67 — il saldo di oggi in «Carte»
CAPO: local_60dd27d5-940a-47dc-9bd1-5ab5e7cc403c (coordinatore di Eton)

OBIETTIVO: il saldo che si legge su una carta è quello di oggi, come in banca, non quello che conta anche i movimenti con una data futura.
2026-12-23 utente (chat), alla domanda «Faccio mostrare in «Carte» il saldo di oggi?»: «Sì, saldo di oggi».

COSA DEVE ESSERE VERO:
1. In «Carte» la scheda di un conto e quella di un salvadanaio mostrano il saldo a fine giornata di oggi, la stessa cifra che «Controlla il
   saldo» dice per quella carta e «Hai adesso» per la principale.
2. Solo se ci sono movimenti con data futura che lo cambiano, sotto si legge una riga secondaria: «Con quello già segnato per dopo: 1.800,00 €».
   Mai «A fine mese»: i movimenti futuri non hanno quel limite.
3. Il totale in testa a «Carte» e il saldo della carta principale in «Spese» seguono la stessa regola.
4. I fondi (buoni pasto e simili) restano come sono: i loro «Rimasti» contano i futuri per scelta.
5. «Come ci arrivo» in Home non dice più che «Carte» mostra un'altra cifra. Nell'elenco dei movimenti di una carta quelli futuri si riconoscono
   come non ancora contati.
6. La cifra «Puoi ancora spendere» non cambia. L'avviso di quando si archivia una carta, ciò che resta di un obiettivo e «Oggi vale» degli
   investimenti: decidi tu col criterio «oggi, come in banca» e scrivi la scelta fra le cose da ratificare.

DA SAPERE (parere di `tech-advisor`, da verificare sul codice): il calcolo a oggi esiste già (`CalcoliCarte.SaldoAFineDi`) e lo usano allineamento,
intervista e regole automatiche; `VoceCarta.Saldo` non cambia significato, perché ci poggiano la cifra della Home, i fondi e i test: si aggiunge
una cifra accanto. `Pages/SpeseTabella.razor` non è stato guardato: controlla se mostra un saldo.

PERIMETRO: `Services/CalcoliCarte.cs`, `Pages/Budget.razor*`, `Pages/Spese.razor*`, `Pages/SpeseTabella.razor`, `Shared/ComeCiArrivo.razor*`,
`Shared/SchedaCarta.razor*`, `Eton.Tests/`, `handoff/67-saldo-di-oggi/`.
NON TOCCARE: `Shared/Intervista*`, `Shared/InvitoIntervista*`, `Shared/CorniceGuidata*`, `Shared/VoceOgniMese*`, `Shared/RiquadroCifra*`, `Pages/Home.razor`,
`Services/*Intervista*` e i loro test (la 65 li sta correggendo adesso); `supabase/`, `docs/`, `storico/`, `handoff/PIANO.md`, `handoff/CODA.md`.
Nessuna migration, nessuna dipendenza. Un file fuori elenco che serve davvero va dichiarato in `SCOSTAMENTI`.
GUIDA: `docs/direzione-visiva.md` e `docs/direzione-visiva.html` (se differiscono vale la pagina): tono dei testi §7, divieti §8. Luce, Sera e Colori.
STATO: main locale con la 65 unita (1314 test verdi). Lavori in un worktree tuo, sul tuo branch; committi lì, solo i tuoi file. **Nessun push,
nessuna unione in main**: le fa il capo.

PROVA NEL BROWSER: la fa il capo con l'app di prova, già accesa: non avviare Docker né l'app. In `SCOSTAMENTI` i passi numerati 67.n col risultato
atteso, a 390 e 1280 px.
GATE: `mcp__synapse__test` verde sul tuo worktree. La build la lancia solo la tua sessione, non gli implementer.
BUDGET: 0,25 M tok_eq. È un lavoro piccolo e l'utente ha fretta: un giro di revisione, niente pulizie attorno.
RESOCONTO IN: `handoff/67-saldo-di-oggi/resoconto.md` nel tuo worktree, committato; il testo di chiusura anche con SendMessage al CAPO.
PARTI COMUNI: prima di cominciare, e di nuovo dopo ogni compaction, leggi per intero con Read
C:\Users\Andre!\.claude\architettura-sessioni\cartella-unita.md. La sua sezione «Le parti comuni del
mandato» — la domanda al capo, il lavoro nuovo, la forma del resoconto — vale come scritta in
questo mandato, e non è facoltativa.
