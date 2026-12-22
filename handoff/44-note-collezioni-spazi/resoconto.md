UNITÀ: 44 — ESITO: FATTO

TOCCATI:
- Eton.Tests/PermessiTests.cs → +23/−0
- Eton.Tests/SchemaCampiTests.cs → +77/−0
- Eton.Tests/ValoriElementoTests.cs → +142/−0
- Pages/Benvenuto.razor → +1/−0
- Pages/Benvenuto.razor.css → +14/−0
- Pages/CollectionDetail.razor → +23/−1
- Pages/CollectionEdit.razor → +203/−67
- Pages/ItemEdit.razor → +203/−43
- Pages/NoteEdit.razor → +144/−16
- Pages/SpaceDetail.razor → +5/−5
- Services/Permessi.cs → +37/−0
- Services/SchemaCampi.cs → +44/−17
- Services/SpaceStateService.cs → +24/−0
- Services/ValoriElemento.cs → +117/−6
- Shared/CampoInput.razor → +118/−53
- Shared/CampoInput.razor.css → +7/−0 (nuovo)

16 files changed, 1182 insertions(+), 208 deletions(-)

COSA CAMBIA PER CHI USA ETON:
- N1: «6,5%» e «3 €» si leggono come 6,5 e 3. Un valore che non si capisce ferma il salvataggio, dice quale campo e resta scritto. Vale anche per una data lasciata a metà.
- N2: «Esci dallo spazio» chiede conferma con lo stesso riquadro delle altre azioni e dice che per rientrare serve un codice nuovo.
- N3: un collegamento valido si apre con un clic in una scheda nuova, anche per chi può solo leggere. «www.example.com» vale come https; ciò che non è http o https è rifiutato.
- N4: in fondo a `/benvenuto` c'è «Informativa sulla privacy». La pagina si leggeva già senza accesso (Pages/Privacy.razor:2 `@layout VetrinaLayout`, fuori da AuthRedirect): mancava solo il collegamento.
- N5: gli errori usano il nome scritto dalla persona e «Scelta» al posto di «select»; senza nome dicono «campo numero 2».
- N6: togliendo un campo l'avviso compare solo se ci sono valori salvati, o se non si può sapere. Due campi con lo stesso nome fermano il salvataggio.
- N7: chi è stato tolto dallo spazio lo legge scritto; se non si sa la causa, la frase è vera in entrambi i casi.
- N8: se la nota non c'è più il testo resta a schermo e si può salvare come nota nuova o copiare.
- N9: chi può solo leggere arriva sulla nota resa, senza modulo.

REVIEW:

review: A — elemento e campi
  bug-hunter      RILIEVI: 3
                  NON VERIFICABILE — per live-testing/ui-critic: comportamento reale dell'input type=date a metà (eventi change/input, validity.badInput, se il re-render lo cancella) e resa del banner persa e del pulsante «Apri il collegamento».
  conformity      RILIEVI: 3
                  NON VERIFICABILE — per live-testing/ui-critic: la resa di .errore-campo fuori dal <label class="campo campo-dinamico">. Il campo ha margin-block: var(--s3) e l'errore sta come <p> fratello: potrebbe staccarsi dal suo campo. Da guardare anche l'impilamento di .valore-lettura dentro .campo-lettura e il bottone .apri-collegamento a 320 px.
  threat-hunter   RILIEVI: 0
  backend-expert  RILIEVI: 4
  test rosso      Un_numero_si_legge_anche_col_simbolo_accanto (4 casi): Assert.Equal() Failure: Values differ Expected: 6.5 Actual: null
  test rosso      Un_indirizzo_senza_schema_si_legge_come_https: Assert.Equal() Failure: Values differ Expected: https://www.example.com Actual: www.example.com
  test rosso      Un_testo_che_non_e_un_indirizzo_web_non_produce_un_collegamento (5 casi): Assert.Null() Failure: Value is not null Expected: null Actual: "mario@esempio.it"
  test rosso      Una_scelta_conserva_gli_spazi_della_sua_opzione: Assert.Equal() Failure: Values differ
  test rosso      Un_numero_per_la_modifica_conserva_tutti_i_decimali: Assert.Equal() Failure: Strings differ
  test rosso      Un_collegamento_valido_si_apre, Un_collegamento_non_web_non_si_apre: 'ValoriElemento' does not contain a definition for 'Collegamento'
  test rosso      Un_valore_vuoto_o_leggibile_non_ha_errore, Un_valore_illeggibile_ha_un_errore: 'ValoriElemento' does not contain a definition for 'Errore'
  test rosso      Un_campo_non_toccato_conserva_il_valore_salvato_cosi_com_e, Un_campo_cambiato_si_converte_e_uno_svuotato_si_toglie, Un_elemento_nuovo_scrive_solo_i_campi_compilati: 'ValoriElemento' does not contain a definition for 'DatiDaSalvare'
  checker         VERDETTI: fondati 3 · infondati 3 · fuori scope 0 · non verificabili 0
                  ROSSO: confermati 8 · non confermati 0 · non verificabili 0

review: B — note, collezioni, spazi, benvenuto
  bug-hunter      RILIEVI: 4
                  NON VERIFICABILE — per live-testing/ui-critic: contrasto e area di tocco del link «Informativa sulla privacy» nel piede di Benvenuto (--testo-tenue #a1a1a1 sullo sfondo del piede, min-height 48px), e se la scheda persa di NoteEdit si legge bene con la tastiera aperta su mobile.
  conformity      RILIEVI: 5
                  NON VERIFICABILE — per live-testing/ui-critic: contrasto e leggibilità del link in .piede a (--testo-tenue a --t-xs su --bordo); aspetto e allineamento della scheda «persa» in NoteEdit (due pulsanti in .azioni dentro .scheda.pericolo); ritorno a capo del pulsante «Sì, esci dallo spazio».
  threat-hunter   RILIEVI: 0
                  NON VERIFICABILE — per live-testing/ui-critic: contrasto e altezza del bersaglio del link «Informativa sulla privacy» nel piede di Benvenuto (.piede a, --testo-tenue, min-height: var(--tocco)).
  backend-expert  RILIEVI: 4
  test rosso      Due_campi_con_lo_stesso_nome_non_sono_validi (3 casi): Assert.False() Failure Expected: False Actual: True
  test rosso      Un_campo_senza_nome_si_indica_con_la_posizione: Assert.Contains() Failure: Filter not matched in collection
  test rosso      Una_scelta_con_poche_opzioni_usa_le_parole_a_schermo: Assert.Contains() Failure: Filter not matched in collection
  test rosso      Una_chiave_non_valida_non_si_mostra: Assert.DoesNotContain() Failure: Filter matched in collection
  test rosso      Ogni_tipo_ha_il_nome_che_si_legge_a_schermo: 'SchemaCampi' does not contain a definition for 'EtichettaTipo'
  test rosso      Un_campo_si_chiama_col_suo_nome_o_con_la_posizione: 'SchemaCampi' does not contain a definition for 'NomeCampo'
  test rosso      Chi_non_e_piu_nello_spazio_lo_legge_scritto, Se_non_si_sa_perche_manca_si_dicono_entrambi_i_casi: 'Permessi' does not contain a definition for 'NonPiuDisponibile'
  checker         VERDETTI: fondati 9 · infondati 0 · fuori scope 0 · non verificabili 0
                  ROSSO: confermati 8 · non confermati 0 · non verificabili 0

review: correzioni di A e B
  test rosso      Una_chiave_doppia_non_dice_che_i_valori_si_perdono: Assert.DoesNotContain() Failure: Filter matched in collection ↓ (pos 0) Collection: ["Il campo «Produttore» è danneggiato: toglilo e agg"···]
  checker         VERDETTI: risolti 21 · non risolti 0 · non verificabili 0
                  ROSSO: confermati 1 · non confermati 0 · non verificabili 0
  checker (S3)    VERDETTI: risolti 1 · non risolti 0 · non verificabili 0

CONTRATTI:
- Services/ValoriElemento.cs:119 `public static string? Collegamento(string? input)`
- Services/ValoriElemento.cs:141 `public const string DataIncompleta = "Qui serve una data completa: giorno, mese e anno.";`
- Services/ValoriElemento.cs:147 `public static string? Errore(string? input, string tipo)`
- Services/ValoriElemento.cs:166 `public static Dictionary<string, object> DatiDaSalvare(IReadOnlyDictionary<string, object>? salvati, IReadOnlyList<CampoDefinizione> campi, IReadOnlyDictionary<string, string> valori, IReadOnlyDictionary<string, string> iniziali)`
- Services/SchemaCampi.cs:58 `public static string EtichettaTipo(string tipo)`
- Services/SchemaCampi.cs:74 `public static string NomeCampo(CampoDefinizione campo, int posizione)`
- Services/Permessi.cs:106 `public static string NonPiuDisponibile(Oggetto oggetto, bool? ancoraMembro)` (per `Oggetto.Spesa` lancia: nessuno la chiama)
- Services/Permessi.cs:130 `public static string SalvataggioAltrove(string spazioPerso, string? spazioNuovo)`
- Services/SpaceStateService.cs:83 `public async Task<bool?> AncoraMembroAsync(Guid spazioId)`
- Shared/CampoInput.razor:107-111, parametri `EventCallback Uscita`, `string? Errore`, `bool SolaLettura`, `string IdControllo` (l'ultimo obbligatorio)

ADJUDICA (suffisso -1 = brief A, -2 = brief B; SX = rilievi della sessione):
- bug-hunter BH1-1: fondato → corretto — una data a metà come unica modifica non accendeva Salva — `dateAMeta.Count > 0 ||`
  verificato: risolto — Pages/ItemEdit.razor:283
- bug-hunter BH2-1: fondato → corretto — in sola lettura il numero si leggeva diverso dalla collezione — `"number" => ValoriElemento.DaTesto(Valore, "number") is { } numero ? ValoriElemento.Testo(numero, "number") : Valore,`
  verificato: risolto — Shared/CampoInput.razor:127
- bug-hunter BH3-1: fondato → corretto — la bozza della recensione spariva se l'elemento non c'era più — `@if (!Nuovo && collezione is not null)`
  verificato: risolto — Pages/ItemEdit.razor:202
- conformity CO1-1: infondato — un nodo del DOM è un riferimento JS valido; riaperto dalla sessione sul runtime installato — `await using var controllo = await JSRuntime.InvokeAsync<IJSObjectReference>("document.getElementById", $"campo-{indice}");`
- conformity CO2-1: infondato — le due forme del numero servono a cose diverse, lettura e modifica senza perdere decimali — `public static string PerModifica(object? valore, string tipo)`
- conformity CO3-1: infondato — `Collegamento` e `UrlAmmessa` hanno semantica opposta — `return Uri.TryCreate(testo, UriKind.Absolute, out var uri) && uri.Host.Length > 0 ? testo : null;`
- backend-expert BE1-1: fondato → corretto — indirizzo scomposto a mano — `return Uri.TryCreate(testo, UriKind.Absolute, out var uri) && uri.Host.Length > 0 ? testo : null;`
  verificato: risolto — Services/ValoriElemento.cs:138
- backend-expert BE2-1: fondato → corretto — `persa` ripetuta in più condizioni — `private bool PuoIntervenire => Nuovo || persa is not null`
  verificato: risolto — Pages/ItemEdit.razor:267
- backend-expert BE3-1: fondato → corretto — valore finto "-" per ottenere una frase — `"date" => DataIncompleta,`
  verificato: risolto — Services/ValoriElemento.cs:141
- backend-expert BE4-1: fondato → corretto — elenco composto nel markup — `private string? CampiDaCorreggere()`
  verificato: risolto — Pages/ItemEdit.razor:419
- bug-hunter BH1-2: fondato → corretto — la risposta tardiva del salvataggio di una pagina scriveva su quella aperta dopo — `if (mia != generazione) return;`
  verificato: risolto — Pages/NoteEdit.razor:475
- bug-hunter BH2-2: fondato → corretto — lo spazio scritto a schermo poteva non essere quello in cui si salvava — `@onclick="() => Scrivi(destinazione)"`
  verificato: risolto — Pages/NoteEdit.razor:74
- bug-hunter BH3-2: fondato → corretto — frase falsa sui valori persi per un campo doppio — `errori.Add($"Il campo {nome} è danneggiato: toglilo e aggiungilo di nuovo.");`
  verificato: risolto — Services/SchemaCampi.cs:109
- bug-hunter BH4-2: fondato → corretto — con 1000 elementi la lettura è troncata e «nessun valore» non è certo — `return elementi.Count >= ExpenseRepository.RighePerBlocco ? null : false;`
  verificato: risolto — Pages/CollectionEdit.razor:609
- conformity CO1-2: fondato → corretto — nome del campo ricomposto a mano — `SchemaCampi.NomeCampo(campi[i], i + 1)`
  verificato: risolto — Pages/ItemEdit.razor:424
- conformity CO2-2: fondato → corretto — frasi «non c'è più» riscritte in ogni pagina — `<p>@Permessi.NonPiuDisponibile(Permessi.Oggetto.Elemento, null)</p>`
  verificato: risolto — Pages/ItemEdit.razor:30
- conformity CO3-2: fondato → corretto — condizione di sola lettura non nominata — `private bool SolaLettura => !PuoIntervenire && !Cambiata;`
  verificato: risolto — Pages/NoteEdit.razor:242
- conformity CO4-2: fondato → corretto — annuncio per lettori di schermo messo in modo diverso fra pagine — `<p role="alert">@persa</p>`
  verificato: risolto — Pages/ItemEdit.razor:56
- conformity CO5-2: fondato → corretto — il collegamento non seguiva la guida approvata — `font-size: var(--t-md);`
  verificato: risolto — Pages/Benvenuto.razor.css:743
- backend-expert BE1-2: fondato → corretto — metodo di passaggio superfluo tolto; il parametro di `Scrivi` resta, serve a BH2-2 — `private Task Salva() => Scrivi(null);`
  verificato: risolto — Pages/NoteEdit.razor:387
- backend-expert BE2-2: fondato → corretto — `Togli` faceva troppe cose — `private async Task<bool?> HaValoriAsync(string chiave)`
  verificato: risolto — Pages/CollectionEdit.razor:600
- backend-expert BE3-2: fondato → corretto — ramo Spesa mai usato — `_ => throw new ArgumentOutOfRangeException(nameof(oggetto), oggetto, null),`
  verificato: risolto — Services/Permessi.cs:114
- backend-expert BE4-2: fondato → corretto — come CO3-2 — `private bool SolaLettura => !PuoIntervenire && !Cambiata;`
  verificato: risolto — Pages/NoteEdit.razor:242

Trovati dalla sessione rileggendo:
- S1, corretto: «Sovrascrivi» di una collezione non validava i campi — `if (!Verifica()) return;` — verificato: risolto — Pages/CollectionEdit.razor:858
- S2, corretto: «Copiato» restava acceso dopo altre modifiche — verificato: risolto — Pages/NoteEdit.razor:78
- S3, corretto: il controllo delle date, introdotto da questa unità, lasciava passare due clic ravvicinati su Salva (due elementi creati) — `if (occupato || mia != generazione) return false;` — verificato: risolto — Pages/ItemEdit.razor:462. Senza test rosso: è nel componente Razor e il progetto non ha una libreria per provarli.

FUORI SCOPE:
- «1.500» si legge 1,5: comportamento di prima, non toccato.
- Togliendo un campo e aggiungendone uno con lo stesso nome, la chiave può essere la stessa e i valori vecchi riappaiono sotto il campo nuovo (`SchemaCampi.ChiaveDa`).
- Un numero oltre 2^53 perde precisione (`Convert.ToDouble`).
- Frasi d'errore senza controllo di pagina nelle uscite anticipate di `Crea` (NoteEdit.razor:432 e :438, CollectionEdit.razor:750 e :756, in ItemEdit «La sessione non è più valida») e in `Elimina`: possono comparire sulla pagina aperta dopo. `Esci` dopo una creazione tardiva naviga comunque, limite già dichiarato in Shared/PaginaEditor.cs.
- `ItemEdit.Elimina` non ricontrolla `occupato`: lo copre solo il pulsante spento. Era già così.
- Il commento di Shared/ConfermaAzione.razor elenca ancora SpaceDetail fra i posti che non lo usano; Pages/SpesaEdit.razor:29 ha ancora la sua frase scritta a mano. Entrambi fuori perimetro.

GATE: mcp__synapse__test root=G:\Sviluppo\Eton\.unita\44-note-collezioni-spazi → test: 0 failed, 927 passed, 0 skipped — 10.8s

SCOSTAMENTI:
- Nessun file fuori perimetro, nessuna domanda al capo, nessuna dipendenza, nessuna migration, nessuna scrittura in un database.
- Una collezione che ha già due campi con lo stesso nome non si salva finché uno non viene rinominato: è l'effetto di N6.
- I test rossi li ha lanciati la sessione, non gli implementer, perché il mandato riserva a lei la build. Test di caratterizzazione, non rossi: `Uno_schema_diverso_da_http_e_https_non_passa` e tre casi aggiunti a `Un_collegamento_non_web_non_si_apre`.
- NON VERIFICABILE qui, da provare dal capo nel browser (§7), oltre alle righe dei revisori qui sopra. Il collegamento in fondo a Benvenuto ora è blu, `--t-md`, sottolineato: le righe che citano `--testo-tenue` descrivono la versione prima della correzione.
  1. Elemento: «6,5%», «3 €» e «abc» in un campo Numero; un collegamento «www.example.com» e uno «javascript:alert(1)».
  2. Elemento: data lasciata a metà, da sola e insieme ad altre modifiche; cancellare un pezzo di una data già salvata (il browser potrebbe svuotare il campo).
  3. Elemento: doppio clic veloce su Salva in creazione, ne deve nascere uno solo.
  4. Collegamento aperto in una scheda nuova, da chi scrive e da chi legge soltanto.
  5. Nota, elemento e collezione in sola lettura.
  6. Nota, elemento e collezione eliminati da un altro mentre li si modifica; per la nota «Salva come nota nuova» e «Copia il testo»; per l'elemento la bozza della recensione.
  7. Persona tolta dallo spazio mentre scrive.
  8. Collezione: togliere un campo con e senza valori salvati; due campi con lo stesso nome; un campo senza nome.
  9. «Esci dallo spazio»: conferma, annulla, uscita.
  10. Da `/benvenuto`, senza accesso, fino all'informativa.
  11. Giro di tastiera su ogni schermata toccata, e la resa a 320 px.

DECISIONI DELL'UTENTE QUI: nessuna

DA RATIFICARE:
- «Modifica collezione» compare solo a chi può davvero modificarla (Pages/CollectionDetail.razor), mentre prima apriva a tutti un modulo inutilizzabile. Raccomandazione: tenerlo; si annulla togliendo la condizione attorno al pulsante.
- Il collegamento all'informativa in fondo a `/benvenuto` usa lo stile dei collegamenti della guida approvata (docs/direzione-visiva.md:176), più visibile del testo attorno. Raccomandazione: tenerlo; si annulla nel CSS di Benvenuto.

SEGNALAZIONI: nessuna

NOTE: campoinput-data-a-met-letta-dal-dom-con--c1f4600e, schemacampi-chiaveda-pu-riusare-la-chiav-58ad8f6b (solo su questo PC, non nel commit)

COMMIT: 2907a1032b7c7609502d62728f7282b49c3d43e7
