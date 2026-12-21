# Brief 2 — script di verifica delle funzioni per l'agente

Radice: `G:\Sviluppo\Eton\.unita\35-api-agente`. PROGETTO: nessuno.

## File (solo questo)
`handoff/35-api-agente/verifica-api-agente.sql` — nuovo. La migration `supabase/migrations/20261221900000_api_agente.sql` la sta
scrivendo in parallelo un altro implementer: non toccarla, non aspettarla. Firme, ordine dei controlli e risposte stanno
in `handoff/35-api-agente/brief-implementer-1.md`: leggilo per intero, è il contratto che lo script prova.

## Pattern
`handoff/32-budget-con-carta/verifica-budget-con-carta.sql`: intestazione coi comandi, testo senza accenti, `begin; … rollback;`,
tabella temporanea `esiti(controllo, esito)`, utenti finti `@example.invalid` in `auth.users` (il trigger crea profilo e spazio
Personale), `set local role` + `request.jwt.claims`, ogni riga finale «ok» oppure «KO: <cosa si è visto>».

Le chiavi le genera lo script a ogni lancio con `agent_create_key` (nessuna chiave scritta nel file) e le tiene in una tabella
temporanea; anon deve poterle usare, quindi dai i permessi sulle tabelle temporanee ad anon e authenticated. Un blocco che fallisce non
ferma lo script: prende l'eccezione e scrive KO con sqlerrm. Fra le prove che contano le voci del giorno usa chiavi
diverse, perché i tetti sono per chiave.

## Prove (una riga di esito ciascuna, nome parlante, numerate)
Chiavi: creazione con prefisso, scadenza a 90 giorni e impronta che combacia col segreto; il segreto in chiaro non è in tabella;
permessi sbagliati, vuoti, null e con un null dentro rifiutati; sesta attiva rifiutata e di nuovo possibile dopo una revoca; elenco solo
delle proprie; revoca di una chiave altrui → false e la chiave resta valida; authenticated non legge né scrive `assistant_keys` e
`assistant_calls`, anon nemmeno; anon non chiama le tre funzioni della persona; authenticated non chiama le sei dell'agente; né l'uno né
l'altro le quattro d'appoggio.
Accesso: chiave falsa, scaduta (la si fa scadere da postgres, rispettando il vincolo dei 90 giorni), revocata, null, lunghissima, di chi non è più membro dello spazio: tutte con
lo stesso messaggio e lo stesso errcode 28000; account cancellato → la chiave sparisce; duecento righe di oggi → rifiuto; ognuna
delle sei funzioni senza il permesso giusto → `rifiutata` con una riga di registro.
Contesto: campi attesi; array vuoti e non null su uno spazio appena nato; una carta archiviata e una nascosta non compaiono; il
testo della risposta non contiene saldi, importi di budget e di ricorrenti (usa importi riconoscibili, tipo 7341.77), né spese; nome dello
spazio giusto; non compare niente di un altro spazio.
Movimenti: spesa semplice, con autore dal titolare; categoria in minuscolo salvata col nome giusto; spesa su carta; spesa su carta-fondo
(`fund_id` valorizzato, `card_id` null); fondo spento rifiutato; entrata; entrata con carta rifiutata; carta di un altro spazio, archiviata, nascosta e
inesistente con lo stesso messaggio; sezione rifiutata; stesso request_id → `gia_registrata`, stesso id, una sola spesa; stesso request_id
dopo un rifiuto → va; importi 0, negativo, 500.01, tre decimali, NaN, Infinity e null rifiutati, 500 accettato; date fuori finestra;
categoria inesistente e categoria di spesa su un'entrata; descrizione vuota e di 201 caratteri; il trentunesimo del giorno rifiutato; ogni rifiuto ha
la sua riga di registro con `error`.
Configurazione: per ognuna delle quattro `creata` poi `gia_presente` con lo stesso id e una sola riga in tabella, anche con maiuscole diverse;
categoria fissa → `gia_presente` con id null, fissa delle entrate rifiutata, con virgola rifiutata; prima carta principale e seconda no; saldo NaN e fuori
limite rifiutati; ventunesima carta rifiutata; budget su categoria inesistente, su carta-fondo e su carta archiviata rifiutati; budget chiuso nel
mese corrente → `gia_presente`; ricorrente: parte da oggi, mensile, pagante il titolare, giorno 0 e 32 rifiutati, entrata con carta
rifiutata; la quarantunesima creazione del giorno rifiutata.
Struttura: `assistant_add_expense` non esiste più.

Per lo stato di partenza (carte archiviate, nascoste, fondi, sezioni, altri spazi) scrivi da postgres, leggendo le colonne e i vincoli veri in
`supabase/migrations/` (`20261216100000_fondi.sql`, `20261218000000_carte.sql`, `20261219000000_sezioni_carte.sql`,
`20261221100000_elimina_carte.sql`).

**Budget**: niente funzioni persistenti; una o due d'appoggio in `pg_temp` se tolgono ripetizione. Docker è spento: non
accenderlo; lo script lo lancia chi ti ha dato il brief. Rileggilo contro i nomi veri delle colonne. Non committare.
