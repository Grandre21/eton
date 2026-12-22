# Brief 13 — l'autore di una nota non sceglie le classi CSS (giro di soli test)

PROGETTO: nessuno (non c'è un CLAUDE.md di progetto). Commenti e testi in italiano, stile dei file vicini.
FILE: `Eton.Tests/MarkdownRendererTests.cs`. NON TOCCARE: ogni altro file, il codice di produzione compreso.
TEST NUOVO: `La_riga_d_apertura_di_un_blocco_di_codice_non_mette_attributi`
TEST DI CARATTERIZZAZIONE: `Gli_attributi_scritti_fra_graffe_restano_testo`

1. `La_riga_d_apertura_di_un_blocco_di_codice_non_mette_attributi`, `[Theory]`, oggi deve FALLIRE su ogni campione. Per ognuno: l'HTML di `InHtml` contiene `<pre><code>` e non contiene
   `class=`. Campioni (righe unite da `\n`, corpo del blocco `testo`, blocco chiuso):
   - ```` ```csharp ````
   - ```` ```x&#32;velo-pannello&#32;aperto ```` (l'entità diventa uno spazio: più classi)
   - ```` ```x&#9;velo-pannello ````
   - `~~~x&#32;velo-pannello`
   - lo stesso blocco con `x&#32;velo-pannello` dentro una citazione (`> ` davanti a ogni riga) e dentro una voce d'elenco (`- ` alla prima riga, due spazi alle altre).
   Una riga di commento sopra: in uno spazio condiviso la nota la scrive un altro, e una classe dell'app può coprire lo schermo.
2. `Gli_attributi_scritti_fra_graffe_restano_testo`, `[Theory]`, oggi passa e deve passare: `# titolo {.velo-pannello .aperto}`, `testo {#id .velo-pannello}`,
   `[a](https://esempio.it){.velo-pannello}`, `::: velo-pannello\ntesto\n:::`. Per ognuno l'HTML contiene il testo `velo-pannello` e non contiene `class=` né ` id=`.

Budget: nessun tipo, nessun helper. Modello di stile: `Eton.Tests/MarkdownRendererTests.cs:300-316`.

verifica: `mcp__synapse__diagnostics` sul file. Build e test NON li lanci: li lancia la sessione. Nessun git che scriva.
Ritorno: FATTO / DEVIAZIONI / VERIFICA / NOTE.
