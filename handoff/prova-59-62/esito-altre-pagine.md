# Esito della prova B: aspetti e altre pagine (2026-12-23, `live-testing`, utente prova57-uno, main b34c58f)

Nessun difetto grave nei passi provati. Leggibilità misurata su 13 pagine per 3 aspetti a 390 e 1280: nessuno scorrimento di lato, contrasto minimo
5,22 (Luce), 5,93 (Colori), 6,01 (Sera). Tastiera solo approssimata a 390x430.

## Difetti, tutti LIEVI
1. 390, foglio «Altro» aperto: dopo Spazi, Profilo, Informativa, Segnala il Tab esce alla pagina dietro, coperta dal foglio.
2. Spazi, «Passa a questo»: il fuoco va su `body`. Lo stesso dopo aver ritoccato Spazi nel foglio «Altro».
3. 390, Home «Gestisci questo spazio»: bersaglio 160x18, guida 48.
4. 1280, Informativa «Segnala un problema»: bersaglio 170x21.
5. Moduli di collezione ed elemento: `enterkeyhint="done"` su tutti i campi; la guida vuole `next`, salvo l'ultimo.
6. L'elenco Spazi dice «condiviso, l'hai creato tu» per uno spazio dove si è soli; la sua pagina dice «Lo vedi solo tu».
7. Anteprima delle schede nota col testo grezzo «[ ] prima [x] seconda».
8. «Nuova nota» apre una pagina intitolata «Nota»; «Nuova collezione» apre «Collezione».
9. 390x430, nota: a sinistra di «Fatto» una barra beige vuota che pare un campo.
10. 390, Carte: il pulsante fisso «+ Segna spesa» copre in parte l'ultima riga («Vacanze»).

Da decidere con l'utente: l'Informativa mostra ancora i segnaposto [TITOLARE], [EMAIL], [REGIONE].
Console: solo il service worker di sviluppo. Rete non letta.

## Non provati, da fare nella riprova
59.1 e 59.4 apertura a freddo; 59.5 valore inventato in `eton.aspetto`; 59.10 chiave agente e limiti; 59.11 interruttore disattivato; 59.12 e 61.14 grafo di Benvenuto,
in Luce e Colori e a 1280; 61.13 `eton.tutorial.*`; passo 32 (serve una chiave agente revocata). Mai da un agente: telefono vero, lettore di schermo.
Dopo «Esci» la sessione di prova va rimessa a mano nel browser: Benvenuto offre solo Google.
