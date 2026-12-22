# Brief 6 — la fila delle spunte tiene la pagina occupata, e tre semplificazioni

Radice: `G:\Sviluppo\Eton`. PROGETTO: nessuno. Niente build, test, browser: li lancia la sessione. I test non si modificano.
Verifica: `mcp__synapse__diagnostics` sui file toccati.
GUIDA: approvata 2026-12-17 (`storico/docs/`), nessun valore visivo cambia. WCAG: 2.1 AA.

File: `Pages/NoteEdit.razor`, `Services/MarkdownRenderer.cs`, `wwwroot/js/note-editor.js`. NON toccare altro.
Budget: nessun tipo nuovo; il numero dei metodi in `NoteEdit` non cresce (via `InFila`, entra `Rilascia`).

## 1. `Pages/NoteEdit.razor` — la fila (BH5, BH6, BE5)
Difetto: fra una spunta e la successiva `occupato` torna falso, la pagina si ridisegna con «Salva» e il titolo accesi, e un «Salva» lì partirebbe
insieme alla spunta: falso conflitto. Inoltre le spunte in fila partono anche a pagina chiusa.
`fila` e `InFila` spariscono; `SpuntaCasella` (stessa firma, la chiamano i test) diventa:

    // Le spunte si salvano una alla volta, e per tutta la fila la pagina resta occupata: un «Salva» fra due
    // spunte partirebbe insieme alla seconda, con la stessa versione, e darebbe un falso conflitto.
    private async Task<bool> SpuntaCasella(int posizione, bool spuntata)
    {
        // Occupata senza spunte in corso: c'è un altro salvataggio, o l'eliminazione.
        if (occupato && spunteInCorso == 0) return false;

        var dopoUnAltra = spunteInCorso++ > 0;
        occupato = true;
        await turno.WaitAsync();
        try
        {
            // Chi è uscito ha accettato di perderle. Dopo una spunta non riuscita, partire cancellerebbe il suo messaggio.
            if (eliminato || (dopoUnAltra && errore is not null)) return false;
            return await SalvaSpunta(posizione, spuntata);
        }
        finally
        {
            if (--spunteInCorso == 0) occupato = false;
            turno.Release();
        }
    }

con `private readonly SemaphoreSlim turno = new(1, 1);` al posto di `fila` (come `Services/SpaceStateService.cs:22`).
In `SalvaSpunta` spariscono il controllo su `occupato` e le due assegnazioni a `occupato`; `errore = avviso = null` e il resto restano.
Il commento sopra `SalvaCon` che rimanda a «v. SpuntaCasella» rimanda a `SalvaSpunta`.

## 2. `Pages/NoteEdit.razor` — il rilascio del modulo (BE4)
`private async Task Rilascia()`: se `istanza` non è null, `ferma` e `DisposeAsync`; se `modulo` non è null, `DisposeAsync`. Lo chiamano il `try` di
`DisposeAsync` e `OnAfterRenderAsync`, che dopo l'import diventa:

    if (!eliminato) istanza = await modulo.InvokeAsync<IJSObjectReference>("collega", riferimento);
    if (eliminato) { await Rilascia(); return; }

(su più righe, nello stile del file). Il commento sopra resta vero.

## 3. `Services/MarkdownRenderer.cs` — `Nome` (BE3, CC2)
Il limite di 200 si applica una volta sola, alla fine: la visita si ferma già alla casella successiva, quindi ogni testo finisce in un nome solo e il
costo resta lineare. I rami dello `switch` tornano a stringhe (come nella versione di prima del brief 5). La visita dei fratelli coi discendenti
può essere un `IEnumerable<MarkdownObject>` in una funzione locale con `yield return`, consumata con `TakeWhile(p => p is not TaskList)`; il flag
`finito` e il `TrimStart` condizionato spariscono. Poi `Trim()`; se è più lungo di `LunghezzaNome` si taglia **senza spezzare una coppia
surrogata**, come in `Pages/Notes.razor:156-160`, e si rifà `TrimEnd()`. «Casella» se vuoto. Il commento dice il vero: fermarsi alla casella
successiva evita i nomi che si contengono l'un l'altro (blocco della scheda); il limite serve a chi ascolta il lettore di schermo.

## 4. `wwwroot/js/note-editor.js` (CC3)
`suFuoco` e `suTocco` riconoscono la casella con la stessa funzione di modulo `eCasella(elemento)`, accanto a `riga`. Nient'altro cambia.

Ritorno: `FATTO / DEVIAZIONI / VERIFICA / NOTE`.
