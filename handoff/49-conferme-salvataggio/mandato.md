UNITÀ: 49 — Note e collezioni: la conferma si vede e il primo clic su «Salva» conta
CAPO: COORIDNATORE ETON

OBIETTIVO: chiudere gli ultimi difetti di note e collezioni trovati nella prova finale nel browser. Parole dell'utente
(2026-12-21, chat): «voglio che finiamo di sistemare i problemi che ci sono sul progetto».

FONTE: `handoff/prove-app-2026-12-22.md`, sezione «Prova finale di note e collezioni» (M3-M6); resoconto della 47 in
`handoff/47-date-e-messaggi/resoconto.md`.

COSA DEVE ESSERE VERO:
- M3: dopo aver creato una nota, un elemento o una collezione si legge «Salvata.»/«Salvato.» e mai «Non c'è niente da salvare». La 47 ha
  già scritto il meccanismo (`confermaCreazione` in `Shared/PaginaEditor.cs`), ma nel browser la frase non compare in nessuna delle
  tre pagine: prima di correggere trova sul codice perché (ordine fra cambio di rotta, ricarica e azzeramento dell'avviso).
- M4: un clic su «Salva» conta anche quando, uscendo dal campo, il riquadro dell'errore sparirebbe e il pulsante si sposterebbe
  sotto il puntatore. Vale per elemento, nota e collezione. Il messaggio vecchio non deve però restare dopo il salvataggio.
- M5: se la recensione non si salva perché l'elemento non c'è più, il vecchio «Salvato.» sparisce e il fuoco va al messaggio.
- M6: una nota esistente svuotata del tutto si comporta come una nuova: chiede almeno il titolo o il testo, con la stessa frase.

PERIMETRO: `Pages/NoteEdit.razor*`, `Pages/ItemEdit.razor*`, `Pages/CollectionEdit.razor*`, `Shared/CampoInput.razor*`,
`Shared/RecensioniElemento.razor*`, `Shared/PaginaEditor.cs` · test in `Eton.Tests/` · `handoff/49-conferme-salvataggio/`. Un file
fuori elenco che serve davvero va dichiarato in `SCOSTAMENTI`.
NON TOCCARE: tutto il resto; in particolare area spese, `Shared/Pannello*`, `wwwroot/`, `supabase/`, `docs/`, `Program.cs`,
`handoff/direzione-visiva/`, `handoff/PIANO.md`, `handoff/CODA.md`. Nessuna dipendenza, nessuna migration, nessuna direzione grafica nuova.
Non scrivere nel database di produzione.

STATO: unità 30-48 unite su main, 1010 test verdi.

GATE: `mcp__synapse__test` verde. La build la lancia solo la tua sessione, non gli implementer. §7: lo fa il capo nel
browser subito dopo, sul database locale; i punti da provare in `SCOSTAMENTI` come NON VERIFICABILE.
BUDGET: 400 k tok_eq
RESOCONTO IN: G:\Sviluppo\Eton\.unita\49-conferme-salvataggio\handoff\49-conferme-salvataggio\resoconto.md
PARTI COMUNI: prima di cominciare, e di nuovo dopo ogni compaction, leggi per intero con Read
C:\Users\Andre!\.claude\architettura-sessioni\cartella-unita.md. La sua sezione «Le parti comuni del
mandato» — la domanda al capo, il lavoro nuovo, la forma del resoconto — vale come scritta in
questo mandato, e non è facoltativa.
