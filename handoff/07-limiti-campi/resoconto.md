UNITÀ: 07 — ESITO: FATTO
TOCCATI:
- supabase/migrations/20261207010000_limiti_campi.sql → +114/−0 (nuovo)
- docs/sql/2026-12-07_limiti-campi_in_produzione-supabase.sql → +155/−0 (nuovo)
- supabase/verifica-rls.sql → +85/−0 (sezione 20)
- Services/LimitiCampi.cs → +54/−0 (nuovo)
- Pages/CollectionEdit.razor → +11/−0
- Pages/ItemEdit.razor → +11/−0
- Pages/Spaces.razor → +6/−0
- Eton.Tests/LimitiCampiTests.cs → +68/−0 (nuovo)
- handoff/07-limiti-campi/brief-implementer-1.md → +161/−0, brief-implementer-2.md → +40/−0

REVIEW:
review: brief-implementer-1 — migrazione, script, verifica, traduzione dell'errore, test
  bug-hunter      RILIEVI: 0
  conformity      RILIEVI: 2
  threat-hunter   RILIEVI: 0
  backend-expert  RILIEVI: 3
  test rosso      LimitiCampiTests (tutti): Eton.Tests/LimitiCampiTests.cs:19:36  error CS0103: The name 'LimitiCampi' does not exist in the current context [Eton.Tests]
  checker         VERDETTI: fondati 1 · infondati 0 · fuori scope 1 · non verificabili 0
                  ROSSO: confermati 1 · non confermati 0 · non verificabili 0
  ui-critic       non lanciato — tabella §7 riga 1 — 8 files changed, 514 insertions(+) — AA: contrasto e nomi non misurati
review: brief-implementer-2 — correzione BE2 (controllo iniziale dello script scritto una volta sola)
  bug-hunter      RILIEVI: 0
  conformity      RILIEVI: 0
  threat-hunter   RILIEVI: 0
  backend-expert  non lanciato — 1 file changed, 18 insertions(+), 28 deletions(-)
                  · 0 create mode · 0 dichiarazioni/endpoint
  checker         VERDETTI: risolti 1 · non risolti 0 · non verificabili 0
  ui-critic       non lanciato — tabella §7 riga 1 — 1 file changed, 18 insertions(+), 28 deletions(-) — AA: contrasto e nomi non misurati

CONTRATTI:
- create_space, supabase/migrations/20261207010000_limiti_campi.sql:83-85:
      create or replace function public.create_space(p_name text)
      returns uuid language plpgsql security definer
      set search_path = public as $$
  firma e ritorno invariati; nuovo rifiuto a :95-97:
      if (select count(*) from spaces where owner_id = auth.uid() and not is_personal) >= 50 then
          raise exception 'Puoi avere al massimo 50 spazi tuoi: per crearne un altro eliminane uno che non usi più.';
  (P0001, letto dal client con AuthStateService.MessaggioRifiuto, Pages/Spaces.razor:135). Lock sulla riga del profilo a :94 per mettere in fila le chiamate parallele.
- Nomi dei vincoli nuovi (letti dal client, Services/LimitiCampi.cs): spaces_name_lunghezza, collections_name_lunghezza, collection_items_name_lunghezza, expenses_description_lunghezza, expenses_category_lunghezza, recurring_expenses_description_lunghezza, recurring_expenses_category_lunghezza, category_budgets_category_lunghezza, collection_items_data_dimensione, collections_campo_dimensione; funzione nuova public.campi_entro_dimensione(jsonb) (migrazione :69-74), eseguibile da tutti di proposito.

ADJUDICA:
- conformity C1: fondato → non corretto — la funzione locale `Testo` è copia di quella in AuthStateService; estrarla tocca un file di Services fuori perimetro: va all'utente insieme a BE1 — `static string? Testo(JsonElement oggetto, string nome)`
- conformity C2: fuori scope — sei voci di `Vincoli` non hanno una pagina che le traduca; il checker ha verificato che nessun campo di testo libero può farle scattare (maxlength uguali ai tetti, e la modifica in tabella taglia a 200 in Services/TabellaSpese.cs:272-276): restano come rete se un domani un campo perde il suo tetto — `["spaces_name_lunghezza"] = FraseTesto,`
- backend-expert BE1: fuori scope (TIPO: progetto) — terza copia del lettore del corpo d'errore PostgREST (AuthStateService.MessaggioRifiuto, CalcoliBudget.RifiutoPerSovrapposizione, LimitiCampi.Messaggio): estrarre un helper comune è una decisione dell'utente — `using var documento = JsonDocument.Parse(corpo);`
- backend-expert BE2: fondato → corretto — le dieci condizioni «fuori tetto» erano scritte due volte nello script di produzione — `if exists (select 1 from public.spaces where length(name) > 60) then v_fuori := v_fuori || ' spaces_name_lunghezza'; end if;`
  verificato: risolto — docs/sql/2026-12-07_limiti-campi_in_produzione-supabase.sql:33 `select string_agg(vincolo, ', ') into v_fuori from fuori_tetto where blocca and righe > 0;`
- backend-expert BE3: fuori scope (TIPO: progetto) — terza copia nei test della risalita fino a supabase/migrations; estrarla tocca due test esistenti fuori perimetro — `for (var dir = new DirectoryInfo(partenza); dir is not null && file is null; dir = dir.Parent)`
Campione sugli infondati: nessun infondato. Rilievi di sicurezza: zero in entrambi i giri; la migrazione l'ho riletta io per intero (supabase/migrations/20261207010000_limiti_campi.sql:1-115).

FUORI SCOPE:
- BE1 / C1: un lettore unico del corpo d'errore PostgREST per AuthStateService, CalcoliBudget e LimitiCampi (tocca due file di Services fuori perimetro).
- BE3: un helper comune nei test per trovare supabase/migrations (tocca PolicyScritturaTests e PrivilegiInsertTests).
- C2: se si vuole il messaggio dedicato anche su spese, ricorrenti, budget e rinomina dello spazio, basta lo stesso catch di ItemEdit in quelle pagine; oggi un tetto lì scatta solo aggirando l'interfaccia.
- Shared/Griglia.razor:386 (modifica in tabella) non ha maxlength: non è un buco (Services/TabellaSpese.cs taglia a 200 prima di salvare), ma chi incolla un testo lungo lo vede rifiutato solo al salvataggio. Aggiungerlo richiede una proprietà nuova in Services/ColonnaGriglia.cs, fuori perimetro.
- Fuori dal codice, segnalato da threat-hunter: i metadati dell'utente in auth.users (raw_user_meta_data) si scrivono dall'API di accesso di Supabase e non hanno un tetto nelle migrazioni; dipende dal limite delle richieste del gateway Supabase, non verificato.

GATE: mcp__synapse__build root=G:\Sviluppo\Eton\.unita\07-limiti-campi → build: succeeded — 0 errors, 0 warnings — 2.7s — root: G:/Sviluppo/Eton/.unita/07-limiti-campi
GATE: mcp__synapse__test root=G:\Sviluppo\Eton\.unita\07-limiti-campi → test: 0 failed, 508 passed, 0 skipped — 4.4s — root: G:/Sviluppo/Eton/.unita/07-limiti-campi

SCOSTAMENTI:
- Database NON toccato. La migrazione, lo script di produzione e la sezione 20 di supabase/verifica-rls.sql NON sono stati eseguiti: SQL controllato solo a lettura (bug-hunter, threat-hunter, checker). Li lancia l'utente: prima `supabase db reset` e la sezione 20 sul Supabase locale, poi lo script in DBeaver sulla connessione produzione-supabase.
- Il testo reale dell'errore di un CHECK via PostgREST (code "23514" e nome del vincolo fra virgolette nel message) NON è verificato: la doc PostgREST v12 non mostra il corpo (risposta del capo). Va confermato dall'utente sul Supabase locale; se fosse diverso, la pagina mostra il messaggio generico già esistente («Non è stato possibile salvare…»), mai l'errore grezzo.
- Domanda al capo (doc-checker senza rete) su due fatti: funzione utente immutable dentro un CHECK; forma del corpo 23514. Inviata 01:41:58 del 2026-12-07, risposta di ETON COORD 01 alle 01:43. Risposta: C1 non smentito (la doc vieta subquery e letture di altre righe; la funzione legge solo il suo argomento, dedotto), EXECUTE lasciato al default; C2 non trovato (23514 ricade in «altro → 400», dedotto). L'implementer è partito prima della risposta sull'ipotesi «sì a entrambi», che la risposta non ha smentito.
- LAVORO NUOVO parcheggiato, dalla risposta del capo (canale: messaggio fra sessioni da ETON COORD 01, 01:43), non eseguito:
  «Vincolo 1: la funzione legge solo il suo argomento e non si modifica mai più. Se un giorno cambia, nuova funzione con un nome nuovo e nuovo vincolo. Scrivilo in un commento SQL.»
  «Vincolo 2: il client riconosce il rifiuto dal nome del vincolo presente nel testo dell'errore (nomi univoci e riconoscibili, per esempio con un prefisso comune). Se non lo riconosce, mostra comunque un messaggio generico comprensibile («troppo lungo, accorcia il testo»), mai l'errore grezzo.»
  Di fatto: il riconoscimento è già per nome del vincolo (più il codice 23514 del database, non il codice HTTP); il caso non riconosciuto cade sul messaggio generico esistente; il commento sulla funzione dice di non revocare EXECUTE ma non dice «non modificarla mai».
- Il brief 1 diceva «nove vincoli» ma ne elencava dieci: la sezione 20 e Vincoli ne hanno dieci (deviazione corretta dell'implementer).
- Il tetto per persona conta gli spazi che possiede (non personali); chi eredita spazi da delete_my_account può superare 50, ma non crearne altri.
- §7 non eseguito qui: lo fa la sessione con l'utente (GATE del mandato). Il diff delle pagine tocca solo i blocchi @code (nessun markup), nessun metro: tabella §7 riga 1, ui-critic no. Per live-testing: provare un salvataggio rifiutato richiede il database locale con la migrazione; senza, resta da vedere solo che le tre pagine funzionano come prima.
- Il resoconto della domanda al capo è stato scritto prima con un `Write` sul resoconto (prima riga ASPETTA IL CAPO), poi riportato a «in corso».

DECISIONI DELL'UTENTE QUI: nessuna

DA RATIFICARE:
- Tetti scelti: 60/100/200 caratteri per nomi di spazio, collezione ed elemento; 200 per le descrizioni e 40 per le categorie (uguali ai check già presenti, ora sul testo intero); 200000 byte per i valori di un elemento; 16000 byte per ogni campo di una collezione; 50 spazi propri per persona. Raccomando di tenerli: stanno sopra ogni uso possibile dall'interfaccia. Si cambiano con una migrazione nuova che rifà drop/add del vincolo.
- Il tetto dei 50 spazi conta solo gli spazi creati e posseduti, non quelli in cui si è entrati. Raccomando di tenerlo: entrare non crea dati.
- Le sei frasi «Un testo è più lungo del consentito…» per tabelle dove nessuna pagina le mostra restano nel codice come rete. Raccomando di tenerle; si tolgono cancellando le voci da Services/LimitiCampi.cs.
- Nome della connessione DBeaver di produzione assunto `produzione-supabase`, come per lo script dell'unità 01.

SEGNALAZIONI: nessuna

COMMIT: 6c969e61e8793b900ae4429c73c86989d85d6d58
