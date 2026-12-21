UNITÀ: 36 — ESITO: FATTO

TOCCATI:
- Shared/SezioneAgenti.razor → +128/−0 (nuovo)
- Shared/SezioneAgenti.razor.css → +40/−0 (nuovo)
- Shared/NuovaChiaveAgente.razor → +217/−0 (nuovo)
- Shared/NuovaChiaveAgente.razor.css → +29/−0 (nuovo)
- Services/ChiaviAgenteRepository.cs → +66/−0 (nuovo)
- Services/IstruzioniAgente.cs → +29/−0 (nuovo)
- Models/ChiaveAgente.cs → +45/−0 (nuovo)
- wwwroot/agente/istruzioni.md → +120/−0 (nuovo)
- Pages/Profile.razor → +2/−0
- Program.cs → +1/−0
- Eton.Tests/IstruzioniAgenteTests.cs → +131/−0 (nuovo)
- Eton.Tests/ChiaveAgenteTests.cs → +98/−0 (nuovo)
- handoff/36-schermo-agenti/brief-implementer-1.md, -2.md, -3.md → +66, +230, +93

REVIEW:
review: 1 e 2 — test, poi servizio, modello, componenti e istruzioni
  bug-hunter      RILIEVI: 2
  conformity      RILIEVI: 1
  threat-hunter   RILIEVI: 0
  backend-expert  RILIEVI: 4
  test rosso      Una_chiave_si_legge_dalla_risposta_del_database: Eton.Tests/ChiaveAgenteTests.cs:34:57 error CS0246: The type or namespace name 'ChiaveAgente' could not be found
  test rosso      La_chiave_creata_si_legge_dalla_risposta: Eton.Tests/ChiaveAgenteTests.cs:54:52 error CS0246: The type or namespace name 'ChiaveCreata' could not be found
  test rosso      Attiva_solo_se_non_revocata_e_non_scaduta: Eton.Tests/ChiaveAgenteTests.cs:64:9 error CS0246: The type or namespace name 'ChiaveAgente' could not be found
  test rosso      I_permessi_sono_quelli_della_migration: Eton.Tests/ChiaveAgenteTests.cs:83:30 error CS0103: The name 'PermessoAgente' does not exist in the current context
  test rosso      Una_funzione_che_manca_si_riconosce_dal_codice: Eton.Tests/ChiaveAgenteTests.cs:96:30 error CS0103: The name 'ChiaviAgenteRepository' does not exist in the current context
  test rosso      Il_modello_pubblico_ha_i_quattro_segnaposto_una_volta: Eton.Tests/IstruzioniAgenteTests.cs:101:21 error CS0103: The name 'IstruzioniAgente' does not exist in the current context
  test rosso      Componi_mette_i_valori_e_non_lascia_segnaposto: Eton.Tests/IstruzioniAgenteTests.cs:109:21 error CS0103: The name 'IstruzioniAgente' does not exist in the current context
  test rosso      Un_modello_senza_un_segnaposto_non_e_completo: Eton.Tests/IstruzioniAgenteTests.cs:129:22 error CS0103: The name 'IstruzioniAgente' does not exist in the current context
  checker         VERDETTI: fondati 3 · infondati 0 · fuori scope 0 · non verificabili 0
                  ROSSO: confermati 8 · non confermati 0 · non verificabili 0
review: 3 — correzioni dopo la revisione
  bug-hunter      RILIEVI: 0
  conformity      RILIEVI: 0
  threat-hunter   RILIEVI: 0
  backend-expert  RILIEVI: 0
  checker         VERDETTI: risolti 7 · non risolti 0 · non verificabili 0

CONTRATTI:
- Services/ChiaviAgenteRepository.cs:16 `public async Task<IReadOnlyList<ChiaveAgente>?> ElencaAsync()` — null se il database non ha ancora le funzioni
- Services/ChiaviAgenteRepository.cs:31 `public async Task<ChiaveCreata> CreaAsync(string nome, IEnumerable<string> permessi)`
- Services/ChiaviAgenteRepository.cs:42 `public async Task<bool> RevocaAsync(Guid id)`
- Services/IstruzioniAgente.cs:23 `public static string Componi(string modello, string urlSupabase, string chiavePubblica, string chiavePersonale, IEnumerable<string> permessi)`
- Models/ChiaveAgente.cs:34 `public sealed record PermessoAgente(string Codice, string Nome, string Spiegazione)`
- Le firme `agent_*` dell'unità 35 sono usate come sono, nessuna cambiata.

ADJUDICA:
- bug-hunter BH1: fondato → corretto — le istruzioni non dicevano da dove prendere indirizzo e chiave pubblica — «`INDIRIZZO`, `CHIAVE_PUBBLICA` e `CHIAVE_PERSONALE` stanno per i valori scritti in «Dati per collegarti»». verificato: risolto — wwwroot/agente/istruzioni.md:35
- bug-hunter BH2: fondato → corretto — dopo una revoca con la risposta persa la pagina diceva «La chiave è ancora attiva», forse falso; ora lo dice come dubbio e rilegge l'elenco. verificato: risolto — Shared/SezioneAgenti.razor:122-126
- conformity CO1: fondato → corretto — la regola `fieldset` ripeteva la classe `.scelta-forma`. verificato: risolto — Shared/NuovaChiaveAgente.razor:37
- backend-expert BE1: fuori scope — quinta copia della lettura di `code` dal JSON d'errore (TIPO: progetto) — Services/ChiaviAgenteRepository.cs:49
- backend-expert BE2: fondato → corretto — `Invia` aveva try annidati. verificato: risolto — Shared/NuovaChiaveAgente.razor:169-199
- backend-expert BE3: fondato → corretto — `revocando` da `Guid?` a `bool`, azzerato nel `finally`. verificato: risolto — Shared/SezioneAgenti.razor:83
- backend-expert BE4: fondato → corretto — uso più corto di `MessaggioRifiuto`. verificato: risolto — Shared/SezioneAgenti.razor:122
Il settimo «risolto» è un difetto visto dalla sessione: aprendo «Nuova chiave» il fuoco si perdeva, ora va sul nome (Shared/NuovaChiaveAgente.razor:123-139).
Il percorso del segreto l'ha riletto la sessione. Nessun rilievo infondato da ricontrollare.

FUORI SCOPE:
- BE1: un solo aiutante per leggere il codice d'errore del database, al posto di cinque copie (AuthStateService.cs:108, LimitiCampi.cs:37, CalcoliBudget.cs:88, CalcoliCarte.cs:356, ChiaviAgenteRepository.cs:49). Decisione dell'utente.
- Dopo una creazione fallita il fuoco non torna su un campo del modulo; l'errore viene comunque annunciato (`role="alert"`). Riferito dal bug-hunter, gravità bassa, non corretto.
- L'informativa (`Pages/Privacy.razor`, da non toccare) non parla degli agenti IA: da valutare prima di aprire la funzione ad altri.

GATE: mcp__synapse__test root=G:\Sviluppo\Eton\.unita\36-schermo-agenti → test: 0 failed, 806 passed, 0 skipped (785 di prima più 21 nuovi)

SCOSTAMENTI:
- NON VERIFICABILE qui, §7 alla sessione con l'utente; `live-testing` e `ui-critic` non lanciati, contrasto e resa non misurati. Da provare:
  1. senza lo script di produzione la sezione non compare e il Profilo è come oggi;
  2. creazione: errori sotto nome, permessi e conferma; poi il riquadro con le istruzioni;
  3. «Copia le istruzioni», e la selezione a mano se la copia non è permessa;
  4. «Ho finito» e uscita dalla pagina: la chiave non si rivede;
  5. revoca con la conferma, e la chiave che passa in «Non più attive»;
  6. sesta chiave attiva: compare la frase del database;
  7. giro con Tab e Maiusc+Tab, e fuoco dopo apertura, creazione e chiusura;
  8. larghezza 360 px e tema della guida;
  9. una chiamata HTTP vera dell'agente col testo copiato.
- Le prove dal 2 al 9 chiedono un database con lo script `docs/sql/2026-12-21_api-agente_in_produzione-supabase.sql`, o il Supabase locale.
- Domanda al capo, 2026-12-21 23:18 (`doc-checker` senza rete): come risponde PostgREST se la funzione manca, a un errore 28000, a un P0001 e con un jsonb. Risposta del capo, 23:20: 404 `PGRST202`; 403; 400; il jsonb esce nudo. Avvertenza: `PGRST202` esce anche se non combaciano i nomi dei parametri; `agent_list_keys` non ne ha. Fonti: https://docs.postgrest.org/en/v14/references/errors.html e https://docs.postgrest.org/en/v14/references/api/functions.html . Non provato con una chiamata vera.
- Il giro rosso l'ha lanciato la sessione e non l'implementer, perché il mandato gli vieta la build.
- `frontend-design` non invocata: la guida approvata copre i componenti usati.
- `mcp__synapse__diagnostics` non carica il progetto per la vulnerabilità nota di Microsoft.Extensions.Validation 10.0.10, preesistente; build e test funzionano.
- Ramo non pushato: il piano dice «nessun push».

DECISIONI DELL'UTENTE QUI: nessuna

DA RATIFICARE:
- Permessi all'inizio: «Vedere i nomi» e «Registrare movimenti» accesi, «Preparare Eton» spento. Raccomandazione: tenere, chi vuole far creare carte e budget lo accende.
- I nomi e le spiegazioni dei tre permessi (Models/ChiaveAgente.cs:38-43). Raccomandazione: tenere.
- La conferma «Ne rispondo io» è obbligatoria ma non viene registrata nel database. Raccomandazione: tenere finché l'app è tra conoscenti; per registrarla serve una migration.
- La sezione sta fra i collegamenti del Profilo ed «Elimina l'account». Raccomandazione: tenere.
- Le chiavi revocate e scadute restano visibili in un blocco chiuso, «Non più attive». Raccomandazione: tenere, si vede quando sono state usate.
- Le voci create oggi si vedono solo se ce n'è almeno una. Raccomandazione: tenere.
- Le regole date all'agente (wwwroot/agente/istruzioni.md:16-23): fra le altre, chiede il sì prima di creare carte, categorie, budget o ricorrenti, e non inventa importi. Raccomandazione: tenere.
- Il file delle istruzioni è pubblico, senza chiavi; il testo da copiare è lo stesso file coi dati riempiti. Raccomandazione: tenere, così non possono divergere.

SEGNALAZIONI: nessuna

NOTE: nessuna — i fatti candidati sono già commenti nel codice o descritti dal diff e dai test
COMMIT: 9241436
