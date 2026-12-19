# Brief 1 — database: valore degli investimenti e ultimo allineamento (unità 29)

PROGETTO: G:\Sviluppo\Eton\CLAUDE.md (se esiste) · convenzioni: italiano nei nomi e nei commenti, commenti che dicono il perché; stile delle migration vicine.

## Obiettivo
Una sezione «investimento» (riga di `public.cards` con `kind = 'investimento'`) tiene, oltre al versato (che resta il saldo, fatto di
trasferimenti), il **valore di mercato** scritto a mano con il **giorno** a cui si riferisce. E ogni carta tiene **l'ultima volta che è
stata allineata** (saldo o valore), che serve al promemoria dei 30 giorni. L'ora dell'allineamento la scrive il database, mai il client.

## File da creare (solo questi; nessun altro file del repository si tocca)
1. `supabase/migrations/20261219600000_investimenti_valore.sql` — nuova. Ricalca forma, intestazione e sezioni di
   `supabase/migrations/20261219500000_spiccioli.sql` (leggila per intera): intestazione con cosa fa, «Idempotente e rieseguibile,
   additiva», dipendenze, ordine di lancio («Va eseguito dopo 2026-12-19_spiccioli»), ordine di pubblicazione (PRIMA di pubblicare
   l'app nuova: l'app nuova legge e scrive le colonne nuove; il client già pubblicato non le nomina, la select * le riceve e le ignora).
   Contenuto:
   - **prerequisiti** (blocco `do $$`): se non esiste `public.cards.roundup_to_id` → `raise exception 'Manca lo script degli spiccioli
     (2026-12-19_spiccioli): lancialo prima di questo.'`. Il trigger nuovo legge `kind`, quindi controlla anche `cards.kind` come fa
     la migration degli spiccioli (messaggio sulle sezioni).
   - **colonne**, con `add column if not exists`:
     `market_value numeric(12,2) null`, `market_value_on date null`, `aligned_at timestamptz null`.
   - **vincoli** (ognuno `drop constraint if exists` + `add constraint`, come righe 57-60 degli spiccioli):
     `cards_valore_solo_investimento check (market_value is null or kind = 'investimento')`;
     `cards_valore_non_negativo check (market_value is null or market_value >= 0)`;
     `cards_valore_con_data check ((market_value is null) = (market_value_on is null))`;
     `cards_valore_data_valida check (market_value_on is null or market_value_on between '2000-01-01' and '2999-12-31')`
     (gli stessi estremi di `opening_balance_on`, `20261218000000_carte.sql:29`).
   - **funzione trigger** `public.handle_card_value()` — `returns trigger language plpgsql set search_path = public`, NON security
     definer (come `check_card_roundup`), con `revoke all on function public.handle_card_value() from public, anon, authenticated;`.
     Corpo (solo UPDATE):
     ```sql
     -- Un investimento che diventa salvadanaio o carta perde il valore: il vincolo cards_valore_solo_investimento lo rifiuterebbe,
     -- e il valore di un titolo non ha senso su un salvadanaio.
     if new.kind <> 'investimento' then
         new.market_value    := null;
         new.market_value_on := null;
     end if;
     -- L'ora dell'allineamento la scrive il database: il client manda un valore qualunque solo per dire «segnala adesso».
     -- Anche segnare un valore (diverso o di un altro giorno) è un allineamento.
     if new.aligned_at is distinct from old.aligned_at
        or (new.market_value is not null
            and (new.market_value is distinct from old.market_value or new.market_value_on is distinct from old.market_value_on)) then
         new.aligned_at := now();
     end if;
     return new;
     ```
     Trigger: `drop trigger if exists cards_valore_e_allineamento on public.cards; create trigger cards_valore_e_allineamento before
     update on public.cards for each row execute function public.handle_card_value();` (commento: scatta dopo `cards_before_update`,
     `cards_sezione_valida` e `cards_spiccioli_validi` per ordine alfabetico, e non pesta nessuno dei tre).
   - **privilegi**: `grant update (market_value, market_value_on, aligned_at) on public.cards to authenticated;` — niente grant di
     insert (una carta nuova nasce senza valore e mai allineata). Commento come righe 103-107 degli spiccioli.
   - **verifica** finale come righe 109-139 degli spiccioli: funzioni di public eseguibili da anon (stessa query, stessa eccezione per
     l'assistente), `has_column_privilege('anon', 'public.cards', <colonna>, 'SELECT,INSERT,UPDATE')` per ciascuna delle tre colonne,
     `has_function_privilege('authenticated', 'public.handle_card_value()', 'EXECUTE')`.

2. `docs/sql/2026-12-19_investimenti-valore_in_produzione-supabase.sql` — copia esatta della migration con due righe in testa, come
   `docs/sql/2026-12-19_spiccioli_in_produzione-supabase.sql` righe 1-2:
   `-- database: produzione (Supabase), da incollare nel SQL Editor di Supabase; da lanciare dopo 2026-12-19_spiccioli e PRIMA di pubblicare l'app nuova`
   `-- copia di supabase/migrations/20261219600000_investimenti_valore.sql del 2026-12-19`

3. `handoff/29-investimenti-e-allineamento/verifica-investimenti.sql` — ricalca per intero forma e tecnica di
   `handoff/28-spiccioli/verifica-spiccioli.sql` (leggilo tutto: intestazione, begin/rollback, tabella `esiti`, uuid col prefisso
   `0029`, un blocco `do $$` per prova con `exception when others`, le prove col ruolo authenticated a righe ~221-235, il select finale).
   Senza accenti nei testi (attraversano il terminale). Prove, ognuna «ok» solo con l'esito o il vincolo atteso:
   - 01 accettato: valore 1234.56 al 2026-12-01 su un investimento → scritto, e `aligned_at` non null e entro un minuto da `now()`.
   - 02 rifiutato: valore su una carta di pagamento → `cards_valore_solo_investimento`.
   - 03 rifiutato: valore su un salvadanaio → `cards_valore_solo_investimento`.
   - 04 rifiutato: valore negativo su un investimento → `cards_valore_non_negativo`.
   - 05 rifiutato: valore senza data → `cards_valore_con_data`.
   - 06 accettato: valore zero.
   - 07 l'ora la decide il database: `update ... set aligned_at = '2001-01-01'` → resta un valore entro un minuto da `now()`, non il 2001.
   - 08 un investimento con valore che diventa salvadanaio (`kind = 'risparmio'`) perde valore e data.
   - 09 un update del solo nome lascia `aligned_at` com'era (null su una carta mai allineata).
   - Col ruolo authenticated dell'utente a1 (membro solo del suo spazio):
     - 20 accettato: valore su un investimento del suo spazio (1 riga toccata).
     - 21 rifiutato: valore su un investimento di uno spazio altrui → 0 righe toccate e valore invariato (RLS).
     - 22 accettato: `aligned_at` su una carta sua → valore entro un minuto da `now()`.
     - 23 rifiutato: valore negativo → `cards_valore_non_negativo`.
     - 24 rifiutato: valore su una carta di pagamento → `cards_valore_solo_investimento`.
     - 25 rifiutato: insert di una carta con `market_value` → permesso negato (nessun grant di insert sulla colonna).
   - 30 anon non ha privilegi sulle tre colonne; authenticated non esegue `handle_card_value()`.

## Esecuzione (obbligatoria) sul Supabase locale
Docker è acceso: **non spegnerlo, non riavviarlo, nessun `supabase start/stop/reset`**. Contenitore `supabase_db_Eton`. Comandi
(Bash, dalla radice `G:\Sviluppo\Eton`, path come nell'intestazione della verifica 28):
- migration **due volte** di fila: `docker exec -i supabase_db_Eton psql -U postgres -d postgres -v ON_ERROR_STOP=1 -f - < supabase/migrations/20261219600000_investimenti_valore.sql`
- verifica: `docker exec -i supabase_db_Eton psql -U postgres -d postgres -v ON_ERROR_STOP=1 -f - < handoff/29-investimenti-e-allineamento/verifica-investimenti.sql`
Se una prova dice KO: correggi la migration o la prova (chi sbaglia lo dici in NOTE), rilancia migration e verifica. Se il database
locale non ha la migration degli spiccioli, lancia prima quella (stesso comando) e dillo in NOTE.
Nel tuo `VERIFICA` ricopia le righe d'uscita dei tre lanci (la tabella `controllo | esito` intera della verifica).

## NON toccare
Nessun file C#, razor, css; nessuna migration esistente; `handoff/PIANO.md`, `handoff/CODA.md`; nessun altro script in `docs/sql/`.
Nessun database che non sia il container locale `supabase_db_Eton`. Nessun `git add`/`commit`.

## Budget di complessità
Una funzione nuova, un trigger nuovo, tre colonne, quattro vincoli, un grant. Nient'altro nella migration.
