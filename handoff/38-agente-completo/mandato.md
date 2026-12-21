UNITÀ: 38 — L'agente IA completa la configurazione e rispetta la carta del budget
CAPO: COORIDNATORE ETON

OBIETTIVO: chi installa Eton può dire al proprio agente «prepara tutto» e l'agente ci riesce anche per salvadanai e
passaggi automatici; e una spesa segnata dall'agente aggiorna la carta giusta come farebbe l'app. Parole dell'utente
(2026-12-21, chat): «sarebbe molto utile per le persone che lo scaricano inizialmente dicono all'agente di fare tutte le
configurazioni»; «quando segno una spesa nel budget deve allineare anche la carta». Un controllo di copertura ha trovato
che oggi queste due cose mancano.

COSA DEVE ESSERE VERO:
- `agent_add_movement` con `p_card_id` nullo, per una spesa: vale la stessa precedenza del pannello (carta del budget in
  corso della categoria, poi carta principale, poi nessuna), e la risposta dice quale carta è stata usata. Resta un modo
  esplicito di dire «contanti o altro». Un'entrata si comporta come nell'app. La firma dell'unità 35 può crescere solo
  con parametri facoltativi in coda.
- Due funzioni nuove, permesso `configurazione`, stesse regole delle altre `agent_create_*` (chiave, registro, tetto
  giornaliero comune, «già presente», messaggi, rifiuto come risposta riuscita): creare un salvadanaio (sezione di una
  carta, con saldo iniziale) e creare un passaggio automatico fra carte o salvadanai, con gli stessi vincoli dell'app.
- `agent_create_recurring`: le stesse cadenze che offre l'app, con quella mensile come valore di partenza.
- `agent_context` elenca salvadanai e passaggi (nomi e identificativi, MAI saldi né importi).
- Fuori, dichiarati nelle istruzioni all'agente: investimenti, spiccioli, trasferimenti singoli, modifiche,
  cancellazioni, archiviazioni. L'agente per quelli rimanda all'app.
- `wwwroot/agente/istruzioni.md` descrive tutto questo, con una traccia per la prima configurazione: quali domande fare,
  in che ordine, e il riepilogo da far approvare prima di creare.

COME: la migration `supabase/migrations/20261221900000_api_agente.sql` e lo script
`docs/sql/2026-12-21_api-agente_in_produzione-supabase.sql` NON sono mai stati lanciati da nessuna parte che resti:
si modificano sul posto e restano identici fra loro (c'è già un test), così l'utente lancia un solo script. Tutte le
altre migration non si toccano.

PERIMETRO: quei due file · `wwwroot/agente/istruzioni.md` · `Services/IstruzioniAgente.cs`, `Models/ChiaveAgente.cs` (solo
i testi dei permessi) · test in `Eton.Tests/` · `handoff/35-api-agente/verifica-api-agente.sql` (prove nuove aggiunte lì)
· `handoff/38-agente-completo/`. Un file fuori elenco che serve davvero va dichiarato in `SCOSTAMENTI`.
NON TOCCARE: le altre migration, `Pages/`, `Shared/`, `handoff/PIANO.md`, `handoff/CODA.md`. Non scrivere nel database
di produzione, non generare chiavi vere, non accendere Docker.

CONTRATTI: `CONTRATTI` di `handoff/35-api-agente/resoconto.md`; quelli che consuma `Services/ChiaviAgenteRepository.cs`
non cambiano.
STATO: unità 30-37 unite su main prima del tuo lancio, 824 test verdi. La 35 ha provato l'SQL su un Postgres locale usa e
getta coi programmi già installati su questo PC (SCOSTAMENTI del suo resoconto): puoi fare lo stesso, anche per le
prove di simultaneità, e fermarlo alla fine.

GATE: `mcp__synapse__test` verde (824 più i nuovi). La build la lancia solo la tua sessione, non gli implementer.
`threat-hunter` è dovuto. §7 alla sessione con l'utente, in `SCOSTAMENTI` come NON VERIFICABILE. | BUDGET: 3 M tok_eq
RESOCONTO IN: G:\Sviluppo\Eton\.unita\38-agente-completo\handoff\38-agente-completo\resoconto.md
PARTI COMUNI: prima di cominciare, e di nuovo dopo ogni compaction, leggi per intero con Read
C:\Users\Andre!\.claude\architettura-sessioni\cartella-unita.md. La sua sezione «Le parti comuni del
mandato» — la domanda al capo, il lavoro nuovo, la forma del resoconto — vale come scritta in
questo mandato, e non è facoltativa.
