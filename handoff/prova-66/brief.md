# Prova nel browser della 66, «Ti aiuto io» (23/12, main 41ca123)

Leggi prima `handoff/prova-65/brief.md`: valgono accesso, regole della scheda, limite di turni e cose già note (non i suoi indirizzi né i suoi giri).
I passi 1-28, col risultato atteso, stanno in `handoff/66-ti-aiuto-io/resoconto.md` («Passi per la prova nel browser»); lì «FUORI SCOPE» e
«DA RATIFICARE» dicono i limiti già noti. L'aspetto approvato è `handoff/66-ti-aiuto-io/interfaccia.md`. Alcuni testi dei passi sono abbreviati:
fa fede il senso, e un testo diverso si riporta.

Dati già caricati (`handoff/direzione-visiva/dati-di-prova/semina_66.sql`), uguali per Anna (`a`) e Bruno (`b`):
- «Aiuto 1» e «Aiuto 2»: «Conto» principale da 1.000 con due spese di dicembre (60 in «Spesa», 40 in «Ristoranti»), quindi 900; «Secondo conto»
  da 300; un limite già esistente su «Spesa» da 300.
- «Aiuto un conto»: come sopra, ma col solo «Conto». «Aiuto senza conti»: nessun conto.
- «Aiuto fermo»: «Conto», «Secondo conto» e «Contanti», saldi controllati l'ultima volta 45 giorni fa.
- «Vuoto 13» e «Vuoto 14»: vuoti, per l'intervista. «Condiviso» è di Carla (`c`).

Non rilanciare la semina: cancellerebbe gli spazi degli altri giri. Nessuna scrittura diretta nel database.

| Giro | Indirizzo | Account | Larghezza | Passi | Spazi |
|---|---|---|---|---|---|
| A | `http://localhost:5077` | `a` | 390 | 1-14 | «Aiuto 1», «Aiuto un conto», «Aiuto senza conti» |
| B | `http://127.0.0.1:5077` | `b` | 1280 (il passo 1 anche a 900) | 1-14 | «Aiuto 1», «Aiuto un conto», «Aiuto senza conti» |
| C | `http://c.localhost:5077` | `a` | 390 | 15-28 | «Aiuto 2», «Aiuto fermo», «Vuoto 13», «Vuoto 14» |
| D | `http://d.localhost:5077` | `b` | 1280 | 15-28 (non 26) | «Aiuto 2», «Aiuto fermo», «Vuoto 13», «Vuoto 14» |

I quattro giri vanno in parallelo: usa solo il tuo indirizzo e i tuoi spazi. Se il tuo indirizzo non si apre, dillo subito e fermati.
Verifica `innerWidth` a ogni passo: l'emulazione della larghezza si scioglie da sola. Luce, Sera e Colori ai passi 1, 3, 6, 12 (giri A e B): contrasto,
testo tagliato, pulsanti fuori dai bordi. Dopo ogni «Annulla» o doppio tocco conta le scritture nelle chiamate al server.
La tastiera del telefono non si apre qui: si imita con un'altezza di 430 px, e lo si dice.

Consegna: esito per passo (OK, KO, parziale, non provato), cifre lette, difetti con come rifarli e gravità. Non modificare file.
