Sei la sessione Esecutore del progetto Eton. Lavori senza l'utente (/autonomo fino alle 03:00 del 2026-12-19): non gli parli; un dubbio che il mandato non scioglie va al capo (domanda al capo), una scelta reversibile la prendi tu e la scrivi in DA RATIFICARE.

UNITÀ: 20 — Ritocchi del registro spese rimasti dall'unità 18

OBIETTIVO: il 2026-12-18 l'utente ha chiesto in chat «procedi in modo /autonomo fino a completamento di tutto il
lavoro». L'unità 18 (`handoff/18-correzioni-spese/resoconto.md`, sezione «Cosa non va») ha lasciato due difetti visibili:
1. A 1280px resta una striscia di 15px a destra, riservata alla barra di scorrimento (`html { scrollbar-gutter:
   stable; }`, `wwwroot/css/app.css:399`), dove il velo del dettaglio (`.velo-dtt`, `Shared/DettaglioSpesa.razor.css`)
   e il fuori-popover dei filtri (`.fuori`, `Shared/ChipFiltro.razor.css`) non arrivano; per lo stesso motivo il
   dettaglio laterale sta 15px più a sinistra dei valori della guida. Il velo deve coprire tutta la finestra e il
   dettaglio stare a `var(--s4)` dal bordo destro visibile, senza far saltare la pagina quando si apre.
2. A 390px un popover dei filtri a chip aperto copre i chip della riga sotto. La guida dell'area spese
   (`docs/direzione-visiva-area-spese.md`, sezione dei filtri) vince: il popover resta 8px sotto il suo chip e largo al
   massimo 320px; fai in modo che non nasconda i chip che servono, o, se la guida non lo scioglie, scegli tu e scrivilo
   in DA RATIFICARE.

SPECIFICA-UI: `docs/direzione-visiva-area-spese.md` (vince per l'area spese), poi `docs/direzione-visiva.md`. Solo i due
punti; ogni altra differenza di resa è un difetto.

PERIMETRO: `wwwroot/css/app.css` · `Shared/DettaglioSpesa.razor.css` · `Shared/ChipFiltro.razor.css` (e
`Shared/ChipFiltro.razor` solo se il markup del popover lo richiede) · `Pages/Spese.razor.css` · `Layout/MainLayout.razor`
solo se serve spostare un elemento fisso · `.synapse/memory/` · `handoff/20-ritocchi-registro/`.
NON TOCCARE: `Pages/Spese.razor`, `Pages/Budget.razor`, `Shared/DettaglioSpesa.razor`, `Shared/PannelloSpesa.razor`,
`Services/`, `Models/`, `supabase/` (li tocca in parallelo l'unità 19 o dopo la 21), `handoff/PIANO.md`,
`handoff/CODA.md`. Nessuna dipendenza nuova.

CAPO: ETON COORD 01
CONTRATTI: nessuno.
STATO: main a 17f4e35 più i commit del piano (test 609 su main). In parallelo gira l'unità 19 (carte: modelli, servizi,
migration), a file disgiunti. Docker spento e non serve.
GATE: `mcp__synapse__build` e `mcp__synapse__test` verdi (609 o più); il §7 nel browser lo fa il coordinatore con
l'utente al rientro: nel resoconto scrivi, per ciascuno dei due punti, cosa guardare e a quale larghezza, con i valori
attesi letti dal foglio di stile. Non scrivere nel database. Non compilare in parallelo a un
implementer: compila tu a fine giro.
BUDGET: 2 M tok_eq
RESOCONTO IN: G:\Sviluppo\Eton\.unita\20-ritocchi-registro\handoff\20-ritocchi-registro\resoconto.md
PARTI COMUNI: prima di cominciare, e di nuovo dopo ogni compaction, leggi per intero con Read
C:\Users\Andre!\.claude\architettura-sessioni\cartella-unita.md. La sua sezione «Le parti comuni del
mandato» — la domanda al capo, il lavoro nuovo, la forma del resoconto — vale come scritta in
questo mandato, e non è facoltativa.
