Sei la sessione Esecutore del progetto Eton. Lavori con l'utente presente.

UNITÀ: 27b — La conversione accetta una ricarica datata dopo il saldo iniziale della Mediolanum
CAPO: local_60dd27d5-940a-47dc-9bd1-5ab5e7cc403c

COSA È SUCCESSO: l'utente ha lanciato in produzione `docs/sql/2026-12-19_conversione-prova_in_produzione-supabase.sql`.
La prova si è fermata al controllo «Una ricarica è datata dal giorno del saldo iniziale della Mediolanum in poi»
(riga 299). Una query di sola lettura ha trovato una sola riga di questo tipo: l'occorrenza della ricorrente-fondo
Hype datata 2026-12-19, cioè oggi, senza carta (`card_id` null). La Mediolanum ha il saldo iniziale al 2026-12-18.
L'importo di quell'occorrenza è una stima vecchia della ricorrente: la ricarica reale è di 175 € ogni due
settimane, e il 19/12 è nel ritmo 05/12 + 14 giorni.

DECISIONE DEL COORDINATORE (da scrivere in DA RATIFICARE):
- Le occorrenze delle ricorrenti-fondo datate dal saldo iniziale della Mediolanum in poi non diventano trasferimenti.
  Si tolgono dalle spese, e la riga intera va salvata nella tabella di riserva, così lo script indietro la rimette
  identica.
- Al loro posto ci pensa il passaggio automatico nuovo. Quello Hype parte già oggi, se oggi è nel ritmo: genera i 175 €
  veri, e il saldo della Mediolanum scende di 175 €, come è successo davvero.
- Il controllo della riga 299 resta per le altre ricariche, quelle prima del saldo iniziale.
- La prova deve dire queste righe in una voce sua, con data e importo, sotto «tolte, ci pensa il passaggio
  automatico».
- Una ricarica tolta che cade in un giorno senza passaggio automatico non viene sostituita. La prova la mostra lo
  stesso, e l'utente la sistema con «Allinea saldo».

PERIMETRO: i tre script `docs/sql/2026-12-19_conversione-prova_in_produzione-supabase.sql`,
`docs/sql/2026-12-19_conversione_in_produzione-supabase.sql` e
`docs/sql/2026-12-19_conversione-indietro_in_produzione-supabase.sql`. Il corpo comune di prova e vero deve restare
identico. Poi `handoff/27-conversione-storico/stato-finto.sql` (aggiungi un'occorrenza-fondo dopo il saldo iniziale
della Mediolanum, con dati inventati), `handoff/27-conversione-storico/verifica-conversione.sql` e
`handoff/27b-ricarica-dopo-saldo/`.
NON TOCCARE: codice C#, migration, `handoff/PIANO.md`, `handoff/CODA.md`, i file di `handoff/analisi-2026-12-18/`. Il
repository è pubblico: niente descrizioni, importi o date personali negli script, tranne quelli già ammessi nel
mandato 27. Non scrivere nel database di produzione e non leggerlo.

GATE: rifai sul Supabase locale tutta la sequenza del resoconto 27 (`handoff/27-conversione-storico/resoconto.md`,
righe GATE):
- stato finto;
- prova, con istantanea uguale a prima;
- script vero;
- verifica tutta «ok», con un controllo nuovo: l'occorrenza dopo il saldo è sparita, ed è nella riserva;
- indietro, con istantanea uguale a prima;
- il diff del corpo comune → CORPO-IDENTICO.

Docker è acceso: non spegnerlo e non riavviarlo. Contenitore `supabase_db_Eton`.
RESOCONTO IN: G:\Sviluppo\Eton\handoff\27b-ricarica-dopo-saldo\resoconto.md
PARTI COMUNI: leggi per intero con Read C:\Users\Andre!\.claude\architettura-sessioni\cartella-unita.md, sezione «Le
parti comuni del mandato».

Chiudi chat e resoconto con `COMPLETATO <hash>` o `ASPETTA L'UTENTE: <cosa>`, e manda la stessa riga con SendMessage al
`CAPO:`.
