UNITÀ: 60 — L'area spese alla guida nuova
CAPO: local_60dd27d5-940a-47dc-9bd1-5ab5e7cc403c (coordinatore di Eton)

OBIETTIVO: tutta l'area spese ha la grafica nuova, più morbida e accogliente, nei tre aspetti. Parole dell'utente (2026-12-22, chat):
«mi sembra ancora un applicazione molto tecnica, servirebbe magari rifare la grafica in generale per renderla un po piu morbida e
accogliente»; «nel layout da telefono considera che quando devi scrivere si alza la tastiera»; «ho bisogno di finire in fretta».

COSA DEVE ESSERE VERO:
1. Movimenti, tabella, carte, ogni mese, limiti, categorie e i loro pannelli corrispondono alla pagina di riferimento per struttura,
   componenti e testi (§4, §7), usano solo le variabili e si leggono in Luce, Sera e Colori. «Limite» al posto di «budget» in ciò che si legge.
2. Nessuna funzione di oggi si perde. Ciò che la pagina di riferimento mostra e l'app non sa ancora fare (la cifra «Puoi ancora
   spendere», la carta su cui arriva un'entrata, gli obiettivi, le procedure guidate, la spesa in due gesti) non si finge: lo fanno
   le unità 63-66. Elencalo nel resoconto.
3. Con la tastiera aperta ogni campo dei pannelli e il suo pulsante di salvataggio restano raggiungibili (§6), con lo stato della 59.
4. Risolti questi difetti già misurati: a 900 px il tasto fisso copre in parte «Dal»; a 1280x800 «Differenza» finisce 13 px sotto il bordo
   tornando nel campo; spazi di 24 px diversi fra limiti e riepilogo a 1280; margini diversi fra le righe del riepilogo; gli investimenti
   mostrano cifre diverse fra «Allinea» e la pagina dei limiti; un tocco durante «Salva» si perde.

PERIMETRO: `Pages/Spese*`, `Pages/SpesaEdit.razor`, `Pages/Budget*`, `Pages/Ricorrent*`, `Pages/RicorrenteEdit.razor`, `Pages/Categorie.razor`;
`Shared/Pannello*` tranne `PannelloPrimiPassi`, `Shared/SchedaCarta*`, `DettaglioSpesa*`, `NavigazioneSpese*`, `RiepilogoPeriodo*`, `ChipFiltro*`,
`Guadagno`, `BancaComprende`, `Griglia*`; `wwwroot/js/pannelli.js`; `Eton.Tests/`; `handoff/60-spese-guida-nuova/`.
`wwwroot/css/app.css` e gli altri componenti di `Shared/` sono comuni con la 61, che lavora adesso in un altro worktree: puoi cambiarli tu,
ma solo quanto serve, in commit piccoli e separati, e lo elenchi nel resoconto. Lo stile di una pagina sta nel suo `.razor.css`.
NON TOCCARE: le altre `Pages/`, `Layout/`, `supabase/`, `docs/`, `storico/`, `handoff/PIANO.md`, `handoff/CODA.md`. Nessuna migration, nessuna
dipendenza. I calcoli in `Services/` non cambiano, salvo il difetto degli investimenti del punto 4, con un test.
CONTRATTI: variabili, attributo dell'aspetto e stato «tastiera aperta» sono quelli della 59 (`handoff/59-tre-aspetti/resoconto.md`, che porta
anche l'elenco di ciò che resta da rifare).
GUIDA: `docs/direzione-visiva.md`, da leggere per intero, e `docs/direzione-visiva.html`, la pagina approvata: se differiscono valgono i valori
della pagina. Le guide in `storico/` non valgono più. Tono dei testi §7, divieti §8.
DALLA 59, a te: l'elenco «Area spese (60)» del suo resoconto, `Pages/Categorie.razor` («Salva» senza «Salvo…») e il residuo 4
(`Shared/Richiudibile.razor.css`). I residui 1-3 e `ConfermaAzione` sono della 61. Gli alias vecchi in `:root` non si tolgono: smetti solo di usarli.
STATO: 59 chiusa (2aca850) e 62 unita in main (7954387), test verdi. Parti dalla punta di main. Lavori in un worktree tuo, sul tuo branch; committi lì, solo i tuoi file. **Nessun push,
nessuna unione in main**: le fa il capo, e 59, 60 e 61 si pubblicano insieme.

PROVA NEL BROWSER: la fa il capo con l'app di prova. Non avviare Docker né l'app. In `SCOSTAMENTI` l'elenco esatto dei passi col
risultato atteso, a 390 e 1280 px, nei tre aspetti.
GATE: `mcp__synapse__test` verde sul tuo worktree. La build la lancia solo la tua sessione, non gli implementer.
BUDGET: 0,6 M tok_eq
RESOCONTO IN: `handoff/60-spese-guida-nuova/resoconto.md` nel tuo worktree, committato; il suo testo di chiusura anche con SendMessage al CAPO.
PARTI COMUNI: prima di cominciare, e di nuovo dopo ogni compaction, leggi per intero con Read
C:\Users\Andre!\.claude\architettura-sessioni\cartella-unita.md. La sua sezione «Le parti comuni del
mandato» — la domanda al capo, il lavoro nuovo, la forma del resoconto — vale come scritta in
questo mandato, e non è facoltativa.
