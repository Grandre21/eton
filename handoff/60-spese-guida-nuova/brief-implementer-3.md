# Brief 3 — Carte, limiti, valore degli investimenti
Leggi prima `brief-comune.md` in questa cartella.
FILE: `Services/CalcoliCarte.cs`, `Services/CalcoliPassaggi.cs` (solo i testi r. 211-212 circa), `Pages/Budget.razor(.css)`, NUOVI `Shared/BloccoLimiti.razor(.css)`, `Shared/SchedaCarta.razor(.css)`,
`Shared/Guadagno.razor`, `Pages/BudgetEdit.razor` (e `.css` se serve), test: `Eton.Tests/CalcoliCarteTests.cs`, `CalcoliPassaggiTests.cs`, `SchedaCartaTests.cs`.
PAGINA: CSS 147-389; limiti e carte 1334-1378; pannello «Altro» di una carta 2270-2292; modulo di un limite 2489-2516.

A. **Difetto degli investimenti.** «Allinea» (`NelleSezioni`, r. 145) conta il valore segnato PIÙ i movimenti dopo quel giorno; `InvestimentiDi` (r. 275) e `Pages/Budget.razor` (`TestaSezione`) il valore nudo.
   Test già scritto e rosso: `InvestimentiDi_e_NelleSezioni_danno_lo_stesso_valore_quando_si_versa_dopo_il_valore_segnato`; dopo il fix passa. Non cambiarlo.
   Fix: su `VoceCarta` una proprietà `public decimal? ValoreOggi { get; init; }`, riempita in `Elenco.SezioniDi` (r. 78-84) per gli investimenti con valore: `valore + saldo − SaldoAFineDi(id, dati, al)`.
   `InvestimentiDi` usa `v.ValoreOggi ?? v.Carta!.Valore ?? v.Saldo`; `SenzaValore` resta su `Carta.Valore is null`; i test che costruiscono `VoceCarta` a mano restano verdi. Tutto ciò che mostra il valore
   corrente (Carte, `SchedaCarta`) usa `ValoreOggi`; «valore al <data>» si dice solo del valore segnato. Aggiorna i `<summary>` non più veri (r. 138-142: «le pagine delle carte mostrano il valore segnato com'è»).
   `TotaleSaldi` NON cambia. Il pannello del valore è del brief 5, che legge `Voce.ValoreOggi`: il nome è un contratto.
B. **`BloccoLimiti.razor`**, senza parametri, eredita da `PaginaRegistro` se la sua macchina basta (Shared/PaginaRegistro.cs; `NomePlurale` = «i limiti»), altrimenti legge da sé. Prende da `Budget.razor` la lettura dei limiti del mese,
   la navigazione del mese, le ultime 3 spese, `SegnaDalBudget`, «In arrivo»/i limiti che partono dopo (ora «Partono più avanti»), l'ascolto di `Pannello.Segnata` (come in Budget: iscritto prima di
   `base.OnInitializedAsync`, tolto in `Dispose`). Aspetto da `bloccoLimiti`/`schedaBudget`: scheda, padding-block 12px, margine sotto `--s4`; «I tuoi limiti» e «Nuovo limite» (→ `expenses/budgets/new`); richiudibile «N in corso»
   (aperto da 1100px come la pagina se `Richiudibile` lo permette senza JS, se no chiuso); griglia gap `--s2`, due colonne da 1100px; testa del limite «restano 95,20 € di 120,00» o «oltre di X €», barra 12px;
   corpo «Spesi X €. Di solito con <carta>.», 3 spese, «Segna una spesa», «Vedi tutte» (`CalcoliBudget.IndirizzoSpeseDelMese`), «Cambia questo limite»; in fondo «Cambia i limiti» → `expenses/settings/limits`.
   Vuoto: «Un limite è il massimo che vuoi spendere al mese per una cosa, per esempio il bar. Ancora non ne hai.» Il cambio di mese resta (oggi c'è). Se la lettura fallisce: messaggio e «Riprova» dentro il blocco.
C. **`Pages/Budget.razor` diventa «Carte»**: testata «Carte» con le due azioni del comune, `<NavigazioneSpese Attiva="expenses/budgets" />`, promemoria dei 30 giorni, griglia di schede (`.griglia-carte`, due colonne da 1100px), principale per prima.
   Scheda: nome e pillola «principale», saldo `--t-2xl` 700, «Segna una spesa» (con quella carta, solo se `Pannello.Apri` lo permette già; altrimenti quello generico) e «Altro». «Altro» apre, nella scheda, ciò che `SchedaCarta` e il fondo
   offrono oggi: movimenti, Sposta soldi, Controlla il saldo, Aggiorna il valore, Modifica, spostamenti automatici, annullo di uno spostamento, vedi tutte. Le sezioni: «A parte, non compresi nella cifra qui sopra:» e una riga
   per ognuna, che si apre con la sua `SchedaCarta`; il totale degli investimenti con versato e guadagno resta. I fondi restano con riporto, periodo e avviso di soglia. «Controlla tutti i saldi, uno alla volta» apre
   `PannelloAllineaTutto`; «Aggiungi una carta o un salvadanaio»; «Mostra le nascoste (N)». Vuoto: «Qui vedi quanto c'è su ogni conto, carta e salvadanaio. Per ora non ce ne sono.»
   I sette pannelli restano sempre nel DOM, fuori dalle sezioni e dai rami; i loro parametri non cambiano. `?allinea=true` resta. Tolti da qui: limiti, mese, «In arrivo»; `AvvisiArchiviazione` e ciò che usa i limiti continua ad averli.
D. **`BudgetEdit.razor`**: «Nuovo limite»/«Limite», campi «Quanto al mese, al massimo», «Per quale categoria», «Pagato di solito con», «Parte da», «Quanto dura», «Chiudi a fine mese»; torna a `expenses` (indietro, dopo il salvataggio, dopo l'eliminazione).
   Tutti i campi, avvisi e guardie di oggi restano. «Salvo…» in attesa.
E. `CalcoliPassaggi.cs:211-212`: solo il testo, «budget» → «limite», col suo test.
TEST: aggiorna quelli che fissano testi cambiati, dichiarandoli. Non serve un test nuovo oltre a quello già rosso.
Budget: un componente nuovo (`BloccoLimiti`), nessun altro tipo. Il codice spostato si sposta, non si duplica.
