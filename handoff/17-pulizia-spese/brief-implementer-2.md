BRIEF B — Pagine, PaginaRegistro e CSS (unità 17, pulizia senza cambio di comportamento, più la chiusura del residuo BH2-3)
Worktree: G:\Sviluppo\Eton\.unita\17-pulizia-spese (tutti i path sono relativi a questa radice)
PROGETTO: nessuno (nessun CLAUDE.md di progetto; convenzioni: commenti e nomi in italiano, come nei file vicini)
SPECIFICA-UI: guida approvata il 2026-12-17 | docs/direzione-visiva-area-spese.md — nessun valore cambia: la resa deve restare identica (icona d'avviso 16×16, tratto 2, colore var(--errore), stesse classi del rimasto).
WCAG: 2.1 AA (nessun cambio: l'icona resta aria-hidden, il testo accanto resta).

Contesto: un secondo implementer, in parallelo, scrive in Services/ i nomi che qui usi (non toccare Services/ né i test):
- `CalcoliBudget.ClasseRimasto(decimal rimasto)` → string? ("neg" | "zero" | null), stessa espressione delle copie di oggi;
- `CategorieSpesa.Iniziale(string? categoria)` → string, spostato da CalcoliRegistro.Iniziale.

FILE DA TOCCARE (solo questi): Shared/PaginaRegistro.cs, Pages/Spese.razor, Pages/Budget.razor, Pages/Home.razor, Pages/Ricorrenti.razor, wwwroot/css/app.css.

1. Classe del rimasto, un posto solo
   - Pages/Budget.razor:261 togli `private static string? ClasseRimasto(...)`; le chiamate (:84, :148, :345) diventano `CalcoliBudget.ClasseRimasto(...)`.
   - Pages/Ricorrenti.razor:114 idem; la chiamata :136 → `CalcoliBudget.ClasseRimasto(stato.Rimasto)`.
   - Pages/Home.razor:194 `@(stato!.Rimasto < 0 ? "neg" : stato.Rimasto == 0 ? "zero" : null)` → `@CalcoliBudget.ClasseRimasto(stato!.Rimasto)`. Il markup prodotto resta identico.

2. Icona d'avviso
   - Pages/Budget.razor:180 e Pages/Home.razor:200: l'`<svg …>…</svg>` in linea diventa `<Icona Nome="avviso" />` (come Pages/Ricorrenti.razor:140).
   - Differenza da neutralizzare: Shared/Icona.razor:14 disegna con stroke-width="1.75", l'SVG in linea aveva "2". In wwwroot/css/app.css:3085 aggiungi `stroke-width: 2;` alla regola `.avvertenza svg { … }` (la proprietà CSS vince sull'attributo di presentazione), con un commento breve sul perché. Le dimensioni restano quelle di `.avvertenza svg` (16px), che ha specificità maggiore di `.icona-svg` (app.css:801). Non toccare altre regole: in Ricorrenti l'icona sta in `.sotto-soglia`, non in `.avvertenza`, e non cambia.

3. Iniziale: Pages/Ricorrenti.razor:126 e Pages/Spese.razor:255 e :657 → `CategorieSpesa.Iniziale(...)`.

4. Rilettura in coda in Shared/PaginaRegistro.cs (oggi copiata uguale in Pages/Spese.razor:426-433, :455-458, :465-491, :501 e Pages/Budget.razor:242-245, :264, :378-400, :405-426).
   In PaginaRegistro aggiungi (nomi generici: la classe base serve anche Note e Collezioni, e Pages/SpeseTabella.razor ha già un suo `rileggo` e un suo `Rileggi(VistaTabella)` che non devono collidere):
     protected bool rileggendo;          // ex rileggoMese: vero mentre una rilettura chiesta dalla pagina è in volo
     private bool rileggiAncora;
     protected async Task RileggiInCoda()  // corpo identico a Budget.razor:405-426, con rileggendo al posto di rileggoMese
     protected async Task RileggiERidisegna()  // var rilettura = RileggiInCoda(); StateHasChanged(); await rilettura; StateHasChanged();
     protected override async Task OnAfterRenderAsync(bool firstRender)
         { if (rileggiAncora && caricato && !rileggendo) await RileggiERidisegna(); }
   Porta in PaginaRegistro i commenti che spiegano il perché (Spese.razor:461-464, :469-471, :382-384, :453-454): sono il perché della coda, non si perdono.
   In SuCambioSpazio (PaginaRegistro.cs:178-213) la guardia `rileggendo` diventa della base: le prime righe diventano
     if (inCaricamento || rileggendo || ScartaCambioSpazio())
     {
         // BH2-3: il giro in volo rilegge da sé lo spazio nuovo (v. il ciclo di Carica), ma fino ad allora a schermo
         // resterebbero i dati del vecchio spazio sotto il nome del nuovo: si mostra il caricamento.
         if (inCaricamento && caricato && Spazi.Attivo is { } nuovo && nuovo.Id != spazioMostrato)
         {
             PrimaDiRicaricare();
             caricato = false;
             StateHasChanged();
         }
         return;
     }
     if (Spazi.Attivo?.Id == spazioMostrato) return;
     … resto invariato.
   Il ciclo di Carica (PaginaRegistro.cs:89-104) garantisce già il giro sullo spazio nuovo e il `finally` rimette caricato = true: non toccarlo.
   Aggiorna il summary della classe e quelli di ScartaCambioSpazio/PrimaDiRicaricare (oggi dicono «Solo Spese la usa»: ScartaCambioSpazio ora lo usa solo SpeseTabella, PrimaDiRicaricare Spese).
   - Pages/Budget.razor: togli rileggoMese, rileggiAncora, ScartaCambioSpazio, OnAfterRenderAsync, RileggiMese. `rileggoMese` → `rileggendo` ovunque (markup e MeseCambiato); `RileggiMese()` → `RileggiInCoda()` in Riprova, MesePrecedente, MeseSuccessivo; SuSegnata: dopo il controllo sullo spazio, `await RileggiERidisegna();`. Aggiorna i commenti che citano i nomi vecchi.
   - Pages/Spese.razor: stesso trattamento. OnAfterRenderAsync resta (apertura dal budget e fuoco), ma il blocco finale :426-433 diventa `await base.OnAfterRenderAsync(firstRender);` in coda al metodo, nello stesso punto. SuSegnata: le ultime righe :453-458 diventano `await RileggiERidisegna();`. Riprova e ScegliMese → `RileggiInCoda()`. Il commento lungo sopra ScartaCambioSpazio (:493-500) va riscritto, non tolto: Pages/SpeseTabella.razor:327 rimanda a «il commento sopra ScartaCambioSpazio» in Spese.razor (file che non tocchi). Lascialo in Spese.razor, sopra PrimaDiRicaricare, aprendolo con «ScartaCambioSpazio: …» e dicendo che la guardia della rilettura (rileggendo) ora sta in Shared/PaginaRegistro.cs, con la convenzione per chi aggiunge un percorso che fa un await prima di Carica().
   Nessun cambio di ordine fra le istruzioni rispetto a oggi, salvo il ramo BH2-3 qui sopra.

NON TOCCARE: Services/, Eton.Tests/, Pages/SpeseTabella.razor, Pages/Notes.razor, Pages/Collections.razor, i .razor.css, supabase/, handoff/PIANO.md, handoff/CODA.md. Nessuna dipendenza nuova.
BUDGET DI COMPLESSITÀ: nessun tipo nuovo; in PaginaRegistro due metodi protetti nuovi (RileggiInCoda, RileggiERidisegna), due campi, un override; nient'altro.

VERIFICA: `mcp__synapse__diagnostics` sui file toccati (root=G:\Sviluppo\Eton\.unita\17-pulizia-spese). NON lanciare build né test: un altro implementer scrive nello stesso worktree e le build parallele si corrompono; compila l'orchestratore a fine giro. Errori su CalcoliBudget.ClasseRimasto o CategorieSpesa.Iniziale non ancora esistenti sono attesi. Prima di chiudere, un Grep di `rileggoMese|RileggiMese|ClasseRimasto\(decimal|<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"` in Pages/ deve tornare solo ciò che spieghi.
Riporta nel formato FATTO / DEVIAZIONI / VERIFICA / NOTE.
