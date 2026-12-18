BRIEF implementer 5 — unità 21: correzioni della review del brief 2 (pagina «Carte e budget» e pannelli)

Root del worktree: G:\Sviluppo\Eton\.unita\21-schermo-carte. Leggi prima handoff/21-schermo-carte/brief-implementer-2.md
(il brief originale: SPECIFICA-UI, CONTRATTI e regole valgono ancora) e il codice attuale dei file sotto.
PROGETTO: nessun CLAUDE.md di progetto.
SPECIFICA-UI: guida approvata il 2026-12-17 | docs/direzione-visiva-area-spese.md, poi docs/direzione-visiva.md — invariata:
nessun valore visivo nuovo, salvo la classe del punto 4 che copia valori già nel foglio.
WCAG: 2.1 AA
File di questo brief: Pages/Budget.razor, Pages/Budget.razor.css, Shared/PannelloCarta.razor,
Shared/PannelloTrasferimento.razor, Shared/SchedaCarta.razor (nuovo) e Shared/SchedaCarta.razor.css (nuovo),
wwwroot/css/app.css (una sola classe nuova, punto 4). Un altro implementer lavora IN PARALLELO su Pages/Spese.razor,
Pages/SpesaEdit.razor, Shared/PannelloSpesa.razor, Shared/SegnaSpesa.cs: non toccarli. NON compilare, NON lanciare test.
Contratto da Shared/SegnaSpesa.cs già nel codice: `PagataCon.Etichetta(VoceCarta v)` (testo di un'opzione con «(fondo)»).

1. (bug-hunter BH1-2) Shared/PannelloCarta.razor:~189-225 e Pages/Budget.razor:~654. Dopo Conflitto la versione
   aggiornata c'è già (`risultato.Aggiornata`) ma è scartata, e nessuno rilegge: riaprendo, stesso Conflitto per sempre.
   Correzione: su Conflitto il pannello prende `risultato.Aggiornata` come carta corrente, ricarica i campi da lì e
   mostra «Qualcuno l'ha appena cambiata: ora vedi la versione nuova. Controlla e salva di nuovo.»; su Sparita mostra
   «Questa carta non c'è più.». In tutti e due i casi la pagina si rilegge (vedi punto 2 per come).
2. (bug-hunter BH2-2 + conformity CO2-2) Shared/PannelloCarta.razor:201 e :219: il bool di ScegliPrincipaleAsync va
   controllato: false → errore «Non è stato possibile renderla principale: può averla archiviata qualcun altro. Riprova.»
   e il pannello resta aperto. Inoltre la pagina deve rileggere APPENA una scrittura è riuscita, anche se il passo dopo
   fallisce (creata la carta ma principale fallita; rinominata ma principale fallita). Separa i due significati:
   `OnSalvata` = «rileggi la pagina» (non chiude), la chiusura la fa il pannello con `OnChiudi` quando tutto è andato bene.
   Adegua Budget.razor (l'handler di OnSalvata rilegge e basta). Dopo la rilettura la pagina deve passare al pannello la
   Card aggiornata (cartaInGestione presa di nuovo da voci per Id dopo la rilettura), così un secondo tentativo non va in
   Conflitto con se stesso. Una carta creata e poi fallita sulla principale: dopo la rilettura è in elenco; il pannello,
   se l'utente riprova, NON ne crea una seconda (tieni `creata` finché il pannello resta aperto, come oggi).
3. (bug-hunter BH3-2) Shared/PannelloCarta.razor:121: il saldo iniziale accetta vuoto (= 0), «0», «0,00» e importi
   negativi (un conto in rosso), con al più due decimali. Usa Denaro.Verifica sul testo senza il «-» iniziale:
   `Valido` → ±valore; `NonPositivo` senza segno meno → 0; ogni altro esito → errore di campo con
   `Testi.MessaggioImporto(esito)` (se esiste, come in PannelloTrasferimento) o «Scrivi un importo come 120, 0 o -50.».
   Il placeholder resta «0,00». La spiega sotto il campo: «Quanto c'è oggi sulla carta. Può essere zero o negativo.»
   Una carta collegata a un fondo non passa da qui (resta 0).
4. (conformity CO4-2) Shared/PannelloCarta.razor:64-65: non riusare `.si-ripete`. Aggiungi in wwwroot/css/app.css,
   accanto a `.si-ripete` (~:2961), `.pannello-staccato { border-top: 1px solid var(--bordo); margin-top: var(--s4); }`
   (stessi valori) e usala.
5. (conformity CO1-2) Shared/PannelloTrasferimento.razor:27 e :37: il testo delle opzioni è `@PagataCon.Etichetta(v)`.
6. (bug-hunter BH4-2) Pages/Budget.razor:~508 e ~473: nella scheda di un fondo «Trasferisci» compare solo con
   `voce.Carta is not null && !voce.Archiviata`; la testa porta la pillola «archiviata» se la voce lo è.
7. (bug-hunter BH5-2) Pages/Budget.razor:~90-93: «Riprova» compare anche quando le carte sono lette e i fondi no
   (`fondiNonLetti`), con la frase «Non sono riuscito a leggere lo stato dei fondi.» in testa alla sezione.
8. (conformity CO3-2 + backend-expert BE2-2) Testa delle schede:
   - TestaScheda torna alla firma di HEAD (`git -C G:/Sviluppo/Eton/.unita/21-schermo-carte show HEAD:Pages/Budget.razor`,
     :334: nome, sotto, rimasto, speso, di, quota) più UN solo parametro opzionale in coda `RenderFragment? pillole = null`,
     reso subito dopo il nome. Il call-site dei budget torna senza argomenti in più.
   - Un frammento `Pillole(VoceCarta v)` rende «principale» e/o «archiviata» (`.stato-pill`); lo usano la testa del fondo
     e la testa della carta.
   - La testa di una carta normale è un frammento a sé, `TestaCarta(VoceCarta v)`: `.bf-nome` con nome e pillole,
     `.bf-rimasto` con saldo e «€ di saldo», nessuna barra (vedi la RISCRITTURA qui sotto).
         private RenderFragment TestaCarta(VoceCarta v) => @<span class="bf-testa">
             <span class="bf-nome"><span>@v.Nome @Pillole(v)</span></span>
             <span class="bf-rimasto"><span class="rimasto @CalcoliBudget.ClasseRimasto(v.Saldo)"><Cifra Valore="v.Saldo" /></span> <small>€ di saldo</small></span>
         </span>;
   - `SottoFondo` (un solo call-site) torna inline nel punto d'uso.
9. (backend-expert BE3-2) Pages/Budget.razor:~108-121, ~470-483: la distinzione carta / fondo con stato / fondo senza
   stato si fa UNA volta nel foreach, come qui, e spariscono TestaVoce, CorpoVoce e StatoDi:
         @foreach (var voce in schede)
         {
             if (voce.Fondo is not { } fondo) { <Richiudibile @key="voce.Chiave" ...><Testa>@TestaCarta(voce)</Testa><ChildContent><SchedaCarta ... /></ChildContent></Richiudibile> }
             else if (fondi.FirstOrDefault(f => f.Fondo.Id == fondo.Id).Stato is { } stato) { <Richiudibile ...><Testa>@TestaScheda(voce.Nome, …, Pillole(voce))</Testa><ChildContent>@CorpoFondo(voce, fondo, stato)</ChildContent></Richiudibile> }
             else { <p class="bf-vuoto">… la riga di oggi …</p> }
         }
10. (backend-expert BE1-2) Il corpo della scheda di una carta normale diventa un componente, Shared/SchedaCarta.razor,
    con lo stato per scheda dentro di sé (estesa, movimento armato, messaggio dell'annullamento, occupato, i riferimenti
    ai pulsanti): spariscono dalla pagina `estese`, `pulsantiCarta`, `schedaArmata`, `movimentoArmato`,
    `messaggioAnnulla`, `occupatoAnnulla`, `ChiaveAzione`/`Riferimento` e il corpo di CorpoCarta/RigaMovimento/
    TestoMovimento/Arma/Estendi/AnnullaTrasferimento.
    Parametri: `VoceCarta Voce`, `DatiCarte Dati` (per Movimenti e per il nome dell'altra carta di un trasferimento),
    `Func<Guid?, string?> NomeDi` (nome della persona; «tu» per chi guarda: lo calcola la pagina), `bool Condiviso`
    (spazio condiviso: mostra chi e il totale per persona), `bool Fermo` (la pagina sta rileggendo: pulsanti spenti),
    `EventCallback<ElementReference> OnTrasferisci`, `OnSegna`, `OnGestisci` (la pagina apre il pannello o il pannello
    della spesa con l'invocante ricevuto), `EventCallback OnCambiata` (dopo un annullamento riuscito: la pagina rilegge).
    Il comportamento a schermo resta quello di oggi; unica differenza ammessa: ogni scheda ha il suo trasferimento armato.
    CSS: le classi che la scheda usa e che oggi sono SCOPED in Pages/Budget.razor.css (`.bf-azioni`, `.bf-vuoto`,
    `.bf-riporto` se usata, `.carta-persone`) non raggiungono un componente figlio: copia le loro regole identiche in
    Shared/SchedaCarta.razor.css e sposta lì `.carta-persone` (che solo la scheda usa). Le classi globali (`.righe-s`,
    `.riga-s`, `.stato-pill`, `.verde`, `.num`) restano dove sono. Le regole `.bf-*` restano anche in Budget.razor.css,
    che le usa per budget e fondi.
    Nel testo dell'elenco per persona usa «tu» minuscolo come nelle righe (oggi «Tu»), e «altri» per chi non è noto.

BUDGET DI COMPLESSITÀ: un componente nuovo (SchedaCarta), nessun tipo C# nuovo, una classe CSS nuova in app.css; Budget.razor
deve uscire più corto di oggi; nessun helper con un solo call-site; nessun valore visivo nuovo.

verifica: `mcp__synapse__diagnostics` sui file toccati se disponibile; NON build/test (li lancia la sessione).
Ritorno: FATTO (file:line) / DEVIAZIONI / VERIFICA / NOTE, oppure BLOCKED: <domanda>.
