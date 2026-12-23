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

- 2026-12-23 utente (chat), sui passi «unisco le correzioni e rilancio i test; riprovo i punti corretti; ti chiedo il sì per pubblicare»: «ok hai il mio
  permesso a fare tutto cosi non me lo devi chiedere di nuovo. procedi fino al punto 3». Lettura: la 66 si pubblica senza un altro sì, se test e riprova
  sono verdi. Vale per questa pubblicazione.
- 2026-12-23 utente (chat), alla domanda «Il codice di Eton può essere mandato ad Antigravity per la prova?»: «Sì, può andare». Vale per la prova in
  ombra dei revisori del coordinatore della configurazione, su diff e brief; mai configurazioni locali, chiavi o account. Non apre correzioni qui.
- 2026-12-23 utente (chat), alla domanda «Faccio mostrare in «Carte» il saldo di oggi?»: «Sì, saldo di oggi». Unità 67, prima della 66: il saldo
  mostrava anche i movimenti con data futura, diverso da «Hai adesso» e da «Controlla il saldo».
- 2026-12-23 `da ratificare` (unità 66): cinque scelte in `handoff/66-ti-aiuto-io/resoconto.md` («DA RATIFICARE»): le risposte a metà si perdono
  ricaricando; ciò che si crea nell'intervista non sta in «Quello che ho capito»; nessuna proposta in una Home senza spese; il salvadanaio si ritrova in
  «Carte»; i soldi «da fuori» non abbassano nessun conto e non si ripetono ogni mese. Raccomandazione: tenerle tutte.
- 2026-12-23 `da ratificare` (unità 67): sei scelte in `handoff/67-saldo-di-oggi/resoconto.md`: anche obiettivi, investimenti e avviso di chi archivia
  contano fino a oggi; i fondi no.
- 2026-12-23 `da ratificare` (unità 65, dopo la prova): chiudendo l'intervista (Esc, X, «Salta», indietro) una risposta completa si salva davvero, una incompleta resta
  solo sul dispositivo.
- 2026-12-23 `da ratificare` (unità 65): dieci scelte dell'intervista, in `handoff/65-intervista/resoconto.md` («DA RATIFICARE»); le più visibili:
  si apre da sola una volta sola e solo su uno spazio vuoto, lo stipendio sta nel terzo passo, l'indietro del telefono torna alla domanda prima.
- 2026-12-23 `da ratificare` (unità 63): «No, non ancora» segna il pagamento di questo mese a fine mese, così la cifra lo toglie subito; «Correggi» apre
  la pagina di modifica; gli spiccioli si chiedono dopo il salvataggio e senza risposta vale «No»; i centesimi che avanzano dalle rate vanno
  nell'ultima. Raccomandazione: tenerle tutte. Si annullano con poche righe, indicate nel suo resoconto.
- 2026-12-23 `da ratificare` (unità 64): «Entro quando» si sceglie per mese, fino a 36 mesi avanti, e vale la fine del mese; «Qualcosa di nuovo» in
  «Sposta soldi» crea sempre un salvadanaio, dentro la carta da cui si prendono i soldi, senza chiedere dove; il salvadanaio nuovo parte da zero alla
  data dello spostamento. Raccomandazione: tenerle tutte. Si annullano con poche righe, indicate nel suo resoconto.
- 2026-12-23 `da ratificare` (unità 60): «Torna: è giusto così» segna la carta come controllata oggi; dopo una spesa segnata da un limite si
  resta in Movimenti; su schermo largo niente tasto fisso dove c'è già «Segna una spesa»; due note in più nel riepilogo fino alla 63; «N in corso»
  dei limiti chiuso all'apertura; sotto 1100 px l'intestazione della Tabella non resta ferma mentre si scorre; uno spazio creato da te dice «puoi
  invitare altri» anche se altri ci sono già. Raccomandazione: tenerle tutte. Si annullano con poche righe, indicate nel suo resoconto.
- 2026-12-22 `da ratificare` (unità 61): la scheda per chi riceve un codice si chiama «Entra con un codice»; con la tastiera aperta sparisce
  «Scrivi / Vedi la nota»; i pulsanti «Elimina» dicono che cosa eliminano. Raccomandazione: tenerle tutte. Si annullano con poche righe.
- 2026-12-22 `da ratificare` (unità 59): un carattere solo in tutta l'app, anche mentre si scrive una nota e nei blocchi di codice, che prima
  ne avevano uno a spaziatura fissa. Raccomandazione: tenerlo, è la guida. Si annulla con due righe di stile.
- 2026-12-22 utente (chat), sui due script della 62 (entrate-su-carta, obiettivi-da-parte) da lanciare in produzione: «lanciati».
- 2026-12-22 utente (chat): «non ho lo script, non mettermelo negli appunti ma dammelo in chat cosi non capita che lo perdo». Gli script si
  scrivono per intero in chat.
- 2026-12-22 utente (chat): «puoi avviare tutte le sessioni mancanti, ho bisogno di finire in fretta». Lettura: 59-66 partono senza
  chiederle una per una, al più due che scrivono insieme, a file disgiunti, in worktree separati.
- 2026-12-22 `da ratificare` (coordinatore, parere di `tech-advisor`): un'entrata alza il saldo solo se ha una carta, e quelle già scritte
  restano senza effetto; «nessuna carta» resta ammessa; la cifra della Home conta tutte le carte di pagamento dello spazio aperto, anche se
  condiviso, perché nell'app le carte sono dello spazio. Raccomandazione: confermare. Si annulla nel calcolo, senza toccare i dati.
- 2026-12-22 utente (chat), al prototipo del giro 3 («Quale aspetto scegli per Eton: Luce, Sera o Colori?»), verbatim: «ma teniamole
  tutte no». Lettura: direzione approvata, i tre aspetti restano e chi usa l'app sceglie il suo. Guida unica: `docs/direzione-visiva.md`
  e `.html`; quelle del 17/12 in `storico/docs/direzione-visiva-2026-12-17.*` e `direzione-visiva-area-spese-2026-12-17.md`.
- 2026-12-22 `da ratificare` (coordinatore): si parte con Colori, per tutti; si cambia da «Aspetto» nel Profilo e la scelta resta su quel
  dispositivo (niente database). Raccomandazione: confermare. Si annulla cambiando il valore di partenza.
- 2026-12-22 utente (chat): «nel layout da telefono considera che quando devi scrivere si alza la tastiera». Regola in
  `handoff/direzione-visiva/proposta-giro-3.md` §E; entra nella guida nuova e nei brief di codice, con prova su un telefono vero.
- 2026-12-22 utente (chat), mentre si costruiva il prototipo del giro 3: «Considera di aggiornare anche la nostra direzione grafica».
  Quindi: `docs/direzione-visiva.md`, `.html` e `docs/direzione-visiva-area-spese.md` si riscrivono in una guida sola, per tutta
  l'app, nel turno in cui sceglie l'aspetto; le vecchie in `storico/docs/` con la loro data. Fino ad allora in testa c'è l'avviso.
- 2026-12-22 utente (chat), al prototipo del giro 2 («Il prototipo ti va bene come nuova grafica di Eton, o vuoi cambiare qualcosa?»),
  verbatim: «si in generale va moolto bene, tranne che mi sembra ancora un applicazione molto tecnica, servirebbe magari rifare la
  grafica in generale per renderla un po piu morbida e accogliente, inoltre metterei delle procedure guidate e interviste iniziali
  per creare una situazione di partenza». Lettura del coordinatore: struttura e flussi del giro 2 tenuti; aspetto da rifare;
  intervista iniziale e procedure guidate da aggiungere. La guida in `docs/` resta quella finché non sceglie l'aspetto nuovo.
- 2026-12-22 utente (chat), alla domanda se creare l'attività di Windows che avvia Docker fuori dall'app di Claude: «Sì, creala».
- 2026-12-22 utente (chat), alla proposta dopo il giro 1 (correzioni all'app e prototipo del giro 2, con la scheda delle scelte da
  confermare): «Procedi con entrambi». Ratificate con la stessa risposta le sette scelte del 18 e 21/12 segnate sotto.
- 2026-12-22 utente (chat), sui tre script del 21/12 da lanciare in produzione: «li ho lanciati tutti».
- 2026-12-22 utente (chat), sul tetto per voce delle sole entrate registrate dall'agente, da 500 a 10.000 €: «Alza il
  tetto». Le spese restano a 500 €.
- 2026-12-22 utente (chat), alla domanda se aprire la 55: «Apri la 55».
- 2026-12-22 utente (chat), verbatim: «comunque penso che si potrebbe osare un po di piu nel migliorare la grafica per
  semplificare la fruizione, ma teniamo questo lavoro per domani in cui ti chiederò di fare diversi giri di utilizzo e
  ad ogni giro raccogliamo informazioni su come migliorare e semplificare. per ora continua con quello che stavi
  facendo». Stanotte nessun altro giro grafico: la candidata del 21/12 resta il punto di partenza.
- 2026-12-21 utente (chat), verbatim: «allora voglio che finiamo di sistemare i problemi che ci sono sul progetto, io mi
  sono segnato queste cose, inoltre tieni in considerazione che se devo segnare delle spese su un fondo non posso
  cliccare sul fondo e fare registra spesa, inoltre risolvi anche questa roba» e «lavora /autonomo hai tempo fino alle 9
  di domani mattina, io sono qui ma non considerarmi». Appunti incollati, verbatim: «metterei varie procedure guidate
  per le persone che iniziano a usare eton, specialmente sulle spese, cosi da non ritrovarsi con un mondo di cose da
  segnare. inoltre come avevo già anticipato sarebbe comodo fornire delle chiamate api da fornire ad un agente ia in
  modo da fargli registrare le spese, tipo se voglio dare a muse la possibilità di inserire dei movimenti, glielo dico
  in chat e lui lo fa se puo connettersi all'api, non mi interessa che legga quanti soldi ho, alla fine non ci sono dati
  sensibili se non la mia disponibilità economica, e non ci sono riferimenti alle carte se non il nome che l'utente gli
  da. inoltre questo sarebbe molto utile per le persone che lo scaricano inizialmente dicono all'agente di fare tutte le
  configurazioni / nelle carte e budget, il budget potrebbe essere connesso a una carta, ad esempio del mio satispay io
  uso il budget per i pranzi di lavoro quindi quando segno una spesa nel budget deve allineare anche la carta. poi vedo
  che ho delle carte archiviate che non mi servono e mi mandano in confusione perche appaiono in home, non possiamo
  eliminarle. / in generale trovo che stia prendendo molto forma eton, pero sono ancora convinto che sia abbastanza
  complesso da utilizzare per una persona che di base non ha voglia di segnare tutte le spese, le funzionalità che ci
  sono vanno benissimo, pero farei una bella analisi del funzionamento delle spese tipo le carte e cose cosi potremmo
  pensare di metterle in impostazioni del profilo, questa è solo un idea chiaramente.» `handoff/NOTTE` scade
  2026-12-22T09:00, `modo: autonomo`. Come nelle notti precedenti: unità `--bg` in `.unita/`, nessuna migration in
  produzione e nessun push (gli script li lancia l'utente al rientro), lo spostamento delle carte nel profilo resta
  un'analisi con proposta, non si implementa senza il suo sì.
- 2026-12-21 utente (chat): «assicurati di star girando con opus 5.6» — coordinatore e unità girano con quel modello; i
  subagent tengono il modello dei loro file.
- 2026-12-21 ratificata 2026-12-22 (coordinatore, dopo il parere di tech-advisor): l'agente IA legge nomi di carte, categorie,
  budget e ricorrenti ma non i saldi né l'elenco delle spese; chiavi solo per lo spazio Personale, 90 giorni, 30 voci
  al giorno e 500 € per voce; niente modifiche né cancellazioni. «non mi interessa che legga quanti soldi ho» si può
  leggere in due modi: se vuole che legga i saldi è un'unità in più. Raccomandazione: confermare. Si annulla prima dello
  script di produzione, cambiando la migration dell'unità 35.
- 2026-12-21 ratificata 2026-12-22 (coordinatore, dopo il controllo di copertura): «fare tutte le configurazioni» letto come
  compresi salvadanai e passaggi automatici, che la 35 escludeva; una spesa dell'agente senza carta prende la carta del
  budget, poi la principale, come il pannello (unità 38). Fuori restano investimenti, spiccioli e trasferimenti
  singoli. Raccomandazione: confermare. Si annulla prima dello script di produzione, togliendo le due funzioni.
- 2026-12-21 utente (chat), verbatim: «quando te lo dico io puoi accenderti docker, pero vorrei comunque che migliorassi
  la /direzione-grafica  a tua scelta su come farla, pero io metterei come /goal quello di semplificare l'utilizzo lato
  user». Docker: non si accende finché l'utente non lo dice in chat.
- 2026-12-21 ratificata 2026-12-22 (coordinatore): «a tua scelta su come farla» letto come scelta dei riferimenti lasciata al
  coordinatore e sì alla rete verso le loro pagine pubbliche soltanto (come il 2026-12-06 e il 2026-12-17): Wise
  (importo per primo), Duolingo (primi passi, una domanda per volta), GOV.UK Design System (moduli per inesperti).
  Ambito: mestiere e struttura; colori e caratteri restano della guida D. Una candidata sola in
  `handoff/direzione-visiva/`; non entra in `docs/` né nel codice senza il sì dell'utente. Raccomandazione: confermare.
- 2026-12-17 utente (chat), verbatim: «sei il coordinatore, scusa ma se io segno una spesa ricorrente come fondo perche
  non appare nei budget, cosi da poterci segnare le singole spese avute, inoltre non potremmo avere l'elenco delle spese
  di satispay collegandolo ? cosi da avere in automatico tutte le operazioni di spesa e di ricarica segnandole
  direttamente nel fondo satispay / migliorerei la gestione di spese che secondo me sta diventando tanto grande per il
  poco spazio che le abbiamo dato, ti chiedo di fare un potenziamento generale dell'applicazione sulla
  /direzione-grafica hai massima libertà nella scelta dei riferimenti, proponimi qualcosa alla fine».
- 2026-12-18 utente (chat), verbatim: «stavo pensando che sarebbe utile replicare anche la situazione reale delle
  carte, senza mettere numeri di carta o altro, ma anche solo il nome delle varie carte, cosi posso gestire intanto il
  saldo della mia carta principale, e poi gestire quanto mi trasferisco su ogni carta, inoltre vorrei che queste cose
  vengano allineate da un ia, tipo vorrei potertici fare connettere mandandoti le mie spese (se posso esportare dalle
  carte le mie spese) cosi che tu allinei la situazione, diciamo che vorrei che un utente possa far uscire una sorta di
  apikey da eton per connetterla al proprio agente (DI CUI SI PRENDE LA RESPONSABILITA' DEI DATI) in modo che gli
  gestisca la situazione finanziaria complicata quindi possiamo anche fare un analisi lanciando un /consenso su come
  potenziare al massimo quella parte e invece mostrare all'utente le informazioni nel modo più semplificato e agevole
  possibile».
- 2026-12-18 utente (chat), alle tre decisioni del consenso sulle carte: «io farei una visualizzazione a card del
  saldo di ogni carta, la carta puo essere sia personale che dello spazio, se creata da uno spazio ogni persona la
  muove singolarmente, la 1 come da raccomandazione» e «procedi in modo /autonomo fino a completamento di tutto il
  lavoro, hai tempo fino alle 3 di notte». Decisione 1: fondo e carta sono lo stesso concetto (il fondo diventa una
  carta che la ricorrente ricarica). Decisione 3: la carta può stare nello spazio Personale o in uno spazio condiviso.
- 2026-12-18 ratificata 2026-12-22 (coordinatore, dopo il parere di tech-advisor): decisione 2 non risposta, e la domanda
  all'utente conteneva un errore mio («è come funziona già il fondo»: oggi il fondo conta la ricarica,
  `Services/CalcoliSpese.cs:36-37`, test `Eton.Tests/CalcoliSpeseTests.cs:82-94`). Stanotte nessun totale esistente
  cambia: `ContaNelMese` resta com'è, la ricarica del fondo resta una spesa, le spese con la carta nuova contano come
  ogni spesa, i trasferimenti fra carte non contano mai. Al rientro la domanda corretta: il mese mostra quanto metti
  nella carta-fondo (oggi) o in cosa lo spendi (regola unica «contano le uscite verso l'esterno», solo client,
  annullabile con un commit).
- 2026-12-18 ratificata 2026-12-22 (coordinatore): «se creata da uno spazio ogni persona la muove singolarmente» letto così: la
  carta dello spazio condiviso la vedono tutti i membri, ogni trasferimento e ogni spesa registra chi l'ha fatto, e la
  scheda mostra il saldo totale con i movimenti per persona. Lettura alternativa: un saldo separato per ciascuna persona.
  Annullabile perché il movimento porta già chi l'ha fatto: il saldo per persona è un filtro in più.
- 2026-12-18 ratificata 2026-12-22 (coordinatore): stanotte solo ciò che non aspetta altre risposte — U1 carte, U2 schermo
  a schede col saldo di ogni carta, i due ritocchi rimasti dall'unità 18. Fermi: import da file (manca il file
  d'esempio), chiavi per l'agente (informativa e decisioni 5-7), UC1 (colore del bordo, scelta dell'utente).
- 2026-12-18 utente (chat), provando le carte in produzione: «il nome della carta principale è Mediolanum mentre l'altra
  carta è Hype, poi informiamoci per capire se possiamo esportare le spese cosi le confrontiamo con quelle segnate e
  segnamo quelle mancanti, sia da sati, sia da mediolanum e sia da hype, tieni anche in considerazione che su satispay e
  su hype ho dei salvadanai su cui metto soldi da parte, quindi probabilmente andrà potenziata la dashboard della carta
  considerando che ogni tot metto da parte dei soldi nei salvadanai e in satispay ho anche dei profili di investimento».
- 2026-12-18 coordinatore, su richiesta dell'utente in chat: create in produzione le carte «Mediolanum» (principale,
  saldo al 18/12) e «Hype» (saldo al 18/12, senza salvadanai). Il repository è pubblico: importi e movimenti
  personali stanno solo in `handoff/analisi-2026-12-18/`, esclusa da git in locale (.git/info/exclude).
- 2026-12-18 utente (chat): GTT e Youtube family «entrambi da mediolanum, prima di registrare le spese nelle carte
  conviene che capiamo come tirare fuori i dati».
- 2026-12-18 utente (chat): «hype come fondo da cui pago la ricarica di claude e dal prossimo mese anche le ricariche
  gtt». Quindi scelta A: la ricarica Hype è la spesa del mese, Claude (e da gennaio 2027 il GTT) sono spese dal fondo
  Hype. Il GTT di settembre-dicembre resta da Mediolanum.
- 2026-12-18 utente (chat): «Una per movimento» (Satispay) e «Aggiungi i supermercati» (al posto della ricorrente
  Spesa alimentare). Lo script dei movimenti (fuori dal repository, che è pubblico) l'ha lanciato in produzione:
  116 righe nuove. Aperto: il fondo Hype conta le ricariche dal 19/11/2025, ma le spese Hype ci sono solo da settembre.
- 2026-12-18 utente (chat): mandata l'esportazione Hype 19/11/2025–30/08/2026; lanciato in produzione lo script delle
  spese del fondo Hype di quel periodo (riepilogo incollato: 74 righe). Chiuso il punto aperto sopra. Restano per la
  dashboard: fondo come rabbocco (Satispay), salvadanai e investimenti fuori dalle spese, ricorrenti pagate da Hype
  fuori dal fondo, budget di categoria che non vede le spese dal fondo.
- 2026-12-19 utente (chat, popup sulla dashboard delle carte): su «Satispay e Hype carte vere» → «penso di non aver
  capito bene cosa vuoi cambiare, io pensavo di automatizzare il più possibile considerando che i momenti ripetuti
  dovrebbero esserci tutti»; sugli investimenti → «non possiamo metterli sotto satispay in una nuova sotto sezione
  investimenti in cui segnamo tutti gli investimenti e impostiamo che ogni mese nei casi dei 30 + 30 si levano da una
  carta e finiscono li»; sullo storico → «Converti tutto». Parere tech-advisor: carte vere al posto dei fondi, sezioni
  figlie (risparmio, investimento) alimentate da trasferimenti, carta sulla ricorrente.
- 2026-12-19 utente (chat): ha lanciato in produzione, uno alla volta, gli script del lotto D1: sezioni-carte,
  passaggi-ricorrenti, carta-ricorrenti, allinea-saldo, passaggi-due-settimane, lo script personale delle azioni,
  la prova della conversione (prima fermata su una ricarica Hype datata oggi, corretta dall'unità 27b) e la
  conversione vera. Il riepilogo della conversione vera è identico a quello della prova, coi tre controlli «ok».
  Gli script lanciati sono in `storico/docs/sql/`. Importi e saldi stanno solo in chat: il repository è pubblico.
- 2026-12-19 utente (chat), sui salvadanai di Satispay: «i salvadanai sono due, il primo si chiama salvadanaio
  remunerato e ha un automazione di 30 euro ogni 15 del mese, mentre l'altro salvadanaio lo uso come contenitore per
  spostarci eventuali soldi che rimangono prima della ricarica del mese di satispay». E: «direi di aprire subito il
  lavoro degli spiccioli, cosi quando segno una spesa sul budget di satispay in automatico mi chiede se voglio segnare
  lo spicciolo nel fondo e al mio ok li mette li». Investimenti allineati sui fondi al valore di oggi più le azioni al
  prezzo pagato (versato dei fondi sconosciuto).
- 2026-12-18 utente (chat): «tutti gli script al db in produzione li lanciamo quando hai finito tutto». Quindi: nessun
  push né pubblicazione finché l'utente non ha lanciato gli script; a lavoro finito gli si consegna l'elenco in ordine.
- 2026-12-18 ratificata 2026-12-22 (coordinatore, risposta all'unità 20): la striscia di 15px a destra a 1280px resta; secondo
  tech-advisor, a memoria e non verificato, nessun ritocco CSS la copre e serve spostare lo scorrimento su un
  contenitore interno (unità sua). Da provare nel browser al rientro: un elemento fisso con `right: -16px` su una
  pagina corta.
- 2026-12-18 utente (chat), alla scheda unica delle ratifiche (14 e 17 dicembre, unità 10-17, mandato 17 aggiunto dal
  capo): «Sì, ratifico tutte» — tutte ratificate come raccomandate.
- 2026-12-17 ratificata 2026-12-18 (coordinatore): «massima libertà nella scelta dei riferimenti» letto come scelta dei
  riferimenti lasciata al coordinatore e sì alla rete verso le loro pagine pubbliche soltanto (come il 2026-12-06):
  Actual Budget (demo), Mercury (demo), Linear. Ambito: il mestiere (scale, spazi, stati, movimento) più la struttura
  della gestione spese; colori e caratteri restano quelli della guida D. Annullabile: la candidata non entra in `docs/`
  senza il sì dell'utente.
- 2026-12-17 utente (chat), sulla candidata: «si in generale si, ma in generale usiamo piu card e componenti
  collassabili nelle spese e meno tabella excel». Correzione applicata e provata nel browser integrato; la candidata
  diventa la guida dell'area spese (`docs/direzione-visiva-area-spese.md`, `docs/direzione-visiva.html`), la guida di
  prima in `storico/docs/direzione-visiva-2026-12-06.*`. Approvazione letta come «sì con la correzione», senza
  rimostrargliela prima di scriverla in `docs/` — ratificata 2026-12-18: annullabile riportando i due file da `storico/`.
- 2026-12-17 utente (chat), verbatim: «ok si segui lo sviluppo in modo /autonomo io torno per le 22 stasera, fai tutto
  cio che ce da fare, e spiegami poi al mio rientro come collegare satispay (se hai previsto di farlo non ho visto
  niente in merito nella tua risposta)». `handoff/NOTTE` scade 2026-12-17T22:00, `modo: autonomo`. La scheda
  dell'unità 15 è ritirata: parte `--bg`. Lotti: 15, poi 16 (riusa i componenti della 15). L'import Satispay non
  parte: manca il file d'esempio; al rientro la spiegazione.

- 2026-12-14 utente (chat): «ti chiedo di fare tutti i lavori che ci sono da fare in modo /autonomo hai tempo fino ale
  01.00 di stanotte, se hai bisogno di me puoi chiedermi cose ora». `handoff/NOTTE` scade 2026-12-15T01:00.
- 2026-12-14 utente (chat), su Satispay: «al momento segno solo la ricarica, ma sarebbe carino poter anche segnare le
  spese, quindi satispay dovrebbe essere una spesa ma che a sua volta diventi un contenitore di budget su cui
  registrare spese». Diventa l'unità 13.
- 2026-12-14 ratificata 2026-12-18 (capo): lotti della notte — 10 e 11 insieme (file disgiunti, una sola migration), poi 12,
  poi 13 (migration ciascuna, file condivisi). Docker acceso dal capo per tutta la notte, spento al rientro.

- 2026-12-14 utente (chat): «ho segnalato al team di muse della necessità di gestire quali notifiche vede, intanto che
  loro ci lavorano noi sviluppiamo la parte che abbiamo e non connetto muse fino a quando non saprò che l'hanno fatto».
  Risposte al popup: Muse «di un azienda, meta»; spazio «Solo Personale»; «Scrive diretto».
- 2026-12-14 ratificata 2026-12-18 (capo): tetto di 30 spese al giorno per chiave e 500 € per spesa; nessuna colonna nuova
  sulle spese, le voci di Muse si riconoscono dal registro. Annullabile cambiando i valori nella migration dell'unità 11
  prima della produzione.
- 2026-12-14 ratificata 2026-12-18 (capo): le categorie personali appartengono allo spazio, non alla persona. Annullabile
  riscrivendo il mandato 12 prima del lancio.
- 2026-12-14 utente (chat), appunti: categorie personali per i budget; ricorrente come contenitore di budget
  (Satispay); il numero grande del registro deve essere il saldo («se prendo 1361 e spendo 361 mi aspetto di vedere li
  1000»).

- 2026-12-07 utente (chat, popup «Email», dopo il parere di tech-advisor): «Casella nuova + inoltro» — casella gratuita
  dedicata con inoltro alla principale, unica per [EMAIL] dell'informativa e `Services/Contatti.cs`; nell'app, dopo,
  «Scarica una copia dei miei dati» e le segnalazioni interne (voce 14 del consenso). Popup «Comune»: «Nessun comune»
  — l'informativa dice «Andrea Valente, privato». Da aggiungere all'informativa: base giuridica e reclamo al Garante.
- 2026-12-07 utente (chat): «saltiamo questi test ora, mi va bene cosi, sembra funzionare tutto, poi se trovo bug me
  li segno io» — §7 delle unità 01-08 chiuso dall'utente dopo le prove di aggiornamento e pannello spesa sull'app
  pubblicata; nota: «lo sfondo si vede veramente poco».
- 2026-12-07 utente (chat, popup «Ratifiche»): «Ratifico tutte» — ratificate le scelte della notte del 6 e del 7 e
  i DA RATIFICARE dei resoconti 01-07, come raccomandati.
- 2026-12-07 utente (chat, popup «Foto profilo», dopo il parere di tech-advisor): «Sì, solo foto Google» — S5:
  `avatar_url` solo `lhN.googleusercontent.com`, migrazione nuova e terzo script; unità 08.
- 2026-12-07 utente (chat, popup «Confronto», dopo il parere di tech-advisor): «Allo stesso giorno» — Home e Spese
  confrontano dal 1 allo stesso giorno del mese scorso, come la guida; unità 08.
- 2026-12-07 utente (chat, popup «Copie vecchie»): «Sì, toglile» — tolte le quattro copie in `G:\Sviluppo\wt-Eton\`
  (rami già tutti in main, nessuna modifica non salvata); i rami restano.
- 2026-12-06 utente (chat, popup «Rientro»): «torno intorno alle 3 di notte» — `handoff/NOTTE` scade
  2026-12-07T03:00, `modo: autonomo`.
- 2026-12-06 utente (chat, a metà turno, dopo l'annuncio che la riga `.unita/` era stata negata dalla guardia
  notturna): «ti do già il mio si» — il sì non sposta la guardia: la riga resta un gesto dell'utente (comando dato in
  chat).
- 2026-12-06 i primi due capoversi della lista (descrizione del budget, scelta delle spese, ricorrente o per N mesi)
  sono il goal 2.5, chiuso e pubblicato il 2026-11-20: non si rifanno — **ratificata 2026-12-07**. Raccomandazione:
  confermare; se manca qualcosa rispetto a ciò che vedi nell'app, dirlo e diventa un'unità.
- 2026-12-06 «puoi prendere tranquillamente dei riferimenti da concorrenti» si legge come la scelta dei riferimenti
  lasciata al coordinatore e il sì alla rete verso le loro pagine pubbliche soltanto (passo 3 di
  `/direzione-grafica`): Copilot Money, Lunch Money, Monarch — **ratificata 2026-12-07**. Raccomandazione: confermare.
- 2026-12-06 ambito della direzione grafica: carattere e tema «neural connection» nel gestionale, tenendo i due
  accenti (blu dove si preme, verde dove si constata), che l'utente aveva tenuto il 2026-08-13 scartando il
  ripensamento della tavolozza; scala dei testi, cifre, spazi, stati e movimento cambiano — **ratificata 2026-12-07**.
  Raccomandazione: confermare.
- 2026-12-06 check-up sulle aree `sicurezza` e `qualita`; `grafica` esclusa perché la guida visiva non c'è ancora
  (non ci sarebbe niente con cui confrontare) — **ratificata 2026-12-07**. Raccomandazione: confermare; la grafica a codice
  si fa dopo l'approvazione della guida.
- 2026-12-06 gli script `check-up.js` e `consenso.js` sono copiati in `handoff/check-up/2026-12-06/` e
  `handoff/consenso-2026-12-06/` perché lo strumento dei flussi di lavoro legge solo file dentro la cartella del
  progetto — **ratificata 2026-12-07**. Raccomandazione: confermare; si archiviano a lavoro finito.

- 2026-12-06 utente (chat, al rientro, bottone): «Sì, mostramele» — `handoff/NOTTE` tolto, le quattro direzioni
  aperte nel browser integrato.
- 2026-12-06 utente (chat, popup «Direzione»): «mi piacciono un po tutte, fai scegliere a degli agenti che provano le
  varianti e simulano degli utenti inesperti di informatica. inoltre delle direzioni che mi hai dato non posso provare
  tutta l'applicazione e questa è una critica che ti faccio in generale per le direzioni visive» — la scelta è
  delegata ad agenti-utenti; segnalazione `~/.claude/segnalazioni/2026-12-06-direzioni-visive-una-pagina-sola.md`.
- 2026-12-06 utente (chat, popup «Tema neural»): «lo metterei come un elemento di sfondo migliorato con le tue
  competenze di 3d, non troppo invasivo».
- 2026-12-06 un prototipo unico dell'app intera (`handoff/direzione-visiva/prototipo-app.html`) con selettore delle
  varianti A-D e lo sfondo 3D, al posto di quattro prototipi separati; la scelta la dà un giudice (`tech-advisor`)
  sui resoconti degli agenti-utenti — **ratificata 2026-12-07**. Raccomandazione: confermare.

- 2026-12-06 utente (chat): «ti dico già di aggiungere anche un analisi di come semplificare l'utilizzo
  dell'applicazione, facendo sempre un bel giro con agenti inesperti, piu rendiamo l'applicazione semplice da usare è
  meglio è. senza perdere funzionalità ovviamente» — lo stesso giro degli agenti-utenti raccoglie i punti di attrito;
  un'analisi di semplificazione va in `handoff/analisi-2026-12-06/semplificazione.md`.
- 2026-12-06 variante grafica: D (base B, libro mastro) con tre correzioni prese da C — confronto col mese scorso in
  forma corta con la freccia, etichette di sezione in minuscolo a 13-14 px, un'etichetta sola per blocco — scelta da
  tech-advisor sulle quattro prove di Rosa, che non distinguono gli impianti; poggia sul consenso — ratificata
  2026-12-06: utente (chat): «Sì, va bene D». D diventa `docs/direzione-visiva.html` e `.md`; le quattro direzioni di
  una pagina vanno in `storico/`.
- 2026-12-06 nella guida `docs/direzione-visiva.md` `--t-xs` vale 12px, non gli 11px del prototipo approvato (regola
  «nessun testo sotto i 12px» dalla prova con utenti inesperti) — **ratificata 2026-12-07**. Raccomandazione: confermare.
  Annullare: `--t-xs` torna 11px nella guida.
- 2026-12-07 00:07 utente (chat): «allora io direi di fare tutto in sequenza secondo tua raccomandazione, lavora in modo
  /autonomo io torno per le 3 di notte, hai completa gestione del lavoro, chiudi tutti i punti aperti che non
  richiedono me» — `handoff/NOTTE` scade 2026-12-07T03:00, `modo: autonomo`. Letto come: voce A del consenso sì
  (prima «pronti a invitare», poi la grafica sulla guida D con le semplificazioni, poi chiusura del codice e trasloco);
  voce B «al rilascio», come la raccomandazione; l'obiettivo del goal è questa frase, nella sequenza qui sopra —
  **ratificata 2026-12-07**. Raccomandazione: confermare. Restano all'utente: lo script SQL da lanciare in DBeaver, il backup
  se serve un servizio esterno, gli account Cloudflare e il repository privato.
- 2026-12-06 le copie di prova `prova-utenti/prova-A…D.html` partono ciascuna sulla propria variante (riga 2 e 941):
  identiche, il browser integrato non le ricaricava e lo stato restava sporco fra una prova e l'altra.

## PARTIZIONE

| Unità | Cosa | Dove | Dipende da | Stato |
|---|---|---|---|---|
| **misure dei riferimenti** | ui-recon su Copilot Money, Lunch Money, Monarch | coordinatore, subagent | — | PARZIALE — tre misure in `handoff/direzione-visiva/misure/`; i grafici dei tre siti sono immagini, misurati solo a occhio |
| **analisi** | prodotto e guadagno; prestazioni, capienza, chiusura del codice, sicurezza | coordinatore, tech-advisor | — | PARZIALE — `handoff/analisi-2026-12-06/prodotto.md` e `prestazioni-costi-sicurezza.md`; pareri, con fatti marcati «verificato» o «a memoria» |
| **direzione grafica** | A-sinapsi, B-libro-mastro, C-strumento, D-combinata (raccomandata dal consenso) in `handoff/direzione-visiva/` | coordinatore, subagent | misure | PARZIALE — le quattro provate nel browser integrato dal disco da live-testing: A, B, C verdi alla seconda prova (7 punti × 2 larghezze), D verde alla seconda prova dopo 2 difetti corretti. Prototipo dell'app intera `prototipo-app.html`; prove di Rosa, 66 anni, una variante per volta in `prova-utenti/esito-A…D.md` (voti A 6/7/6, B 6/7/6, C 7/7/7, D 6/6/7); giudice tech-advisor: D con tre correzioni da C, confidenza media; semplificazione in `handoff/analisi-2026-12-06/semplificazione.md`. D corretta approvata dall'utente; guida scritta, verifica: ls G:/Sviluppo/Eton/docs/direzione-visiva.* → G:/Sviluppo/Eton/docs/direzione-visiva.md (e `.html`, aperta nel browser integrato: variante d, selettore nascosto, console senza errori); le quattro pagine singole in `storico/handoff/direzione-visiva/` |
| **check-up** | sicurezza e qualità per zone | coordinatore, workflow | — | PARZIALE — `handoff/check-up/2026-12-06/rapporto.md`: 33/33 rilievi verificati, 3 di sicurezza (1 alto = S1), 30 semplificazioni; copertura di sicurezza parziale su Services, Pages, Shared |
| **consenso** | 4 voci: strada, direzione grafica, AI/Drive/Keep, chiusura del codice e console | coordinatore, workflow | check-up, analisi | PARZIALE — `handoff/consenso-2026-12-06/esito.md`: accordo sull'impianto alla tornata 3 su 4 voci su 4, 48 agenti; decisioni all'utente |
| **01-inviti-sicuri** (lotto 1) | S1 + S3 + vincolo foto profilo + funzione `delete_my_account()` in una migrazione; script per DBeaver; app sugli inviti | `--bg` in `.unita/01-inviti-sicuri` | — | FATTO — unita su main; verifica: mcp__synapse__test root=G:\Sviluppo\Eton → test: 0 failed, 486 passed, 0 skipped (database non toccato: script `docs/sql/2026-12-07_inviti-sicuri_in_produzione-supabase.sql` e `supabase/verifica-rls.sql` sezioni 14-18 da lanciare dall'utente; §7 su SpaceDetail alla sessione con l'utente) |
| **02-informativa-account** (lotto 1) | pagina informativa, link «Segnala un problema», «Elimina l'account» nel Profilo | `--bg` in `.unita/02-informativa-account` | contratto `delete_my_account()` dalla 01 | FATTO — unita su main; verifica: mcp__synapse__test root=G:\Sviluppo\Eton → test: 0 failed, 462 passed, 0 skipped (§7 alla sessione con l'utente: sei punti in `SCOSTAMENTI` del resoconto; segnaposto email e titolare da ratificare) |
| **03-grafica-base** (lotto 2) | variabili di `app.css` sulla guida D, testi ≥12px, etichetta unica, navigazione, sfondo neurale 3D | `--bg` | lotto 1 unito, build e test verdi su main | FATTO — unita su main; verifica: mcp__synapse__test root=G:\Sviluppo\Eton → test: 0 failed, 487 passed, 0 skipped (§7 alla sessione con l'utente: otto schermate in `SCOSTAMENTI`; sette scelte da ratificare nel resoconto) |
| **04-semplificazioni** (lotto 2) | voci 1, 2a-b, 6, 8, 10 di `semplificazione.md` nelle pagine | `--bg` | come la 03, insieme a lei a file disgiunti | FATTO — unita su main; verifica: mcp__synapse__test root=G:\Sviluppo\Eton → test: 0 failed, 487 passed, 0 skipped (voce 6 non applicabile; §7 alla sessione con l'utente) |
| **05-pannello-spesa** (lotto 3) | pannello d'inserimento con attesa visibile, «Salva» fisso, «+ Segna spesa» (voci 4, 5) | `--bg` | lotto 2 unito | FATTO — unita su main 2026-12-07 01:35; verifica: mcp__synapse__test root=G:\Sviluppo\Eton → test: 0 failed, 496 passed, 0 skipped — 6.4s — root: G:/Sviluppo/Eton (con la 06; §7 alla sessione con l'utente; sette scelte da ratificare nel resoconto) |
| **07-limiti-campi** (lotto 4) | resto di S4: tetti di dimensione sulle colonne scrivibili senza tetto, numero massimo di spazi per persona, script per DBeaver | `--bg` | lotto 3 unito | FATTO — unita su main 2026-12-07 01:52; verifica: mcp__synapse__test root=G:\Sviluppo\Eton → test: 0 failed, 508 passed, 0 skipped — 4.8s — root: G:/Sviluppo/Eton (database non toccato: migrazione, sezione 20 di `verifica-rls.sql` e `docs/sql/2026-12-07_limiti-campi_in_produzione-supabase.sql` da lanciare dall'utente; quattro scelte da ratificare nel resoconto) |
| **06-invito-e-cancellazioni** (lotto 3) | «Invita una persona» con condivisione, azioni distruttive staccate, testo del codice in Benvenuto, query FK nello script (voci 3, 7) | `--bg` | lotto 2 unito, insieme alla 05 | FATTO — unita su main 2026-12-07 01:21; verifica: mcp__synapse__test root=G:\Sviluppo\Eton → test: 0 failed, 490 passed, 0 skipped — 5.4s — root: G:/Sviluppo/Eton |
| **08-foto-e-confronto** | S5 foto solo Google (migrazione e terzo script), confronto allo stesso giorno in Home e Spese, commento nei limiti | side session | lotto 4 unito | FATTO — su main 2026-12-07 (eee11b7); verifica: mcp__synapse__test root=G:\Sviluppo\Eton → test: 0 failed, 520 passed, 0 skipped — 15.0s — root: G:/Sviluppo/Eton (script di produzione lanciato dall'utente; §7 alla sessione con l'utente) |
| **09-sfondo-visibile** | sfondo neurale più visibile, testi leggibili | side session | 08 pubblicata | FATTO — su main 2026-12-07 (1ccf0b3, variante B «dentro la rete» scelta dall'utente); verifica: mcp__synapse__test root=G:\Sviluppo\Eton → test: 0 failed, 520 passed, 0 skipped — 5.1s — root: G:/Sviluppo/Eton (FUORI SCOPE nel resoconto: testi piccoli fuori dalle schede, pausa dell'animazione, sfondo su /privacy, fluidità su telefono) |
| **consenso Muse** | 4 voci sull'integrazione dell'assistente Muse | coordinatore, workflow | — | PARZIALE — `handoff/consenso-2026-12-14/esito.md`: accordo sull'impianto alla tornata 3 su 4 voci su 4, 48 agenti; risposte dell'utente trascritte nell'esito |
| **10-saldo-registro** (lotto N1) | numero grande del registro e della Home = saldo del mese quando ci sono entrate | `--bg` in `.unita/10-saldo-registro` | — | FATTO — unita su main 2026-12-14; verifica: mcp__synapse__test root=G:\Sviluppo\Eton → test: 0 failed, 523 passed, 0 skipped — 7.2s — root: G:/Sviluppo/Eton (§7 alla sessione con l'utente; cinque scelte di testo da ratificare nel resoconto) |
| **11-accesso-assistente** (lotto N1) | chiave limitata per Muse, funzione per anon, registro, script di verifica; solo locale, non in produzione | `--bg` in `.unita/11-accesso-assistente` | insieme alla 10, a file disgiunti | FATTO — unita su main 2026-12-14; verifica: mcp__synapse__test root=G:\Sviluppo\Eton → test: 0 failed, 523 passed, 0 skipped — 5.6s — root: G:/Sviluppo/Eton (verifica sul Supabase locale nel resoconto: 20 rifiuti attesi su 20; migration NON in produzione; cinque scelte da ratificare) |
| **12-categorie-personali** (lotto N2) | categorie aggiunte dall'utente, usabili nelle spese e nei budget | `--bg` in `.unita/12-categorie-personali` | lotto N1 unito, build e test verdi | FATTO — unita su main 2026-12-14; verifica: mcp__synapse__test root=G:\Sviluppo\Eton → test: 0 failed, 551 passed, 0 skipped — 4.7s — root: G:/Sviluppo/Eton (verifica locale 17 rifiuti attesi su 17; le correzioni SQL del brief 4 non sono ripassate dai revisori: threat-hunter lanciato dal capo; §7 e script di produzione con l'utente; otto scelte da ratificare) |
| **13-fondo-satispay** (lotto N3) | ricorrente che fa da fondo: spese pagate dal fondo fuori dai totali, residuo visibile | `--bg` in `.unita/13-fondo-satispay` | lotto N2 unito | FATTO — unita su main 2026-12-14; verifica: mcp__synapse__test root=G:\Sviluppo\Eton → test: 0 failed, 574 passed, 0 skipped — 5.7s — root: G:/Sviluppo/Eton (verifica locale 8 rifiuti attesi su 8; correzioni dei brief 4-6 non ripassate dai revisori: threat-hunter nella 14; §7 e script di produzione con l'utente; sette scelte da ratificare) |
| **14-revoca-anon** (lotto N4) | togliere al ruolo pubblico l'esecuzione delle 15 funzioni vecchie (rilievo dell'unità 11), validare descrizione e categoria nella funzione dell'assistente prima dell'insert | `--bg` in `.unita/14-revoca-anon` | lotto N3 unito | FATTO — unita su main 2026-12-14; verifica: mcp__synapse__test root=G:\Sviluppo\Eton → test: 0 failed, 574 passed, 0 skipped — 6.5s — root: G:/Sviluppo/Eton (tutti gli script di verifica sul locale con gli esiti attesi; script di produzione condizionale, da lanciare dopo quelli di 12 e 13; quattro scelte da ratificare) — `handoff/14-revoca-anon/mandato.md` (aggiunta dal capo, da ratificare) |
| **candidata area spese 2026-12-17** | misure di Actual Budget, Mercury, Linear in `handoff/direzione-visiva/misure/2026-12-17-*.md`; candidata `handoff/direzione-visiva/candidata-2026-12-17.html` e `.md` (registro per giorno, filtri a chip, dettaglio laterale, «Budget e fondi», import Satispay finto) | coordinatore, subagent | — | PARZIALE — approvata dall'utente con la correzione «più card e componenti collassabili» (2026-12-17), riprovata nel browser integrato dal disco, console senza errori; ora in `docs/direzione-visiva-area-spese.md` e `docs/direzione-visiva.html`, la guida di prima in `storico/docs/` |
| **15-budget-e-fondi** | «Budget e fondi» a schede richiudibili coi fondi, scheda «Fondi» in Home | side session | guida dell'area spese in `docs/` | FATTO — unita su main 2026-12-17 (15b4652); verifica: mcp__synapse__test root=G:\Sviluppo\Eton → test: 0 failed, 581 passed, 0 skipped — 20.4s — root: G:/Sviluppo/Eton (§7 alla sessione con l'utente, dieci righe NON VERIFICABILE in SCOSTAMENTI del resoconto; quattro scelte da ratificare; worktree `.unita/15-budget-e-fondi` non rimosso: «Permission denied», ramo unito) |
| **16-registro-schede** (lotto S2) | registro e ricorrenti a schede richiudibili, filtri a chip, dettaglio laterale | `--bg` in `.unita/16-registro-schede` | 15 unita, build e test verdi | FATTO — unita su main 2026-12-17 (d9c790d); verifica: mcp__synapse__test root=G:\Sviluppo\Eton → test: 0 failed, 608 passed, 0 skipped — 16.3s — root: G:/Sviluppo/Eton (§7 alla sessione con l'utente; otto scelte da ratificare; due file nuovi fuori elenco dichiarati, `Services/CalcoliRegistro.cs` e `Services/SezioniRicorrenti.cs`, motivo accettato dal capo) |
| **17-pulizia-spese** (lotto S3) | togliere le ripetizioni lasciate in FUORI SCOPE da 15 e 16, senza cambi visibili | `--bg` in `.unita/17-pulizia-spese` | 16 unita | FATTO — unita su main 2026-12-17 (07f6f63); verifica: mcp__synapse__test root=G:\Sviluppo\Eton → test: 0 failed, 609 passed, 0 skipped — 11.5s — root: G:/Sviluppo/Eton (aggiunta dal capo, da ratificare; tre scelte da ratificare; due voci restano in FUORI SCOPE: flag gemello in SpeseTabella, tratto dell'icona d'avviso) |
| **collegamento Satispay** | parere tech-advisor in `handoff/analisi-2026-12-17/satispay.md`: nessuna via automatica per un conto privato; import del file esportato dall'app | coordinatore, tech-advisor | — | ASPETTA L'UTENTE — provare l'esportazione dall'app Satispay e dire che file esce |
| **§7 area spese** | live-testing su 15-16-17, app locale, login di collaudo | coordinatore, subagent | 17 unita | PARZIALE — 2026-12-18: tre difetti (dettaglio, velo e popover legati alla pagina animata invece che alla finestra; prima scheda del riepilogo a filo sotto 900px; popover a 4px invece di 8); la maggior parte non provata: il login del browser integrato è un account di collaudo con due spazi vuoti; ui-critic non lanciato |
| **18-correzioni-spese** | i tre difetti del §7 | side session | §7 | FATTO 99c12bf, resoconto 17f4e35, pushato dalla side e pubblicato (deploy 50359638314) — verifica: mcp__synapse__test root=G:\Sviluppo\Eton → test: 0 failed, 609 passed, 0 skipped — 11.6s — root: G:/Sviluppo/Eton (aperte per l'utente: UC1 bordo dei campi sotto 3:1; 2 da ratificare: popover sotto il suo chip sotto 600px, velo sopra la barra di navigazione) |
| **19-carte** (lotto C1) | carte, trasferimenti, saldo, il fondo diventa carta: modelli, migration additiva, servizi, test | `--bg` in `.unita/19-carte` | consenso 2026-12-18 | FATTO — unita su main 2026-12-18 (3a32d46); verifica: mcp__synapse__test root=G:\Sviluppo\Eton → test: 0 failed, 626 passed, 0 skipped — 10.9s — root: G:/Sviluppo/Eton (migration `20261218000000_carte.sql` NON applicata a nessun database; in produzione va lanciata PRIMA di pubblicare il client, che manda `card_id` a ogni spesa nuova; 9 scelte da ratificare nel resoconto) |
| **20-ritocchi-registro** (lotto C1) | striscia di 15px a 1280px, popover che copre la riga sotto a 390px | `--bg` in `.unita/20-ritocchi-registro` | 18 | FATTO — unita su main 2026-12-18 (9280af1); verifica: mcp__synapse__test root=G:\Sviluppo\Eton → test: 0 failed, 609 passed, 0 skipped — 11.5s — root: G:/Sviluppo/Eton (striscia di 15px lasciata, risposta del capo da ratificare; popover sotto 600px ora spinge giù i chip che seguono, da ratificare; §7 al rientro) |
| **21-schermo-carte** (lotto C2) | «Carte e budget» a schede col saldo di ogni carta, «Trasferisci», saldo della principale nel registro, scelta della carta nel modulo | `--bg` in `.unita/21-schermo-carte` | 19, 20 | FATTO — unita su main 2026-12-18 (df0a618); verifica: mcp__synapse__test root=G:\Sviluppo\Eton → test: 0 failed, 641 passed, 0 skipped — 16.2s — root: G:/Sviluppo/Eton (7 scelte da ratificare; Home senza carte, FUORI SCOPE; §7 in 10 punti nel resoconto, da fare con l'utente dopo la migration in produzione: l'app locale punta al Supabase di produzione) |
| **migration carte in locale** | applicata due volte al Supabase locale, poi `handoff/19-carte/verifica-carte.sql` | coordinatore | 19 | FATTO — script di produzione in `docs/sql/2026-12-18_carte_in_produzione-supabase.sql`; verifica: docker exec -i supabase_db_Eton psql -U postgres -d postgres -At -F ' | ' -f - < handoff/19-carte/verifica-carte.sql 2>&1 | grep -c ' | ok$' → 41 (nessuna riga KO; seconda applicazione exit=0) |
| **22-guardia-carte** | la guardia finale cadeva in produzione (funzione dell'assistente assente, 42883) | side session | 19 | FATTO — 7c43870, resoconto 6fe553c; verifica: mcp__synapse__test root=G:\Sviluppo\Eton → test: 0 failed, 641 passed, 0 skipped — 18.0s — root: G:/Sviluppo/Eton (script corretto lanciato dall'utente in produzione il 2026-12-18: `cards` e `card_transfers` esistono; script in `storico/docs/sql/`) |
| **23-sezioni-carte** (lotto D1) | salvadanai e investimenti come sezioni sotto una carta, «Disponibile» e «Messo da parte» | side session | DECISIONI 2026-12-19 | FATTO — 4c83df1, resoconto d2a6d88; verifica: mcp__synapse__test root=G:\Sviluppo\Eton → test: 0 failed, 649 passed, 0 skipped — 20.6s — root: G:/Sviluppo/Eton (script `docs/sql/2026-12-19_sezioni-carte_in_produzione-supabase.sql` da lanciare dall'utente; §7 in 7 punti nel resoconto, dopo lo script; 5 scelte da ratificare; FUORI SCOPE A-BE1 deciso dal capo: resta com'è, da ratificare) |
| **24-passaggi-ricorrenti** (lotto D1) | trasferimenti ricorrenti automatici fra carte e sezioni, compreso il rabbocco fino a una cifra | side session | 23 | FATTO — 836dc89, resoconto bf4303a; verifica: mcp__synapse__test root=G:\Sviluppo\Eton → test: 0 failed, 672 passed, 0 skipped — 13.4s — root: G:/Sviluppo/Eton (script `docs/sql/2026-12-19_passaggi-ricorrenti_in_produzione-supabase.sql` da lanciare dopo sezioni-carte; §7 in 6 punti nel resoconto, dopo lo script; 7 scelte da ratificare; Program.cs e LimitiCampi.cs fuori elenco, motivo accettato; i passaggi verso Satispay e Hype funzionano solo dopo la 27) |
| **25-carta-sulle-ricorrenti** (lotto D1) | la carta sulla spesa ricorrente, copiata nelle occorrenze | side session | 24 | FATTO — 3bd30b7, resoconto 3b84ea7; verifica: mcp__synapse__test root=G:\Sviluppo\Eton → test: 0 failed, 683 passed, 0 skipped — 16.3s — root: G:/Sviluppo/Eton (script `docs/sql/2026-12-19_carta-ricorrenti_in_produzione-supabase.sql` dopo passaggi-ricorrenti e PRIMA di pubblicare l'app; §7 in 6 punti nel resoconto; 5 scelte da ratificare, fra cui quella del capo: niente sezioni come carta di una ricorrente) |
| **26-allinea-saldo** (lotto D1) | «allinea saldo» di una carta o sezione per gli scarti (arrotondamenti, prelievi), soldi che escono verso fuori | side session | 25 | FATTO — 68d8fe3, resoconto 5a2ee2b; test 691 su 691; prove locali lanciate dal coordinatore dopo il riavvio; verifica: docker exec -i supabase_db_Eton psql -U postgres -d postgres -v ON_ERROR_STOP=1 -f - < G:/Sviluppo/Eton/supabase/migrations/20261219300000_allinea_saldo.sql > /dev/null; echo "seconda EXIT=$?" → seconda EXIT=0 (anche la prima EXIT=0; `verifica-allinea-saldo.sql`: 20 righe «ok» su 20; §7 in 7 punti; 6 scelte da ratificare) |
| **27-conversione-storico** (lotto D1) | Satispay e Hype da fondi a carte vere, storico convertito: lettura di prova coi totali prima e dopo, poi script dell'utente | side session | 26 | FATTO — 4220372, resoconto 847570c; verifica: mcp__synapse__test root=G:\Sviluppo\Eton → test: 0 failed, 696 passed, 0 skipped — 14.6s — root: G:/Sviluppo/Eton (prove locali nel resoconto: prova che lascia il database com'era, vero con 29 controlli ok, indietro che rimette lo stato di partenza; script personale delle azioni in `handoff/analisi-2026-12-18/`, escluso da git; 9 scelte da ratificare; §7 dopo il lancio) |
| **27b-ricarica-dopo-saldo** (lotto D1) | la prova della conversione in produzione si è fermata su una ricarica Hype datata oggi, dopo il saldo iniziale della Mediolanum: toglierla e lasciare il posto al passaggio automatico | side session | 27 | FATTO — ffe915f, resoconto d8db3e9 (sul locale: prova A=B, vero, verifica 30 ok e 0 KO, indietro A=C); verifica: diff <(sed -n '/^begin;/,/fine del corpo comune/p' G:/Sviluppo/Eton/docs/sql/2026-12-19_conversione-prova_in_produzione-supabase.sql) → CORPO-IDENTICO (prova e vero hanno lo stesso corpo; scelta del capo da ratificare: le ricariche dal saldo iniziale della Mediolanum in poi si tolgono, in riserva, e le rifà il passaggio automatico) |
| **28-spiccioli** | arrotondamento di una spesa all'euro verso una sezione della carta, su conferma (Satispay → Investimenti) | side session | 27b, lotto D1 in produzione | FATTO — 0f70e90, resoconto 0915ada; verifica: mcp__synapse__test root=G:\Sviluppo\Eton → test: 0 failed, 712 passed, 0 skipped — 14.4s — root: G:/Sviluppo/Eton (sul locale migration due volte EXIT=0 e verifica 28 ok dal resoconto; script `docs/sql/2026-12-19_spiccioli_in_produzione-supabase.sql` PRIMA di pubblicare; Pages/Budget.razor fuori elenco, una riga, motivo accettato; 6 scelte da ratificare; §7 in 9 punti dopo la pubblicazione; fuori scope: il «Sì» ritentato dopo una risposta persa può duplicare il trasferimento, come ogni trasferimento) |
| **29-investimenti-e-allineamento** | un titolo per sezione con versato e valore di mercato, allineamento guidato di tutte le carte, promemoria dopo 30 giorni | side session | 28 (stessi file) | FATTO — 99c7f24, resoconto 6d52f52; verifica: mcp__synapse__test root=G:\Sviluppo\Eton → test: 0 failed, 725 passed, 0 skipped — 11.8s — root: G:/Sviluppo/Eton (sul locale migration due volte e verifica 19 ok dal resoconto; script `docs/sql/2026-12-19_investimenti-valore_in_produzione-supabase.sql` PRIMA di pubblicare; un foglio di stile e Guadagno.razor fuori elenco, motivo accettato; 7 scelte da ratificare; §7 in 6 punti dopo la pubblicazione); dopo la pubblicazione il coordinatore divide Investimenti nei quattro titoli dall'app (cifre in `handoff/analisi-2026-12-18/`, fuori da git) e gli spiccioli puntano a Bilanciato; passaggi: via Mediolanum → Satispay 60 il 15 e Satispay → Investimenti 30+30 il 16, al loro posto Mediolanum → Bilanciato 30 e Mediolanum → Azionario globale 30 il 15 (utente in chat 2026-12-19: «le automazioni sono 30 euro ogni 15 del mese sia su azionario globale che su bilanciato e prendono i soldi da mediolanum») |
| **30-segna-dalla-carta** (notte 21/12) | segnare una spesa toccando una carta, un fondo o una sezione | `--bg` in `.unita/30-segna-dalla-carta` | — | FATTO — 4c17ae7, unita su main 2026-12-21; verifica: mcp__synapse__test root=G:\Sviluppo\Eton → test: 0 failed, 739 passed, 0 skipped — 14.5s — root: G:/Sviluppo/Eton (nessuna migration; Ricorrenti.razor e SpeseTabella.razor fuori elenco, motivo accettato; 4 scelte da ratificare; §7 in 7 punti nel resoconto) |
| **31-carte-archiviate** (notte 21/12) | archiviate fuori dalla Home, «Elimina» che non cambia altri saldi | `--bg` in `.unita/31-carte-archiviate` | 30 (Budget.razor) | FATTO — e7d74be, unita su main 2026-12-21; verifica: X "$P/handoff/31-carte-archiviate/verifica-elimina-carte.sql" v31 → v31 exit=0 ok=26 KO=0 errori=0 (2026-12-22, Supabase locale, script di produzione lanciato due volte); da lanciare in produzione per primo: `docs/sql/2026-12-21_elimina-carte_in_produzione-supabase.sql`; Spese.razor e SchedaCarta.razor fuori elenco, motivo accettato; 7 scelte da ratificare; §7 in 6 punti nel resoconto |
| **32-budget-con-carta** (notte 21/12) | budget con la sua carta, preselezionata nel pannello | `--bg` in `.unita/32-budget-con-carta` | 31 | FATTO — 75db260, unita su main 2026-12-21; verifica: X "$P/handoff/32-budget-con-carta/verifica-budget-con-carta.sql" v32 → v32 exit=0 ok=17 KO=0 errori=0 (2026-12-22, Supabase locale, script di produzione lanciato due volte); in produzione `docs/sql/2026-12-21_budget-con-carta_in_produzione-supabase.sql`, dopo elimina-carte e prima di pubblicare l'app; 4 scelte da ratificare; §7 in 7 punti nel resoconto; FUORI SCOPE BE1 (campo carta doppio in budget e ricorrenti) lasciato com'è |
| **33-segna-veloce** (notte 21/12) | carta principale già scelta, descrizione facoltativa, categorie più usate in testa | `--bg` in `.unita/33-segna-veloce` | 32 | FATTO — 9dbbf37, unita su main 2026-12-21; verifica: mcp__synapse__test root=G:\Sviluppo\Eton → test: 0 failed, 772 passed, 0 skipped — 20.4s — root: G:/Sviluppo/Eton (nessuna migration; ExpenseRepository.cs, DettaglioSpesa.razor e RicorrenteEdit.razor fuori elenco, motivo accettato; 9 scelte da ratificare; §7 in 9 punti nel resoconto) |
| **34-primi-passi** (notte 21/12) | procedura guidata per chi inizia, senza ricostruire il passato | `--bg` in `.unita/34-primi-passi` | 33 | FATTO — 4d1dc31, unita su main 2026-12-21; verifica: mcp__synapse__test root=G:\Sviluppo\Eton → test: 0 failed, 801 passed, 0 skipped — 13.5s — root: G:/Sviluppo/Eton (nessuna migration, perimetro rispettato; niente provato nel browser: §7 in 11 punti nel resoconto; 11 scelte da ratificare) |
| **35-api-agente** (notte 21/12) | chiavi e funzioni SQL per registrare e configurare via HTTP | `--bg` in `.unita/35-api-agente` | 32; insieme alla 33 | FATTO — 45f54aa, unita su main 2026-12-21; verifica: X "$P/handoff/35-api-agente/verifica-api-agente.sql" v35 → v35 exit=0 ok=142 KO=0 errori=0 (2026-12-22, Supabase locale, con le aggiunte della 38; chiamate HTTP vere: 25 controlli su 25); in produzione `docs/sql/2026-12-21_api-agente_in_produzione-supabase.sql`, da lanciare per ultimo; 6 scelte da ratificare |
| **36-schermo-agenti** (notte 21/12) | «Agenti» nel Profilo: chiave, istruzioni da copiare, revoca | `--bg` in `.unita/36-schermo-agenti` | 35; insieme alla 34 | FATTO — 9241436, unita su main 2026-12-21; verifica: mcp__synapse__test root=G:\Sviluppo\Eton → test: 0 failed, 822 passed, 0 skipped — 14.2s — root: G:/Sviluppo/Eton (nessuna migration, perimetro rispettato; la sezione resta nascosta finché lo script della 35 non è in produzione; §7 in 9 punti nel resoconto, compresa una chiamata HTTP vera; 8 scelte da ratificare) |
| **37-difetti-segna** (notte 21/12) | descrizione vuota nella vista tabella; cambio di spazio durante un salvataggio | `--bg` in `.unita/37-difetti-segna` | 34; insieme alla 36 | FATTO — a18b9ce, unita su main 2026-12-21; verifica: mcp__synapse__test root=G:\Sviluppo\Eton → test: 0 failed, 824 passed, 0 skipped — 24.0s — root: G:/Sviluppo/Eton (nessuna migration, perimetro rispettato; il cambio di spazio non ha un test automatico, solo lettura e revisori; §7 in 5 punti nel resoconto; 1 scelta da ratificare) |
| **38-agente-completo** (notte 21/12) | l'agente crea salvadanai e passaggi automatici e rispetta la carta del budget; stessa migration e stesso script della 35 | `--bg` in `.unita/38-agente-completo` | 37 | FATTO — d7c0439, unita su main 2026-12-22; verifica: X "$P/handoff/35-api-agente/verifica-api-agente.sql" v35 → v35 exit=0 ok=142 KO=0 errori=0 (Supabase locale; via HTTP creati carta, salvadanaio, ricorrente, budget e passaggio automatico); perimetro rispettato; 7 scelte da ratificare; FUORI SCOPE: controlli ripetuti nelle `agent_create_*`, regola «quale carta» doppia in C# e SQL senza un test che le confronti |
| **39-riattiva-carta** (notte 22/12) | riattivare una carta non fa partire insieme i trasferimenti saltati; prima di archiviarla si dice che cosa si ferma | `--bg` in `.unita/39-riattiva-carta` | 38 | FATTO — 8195384, unita su main 2026-12-22; verifica: mcp__synapse__test root=G:\Sviluppo\Eton → test: 0 failed, 847 passed, 0 skipped — 15.5s — root: G:/Sviluppo/Eton (nessuna migration; una nota di memoria ritirata fuori perimetro; §7 in 6 punti nel resoconto; 3 scelte da ratificare) |
| **40-difetti-prova** (notte 22/12) | i dieci difetti e i testi emersi provando l'app nel browser (`handoff/prove-app-2026-12-22.md`) | `--bg` in `.unita/40-difetti-prova` | 39 | FATTO — c921a55, unita su main 2026-12-22; verifica: mcp__synapse__test root=G:\Sviluppo\Eton → test: 0 failed, 853 passed, 0 skipped — 14.6s — root: G:/Sviluppo/Eton (nessuna migration; tre file fuori perimetro accettati: `ConfermaAzione`, `NuovaChiaveAgente`, `SegnaSpesa.cs`; prova nel browser da fare; 2 scelte da ratificare) |
| **41-pannello-carta** (notte 22/12) | tastiera, frasi e spazio nel pannello della carta (R1-R3 di `handoff/prove-app-2026-12-22.md`) | `--bg` in `.unita/41-pannello-carta` | 40 | FATTO — b5d5d34, unita su main 2026-12-22; verifica: mcp__synapse__test root=G:\Sviluppo\Eton → test: 0 failed, 853 passed, 0 skipped — 14.5s — root: G:/Sviluppo/Eton (nessuna migration; il fuoco lo tiene `wwwroot/js/pannelli.js` per tutti i pannelli, `index.html` fuori perimetro accettato; prova nel browser da fare; 1 scelta da ratificare) |
| **42-ultimi-ritocchi** (notte 22/12) | i difetti rimasti dopo la riprova nel browser (S1-S9 di `handoff/prove-app-2026-12-22.md`) | `--bg` in `.unita/42-ultimi-ritocchi` | 41 | FATTO — c2e7722, unita su main 2026-12-22; verifica: mcp__synapse__test root=G:\Sviluppo\Eton → test: 0 failed, 854 passed, 0 skipped — 19.5s — root: G:/Sviluppo/Eton (nessuna migration; quattro file fuori perimetro accettati, poche righe l'uno; prova nel browser da fare; 2 scelte da ratificare) |
| **43-pannelli-scorrono** (notte 22/12) | sul telefono i pannelli lunghi scorrono e ogni campo si raggiunge (D1-D3 di `handoff/prove-app-2026-12-22.md`) | `--bg` in `.unita/43-pannelli-scorrono` | 42 | FATTO — 579b14c, unita su main 2026-12-22; verifica: mcp__synapse__test root=G:\Sviluppo\Eton → test: 0 failed, 855 passed, 0 skipped — 15.2s — root: G:/Sviluppo/Eton (nessuna migration; prova nel browser da fare, 10 punti nel resoconto; 1 scelta da ratificare) |
| **44-note-collezioni-spazi** (notte 22/12) | nessun dato perso in silenzio in note, collezioni e spazi (N1-N9 di `handoff/prove-app-2026-12-22.md`) | `--bg` in `.unita/44-note-collezioni-spazi` | insieme alla 43 | FATTO — 2907a10, unita su main 2026-12-22; verifica: mcp__synapse__test root=G:\Sviluppo\Eton → test: 0 failed, 928 passed, 0 skipped — 18.6s — root: G:/Sviluppo/Eton (nessuna migration; prova nel browser da fare, 11 punti nel resoconto; 2 scelte da ratificare; «1.500» in un campo Numero letto 1,5 resta fuori scope) |
| **45-spese-messaggi** (notte 22/12) | ogni spesa segnata si ritrova e le frasi dicono ciò che succede (E1-E10 di `handoff/prove-app-2026-12-22.md`) | `--bg` in `.unita/45-spese-messaggi` | 43, insieme alla 44 | FATTO — 69953b0, unita su main 2026-12-22; verifica: mcp__synapse__test root=G:\Sviluppo\Eton → test: 0 failed, 958 passed, 0 skipped — 19.1s — root: G:/Sviluppo/Eton (nessuna migration; E10 non fatto: il trasferimento degli spiccioli non registra da quale spesa nasce, serve una migration e una scelta dell'utente; due file fuori perimetro accettati; prova nel browser in corso; 4 scelte da ratificare) |
| **46-carte-ultimi-errori** (notte 22/12) | carte e investimenti: niente che sparisce, pannelli interi (F1-F4, F6-F8, G1, G5, G6 di `handoff/prove-app-2026-12-22.md`) | `--bg` in `.unita/46-carte-ultimi-errori` | 43, insieme a 44 e 45 | FATTO — 3b61bc1, unita su main 2026-12-22; verifica: mcp__synapse__test root=G:\Sviluppo\Eton → test: 0 failed, 973 passed, 0 skipped — 13.4s — root: G:/Sviluppo/Eton (nessuna migration, perimetro rispettato; due conflitti d'unione risolti come scritto nel resoconto; prova nel browser da fare; 3 scelte da ratificare) |
| **47-date-e-messaggi** (notte 22/12) | note e collezioni: date che non si perdono, messaggi in vista (H1-H8 del mandato) | `--bg` in `.unita/47-date-e-messaggi` | 44, insieme alla 46 | FATTO — b0c64e8, unita su main 2026-12-22; verifica: mcp__synapse__test root=G:\Sviluppo\Eton → test: 0 failed, 1010 passed, 0 skipped — 17.2s — root: G:/Sviluppo/Eton (nessuna migration, perimetro rispettato; prova nel browser da fare, elenco nel resoconto; 4 scelte da ratificare) |
| **48-pannello-spesa** (notte 22/12) | pannello della spesa: niente che cambia di nascosto, fuoco che non si perde (L1-L4, F5, G2, G3 di `handoff/prove-app-2026-12-22.md`) | `--bg` in `.unita/48-pannello-spesa` | 45, insieme a 46 e 47 | FATTO — c2e50e9, unita su main 2026-12-22; verifica: mcp__synapse__test root=G:\Sviluppo\Eton → test: 0 failed, 984 passed, 0 skipped — 15.2s — root: G:/Sviluppo/Eton (nessuna migration, perimetro rispettato; prova nel browser da fare, 11 punti nel resoconto; 2 scelte da ratificare) |
| **49-conferme-salvataggio** (notte 22/12) | note e collezioni: la conferma si vede, il primo clic su «Salva» conta (M3-M6 di `handoff/prove-app-2026-12-22.md`) | `--bg` in `.unita/49-conferme-salvataggio` | 47 | FATTO — e915b1e, unita su main 2026-12-22; verifica: mcp__synapse__test root=G:\Sviluppo\Eton → test: 0 failed, 1022 passed, 0 skipped — 13.4s — root: G:/Sviluppo/Eton (nessuna migration, perimetro rispettato; prova nel browser da fare, 7 punti nel resoconto; 2 scelte da ratificare) |
| **50-passaggio-nuovo** (notte 22/12) | toccare un passaggio automatico appena aggiunto non blocca più l'app; ultimi difetti lievi delle spese (M1, M2, M7-M9 di `handoff/prove-app-2026-12-22.md`) | `--bg` in `.unita/50-passaggio-nuovo` | 46 e 48, insieme alla 49 | FATTO — 5b1e41b, unita su main 2026-12-22; verifica: mcp__synapse__test root=G:\Sviluppo\Eton → test: 0 failed, 1014 passed, 0 skipped — 13.6s — root: G:/Sviluppo/Eton (nessuna migration; un file fuori perimetro accettato, `PannelloPrimiPassi`, una riga; prova nel browser da fare, 9 punti nel resoconto; 1 scelta da ratificare) |
| **51-nomi-e-recensioni** (notte 22/12) | due carte attive non hanno lo stesso nome; una recensione si modifica al primo colpo (M11, M12 di `handoff/prove-app-2026-12-22.md`) | `--bg` in `.unita/51-nomi-e-recensioni` | 49 e 50 | FATTO — c11983f, unita su main 2026-12-22; verifica: mcp__synapse__test root=G:\Sviluppo\Eton → test: 0 failed, 1034 passed, 0 skipped — 14.1s — root: G:/Sviluppo/Eton (nessuna migration, perimetro rispettato; prova nel browser da fare, 6 punti nel resoconto; 1 scelta da ratificare) |
| **52-ultimi-dettagli** (notte 22/12) | ordine dei movimenti dello stesso giorno, conferma dell'elemento, fuoco (M13-M18 di `handoff/prove-app-2026-12-22.md`) | `--bg` in `.unita/52-ultimi-dettagli` | 51 | FATTO — cb9619a, unita su main 2026-12-22; verifica: mcp__synapse__test root=G:\Sviluppo\Eton → test: 0 failed, 1048 passed, 0 skipped — 16.3s — root: G:/Sviluppo/Eton (nessuna migration, perimetro rispettato; prova nel browser da fare, 7 punti nel resoconto; 1 scelta da ratificare) |
| **53-parole-giuste** (notte 22/12) | pulsanti e avvisi chiamano salvadanai, investimenti e recensioni col loro nome (M19, M20 di `handoff/prove-app-2026-12-22.md`) | `--bg` in `.unita/53-parole-giuste` | 52 | FATTO — 0b5d0aa, unita su main 2026-12-22; verifica: mcp__synapse__test root=G:\Sviluppo\Eton → test: 0 failed, 1050 passed, 0 skipped — 13.1s — root: G:/Sviluppo/Eton (nessuna migration; un file fuori perimetro accettato, `CalcoliPassaggi.cs`; provata nel browser, minuzie alla 54; 3 scelte da ratificare) |
| **54-ultime-parole** (notte 22/12) | ultime parole sbagliate del giro finale (M21-M24 di `handoff/prove-app-2026-12-22.md`) | `--bg` in `.unita/54-ultime-parole` | 53 | FATTO — 0e43274, unita su main 2026-12-22; verifica: mcp__synapse__test root=G:\Sviluppo\Eton → test: 0 failed, 1055 passed, 0 skipped — 13.1s — root: G:/Sviluppo/Eton (nessuna migration; un file fuori perimetro accettato, `PannelloPrimiPassi`; provata nel browser, minuzie alla 55; 1 scelta da ratificare) |
| **55-archivia-con-soldi** (22/12) | archiviare avvisa dei soldi che escono dal totale; ultime parole (M25-M27 di `handoff/prove-app-2026-12-22.md`) | `--bg` in `.unita/55-archivia-con-soldi` | 54 | FATTO — a267dd6, unita su main 2026-12-22; verifica: mcp__synapse__test root=G:\Sviluppo\Eton → test: 0 failed, 1058 passed, 0 skipped — 17.4s — root: G:/Sviluppo/Eton (nessuna migration, perimetro rispettato; provata nel browser, nessun difetto; 1 scelta da ratificare) |
| **56-tetto-entrate** (22/12) | l'agente registra entrate fino a 10.000 €, le spese restano a 500 € | side session, cartella principale | 55 e script in produzione | FATTO — fd63ae0, su main 2026-12-22; verifica: mcp__synapse__test root=G:\Sviluppo\Eton → test: 0 failed, 1063 passed, 0 skipped — 15.1s — root: G:/Sviluppo/Eton (verifica SQL sul Supabase locale nel resoconto, 142 ok e 0 KO due volte; script `docs/sql/2026-12-22_tetto-entrate-agente_in_produzione-supabase.sql` consegnato all'utente; frase nuova non vista nel browser; 1 scelta da ratificare) |
| **57-soldi-giusti** (22/12) | ricorrenti con la carta, saldi allineati senza contare due volte i salvadanai, carta nella conferma e ricordata | side session, cartella principale | sì dell'utente 2026-12-22 | FATTO — 25f2c33 e ritocco ai pannelli «Allinea» d2bc1d5, pubblicata 2026-12-22 (e7a207f); verifica: mcp__synapse__test root=G:\Sviluppo\Eton → test: 0 failed, 1133 passed, 0 skipped — 17.7s — root: G:/Sviluppo/Eton (provata nel browser: 22 passi su 22, poi i pannelli ritoccati 6 su 6; mai provata la tastiera vera di un telefono; a un test manca la prova di fallimento; 7 scelte da ratificare) |
| **58-caselle-e-riquadri** (22/12) | caselle delle note spuntabili, riquadri di Spese interi a 390 px, due difetti lievi, due frasi rimaste dalla 57 (informativa, ricorrente in modifica) | side session, cartella principale | 57 | FATTO — 1e4b638, elenchi de69161, sicurezza dei blocchi di codice nelle note b2dacba, pubblicata 2026-12-22 (e7a207f); verifica: mcp__synapse__test root=G:\Sviluppo\Eton → test: 0 failed, 1133 passed, 0 skipped — 17.7s — root: G:/Sviluppo/Eton (provata nel browser: 17 passi su 17, elenchi riguardati dal capo a 390 px; non provati dialogo nativo d'uscita e tocco vero; 6 scelte da ratificare) |
| **prototipo dei giri 2 e 3** (22/12) | giro 2: struttura approvata dall'utente; giro 3 da `proposta-giro-3.md`: tre aspetti, intervista, «Ti aiuto io», tastiera del telefono | coordinatore, solo documenti | sì dell'utente 2026-12-22 | FATTO — approvato con tutti e tre gli aspetti (`docs/direzione-visiva.md`); verifica: `git -C G:/Sviluppo/Eton log -1 --oneline` → `59c948f Scelta dell'aspetto nel Profilo del prototipo, guida definitiva e mandato della 59` («Aspetto» riguardato dal coordinatore a 390, 360 e 1280 px; tastiera vera e lettore di schermo mai provati) |
| **59-tre-aspetti** | Luce, Sera e Colori da «Aspetto» nel Profilo, applicati prima del primo disegno; variabili, componenti comuni, sfondo, stato «tastiera aperta» | side session, cartella principale | 58 | FATTO — 2aca850, resoconto e40cd32; verifica: mcp__synapse__test → test: 0 failed, 1188 passed, 0 skipped (su main con la 62 unita; mai vista in un browser: prova insieme a 60 e 61, poi si pubblica) |
| **60-spese-guida-nuova** | area spese (movimenti, carte, ogni mese, limiti, pannelli) alla guida nuova, tastiera compresa | side session, worktree suo, insieme alla 61 | 59 | FATTO — b9887e3, unita in main (b34c58f); verifica: mcp__synapse__test → test: 0 failed, 1194 passed, 0 skipped (su main unito; correzioni dopo le prove unite in ebc60ad, pubblicate con a7e3293) |
| **61-altre-pagine** | note, collezioni, spazi, profilo, benvenuto e resto alla guida nuova | side session, worktree suo, insieme alla 60 | 59 | FATTO — 8a53210, unita in main (6be84c5); verifica: mcp__synapse__test → test: 0 failed, 1193 passed, 0 skipped (su main unito; mai vista in un browser, 16 passi nel resoconto). Dopo la 60, il capo prova nei tre aspetti e pubblica 59-62 insieme |
| **62-dati-entrate-obiettivi** | soli dati e calcoli: un'entrata con carta ne alza il saldo, cifra «Puoi ancora spendere», quanto serve ed entro quando | side session, worktree suo, insieme alla 59 | 58 | FATTO — a5b5da5, ramo `SYS/62-dati-entrate-obiettivi-7662eb` (punta f70d56b), da unire quando la 59 ha committato; verifica: mcp__synapse__test root=G:\Sviluppo\Eton\.claude\worktrees\62-dati-entrate-obiettivi-7662eb → test: 0 failed, 1182 passed, 0 skipped — 16.4s — root: G:/Sviluppo/Eton/.claude/worktrees/62-dati-entrate-obiettivi-7662eb (script uguali alle migration, consegnati all'utente il 2026-12-22, da lanciare prima di pubblicare; mai provati l'app nel browser coi vincoli tolti e la scrittura di un obiettivo sul database; 6 scelte da ratificare nel resoconto) |
| **63-puoi-ancora-spendere** | Home con la cifra, i limiti, cosa deve uscire; spesa in due gesti; «Arriva su X · Cambia» per le entrate | side session, worktree suo, insieme alla 64 | 60, 61, 62 | FATTO — unita in main (2552e6c, ritocchi d48568a), provata nel browser, pubblicata (f68902a); verifica: mcp__synapse__test → test: 0 failed, 1227 passed, 0 skipped |
| **64-obiettivi-da-parte** | schermate di quanto serve ed entro quando per ciò che si mette da parte | side session, worktree suo, insieme alla 63 | 60, 61, 62 | FATTO — unita in main (9d733d8, ritocchi d1a48d9 ed e3f5466), provata nel browser, pubblicata (f68902a); verifica: mcp__synapse__test → test: 0 failed, 1222 passed, 0 skipped |
| **65-intervista** | benvenuto, tre domande salvate una per una, «Ecco da dove parti», cornice delle procedure | side session, worktree suo | 63, 64 | FATTO — unita in main (d75d686, correzioni 749928e), provata nel browser, pubblicata (e949505); verifica: grep -n "Prova A, 390" G:/Sviluppo/Eton/handoff/prova-65/esito.md → 10:- Prova A, 390 px, Colori: 65.12, 65.33-65.36 e percorso intero 65.1-65.11, 16 su 16. (difetti lievi alla 66) |
| **67-saldo-di-oggi** (23/12) | in «Carte» e «Spese» il saldo di una carta è quello di oggi, i movimenti futuri in una riga sotto | side session, worktree suo, insieme alle correzioni della 65 | 65 | FATTO — 2fdff9c, unita in main (7ffdb48), provata nel browser, pubblicata (e949505); verifica: mcp__synapse__test root=G:\Sviluppo\Eton → test: 0 failed, 1319 passed, 0 skipped (prova: `handoff/prova-67/esito.md`; difetti lievi alla 66) |
| **66-ti-aiuto-io** | tre procedure guidate e il loro ingresso | side session, worktree suo (local_af46e050) | 65, 67 | PARZIALE — codice unito in main (41ca123), 1464 test verdi; mancano la prova nel browser (coordinatore) e la pubblicazione |
| **analisi semplicità** (notte 21/12) | analisi dell'area spese, carte nel profilo: proposta, non implementazione | coordinatore, tech-advisor | — | PARZIALE — `handoff/analisi-2026-12-21/semplicita.md`: parere sul codice, non provato con persone; quattro scelte aspettano l'utente |
| **backup** | backup pianificato con ripristino provato | utente | `doc-checker` sul servizio | ASPETTA L'UTENTE — se serve un servizio o uno strumento esterno è una sua scelta (consenso voce 01 punto 7) |
| **trasloco** | repository privato e Cloudflare Pages | utente | goal grafico | PIANIFICATA — al rilascio (voce B), account esterni dell'utente |

## RAZIONALE

Prima si misura e si decide, poi si scrive codice: il carattere grafico tocca ogni schermata, e implementare cruscotto
e drawer prima della guida vorrebbe dire rifarli. Le scelte strategiche della lista (AI, drive, chiusura del codice,
archiviazione) passano dal consenso perché il piano di prodotto del 2026-11-12 ne aveva già collocate alcune (Keep e
collegamento bancario al §7, Drive dopo la fase 4, chiusura del codice alla soglia del rilascio pubblico): il panel
dice se la lista di oggi cambia quell'ordine.

## PROSSIMA AZIONE

Dalla 30 alla 55 unite, provate nel browser (`handoff/controllo-totale-2026-12-22.md`) e spinte su `origin/main`. I tre
script del 21/12 (elimina-carte, budget-con-carta, api-agente) sono in produzione: lanciati dall'utente, colonne nuove
controllate dal solo schema, file in `storico/docs/sql/`. Le righe 31, 32, 35 e 36 che li danno «da lanciare» sono superate da
questa. Anche lo script della 56 (tetto delle entrate dell'agente) è stato lanciato: 2026-12-22 utente (chat): «Lanciato»; è in
`storico/docs/sql/` e la 56 è pubblicata (1338a4e, deploy riuscito). Lo script api-agente del 21/12 non va più rilanciato.
Nessuna unità aperta.
**2026-12-22, giro 1 di utilizzo: prove concluse, proposta da mostrare all'utente** (il testo qui sotto, fino a «Tre domande»,
è il punto di partenza ed è superato da queste righe). Rosa e Dario (agenti che recitano) hanno usato l'app vera, due corse
ciascuno: esito in `handoff/direzione-visiva/prova-utenti/giro-1-2026-12-22.md`, dati finti riusabili in
`handoff/direzione-visiva/dati-di-prova/`. Ambiente spento: app, Supabase locale, Docker, `.unita/prova-locale` tolta.
Proposta, già rivista col parere di `tech-advisor`: `handoff/direzione-visiva/proposta-giro-2.md`. Approvata: 2026-12-22 utente (chat):
«Procedi con entrambi». 57 chiusa e recepita (25f2c33); la 58 è proposta all'utente come scheda (nessun push delle due); intanto il prototipo del giro 2 in
`handoff/direzione-visiva/candidata-2026-12-22.html`. Dopo la 58: prova nel browser di tutte e due, che richiede Docker (blocco
risolto il 2026-12-22 con l'attività pianificata «Avvia Docker (Eton)», come si usa in `CODA.md`), poi push. Il prototipo si mostra all'utente prima di portarlo nel codice.
**Prototipo del giro 2 pronto e mostrato all'utente il 2026-12-22**: provato da Rosa e Dario, corretto, ricontrollato nel browser. Struttura
approvata, aspetto da rifare (vedi `DECISIONI`): giro 3 in `handoff/direzione-visiva/proposta-giro-3.md`, prototipo `candidata-giro-3.html`, da mostrargli.
Giro 3 provato da Rosa e Dario (`prova-utenti/esito-rosa-giro-3.md`, `esito-dario-giro-3.md`): Rosa terrebbe Luce, Dario Colori; 18 correzioni fatte.
Dal ricontrollo nel browser un difetto serio, corretto e riprovato: con la tastiera finta aperta il tocco su una categoria si perdeva.
Da ricordare nell'app: niente posizioni legate al fuoco di un campo; mai provati una tastiera vera di telefono e un lettore di schermo.
Scelta fatta (tutti e tre), guida in `docs/`, partizione 59-66 scritta dalla ricognizione di uno `scout`. «Aspetto» riguardato nel browser, prototipo e mandato
della 59 (`handoff/59-tre-aspetti/mandato.md`) salvati (59c948f). Adesso: (1) la 58 parte quando l'utente la avvia; (2) prova di 57 e 58 nel browser e push; (3) lancio della 59.
Per i mandati, dallo `scout` (letto nel codice): il nero è scritto anche in `index.html`, manifest e veli di `app.css`; lo sfondo legge i colori una volta sola
e ha una vignetta nera; `grafo-spazio.js` (solo Benvenuto) usa luce additiva; un'entrata oggi non alza saldi; `visualViewport` non è usato.
Per la 60: nel prototipo a 1280 fra i limiti e il riepilogo di Spese ci sono 16px; vale la guida, 24.
Da ratificare, scelte del coordinatore: il punto a cui si è arrivati nell'intervista resta sul dispositivo (le risposte sono già salvate come dati veri).
**2026-12-22 16:51: 57 e 58 pubblicate** (e7a207f, deploy riuscito, sito aperto), coi ritocchi usciti dalle prove: elenchi delle note, pannelli
«Allinea», e un problema di sicurezza che c'era da prima (dalla riga d'apertura di un blocco di codice l'autore di una nota sceglieva le classi).
Ambiente di prova spento, `.unita/prova-locale` tolta. Il testo sopra che le dà «da provare e spingere» è superato.
**Adesso (2026-12-22 17:12), fila approvata dall'utente** («puoi avviare tutte le sessioni mancanti, ho bisogno di finire in fretta»), a onde:
(1) 59 nella cartella principale e 62 (soli dati e calcoli) in un worktree, insieme, a file disgiunti; (2) alla chiusura della 59: 60 e 61
insieme, un worktree ciascuna, mandati pronti; il capo unisce 59, 62, 60, 61, prova nel browser nei tre aspetti; (3) l'utente lancia i due script
della 62 e solo dopo si pubblica (il codice della 62 conosce colonne nuove); (4) 63 e 64 insieme; (5) 65, poi 66. Nessun push finché 59, 60 e
61 non sono unite e provate: nemmeno dei soli documenti, perché porterebbe su anche il codice già su main.
Da ratificare: in «Allinea tutto» prima il saldo, poi la domanda; una casella si spunta toccando la casella, non il testo.
Da guardare su un telefono vero: «Allinea saldo» con la tastiera aperta, la «Differenza» potrebbe restare coperta.
I residui lievi di 57 e 58 sono nei mandati della 60 e della 61.
**Punto (3), prima metà fatta (2026-12-22 17:44)**: i due script della 62 lanciati dall'utente in produzione, prima del codice. L'agente non
ha una connessione di sola struttura alla produzione, quindi le colonne nuove non sono state ricontrollate: si vede dopo la pubblicazione.
**Punto (1) chiuso (2026-12-22 18:05)**: 59 su main (2aca850), 62 unita (7954387), i due script in `storico/docs/sql/`. Punto (2): 61 chiusa e unita in main; 60 in
corso nel suo worktree. Dalla 61 restano: il fuoco perso dopo «Passa a questo»; pulizie nel suo FUORI SCOPE; l'avviso di sicurezza NU1903 è
quello già in `APERTO` (2026-12-21). Alla chiusura della 60: unione, test, prova nel browser coi 13 passi del resoconto della 59, i 16 della 61 e quelli della 60, poi si pubblica.
Gli alias vecchi delle variabili li toglie la 63. Lasciati aperti dalla 59: quattro registrazioni di servizi ripetute in `Program.cs` (facoltativo).
**Fermi per oggi**: 2026-12-22 utente (chat): «per oggi fermiamoci qui». Alla ripresa: (a) leggere il resoconto della 60, chiusa dalla sua sessione (176d111, codice in 0d18c09) sul
ramo `SYS/nice-northcutt-29ae04`, non unita: 27 passi per il browser, cinque scelte da ratificare, parole vecchie di Home e Primi passi da portare
nei mandati 63 e 65, «In <spazio>» sul telefono fra i residui; (b) unirla: `Shared/Icona.razor` ha `case "indietro"` in tutti e due i rami, git non lo
segnala ma non compila, si tiene quella della 61; conflitti attesi nel commento di `Nome` e in `app.css` (fascia di fondo: tenere sia
`.rich-sezione` sia `.testa-registro`); (c) test, prova nel browser, pubblicazione di 59-62; (d) 63 e 64. Docker e app di prova sono spenti.
**Ripresa**: 2026-12-23 utente (chat): «riprendi il lavoro». Punti (a) e (b) fatti, 60 unita (b34c58f). Prima prova nel browser fatta: tre difetti
seri e una ventina lievi (`handoff/prova-59-62/`). Correzioni scritte dalla 60 riaperta sul suo ramo (b95a12f, 41bc263), NON ancora compilate né
provate né unite; sta chiudendo due residui (conferma di «Elimina» di una spesa, ritorno a Limiti). Poi, quando il PC è libero (accordo con l'altro
coordinatore): test sul suo worktree, unione, test su main, riprova nel browser coi passi 33 e seguenti del suo resoconto e i non provati dei
due esiti, un solo push per 59-62, archiviare la 60. Poi 63 e 64 insieme (mandati pronti).
**Prove di 59-62 concluse (2026-12-23)**: tutte le correzioni unite (ebc60ad), test su main verdi, nessun difetto grave a schermo
(`handoff/prova-59-62/esito-riprova.md`). **Pubblicate** (a7e3293): 2026-12-23 utente (chat): «Sì, pubblica»; deploy riuscito, grafica nuova vista online
sull'Informativa. Le pagine coi dati in produzione le guarda l'utente: è la prova che gli script della 62 sono a posto. Ambiente di prova spento,
`.unita/prova-locale` tenuta per 63 e 64. Il push di main in modalità automatica può essere negato: chiederlo in chat. ADESSO: 63 e 64 avviate
dall'utente il 2026-12-23, da main; poi unione, prova nel browser, pubblicazione; poi 65 (col mandato aggiornato coi difetti lievi) e 66.
Confermato in produzione: 2026-12-23 utente (chat), alla domanda «Home, Spese e Carte si aprono con i tuoi dati?»: «Sì, tutto bene». Gli script
della 62 sono quindi a posto. La risposta riguarda le pagine: le voci `da ratificare` restano aperte, e la prova dal telefono non è ancora riferita.
controllo contesto 2026-12-23 16:42: nulla
**ADESSO (2026-12-23 16:42)**: 66 unita in main (41ca123, 1464 test verdi), non spinta. Prova nel browser in corso in quattro giri paralleli
(`handoff/prova-66/brief.md`); poi correzioni nella side local_af46e050, `handoff/prova-66/esito.md`, il sì dell'utente e la pubblicazione. A prove finite: spegnere app
di prova e Supabase locale (non Docker Desktop, serve ad altri) e scrivere «ho finito» ai coordinatori di Synapse e della configurazione.
**ADESSO (2026-12-23 15:17)**: 65 e 67 unite in main (7ffdb48, 1319 test verdi) e provate nel browser (`handoff/prova-65/esito.md`,
`handoff/prova-67/esito.md`), nessun difetto serio. **Pubblicate** (e949505): 2026-12-23 utente (chat): «Sì, pubblica»; deploy riuscito, sito 200. App di prova e Supabase locale spenti.
Turni del PC: prima la suite del coordinatore di Synapse, poi «puoi» a quello della configurazione per Qwen (glielo scrive il coordinatore di Synapse). **66 avviata** (local_af46e050): solo lettura e scrittura finché non le mando «via libera ai build»,
che tocca gli stessi file dell'intervista e per questo parte dopo le correzioni. Chiarito all'utente: l'entrata su Hype segnata prima della
pubblicazione va collegata a mano alla carta («Arriva su»): fatto, 2026-12-23 utente (chat): «ok ho sistemato perfetto».
**Prova nel browser di 63 e 64 conclusa (2026-12-23)**: tutti i passi e le correzioni verdi, nessun difetto serio (`handoff/prova-63-64/esito.md`);
correzioni unite in e3f5466 (64) e d48568a (63), 1227 test. **Pubblicate** (f68902a): 2026-12-23 utente (chat): «Sì, pubblica»; deploy riuscito, sito aggiornato;
nessuno script sul database serve. Confermata dall’utente l’entrata di Hype (2026-12-23); 63 e 64 si archiviano
(la versione online la salva senza carta). **65 in corso**: 2026-12-23 utente (chat): «Sì, avviala»; poi unione, prova con l'app già accesa (il
«riprendi da dove eri» a mano: i suoi test non lo dimostrano), poi 66 (mandato pronto, coi nove ritocchi rimasti). App di prova e Supabase locale
accesi: da spegnere dopo la prova della 65, poi «puoi» all'altro coordinatore per Qwen. Prima della ripresa si diceva: unione, test, prova nel browser (15 passi in `handoff/64-obiettivi-da-parte/resoconto.md` più quelli della
63; prima scrivere all'altro coordinatore per il turno del PC), pubblicazione. A 63 chiusa: `EtichettaMese` di `Pages/Spese.razor` va in
`CalcoliSpese` (oggi copiata). Facoltativo: creare salvadanaio e obiettivo in una scrittura sola chiede uno script sul database.
**Da qui si riparte dopo lo svuotamento della chat**: 2026-12-22 utente (chat), alla domanda «Partiamo con i giri di utilizzo per
la grafica?»: «Sì, partiamo», poi «no aspetta, prima voglio fare un clear, poi continuiamo». Nessun giro è ancora cominciato.
Primo giro: (1) `protocollo.md` e `regole/direzione-visiva.md` da leggere per intero; (2) Docker è spento coi file rimasti: l'utente lancia
in PowerShell `Rename-Item "$env:LOCALAPPDATA\Docker\run" "run.vecchia-2026-12-22c"` e
`wsl -d docker-desktop -e rm -f '/mnt/host/c/Users/Andre!/AppData/Local/docker-secrets-engine/engine.sock'`, poi lo accende il
coordinatore; (3) app di prova sul Supabase locale con dati finti, da una copia in `.unita/prova-locale` (mai l'app normale, che
punta alla produzione); (4) uso dell'app come persone inesperte, a ogni giro si raccoglie che cosa complica e si propone come
semplificare, osando di più, partendo dalla candidata del 21/12; (5) si mostra all'utente prima di toccare il codice.
Tre domande fatte all'utente e senza risposta, non bloccanti: il budget con una carta conta solo le spese di quella carta? gli
spiccioli di una spesa eliminata tornano sulla carta? la gestione delle carte va in «Impostazioni delle spese» nel Profilo
(raccomandato: sì, da provare nei giri)? Resta da guardare nel browser la frase nuova del permesso «movimenti» in Profilo → Agenti.
controllo contesto 2026-12-22 10:27: nulla
2026-12-22 direzione grafica con l'obiettivo «semplificare l'utilizzo» (DECISIONI 2026-12-21): candidata scritta
(`handoff/direzione-visiva/candidata-2026-12-21.*`), provata con Rosa e Dario (`prova-utenti/esito-*-2026-12-21.md`), quattro
giri di correzioni; restano due ritocchi di stile fermi (APERTO), poi si mostra all'utente. Al suo sì diventa la guida e se ne fanno le unità. Docker solo quando lo dice lui.

controllo contesto 2026-12-21 22:41: nulla
2026-12-19 13:00 utente (chat), sugli investimenti: «io direi di tenere traccia dei soldi che investo io e io ogni tot
allineo i guadagni totali di tutto, magari con una procedura guidata, quindi negli investimenti bisogna differenziare le
varie cose. e metterei un alert ogni 30 giorni dall'ultimo salvataggio che mi ricorda di allineare tutte le cose che
devo allineare» → unità 29, dopo la 28. Unità 28 e 29 pubblicate il 2026-12-19 (script lanciati dall'utente); poi
il coordinatore dall'app: Investimenti divisa in quattro titoli con versato e valore, passaggi degli investimenti da
Mediolanum il 15, spiccioli di Satispay verso Bilanciato. Poi, su richiesta dell'utente, dentro Hype i salvadanai
Risparmi e Varie con i loro passaggi mensili, spiccioli di Hype verso Risparmi; saldi allineati dall'utente.
2026-12-19 utente (chat): «possiamo chiudere per oggi». Alla ripresa: §7 delle unità 21, 23-29 con l'utente (le unità
28 e 29 si provano dal vero: una spesa con Satispay o Hype); una scheda unica delle scelte da ratificare (le 4 di
DECISIONI, quelle delle unità 19-29 e del coordinatore); poi l'importazione dai file della banca. Docker spento: al
prossimo avvio chiedere all'utente in chat i comandi (rinomina di `run`, rimozione di `engine.sock`). Da ratificare (coordinatore): promemoria solo dentro l'app, niente notifiche
push; un titolo = una sezione investimento.
2026-12-19 02:20 utente (chat): «ok allora fermiamoci per oggi, continuiamo domani». Alla ripresa, in ordine:
1) dopo il riavvio del PC, provare a cancellare `%LOCALAPPDATA%\Docker\run\dockerInference` e
`%LOCALAPPDATA%\docker-secrets-engine\engine.sock` e accendere Docker (segnalazione
`2026-12-19-docker-si-chiude-per-il-socket-dockerinference`; la cartella `Docker\run.vecchia-2026-12-19` è la vecchia,
rinominata, non cancellata); 2) le tre prove locali dell'unità 26 (comandi in SCOSTAMENTI del suo resoconto), poi
26 FATTO; 3) mandato e apertura della 27; 4) a fine lotto gli script di produzione in ordine (sezioni-carte,
passaggi-ricorrenti, carta-ricorrenti, allinea-saldo, conversione), push e pubblicazione, §7 con l'utente, scheda unica
delle ratifiche. La side dell'unità 26 è ancora aperta, da archiviare.
2026-12-19 da ratificare (coordinatore, FUORI SCOPE dell'unità 24): i divieti «non verso una carta-fondo» e «da una
sezione solo verso la madre» restano sulle sole regole, non sui trasferimenti manuali (A-BE1: i fondi spariscono con la
27, e un trasferimento manuale da una sezione verso fuori può servire); la verifica SQL resta nella forma delle unità
precedenti (A-BE4); il tipo Esito ripetuto in 9 repository e la base comune dei quattro pannelli restano come sono, un
riordino senza effetti visibili (B-BE3, C-BE2); il caso E-BH1 (regola eliminata e ricreata lo stesso giorno) si
corregge nella 25, una riga. Si annullano aprendo l'unità corrispondente.
2026-12-19: utente «Sì, procedi» sulla proposta riformulata (carte vere, passaggi ricorrenti automatici, sezione
Investimenti sotto Satispay, storico convertito). Lotto D1 in fila: 23 FATTO; 24 aperta come side; poi 25, 26, 27.
2026-12-19 da ratificare (coordinatore, FUORI SCOPE A-BE1 dell'unità 23): il controllo dei permessi pubblici copiato in
coda a ogni migration resta com'è; una funzione unica sarebbe una migration a sé senza effetti visibili. Si annulla
aprendo quell'unità. «Allinea saldo» separato dai passaggi ricorrenti (unità 26), per un risultato per unità.
2026-12-18 21:00 /autonomo chiuso in anticipo, lavoro finito (19, 20, 21 su main, test 641; nulla pushato). Prossimo:
l'utente lancia `docs/sql/2026-12-18_carte_in_produzione-supabase.sql` nel SQL Editor (NON
`2026-12-14_chiave-assistente…`, che resta fermo), poi push e pubblicazione, poi §7 delle carte coi suoi dati (10 punti
nel resoconto 21) e scheda unica delle ratifiche (decisione 2 corretta, 20, 19, 21).
2026-12-18 19:25 unità 18 chiusa, main su origin e pubblicato. Aperti con l'utente: UC1 (colore del bordo dei campi),
2 ratifiche della 18, come provare con dati veri, le tre decisioni del consenso sulle carte (prima del mandato U1).

2026-12-17 19:45 lotti S1-S3 (unità 15, 16, 17) uniti su main, test 609/609; nulla pushato. Il codice che si chiude
senza l'utente è finito. Al rientro (22:00): togliere `handoff/NOTTE`; resoconto; §7 di 15-16-17 con l'utente (login:
live-testing e ui-critic su Spese, Ricorrenti, Budget e fondi, Home, a 390 e 1280px); scheda unica delle ratifiche
(4 del 14 dicembre, guida del 17, 4 della 15, 8 della 16, 3 della 17, mandato 17 aggiunto dal capo); push e
pubblicazione col suo sì; parlare di Satispay (import dal file: serve un file d'esempio). Worktree `.unita/15-…`,
`16-…`, `17-…`: da togliere con `git worktree remove` (il 15 risulta già deregistrato, la cartella forse resta).

2026-12-17 candidata dell'area spese pronta e mostrata. Al sì dell'utente: la candidata diventa la guida (la guida di
prima in `storico/docs/direzione-visiva-2026-12-06.*`), poi lotti di codice: (1) fondi nella pagina «Budget e fondi»
con le loro spese; (2) registro per giorno, filtri a chip, dettaglio laterale; (3) import Satispay quando l'utente ha
un file d'esempio.

2026-12-15 copia di sicurezza fatta dall'utente (`G:\Sviluppo\backup-eton-2026-12-14.backup`, 235 kB); script 12, 13,
14 lanciati da lui nel SQL Editor (revoca: nessuna funzione eseguibile da anon), spostati in `storico/docs/sql/`; push
54eec18 e rilascio GitHub Pages riuscito (run 49418299154); Docker spento. L'utente spegne il PC: «per adesso spengo il
pc, riprendiamo piu avanti». Alla ripresa: chiedergli se saldo, categorie e fondo funzionano sull'app pubblicata;
scheda unica delle ratifiche delle unità 10-14 e delle risposte del capo; decisione di prodotto dalla 14: chi crea una
categoria può rinominarla anche sulle spese degli altri membri dello spazio. Restano: casella email e informativa,
Muse in attesa di Meta (script della chiave NON lanciato).
(storico) 2026-12-14 21:45 lotti N1-N4 uniti: build verde e test 574/574 su main. L'utente è presente («si appena finiscono
tutte le unità finiamo i punti rimanenti cosi pushamo e mi spieghi i cambiamenti»): `handoff/NOTTE` tolto. Passi con
lui: copia di sicurezza, script di produzione 12 (categorie), 13 (fondi), 14 (revoca-anon) in quest'ordine; lo script
di Muse (11) NO; push e pubblicazione; prova sull'app pubblicata; spegnere Docker.
(storico) 2026-12-14 20:20 /autonomo fino alle 01:00: lotto N1 (10, 11) lanciato `--bg`; ai resoconti: perimetro, unione in
fila, build e test su main, poi N2 (12), poi N3 (13). Al rientro: togliere `handoff/NOTTE`, spegnere Docker,
resoconto, ratifiche in scheda unica, §7 di 10, 12, 13 con l'utente, push e pubblicazione col suo sì.
(storico) 2026-12-14 lotto «Muse e appunti»: ricognizione dello scout fatta.
(storico) controllo contesto 2026-12-07 01:23: nulla
2026-12-07 01:53 lotto 4 unito: build verde e test 508/508 su main. Il codice che si chiude senza l'utente è finito;
nessun lotto nuovo. Al rientro (03:00): togliere `handoff/NOTTE`, resoconto, scheda unica delle ratifiche (notte del 6
e del 7, resoconti 01-07), poi passi dell'utente: script SQL in locale e in produzione, §7 nel browser, email e
titolare, backup, trasloco, push.
(storico) 2026-12-07 01:40 lotto 3 unito: build verde e test 496/496 su main. Lotto 4 lanciato (07-limiti-campi): S4 è
«prima del rilascio» (`handoff/analisi-2026-12-06/prestazioni-costi-sicurezza.md:66`) e non chiede l'utente se non per
lanciare lo script; il trasloco resta all'utente (account esterni), se ne prepara la guida al rientro.
(storico) 2026-12-07 01:23 06 unita su main: build e test verdi (490). Si aspetta la 05.
2026-12-07 01:05 lotto 2 unito: build verde e test 487/487 su main. Lotto 3 lanciato (05, 06).
(storico) 2026-12-07 lotto 1 unito: build verde e test 486/486 su main.
2026-12-07 00:25 lotto 1 lanciato (base 32c29fa). Prossimo: mandati del lotto 2 (03-grafica-base, 04-semplificazioni)
mentre corre il lotto 1; ai resoconti: perimetro, unione in fila, build e test su main, poi lotto 2.
(storico) 2026-12-06 guida grafica approvata (D) e scritta in `docs/direzione-visiva.md` e `.html`.
(storico) 2026-12-06 23:40 prove degli agenti-utenti fatte e giudicate: D con tre correzioni da C.
(storico) 2026-12-06 22:20 notte fatta fin dove arriva senza l'utente: misure, analisi, quattro direzioni provate, check-up,
consenso. Nessuna unità di codice: manca la riga `.unita/` e, secondo il consenso, il goal successivo lo sceglie
l'utente. Al rientro (03:00): togliere `handoff/NOTTE`, resoconto in forma fissa, poi in quest'ordine (1) l'utente
clicca le quattro direzioni e sceglie; (2) la scheda della strada (voce A e B di `handoff/consenso-2026-12-06/esito.md`);
(3) la riga `.unita/`; (4) l'utente scrive l'obiettivo del primo goal; (5) ratifiche della notte in una scheda unica.
(storico) 2026-12-06 21:50 lanciati ui-recon (3) e la stima del check-up.

## CANDIDATI PER IL PROSSIMO GOAL (l'obiettivo lo scrive l'utente)

0. Chiesto dall'utente il 2026-12-22 per la sessione successiva, parte quando lo dice lui: grafica più audace per
   semplificare l'uso, a giri di utilizzo; a ogni giro si raccoglie che cosa migliorare. Base:
   `handoff/direzione-visiva/candidata-2026-12-21.*`, esiti in `prova-utenti/esito-*-2026-12-21.md`.
1. «Pronti a invitare» (raccomandato dal consenso): S1 e S3 in una migrazione da lanciare in DBeaver, più backup,
   informativa ed email per le segnalazioni.
2. Prima tranche grafica sulla guida approvata `docs/direzione-visiva.md` (scritta il 2026-12-06), con le
   semplificazioni di `handoff/analisi-2026-12-06/semplificazione.md`: drawer con attesa
   visibile, spunte nelle note, cruscotto.
3. Trasloco: repository privato e pubblicazione su Cloudflare Pages (cambia l'indirizzo dell'app).

## APERTO

- CHIUSO 2026-12-22: alle 05:50 il blocco notturno ha negato un comando `sed` su questo file (54 provata, riga della 55). Righe
  scritte alle 08:45, dopo il sì dell'utente in chat: «Apri la 55».
- CHIUSO 2026-12-22: alle 03:22 il blocco notturno ha negato un comando unico che aggiornava `handoff/CODA.md` e faceva
  il commit locale del piano. Piano e coda sono entrati nel commit d0f2e82, fatto al recepimento della 48.
- CHIUSO 2026-12-22: due ritocchi di stile al prototipo grafico fermati dal blocco notturno (spiccioli sopra il «+»,
  righe sotto il saldo). 2026-12-22 utente (chat), alla domanda se farli completare: «sisi, al mio rientro mi aspetto
  che tu abbia finito tutto». Li fa l'autore del prototipo con `Edit`.
- ASPETTA L'UTENTE (2026-12-21): Docker non riparte, segnalazione
  `2026-12-19-docker-si-chiude-per-il-socket-dockerinference.md` consegnata dal coordinatore della configurazione. I
  comandi li lancia l'utente dalla sua finestra di PowerShell. Da scegliere: Docker acceso per tutto un lotto, oppure
  spento dopo ogni prova; le due memorie su Docker si allineano dopo la risposta. Facoltativi: aggiornare Docker (esito
  incerto) e il comando unico da WSL che toglie i tre file, non ancora provato.
- CHIUSO 2026-12-21: i due difetti del resoconto 33, dall'unità 37.
- ASPETTA L'UTENTE (2026-12-21): aggiornare `Microsoft.AspNetCore.Components.WebAssembly` e `.DevServer` da 10.0.10 a
  10.0.16 (`Eton.csproj:36-37`). Verificato da `doc-checker`: CVE-2026-136568, gravità alta, colpisce
  `Microsoft.Extensions.Validation` 10.0.0-10.0.15, che arriva di riflesso
  (https://github.com/advisories/GHSA-rqwp-67g9-2w53). Eton non usa quella parte (nessun `EditForm` né
  `AddValidation`): dedotto che non è sfruttabile. Raccomandazione: aggiornare, senza urgenza. Riverificato il 2026-12-22
  da `doc-checker`: 10.0.16 è l'ultima 10.0.x, e bastano i due riferimenti; che l'avviso sparisca è atteso, non provato.
- Dal resoconto 36: l'informativa (`Pages/Privacy.razor`) non parla degli agenti IA, da scrivere prima di aprire la
  funzione ad altri; cinque copie della lettura del codice d'errore del database, da riunire (solo pulizia).
- Dal resoconto 35: `supabase/verifica-accesso-assistente.sql`, `supabase/verifica-revoca-anon.sql` e lo script
  `docs/sql/2026-12-14_chiave-assistente…` sono superati, da archiviare col sì dell'utente (lo script del 14/12 non si
  lancia mai); cinque copie della stessa ricerca di file nei test, da riunire in un aiutante solo.
- CHIUSO 2026-12-21: quota settimanale al 95% alle 22:15; utente (chat): «non preoccuparti della quota, procedi pure».

- CHIUSO 2026-12-18: migration delle carte lanciata dall'utente in produzione (prima prova fallita senza effetti, NULL
  su entrambe le tabelle; seconda, corretta dall'unità 22, riuscita: utente (chat) incolla `cards` e `card_transfers`).
- ASPETTA L'UTENTE (2026-12-14): Muse non si collega finché Meta non permette di scegliere quali notifiche legge;
  produzione della migration dell'unità 11 e chiave solo dopo.

- ASPETTA L'UTENTE: il progetto non ha un `CLAUDE.md` alla radice con le righe `ACCOUNT AGENTE:` e `DB SVILUPPO:`
  (`Glob` del 2026-12-07): senza, le prove nel browser con login e le prove sul database le fa la sessione con te.
- ASPETTA L'UTENTE (rimandato dall'utente al 2026-12-08: «tutta sta parte tienila da parte che la facciamo domani»):
  creare la casella Gmail dedicata (finestra in incognito, accounts.google.com/signup, nome neutro tipo
  `eton.privacy`), impostare l'inoltro alla casella principale e provarlo con un messaggio da un terzo indirizzo; poi
  l'unità che compila l'informativa («Andrea Valente, privato», regione Irlanda UE, copie manuali cancellate entro
  30 giorni da confermare, base giuridica, reclamo al Garante, data) e `Services/Contatti.cs`.
- ASPETTA L'UTENTE: backup pianificato — se serve un servizio o uno strumento esterno la scelta è tua.
- CHIUSO 2026-12-07: copia di sicurezza della produzione fatta dall'utente (`G:\Sviluppo\backup-eton-2026-12-07.backup`,
  224 kB, schemi public e auth, fuori dal repository); i tre script del 2026-12-07 (inviti, tetti, foto) lanciati
  dall'utente nel SQL Editor di Supabase, «Success» ciascuno, foto da svuotare 0; spostati in `storico/docs/sql/`.
  Prima, sul Supabase locale, `verifica-rls.sql` sezioni 1-20 con gli esiti attesi.
- 2026-12-14 risposta del capo all'unità 14 (ratificata 2026-12-18): le funzioni future non nascono più eseguibili da
  tutti (`alter default privileges ... revoke execute on functions from public` nella migration); perimetro allargato
  a `Eton.Tests/PrivilegiInsertTests.cs` per una riga del suo filtro. D'ora in poi ogni funzione chiamata dall'app
  richiede un grant esplicito.
- 2026-12-07 risposte del capo all'unità 04 (ratificata 2026-12-07): editor note con due tasti e un modulo JS nuovo
  `wwwroot/js/note-editor.js` (perimetro allargato); voce 6 non applicabile (in Home non c'è riga budget, in Spese
  nessun «Filtro attivo»); confronto col mese in Home con `Pages/Home.razor.css` nuovo e nota vera «confronto col
  totale di <mese>» (la guida diceva «allo stesso giorno»: cambiare il calcolo è tua scelta).
- 2026-12-07 risposta del capo all'unità 07 (ratificata 2026-12-07): tetto sugli elementi di `collections.fields` con un CHECK
  che chiama una funzione `sql immutable` che legge solo il suo argomento e non si modifica più; il client riconosce il
  rifiuto dal nome del vincolo, con un messaggio generico di ripiego (doc-checker: la doc non mostra il corpo
  dell'errore per un CHECK, `docs.postgrest.org/en/v12/references/errors.html`).
- 2026-12-07 risposta del capo all'unità 06: perimetro allargato a `Shared/ConfermaAzione.razor.css` (zona di
  eliminazione con parametri facoltativi; senza parametri il componente resta com'è) e `Pages/Spaces.razor.css`.
- Parcheggiato dall'unità 01: query su `pg_constraint` (FK verso `auth.users`) nello script di verifica; difetto
  preesistente «codice di sei caratteri» in `Pages/Benvenuto.razor` (sono 8): al lotto 3.
- (chiuso 2026-12-07) spec di prodotto riga «Pronti a invitare» e memoria del piano allineate dopo la voce A; analisi
  di sicurezza corretta sui permessi del flusso di pubblicazione (`deploy.yml:9-11`).

- (chiusa 2026-12-06) riga `.unita/` aggiunta in `.git\info\exclude` al rientro dell'utente, col suo sì;
  `git check-ignore -q .unita/01-prova` → esito 0.
- `handoff/CHIUSURA.md` e `handoff/05-log-errori/` sono del goal 2.5 e del lavoro sui log: da portare in `storico/`
  col sì dell'utente (non creati in questa sessione).
- Fuori da Eton, gesti dell'utente: `~/.claude` ha 7 commit locali non pubblicati e modifiche non committate da 2
  giorni; 13 segnalazioni aperte sulla configurazione.
