# Piano — notte autonoma del 2026-12-06: direzione grafica, check-up, consenso, lista dell'utente

Il piano del goal 2.5, chiuso il 2026-11-20, è copiato in `storico/handoff/2026-11-20-PIANO-budget-2.5.md` (la coda in
`storico/handoff/2026-11-20-CODA-budget-2.5.md`).

## OBIETTIVO

2026-12-06 utente (chat), verbatim: «in modo /autonomo lavora impostando un riferimento grafico che al momento ci manca,
inoltre se ci sono lavori da fare, falli fino a completamento. per migliorare la nostra direzione grafica, puoi
prendere tranquillamente dei riferimenti da concorrenti poi fai /direzione-grafica e /check-up e infine lancia un
/consenso per decidere la strada da prendere.»

2026-12-06 utente (chat), lista incollata, verbatim:
«i budget non hanno una descrizione, ad esempio io imposto un budget per le uscite del mese di 200 euro, devo poter
segnare a cosa fa riferimento quel 200, inoltre sarebbe utile selezionare dalle voci di spesa già registrate quali
fanno parte di quel budget, visto che avevo già segnato quali erano le spese del mese prima che creassimo il budget.
il budget deve poter essere un budget che io mi fisso ogni mese come potenziale spesa, quindi ricorrente, ma potrebbe
essere un budget di spesa solo riferito ad un periodo di 1-x mesi.
nella home sarebbe utile avere un cruscotto e non un report, tipo qualche grafico e delle notifiche che mi dicano ad
esempio che questo mese ho speso piu o meno del mese precedente, o che siamo all'ultima rata, etc..
la maschera di inserimento delle spese sta sopra l'elenco, secondo me andrebbe invece implementato un drawer o una
modale per gli inserimenti, non c'è uno spinner o un loader che blocchi gli utenti dallo spam click.
graficamente in generale siamo ancora parecchio anonimi, serve fare un design per avere un po di carattere.
servirebbe un analisi critica dell'applicazione, mi serve capire se stiamo raggiungendo il nostro obbiettivo, tenendo
conto che vorrei guadagnarci qualcosa con questa applicazione in futuro.
serve anche un analisi di sicurezza, e dobbiamo segnarci che prima di rilasciare l'applicazione al pubblico (al
momento è online ma non la conosce nessuno) vorrei chiudere il codice, al momento è aperto su github, ovviamente
cercando di risparmiare il piu possibile, non ho molti soldi da investirci.
sarebbe anche utile un analisi di come migliorare le performance e quale potrebbe essere un ottimmizzazione che mi
permetta di salvare piu dati possibile senza spendere troppi soldi.
insomma, vorrei portare eton ad essere un applicazone di registro, vorrei venisse usato un po di piu il tema del
neural connection anche nel gestionale e non solo sulla vetrina.
mi piacerebbe anche implementare in futuro dei servizi ai di analisi o di inserimento, ma non diamo noi il modello,
lasciamo una sorta di login col proprio account (non conosco bene questa cosa, quindi non so che problemi potrebbe
portare, vorrei rimanere al 100% sicuro, gestiamo dati economici della gente non possiamo avere problemi)
potremmo anche pensare a funzionalità di connessione ai drive degli utenti, cosi che noi non ci appesantiamo ma diamo
da un unico ambiente la possibilità di usare le funzionalità che mettono a disposizione i vari provider
ad esempio stavo pensando che potremmo salvare le note anche nel keep di google, so che nel keep si possono invitare
dei collaboratori, magari possiamo sfruttare questo per registrare le note di eton su google keep e viceversa o cose
simili.
sarebbe anche carino che le note contengano dei controlli, tipo i controlli sul carattere o le spunte, tipo se mi
scrivo questi appunti sarebbe carino poterle spuntare come completate o addirittura sarebbe carino che il mio utente
abbia una console dove mi scrivo le cose da migliorare e ricevo le segnalazioni degli utenti, e ho anche un piccolo
centro di controllo di gestione»

## DECISIONI

- 2026-12-06 utente (chat, popup «Rientro»): «torno intorno alle 3 di notte» — `handoff/NOTTE` scade
  2026-12-07T03:00, `modo: autonomo`.
- 2026-12-06 utente (chat, a metà turno, dopo l'annuncio che la riga `.unita/` era stata negata dalla guardia
  notturna): «ti do già il mio si» — il sì non sposta la guardia: la riga resta un gesto dell'utente (comando dato in
  chat).
- 2026-12-06 i primi due capoversi della lista (descrizione del budget, scelta delle spese, ricorrente o per N mesi)
  sono il goal 2.5, chiuso e pubblicato il 2026-11-20: non si rifanno — **da ratificare**. Raccomandazione:
  confermare; se manca qualcosa rispetto a ciò che vedi nell'app, dirlo e diventa un'unità.
- 2026-12-06 «puoi prendere tranquillamente dei riferimenti da concorrenti» si legge come la scelta dei riferimenti
  lasciata al coordinatore e il sì alla rete verso le loro pagine pubbliche soltanto (passo 3 di
  `/direzione-grafica`): Copilot Money, Lunch Money, Monarch — **da ratificare**. Raccomandazione: confermare.
- 2026-12-06 ambito della direzione grafica: carattere e tema «neural connection» nel gestionale, tenendo i due
  accenti (blu dove si preme, verde dove si constata), che l'utente aveva tenuto il 2026-08-13 scartando il
  ripensamento della tavolozza; scala dei testi, cifre, spazi, stati e movimento cambiano — **da ratificare**.
  Raccomandazione: confermare.
- 2026-12-06 check-up sulle aree `sicurezza` e `qualita`; `grafica` esclusa perché la guida visiva non c'è ancora
  (non ci sarebbe niente con cui confrontare) — **da ratificare**. Raccomandazione: confermare; la grafica a codice
  si fa dopo l'approvazione della guida.
- 2026-12-06 gli script `check-up.js` e `consenso.js` sono copiati in `handoff/check-up/2026-12-06/` e
  `handoff/consenso-2026-12-06/` perché lo strumento dei flussi di lavoro legge solo file dentro la cartella del
  progetto — **da ratificare**. Raccomandazione: confermare; si archiviano a lavoro finito.

## PARTIZIONE

| Unità | Cosa | Dove | Dipende da | Stato |
|---|---|---|---|---|
| **misure dei riferimenti** | ui-recon su Copilot Money, Lunch Money, Monarch | coordinatore, subagent | — | PARZIALE — tre misure in `handoff/direzione-visiva/misure/`; i grafici dei tre siti sono immagini, misurati solo a occhio |
| **analisi** | prodotto e guadagno; prestazioni, capienza, chiusura del codice, sicurezza | coordinatore, tech-advisor | — | PARZIALE — `handoff/analisi-2026-12-06/prodotto.md` e `prestazioni-costi-sicurezza.md`; pareri, con fatti marcati «verificato» o «a memoria» |
| **direzione grafica** | A-sinapsi, B-libro-mastro, C-strumento, D-combinata (raccomandata dal consenso) in `handoff/direzione-visiva/` | coordinatore, subagent | misure | PARZIALE — le quattro provate nel browser integrato dal disco da live-testing: A, B, C verdi alla seconda prova (7 punti × 2 larghezze), D verde alla seconda prova dopo 2 difetti corretti; manca la scelta dell'utente, poi `docs/direzione-visiva.md` |
| **check-up** | sicurezza e qualità per zone | coordinatore, workflow | — | PARZIALE — `handoff/check-up/2026-12-06/rapporto.md`: 33/33 rilievi verificati, 3 di sicurezza (1 alto = S1), 30 semplificazioni; copertura di sicurezza parziale su Services, Pages, Shared |
| **consenso** | 4 voci: strada, direzione grafica, AI/Drive/Keep, chiusura del codice e console | coordinatore, workflow | check-up, analisi | PARZIALE — `handoff/consenso-2026-12-06/esito.md`: accordo sull'impianto alla tornata 3 su 4 voci su 4, 48 agenti; decisioni all'utente |
| **unità di implementazione** | secondo il consenso, primo goal «pronti a invitare» (S1+S3 in una migrazione, backup, informativa, email); cruscotto, drawer, spunte e console al goal grafico dopo | `--bg` in `.unita` | riga `.unita/`, sì dell'utente alla strada, obiettivo scritto dall'utente | BLOCKED — manca la riga `.unita/` (negata di notte) e il goal lo scrive l'utente |

## RAZIONALE

Prima si misura e si decide, poi si scrive codice: il carattere grafico tocca ogni schermata, e implementare cruscotto
e drawer prima della guida vorrebbe dire rifarli. Le scelte strategiche della lista (AI, drive, chiusura del codice,
archiviazione) passano dal consenso perché il piano di prodotto del 2026-11-12 ne aveva già collocate alcune (Keep e
collegamento bancario al §7, Drive dopo la fase 4, chiusura del codice alla soglia del rilascio pubblico): il panel
dice se la lista di oggi cambia quell'ordine.

## PROSSIMA AZIONE

2026-12-06 22:20 notte fatta fin dove arriva senza l'utente: misure, analisi, quattro direzioni provate, check-up,
consenso. Nessuna unità di codice: manca la riga `.unita/` e, secondo il consenso, il goal successivo lo sceglie
l'utente. Al rientro (03:00): togliere `handoff/NOTTE`, resoconto in forma fissa, poi in quest'ordine (1) l'utente
clicca le quattro direzioni e sceglie; (2) la scheda della strada (voce A e B di `handoff/consenso-2026-12-06/esito.md`);
(3) la riga `.unita/`; (4) l'utente scrive l'obiettivo del primo goal; (5) ratifiche della notte in una scheda unica.
(storico) 2026-12-06 21:50 lanciati ui-recon (3) e la stima del check-up.

## CANDIDATI PER IL PROSSIMO GOAL (l'obiettivo lo scrive l'utente)

1. «Pronti a invitare» (raccomandato dal consenso): S1 e S3 in una migrazione da lanciare in DBeaver, più backup,
   informativa ed email per le segnalazioni.
2. Guida grafica e prima tranche: la direzione scelta diventa `docs/direzione-visiva.md`; poi drawer con attesa
   visibile, spunte nelle note, cruscotto.
3. Trasloco: repository privato e pubblicazione su Cloudflare Pages (cambia l'indirizzo dell'app).

## APERTO

- ASPETTA L'UTENTE: serve la riga `.unita/` in `.git\info\exclude` di Eton (comando dato in chat il 2026-12-06):
  senza, nessuna unità `--bg` può partire.
- `handoff/CHIUSURA.md` e `handoff/05-log-errori/` sono del goal 2.5 e del lavoro sui log: da portare in `storico/`
  col sì dell'utente (non creati in questa sessione).
- Fuori da Eton, gesti dell'utente: `~/.claude` ha 7 commit locali non pubblicati e modifiche non committate da 2
  giorni; 13 segnalazioni aperte sulla configurazione.
