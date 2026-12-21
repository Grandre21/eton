# Brief 6 — correzioni dalla review

PROGETTO: nessuno (il repository non ha un CLAUDE.md di progetto)
RADICE: G:\Sviluppo\Eton\.unita\31-carte-archiviate
SPECIFICA-UI: guida approvata il 2026-12-06 (area spese 2026-12-17) | docs/direzione-visiva.md, docs/direzione-visiva-area-spese.md
  — nessun cambio di markup né di CSS in questo brief, solo un testo d'errore.
WCAG: 2.1 AA

FILE DA TOCCARE: `Services/CalcoliCarte.cs`, `Services/CarteRepository.cs`, `Shared/PannelloCarta.razor`, `Shared/SchedaCarta.razor`,
`Pages/Home.razor`, `Pages/Budget.razor`, `Pages/Spese.razor`, `Eton.Tests/CalcoliCarteTests.cs` (solo le chiamate a
`PuoDiventareSezione`), `supabase/migrations/20261221100000_elimina_carte.sql`,
`docs/sql/2026-12-21_elimina-carte_in_produzione-supabase.sql`, `handoff/31-carte-archiviate/verifica-elimina-carte.sql`.
NON TOCCARE: le altre migration, `Services/CalcoliSpese.cs`, `Services/CalcoliBudget.cs`, `Services/CalcoliFondo.cs`,
`Pages/SpesaEdit.razor`, le asserzioni dei test.

1. `Services/CalcoliCarte.cs`
   - `Eliminazione` (98-112): togli la clausola `famiglia.Any(c => c.EliminataIl is not null)` e la frase «o è già eliminata» del
     summary: `delete_card` guarda solo i movimenti.
   - `PuoDiventareSezione` (278-283): firma `(Card carta, DatiCarte dati)`, con tutta la regola: di pagamento, senza fondo, non
     principale, nessuna carta in `dati.Carte` con `ParentId == carta.Id` (anche archiviata o eliminata: il database la conta
     ancora), nessuna spesa in `dati.Spese`. Aggiorna il summary. Nei test cambia solo la chiamata (i `Dati(...)` ci sono già;
     le variabili rimaste inutili si tolgono).
   - `Elenco` (65-96): il filtro spazio/eliminata/archiviate è scritto due volte: una sola lista `visibili`, usata per le carte e
     per le sezioni. `collegati` resta su `dati.Carte` (una carta archiviata tiene collegato il suo fondo).

2. `Services/CarteRepository.cs`
   - `LeggiDatiAsync` (250-251): togli il filtro dei passaggi. `Eliminazione` deve vederli tutti, come li vede il database.
   - `EliminaAsync`: il summary dice «la pagina ne mostra il testo», ed è falso: il pannello mostra una frase sua.

3. `Shared/SchedaCarta.razor:151`: il filtro va qui, dove serve: dai passaggi della scheda togli quelli che toccano una carta di
   `Dati.Carte` con `EliminataIl`, con un commento breve (nominerebbero una carta che non si vede più; non generano già più, perché
   la carta è archiviata).

4. `Pages/Budget.razor`
   - `PuoDiventareSezione` (359-362): resta solo `cartaInGestione is { } c && datiCarte is { } dati && CalcoliCarte.PuoDiventareSezione(c, dati)`;
     via il commento, che ora è nel summary.
   - 449-451: togli del tutto la pulizia delle chiavi di `pulsantiFondo` col suo commento; il `Clear()` al cambio di spazio (403) basta.

5. `Pages/Spese.razor`: `voci` serve ormai solo a sapere se c'è una principale. Togli `voci`, tieni un solo campo `carte`
   (`IReadOnlyList<Card>`, al posto di `carteLette`): azzerato a 474-475, letto a 563, usato da `NomeCarta`; la condizione di riga 574
   diventa `!carte.Any(c => c.IsPrimary && !c.Archived)`. Accorcia i commenti di conseguenza (299-300, 559-560).

6. `Pages/Home.razor` (538-578, 619): oggi le carte si leggono due volte di seguito. Un solo metodo `LeggiFondiEAllineamento(Guid spazioId,
   int mia, string quando)` al posto di `LeggiFondi` e `LeggiAllineamento`, nei due call-site: legge le carte una volta, scrive
   `giorniAllineamento` (se `mia == generazione`), poi legge i fondi e scrive `fondiHome` con le guardie di oggi (`mia`, `miaFondi`). Un solo
   try: un guasto dei fondi lascia il promemoria già scritto, un guasto delle carte lascia fuori tutti e due, come oggi. Unisci i commenti.

7. `Shared/PannelloCarta.razor`: `Esegui` prende un secondo parametro facoltativo, la frase per il rifiuto delle regole (default: quella
   di oggi). `Elimina` passa: «Non si può eliminare: la carta è cambiata nel frattempo, oppure è collegata a un fondo di un'altra persona.
   Ho riletto i dati.» Tutto il resto di `Esegui` è identico.

8. Migration `20261221100000_elimina_carte.sql`
   - In `delete_card`, dopo il controllo «Prima archivia la carta» e prima di qualunque scrittura: se `v_fondo` non è null, quella
     ricorrente è ancora `is_fund`, il suo `paid_by` è diverso da `auth.uid()` e il chiamante non è proprietario dello spazio
     (`is_space_owner(<space_id della carta>)`, letto nella select iniziale), rifiuta con errcode 23503 e il messaggio
     «Questa carta è collegata a un fondo di un'altra persona: può eliminarla chi paga il fondo o il proprietario dello spazio.»
     Commento: è la regola dell'update di `recurring_expenses` (`20260922000000_ricorrenti.sql:172`), che una funzione
     security definer salterebbe. La condizione `is_fund` c'è perché un fondo già spento non cambia.
   - Nel commento sulle ricorrenti (109-111) aggiungi che staccare la carta è permesso anche per le ricorrenti di altri proprio
     perché è l'effetto della FK.
   - Intestazione, «Ordine di pubblicazione» (20-21): aggiungi che per un browser con l'app vecchia ancora aperta una carta nascosta è
     una normale archiviata, e «Riattiva» gli viene rifiutato; si risolve ricaricando l'app. Intestazione riga 8-9: «la riceve e la ignora» resta vero.
   - Ricopia la migration nella copia di produzione: le sue due righe di testa restano, da riga 3 in poi il testo è identico
     byte per byte (`tail -n +3 <copia> | cmp - <migration>` non stampa niente).

9. `verifica-elimina-carte.sql` (senza accenti)
   - prova nuova 19, nello stile della 10: a2 diventa membro di b1 (non proprietario), un secondo fondo `f2` pagato da a1 e una carta
     archiviata `cf` collegata a `f2`, nei dati come `f1` e `cb`. a2 chiama `delete_card` su `cf` → rifiutata col messaggio nuovo, la carta c'è
     ancora con `deleted_at` null e `fund_id` valorizzato, `f2` è ancora `is_fund`. Subito dopo, 19b: a1 la elimina e l'esito è `cancellata`.
     Aggiorna i commenti di testa (righe 7, 24-25, 41-44) per quello che cambia.

BUDGET DI COMPLESSITÀ: nessun tipo, file, helper o componente nuovo; il diff deve per lo più togliere righe. Commenti brevi, in italiano,
al presente, che dicono il perché.

VERIFICA: `mcp__synapse__diagnostics` non funziona in questo worktree. Build e test li lancia solo la sessione: non lanciarli.
Esegui il `cmp` del punto 8 e riportane l'esito.
