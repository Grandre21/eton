# Brief implementer 2 — correzioni dopo la review

Worktree: `G:\Sviluppo\Eton\.unita\11-accesso-assistente`. PROGETTO: nessun CLAUDE.md di progetto.
Tocchi solo i tre file creati nel brief 1; niente altro. Budget: nessuna funzione, tabella o file nuovo.

## 1. `supabase/migrations/20261214000000_accesso_assistente.sql`
a. Messaggi derivati dalle costanti (oggi righe 141 e 158): usa i parametri di `raise`:
   `raise exception 'importo non valido: deve essere fra 0,01 e % euro, con al massimo due decimali', c_importo_max using errcode = '22023';`
   `raise exception 'tetto giornaliero raggiunto: al massimo % spese al giorno per chiave', c_tetto_giorno using errcode = '54000';`
   Nel commento alla riga 138 togli il «500» letterale (rimanda alla costante). Il commento dei privilegi (riga ~185) può
   restare coi numeri ma aggiungi «(valori delle costanti c_importo_max e c_tetto_giorno)».
b. Messaggio della data (riga ~150): oggi dice «non nel futuro» ma accetta domani. Diventa
   `'data non valida: al più 31 giorni fa e al più domani'`.
Il testo prodotto dai messaggi con i valori attuali resta identico per importo e tetto.

## 2. `supabase/verifica-accesso-assistente.sql`
a. Sezione 1b (righe ~49-77): sostituisci i cinque blocchi copiati con UNA select su `(values ...) as x(ruolo, tabella)`
   che calcola `has_table_privilege(x.ruolo::name, 'public.' || x.tabella, 'SELECT'|'INSERT'|'UPDATE'|'DELETE')`;
   stesso output (5 righe, tutte f).
b. Accanto alle righe ~141-142 (dove si fanno `kid_condivisa`, `kid_carla`) aggiungi
   `select id as kid_alice from public.assistant_keys where key_hash = extensions.digest(:'k_alice', 'sha256') \gset`
   e usa `:'kid_alice'` nelle due sottoquery della sezione 9 (righe ~322-325 e ~333-336).
c. Riga ~154: `select expense_id as spesa_r1 from public.assistant_calls where request_id = 'r1' \gset` (stessa forma di r2, riga ~304).
d. Se l'atteso di un echo nomina il testo del messaggio della data, aggiornalo.
Il numero di errori attesi in testa resta 20 (verificalo).

## 3. `docs/sql/2026-12-14_chiave-assistente_in_produzione-supabase.sql`
Problema: lo SQL Editor web di Supabase mostra il risultato dell'ULTIMA istruzione; oggi l'ultima è `commit;`, quindi il
segreto potrebbe non comparire mai (chiave creata e irrecuperabile). Rimedio:
- togli `begin;`, il blocco `do $$ ... $$` di guardia e `commit;`;
- lo script eseguibile è UNA sola istruzione: la CTE che crea la chiave e restituisce segreto, id e scadenza; una
  singola istruzione è già atomica;
- sostituisci il commento della guardia con: se manca la migration la query si ferma con l'errore
  «relation "public.assistant_keys" does not exist» e non crea nulla: prima va lanciata la migration;
- nel commento di testa: «Si lancia così com'è con Run: il risultato è una riga sola con la chiave; copiala subito»;
- lascia commentate in fondo (dopo la query, tutte con `--`) revoca ed elenco delle chiavi attive, così non sono
  istruzioni eseguite; e scrivi che per usarle si incollano in una query nuova.
- Prima riga invariata.

## VERIFICA
1. `cd /g/Sviluppo/Eton/.unita/11-accesso-assistente && supabase db reset`.
2. `docker exec -i supabase_db_Eton psql -U postgres -d postgres -f - < /g/Sviluppo/Eton/.unita/11-accesso-assistente/supabase/verifica-accesso-assistente.sql`
   → conta gli `ERROR:` (atteso 20) e controlla che i messaggi di importo e tetto dicano 500 e 30; output senza `eton_ak_`.
3. Script della chiave: come nel giro 1, copia temporanea in `C:\Users\Andre!\.claude\jobs\a7c8f44f\tmp\` con utente
   finto, output filtrato con `sed -E 's/eton_ak_[0-9a-f]+/eton_ak_<nascosto>/g'`; conferma che l'ultima istruzione
   eseguita restituisce la riga col segreto, e che la chiamata come anon con quel segreto risponde `creata`.
4. Rifai `supabase db reset` alla fine, così il locale resta pulito.
Formato: FATTO / DEVIAZIONI / VERIFICA / NOTE. Non committare.
