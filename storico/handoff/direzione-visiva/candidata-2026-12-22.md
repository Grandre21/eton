# Candidata 2026-12-22: una risposta sola, due gesti (giro 2)

**Stato: candidata, NON approvata.** La resa della prima versione è stata controllata nel browser a 360, 390 e 1280 e provata da Rosa e Dario (`prova-utenti/`). Le correzioni nate da quelle prove sono nel file e sono state ricontrollate nel browser alle stesse larghezze; Rosa e Dario non le hanno riprovate. Si prova in `candidata-2026-12-22.html` (un file solo, dati finti, oggi è il 6 dicembre). Specifica: `proposta-giro-2.md`. Base: `candidata-2026-12-21.html`; ciò che non è scritto qui è rimasto com'era.

## Cosa cambia rispetto al 21/12

- **Home**: una cifra sola, «Puoi ancora spendere 744,41 € fino al 31»; toccandola si apre «Come ci arrivo». Sotto, la data dell'ultimo controllo del saldo con il nome della carta, che dopo 30 giorni diventa un avviso con «Controlla il saldo». Poi «Segna una spesa» e «Sposta soldi», il confronto col mese scorso in parole, i limiti con «Vedi tutti (N)», che cosa deve ancora uscire, le ultime 5 spese. Mese, note, collezioni e persone in fondo, chiusi. Le uscite e le barre non sono più verdi.
- **Segna una spesa**: importo, poi il tocco sulla categoria salva. Appena c'è altro da decidere (si ripete, dettagli aperti, entrata, un altro giorno, categoria già data da un limite, modifica) il tocco sceglie soltanto e compare il pulsante; la riga sopra le categorie dice sempre quale dei due vale. «Una volta, Ogni mese, A rate» sta nel primo foglio. Le categorie tengono sempre lo stesso posto.
- **Carta della spesa**: se una categoria userà una carta diversa da quella scritta sopra, la tessera lo dice prima del tocco («con Satispay»). Una carta scelta a mano vale per tutte.
- **Contanti**: si scelgono in «Cambia». La conferma e «Come ci arrivo» dicono che non abbassano la cifra della Home, perché non stanno in una carta.
- **Dopo il salvataggio**: conferma con quanto resta, «Correggi» e «Annulla», raggiunti dai primi due Tab. La domanda per arrotondare dice che la spesa resta com'è, e si chiude con una X senza rispondere.
- **«Segna una spesa» in Spese e Carte**: un pulsante in alto nella pagina. Il «+» fisso non c'è più.
- **Filtri**: accanto al numero dei movimenti c'è il totale.
- **Primo avvio**: una schermata, «Dove hai i soldi?», con la voce fissa facoltativa. Se il giorno è già passato chiede «L'hai già pagato questo mese?», e senza risposta non si finisce.
- **Limiti** al posto di «budget»: si creano in Impostazioni delle spese o dalla Home, si vedono in Home e in Spese.
- **Spostare soldi**: «Sposta soldi» parte dal conto e chiede dove metterli; «Aggiungi soldi» è a parte. Per gli spostamenti automatici è scritto che Eton li segna e che in banca li fa la persona.
- **Il saldo non è giusto?**: se la carta ha salvadanai chiede se la cifra della banca li comprende, e ogni risposta dice quanto resta da spendere. Con una differenza oltre metà del saldo segnato non consiglia niente e invita a ricontrollare.
- **Voce fissa**: la carta è sempre in vista; una scaduta ha «L'ho pagata», con il giorno in cui è uscita.

| Prima | Ora |
|---|---|
| budget | limite |
| spazio attivo | quale spazio vedi; con una riga che dice che cos'è uno spazio |
| spiccioli | arrotonda e metti da parte |
| trasferimento, da fuori, verso fuori | spostamento; aggiunti qui; tolti da qui; altrove |
| allinea, saldo vero | il saldo non è giusto?; quanto c'è adesso |
| archivia, archiviata | nascondi, nascosta |
| contanti o altro (in una spesa) | Contanti |

## Regole diverse dall'app di oggi: servirà codice

- **Ultima carta usata.** Oggi l'app ricorda sempre l'ultima carta. Qui la ricorda solo se è stata scelta a mano, mai se veniva da un limite.
- **Voce fissa già compresa nel saldo.** Se il giorno in cui è uscita è uguale o precedente all'ultimo controllo del saldo, segnarla non abbassa il saldo: la cifra letta in banca la comprendeva già. Esempio: 1.250 € inseriti il 6, affitto di 400 € del 5; prima di segnarlo la Home dice 850, dopo il conto e la Home dicono 1.250.

## Formula del numero in Home (`quantoPosso` nel file)

    somma dei saldi delle carte di pagamento in uso, senza tessere, salvadanai e investimenti
    − voci fisse in uscita, pagate con una di quelle carte, da oggi a fine mese, più quelle scadute e non segnate
    − spostamenti automatici da quelle carte verso salvadanai e investimenti, da domani a fine mese

Coi dati di prova: 981,40 − (9,99 + 35,00 + 92,00 + 100,00) = **744,41 €**. Una voce che cade più volte nel mese conta ogni volta; una a rate si ferma all'ultima rata. «Riportala a una cifra» conta per quanto manca oggi. Gli spostamenti fermi e quelli fra due carte contate non cambiano il numero. Non si tolgono i limiti e non si aggiungono le entrate future. Le fisse in contanti, o con una carta nascosta, sono elencate e non tolte.

## Valori CSS

Nessun colore, carattere, spazio o raggio nuovo. Misure nuove:

- cifra della Home nella scala 3xl, 44px sotto i 400px di larghezza;
- categorie su 3 colonne, alte almeno 64px; «Altre» è una riga da 44px;
- tessere di «Sposta soldi» alte almeno 60px;
- barre in blu (`--accento`) invece che verdi;
- testata dei pannelli ferma in alto, così la X resta in vista;
- conferma di una spesa 10 secondi invece di 6; dopo un salvataggio i tocchi sono ignorati per 0,4 secondi, contro il doppio tocco.

## Da decidere

- Una spesa normale, non fissa, segnata con una data uguale o precedente al controllo del saldo lo abbassa ancora: la regola nuova vale solo per le voci fisse.
- La correzione del saldo va tutta nel mese in corso, anche se la differenza è nata prima: può gonfiare il confronto col mese scorso. Segnalato, non cambiato.
- Uno spostamento automatico verso una tessera non è tolto: la specifica nomina solo salvadanai e investimenti.
- I limiti quasi finiti non danno più un avviso in Home: si vede dalla barra e da quanto resta.
- Una spesa non si può segnare con una data futura.

## Che cosa non è verificato

- Un telefono vero, con la tastiera aperta sopra il primo foglio.
- Il lettore di schermo.
- Le correzioni usate da una persona: Rosa e Dario hanno provato la versione precedente.

Ricontrollate nel browser a 360, 390 e 1280 il 2026-12-22: 9 punti su 9. La testata dei pannelli lunghi è stata ritoccata dopo e riguardata su «Segna una spesa» a 390 e 1280.

## Difetti lievi noti, da non portare nel codice

- Aprendo una voce fissa il campo «Quanto ogni volta» prende subito il fuoco.
- «Ho finito» del primo avvio è spento solo nell'aspetto: nel codice serve `disabled` o `aria-disabled`.
- «Limiti» aperto dalla Home ha come ritorno «Impostazioni delle spese» invece della Home.
