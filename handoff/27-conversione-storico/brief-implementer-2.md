BRIEF A — migration della cadenza e script SQL della conversione (Satispay e Hype da fondi a carte vere)

PROGETTO: nessun CLAUDE.md di progetto; convenzioni SQL: quelle delle migration esistenti in supabase/migrations/ (intestazione di commento, idempotenza con drop/add dei vincoli, blocco di verifica finale dei privilegi). Commenti in italiano. Repository G:\Sviluppo\Eton, **pubblico**.

REGOLE FERME
- Database: solo quello locale, contenitore Docker `supabase_db_Eton` (porta 54321). Comando: `docker exec -i supabase_db_Eton psql -U postgres -d postgres -v ON_ERROR_STOP=1 -f - < <file>` (path assoluti, forma G:/Sviluppo/Eton/...). Docker è acceso: **mai** avviarlo, fermarlo o riavviarlo; se non risponde, BLOCKED. Mai la produzione.
- Il repository è pubblico: negli script di docs/sql/ e di handoff/27-conversione-storico/ niente descrizioni, importi o date di spese personali. Le righe si trovano dalla struttura (fondo, ricorrente-fondo, carta). Ammessi in chiaro: i nomi delle carte «Mediolanum», «Satispay», «Hype», «Salvadanaio», «Investimenti», gli importi e i giorni dei passaggi elencati sotto (punto 5), e la data 2026-12-05 che fissa il ritmo di Hype. I dati finti per le prove locali sono inventati.
- Lo script personale delle azioni sta in handoff/analisi-2026-12-18/ (esclusa da git con .git/info/exclude): lì sì i dati veri.
- Non toccare: Models/, Services/, Shared/, Pages/, Eton.Tests/ (li scrive un altro brief in parallelo), le migration esistenti, handoff/PIANO.md, handoff/CODA.md, docs/sql/2026-12-14_chiave-assistente…. Non compilare la soluzione.

CONTRATTO CON L'ALTRO BRIEF: colonna card_transfer_rules.interval_weeks smallint not null default 1, valori 1 o 2; con cadence = 'mensile' vale 1. Per la cadenza settimanale il ritmo lo fissa starts_on (prima occorrenza = primo giorno >= starts_on con quel weekday, poi ogni 7×N giorni). L'app scrive e legge la colonna `interval_weeks`.

FILE

1. supabase/migrations/20261219400000_passaggi_ogni_due_settimane.sql (nuovo). Modello: supabase/migrations/20261219100000_passaggi_ricorrenti.sql (righe 56-71 per i vincoli drop/add, 237-248 per i grant, 254-286 per la verifica) e il blocco prerequisiti di 20261219200000_carta_ricorrenti.sql (righe 23-43). Contenuto:
   - prerequisito: deve esistere il vincolo card_transfers_almeno_una_carta (script 2026-12-19_allinea-saldo), altrimenti raise exception 'Manca lo script … (2026-12-19_allinea-saldo): lancialo prima di questo.'
   - alter table card_transfer_rules add column if not exists interval_weeks smallint not null default 1;
   - vincoli (drop if exists + add): card_transfer_rules_intervallo_valori check (interval_weeks in (1, 2)); card_transfer_rules_intervallo_solo_settimanale check (cadence = 'settimanale' or interval_weeks = 1);
   - grant insert (interval_weeks), grant update (interval_weeks) on card_transfer_rules to authenticated;
   - verifica finale come quella della 24 (funzioni di public eseguibili da anon, anon senza privilegi sulla tabella).
   - Idempotente: due lanci di fila devono passare.
2. docs/sql/2026-12-19_passaggi-due-settimane_in_produzione-supabase.sql (nuovo): copia identica della migration con due righe in testa, come docs/sql/2026-12-19_allinea-saldo_in_produzione-supabase.sql righe 1-2:
   `-- database: produzione (Supabase), da incollare nel SQL Editor di Supabase; da lanciare dopo 2026-12-19_allinea-saldo`
   `-- copia di supabase/migrations/20261219400000_passaggi_ogni_due_settimane.sql del 2026-12-19`

3. handoff/analisi-2026-12-18/2026-12-19_azioni_in_produzione-supabase.sql (nuovo, personale, non in git). Prima riga: `-- database: produzione (Supabase), da incollare nel SQL Editor di Supabase; da lanciare dopo 2026-12-19_passaggi-due-settimane e prima della prova della conversione`. Crea public.conversione_d1_azioni (descrizione text not null primary key), `alter table … enable row level security` senza policy, `revoke all … from anon, authenticated`, e inserisce (on conflict do nothing) le due descrizioni delle spese che erano acquisti di azioni, come sono scritte in Eton (le trovi in handoff/analisi-2026-12-18/confronto-satispay.md, riga delle «ricariche fuori schema»; qui non si ripetono perché questo brief va nel repository pubblico). Il confronto con expenses.description si fa su lower(btrim(…)), quindi maiuscole e spazi non contano. Rieseguibile.
4. handoff/27-conversione-storico/azioni-finte.sql (nuovo): lo stesso, per il database locale, con le due descrizioni inventate dello stato finto.

5. LA CONVERSIONE — tre script in docs/sql/:
   a. docs/sql/2026-12-19_conversione-prova_in_produzione-supabase.sql
   b. docs/sql/2026-12-19_conversione_in_produzione-supabase.sql
   c. docs/sql/2026-12-19_conversione-indietro_in_produzione-supabase.sql
   Prima riga di ciascuno: database di produzione, SQL Editor di Supabase, e dopo quale script va:
   a: `-- database: produzione (Supabase), da incollare nel SQL Editor di Supabase; da lanciare dopo lo script personale delle azioni (handoff/analisi-2026-12-18/2026-12-19_azioni…); è una PROVA: alla fine annulla tutto`
   b: `-- … da lanciare dopo la prova della conversione, quando il suo esito è stato letto`
   c: `-- … solo per disfare la conversione: da lanciare dopo 2026-12-19_conversione, e prima che l'app abbia scritto altro sulle carte nuove`
   **a e b hanno lo stesso corpo, identico carattere per carattere** (dalla riga `begin;` fino al marcatore `-- ===== fine del corpo comune =====`); differiscono solo nella testa di commento e nella coda (vedi «Le due code»). Lo verifico con diff.

   Il corpo, in una transazione (`begin;` … ), fa nell'ordine:
   (0) Prerequisiti, in un blocco do con messaggi chiari ('Manca lo script … : lancialo prima di questo.'): colonna cards.kind (sezioni-carte), tabella card_transfer_rules (passaggi-ricorrenti), colonna recurring_expenses.card_id (carta-ricorrenti), vincolo card_transfers_almeno_una_carta (allinea-saldo), colonna card_transfer_rules.interval_weeks (passaggi-due-settimane), tabella public.conversione_d1_azioni (script personale delle azioni).
   (1) Già lanciata? Se esiste public.conversione_d1_riserva con almeno una riga: raise exception 'La conversione è già stata fatta (c''è la tabella conversione_d1_riserva): nulla è cambiato.' (In a, la riserva viene creata dentro la transazione e sparisce col rollback.)
   (2) Lo spazio: quello con la carta is_primary, non archiviata, di nome 'Mediolanum'. Esattamente uno, altrimenti stop con messaggio. Chiamalo S; M = quella carta.
   (3) I fondi di S: le recurring_expenses di S con is_fund, più quelle a cui punta un expenses.fund_id o un cards.fund_id di S. A ciascuno un nome: il nome della carta che ha fund_id = fondo, se c'è (anche archiviata); altrimenti 'Satispay' se description ilike '%satispay%', 'Hype' se ilike '%hype%'. Ammessi solo i nomi 'Satispay' e 'Hype', un fondo ciascuno, e devono esserci entrambi: altrimenti stop con messaggio (senza ripetere descrizioni nel messaggio: solo i conteggi). Stop anche se la carta-fondo di un fondo ha sezioni (cards.parent_id = carta-fondo).
   (4) Snapshot «prima», in tabelle temporanee (on commit drop o drop esplicito): per ogni mese (to_char(spent_on,'YYYY-MM')) delle spese di S, il totale contato = somma di amount con kind = 'expense' e fund_id is null (è Services/CalcoliSpese.cs:37, ContaNelMese); il saldo di ogni carta di S (archiviate comprese) e di ogni fondo senza carta, con la regola di Services/CalcoliCarte.cs:203-235 riscritta in una funzione pg_temp:
        carta normale (senza fondo): opening_balance + Σ trasferimenti in entrata (to_card_id = carta) − Σ in uscita (from_card_id = carta) con transferred_on >= opening_balance_on − Σ spese con card_id = carta, kind 'expense', spent_on >= opening_balance_on;
        carta con fondo F, o fondo F senza carta: opening_balance (0) + Σ occorrenze della ricorrente F (expenses.recurring_id = F, kind 'expense') − Σ spese con fund_id = F (kind 'expense') + (se c'è la carta) Σ trasferimenti della carta in entrata − in uscita, senza filtro di data.
   (5) Riserva: create table if not exists public.conversione_d1_riserva (n bigserial primary key, tipo text not null, tabella text not null, id uuid not null, prima jsonb null, creata_il timestamptz not null default now()); enable row level security senza policy; revoke all on la tabella e la sua sequenza from anon, authenticated. Ogni modifica qui sotto scrive PRIMA una riga di riserva: per le righe cambiate o tolte `prima` = to_jsonb(riga intera); per le righe create `prima` null. Tipi: carta_nuova, carta_archiviata, carta_segnaposto, ricorrente_finita, ricorrente_spostata, spesa_tolta, spesa_spostata, trasferimento_nuovo, trasferimento_spostato, regola_nuova.
   (6) Per ciascun fondo F (nome N, carta-fondo vecchia V se c'è):
       - data d'inizio D = min(spent_on) delle occorrenze di F; se non ce ne sono, current_date.
       - carta nuova C: insert cards (space_id S, created_by = spaces.owner_id di S, name N, opening_balance 0, opening_balance_on D, kind 'pagamento').
       - se V non c'è, crea una carta segnaposto archiviata collegata a F (name N, fund_id F, archived true, created_by owner): serve perché l'app (CalcoliCarte.Elenco, riga 76-78) non mostri più F come fondo a sé; tipo di riserva carta_segnaposto.
       - se V c'è e non è archiviata: update cards set archived = true (riserva carta_archiviata).
       - ogni occorrenza O di F (expenses.recurring_id = F): insert card_transfers (space_id S, from_card_id M, to_card_id C, amount O.amount, transferred_on O.spent_on, note 'Ricarica', created_by O.paid_by) e delete dell'occorrenza (riserva spesa_tolta con la riga intera, poi trasferimento_nuovo). Se una di queste date è >= M.opening_balance_on: stop con 'Una ricarica è datata dal giorno del saldo iniziale della Mediolanum in poi: la conversione cambierebbe il suo saldo di oggi. Nulla è cambiato.' (controllo da fare PRIMA di scrivere, punto 4 del mandato).
       - ogni spesa con fund_id = F: update set fund_id = null, card_id = C (riserva spesa_spostata).
       - ogni card_transfers con from_card_id = V o to_card_id = V: sposta l'estremo V su C (riserva trasferimento_spostato). Nota: card_transfers non ha trigger di update; scrive postgres.
       - ogni recurring_expenses con card_id = V: update card_id = C (riserva ricorrente_spostata). Oggi sono zero per costruzione (check_expense_card rifiuta una carta-fondo), il passo resta per completezza.
       - F finisce: update recurring_expenses set ends_on = coalesce(max spent_on delle occorrenze di F lette PRIMA della cancellazione, current_date - 1) (riserva ricorrente_finita). is_fund resta com'è.
   (7) Sotto la nuova Satispay (C_sat): due sezioni, insert cards (name 'Salvadanaio', kind 'risparmio', parent_id C_sat) e (name 'Investimenti', kind 'investimento', parent_id C_sat), opening_balance 0, opening_balance_on = quella di C_sat, created_by owner (riserva carta_nuova).
   (8) Azioni: per ogni descrizione di conversione_d1_azioni, la spesa di S con lower(btrim(description)) = lower(btrim(descrizione)) e kind 'expense': deve essere esattamente una, altrimenti stop ('Una delle spese indicate come azioni non c''è o non è unica: nulla è cambiato.'). Ciascuna (dopo il passo 6, quindi già eventualmente sulla carta nuova): insert card_transfers from C_sat to Investimenti, stessa data e importo, note = la descrizione della spesa (resta nel database, non nel repository), created_by = paid_by; delete della spesa (riserva spesa_tolta, poi trasferimento_nuovo).
   (9) Passaggi automatici veri (riserva regola_nuova), created_by owner, materialized_through null:
       - Mediolanum → Satispay, mode 'rabbocco', amount 200, cadence 'mensile', day_of_month 13, starts_on current_date;
       - Mediolanum → Satispay, 'fisso', 60, mensile, giorno 15, starts_on current_date;
       - Satispay → Investimenti, 'fisso', 30, mensile, giorno 16, note 'Balanced', starts_on current_date;
       - Satispay → Investimenti, 'fisso', 30, mensile, giorno 16, note 'Global Equity', starts_on current_date;
       - Satispay → Salvadanaio, 'fisso', 10, 'settimanale', weekday 1 (lunedì), interval_weeks 1, starts_on current_date;
       - Mediolanum → Hype, 'fisso', 175, 'settimanale', weekday 6 (sabato), interval_weeks 2, starts_on = il primo giorno >= current_date della serie 2026-12-05 + 14·k (k intero >= 0).
       Il trigger check_card_transfer_rule le accetta (carte nuove senza fondo; da Satispay alle sue sezioni). Nessun arretrato: con starts_on oggi l'app genera da oggi in avanti.
   (10) Snapshot «dopo» con le stesse funzioni, e una tabella temporanea di esito, righe (n, sezione, voce, prima, dopo) ordinate: 'mese' per ogni mese (prima/dopo il totale contato); 'carta' per ogni carta e fondo senza carta (nome; le carte nuove hanno prima vuoto); 'righe' per ogni tipo di riserva (dopo = conteggio); 'controllo' con 'saldo Mediolanum invariato' → 'ok'/'KO'.
   `-- ===== fine del corpo comune =====`

   Le due code:
   - a (prova): un blocco do che legge l'esito e fa `raise exception '%', <testo>` con testo che comincia 'PROVA — niente è stato salvato, il database è com''era.' seguito da una riga per riga di esito ('sezione | voce | prima | dopo'); poi `rollback;`. L'eccezione garantisce l'annullamento anche se l'editor non rispettasse il rollback.
   - b (vero): `commit;` poi `select sezione, voce, prima, dopo from <esito> order by n;`.

   c (indietro), in una transazione: stop se public.conversione_d1_riserva non esiste o è vuota ('Non c''è niente da disfare'); poi, leggendo la riserva in ordine inverso dove serve:
       - spese spostate: rimetti fund_id e card_id dai valori di `prima` (prima card_id = null poi fund_id, per il vincolo expenses_carta_o_fondo; un solo update con entrambi va bene);
       - spese tolte: reinsert con tutte le colonne da `prima` (jsonb_populate_record(null::public.expenses, prima)), id, version, created_at, updated_at compresi;
       - trasferimenti spostati: rimetti from_card_id/to_card_id da `prima`;
       - ricorrenti finite e spostate: rimetti ends_on / card_id da `prima`;
       - carte archiviate: archived = false (il trigger handle_card_update lascia stare is_primary, che era false);
       - trasferimenti nuovi: delete per id; regole nuove: delete per id;
       - carte nuove e segnaposto: delete per id (prima le sezioni, poi le madri; le FK cascade toglierebbero comunque regole e trasferimenti che le toccano);
       - infine drop table public.conversione_d1_riserva; e un select di riepilogo con i conteggi rimessi a posto per tipo. commit.
     Nota per l'intestazione di c: le spese o i trasferimenti scritti dall'app sulle carte nuove dopo la conversione vanno persi (le carte nuove si cancellano): disfare subito, prima di usare l'app.

6. handoff/27-conversione-storico/stato-finto.sql (nuovo): crea sul locale uno stato di partenza inventato, nessun dato personale: un utente in auth.users (id fisso, email del tipo prova-27@example.invalid; guarda quali colonne servono a auth.users nel locale con \d auth.users), uno spazio suo (owner), membership se serve a is_space_member (guarda come la RLS decide l'appartenenza: supabase/migrations/20260811000000_initial_schema.sql), carta principale 'Mediolanum' con saldo iniziale 1000 al 2026-12-10; ricorrente-fondo «Satispay» (is_fund, 200 il 12, starts_on 2026-09-01, materialized_through '2026-11') con tre occorrenze (12/09, 12/10, 12/11, recurring_period al primo del mese) e una carta-fondo 'Satispay' (fund_id); ricorrente-fondo «Hype» (is_fund, 175, starts_on 2026-10-01, materialized_through '2026-11') con due occorrenze (10/10, 10/11) e NESSUNA carta collegata (prova il ramo segnaposto); 4 spese pagate dai fondi (fund_id, 2 per fondo, una delle Hype datata prima della prima occorrenza Hype); una ricorrente normale (non fondo) con card_id = la carta-fondo Satispay, inserita con `set local session_replication_role = replica` perché il trigger la rifiuterebbe (lo stato non è raggiungibile dall'app: serve solo a percorrere il passo 6); un trasferimento manuale da fuori verso la carta-fondo Satispay; due spese «azioni» con descrizioni inventate (senza fondo né carta); una spesa normale con la carta Mediolanum. Rieseguibile: in testa cancella lo stato finto precedente (lo spazio, a cascata, e l'utente) — e lo stesso cancellare in un file a parte handoff/27-conversione-storico/pulizia.sql, che toglie anche conversione_d1_riserva e conversione_d1_azioni se esistono.
7. handoff/27-conversione-storico/istantanea.sql (nuovo): sola lettura, output deterministico (righe ordinate, nessun timestamp di now()) dello stato dello spazio finto: conteggi e somme per tabella (cards con id, name, archived, fund_id, parent_id, opening_*; expenses con id, amount, description, fund_id, card_id, recurring_id, recurring_period, spent_on, paid_by; in nessuna tabella version e updated_at, che i trigger fanno crescere a ogni update e il ritorno indietro non può rimettere); card_transfers; card_transfer_rules; recurring_expenses (id, ends_on, card_id, is_fund). Serve a: istantanea prima della prova = istantanea dopo la prova; istantanea prima della conversione = istantanea dopo il ritorno indietro (confronto con diff).
8. handoff/27-conversione-storico/verifica-conversione.sql (nuovo): dopo lo script vero sul locale, in begin/rollback, un elenco `controllo | esito` con 'ok' o 'KO …', forma di handoff/26-allinea-saldo/verifica-allinea-saldo.sql. Controlli, uno per punto del mandato:
   1. due carte nuove 'Satispay' e 'Hype' non archiviate, senza fund_id, saldo iniziale 0 al giorno della prima ricarica; la vecchia carta-fondo Satispay archiviata e non cancellata; per Hype la segnaposto archiviata col fund_id; le due ricorrenti-fondo con ends_on valorizzato e is_fund ancora true;
   2. nessuna occorrenza delle ricorrenti-fondo resta in expenses; tanti trasferimenti Mediolanum→carta nuova quante erano le occorrenze, stesse date e importi (confronta con la riserva); nessuna spesa con fund_id nello spazio; le spese che erano dei fondi hanno card_id della carta nuova; la ricorrente normale ha card_id della nuova Satispay; il trasferimento manuale punta alla nuova Satispay;
   3. sezioni 'Salvadanaio' (risparmio) e 'Investimenti' (investimento) sotto la nuova Satispay; le due azioni non sono più in expenses e ci sono due trasferimenti Satispay→Investimenti con le loro date e importi;
   4. il saldo della Mediolanum calcolato come al punto (4) è uguale a prima (1000 + i suoi movimenti dal 2026-12-10);
   5. sei regole con i valori del punto (9), compreso interval_weeks 2 e starts_on in ritmo con 2026-12-05 per Hype; nessun card_transfers con rule_id (nessun arretrato);
   6. il totale contato del mese: per ogni mese uguale al prima − occorrenze dei fondi del mese + spese dei fondi del mese − azioni del mese (calcolato dalla riserva).
   Col ruolo dell'utente (set local role authenticated; set local request.jwt.claims = json con sub = id dell'utente finto e role authenticated): vede le due carte nuove, le due sezioni e le sei regole; un select su conversione_d1_riserva e su conversione_d1_azioni fallisce per permesso (cattura l'errore in un blocco do e scrivi ok).
   Ripetuto due volte di fila deve dare lo stesso esito (è in rollback).

PROVE CHE FAI TU, sul locale, nell'ordine, e riporti nel VERIFICA con l'ultima riga d'uscita di ciascun comando:
  migration due volte (EXIT di psql 0 entrambe); stato-finto.sql; azioni-finte.sql; istantanea → file A (nello scratchpad C:/Users/Andre!/AppData/Local/Temp/claude/e042143ea7919886/4d55a505-7171-4112-ac5f-2a84ce6e9337/scratchpad/); prova (a) → deve fallire con 'PROVA — …' e il riepilogo; istantanea → file B; diff A B vuoto; script vero (b) → tabella di esito; verifica-conversione.sql → tutte ok; script vero di nuovo → deve fermarsi con 'già stata fatta'; indietro (c); istantanea → file C; diff A C vuoto; pulizia.sql. Poi lascia il database locale com'era all'inizio (pulizia fatta, la migration nuova resta applicata).
Se una prova fallisce per un difetto del tuo script, correggi e rifai da capo. Se il difetto è del brief, BLOCKED con la domanda.

BUDGET: niente funzioni permanenti nel database (solo pg_temp dentro gli script); nessuna tabella permanente oltre a conversione_d1_riserva e conversione_d1_azioni. Corpo comune leggibile, a passi numerati come sopra, un commento per passo.

Rispondi nel formato FATTO / DEVIAZIONI / VERIFICA / NOTE (oppure BLOCKED:). In NOTE: l'elenco dei file creati.
