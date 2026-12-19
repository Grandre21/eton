Sei la sessione Esecutore del progetto Eton. Lavori con l'utente presente.

UNITÀ: 27 — Satispay e Hype da fondi a carte vere, storico convertito, passaggi automatici veri impostati
CAPO: local_60dd27d5-940a-47dc-9bd1-5ab5e7cc403c

OBIETTIVO: chiudere il lotto D1. Oggi Satispay e Hype sono «fondi»: una ricorrente fa da ricarica, la ricarica conta
come spesa del mese e le spese pagate dal fondo non contano. Dopo questa unità sono carte vere, alimentate da passaggi
automatici dalla Mediolanum, e nel mese e nei budget conta solo la spesa vera. Fonte: `handoff/PIANO.md`, DECISIONI del
2026-12-19 (utente: «io pensavo di automatizzare il più possibile considerando che i momenti ripetuti dovrebbero
esserci tutti»; sugli investimenti: «non possiamo metterli sotto satispay in una nuova sotto sezione investimenti in cui
segnamo tutti gli investimenti e impostiamo che ogni mese nei casi dei 30 + 30 si levano da una carta e finiscono li»;
sullo storico: «Converti tutto»), e `handoff/CODA.md`. Le unità 23-26 hanno costruito i pezzi: sezioni, passaggi
automatici, carta sulle ricorrenti, «allinea saldo» e trasferimenti verso fuori.

COSA DEVE ESSERE VERO DOPO LA CONVERSIONE (per lo spazio che ha la carta principale «Mediolanum»):
1. Due carte nuove, «Satispay» e «Hype», senza fondo, saldo iniziale 0 al giorno della prima ricarica del rispettivo
   fondo. Le vecchie carte-fondo vengono archiviate, non cancellate. Le ricorrenti-fondo finiscono: `ends_on`, e
   `is_fund` resta come documentazione dello storico.
2. Ogni occorrenza passata delle ricorrenti-fondo (le ricariche) diventa un trasferimento Mediolanum → carta nuova,
   con stessa data e importo, e l'occorrenza esce dalle spese. Ogni spesa pagata da un fondo (`fund_id`) passa sulla
   carta nuova (`card_id`, `fund_id` null). Le ricorrenti normali che oggi stanno su un fondo prendono la carta nuova.
3. Sotto Satispay due sezioni, «Salvadanaio» e «Investimenti». Le spese che erano acquisti di investimenti (azioni)
   diventano trasferimenti Satispay → Investimenti, con stessa data e importo, e escono dalle spese.
4. Il saldo della Mediolanum di oggi non cambia: i trasferimenti nuovi sono tutti datati prima del suo saldo
   iniziale. Verifica come `CalcoliCarte` tratta i trasferimenti precedenti alla data del saldo iniziale, e se non li
   ignora dillo prima di andare avanti.
5. I passaggi automatici veri, da oggi in avanti, senza arretrati:
   - Mediolanum → Satispay, «fino a 200», il 13 di ogni mese;
   - Mediolanum → Satispay, 60 €, il 15;
   - Satispay → Investimenti, due passaggi da 30 € il 16, con nota «Balanced» e «Global Equity»;
   - Satispay → Salvadanaio, 10 € ogni settimana: il giorno lo deduci dall'esportazione Satispay in
     `handoff/analisi-2026-12-18/`, oppure lo scegli tu e lo scrivi in `DA RATIFICARE`;
   - Mediolanum → Hype, 175 € **ogni due settimane**: in Hype sono arrivate il 10/10, 24/10, 07/11, 21/11, 05/12.
     I passaggi automatici oggi conoscono «ogni mese» e «ogni settimana»: aggiungi la cadenza ogni N settimane
     (N = 1 o 2, con una data di partenza che fissa il ritmo), con test e migration.
6. Dopo lo script l'utente porta Satispay e Hype al saldo vero con «Allinea saldo». Lo script non conosce i saldi
   veri, e non deve inventarli.

COME SI LANCIA IN PRODUZIONE (a farlo è l'utente nel SQL Editor di Supabase, non tu):
- **Prima una prova.** Uno script che fa tutta la conversione dentro una transazione e alla fine la annulla
  (`rollback`), e mostra prima e dopo: il totale contato del mese per ogni mese, il saldo di ogni carta, il numero di
  righe toccate per tipo. L'utente lo lancia, incolla l'esito, e il coordinatore glielo spiega.
- **Poi lo script vero**, identico alla prova senza l'annullamento. Prima di cambiare qualcosa salva gli id e i valori
  di prima in una tabella di riserva (`conversione_d1_riserva` o simile, senza permessi per i ruoli dell'app), così la
  conversione si può disfare. Uno script di ritorno indietro va scritto e provato in locale.
- Se lo trova già lanciato si ferma con un messaggio chiaro, e si ferma anche se mancano le migration delle unità
  23-26 (stesso controllo dei prerequisiti della 25).
- **Il repository è pubblico.** Negli script in `docs/sql/` non vanno descrizioni o importi di spese personali.
  Trovano le righe da convertire dalla struttura (fondo, ricorrente-fondo, carta). Fanno eccezione gli importi dei
  passaggi qui sopra, già scritti nel mandato 24. L'elenco delle spese che erano azioni è personale: va in uno script
  a parte in `handoff/analisi-2026-12-18/`, esclusa da git, che la prova e lo script vero includono o leggono. Il modo
  lo scegli tu e lo scrivi in `SCOSTAMENTI`.

PERIMETRO: modelli e servizi dei passaggi automatici (`Models/CardTransferRule.cs`, `Services/CalcoliPassaggi.cs`,
`Services/PassaggiRepository.cs`, `Shared/PannelloPassaggio.razor`, `Shared/SchedaCarta.razor`) per la cadenza ogni
N settimane · test in `Eton.Tests/` · una migration nuova in `supabase/migrations/` per la cadenza · gli script della
conversione: `docs/sql/2026-12-19_conversione-prova_in_produzione-supabase.sql`,
`docs/sql/2026-12-19_conversione_in_produzione-supabase.sql`, `docs/sql/2026-12-19_conversione-indietro_in_produzione-supabase.sql`
(prima riga: database di produzione, SQL Editor di Supabase, e dopo quale script va) · `handoff/27-conversione-storico/`
· `handoff/analisi-2026-12-18/` (solo il file personale delle azioni). Un file fuori elenco che serve davvero va
dichiarato in `SCOSTAMENTI`.
NON TOCCARE: `Services/CalcoliSpese.cs`, `Services/CalcoliBudget.cs`, `Services/CalcoliFondo.cs`, le migration già
esistenti, `handoff/PIANO.md`, `handoff/CODA.md`, `docs/sql/2026-12-14_chiave-assistente…`. Non scrivere nel database
di produzione e non leggerlo: niente `app_start profile=Eton` con scritture. Non chiedere all'utente di lanciare nulla:
gli script li consegna il coordinatore.

GATE: `mcp__synapse__test` verde (oggi 691, più i nuovi sulla cadenza ogni due settimane: il ritmo dalla data di
partenza, attraverso un cambio di mese, nessun doppione rigenerando). Sul Supabase locale:
- la migration due volte;
- uno stato di partenza finto, con dati inventati e nessun dato personale, che riproduce la forma di oggi: carta
  principale con saldo iniziale, due carte-fondo, ricorrenti-fondo con occorrenze, spese dal fondo, una ricorrente
  normale su fondo, due «azioni»;
- la prova, che lascia il database com'era;
- lo script vero, e una verifica coi controlli «ok» sui sei punti qui sopra, anche col ruolo dell'utente;
- il ritorno indietro, che rimette lo stato di partenza: confronta i conteggi e i totali.
Docker è già acceso dal coordinatore: **non spegnerlo e non riavviarlo**. L'ultima volta un riavvio ha richiesto
l'intervento dell'utente (segnalazione `2026-12-19-docker-si-chiude-per-il-socket-dockerinference`). Se non risponde,
fermati e scrivilo. Il contenitore è `supabase_db_Eton`. §7 alla sessione con l'utente: l'app locale punta al Supabase
di produzione, quindi niente prova nel browser; scrivi i punti da provare in `SCOSTAMENTI` come NON VERIFICABILE.
RESOCONTO IN: G:\Sviluppo\Eton\handoff\27-conversione-storico\resoconto.md
PARTI COMUNI: leggi per intero con Read C:\Users\Andre!\.claude\architettura-sessioni\cartella-unita.md, sezione «Le
parti comuni del mandato».

Chiudi chat e resoconto con `COMPLETATO <hash>` o `ASPETTA L'UTENTE: <cosa>`, e manda la stessa riga con SendMessage al
`CAPO:`.
