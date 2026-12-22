# Proposta del giro 3 (2026-12-22): più morbida, e una partenza guidata

Del coordinatore, rivista col parere di `tech-advisor`. **Non approvata**: diventa un prototipo da cliccare, nessun codice prima
della scelta dell'utente in chat. Richiesta, verbatim: «si in generale va moolto bene, tranne che mi sembra ancora un applicazione
molto tecnica, servirebbe magari rifare la grafica in generale per renderla un po piu morbida e accogliente, inoltre metterei delle
procedure guidate e interviste iniziali per creare una situazione di partenza».

Si parte da `candidata-2026-12-22.html`: pagine, flussi, formula della Home e parole restano, salvo ciò che è scritto qui.

## Perché oggi sembra tecnica

Nero pieno, angoli vivi e filetti da tabella, cifre in carattere da terminale, titoli da libro mastro, testo piccolo e fitto, tante
voci tutte con lo stesso peso, frasi che danno istruzioni invece di accompagnare.

## A. Tre aspetti sull'app intera, con un selettore

Stesso contenuto e stesse posizioni; cambiano solo valori CSS (e i disegni di «Colori»). Comune a tutti: angoli tondi (schede 20-24px,
pulsanti a pillola), blocchi staccati dallo spazio e non da righe, un'idea sola per blocco, titoli senza grazie, testo base 17px e
niente sotto i 13px, icone tonde. Carattere: Inter, preso da `wwwroot/fonts/inter.woff2` e messo dentro il file. Cifre in Inter con
`tabular-nums`, sempre due decimali, a destra negli elenchi. Testo almeno 4,5:1, bordi dei campi e barre almeno 3:1, bersagli almeno
48px. Niente vetro né neon. Un colore solo dice «si preme»; l'errore non si confonde mai con quel colore.

1. **Luce**: chiaro. Fondo grigio-azzurro chiarissimo, schede bianche. Blu e verde nuovi, più scuri di quelli di oggi (che su bianco
   non si leggono), con lo stesso ruolo: blu si preme, verde si constata. È il più vicino all'identità attuale.
2. **Sera**: scuro ma caldo. Fondo prugna scurissimo al posto del nero, schede un tono sopra, pesca per premere (la tinta del sito SLY
   che piace all'utente, `#F2A98C`), salvia per constatare. L'errore va su un rosso-magenta ben distinto dal pesca, sempre con parole
   o icona.
3. **Colori**: chiaro e allegro. Una tinta tenue per area (spese, limiti, da parte, note, collezioni) solo sui fondi di schede e
   icone, mai su testo o pulsanti; il pulsante ha un colore solo in tutta l'app. Disegni semplici (SVG dentro il file) nei blocchi
   vuoti, nell'intervista e nelle procedure.

Lo sfondo neurale resta in tutti e tre, più soffuso: nodi grandi e pochi, movimento lento, tinte dell'aspetto, mai sotto il testo.

## B. Intervista iniziale

Una domanda per schermata, risposte da toccare, «Indietro» e «Salta» sempre, «Basta così» in vista dopo la prima risposta. **Ogni
risposta si salva subito**: chi si ferma a metà trova tutto e un invito a riprendere. In alto quanto manca («2 di 3»); sotto, «Quello
che ho capito», che si riempie e si tocca per correggere.

0. **Benvenuto**: saluto col nome che arriva dall'accesso con Google, una frase su cosa succede, «Cominciamo» e «Faccio da solo».
1. **Dove tieni i soldi che usi di più?** Un nome e quanto c'è adesso (va bene «più o meno»). «Ne ho un altro» ne aggiunge uno. Una
   riga spiega che i contanti non servono. Da qui la Home funziona.
2. **Cosa esce ogni mese, di sicuro?** Quattro voci pronte (affitto o mutuo, luce e gas, telefono, abbonamenti) più «Altro»; per
   ognuna quanto e che giorno. Se il giorno è passato, sulla voce stessa: «Questo mese è già uscito?». Senza risposta la voce non si
   crea, ed è scritto. La domanda non finisce mai sotto il pulsante fisso.
3. **Vuoi che ti aiuti anche con…?** Spendere meno in qualcosa; mettere da parte per qualcosa; per ora basta così. Ogni scelta apre
   una schermata sola, la stessa della procedura in C. Nessuna cifra suggerita: senza storico sarebbe inventata.

Chiusura, **«Ecco da dove parti»**: la cifra della Home con la sottrazione, ciò che è stato creato (ogni voce si corregge toccandola)
e un solo passo consigliato, «Segna la prima spesa». Chi salta tutto arriva a una Home che funziona e propone di riprendere.

## C. Procedure guidate, dopo

Un posto solo, «Ti aiuto io»: in Home finché manca una carta o la prima spesa, poi in Altro. Tre voci, a passi, una domanda per volta:

- **Il saldo non torna, o non segno da un po'**: apre «Il saldo non è giusto?» del giro 2, già riuscito a tutti, senza una seconda copia.
- **Voglio spendere meno in qualcosa**: categoria, anche nuova scritta lì; quanto al mese; riepilogo, che dice che la cifra della Home
  non cambia.
- **Voglio mettere da parte per qualcosa**: nome; quanto serve ed entro quando (facoltativi); quanto adesso e se ripeterlo ogni mese;
  riepilogo con l'effetto sulla cifra della Home e la frase che in banca il gesto lo fa la persona.

La proposta può arrivare da sé (30 giorni senza controllare il saldo), una alla volta, e si chiude. Le spese in più persone (viaggio,
regalo) restano fuori da questo giro: oggi l'app non sa dividere una spesa.

## D. Tono

Frasi brevi e calme: che cosa è successo, che cosa si può fare; nessun rimprovero a chi sfora o non segna. Un aiuto di una riga dove
Rosa e Dario si sono fermati. Niente punti esclamativi a raffica, niente faccine.

## E. La tastiera del telefono

Quando si scrive restano circa 400-500 px di altezza: ogni punto in cui si scrive si disegna per quello spazio.

- Il campo in cui si scrive e la sua domanda restano visibili insieme; il pulsante per proseguire sta appena sopra la tastiera.
- Con la tastiera aperta spariscono la barra in basso, i disegni e «Quello che ho capito»; la testata si accorcia.
- Mai due cose importanti insieme: se dopo aver scritto si sceglie da tessere (categorie, giorno), le tessere scorrono sotto l'importo,
  e scorrere o toccare una scelta chiude la tastiera.
- La tastiera si apre da sola solo dove scrivere è il primo gesto (importo di una spesa, quanto c'è sul conto); mai dove si può
  rispondere toccando.
- Tipo giusto: cifre con la virgola per i soldi, sole cifre per il giorno. «Avanti» sulla tastiera passa al campo dopo, sull'ultimo
  conferma il passo.
- Il giorno del mese si tocca, non si scrive.
- Il prototipo ha un interruttore «Tastiera» che ne disegna una finta, solo in formato telefono. La prova vera si fa su un telefono, prima
  di pubblicare.

## Che cosa chiederà codice nuovo

- Database: quanto serve ed entro quando per ciò che si mette da parte.
- Logica: la cifra «Puoi ancora spendere», «già uscito questo mese», più conti al primo avvio, correggere il saldo dal riepilogo,
  riprendere l'intervista, un invito che si chiude. Riferimenti ai file nel parere, riassunti qui il 2026-12-22.
- Aspetto: uno solo, quello scelto; offrirne più di uno nell'app è un lavoro in più. Un aspetto chiaro costa più di uno scuro.

## Scelta del coordinatore diversa dal parere

Il parere voleva «Notte» (colori di oggi, forme nuove) al posto di «Colori». Non accolto: l'utente ha chiesto di rifare la grafica.
