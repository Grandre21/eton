# Brief 3 — riquadri interi sul telefono, due moduli, due frasi, stile delle caselle

FILE: `Shared/NavigazioneSpese.razor.css`, `Shared/RiepilogoPeriodo.razor.css`, `wwwroot/css/app.css`, `Pages/BudgetEdit.razor`,
`Pages/RicorrenteEdit.razor`, `Pages/Privacy.razor`.
PROGETTO: nessuno. Commenti in italiano, solo per il perché che non si vede, brevi.
SPECIFICA-UI: guida approvata il 2026-12-17 | storico/docs/direzione-visiva-area-spese-2026-12-17.md — valori già nei token: `--s1` 4px, `--s2` 8px,
`--s3` 12px, `--s4` 16px, `--alt-pillola` 32px, tocco minimo 44px. Colori, caratteri, raggi e altezze non cambiano. Lo scorrimento orizzontale di
pillole e schede, che la guida prevedeva, si toglie: l'utente ha chiesto il 2026-12-22 che a 390 e 360 px non ci sia niente di tagliato.
WCAG: 2.1 AA
BUDGET DI COMPLESSITÀ: nessuna classe nuova oltre a `.casella`, nessun token nuovo, nessun JS.

1. **`NavigazioneSpese.razor.css`** — togli la media query `(max-width: 899.98px)`: le pillole vanno a capo a ogni larghezza (`flex-wrap: wrap`, già nella
   base). `gap: var(--s3) var(--s1)`: le pillole sono alte 32px con un'area di tocco che sporge 6px sopra e sotto, quindi con 12px fra le righe le aree
   non si sovrappongono (dillo nel commento). Correggi il commento in testa, che dice che la riga scorre.
2. **`RiepilogoPeriodo.razor.css`** — togli la media query `(max-width: 899px)` e il suo commento. `.riepilogo3` con `flex-wrap: wrap`; le schede
   `flex: 1 1 140px; min-width: max-content`. Risultato: a 390 e 360 px Uscite ed Entrate affiancate e Saldo intero sotto; tre in riga da circa 480px;
   una cifra lunga manda a capo la scheda invece di uscire. Commento breve col perché.
3. **`app.css`**
   - Riga ~3093: il commento «Stessa soglia di NavigazioneSpese.razor.css» non è più vero: rimanda alla media query `min-width: 900px` che segue.
   - Righe 1927-1930, caselle. Quelle spente restano come sono (chi non può modificare). Quelle attive arrivano come
     `<label class="casella"><input type="checkbox" data-casella="N"></label>` dentro `li.task-list-item`:
     `.markdown .casella { display: inline-flex; align-items: center; justify-content: center; width: 44px; height: 44px; margin-left: -12px; vertical-align: middle; cursor: pointer; }`,
     input 20×20px con `margin: 0` (batti la regola `.markdown .task-list-item input`), `[aria-busy="true"]` con `opacity: .5`. Aggiorna il commento: ora si
     spuntano in «Vedi la nota», spente per chi non può modificare. Il contorno del fuoco è la regola globale `:focus-visible`: non toccarla.
   - Dopo `.app-layout.con-tasto-segna` (riga 3057): sotto `max-width: 899.98px`, nella pagina che ha il modulo della ricorrente (`.campi-ricorrente`) il tasto fisso
     «Segna spesa» non si mostra, perché copre i campi («Dal»); lì il fondo ha già il suo «Segna una spesa» in cima. Con `:has()`, già usato alla riga 402:
     `html:has(.campi-ricorrente) .tasto-segna { display: none; }`, e lo spazio riservato torna quello senza tasto: `padding-bottom` di
     `.app-layout.con-tasto-segna:has(.campi-ricorrente)` = valore della riga 611, `scroll-padding-bottom` di `html:has(.campi-ricorrente)` = valore della riga 401 (la
     specificità deve battere la riga 402). Da 900px in su nulla cambia.
4. **`BudgetEdit.razor`** righe 120 e 176: `class="campo campo-dinamico"` sulle label «Descrizione» e «Durata» (classe esistente, `app.css:1122`, 12px sopra e sotto).
5. **`RicorrenteEdit.razor`** riga 360: la spiegazione della carta con le frasi per ciò che si ripete, come `Shared/PannelloSpesa.razor:133-138`:
   `PagataCon.SpiegaRate(Voce(scelta), inizio ?? DateTime.Today)` se `Piano`, altrimenti `PagataCon.SpiegaRicorrente(Voce(scelta), inizio ?? DateTime.Today)`.
6. **`Privacy.razor`** riga 31: la voce «Sul tuo dispositivo» diventa: la sessione d'accesso, lo spazio che stavi usando, l'ultima carta con cui hai segnato una
   spesa in ciascuno spazio (per riproportela), e per pochi istanti durante l'accesso un codice di verifica. La chiusa «Si cancellano quando premi “Esci”.» resta.
   Nel commento in testa aggiungi la fonte `Services/UltimaCarta.cs` accanto alle altre.

NON TOCCARE: `Shared/SegnaSpesa.cs`, `Layout/`, `Shared/PannelloSpesa.razor`, `docs/`, `storico/`, `Pages/NoteEdit.razor`, i test, ogni altro file.
verifica: `mcp__synapse__diagnostics` sui `.razor` toccati; `mcp__synapse__build`/`test` **li lancia solo la sessione** (mandato), tu no. Nessun browser.
RITORNO: FATTO / DEVIAZIONI / VERIFICA / NOTE.
