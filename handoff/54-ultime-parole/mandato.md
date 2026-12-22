UNITÀ: 54 — Ultime parole sbagliate
CAPO: COORIDNATORE ETON

OBIETTIVO: chiudere le ultime minuzie trovate nel giro finale. Parole dell'utente (2026-12-21, chat): «voglio che
finiamo di sistemare i problemi che ci sono sul progetto».

FONTE: `handoff/prove-app-2026-12-22.md`, M21-M24 e le tre osservazioni in «Riprova di M13-M18», in fondo.

COSA DEVE ESSERE VERO:
- M21: ogni avviso di nome già usato, anche dal pannello di una carta vera, nomina il tipo di chi ha già quel nome: carta, salvadanaio o
  investimento. Corregge un vincolo sbagliato del mandato 53.
- M22: l'etichetta accanto al nome dice «archiviato» per salvadanaio e investimento (`Pages/Budget.razor`, circa riga 600).
- M23: «puoi averla salvata tu»; controlla le frasi gemelle di nota, collezione ed elemento.
- M24: eliminando un salvadanaio o un investimento non si parla di sue sezioni; un passaggio fermo perché l'arrivo o la partenza è un
  salvadanaio o un investimento archiviato lo chiama col suo nome.
- «Pagina non trovata.» ha un collegamento per tornare alla Home, con lo stile dei collegamenti già usati nei casi simili.
- Elemento eliminato altrove: anche il cursore del voto si spegne; commento e appunti restano leggibili e copiabili.
- La conferma di eliminazione di un elemento senza recensioni dice «Non si può annullare.».
- Per le carte vere le altre frasi non cambiano.

PERIMETRO: `Shared/PannelloCarta.razor*`, `Shared/SchedaCarta.razor*`, `Shared/RecensioniElemento.razor`, `Shared/VotoInput.razor`,
`Pages/Budget.razor`, `Pages/ItemEdit.razor`, `Pages/NoteEdit.razor`, `Pages/CollectionEdit.razor`, `App.razor`, `Services/CalcoliCarte.cs`,
`Services/CalcoliPassaggi.cs`, `Services/LimitiCampi.cs` · test in `Eton.Tests/` · `handoff/54-ultime-parole/`. Un file fuori elenco che serve davvero
va dichiarato in `SCOSTAMENTI`.
NON TOCCARE: tutto il resto; in particolare `wwwroot/`, `supabase/`, `docs/`, `Program.cs`, `handoff/direzione-visiva/`,
`handoff/PIANO.md`, `handoff/CODA.md`. Nessuna dipendenza, nessuna migration, nessuna direzione grafica. Non scrivere nel database di
produzione.

STATO: unità 30-53 unite su main, test verdi.

GATE: `mcp__synapse__test` verde. La build la lancia solo la tua sessione, non gli implementer. §7: lo fa il capo nel
browser subito dopo, sul database locale; i punti da provare in `SCOSTAMENTI` come NON VERIFICABILE.
BUDGET: 200 k tok_eq
RESOCONTO IN: G:\Sviluppo\Eton\.unita\54-ultime-parole\handoff\54-ultime-parole\resoconto.md
PARTI COMUNI: prima di cominciare, e di nuovo dopo ogni compaction, leggi per intero con Read
C:\Users\Andre!\.claude\architettura-sessioni\cartella-unita.md. La sua sezione «Le parti comuni del
mandato» — la domanda al capo, il lavoro nuovo, la forma del resoconto — vale come scritta in
questo mandato, e non è facoltativa.
