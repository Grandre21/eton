# Brief 6 — tre ritocchi dopo la seconda revisione

PROGETTO: nessuno (non c'è un CLAUDE.md di progetto). Commenti e testi in italiano, stile dei file vicini.
SPECIFICA-UI: guida approvata il 2026-12-06 | docs/direzione-visiva.md. Nessun elemento nuovo: `p.errore-campo` già usato. Nessun CSS.
WCAG: 2.1 AA
FILE: `Services/CalcoliCarte.cs`, `Shared/PannelloAllineaTutto.razor`. NON TOCCARE: ogni altro file, test compresi.

1. `CalcoliCarte.MotivoTotaleBloccato` (r. 191-196): il nome fra virgolette, `«{sezione.Name}»`, come le frasi vicine (CC6), e via l'ultima frase «Scegli quel giorno o uno
   dopo.»: il saldo iniziale può essere nel futuro, e allora quel giorno non si può scegliere. Testo finale:
   «{nome}» ha un saldo iniziale del {data}: prima di quel giorno il totale non si può confrontare.
2. `PannelloAllineaTutto` (BH4): lo stesso blocco di `PannelloAllineamento`. Un salvadanaio può avere un saldo iniziale con la data futura, e il totale di oggi non si può confrontare.
   - Nel passo di una carta (r. ~51), accanto a `motivo`: `motivoTotale` = `comprende == true ? CalcoliCarte.MotivoTotaleBloccato(carta.Id, Dati, DateTime.Today) : null`.
   - Se non null: `<p class="errore-campo">@motivoTotale</p>` subito sotto `BancaComprende`, dentro il ramo `haSezioni`, come nell'altro pannello.
   - `vero` (r. ~83) è null anche con `motivoTotale` non null, così il riepilogo non compare.
   - `PuoConfermare` è falso nello stesso caso.
3. `CalcoliCarte.NelleSezioni` (CC5): nel `<summary>` una frase breve: vale solo per il confronto col totale della banca; le pagine delle carte mostrano il valore segnato com'è.

Budget: nessun metodo, tipo o campo nuovo.

verifica: `mcp__synapse__diagnostics` sui file toccati. Build e test NON li lanci: li lancia la sessione (mandato). Nessun git che scriva.
