BRIEF implementer 2 — unità 21: «Carte e budget», una scheda per carta, nuova carta, trasferimenti

Root del worktree: G:\Sviluppo\Eton\.unita\21-schermo-carte (path relativi a questa radice).
PROGETTO: nessun CLAUDE.md di progetto. Convenzioni: commenti e testi in italiano; errori del database mai mostrati grezzi
(Diagnostica.ErroreGestito in console, frase all'utente: Pages/SpesaEdit.razor:404-415); letture secondarie in un try
separato che non fa sparire il resto (Pages/Budget.razor:316-330); messaggi dei vincoli con
`catch (PostgrestException ex) when (LimitiCampi.Messaggio(ex.Content) is { } leggibile)` (Pages/ItemEdit.razor:380).
SPECIFICA-UI: guida approvata il 2026-12-17 | docs/direzione-visiva-area-spese.md (vince), poi docs/direzione-visiva.md.
Valori (copiati dalla guida, §2 dell'area spese):
- Sezione richiudibile: `<Richiudibile Forma="FormaRichiudibile.Sezione" ApertaAllInizio="true" Livello="2">`, titolo
  20px, totale a destra nell'intestazione (`.tot`), 24px fra due sezioni — come Pages/Budget.razor:66-86 e :140-150.
- Scheda di una carta = «Scheda di budget o fondo»: intestazione-pulsante (`<Richiudibile Forma="FormaRichiudibile.Scheda" Livello="3">`)
  con nome, numero grande mono 26px (`.bf-rimasto`, Pages/Budget.razor.css: `font: var(--p-cifra) var(--t-xl)/1.1 var(--f-cifra)`),
  aperta con le ultime 3 righe e le azioni (`.righe-s`, `.riga-s`, `.bf-azioni`); una colonna, due da 1100px (`.griglia-bf`).
- Rimasto/saldo: positivo `--testo`, zero `--testo-fioco`, negativo `--errore` → `CalcoliBudget.ClasseRimasto(valore)`.
- Pillola «principale»: la classe esistente `.stato-pill` (wwwroot/css/app.css:3151, alta 20px, 12px) — la stessa della
  pillola «in arrivo» della guida; nessuna pillola di navigazione nuova.
- Avvertenza del fondo, riga del riporto, periodo: come oggi (Pages/Budget.razor:175-183).
- Moduli: il pannello della guida (docs/direzione-visiva.md §«Pannello "Segna una spesa"»; campi alti 48px, etichetta
  `.etichetta-campo`, importo 64px mono 26px a destra): riusa le classi GLOBALI di wwwroot/css/app.css:2857-2945
  (`.velo-pannello`, `.pannello-spesa`, `.maniglia`, `.pannello-testa`, `.pannello-etichetta`, `.pannello-corpo`,
  `.pannello-piede`, `.campo`, `.etichetta-campo`, `.spiega`, `.errore-campo`) e il markup di Shared/PannelloSpesa.razor:14-30
  e :187-200 (piede). Escape chiude (PannelloSpesa.razor:346-349), non si chiude durante il salvataggio (:351-355),
  il fuoco va al primo campo all'apertura e torna all'invocante alla chiusura (:320-341).
WCAG: 2.1 AA
Un altro implementer lavora IN PARALLELO su Shared/SegnaSpesa.cs, Shared/PannelloSpesa.razor, Pages/SpesaEdit.razor,
Pages/Spese.razor, Shared/DettaglioSpesa.razor, Services/ExpenseRepository.cs, Pages/SpeseTabella.razor,
Services/LimitiCampi.cs e i test: NON toccarli. NON compilare e NON lanciare test: compila la sessione a fine giro.

NON TOCCARE: supabase/, Models/, Services/ (tutti), wwwroot/css/app.css salvo classi NUOVE (meglio nessuna), Layout/.

CONTRATTI (leggi le firme nel codice, non cambiarle):
- Services/CarteRepository.cs: :22 ElencaAsync; :38 `CreaAsync(Guid spazioId, Guid autore, string nome, decimal saldoIniziale,
  DateTime dataSaldo, Guid? fondo = null)`; :52 `RinominaAsync(Guid cartaId, int versioneLetta, string nome)` e :62
  `ArchiviaAsync(Guid cartaId, int versioneLetta, bool archiviata)` → `RisultatoSalvataggio<Card>` (Esito Salvata/Conflitto/
  Rifiutata/Sparita, Aggiornata); :73 `Task<bool> ScegliPrincipaleAsync(Guid spazioId, Guid? cartaId)` (null = nessuna);
  :115 `TrasferisciAsync(Guid spazioId, Guid autore, Guid? daCarta, Guid aCarta, decimal importo, DateTime data, string? nota)`
  (ArgumentException se importo <= 0 o da == a); :132 `Task<bool> AnnullaTrasferimentoAsync(Guid id)` (false = non
  annullato: sparito o non permesso); :146 `Task<DatiCarte> LeggiDatiAsync(Guid spazioId)`. Singleton, si inietta.
- Services/CalcoliCarte.cs: :39 `Elenco(spazioId, dati, conArchiviate)` → VoceCarta(Card? Carta, RecurringExpense? Fondo,
  decimal Saldo) con Chiave, Nome, Principale, Archiviata; :63 `Principale`; :68 `Movimenti(voce, dati)` → MovimentoCarta(Id,
  Data, Importo con segno, Tipo, Chi, Descrizione), dal più recente; :72 `PerPersona(movimenti)` → TotalePersona(Chi,
  Entrate, Uscite, Netto). Tipo: Spesa | Ricarica | TrasferimentoEntrata | TrasferimentoUscita (Id = id della spesa o del
  trasferimento, in dati.Trasferimenti).
- Shared/SegnaSpesa.cs (lo scrive l'altro implementer): `Apri(ElementReference? invocante, string? categoria = null,
  Guid? fondo = null, Guid? carta = null)`.
- Services/SpaceRepository.cs:8 `record Membro(Guid UtenteId, string Nome, string? Avatar, bool EProprietario)`, :123
  `MembriAsync(Guid spazioId)`; AuthStateService.GetUserIdAsync() → string (Guid.TryParse, come PannelloSpesa.razor:454).
- Regole del database: carte archiviate, non cancellate; trasferimenti annullati, non modificati; nome massimo 40
  caratteri, nota 200; una carta collegata a un fondo ha saldo iniziale 0; un fondo senza riga in cards (voce.Carta null)
  NON può essere origine o destinazione di un trasferimento.

FILE E COSA FARE

1. Pages/Budget.razor (+ Pages/Budget.razor.css)
   a. Nome: PageTitle «Carte e budget — Eton», TestataPagina Titolo «Carte e budget». Nell'Aiuto aggiungi in testa:
      «Una carta mostra quanto ti resta: il saldo da cui parti, più quello che ci trasferisci, meno le spese segnate con
      la carta. Le spese con la carta contano nel mese e nei budget come sempre.» Rotta invariata.
   b. Lettura (Leggi, :272-331): inietta CarteRepository Carte, SpaceRepository SpaziRepository, AuthStateService AuthState.
      Dopo i fondi, due try separati: (1) `datiCarte = await Carte.LeggiDatiAsync(attivo.Id); carteNonLette = false;` —
      il catch fa `datiCarte = null; carteNonLette = true;` e Diagnostica.ErroreGestito("[Budget] Carte non lette: …")
      (la tabella può non esistere ancora in produzione: la pagina NON deve rompersi); (2) membri (`MembriAsync`) solo se
      `!attivo.IsPersonal`, errore → lista vuota. `mioId` letto una volta (Guid.TryParse su GetUserIdAsync). Azzera tutto
      al cambio di spazio come gli altri campi (:274-286).
   c. Sezione «Carte», PRIMA del blocco del mese (:56-64), al posto della sezione «Fondi» (:138-204), che sparisce:
      - con le carte lette: intestazione `<b>Carte</b>` e small «N carte» (contando le voci non archiviate; i fondi
        sono voci), `.tot` = somma dei Saldo delle voci non archiviate, con ClasseRimasto. Corpo: `.griglia-bf` con una
        scheda per voce di `CalcoliCarte.Elenco(spazio, datiCarte, mostraArchiviate)`; sotto la griglia una riga
        `.bf-azioni` con «Nuova carta» (btn compatto primario) e, se esistono archiviate, «Mostra le archiviate (n)» /
        «Nascondi le archiviate». Nessuna voce: stato vuoto «Ancora nessuna carta.» + `.spiega` «Crea la tua carta
        principale per vedere quanto ti resta.» + «Nuova carta».
      - con le carte NON lette: la sezione si chiama comunque «Carte», mostra i fondi ESATTAMENTE come oggi (riusa il
        markup di :152-201 com'è) e in testa al corpo `<p class="bf-vuoto">Le carte non si leggono ancora: qui vedi i fondi.</p>`;
        niente «Nuova carta» né «Trasferisci». Se non ci sono fondi e le carte non si leggono, la sezione c'è lo stesso
        con quella frase.
   d. Scheda di una voce con Fondo == null (carta normale):
      - Testa: `.bf-testa` con `.bf-nome` = nome + (se Principale) `<span class="stato-pill">principale</span>` + (se
        Archiviata) `<span class="stato-pill">archiviata</span>`; `.bf-rimasto` = saldo con ClasseRimasto e
        `<small>€ di saldo</small>`. Nessuna barra.
      - Corpo: le ultime 3 righe di `CalcoliCarte.Movimenti(voce, datiCarte)` (tutte se la scheda è in «vedi tutti»), in
        `.righe-s`: una spesa è un `<a class="riga-s" href="expenses/@m.Id">`; un trasferimento è un
        `<button type="button" class="riga-s">` che arma l'annullamento (sotto). Testo: spesa → Descrizione; trasferimento
        in entrata → «Da @nome-dell'altra-carta» o «Da fuori» se FromCardId è null; in uscita → «Verso @nome»; ricarica
        (solo fondi) → «Ricarica»; la nota del trasferimento, se c'è, dopo « · ». Seconda riga `.sotto`: data
        (Testi.DataSola) e, in uno spazio condiviso, «· @nome di chi» (Chi → membri; «tu» se Chi == mioId; niente se non
        trovato). Importo `.importo.num`: «+» e classe `verde` se positivo, «−» se negativo, `<Cifra Valore="Math.Abs(m.Importo)" />&#160;€`.
        Nessun movimento: `<p class="bf-vuoto">Nessun movimento ancora.</p>`.
      - Solo in uno spazio condiviso e con almeno un movimento: sotto le righe un elenco `.carta-persone` (classe nuova in
        Budget.razor.css: righe min-height 44px, `--t-sm`, `--testo-tenue`, come `.bf-riporto`) di
        `CalcoliCarte.PerPersona(movimenti)`: «@nome» a sinistra, a destra «−uscite · +entrate» in `.num`.
      - Trasferimento armato: sotto le righe un riquadro `.bf-riporto`-like con «Trasferimento di X € del <data>» e
        `<ConfermaAzione Etichetta="Annulla il trasferimento" EtichettaConferma="Sì, annullalo" Occupato="@occupato"
        OnConferma="…" Chiave="@m.Id" />` (Shared/ConfermaAzione.razor, parametri a :56-65). Conferma →
        `AnnullaTrasferimentoAsync`; false → messaggio nella scheda «Non è stato annullato: può annullarlo chi l'ha fatto o
        chi possiede lo spazio.»; poi rilettura (RileggiInCoda).
      - Azioni (`.bf-azioni`): «Trasferisci» (primario, apre il pannello del punto 3 con destinazione questa carta),
        «Segna una spesa con la carta» (`Pannello.Apri(ref, carta: voce.Carta.Id)`, con un `@ref` per scheda come
        pulsantiFondo :240 e :193), «Vedi tutti i movimenti» / «Mostra solo gli ultimi» (alterna l'elenco completo nella
        scheda: HashSet<Guid> delle schede estese), «Gestisci» (apre il pannello del punto 2 sulla carta). Per una carta
        archiviata solo «Gestisci».
   e. Scheda di una voce con Fondo != null (fondo, con o senza carta collegata): la scheda di oggi (:160-198) con lo
      `StatoFondo` preso da `fondi` (Fondo.Id); se manca lo stato la riga «la prima ricarica arriva…» di oggi (:163-166).
      Differenze: il numero grande è `voce.Saldo` (comprende i trasferimenti della carta collegata), la testa porta la
      pillola «principale» se la voce lo è, e se `voce.Carta != null` le azioni aggiungono «Trasferisci» e «Gestisci».
      Il resto identico (riporto, periodo, avvertenza sotto il 20%, «Segna una spesa dal fondo», «Vedi tutte»).
      Per non scrivere due teste: TestaScheda (:334) prende un parametro in più `bool principale` e rende la pillola.
   f. I due pannelli (punti 2 e 3) si rendono in fondo alla pagina, fuori dalle sezioni; dopo un salvataggio riuscito
      la pagina rilegge con RileggiInCoda (:378).
   g. Testo `.legenda-bf` (:229): «Tocca una scheda per vederne gli ultimi movimenti.»

2. Shared/PannelloCarta.razor (nuovo) — «Nuova carta» e «Gestisci»
   Parametri: `bool Aperto`, `Guid SpazioId`, `string NomeSpazio`, `Card? Carta` (null = nuova), `bool CiSonoAltre`
   (esiste già una principale nello spazio), `ElementReference? Invocante`, `EventCallback OnChiudi`, `EventCallback OnSalvata`.
   Inietta CarteRepository, AuthStateService. Struttura del pannello come Shared/PannelloSpesa.razor (velo, aside
   role="dialog" aria-modal="true" aria-labelledby, inert quando chiuso, maniglia, testa con etichetta «In @NomeSpazio» e
   titolo «Nuova carta» / «@Carta.Name», «Chiudi», corpo in `<fieldset class="pannello-corpo" disabled="@occupato">`,
   piede con «Salva» primario pieno). L'id del titolo è unico per componente.
   - Nuova: Nome (`<input maxlength="40">`, obbligatorio, trim); «Saldo di oggi» (testo, inputmode decimal; vuoto = 0,
     altrimenti `Denaro.Prova` deve riuscire, messaggio `.errore-campo` «Scrivi un importo come 120 o 120,50.»);
     «Alla data» (input date, default oggi, anno fra 2000 e l'anno prossimo come PannelloSpesa.razor:88-91);
     casella «È la carta principale» (spuntata di default se `!CiSonoAltre`). `.spiega` sotto il nome: «Un nome che
     riconosci, come "Conto di casa" o "Prepagata".» Salva: `CreaAsync(SpazioId, autore, nome, saldo, data)` e, se la
     casella è spuntata, `ScegliPrincipaleAsync(SpazioId, nuova.Id)`.
   - Gestisci (Carta != null): Nome (precompilato), casella «È la carta principale» (stato attuale; nascosta se la carta
     è archiviata), e in fondo, staccato, un pulsante «Archivia la carta» (o «Riattiva la carta» se archiviata) con
     `.spiega` «Una carta archiviata sparisce dall'elenco e dai moduli, ma i suoi movimenti restano.». Salva: rinomina
     solo se il nome è cambiato (`RinominaAsync(Carta.Id, Carta.Version, nome)`), poi la principale solo se è cambiata
     (`ScegliPrincipaleAsync(SpazioId, spuntata ? Carta.Id : null)`). Archivia/Riattiva: `ArchiviaAsync(Carta.Id,
     Carta.Version, !Carta.Archived)` subito, poi OnSalvata e chiusura. Esiti: Conflitto → «Qualcuno l'ha appena
     cambiata: chiudi e riapri per vedere la versione nuova.»; Sparita → «Questa carta non c'è più.»; Rifiutata →
     «Non hai il permesso di cambiarla.».
   - Errori: vincoli → `LimitiCampi.Messaggio(ex.Content)`; altrimenti «Non è stato possibile salvare: riprova fra un
     momento. Quello che hai scritto è ancora qui.» in `<div class="errore" role="alert">`.
   - NESSUN campo per numeri di carta, IBAN o scadenze, e nessun testo che li chieda.
   - All'apertura (Aperto passa a true) i campi si ricaricano dalla Carta (o si svuotano per una nuova).

3. Shared/PannelloTrasferimento.razor (nuovo) — «Trasferisci»
   Parametri: `bool Aperto`, `Guid SpazioId`, `string NomeSpazio`, `IReadOnlyList<VoceCarta> Voci` (solo quelle con
   Carta != null e non archiviate: le filtra la pagina), `Guid? Verso` (destinazione preselezionata), `Guid? Da`
   (origine preselezionata: la principale, o null = da fuori), `ElementReference? Invocante`, `EventCallback OnChiudi`,
   `EventCallback OnSalvato`. Stessa struttura del pannello del punto 2; titolo «Trasferisci».
   Campi: «Da» (select: prima opzione «Da fuori (stipendio, contanti…)» valore "", poi le carte); «Verso» (select delle
   carte); «Importo» (come l'importo di PannelloSpesa: alto 64px, mono 26px, `Denaro.Prova`); «Data» (default oggi,
   stessa guardia sull'anno); «Nota» (`maxlength="200"`, facoltativa). Errore di campo se Da == Verso: «Scegli due carte
   diverse.» Salva: `TrasferisciAsync(SpazioId, autore, da, verso, importo, data, nota)`. Errori come al punto 2.
   La pagina passa Da = principale se la destinazione non è la principale, altrimenti null.

4. Shared/NavigazioneSpese.razor:24 «Budget e fondi» → «Carte e budget». Pages/Home.razor:187 solo il testo del link
   «Budget e fondi» → «Carte e budget» (nient'altro in Home). Shared/Navigazione.razor e Layout/ non nominano la voce:
   non toccarli.

BUDGET DI COMPLESSITÀ: due componenti nuovi (i due pannelli), nessun tipo C# nuovo, nessun servizio nuovo; un helper con
un solo call-site va inline; RenderFragment privati in Budget.razor ammessi (come TestaScheda/RigheScheda); al più una
classe CSS nuova oltre `.carta-persone`; nessun valore di colore, raggio o corpo che la guida non dia (se ne serve uno,
scrivilo in NOTE col perché).

verifica: `mcp__synapse__diagnostics` sui file toccati se disponibile; NON `mcp__synapse__build`/`test` (un altro
implementer scrive in parallelo): li lancia la sessione a fine giro. `dotnet build|test` in shell lo nega
hooks/build-via-synapse.ps1.

Ritorno: FATTO (file:line toccati) / DEVIAZIONI / VERIFICA / NOTE, oppure BLOCKED: <domanda>.
