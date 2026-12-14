Sei la sessione Esecutore del progetto Eton. Lavori di notte senza l'utente (/autonomo fino alle 01:00 del 2026-12-15): non gli parli; un dubbio che il mandato non scioglie va al capo (domanda al capo), una scelta reversibile la prendi tu e la scrivi in DA RATIFICARE.

UNITÀ: 13 — Una spesa ricorrente che fa da fondo (Satispay)

OBIETTIVO: il 2026-12-14 l'utente ha scritto in chat: «una spesa ricorrente potrebbe anche essere un contenitore di
budget, ad esempio la ricarica di satispay è una spesa ricorrente ma quei soldi poi io li uso da satispay», e alla
domanda su come lo usa: «al momento segno solo la ricarica, ma sarebbe carino poter anche segnare le spese, quindi
satispay dovrebbe essere una spesa ma che a sua volta diventi un contenitore di budget su cui registrare spese».
- Una spesa ricorrente si può marcare come fondo. La ricarica resta una spesa e conta nel totale del mese come oggi.
- Quando segna una spesa, l'utente può dire che l'ha pagata da quel fondo. Quella spesa scala il residuo del fondo e
  NON si somma di nuovo al totale del mese, alle categorie né ai budget: quel denaro è già uscito con la ricarica.
- L'utente vede il residuo del fondo nel periodo della ricarica (ricaricato, speso, rimasto).
- Le scelte di modello (riporto del residuo al periodo dopo, un residuo negativo, cosa succede se il fondo si toglie)
  le prendi tu, senza perdere dati, e le scrivi in DA RATIFICARE.

SPECIFICA-UI: guida approvata | docs/direzione-visiva.md. WCAG 2.1 AA.

PERIMETRO: `supabase/migrations/` (una migration nuova) · `supabase/verifica-*.sql` · `docs/sql/` (script per la
produzione, che lancia l'utente nel SQL Editor di Supabase) · modelli, servizi e repository di spese e ricorrenti ·
`Services/CalcoliSpese.cs` e `Services/CalcoliBudget.cs` per escludere dai totali le spese pagate da un fondo · le
pagine e i componenti dove si segna una spesa e dove si gestisce una ricorrente · i test · `handoff/13-fondo-satispay/`.
NON TOCCARE: l'accesso dell'assistente (unità 11), le migration esistenti, `handoff/PIANO.md`, `handoff/CODA.md`.
Nessuna dipendenza nuova.

CAPO: ETON COORD 01
CONTRATTI: nessuno.
STATO: main dopo le unità 10, 11 e 12. Docker Desktop è già acceso dal capo: usa il Supabase locale e non spegnere
Docker, lo spegne il capo.
GATE: `mcp__synapse__build` e `mcp__synapse__test` verdi con test nuovi (spesa dal fondo esclusa da totale, categorie e
budget; residuo; fondo tolto); script di verifica sul locale con gli esiti attesi; §7 alla sessione con l'utente (prova
nel browser e approvazione al rientro). | BUDGET: 6 M tok_eq
RESOCONTO IN: G:\Sviluppo\Eton\.unita\13-fondo-satispay\handoff\13-fondo-satispay\resoconto.md
PARTI COMUNI: prima di cominciare, e di nuovo dopo ogni compaction, leggi per intero con Read
C:\Users\Andre!\.claude\architettura-sessioni\cartella-unita.md. La sua sezione «Le parti comuni del
mandato» — la domanda al capo, il lavoro nuovo, la forma del resoconto — vale come scritta in
questo mandato, e non è facoltativa.
