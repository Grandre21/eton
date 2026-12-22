UNITÀ: 55 — Archiviare una carta con dei soldi dentro
CAPO: COORIDNATORE ETON

OBIETTIVO: chiudere gli ultimi tre difetti di testo e di stile del giro finale. Parole dell'utente (2026-12-21, chat): «voglio che
finiamo di sistemare i problemi che ci sono sul progetto».

FONTE: `handoff/prove-app-2026-12-22.md`, M25-M27, in fondo.

COSA DEVE ESSERE VERO:
- M25: prima di archiviare una carta, un salvadanaio o un investimento con un saldo diverso da zero, il pannello «Gestisci» dice che
  quella somma non si conta più nel saldo totale finché resta archiviato, e quant'è, nel formato degli importi già in uso; dove si può,
  suggerisce di trasferirla prima. Con saldo zero, riattivando, o con l'archiviazione bloccata non compare. Il calcolo del saldo non
  cambia: che un archiviato non conti è voluto. Per un investimento si usa la cifra che oggi entra davvero nel totale: verificala nel
  codice, non dedurla. C'è già il parametro `Avvisi` del pannello: guarda se basta.
- M26: la conferma di eliminazione dice, se c'è almeno un passaggio automatico da o verso quella voce, che sparisce anche quello
  (singolare e plurale). Verifica nel codice e nella migration che cosa succede davvero ai passaggi: la frase dice il vero.
- M27: in `Shared/VotoInput.razor` il pulsante «Nessun voto» disabilitato si vede spento come gli altri controlli disabilitati (oggi
  resta blu acceso, opacità 1, cursore a mano). Regola riservata al componente, coi valori già in uso per i disabilitati; acceso e
  attivo resta com'è.

PERIMETRO: `Shared/PannelloCarta.razor*`, `Shared/VotoInput.razor*`, `Pages/Budget.razor`, `Services/CalcoliCarte.cs`,
`Services/CalcoliPassaggi.cs` · test in `Eton.Tests/` · `handoff/55-archivia-con-soldi/`. Un file fuori elenco che serve davvero va
dichiarato in `SCOSTAMENTI`.
NON TOCCARE: tutto il resto; in particolare `wwwroot/`, `supabase/`, `docs/`, `Program.cs`, `handoff/direzione-visiva/`,
`handoff/PIANO.md`, `handoff/CODA.md`. Nessuna dipendenza, nessuna migration, nessuna direzione grafica. Non scrivere nel database di
produzione.

STATO: unità 30-54 unite su main, test verdi.

GATE: `mcp__synapse__test` verde. La build la lancia solo la tua sessione, non gli implementer. §7: lo fa il capo nel
browser subito dopo, sul database locale; i punti da provare in `SCOSTAMENTI` come NON VERIFICABILE.
BUDGET: 200 k tok_eq
RESOCONTO IN: G:\Sviluppo\Eton\.unita\55-archivia-con-soldi\handoff\55-archivia-con-soldi\resoconto.md
PARTI COMUNI: prima di cominciare, e di nuovo dopo ogni compaction, leggi per intero con Read
C:\Users\Andre!\.claude\architettura-sessioni\cartella-unita.md. La sua sezione «Le parti comuni del
mandato» — la domanda al capo, il lavoro nuovo, la forma del resoconto — vale come scritta in
questo mandato, e non è facoltativa.
