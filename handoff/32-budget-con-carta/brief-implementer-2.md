# Brief 2 — app: il budget ha una carta, e il pannello la propone

PROGETTO: nessuno (il repository non ha un CLAUDE.md di progetto)
RADICE: G:\Sviluppo\Eton\.unita\32-budget-con-carta
SPECIFICA-UI: guida approvata il 2026-12-17 | docs/direzione-visiva-area-spese.md — valori usati: scheda di budget «aperta mostra le ultime 3
  spese e le azioni»; riga piccola sotto il nome. Solo classi già esistenti (`campo`, `campo-lettura`, `etichetta-campo`, `spiega`, `btn compatto
  primario`, `bf-azioni`): nessun CSS nuovo.
WCAG: 2.1 AA

FILE DA TOCCARE: `Models/CategoryBudget.cs`, `Services/BudgetRepository.cs`, `Services/CalcoliBudget.cs`, `Pages/Budget.razor`,
`Pages/BudgetEdit.razor`, `Shared/PannelloSpesa.razor`.
NON TOCCARE: i test, `Services/CalcoliSpese.cs`, `Services/CalcoliFondo.cs`, `Services/CalcoliRicorrenti.cs`, i calcoli esistenti di
`CalcoliBudget.cs`, `Shared/SegnaSpesa.cs`, SQL, CSS. Non lanciare build né test (li lancia la sessione).

CONTRATTO COL DATABASE (lo scrive il brief 3): `category_budgets.card_id uuid null`, scrivibile in insert e update. Accetta solo una carta che
`CalcoliRicorrenti.CartaUsabile` accetta, dello stesso spazio; altrimenti rifiuta con codice 23503, ma solo quando la carta cambia. Se la carta
viene cancellata torna null; se viene archiviata o nascosta il collegamento resta.

1. `Models/CategoryBudget.cs`: `[Column("card_id")] public Guid? CardId { get; set; }` dopo `Description`, con un commento di una riga.

2. `Services/BudgetRepository.cs`: `CreaAsync` e `SalvaAsync` prendono in coda `Guid? carta`. In `SalvaAsync`
   `.Set(b => b.CardId!, carta)`, come `Services/RecurringExpenseRepository.cs:98`.

3. `Services/CalcoliBudget.cs`, solo aggiunte:
   - `public static Card? CartaDelBudget(IEnumerable<CategoryBudget> budget, IEnumerable<Card> carte, string categoria, DateTime data)`: il budget
     della categoria (confronto Ordinal) che `ValeNelMese` di `data`; la sua carta se è fra `carte` ed è `CalcoliRicorrenti.CartaUsabile`; altrimenti null.
   - `public static string? TestoCarta(CategoryBudget b, IEnumerable<Card> carte)`: «con {Name}», «con {Name} (non più disponibile)» se non usabile,
     null senza carta o se non è fra `carte`.
   Un summary breve ciascuna.

4. `Pages/BudgetEdit.razor`: campo «Pagato di solito con», dopo la descrizione e prima di «Durata», sul modello di
   `Pages/RicorrenteEdit.razor:320-360` (markup), `:480-493` (proprietà) e `:694-712` (`CaricaCarteAsync`).
   - `@inject CarteRepository Carte`. Elenco: `CalcoliRicorrenti.CarteSceglibili(spazio, carte)`, con lo spazio del budget o, se nuovo, quello attivo.
   - prima opzione «Nessuna», valore vuoto, predefinita. Se la carta attuale non è usabile, un'opzione in più «{Name} (non più disponibile)».
   - frase sotto (classe `spiega`): con una carta usabile «Quando segni una spesa in questa categoria, «Pagata con» parte da «{Name}»: la puoi
     cambiare ogni volta.»; con una non usabile ««{Name}» non è più disponibile: le spese di questo budget partono senza carta. Scegline un'altra, o «Nessuna».»
   - il campo non compare se le carte lette sono zero e il budget non ne ha una. Con le carte non lette: «Non sono riuscito a leggere le carte dello
     spazio: la carta del budget resta com'è.» — su un budget nuovo «…: potrai sceglierla più tardi.» — e la pagina funziona lo stesso.
   - sola lettura (`!PuoIntervenire`): `campo-lettura` con il nome (e «(non più disponibile)» se è il caso) o «Nessuna».
   - `Cambiata`, solo ramo del budget esistente: anche `!carteNonLette && carta != budget.CardId`. Nel ramo nuovo non conta, come categoria e durata.
   - il valore da salvare: la scelta, o con le carte non lette la carta che ha già il server (`(conflitto ?? budget)?.CardId`, come
     `RicorrenteEdit.razor:817-829`). Attento: `Sovrascrivi` azzera `conflitto` prima di `SalvaCon`, quindi va calcolato prima e passato.
   - la scelta si azzera/riallinea in tutti i punti dove lo fanno importo e descrizione (`OnParametersSetAsync`, `SalvaCon` riuscito, `Ricarica`);
     `Chiudi` non la tocca, come non tocca gli altri campi.
   - la lettura delle carte non deve far fallire l'apertura, e una lettura di una generazione passata si scarta.
   - rifiuto 23503 (`CalcoliCarte.RifiutoDelleRegole(ex.Content)`) in `Salva` e in `Sovrascrivi`: «La carta scelta non è più disponibile: scegline un'altra, o
     «Nessuna», e salva di nuovo.»
   - il testo in fondo «Non c'è niente di nuovo da salvare.» e il pulsante «Salva» seguono già `Cambiata`.

5. `Pages/Budget.razor`:
   - riga piccola della scheda (`sotto`, riga 231): in testa `TestoCarta(...)` seguito da « · » quando c'è. Le carte: `datiCarte?.Carte ?? []` (non lette = niente).
     La stessa indicazione nella riga di «In arrivo» (riga 270), in `meta`.
   - nelle `bf-azioni` della scheda (riga 245), primo pulsante «Segna una spesa» (`btn compatto primario`, `disabled="@rileggendo"`), solo se il mese
     a schermo è quello corrente (`!PuoAndareAvanti`): il pannello segna con la data di oggi. Apre
     `Pannello.Apri(<riferimento del pulsante>, categoria)`; il riferimento in un dizionario per id del budget, come `pulsantiFondo` (riga 314),
     svuotato dove si svuota quello (riga 400). La carta non si passa: la trova il pannello.
   - Aiuto (riga 24 circa), un `<p>` in più: «Un budget può avere una carta con cui paghi di solito: quando segni una spesa in quella categoria la carta è già
     scelta, e il suo saldo scende.»

6. `Shared/PannelloSpesa.razor` — la carta proposta è un valore **derivato**, non un campo da tenere allineato:
   - il campo `pagataCon` (riga 243) diventa `private string? sceltaPagataCon;` (null = la persona non ha ancora toccato il campo) più una proprietà
     `PagataConCorrente` con `get` = la scelta se c'è, altrimenti la carta di `CalcoliBudget.CartaDelBudget(budgetLetti, carteLette, nuovaCategoria,
     nuovaData ?? DateTime.Today)` come `PagataCon.Valore(null, id)`, altrimenti `PagataCon.Nessuna`; `set` scrive la scelta. Il select lega la proprietà,
     e così ogni lettura del vecchio campo (righe 117, 560). «Nessuna» scelta a mano è una scelta: resta `""`, non null.
   - ogni punto che oggi azzera con `PagataCon.Nessuna` (righe 434, 489, 513, 575) mette null. Righe 511-513 lavorano solo sulla scelta non null e diversa da Nessuna.
   - `AllApertura`: con `Stato.Categoria` valida (si arriva da un budget) la scelta torna null, così vale la carta del budget; con `Stato.Fondo`/`Stato.Carta`
     la scelta è quella, com'è oggi, e la categoria non la cambia.
   - `@inject BudgetRepository Budget`; `budgetLetti` (lista vuota all'inizio) si legge in `LeggiPagateConAsync` dopo le carte, in un try suo con
     `Diagnostica.ErroreGestito`: se fallisce lista vuota, nessuna proposta e nessun errore a schermo. Si scarta col cambio di spazio e si azzera con `voci`.
     Aggiorna il commento del metodo.
   - salvare prima che la lettura sia finita perderebbe la carta: tieni il `Task` di `LeggiPagateConAsync` in un campo (partito in `AllApertura`,
     `Task.CompletedTask` all'inizio) e nel ramo `default` di `Salva` attendilo prima di leggere `PagataConCorrente`.
   - non cambiare altro: tipo, forme, spiccioli, avvisi restano com'erano.

BUDGET DI COMPLESSITÀ: nessun tipo nuovo, nessun file nuovo, nessuna astrazione; un helper con un solo call-site va inline. Commenti brevi, in italiano con
gli accenti, che dicono il perché. `mcp__synapse__diagnostics` nel worktree non funziona sui riferimenti Blazor: rileggi con cura ciò che scrivi.
verifica: la build e i test li lancia la sessione con `mcp__synapse__test root=G:\Sviluppo\Eton\.unita\32-budget-con-carta`.
