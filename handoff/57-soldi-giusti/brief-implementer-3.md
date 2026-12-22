# Brief 3 — «Allinea saldo» e «Allinea tutto» senza contare due volte i salvadanai

PROGETTO: nessuno (non c'è un CLAUDE.md di progetto). Commenti e testi in italiano, stile dei file vicini.
SPECIFICA-UI: guida approvata il 2026-12-06 | docs/direzione-visiva.md. Valori usati, tutti già nelle classi globali di `wwwroot/css/app.css`: riepilogo
`dl.allineamento` (r. 3216 e seguenti: righe alte 44px, 13px, etichetta `--testo-tenue`, cifra `--testo` in mono con `.num`); scelta
`fieldset.scelta-forma` > `legend.etichetta-campo` + `label.scelta` (r. 3016-3030: radio 20px, bersaglio 48px); frase `p.spiega`. Nessun CSS nuovo, nessun colore nuovo.
WCAG: 2.1 AA (gruppo di radio in un fieldset con legend, `name` unico per istanza, riepilogo dentro `aria-live="polite"` come oggi).
Le firme sono in `handoff/57-soldi-giusti/brief-implementer-1.md`, sezione «Firme»: i test ci sono già e non si toccano.

FILE: `Services/CalcoliCarte.cs`, `Shared/PannelloAllineamento.razor`, `Shared/PannelloAllineaTutto.razor`, `Shared/BancaComprende.razor` (nuovo). Nient'altro.
NON TOCCARE: `Shared/SegnaSpesa.cs`, `Shared/PannelloSpesa.razor`, `Program.cs` (li cambia un altro agente adesso), `Eton.Tests/`, `Pages/`, i `.css`, `docs/`, `handoff/`.

Il difetto: una carta ha un disponibile (il suo saldo, già al netto) e delle sezioni (salvadanai, investimenti). La banca spesso mostra il totale. Chi scrive il
totale fa registrare un'entrata finta pari ai salvadanai.

## Cosa fare

1. `CalcoliCarte`: `NelleSezioni` e il parametro `comprendeSezioni` di `DifferenzaAllineamento` (r. 140-143), con `<summary>`. Sezioni = carte con `ParentId` uguale,
   non archiviate, `EliminataIl` null. Il valore di un investimento segue la regola di `InvestimentiDi` (r. 234-243: valore segnato o versato), ma un valore segnato
   dopo `data` non vale per `data`. `PassiAllineamento` (r. 277-281): sezioni non archiviate prima, poi la loro carta; il commento dice perché: la cifra della carta può
   comprenderle, e si toglie ciò che hanno dopo le risposte appena date. `ConSezioni` non cambia: la usano altri.
2. `Shared/BancaComprende.razor`, usato dai due pannelli. Parametri: `decimal Disponibile`, `decimal? Salvadanai`, `decimal? Investimenti`, `bool? Comprende`,
   `EventCallback<bool?> ComprendeChanged` (si usa con `@bind-Comprende`). Mostra un `dl.allineamento` con «Disponibile in Eton», «Nei salvadanai» (se non null), «Negli
   investimenti» (se non null), cifre con `<Cifra>` e segno «−» come in `PannelloAllineamento.razor:60-63`; poi il gruppo di radio con legend «La cifra della banca comprende
   anche questi soldi?» — la parola giusta secondo cosa c'è: «i salvadanai», «gli investimenti», «salvadanai e investimenti» — e due scelte: «Sì, è il totale» / «No, è solo
   il disponibile», ciascuna con una `.spiega` di una riga («La banca mostra tutto insieme.» / «La banca mostra i soldi da parte altrove.»).
   All'inizio nessuna delle due è scelta.
3. `PannelloAllineamento.razor`: se la carta ha sezioni (`NelleSezioni` dà almeno un valore non null) e Dati, data e motivo vanno bene, dopo il campo della data mostra
   `BancaComprende` coi valori alla data scelta. Per queste carte la frase in testa (r. 22) dice quale cifra chiede: «Scrivi il saldo che vedi nella banca o nell'app
   per X, poi di' se comprende anche i salvadanai. Eton registra…». Finché la persona non sceglie, `Riepilogo()` è null e «Salva» resta spento; quando il saldo è valido e manca
   solo la scelta, dillo in una `p.spiega`. Col sì la riga «In Eton a fine giornata» mostra il totale (disponibile + sezioni) e l'etichetta lo dice. La scelta si azzera
   all'apertura. Una carta senza sezioni, e una sezione, vedono il pannello identico a oggi: stessi testi, stessi passaggi.
4. `PannelloAllineaTutto.razor`: stessa cosa nel passo di una carta con sezioni (`BancaComprende` al posto del `dl` «In Eton adesso»), con la data di oggi. `PuoConfermare` chiede
   anche la scelta. Al passaggio di passo la scelta si azzera come `testo`. L'esito nel riepilogo finale parla sempre del disponibile vero: «disponibile da A a B» (A = saldo in
   Eton, B = A + differenza) per una carta con sezioni, «saldo da A a B» come oggi per le altre; stessa distinzione in «già giusto».
   Tornare indietro: se la persona ha confermato una carta con «Sì, è il totale» e poi con «Indietro» riconferma un suo salvadanaio, il disponibile della carta non
   torna più. Per questo la cifra e il sì di una carta confermata così si tengono (un dizionario chiave → testo, azzerato all'apertura, tolto se la si riconferma col no) e
   al ritorno sul passo della carta si ritrovano già scritti: la differenza nuova si vede subito e basta «Conferma». Se la differenza non è zero, una `p.spiega` dice
   che un salvadanaio è cambiato dopo e che va confermata di nuovo.
   Il commento in testa al file (un passo per carta e uno per investimento) dice il nuovo ordine.

Budget di complessità: un componente nuovo, nessun tipo nuovo, nessun servizio. Nessuna cifra calcolata nei `.razor` che un metodo di `CalcoliCarte` dà già.

verifica: `mcp__synapse__diagnostics` sui file toccati. Build e test NON li lanci: li lancia la sessione (mandato). Gli errori nei file di un altro brief si ignorano.
