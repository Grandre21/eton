UNITÀ: 56 — Entrate registrate dall'agente fino a 10.000 €
CAPO: COORIDNATORE ETON

OBIETTIVO: un agente IA può registrare un'entrata fino a 10.000 €, perché a 500 € resta fuori uno stipendio. Parole dell'utente
(2026-12-22, chat, alla domanda sul tetto delle sole entrate a 10.000 €): «Alza il tetto».

COSA DEVE ESSERE VERO:
- `agent_add_movement` accetta un'entrata (`income`) da 0,01 a 10.000 € e rifiuta 10.000,01; una spesa (`expense`) resta fra 0,01 e
  500 €. Il messaggio di rifiuto dice il massimo giusto per quel tipo, con una cifra leggibile da una persona.
- Tutto il resto della funzione resta identico: permessi della chiave, doppioni, tetto di 30 voci al giorno, registro, carta e budget,
  `security definer`, `search_path`, grant e revoche.
- La migration `20261221900000_api_agente.sql` è GIÀ in produzione: non si modifica. Serve una migration nuova, successiva, che
  ridefinisce la funzione con la stessa firma, e la sua copia
  `docs/sql/2026-12-22_tetto-entrate-agente_in_produzione-supabase.sql` (prima riga: database e connessione, come gli script in
  `storico/docs/sql/`). Rieseguibile senza danni.
- I testi dell'app che nominano i 500 € dicono il vero (almeno `Models/ChiaveAgente.cs`, permesso «movimenti», e le istruzioni da
  copiare per l'agente se nominano un massimo): cerca tutti i punti, e i test che confrontano quei testi o quei limiti con la
  migration leggono la definizione in vigore, non quella vecchia.
- `handoff/35-api-agente/verifica-api-agente.sql`, prova 17: 10.000,01 di entrata rifiutato, 10.000 accettato, spesa 500,01
  rifiutata, spesa 500 accettata; i conteggi che ne dipendono sono aggiornati.

PERIMETRO: `supabase/migrations/` (un file nuovo) · `docs/sql/` (un file nuovo) · `Models/ChiaveAgente.cs` e i file C# o Razor che
nominano il massimo · `Eton.Tests/` · `handoff/35-api-agente/verifica-api-agente.sql` · `handoff/56-tetto-entrate/`. Un file fuori
elenco che serve davvero va dichiarato in `SCOSTAMENTI`.
NON TOCCARE: le migration esistenti, `storico/`, `wwwroot/`, `Program.cs`, `handoff/PIANO.md`, `handoff/CODA.md`,
`docs/sql/2026-12-14_chiave-assistente…` (non si lancia né si consegna mai). Nessuna dipendenza. Nessuna scrittura né lettura di dati
sul database di produzione: lo script lo lancia l'utente. Nessuna chiave vera. Nessun push.

STATO: unità 30-55 unite e pubblicate, 1058 test verdi. Lavori nella cartella principale, su `main`: committi lì, solo i tuoi file.

PROVA SUL DATABASE: Supabase locale, con Docker, che ora è spento. I suoi file rimasti lo fanno chiudere in errore: l'utente ha
ricevuto dal capo i comandi per toglierli. Prima di avviarlo controlla che `%LOCALAPPDATA%\Docker\run` non contenga `dockerInference`;
se c'è ancora, non avviarlo e non rimuoverlo tu: finisci tutto il resto e chiudi con `ASPETTA L'UTENTE`. `wsl` ti è vietato, e mai
«Reset to factory defaults» (cancella i database locali). A prove finite spegni il Supabase locale di Eton e poi Docker con
`docker desktop stop`. Lancia la verifica due volte con lo script di produzione applicato due volte; se un comando è lento, dividilo.

GATE: `mcp__synapse__test` verde, e la verifica SQL sul Supabase locale con zero KO. La build la lancia solo la tua sessione, non
gli implementer.
BUDGET: 150 k tok_eq
RESOCONTO IN: G:\Sviluppo\Eton\handoff\56-tetto-entrate\resoconto.md
PARTI COMUNI: prima di cominciare, e di nuovo dopo ogni compaction, leggi per intero con Read
C:\Users\Andre!\.claude\architettura-sessioni\cartella-unita.md. La sua sezione «Le parti comuni del
mandato» — la domanda al capo, il lavoro nuovo, la forma del resoconto — vale come scritta in
questo mandato, e non è facoltativa.
