# Riprova nel browser dopo le correzioni (23/12, commit 9e28793)

Leggi prima `brief-comune.md`, qui accanto. I passi numerati senza altro stanno in `handoff/60-spese-guida-nuova/resoconto.md` DEL WORKTREE
`G:/Sviluppo/Eton/.unita/prova-locale`, «Prova nel browser (la fa il capo)»; i «59.n» e «61.n» in `handoff/59-tre-aspetti/resoconto.md` e
`handoff/61-altre-pagine/resoconto.md`.
Accesso, se la sessione non c'è o è scaduta: `localStorage['eton.session']` col risultato dell'accesso con email e password all'API locale
`http://127.0.0.1:55321/auth/v1/token?grant_type=password` (chiave pubblica in `appsettings.Development.json` dell'app), nello stesso formato
che l'app scrive da sé. Mai verso un altro indirizzo.
Fai prima i difetti corretti, poi i passi mai provati. Scrivi se il puntatore e i tasti erano veri (`computer`) o simulati da script:
per puntatore sopra, Maiusc+clic, Tab ed Esc servono veri.

Già noti, non segnalarli: conferma di «Elimina» di una spesa senza riquadro; dopo «Salva» o «Elimina» di un limite si va a Movimenti;
il totale in testa a Carte usa il versato; un'entrata dal pannello non alza il saldo; i segnaposto dell'Informativa.

## Riprova A: area spese, `http://localhost:5077`, voce `giro-rosa`
1. Corretti: 33, 34, 35, 36, 42 (nel 42 misura in fondo alla pagina, dopo aver scorso fino alla fine: distanza fra l'ultimo elemento e il tasto).
2. Mai provati: 19, 23, 24, 25, 27, 59.7 (390x430); 3 e 7 a 1280; «Altro» su ogni carta (12); 29 a 1440; 10 con Maiusc+clic vero.
3. A occhio in Luce e Sera, 390 e 1280: 1, 2, 12, 18, 20 (uno screenshot per pagina).
4. Una spesa segnata, modificata ed eliminata: saldo e limite tornano giusti; nessuna risposta del server in errore.

## Riprova B: altre pagine, `http://127.0.0.1:5077`, voce `uno`
1. Corretti: 37, 38, 39, 40, 41. Nel 40 salva davvero una collezione, un elemento e una nota.
2. Mai provati: 59.1, 59.4, 59.5, 59.10, 59.11, 59.12, 61.13, 61.14 (Benvenuto in Luce e Colori, anche a 1280), 32 creando e revocando una chiave agente di prova.
3. Una passata veloce a 390 e 1280 nei tre aspetti su Home, Spazi, uno spazio, Collezioni, Note, Profilo, Informativa: scorrimento laterale, contrasto, titolo su cui va il fuoco.
4. «Esci» per ultima.
