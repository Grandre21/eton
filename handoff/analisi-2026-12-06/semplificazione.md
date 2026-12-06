# Eton — come semplificare l'uso (prova con utenti inesperti, 6 dicembre 2026)

Fonte: quattro prove sul prototipo `handoff/direzione-visiva/prototipo-app.html`, una per variante grafica (A, B, C, D), in `handoff/direzione-visiva/prova-utenti/esito-A.md` … `esito-D.md`. In ognuna un agente impersona Rosa, 66 anni, poco pratica di telefono, sugli stessi 7 compiti, con schermo largo 390 px. Giudice: `tech-advisor`, 2026-12-06.

Vincolo: nessuna funzione si perde. Ogni voce dice cosa resta intatto.

Esito dei compiti: tre compiti sono riusciti in tutte le prove: segnare una spesa, capire se si spende più del mese scorso, correggere un importo. La lista con le spunte e l'invito sono riusciti «a fatica» in 4 prove su 4. La fine delle rate è fallita in 3 su 4. Le difficoltà sono le stesse in tutte le varianti: dipendono da parole e percorsi, non dallo stile.

## Scelta della variante

Il giudice conferma D (base B, libro mastro), con tre correzioni prese da C. Le prove non distinguono fra gli impianti: voti A 6/7/6, B 6/7/6, C 7/7/7, D 6/6/7, con quattro giudici diversi. Nessuna prova nomina filo, anelli o grafo. La scelta dell'impianto poggia quindi sul consenso della notte (`handoff/consenso-2026-12-06/esito.md`, voce 02) e sull'assenza di prove contrarie. Confidenza media.

Le tre correzioni da C:
1. Il confronto col mese scorso usa la forma corta su una riga, con la freccia e una nota sotto. È l'unica prova con esito «capito subito».
2. Le etichette di sezione sono in minuscolo, nel carattere del testo, a 13-14 px. Oggi sono a 11 px, in maiuscolo e in carattere monospazio.
3. Ogni blocco ha un'etichetta sola. Oggi B e D ripetono etichetta e dettaglio con lo stesso testo.

Rischi:
- C ha i numeri migliori.
- Le etichette di C tolgono un tratto del libro mastro, quindi il proprietario vede D corretta prima che si scriva la guida.
- Lo stile non ripara gli inciampi, che sono di contenuto.

## Semplificazioni, in ordine di impatto

### 1. Rate: scrivere quando finiscono
- Oggi: la riga dice «rata 4/10 · prossima 18 dicembre». La data dell'ultima rata non c'è e Rosa deve contare i mesi. «4/10» non dice se la quarta è pagata o da pagare.
- Cambia: nella riga e nel dettaglio compare «Ultima rata: 18 maggio 2027 · ne restano 6». Al posto di «rata 4/10» si scrive «4 pagate su 10».
- Segnalata da: 4/4 (compito fallito in B, C, D; a fatica in A).
- Resta intatto: il piano a rate e le sue scadenze. Si aggiunge solo un testo calcolato.
- Costo: piccolo.
- A margine: la stessa scritta ha due significati. In «Ricorrenti e rate» conta le rate pagate, nelle spese previste indica la prossima (`prototipo-app.html:1416` e `:1348`).

### 2. Note: una lista con le spunte senza segni da programmatore
- Oggi: il tasto «Spunta» scrive «- [ ]» nel testo. Le caselle vere si vedono solo in «Anteprima». Invio non crea la casella successiva. Il tasto del grassetto si chiama «G».
- Cambia, in tre passi separabili:
  - a) Nomi interi: «Grassetto», «Casella da spuntare», «Vedi la lista» al posto di «Anteprima»; nessun segno nel testo di esempio. Costo piccolo.
  - b) Invio dopo una casella ne crea un'altra; Invio su una casella vuota chiude la lista. Costo piccolo.
  - c) Caselle vere già mentre si scrive. Costo grande.
- Segnalata da: 4/4 (a fatica in tutte).
- Resta intatto: il testo salvato è lo stesso di oggi, e chi vuole scrivere i segni a mano può continuare.
- Costo: piccolo per a e b, grande per c. Si parte da a e b.

### 3. Invitare una persona: un tasto che lo dice
- Oggi: nella lista degli spazi non c'è «Invita». Si arriva al codice aprendo lo spazio, e c'è solo «Copia». «Entra con un codice» sembra la strada giusta ed è quella sbagliata. «Gestisci gli spazi» è un link piccolo.
- Cambia:
  - un tasto «Invita una persona» sulla riga dello spazio e nella sua pagina;
  - dentro, «Invia l'invito» apre la condivisione del telefono (WhatsApp, messaggi) con una frase già scritta per chi riceve; «Copia» resta accanto;
  - «Entra con un codice» diventa «Ho ricevuto un codice».
- Segnalata da: 4/4 (a fatica in tutte).
- Resta intatto: il codice d'invito e il suo funzionamento. Il tasto si mostra solo a chi oggi può vedere il codice (consenso, voce 01: codice visibile al solo proprietario).
- Costo: medio.

### 4. «Salva» sempre visibile quando si segna una spesa
- Oggi: il modulo è più alto dello schermo (973 px su 776 misurati in A). «Salva» sta sotto gli interruttori «A rate» e «Ricorrente» e va cercato scorrendo. Con la tastiera aperta lo spazio è ancora meno.
- Cambia: «Salva» resta fisso in fondo al modulo. «A rate» e «Ricorrente» stanno in una riga chiusa, «Si ripete o è a rate?», con una frase semplice per ciascuno: «Si ripete ogni mese», «La paghi in più volte».
- Segnalata da: 4/4 per «Salva»; 2/4 per gli interruttori (B, C).
- Resta intatto: rate e ricorrenze si creano dallo stesso modulo, con un tocco in più.
- Costo: piccolo.

### 5. Il tasto «+» dice cosa fa, e Budget e Rate si trovano senza «Altro»
- Oggi: il «+» non ha scritta. «Budget» e «Ricorrenti e rate» stanno dietro «Altro → Tutte le pagine», e Rosa cerca le rate sotto «Spese».
- Cambia:
  - il «+» diventa «+ Segna spesa»;
  - in Spese c'è un collegamento «Rate e abbonamenti»;
  - in Home «Vedi i budget» è un pulsante vero, non un link alto 20 px.
- Segnalata da: 3/4 per il «+» (A, B, D); 2/4 per i percorsi (A, D).
- Resta intatto: la barra in basso e la pagina «Altro» restano come sono; si aggiungono scorciatoie.
- Costo: piccolo.

### 6. Toccare un budget porta al budget
- Oggi: la riga del budget in Home apre la lista delle spese con la scritta «Filtro attivo». Il filtro resta acceso anche quando si torna a Spese dalla barra in basso.
- Cambia:
  - la riga porta alla pagina Budget, e da lì c'è «Vedi le spese di questo budget»;
  - «Filtro attivo» diventa «Stai vedendo solo: Spesa · Mostra tutto»;
  - il filtro si spegne tornando a Spese dalla barra.
- Segnalata da: 2/4 (B, C); il filtro che resta acceso 1/4 (C).
- Resta intatto: la lista filtrata per budget, raggiungibile dalla pagina Budget.
- Costo: piccolo.

### 7. I tasti che cancellano lontani da quelli che salvano
- Oggi:
  - «Elimina», rosso, sta a un dito da «Salva» nella spesa;
  - «Elimina la nota» sta subito sotto l'editor;
  - «Ferma il piano» sta sotto «Salva»;
  - «Rimuovi» sta accanto a «Copia».
- Cambia: le azioni che cancellano stanno in fondo, staccate, e chiedono conferma con una frase che dice cosa si perde.
- Segnalata da: 3/4 (A, B, C).
- Resta intatto: tutte le cancellazioni. Nessuna prova le ha eseguite, quindi non si sa se la conferma c'è già.
- Costo: piccolo.

### 8. I confronti scritti in parole
- Oggi: la Home dice «+1,4% rispetto a novembre allo stesso giorno · +15 €».
  - Il «·» resta appeso a fine riga e l'importo va a capo (A, B).
  - Non si capisce se è un bene o un male (A, D).
  - «Allo stesso giorno» suona da ragioniere.
  - Nei budget si legge «oltre di 7 €» e «ogni mese, finché non lo chiudi».
- Cambia:
  - forma corta su una riga con la freccia, come nella variante C;
  - in più, la frase «Hai speso 15 € in più di novembre» e la nota piccola «confronto fino al 6 del mese»;
  - nei budget, «Hai superato di 7 € il limite di 200 €».
- Segnalata da: 3/4 con difficoltà (A, B, D); in C la forma corta è stata capita subito.
- Resta intatto: gli stessi numeri e lo stesso confronto.
- Costo: piccolo.

### 9. Scritte piccole più grandi e in minuscolo
- Oggi: in A, B e D le etichette di sezione e la barra in basso sono a 11-12 px, in maiuscolo e in carattere da macchina da scrivere.
- Cambia: etichette in minuscolo normale, almeno 13-14 px; nessun testo da leggere sotto i 12 px.
- Segnalata da: 4/4 come nota di leggibilità; richiesta esplicita in D.
- Resta intatto: tutto. Va ricontrollato che i titoli lunghi non vadano a capo male.
- Costo: piccolo.

### 10. Piccoli aiuti
- Sopra la lista delle spese: «Tocca una spesa per modificarla». Oggi l'aiuto sta in fondo. (1/4, D)
- Toccando l'importo da correggere, la cifra si seleziona da sola. (1/4, B)
- Se il budget per quella categoria c'è già, al posto del rifiuto «C'è già un budget…» si propone «Modificalo». (1/4, A)
- Resta intatto: tutto. Costo piccolo per ciascuno.

## Difetti tecnici del prototipo da non portare nell'app vera
- Pulsanti senza nome per chi usa la lettura vocale:
  - barra in basso (4/4);
  - caselle delle note, lette come «on» (4/4);
  - righe delle spese (B);
  - riquadri Casa e Profilo (C);
  - pulsanti di «Da tenere d'occhio» (A);
  - «Salva» nei fogli non è un vero pulsante (D).
- Il «+» copre l'ultima riga della Home e un importo in Spese (A, B, D): serve spazio vuoto in fondo alle liste.
- Il messaggio di conferma (*toast*) copre una riga per qualche secondo (A, B, C); in C è anche piccolo e poco contrastato.
- Etichette doppie sulla stessa riga (D):
  - «Avvisi · 1 nuovo … 1 nuovo»;
  - «25 giorni alla fine» due volte;
  - «12 movimenti» due volte.
  Nascono dall'impianto di B e D, che mostra due etichette con lo stesso testo (`prototipo-app.html:1159`, `:252`).
- «Avvisi · 1 nuovo» con quattro righe elencate (B).
- Una nota appena creata mostra già «Salvata» e il titolo due volte (B).
- Nelle spese ricorrenti il simbolo € va a capo sotto la cifra (C).
- Bersagli troppo piccoli: «Vedi i budget» 79×20 px, «Mese successivo» largo 31 px (D).
- «rata 4/10» ha due significati in due pagine (vedi voce 1).
- Solo della copia di prova, da ignorare: il selettore A/B/C/D segna D anche quando la variante è A.
- Ciò che va bene in 4 prove su 4: nessun errore in console e nessuno scorrimento orizzontale. Il contrasto minimo sta fra 5,6:1 e 6,1:1, sopra la soglia di 4,5:1, ma su testi di 11-12 px.

## Limiti delle prove
- Una sola persona simulata e un agente diverso per variante: i voti non sono confrontabili fra loro. Lo stesso contenuto ha avuto esiti diversi: rate «a fatica» in A e «fallito» nelle altre; budget da 0 a 8 clic con la stessa Home.
- Un agente non è una persona di 66 anni: legge tutto, non si scoraggia e non ha la tastiera del telefono che copre mezzo schermo. Le difficoltà reali saranno maggiori, non minori.
- Il prototipo non salva i dati. La copia negli appunti non è stata verificata e l'invio dell'invito non è stato provato.
- Le azioni che cancellano non sono state eseguite.
- Non tutto è stato aperto: in B mancano Collezioni, tabella e profilo; in D «Modifica budget» e il cambio di spazio.
- Il contrasto è stato misurato su pagine diverse da prova a prova (in C su una pagina sola) e, in D, senza lo sfondo decorativo.
- Nessuna prova ha giudicato filo, anelli o grafo: su ciò che distingue le direzioni le prove non dicono nulla.
