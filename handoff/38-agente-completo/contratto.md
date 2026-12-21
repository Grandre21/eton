# Contratto dell'unità 38: cosa cambia nelle funzioni dell'agente

Base: `supabase/migrations/20261221900000_api_agente.sql`. Ciò che qui non è nominato resta com'è. Tutti gli id sono uuid.

## `agent_add_movement` (permesso `movimenti`)
Parametro nuovo in coda, dopo `p_card_id`: `p_no_card boolean default false` («contanti o altro»). Null vale false.
Per una spesa (`expense`) la carta si decide così:
1. `p_card_id` indicato: come oggi. Insieme a `p_no_card` vero è un rifiuto: «o una carta o p_no_card: non tutti e due».
2. `p_no_card` vero: nessuna carta.
3. altrimenti la carta del budget della categoria salvata che vale nel mese della DATA della spesa (`starts_on` ≤ data, `ends_on`
   null o ≥ primo giorno del mese della data), se è usabile; se no la principale dello spazio, se è usabile; se no nessuna.
   «Usabile» = dello spazio, `kind = 'pagamento'`, non archiviata, non eliminata, senza fondo.
Per un'entrata: con `p_card_id` è un rifiuto come oggi, `p_no_card` non conta nulla, la carta è sempre nessuna.
Le risposte `creata` e `gia_registrata` portano in più il campo `carta`: `{"id", "nome"}` della carta del movimento com'è ora (per una
spesa su carta-fondo, la carta collegata a quel fondo), oppure `null` se non ce n'è una o se il movimento è stato cancellato. Una
risposta `rifiutata` non ha il campo `carta`.

## `agent_create_recurring` (permesso `configurazione`)
Due parametri nuovi in coda, dopo `p_card_id`: `p_every_months integer default 1`, `p_starts_on date default null`.
- `p_every_months`: 1, 2, 3, 6 o 12, le cadenze dell'app; null vale 1; ogni altro valore è rifiutato con «cadenza non valida».
- `p_starts_on`: null vale oggi; da oggi a un anno da oggi, altrimenti rifiuto «data d'inizio non valida». Mai nel passato: i mesi
  passati non si riempiono.
«Già presente» non cambia.

## `agent_create_savings` (nuova, permesso `configurazione`): un salvadanaio dentro una carta
`(p_key text, p_card_id uuid, p_name text, p_opening_balance numeric default 0, p_opening_balance_on date default null)`
- La carta madre: di pagamento, attiva, dello spazio (messaggi di `agent_card_fund`), senza fondo (rifiuto che contiene «fondo»).
- Nome, saldo e data: le stesse regole e gli stessi messaggi di `agent_create_card`.
- `gia_presente`: un salvadanaio attivo (`kind = 'risparmio'`) della stessa carta madre con lo stesso nome, senza badare alle maiuscole.
- Al massimo 20 salvadanai attivi per spazio, come le carte.
- Nasce con `kind = 'risparmio'`, `parent_id` = la madre, non principale, `created_by` = il titolare.

## `agent_create_transfer_rule` (nuova, permesso `configurazione`): un passaggio automatico
`(p_key text, p_from_card_id uuid, p_to_card_id uuid, p_amount numeric, p_mode text default 'fisso', p_cadence text default 'mensile',
p_day_of_month integer default null, p_weekday integer default null, p_interval_weeks integer default 1, p_starts_on date default null,
p_note text default null)`
- Partenza e arrivo: attive, dello spazio, diverse. Id inesistente, di un altro spazio, archiviata o eliminata: un solo messaggio
  («carta di partenza non trovata fra quelle attive…», «carta di arrivo non trovata fra quelle attive…»).
- Un investimento, da una parte o dall'altra, è rifiutato: «i passaggi con un investimento si creano in Eton».
- L'arrivo non può essere una carta con fondo; la partenza sì. Da un salvadanaio si va solo alla sua carta madre.
- `p_amount`: da 0,01 a 10.000, al massimo due decimali. Con `rabbocco` è la cifra a cui riempire l'arrivo.
- `p_mode`: `fisso` o `rabbocco`; null vale `fisso`. `p_cadence`: `mensile` o `settimanale`; null vale `mensile`.
- `mensile`: `p_day_of_month` da 1 a 31 obbligatorio, `p_weekday` null, `p_interval_weeks` 1. `settimanale`: `p_weekday` da 1 (lunedì)
  a 7 (domenica) obbligatorio, `p_day_of_month` null, `p_interval_weeks` 1 o 2. Null in `p_interval_weeks` vale 1. Il resto è rifiutato.
- `p_starts_on`: come in `agent_create_recurring`.
- `p_note`: ripulita con `btrim`, vuota diventa null, al massimo 150 caratteri, senza caratteri di controllo.
- `gia_presente`: un passaggio con le stesse carte, la stessa cadenza, lo stesso giorno e lo stesso `interval_weeks`; importo, modo, nota
  e inizio non contano.

## `agent_context` (permesso `lettura`)
- Ogni voce di `carte` ha in più `carta_madre_id` (null per una carta di pagamento, la madre per un salvadanaio o un investimento).
- Campo nuovo `passaggi`: array, mai null, dei passaggi le cui due carte sono attive, ordinato in modo stabile; ogni voce ha `id`,
  `da_carta_id`, `a_carta_id`, `modo`, `cadenza`, `giorno_mese`, `giorno_settimana`, `ogni_settimane`. Mai l'importo, mai la nota.

## Funzioni d'appoggio
Una nuova: `agent_movement_card(p_expense uuid) returns jsonb`, il valore del campo `carta` qui sopra. Come le altre cinque: non security
definer, nessun client la può eseguire. In tutto: 8 funzioni dell'agente (solo `anon`), 3 della persona (solo `authenticated`), 6 d'appoggio.
