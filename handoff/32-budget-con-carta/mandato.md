UNITÀ: 32 — Un budget può essere collegato a una carta
CAPO: COORIDNATORE ETON

OBIETTIVO: l'utente usa un budget per i pranzi di lavoro che paga sempre con Satispay. Vuole collegare il budget alla
carta, così una spesa segnata nel budget scala anche il saldo della carta. Parole dell'utente (2026-12-21, chat):
«nelle carte e budget, il budget potrebbe essere connesso a una carta, ad esempio del mio satispay io uso il budget per
i pranzi di lavoro quindi quando segno una spesa nel budget deve allineare anche la carta».

COSA DEVE ESSERE VERO:
- Un budget ha una carta facoltativa («Pagato di solito con»: nessuna, il default, oppure una carta o sezione
  spendibile dello stesso spazio). Si sceglie creando o modificando il budget.
- Quando si segna una spesa dal budget (il comando di segna sul budget nella pagina «Carte e budget») il pannello
  della spesa si apre con la carta del budget già scelta in «pagata con». Quando nel pannello si sceglie la categoria
  di un budget che ha una carta, e l'utente non ha ancora toccato «pagata con», la carta si preseleziona; se l'ha già
  scelta a mano, non si cambia. Scrivi in `DA RATIFICARE` la regola esatta.
- La spesa salvata prende quella carta, quindi il saldo della carta scende come per ogni spesa con carta; gli
  spiccioli (unità 28) funzionano come sempre.
- La scheda del budget mostra la carta collegata in chiaro (per esempio «con Satispay»).
- Se la carta collegata viene archiviata o eliminata (unità 31), il budget resta valido e torna «nessuna carta» (o la
  mostra come non più disponibile): niente errori.
- Testi e aspetto seguono `docs/direzione-visiva-area-spese.md`.

PERIMETRO: `Models/CategoryBudget.cs`, `Services/BudgetRepository.cs`, `Services/CalcoliBudget.cs` (solo un calcolo puro
«carta del budget per categoria», senza cambiare i totali), `Pages/Budget.razor`, `Pages/BudgetEdit.razor`,
`Shared/PannelloSpesa.razor`, `Shared/SegnaSpesa.cs`, `Services/LimitiCampi.cs` se serve · test in `Eton.Tests/` · una
migration nuova in `supabase/migrations/` con timestamp `20261221200000` (colonna `card_id` su `category_budgets`, chiave
esterna `on delete set null`, vincolo che la carta sia dello stesso spazio) ·
`docs/sql/2026-12-21_budget-con-carta_in_produzione-supabase.sql` (copia della migration, prima riga: database di
produzione, SQL Editor di Supabase, da lanciare PRIMA di pubblicare l'app nuova, con in testa il controllo dei
prerequisiti) · uno script di verifica in `handoff/32-budget-con-carta/` · `handoff/32-budget-con-carta/`. Un file
fuori elenco che serve davvero va dichiarato in `SCOSTAMENTI`.
NON TOCCARE: `Services/CalcoliSpese.cs`, `Services/CalcoliFondo.cs`, i totali di `Services/CalcoliBudget.cs`, le
migration già esistenti, `docs/sql/2026-12-14_chiave-assistente…`, `handoff/PIANO.md`, `handoff/CODA.md`. Non scrivere
nel database di produzione e non chiedere all'utente di lanciare nulla.

STATO: unità 30 (segna dalla carta) e 31 (carte archiviate) unite su main prima del tuo lancio: resoconti in
`handoff/30-segna-dalla-carta/` e `handoff/31-carte-archiviate/`.

GATE: `mcp__synapse__test` verde (il numero che lascia la 31, più i nuovi: carta del budget per categoria; budget senza
carta; carta archiviata). Sul Supabase locale, se `docker exec supabase_db_Eton psql -U postgres -c "select 1"` risponde:
migration due volte e verifica coi rifiuti attesi (carta di un altro spazio), anche col ruolo dell'utente, tutte «ok».
Se Docker non risponde, non accenderlo e non riavviarlo: scrivi in `SCOSTAMENTI` «prove SQL locali non fatte: Docker
spento». §7 alla sessione con l'utente: punti in `SCOSTAMENTI` come NON VERIFICABILE. Build: solo la tua sessione, non
gli implementer. | BUDGET: 4 M tok_eq
RESOCONTO IN: G:\Sviluppo\Eton\.unita\32-budget-con-carta\handoff\32-budget-con-carta\resoconto.md
PARTI COMUNI: prima di cominciare, e di nuovo dopo ogni compaction, leggi per intero con Read
C:\Users\Andre!\.claude\architettura-sessioni\cartella-unita.md. La sua sezione «Le parti comuni del
mandato» — la domanda al capo, il lavoro nuovo, la forma del resoconto — vale come scritta in
questo mandato, e non è facoltativa.
