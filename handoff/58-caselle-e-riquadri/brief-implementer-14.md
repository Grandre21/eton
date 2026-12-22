# Brief 14 — i blocchi di codice di una nota perdono gli attributi scelti dall'autore

PROGETTO: nessuno (non c'è un CLAUDE.md di progetto). Commenti e testi in italiano, stile dei file vicini.
FILE: `Services/MarkdownRenderer.cs`. NON TOCCARE: ogni altro file; caselle, `Spunta`, la pipeline (righe 25-34), link e autolink.

Fatto: `InHtml` su ```` ```x&#32;velo-pannello&#32;aperto ```` rende `<pre><code class="language-x velo-pannello aperto">`. Markdig 1.3.2 mette la classe come `HtmlAttributes` sul
`FencedCodeBlock` durante il parsing.

In `Bonifica` (~143-181), un terzo ciclo sull'albero: per ogni `FencedCodeBlock` di `documento.Descendants<FencedCodeBlock>()`,
`blocco.SetAttributes(new HtmlAttributes())` (`Markdig.Renderers.Html`). Nessun attributo sopravvive; il nome del linguaggio non serve a niente nell'app (nessun CSS né JS lo usa).
Un commento di due o tre righe col perché: la riga d'apertura finisce in `class`, un'entità vi diventa uno spazio, e una classe dell'app (il velo dei pannelli) coprirebbe lo schermo di chi
apre la nota. Aggiorna il `<summary>` di `Bonifica` e quello della classe («Le difese sono due…») perché dicano anche questo.

Budget: nessun tipo, nessun metodo nuovo.
verifica: `mcp__synapse__diagnostics` sul file. Build e test NON li lanci: li lancia la sessione. Nessun git che scriva.
Ritorno: FATTO / DEVIAZIONI / VERIFICA / NOTE.
