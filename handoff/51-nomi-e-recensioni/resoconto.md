UNITÀ: 51 — ESITO: FATTO

Il codice è finito e i test sono verdi; niente è ancora stato visto in un browser: è il §7, che il mandato affida al capo
(elenco in `SCOSTAMENTI`).

- M11: una carta archiviata col nome di un'altra carta attiva della stessa persona non si riattiva: il pulsante è spento e sotto si
  legge «C'è già una carta attiva con questo nome: cambiale nome qui sopra e premi «Salva», poi riattivala.» Vale anche per
  salvadanai e investimenti. Creare una carta col nome di una archiviata resta permesso.
- M12: la causa non era il doppio clic. La riga che torna dalla creazione portava sempre versione 0, mentre nel database è 1: la
  prima modifica andava **sempre** in conflitto. Ora porta 1. Un conflitto vero si ferma ancora; il doppio clic parte una volta sola.
- «Salva recensione», «Sovrascrivi», «Ricarica» e «Chiudi» nell'elemento non tolgono più il fuoco dal campo data.
- Una data nuova scritta a metà accende «Salva» mentre si scrive: il primo clic dà la frase sulla data incompleta.

TOCCATI:
- Eton.Tests/CalcoliCarteTests.cs → +58/−0
- Eton.Tests/CampoInputTests.cs → +27/−6
- Eton.Tests/PagineEditorTests.cs → +88/−17
- Eton.Tests/ReviewRepositoryTests.cs → +263/−0 (nuovo)
- Pages/ItemEdit.razor → +8/−7
- Services/CalcoliCarte.cs → +14/−7
- Services/ReviewRepository.cs → +10/−2
- Shared/CampoInput.razor → +6/−6
- Shared/RecensioniElemento.razor → +5/−1
- Shared/SchedaConflitto.razor → +7/−2

REVIEW:

    review: test e correzione (brief 1 e 2, rivisti insieme)
      bug-hunter      RILIEVI: 0
                      NON VERIFICABILE — per live-testing/ui-critic: che `@onmousedown:preventDefault` su `<a>` «Chiudi» e sui pulsanti di `SchedaConflitto` tenga davvero il fuoco sul campo data e non blocchi il clic nel browser. Mi baso solo sui test strutturali, che controllano l'attributo emesso.
      conformity      RILIEVI: 3
      threat-hunter   RILIEVI: 0
      backend-expert  RILIEVI: 4
      test rosso      Premere_Salva_recensione_non_toglie_il_fuoco_dal_campo: il pulsante «Salva recensione» deve fermare il mousedown
      test rosso      L_elemento_in_conflitto_chiede_di_tenere_il_fuoco: Assert.Contains() Failure: Filter not matched in collection
      test rosso      La_scheda_di_conflitto_tiene_il_fuoco_solo_dove_serve: System.InvalidOperationException : SchedaConflitto non ha il membro «TieniFuoco»
      test rosso      Anche_un_salvadanaio_o_un_investimento_non_si_riattiva_col_nome_di_una_carta_attiva: Assert.Equal() Failure: Strings differ
      test rosso      Un_doppio_clic_su_Salva_crea_una_recensione_sola: Assert.Equal() Failure: Values differ Expected: 1 Actual: 2
      test rosso      Premere_Chiudi_nell_elemento_non_toglie_il_fuoco_dal_campo: il link «Chiudi» deve fermare il mousedown
      test rosso      Una_carta_archiviata_col_nome_di_una_attiva_non_si_riattiva: Assert.Equal() Failure: Strings differ
      test rosso      Una_recensione_appena_creata_si_modifica_al_primo_colpo: Assert.Equal() Failure: Values differ Expected: Salvata Actual: Conflitto
      test rosso      Il_campo_data_si_controlla_a_ogni_tasto_rilasciato: Eton.Tests/CampoInputTests.cs:27:13  error CS0117: 'CampoInput' does not contain a definition for 'ControllaData'
      checker         VERDETTI: fondati 2 · infondati 1 · fuori scope 0 · non verificabili 0
                      ROSSO: confermati 9 · non confermati 0 · non verificabili 0

    review: correzioni dopo la review (brief 3, solo test)
      checker         fix: risolti 3 · non risolti 0 · non verificabili 0

`live-testing` e `ui-critic` non lanciati: il §7 è del capo.

CONTRATTI:
- `public static string? MotivoArchiviazioneBloccata(Guid cartaId, IReadOnlyList<VoceCarta> elenco)` — Services/CalcoliCarte.cs:297 (firma invariata, un motivo in più)
- `[Parameter] public bool TieniFuoco { get; set; }` — Shared/SchedaConflitto.razor:37 (nuovo, spento per default: gli altri usi non cambiano)
- `[Parameter] public EventCallback ControllaData { get; set; }` — Shared/CampoInput.razor:118 (prima si chiamava `Uscita`; lo usa solo ItemEdit)

ADJUDICA:
- conformity CF1: fondato → non corretto (bassa, sotto soglia) — gli aiuti `Imposta` e `Leggi` sono ripetuti nel file di test nuovo; la copia per file è la prassi della suite — `private static void Imposta(object oggetto, string nome, object? valore)`
- conformity CF2: fondato → corretto — il test su «Salva» riusa ora i due aiuti — `var pagina = tipo == typeof(ItemEdit) ? ItemEditCaricato() : (PaginaEditor)Activator.CreateInstance(tipo)!;`
  verificato: risolto — Eton.Tests/PagineEditorTests.cs:173, 176
- conformity CF3: infondato — in nota e collezione nessun controllo scatta all'uscita da un campo, quindi il clic non si perde; riverificato da me con una ricerca di onblur, focusout e onchange nelle due pagine: nessun risultato — `@bind="titolo" @bind:event="oninput" disabled="@(occupato || !PuoIntervenire)" />`
- backend-expert BE1: fondato → corretto — il server finto tiene la riga ricevuta invece di smontarla e ricomporla — `private readonly JsonObject _riga = new();`
  verificato: risolto — Eton.Tests/ReviewRepositoryTests.cs:126, 227-228, 259
- backend-expert BE2: fuori scope — la ricerca di un file del repository è ripetuta in nove classi di test, decisione di progetto — `for (var dir = new DirectoryInfo(partenza); dir is not null && file is null; dir = dir.Parent)`
- backend-expert BE3: fondato → corretto — lo stesso di CF2 — `Assert.True(FermaIlMousedown(AttributiDelPulsantePrimario(Rendi(pagina))), "il pulsante «Salva» deve fermare il mousedown");`
  verificato: risolto — Eton.Tests/PagineEditorTests.cs:173, 176
- backend-expert BE4: fondato → corretto — tolto un ripiego irraggiungibile — `return trovato!;`
  verificato: risolto — Eton.Tests/PagineEditorTests.cs:106-111

FUORI SCOPE:
- BE2, decisione di progetto: un solo aiuto condiviso, al posto di nove copie, per trovare un file del repository nei test.
  Raccomandazione: farlo quando si tocca di nuovo quella parte, non da solo.
- CF1: gli aiuti di reflection ripetuti fra due file di test; andrebbe insieme a BE2.
- Anche le altre righe appena create (note, collezioni, elementi, spese, carte, regole, ricorrenti) tornano con versione 0. Oggi non
  risulta nessun flusso che le modifichi senza rileggerle, ma la ricerca è stata fatta leggendo il codice, non provando ogni pagina.

GATE: `mcp__synapse__test root=G:\Sviluppo\Eton\.unita\51-nomi-e-recensioni` → test: 0 failed, 1034 passed, 0 skipped — 7.3s

SCOSTAMENTI:
- NON VERIFICABILE qui, da provare nel browser sul database locale:
  1. M11: archiviare una carta, crearne un'altra con lo stesso nome (permesso), aprire quella archiviata: pulsante spento e frase.
     Cambiarle nome, «Salva», riattivarla. Ripetere con un salvadanaio e un investimento.
  2. M12: creare una recensione con un clic e modificarla subito: si salva al primo colpo. Ripetere con un doppio clic: una sola
     recensione, e la modifica si salva.
  3. M12, conflitto vero: stessa recensione aperta in due schede, modificata in una e poi nell'altra: la seconda si ferma e lo dice.
  4. Uscendo da un campo data, anche col calendario aperto, un solo clic basta su «Salva recensione», «Sovrascrivi con la mia»,
     «Ricarica la sua» e «Chiudi».
  5. Data nuova scritta a metà e nient'altro di cambiato: «Salva» si accende, il primo clic dà la frase; «Chiudi» chiede conferma.
  6. Tastiera: giro di Tab e Maiusc+Tab nell'elemento, attraverso il campo data.
- Il fermo sul mousedown vale anche per «Ricarica la sua», che il mandato non nominava: sta accanto a «Sovrascrivi» e ha lo stesso difetto.
- `Shared/PannelloCarta.razor` non toccato: spegne già il pulsante e mostra il motivo che riceve. `Pages/NoteEdit.razor`,
  `Pages/CollectionEdit.razor` e `Shared/PaginaEditor.cs` non toccati: non hanno campi data.
- Il test sul campo data, nella prima forma, sarebbe stato rosso anche col codice corretto. Rifatto, è stato visto fallire in una copia
  temporanea del codice di prima (commit 8ec49f6), poi tolta: non compila col nome nuovo del parametro, e col nome vecchio fallisce
  perché manca il controllo a ogni tasto.
- Dopo il rosso, il brief 3 ha semplificato il server finto e un test; asserzioni sul comportamento invariate, confermato dal checker
  (per le due caratterizzazioni senza confronto riga per riga con la versione precedente).
- La causa di M12 è provata con un test in locale, non leggendo i sorgenti della libreria: il loro scaricamento è stato negato
  (di notte la rete non c'è) e non è stato riprovato.
- Nessuna domanda al capo. Nessun file fuori perimetro toccato. Nessuna scrittura su database.

DECISIONI DELL'UTENTE QUI: nessuna

DA RATIFICARE:
- Il blocco di M11 è un pulsante spento con la frase sotto, non un messaggio dopo il clic. Raccomandazione: tenere, è come il pannello
  si comporta già negli altri casi bloccati.

SEGNALAZIONI: nessuna

NOTE: dopo-un-insert-postgrest-4-4-0-restituis-00d37015 (nota solo di questo PC, non nel commit)

COMMIT: c11983f
