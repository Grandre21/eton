# Brief 12 — in colonna solo la casella nel primo paragrafo della voce (BH10, CC4)

Radice: `G:\Sviluppo\Eton`. PROGETTO: nessuno. Niente build, test, browser: li lancia la sessione. I test non si modificano.
SPECIFICA-UI: guida approvata il 2026-12-17 | `storico/docs/direzione-visiva-2026-12-17.md` (nessun colore o carattere cambia).
WCAG: 2.1 AA.
File: `Services/MarkdownRenderer.cs` (solo `ApreLaVoce`, riga 109), `wwwroot/css/app.css` (solo il blocco delle caselle, righe 1927-1950).
Budget: nessun metodo, tipo o regola CSS in più.

## 1. `Services/MarkdownRenderer.cs`
In `ApreLaVoce` il blocco che contiene la casella dev'essere un `ParagraphBlock`, il suo contenitore un `ListItemBlock`, e il paragrafo il primo di
quella voce. Oggi si guarda solo `blocco.Parent![0] == blocco`, vero anche per la cella di una tabella e per un titolo. Forma attesa, col pattern
matching già usato nel metodo:

    if (nodo is ContainerInline { ParentBlock: { } blocco })
        return blocco is ParagraphBlock { Parent: ListItemBlock voce } && voce[0] == blocco;

Aggiorna il commento sopra il metodo in una riga in più al massimo: celle di tabella e titoli restano al loro posto.

## 2. `wwwroot/css/app.css`
I 44px sono ricopiati quattro volte. Sulla voce (`.markdown .task-list-item`) dichiara `--lato: 44px;` prima di `--sopra` e usalo in `--sopra`,
nel `min-height` della voce e in `width`/`height` di `.markdown .casella`. Nessun valore calcolato cambia.

Verifica: `mcp__synapse__diagnostics` su `Services/MarkdownRenderer.cs`.
Ritorno: `FATTO / DEVIAZIONI / VERIFICA / NOTE`.
