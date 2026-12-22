# Candidata giro 3: più morbida, e ti accompagna all'inizio

**Stato: candidata, NON approvata.** Si prova in `candidata-giro-3.html`: un file solo, senza rete, dati finti, oggi è il 6 dicembre.
Specifica: `proposta-giro-3.md`. Colori, misure e componenti: `guida-giro-3.md` (bozza). Base: `candidata-2026-12-22.html`.

In alto c'è una barra che nell'app non ci sarà: sceglie l'aspetto (Luce, Sera, Colori), i dati (Con i dati, Primo avvio) e apre
«Cosa cambia». Sotto 900px c'è anche «Tastiera», che ne fa salire una finta quando si tocca un campo.

## Cosa cambia dal giro 2

- **Aspetto**: rifatto in tutte le pagine. Testi più grandi, schede tonde, più spazio, niente filetti fra le righe, un solo carattere.
- **Intervista al primo avvio**: una domanda per volta su conti, uscite di ogni mese e aiuti. Si salta, si interrompe, si riprende dalla
  Home e si corregge da «Quello che ho capito». Alla fine mostra la cifra da cui si parte.
- **«Ti aiuto io»**: tre procedure guidate, per il saldo che non torna, per spendere meno in qualcosa e per mettere da parte.
- **Nomi e testi**: «Fisse» diventa «Ogni mese»; frasi più brevi e senza parole da contabile.
- **Home**: stessa cifra, 744,41 €, poi tre blocchi: limiti, che cosa deve uscire, ultime spese. Il resto è una riga di collegamenti.
- **«Ogni mese» e «A rate»**: chiedono il giorno. Se è più avanti oggi non si segna niente; se è passato si chiede se è già uscito.
- **«Il saldo non è giusto?»**: i soldi messi da parte non si contano due volte.
- **Tastiera del telefono**: ogni punto in cui si scrive è ridisegnato per lo spazio che resta sopra la tastiera.

## Che cosa è stato controllato, e che cosa no

- **La resa** è stata guardata in un browser prima di queste ultime correzioni. Dopo, no: vanno riguardati i colori di Sera, la carta sulle
  tessere, le conferme su due righe a 360, «Fatto» nella nota, la Home a 1280, scorrimento di lato a 360 e 390.
- **La tastiera vera** di un telefono non è mai stata provata, né Android né iPhone. Va fatto prima di pubblicare.
- **L'uso.** Rosa e Dario l'hanno provato prima di queste correzioni, non dopo. Un lettore di schermo, mai.
- Con script, senza browser, sono stati provati i percorsi (anche con la tastiera finta), i collegamenti fra le pagine e i contrasti calcolati dai colori.

## Che cosa chiederà codice nuovo nell'app

- **Database**: quanto serve ed entro quando, per ciò che si mette da parte.
- **Logica**: la cifra «Puoi ancora spendere»; «già uscito questo mese», anche in
  «Segna una spesa»; una voce che comincia più avanti; più conti al primo avvio; correggere il saldo dal riepilogo;
  riprendere l'intervista; un invito che si chiude e non torna; la prima rata che si prende i centesimi in più.
- **Telefono**: accorgersi della tastiera aperta e stringere pannelli, note e intervista; Invio che va al campo dopo.
- **Aspetto**: uno solo, quello scelto. Offrirne più di uno è un lavoro in più.

## Da decidere

- Quale aspetto, fra Luce, Sera e Colori.
- Che cosa si vede mentre l'app salva: nel prototipo salvare è immediato. Proposta: pulsante spento con scritto «Salvo…».
- L'importazione da Satispay, che la guida dell'area spese prevede: non è disegnata né nel giro 2 né qui.
