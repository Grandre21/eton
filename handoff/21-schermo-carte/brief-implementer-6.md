BRIEF implementer 6 — unità 21: correzioni della review del brief 4 (registro, «Pagata con»)

Root del worktree: G:\Sviluppo\Eton\.unita\21-schermo-carte. Contesto: handoff/21-schermo-carte/brief-implementer-3.md e -4.md
(già applicati). PROGETTO: nessun CLAUDE.md di progetto. Nessun cambio di aspetto. WCAG: 2.1 AA
File di questo brief: Pages/Spese.razor, Shared/SegnaSpesa.cs, Shared/PannelloSpesa.razor, Pages/SpesaEdit.razor.
Un altro implementer lavora IN PARALLELO su Pages/Budget.razor(+.css), Shared/PannelloCarta.razor,
Shared/PannelloTrasferimento.razor, Shared/SchedaCarta.razor(+.css), wwwroot/css/app.css: non toccarli; usa
`PagataCon.Etichetta` (lui la chiama): NON cambiarne la firma. NON compilare, NON lanciare test.

1. (bug-hunter BH1-4) Pages/Spese.razor:~447 e ~572-578: una lettura in volo riscrive `datiCartePer = attivo.Id` dopo che
   SuSegnata l'ha azzerato, e il giro accodato salta il saldo. Correzione: un contatore `int generazioneSaldo` che
   SuSegnata incrementa (oltre ad azzerare datiCartePer); in Leggi lo catturi prima di `LeggiDatiAsync` e assegni
   `principale` e `datiCartePer = attivo.Id` solo se il contatore non è cambiato nel frattempo (se è cambiato, lasci
   datiCartePer a null: il giro accodato rilegge). Vale anche per il ramo che azzera quando manca la principale.
2. (conformity CO1-4) Pages/Spese.razor:577: `principale = CalcoliCarte.Principale(CalcoliCarte.Elenco(attivo.Id, dati));`
   (una sola chiamata a Elenco, usando l'helper che esiste: Services/CalcoliCarte.cs:63).
3. (conformity CO2-4) La regola «carte archiviate fuori, fondi sempre dentro» è scritta due volte
   (Pages/SpesaEdit.razor:268-269, Shared/PannelloSpesa.razor:439). Portala in PagataCon (Shared/SegnaSpesa.cs):
       /// <summary>Le voci che si possono scegliere in «Pagata con»: tutte le carte non archiviate e tutti i fondi,
       /// anche quelli la cui carta collegata è archiviata. Il saldo non conta: servono nome e ordine.</summary>
       public static List<VoceCarta> Opzioni(Guid spazioId, IReadOnlyList<Card> carte, IReadOnlyList<RecurringExpense> regole)
           => CalcoliCarte.Elenco(spazioId, new DatiCarte(carte, regole, [], []), conArchiviate: true)
               .Where(v => !v.Archiviata || v.Fondo is not null).ToList();
   e usala nei due punti (SpesaEdit poi aggiunge le voci già collegate e toglie i fondi per le occorrenze, come oggi).
4. (checker, nota sul brief 4) Shared/SegnaSpesa.cs, PagataCon.Etichetta (~:88): un fondo resta «(fondo)» anche se la
   sua carta collegata è archiviata: l'ordine dei casi è prima «fondo» (o «non più un fondo»), poi «archiviata» solo per
   una carta senza fondo. Scegliendolo si segna una spesa dal fondo, e l'etichetta deve dirlo.

BUDGET DI COMPLESSITÀ: un solo metodo statico nuovo (PagataCon.Opzioni), nessun tipo nuovo, nessun file nuovo.
verifica: `mcp__synapse__diagnostics` sui file toccati se disponibile; NON build/test.
Ritorno: FATTO (file:line) / DEVIAZIONI / VERIFICA / NOTE, oppure BLOCKED: <domanda>.
