UNITÀ: 51 — Due carte attive non hanno lo stesso nome, una recensione si modifica al primo colpo
CAPO: COORIDNATORE ETON

OBIETTIVO: chiudere i due difetti medi trovati provando i casi rimasti. Parole dell'utente (2026-12-21, chat): «voglio che
finiamo di sistemare i problemi che ci sono sul progetto».

FONTE: `handoff/prove-app-2026-12-22.md`, sezione «Casi mai provati» (M11, M12); resoconto della 49 in
`handoff/49-conferme-salvataggio/resoconto.md`.

COSA DEVE ESSERE VERO:
- M11: riattivando una carta il cui nome è già di un'altra carta attiva della stessa persona, l'app non la riattiva e lo dice, con una
  frase che spiega che cosa fare (cambiarle nome qui, poi riattivarla). Cambiando il nome si riattiva. Vale anche per salvadanai e
  investimenti. Usa la regola che c'è già (`CalcoliCarte.NomeGiaUsato`, `Services/CalcoliCarte.cs:394`) e il pannello
  `Shared/PannelloCarta.razor` (pulsante a riga 118, `MotivoArchiviazioneBloccata` a riga 170). Creare una carta col nome di una
  archiviata resta permesso.
- M12: recensione appena creata, anche con un doppio clic, e subito modificata: «Salva recensione» salva al primo colpo. Trova sul
  codice la causa prima di correggere (visto una volta sola, dopo un doppio clic: versione in mano rimasta indietro?). Un conflitto
  vero, con la recensione cambiata da un'altra scheda, deve ancora fermarsi e dirlo; il doppio clic non deve creare due recensioni.
- Dai `FUORI SCOPE` della 49: «Salva recensione», «Sovrascrivi» e «Chiudi» premuti uscendo da un campo data contano al primo clic, con
  la stessa tecnica già usata sul pulsante «Salva». E la data nuova scritta a metà con «Salva» spento: se si risolve con poche righe,
  il primo clic deve dare la frase sulla data incompleta; altrimenti lascialo in `FUORI SCOPE` con la causa.

PERIMETRO: `Shared/PannelloCarta.razor*`, `Services/CalcoliCarte.cs`, `Shared/RecensioniElemento.razor*`,
`Shared/SchedaConflitto.razor*`, `Shared/CampoInput.razor*`, `Pages/ItemEdit.razor*`, `Pages/NoteEdit.razor*`,
`Pages/CollectionEdit.razor*`, `Shared/PaginaEditor.cs`, `Services/ReviewRepository.cs` · test in `Eton.Tests/` ·
`handoff/51-nomi-e-recensioni/`. Un file fuori elenco che serve davvero va dichiarato in `SCOSTAMENTI`.
NON TOCCARE: tutto il resto; in particolare `wwwroot/`, `supabase/`, `docs/`, `Program.cs`, `handoff/direzione-visiva/`,
`handoff/PIANO.md`, `handoff/CODA.md`. Nessuna dipendenza, nessuna migration, nessuna direzione grafica nuova. Non scrivere nel database di
produzione.

STATO: unità 30-50 unite su main, test verdi.

GATE: `mcp__synapse__test` verde. La build la lancia solo la tua sessione, non gli implementer. §7: lo fa il capo nel
browser subito dopo, sul database locale; i punti da provare in `SCOSTAMENTI` come NON VERIFICABILE.
BUDGET: 400 k tok_eq
RESOCONTO IN: G:\Sviluppo\Eton\.unita\51-nomi-e-recensioni\handoff\51-nomi-e-recensioni\resoconto.md
PARTI COMUNI: prima di cominciare, e di nuovo dopo ogni compaction, leggi per intero con Read
C:\Users\Andre!\.claude\architettura-sessioni\cartella-unita.md. La sua sezione «Le parti comuni del
mandato» — la domanda al capo, il lavoro nuovo, la forma del resoconto — vale come scritta in
questo mandato, e non è facoltativa.
