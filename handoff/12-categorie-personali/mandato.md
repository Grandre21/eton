Sei la sessione Esecutore del progetto Eton. Lavori di notte senza l'utente (/autonomo fino alle 01:00 del 2026-12-15): non gli parli; un dubbio che il mandato non scioglie va al capo (domanda al capo), una scelta reversibile la prendi tu e la scrivi in DA RATIFICARE.

UNITÀ: 12 — Categorie di spesa personalizzate, usabili nei budget

OBIETTIVO: il 2026-12-14 l'utente ha scritto in chat: «le categorie di spesa sono un po limitanti, sarebbe utile fare
una tabella delle categorie personali, cosi se voglio impostare ad esempio "pranzo lavoro" nei budget scala solo sulle
spese che registro su quella categoria specifica e non vado a mischiarlo ad altro».
- L'utente crea, rinomina e toglie categorie sue, oltre a quelle fisse di oggi; le sceglie quando segna una spesa e
  quando imposta un budget, e il budget di una categoria scala solo le spese di quella categoria.
- Scelta del capo, da ratificare: le categorie aggiunte appartengono allo spazio (i budget sono per spazio, e in uno
  spazio condiviso tutti i membri devono vedere le stesse categorie); nello spazio Personale sono di fatto dell'utente.
  Se la ricognizione mostra un motivo per legarle alla persona, chiedi al capo prima di scrivere.
- Una migration nuova con la tabella, le regole per riga (RLS) come le altre tabelle dello spazio, un tetto sul numero
  di categorie e sulla lunghezza del nome coerente con quello delle spese, e la sezione corrispondente in uno script
  `supabase/verifica-*.sql` lanciato sul Supabase locale (Docker lo avvii tu e lo spegni a fine lavoro).
- Cosa succede alle spese e ai budget quando una categoria si rinomina o si toglie: decidilo tu senza perdere dati, e
  registralo «da ratificare».
- Lo script per la produzione va in `docs/sql/` col nome della regola globale: lo lancia l'utente nel SQL Editor di
  Supabase.

SPECIFICA-UI: guida approvata | docs/direzione-visiva.md. WCAG 2.1 AA.

PERIMETRO: `supabase/migrations/` (una migration nuova) · `supabase/verifica-*.sql` · `docs/sql/` ·
`Services/CategorieSpesa.cs`, `Services/CalcoliBudget.cs` e i servizi e repository che servono per leggere e scrivere
le categorie · le pagine e i componenti dove si sceglie una categoria (spesa, pannello, tabella, budget, ricorrente) e
un punto dove gestirle · i test · `handoff/12-categorie-personali/`.
NON TOCCARE: il riepilogo in testa a Spese e Home (unità 10), l'accesso dell'assistente (unità 11), le migration
esistenti, `handoff/PIANO.md`, `handoff/CODA.md`. Nessuna dipendenza nuova.

CAPO: ETON COORD 01
CONTRATTI: nessuno.
STATO: main dopo le unità 10 e 11. Docker Desktop è già acceso dal capo: usa il Supabase locale e non spegnere Docker, lo spegne il capo. «Docker lo avvii tu e lo spegni» qui sopra vale così.
GATE: `mcp__synapse__build` e `mcp__synapse__test` verdi con test nuovi; script di verifica sul locale con gli esiti
attesi; §7 alla sessione con l'utente (prova nel browser e approvazione al rientro). | BUDGET: 6 M tok_eq
RESOCONTO IN: G:\Sviluppo\Eton\.unita\12-categorie-personali\handoff\12-categorie-personali\resoconto.md
PARTI COMUNI: prima di cominciare, e di nuovo dopo ogni compaction, leggi per intero con Read
C:\Users\Andre!\.claude\architettura-sessioni\cartella-unita.md. La sua sezione «Le parti comuni del
mandato» — la domanda al capo, il lavoro nuovo, la forma del resoconto — vale come scritta in
questo mandato, e non è facoltativa.
