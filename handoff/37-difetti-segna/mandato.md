UNITÀ: 37 — I due difetti lasciati aperti dalla 33
CAPO: COORIDNATORE ETON

OBIETTIVO: chiudere i due punti di `FUORI SCOPE` del resoconto `handoff/33-segna-veloce/resoconto.md` (righe 67-68).
Parole dell'utente (2026-12-21, chat): «voglio che finiamo di sistemare i problemi che ci sono sul progetto».

COSA DEVE ESSERE VERO:
- Vista tabella: una descrizione lasciata vuota si comporta come nel pannello della spesa, cioè si salva il nome della
  categoria, con la stessa regola riusata e non riscritta. Oggi `Services/TabellaSpese.cs:278` la rifiuta.
- Cambio di spazio mentre un salvataggio dal pannello della spesa è in corso: la spesa finisce nello spazio in cui è
  stata scritta, con una carta di quello spazio, oppure non si salva e l'app lo dice; mai spazio vecchio e carta nuova.
  È un rilievo di un revisore, mai riprodotto: prima leggi il percorso e dimostra che può accadere. Se non può
  accadere, non cambiare niente e scrivi perché nel resoconto.
- Nessun'altra modifica di comportamento, nessuna migration, nessuna dipendenza.

PERIMETRO: `Services/TabellaSpese.cs`, `Pages/SpeseTabella.razor`, `Shared/PannelloSpesa.razor`,
`Shared/SegnaSpesa.cs`, `Pages/SpesaEdit.razor` · test in `Eton.Tests/` · `handoff/37-difetti-segna/`. Un file fuori
elenco che serve davvero va dichiarato in `SCOSTAMENTI`.
NON TOCCARE: `supabase/`, `docs/`, `Pages/Profile.razor`, `Program.cs`, `wwwroot/` e i file nuovi della 36 (viva
insieme a te), `handoff/PIANO.md`, `handoff/CODA.md`. Non scrivere nel database di produzione.

STATO: unità 30-35 unite su main prima del tuo lancio, 801 test verdi.

GATE: `mcp__synapse__test` verde (801 più i nuovi). La build la lancia solo la tua sessione, non gli implementer. §7
alla sessione con l'utente: i punti da provare in `SCOSTAMENTI` come NON VERIFICABILE. | BUDGET: 1 M tok_eq
RESOCONTO IN: G:\Sviluppo\Eton\.unita\37-difetti-segna\handoff\37-difetti-segna\resoconto.md
PARTI COMUNI: prima di cominciare, e di nuovo dopo ogni compaction, leggi per intero con Read
C:\Users\Andre!\.claude\architettura-sessioni\cartella-unita.md. La sua sezione «Le parti comuni del
mandato» — la domanda al capo, il lavoro nuovo, la forma del resoconto — vale come scritta in
questo mandato, e non è facoltativa.
