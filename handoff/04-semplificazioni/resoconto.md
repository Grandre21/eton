UNITÀ: 04 — ESITO: FATTO

COSA CAMBIA PER CHI USA L'APP (voce per voce, con ciò che resta intatto):
- Voce 1, rate. Nella lista «Spese ricorrenti» la riga di un piano dice «4 pagate su 10» al posto di «rata 5/10», e «Ultima rata: 18/05/2027 · ne restano 6»; nel dettaglio del piano la stessa frase, solo a piano partito (prima si può ancora cambiare il numero di rate). Intatti: il piano, le scadenze, «prossima:», il residuo, e il suffisso « · rata k/N» delle spese già segnate (è testo salvato nel database: il doppio significato di «rata k/N» segnalato dall'analisi resta lì, vedi FUORI SCOPE).
- Voce 2 (passi a e b), note. Sopra il testo due tasti, «Grassetto» e «Casella da spuntare»; la scheda «Anteprima» si chiama «Vedi la nota»; l'esempio nell'area vuota non ha più segni; Invio dopo una casella ne apre un'altra, Invio su una casella vuota chiude la lista. Intatti: il testo salvato (Markdown come oggi), la scrittura a mano dei segni, l'anteprima, il salvataggio e i conflitti. Il passo c (caselle vere mentre si scrive) non è di questa unità.
- Voce 6: non applicabile, nessuna modifica. In Home non ci sono righe di budget e in Spese non esiste «Filtro attivo» (sono del prototipo); dalla pagina Budget «Registra una spesa» preseleziona solo la categoria del modulo. Risposta del capo: sì.
- Voce 8. In Home, sotto il totale del mese: forma corta con la freccia («↓ 12% · 15,00 € su novembre», verde se si spende meno, tenue con la freccia girata se di più), la frase «Hai speso 15,00 € in più di novembre.» e la nota «confronto col totale di novembre»; senza spese il mese prima, una frase sola. Nei budget sforati: «Hai superato di 7,00 € il limite di 200,00 €». Intatti: gli stessi numeri e lo stesso confronto (totale del mese prima intero, calcolo non cambiato), il confronto in parole di Spese, «restano X €».
- Voce 10. In Spese «Tocca una spesa per modificarla.» in cima alla lista, solo se almeno una riga si apre. In «Nuovo budget» le categorie già occupate non spariscono più in silenzio: «Le categorie che hanno già un budget non sono nell'elenco…» con «Modifica il budget di Casa»; se il salvataggio viene rifiutato perché un budget c'è già, accanto all'errore c'è «Modificalo», che apre quel budget. Intatti: il rifiuto stesso, la guardia d'uscita, la regola di un solo budget aperto per categoria.

TOCCATI:
Eton.Tests/PianiARateTests.cs → +31/−0
Pages/Budget.razor → +8/−1
Pages/BudgetEdit.razor → +43/−2
Pages/Home.razor → +25/−1
Pages/Home.razor.css (nuovo) → +22/−0
Pages/NoteEdit.razor → +77/−5
Pages/RicorrenteEdit.razor → +5/−0
Pages/Ricorrenti.razor → +2/−1
Pages/Spese.razor → +4/−0
Services/CalcoliRicorrenti.cs → +10/−4
wwwroot/js/note-editor.js (nuovo) → +96/−0

REVIEW:
review: brief 1 — rate (brief-implementer-1.md)
  bug-hunter      RILIEVI: 0
  conformity      RILIEVI: 1
  threat-hunter   RILIEVI: 0
  backend-expert  RILIEVI: 0
                  NON VERIFICABILE — per live-testing/ui-critic: in Pages/Ricorrenti.razor:99-104 la riga `.meta` di un piano passa a sei voci; `.riga-spesa .meta` in wwwroot/css/app.css:2172-2180 è un flex senza `flex-wrap`: da controllare a schermo stretto se la riga trabocca o schiaccia l'importo.
  test rosso      PianiARateTests.Stato_ultima_rata_e_quante_restano: Eton.Tests/PianiARateTests.cs:106:31  error CS1061: 'StatoPiano' does not contain a definition for 'Pagate' and no accessible extension method 'Pagate' accepting a first argument of type 'StatoPiano' could be found (are you missing a using directive or an assembly reference?) [Eton.Tests]
  checker         VERDETTI: fondati 1 · infondati 0 · fuori scope 0 · non verificabili 0
                  ROSSO: confermati 1 · non confermati 0 · non verificabili 0
  checker         VERDETTI: risolti 2 · non risolti 0 · non verificabili 0   (sulle correzioni del brief 5)
review: brief 2 — budget, Spese, Home (brief-implementer-2.md)
  bug-hunter      RILIEVI: 1
                  NON VERIFICABILE — per live-testing/ui-critic: resa della freccia «↓» ruotata di 180° nel font mono (`.confronto-corto.salito .freccia`), e il contrasto di `--testo-fioco` (#8a8a8a) per `.confronto-nota` e `.sep` a 11px.
  conformity      RILIEVI: 1
                  NON VERIFICABILE — per live-testing/ui-critic: resa della forma corta nella striscia di Home (freccia ruotata di 180° per `.salito`, `white-space: nowrap` su 360px, contrasto di `--testo-fioco` per `.confronto-nota` e `.sep` con WCAG AA) e allineamento del blocco `.confronto` a tutta larghezza sotto `.cime` con `margin-left:auto`.
  threat-hunter   RILIEVI: 0
  backend-expert  RILIEVI: 1
                  NON VERIFICABILE — per live-testing/ui-critic: (1) in `Pages/Budget.razor` la frase lunga «Hai superato di … il limite di …» finisce nella colonna `.quota` di `.barre-categorie` (`wwwroot/css/app.css:2109`, allineata a destra, colore `--secondario`): da vedere a schermo stretto se va a capo male, e se il verde è il colore giusto per uno sforamento; (2) in `Pages/Home.razor` `.confronto` con `flex-basis: 100%` dentro `.striscia-spese` (flex con wrap, `align-items: baseline`, `app.css:2316`): da vedere che vada davvero a capo sotto `.cime` e che `.confronto-corto` con `white-space: nowrap` non esca dal bordo a 360px.
  checker         VERDETTI: fondati 3 · infondati 0 · fuori scope 0 · non verificabili 0   (istruttoria comune ai brief 2 e 3)
review: brief 3 — editor delle note (brief-implementer-3.md)
  bug-hunter      RILIEVI: 1
                  NON VERIFICABILE — per live-testing/ui-critic: su tastiere mobili (Gboard/iOS) `keydown` per Invio può non arrivare con `e.key === "Enter"`. Il comportamento "Invio apre una nuova casella" va provato su un telefono. Inoltre `setRangeText` non entra nello storico "annulla" del browser, come dichiarato dall'autore.
  conformity      RILIEVI: 0
  threat-hunter   RILIEVI: 0
  backend-expert  RILIEVI: 2
                  NON VERIFICABILE — per live-testing/ui-critic: la nuova `<div class="azioni">` sopra la textarea (NoteEdit.razor:82) non è l'ultima figlia, quindi prende `margin-bottom: var(--s5)` da `.azioni:not(:last-child)` (wwwroot/css/app.css:872), contro i `var(--s3)` fra le schede e l'area (app.css:1638): da guardare a schermo se lo stacco fra i due tasti e il testo è eccessivo.
  checker         (istruttoria comune: v. brief 2)
review: brief 4 — correzioni dei brief 2 e 3 (brief-implementer-4.md)
  checker         C1-C6: risolti 6 · non risolti 0 (copiati in ADJUDICA)
review: brief 5 — correzioni del brief 1 (brief-implementer-5.md)
  checker         VERDETTI: risolti 2 · non risolti 0 · non verificabili 0
  live-testing    non lanciato — il §7 spetta alla sessione con l'utente (GATE del mandato)
  ui-critic       non lanciato — il §7 spetta alla sessione con l'utente; per la tabella §7 è dovuto (riga 3: `.razor.css` nuovo e metro SPECIFICA-UI) — 11 files changed, 323 insertions(+), 14 deletions(-)

CONTRATTI: nessuno con l'unità 03. Classi globali di app.css usate come sono (`spiega`, `dato`, `quota`, `btn compatto`, `azioni`, `errore`, `schede-testo`, `corpo-nota`); stili nuovi solo in Pages/Home.razor.css. Firma cambiata dentro il perimetro: Services/CalcoliRicorrenti.cs:23-26 `public sealed record StatoPiano(int Prossima, int Rate, decimal Residuo, DateTime Ultima, int Restano)` con `public int Pagate => Prossima - 1;`. Modulo JS: wwwroot/js/note-editor.js esporta `collega()`, `grassetto(area)`, `casella(area)`; nome diverso da quello dell'unità 03.

ADJUDICA:
- conformity CF1-1: fondato → corretto — il summary di Stato non nominava Ultima e Restano — Services/CalcoliRicorrenti.cs:198 `/// <summary>La prossima rata e il residuo, prossima compresa; la rata di oggi conta come già pagata.</summary>`
  verificato: risolto — Services/CalcoliRicorrenti.cs:198 `/// <summary>La prossima rata, il residuo (prossima compresa), la data dell'ultima rata e quante ne restano; la rata di oggi conta come già pagata.</summary>`
- bug-hunter BH1: fondato → corretto — l'aiuto compariva sopra righe solo previste, che non si aprono — Pages/Spese.razor:242 `<p class="spiega">Tocca una spesa per modificarla.</p>`
  verificato: risolto — Pages/Spese.razor:242 `@if (speseDelMese.Any(s => !previste.Contains(s.Id)))`
- conformity CF1: fondato → corretto — la regola dei budget aperti era riscritta nel markup — Pages/BudgetEdit.razor:63 `var aperti = budgetDelloSpazio.Where(b => b.EndsOn is null).ToList();`
  verificato: risolto — Pages/BudgetEdit.razor:62 `var aperti = budgetDelloSpazio.Where(b => b.EndsOn is null && !disponibili.Contains(b.Category)).ToList();`
- backend-expert BE1: fondato → corretto — `Math.Abs` senza effetto nel ramo Residuo >= 0 — Pages/Budget.razor:91 `restano @Denaro.Testo(Math.Abs(s.Residuo))`
  verificato: risolto — Pages/Budget.razor:91 `<span class="quota dato">restano @Denaro.Testo(s.Residuo)&#160;€</span>`
- bug-hunter BH1-3: fondato → corretto — le modifiche da script scavalcavano maxlength="100000" — wwwroot/js/note-editor.js:62 `else area.setRangeText("\n" + rientro + "- [ ] ", cursore, cursore, "end");`
  verificato: risolto — wwwroot/js/note-editor.js:15-17, 46, 74, 93 `return !(area.maxLength > 0 && area.value.length - (a - da) + inserito.length > area.maxLength);`
- backend-expert BE1-3: fondato → corretto — listener per textarea con macchina a stati in C# e WeakMap in JS per lo stesso problema; un listener delegato su document basta — Pages/NoteEdit.razor:155 `private bool AreaVisibile => caricato && !sparita && (nota is not null || Nuova) && !anteprima;`
  verificato: risolto — wwwroot/js/note-editor.js:59-61; Pages/NoteEdit.razor:262-267, 295-306 `export function collega() { document.addEventListener("keydown", suTasto); return { ferma: () => document.removeEventListener("keydown", suTasto) }; }`
- backend-expert BE2-3: fondato → corretto — due rami di `grassetto` con lo stesso effetto — wwwroot/js/note-editor.js:70-76 `if (da !== a) { … } else { area.setRangeText("****", da, da, "end"); … }`
  verificato: risolto — wwwroot/js/note-editor.js:73-77 `area.setRangeText(inserito, da, a); area.setSelectionRange(da + 2, a + 2);`
Campione sugli infondati: nessun infondato in questa unità.

FUORI SCOPE:
- Il suffisso « · rata k/N» nella descrizione delle spese già segnate (Services/CalcoliRicorrenti.cs, `Occorrenza`) indica la rata di quel mese, mentre la lista ora dice «N pagate su M»: è testo salvato nel database, cambiarlo tocca i dati e il limite di 187 caratteri. Da decidere a parte.
- `setRangeText` non entra nello storico «annulla» del browser: Ctrl+Z dopo «Grassetto», «Casella da spuntare» o Invio su una casella non annulla quella modifica (limite noto, segnalato dall'autore e da bug-hunter).

GATE: mcp__synapse__build root=G:\Sviluppo\Eton\.unita\04-semplificazioni → build: succeeded — 0 errors, 0 warnings — 3.3s — root: G:/Sviluppo/Eton/.unita/04-semplificazioni
GATE: mcp__synapse__test root=G:\Sviluppo\Eton\.unita\04-semplificazioni → test: 0 failed, 487 passed, 0 skipped — 5.7s — root: G:/Sviluppo/Eton/.unita/04-semplificazioni

SCOSTAMENTI:
- Domanda al capo inviata 2026-12-07 00:40: voci 2, 6 e 8 (parte Home) descrivono il prototipo e non l'app (NoteEdit senza tasti, Home senza budget né confronto, nessun «Filtro attivo»); servivano due file nuovi fuori perimetro. Risposta di ETON COORD 01 alle 00:41: «sì, sì, sì» — crea wwwroot/js/note-editor.js e Pages/Home.razor.css (il perimetro si allarga a quei soli file); voce 6 non applicabile; nota del confronto «confronto col totale di <mese>».
- File fuori dal PERIMETRO originale, autorizzati dal capo: wwwroot/js/note-editor.js (nuovo), Pages/Home.razor.css (nuovo).
- Voce 6 non applicata (v. sopra). Nella voce 2, «Anteprima» è diventata «Vedi la nota» e non «Vedi la lista» come nell'analisi: una nota senza caselle non è una lista.
- Decisione dell'esecutore su una nota FUORI MANDATO di backend-expert (brief 1): nel dettaglio di un piano non ancora partito la riga nuova, che legge il piano salvato, poteva contraddire il numero di rate appena cambiato nel modulo; ora compare solo a piano partito (brief 5). Verificato dal checker: risolto — Pages/RicorrenteEdit.razor:118 `@if (Bloccato && CalcoliRicorrenti.Stato(conflitto ?? regola!, DateTime.Today) is { } statoPiano)`.
- Ordine di lavoro: tre implementer in parallelo; solo quello del brief 1 compilava. Il suo test non si è potuto vedere verde finché un errore Razor del brief 2 (RZ1010, BudgetEdit.razor:61) bloccava la build: corretto nel brief 4, poi build e test verdi.
- §7 non eseguito qui, come da GATE: le righe NON VERIFICABILE del tracciato vanno nel brief di live-testing della sessione con l'utente; ui-critic è dovuto (tabella §7, riga 3). Schermate da provare: Spese ricorrenti e dettaglio di un piano; Nota (tasti, Invio su casella, cambio di scheda); Home (confronto, a 360 px); Budget (sforato); Nuovo budget (categorie occupate, «Modificalo» sul rifiuto); Spese (aiuto in cima). Scenario tastiera per ognuna.

DECISIONI DELL'UTENTE QUI: nessuna

DA RATIFICARE:
- Il modulo JavaScript nuovo wwwroot/js/note-editor.js per i tasti dell'editor e Invio sulle caselle (autorizzato dal capo, fuori dal perimetro originale). Raccomandazione: tenerlo; senza, i tasti non possono scrivere dove sta il cursore.
- La nota del confronto in Home dice «confronto col totale di <mese>», mentre la guida approvata diceva «allo stesso giorno del mese»: il calcolo vero confronta col mese prima intero. Passare al confronto «allo stesso giorno» è una scelta dell'utente (cambia i numeri). Raccomandazione: valutarlo, perché a inizio mese il confronto col mese intero dice sempre «in meno».
- «Vedi la nota» al posto di «Anteprima» (l'analisi proponeva «Vedi la lista»). Raccomandazione: tenere «Vedi la nota».
- Voce 6 lasciata senza modifiche perché non applicabile all'app vera. Raccomandazione: chiuderla.

SEGNALAZIONI: nessuna

COMMIT: 45b9211
