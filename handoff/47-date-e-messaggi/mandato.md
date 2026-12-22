UNITÀ: 47 — Date che non si perdono, messaggi dove si guarda
CAPO: COORIDNATORE ETON

OBIETTIVO: in note e collezioni nessun «Salvato.» con un dato perso, e ogni esito di «Salva» si vede. Parole dell'utente
(2026-12-21, chat): «voglio che finiamo di sistemare i problemi che ci sono sul progetto».

FONTE: `handoff/prove-app-2026-12-22.md`, sezioni «Riprova delle collezioni» e «Riprova di note, spazi e benvenuto» (codici H).

COSA DEVE ESSERE VERO:
- H1 (il più importante): elemento con una data salvata, si cancella solo il giorno, o il mese, o l'anno. Il resto della data resta a
  schermo, e «Salva» si ferma come già fa per una data a metà. La data si toglie solo svuotando tutto il campo. Misure e
  deduzione sono nella fonte: verifica la deduzione sul codice prima di correggere. Vale anche con altre modifiche insieme, e se
  «Salvato.» era a schermo da prima deve sparire alla prima modifica.
- H2: «Salva recensione» su un elemento che non c'è più lo dice, con la frase già usata altrove.
- H3, H5: quando «Salva» non riesce (conflitto, eliminata, non più membro, campi da correggere) il messaggio è in vista sullo
  schermo del telefono, è annunciato ai lettori di schermo e il fuoco va lì, in nota, elemento e collezione. Una soluzione sola.
- H4: capire se Invio in un campo dell'elemento subito dopo la prima modifica salva; se si perde, correggerlo; se dipende
  solo dalla prova, scrivere perché.
- H6: un collegamento neutralizzato in una nota non porta da nessuna parte (testo semplice); un collegamento «#sezione» non porta
  alla Home.
- H7: dopo «Salvata.» o «Salvato.» non compare «Non c'è niente da salvare», in nota, collezione ed elemento (come già in
  `Pages/SpesaEdit.razor`, condizione `avviso is null`).
- H8: «1.500» in un campo Numero oggi si legge 1,5 senza dirlo. Come per gli importi (`Services/Denaro.cs`, `MigliaiaAmbigue`): un
  punto seguito da tre cifre è ambiguo e si ferma con una frase che dice come scriverlo; «1.500,5» e «1.234,56» si accettano. «1.5»
  resta 1,5. I valori già salvati non cambiano e si possono salvare di nuovo senza toccarli.

PERIMETRO: `Pages/NoteEdit.razor*`, `Pages/ItemEdit.razor*`, `Pages/Collection*.razor*`, `Shared/CampoInput.razor*`,
`Shared/MarkdownView.razor*`, `Shared/SchedaConflitto.razor*`, `Shared/RecensioniElemento.razor*`, `Shared/PaginaEditor.cs`,
`Services/ValoriElemento.cs`, `Services/SchemaCampi.cs`, `Services/MarkdownRenderer.cs`, `Services/Permessi.cs`, `Services/ReviewRepository.cs`, un file nuovo in
`wwwroot/js/` se serve · test in `Eton.Tests/` · `handoff/47-date-e-messaggi/`. Un file fuori elenco che serve davvero va dichiarato in
`SCOSTAMENTI`.
NON TOCCARE: `Pages/Budget.razor`, `Pages/Profile.razor`, `Shared/Pannello*`, `Shared/ConfermaAzione.razor`, `Shared/SchedaCarta*`,
`wwwroot/css/app.css`, `wwwroot/js/pannelli.js`, `Services/Calcoli*`, `Services/Carte*`, `Services/Passaggi*` (li tocca la 46, viva insieme a te); area
spese; `supabase/`, `docs/`, `Program.cs`, `handoff/direzione-visiva/`, `handoff/PIANO.md`, `handoff/CODA.md`. Nessuna dipendenza, nessuna
migration, nessuna direzione grafica nuova. Non scrivere nel database di produzione.

STATO: unità 30-45 unite su main, 958 test verdi; 46 in corso.

GATE: `mcp__synapse__test` verde. La build la lancia solo la tua sessione, non gli implementer. §7: lo fa il capo nel
browser subito dopo, sul database locale; i punti da provare in `SCOSTAMENTI` come NON VERIFICABILE.
BUDGET: 700 k tok_eq
RESOCONTO IN: G:\Sviluppo\Eton\.unita\47-date-e-messaggi\handoff\47-date-e-messaggi\resoconto.md
PARTI COMUNI: prima di cominciare, e di nuovo dopo ogni compaction, leggi per intero con Read
C:\Users\Andre!\.claude\architettura-sessioni\cartella-unita.md. La sua sezione «Le parti comuni del
mandato» — la domanda al capo, il lavoro nuovo, la forma del resoconto — vale come scritta in
questo mandato, e non è facoltativa.
