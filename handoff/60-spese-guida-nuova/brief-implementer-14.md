# Brief 14: altre pagine, punti 1-9 dell'esito

Leggi prima `handoff/60-spese-guida-nuova/brief-comune.md`. Radice: `G:\Sviluppo\Eton\.claude\worktrees\nice-northcutt-29ae04`.
Niente build, niente test, niente browser, niente git che scrive. File scritti con `Write`/`Edit`.

PROGETTO: nessuno · SPECIFICA-UI: guida approvata il 2026-12-22 | docs/direzione-visiva.md · WCAG: 2.1 AA

FILE TUOI: `wwwroot/js/pannelli.js`, `wwwroot/js/tastiera.js`, `Shared/Navigazione.razor`, `Shared/CampoInput.razor`, `Pages/Spaces.razor`,
`Pages/SpaceDetail.razor`, `Pages/Home.razor`, `Pages/Privacy.razor`, `Pages/CollectionEdit.razor`, `Pages/ItemEdit.razor`, `Pages/NoteEdit.razor`,
`Pages/NoteEdit.razor.css`, `Services/MarkdownRenderer.cs`, `Eton.Tests/MarkdownRendererTests.cs`.
NON TOCCARE: `wwwroot/css/app.css`, `Shared/TestataPagina.razor`, ogni file dell'area spese (hanno modifiche non committate), i segnaposto
`<mark class="segnaposto">` dell'Informativa.
BUDGET: nessun tipo nuovo, nessun file nuovo, nessuna dipendenza. Commenti di una riga, solo dove il motivo non si vede.

## 1. Il foglio «Altro» trattiene il Tab (`pannelli.js`)
Aggiungi `foglio()`: il popover `.altro-voci` se è aperto, altrimenti `null`. `:popover-open` in `querySelector` lancia dove i popover non
esistono: proteggilo con `CSS.supports("selector(:popover-open)")`, calcolato una volta sola.
Nel `keydown` che gestisce il Tab: il ramo di Escape resta solo per `aperto()` (il popover nativo chiude da sé); il resto del giro di Tab vale
per `aperto() ?? foglio()`. L'ascoltatore `focusin` NON cambia: per il foglio non deve riportare dentro il fuoco (punto 2). Aggiorna il
commento in testa in una frase.

## 2. Il fuoco non cade su `body`
- `Shared/Navigazione.razor`: `@ref="altro"` sul pulsante «Altro». In `Chiudi()`, dopo `Task.Yield()` e PRIMA di `aperture++`, `await altro.FocusAsync()`.
  Motivo da scrivere in una riga: il foglio ricreato porterebbe via il fuoco; se la pagina cambia lo prende poi il titolo (`FocusOnNavigate`).
- `Pages/Spaces.razor`: «Passa a questo» sparisce al tocco. Un `Dictionary<Guid, ElementReference> collegamenti` con `@ref="collegamenti[s.Id]"` sul
  link `.apri` (forma di `pulsantiFondo` in `Pages/Budget.razor:197`), e un metodo `Passa(Guid id)`: `Spazi.Imposta(id)`, poi
  `await collegamenti[id].FocusAsync()`. Il pulsante chiama quello.
- `Pages/SpaceDetail.razor:75`: stesso difetto. Dopo `Spazi.Imposta(Id)` il fuoco va all'`h1` della pagina, come fa `FuocoAlTitoloAsync` in
  `Shared/PannelloSpesa.razor:596`: stessa tecnica (il file ha già un `IJSRuntime` e un modulo: guarda come si chiama), `JSException` ignorata.

## 3. Home, «Gestisci questo spazio» (`Pages/Home.razor:276-281`)
Al posto del `<p class="testo-tenue">` un `<div class="azioni">` con `<a class="btn compatto" href=…>` (alto 48px).

## 4. Informativa (`Pages/Privacy.razor:70`)
`<p>Se qualcosa non funziona, scrivici: si apre la tua email con l'oggetto già scritto.</p>` e sotto `<div class="azioni">` con
`<a class="btn compatto" href="@Contatti.MailtoSegnalazione">Segnala un problema</a>`. Controlla in `Privacy.razor.css` che nessuna regola su `a`
cambi il colore del pulsante, e che fra testo e pulsante resti stacco: `.scheda p` lì ha margine 0, quindi se serve aggiungi al solo
`Pages/Privacy.razor.css` (ti è concesso) `.azioni { margin-top: var(--s3); }`.

## 5. Scritta del tasto Invio
Regola: `next` se dopo c'è un altro campo in cui scrivere (testo, indirizzo, numero, data; non menu né interruttori), `done` sull'ultimo.
- `Shared/CampoInput.razor`: `[Parameter] public bool AltroDopo { get; set; }`; i quattro `enterkeyhint="done"` diventano `@(AltroDopo ? "next" : "done")`
  (una proprietà privata sola).
- `Pages/ItemEdit.razor`: Nome sempre `next`; Immagine `next` se fra `campi` ce n'è almeno uno scrivibile (Type diverso da `bool` e `select`); a ogni
  `CampoInput` passa `AltroDopo` se ne segue almeno uno scrivibile.
- `Pages/CollectionEdit.razor`: Nome `next`; Icona `next` se `campi.Count > 0`; nome di un campo `next` se ha opzioni (Type `select`, almeno una) o se non
  è l'ultimo campo; opzione `next` se non è l'ultima del campo o se il campo non è l'ultimo.
- `wwwroot/js/tastiera.js`: oggi nell'elemento Invio salva da qualunque campo, e con «Avanti» sulla tastiera sarebbe sbagliato. In `document`, `keydown` in
  cattura: se `body` ha `con-tastiera`, il tasto è Invio, non `repeat` né `isComposing`, il bersaglio è un `input` con `enterKeyHint === "next"`, cerca il
  campo successivo nel documento dentro lo stesso `main` (`input`, `textarea`; non checkbox/radio, non spenti, visibili con `checkVisibility()`). Se c'è:
  `preventDefault()`, `stopPropagation()` (Blazor ascolta su `document` in risalita: così non salva), e gli dà il fuoco. Se non c'è, non fa nulla. Senza
  tastiera a schermo (computer) tutto resta com'è: Invio conferma.
  Il titolo della nota ha già `next`: deve continuare ad andare al testo.

## 6. Elenco Spazi (`Pages/Spaces.razor:42`)
Per lo spazio non personale di cui si è proprietari la scritta diventa `l'hai creato tu, puoi invitare altri` (non si sa quanti sono dentro). «personale, solo
tu» e «condiviso» restano.

## 7. Anteprima della nota senza i segni delle caselle
In `MarkdownRenderer.InTestoSemplice`, sul risultato di `ToPlainText`, togli `[ ]`, `[x]`, `[X]` a inizio riga con lo spazio che segue (una `Regex` statica
`Multiline`, forma di `Services/Denaro.cs:51`). Il ripiego del `catch` resta il testo grezzo. Un `[x]` in mezzo a una riga non si tocca. Guarda gli
altri usi di `InTestoSemplice` prima: se uno ha bisogno dei segni fermati e dillo.
Scrivi prima il test, in `MarkdownRendererTests.cs` dopo `Il_testo_semplice_perde_la_formattazione`:
TEST NUOVO: `Il_testo_semplice_perde_i_segni_delle_caselle` — da `- [ ] prima\n- [x] seconda` nessun `[` e restano «prima» e «seconda».
Un secondo `Fact` di caratterizzazione: `testo con [x] in mezzo` resta uguale (a meno di `Trim`).
Il rosso NON lo lanci: i test sono vietati ora, lo lancia la sessione dopo. Scrivi nel resoconto «rosso non lanciato».

## 8. Titolo delle pagine nuove
`TitoloSchermata` a nome vuoto: in `NoteEdit` `Nuova ? "Nuova nota" : "Nota"`, in `CollectionEdit` `Nuova ? "Nuova collezione" : "Collezione"`, in `ItemEdit`
`Nuovo ? "Nuovo elemento" : "Elemento"`.

## 9. Nota con la tastiera: la fascia di «Fatto» (`Pages/NoteEdit.razor.css`, `body.con-tastiera .nota-su`)
Lo sfondo beige pare un campo vuoto. `background: var(--sfondo)` diventa `var(--sch-sfondo)`, il colore della scheda su cui poggia (serve opaco: il testo le scorre
sotto). Verifica in `app.css` che `--sch-sfondo` sia opaco nei tre aspetti (Luce, Colori, Sera); se in uno non lo è, dillo e usa `var(--scheda)`.

## Verifica
`mcp__synapse__diagnostics` sui file toccati (`root` = la radice qui sopra; l'avviso di vulnerabilità di `Microsoft.Extensions.Validation` è noto). Rileggi i punti toccati.
Ritorno: FATTO / DEVIAZIONI / VERIFICA / NOTE, oppure `BLOCKED:`.
