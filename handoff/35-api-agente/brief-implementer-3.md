# Brief 3 — correzioni dopo la revisione

Radice: `G:\Sviluppo\Eton\.unita\35-api-agente`. PROGETTO: nessuno.
File: `supabase/migrations/20261221900000_api_agente.sql`, `docs/sql/2026-12-21_api-agente_in_produzione-supabase.sql` (si rigenera:
le sue due righe di testa di adesso + la migration, con un comando di shell), `handoff/35-api-agente/verifica-api-agente.sql`. Nessun altro.
Nessuna firma pubblica cambia; risposte, messaggi e righe di registro restano gli stessi salvo dove è scritto qui.

## 1. Rifiuti con `raise` dentro un blocco solo (cinque funzioni di scrittura)
In `agent_add_movement` e nelle quattro `agent_create_*`: `v_key := public.agent_key(p_key);` resta fuori; tutto il resto, dal
controllo del permesso all'insert, sta in un blocco `begin … exception when integrity_constraint_violation or raise_exception then
return public.agent_reply(v_key.id, c_azione, 'rifiutata', null, sqlerrm); end;`. Ogni rifiuto dentro il blocco diventa `raise exception
'<stesso messaggio>'` (con `%` e argomento al posto di `format(…)`; un `%` letterale si scrive `%%`). `gia_registrata` e `gia_presente`
restano `return public.agent_reply(…)`; 'creata' resta dopo il blocco. `agent_context` (un solo rifiuto) resta com'è.
Correggi i commenti che dicono il contrario (righe 189-192 e 391-397): un'eccezione che esce dalla funzione annullerebbe la riga di
registro; qui la prende il blocco, che annulla solo il suo interno, e la riga si scrive dopo.

## 2. Una funzione d'appoggio in più: `public.agent_card_fund(p_space uuid, p_card uuid) returns uuid`
plpgsql, stable, non security definer, revocata a public, anon, authenticated come le altre d'appoggio. Cerca la carta attiva dello spazio;
non trovata → `raise exception` col messaggio «carta non trovata…» di oggi; non di pagamento → quello della sezione; restituisce `fund_id`
(null = carta normale). La usano movimento, budget e ricorrente al posto delle tre select in linea; le variabili che non servono più si tolgono. Nel
commento: ripete la regola di `check_expense_card` per dare all'agente un messaggio utile prima del trigger, che resta l'ultima parola.
Va in `v_appoggio` nella guardia finale; aggiorna i conteggi nei commenti («quattro d'appoggio» → cinque).

## 3. Il giorno di Roma
I tre filtri «righe di oggi» (`agent_key`, `agent_remaining_today`, `agent_list_keys`) diventano
`c.created_at >= date_trunc('day', now(), 'Europe/Rome')`: usano l'indice `(key_id, created_at)`.

## 4. Testi fatti di soli a capo o tab
`btrim` toglie solo gli spazi. Descrizione del movimento e della ricorrente, nome della carta, descrizione del budget: si rifiutano i caratteri di
controllo (`~ '[[:cntrl:]]'`, come già fa `agent_create_category`), e il messaggio lo dice («…, senza a capo né caratteri di controllo»).
La descrizione del budget si ripulisce con `btrim` prima del limite, come fa l'app (`Services/BudgetRepository.cs:34`).

## 5. Categoria di un'entrata non trovata
In movimento e ricorrente, se `p_kind = 'income'` il messaggio non deve suggerire `agent_create_category` (crea solo categorie di spesa): «categoria
di entrata non trovata: usane una di quelle di agent_context».

## 6. Commento
In `agent_categories`: l'app mostra le personali prima di «Altro» (`CategorieSpesa.Di`); qui stanno in fondo, perché per l'agente l'ordine non
conta.

## 7. Script di verifica
- La prova dell'entrata usa un importo sopra 500 e viene rifiutata: è un errore della prova, usa un importo sotto il tetto (il tetto vale
  anche per le entrate). Con quella, la 27 torna giusta; controlla i conteggi dopo le aggiunte qui sotto.
- Conteggi delle funzioni d'appoggio (cinque) e totali (quattordici), nei nomi e nei controlli, `agent_card_fund` compresa.
- Prove nuove: descrizione di un movimento, di una ricorrente e di un budget, e nome di una carta, fatti di `E'\n'` o `E'\t'` → rifiutati;
  descrizione del budget salvata ripulita; entrata con categoria inesistente → messaggio senza `agent_create_category`; entrata di 500.01 rifiutata.

## Prova
C'è un Postgres usa e getta con tutto lo schema: `"/c/Program Files/PostgreSQL/18/bin/psql.exe" -h 127.0.0.1 -p 55435 -U postgres -q -v
ON_ERROR_STOP=1 -d eton -1 -f <migration>` due volte, poi lo stesso comando senza `-1` con lo script di verifica (con `PGCLIENTENCODING=UTF8`):
tutte le righe «ok». Solo quel server e quel database. Poi, in fondo:

verifica: `mcp__synapse__diagnostics` sui file toccati, poi `mcp__synapse__build`/`test` (in un worktree con
`root=G:\Sviluppo\Eton\.unita\35-api-agente`); `dotnet build|test` in shell lo nega `hooks/build-via-synapse.ps1`, e solo se il tool
synapse fallisce si rilancia con `SYNAPSE_DOWN=1` davanti (PowerShell: `$env:SYNAPSE_DOWN=1;`), detto nel resoconto. Oggi: 767 verdi.
Non committare.
