UNITÀ: 06 (lotto 3) — Invitare con un tasto, e i tasti che cancellano lontani da quelli che salvano

OBIETTIVO: (1) voce 3 di `handoff/analisi-2026-12-06/semplificazione.md`: nella lista degli spazi e nella pagina dello
spazio, per il proprietario, un tasto «Invita una persona»; dentro, «Invia l'invito» apre la condivisione del telefono
(Web Share, con ripiego sulla copia se il browser non la offre) con una frase già scritta che dice a chi riceve cosa
fare; «Copia» resta accanto; «Entra con un codice» diventa «Ho ricevuto un codice». (2) voce 7: in spesa, nota, ricorrente
e spazio le azioni che cancellano («Elimina», «Elimina la nota», «Ferma il piano», «Rimuovi») stanno in fondo, staccate
da «Salva», e chiedono conferma con una frase che dice cosa si perde, come la zona «Elimina l'account» del Profilo.
(3) In `Pages/Benvenuto.razor` il testo «codice di sei caratteri» diventa corretto (il codice ne ha 8). (4) In
`supabase/verifica-rls.sql` una query su `pg_constraint` che elenca le chiavi esterne verso `auth.users` e la loro regola
di cancellazione (da lanciare dall'utente).

SPECIFICA-UI: guida approvata il 2026-12-06 | docs/direzione-visiva.md (regole d'uso 3, pulsanti distruttivi, riquadro di
conferma). WCAG: 2.1 AA.

PERIMETRO: `Pages/SpaceDetail.razor` (+ `.razor.css`) · `Pages/Spaces.razor` · `Pages/Benvenuto.razor` (+ `.razor.css`) ·
`Pages/NoteEdit.razor` · `Pages/RicorrenteEdit.razor` · `Shared/ConfermaAzione.razor` · un modulo JS nuovo in
`wwwroot/js/` per la condivisione se serve · `supabase/verifica-rls.sql` · `Eton.Tests/` · `handoff/06-invito-e-cancellazioni/`.
NON TOCCARE: `Pages/SpesaEdit.razor`, `Layout/`, `Pages/Home.razor`, `Pages/Spese.razor`, `wwwroot/css/app.css` (sono
dell'unità 05), `supabase/migrations/`, `docs/`, `handoff/PIANO.md`, `handoff/CODA.md`. L'eliminazione nella pagina della
spesa la fa l'unità 05 dentro `SpesaEdit`: tu non la tocchi.

CAPO: ETON COORD 01
CONTRATTI: il codice d'invito si legge e si cambia con `SpaceRepository.CodiceInvitoAsync(Guid)` e
`SpaceRepository.CambiaCodiceAsync(Guid)` (unità 01, `Services/SpaceRepository.cs`); solo il proprietario lo vede.
STATO: lotti 1 e 2 uniti su main (resoconti in `handoff/01-…` … `handoff/04-…`): leggi il resoconto della 01 per la
scheda del codice in SpaceDetail e quello della 04 per NoteEdit e RicorrenteEdit prima del brief.
GATE: `mcp__synapse__build` e `mcp__synapse__test` verdi. §7 alla sessione con l'utente. | BUDGET: 15 M tok_eq
RESOCONTO IN: G:\Sviluppo\Eton\.unita\06-invito-e-cancellazioni\handoff\06-invito-e-cancellazioni\resoconto.md
PARTI COMUNI: prima di cominciare, e di nuovo dopo ogni compaction, leggi per intero con Read
C:\Users\Andre!\.claude\architettura-sessioni\cartella-unita.md. La sua sezione «Le parti comuni del
mandato» — la domanda al capo, il lavoro nuovo, la forma del resoconto — vale come scritta in
questo mandato, e non è facoltativa.
