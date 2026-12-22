# Brief 2 — la spesa: ricorrente con la carta, conferma con la carta, ultima carta ricordata

PROGETTO: nessuno (non c'è un CLAUDE.md di progetto). Commenti e testi in italiano, stile dei file vicini.
SPECIFICA-UI: guida approvata il 2026-12-06 | docs/direzione-visiva.md (e docs/direzione-visiva-area-spese.md, 2026-12-17). Nessun elemento nuovo: si riusano il
campo «Pagata con» (`label.campo`, etichetta 12px, select alto 48px) e la frase `p.spiega` (13px, tenue) che ci sono già. Nessun CSS.
WCAG: 2.1 AA
Le firme sono in `handoff/57-soldi-giusti/brief-implementer-1.md`, sezione «Firme»: i test ci sono già e non si toccano.

FILE: `Shared/SegnaSpesa.cs`, `Shared/PannelloSpesa.razor`, `Services/UltimaCarta.cs` (nuovo), `Services/AuthStateService.cs`, `Program.cs`. Nient'altro.
NON TOCCARE: `Services/CalcoliCarte.cs` e i pannelli di allineamento (li cambia un altro agente adesso), `Eton.Tests/`, `supabase/`, `docs/`, `Pages/`, `handoff/`.

## Cosa fare

1. `Shared/SegnaSpesa.cs`: `Corrente` col gradino «ultima usata» fra budget e principale; la regola «solo se usabile» vale per entrambi e si scrive una volta
   sola. `Sceglibili`, `SpiegaRicorrente`, `FondoLasciato` con la forma, i tre esiti col nome. Aggiorna i commenti `<summary>` che elencano i gradini.
2. `Services/UltimaCarta.cs`: modello `Services/AllineatoreProfilo.cs` (chiave in una const, `IJSInProcessRuntime` nel costruttore, letture e scritture in try con
   `Diagnostica.ErroreGestito`, `Dimentica()`). Chiave `eton.ultima-carta`. Formato: testo a righe, non JSON: la prima è l'id utente, le altre «spazio carta»
   separate da uno spazio. Metodi puri `Registra` e `Cerca`; d'istanza `void Ricorda(string utenteId, Guid spazio, Guid carta)`,
   `Guid? Per(string? utenteId, Guid spazio)`, `void Dimentica()`. Nessuno dei tre lancia mai. L'id utente sta dentro perché un'altra persona sullo stesso
   browser non legga il ricordo nemmeno se `Dimentica` non è passata.
3. `Program.cs:29`: registralo accanto ad `AllineatoreProfilo`, stessa forma. `AuthStateService`: parametro nuovo nel costruttore, e `Dimentica()` in
   `LogoutAsync` accanto alle altre due (dopo `SignOutAsync`); una riga nel commento che elenca cosa si dimentica.
4. `Shared/PannelloSpesa.razor`:
   - `ConPagataCon` (r. 362-363) vero per ogni spesa, qualunque forma; aggiorna il commento: la decisione è cambiata, una ricorrente ora ha la carta.
   - `VociSceglibili` usa `PagataCon.Sceglibili(voci, forma)`; `FondoLasciatoARate` (r. 304-307) vale anche per Ricorrente: rinominalo `FondoLasciato` e passa la
     forma. Aggiorna i commenti a r. 142-145.
   - r. 132: la spiegazione secondo la forma (a rate, ricorrente, una volta).
   - `Proposta` passa `ultimaCarta` (campo `Guid?`). Si legge in `LeggiPagateConAsync` per lo spazio che si sta leggendo, con l'utente da
     `AuthState.GetUserIdAsync()` letto nello stesso `try` di carte e fondi; si assegna dopo `if (Superata()) return;` insieme a `voci`, e si azzera al cambio di spazio.
   - `Salva`: la scelta si legge una volta sola prima delle scritture, e da lì vengono `fondo`, `carta` e il nome (`PagataCon.Voce(...)?.Nome`; null per «Contanti o altro»,
     per un'entrata e con «Segna senza carta»). La ricorrente crea `DatiRegola` con `Carta: carta`. I tre esiti ricevono il nome.
   - Dopo una creazione riuscita, in tutte e tre le forme, se `carta` non è null: `Ricorda(pagante…, attivo.Id, carta)` e aggiorna il campo. Un fondo non si
     ricorda: toglierebbe la spesa successiva dal mese senza che si veda. L'id utente passato a `Ricorda` e a `Per` deve avere lo stesso formato.
   - Commenti che oggi dicono «una volta sola o a rate» (sopra `PagateConPronteAsync`, in `Salva`) e l'elenco dei gradini a r. 279-283: riallineali.

Budget di complessità: un tipo nuovo (`UltimaCarta`), nessuna interfaccia, nessun helper con un solo chiamante. Le scelte già prese (azzeramento della scelta dopo il
salvataggio, domanda degli spiccioli, guardie sullo spazio) non cambiano.

verifica: `mcp__synapse__diagnostics` sui file toccati. Build e test NON li lanci: li lancia la sessione (mandato). Gli errori nei file di un altro brief si ignorano.
