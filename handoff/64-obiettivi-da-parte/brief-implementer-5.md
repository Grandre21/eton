# Brief 5: quattro ritocchi dopo la prova nel browser

PROGETTO: nessun CLAUDE.md; convenzioni: i file vicini. Radice: `G:\Sviluppo\Eton\.claude\worktrees\62-dati-entrate-obiettivi-7662eb`. Path assoluti.
SPECIFICA-UI: guida approvata il 2026-12-22 | docs/direzione-visiva.md. Spento (riga 250): fondo `--spento`, testo `--testo-tenue`; già così in `wwwroot/css/app.css:924` per i pulsanti.
WCAG: 2.1 AA
FILE: `Shared/PannelloCarta.razor`, `Shared/PannelloTrasferimento.razor`, `wwwroot/css/app.css` (solo l'aggiunta del punto 2). NON TOCCARE altro: un'altra sessione scrive in Home, Spese, Budget, Privacy, nota, elemento, collezione e dettaglio spazio.
BUDGET: nessun tipo né file nuovo; un metodo privato e un campo id in `PannelloTrasferimento`, una proprietà privata in `PannelloCarta`, una regola CSS.
ATTENZIONE agli spazi: con `Edit`, una stringa che finisce o comincia con uno spazio lo può perdere (`<aclass`, `"@onclick`). Sostituisci righe intere e poi rileggi `git -C <radice> diff HEAD`.

## 1. `PannelloCarta.razor:36`
Il testo dell'opzione `TipoCarta.Pagamento` diventa «Conto, carta o contanti: ci pago». A 390 px quello di oggi viene tagliato.

## 2. Campi bloccati tutti uguali
Con `creata` non null, «Nome» (readonly), «Che cos'è», «Dentro quale carta», saldo e «Alla data» (disabled) devono avere lo stesso aspetto. In `PannelloCarta.razor` una proprietà privata `Bloccato` che vale `"bloccato"` se `creata is not null`, altrimenti `null`, nella `class` di quei cinque controlli (saldo e data tengono anche `dato`). `readonly` e `disabled` restano come sono.
In `app.css`, subito dopo la regola `:where(input, textarea, select)[aria-invalid="true"]` (riga 987), con un commento breve sul perché (il browser sbiadisce da sé solo i select):
`.bloccato { background: var(--spento); color: var(--testo-tenue); opacity: 1; cursor: not-allowed; }`
Nessuna regola esistente cambia.

## 3. `PannelloTrasferimento.razor`: nome già usato
Sul campo «Per che cosa metti da parte?» `aria-invalid` e `aria-describedby` quando `Omonima` non è null, e `id` sul suo `errore-campo`: forma identica a `Shared/CampiObiettivo.razor:9-13`. Campo `idErroreNome` accanto a `idTitolo`, costruito allo stesso modo.

## 4. `PannelloTrasferimento.razor`: stessa carta in «Prendili da» e «Mettili in»
- Nelle tessere di «Mettili in» la carta scelta in «Prendili da» non compare: `Voci.Where(v => v.Chiave.ToString() != da)`.
- `@bind:after="LasciaLaDestinazione"` sul select di «Prendili da» (come `PannelloSpesa.razor:125`). `private void LasciaLaDestinazione()`: se `verso == da`, `verso = ""`. NON scegliere un'altra destinazione al posto della persona: i soldi andrebbero dove non ha detto (scrivilo nel commento). Chiamalo anche in `OnParametersSet`, dopo l'assegnazione di `da` e `verso`.
- Il blocco «Scegli due carte diverse.» sparisce. Al suo posto, se `verso == ""`: `<p class="spiega">Scegli dove metterli.</p>`.
- `ModuloValido` resta com'è: il controllo `da != verso` è la guardia prima della scrittura.

VERIFICA: rilettura del diff; `mcp__synapse__diagnostics` qui non vede gli errori dei `.razor`. Build e test li lancia la sessione, NON tu.
Ritorno: FATTO / DEVIAZIONI / VERIFICA / NOTE.
