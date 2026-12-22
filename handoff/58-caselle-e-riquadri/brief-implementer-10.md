# Brief 10 — solo la casella che apre la voce va in colonna (BH7, BH9)

Radice: `G:\Sviluppo\Eton`. PROGETTO: nessuno. Niente build, test, browser: li lancia la sessione. I test non si modificano.
SPECIFICA-UI: guida approvata il 2026-12-17 | `storico/docs/direzione-visiva-2026-12-17.md` (nessun colore o carattere cambia).
WCAG: 2.1 AA.
File: `Services/MarkdownRenderer.cs` (`InHtml` e un metodo privato), `wwwroot/css/app.css` (solo il blocco delle caselle, righe 1927-1951).
Budget: un metodo privato nuovo, nessun tipo.

Difetto: `:first-child` ignora il testo, quindi in `- sì [ ] no [ ]` la prima casella salta davanti a «sì». E una casella rimasta in riga alza la
riga a 44 px.

## 1. `Services/MarkdownRenderer.cs`
`private static bool ApreLaVoce(TaskList casella)`: vero se prima della casella non c'è niente nella sua voce. Si risale dall'inline finché
`PreviousSibling` è null fino alla radice (così vale anche dentro grassetto e link); la radice ha `ParentBlock`, e quel blocco dev'essere il primo del
suo contenitore (`blocco.Parent![0] == blocco`). In `InHtml` la classe è `casella` se apre la voce, altrimenti `casella in-riga`, uguale per
`<label>` e `<span>`: calcolata una volta prima del `ReplaceBy`.

## 2. `wwwroot/css/app.css`
Spariscono le due regole con `:first-child` e il commento sulla forma col `p`. Diventa:

    /* Area di tocco di 44px attorno alla casella. */
    .markdown .casella { position: absolute; top: 0; left: 0; display: inline-flex; align-items: center; justify-content: center; width: 44px; height: 44px; margin-left: -12px; }
    /* Una casella a metà riga resta fra le parole; i margini negativi non le fanno alzare la riga. */
    .markdown .casella.in-riga { position: static; vertical-align: middle; margin-block: calc(-1 * var(--sopra)); }

`--sopra` è già definita sulla voce (`.task-list-item`, che contiene sempre la casella). Il resto del blocco non cambia.

Verifica: `mcp__synapse__diagnostics` su `Services/MarkdownRenderer.cs`.
Ritorno: `FATTO / DEVIAZIONI / VERIFICA / NOTE`.
