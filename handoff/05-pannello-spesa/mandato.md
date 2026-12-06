UNITÀ: 05 (lotto 3) — Segnare una spesa in un pannello, con l'attesa visibile

OBIETTIVO: dalla Home e da Spese il tasto «+ Segna spesa» (con la scritta, non solo l'icona) apre l'inserimento in un
pannello sopra la pagina — dal basso sotto 900px, da destra sopra — come nella guida (componente «Pannello «Segna una
spesa»»), invece di cambiare pagina; «Salva» resta sempre visibile in fondo al pannello; al salvataggio il pulsante
mostra l'attesa («Salvo…» con la rotella), i campi si disabilitano, un secondo clic non crea una seconda spesa, poi il
pannello si chiude e compare l'avviso «Segnata: …». «A rate» e «Ricorrente» stanno in una riga chiusa «Si ripete o è a
rate?» con una frase semplice per ciascuno (voce 4 di `handoff/analisi-2026-12-06/semplificazione.md`). La pagina di
modifica di una spesa esistente e ogni indirizzo diretto continuano a funzionare: nessuna funzione si perde.

SPECIFICA-UI: guida approvata il 2026-12-06 | docs/direzione-visiva.md (pannello, tasto «+», avviso a scomparsa, durate e
curve di moto). Riferimento navigabile: `docs/direzione-visiva.html`. WCAG: 2.1 AA (il pannello si chiude con Esc e
riporta il fuoco al tasto che l'ha aperto).

PERIMETRO: `Pages/SpesaEdit.razor` (+ `.razor.css`) · componente nuovo del pannello in `Shared/` · `Layout/MainLayout.razor`
per il tasto «+» · `Pages/Spese.razor` solo per aprire il pannello · `Pages/Home.razor` solo per aprire il pannello ·
`wwwroot/css/app.css` solo classi nuove del pannello e del tasto (le variabili di `:root` restano come le ha lasciate
l'unità 03) · `Eton.Tests/` · `handoff/05-pannello-spesa/`.
NON TOCCARE: `Pages/SpaceDetail.razor`, `Pages/Spaces.razor`, `Pages/Benvenuto.razor`, `Pages/NoteEdit.razor`,
`Pages/RicorrenteEdit.razor`, `supabase/`, `docs/`, `handoff/PIANO.md`, `handoff/CODA.md`.

CAPO: ETON COORD 01
CONTRATTI: nessuno con l'unità 06, che gira insieme a file disgiunti.
STATO: lotti 1 e 2 uniti su main (resoconti in `handoff/01-…` … `handoff/04-…`). L'unità 03 ha portato le variabili
della guida in `app.css`; l'unità 04 ha toccato `Home.razor` e `Spese.razor` per le semplificazioni: leggi i loro
resoconti prima del brief.
GATE: `mcp__synapse__build` e `mcp__synapse__test` verdi. §7 alla sessione con l'utente. | BUDGET: 15 M tok_eq
RESOCONTO IN: G:\Sviluppo\Eton\.unita\05-pannello-spesa\handoff\05-pannello-spesa\resoconto.md
PARTI COMUNI: prima di cominciare, e di nuovo dopo ogni compaction, leggi per intero con Read
C:\Users\Andre!\.claude\architettura-sessioni\cartella-unita.md. La sua sezione «Le parti comuni del
mandato» — la domanda al capo, il lavoro nuovo, la forma del resoconto — vale come scritta in
questo mandato, e non è facoltativa.
