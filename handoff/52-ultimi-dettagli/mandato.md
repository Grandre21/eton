UNITÀ: 52 — Ultimi dettagli di carte, elementi e recensioni
CAPO: COORIDNATORE ETON

OBIETTIVO: chiudere gli ultimi difetti trovati riprovando l'app nel browser. Parole dell'utente (2026-12-21, chat): «voglio che
finiamo di sistemare i problemi che ci sono sul progetto».

FONTE: `handoff/prove-app-2026-12-22.md`, M13-M18, in fondo.

COSA DEVE ESSERE VERO:
- M13: a parità di giorno i movimenti di una carta, di un fondo e del registro mostrano prima gli ultimi inseriti (`CreatedAt`, poi `Id`
  per avere un ordine fisso). La causa è l'ordine per `Id` casuale, `Services/CalcoliCarte.cs:364`, `Services/CalcoliFondo.cs:61`,
  `Services/ExpenseRepository.cs:111-194`. Se una lettura è a pagine, l'ordine resta stabile fra una pagina e l'altra. Un movimento senza
  data d'inserimento non fa fallire niente. Cambia anche le letture dal database solo se serve a ciò che si vede.
- M14: la conferma di «Elimina» di un elemento dice che spariscono anche le sue recensioni, quando ne ha; senza recensioni non lo dice.
- M15: il cursore «Voto» raggiunto con la tastiera ha lo stesso contorno visibile degli altri controlli.
- M16: dopo «Salva recensione» riuscito il fuoco va alla conferma, come negli altri salvataggi.
- M17: saputo che l'elemento non c'è più, resta un solo messaggio, quello giusto, e i pulsanti che non possono più riuscire si spengono.
- M18: la pagina di una collezione si apre col fuoco sul titolo, come le altre; trova perché lì non succede.

PERIMETRO: `Services/CalcoliCarte.cs`, `Services/CalcoliFondo.cs`, `Services/CalcoliBudget.cs`, `Services/CalcoliRicorrenti.cs`,
`Services/ExpenseRepository.cs`, `Pages/ItemEdit.razor*`, `Pages/Collection*.razor*`, `Shared/RecensioniElemento.razor*`,
`Shared/PaginaEditor.cs`, la regola di `.voto-input` nel suo foglio di stile · test in `Eton.Tests/` · `handoff/52-ultimi-dettagli/`. Un file fuori elenco
che serve davvero va dichiarato in `SCOSTAMENTI`.
NON TOCCARE: tutto il resto; in particolare `supabase/`, `docs/`, `Program.cs`, `handoff/direzione-visiva/`, `handoff/PIANO.md`,
`handoff/CODA.md`. Nessuna dipendenza, nessuna migration, nessuna direzione grafica nuova. Non scrivere nel database di produzione.

STATO: unità 30-51 unite su main, test verdi.

GATE: `mcp__synapse__test` verde. La build la lancia solo la tua sessione, non gli implementer. §7: lo fa il capo nel
browser subito dopo, sul database locale; i punti da provare in `SCOSTAMENTI` come NON VERIFICABILE.
BUDGET: 400 k tok_eq
RESOCONTO IN: G:\Sviluppo\Eton\.unita\52-ultimi-dettagli\handoff\52-ultimi-dettagli\resoconto.md
PARTI COMUNI: prima di cominciare, e di nuovo dopo ogni compaction, leggi per intero con Read
C:\Users\Andre!\.claude\architettura-sessioni\cartella-unita.md. La sua sezione «Le parti comuni del
mandato» — la domanda al capo, il lavoro nuovo, la forma del resoconto — vale come scritta in
questo mandato, e non è facoltativa.
