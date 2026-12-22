# Candidata 2026-12-21: più semplice da usare

**Stato: candidata, NON approvata.** Si prova in `candidata-2026-12-21.html` (un file solo, dati finti).
Colori, caratteri, scala dei testi, raggi e sfondo neurale sono quelli della guida approvata (`docs/direzione-visiva.md`,
`docs/direzione-visiva-area-spese.md`): non cambiano. Fonti: `handoff/analisi-2026-12-21/semplicita.md` e `misure/2026-12-21-*.md`.

## Cosa cambia, per schermata

- **Segna una spesa**: una schermata. Importo grande e già a fuoco, 6 categorie più usate più «Altre», «Pagata con X · Cambia», «Oggi · Cambia», «Aggiungi dettagli (facoltativo)», pulsante fisso «Segna 12,00 €». Se manca qualcosa il pulsante lo dice accanto al campo. Se la categoria ha un budget pagato con un'altra carta, la riga si accende un momento: «Il budget Pranzi si paga con Satispay»; una carta scelta a mano non cambia più. Dopo: conferma di 6 secondi con quanto resta e «Annulla». Con gli spiccioli: «Segnati 7,60 €. Metto da parte 0,40 € in Vacanze?», «Sì», «No», «Non chiedermelo più». La domanda resta fino alla risposta; cambiare pagina o aprire un pannello vale no.
- **Importi già scritti**: entrando nel campo il numero è tutto selezionato, così scrivendo si sostituisce; regge al primo tocco, il secondo mette il cursore.
- **Spese pagate con una tessera** (la mensa): restano fuori dai totali, e ora lo dicono, sempre con «non conta nel totale»: sulla riga, in tabella, nel dettaglio e nella conferma.
- **Annulla**: il messaggio dice che cosa è stato annullato; dopo il «Sì» agli spiccioli tornano indietro solo quelli, la spesa resta. Il fuoco torna al comando da cui si era partiti; se non c'è più, al titolo della pagina. La stessa regola vale per ogni pannello che si chiude.
- **Home**: quanto resta sulla carta principale e il pulsante; sotto il saldo «Tolto ciò che deve ancora uscire: 754,40 €» (spese fisse e trasferimenti automatici da quella carta entro fine mese, non quelli fermi; «riportala a» conta per quanto serve oggi; si tocca per vederli, divisi) e «Il saldo non è giusto?». «Com'è andato il mese» comincia in parole e confronta gli stessi giorni («Finora hai speso 239,20 € in più di novembre»). Un avviso solo per tutti i saldi da controllare. Al massimo due avvisi col loro comando; carte e budget toccabili; mese, ultimi movimenti, note, collezioni e spazio in blocchi richiudibili. Su schermo grande gli avvisi stanno a sinistra sotto il saldo, carte e budget a destra. Senza carte c'è solo l'invito a iniziare.
- **Spese**: tre viste (Movimenti, Carte e budget, Fisse) e l'ingranaggio con scritto «Impostazioni». La tabella è un interruttore dentro Movimenti. A vista il periodo e «Filtra», che contiene categoria, chi, carta e testo; «Togli i filtri» è uno solo e riporta anche il mese a quello corrente. In testa «Speso» e, se c'è, «Entrato».
- **Carte e budget**: saldo e «Segna una spesa»; «Altro» apre Trasferisci, Correggi il saldo, i movimenti e «Modifica o archivia». I budget dicono «restano 95,20 € di 120» o «superato di 5,00 €»; la barra mostra lo speso. Salvadanai e investimenti: «A parte, non compresi nel saldo qui sopra», come li conta l'app (`Services/CalcoliCarte.cs:36-37`). **Archiviare** fa come l'app: i trasferimenti da o verso la carta stanno fermi finché non torna in uso (`Services/CalcoliPassaggi.cs:67-72`), il budget resta collegato ma non la propone (`Services/CalcoliBudget.cs:122-128`, `supabase/migrations/20261221200000_budget_con_carta.sql`), le fisse si segnano senza carta (`Services/CalcoliRicorrenti.cs:197`), e prima vanno archiviati i suoi salvadanai (`Services/CalcoliCarte.cs:288-298`). In più, sopra «Archivia» c'è scritto che cosa si ferma; un menu mostra sempre la carta salvata, «Satispay (archiviata)».
- **Nuova voce fissa e nuovo budget**: nessuna categoria già scelta. Della voce fissa si vedono importo, nome, categoria e giorno; il resto è in «Altre opzioni». «Stipendio» e «Rimborso» entrano, le altre escono.
- **Impostazioni delle spese** (nuova): carte, budget, trasferimenti automatici, spiccioli, categorie, primi passi. Si apre anche dal Profilo; il comando per tornare porta il nome della pagina da cui si è arrivati, e non allunga la cronologia del browser. Dagli spiccioli si crea il salvadanaio già dentro quella carta, poi si torna lì a salvare. «Nuovo budget» propone solo le categorie che non ne hanno uno e, se l'hanno tutte, lo dice.
- **Primi passi** (nuova): basta la prima domanda (dove tieni i soldi e quanto c'è), poi «Hai finito», «Vai alla Home» e «Aggiungi altro (facoltativo)» per le altre tre; ogni «Salta» dice che cosa salta. La conferma nomina ciò che è stato salvato («Ho salvato il conto e l'affitto»). Chi rinuncia vede una riga, non di nuovo l'invito; chi lascia a metà la prima domanda trova «Riprendi».
- **Note**: «Nota» è un testo, «Lista» è fatta di caselle vere; Invio crea la casella dopo. Senza titolo vale la prima riga.
- **Correggi il saldo** (la scelta «cosa è successo» è una proposta: oggi l'app registra sempre un trasferimento, `Services/CarteRepository.cs:167-187`): «Quanto c'è adesso su Satispay?», poi «Erano spese che non ho segnato» o «Li ho spostati altrove»; se la cifra è più alta, «È un'entrata che non ho segnato». La conferma dice che cosa è stato segnato.

Tocchi per «ho speso 12 € al bar», senza contare i tasti della cifra:

| Percorso | Tocchi | Da scrivere |
|---|---|---|
| App fino al 21 dicembre, con una carta (`semplicita.md`) | 5–6 | importo, descrizione |
| App dopo l'unità 33 (`Shared/PannelloSpesa.razor`): apri, categoria, «Salva» | 3 | importo |
| Proposta, dal pulsante | 3 | importo |
| Proposta, toccando il budget in Home | 2 | importo |

12 € è tondo, quindi niente domanda sugli spiccioli (`Services/CalcoliCarte.cs`, `DomandaSpiccioli`). Con una cifra non tonda e una carta che li ha, rispondere è un tocco in più sia oggi sia nella proposta; qui si può anche ignorare.

## Valori nuovi o cambiati

| Valore | Prima | Ora | Provenienza |
|---|---|---|---|
| Apertura del pannello | 560ms | 300ms | da Wise: foglio dal basso 300ms, misura 2026-12-21 |
| Ingresso dei blocchi, disegno del grafico | 380ms, 900ms | 300ms | massimo dato dal mandato (150–300ms) |
| Passaggio fra due domande; barra di avanzamento | non c'erano | 400ms; alta 16px | da Duolingo, misura 2026-12-21 |
| Scelta grande | non c'era | alta 62px, icona 40px | da Duolingo, misura 2026-12-21 |
| Importo | campo normale | testo 3xl della guida, 48–68px | da Wise: cifra 49/52, misura 2026-12-21; la misura resta quella della nostra scala |
| Campo importo | testo | `type=text`, `inputmode=decimal`, simbolo accanto | da GOV.UK, misura 2026-12-21 (l'app lo fa già, senza simbolo) |
| Righe «Cambia» | non c'erano | alte 48px | da GOV.UK (forma) e Wise (48px), misure 2026-12-21 |
| Pillole e filtri | 32px con area toccabile più ampia | 44px | da GOV.UK: 44×44, misura 2026-12-21 |
| Righe delle impostazioni | non c'erano | 64px (56 dentro una carta) | mandato: almeno 56px |
| Conferma in basso | senza comando | 6 secondi con «Annulla», ferma finché puntatore o fuoco è sopra; la domanda sugli spiccioli non scade | mandato |
| Riga della carta che si accende | non c'era | 1,6 secondi | stima |
| Iniziali piccole | 11px | 12px | mandato: niente sotto 12px |

## Parole

| Parola di oggi | Parola proposta |
|---|---|
| ricorrente, ricorrenti | fissa, fisse |
| sezione (di una carta) | salvadanaio, oppure investimento |
| fondo | carta che si ricarica («tessera») |
| registro; terminate | movimenti; finite |
| piano a rate; cadenza | rate; ogni quanto |
| pagante, pagata da | chi ha pagato |
| allinea il saldo | correggi il saldo; in Home «Il saldo non è giusto?» |
| tetto (di un budget) | limite |
| passaggio automatico | trasferimento automatico |
| versato | messi dentro |
| riempi fino a, rabbocco | «Riportala a …» |
| Salva (una spesa) | Segna 12,00 € |

Restano: saldo, trasferisci, archivia (con «Non la vedi più negli elenchi, i movimenti restano»), spazio, budget (dove si crea: «un limite di spesa per categoria»), «Contanti o altro» (l'app lo usa già).

## Dove è finita ogni funzione

| Funzione | Oggi | Nella proposta |
|---|---|---|
| Spesa o entrata, descrizione | in vista nel pannello | «Aggiungi dettagli» |
| Una volta, si ripete, a rate | «Si ripete o è a rate?» | «Aggiungi dettagli», «Si ripete ogni mese?» (No, Sì, A rate); le altre frequenze in Fisse |
| Data | campo nel pannello | «Oggi · Cambia» |
| Carta della spesa | menu «Pagata con» | «Pagata con X · Cambia» |
| Spiccioli su una spesa | domanda dopo il salvataggio | domanda dentro la conferma; se poi cambi importo o carta tornano indietro e te lo richiede; spenti con «Non chiedermelo più», si riaccendono in Impostazioni |
| Crea, rinomina, togli categoria | pagina Categorie | Impostazioni, Categorie; crea anche da «Altre», «Nuova» |
| Striscia del mese, confronto, categorie | Home | Home, «Com'è andato il mese» |
| Promemoria del saldo da controllare | Home | Home, avvisi |
| Fondi | Home e Carte e budget | carte che si ricaricano: Home e Carte e budget |
| Note e collezioni recenti | Home | Home, blocchi richiudibili |
| Spazio attivo, membri, gestione | testata e Home | testata e Home, «Spazio e persone» |
| Riepilogo e filtri | Spese | Movimenti: periodo a vista, gli altri dietro «Filtra»; la differenza fra entrato e speso è tolta |
| Voci in arrivo | Spese e budget | Movimenti, «In arrivo»; Fisse |
| Modifica ed elimina una spesa | dettaglio | dettaglio, uguale; l'eliminazione si annulla |
| Tabella: raggruppa, seleziona, sposta categoria, esporta | pagina sua | interruttore in Movimenti, da 640px in su |
| Tabella: modifica in cella, periodo dal–al | pagina Tabella | **non riprodotte**: da conservare così come sono |
| Trasferisci, annulla un trasferimento, movimenti, uso per persona | scheda della carta | «Altro» sulla carta |
| Allinea un saldo, allinea tutto | Carte e budget | Home, «Altro», e «Controlla tutti i saldi, uno alla volta» |
| Note con caselle | segni nel testo | «Lista»; le note di testo hanno ancora grassetto ed elenco puntato |
| Aggiorna il valore, guadagno | scheda dell'investimento | «Altro» sull'investimento |
| Crea, modifica, principale, archivia, elimina carta | Carte e budget | Impostazioni, Carte; anche da «Altro», «Modifica o archivia» |
| Passaggi automatici, motivo se fermi | scheda della carta | Impostazioni, Trasferimenti automatici; se fermo, avviso in Home |
| Crea, modifica, chiudi, elimina budget | pagina del budget | Impostazioni, Budget |
| Totale delle carte; spese di un budget, «Vedi tutte» | Carte e budget | uguale |
| Fisse: crea, modifica, ferma, elimina, quota da mettere da parte | Ricorrenti | Fisse |
| Uscita, privacy, segnalazione, elimina account | Profilo | Profilo |
| Tutorial e «?» | nelle pagine | Profilo, «Aiuto» |

## Cosa servirebbe

- **Solo interfaccia** (dedotto leggendo l'app, da confermare): Home, tre viste, Impostazioni, parole, conferma, avvisi, Primi passi, «Correggi il saldo» (una spesa in «Altro» o un trasferimento verso fuori, che esiste già: `Services/CarteRepository.cs:162-166`). La data dell'ultimo controllo c'è già (`supabase/migrations/20261219600000_investimenti_valore.sql:5`).
- **Da decidere nel database**: «Annulla» deve togliere la spesa appena segnata (dopo il «Sì», solo gli spiccioli), o rimettere una voce eliminata con i suoi legami; «Non mostrarmelo più» se deve valere su tutti i dispositivi; unire davvero fondi e carte, che nell'app sono due cose distinte (`Shared/SegnaSpesa.cs:76-82`): qui cambia solo la parola.
- **Da decidere: elimini una spesa precedente dopo aver corretto il saldo.** Oggi si toglie solo la spesa (`Services/ExpenseRepository.cs:408`); il trasferimento della correzione resta, quindi il saldo risale di quella cifra e non torna più (dedotto dal codice). Il prototipo fa lo stesso.
- **Da decidere: categorie.** «Bar e pranzi» e «Abbonamenti» nell'app non ci sono (`Services/CategorieSpesa.cs:26-29`); nei primi passi gli abbonamenti vanno in Svago (`Services/PrimiPassi.cs:44`).
- **Altro nell'app**: un tipo «lista» per le note, e cosa fare di quelle vecchie coi segni; il promemoria del saldo per ogni carta, che oggi guarda la correzione più recente di tutto lo spazio (`Services/CalcoliCarte.cs:250-259`). Trasferimenti automatici: l'app non li ferma se i soldi non bastano (`Services/CalcoliPassaggi.cs:67-77` non ha quel motivo), il prototipo sì; e rimettendo in uso una carta li fa tutti in una volta, anche quelli dei mesi in cui era archiviata (`:84-97`, dedotto dal codice).

## Scostamenti

- Il «+» sparisce dalla Home finché il pulsante «Segna una spesa» è in vista: un solo pulsante pieno per volta.
- Le frecce del mese diventano il filtro del periodo. Il filetto verde animato della variante D non è riprodotto. L'importazione da Satispay stava solo nella guida vecchia, non nelle pagine dell'app: tolta.
- La creazione di collezioni resta quella dell'app, non riprodotta: mancava anche nella guida.

## Non verificato

- I primi due giri li hanno provati due agenti nei panni di utenti inesperti (`prova-utenti/`), non persone. Il terzo giro è stato confermato in un browser (punti 2-19), salvo i difetti corretti nel quarto. Il quarto non è mai stato aperto in un browser: provati testi, conti e comandi con uno script, non l'aspetto. Da guardare: importo già a fuoco al primo e al secondo tocco, testo delle voci accanto alla casella, giorno della settimana, budget a 360 px, pannello di una carta da archiviare, conferma e domanda sugli spiccioli sopra il «+» (alte circa 110px, stima) e ultimi comandi della pagina liberi scorrendo in fondo, le due righe sotto il saldo affiancate a 390 e a 360 px. E che il pannello stia in 390×844 senza scorrere: a tastiera aperta potrebbe scorrere, col pulsante comunque in vista (stima).
- Tastiera su telefoni veri, lettore di schermo, contrasto dei testi nuovi, tasto indietro del telefono nei Primi passi.
- Che «Fisse» e «salvadanaio» si capiscano al volo: lo dicono gli utenti, non il file.
