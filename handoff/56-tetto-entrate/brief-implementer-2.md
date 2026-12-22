# Brief 2 — correzioni dopo la revisione

PROGETTO: nessun CLAUDE.md di progetto. Nessun test nuovo, nessun tipo nuovo, comportamento dei test invariato.

1. BE1 — `MigrationAgente.Parametri(string funzione)`: estrae i nomi dei parametri dalla firma in vigore; la usano
   `ApiAgenteTests` (~:65-71) e `IstruzioniAgenteTests` (~:40-46) al posto delle due copie identiche.
2. BE2 — `ApiAgenteTests.Il_tetto_delle_entrate_cambia_solo_gli_importi_della_funzione` confronta le due migration per nome
   (`20261221900000_api_agente.sql` e `20261222100000_tetto_entrate_agente.sql`), non più `InVigore`: una ridefinizione futura non deve
   farlo diventare rosso. `Righe` prende il nome della migration.
3. CO1 — `MigrationAgente.Prima` diventa `public` e il punto 2 la usa al posto del letterale. Gli `InlineData` restano com'erano.
4. BE3 — `ChiaveAgenteTests.I_massimi_scritti_nel_permesso_movimenti_sono_quelli_della_funzione`: restano i due `Assert.Equal` su 500 e
   10000, e si cercano le stringhe `500 €` e `10.000 €`; via la formattazione e `using System.Globalization`.
   Attenzione: `500 €` si cerca come `fino a 500 €` e `10.000 €` come `fino a 10.000 €`.
5. BE4 — `MigrationAgente.Trova` esce col `return` dentro il ciclo, senza variabile di stato.
6. Prima riga di `docs/sql/2026-12-22_tetto-entrate-agente_in_produzione-supabase.sql`: in fondo si aggiunge
   ` e PRIMA di pubblicare l'app nuova`. Il resto del file resta identico alla migration.

Nient'altro. verifica: `mcp__synapse__diagnostics` sui file toccati; build e test li lancia la sessione.
