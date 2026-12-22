# Giro 3: più morbida, e ti accompagna all'inizio

**Stato: approvata il 2026-12-22**, con tutti e tre gli aspetti — utente (chat): «ma teniamole tutte no». Si prova in
`docs/direzione-visiva.html`: un file solo, senza rete, dati finti, oggi è il 6 dicembre. Specifica: `proposta-giro-3.md`. Colori, misure e
componenti: `docs/direzione-visiva.md`. Base: `storico/handoff/direzione-visiva/candidata-2026-12-22.html`.

In alto c'è una barra che nell'app non ci sarà: cambia l'aspetto (Luce, Sera, Colori), i dati (Con i dati, Primo avvio) e apre
«Informazioni». Nell'app l'aspetto si cambia dal Profilo, e il prototipo ha anche quello. Sotto 900px c'è anche «Tastiera», che ne fa salire una finta quando si tocca un campo.

## Cosa cambia dal giro 2

- **Aspetto**: tre, da scegliere nel Profilo; si parte da Colori. Rifatto in tutte le pagine. Testi più grandi, schede tonde, più spazio, niente filetti fra le righe, un solo carattere.
- **Intervista al primo avvio**: una domanda per volta su conti, uscite di ogni mese e aiuti. Si salta, si interrompe, si riprende dalla
  Home e si corregge da «Quello che ho capito». Alla fine mostra la cifra da cui si parte.
- **«Ti aiuto io»**: tre procedure guidate, per il saldo che non torna, per spendere meno in qualcosa e per mettere da parte.
- **Nomi e testi**: «Fisse» diventa «Ogni mese»; frasi più brevi e senza parole da contabile.
- **Home**: stessa cifra, 744,41 €, poi tre blocchi: limiti, che cosa deve uscire, ultime spese. Il resto è una riga di collegamenti.
- **«Ogni mese» e «A rate»**: chiedono il giorno. Se è più avanti oggi non si segna niente; se è passato si chiede se è già uscito.
- **«Il saldo non è giusto?»**: i soldi messi da parte non si contano due volte.
- **Tastiera del telefono**: ogni punto in cui si scrive è ridisegnato per lo spazio che resta sopra la tastiera.

## Che cosa è stato controllato, e che cosa no

- **La resa** è stata guardata in un browser, a 390 e 1280, in parte anche dopo le correzioni nate da Rosa e Dario. Le ultime no: il tocco su una categoria con
  la tastiera aperta, i pulsanti della Home a 1280, il blocco «Aspetto» nel Profilo.
- **La tastiera vera** di un telefono non è mai stata provata, né Android né iPhone. Va fatto prima di pubblicare.
- **L'uso.** Rosa e Dario l'hanno provato prima di queste correzioni, non dopo. Un lettore di schermo, mai.
- Con script, senza browser, sono stati provati i percorsi (anche con la tastiera finta), i collegamenti fra le pagine e i contrasti calcolati dai colori.

## Che cosa chiederà codice nuovo nell'app

- **Database**: quanto serve ed entro quando, per ciò che si mette da parte.
- **Logica**: la cifra «Puoi ancora spendere»; «già uscito questo mese», anche in
  «Segna una spesa»; una voce che comincia più avanti; più conti al primo avvio; correggere il saldo dal riepilogo;
  riprendere l'intervista; un invito che si chiude e non torna; la prima rata che si prende i centesimi in più.
- **Telefono**: accorgersi della tastiera aperta e stringere pannelli, note e intervista; Invio che va al campo dopo.
- **Aspetto**: tre insiemi di colori, la scelta nel Profilo, ricordata sul dispositivo e applicata prima che la pagina si disegni.

## Da ratificare

- L'aspetto di partenza è Colori.
- Mentre l'app salva, il pulsante si spegne e dice «Salvo…», senza rotella. Nel prototipo salvare è immediato.

## Manca

- L'importazione da Satispay, che la guida dell'area spese prevedeva: non è disegnata né nel giro 2 né qui.
