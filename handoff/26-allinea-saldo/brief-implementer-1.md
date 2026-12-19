BRIEF 1 — database: trasferimenti verso fuori (unità 26, Eton)

PROGETTO: nessun CLAUDE.md di progetto; convenzioni = commenti in italiano e forma di `supabase/migrations/20261218000000_carte.sql` e `supabase/migrations/20261219200000_carta_ricorrenti.sql` (intestazione, idempotenza con drop … if exists, blocco di verifica finale).

OBIETTIVO: un trasferimento può uscire da una carta verso «fuori» (to_card_id null), come oggi può entrare da fuori (from_card_id null). Serve all'«allinea saldo»: se il saldo vero è più basso di quello di Eton, la differenza esce verso fuori.

FILE DA CREARE (solo questi tre, nessun altro file):
1. `supabase/migrations/20261219300000_allinea_saldo.sql`
2. `docs/sql/2026-12-19_allinea-saldo_in_produzione-supabase.sql` = due righe di intestazione + la migration identica byte per byte:
   riga 1: `-- database: produzione (Supabase), da incollare nel SQL Editor di Supabase; da lanciare dopo 2026-12-19_carta-ricorrenti`
   riga 2: `-- copia di supabase/migrations/20261219300000_allinea_saldo.sql del 2026-12-19`
   Verifica con: `diff <(tail -n +3 G:/Sviluppo/Eton/docs/sql/2026-12-19_allinea-saldo_in_produzione-supabase.sql) G:/Sviluppo/Eton/supabase/migrations/20261219300000_allinea_saldo.sql && echo IDENTICHE`
3. `handoff/26-allinea-saldo/verifica-allinea-saldo.sql`

NON TOCCARE: ogni migration esistente, ogni file .cs/.razor, `handoff/PIANO.md`, `handoff/CODA.md`, gli altri script di `docs/sql/`.

CONTENUTO DELLA MIGRATION (idempotente, rieseguibile, additiva; nessuna riga di dati inserita o riscritta):
- Intestazione come `20261219200000_carta_ricorrenti.sql:1-24`: cosa fa, da cosa dipende (20261218000000_carte.sql per card_transfers e check_card_transfer; 20261219100000_passaggi_ricorrenti.sql per rule_id/rule_period e la policy restrittiva card_transfers_insert_regola, che già rifiuta un trasferimento di regola verso fuori perché `r.to_card_id = card_transfers.to_card_id` con null non è vero; 20261217000000_revoca_anon.sql), e l'ordine di pubblicazione: il client già pubblicato legge to_card_id come sempre presente, quindi un trasferimento verso fuori farebbe fallire la sua lettura → lo script va lanciato prima di pubblicare l'app nuova, e nessuno può creare trasferimenti verso fuori finché l'app nuova non c'è (solo l'app nuova li crea): dillo nell'intestazione.
- Prerequisiti, come `20261219200000_carta_ricorrenti.sql:29-46`: un `do $$` che con `raise exception` chiede lo script `2026-12-19_carta-ricorrenti` se manca la colonna `public.recurring_expenses.card_id` (information_schema.columns).
- `alter table public.card_transfers alter column to_card_id drop not null;`
- vincolo `card_transfers_almeno_una_carta check (from_card_id is not null or to_card_id is not null)` (drop if exists + add).
- vincolo `card_transfers_regola_fra_carte check (rule_id is null or (from_card_id is not null and to_card_id is not null))`: un passaggio automatico non va mai da o verso fuori (vale anche per service_role, a differenza della policy).
- l'indice `card_transfers_to_idx` (`20261218000000_carte.sql:154`) resta com'è.
- `create or replace function public.check_card_transfer()` (originale `20261218000000_carte.sql:159-181`, stessa firma, non SECURITY DEFINER, `set search_path = public`): il controllo della carta di arrivo si fa solo se `new.to_card_id is not null`; quello della carta di partenza resta com'è (stesso messaggio «La carta di partenza non c'è più, è archiviata o non è di questo spazio: scegline un'altra.», errcode 23503). In più, se `new.to_card_id is null`, la carta di partenza non deve avere `fund_id`: `raise exception 'Questa carta è alimentata da un fondo: il suo saldo è quello del fondo, non si allinea.' using errcode = '23503';`. Il «da fuori» verso una carta-fondo resta permesso come oggi (non cambiarlo). Commento che spiega le due cose.
- `revoke all on function public.check_card_transfer() from public, anon, authenticated;` e il trigger `card_transfers_carte_valide` ricreato come in `20261218000000_carte.sql:185-188`.
- nessun grant nuovo (to_card_id è già nel grant insert, `20261218000000_carte.sql:313`).
- blocco di verifica finale come `20261219200000_carta_ricorrenti.sql` (la parte `do $$ … $$` in fondo): funzioni di public eseguibili da anon (con l'eccezione assistant_add_expense via to_regprocedure), anon con privilegi su public.card_transfers (tabella o colonne), e `public.check_card_transfer()` eseguibile da authenticated → raise exception.

SCRIPT DI VERIFICA `handoff/26-allinea-saldo/verifica-allinea-saldo.sql`: rispecchia la forma di `handoff/25-carta-sulle-ricorrenti/verifica-carta-ricorrenti.sql` (intestazione senza accenti, `begin;` … tabella temporanea `esiti` … `select controllo, esito from esiti order by 1;` `rollback;`, uuid con un segmento `0026`, utenti/spazi/carte di prova come lì: c1 normale, c2 archiviata, c3 carta-fondo con un fondo f1, c7 in un altro spazio b2 dello stesso utente, c8 nello spazio altrui b3, c9 sezione risparmio sotto c1, c4 normale). Ogni prova è un `do $$` che scrive «ok» solo col messaggio o vincolo atteso. Prove minime:
- 01 accettata: da fuori verso c1 (from null).
- 02 accettata: da c1 verso fuori (to null), e la riga letta ha to_card_id null.
- 03 accettata: dalla sezione c9 verso fuori.
- 04 accettata: da c1 a c4 (fra due carte, come prima).
- 05 accettata: da fuori verso la carta-fondo c3 (resta come oggi).
- 06 rifiutata: nessuna delle due carte → `%card_transfers_almeno_una_carta%`.
- 07 rifiutata: verso fuori da c7 (altro spazio) con space_id b1 → `La carta di partenza%`.
- 08 rifiutata: verso fuori dalla carta archiviata c2 → `La carta di partenza%`.
- 09 rifiutata: verso fuori dalla carta-fondo c3 → `%alimentata da un fondo%`.
- 10 rifiutata: un trasferimento con rule_id e rule_period ma to_card_id null → `%card_transfers_regola_fra_carte%` (serve una riga in card_transfer_rules da c1 a c4: inseriscila come postgres; guarda `20261219100000_passaggi_ricorrenti.sql:18-81` per le colonne obbligatorie).
- 11 controllo: `information_schema.columns` dice to_card_id is_nullable = 'YES'.
- 30-34 col ruolo authenticated, nella forma esatta di `verifica-carta-ricorrenti.sql:256-300` (`set local role authenticated; set local request.jwt.claims = …; … reset role; reset request.jwt.claims;` e `reset role` nel ramo d'errore): 30 accettata verso fuori da c1 con created_by = utente; 31 rifiutata verso fuori da c8 in b3 (spazio non suo) — accetta come ok `La carta di partenza%` oppure un rifiuto della RLS (`%row-level security%`), dillo nel commento; 32 rifiutata da c2 archiviata; 33 rifiutata dalla carta-fondo c3; 34 rifiutata nessuna delle due carte.
- in fondo i controlli di privilegio: anon nessun privilegio su card_transfers; authenticated non esegue check_card_transfer().

ESECUZIONE (il Supabase locale è nel contenitore Docker `supabase_db_Eton`; Docker l'ha già acceso la sessione; se `docker ps` non mostra il contenitore, scrivi BLOCKED e non avviare nulla):
  docker exec -i supabase_db_Eton psql -U postgres -d postgres -v ON_ERROR_STOP=1 -f - < G:/Sviluppo/Eton/supabase/migrations/20261219300000_allinea_saldo.sql
due volte di seguito (deve dire EXIT=0 entrambe), poi
  docker exec -i supabase_db_Eton psql -U postgres -d postgres -v ON_ERROR_STOP=1 -f - < G:/Sviluppo/Eton/handoff/26-allinea-saldo/verifica-allinea-saldo.sql
tutte le righe «ok». Se una non lo è, correggi la migration o la prova (mai ammorbidire un rifiuto atteso per farla passare) e rilancia tutto. Non spegnere Docker. Non lanciare nulla sul database di produzione. Comandi con path assoluti; mai `bash <script>`.

BUDGET: nessun oggetto nuovo oltre ai due vincoli e alla funzione ridefinita; nessuna tabella, colonna o grant nuovi.

RITORNO: FATTO / DEVIAZIONI / VERIFICA (le righe di uscita dei comandi: i due EXIT, l'elenco controllo|esito, l'output del diff) / NOTE, oppure BLOCKED:.
