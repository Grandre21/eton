Sei la sessione Esecutore del progetto Eton. Lavori senza l'utente (/autonomo fino alle 03:00 del 2026-12-19): non gli parli; un dubbio che il mandato non scioglie va al capo (domanda al capo), una scelta reversibile la prendi tu e la scrivi in DA RATIFICARE.

UNITÀ: 19 — Carte: modello, dati, saldo (senza schermo)

OBIETTIVO: richiesta dell'utente del 2026-12-18 in `handoff/PIANO.md`, DECISIONI («replicare anche la situazione reale
delle carte, senza mettere numeri di carta o altro, ma anche solo il nome delle varie carte, cosi posso gestire intanto
il saldo della mia carta principale, e poi gestire quanto mi trasferisco su ogni carta»), impianto deciso dal consenso
(`handoff/consenso-2026-12-18/esito.md`, passo U1) e risposte dell'utente: fondo e carta sono lo stesso concetto; una
carta può stare nello spazio Personale o in uno spazio condiviso. Costruisci la base dati e di calcolo delle carte; lo
schermo lo fa l'unità 21 dopo di te.
1. Migration additiva nuova in `supabase/migrations/` (dopo `20261217000000_revoca_anon.sql`; non modificare le
   esistenti): tabella delle carte (nome libero, spazio, chi l'ha creata, saldo iniziale con la sua data, flag
   «principale» al più uno per spazio, archiviata, facoltativo il riferimento alla ricorrente-fondo che la alimenta);
   tabella a parte dei trasferimenti (da carta facoltativa, a carta, importo positivo, data, nota, chi l'ha fatto);
   sulle spese una colonna facoltativa «pagata con la carta» con vincolo «o fund_id o carta, mai entrambi» e una
   verifica che la carta sia dello stesso spazio della spesa (sul modello del trigger `expenses_fondo_valido` di
   `20261216100000_fondi.sql`). RLS e grant come le spese: vede e modifica chi è membro dello spazio; seguire le
   condizioni del 17 dicembre su cosa può eseguire `anon` (la migration porta la sua verifica). Nessun campo per numeri
   di carta, IBAN o scadenze, e nessun nome di colonna che li inviti. Nessuna riga di dati inserita o riscritta.
2. Il fondo diventa una carta senza toccare i dati: una ricorrente con `is_fund` compare come carta nell'elenco unificato
   che produce il servizio puro (riga in tabella solo se l'utente la crea o la collega); le sue spese continuano a usare
   `fund_id`, la ricarica resta una spesa materializzata dalla ricorrente. `is_fund` e `fund_id` restano.
3. Regola del mese INVARIATA: `CalcoliSpese.ContaNelMese` e i budget non cambiano, e i test esistenti non cambiano. Le
   spese con la carta nuova contano come ogni spesa; i trasferimenti non sono spese e non contano mai. Nessun doppio
   conteggio: un test lo fissa (trasferimento di 200 su una carta, spese per 150 con quella carta: il mese conta 150 e
   il saldo della carta sale di 50).
4. Servizio puro `Services/CalcoliCarte.cs` accanto a `CalcoliFondo.cs`: elenco unificato delle carte di uno spazio
   (tabella + fondi), saldo di ciascuna — per la carta-fondo come `CalcoliFondo.Stato` (ricariche meno spese con
   `fund_id`), per le altre saldo iniziale più trasferimenti in entrata meno trasferimenti in uscita meno spese con la
   carta dalla data del saldo iniziale —, la carta principale, i movimenti di una carta con chi li ha fatti (in uno
   spazio condiviso la carta la usano tutti, e ogni movimento dice chi; la scheda dell'unità 21 mostrerà il totale e i
   movimenti per persona).
5. Modelli in `Models/` e repository in `Services/` per creare, rinominare, archiviare, scegliere la principale,
   registrare e annullare un trasferimento, leggere carte e movimenti di uno spazio. Aggiungi la carta alle firme di
   creazione e salvataggio delle spese (`ExpenseRepository.CreaAsync`, `SalvaAsync`) come parametro facoltativo in coda,
   così i chiamanti di oggi non cambiano; il resto dell'interfaccia è dell'unità 21.
6. Test in `Eton.Tests/` per ogni regola sopra, compresi carta archiviata, carta di un altro spazio, trasferimento
   dalla principale, saldo iniziale con spese anteriori alla sua data.

SPECIFICA-UI: nessuna (nessun cambio visibile in questa unità). Se una pagina cambia resa, è un difetto.

PERIMETRO: `supabase/migrations/<nuova>_carte.sql` · `Models/` (nuovi file; in `Expense.cs` solo la proprietà nuova) ·
`Services/CalcoliCarte.cs`, `Services/CarteRepository.cs` (nuovi), `Services/ExpenseRepository.cs` (parametro in coda e
letture delle carte), `Services/TabellaSpese.cs` solo per copiare la proprietà nuova, registrazione dei servizi in
`Program.cs` · `Eton.Tests/` · `.synapse/memory/` · `handoff/19-carte/`.
NON TOCCARE: `Pages/`, `Shared/`, `Layout/`, `wwwroot/` (le tocca l'unità 20 adesso e la 21 dopo), `Services/CalcoliSpese.cs`,
`Services/CalcoliBudget.cs`, `Services/CalcoliFondo.cs` (solo lettura e riuso), le migration esistenti,
`supabase/verifica-fondi.sql`, `storico/`, `handoff/PIANO.md`, `handoff/CODA.md`. Nessuna dipendenza nuova.

CAPO: ETON COORD 01
CONTRATTI: le firme pubbliche nuove (modelli, `CalcoliCarte`, `CarteRepository`, parametro carta di `CreaAsync` e
`SalvaAsync`) vanno elencate in CONTRATTI del resoconto: l'unità 21 le usa senza riaprirle.
STATO: main a db54b5d (test 609). In parallelo gira l'unità 20 (solo CSS), a file disgiunti. Docker spento: la
migration non si applica stanotte (`db_*` negati di notte); scrivi nel resoconto come provarla in locale e cosa serve
per la produzione, che lancia l'utente dal SQL Editor di Supabase. Non scrivere in nessun database.
GATE: `mcp__synapse__build` e `mcp__synapse__test` verdi con 609 test o più e nessun test esistente modificato; la
migration riletta da un revisore di sicurezza per RLS e grant. Non compilare in parallelo a un implementer: compila tu a
fine giro.
BUDGET: 5 M tok_eq
RESOCONTO IN: G:\Sviluppo\Eton\.unita\19-carte\handoff\19-carte\resoconto.md
PARTI COMUNI: prima di cominciare, e di nuovo dopo ogni compaction, leggi per intero con Read
C:\Users\Andre!\.claude\architettura-sessioni\cartella-unita.md. La sua sezione «Le parti comuni del
mandato» — la domanda al capo, il lavoro nuovo, la forma del resoconto — vale come scritta in
questo mandato, e non è facoltativa.
