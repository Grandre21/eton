# Eton · Direzione visiva — approvata il 2026-12-22

Approvata il 2026-12-22 — utente (chat), alla domanda «Quale aspetto scegli per Eton: Luce, Sera o Colori?»: «ma teniamole tutte no».
I tre aspetti sono **tutti in vigore**, e chi usa l'app sceglie il suo.

- **Pagina di riferimento:** `docs/direzione-visiva.html`, un file solo, navigabile, con dati finti.
- **Sostituisce** le due guide del 17 dicembre: `storico/docs/direzione-visiva-2026-12-17.md` e
  `storico/docs/direzione-visiva-area-spese-2026-12-17.md`.
- **L'app in produzione ha ancora l'aspetto di prima**, finché le unità di codice non portano questo. Fino ad allora le correzioni
  all'app di oggi seguono le due guide in `storico/`.
- **Da dove vengono i valori:** tutti dalla pagina di riferimento, col nome della variabile CSS. Cercando il nome in quel file si trova il valore.
- **Contrasti:** calcolati dai colori scritti nel file (formula WCAG 2), non misurati sullo schermo.
- **Chi ha provato che cosa:** il 2026-12-22 Rosa e Dario, due agenti che recitano persone poco esperte, in un browser a 390 px con la
  tastiera finta. Le correzioni nate da loro le ha riguardate in parte il coordinatore, a 390 e 1280 px. Le ultime (il tocco che si perdeva con
  la tastiera aperta, la scelta dell'aspetto nel Profilo) sono provate solo con script, che non vedono la resa.
- **Mai provati:** una tastiera vera del telefono, un lettore di schermo.

## 1. Principi

Ognuno si può controllare guardando una schermata.

1. **Una cosa importante per blocco.** In ogni blocco un solo elemento è più grande degli altri. In Home è la cifra.
2. **Separa lo spazio, non una riga.** Nessun filetto fra le righe di un elenco né attorno alle schede.
3. **Niente angoli vivi.** Ogni superficie, campo e barra ha un raggio della scala.
4. **Si legge senza sforzo.** Testo base `--t-md`, niente sotto `--t-xs`; un solo carattere in tutta l'app.
5. **Un colore solo si preme.** Chi vede quel colore sa che può toccare. Il verde constata, e non si preme.
6. **Il colore non è mai da solo.** Errore, limite superato e «fatto» hanno sempre anche una parola o un segno.
7. **Si chiede una cosa alla volta.** Una domanda per schermata, sempre con una via d'uscita, e niente va perso.
8. **Un elenco resta un elenco.** Le schede affiancate servono solo per cose che si confrontano (carte, note, collezioni).

### I tre aspetti

- **Partenza:** Colori, per chi non ha ancora scelto. *Scelta del coordinatore, da ratificare.*
- **Dove si cambia:** nel Profilo, blocco «Aspetto». Un tocco cambia subito tutta l'app, senza «Salva». Vale solo su quel dispositivo.
- **All'apertura** la scelta si applica prima che la pagina si disegni: mai un lampo dell'aspetto sbagliato.
- **Come è fatto:** l'attributo `data-aspetto` sulla radice della pagina cambia i valori delle variabili del §3; testi, misure e disposizione restano uguali.
- **Ogni componente usa solo le variabili per ruolo**, mai un colore scritto a mano. Due eccezioni: i disegni
  hanno tinte proprie per aspetto, e in Colori le icone sopra una scheda tinta hanno il fondo `--scheda`.
- **Un colore nuovo** entra solo in tutti e tre gli aspetti insieme, col contrasto controllato in ognuno.
- **Ogni schermata nuova** si guarda in tutti e tre prima di dirla finita.

## 2. Comune ai tre aspetti

### Caratteri
Inter ovunque (`"Inter",system-ui,sans-serif`), dal file `wwwroot/fonts/inter.woff2`. Titoli e cifre grandi in peso 700, nomi e pulsanti
600, testo 400. Titoli con spaziatura `-.02em` e interlinea `1.2`; testo con interlinea `1.5`. Le cifre sono in `tabular-nums`, con due
decimali sempre, a destra negli elenchi, col segno meno vero (−). Dove i centesimi sono più piccoli non scendono sotto `13px` (`max(13px,.72em)`).
Nei totali del giorno e in «Come ci arrivo» cifre e simbolo € stanno in colonna; il simbolo c'è anche sulle entrate.

### Scala dei testi
| Variabile | Valore | Uso |
|---|---|---|
| `--t-xs` | `.8125rem` | nomi della barra in basso, etichette piccole: è il minimo |
| `--t-sm` | `.9375rem` | seconda riga degli elenchi, spiegazioni, etichette dei campi |
| `--t-md` | `1.0625rem` | testo, righe, pulsanti, campi |
| `--t-lg` | `1.25rem` | titolo di blocco, nome in evidenza |
| `--t-xl` | `1.75rem` | titolo di pagina sul telefono, titolo della domanda |
| `--t-2xl` | `2.25rem` | titolo di pagina da 900px, saldo di una carta |
| `--t-cifra` | `3.25rem` | cifra della Home; `4rem` da 480px |

### Spazi
| Variabile | Valore | Uso |
|---|---|---|
| `--s1` | `4px` | fra testo e testo dello stesso elemento |
| `--s2` | `8px` | fra pulsanti vicini |
| `--s3` | `12px` | fra icona e testo |
| `--s4` | `16px` | margine della pagina, spazio fra due schede sul telefono |
| `--s5` | `24px` | fra due schede da 1100px, sotto la testata |
| `--s6` | `32px` | margine della pagina da 900px |
| `--s7` | `56px` | fondo della pagina da 900px |

Dentro una scheda: `20px`, `24px` da 600px. Tutto ciò che si tocca è alto almeno `--tocco` (`48px`). La barra in basso è alta
`--nav-h` (`72px`), e la pagina finisce sempre sopra di lei.

### Raggi
| Variabile | Valore | Uso |
|---|---|---|
| `--raggio` | `22px` | schede, avviso in basso |
| `--raggio-m` | `16px` | campi, righe al passaggio, riquadri dentro una scheda |
| `--raggio-s` | `12px` | voci dei menu a tendina |
| senza variabile | `28px` | blocco della cifra, pannelli |
| senza variabile | `99px` | pulsanti, filtri, barre |

Icone, avatar e segni sono tondi (`50%`).

### Ombre
`--ombra` stacca le schede solo in Luce: in Sera e Colori vale `none`, perché le stacca già il fondo. `--ombra-alta` è per ciò che sta
sopra la pagina: pannelli, avviso, menu a tendina. `--ombra-su` (`0 -6px 24px rgba(20,12,24,.10)`), uguale nei tre, è per ciò che sta fisso in basso: la barra
e il piede dell'intervista. Nessuna ombra colorata.

### Movimento
| Variabile | Valore | Uso |
|---|---|---|
| `--moto` | `cubic-bezier(.22,.8,.3,1)` | tutti gli spostamenti |
| `--breve` | `.18s` | passaggio, premuto, cambio di stato |
| `--calmo` | `.32s` | blocchi che si aprono e chiudono |

Pannelli e intervista entrano in `.34s` e `.3s`; le schede compaiono in `.42s`, una dopo l'altra di `45ms`. Niente rimbalzi, niente che si
ripete all'infinito. L'app non segue l'impostazione di sistema che riduce le animazioni: è una scelta del proprietario, non si aggiunge.

### Sfondo neurale
Un disegno fisso dietro tutto, mai sotto un testo: ciò che sta fuori dalle schede ha dietro una striscia di `--sfondo` sfumata ai bordi.

| Che cosa | Valore nel file |
|---|---|
| Nodi, distanza dei fili, fili per nodo | `QUANTI = 46`, `DIST = 1`, `MAXGRADO = 3` |
| Raggio dei nodi | `(3 + 7 * n.k)`, più grandi se vicini |
| Rotazione | `t * .012` |
| Fili | spessore `1.5`, opacità `.08 + i * .12` secondo la profondità |
| Impulsi | al massimo due insieme (`impulsi.length < 2`), uno ogni `4 + caso() * 4` secondi, senza luce additiva |
| Tinte e intensità | `--neurale-tinta`, `--neurale-impulso`, `--neurale-intensita`, una per aspetto |

## 3. Colori per ruolo

Il ruolo è uguale nei tre aspetti; cambia solo il valore. «Contrasto» è il rapporto più basso fra quel colore e i fondi su cui può stare.
Soglie: 4,5 per i testi, 3 per bordi dei campi, barre e fuoco.

### Luce
| Variabile | Valore | Ruolo | Contrasto |
|---|---|---|---|
| `--sfondo` | `#EDF3FA` | fondo della pagina | — |
| `--scheda` | `#FFFFFF` | schede, pannelli, campi | — |
| `--scheda-2` | `#F2F6FC` | riquadri dentro una scheda, tessere | — |
| `--eroe` | `#D9E7FD` | blocco della cifra e degli esiti | — |
| `--testo` | `#18233A` | testo principale | 12,5 su `--eroe` |
| `--testo-tenue` | `#4E5C76` | testo secondario | 5,2 su `--spento` |
| `--premi` | `#1D57D0` | si preme: fondo dei pulsanti | 5,3 su `--premi-tenue` |
| `--premi-su` | `#1748B0` | lo stesso, al passaggio | — |
| `--su-premi` | `#FFFFFF` | testo sopra i pulsanti | 6,3 su `--premi` |
| `--premi-testo` | `#1B4FBF` | si preme: testo e icone | 5,7 su `--eroe` |
| `--premi-tenue` | `#E4EDFD` | scelto, al passaggio, pulsante secondario | — |
| `--bene` | `#17703F` | si constata: entrate, fatto | 5,2 su `--premi-tenue` |
| `--bene-tenue` | `#DDF2E4` | fondo di «fatto» e «nuovo» | — |
| `--errore` | `#B3261E` | errore, sotto zero, eliminare | 5,2 su `--eroe` |
| `--su-errore` | `#FFFFFF` | testo sopra il fondo d'errore | 6,5 su `--errore` |
| `--errore-tenue` | `#FDEAE8` | fondo della conferma | — |
| `--bordo-campo` | `#74839D` | bordo di campi, tessere e filtri | 3,4 su `--sfondo` |
| `--filo` | `#E3E9F2` | righe guida del grafico | — |
| `--fuoco` | `#1D57D0` | contorno di ciò che ha il fuoco | 5,0 su `--eroe` |
| `--barra` | `#3B7080` | barre e linea del grafico | 4,4 su `--barra-fondo` |
| `--barra-fondo` | `#DFE7F1` | parte vuota della barra | — |
| `--spento` | `#DDE4EE` | pulsante spento | — |
| `--tinta-spese` | `#FFFFFF` | fondo dell'area spese | — |
| `--tinta-limiti` | `#FFFFFF` | fondo dell'area limiti | — |
| `--tinta-parte` | `#FFFFFF` | fondo di «Messi da parte» | — |
| `--tinta-note` | `#FFFFFF` | fondo delle note | — |
| `--tinta-coll` | `#FFFFFF` | fondo delle collezioni | — |
| `--ico-spese` | `#E4EDFB` | fondo delle icone, spese | — |
| `--ico-limiti` | `#E4EDFB` | fondo delle icone, limiti | — |
| `--ico-parte` | `#E0F2E7` | fondo delle icone, da parte | — |
| `--ombra` | `0 1px 2px rgba(24,35,58,.05),0 10px 28px rgba(24,35,58,.06)` | ombra delle schede | — |
| `--ombra-alta` | `0 12px 44px rgba(24,35,58,.20)` | ombra di ciò che sta sopra | — |
| `--velo` | `rgba(24,35,58,.42)` | dietro un pannello | — |
| `--neurale-tinta` | `#8FB2EE` | sfondo: nodi e fili | — |
| `--neurale-impulso` | `#5FAF82` | sfondo: impulsi | — |
| `--neurale-intensita` | `.42` | sfondo: opacità | — |

### Sera
| Variabile | Valore | Ruolo | Contrasto |
|---|---|---|---|
| `--sfondo` | `#24172B` | fondo della pagina | — |
| `--scheda` | `#38263F` | schede, pannelli, campi | — |
| `--scheda-2` | `#45314D` | riquadri dentro una scheda, tessere | — |
| `--eroe` | `#63374A` | blocco della cifra e degli esiti | — |
| `--testo` | `#F8EEE9` | testo principale | 6,0 su `--ico-parte` |
| `--testo-tenue` | `#E6D6DE` | testo secondario | 6,5 su `--bene-tenue` |
| `--premi` | `#F2A98C` | si preme: fondo dei pulsanti | 4,8 su `--premi-tenue` |
| `--premi-su` | `#F7BDA5` | lo stesso, al passaggio | — |
| `--su-premi` | `#2B1512` | testo sopra i pulsanti | 8,8 su `--premi` |
| `--premi-testo` | `#FAC2AB` | si preme: testo e icone | 6,0 su `--premi-tenue` |
| `--premi-tenue` | `#5C3D4B` | scelto, al passaggio, pulsante secondario | — |
| `--bene` | `#B4DFB0` | si constata: entrate, fatto | 6,1 su `--bene-tenue` |
| `--bene-tenue` | `#374D3E` | fondo di «fatto» e «nuovo» | — |
| `--errore` | `#FFA6EE` | errore, sotto zero, eliminare | 5,3 su `--premi-tenue` |
| `--su-errore` | `#360A31` | testo sopra il fondo d'errore | 9,5 su `--errore` |
| `--errore-tenue` | `#5B2658` | fondo della conferma | — |
| `--bordo-campo` | `#BBA4B7` | bordo di campi, tessere e filtri | 5,0 su `--scheda-2` |
| `--filo` | `#513C57` | righe guida del grafico | — |
| `--fuoco` | `#FAC2AB` | contorno di ciò che ha il fuoco | 6,1 su `--eroe` |
| `--barra` | `#CDB8EA` | barre e linea del grafico | 5,1 su `--barra-fondo` |
| `--barra-fondo` | `#553F5D` | parte vuota della barra | — |
| `--spento` | `#503C4C` | pulsante spento | — |
| `--tinta-spese` | `#38263F` | fondo dell'area spese | — |
| `--tinta-limiti` | `#472A38` | fondo dell'area limiti | — |
| `--tinta-parte` | `#2F3B3C` | fondo di «Messi da parte» | — |
| `--tinta-note` | `#38263F` | fondo delle note | — |
| `--tinta-coll` | `#38263F` | fondo delle collezioni | — |
| `--ico-spese` | `#5B4166` | fondo delle icone, spese | — |
| `--ico-limiti` | `#6B4050` | fondo delle icone, limiti | — |
| `--ico-parte` | `#43604F` | fondo delle icone, da parte | — |
| `--ombra` | `none` | ombra delle schede | — |
| `--ombra-alta` | `0 14px 50px rgba(0,0,0,.5)` | ombra di ciò che sta sopra | — |
| `--velo` | `rgba(10,5,11,.62)` | dietro un pannello | — |
| `--neurale-tinta` | `#8A6277` | sfondo: nodi e fili | — |
| `--neurale-impulso` | `#F2A98C` | sfondo: impulsi | — |
| `--neurale-intensita` | `.38` | sfondo: opacità | — |

### Colori
| Variabile | Valore | Ruolo | Contrasto |
|---|---|---|---|
| `--sfondo` | `#FFF6DB` | fondo della pagina | — |
| `--scheda` | `#FFFFFF` | schede, pannelli, campi | — |
| `--scheda-2` | `#FFFBEE` | riquadri dentro una scheda, tessere | — |
| `--eroe` | `#FFDD80` | blocco della cifra e degli esiti | — |
| `--testo` | `#2C2140` | testo principale | 11,3 su `--eroe` |
| `--testo-tenue` | `#57496C` | testo secondario | 6,1 su `--eroe` |
| `--premi` | `#6A2A8C` | si preme: fondo dei pulsanti | 7,4 su `--premi-tenue` |
| `--premi-su` | `#561F74` | lo stesso, al passaggio | — |
| `--su-premi` | `#FFFFFF` | testo sopra i pulsanti | 9,0 su `--premi` |
| `--premi-testo` | `#6A2A8C` | si preme: testo e icone | 6,8 su `--eroe` |
| `--premi-tenue` | `#F1E4F8` | scelto, al passaggio, pulsante secondario | — |
| `--bene` | `#17653D` | si constata: entrate, fatto | 5,4 su `--tinta-coll` |
| `--bene-tenue` | `#D8F1E1` | fondo di «fatto» e «nuovo» | — |
| `--errore` | `#AE1F1A` | errore, sotto zero, eliminare | 5,2 su `--eroe` |
| `--su-errore` | `#FFFFFF` | testo sopra il fondo d'errore | 6,9 su `--errore` |
| `--errore-tenue` | `#FFE9E5` | fondo della conferma | — |
| `--bordo-campo` | `#85769A` | bordo di campi, tessere e filtri | 3,8 su `--sfondo` |
| `--filo` | `#EFE6D2` | righe guida del grafico | — |
| `--fuoco` | `#6A2A8C` | contorno di ciò che ha il fuoco | 6,8 su `--eroe` |
| `--barra` | `#8C4517` | barre e linea del grafico | 6,4 su `--barra-fondo` |
| `--barra-fondo` | `#FFF3E9` | parte vuota della barra | — |
| `--spento` | `#E9E1EE` | pulsante spento | — |
| `--tinta-spese` | `#FFE7A6` | fondo dell'area spese | — |
| `--tinta-limiti` | `#FFDCC6` | fondo dell'area limiti | — |
| `--tinta-parte` | `#CFF0DB` | fondo di «Messi da parte» | — |
| `--tinta-note` | `#D5EAFB` | fondo delle note | — |
| `--tinta-coll` | `#FBDAE8` | fondo delle collezioni | — |
| `--ico-spese` | `#FFE7A6` | fondo delle icone, spese | — |
| `--ico-limiti` | `#FFDCC6` | fondo delle icone, limiti | — |
| `--ico-parte` | `#CFF0DB` | fondo delle icone, da parte | — |
| `--ombra` | `none` | ombra delle schede | — |
| `--ombra-alta` | `0 14px 44px rgba(44,33,64,.22)` | ombra di ciò che sta sopra | — |
| `--velo` | `rgba(44,33,64,.44)` | dietro un pannello | — |
| `--neurale-tinta` | `#F0B94A` | sfondo: nodi e fili | — |
| `--neurale-impulso` | `#E58A6A` | sfondo: impulsi | — |
| `--neurale-intensita` | `.42` | sfondo: opacità | — |

**Come si usano**
- **Luce**: il più vicino all'app di oggi. Il blu si preme, il verde constata. Le aree non hanno tinta.
- **Sera**: scuro e caldo. Il pesca si preme, il salvia constata. L'errore è un magenta freddo, lontano dal pesca in tinta.
- **Colori**: una tinta per area, solo sui fondi di schede e icone, mai su testo o pulsanti. Il melanzana si preme, in tutta l'app.

**Disegni.** Tutti e tre gli aspetti li hanno: saluto, blocchi vuoti, sotto elenchi corti. Il soggetto è di Eton: la rete di punti che collega
monete e foglietti. Cambia la lingua: linee sottili in Luce, luci sul buio in Sera, forme piene in Colori. Mai facce né mascotte.

## 4. Componenti e stati

Dove uno stato non è scritto, il componente non ce l'ha.

**Stati comuni.** Passaggio: il fondo diventa `--premi-tenue`. Fuoco: contorno `3px` `--fuoco`, staccato di `3px`. Spento: fondo `--spento`,
testo `--testo-tenue`, cursore vietato, `aria-disabled` o `disabled`; toccandolo si legge che cosa manca, e non si salva niente.

| Componente | Normale | Passaggio e premuto | Errore, spento, attesa |
|---|---|---|---|
| **Testata di pagina** | titolo `--t-xl`, frase sotto in `--testo-tenue`; niente etichetta sopra il titolo. Sul telefono, sopra, lo spazio in uso e l'avatar | — | — |
| **Scheda** | fondo `--scheda`, `--raggio`, `--ombra`; il titolo è `--t-lg` | non si preme: si premono le sue righe | — |
| **Blocco richiudibile** | freccia, titolo, seconda riga e totale; tutta l'intestazione si tocca, alta almeno `68px` | la freccia ruota di 90 gradi, il corpo si apre in `--calmo` | chiuso, il contenuto non riceve il fuoco |
| **Riga di movimento** | icona tonda `44px`, nome in 600, una sola riga secondaria `--testo-tenue` (carta, chi, rata), importo a destra; alta almeno `64px`. Il titolo del gruppo è il giorno: «Oggi», «Ieri», «Venerdì 4 dicembre». Le entrate in `--bene` col segno più | fondo `--premi-tenue` | appena segnata: fondo `--bene-tenue` che sfuma in `1.8s` |
| **Cifra della Home** | fondo `--eroe`, frase, cifra `--t-cifra`, «fino al», poi la data del saldo; toccando la cifra si apre «Come ci arrivo» | fondo `--scheda` dietro la cifra | sotto zero: «Ti mancano», cifra in `--errore`. Senza conti: la domanda, mai una cifra finta |
| **Limite** | due righe: icona e nome, poi «restano 95,20 € di 120,00»; barra `12px` in `--barra` su `--barra-fondo` | fondo `--premi-tenue`; toccarlo apre «Segna una spesa» già su quella categoria | oltre: la frase diventa «oltre di X €», in `--errore` e in 700, come la barra |
| **Voce di «Ogni mese»** | il giorno è il titolo («Il 14 dicembre»), in `--t-lg`; sotto il nome una cosa sola: la carta, oppure «Rata 3 di 10». La stessa voce ha la stessa icona ovunque | fondo `--premi-tenue` | in ritardo: sta per prima, sotto «Da segnare», con «Doveva uscire il …» |
| **Come funziona** | una riga di spiegazione, il resto chiuso dietro «Come funziona» | come un pulsante di testo | — |
| **Carta** | nome in 600, saldo `--t-2xl`, due pulsanti; salvadanai e investimenti in un blocco a parte | come i pulsanti | — |
| **Pulsante principale** | fondo `--premi`, testo `--su-premi`, pillola; `54px` se è largo quanto il blocco. Uno per schermata | `--premi-su`; premuto si stringe a `scale(.98)` | spento come sopra. Attesa: spento, con «Salvo…» |
| **Pulsante secondario** | fondo `--premi-tenue`, testo `--premi-testo` | bordo interno `--premi-testo` | scelto: come il principale, con `aria-pressed` |
| **Pulsante di testo** | `--premi-testo` sottolineato | sottolineatura più spessa | — |
| **Pulsante che elimina** | bordo e testo `--errore`; pieno solo dentro la conferma | come gli altri | — |
| **Campo** | alto almeno `52px`, bordo `1.5px` `--bordo-campo`, `--raggio-m`, nome sopra in 600; «facoltativo» è scritto | fuoco: contorno `3px` `--fuoco` | bordo `--errore` da `2px`, e sotto un segno «!» con la frase che dice come correggere |
| **Campo dell'importo** | cifra `2.5rem` in 700, «€» accanto | tutto il riquadro porta al campo | come il campo |
| **Scelta a tessera** | icona e nome, alta almeno `88px`, tre per riga, fondo `--scheda-2`. Se la categoria usa un'altra carta, sotto c'è il segno della carta col nome, `--t-xs` in 600 e `--testo` | fondo `--premi-tenue` | scelta: bordo interno `3px` `--premi` e fondo `--premi-tenue` |
| **Scelta dell'aspetto** | tre tessere affiancate, ognuna con un'anteprima disegnata coi colori veri del suo aspetto, e il nome. Sono una scelta sola: con la tastiera si passa dall'una all'altra con le frecce | come la scelta a tessera | in uso: come la tessera scelta, e in più il segno di spunta con «In uso» |
| **Pannello** | dal basso sul telefono, a destra da 900px, largo `480px`; `28px` di raggio, `--ombra-alta`, `--velo` dietro; titolo e X sempre in vista | — | in chiusura non risponde ai tocchi. Esc e X chiudono, il fuoco torna dov'era |
| **Conferma** | riquadro `--errore-tenue` dentro il pannello, con la domanda, «Sì, elimina» e «Annulla» | come i pulsanti | — |
| **Avviso in basso** | fondo `--testo`, testo `--sfondo`, `.875rem`; due righe al massimo, con la carta in grassetto; dice che cosa è successo e offre «Annulla» e, dopo una spesa, «Correggi»; annullata una correzione dice che cosa è tornato («Rimessa com'era: Spesa alimentare, 12,50 €.») | resta finché il mouse è sopra | sparisce cambiando pagina, oppure dopo 6 secondi, 10 se c'è «Correggi»; sul telefono sta sopra la barra |
| **Navigazione** | telefono: cinque voci in basso con icona e nome. Da 900px: colonna a sinistra larga `264px`, con «Ti aiuto io» in fondo | fondo `--scheda-2` nella colonna | pagina attiva: `--premi-testo`, `--premi-tenue` e peso 600 |
| **Grafici** | una linea `3px` `--barra`, sei punti, il mese di adesso in 700; sotto, le stesse cose in parole. Niente torte | — | senza dati la frase lo dice, e il grafico non si disegna |
| **Stato vuoto** | una frase su che cosa ci andrà, e un pulsante che risponde proprio alla domanda che pone; un disegno. Sotto un elenco corto: disegno e una frase, senza pulsante | come i pulsanti | — |

**Attesa del salvataggio.** Il pulsante si spegne e la scritta diventa «Salvo…» finché l'app non ha risposta. Niente rotella. *Scelta del
coordinatore, da ratificare.* Nella pagina di riferimento salvare è immediato, quindi l'attesa non si vede.

**Manca: l'importazione da Satispay.** Era nella guida dell'area spese e qui non è disegnata. Prima di portarla nell'app va disegnata, nei tre aspetti.

## 5. Intervista e procedure

**Cornice.** A tutto schermo sotto la barra dell'app. In alto «2 di 3» coi segni e una X; al centro la domanda, che riceve il fuoco a ogni
passo; in basso «Avanti», e sotto «Indietro», «Salta» e, dalla prima risposta, «Basta così». Il contenuto scorre sopra il piede e non ci
finisce mai sotto. X, Esc e «indietro» del telefono non perdono niente.

**Intervista**, al primo avvio:
1. **Saluto**: un disegno, il nome, che cosa succede, «Cominciamo» o «Guardo prima in giro».
2. **Dove tieni i soldi che usi di più?** Nome e quanto c'è; «Ne ho un altro» aggiunge un conto.
3. **Cosa esce ogni mese, di sicuro?** Quattro voci pronte e «Altro». Se il giorno è passato, o è oggi, chiede «Questo mese è già uscito?»; senza
   risposta «Avanti» si ferma sulla voce: si risponde, oppure «Lascia perdere questa voce». Non sparisce mai in silenzio.
4. **Vuoi che ti aiuti anche con…?** Le due procedure qui sotto, oppure basta così.
5. **Ecco da dove parti**: la cifra con la sottrazione, un solo elenco di ciò che è stato scritto, e «Segna la prima spesa».

Ogni risposta completa si salva subito. «Quello che ho capito» la mostra; toccando una riga si corregge e si torna al punto di prima. Chi si
ferma trova in Home un invito solo. Senza una cifra è il pulsante del primo riquadro («Partiamo insieme» o «Riprendiamo da dove eri»); con una
cifra è un blocco che si chiude con la X e non torna. All'ultimo passo di una procedura «Salta» dice che cosa si perde: «Non creare il limite». Un errore si porta sempre in vista sopra il piede.

**«Ti aiuto io»**, in Altro e nella colonna a sinistra:
- **Il saldo non torna, o non segno da un po'**: porta a «Il saldo non è giusto?».
- **Spendere meno in qualcosa**: in che cosa (anche una categoria scritta lì), quanto al massimo, conferma. Si apre anche da «Aggiungi un limite»,
  accanto al titolo «I tuoi limiti», in Home e in Spese. Dice che la cifra della Home non cambia.
- **Mettere da parte per qualcosa**: per che cosa, quanto serve ed entro quando (facoltativi), quanto adesso e se ripeterlo, conferma. Dice di quanto
  cambia la cifra della Home, e che in banca i soldi li sposta la persona. Si apre anche da «Sposta soldi», con «Qualcosa di nuovo».

**«Ogni mese» e «A rate» in «Segna una spesa»**: chiedono subito il giorno, con oggi già scelto, e il nome, facoltativo.

| Giorno scelto | Che cosa succede | Pulsante |
|---|---|---|
| Oggi | si segna, e la prossima è fra un mese | «Segna 50,00 €, e poi ogni mese», «Segna la prima rata, 33,34 €» |
| Più avanti | oggi non si segna niente; è già tolta da quello che si può spendere | «Comincia dal 15 dicembre» |
| Già passato | chiede «Questo mese è già uscito?»; senza risposta non salva | secondo la risposta |

**«Il saldo non è giusto?»**: se ci sono soldi da parte chiede se sono «un conto a parte» o «dentro questa cifra». Se sono più della cifra scritta
non chiede: li tiene a parte e lo dice in una riga.

## 6. Tastiera del telefono

Quando si scrive restano circa 400-500 px di altezza: ogni punto in cui si scrive è disegnato per quello spazio.

**Regole**
- Il campo e la sua domanda si vedono insieme; il pulsante per proseguire sta appena sopra la tastiera.
- Spariscono barra in basso, testata dello spazio, avviso, disegni, spiegazioni e «Quello che ho capito». Testata e piede si abbassano.
- La tastiera si apre da sola solo dove scrivere è il primo gesto: importo di una spesa nuova, quanto c'è sul conto. Mai per correggere.
- Scorrere le categorie o toccarne una la chiude; toccarla salva anche a tastiera aperta.
- Finché il dito è giù niente si muove: la pagina si ricompone dopo che si è alzato, se no il tocco arriva su un'altra cosa.
- Il giorno del mese si sceglie da un elenco, non si scrive.
- Un solo «Avanti» alla volta: nell'intervista, finché c'è un altro campo da scrivere, il pulsante si nasconde e resta il tasto della tastiera.
- Nella spesa resta una riga corta, «Tocca la categoria per segnarla». Nel saldo resta «In Eton risultano 906,20 €» accanto al campo.
- Nella nota «Fatto» sta in alto, sempre in vista: chiude la tastiera e conferma «Salvata.».

**Come si comporta l'app**: la classe `con-tastiera` si accende sotto 900px quando un campo di testo ha il fuoco e l'altezza è calata o è già poca.

| Che cosa | Valore nel file |
|---|---|
| Altezza coperta e altezza che resta | `var(--tastiera,0px)`, `var(--alto-visibile,100dvh)`, scritte dallo script solo a tastiera aperta |
| Quando si considera aperta | `k > 80` da `window.visualViewport`, `T.alto - h > 120`, oppure `h < 560` |
| Titolo di pannello e domanda | `1.125rem`, su una riga con la X |
| Importo di una spesa | cifra `1.75rem`, alto `54px` |
| Categorie di una spesa | due colonne, icona di `22px` accanto al nome, alte `48px`; subito sotto l'importo |
| Una volta, Ogni mese, A rate; carta e dettagli | sotto le categorie |

**Tasto Invio**: va al campo dopo; sull'ultimo si chiama «Fatto» e chiude la tastiera, ad andare avanti è il pulsante. Al computer invece
conferma. La scritta segue `enterkeyhint`: `next` se c'è un altro campo da scrivere, `done` sull'ultimo, `search` nella ricerca, `enter` nel testo di una nota.

**Tipo di tastiera**: `inputmode="decimal"` per i soldi, `inputmode="numeric"` per il numero di rate, lettere per il resto.

**Da verificare su telefoni veri, prima di pubblicare**: `interactive-widget=resizes-content` nel meta viewport (Android), le altezze in
`100dvh` e `window.visualViewport` (iPhone). La tastiera finta della pagina di riferimento serve solo a vedere lo spazio, e nell'app non ci sarà.

## 7. Tono dei testi

Frasi brevi: che cosa è successo, che cosa si può fare. Nessun rimprovero, nessun termine da contabile, niente faccine.

| Prima | Dopo |
|---|---|
| Fisse | Ogni mese |
| Nuova voce fissa | Aggiungi una voce |
| Quello che entra o esce da solo: Eton lo segna per te nel giorno giusto. | Quello che torna sempre uguale, come l'affitto: lo scrivi una volta, e nel giorno giusto lo segna Eton. |
| 3 rate da 33,33 € | 3 rate: 33,34 € e poi due da 33,33 €, una al mese. |
| Il tuo voto prima di sapere il loro | Cose da provare insieme: ognuno dà il suo voto, e qui vedi la media. |
| Non conta come spesa | Qui lo segni soltanto: in banca li sposti tu. Non conta come spesa. |
| Spazio condiviso · 2 membri | Lo vedete in 2. |
| Limite superato | Questo mese sei già oltre di 12,00 €: puoi partire lo stesso, e a gennaio si ricomincia. |
| Faccio da solo | Guardo prima in giro |
| Ti eri fermato a… | Riprendiamo da dove eri |

Mai il maschile per chi usa l'app: la frase si gira. «Limite superato» è un esempio da evitare, non un testo preso dal giro 2.

## 8. Divieti

1. Niente testo sotto `--t-xs`, niente testo sotto 4,5 di contrasto, niente bersagli più bassi di `--tocco`.
2. Niente filetti fra le righe, angoli vivi, titoli con le grazie, cifre a spaziatura fissa.
3. Niente etichette sopra i titoli, niente scritte tutte maiuscole.
4. Niente vetro, neon, aloni o sfumature decorative.
5. Il colore che si preme non segna valori; il verde e le tinte d'area non segnano azioni.
6. Niente elenchi trasformati in griglie di schede uguali.
7. Niente cifre inventate o suggerite: senza dati si dice che cosa manca.
8. Le azioni che eliminano stanno lontane da «Salva» e chiedono conferma.
9. Nessuno scorrimento orizzontale, e nessun testo sotto la barra in basso o un pulsante fisso.
10. Niente campo in cui si scrive coperto dalla tastiera, e niente tastiera che sale dove basta toccare.
11. Niente blocco che spegne le animazioni secondo l'impostazione di sistema.
12. Nessuna regola legata al fuoco di un campo sposta il contenuto, e finché il dito è giù niente si muove. Il fuoco cade prima che il dito si
    alzi: se la pagina si riordina in quel momento, il tocco si perde senza avviso.
13. Nessun colore scritto a mano in un componente, e nessun colore che esista in un aspetto solo.

## 9. Che cosa cambia rispetto alle guide del 17 dicembre

«G» è `storico/docs/direzione-visiva-2026-12-17.md`, «S» è `storico/docs/direzione-visiva-area-spese-2026-12-17.md`.

| Regola di prima | Dove | Esito |
|---|---|---|
| Fondo nero pieno | G §1 | **cambiata**: `--sfondo`, diverso in ogni aspetto |
| Un aspetto solo | G §1 | **cambiata**: tre, tutti in vigore, si sceglie nel Profilo |
| Tre livelli di testo | G §1 | **cambiata**: due, `--testo` e `--testo-tenue` |
| Blu si preme, verde constata | G §7.7 | **tenuta** come ruolo in tutti e tre; i colori cambiano con l'aspetto |
| Titoli con le grazie, cifre a spaziatura fissa | G §2 | **tolta**: solo Inter |
| Scala dei testi e minimo leggibile | G §3, §7.1 | **cambiata**: tutto più grande, minimo `--t-xs` |
| Etichetta sopra il titolo di pagina e di pannello | G §4 | **tolta**; al suo posto, dove serve, una frase sotto |
| Una sola etichetta per blocco | G §7.2 | **cambiata**: nessuna, basta il titolo |
| Sezioni ad angoli vivi con un filetto in alto | G §3, §4 | **cambiata**: schede tonde |
| Niente ombre sulle sezioni | G §3 | **cambiata** in Luce, **tenuta** in Sera e Colori |
| Registro a colonne col filo che lega le spese di un limite | G §4 | **tolta** |
| Barra del limite sottile e verde | G §4 | **cambiata**: più alta, in `--barra` |
| Confronto col mese scorso in una riga, con la freccia | G §4 | **cambiata**: una frase in «Com'è andato il mese» |
| Tasto «+» che galleggia | G §4 | **tolta**: «Segna una spesa» sta in Home e in Spese |
| Barra in basso a cinque voci, colonna a sinistra da 900px | G §4 | **tenuta** nella posizione, **cambiata** nell'aspetto |
| Pannello dal basso sul telefono, a destra da 900px | G §4 | **tenuta**; da 900px è staccato dai bordi |
| Rotella e attesa al salvataggio | G §4 | **cambiata**: pulsante spento con «Salvo…», niente rotella (da ratificare) |
| Sfondo neurale, mai sotto le cifre | G §5 | **tenuta**; **cambiato** il disegno: meno nodi, più grandi e lenti |
| Durate e curve | G §6 | **cambiate** |
| Animazioni sempre accese | G §6 | **tenuta** |
| Eliminare sta staccato da «Salva» e chiede conferma | G §7.3 | **tenuta** |
| Niente neon né vetro | G §7.4 | **tenuta**; **tolte** le luci colorate ammesse |
| Contrasto minimo dei testi | G §7.5 | **tenuta**; **aggiunto** quello di bordi e barre |
| Altezza minima di ciò che si tocca | G §7.6 | **cambiata**: `--tocco` ovunque, anche per filtri e pillole |
| Schede e blocchi richiudibili nell'area spese | S §2 | **tenuta**, estesa a tutta l'app |
| Giorni del registro richiudibili col totale | S §2 | **tenuta** |
| Filtri a pastiglia | S §2 | **cambiata**: il periodo in vista, il resto sotto «Cerca o filtra» |
| Cinque pillole nelle spese | S §2 | **cambiata**: tre, «Movimenti», «Carte», «Ogni mese» |
| Riepilogo in tre schede che scorrono di lato | S §2 | **cambiata**: un blocco solo |
| Decimali più piccoli | S §1 | **tenuta** nelle cifre grandi e nei totali dei giorni; nelle singole righe sono uguali |
| Icona della categoria su un quadrato | S §2 | **cambiata**: tonda |
| Divisore tenue fra le righe | S §2 | **tolta** |
| Righe in arrivo in corsivo | S §2 | **tolta**: stanno in un blocco «In arrivo» |
| Dettaglio a destra da 900px, senza velo | S §2 | **tenuta** |
| Importazione da Satispay | S §2 | **manca**: non è ancora disegnata (§4 qui sopra) |
