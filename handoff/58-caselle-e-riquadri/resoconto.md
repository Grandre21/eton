UNITÀ: 58 — ESITO: FATTO

Lavoro in due commit su `main`, non spinti: `1e4b638` (prima parte) e `de69161` (seconda parte: resa delle caselle nelle liste, chiesta dal capo
dopo la sua prova nel browser, passata su tutti i 17 passi). La resa della seconda parte non è misurata: la riguarda il capo, coi valori attesi in
SCOSTAMENTI.

TH2 (chi scrive una nota condivisa poteva coprire lo schermo di chi la apre) è corretto in un terzo commit, `b2dacba`, chiesto dal capo: vedi
«TH2 dopo la chiusura» in fondo. I numeri di TOCCATI e la riga del GATE sono di prima di quel commit.

TOCCATI (le due parti insieme):
- Eton.Tests/MarkdownRendererTests.cs → +227/−0
- Eton.Tests/PagineEditorTests.cs → +127/−2
- Pages/BudgetEdit.razor → +2/−2
- Pages/NoteEdit.razor → +123/−18
- Pages/Privacy.razor → +3/−2
- Pages/RicorrenteEdit.razor → +1/−1
- Services/MarkdownRenderer.cs → +108/−2
- Shared/MarkdownView.razor → +6/−8
- Shared/NavigazioneSpese.razor.css → +3/−14
- Shared/RiepilogoPeriodo.razor.css → +4/−19
- wwwroot/css/app.css → +34/−5
- wwwroot/js/note-editor.js → +53/−5
- handoff/58-caselle-e-riquadri/ → dodici brief e questo resoconto

REVIEW:

    review: 3 — riquadri, moduli, frasi
      bug-hunter      RILIEVI: 0
      conformity      RILIEVI: 0
      threat-hunter   RILIEVI: 0
      backend-expert  non lanciato — 6 files changed, 28 insertions(+), 41 deletions(-)
                      · 0 create mode · 0 dichiarazioni/endpoint
      checker         nessuna istruttoria

    (Un revisore del brief 3 ha lasciato due dubbi NON VERIFICABILE; il testo esatto e il nome sono andati persi in una compaction, qui il
    riassunto: il contatore «N di M caratteri» in BudgetEdit, ora a 12 px dal campo Descrizione; la resa della casella da 44 px col margine
    sinistro negativo nella lista. Sono nei passi 12 e 14 di SCOSTAMENTI.)

    review: 1+2 — test e caselle spuntabili
      bug-hunter      RILIEVI: 4
      conformity      RILIEVI: 1
                      NON VERIFICABILE — per live-testing/ui-critic: il fuoco che torna sulla casella dopo il ridisegno (tocco, Spazio, clic sulla label).
      threat-hunter   RILIEVI: 1
      backend-expert  RILIEVI: 2
      test rosso      Spuntare_cambia_solo_il_segno_di_quella_casella: 198,40 CS1061 'Spunta'
      test rosso      Con_due_righe_uguali_cambia_solo_quella_toccata: 205,55 CS1061 'Spunta'
      test rosso      Una_casella_in_un_blocco_di_codice_non_si_spunta: 217,28 CS1061 'Spunta'
      test rosso      Ogni_casella_di_una_nota_mista_si_spunta_al_suo_posto: 246,60 CS1739 'caselleAttive'
      test rosso      Una_posizione_sbagliata_o_uno_stato_gia_vero_non_cambia_niente: 275,31 CS1061 'Spunta'
      test rosso      Le_caselle_attive_portano_posizione_e_nome: 280,80 CS1739 'caselleAttive'
      test rosso      Il_nome_di_una_casella_non_puo_uscire_dall_attributo: 307,31 CS1501
      test rosso      Una_casella_nel_testo_di_un_immagine_non_diventa_un_elemento: 320,74 CS1739 'caselleAttive'
      test rosso      Una_casella_non_salvata_resta_com_era: System.InvalidOperationException : NoteEdit non ha il membro «Markdown»
      test rosso      In_una_nota_nuova_la_spunta_cambia_il_testo: System.InvalidOperationException : NoteEdit non ha il membro «Markdown»
      test rosso      Con_un_conflitto_aperto_le_caselle_non_rispondono: System.InvalidOperationException : NoteEdit non ha il membro «Markdown»
      test rosso      Le_caselle_si_accendono_solo_se_l_editor_e_collegato: System.InvalidOperationException : NoteEdit non ha il membro «Markdown»
      test rosso      Le_caselle_spente_non_portano_la_posizione: Assert.Contains() Failure: Sub-string not found
      checker         VERDETTI: fondati 4 · infondati 0 · fuori scope 1 · non verificabili 0
                      ROSSO: confermati 8 · non confermati 5 · non verificabili 0
                      (i 5 rieseguiti davvero sul codice di prima e confermati al giro dopo: vedi SCOSTAMENTI)

    review: 4+5 — test e correzioni ai rilievi
      bug-hunter      RILIEVI: 2
      conformity      RILIEVI: 2
      threat-hunter   RILIEVI: 0
      backend-expert  RILIEVI: 3
      test rosso      Il_nome_di_una_casella_si_ferma_alla_successiva: Assert.Equal() Failure: Collections differ
      test rosso      Il_nome_di_una_casella_ha_un_limite: Values differ Expected: 200 Actual:   5000
      test rosso      Una_spunta_in_corso_e_una_modifica_non_salvata: Values differ Expected: True Actual:   False
      test rosso      Dopo_una_spunta_non_riuscita_quella_in_fila_non_parte: la seconda spunta deve aspettare il suo turno, non andare persa
      checker         VERDETTI: risolti 7 · non risolti 0 · non verificabili 0
                      ROSSO: confermati 9 · non confermati 0 · non verificabili 0

    review: 6 — fila delle spunte e semplificazioni
      bug-hunter      RILIEVI: 0
      conformity      RILIEVI: 0
      threat-hunter   RILIEVI: 0
      backend-expert  RILIEVI: 0
      checker         VERDETTI: risolti 12 · non risolti 0 · non verificabili 0

    review: 7+8 — caselle in colonna, rientro, caselle spente
      bug-hunter      RILIEVI: 3
                      NON VERIFICABILE — per live-testing/ui-critic: resa e misure a 390 px, compresi i casi BH7-BH9 (riassunto).
      conformity      RILIEVI: 0
                      NON VERIFICABILE — per live-testing/ui-critic: `- uno [ ] due`, casella a metà voce (riassunto).
      threat-hunter   RILIEVI: 1
                      NON VERIFICABILE — per live-testing/ui-critic: la resa a 390px delle voci con più caselle sulla stessa riga.
      backend-expert  non lanciato — brief 7: 1 file changed, 17 insertions(+); brief 8: 2 files changed, 24 insertions(+), 6 deletions(-)
                      · 0 create mode · 0 dichiarazioni/endpoint
      test rosso      Una_casella_spenta_ha_la_stessa_struttura_di_una_attiva: Assert.Equal() Failure: Values differ Expected: 2 Actual:   0
      checker         VERDETTI: risolti 3 · non risolti 0 · non verificabili 0
                      ROSSO: confermati 1 · non confermati 0 · non verificabili 0

    review: 9+10 — la casella a metà riga resta al suo posto
      bug-hunter      RILIEVI: 1
                      NON VERIFICABILE — per live-testing/ui-critic: titolo dentro una voce (`- # [ ] x`) (riassunto; corretto col brief 12)
      conformity      RILIEVI: 1
                      NON VERIFICABILE — per live-testing/ui-critic: che con `margin-block` negativo la casella `in-riga` non alzi davvero la riga, anche dove il corpo del testo non è quello base (`--sopra` contiene `em`, che si risolve sull'elemento che la usa).
      threat-hunter   RILIEVI: 0
                      NON VERIFICABILE — per live-testing/ui-critic: una voce il cui paragrafo diventa una tabella (riassunto; corretto col brief 12)
      backend-expert  non lanciato — brief 10: 2 files changed, 17 insertions(+), 6 deletions(-)
                      · 0 create mode · 0 dichiarazioni/endpoint
      test rosso      Una_casella_a_meta_riga_resta_al_suo_posto: Assert.Equal() Failure: Collections differ
      checker         VERDETTI: risolti 5 · non risolti 0 · non verificabili 0 (BH8 a parte: fondato)
                      ROSSO: confermati 1 · non confermati 0 · non verificabili 0

    review: 11+12 — caselle in una tabella o in un titolo
      bug-hunter      RILIEVI: 0
      conformity      non lanciato — brief 11: 1 file changed, 2 insertions(+); brief 12: 2 files changed, 7 insertions(+), 4 deletions(-)
      threat-hunter   RILIEVI: 0
      backend-expert  non lanciato — brief 11: 1 file changed, 2 insertions(+); brief 12: 2 files changed, 7 insertions(+), 4 deletions(-)
                      · 0 create mode · 0 dichiarazioni/endpoint
      test rosso      Una_casella_a_meta_riga_resta_al_suo_posto: Assert.Equal() Failure: Collections differ
      checker         VERDETTI: risolti 6 · non risolti 1 · non verificabili 0
                      ROSSO: confermati 1 · non confermati 0 · non verificabili 0

CONTRATTI: nessuna firma decisa dal capo. Firme risultanti:
- `public string InHtml(string? markdown, bool caselleAttive = false)` — Services/MarkdownRenderer.cs:39
- `public string? Spunta(string? markdown, int posizione, bool spuntata)` — Services/MarkdownRenderer.cs:82 (null se non c'è niente da cambiare)
- `[Parameter] public bool CaselleAttive { get; set; }` — Shared/MarkdownView.razor:12
- `public async Task<bool> Spunta(int posizione, bool spuntata)` — Pages/NoteEdit.razor:437, chiamata dal JS
- `export function collega(pagina)` — wwwroot/js/note-editor.js:66

ADJUDICA:
- bug-hunter BH1: fondato → corretto — dopo il ridisegno il fuoco poteva finire sulla casella sbagliata — `if (riuscita && ultima !== null && document.activeElement === document.body) {`
  verificato: risolto — wwwroot/js/note-editor.js:90
- bug-hunter BH2: fondato → corretto — la spunta in fila cancellava il messaggio d'errore di quella prima — `if (eliminato || (dopoUnAltra && errore is not null)) return false;`
  verificato: risolto — Pages/NoteEdit.razor:459
- bug-hunter BH3: fondato → corretto — si usciva senza domanda durante una spunta — `protected override bool Cambiata => spunteInCorso > 0 || (Nuova || persa is not null`
  verificato: risolto — Pages/NoteEdit.razor:249
- bug-hunter BH4: fuori scope — un tocco durante «Salva» è scartato senza messaggio; la casella resta com'era e la pagina dice «Salvo…» — `if (occupato && spunteInCorso == 0) return false;`
- conformity CC1: fondato → corretto — una pagina chiusa mentre il modulo si caricava lasciava vivo l'ascoltatore — `if (!eliminato) istanza = await modulo.InvokeAsync<IJSObjectReference>("collega", riferimento);`
  verificato: risolto — Pages/NoteEdit.razor:371
- threat-hunter TH1: fondato → corretto — una nota ostile con migliaia di caselle bloccava la scheda — `foreach (var pezzo in Seguito().TakeWhile(p => p is not TaskList))`
  verificato: risolto — Services/MarkdownRenderer.cs:166
- backend-expert BE1: fondato → corretto — semplificazione in MarkdownRenderer.cs, riscritta ancora al brief 6 — `private static string Nome(TaskList casella)`
  verificato: risolto — Services/MarkdownRenderer.cs:152 (riga del brief 5)
- backend-expert BE2: fondato → corretto — memoria dell'ultimo testo reso — `if (ultimo == (Testo, CaselleAttive)) return;`
  verificato: risolto — Shared/MarkdownView.razor:14
- bug-hunter BH5: fondato → corretto — fra due spunte in fila «Salva» si riaccendeva e dava un falso conflitto; difetto introdotto dal brief 5 — `if (--spunteInCorso == 0) occupato = false;`
  verificato: risolto — Pages/NoteEdit.razor:464
- bug-hunter BH6: fondato → corretto — le spunte in fila partivano a pagina chiusa — `if (eliminato || (dopoUnAltra && errore is not null)) return false;`
  verificato: risolto — Pages/NoteEdit.razor:459
- conformity CC2: fondato → corretto — il taglio del nome poteva spezzare un'emoji — `var fine = char.IsHighSurrogate(nome[LunghezzaNome - 1]) ? LunghezzaNome - 1 : LunghezzaNome;`
  verificato: risolto — Services/MarkdownRenderer.cs:183
- conformity CC3: fondato → corretto — riconoscimento della casella scritto due volte — `if (!eCasella(toccata)) return;`
  verificato: risolto — wwwroot/js/note-editor.js:77
- backend-expert BE3: fondato → corretto — `Nome` troppo intricata — `foreach (var pezzo in Seguito().TakeWhile(p => p is not TaskList))`
  verificato: risolto — Services/MarkdownRenderer.cs:166
- backend-expert BE4: fondato → corretto — rilascio del modulo scritto due volte — `await Rilascia();`
  verificato: risolto — Pages/NoteEdit.razor:374
- backend-expert BE5: fondato → corretto — fila fatta con una catena di Task — `private readonly SemaphoreSlim turno = new(1, 1);`
  verificato: risolto — Pages/NoteEdit.razor:228

Seconda parte (le righe di MarkdownRenderer.cs citate sopra sono quelle di `1e4b638`). I tre difetti segnalati dal capo sono corretti, verificati
sui valori del codice e non sulla resa: interlinea e allineamento (wwwroot/css/app.css:1939), rientro della lista figlia (app.css:1937), caselle
spente come le attive (app.css:1949).
- bug-hunter BH7: fondato → corretto — una casella a metà riga saltava in testa alla voce — `var classe = ApreLaVoce(casella) ? "casella" : "casella in-riga";`
  verificato: risolto — wwwroot/css/app.css:1948
- bug-hunter BH8: fondato → non corretto (bassa, sotto soglia) — voce madre senza testo con lista figlia: aree sovrapposte di circa 9×24 px — `.markdown .task-list-item > ol { margin-top: var(--sopra); }`
- bug-hunter BH9: fondato → corretto, con un residuo — una casella in riga alzava la riga a 44 px — `.markdown .casella.in-riga { position: static; vertical-align: middle; margin-block: calc(-1 * var(--sopra)); }`
  verificato: non risolto — wwwroot/css/app.css:465 (solo nel titolo grande dentro una voce, `- # [ ] titolo`: circa 39 px invece di 28; in FUORI SCOPE. Al giro prima, su prosa, il verdetto era risolto — wwwroot/css/app.css:1947)
- bug-hunter BH10: fondato → corretto — in una tabella dentro una voce le caselle uscivano dalle celle e si impilavano; difetto introdotto dal brief 10 — `return blocco is ParagraphBlock { Parent: ListItemBlock voce } && voce[0] == blocco;`
  verificato: risolto — Services/MarkdownRenderer.cs:115
- conformity CC4: fondato → corretto — i 44px ricopiati quattro volte — `--lato: 44px;`
  verificato: risolto — wwwroot/css/app.css:1932
- threat-hunter TH2: fondato → corretto in `b2dacba` — preesistente (il codice era già così in 7e715f5), aperto da me, all'inizio fuori scope: le classi dei blocchi di codice venivano dal testo della nota — `foreach (var blocco in documento.Descendants<FencedCodeBlock>())`

FUORI SCOPE:
- BH8: voce madre senza testo con lista figlia, aree sovrapposte di circa 9×24 px.
- Residuo di BH9: `- # [ ] titolo`, la riga cresce di circa 11 px.
- Due caselle a metà riga su righe consecutive della stessa voce hanno le aree in parte sovrapposte: 44 px non stanno in righe da 24.
- Dalla prima parte (i primi due sono limiti di questa funzione, gli altri c'erano già):
- BH4: un tocco su una casella mentre «Salva» è in corso non ha effetto e non lo dice.
- Se durante una fila di spunte si passa a «Scrivi», quelle in attesa sono scartate senza messaggio; le caselle restano com'erano.
- L'informativa non cita il profilo tenuto nel browser (`eton.profilo`, Services/AllineatoreProfilo.cs:21); «Esci» lo cancella.
- Dopo «Esci» restano nel browser `eton.tutorial.spese-tabella` e `eton.primi-passi`.
- Alla scadenza della sessione Services/SupabaseService.cs:296 chiama `SignOutAsync` e non `LogoutAsync`: spazio, carta e profilo restano nel browser. La frase dell'informativa parla solo di «Esci», quindi resta vera.

GATE: mcp__synapse__test → test: 0 failed, 1121 passed, 0 skipped — 15.0s — root: G:/Sviluppo/Eton

SCOSTAMENTI:
- Seconda parte aggiunta dal capo (messaggio dal suo id, 2026-12-22) a unità già chiusa: due difetti di resa nelle liste, perimetro
  `wwwroot/css/app.css` e `Services/MarkdownRenderer.cs` coi suoi test. Rispettato.
- Le voci segnate «(riassunto)» nei tracciati non sono copie esatte.
- Resa da misurare al capo, a 390 px. Valori attesi, calcolati dal codice:
  a. Voce che va a capo, anche con grassetto o link: 24 px fra una riga e l'altra; la seconda riga parte alla stessa x del testo della prima (68, cioè 32 px dalla voce a x 36).
  b. Quadratino 20×20 a x 36, centrato sulla prima riga (centro a 22 px dall'alto della voce); area toccabile 44×44; voci alte almeno 44 px; nessuna sovrapposizione fra voci vicine.
  c. Lista annidata: casella figlia a circa x 71 (35 px dalla madre); la sua area comincia sotto quella della madre.
  d. Caselle spente: stesse misure e posizioni di quelle attive; la lista non si sposta quando compare un conflitto.
  e. `- sì [ ] no [ ]`: le caselle restano fra le parole e la riga resta di 24 px.
  f. Tabella dentro una voce, con caselle nelle celle: ognuna resta nella sua cella e si spunta quella toccata.
  g. Lista con righe vuote fra le voci: stessi valori di a e b.
- Prima parte:
- File fuori perimetro: `wwwroot/js/note-editor.js` (il tocco e il fuoco si gestiscono solo lì) e `Services/MarkdownRenderer.cs`, se non è contato fra «i servizi delle note».
- Prova rossa: 5 dei 13 test del brief 1 all'inizio erano rossi solo perché il progetto di test non compilava. Li ho eseguiti davvero sul codice di prima in un worktree temporaneo del commit 7e715f5, poi tolto: tutti rossi.
- Il selettore del tasto fisso è `.pagina-entra > .campi-ricorrente` e non `.campi-ricorrente`, usata anche altrove.
- BH5 non ha un test automatico: è verificato solo leggendo il codice. Va provato nel browser (passo 5).
- `wwwroot/js/note-editor.js` non è coperto da nessun test né dalla build: solo revisione e prova nel browser.
- §7 fatto dal capo, che riferisce tutti i 17 passi passati (il 5 campionato ogni 20 ms), sul codice di `1e4b638`. Passi e risultato atteso:
  1. Nota con caselle, «Vedi la nota», tocco su una casella: si spunta, compare «Salvata.»; chiusa e riaperta, è ancora spuntata. Un altro tocco la toglie, e resta tolta.
  2. Nota con due righe uguali `- [ ] pane`: toccando la seconda cambia solo la seconda. In «Scrivi» il resto del testo è identico.
  3. Nota con `- [ ] x` dentro un blocco di codice e una casella vera dopo: nel blocco non c'è casella, e la vera cambia al suo posto.
  4. Tre o quattro tocchi rapidi su caselle diverse: si salvano tutte, nessun avviso di conflitto.
  5. Durante quella fila (rete rallentata) «Salva» e il titolo restano spenti fino all'ultima spunta, senza accendersi in mezzo.
  6. Tocco con rete rallentata e subito uscita: compare la domanda sulle modifiche non salvate.
  7. Tastiera: Tab arriva alla casella, Spazio la cambia, il fuoco resta lì dopo il salvataggio. Lo stesso col tocco e col clic sulla riga di testo.
  8. Senza rete: la casella torna com'era e la pagina dice che non è stato possibile salvare la spunta.
  9. La stessa nota modificata da un'altra sessione, poi un tocco qui: scheda di conflitto, caselle spente, nessuna conferma di salvataggio.
  10. Chi non può modificare la nota: caselle visibili e spente.
  11. Nota nuova: in anteprima la casella cambia il testo; si salva solo con «Salva».
  12. Casella nell'anteprima: area di almeno 44×44 px, allineata col testo e senza coprire la riga vicina; nome accessibile uguale al testo della riga.
  13. Spese a 390 e a 360 px: nessuno scorrimento orizzontale, «Saldo» e «Categorie» interi. Su schermo largo le schede del riepilogo restano affiancate.
  14. Nuovo budget: 12 px sopra «Descrizione» e «Durata»; il contatore dei caratteri si legge bene, staccato dal campo.
  15. «Nuova ricorrente» a 390 px: «Dal» scoperto e niente tasto fisso. Il tasto c'è nelle altre pagine e, da 900 px, anche qui.
  16. Modifica di una ricorrente e di un pagamento a rate: sotto la carta c'è la frase per ciò che si ripete, non quella della spesa singola.
  17. Informativa: dice che l'ultima carta di ciascuno spazio resta nel browser; dopo «Esci» la carta non è più proposta.

DECISIONI DELL'UTENTE QUI: nessuna

DA RATIFICARE:
- Una spunta salva anche le altre modifiche in corso di titolo e testo. Raccomando di tenerlo: la nota si salva intera, come con «Salva».
- Su una nota nuova, o non più disponibile, la spunta cambia solo il testo finché non si preme «Salva». Raccomando di tenerlo: non c'è una nota su cui salvare.
- Se un altro ha cambiato la nota, la spunta resta nel testo da portare avanti e la scheda dice che non è salvato. Raccomando di tenerlo: è ciò che l'app fa già col testo.
- Dopo una spunta non riuscita, quelle toccate subito dopo non partono. Raccomando di tenerlo: altrimenti il messaggio d'errore sparirebbe.
- Riepilogo e pillole di Spese vanno a capo invece di scorrere di lato, diversamente dalla guida del 2026-12-17. Raccomando di tenerlo: lo chiede il mandato.
- Sotto i 900 px il tasto fisso non c'è in tutte le pagine del modulo ricorrente, non solo in «Nuova ricorrente». Raccomando di tenerlo: è lo stesso modulo.
Ognuna si annulla con una modifica locale.

SEGNALAZIONI: nessuna

NOTE: nessuna aperta — note-markdown-la-riga-d-apertura-di-un-b-84f6ea3b (problema TH2) ritirata dopo la correzione

TH2 DOPO LA CHIUSURA (`b2dacba`):
- TH2 corretto: la riga d'apertura di un blocco di codice non può più mettere classi né altri attributi nella pagina (Services/MarkdownRenderer.cs +15/−4, Eton.Tests/MarkdownRendererTests.cs +30/−0). Il threat-hunter non ha trovato altre vie per classi, id o stili. Caselle e numerazione non cambiano.

    review: 13+14 — attributi dei blocchi di codice
      bug-hunter      RILIEVI: 0
      conformity      RILIEVI: 0
      threat-hunter   RILIEVI: 0
      backend-expert  non lanciato — 2 files changed, 45 insertions(+), 4 deletions(-)
                      · 0 create mode · 0 dichiarazioni/endpoint
      test rosso      La_riga_d_apertura_di_un_blocco_di_codice_non_mette_attributi: Assert.Contains() Failure: Sub-string not found (6 campioni su 6)
      checker         VERDETTI: fondati 0 · infondati 0 · fuori scope 0 · non verificabili 0
                      ROSSO: confermati 1 · non confermati 0 · non verificabili 0

- Test dopo la correzione: `test: 0 failed, 1133 passed, 0 skipped — 17.6s — root: G:/Sviluppo/Eton` (insieme al ritocco dei pannelli della 57).
- Limite voluto, segnalato dal threat-hunter fuori conteggio: una nota può contenere immagini da altri siti, e il browser di chi la legge le richiede a quel sito.
- Non provato nel browser.

COMMIT: b2dacba (TH2), de691615c0f3ceb1d67f9bf3fcfeb5db8d05d8cf (seconda parte), 1e4b6386a5ebdde4e9dfcbb02d3fe791aaad82aa (prima parte)

Il ritocco dei pannelli della 57, chiesto nello stesso giro, è in `d2bc1d5`: resoconto in `handoff/57-soldi-giusti/resoconto.md`.

COMPLETATO b2dacba d2bc1d5
