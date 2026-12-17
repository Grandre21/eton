Sei la sessione Esecutore del progetto Eton. Lavori senza l'utente (/autonomo fino alle 22:00 del 2026-12-17): non gli parli; un dubbio che il mandato non scioglie va al capo (domanda al capo), una scelta reversibile la prendi tu e la scrivi in DA RATIFICARE.

UNITÀ: 16 — Registro e ricorrenti a schede richiudibili

OBIETTIVO: il 2026-12-17 l'utente ha scritto in chat: «migliorerei la gestione di spese che secondo me sta diventando
tanto grande per il poco spazio che le abbiamo dato», e sulla guida dell'area spese: «in generale usiamo piu card e
componenti collassabili nelle spese e meno tabella excel». Porta nel codice, per l'area spese, la guida approvata:
- Sotto-navigazione delle spese a pillole: Registro, Ricorrenti, Budget e fondi, Categorie, Vista tabella (per ultima;
  «Tabella» diventa «Vista tabella» anche nella navigazione).
- Registro: in testa tre schede piccole (uscite, entrate, saldo del periodo); una riga di filtri a chip con popover
  (periodo, categoria, chi ha pagato, pagata da: soldi propri o fondo, testo); un giorno = una scheda richiudibile col
  numero di movimenti e il totale nell'intestazione, oggi e ieri aperti, gli altri chiusi, tutti aperti con un filtro
  attivo; dentro, righe-scheda con icona della categoria, descrizione, «categoria · chi», importo a destra; le spese
  pagate da un fondo col segno «dal fondo <nome>», fuori dai totali; in fondo una scheda «In arrivo» con le ricorrenti
  attese del mese, righe attenuate.
- Dettaglio di una spesa: da 900px una scheda laterale a destra, senza velo, la lista resta visibile, si chiude col
  pulsante e con Escape; sotto 900px il pannello dal basso che la guida già usa. Modifica ed eliminazione come oggi.
- Ricorrenti: schede in sezioni richiudibili Fondi, Uscite fisse, Entrate, Rate, col totale al mese in testa; il fondo
  mostra il rimasto.
- Le regole di calcolo e le funzioni di salvataggio NON cambiano; la vista tabella resta com'è (cambia solo il nome).

SPECIFICA-UI: guida approvata | `docs/direzione-visiva-area-spese.md` (prevale per quest'area) e `docs/direzione-visiva.md`;
pagina di riferimento `docs/direzione-visiva.html`, pagine Spese, Ricorrenti e dettaglio. WCAG 2.1 AA.

PERIMETRO: la pagina del registro delle spese e il suo foglio di stile · la pagina delle ricorrenti e il suo foglio di
stile · la sotto-navigazione delle spese e la navigazione principale per il solo nome «Vista tabella» · il pannello
d'inserimento della spesa per il solo dettaglio laterale · componenti condivisi nuovi (chip di filtro, riepilogo,
scheda del dettaglio) coi loro fogli di stile · in `wwwroot/css/app.css` le classi comuni delle righe-scheda, del
rimasto (positivo, zero, negativo), della barra oltre il limite e dell'avvertenza, portate lì da `Pages/Budget.razor.css`
e `Pages/Home.razor.css`, che per questo solo spostamento puoi toccare, e l'icona d'avviso in `Shared/Icona.razor` · i
test · `handoff/16-registro-schede/`.
NON TOCCARE: `supabase/`, le regole di calcolo dei totali e dei fondi, la vista tabella oltre al nome, la pagina
«Budget e fondi» e la Home (unità 15), `handoff/PIANO.md`, `handoff/CODA.md`. Nessuna dipendenza nuova.

CAPO: ETON COORD 01
CONTRATTI: riusa `Shared/Richiudibile.razor` (con `FormaRichiudibile`), `Shared/Cifra.razor` e
`SegnaSpesa.Apri(..., fondo)` nati nell'unità 15, come li descrive la sezione CONTRATTI di
`handoff/15-budget-e-fondi/resoconto.md`; se non bastano, li estendi senza cambiare il loro uso in «Budget e fondi» e in
Home, e lo scrivi in CONTRATTI. Le classi comuni che sposti in app.css devono rendere identiche «Budget e fondi» e
Home. Il progetto non ha un'icona per categoria: la riga-scheda usa un'icona generica o l'iniziale della categoria,
scelta tua da ratificare.
STATO: main dopo l'unione dell'unità 15. Nessuna migration. Docker spento e non serve.
GATE: `mcp__synapse__build` e `mcp__synapse__test` verdi, con test nuovi sul raggruppamento per giorno (totali che
escludono le spese dal fondo, ordine, giorni aperti di default) e sui filtri; §7 alla sessione con l'utente (la prova
nel browser chiede il suo login): le righe NON VERIFICABILE dei revisori vanno in SCOSTAMENTI per il brief di
live-testing e ui-critic. Non compilare in parallelo a un implementer: compila tu a fine giro. | BUDGET: 6 M tok_eq
RESOCONTO IN: G:\Sviluppo\Eton\.unita\16-registro-schede\handoff\16-registro-schede\resoconto.md
PARTI COMUNI: prima di cominciare, e di nuovo dopo ogni compaction, leggi per intero con Read
C:\Users\Andre!\.claude\architettura-sessioni\cartella-unita.md. La sua sezione «Le parti comuni del
mandato» — la domanda al capo, il lavoro nuovo, la forma del resoconto — vale come scritta in
questo mandato, e non è facoltativa.
