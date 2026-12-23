UNITÀ: 65 — L'intervista iniziale
CAPO: local_60dd27d5-940a-47dc-9bd1-5ab5e7cc403c (coordinatore di Eton)

OBIETTIVO: chi entra la prima volta parte da tre domande invece che da un'app vuota. Parole dell'utente (2026-12-22, chat): «metterei delle
procedure guidate e interviste iniziali per creare una situazione di partenza».

COSA DEVE ESSERE VERO:
1. L'intervista è quella del §5 della guida, passo per passo, con la sua cornice: domanda col fuoco, «2 di 3», «Avanti», «Indietro», «Salta», «Basta
   così», X; indietro del telefono ed Esc non perdono niente.
2. Ogni risposta completa si salva subito come dato vero, una volta sola anche con un doppio tocco, tornando indietro o riprendendo. «Quello che
   ho capito» la mostra e la corregge senza crearne una seconda.
3. «Questo mese è già uscito?» non lascia sparire una voce in silenzio.
4. «Ecco da dove parti» usa la stessa cifra e sottrazione della Home.
5. Chi si ferma trova in Home un invito solo, che riprende dal punto giusto. Il punto resta sul dispositivo, si cancella con «Esci» e non passa da
   un account a un altro. Chi ha già dei dati non si vede comparire l'intervista: al più l'invito chiudibile.
6. Sostituisce i primi passi di oggi: niente due partenze guidate insieme.
7. La cornice è un componente a sé, che la 66 riusa così com'è. L'informativa cita ciò che resta in questo browser.
   Lo stipendio detto nell'intervista nasce con la carta («Arriva su …») e alza il saldo: oggi `Services/PrimiPassi.cs:93` lo crea senza carta e
   `Shared/PannelloPrimiPassi.razor:137` dice che le entrate non cambiano il saldo. Testo e comportamento si cambiano insieme.

8. Commit a sé, difetti lievi dalla prova del 23/12: in un elemento di una collezione senza campi manca lo spazio in «ancora campi.Aggiungine.»; dopo
   un'eliminazione fallita (nota, elemento, collezione, spazio) il fuoco va su `body` e nell'elemento resta il vecchio «Salvato.»; la conferma
   della collezione non dice «Non si può annullare». Per questo sono tuoi `Pages/NoteEdit.razor`, `ItemEdit.razor`, `CollectionEdit.razor`, `SpaceDetail.razor`.

PERIMETRO: componenti nuovi, `Pages/Home*` (solo l'invito), `Shared/*PrimiPassi*`, `Services/PrimiPassi.cs`, `Pages/Privacy.razor`, instradamento e
`Layout/` se servono, `Eton.Tests/`, `handoff/65-intervista/`.
CONTRATTI: calcoli della 62; Home della 63; ciò che si mette da parte della 64. Firme nei loro resoconti. Le due voci del passo 4 della guida («ti
aiuti anche con…») le collega la 66: qui il passo non promette ciò che non c'è ancora.
NON TOCCARE: `supabase/`, `docs/`, `storico/`, `handoff/PIANO.md`, `handoff/CODA.md`, `Services/MarkdownRenderer.cs`. Nessuna migration, nessuna dipendenza.
Un file fuori elenco che serve davvero va dichiarato in `SCOSTAMENTI`.
GUIDA: `docs/direzione-visiva.md`, da leggere per intero, e `docs/direzione-visiva.html`, la pagina approvata: se differiscono valgono i valori
della pagina. Tono dei testi §7, divieti §8, tastiera §6. Tutto si legge in Luce, Sera e Colori.
STATO (2026-12-23): 59-64 unite in main in locale (test 1222 verdi); 63 e 64 sono in prova nel browser e possono ricevere piccole correzioni in
`Pages/Home*`, `Shared/PannelloSpesa*`, `Shared/AvvisoSegna*`, `Pages/Budget*`: lì tocca solo l'invito. Lavori in un worktree tuo, sul tuo branch; committi
lì, solo i tuoi file. **Nessun push, nessuna unione in
main**: le fa il capo.

PROVA NEL BROWSER: la fa il capo con l'app di prova. Non avviare Docker né l'app. In `SCOSTAMENTI` l'elenco esatto dei passi col
risultato atteso, a 390 e 1280 px, nei tre aspetti.
GATE: `mcp__synapse__test` verde sul tuo worktree. La build la lancia solo la tua sessione, non gli implementer.
BUDGET: 0,6 M tok_eq
RESOCONTO IN: `handoff/65-intervista/resoconto.md` nel tuo worktree, committato; il testo di chiusura anche con SendMessage al CAPO.
PARTI COMUNI: prima di cominciare, e di nuovo dopo ogni compaction, leggi per intero con Read
C:\Users\Andre!\.claude\architettura-sessioni\cartella-unita.md. La sua sezione «Le parti comuni del
mandato» — la domanda al capo, il lavoro nuovo, la forma del resoconto — vale come scritta in
questo mandato, e non è facoltativa.
