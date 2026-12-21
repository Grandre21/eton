# Brief 4 — app: archiviate fuori dalla Home, «Elimina la carta»

PROGETTO: nessuno (il repository non ha un CLAUDE.md di progetto)
RADICE: G:\Sviluppo\Eton\.unita\31-carte-archiviate
SPECIFICA-UI: guida approvata il 2026-12-06 (area spese 2026-12-17) | docs/direzione-visiva.md, docs/direzione-visiva-area-spese.md
  — valore usato: «le azioni distruttive stanno staccate da «Salva», in una zona propria con filetto e 24px sopra, e chiedono
  conferma in un riquadro a parte» (`docs/direzione-visiva.md:252`). Lo rende già `Shared/ConfermaAzione.razor` con `Titolo` e
  `Perdita`: nessun CSS nuovo.
WCAG: 2.1 AA

FILE DA TOCCARE: `Models/Card.cs`, `Services/CalcoliCarte.cs`, `Services/CarteRepository.cs`, `Shared/PannelloCarta.razor`,
`Pages/Home.razor`, `Pages/Budget.razor`, `Pages/Spese.razor`.
NON TOCCARE: i test, `Services/CalcoliSpese.cs`, `Services/CalcoliBudget.cs`, `Services/CalcoliFondo.cs`, `Shared/SegnaSpesa.cs`,
`Shared/ConfermaAzione.razor`, SQL, CSS.

CONTRATTO COL DATABASE (lo scrive un altro brief): colonna `cards.deleted_at timestamptz null`, mai scritta dal client;
funzione `delete_card(p_card uuid) returns text` (`'cancellata'` o `'nascosta'`), che rifiuta con codice 23503.

1. `Models/Card.cs`: `[Column("deleted_at", ignoreOnInsert: true, ignoreOnUpdate: true)] public DateTime? EliminataIl { get; set; }`,
   con un commento: eliminata ma con movimenti; la riga resta solo perché i movimenti e i saldi delle altre carte non cambino.

2. `Services/CalcoliCarte.cs`:
   - `Elenco` (riga 61): le carte e le sezioni con `EliminataIl` non null non escono mai, nemmeno con `conArchiviate`. Ordine:
     le archiviate in fondo (`OrderBy(v => v.Archiviata)` prima della principale; nelle sezioni dopo il tipo e prima del nome).
     Aggiorna il summary.
   - `public enum EsitoEliminazione { Cancellata, Nascosta }` e `public static EsitoEliminazione? Eliminazione(Guid cartaId,
     DatiCarte dati)`: null se la carta non c'è, è attiva o già eliminata. La famiglia è la carta più le sue sezioni
     (`ParentId`). `Nascosta` se una di loro ha una spesa (`CardId`), un trasferimento o un passaggio, da o verso, o è già
     eliminata; altrimenti `Cancellata`. È la regola di `delete_card`, che decide davvero: qui serve al testo della conferma.
   - `public static bool FondoInVista(Guid fondoId, IEnumerable<Card> carte)`: falso se la carta collegata al fondo è archiviata.
   - `GiorniDallUltimoAllineamento` (riga 227): conta solo le carte non archiviate; correggi il summary.

3. `Services/CarteRepository.cs`:
   - `public async Task EliminaAsync(Guid cartaId)`: `client.Rpc<string?>("delete_card", …)` con `["p_card"] = cartaId.ToString()`,
     come `Services/ExpenseCategoryRepository.cs:49-54`. Summary: cancella o nasconde, lo decide la funzione; un rifiuto risale come eccezione.
   - `ElencaAsync`: il summary dica che ci sono anche le eliminate, che servono ai nomi dei movimenti passati.
   - `LeggiDatiAsync`: dai passaggi letti togli quelli che toccano una carta con `EliminataIl` (non generano più e nominerebbero
     nella scheda dell'altra carta una carta che non c'è). Una riga, dopo la lettura, con il perché.

4. `Shared/PannelloCarta.razor`:
   - parametro `[Parameter] public EsitoEliminazione? Eliminazione { get; set; }` (null = non si può eliminare).
   - dopo il `div.pannello-staccato` di «Archivia» (righe 113-116), dentro lo stesso `if`: se `gestita.Archived` e
     `Eliminazione` non è null, `<ConfermaAzione Chiave="@gestita.Id" Occupato="@occupato" OnConferma="Elimina" Titolo="Elimina la carta"
     Spiegazione="Se non ti serve più: sparisce per tutti i membri dello spazio." Etichetta="Elimina la carta"
     EtichettaConferma="Sì, elimina la carta" Perdita="@PerditaEliminazione" />`, come `Pages/NoteEdit.razor:132-136`.
   - `PerditaEliminazione`:
     - Cancellata: «Non ha movimenti: sparisce del tutto, con le sue sezioni se ne ha. Non si può annullare.»
     - Nascosta: «Sparisce da ogni elenco, con le sue sezioni se ne ha. Le spese e i trasferimenti già segnati restano, e i
       saldi delle altre carte non cambiano. Non si può annullare.»
     - se `corrente.FundId` non è null, in coda a entrambe: « La spesa ricorrente collegata resta fra le ricorrenti, ma non è più un fondo.»
   - `Elimina()` nella forma di `Archivia()` (riga 288): `Esegui`, chiama `Carte.EliminaAsync(corrente.Id)`, poi `OnSalvata`, ritorna true.
     I rifiuti 23503 li dice già `Esegui` (riga 394).

5. `Pages/Home.razor`: in `LeggiFondi` (riga 561) leggi anche `Carte.ElencaAsync(spazioId)` e tieni solo i fondi con
   `CalcoliCarte.FondoInVista`; se le carte non si leggono la scheda sparisce, come per ogni guasto di quel metodo. Aggiorna i commenti
   (righe 188 e 559). Il promemoria cambia da sé con il punto 2.

6. `Pages/Budget.razor`:
   - passa a `PannelloCarta` `Eliminazione="@(cartaInGestione is { } g && datiCarte is { } d ? CalcoliCarte.Eliminazione(g.Id, d) : null)"`
     (o una proprietà privata accanto a `MotivoArchiviazioneBloccata`, riga 353).
   - `PuoDiventareSezione` (riga 350): falsa anche se in `dati.Carte` c'è una sezione della carta, pure eliminata (il
     database rifiuterebbe, e in `voci` una eliminata non c'è).
   - il ramo del fondo senza stato (righe 139-143, `<p class="bf-vuoto">`): oggi una carta-fondo archiviata che ci finisce non
     ha «Gestisci», quindi non si potrebbe eliminare. Se `voce.Carta` non è null aggiungi sotto la frase un `div.bf-azioni` col
     pulsante «Gestisci» uguale a quello di `CorpoFondo` (righe 594-597), e le `Pillole(voce)` dopo il nome; frase e pulsante in
     un solo contenitore, che nella griglia vale una casella.
   - il riferimento di quel pulsante sta in `pulsantiFondo`, e `Leggi` (righe 434-435) butta le chiavi dei fondi fuori da
     `lettiFondi`: tieni anche quelle dei fondi che sono in `voci`, altrimenti il clic dopo una rilettura lancia KeyNotFoundException.

7. `Pages/Spese.razor`: `NomeCarta` (riga 727) legge da `voci`, che ora non ha più le eliminate, e una spesa passata
   perderebbe il nome della sua carta. Tieni in un campo le carte lette (riga 560), azzeralo dove si azzera `voci` (riga 472), e
   leggi il nome da lì. Aggiorna il commento del campo.

BUDGET DI COMPLESSITÀ: un tipo nuovo (l'enum); nessun componente, servizio o astrazione nuova; commenti brevi, in italiano,
che dicono il perché.

VERIFICA: verifica: `mcp__synapse__diagnostics` sui file toccati se funziona nel worktree
(`root=G:\Sviluppo\Eton\.unita\31-carte-archiviate`). Build e test li lancia solo la sessione: non lanciarli.
