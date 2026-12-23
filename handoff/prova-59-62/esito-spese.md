# Esito della prova A: area spese (2026-12-23, `live-testing`, utente giro-rosa, main b34c58f)

29 passi su 35 provati, nessun blocco su salvataggi, saldi e pannelli. Quasi tutto guardato a occhio in Colori; Luce e Sera misurati via script.
Scheda nascosta, molti clic sintetici.

## Difetti
1. SERIO: Tabella (`/expenses/table`), testata schiacciata dai tre pulsanti («Tutorial nuovo», «+ Segna una spesa», «Impostazioni»). A 900 il titolo
   «Spese» va una lettera per riga (h1 largo 0, alto 216) e la pagina scorre di lato (955 > 900); a 1000 «Spe/se»; a 1024 due righe. A 768 e 1280 bene.
2. SERIO: «Salvo…» illeggibile col puntatore sopra, a 1280: fondo `rgb(106,42,140)`, testo `rgb(87,73,108)`, circa 1,1:1. Classe
   `btn primario pieno occupato`: lo stile al passaggio del mouse scavalca quello spento. A 390 bene (fondo `rgb(233,225,238)`).
3. SERIO: Tabella a 640: `.tabella-box` arriva a 683 e la pagina scorre di lato.
4. LIEVE: «Ogni mese» su due righe a 900 (h1 86px di altezza, 156 di larghezza) e a 390 (67px). A 900 e 1280, su Carte e Ogni mese, i due pulsanti della
   testata sono sfalsati di 6px (top 36 e 30).
5. LIEVE: interruttore Elenco/Tabella largo 158 in Movimenti (padding 12) e 175 in Tabella (padding 16).
6. LIEVE: «Elimina» di un limite: la conferma non ha il riquadro tenue né la domanda (`conferma-coppia azione-distruttiva` trasparente).
7. LIEVE: «facoltativo» in «Aggiungi dettagli» del pannello spesa a 12,5px (minimo della guida 13).
8. LIEVE: modifica di un limite a 390: testi direttamente sullo sfondo animato, senza fascia.
9. LIEVE: un limite aperto da Impostazioni → Limiti offre solo «Torna a Movimenti», non l'elenco dei limiti.
10. DA CAPIRE: «3 carte, in tutto» somma il versato (240) e non il valore (270) dell'investimento: 1.113,50 invece di 1.143,50.

Non è un difetto: un'entrata segnata dal pannello non alza il saldo, e il pannello lo dice. La scelta della carta per le entrate arriva con la 63.
Console: solo il service worker di sviluppo, al primo caricamento. Rete: nessuna chiamata fallita.

## Non provati, da fare nella riprova
19, 23, 24, 25, 27, 59.7 (390x430); 3 e 7 a 1280; «Altro» sulle altre carte (12); 29 a 1440; 1, 2, 12, 18, 20 a occhio in Luce e Sera;
Maiusc+clic col mouse vero (10).
