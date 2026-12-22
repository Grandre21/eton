# Brief 5 — correzioni dopo la revisione delle caselle

Radice: `G:\Sviluppo\Eton`. PROGETTO: nessuno. I test nuovi ci sono già (brief 4) e la sessione li ha visti fallire: non modificarli.
Niente build, test, browser: li lancia la sessione. Verifica: `mcp__synapse__diagnostics` sui file toccati.
GUIDA: approvata 2026-12-17 (`storico/docs/`), nessun valore visivo cambia. WCAG: 2.1 AA.

File: `Services/MarkdownRenderer.cs`, `Shared/MarkdownView.razor`, `Pages/NoteEdit.razor`, `wwwroot/js/note-editor.js`, un commento in
`wwwroot/css/app.css`. NON toccare altro.
Budget: nessun tipo nuovo; un helper privato in `MarkdownRenderer`, un metodo privato in più in `NoteEdit`. Commenti brevi, solo il perché.

## 1. `Services/MarkdownRenderer.cs` — il nome della casella (TH1, BE1)
Il calcolo del nome esce da `InHtml` in `private static string Nome(TaskList casella)`, accanto a `Bonifica`; rende il nome già ripulito, o
«Casella» se vuoto (l'`HtmlEncode` resta in `InHtml`).
- Visita in ordine i fratelli successivi e, per ciascuno, lui e i suoi discendenti (come oggi, gli stessi rami dello `switch`).
- L'intera visita finisce alla **prima `TaskList` incontrata, anche fra i discendenti**, oppure quando il testo raccolto arriva a 200 caratteri.
- Il risultato è `Trim()` e lungo al massimo 200; costante `LunghezzaNome = 200`. Di un pezzo lungo non copiare più del necessario dove è facile.
- Resta il ciclo su `NextSibling`: partire da `Parent` con `SkipWhile` sarebbe quadratico con molte caselle sulla stessa riga.
- Commento col perché: la nota la può scrivere un altro membro; senza i due limiti migliaia di caselle, in fila o annidate, avrebbero nomi
  che si contengono l'un l'altro e bloccherebbero la scheda di chi la apre.
- Attenzione: `InHtml` sostituisce le `TaskList` con `HtmlInline` man mano che scorre in ordine di documento, quindi le caselle *successive*
  sono ancora `TaskList`. Controlla che `Descendants<TaskList>()` le dia in ordine di documento anche annidate; se non è così, calcola tutti
  i nomi prima di sostituire.

## 2. `Shared/MarkdownView.razor` — memoizzazione (BE2)
I tre campi `ultimoTesto`, `ultimeCaselle`, `calcolato` diventano `private (string? Testo, bool Caselle)? ultimo;` confrontato con
`(Testo, CaselleAttive)`. Il commento sul flag separato si riduce a: null vuol dire «mai calcolato». Il resto del commento resta.

## 3. `Pages/NoteEdit.razor` — le spunte in fila (BH2, BH3)
La coda passa dal JS a qui. L'attuale `SpuntaCasella` si rinomina `SalvaSpunta`, corpo invariato. Il nome `SpuntaCasella` resta con la stessa
firma (i test lo chiamano) e mette in fila:

    // Le spunte si salvano una alla volta: due insieme, la seconda troverebbe la pagina occupata e andrebbe persa.
    private Task<bool> fila = Task.FromResult(true);
    private int spunteInCorso;

    private Task<bool> SpuntaCasella(int posizione, bool spuntata) => fila = InFila(fila, posizione, spuntata);

    private async Task<bool> InFila(Task<bool> prima, int posizione, bool spuntata)
    {
        var dopoUnAltra = spunteInCorso++ > 0;
        try
        {
            if (dopoUnAltra)
            {
                await prima;
                // Partendo cancellerebbe il messaggio della spunta non riuscita, e resterebbe «Salvata.».
                if (errore is not null) return false;
            }
            return await SalvaSpunta(posizione, spuntata);
        }
        finally { spunteInCorso--; }
    }

- `Cambiata` è vera anche con `spunteInCorso > 0`, davanti alla condizione di oggi: chi esce mentre una spunta è in volo riceve la stessa
  domanda che riceve con «Salva». Una riga di commento.
- `Spunta` (`[JSInvokable]`) resta com'è: i suoi due `StateHasChanged` fanno arrivare `Cambiata` a `NavigationLock`.

## 4. `Pages/NoteEdit.razor` — chiusura mentre il modulo si carica (CC1)
Come `Shared/SfondoNeurale.razor:19,29-48,59-65`: `private bool eliminato;`, alzato per primo in `DisposeAsync`; in `OnAfterRenderAsync`,
dopo `import`: se `eliminato`, `modulo.DisposeAsync()` e `return`; dopo `collega`: se `eliminato`, `ferma`, `DisposeAsync` dell'istanza e
del modulo, `return`. Il commento alle righe 362-363 si corregge di conseguenza. `DisposeAsync` continua a rilasciare `riferimento`.

## 5. `Pages/NoteEdit.razor:16` — l'aiuto
Su una nota nuova la spunta cambia solo il testo, quindi «la nota si salva da sola» sarebbe falso. La frase diventa: «…e lì le caselle si
spuntano con un tocco» seguita da `: la nota si salva da sola.` se non `Nuova`, altrimenti da `.`

## 6. `wwwroot/js/note-editor.js` — `collega` (BH1)
- Via `coda` e il suo commento: `suTocco` diventa `async` e chiama subito `pagina.invokeMethodAsync("Spunta", posizione, voluto)`; la fila la
  tiene la pagina. `aria-busy`, `try/catch/finally`, `preventDefault` sincrono prima di ogni `await` restano. `fermato` si toglie se non serve più.
- Il fuoco: un listener `focusin` delegato su `document` ricorda in `ultima` la posizione dell'ultima casella che ha preso il fuoco, o `null`
  se il fuoco va su altro. Dopo una spunta riuscita, se `ultima !== null` e `document.activeElement === document.body`, il fuoco torna alla
  casella `ultima`, non a quella appena salvata: intanto chi usa la tastiera può essersi spostato. `aveaFuoco` sparisce.
  `ferma()` toglie anche questo listener.
- Aggiorna il commento in testa e il JSDoc solo se non sono più veri.

## 7. `wwwroot/css/app.css` — il commento sul tasto fisso nel modulo della ricorrente
«lì il fondo ha già «Segna una spesa» in cima» è impreciso: vale solo per un fondo. Riscrivilo: «Nel modulo della ricorrente il tasto
fisso coprirebbe i campi, quindi lì non c'è.» più la riga sul figlio diretto, che resta. Nessuna regola cambia.

Ritorno: `FATTO / DEVIAZIONI / VERIFICA / NOTE`.
