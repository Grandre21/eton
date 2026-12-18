BRIEF implementer 3 — unità 21: «Pagata con» nei moduli della spesa, carta nel registro, fusione di SalvaAsync

Root del worktree: G:\Sviluppo\Eton\.unita\21-schermo-carte (path relativi a questa radice).
PROGETTO: nessun CLAUDE.md di progetto. Convenzioni: commenti e testi in italiano; errori del database mai mostrati grezzi
(Diagnostica.ErroreGestito in console, frase all'utente: vedi Pages/SpesaEdit.razor:404-415); letture secondarie in un
try separato che non fa sparire il resto (Pages/Spese.razor:523-533).
SPECIFICA-UI: guida approvata il 2026-12-17 | docs/direzione-visiva-area-spese.md (vince per l'area spese), poi
docs/direzione-visiva.md. Valori usati qui: riga-scheda di spesa con «categoria · chi» nella seconda riga in prosa 12px
fioca (§2, riga «Riga-scheda di spesa»): la carta si aggiunge come terzo pezzo della stessa riga, stesso stile; nessuna
pillola nuova; la riga del saldo della carta principale usa la classe esistente `.riepilogo-nota` (Pages/Spese.razor:104).
WCAG: 2.1 AA
Un altro implementer lavora IN PARALLELO su Pages/Budget.razor(+.css), Pages/Home.razor, Shared/NavigazioneSpese.razor,
Shared/PannelloCarta.razor, Shared/PannelloTrasferimento.razor: NON toccarli. NON compilare e NON lanciare test
(le build parallele si corrompono a vicenda): compila la sessione a fine giro.

NON TOCCARE: supabase/, Models/, Services/CalcoliCarte.cs, Services/CarteRepository.cs, Services/CalcoliSpese.cs,
Services/CalcoliBudget.cs, Services/TabellaSpese.cs, nessun file di test salvo il punto 9 (i test sono già scritti: Eton.Tests/SegnaSpesaTests.cs
righe 38-50 e da 104, Eton.Tests/LimitiCampiTests.cs righe 30-48 — leggili, il codice deve farli passare).

CONTRATTI (dall'unità 19, già nel codice — leggili, non cambiarli):
- Services/CarteRepository.cs:22 `Task<IReadOnlyList<Card>> ElencaAsync(Guid spazioId)` (archiviate comprese);
  :146 `Task<DatiCarte> LeggiDatiAsync(Guid spazioId)`. Registrato singleton (Program.cs:25): si inietta.
- Services/CalcoliCarte.cs:39 `Elenco(Guid spazioId, DatiCarte dati, bool conArchiviate = false)` → `VoceCarta(Card? Carta,
  RecurringExpense? Fondo, decimal Saldo)` con Chiave/Nome/Principale/Archiviata (:16-22): principale per prima, poi per nome.
  Una voce con Fondo != null è un fondo (con o senza riga in cards); con Fondo null è una carta normale.
  :63 `Principale(elenco)`.
- Regole del database: con una carta si pagano solo spese, non entrate; una carta collegata a un fondo NON si sceglie come
  carta di una spesa (si sceglie il suo fondo: `fondo:<Fondo.Id>`); un'occorrenza di una ricorrente può avere una carta ma
  non un fondo; fondo e carta insieme sono vietati.

FILE E COSA FARE

1. Shared/SegnaSpesa.cs
   - `public Guid? Carta { get; private set; }` (summary: la carta da preselezionare in «Pagata con», arrivando dalla scheda
     di una carta); `Apri(ElementReference? invocante, string? categoria = null, Guid? fondo = null, Guid? carta = null)`
     che la imposta come Fondo (SegnaSpesa.cs:30-38). Aggiorna il summary di Fondo («Pagata con»).
   - In fondo al file `public static class PagataCon` con ESATTAMENTE l'API dei test (Eton.Tests/SegnaSpesaTests.cs da
     riga 104): `const string Nessuna = ""`; `Valore(Guid? fondo, Guid? carta)` → "fondo:<guid>" / "carta:<guid>" / Nessuna,
     ArgumentException se tutti e due; `Leggi(string? valore)` → `(Guid? Fondo, Guid? Carta)`, (null, null) per tutto ciò
     che non è nostro. Un summary di una riga: codifica in un testo la scelta di un <select>, che lega solo stringhe.
     In più l'overload che porta la regola «una carta collegata a un fondo si sceglie come il fondo» (rilievo della review):
         public static string Valore(VoceCarta voce)
             => voce.Fondo is { } f ? Valore(f.Id, null) : Valore(null, voce.Carta!.Id);
     e usalo OVUNQUE si codifica una voce dell'elenco (opzioni dei <select>, confronti con la scelta) nei punti 4 e 5.

2. Services/ExpenseRepository.cs — fondere le due SalvaAsync (righe 320-355 circa)
   - Togli l'overload a 7 argomenti (:328). Resta UNA `SalvaAsync(Guid speseId, int versioneLetta, decimal importo,
     string descrizione, string categoria, DateTime data, Guid? fondo, Guid? carta)` che scrive sempre fondo e carta
     (null toglie), ArgumentException se tutti e due. Porta dentro SalvaCorpoAsync (togli il parametro scriviCarta: la
     carta si scrive sempre). Riscrivi il summary: un solo salvataggio, che scrive sempre fondo e carta.
   - Nient'altro nel file.

3. Pages/SpeseTabella.razor righe 562 e 639: aggiungi `nuova.CardId` come ultimo argomento della chiamata.
   (TabellaSpese.Applica copia già CardId: Services/TabellaSpese.cs:312.)

4. Shared/PannelloSpesa.razor — «Pagata da» diventa «Pagata con» (righe 93-109, 214-218, 259, 300-309, 365, 408-433, 478-491)
   - Inietta `CarteRepository Carte`.
   - Sostituisci `fondi` e `fondoScelto` con: `IReadOnlyList<VoceCarta> voci` (l'elenco unificato) e `string pagataCon =
     PagataCon.Nessuna`. In LeggiFondiAsync (rinominala LeggiPagateConAsync, stessa struttura e stesse guardie sullo spazio):
     leggi le regole come oggi (`Ricorrenti.ElencaAsync`) e, in un try SEPARATO, le carte (`Carte.ElencaAsync`); se le
     carte falliscono (la tabella può non esistere ancora in produzione) si va avanti con `[]` e Diagnostica.ErroreGestito.
     Poi `voci = CalcoliCarte.Elenco(spazio, new DatiCarte(carte, regole, [], []))` — il saldo qui non si usa, serve solo
     l'elenco e l'ordine. Se le regole falliscono si comporta come oggi (return, lista com'era).
   - Valore di ogni opzione: `PagataCon.Valore(v)`; testo: `v.Nome`, e per
     un fondo `v.Nome + " (fondo)"`. Prima opzione `<option value="">Nessuna: i tuoi soldi</option>`.
   - Campo visibile (oggi CampoFondoVisibile, :259): `nuovoTipo == Spesa && forma == UnaVolta && voci.Count > 0`.
     Etichetta «Pagata con». Sotto: con un fondo la frase di oggi (:107); con una carta
     `<p class="spiega">Conta nel mese come sempre, e scala il saldo di «@nome».</p>`.
   - Preselezione (:302-309): con `Stato.Carta` → `pagataCon = PagataCon.Valore(null, carta)`; con `Stato.Fondo` come oggi
     ma con PagataCon.Valore(fondo, null). Dopo la lettura, se il valore scelto non è fra le opzioni torna Nessuna (:431).
   - Entrata (:365) e dopo il salvataggio (:491): `pagataCon = PagataCon.Nessuna`.
   - Salvataggio (:478-479): `var (fondo, carta) = CampoVisibile ? PagataCon.Leggi(pagataCon) : (null, null);` e
     `Repository.CreaAsync(..., nuovoTipo, fondo, carta)`.

5. Pages/SpesaEdit.razor — stesso campo (righe 135-168, 249-262, 316-318, 384-401, 446-462, 485-495)
   - Inietta `CarteRepository Carte`. Lettura: dopo le regole, try separato per `Carte.ElencaAsync(spesa.SpaceId)`;
     `nonLetti = regoleNonLette || carteNonLette` sostituisce fondiNonLetti; con nonLetti il campo mostra solo la frase
     «Non sono riuscito a leggere carte e fondi dello spazio: il collegamento resta com'è.» e il salvataggio passa i valori
     della spesa così come sono (oggi :450-451 fa lo stesso col fondo).
   - `pagataCon` = `PagataCon.Valore(spesa.FundId, spesa.CardId)` al caricamento, dopo il salvataggio, in Ricarica.
     `Cambiata` confronta con lo stesso valore.
   - Opzioni: Nessuna + le voci di `CalcoliCarte.Elenco(spesa.SpaceId, new DatiCarte(carte, regole, [], []))`, con in più,
     come oggi per il fondo (:151, `CalcoliFondo.Sceglibili(regole, spesa?.FundId)`), la voce già collegata alla spesa se
     l'elenco non la contiene: un fondo che non è più un fondo («… (non più un fondo)») o una carta archiviata
     («… (archiviata)»). Un'occorrenza di una ricorrente (spesa.RecurringId != null) mostra solo Nessuna e le carte
     normali (voci con Fondo null), niente fondi.
   - Visibile: `Tipo == Spesa && (spesa ha già fondo o carta || (!nonLetti && opzioni oltre Nessuna > 0))`.
     In sola lettura (!PuoIntervenire) mostra il nome scelto o «I tuoi soldi», etichetta «Pagata con».
   - Frase sotto come nel pannello (fondo: quella di oggi :165; carta: quella del punto 4).
   - Salvataggio (:451-452): `var (fondo, carta) = PagataCon.Leggi(pagataCon);` e la SalvaAsync unica con `fondo, carta`.

6. Pages/Spese.razor — carta nella riga, saldo della principale, dettaglio
   - Inietta `CarteRepository Carte`. Campi: `IReadOnlyList<VoceCarta> voci = []` (con le archiviate, per i nomi) e
     `VoceCarta? principale`. Azzerali dove oggi si azzera `fondi` (:456). In Leggi, dopo il try dei fondi (:523-533), un
     try separato: `var dati = await Carte.LeggiDatiAsync(attivo.Id); voci = CalcoliCarte.Elenco(attivo.Id, dati, true);
     principale = CalcoliCarte.Principale(CalcoliCarte.Elenco(attivo.Id, dati));` — un errore lascia voci vuote e
     principale null, con Diagnostica.ErroreGestito("[Spese] Carte non disponibili: …"); niente a schermo.
   - `private string? NomeCarta(Guid? id) => id is null ? null : voci.FirstOrDefault(v => v.Carta?.Id == id)?.Nome;`
     accanto a NomeFondo (:661).
   - Riga (:607-612): dopo il pagante, se `NomeCarta(s.CardId) is { } carta` → `<span>· @carta</span>`.
   - Riepilogo (:100-109): dopo le due note esistenti, se `principale is { } p && !soloFondo`:
     `<p class="riepilogo-nota">Carta principale «@p.Nome»: saldo <span class="num"><Cifra Valore="p.Saldo" /> €</span> · <a href="expenses/budgets">Vedi le carte</a></p>`.
     Il link di :108 diventa «Vedi carte e budget».
   - DettaglioSpesa (:280): passa anche `NomeCarta="@NomeCarta(sd?.CardId)"`.

7. Shared/DettaglioSpesa.razor (righe 28-44): `[Parameter] public string? NomeCarta { get; set; }`; «Pagata da» → «Pagata con»;
   ramo nuovo fra fondo e «I tuoi soldi»: `else if (s.CardId is not null)` → `<text>Carta @(NomeCarta ?? "")</text>` più
   `<span class="spiega">Conta nel mese e scala il saldo della carta.</span>`.

8. Services/LimitiCampi.cs — tre voci in Vincoli (:14-28): `cards_name_lunghezza` e `card_transfers_note_lunghezza` →
   FraseTesto; `cards_name_forma` → «Il nome della carta non può essere vuoto: scrivine uno.».

9. Due ritocchi ai test (correzioni della review del giro 1; unica eccezione al «nessun file di test»):
   - Eton.Tests/LimitiCampiTests.cs:70-71: aggiungi "20261218000000_carte.sql" all'array `migrazioni` del test
     Ogni_vincolo_tradotto_esiste_nella_migrazione, e aggiorna il commento di riga 70 (le carte hanno la loro migrazione).
   - Eton.Tests/SegnaSpesaTests.cs, Theory dei valori non nostri (riga 149 circa): aggiungi
     `[InlineData("fondo:non-un-guid")]` e `[InlineData("carta:")]`.

BUDGET DI COMPLESSITÀ: nessuna astrazione nuova oltre PagataCon; nessun tipo nuovo oltre PagataCon; un helper con un solo
call-site va inline; nessun file nuovo. Niente campi per numeri di carta, IBAN o scadenze, né testi che li chiedano.

verifica: `mcp__synapse__diagnostics` sui file toccati (se il tool è disponibile); NON `mcp__synapse__build`/`test`: le
lancia la sessione a fine giro (un altro implementer scrive in parallelo). `dotnet build|test` in shell lo nega
hooks/build-via-synapse.ps1.

Ritorno: FATTO (file:line toccati) / DEVIAZIONI / VERIFICA / NOTE, oppure BLOCKED: <domanda>.
