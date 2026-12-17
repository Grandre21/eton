Sei la sessione Esecutore del progetto Eton. Lavori senza l'utente (/autonomo fino alle 22:00 del 2026-12-17): non gli parli; un dubbio che il mandato non scioglie va al capo (domanda al capo), una scelta reversibile la prendi tu e la scrivi in DA RATIFICARE.

UNITÀ: 17 — Pulizia dell'area spese dopo le unità 15 e 16 (nessun cambio di comportamento)

OBIETTIVO: il 2026-12-17 l'utente ha chiesto in chat «fai tutto cio che ce da fare». Le unità 15 e 16 hanno lasciato in
FUORI SCOPE ripetizioni che il loro perimetro non permetteva di togliere (resoconti in
`handoff/15-budget-e-fondi/resoconto.md` e `handoff/16-registro-schede/resoconto.md`, sezioni FUORI SCOPE e ADJUDICA).
Toglile, senza che nulla cambi per chi usa l'app:
1. La regola del rimasto (positivo, zero, negativo → classe CSS) esiste in tre copie: Budget, Ricorrenti, Home. Un posto
   solo, usato da tutte e tre.
2. L'icona d'avviso SVG scritta in linea in Budget e Home: usa `Icona Nome="avviso"` come fa Ricorrenti.
3. La quota mensile di una ricorrente è ricopiata in `SezioniRicorrenti` da un metodo privato di `CalcoliRicorrenti`:
   rendi riusabile quello e togli la copia.
4. `CalcoliBudget.UltimeSpese` ripete la condizione di `CalcoliSpese.ContaNelMese` (privata): rendila riusabile
   (`internal` basta) e togli la copia.
5. La rilettura in coda (rileggiAncora, RileggiMese, OnAfterRenderAsync) è copiata uguale in `Pages/Spese.razor` e
   `Pages/Budget.razor`: portala in `Shared/PaginaRegistro.cs`; nello stesso giro chiudi il residuo BH2-3 dell'unità 15
   (con una rilettura in volo, un cambio di spazio scartato lascia per un giro i dati del vecchio spazio): la nota di
   memoria aperta è `budget-con-una-rilettura-in-volo-un-camb-41845a7f`, da ritirare a correzione fatta.
6. `CalcoliRegistro.Iniziale` va in `Services/CategorieSpesa.cs`.
Ogni voce che non si chiude senza cambiare un comportamento visibile o una regola di calcolo si lascia, e va in FUORI
SCOPE col perché.

SPECIFICA-UI: nessuna (nessun cambio visibile). Se un cambio di markup altera la resa, è un difetto.

PERIMETRO: `Pages/Budget.razor`, `Pages/Ricorrenti.razor`, `Pages/Home.razor`, `Pages/Spese.razor` e i loro fogli di
stile · `Shared/PaginaRegistro.cs`, `Shared/Icona.razor` · `Services/CalcoliRicorrenti.cs`, `Services/SezioniRicorrenti.cs`,
`Services/CalcoliBudget.cs`, `Services/CalcoliSpese.cs` (solo visibilità di `ContaNelMese`, il corpo non cambia),
`Services/CalcoliRegistro.cs`, `Services/CategorieSpesa.cs` · `wwwroot/css/app.css` · i test · `.synapse/memory/` ·
`handoff/17-pulizia-spese/`.
NON TOCCARE: `supabase/`, il corpo delle regole di calcolo, `handoff/PIANO.md`, `handoff/CODA.md`. Nessuna dipendenza
nuova. I test esistenti non si cambiano se non per seguire uno spostamento di nome.

CAPO: ETON COORD 01
CONTRATTI: nessuno nuovo; quelli delle unità 15 e 16 restano validi, e se un nome cambia lo scrivi in CONTRATTI.
STATO: main dopo l'unione dell'unità 16 (test 608 su main). Nessuna migration. Docker spento e non serve.
GATE: `mcp__synapse__build` e `mcp__synapse__test` verdi con lo stesso numero di test o più; §7 alla sessione con
l'utente insieme a quello delle unità 15 e 16. Non compilare in parallelo a un implementer: compila tu a fine giro. |
BUDGET: 3 M tok_eq
RESOCONTO IN: G:\Sviluppo\Eton\.unita\17-pulizia-spese\handoff\17-pulizia-spese\resoconto.md
PARTI COMUNI: prima di cominciare, e di nuovo dopo ogni compaction, leggi per intero con Read
C:\Users\Andre!\.claude\architettura-sessioni\cartella-unita.md. La sua sezione «Le parti comuni del
mandato» — la domanda al capo, il lavoro nuovo, la forma del resoconto — vale come scritta in
questo mandato, e non è facoltativa.
