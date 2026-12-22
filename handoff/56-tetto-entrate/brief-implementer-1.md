# Brief 1 — tetto di 10.000 € per le sole entrate dell'agente

PROGETTO: nessun CLAUDE.md di progetto; convenzioni: quelle dei file omologhi citati qui.
Lavori in `G:\Sviluppo\Eton`, su `main`. Non compili e non lanci test: li lancia la sessione (regola del mandato). Puoi usare
`mcp__synapse__diagnostics`. Nessun commit. Commenti in italiano, brevi, sul perché.

## Giro A (solo test) — ti fermi alla fine del giro A e lo dici; il giro B parte quando la sessione te lo scrive

File: `Eton.Tests/MigrationAgente.cs` (nuovo), `Eton.Tests/ApiAgenteTests.cs`, `Eton.Tests/IstruzioniAgenteTests.cs`,
`Eton.Tests/ChiaveAgenteTests.cs`.

1. `internal static class MigrationAgente`, l'unico tipo nuovo ammesso, con:
   - `Leggi(params string[] percorso)`: quella identica che oggi è copiata nelle tre classi; le tre copie si tolgono e usano questa.
     Le copie di altre classi di test non si toccano.
   - `SenzaCommenti(string)`: idem, tolta dalle due classi che la hanno.
   - `Tutte()`: i testi delle migration con nome >= `20261221900000_api_agente.sql` in ordine ordinale di nome, uniti da un a capo.
   - `InVigore(string funzione)`: il testo dell'ULTIMA definizione `create or replace function public.<funzione>` … fino a `$$;`
     dentro `Tutte()` (Regex, Singleline|IgnoreCase, `\s*\(` dopo il nome, `Matches(...)[^1]`); `Assert.NotEmpty` con messaggio se manca.
     Questo è il punto dell'intero giro: una funzione ridefinita da una migration successiva si legge lì.
   - `Script(string nome)`: lo script di produzione, cercato in `docs/sql` e, se lì non c'è, in `storico/docs/sql` (dopo il lancio lo
     script viene archiviato lì: oggi due test sono rossi per questo).
2. Le tre classi leggono da lì: categorie, parametri, cadenze, `c_massimo_chiavi` da `InVigore(...)`; `ConcesseA` da
   `Tutte()` con `.Distinct()`; il vincolo dei permessi da `Tutte()`, ultima occorrenza. Una `ConcesseA` sola, in `MigrationAgente`.
3. `Lo_script_di_produzione_e_la_migration_con_due_righe_in_testa` e `Ne_la_migration_ne_lo_script_di_produzione_contengono_una_chiave`
   diventano `[Theory]` su due coppie migration/script: quella del 21/12 e
   `20261222100000_tetto_entrate_agente.sql` / `2026-12-22_tetto-entrate-agente_in_produzione-supabase.sql`.
4. TEST NUOVO: `ChiaveAgenteTests.I_massimi_scritti_nel_permesso_movimenti_sono_quelli_della_funzione` — da
   `InVigore("agent_add_movement")` legge le costanti `c_spesa_max` e `c_entrata_max` (numeric, `:= <n>`), e pretende che la
   `Spiegazione` del permesso `movimenti` contenga `{spesa} €` e `{entrata} €`, coi numeri formattati `N0` in `it-IT`; pretende
   anche che valgano 500 e 10000.
5. TEST NUOVO: `ApiAgenteTests.Il_tetto_delle_entrate_cambia_solo_gli_importi_della_funzione` — confronta la definizione di
   `agent_add_movement` nella migration del 21/12 con quella in vigore: tolti i commenti, gli spazi ai bordi e le righe vuote, le righe
   diverse (tolte e aggiunte) devono contenere tutte una fra `c_importo_max`, `c_spesa_max`, `c_entrata_max`, `v_max`. Deve essercene
   almeno una. Presidia «tutto il resto resta identico».

6. TEST NUOVO: `IstruzioniAgenteTests.I_massimi_scritti_per_i_movimenti_sono_quelli_della_funzione` — nella sezione
   `### `agent_add_movement`` di `wwwroot/agente/istruzioni.md`: la frase della spesa porta `a {c_spesa_max} euro` e quella dell'entrata
   `a {c_entrata_max} euro` (cifre senza punto delle migliaia, come nel resto del file), coi valori letti da `InVigore`.

Righe attese in uscita: per i due test nuovi la riga `test rosso` la ricava la sessione dal suo lancio.

## Giro B (produzione)

1. `supabase/migrations/20261222100000_tetto_entrate_agente.sql` (nuovo, UTF-8, LF, a capo finale). Testata come quella di
   `20261221900000_api_agente.sql:1-27` ma corta: che cosa fa (l'agente registra un'entrata fino a 10.000 €, a 500 € resta fuori uno
   stipendio; le spese restano a 500 €), che ridefinisce solo `agent_add_movement` con la stessa firma, che è rieseguibile, che
   dipende da `20261221900000_api_agente.sql`, e che rilanciare DOPO questo lo script del 21/12 riporta le entrate a 500 €: in quel
   caso va rilanciato anche questo.
   - Blocco prerequisiti nello stile di `:35-62`: se `to_regprocedure('public.agent_add_movement(text,text,text,numeric,text,text,date,uuid,boolean)')`
     è null, `raise exception 'Manca lo script dell''API per l''agente (2026-12-21_api-agente): lancialo prima di questo.'`.
   - La funzione: copia ESATTA di `:557-702` (commento, corpo, `revoke`, `grant`), con queste sole differenze:
     - al posto di `c_importo_max constant numeric := 500;` → `c_spesa_max   constant numeric := 500;` e
       `c_entrata_max constant numeric := 10000;`, e fra le variabili
       `v_max         numeric := case when p_kind = 'income' then c_entrata_max else c_spesa_max end;`
     - controllo e messaggio usano `v_max`; nel messaggio la cifra è leggibile (`500`, `10.000`):
       `replace(to_char(v_max, 'FM999,999'), ',', '.')` (la virgola del formato è letterale, non dipende dalla lingua del server).
       Il testo del messaggio resta quello.
     - il commento sopra il controllo dice «Da 0,01 al massimo del tipo (v_max)…», il resto uguale.
   - Guardia finale in un `do`: `anon` esegue la funzione, `authenticated` no; altrimenti `raise exception`. Stile di `:1346-1353`.
2. `docs/sql/2026-12-22_tetto-entrate-agente_in_produzione-supabase.sql` (nuovo): due righe di testa e poi la migration identica byte
   per byte. Righe: `-- database: produzione (Supabase), da incollare nel SQL Editor di Supabase; da lanciare dopo 2026-12-21_api-agente (già lanciato)`
   e `-- copia di supabase/migrations/20261222100000_tetto_entrate_agente.sql del 2026-12-22`.
3. `Models/ChiaveAgente.cs:44`: `"Aggiunge spese fino a 500 € l'una ed entrate fino a 10.000 € l'una, in tutto al più 30 al giorno, e per ogni spesa sa il nome della carta usata. Non può modificare né cancellare niente."`
4. `handoff/35-api-agente/verifica-api-agente.sql` (ASCII, senza accenti):
   - testata `:1` e `:5-8`: si lancia dopo tutte e due le migration; i comandi comprendono la nuova, due volte, dopo quella vecchia.
   - prova 17 (`:804-847`): `entalto` diventa 10000.01; si aggiunge un'entrata di 10000 accettata (request_id `imp-diecimila`,
     categoria `Stipendio`); `entrata` di 500.01 non è più fra i rifiuti. I rifiuti restano otto. 17a controlla anche i messaggi:
     `alto` contiene `fra 0,01 e 500 euro`, `entalto` contiene `fra 0,01 e 10.000 euro`. 17b: spesa 500 ed entrata 10000 accettate, coi
     loro importi e kind, e sono le uniche due righe «Importo prova». Commenti e descrizioni aggiornati.
   - prova 27 (`:1350-1371`): i movimenti creati dalla chiave all passano da 12 a 13 (6 + 2 + 3 + 2), rimasti 17; testi compresi.
   - cerca se altri conteggi dipendono dai movimenti creati con la chiave all, e se sì aggiornali e dillo.

5. `wwwroot/agente/istruzioni.md:83`, sola riga ammessa in `wwwroot/` (sì del capo, 2026-12-22): «Permesso `movimenti`. Registra una
   spesa (`expense`), da 0,01 a 500 euro, o un'entrata (`income`), da 0,01 a 10000 euro. In tutto al massimo 30 al giorno.» (una riga sola)

NON TOCCARE: migration esistenti, `storico/`, il resto di `wwwroot/`, `Program.cs`, `handoff/PIANO.md`, `handoff/CODA.md`, gli altri file di `docs/sql/`.
BUDGET DI COMPLESSITÀ: un solo tipo nuovo (`MigrationAgente`); nessun'altra astrazione; niente helper con un solo uso.
verifica: `mcp__synapse__diagnostics` sui file toccati; build e test li lancia la sessione con `mcp__synapse__test`.
