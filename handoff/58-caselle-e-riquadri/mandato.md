UNITÀ: 58 — Caselle che si spuntano e riquadri interi sul telefono
CAPO: local_60dd27d5-940a-47dc-9bd1-5ab5e7cc403c (coordinatore di Eton)

OBIETTIVO: una lista scritta in una nota si spunta con un tocco, e a 390 px nella pagina Spese non c'è niente di tagliato. Parole
dell'utente (2026-12-22, chat, alla proposta che elencava «caselle spuntabili e riquadri di Spese non più tagliati sul telefono»):
«Procedi con entrambi».

COSA DEVE ESSERE VERO:
1. In «Vedi la nota» le caselle sono attive: un tocco le spunta o le toglie e la nota resta salvata così, anche riaprendola. Cambia
   solo il segno di quella casella, il resto del testo resta identico, anche con due righe uguali e con righe dentro un blocco di
   codice. Se il salvataggio non riesce o un'altra persona ha cambiato la nota, vale ciò che l'app fa già in quei casi: mai una spunta
   che sembra salvata e non lo è. Chi non può modificare la nota vede le caselle spente. Area toccabile di almeno 44 px, uso da
   tastiera, nome leggibile dal lettore di schermo.
2. Spese a 390 px: il riquadro «Saldo» (oggi 524 px) e la linguetta «Categorie» (421 px) stanno nello schermo, senza scorrimento
   orizzontale della pagina; anche a 360 px.
3. Due difetti lievi dello stesso giro, aggiunti dal capo: nel nuovo budget le etichette «Descrizione» e «Durata» toccano il campo sopra;
   in «Nuova ricorrente» a 390 px il pulsante fisso copre il campo «Dal».
4. Due frasi rimaste dalla 57 (CC1 e CC2 in `FUORI SCOPE` del suo resoconto), aggiunte dal capo: l'informativa sulla privacy dice che
   l'ultima carta usata resta in questo browser e che si cancella uscendo dall'account, solo ciò che il codice fa davvero; la pagina di
   modifica di una ricorrente spiega la carta con le frasi per ciò che si ripete, riusando quelle che ha scritto la 57.

PERIMETRO: `Pages/Privacy.razor`, `Shared/MarkdownView.razor`, `Pages/NoteEdit.razor`, `Pages/Notes.razor`, i servizi delle note, `Pages/Spese.razor` e `.css`,
`Shared/NavigazioneSpese.razor` e `.css`, `Shared/RiepilogoPeriodo.razor` e `.css`, `Pages/BudgetEdit.razor`, `Pages/RicorrenteEdit.razor`,
`wwwroot/css/`, `Eton.Tests/`, `handoff/58-caselle-e-riquadri/`. Un file fuori elenco che serve davvero va dichiarato in `SCOSTAMENTI`.
NON TOCCARE: `supabase/`, `docs/`, `storico/`, `Pages/Home.razor`, i file della 57 (`handoff/57-soldi-giusti/mandato.md`),
`handoff/PIANO.md`, `handoff/CODA.md`. Nessuna migration, nessuna dipendenza, nessun ridisegno, nessun tipo nuovo di nota.

CONTRATTI: nessuna firma decisa dal capo. GUIDA: l'app è ancora con l'aspetto vecchio, quindi per questa unità valgono `storico/docs/direzione-visiva-2026-12-17.md` e `storico/docs/direzione-visiva-area-spese-2026-12-17.md`; la guida nuova in `docs/` (2026-12-22) arriva con unità proprie, non anticiparla.
STATO: la 57 è chiusa su `main` (25f2c33, 1081 test verdi); il suo resoconto è in `handoff/57-soldi-giusti/resoconto.md`. Fatti di partenza in
`handoff/direzione-visiva/prova-utenti/giro-1-2026-12-22.md`. Lavori nella cartella principale, su `main`: committi lì, solo i tuoi file.
**Nessun push**: spingere su main pubblica l'app.

PROVA NEL BROWSER: la fa il capo dopo questa unità, insieme alla 57, in una volta sola. Non avviare
Docker né l'app. In `SCOSTAMENTI` scrivi che il §7 è da fare e l'elenco esatto dei passi da provare, col risultato atteso.

GATE: `mcp__synapse__test` verde. La build la lancia solo la tua sessione, non gli implementer.
BUDGET: 0,3 M tok_eq
RESOCONTO IN: G:\Sviluppo\Eton\handoff\58-caselle-e-riquadri\resoconto.md
PARTI COMUNI: prima di cominciare, e di nuovo dopo ogni compaction, leggi per intero con Read
C:\Users\Andre!\.claude\architettura-sessioni\cartella-unita.md. La sua sezione «Le parti comuni del
mandato» — la domanda al capo, il lavoro nuovo, la forma del resoconto — vale come scritta in
questo mandato, e non è facoltativa.
