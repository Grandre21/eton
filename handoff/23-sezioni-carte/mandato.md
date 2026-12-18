Sei la sessione Esecutore del progetto Eton. Lavori con l'utente presente.

UNITÀ: 23 — Sezioni sotto una carta: salvadanai e investimenti
CAPO: local_60dd27d5-940a-47dc-9bd1-5ab5e7cc403c

OBIETTIVO: una carta di pagamento può avere sezioni, salvadanai e investimenti, alimentate dai trasferimenti che già
esistono. In «Carte e budget» la scheda di una carta mostra «Disponibile» (il suo saldo) e «Messo da parte» (la somma
delle sue sezioni, divisa in Salvadanai e Investimenti), con le sezioni elencate sotto; per gli investimenti il saldo
si chiama «versato», perché non è il valore di borsa. Da «Nuova carta» si crea una sezione scegliendo tipo e carta madre.

DECISIONI GIÀ PRESE (fonte: `handoff/PIANO.md`, DECISIONI del 2026-12-19, e il parere di tech-advisor lì citato):
- su `cards` due colonne nuove nella stessa migration: `kind` (pagamento, risparmio, investimento; default pagamento) e
  `parent_id` (la carta madre). Un solo livello: la madre è una carta di pagamento dello stesso spazio, non archiviata,
  senza fondo. Una sezione non è mai principale, non ha fondo, non accetta spese (`expenses.card_id` su una sezione è
  rifiutato dal database). Il grant di update del client copre anche le colonne nuove, così una carta già esistente si
  può agganciare a una madre.
- i movimenti fra madre e sezione sono trasferimenti (`card_transfers`): non contano nel mese. Nessun cambio a come si
  conta il mese o il budget (lo fa l'unità 26).
- le carte-fondo di oggi (Satispay, Hype) restano come sono: le converte l'unità 26. Una sezione non può avere per madre
  un fondo.
- le scelte di testo e di disposizione che il mandato non fissa le prendi tu e le scrivi in `DA RATIFICARE`; la guida
  visiva è `docs/direzione-visiva-area-spese.md` con `docs/direzione-visiva.md`.

PERIMETRO: `Models/Card.cs` · `Services/CalcoliCarte.cs` · `Services/CarteRepository.cs` · `Pages/Budget.razor` e il suo
`.razor.css` · i componenti della scheda carta e del modulo «Nuova carta» che quelle pagine usano · `Services/LimitiCampi.cs`
se serve · test in `Eton.Tests/` · una migration nuova in `supabase/migrations/` · `docs/sql/2026-12-19_sezioni-carte_in_produzione-supabase.sql`
(copia della migration, prima riga: database di produzione, SQL Editor di Supabase) · `handoff/23-sezioni-carte/`.
NON TOCCARE: `Services/CalcoliSpese.cs`, `Services/CalcoliBudget.cs`, `Services/CalcoliFondo.cs`, le migration già
esistenti, `handoff/PIANO.md`, `handoff/CODA.md`, `docs/sql/2026-12-14_chiave-assistente…`. Non scrivere nel database di
produzione e non chiedere all'utente di lanciare nulla: lo script lo consegna il coordinatore.

GATE: `mcp__synapse__test` verde (oggi 641, più i nuovi); la migration applicata due volte al Supabase locale (Docker si
accende con `docker desktop start` e si spegne a fine prova con `docker desktop stop`; contenitore `supabase_db_Eton`;
se Docker torna l'errore «dockerInference», chiudi Docker, cancella `%LOCALAPPDATA%\Docker\run\dockerInference` e
riprova) e uno script di verifica in `handoff/23-sezioni-carte/` coi rifiuti attesi (spesa su una sezione, sezione
principale, madre di un altro spazio, madre-sezione, madre-fondo), tutte le righe «ok». §7 alla sessione con l'utente:
l'app locale punta al Supabase di produzione, quindi niente prova nel browser che scriva dati; scrivi i punti da provare
in `SCOSTAMENTI` come NON VERIFICABILE.
RESOCONTO IN: G:\Sviluppo\Eton\handoff\23-sezioni-carte\resoconto.md
PARTI COMUNI: leggi per intero con Read C:\Users\Andre!\.claude\architettura-sessioni\cartella-unita.md, sezione «Le
parti comuni del mandato».

Chiudi chat e resoconto con `COMPLETATO <hash>` o `ASPETTA L'UTENTE: <cosa>`, e manda la stessa riga con SendMessage al
`CAPO:`.
