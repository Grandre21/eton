UNITÀ: 45 — Spese: niente che sparisce, frasi vere
CAPO: COORIDNATORE ETON

OBIETTIVO: nell'area spese ogni spesa segnata si ritrova e ogni frase dice ciò che succede davvero. Parole dell'utente
(2026-12-21, chat): «voglio che finiamo di sistemare i problemi che ci sono sul progetto».

FONTE: `handoff/prove-app-2026-12-22.md`, sezione «Spese, tabella, ricorrenti, fondi, categorie». I codici E1-E10 sono i suoi.

COSA DEVE ESSERE VERO:
- E1: una spesa o un'entrata con data in un mese futuro si raggiunge dal Registro (il periodo arriva fino all'ultimo mese che
  contiene qualcosa), e il mese aperto all'inizio resta quello di oggi. Le regole dei saldi non cambiano.
- E2: a 360 e 390 il nome della categoria si legge; il pulsante non lo ripete a schermo ma lo tiene per chi usa un lettore.
- E3: se la data viene prima dell'inizio della carta, pannello, modifica e dettaglio dicono che la spesa non tocca il saldo e
  perché. La regola è quella già usata dai calcoli: una sola, non una copia.
- E4: anche «A rate» si sceglie la carta, e le rate nascono con quella, prima compresa. Se lo schema non lo permette senza
  migration, non farlo: scrivilo in `FUORI SCOPE`.
- E5: il piede della tabella dice che le spese da un fondo non sono nel totale (solo se ce ne sono), e il conteggio delle righe
  corrisponde a quelle a schermo o dice che quelle in arrivo sono escluse.
- E6: «1.234,56» e «12.345,60» si accettano. «1.234» resta rifiutato, perché ambiguo, con una frase che dice come scriverlo. Vale per
  tutti i campi importo che passano dallo stesso lettore; nessun importo oggi accettato deve cambiare valore.
- E7: «Segna spesa» apre sempre su una spesa.
- E8: se la spesa supera quanto resta nel fondo, il pannello lo dice prima di salvare, senza impedirlo.
- E9: i messaggi superati spariscono: «Esiste già…» quando cambia il testo o l'elenco, «Non c'è niente da salvare» mai insieme a
  «Salvata.».
- E10: la conferma di eliminazione di una spesa con spiccioli messi da parte dice che gli spiccioli restano nel salvadanaio, se
  l'app può saperlo dai dati che ha; se il legame non è registrato, non indovinarlo: `FUORI SCOPE`.

PERIMETRO: `Pages/Spes*.razor*`, `Pages/Categorie.razor*`, `Pages/Ricorrent*.razor*`, `Shared/PannelloSpesa.razor`,
`Shared/DettaglioSpesa.razor*`, `Shared/SegnaSpesa.cs`, `Shared/PaginaRegistro.cs`, `Shared/RiepilogoPeriodo.razor*`,
`Services/Denaro.cs`, `Services/Testi.cs`, `Services/Calcoli*.cs` (non `CalcoliVoti.cs`), `Services/TabellaSpese.cs`, `Services/DopoSegna.cs`,
`Services/SegnaVeloce.cs`, `wwwroot/css/app.css` · test in `Eton.Tests/` · `handoff/45-spese-messaggi/`. Un file fuori elenco
che serve davvero va dichiarato in `SCOSTAMENTI`.
NON TOCCARE: note, collezioni e spazi (`Pages/Note*`, `Pages/Collection*`, `Pages/ItemEdit*`, `Pages/Space*`, `Pages/Benvenuto*`,
`Shared/CampoInput.razor*`, `Shared/SchedaConflitto*`, `Services/ValoriElemento.cs`, `Services/SchemaCampi.cs`, `Services/Permessi.cs`: li tocca la 44,
viva insieme a te); `Pages/Budget.razor` e gli altri `Shared/Pannello*.razor`; `supabase/`, `docs/`, `Program.cs`, `handoff/direzione-visiva/`,
`handoff/PIANO.md`, `handoff/CODA.md`. Nessuna dipendenza, nessuna migration, nessuna direzione grafica nuova. Non scrivere nel database
di produzione.

STATO: unità 30-43 unite su main, 855 test verdi.

GATE: `mcp__synapse__test` verde. La build la lancia solo la tua sessione, non gli implementer. §7: lo fa il capo nel
browser subito dopo, sul database locale; i punti da provare in `SCOSTAMENTI` come NON VERIFICABILE.
BUDGET: 800 k tok_eq
RESOCONTO IN: G:\Sviluppo\Eton\.unita\45-spese-messaggi\handoff\45-spese-messaggi\resoconto.md
PARTI COMUNI: prima di cominciare, e di nuovo dopo ogni compaction, leggi per intero con Read
C:\Users\Andre!\.claude\architettura-sessioni\cartella-unita.md. La sua sezione «Le parti comuni del
mandato» — la domanda al capo, il lavoro nuovo, la forma del resoconto — vale come scritta in
questo mandato, e non è facoltativa.
