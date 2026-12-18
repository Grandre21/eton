# Consenso del 2026-12-18 — carte, chiave per l'agente dell'utente, semplicità

Run wf_dad3b359-1d4, 12 agenti, 1 voce. Esito: **accordo sull'impianto alla tornata 3**. Fondatezza: parziale.
Richiesta dell'utente verbatim in `handoff/PIANO.md`, DECISIONI 2026-12-18. Uscita completa del flusso:
`journal.jsonl` della run (transcript della sessione coordinatore).

## Sintesi
Prima le carte (con i trasferimenti in una tabella a parte), poi lo schermo, poi l'import da file, poi una chiave che
propone soltanto, e solo alla fine, se l'utente la vuole, una chiave che legge, separata da quella di Muse.
L'informativa privacy blocca la consegna delle chiavi in produzione, non il lavoro locale su carte e schermo.

## Passi
0. Decisioni dell'utente prima di U1: (a) fondo e carta stesso concetto, con una carta che il fondo alimenta
   (raccomandato); (b) trasferimento di 200 € su una carta dove se ne spendono 150: nel mese contano i 200 trasferiti o
   i 150 spesi per categoria, comunque una volta sola; (c) carta della persona o dello spazio di coppia. Prima di U3:
   (d) un file d'esempio da una carta e uno da Satispay. Prima di U4: (e) proposta confermata dall'utente (default) o
   scrittura diretta. Da ratificare: durata delle chiavi (90 giorni scrittura, 30 lettura), tetto di 500 righe al
   giorno per le proposte, chi crea le chiavi (solo l'utente finché l'informativa non è chiusa).
1. Privacy, in parallelo: `Pages/Privacy.razor` ha segnaposto (titolare, email, regione, data, copie) e va completata
   con assistenti IA e terzi; blocca le chiavi in produzione (U4, U5), non U1-U3 in locale.
2. U1 Carte: migration additiva; tabella carte (nome, spazio, proprietario, saldo iniziale con data, una principale);
   tabella a parte per i trasferimenti (non un nuovo tipo di spesa: oggi nel mese conta tutto ciò che non è entrata,
   `Services/CalcoliSpese.cs:37`, `Models/Expense.cs:77`, vincolo del tipo in
   `supabase/migrations/20261020000000_rate_entrate.sql:17`); sulle spese una colonna facoltativa «pagata con la carta
   X»; il fondo diventa una carta ricaricata da una ricorrente; saldo come servizio puro accanto a `CalcoliFondo.cs`;
   `is_fund` e `fund_id` restano finché il client nuovo non è pubblicato. Test: trasferimento e spese della carta non
   contano due volte. Stima dedotta 2-3 giornate, probabilmente ottimistica (il fondo tocca 59 punti in 23 file).
3. U2 Schermo: «Budget e fondi» diventa «Carte e budget», una scheda richiudibile per carta (nome, saldo,
   «Trasferisci»); nel registro una riga col saldo della carta principale. Sulla guida dell'area spese, nessuna pillola
   nuova.
4. U3 Import da file: una cassetta con due ingressi (file oggi, agente dopo); file letto nel browser, confronto riga per
   riga (nuova, già presente, diversa), conferma dell'utente, scelta della carta; colonne con numeri di carta o IBAN
   scartate nel browser. Nessuna dipendenza nuova. Parte col file d'esempio.
5. U4 Chiave che propone (scrive solo nella cassetta): tabella separata da Muse, funzione propria; Muse non si tocca
   (la sua funzione accetta ogni chiave non revocata né scaduta,
   `supabase/migrations/20261217000000_revoca_anon.sql:54-61`). Scadenza 90 giorni, tetto di righe al giorno; nel
   Profilo crea (segreto visto una volta), elenco, revoca, registro. Condizioni: la migration del 17 dicembre non si
   modifica; la nuova porta la sua verifica di cosa anon può eseguire; uno script di produzione nuovo sostituisce
   quello della revoca del 14 dicembre (il vecchio, rilanciato dopo U4, si ferma con errore); prova in locale; privacy
   chiusa.
6. U5 Chiave che legge, solo se l'utente la vuole, dopo la revisione scritta del vincolo del 14 dicembre
   (`handoff/consenso-2026-12-14/esito.md:13`, «niente lettura dei dati reali»): tabella separata, solo spazio
   Personale, finestra di lettura limitata, scadenza 30 giorni, stessa risposta per chiave errata, scaduta o revocata,
   registro di ogni lettura visibile nell'app, revoca in un gesto. Fino ad allora l'analisi passa dall'esportazione che
   Eton già fa (`Services/CalcoliGriglia.cs:74`).

## Cosa NON fare
Rilanciare in produzione lo script 11 vecchio dopo U4; lanciare lo script della chiave Muse; un sistema conti accanto
ai fondi; una chiave unica che legge e scrive; una chiave che legge consegnata a Muse; lettura sugli spazi condivisi;
scrittura diretta degli estratti nelle spese; collegamenti a banche (PSD2) o a Satispay; chiave amministrativa;
numeri di carta, IBAN o scadenze in qualunque campo; un server proprio; produzione prima dell'informativa compilata.

## Decisioni dell'utente
1. Fondo e carta: stesso concetto (raccomandato) o distinti — prima di U1.
2. Trasferimento: nel mese contano i soldi trasferiti o le spese fatte con la carta — prima di U1.
3. Carta della persona o dello spazio di coppia — prima di U1.
4. File d'esempio da una carta e da Satispay — prima di U3.
5. Titolare, email, regione e data dell'informativa — prima di ogni chiave in produzione.
6. Scrittura dell'agente: proposta confermata (default) o diretta — prima di U4.
7. Lettura dell'agente: sì o no, e su quali spazi (solo Personale, raccomandato) — prima di U5.
8. Un sì separato per ogni migration in produzione, ogni chiave generata, la rete verso il fornitore dell'agente.
