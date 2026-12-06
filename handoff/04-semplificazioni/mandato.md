UNITÀ: 04 (lotto 2) — Semplificazioni d'uso piccole, senza perdere funzioni

OBIETTIVO: le voci a costo piccolo di `handoff/analisi-2026-12-06/semplificazione.md`, nelle pagine dell'app, ognuna
osservabile da un utente poco pratico: voce 1 (rate: «Ultima rata: <data> · ne restano N» nella riga e nel dettaglio;
«N pagate su M» al posto di «rata N/M»); voce 2 passi a e b (editor delle note: tasti coi nomi interi, nessun segno nel
testo d'esempio, Invio dopo una casella ne crea un'altra e su una casella vuota chiude la lista); voce 6 (la riga di un
budget in Home porta alla pagina Budget; «Filtro attivo» diventa «Stai vedendo solo: … · Mostra tutto»); voce 8
(confronto col mese in Home in forma corta con la freccia e una frase in parole; nei budget «Hai superato di X € il
limite di Y €»); voce 10 (aiuto «Tocca una spesa per modificarla» in cima alla lista; budget già esistente → «Modificalo»
al posto del rifiuto). Ogni voce dice nel resoconto cosa resta intatto. Le voci 3, 4, 5, 7 non sono di questa unità.

SPECIFICA-UI: guida approvata il 2026-12-06 | docs/direzione-visiva.md (componente «Confronto col mese scorso (forma
corta)» e regole d'uso). WCAG: 2.1 AA. Il calcolo delle date delle rate sta dove sta oggi la logica delle ricorrenti:
un test nuovo la prova (`TEST NUOVO:` nel brief).

PERIMETRO: `Pages/Ricorrenti.razor` (+ `.razor.css`), `Pages/RicorrenteEdit.razor`, `Pages/NoteEdit.razor`,
`Shared/MarkdownView.razor` solo se serve alla voce 2, `Pages/Home.razor`, `Pages/Budget.razor`, `Pages/BudgetEdit.razor`,
`Pages/Spese.razor`, `Shared/NavigazioneSpese.razor` (+ `.razor.css`), i servizi che calcolano rate e confronto se
serve (`Services/`, esclusi `SpaceRepository.cs` e `AuthStateService.cs`), `Eton.Tests/` · `handoff/04-semplificazioni/`.
NON TOCCARE: `wwwroot/css/app.css`, `Layout/`, `Shared/Navigazione.razor`, `Shared/TestataPagina.razor` (sono
dell'unità 03), `Pages/SpaceDetail.razor`, `Pages/Spaces.razor`, `Pages/Profile.razor`, `Pages/SpesaEdit.razor` (lotto
3: pannello d'inserimento), `supabase/`, `docs/`, `handoff/PIANO.md`, `handoff/CODA.md`.

CAPO: ETON COORD 01
CONTRATTI: nessuno con l'unità 03; usi le classi globali di `app.css` come sono, senza rinominarle; stili nuovi solo
nei `.razor.css` del perimetro.
STATO: lotto 1 (01-inviti-sicuri, 02-informativa-account) unito su main: resoconti in `handoff/01-inviti-sicuri/` e
`handoff/02-informativa-account/`.
GATE: `mcp__synapse__build` e `mcp__synapse__test` verdi. §7 alla sessione con l'utente. | BUDGET: 15 M tok_eq
RESOCONTO IN: G:\Sviluppo\Eton\.unita\04-semplificazioni\handoff\04-semplificazioni\resoconto.md
PARTI COMUNI: prima di cominciare, e di nuovo dopo ogni compaction, leggi per intero con Read
C:\Users\Andre!\.claude\architettura-sessioni\cartella-unita.md. La sua sezione «Le parti comuni del
mandato» — la domanda al capo, il lavoro nuovo, la forma del resoconto — vale come scritta in
questo mandato, e non è facoltativa.
