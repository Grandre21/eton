# Brief 7 — ritocchi dei rilievi sul brief 6

PROGETTO: nessun CLAUDE.md di progetto; convenzioni come nei brief 5 e 6 (`handoff/16-registro-schede/brief-implementer-6.md`). Worktree `G:\Sviluppo\Eton\.unita\16-registro-schede`, path relativi a lì. Sei l'unico agente che scrive: puoi compilare e lanciare i test.
SPECIFICA-UI: guida approvata il 2026-12-17 | `docs/direzione-visiva-area-spese.md`. WCAG: 2.1 AA

## 1. Un nome solo per «entrata in verde»

- `Pages/Spese.razor:681`: `<span class="importo num @(entrata ? "verde" : dalFondo ? "dal-fondo" : null)">`. Il markup intorno resta com'è.
- `wwwroot/css/app.css:3135`: togli `.riga-s .importo.entrata { color: var(--secondario); }`. Verifica prima con Grep che `importo` + `entrata` non abbiano altri usi nei `.razor`. `Shared/DettaglioSpesa.razor` usa `.dtt-importo.entrata`, con una regola sua, e non si tocca.

## 2. Commenti del dettaglio in `Pages/Spese.razor`

- Sopra il campo (`:308-310`):
  ```
  // La spesa aperta nel dettaglio laterale (null = chiuso). Leggi la chiude subito al cambio
  // di spazio; altrimenti la ricerca fra le spese solo a lettura finita: durante la rilettura
  // speseDelMese è vuoto, e cercarla lì chiuderebbe e riaprirebbe la scheda rubando il fuoco.
  ```
- Sopra il blocco a lettura riuscita (`:545-546`):
  ```
  // Stesso spazio (al cambio di spazio è già chiuso, v. sopra): a lettura riuscita si aggiorna
  // con la nuova istanza, e se la spesa non c'è più (eliminata, altro mese) si chiude.
  ```

## 3. Residui nei CSS

- `Pages/Ricorrenti.razor.css:4-6`: il commento sullo scope del markup delle sezioni richiudibili vale per tutto il file. Togli la riga vuota fra il commento e `.griglia-ric`, e lascia il commento in testa.
- `Pages/Spese.razor.css:41-42`: togli una delle due righe vuote consecutive.

## NON toccare

Tutto il resto. Nessun altro file.

## Budget di complessità

Nessun tipo, metodo o classe CSS nuovi.

verifica: `mcp__synapse__diagnostics` sui file toccati, poi `mcp__synapse__build`/`test` con `root=G:\Sviluppo\Eton\.unita\16-registro-schede`; `dotnet build|test` in shell lo nega `hooks/build-via-synapse.ps1`, e solo se il tool synapse fallisce si rilancia con `SYNAPSE_DOWN=1` davanti (PowerShell: `$env:SYNAPSE_DOWN=1;`), detto nel resoconto.

Formato del ritorno: `FATTO / DEVIAZIONI / VERIFICA / NOTE`, oppure `BLOCKED: <domanda>`.
