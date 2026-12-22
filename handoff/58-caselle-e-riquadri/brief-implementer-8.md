# Brief 8 — la casella in una colonna sua

Radice: `G:\Sviluppo\Eton`. PROGETTO: nessuno. Niente build, test, browser: li lancia la sessione. I test non si modificano.
SPECIFICA-UI: guida approvata il 2026-12-17 | `storico/docs/direzione-visiva-2026-12-17.md` (nessun colore o carattere cambia; valori di resa qui sotto, dal capo).
WCAG: 2.1 AA.

File: `wwwroot/css/app.css` (solo il blocco delle caselle, righe 1927-1934) e `Services/MarkdownRenderer.cs` (solo il `ReplaceBy` in `InHtml`).
NON toccare: `note-editor.js`, `NoteEdit.razor`, il tasto fisso, il fuoco.
Budget: nessun tipo, metodo o variabile CSS globale nuovi.

Difetti misurati a 390 px: la casella alta 44 px sta dentro la riga, quindi una voce che va a capo ha 35 px fra le righe invece di 24 e la seconda
riga riparte sotto la casella (x 36 contro 68); una casella figlia rientra di 3 px; quelle spente sono 13×13 con righe di 24 px.

## 1. `Services/MarkdownRenderer.cs`
La casella spenta esce dentro `<span class="casella">…</span>`, come quella attiva esce dentro `<label class="casella">…</label>`. Attributi
dell'`<input>` invariati. Commento di una riga: attiva e spenta occupano lo stesso spazio, così la lista non si sposta quando un conflitto le spegne.

## 2. `wwwroot/css/app.css`
La casella che apre una voce esce dal flusso e sta a sinistra; il testo ha una colonna sua:

    .markdown .task-list-item {
        --sopra: calc((44px - 1.5em) / 2);
        position: relative;
        list-style: none;
        margin-left: -1.3rem;
        min-height: 44px;
        padding: var(--sopra) 0 0 2rem;
    }
    .markdown .task-list-item > ul,
    .markdown .task-list-item > ol { margin-top: var(--sopra); }

    .markdown .casella { …come oggi, senza cursor… }
    .markdown .task-list-item > .casella:first-child,
    .markdown .task-list-item > p:first-child > .casella:first-child { position: absolute; top: 0; left: 0; }
    .markdown label.casella { cursor: pointer; }
    .markdown .casella input { width: 20px; height: 20px; min-height: 0; margin: 0; }

- `1.5em` è l'interlinea del corpo (riga 367): così la prima riga è centrata sui 44 px della casella. `--sopra` serve in due posti.
- Il margine sopra la lista figlia tiene l'area della prima figlia sotto quella della madre: la madre di una riga arriva a 34 px, l'area a 44.
- `left: 0` col `margin-left: -12px` che `.casella` ha già: il quadratino visibile resta dov'è oggi, a filo della voce.
- La forma con `p` è quella delle liste con righe vuote fra le voci.
- La regola `.task-list-item input` sparisce, assorbita. Resta `aria-busy`.
- Commenti brevi sul perché della colonna, delle aree che non si sovrappongono e del margine della lista figlia.

Valori attesi: x del testo = x della voce + 32 px su ogni riga; 24 px fra le righe; 44 px minimi per voce; casella figlia rientrata di circa 35 px.

Verifica: `mcp__synapse__diagnostics` su `Services/MarkdownRenderer.cs`.
Ritorno: `FATTO / DEVIAZIONI / VERIFICA / NOTE`.
