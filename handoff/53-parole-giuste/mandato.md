UNITÀ: 53 — I pulsanti e gli avvisi chiamano le cose col loro nome
CAPO: COORIDNATORE ETON

OBIETTIVO: chiudere due testi imprecisi trovati riprovando l'app. Parole dell'utente (2026-12-21, chat): «voglio che
finiamo di sistemare i problemi che ci sono sul progetto»; il suo obiettivo sulla grafica è «semplificare l'utilizzo lato user».

FONTE: `handoff/prove-app-2026-12-22.md`, M19 e M20, in fondo.

COSA DEVE ESSERE VERO:
- M19: nel conflitto di una recensione l'avviso nomina il pulsante che c'è davvero, «Salva recensione».
- M20: nel pannello di un salvadanaio e di un investimento, pulsanti, conferme e avvisi (archivia, riattiva, elimina, nome già usato)
  dicono «salvadanaio» e «investimento», con articoli e accordi giusti, e non «carta». Per le carte vere non cambia una parola. Riusa la
  parola del tipo se nel codice c'è già. Una frase che parla davvero di un'altra carta resta com'è. Niente frasi nuove né accorciate.

PERIMETRO: `Shared/RecensioniElemento.razor`, `Shared/PannelloCarta.razor*`, `Shared/SchedaCarta.razor*`, `Services/CalcoliCarte.cs` ·
test in `Eton.Tests/` · `handoff/53-parole-giuste/`. Un file fuori elenco che serve davvero va dichiarato in `SCOSTAMENTI`.
NON TOCCARE: tutto il resto; in particolare `wwwroot/`, `supabase/`, `docs/`, `Program.cs`, `handoff/direzione-visiva/`,
`handoff/PIANO.md`, `handoff/CODA.md`. Nessuna dipendenza, nessuna migration, nessuna direzione grafica. Non scrivere nel database di
produzione.

STATO: unità 30-52 unite su main, test verdi.

GATE: `mcp__synapse__test` verde. La build la lancia solo la tua sessione, non gli implementer. §7: lo fa il capo nel
browser subito dopo, sul database locale; i punti da provare in `SCOSTAMENTI` come NON VERIFICABILE.
BUDGET: 200 k tok_eq
RESOCONTO IN: G:\Sviluppo\Eton\.unita\53-parole-giuste\handoff\53-parole-giuste\resoconto.md
PARTI COMUNI: prima di cominciare, e di nuovo dopo ogni compaction, leggi per intero con Read
C:\Users\Andre!\.claude\architettura-sessioni\cartella-unita.md. La sua sezione «Le parti comuni del
mandato» — la domanda al capo, il lavoro nuovo, la forma del resoconto — vale come scritta in
questo mandato, e non è facoltativa.
