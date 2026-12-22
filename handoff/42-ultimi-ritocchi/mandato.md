UNITÀ: 42 — Ultimi ritocchi dopo la riprova nel browser
CAPO: COORIDNATORE ETON

OBIETTIVO: chiudere i difetti rimasti dopo la 40. Parole dell'utente (2026-12-21, chat): «voglio che finiamo di
sistemare i problemi che ci sono sul progetto».

FONTE: `handoff/prove-app-2026-12-22.md`, sezione «Riprova dei dieci difetti»; i codici S1-S9 sono i suoi.

COSA DEVE ESSERE VERO:
- S1 (il più importante): nessuna schermata dice che una spesa pagata con una carta eliminata scala il saldo della
  carta. La 40 ha corretto i testi condivisi, ma `Shared/DettaglioSpesa.razor` ne scrive uno suo: riusa quelli, e cerca
  se la stessa frase è scritta a mano altrove. Prima un test rosso, se il testo passa da un servizio.
- S2: al limite di 5 chiavi attive lo si sa prima di compilare il modulo. S3: dopo quel rifiuto il fuoco va su un
  controllo sensato. S4: chi riceve il fuoco per un errore si vede.
- S5: mai «−0,00»: uno zero non ha segno, ovunque si scriva un totale.
- S6: la frase dice con parole semplici che il tipo non si cambia e che cosa fare.
- S7: a 390 i due pulsanti della conferma stanno in ordine, sulla stessa riga o uno sotto l'altro per intero.
- S8: detto sì agli spiccioli, l'avviso dice sia la spesa segnata sia gli spiccioli, in una frase breve.
- S9: nei Primi passi, passo 2, la frase sul giorno si capisce senza conoscere l'app («Con 31 vale l'ultimo giorno del
  mese», e che cosa si segna subito); l'elenco delle voci già create distingue entrate e uscite.
- Un difetto che nel codice non torna non si corregge alla cieca: si scrive perché.

PERIMETRO: `Shared/DettaglioSpesa.razor*`, `Shared/SezioneAgenti.razor*`, `Shared/NuovaChiaveAgente.razor*`,
`Shared/ConfermaAzione.razor*`, `Shared/PannelloSpesa.razor*`, `Shared/PannelloPrimiPassi.razor*`,
`Shared/SegnaSpesa.cs`, `Pages/Spese.razor`, `Pages/SpesaEdit.razor`, `Services/` (testi e calcoli),
`wwwroot/css/app.css` · test in `Eton.Tests/` · `handoff/42-ultimi-ritocchi/`. Un file fuori elenco che serve davvero va
dichiarato in `SCOSTAMENTI`.
NON TOCCARE: `supabase/`, `docs/`, `Program.cs`, `wwwroot/js/pannelli.js`, `handoff/direzione-visiva/`,
`handoff/PIANO.md`, `handoff/CODA.md`. Nessuna dipendenza, nessuna migration, nessuna direzione grafica nuova. Non
scrivere nel database di produzione.

STATO: unità 30-41 unite su main, 853 test verdi.

GATE: `mcp__synapse__test` verde. La build la lancia solo la tua sessione, non gli implementer. §7: lo fa il capo nel
browser subito dopo, sul database locale; i punti da provare in `SCOSTAMENTI` come NON VERIFICABILE.
BUDGET: 700 k tok_eq
RESOCONTO IN: G:\Sviluppo\Eton\.unita\42-ultimi-ritocchi\handoff\42-ultimi-ritocchi\resoconto.md
PARTI COMUNI: prima di cominciare, e di nuovo dopo ogni compaction, leggi per intero con Read
C:\Users\Andre!\.claude\architettura-sessioni\cartella-unita.md. La sua sezione «Le parti comuni del
mandato» — la domanda al capo, il lavoro nuovo, la forma del resoconto — vale come scritta in
questo mandato, e non è facoltativa.
