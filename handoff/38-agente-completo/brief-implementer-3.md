# Brief 3 — correzioni della revisione

Radice: `G:\Sviluppo\Eton\.unita\38-agente-completo`. PROGETTO: nessuno (convenzioni: quelle dei file stessi).
Nessun comportamento cambia: una ricerca più semplice, un commento, quattro frasi. Nessun altro file, nessuna funzione nuova, nessun test nuovo.

## `supabase/migrations/20261221900000_api_agente.sql`
1. `agent_add_movement`, ramo `elsif p_kind = 'expense' and not coalesce(p_no_card, false)` (:665-677): la sottoquery con `order by … limit 1` diventa un
   join diretto, perché `category_budgets_no_overlap` (20261120000000:62) ammette un solo budget per categoria e mese. Commento e query:

       -- Il budget della categoria nel mese della data (al più uno: category_budgets_no_overlap); la sua carta, se è usabile, altrimenti la principale.
       select c.id into v_carta
         from public.category_budgets b
         join public.cards c on c.id = b.card_id
        where b.space_id = v_key.space_id and b.category = v_cat
          and b.starts_on <= v_data
          and (b.ends_on is null or b.ends_on >= date_trunc('month', v_data::timestamp)::date)
          and c.space_id = v_key.space_id and c.kind = 'pagamento'
          and not c.archived and c.deleted_at is null and c.fund_id is null;

   La seconda ricerca, sulla principale, non cambia.
2. Commento dei prerequisiti (:32): dica la catena per intero. Lo script dell'eliminazione delle carte richiede quello del valore degli
   investimenti, che richiede gli spiccioli, che richiedono le sezioni e i passaggi ogni due settimane. Nessun controllo nuovo nel blocco `do`.

## `docs/sql/2026-12-21_api-agente_in_produzione-supabase.sql`
A migration finita si rifà con un comando di shell: le sue due righe di testa attuali più la migration identica. Verifica con `diff` dalla riga 3.

## `wwwroot/agente/istruzioni.md`
3. Sezione `agent_create_card`: «La prima carta che crei diventa la principale.» → «La prima carta del mio spazio diventa la principale; se ce n'è già una,
   resta quella.» Passo 5 di «Prima configurazione»: «carte (per prima la più usata: diventa la principale)» → «carte (per prima la più usata: diventa la
   principale, se non ce n'è già una)».
4. Sezione `agent_create_transfer_rule`: «da una carta o da un salvadanaio a un'altra carta» → «da una carta o da un salvadanaio a un'altra carta o a un
   salvadanaio».
5. `p_starts_on` di `agent_create_recurring` e di `agent_create_transfer_rule`: aggiungi in fondo «Se il giorno cade oggi, la prima volta è oggi: se quella di
   oggi l'ho già fatta, parti da domani.»

UTF-8 senza BOM, fine riga come nei file. Non compilare e non lanciare test né database: lo fa la sessione.
Consegna: `FATTO / DEVIAZIONI / VERIFICA / NOTE`.
