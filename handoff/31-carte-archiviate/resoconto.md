UNITÀ: 31 — ESITO: FATTO

GATE: mcp__synapse__test root=G:\Sviluppo\Eton\.unita\31-carte-archiviate → test: 0 failed, 748 passed, 0 skipped — 14.8s — root: G:/Sviluppo/Eton/.unita/31-carte-archiviate   (solo C#: l'SQL non è mai stato eseguito, vedi SCOSTAMENTI)

TOCCATI:
- Eton.Tests/CalcoliCarteTests.cs → +140/−5
- Models/Card.cs → +4/−0
- Pages/Budget.razor → +16/−6
- Pages/Home.razor → +14/−23
- Pages/Spese.razor → +7/−9 (fuori perimetro)
- Services/CalcoliCarte.cs → +37/−11
- Services/CarteRepository.cs → +10/−1
- Shared/PannelloCarta.razor → +28/−2
- Shared/SchedaCarta.razor → +5/−1 (fuori perimetro)
- docs/sql/2026-12-21_elimina-carte_in_produzione-supabase.sql → +205/−0 (nuovo)
- supabase/migrations/20261221100000_elimina_carte.sql → +203/−0 (nuovo)
- handoff/31-carte-archiviate/verifica-elimina-carte.sql → +508/−0 (nuovo), più i sette brief

REVIEW:

    review: 1-4 — eliminazione, Home, archiviate in fondo (i brief 1 e 3 sono di soli test)
      bug-hunter      RILIEVI: 3
      conformity      RILIEVI: 3
                      NON VERIFICABILE — per live-testing/ui-critic: la resa del nuovo <div> che avvolge p.bf-vuoto e div.bf-azioni nella griglia-bf (Budget.razor:144-152) e della ConfermaAzione staccata dentro il pannello.
      threat-hunter   RILIEVI: 1
      backend-expert  RILIEVI: 5
      test rosso      GiorniDallUltimoAllineamento_non_conta_le_archiviate: Eton.Tests/CalcoliCarteTests.cs:711 … Assert.Equal() Failure: Values differ Expected: 40 Actual:   12
      test rosso      Le_archiviate_stanno_in_fondo_all_elenco_e_alle_sezioni: Eton.Tests/CalcoliCarteTests.cs:144 … Assert.Equal() Failure: Collections differ ↓ (pos 1) Expected: <generated> ["Zeta", "Beta", "Alfa"]
      test rosso      Una_carta_archiviata_senza_movimenti_si_cancella: CalcoliCarteTests.cs:774:22  error CS0103: The name 'EsitoEliminazione' does not exist in the current context [Eton.Tests]
      test rosso      Una_carta_archiviata_con_movimenti_si_nasconde: :784:22  error CS0103: The name 'EsitoEliminazione' does not exist in the current context [Eton.Tests]
      test rosso      Una_carta_attiva_o_gia_eliminata_non_si_elimina: :822:34  error CS0117: 'CalcoliCarte' does not contain a definition for 'Eliminazione' [Eton.Tests]
      test rosso      Una_carta_eliminata_sparisce_e_i_saldi_delle_altre_non_cambiano: :837:17  error CS1061: 'Card' does not contain a definition for 'EliminataIl' …
      test rosso      Il_fondo_di_una_carta_archiviata_non_e_in_vista: :854:35  error CS0117: 'CalcoliCarte' does not contain a definition for 'FondoInVista' [Eton.Tests]
      checker         VERDETTI: fondati 5 · infondati 1 · fuori scope 0 · non verificabili 0
                      ROSSO: confermati 7 · non confermati 0 · non verificabili 0

    review: 5-6 — correzioni dalla review (il brief 5 è di soli test)
      bug-hunter      RILIEVI: 0
      conformity      RILIEVI: 0
      threat-hunter   RILIEVI: 0
      backend-expert  RILIEVI: 1
      test rosso      Una_carta_con_una_sezione_eliminata_non_diventa_sezione: Eton.Tests/CalcoliCarteTests.cs:348 Assert.False() Failure Expected: False Actual:   True
      test rosso      Una_sezione_eliminata_senza_movimenti_non_impedisce_la_cancellazione: Eton.Tests/CalcoliCarteTests.cs:828 Assert.Equal() Failure: Values differ Expected: Cancellata Actual:   Nascosta
      checker         VERDETTI: risolti 9 · non risolti 0 · non verificabili 0
                      ROSSO: confermati 2 · non confermati 0 · non verificabili 0

    review: 7 — una variabile di troppo in Eliminazione
      bug-hunter      RILIEVI: 0
      threat-hunter   RILIEVI: 0
      conformity      non lanciato — 1 file changed, 5 insertions(+), 6 deletions(-)
      backend-expert  non lanciato — 1 file changed, 5 insertions(+), 6 deletions(-)
                      · 0 create mode · 0 dichiarazioni/endpoint
      checker         VERDETTI: risolti 1 · non risolti 0 · non verificabili 0

CONTRATTI:
- `create or replace function public.delete_card(p_card uuid) returns text` — supabase/migrations/20261221100000_elimina_carte.sql:75 — ritorna 'cancellata' o 'nascosta', rifiuta con 23503.
- `cards.deleted_at timestamptz null`, vincolo `check (deleted_at is null or archived)` — stessa migration.
- `public static EsitoEliminazione? Eliminazione(Guid cartaId, DatiCarte dati)` — Services/CalcoliCarte.cs:103
- `public static bool FondoInVista(Guid fondoId, IEnumerable<Card> carte)` — Services/CalcoliCarte.cs
- `public static bool PuoDiventareSezione(Card carta, DatiCarte dati)` — Services/CalcoliCarte.cs:281 (firma cambiata: prima `elenco, spese`)
- `public async Task EliminaAsync(Guid cartaId)` — Services/CarteRepository.cs
- `CarteRepository.ElencaAsync` ritorna anche le carte eliminate: chi mostra un elenco passa da `CalcoliCarte.Elenco`, che le toglie.

ADJUDICA:
- bug-hunter BH1: fondato → corretto — il testo della conferma poteva dire «si cancella» dove il database nasconde — `var conMovimenti = dati.Spese.Any(` — verificato: risolto — Services/CalcoliCarte.cs:103 · Services/CarteRepository.cs:250-258
- bug-hunter BH2: infondato (contro il «fondato» del checker, che rimetteva la scelta alla sessione) — voluto: la carta di quella spesa resta fra le opzioni solo di quella spesa, o il campo mostrerebbe un valore falso — `if (cartaAttuale is not null && voci.All(` Pages/SpesaEdit.razor:274; vedi DA RATIFICARE
- bug-hunter BH3: fondato → corretto — l'intestazione dice cosa vede un'app vecchia ancora aperta — verificato: risolto — supabase/migrations/20261221100000_elimina_carte.sql:20-23
- conformity CC1: fondato → corretto — la regola sta tutta in CalcoliCarte — verificato: risolto — Services/CalcoliCarte.cs:281 · Pages/Budget.razor:359
- conformity CC2: fondato → corretto — il filtro dei passaggi sta nella scheda — verificato: risolto — Shared/SchedaCarta.razor:152-155
- conformity CC3: infondato — riverificato aprendo il file: la prova 13 gira senza identità, «01-12» è giusto — `-- Le prove 01-12 chiamano delete_card col ruolo authenticated`
- threat-hunter TH1: fondato → corretto — un membro poteva spegnere il fondo di un altro passando da delete_card — `and not is_space_owner(v_spazio) then` — verificato: risolto — supabase/migrations/20261221100000_elimina_carte.sql:105-114 · Shared/PannelloCarta.razor:318,424 (riletto anche dalla sessione). Lo stacco di `card_id` da ricorrenti altrui resta: è già l'effetto della FK.
- backend-expert BE1: fondato → corretto — un solo campo di carte — verificato: risolto — Pages/Spese.razor:300
- backend-expert BE2: fondato → corretto — via la pulizia dei riferimenti — verificato: risolto — Pages/Budget.razor:400
- backend-expert BE3: fondato → corretto — stesso punto di CC1 — verificato: risolto — Services/CalcoliCarte.cs:281 · Pages/Budget.razor:359
- backend-expert BE4: fondato → corretto — la Home legge le carte una volta — verificato: risolto — Pages/Home.razor:546-565
- backend-expert BE5: fondato → corretto — una sola lista `visibili` — verificato: risolto — Services/CalcoliCarte.cs:70-88
- backend-expert BE1-2: fondato → corretto — un solo insieme di id — verificato: risolto — Services/CalcoliCarte.cs:107

FUORI SCOPE: nessun rilievo fondato lasciato aperto.

SCOSTAMENTI:
- Prove SQL locali non fatte: Docker spento (`docker exec supabase_db_Eton` → «error during connect»). Migration e script di verifica sono stati solo letti. Il capo le rigioca prima di consegnare lo script: i due comandi sono in testa a `verifica-elimina-carte.sql`, e ogni riga deve dire `ok`.
- §7 NON VERIFICABILE qui: tocca alla sessione con l'utente, dopo la migration sul database di prova. Da guardare:
  1. Home: nessun fondo di carte archiviate (Satispay e Hype) e promemoria dell'allineamento che non le conta.
  2. «Carte e budget»: archiviate in fondo, dopo le attive.
  3. Gestisci → «Elimina la carta» su un'archiviata: conferma e testo nei due casi (senza e con movimenti); su una carta attiva il pulsante non c'è.
  4. Dopo l'eliminazione: saldi delle altre carte invariati, nome della carta ancora presente nelle spese passate.
  5. Carta-fondo archiviata senza stato: ha «Gestisci», e la griglia regge (dubbio di conformity).
  6. Resa della zona «Elimina» nel pannello e giro di Tab.
- File fuori dal PERIMETRO: `Pages/Spese.razor` (le spese passate avrebbero perso il nome della carta eliminata) e `Shared/SchedaCarta.razor` (non deve nominare una carta eliminata nei passaggi automatici).
- `Pages/Budget.razor` è toccato anche oltre l'elenco delle archiviate: «Gestisci» sul fondo senza stato, senza cui quella carta non si potrebbe eliminare, e la regola di `PuoDiventareSezione`.
- Causa trovata: in Home non comparivano le carte archiviate ma i loro fondi; il promemoria contava anche gli allineamenti delle archiviate.
- Ordine di rilascio: script prima, app dopo. Con l'app vecchia ancora aperta una carta nascosta sembra una normale archiviata, e «Riattiva» viene rifiutato: basta ricaricare.
- `mcp__synapse__diagnostics` non funziona nel worktree: vale il giro di test, che compila tutto.
- Nessuna domanda al capo, nessun lavoro nuovo arrivato.

DECISIONI DELL'UTENTE QUI: nessuna

DA RATIFICARE:
- Eliminare una carta archiviata la cancella davvero solo se né lei né le sue sezioni hanno spese, trasferimenti o passaggi automatici; altrimenti sparisce da ogni elenco per sempre ma i movimenti restano, così i saldi delle altre carte non cambiano. Raccomandazione: tenerla.
- Eliminando la carta, la spesa ricorrente collegata smette di essere un fondo e le ricorrenti pagate con quella carta restano senza carta. Raccomandazione: tenerla, altrimenti il fondo ricomparirebbe da solo in Home.
- Se il fondo collegato lo paga un'altra persona, la carta la elimina solo quella persona o il proprietario dello spazio. Raccomandazione: tenerla, è la regola che vale già per le ricorrenti.
- Il promemoria «Allinea tutto» ignora le carte archiviate. Raccomandazione: tenerla.
- Modificando una vecchia spesa pagata con una carta eliminata, quella carta si vede ancora in «Pagata con», solo lì, con la dicitura «(archiviata)». Raccomandazione: tenerla.
- In «Segna una spesa» i fondi con carta archiviata si possono ancora scegliere finché la carta non viene eliminata (era già così). Raccomandazione: lasciare com'è, spariscono eliminando la carta.
- Eliminate le vecchie carte-fondo, lo script `conversione-indietro` non è più usabile. Raccomandazione: eliminarle solo quando si è sicuri di non voler tornare indietro.

SEGNALAZIONI: nessuna

NOTE: elencaasync-include-le-carte-eliminate-f-8be19748   (solo su questo PC, non è nel commit)

COMMIT: e7d74be
