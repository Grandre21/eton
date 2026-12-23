# Prova nel browser della 65, l'intervista iniziale: esito (23/12/2026)

Browser integrato, solo app e database locali con dati finti. Due passate: la prima su d75d686, la riprova su 7658c8d con le correzioni.

## Prima passata (d75d686)
- 65.1-65.11 verdi a 375, 390 e 1280 px; Luce e Sera guardate (contrasto minimo misurato 5,85). 65.15-65.28 verdi.
- KO serio in 65.14: con Esc e con la ricarica si perdeva la risposta in corso. Altri sette rilievi minori mandati alla sessione 65.

## Riprova (7658c8d)
- Prova A, 390 px, Colori: 65.12, 65.33-65.36 e percorso intero 65.1-65.11, 16 su 16.
- Prova B: 65.29, 65.30, 65.31, 65.32, 65.38 verdi; 65.37 verde nella prima parte, difetto lieve nella seconda.
- Il KO di 65.14 è corretto: lo provano 65.30 (Esc) e 65.31 (ricarica).
- Nessuna scrittura doppia, nessuna risposta in errore dal server.

## Restano, lievi, passati alla 66 (punto 6 del mandato)
- Dopo «Segna la prima spesa» il fuoco resta sul body invece che su «Quanto».
- Dopo «Lascia perdere questa voce» il fuoco va su «+ Altro».
- L'invito «Eri a «Ciao!»…» senza niente scritto; «il database ha rifiutato la cancellazione»; in uno spazio condiviso la spesa di un altro
  mostrata senza dire di chi è.

## Limiti della prova
- 65.29 (in parte), 65.30 e 65.31 sono girati a circa 1079 px: l'emulazione a 390 si era sciolta da sola.
- Simulati: indietro del telefono (`history.back()`), rete staccata (`fetch` sostituito), scelte nelle tendine.
- Mai provati: indietro e tastiera a schermo di un telefono Android vero; le correzioni della riprova in Luce e Sera.
- Da dire all'utente alla ratifica: una risposta completa si salva anche con «Salta» e con l'indietro del telefono, non solo con Esc e X.
