# Brief implementer 3 — unità 14: ultime correzioni della review del giro 2

WORKTREE: G:\Sviluppo\Eton\.unita\14-revoca-anon. Lavoro dei giri 1-2 nell'albero, non committato.
PROGETTO: nessun CLAUDE.md di progetto.

## File da toccare (e nient'altro)
1. `Eton.Tests/PrivilegiInsertTests.cs` — solo la costante `PatternNonPertinente` (riga 24).
2. `docs/sql/2026-12-14_revoca-anon_in_produzione-supabase.sql`.

## 1. BH1-2 — il pattern del test accetta solo i default sulle funzioni
Riga 24, oggi:

    @"^(?:(?:grant|revoke)\s+.+?\s+on\s+(?:schema|function|all\s|sequence)|alter\s+default\s+privileges\s)";

diventa:

    @"^(?:(?:grant|revoke)\s+.+?\s+on\s+(?:schema|function|all\s|sequence)|alter\s+default\s+privileges\s.+?\son\s+functions\s)";

(un `alter default privileges ... on tables` torna a sollevare «Statement grant/revoke non riconosciuto»).

## 2. BE2-2 — script di produzione, il grant a service_role fuori dal ciclo
Righe 220-222: togli il ramo `if r.firma = 'public.campi_entro_dimensione(jsonb)' then ... end if;` dal ciclo. Dopo il
blocco `do` dei permessi (dopo `$do$;` della riga 231) e prima della guardia, aggiungi:

    -- campi_entro_dimensione sta dentro il vincolo di collections: serve anche alla chiave amministrativa.
    -- C'è già in produzione (limiti-campi, 2026-12-07): se mancasse, lo script si fermerebbe qui senza cambiare nulla.
    grant execute on function public.campi_entro_dimensione(jsonb) to service_role;

Aggiorna il commento delle righe 174-177 di conseguenza (togli il riferimento a service_role nel gruppo app, o rimanda alla riga nuova).

## 3. BE3-2 — stesso criterio per le due ridefinizioni
Riga 42: `if to_regclass('public.assistant_keys') is not null then` diventa
`if to_regprocedure('public.assistant_add_expense(text,text,numeric,text,text,date)') is not null then`
(la funzione e le sue tabelle nascono dalla stessa migration 11, e così il commento «solo se ci sono» dice il vero).

## Verifica
- `supabase db reset` (deve finire con `Finished supabase db reset`), poi lo script di produzione sul locale due volte:
  `docker exec -i supabase_db_Eton psql -U postgres -d postgres -f - < G:/Sviluppo/Eton/.unita/14-revoca-anon/docs/sql/2026-12-14_revoca-anon_in_produzione-supabase.sql`
  → nessun `ERROR:`, select finale con anon t su una riga sola; poi
  `docker exec -i supabase_db_Eton psql -U postgres -d postgres -c "select has_function_privilege('service_role','public.campi_entro_dimensione(jsonb)','EXECUTE')"` → t.
- Rifai la prova «11-12-13 assenti» con il tuo file `C:\Users\Andre!\.claude\jobs\651d178e\tmp\assenti.sql` del giro 2, aggiornato al corpo nuovo → nessun errore.
- `mcp__synapse__test root=G:/Sviluppo/Eton/.unita/14-revoca-anon` e `mcp__synapse__build root=...`.
- ultimo `supabase db reset`. Non spegnere Docker, non committare, non toccare l'indice di git.

BUDGET DI COMPLESSITÀ: solo queste tre modifiche.
Restituisci `FATTO / DEVIAZIONI / VERIFICA / NOTE` oppure `BLOCKED:`, in VERIFICA le righe stampate.
