# Brief 19 — attività sul tasto premuto, stacco in Categorie, «Prendili da» che non fa scorrere

Radice: `G:\Sviluppo\Eton\.claude\worktrees\nice-northcutt-29ae04`. Path assoluti, mai `cd`, niente git che scrive, niente browser.
PROGETTO: `CLAUDE.md` della radice. SPECIFICA-UI: guida approvata | `docs/direzione-visiva.md` (qui serve solo `--s5` = 24px).
WCAG: 2.1 AA.
Nel worktree ci sono già le modifiche non committate del brief 18: non toccarle e non annullarle.

## 1. L'attività si legge sul tasto premuto

Oggi in `Shared/ConfermaAzione.razor` il tasto «Sì, elimina» durante l'azione si ingrigisce soltanto, mentre nella pagina è
«Salva» a scrivere «Salvo…», perché legge lo stesso `occupato`.

`Shared/ConfermaAzione.razor`:
- `[Parameter] public string EtichettaInCorso { get; set; } = "Elimino…";`, accanto a `EtichettaConferma`.
- `[Parameter] public EventCallback<bool> OnInCorso { get; set; }`: avvisa la pagina quando l'azione confermata comincia (true) e
  finisce (false). NON un `@bind`: una pagina può avere due `ConfermaAzione` e il testo deve cambiare solo su quello premuto.
- campo privato `inCorso`, vero da inizio a fine di `Conferma()` (`finally`, insieme a `confermando = false`). All'inizio, se
  `inCorso` è già vero, esci. `OnInCorso` si invoca con true prima di `OnConferma` e con false nel `finally`.
- in `Coppia` il tasto rosso scrive `EtichettaInCorso` quando `inCorso`, altrimenti `EtichettaConferma`; `aria-label` assente mentre
  `inCorso` (il nome fisso nasconderebbe l'attività ai lettori di schermo); `aria-busy="true"` solo mentre `inCorso`
  (forma in `Shared/PannelloTrasferimento.razor:94`).

`EtichettaInCorso` esplicita dove l'azione non è un'eliminazione (negli altri vale il valore predefinito):
- `Pages/BudgetEdit.razor:227` «Chiudo…»
- `Pages/Categorie.razor:118` «Tolgo…»
- `Pages/RicorrenteEdit.razor:423` `Termina`: «La fermo…», col piano «Lo fermo…» (stessa condizione `Piano` delle altre etichette)
- `Pages/SpaceDetail.razor:152` «Rimuovo…», `:173` «Esco…»
- `Shared/RecensioniElemento.razor:92` «Tolgo…»
- `Shared/SchedaCarta.razor:109` «Annullo…»
- `Shared/SezioneAgenti.razor` (`Revoca`) «Revoco…»
`Pages/Profile.razor` e `Pages/SpeseTabella.razor` non si toccano: il predefinito basta.

«Salva» scrive «Salvo…» solo quando salva. Nelle pagine qui sotto: campo `private bool confermaInCorso;`,
`OnInCorso="v => confermaInCorso = v"` su ogni `ConfermaAzione` della pagina, e nell'etichetta del tasto di salvataggio
`occupato && !confermaInCorso` al posto di `occupato`. Il `disabled` resta su `occupato`.
- `Pages/SpesaEdit.razor` (227, 236) · `Pages/BudgetEdit.razor` (215, 227, 233) · `Pages/RicorrenteEdit.razor` (408, 423, 450)
- `Pages/CollectionEdit.razor` (291, 302) · `Pages/ItemEdit.razor` (208, 220) · `Pages/NoteEdit.razor` (68, 189, 200)
- `Shared/PannelloCarta.razor` (130, 145) · `Shared/PannelloPassaggio.razor` (154, 167) · `Shared/RecensioniElemento.razor` (87, 92)
Se un tasto oltre all'etichetta usa `occupato` per `aria-busy` o la classe `occupato`, anche lì `occupato && !confermaInCorso`.
Se in un file la struttura non è questa, non inventare: scrivilo nelle DEVIAZIONI. In `Pages/Categorie.razor:107` non serve.

## 2. Categorie: stacco fra «Aggiungi» e l'elenco

`Pages/Categorie.razor:51`: `<form class="nuova-categoria" …>`. File nuovo `Pages/Categorie.razor.css` con la sola regola
`.nuova-categoria { margin-bottom: var(--s5); }` (è lo stesso stacco di `.azioni:not(:last-child)`, `app.css:939`, che qui non
vale perché «Aggiungi» è l'ultimo del form). L'altro form della pagina, quello per rinominare, non si tocca.

## 3. `wwwroot/js/tastiera.js`: il pannello non cambia misura passando da un campo a una scelta

A 390x430 (`pocoPosto`) «Quanto» ha il fuoco e `con-tastiera` è accesa, col pannello compatto. Toccando «Prendili da» (un select,
non un campo di testo) la classe si spegne: testata e piede tornano alti, il corpo si accorcia e scorre. Correzione in `misura()`:
- a classe già accesa, con `pocoPosto`, se il fuoco è su un elemento dentro `.pannello-spesa.aperto` che non è un campo di testo e non
  è dentro `[inert]`, la classe resta accesa. Vale sotto 900px come il resto.
- Su un telefono normale non cambia niente: chiusa la tastiera l'altezza torna sopra 560, `resize` richiama `misura()` e si spegne.
- lo `scrollIntoView` resta solo per i campi di testo: su un select o un radio `misura()` non scorre mai.
- il `MutationObserver` in fondo usa `!scrivibile(campo)`, che per un select sarebbe sempre vero: deve chiedere solo se `campo` non è
  più quello col fuoco o è finito dentro `[inert]`.
- commento di una riga sul perché.
`pannelli.js` e `app.css` non si toccano.

## 4. `Shared/TestataPagina.razor`: la guida del «?» si scorre anche da tastiera

Il `.pannello-corpo` della guida ora scorre ma contiene solo testo: dove il browser non rende focalizzabile da sé un riquadro che
scorre (Safari), da tastiera non si legge tutto. Sul quel div: `tabindex="0" role="group" aria-label="Come si usa"`. Nient'altro nel file.

## Budget
Nessun tipo nuovo, nessuna astrazione oltre ai due parametri, commenti brevi in italiano. Nessun file fuori da quelli nominati.

## 5. Aggiunta dopo il `checker`

- `Pages/Categorie.razor:107` e `:118`: stesso trattamento degli altri file (`confermaInCorso`, `OnInCorso`, `occupato && !confermaInCorso`).
  Il «non serve» del punto 1 era sbagliato: con una rinomina aperta le altre righe mostrano ancora «Togli».
- `Shared/ConfermaAzione.razor`, `Coppia`: i due `disabled` diventano `@(Occupato || inCorso)`, perché in `SezioneAgenti` `revocando` torna
  falso prima della rilettura e «Annulla» resterebbe premibile.

## Verifica
`mcp__synapse__diagnostics` sui file toccati, poi `mcp__synapse__build` con
`root=G:\Sviluppo\Eton\.claude\worktrees\nice-northcutt-29ae04`; `dotnet` in shell è negato. I test li lancia la sessione.
Ritorno: `FATTO / DEVIAZIONI / VERIFICA / NOTE`, oppure `BLOCKED: <domanda>`.
