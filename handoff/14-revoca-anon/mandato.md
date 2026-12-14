Sei la sessione Esecutore del progetto Eton. Lavori di notte senza l'utente (/autonomo fino alle 01:00 del 2026-12-15): non gli parli; un dubbio che il mandato non scioglie va al capo (domanda al capo), una scelta reversibile la prendi tu e la scrivi in DA RATIFICARE.

UNITÀ: 14 — Il ruolo pubblico non esegue più le funzioni vecchie

OBIETTIVO: l'unità 11 (resoconto `handoff/11-accesso-assistente/resoconto.md`, FUORI SCOPE) ha trovato che il ruolo
pubblico (anon) può eseguire 15 funzioni già esistenti dello schema public, perché Supabase concede l'esecuzione per
default e le migration vecchie non la revocano. L'utente ha chiesto il 2026-12-07 di «rimanere al 100% sicuro».
- Una migration nuova che revoca l'esecuzione a PUBLIC e ad anon su ogni funzione di public che anon non deve
  chiamare, e la riconcede solo ai ruoli che servono (authenticated dove l'app la chiama, nessuno per le funzioni
  trigger). `assistant_add_expense` resta eseguibile da anon, ed è l'unica.
- Imposta anche il default per le funzioni future, se Supabase lo consente senza toccare le sue funzioni interne:
  altrimenti scrivi perché no.
- Nella funzione dell'assistente valida descrizione e categoria prima dell'insert, così un rifiuto non riporta la
  riga rifiutata (residuo di threat-hunter nel resoconto 11).
- Una sezione di verifica (`supabase/verifica-*.sql`) che elenca con `has_function_privilege` ogni funzione di public e
  prova che anon ne esegue una sola; i test dell'app e le verifiche esistenti restano verdi sul Supabase locale.
- Fai passare da `threat-hunter` anche le migration delle unità 12 (`*_categorie_personali.sql`, una sua correzione non
  è ripassata dai revisori) e 13 (quella del fondo), senza modificarle: un rilievo fondato si corregge nella tua
  migration nuova, non in quelle.
- Lo script per la produzione va in `docs/sql/` col nome della regola globale; lo lancia l'utente nel SQL Editor.

PERIMETRO: `supabase/migrations/` (una migration nuova) · `supabase/verifica-*.sql` · `docs/sql/` ·
`docs/superpowers/specs/2026-11-12-analisi-sicurezza.md` · `handoff/14-revoca-anon/`.
NON TOCCARE: file C#, pagine, le migration esistenti, `handoff/PIANO.md`, `handoff/CODA.md`.

CAPO: ETON COORD 01
CONTRATTI: firma da non cambiare (dalla migration `20261214000000_accesso_assistente.sql`, riga 85):
`create or replace function public.assistant_add_expense(p_key text, p_request_id text, p_amount numeric, p_description text, p_category text, p_spent_on date default null) returns jsonb`
STATO: main dopo le unità 10-13. Docker Desktop è già acceso dal capo: usa il Supabase locale e non spegnere Docker.
GATE: `mcp__synapse__build` e `mcp__synapse__test` verdi; `supabase db reset` e tutti gli script `supabase/verifica-*.sql`
con gli esiti attesi; `threat-hunter` sulla migration. Niente §7. | BUDGET: 4 M tok_eq
RESOCONTO IN: G:\Sviluppo\Eton\.unita\14-revoca-anon\handoff\14-revoca-anon\resoconto.md
PARTI COMUNI: prima di cominciare, e di nuovo dopo ogni compaction, leggi per intero con Read
C:\Users\Andre!\.claude\architettura-sessioni\cartella-unita.md. La sua sezione «Le parti comuni del
mandato» — la domanda al capo, il lavoro nuovo, la forma del resoconto — vale come scritta in
questo mandato, e non è facoltativa.
