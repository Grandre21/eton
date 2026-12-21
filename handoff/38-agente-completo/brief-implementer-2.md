# Brief 2 — la migration, lo script di produzione, le istruzioni e i permessi

Radice: `G:\Sviluppo\Eton\.unita\38-agente-completo`. Leggi per intero `handoff/38-agente-completo/contratto.md` (firme e regole, vincolanti) e la
migration. I test e le prove SQL sono già scritti e rossi: non toccarli.
PROGETTO: nessuno (convenzioni: quelle dei file stessi).

## Parte A — SQL
File: `supabase/migrations/20261221900000_api_agente.sql` (si modifica sul posto) e `docs/sql/2026-12-21_api-agente_in_produzione-supabase.sql`, che
è la migration con due righe di testa: finita la migration, si rifà copiandola con un comando di shell sotto le sue due righe attuali, non
riscrivendola. Nessun'altra migration si tocca.

Pattern da rispecchiare (righe della migration di oggi): forma di ogni `agent_create_*` = `agent_create_card` :698-778 (chiave → blocco con
exception → permesso → `perform … for no key update` sullo spazio → controlli → già presente → tetto → insert → `agent_reply`), revoche e grant
compresi; commento di testa prima di ogni funzione, breve, sul perché.

1. `agent_movement_card(p_expense uuid) returns jsonb`: d'appoggio, `language sql stable`, `search_path` come le altre, dopo `agent_card_fund`. Una query:
   dalla spesa alla carta con `c.id = e.card_id or c.fund_id = e.fund_id` (stesso spazio); `cards_fondo_uq` garantisce una carta sola per fondo.
   Null se non trova nulla. Revoca come le altre.
2. `agent_add_movement` (:518): `p_no_card boolean default false` in coda. Scelta della carta dopo il controllo di `v_data` (:591), nel blocco. Le due ricerche
   (budget, poi principale) scritte in linea, in `v_carta`; niente funzione a parte. Il ramo `p_card_id` di oggi resta com'è. Le due risposte `creata` e
   `gia_registrata` diventano `agent_reply(…) || jsonb_build_object('carta', agent_movement_card(…))`. Il confronto col nome della categoria usa `v_cat`,
   uguaglianza esatta come nell'app (`CalcoliBudget.CartaDelBudget`). Il commento di testa dice la precedenza e che è la stessa del pannello
   «Segna» (`PagataCon.Corrente`).
3. `agent_create_recurring` (:868): i due parametri in coda. La cadenza si controlla con `not in (1, 2, 3, 6, 12)` scritto proprio così (un test lo legge). Aggiorna
   il commento di testa: per una cadenza sopra il mese conta il mese di `starts_on`.
4. `agent_create_savings`: subito dopo `agent_create_card`. Madre con `agent_card_fund`: se torna non null, rifiuto «questa carta è alimentata da un fondo: un
   salvadanaio sta in una carta senza fondo».
5. `agent_create_transfer_rule`: dopo `agent_create_recurring`. Carte lette con due `select … into` su `public.cards` (le sezioni sono ammesse, quindi non
   `agent_card_fund`). Il trigger `check_card_transfer_rule` (20261219100000) resta l'ultima parola: i controlli servono a dare un messaggio utile.
   Colonne `day_of_month`, `weekday`, `interval_weeks` sono smallint: attenzione ai cast nell'insert. Confronto dei campi nulli del già presente con
   `is not distinct from`.
6. `agent_context` (:434): `carta_madre_id` in ogni carta, `v_passaggi` come gli altri array, campo `passaggi` dopo `ricorrenti`. Aggiorna i commenti.
7. Guardia finale (:976): firme nuove, otto funzioni in `v_agente`, sei in `v_appoggio`. Aggiorna ogni conteggio e ogni elenco nei commenti («sei funzioni»,
   «cinque di scrittura», «cinque d'appoggio», «le quattro tabelle», l'intestazione, «sezioni e fondi si creano dall'app» in `agent_create_card`) e le
   dipendenze in testa (20261219100000 e 20261219400000). Nessun prerequisito nuovo nel blocco `do`: lo script dell'eliminazione delle carte, già richiesto, a
   sua volta richiede quelli dei passaggi; dillo in una riga di commento.
Budget: nessun'altra funzione, nessuna tabella, nessuna colonna. Le stesse frasi d'errore dove la regola è la stessa.

## Parte B — testi
1. `Models/ChiaveAgente.cs`, solo le tre spiegazioni di `PermessoAgente.Tutti`:
   - lettura: «Legge nomi e descrizioni di carte, salvadanai, categorie, budget e ricorrenti, e quali passaggi automatici ci sono, per sapere dove scrivere. Non legge importi: né saldi, né stipendi, né le tue spese.»
   - movimenti: «Aggiunge spese ed entrate, fino a 30 al giorno e 500 € l'una, e per ogni spesa sa il nome della carta usata. Non può modificare né cancellare niente.»
   - configurazione: «Crea categorie, carte, salvadanai, budget, ricorrenti e passaggi automatici, fino a 40 al giorno. Comodo all'inizio, poi puoi farne a meno.»
2. `wwwroot/agente/istruzioni.md`. Stesso tono di oggi: in prima persona, la persona parla al suo agente; frasi brevi, parole normali, mai consigli
   finanziari. I quattro segnaposto restano una volta sola. Ogni nome che comincia per `agent_` deve essere una delle otto funzioni; un blocco ```json per
   funzione, con tutti i parametri nell'ordine della firma. Cambia così:
   - Regola 3 e 5: aggiungi salvadanai e passaggi automatici. Regola 6: resta, più il rimando alla sezione «Cosa non puoi fare».
   - Sezione nuova «Prima configurazione», dopo «Come leggere la risposta». «Se ti chiedo di preparare tutto, fai così:» 1. leggi il contesto e dimmi che cosa c'è già;
     2. fammi queste domande, poche per volta, in quest'ordine: con quali carte o conti pago, qual è quella che uso di più e quanto c'è oggi su
     ciascuna; quali salvadanai ho, dentro quale carta e quanto c'è già dentro; quali categorie di spesa mi servono oltre a quelle che ci sono; quali
     entrate e quali spese si ripetono (importo, ogni quanto, il giorno, la prossima volta, con quale carta); quanto voglio spendere al mese per categoria e con
     quale carta la pago di solito; quali soldi sposto sempre fra carte e salvadanai (quanto, ogni quanto, che giorno); 3. se non so rispondere a una domanda, salta quella voce:
     non inventarla; 4. mostrami il riepilogo completo, una riga per voce con nome, importo, giorno e carta, e aspetta il mio sì; 5. crea in quest'ordine, perché
     ogni passo usa gli id di quello prima: carte (per prima la più usata: diventa la principale), salvadanai, categorie, ricorrenti, budget, passaggi; 6. rileggi il
     contesto e dimmi che cosa hai creato, che cosa c'era già e che cosa è stato rifiutato. Il saldo di una carta non comprende i suoi salvadanai: se i soldi sono sullo
     stesso conto, chiedimi quanto è messo da parte e togli quella parte dal saldo della carta. Lo stipendio è un'entrata che si ripete, non un movimento.
   - Sezione nuova «Cosa non puoi fare», subito dopo: investimenti, spiccioli (gli arrotondamenti messi da parte), un trasferimento singolo fra carte, modificare,
     cancellare, archiviare. «Se te lo chiedo, dimmi di farlo in Eton»; un passaggio automatico non sostituisce un trasferimento singolo.
   - `agent_context`: legge anche salvadanai e passaggi. Un salvadanaio è una voce di `carte` con `tipo` uguale a `risparmio`; `carta_madre_id` dice in quale carta sta.
   - `agent_add_movement`: `p_card_id` null vuol dire «decide Eton»: la carta del budget di quella categoria, poi la principale, poi nessuna; `p_no_card` vero se ho pagato in
     contanti o in altro modo. La risposta ha `carta` con la carta usata, `null` se nessuna: dimmela sempre. Un'entrata non si collega a una carta.
   - `agent_create_recurring`: «si ripete», non più «ogni mese da oggi». `p_every_months` 1, 2, 3, 6 o 12. `p_starts_on`: il giorno della prossima volta, da oggi a un anno; senza,
     oggi; per una cadenza sopra il mese indicalo sempre, perché decide i mesi (un'assicurazione annuale di marzo parte da marzo). `p_card_id`: senza, nessuna carta.
   - `agent_create_savings` e `agent_create_transfer_rule`: sezioni nuove, permesso `configurazione`, con le regole del contratto dette in parole semplici. Per il passaggio spiega
     `fisso` e `rabbocco` (passa solo quanto manca per arrivare a quella cifra), i giorni (1 = lunedì … 7 = domenica), `p_interval_weeks` 1 o 2, e che da un
     salvadanaio si torna solo alla sua carta. L'esempio è mensile, quindi `p_weekday` è null.
   - Ultima riga: 40 al giorno in tutto fra categorie, carte, salvadanai, budget, ricorrenti e passaggi; 200 chiamate.
   Ordine delle sezioni delle funzioni: context, movement, category, card, savings, budget, recurring, transfer_rule.
`Services/IstruzioniAgente.cs` non cambia.

UTF-8 senza BOM, fine riga come nei file di oggi. Non compilare: build e test li lancia la sessione.
verifica: `mcp__synapse__diagnostics` sui `.cs` toccati (`root=G:\Sviluppo\Eton\.unita\38-agente-completo`), rilettura della migration; `mcp__synapse__build`/`test` li lancia la
sessione; `dotnet build|test` in shell lo nega `hooks/build-via-synapse.ps1`.

Consegna: `FATTO / DEVIAZIONI / VERIFICA / NOTE`.
