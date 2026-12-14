Sei la sessione Esecutore del progetto Eton. Lavori con l'utente presente.

UNITÀ: 10 — Il numero grande del registro è il saldo del mese

OBIETTIVO: il 2026-12-14 l'utente ha scritto in chat, sul registro delle spese: «mi esce un numero che non capisco :
"1.385,34 € / Entrate +1.361,00 € · Saldo −24,34 € / Il 18% in più del mese scorso." sembra che sommi le mie entrate
e il negativo, quando in verità dovrebbe essere trattato come un macro budget, ovvero, se prendo 1361 e spendo 361 mi
aspetto di vedere li 1000 in questo caso specifico dovrei vedere -24,34».
- Quando il mese ha entrate, il numero grande in testa al registro (pagina Spese) è il saldo, entrate meno spese, col
  segno; la riga sotto dice in parole chiare entrate e spese del mese. Senza entrate resta il totale speso, come oggi.
- La frase del confronto col mese scorso deve dire di cosa parla (le spese), così non sembra riferita al saldo.
- La Home mostra lo stesso riepilogo: allineala con la stessa regola, senza duplicare il calcolo.
- Scelte di testo e di presentazione sono tue: registrale nel resoconto come «da ratificare».

SPECIFICA-UI: guida approvata | docs/direzione-visiva.md. WCAG 2.1 AA.

PERIMETRO: `Pages/Spese.razor` (solo il riepilogo in testa e la frase del confronto) · `Pages/Home.razor` (solo il
riepilogo del mese) · i loro `.razor.css` · `Services/CalcoliSpese.cs` · i test di `CalcoliSpese` ·
`handoff/10-saldo-registro/`.
NON TOCCARE: `supabase/`, categorie e budget, ricorrenti, `handoff/PIANO.md`, `handoff/CODA.md`.

CAPO: ETON COORD 01
CONTRATTI: nessuno.
STATO: main pubblicato, test 520 (3e2bb0e). Docker spento; questa unità non ne ha bisogno.
GATE: `mcp__synapse__build` e `mcp__synapse__test` verdi, con test nuovi sul riepilogo (mese con entrate, senza
entrate, saldo negativo); §7 con `live-testing` sull'app locale; l'utente guarda e approva. | BUDGET: 3 M tok_eq
RESOCONTO IN: G:\Sviluppo\Eton\handoff\10-saldo-registro\resoconto.md
PARTI COMUNI: prima di cominciare, e di nuovo dopo ogni compaction, leggi per intero con Read
C:\Users\Andre!\.claude\architettura-sessioni\cartella-unita.md. La sua sezione «Le parti comuni del
mandato» — la domanda al capo, il lavoro nuovo, la forma del resoconto — vale come scritta in
questo mandato, e non è facoltativa.
Chiudi chat e resoconto con `COMPLETATO <hash>`, `COMPLETATO nessuna modifica` o `ASPETTA L'UTENTE: <cosa>`, e manda
la stessa riga con SendMessage alla sessione del capo.
