# Brief 1 — SQL: entrate su carta, obiettivi, script di produzione, verifiche

Radice (worktree): `G:\Sviluppo\Eton\.claude\worktrees\62-dati-entrate-obiettivi-7662eb`. Tutti i path sono relativi a lì. PostgreSQL (Supabase).
PROGETTO: nessuno
Un altro implementer sta scrivendo adesso `Models/`, `Services/` e i test C#: non toccarli, e **non lanciare build né test .NET** (li lancia la sessione).

## File
Crea:
1. `supabase/migrations/20261222200000_entrate_su_carta.sql`
2. `supabase/migrations/20261222300000_obiettivi_da_parte.sql`
3. `docs/sql/2026-12-22_entrate-su-carta_in_produzione-supabase.sql` = migration 1 con due righe in testa
4. `docs/sql/2026-12-22_obiettivi-da-parte_in_produzione-supabase.sql` = migration 2 con due righe in testa
5. `handoff/62-dati-entrate-obiettivi/verifica-entrate-obiettivi.sql`
Modifica:
6. `handoff/35-api-agente/verifica-api-agente.sql` (solo i casi 19 e l'intestazione)
7. `Eton.Tests/ApiAgenteTests.cs`

Non toccare altro: migration esistenti, `storico/`, `.razor`, `wwwroot/`. Nessuna chiave vera da nessuna parte.
Budget: nessuna funzione SQL nuova oltre a `handle_card_goal`; nessun helper nuovo nei test C#, salvo rendere riusabile quello già lì.

## Migration 1 — entrate su carta
Modello di stile, intestazione e blocco prerequisiti: `supabase/migrations/20261219200000_carta_ricorrenti.sql` e `20261222100000_tetto_entrate_agente.sql`.
Intestazione: cosa fa, idempotente, nessuna riga cambiata, dipende da `20261222100000_tetto_entrate_agente.sql` (l'ultima versione di `agent_add_movement`), ordine di
pubblicazione (prima dell'app nuova; il sito già pubblicato continua a funzionare: non manda mai una carta su un'entrata).
- Prerequisiti (`do $$`): esistono `public.recurring_expenses.card_id`, `public.agent_card_fund(uuid,uuid)` e `public.agent_add_movement(...)` con la firma a nove parametri (`to_regprocedure`);
  altrimenti `raise exception 'Manca lo script … : lancialo prima di questo.'`.
- `alter table public.expenses drop constraint if exists expenses_carta_solo_spese;` Niente al suo posto: `expenses_carta_o_fondo` resta, e il trigger `expenses_carta_valida`
  (`check_expense_card`, `20261219000000_sezioni_carte.sql:135-165`) controlla già spazio, archiviata, fondo e sezione senza guardare il tipo. Dillo in un commento.
- `recurring_expenses`: togli `recurring_expenses_carta_solo_spese` e metti `recurring_expenses_carta_senza_fondo check (card_id is null or not is_fund)` (con `drop … if exists` prima dell'`add`).
  Il trigger `recurring_expenses_carta_valida` e `handle_expense_card_from_recurring` non guardano il tipo: non si ridefiniscono; commento di una riga.
- `create or replace function public.agent_add_movement(...)`: copia **identica** di quella in `20261222100000_tetto_entrate_agente.sql` (commento sopra la funzione compreso), con questi soli cambi:
  - dentro `if p_card_id is not null then` si toglie il blocco `if p_kind = 'income' then raise exception 'un''entrata non si collega a una carta: lascia vuota la carta'; end if;`
  - `if v_fondo is null then v_carta := p_card_id; else …` diventa
    `if v_fondo is null then v_carta := p_card_id; elsif p_kind = 'income' then raise exception 'questa carta è alimentata da un fondo: un''entrata non ci può arrivare, scegli un''altra carta'; else …` (il ramo `else` resta com'è).
  - commento: «Un'entrata non ha carta.» → un'entrata ha una carta solo se `p_card_id` la indica: non se ne sceglie una da sé, e una carta alimentata da un fondo è un rifiuto.
  Firma, `security definer`, `search_path`, permessi, tetti, doppioni, registro: identici. `revoke`/`grant` e guardia finale copiati da lì.
- Guardia finale aggiuntiva: errore se uno dei due vincoli vecchi esiste ancora o se il nuovo manca.

## Migration 2 — obiettivi di ciò che si mette da parte
Modello da rispecchiare pezzo per pezzo: `supabase/migrations/20261219600000_investimenti_valore.sql`.
- Prerequisito: `cards.market_value` esiste (script `2026-12-19_investimenti-valore`).
- `alter table public.cards add column if not exists goal_amount numeric(12,2) null;` e `goal_on date null`.
- Vincoli (sempre `drop … if exists` + `add`):
  - `cards_obiettivo_solo_risparmio check (goal_amount is null or kind = 'risparmio')`
  - `cards_obiettivo_positivo check (goal_amount is null or (goal_amount > 0 and goal_amount < 10000000000))`, con commento: il massimo scarta anche NaN, che per numeric è maggiore di ogni numero
  - `cards_obiettivo_data_con_importo check (goal_on is null or goal_amount is not null)`: una data senza cifra non dice niente; la cifra senza data sì
  - `cards_obiettivo_data_valida check (goal_on is null or goal_on between '2000-01-01' and '2999-12-31')`
- Funzione trigger `public.handle_card_goal()` (non security definer, `set search_path = public`): se `new.kind <> 'risparmio' and new.kind is distinct from old.kind` azzera le due colonne. Commento sul perché:
  il client già pubblicato converte un salvadanaio in investimento o in carta senza conoscere le colonne, e il vincolo lo bloccherebbe. `revoke all … from public, anon, authenticated`.
  Trigger `cards_obiettivo` before update on public.cards.
- `grant update (goal_amount, goal_on) on public.cards to authenticated;` niente insert. Le policy di `cards` non cambiano: scrive chi può già modificare quella carta.
- Verifica finale come nel modello: anon senza privilegi sulle due colonne, `handle_card_goal()` non eseguibile da authenticated né da anon (`has_function_privilege`). NON copiare il controllo su tutte le
  funzioni di public eseguibili da anon: oggi le otto funzioni dell'agente lo sono di proposito.

## Script di produzione
Prime due righe come `storico/docs/sql/2026-12-22_tetto-entrate-agente_in_produzione-supabase.sql` (leggile), poi la migration riga per riga. Primo script: «da lanciare dopo 2026-12-22_tetto-entrate-agente (già lanciato) e PRIMA
di pubblicare l'app nuova»; secondo: «da lanciare dopo 2026-12-22_entrate-su-carta e PRIMA di pubblicare l'app nuova». Si crea copiando il file finito (`{ printf…; cat … }` perde gli accenti: scrivi le due righe con Write in un file, poi `cat intestazione migration > script`).

## Verifica `verifica-entrate-obiettivi.sql`
Stile di `handoff/25-carta-sulle-ricorrenti/verifica-carta-ricorrenti.sql` (transazione con `rollback` finale, tabella `esiti`, `controllo | esito`, blocchi che scrivono `KO: <errore>`). Senza accenti nel file. Utenti e id finti nuovi (gruppo `0062`). Casi, ciascuno una riga:
entrata con carta di pagamento dello stesso spazio accettata; entrata senza carta accettata; entrata con carta-fondo, di un altro spazio, archiviata, sezione: rifiutate (un caso ciascuna); entrata con `fund_id` ancora rifiutata; ricorrente di entrata con carta accettata e la sua occorrenza eredita la carta; ricorrente di entrata con carta-fondo e con carta di un altro spazio rifiutate; ricorrente `is_fund` con carta rifiutata dal vincolo nuovo; ricorrente di spesa con carta accettata come prima; entrata con carta inserita col ruolo `authenticated` di un membro accettata, e su una carta di uno spazio non suo rifiutata;
obiettivo: cifra e data accettate col ruolo `authenticated` su un salvadanaio; sola cifra accettata; sola data, cifra zero, negativa, NaN, data 0001 e data 3000 rifiutate; obiettivo su carta di pagamento e su investimento rifiutato; un membro non proprietario dello spazio può scriverlo, un estraneo tocca zero righe; anon rifiutato; insert di `goal_amount` con authenticated rifiutato (permesso negato); cambiando il `kind` da risparmio a investimento con un obiettivo l'update passa e le due colonne tornano null; svuotare l'obiettivo passa;
struttura: vincoli vecchi assenti, `recurring_expenses_carta_senza_fondo` presente e convalidato.

## `verifica-api-agente.sql`
Intestazione: aggiungi la migration nuova all'elenco «da lanciare dopo» e ai comandi. Caso 19: `entc` (entrata con carta normale `…c2`) ora è **creata**, con `card_id` = quella carta, `fund_id` null e campo `carta` con id e nome:
spostala in un caso suo `19e`, con descrizione diversa da `Carta prova` (19c conta quella). Aggiungi `19f`: entrata con una carta alimentata da un fondo **attivo** (cerca nel file quale carta la usa la prova della spesa dal fondo; se la chiave `all` non ne ha una usala dove c'è) rifiutata con messaggio `%fondo%` e nessuna riga nata;
una spesa sulla stessa carta-fondo resta accettata se c'è già un caso che lo prova (non duplicarlo). Aggiungi `19g`: entrata con carta di un altro spazio rifiutata con «carta non trovata». Correggi 19b (due rifiuti) e il conteggio di 19d (righe `rifiutata`) di conseguenza. Occhio ai tetti giornalieri della chiave: conta quanti movimenti fanno le altre prove con quella chiave (casi che verificano `restano` o il numero di spese) e non spostarli: se serve usa importi e chiave di un altro gruppo.

## `ApiAgenteTests.cs`
- `[InlineData("20261222200000_entrate_su_carta.sql", "2026-12-22_entrate-su-carta_in_produzione-supabase.sql")]` e la coppia degli obiettivi nelle due theory che hanno già le altre coppie (righe 28 e la theory sulla chiave).
- Un test nuovo accanto a `Il_tetto_delle_entrate_cambia_solo_gli_importi_della_funzione` (riga ~90): `La_carta_sulle_entrate_cambia_solo_il_ramo_della_carta`: fra le righe (senza commenti) di `agent_add_movement` in `20261222100000` e in `20261222200000` le sole righe tolte sono `raise exception 'un''entrata non si collega…'` con il suo `if`/`end if`,
  e le sole aggiunte `elsif p_kind = 'income' then` e il suo `raise`. La funzione locale `Righe` si porta a membro privato statico della classe e si usa in tutti e due.
TEST DI CARATTERIZZAZIONE: le tre voci qui sopra (confrontano file fra loro; le lancia la sessione).

## Prova sul database locale
Contenitore `supabase_db_Eton`, già acceso dalla sessione. Non fermarlo, non azzerarlo, non toccare altri contenitori. Per ogni file:
`docker exec -i supabase_db_Eton psql -U postgres -d postgres -v ON_ERROR_STOP=1 -f - < <path assoluto>`
1. Prima di applicare le migration nuove lancia `verifica-entrate-obiettivi.sql`: riporta quante righe `KO` (attese: i casi nuovi).
2. Ogni **script di produzione** due volte (sono uguali alle migration): nessun errore.
3. `verifica-entrate-obiettivi.sql` e `verifica-api-agente.sql`: zero righe `KO`. Riporta i conteggi `ok`/`KO` ricopiati.
Se nel database locale manca una migration precedente, applica quelle mancanti in ordine di nome e dillo.
Verifica dei `.cs`: solo `mcp__synapse__diagnostics` su `Eton.Tests/ApiAgenteTests.cs` con `root=<worktree>`; niente build né test (li lancia la sessione); `dotnet build|test` in shell è negato da un hook.
