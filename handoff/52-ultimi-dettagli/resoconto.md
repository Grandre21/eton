UNITÀ: 52 — ESITO: FATTO

TOCCATI:
- Eton.Tests/CalcoliBudgetTests.cs → +23/−0
- Eton.Tests/CalcoliCarteTests.cs → +32/−0
- Eton.Tests/CalcoliFondoTests.cs → +27/−0
- Eton.Tests/FusioneRicorrentiTests.cs → +23/−0
- Eton.Tests/PagineEditorTests.cs → +146/−0
- Eton.Tests/ReviewRepositoryTests.cs → +22/−0
- Pages/CollectionDetail.razor → +15/−6
- Pages/ItemEdit.razor → +61/−27
- Services/CalcoliBudget.cs → +4/−2
- Services/CalcoliCarte.cs → 19 righe cambiate
- Services/CalcoliFondo.cs → +1/−1
- Services/CalcoliRicorrenti.cs → +9/−2
- Shared/RecensioniElemento.razor → +94/−49
- wwwroot/css/app.css → +5/−2

REVIEW:

    review: unità intera (M13-M18)
      bug-hunter      RILIEVI: 3
                      NON VERIFICABILE — per live-testing/ui-critic: il contorno 2px del cursore Voto su :focus-visible (resa reale), e che il fuoco su `<div tabindex=-1>` vuoto/avviso nel figlio non mostri un anello indesiderato.
      conformity      RILIEVI: 1
      threat-hunter   RILIEVI: 0
      backend-expert  RILIEVI: 2
                      NON VERIFICABILE — per live-testing/ui-critic: resa del contorno del cursore Voto (`.voto-input input[type=range]:focus-visible` in wwwroot/css/app.css) e dell'intestazione di CollectionDetail, che durante il caricamento mostra «Collezione» senza icona e poi nome e icona.
      test rosso      A_parita_di_giorno_i_movimenti_di_una_carta_vanno_dall_ultimo_inserito: CalcoliCarteTests.cs:144 Assert.Equal() Failure: Collections differ
      test rosso      A_parita_di_giorno_le_spese_del_fondo_vanno_dall_ultima_inserita: CalcoliFondoTests.cs:73 Assert.Equal() Failure: Collections differ
      test rosso      A_parita_di_giorno_le_ultime_spese_del_budget_sono_le_ultime_inserite: CalcoliBudgetTests.cs:89 Assert.Equal() Failure: Collections differ
      test rosso      A_parita_di_giorno_le_righe_vanno_dall_ultima_inserita_e_le_previste_in_fondo: FusioneRicorrentiTests.cs:154 Assert.Equal() Failure: Collections differ
      test rosso      Eliminare_un_elemento_dice_che_spariscono_le_recensioni_solo_se_ci_sono (0, 1, 3, null): System.InvalidOperationException : ItemEdit non ha il membro «quanteRecensioni»
      test rosso      Un_elemento_sparito_lascia_un_solo_messaggio: PagineEditorTests.cs:298 Assert.NotNull() Failure: Value is null
      test rosso      Un_elemento_sparito_lascia_copiabile_cio_che_era_scritto: PagineEditorTests.cs:298 Assert.NotNull() Failure: Value is null
      test rosso      Con_l_elemento_sparito_la_recensione_non_si_salva: System.InvalidOperationException : RecensioniElemento non ha il membro «ElementoSparito»
      test rosso      Il_conteggio_delle_recensioni_e_ignoto_finche_non_si_legge: System.InvalidOperationException : RecensioniElemento non ha il membro «Conteggio»
      test rosso      Il_titolo_della_collezione_c_e_anche_durante_il_caricamento: PagineEditorTests.cs:411 Assert.NotEmpty() Failure: Collection was empty
      test rosso      Dopo_Salva_recensione_il_fuoco_va_all_esito: ReviewRepositoryTests.cs:40 System.NullReferenceException
      checker         VERDETTI: fondati 3 · infondati 0 · fuori scope 1 · non verificabili 0
                      ROSSO: confermati 11 · non confermati 0 · non verificabili 0
      checker         VERDETTI: risolti 5 · non risolti 0 · non verificabili 0   (sulle correzioni)

CONTRATTI:
- `public sealed record MovimentoCarta(Guid Id, DateTime Data, DateTime InseritoIl, decimal Importo, TipoMovimentoCarta Tipo, Guid? Chi, string Descrizione)` — Services/CalcoliCarte.cs:23
- `[Parameter] public EventCallback<string> OnElementoSparito { get; set; }` — Shared/RecensioniElemento.razor:177 (prima senza argomento; lo usa solo Pages/ItemEdit.razor)
- `[Parameter] public bool ElementoSparito { get; set; }` — Shared/RecensioniElemento.razor:181
- `[Parameter] public EventCallback<int?> OnConteggio { get; set; }` — Shared/RecensioniElemento.razor:184

ADJUDICA:
- bug-hunter BH1: fondato → corretto — recensioni mai lette ed elemento sparito mostravano «nessun voto» — `@if (!(recensioniNonLette && ElementoSparito))`
  verificato: risolto — Shared/RecensioniElemento.razor:12
- bug-hunter BH2: fondato → corretto — le ultime spese del budget ordinavano le previste per un Id casuale (preesistente) — `.ThenByDescending(s => s.CreatedAt == default ? Guid.Empty : s.Id)`
  verificato: risolto — Services/CalcoliBudget.cs:119
- bug-hunter BH3: fuori scope — la tabella delle spese ha un criterio suo per i pareggi, file fuori perimetro e non toccato — `.OrderByDescending(r => r.Spesa.CreatedAt).ThenBy(r => r.Chiave, StringComparer.Ordinal)`
- conformity CF1: fondato → corretto — titolo della collezione scritto due volte — `private string TitoloSchermata => collezione?.Name ?? "Collezione";`
  verificato: risolto — Pages/CollectionDetail.razor:185
- backend-expert BE1: fondato → corretto — la motivazione nel commento di `persaInLettura` era falsa; il campo resta, perché calcolarlo chiuderebbe i campi a chi riporta la bozza al valore salvato — `private bool SolaLettura => persa is null ? !PuoIntervenire && !Cambiata : persaInLettura;`
  verificato: risolto — Pages/ItemEdit.razor:302
- backend-expert BE2: fondato → corretto — `InseritoIl` era facoltativo, dimenticarlo non dava errore — `return movimenti.OrderByDescending(m => m.Data).ThenByDescending(m => m.InseritoIl).ThenByDescending(m => m.Id).ToList();`
  verificato: risolto — Services/CalcoliCarte.cs:372

Nessun rilievo infondato, quindi nessun campione da riaprire. BH1 riaperto anche dalla sessione prima della correzione: confermato.

FUORI SCOPE:
- BH3, Pages/SpeseTabella.razor:444: nella tabella delle spese, due righe dello stesso giorno con la stessa data d'inserimento (in pratica due ricorrenti previste) escono in un ordine fisso ma diverso da quello del registro. Le righe normali vanno già dall'ultima inserita. Visibilità bassa.

GATE: mcp__synapse__test root=G:\Sviluppo\Eton\.unita\52-ultimi-dettagli → test: 0 failed, 1048 passed, 0 skipped — 10.8s

SCOSTAMENTI:
- M13: `Services/ExpenseRepository.cs` non modificato. Le letture a blocchi restano ordinate per (spent_on, id), che le tiene stabili fra un blocco e l'altro; l'ordine visibile si fa in memoria sull'insieme letto. Le ricorrenti previste non hanno data d'inserimento: stanno in fondo al loro giorno, nell'ordine delle regole.
- M14: se il numero di recensioni non è noto (lettura non finita o fallita) la conferma dice «Se qualcuno ha recensito l'elemento, spariscono anche le recensioni. Non si può annullare.».
- M15: la regola di `.voto-input` sta in `wwwroot/css/app.css`. Causa: `input:focus { outline: none }` batteva la regola generale. Tolto l'alone sul pomello: la guida visiva vuole il solo contorno.
- M16: il fuoco va all'esito anche dopo «Togli la mia recensione», perché il pulsante premuto sparisce.
- M17: se «Elimina» dell'elemento viene rifiutato, il messaggio resta quello di prima: da quel rifiuto non si sa se l'elemento è sparito.
- M18, causa: il fuoco cerca il titolo al primo disegno della pagina, e lì c'era solo lo scheletro di caricamento. Ora il titolo c'è subito, «Collezione» finché non arriva il nome; resta anche quando la collezione non si trova o non si legge.
- I test rossi li ha eseguiti la sessione, non l'implementer (la build la lancia solo lei); il checker li ha confermati sull'output salvato. Per quattro degli undici il rosso è «membro mancante», non un comportamento sbagliato.
- BH1 e BH2 corretti senza un test dedicato: verificati a codice.
- Dopo il controllo delle correzioni è cambiata solo una frase di commento in Services/CalcoliCarte.cs:321; test rilanciati dopo.
- §7 non eseguito, spetta al capo. NON VERIFICABILE qui, da provare nel browser sul database locale:
  1. M13: due movimenti dello stesso giorno su carta, fondo e registro; il secondo inserito sta sopra.
  2. M14: «Elimina» di un elemento senza recensioni, con una e con più d'una.
  3. M15: Tab fino al cursore «Voto», contorno blu di 2px come gli altri controlli.
  4. M16: «Salva recensione» e «Togli la mia recensione», il fuoco è sul messaggio e non compare un anello indesiderato.
  5. M17: elemento eliminato da un'altra finestra, poi «Salva recensione» e «Salva»: un solo messaggio, pulsanti spenti, testo ancora copiabile; anche da membro che non è l'autore.
  6. M18: apertura di una collezione, fuoco sul titolo; il passaggio da «Collezione» al nome con l'icona non disturba.
  7. Scenario tastiera (Tab e Maiusc+Tab) sulla pagina dell'elemento e su quella della collezione.

DECISIONI DELL'UTENTE QUI: nessuna

DA RATIFICARE:
- Frase di conferma quando il numero di recensioni non è noto. Raccomandazione: tenerla, meglio un avviso condizionale che il silenzio. Si annulla togliendo il caso `null` in Pages/ItemEdit.razor, `PerditaRecensioni`.

SEGNALAZIONI: nessuna

NOTE: spesetabella-riga-444-pareggia-le-righe--a5e451f6

COMMIT: cb9619af1a4eee0bc3e12cd1806542e7f8e6ad97
