# Esito della prova nel browser di 63 e 64 (2026-12-23)

Copia di prova sul database locale con dati finti. A1 e B1 sul codice 2552e6c, dal giro 2 in poi su d1a48d9. Nessun difetto bloccante o serio
finora. I rapporti sono degli agenti `live-testing`; qui restano i difetti, a chi vanno e se sono chiusi.

## Giri

| Giro | Passi | Esito |
|---|---|---|
| A1 | 63.1-63.7, 63.10 | 7 OK, 1 difetto lieve |
| B1 | 64.1-64.8 | 8 OK (64.1 completata in B2) |
| B2 | 64.1, 64.10-64.14 | 5 OK, 1 difetto lieve |
| A2 | 63.8, 63.11-63.19, 63.21, entrata sulla carta | 12 OK (caso Hype dell'utente: il saldo sale, anche assegnando la carta dopo) |
| B3 | 63.36, 63.38, passata generale, 64.15 | OK, 3 difetti lievi; movimento dello sfondo non provabile a pannello nascosto |
| A3 | 63.22-63.32, entrata dopo «Torna: è giusto così» | 13 OK, 2 difetti lievi |
| A4 | 63.9, 63.20, 63.33-63.35, 63.37 | in corso |

## Difetti per la 63

1. «Come ci arrivo», 390: gli € dei totali sono 16 px più a sinistra di quelli delle righe (346,4 contro 362,4). Il margine dei totali compensa una
   freccia che nelle righe non c'è; le righe non sembrano toccabili.
2. Stesso pannello, con un'entrata futura: «Quanto c'è adesso» mostra 524,40 € con dentro i 50 € non arrivati, poi li toglie con «− 50,00 €».
   Il meno lì ha uno spazio, negli altri importi no.
3. Un avviso resta visibile cambiando spazio (col puntatore sopra): in uno spazio si legge la cifra dell'altro.
4. «Come ci arrivo» aperto dal collegamento e chiuso con Esc: il fuoco va alla cifra, non al collegamento.
5. Home, striscia «Questo mese»: «Per categoria…» parte a x=88 e le altre righe a x=32 (390); a 1280 finisce da sola a destra.
6. Home: «Fondi», «Note recenti», «Collezioni recenti» sono etichette grigie da 13 px, le altre sezioni titoli da 20 px.
7. «Ultime spese», 390: la seconda riga va su 2-3 righe con «20/12/2026», mentre sopra si legge «Il 27 dicembre».

8. «Segna una spesa»: la data «Ieri» di una bozza chiusa senza importo resta alla riapertura, e il tocco sulla categoria salverebbe col giorno sbagliato.
9. «No, non ancora»: l'avviso dice «Da pagare dal 5 dicembre», la riga in «Deve ancora uscire» dice «Il 31 dicembre».

## Difetti per la 64 (corretti in 2f59a38, uniti in e3f5466, da riprovare)

1. «Nuova carta o salvadanaio», 390: il menu «Che cos'è» taglia «Un conto, una carta o contanti: ci pago» (312 px di testo in 296).
2. Dopo il salvataggio riuscito a metà, «Nome», «Quanto c'è adesso?» e «Alla data» sono bloccati ma identici a quando erano liberi.
3. «Sposta soldi», nome già usato: il campo non ha `aria-invalid`.
4. «Sposta soldi»: scegliendo in «Prendili da» la carta che è ancora in «Mettili in», esce subito in rosso «Scegli due carte diverse.».

## Difetti della passata generale (dopo la pubblicazione, insieme alla 66)

1. Limiti e Categorie, 390: il collegamento «Impostazioni delle spese» copre i 7 px in alto del «?».
2. «Sposta soldi», 1280: il pulsante in fondo sporge di 15 px a destra dei campi.
3. Home: il collegamento «Carte» di «Fondi» si sovrappone di 4 px alla riga sotto (da ricontrollare dopo il ritocco 6 della 63).

Annotati, non difetti: un salvadanaio non si può eliminare, solo nascondere, anche senza movimenti; «Sposta» non avvisa se l'importo supera il saldo.
