Sei la sessione Esecutore del progetto Eton. Lavori con l'utente presente.

UNITÀ: 25 — La carta sulla spesa ricorrente, copiata nelle occorrenze
CAPO: local_60dd27d5-940a-47dc-9bd1-5ab5e7cc403c

OBIETTIVO: ogni spesa ricorrente dice da quale carta esce (abbonamenti e rate da Mediolanum, la ricarica di Claude da
Hype, e così via), e ogni occorrenza generata porta quella carta, così il saldo di ogni carta scende da solo quando la
spesa ricorrente scatta. Fonte: `handoff/PIANO.md`, DECISIONI del 2026-12-19 («io pensavo di automatizzare il più
possibile considerando che i momenti ripetuti dovrebbero esserci tutti»), e `handoff/CODA.md`.

DECISIONI GIÀ PRESE:
- colonna nuova `recurring_expenses.card_id` (facoltativa, stessa carta dello spazio, non archiviata alla scrittura,
  come il controllo che `expenses.card_id` ha già in `supabase/migrations/20261218000000_carte.sql`); le occorrenze
  generate ricevono la carta della ricorrente al momento in cui nascono. Le occorrenze già esistenti non si toccano:
  le sistema l'unità 27.
- la carta si sceglie nel modulo della spesa ricorrente, con lo stesso aspetto della scelta della carta nel modulo
  della spesa singola. Una ricorrente senza carta si comporta come oggi.
- una ricorrente che fa da fondo (`is_fund`) e le carte-fondo restano come sono: niente carta sulle ricorrenti-fondo
  (lo impedisce anche il vincolo «card_id xor fund_id» delle spese). Le converte la 27.
- carta archiviata: l'occorrenza nasce lo stesso, non si perde nessuna spesa; cosa succede alla carta (nessuna carta,
  o la principale) lo scegli tu e lo scrivi in `DA RATIFICARE`, ma la pagina delle ricorrenti lo deve dire in chiaro
  sulla riga, mai in silenzio.
- nessun cambio a come si conta il mese o il budget.
- in più, una riga: nel rabbocco dei passaggi automatici conta anche un trasferimento di oggi che ha `rule_period`
  ma `rule_id` annullato (regola eliminata e ricreata lo stesso giorno; rilievo E-BH1 dell'unità 24, correzione già
  scritta in `handoff/24-passaggi-ricorrenti/resoconto.md`), con un test che fallisce prima.

PERIMETRO: `Models/RecurringExpense.cs`, `Services/RecurringExpenseRepository.cs`, `Services/CalcoliRicorrenti.cs`,
`Services/CalcoliPassaggi.cs` (solo la riga di E-BH1), `Pages/RicorrenteEdit.razor`, `Pages/Ricorrenti.razor(.css)`,
`Services/LimitiCampi.cs` se serve · test in `Eton.Tests/` · una migration nuova in `supabase/migrations/` ·
`docs/sql/2026-12-19_carta-ricorrenti_in_produzione-supabase.sql` (copia della migration, prima riga: database di
produzione, SQL Editor di Supabase; va lanciato dopo `2026-12-19_passaggi-ricorrenti`) ·
`handoff/25-carta-sulle-ricorrenti/`. Un file fuori elenco che serve davvero va dichiarato in `SCOSTAMENTI`.
NON TOCCARE: `Services/CalcoliSpese.cs`, `Services/CalcoliBudget.cs`, `Services/CalcoliFondo.cs`, le migration già
esistenti, `handoff/PIANO.md`, `handoff/CODA.md`, `docs/sql/2026-12-14_chiave-assistente…`. Non scrivere nel database
di produzione e non chiedere all'utente di lanciare nulla: lo script lo consegna il coordinatore.

GATE: `mcp__synapse__test` verde (oggi 672, più i nuovi: occorrenza che eredita la carta; ricorrente senza carta come
prima; carta archiviata gestita come hai deciso; E-BH1); la migration applicata due volte al Supabase locale (Docker si
accende con `docker desktop start` e si spegne a fine prova con `docker desktop stop`; contenitore
`supabase_db_Eton`; Model Runner è già spento nelle impostazioni, l'errore «dockerInference» non dovrebbe tornare: se
torna, fermati e scrivilo nel resoconto) e uno script di verifica in `handoff/25-carta-sulle-ricorrenti/` coi rifiuti
attesi (carta di un altro spazio, carta archiviata, carta su una ricorrente-fondo), anche col ruolo dell'utente, tutte
le righe «ok». §7 alla sessione con l'utente: l'app locale punta al Supabase di produzione, quindi niente prova nel
browser che scriva dati; scrivi i punti da provare in `SCOSTAMENTI` come NON VERIFICABILE.
RESOCONTO IN: G:\Sviluppo\Eton\handoff\25-carta-sulle-ricorrenti\resoconto.md
PARTI COMUNI: leggi per intero con Read C:\Users\Andre!\.claude\architettura-sessioni\cartella-unita.md, sezione «Le
parti comuni del mandato».

Chiudi chat e resoconto con `COMPLETATO <hash>` o `ASPETTA L'UTENTE: <cosa>`, e manda la stessa riga con SendMessage al
`CAPO:`.
