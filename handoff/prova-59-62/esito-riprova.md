# Esito della riprova (2026-12-23, commit 9e28793)

## A: area spese (`live-testing`, utente giro-rosa)

Corretti a posto: 33, 34 (contrasto di «Salvo…» da 1,1 a 6,4), 35, 36, 42 (24px liberi). Provati anche 3, 7, 10, 12, 19, 23, 24, 27, 29, 59.7 e a occhio 1, 2, 12, 18, 20
in Luce e Sera. Spesa segnata, modificata ed eliminata: saldo e limite tornano alla base. Nessuna chiamata fallita.

Difetti nuovi, mandati alla 60:
1. LIEVE: dopo «Sì, elimina» di una spesa è «Salva» a scrivere «Salvo…».
2. LIEVE: Categorie, scritta e tasto «Aggiungi» attaccati (0px).
3. DA CAPIRE: 390x430, «Sposta soldi», il primo clic sulla tendina «Prendili da» fa scorrere il pannello di 63px.

Non provati: 25 (la tendina nativa non si apre nel browser integrato: da guardare su un telefono vero), Maiusc+clic vero appena fuori dalla casella.
La Tessera mensa in «Altro» non ha «Controlla il saldo» né «Spostamento automatico»: da capire se è voluto, non blocca.

## B: altre pagine (`live-testing`, utente prova57-uno)

Tutti i difetti corretti sono a posto (37-41). Provati anche 59.1, 59.4 (in un iframe, non una vera riapertura), 59.5, 59.10, 59.11, 59.12, 61.13, 61.14, 32.
Nessuno scorrimento di lato, contrasto minimo 5,22, fuoco sempre sul titolo, nessuna chiamata fallita.

Difetti nuovi, mandati alla 60:
1. SERIO: la guida del «?» (`.aiuto-pannello`) sul telefono esce dallo schermo e non scorre (Movimenti 390x844: alta 986, top -71). Non si sa se c'era già.
2. LIEVE: revocando una chiave agente il blocco «Copia adesso le istruzioni» resta a schermo.
3. LIEVE: «Entra con Google» in Arial.
4. LIEVE: «Non più attive», fondo evidenziato senza margine laterale.

Non è un difetto: nel modulo della collezione Invio sull'ultimo campo non salva, e non salvava nemmeno prima.
Mai provati: tastiera vera del telefono, riapertura vera dall'icona, contrasto elevato di Windows, lettore di schermo, «Fa da fondo» (59.11).
