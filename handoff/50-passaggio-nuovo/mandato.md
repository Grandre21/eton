UNITÀ: 50 — Una riga appena aggiunta si apre senza errori
CAPO: COORIDNATORE ETON

OBIETTIVO: togliere il blocco dell'app trovato nella prova finale nel browser e i difetti lievi rimasti nell'area spese. Parole
dell'utente (2026-12-21, chat): «voglio che finiamo di sistemare i problemi che ci sono sul progetto».

FONTE: `handoff/prove-app-2026-12-22.md`, sezioni «Prova finale delle spese» (M1, M2) e «Prova finale di carte, budget e
investimenti» (M7-M9).

COSA DEVE ESSERE VERO:
- M7 (il più importante): aggiunto un passaggio automatico a una carta che ne ha già uno, la riga nuova si apre subito. Verifica
  sul codice la deduzione (manca `@key`) prima di correggere. Lo stesso schema, un dizionario di `ElementReference` riempito con
  `@ref` dentro un ciclo, sta in `Pages/Budget.razor` (righe 149, 249, 608, 611, 619) e `Pages/Spese.razor` (riga 721): per
  ognuno accerta se una riga aggiunta, tolta o riordinata può dare lo stesso errore, e correggi dove può. Se per il tipo di
  difetto un test automatico non è possibile senza una dipendenza nuova, dillo in `SCOSTAMENTI`.
- M8: le frasi su ciò che si ferma archiviando una carta distinguono due passaggi verso la stessa carta (importo), senza ripetersi.
- M9: il nome di una carta si salva con uno spazio solo fra le parole. I nomi già salvati non si toccano finché non li si modifica.
- M1: nel pannello della spesa, Invio in Importo e Descrizione salva come il pulsante «Salva», una volta sola, e non fa nulla se
  «Salva» è spento. Stesso criterio di `Shared/CampoInput.razor` (`EInvio`), già usato negli elementi delle collezioni. Attenzione a
  G3: dopo un salvataggio con Invio il fuoco torna al pulsante che ha aperto il pannello.
- M2: tasto Indietro col pannello aperto: il fuoco va al titolo della pagina nuova come quando il pannello è chiuso. Se richiede
  più di poche righe o tocca tutte le pagine, non farlo: lascialo in `FUORI SCOPE` con la causa.

PERIMETRO: `Shared/SchedaCarta.razor*`, `Shared/PannelloSpesa.razor*`, `Shared/PannelloCarta.razor*`, `Shared/SegnaSpesa.cs`,
`Pages/Budget.razor*`, `Pages/Spese.razor*`, `Services/CalcoliCarte.cs`, `Services/CalcoliPassaggi.cs`, `wwwroot/js/pannelli.js` ·
test in `Eton.Tests/` · `handoff/50-passaggio-nuovo/`. Un file fuori elenco che serve davvero va dichiarato in `SCOSTAMENTI`.
NON TOCCARE: note e collezioni (`Pages/NoteEdit*`, `Pages/ItemEdit*`, `Pages/Collection*`, `Shared/CampoInput*`,
`Shared/RecensioniElemento*`, `Shared/PaginaEditor.cs`: li tocca la 49, viva insieme a te); `wwwroot/css/`, `supabase/`, `docs/`, `Program.cs`,
`handoff/direzione-visiva/`, `handoff/PIANO.md`, `handoff/CODA.md`. Nessuna dipendenza, nessuna migration, nessuna direzione grafica nuova.
Non scrivere nel database di produzione.

STATO: unità 30-48 unite su main, 1010 test verdi; 49 in corso.

GATE: `mcp__synapse__test` verde. La build la lancia solo la tua sessione, non gli implementer. §7: lo fa il capo nel
browser subito dopo, sul database locale; i punti da provare in `SCOSTAMENTI` come NON VERIFICABILE.
BUDGET: 500 k tok_eq
RESOCONTO IN: G:\Sviluppo\Eton\.unita\50-passaggio-nuovo\handoff\50-passaggio-nuovo\resoconto.md
PARTI COMUNI: prima di cominciare, e di nuovo dopo ogni compaction, leggi per intero con Read
C:\Users\Andre!\.claude\architettura-sessioni\cartella-unita.md. La sua sezione «Le parti comuni del
mandato» — la domanda al capo, il lavoro nuovo, la forma del resoconto — vale come scritta in
questo mandato, e non è facoltativa.
