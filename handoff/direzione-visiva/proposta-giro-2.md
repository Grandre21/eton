# Proposta dopo il giro 1 (2026-12-22)

Del coordinatore, rivista col parere di `tech-advisor`. **Non approvata**: nessun codice prima del sì dell'utente in chat.
Colori, caratteri e scala restano quelli di `docs/direzione-visiva.md`. I riferimenti al codice vengono dal parere.

## Correzioni subito, valide con qualunque aspetto (due unità in fila)

**57, soldi.** Spesa ricorrente con la sua carta (oggi «Ricorrente» fa sparire la scelta: `Shared/PannelloSpesa.razor:362-363`, scelta
rimasta, non svista). «Allinea saldo» e «Allinea tutto» mostrano la cifra dei salvadanai accanto al disponibile, senza contarla due
volte (`Shared/PannelloAllineaTutto.razor:49-51`). La conferma nomina la carta; ultima carta ricordata sul dispositivo.
**58, aspetto.** Caselle spuntabili in «Vedi la nota»; «Saldo» e «Categorie» non più tagliati a 390 px.

## Prototipo del giro 2 (documento, non codice)

- **A. Home con una risposta sola**: «Puoi ancora spendere X € fino al 31». Somma delle carte di pagamento attive, senza tessere né
  salvadanai, meno le spese fisse con carta in arrivo o scadute e non ancora scritte, meno gli spostamenti automatici verso
  salvadanai e investimenti. I limiti non si tolgono, le entrate future non si aggiungono. Le fisse senza carta si elencano come
  «non contate». Sotto zero: «Ti mancano X € per arrivare al 31». Sotto il numero: «saldo controllato il …».
  Note e collezioni scendono sotto la prima vista (preferenza dell'utente).
- **B. Segna in due gesti**: importo, poi il tocco sulla categoria salva. Nessuna categoria già accesa. «Pagata con X · Cambia» in
  vista. Conferma con carta, categoria, «Correggi» e «Annulla». Se sbagliano categoria più spesso: si torna al pulsante «Segna».
- **C. Partenza in una schermata**: «Dove hai i soldi?». Obbligatoria solo la prima riga, che è la carta principale.
- **D. «Limite» al posto di «budget»** ovunque, separato dalle carte, gestito nelle Impostazioni.
- **E.** Il tipo di nota «Lista» vero aspetta: chiede una modifica al database.

## Da decidere più avanti

Un'entrata oggi non alza nessun saldo (`Services/CalcoliCarte.cs:383`): senza chiedere «Dove è arrivata?» il numero di A è sbagliato dal giorno
dello stipendio. Unità a sé, con script di produzione. Da verificare: negli spazi condivisi la somma delle carte può mescolare
persone diverse.
