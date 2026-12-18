# Brief A — database: sezioni sotto una carta

PROGETTO: nessun CLAUDE.md di progetto; convenzioni = commenti e forma di `supabase/migrations/20261218000000_carte.sql`
(idempotente, rieseguibile, commenti in italiano che dicono il perché, `drop … if exists` prima di ogni `add constraint`
/ `create trigger`, funzioni trigger NON security definer con `set search_path = public` e `revoke all … from public,
anon, authenticated`, blocco `do $$` di verifica finale).

## Obiettivo
Una carta di pagamento può avere **sezioni** (salvadanai e investimenti). Due colonne nuove su `public.cards` e le regole
che le rendono sicure, in UNA migration nuova. Nessun cambio a spese, budget, mese.

## File (solo questi)
1. NUOVO `supabase/migrations/20261219000000_sezioni_carte.sql`
2. NUOVO `docs/sql/2026-12-19_sezioni-carte_in_produzione-supabase.sql` — prima riga
   `-- database: produzione (Supabase), da incollare nel SQL Editor di Supabase` e seconda riga
   `-- copia di supabase/migrations/20261219000000_sezioni_carte.sql del 2026-12-19`, poi il contenuto identico della
   migration (forma di `storico/docs/sql/2026-12-18_carte_in_produzione-supabase.sql`, righe 1-2: leggile).
3. NUOVO `handoff/23-sezioni-carte/verifica-sezioni.sql` — prova dei rifiuti (sotto).

NON TOCCARE: ogni migration esistente, ogni file C#/razor, `handoff/PIANO.md`, `handoff/CODA.md`.

## Contratto (lo usa l'altro brief, non cambiarlo)
- `cards.kind text not null default 'pagamento'`, valori ammessi esattamente `'pagamento' | 'risparmio' | 'investimento'`
  (vincolo `cards_kind_valori`).
- `cards.parent_id uuid null references public.cards (id) on delete cascade` (stessa scelta delle FK di
  `card_transfers` alla riga 153-154 della migration carte; commento: una carta non si cancella dal client, solo
  service_role o la cancellazione dello spazio).
- grant: `grant insert (kind, parent_id) on public.cards to authenticated;` e `grant update (kind, parent_id) on public.cards to authenticated;`
  (aggiuntivi: i grant esistenti restano; commento: una carta esistente si può agganciare a una madre).

## Regole
Vincoli check (con `drop constraint if exists` prima):
- `cards_kind_valori`: kind in i tre valori.
- `cards_sezione_con_madre`: `(kind = 'pagamento') = (parent_id is null)` — una sezione ha sempre la madre, una carta di pagamento mai.
- `cards_sezione_non_principale`: `kind = 'pagamento' or not is_primary`.
- `cards_sezione_senza_fondo`: `kind = 'pagamento' or fund_id is null`.
- `cards_madre_diversa`: `parent_id is distinct from id`.
Indice: `create index if not exists cards_parent_idx on public.cards (parent_id) where parent_id is not null;`

Funzione trigger nuova `public.check_card_section()` (forma di `check_card_fund`, righe 96-112 della migration carte),
trigger `cards_sezione_valida` **before insert or update of kind, parent_id** on `public.cards`. Con `new.parent_id`
non null, la madre deve esistere con `id = new.parent_id`, `space_id = new.space_id`, `kind = 'pagamento'`,
`not archived`, `fund_id is null` (quindi anche non-sezione: un solo livello); altrimenti
`raise exception '<frase italiana leggibile>' using errcode = '23503'` (es. «La carta madre non c'è più, è archiviata,
è di un altro spazio, è un fondo o è già una sezione: scegline un'altra.»). Inoltre, quando `new.kind <> 'pagamento'`
e (`tg_op = 'INSERT'` oppure `old.kind = 'pagamento'`): rifiuta se esiste una spesa con `expenses.card_id = new.id`
(«Questa carta ha già delle spese: una sezione non ne accetta.») e se esiste una carta con `parent_id = new.id`
(«Questa carta ha delle sezioni: non può diventare a sua volta una sezione.»). Commento: la lettura passa dalla RLS di
chi scrive, che è membro dello spazio (come `check_expense_card`); la gara fra una spesa nuova e la conversione nello
stesso istante non è coperta, ed è accettata (dillo nel commento).

Spese su una sezione: `create or replace function public.check_expense_card()` ricopiando INTEGRALMENTE il corpo di
oggi (righe 210-232 di `20261218000000_carte.sql`) e aggiungendo, dopo il controllo del fondo, il rifiuto di una carta
con `kind <> 'pagamento'` (`errcode = '23503'`, frase: «Questa è una sezione (salvadanaio o investimento): una spesa si
paga con la carta, non con la sezione.»). Leggi anche `kind` nella stessa select (`select (c.fund_id is not null),
c.kind into …`). Il trigger `expenses_carta_valida` esiste già: non ricrearlo. Ripeti il `revoke all` sulla funzione.

Blocco `do $$` finale: come quello della migration carte (righe 299-337), con la stessa verifica «nessuna funzione di
public eseguibile da anon» (con `to_regprocedure` per `assistant_add_expense`, che in produzione non esiste: è il
motivo dell'unità 22) e in più `public.check_card_section()` e `public.check_expense_card()` non eseguibili da
authenticated.

Intestazione della migration: come la carte (righe 1-11): cosa fa, che è idempotente e additiva, che le carte-fondo
(Satispay, Hype) restano come sono, che il conteggio del mese non cambia (i movimenti madre↔sezione sono
`card_transfers`), da quali migration dipende.

## verifica-sezioni.sql
Intestazione come `handoff/19-carte/verifica-carte.sql` righe 1-6 (database locale, senza accenti nel testo, come si
esegue con `docker exec -i supabase_db_Eton psql -U postgres -d postgres -v ON_ERROR_STOP=1 -f - < …`). Tutto in
`begin; … rollback;` (scrive solo dentro la transazione annullata). Crea un utente in `auth.users` (minimo di colonne,
id fisso), due spazi suoi (guarda `public.spaces` in `20260811000000_initial_schema.sql` e i trigger su
`auth.users`/`spaces` che potrebbero creare righe da sé), una ricorrente fondo (`recurring_expenses` con `is_fund`,
colonne obbligatorie da `20260922000000_ricorrenti.sql` + `20261216100000_fondi.sql`), le carte che servono. Gira come
`postgres` (salta la RLS, ma vincoli e trigger scattano). Una tabella temporanea `esiti(controllo text, esito text)`;
ogni prova è un blocco `do $$ begin <scrittura>; insert into esiti values ('<nome>','KO: accettata'); exception when
others then insert into esiti values ('<nome>', 'ok'); end $$;` per i rifiuti attesi, e il contrario per le scritture
che devono passare. Alla fine `select controllo, esito from esiti order by 1;` e poi `rollback;`. Prove, tutte «ok»:
1. rifiutata: spesa (`expenses`, kind 'expense', colonne obbligatorie da `20260824000000_spese.sql`) con `card_id` di una sezione;
2. rifiutata: sezione con `is_primary = true` (insert di una sezione, poi update is_primary su di lei);
3. rifiutata: sezione con madre di un altro spazio;
4. rifiutata: sezione con madre che è una sezione;
5. rifiutata: sezione con madre che è una carta-fondo (carta con `fund_id`);
6. rifiutata: sezione senza madre (kind risparmio, parent_id null) e carta di pagamento con madre;
7. rifiutata: conversione in sezione (update kind/parent_id) di una carta che ha una spesa;
8. rifiutata: conversione in sezione di una carta che ha sezioni;
9. rifiutata: sezione con madre archiviata;
10. accettata: sezione risparmio e sezione investimento sotto una carta di pagamento valida;
11. accettata: trasferimento `card_transfers` dalla madre alla sezione;
12. accettata: conversione in sezione (update) di una carta di pagamento senza spese né sezioni.
Più, come righe di catalogo: i quattro vincoli nuovi, `cards_parent_idx`, il trigger `cards_sezione_valida` con
insert e update (tgtype: bit 4 e 16), le due funzioni non eseguibili da anon né da authenticated.

## Prova (la fai tu, il Supabase locale è acceso e si può scrivere)
- Applica la migration DUE volte di fila: `docker exec -i supabase_db_Eton psql -U postgres -d postgres -v ON_ERROR_STOP=1 -f - < G:/Sviluppo/Eton/supabase/migrations/20261219000000_sezioni_carte.sql` (con Bash, path assoluto), entrambe senza errori.
- Lancia `verifica-sezioni.sql` come sopra: tutte le righe «ok». Se una non lo è, correggi la migration o la prova
  finché lo sono, senza indebolire le regole sopra.
- Il file docs/sql deve essere identico alla migration dalla riga 3: controllalo con `diff` (Bash) fra la migration e
  `tail -n +3` della copia.

## Budget
Un file di migration, nessuna funzione oltre `check_card_section` (e la sostituzione di `check_expense_card`). Niente
security definer. Nessuna scrittura su database diversi dal locale.

## Risposta
`FATTO / DEVIAZIONI / VERIFICA / NOTE`, oppure `BLOCKED:`. In `VERIFICA` ricopia le righe d'uscita dei due lanci della
migration (ultime righe) e l'intera tabella degli esiti.
