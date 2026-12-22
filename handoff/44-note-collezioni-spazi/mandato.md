UNITÀ: 44 — Note, collezioni e spazi: nessun dato perso in silenzio
CAPO: COORIDNATORE ETON

OBIETTIVO: togliere i difetti trovati provando note, collezioni e spazi. Parole dell'utente (2026-12-21, chat): «voglio
che finiamo di sistemare i problemi che ci sono sul progetto».

FONTE: `handoff/prove-app-2026-12-22.md`, sezione «Spazi, note, collezioni, profilo»; i codici N1-N9 sono i suoi.

COSA DEVE ESSERE VERO:
- N1 (il più importante): un valore che non si può salvare non si perde mai con «Salvato.». Per un campo Numero, «6,5%»
  e «3 €» si leggono come 6,5 e 3 (il simbolo sta già nel nome del campo); un testo che non è un numero ferma il
  salvataggio, dice quale campo e lascia il testo scritto. Prima un test rosso. Vale per ogni tipo di campo.
- N3: lo stesso per un collegamento rifiutato; un collegamento valido si apre con un clic, anche per chi può solo
  leggere, in una scheda nuova e con `rel="noopener noreferrer"`. Solo http e https: «www.example.com» si legge
  come https. È un ingresso di dati di altri membri: il controllo di sicurezza è dovuto.
- N2: «Esci dallo spazio» chiede conferma con lo stesso componente di «Rimuovi» ed «Elimina», e dice che per rientrare
  serve un codice nuovo.
- N4: da `/benvenuto` si arriva all'informativa, e l'informativa si legge senza aver fatto l'accesso.
- N5: gli errori usano il nome che la persona ha scritto e le parole che vede («Scelta», non «select»); se il nome manca,
  dicono quale campo per posizione. N6: l'avviso solo se ci sono valori salvati; due campi con lo stesso nome si
  fermano con un messaggio.
- N7: se si è stati tolti dallo spazio, il messaggio lo dice e non invita a riprovare, se i dati bastano a saperlo; se
  no una frase vera per entrambi i casi. N8: se la nota non c'è più, il testo scritto resta a schermo e si può salvare
  come nota nuova o copiare. N9: chi può solo leggere arriva sulla nota resa, e non gli si offre un modulo che non può usare.
- Un difetto che nel codice non torna non si corregge alla cieca: si scrive perché.

PERIMETRO: `Pages/Note*.razor*`, `Pages/Collection*.razor*`, `Pages/ItemEdit.razor*`, `Pages/Space*.razor*`,
`Pages/Benvenuto.razor*`, `Pages/Privacy.razor` (solo l'accesso, non i testi), `Shared/CampoInput.razor*`,
`Shared/MarkdownView.razor*`, `Shared/SchedaConflitto.razor*`, `Shared/AuthRedirect.razor`, `Services/` e `Models/` di
note, collezioni e spazi, CSS isolato di questi file · test in `Eton.Tests/` · `handoff/44-note-collezioni-spazi/`. Un
file fuori elenco che serve davvero va dichiarato in `SCOSTAMENTI`.
NON TOCCARE: `Shared/Pannello*.razor`, `wwwroot/css/app.css`, `wwwroot/js/`, `Layout/`, `Pages/Budget.razor` (li tocca la 43, viva
insieme a te); `supabase/`, `docs/`, `Program.cs`, `handoff/direzione-visiva/`, `handoff/PIANO.md`, `handoff/CODA.md`.
Nessuna dipendenza, nessuna migration, nessuna direzione grafica nuova. Non scrivere nel database di produzione.

STATO: unità 30-42 unite su main, 854 test verdi; 43 in corso in parallelo.

GATE: `mcp__synapse__test` verde (854 più i nuovi). La build la lancia solo la tua sessione, non gli implementer. §7: lo
fa il capo nel browser subito dopo, sul database locale; i punti da provare in `SCOSTAMENTI` come NON VERIFICABILE.
BUDGET: 1 M tok_eq
RESOCONTO IN: G:\Sviluppo\Eton\.unita\44-note-collezioni-spazi\handoff\44-note-collezioni-spazi\resoconto.md
PARTI COMUNI: prima di cominciare, e di nuovo dopo ogni compaction, leggi per intero con Read
C:\Users\Andre!\.claude\architettura-sessioni\cartella-unita.md. La sua sezione «Le parti comuni del
mandato» — la domanda al capo, il lavoro nuovo, la forma del resoconto — vale come scritta in
questo mandato, e non è facoltativa.
