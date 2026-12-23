# Per i revisori dell'unità 60
Radice (worktree): `G:\Sviluppo\Eton\.claude\worktrees\nice-northcutt-29ae04`. Diff: `git -C <radice> diff HEAD -- <file>` (i file nuovi ci sono già, segnati con -N).
Leggilo a pezzi, per file: è 2269 righe aggiunte e 1521 tolte. Per il codice di prima: `git -C <radice> show HEAD:<file>`.
Brief degli autori: `brief-comune.md` e `brief-implementer-2..6.md` in questa cartella. Blazor WebAssembly + Supabase; PROGETTO: nessuno (convenzioni dal codice vicino). WCAG 2.1 AA.
Test: 1189 verdi, 0 falliti. Non lanciare build né test, non aprire un browser, non modificare niente. Un dubbio sulla sola resa: riga `NON VERIFICABILE — per live-testing/ui-critic: …`.

REGOLE DI PRIORITÀ (l'utente ha fretta, giro unico): prima di tutto **funzioni che c'erano e non ci sono più**, dati sbagliati, scritture sbagliate, pulsanti o fuochi rotti, testi falsi. La sola pulizia in fondo e breve.

Già noti, non ripeterli:
- manca la fascia di sfondo di `.rich-sezione` in `app.css`;
- `Pages/Spese.razor:463`: dopo una spesa segnata dal limite si naviga a `expenses/budgets`, dove i limiti non ci sono più;
- `PannelloAllineamento.razor.css` è vuoto; `--dettaglio-largo` in `app.css` non è più usata.

Call-site da controllare (da `mcp__synapse__impact`): `CalcoliCarte.Elenco` (ora riempie `VoceCarta.ValoreOggi`), `CalcoliCarte.InvestimentiDi` → `Pages/Budget.razor:390`, `NelleSezioni` (solo commento o formula?), `CalcoliPassaggi.AvvisiArchiviazione` (testo).
