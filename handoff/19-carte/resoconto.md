UNITÀ: 19 — ESITO: FATTO

TOCCATI:
- supabase/migrations/20261218000000_carte.sql → +347/−0 (nuovo)
- Models/Card.cs → +36/−0 (nuovo)
- Models/CardTransfer.cs → +26/−0 (nuovo)
- Models/Expense.cs → +5/−0
- Services/CalcoliCarte.cs → +115/−0 (nuovo)
- Services/CarteRepository.cs → +160/−0 (nuovo)
- Services/ExpenseRepository.cs → +48/−12
- Services/TabellaSpese.cs → +1/−1
- Program.cs → +1/−0
- Eton.Tests/CalcoliCarteTests.cs → +225/−0 (nuovo)
- Eton.Tests/CarteSchemaTests.cs → +40/−0 (nuovo)
- handoff/19-carte/verifica-carte.sql → +166/−0 (nuovo)
- handoff/19-carte/brief-implementer-1.md, -2.md, -3.md → +145, +208, +96 (nuovi)
- .synapse/memory/pitfall/salvaasync-a-7-argomenti-non-tocca-card--b0abe82e.md, trigger-before-update-su-cards-non-rimet-ecad02db.md → +13, +13 (nuovi)

REVIEW:
review: 1 — migration delle carte (brief-implementer-1.md)
  bug-hunter      RILIEVI: 1
  conformity      RILIEVI: 2
                  NON VERIFICABILE — per live-testing: l'esecuzione reale della migration e dello script (Docker spento nel brief). In particolare il comportamento di `has_function_privilege('authenticated', <text>, 'EXECUTE')` nel blocco finale e il fatto che la `union all` con `order by 1` in verifica-carte.sql restituisca solo righe `ok`.
  threat-hunter   RILIEVI: 0
  backend-expert  RILIEVI: 2
  checker         VERDETTI: fondati 1 · infondati 0 · fuori scope 2 · non verificabili 0
  (misura: `.../migrations/20261218000000_carte.sql | 334 +++` · `1 file changed, 334 insertions(+)` · `create mode 100644 supabase/migrations/20261218000000_carte.sql`; `nul => handoff/19-carte/verifica-carte.sql | 138 +++` · `1 file changed, 138 insertions(+)`)
review: 2 — modelli, calcolo, repository, test (brief-implementer-2.md)
  test rosso      CalcoliCarteTests.cs: Eton.Tests/CalcoliCarteTests.cs:12:20  error CS0246: The type or namespace name 'Card' could not be found (are you missing a using directive or an assembly reference?) [Eton.Tests]
  test rosso      CarteSchemaTests.cs: Eton.Tests/CarteSchemaTests.cs:22:24  error CS0246: The type or namespace name 'Card' could not be found (are you missing a using directive or an assembly reference?) [Eton.Tests]
  bug-hunter      RILIEVI: 1
  conformity      RILIEVI: 0
  threat-hunter   RILIEVI: 0
  backend-expert  RILIEVI: 4
  checker         VERDETTI: fondati 1 · infondati 0 · fuori scope 0 · non verificabili 0
  (misura: `10 files changed, 643 insertions(+), 13 deletions(-)` · 6 create mode · 11 dichiarazioni/endpoint)
review: 3 — correzioni dopo la review (brief-implementer-3.md)
  test rosso      Il_fondo_con_spese_prima_della_prima_ricarica_ha_saldo_negativo: Eton.Tests/CalcoliCarteTests.cs:183  Assert.Equal() Failure: Values differ Expected: -12 Actual:   0
  bug-hunter      RILIEVI: 1
  conformity      RILIEVI: 0
  threat-hunter   RILIEVI: 0
  backend-expert  RILIEVI: 1
  checker         VERDETTI: risolti 9 · non risolti 0 · non verificabili 0
                  ROSSO: confermati 3 · non confermati 0 · non verificabili 0
  checker         VERDETTI: fondati 0 · infondati 1 · fuori scope 0 · non verificabili 0
  (misura dalla base `e11f2dce3c738b7d9c4d6f1fe36b277b8c98c1d7`: `5 files changed, 113 insertions(+), 57 deletions(-)` · 1 dichiarazione/endpoint; il primo checker del giro 3 è quello sulle correzioni e sui tre rossi, compresi i due del giro 2)
  ui-critic       non lanciato — tabella §7 riga 1 — 12 files changed, 1170 insertions(+), 13 deletions(-) — AA: contrasto e nomi non misurati
  live-testing    non lanciato — il diff non tocca l'interfaccia (nessun file in Pages/, Shared/, Layout/, wwwroot/)

CONTRATTI (per l'unità 21; firme reali):
- Models/Card.cs:10-11 `[Table("cards")] public class Card : BaseModel` — Id, SpaceId, CreatedBy (Guid?), Name, OpeningBalance, OpeningBalanceOn, IsPrimary (ignoreOnInsert), Archived (ignoreOnInsert), FundId (Guid?, solo in creazione), Version, CreatedAt, UpdatedAt (Card.cs:17-35)
- Models/CardTransfer.cs:8-9 `[Table("card_transfers")] public class CardTransfer : BaseModel` — Id, SpaceId, FromCardId (Guid?, null = da fuori), ToCardId, Amount, TransferredOn, Note (string?), CreatedBy (Guid?), CreatedAt (CardTransfer.cs:15-25)
- Models/Expense.cs:49 `[Column("card_id")] public Guid? CardId { get; set; }`
- Services/CalcoliCarte.cs:7 `public sealed record DatiCarte(IReadOnlyList<Card> Carte, IReadOnlyList<RecurringExpense> Regole, IReadOnlyList<CardTransfer> Trasferimenti, IReadOnlyList<Expense> Spese)`
- Services/CalcoliCarte.cs:10 `public enum TipoMovimentoCarta { Spesa, Ricarica, TrasferimentoEntrata, TrasferimentoUscita }`
- Services/CalcoliCarte.cs:13 `public sealed record MovimentoCarta(Guid Id, DateTime Data, decimal Importo, TipoMovimentoCarta Tipo, Guid? Chi, string Descrizione)` (Importo con segno: + entra, − esce)
- Services/CalcoliCarte.cs:16-21 `public sealed record VoceCarta(Card? Carta, RecurringExpense? Fondo, decimal Saldo)` con `Chiave`, `Nome`, `Principale`, `Archiviata` calcolate
- Services/CalcoliCarte.cs:24 `public sealed record TotalePersona(Guid? Chi, decimal Entrate, decimal Uscite) { public decimal Netto => Entrate - Uscite; }`
- Services/CalcoliCarte.cs:39 `public static IReadOnlyList<VoceCarta> Elenco(Guid spazioId, DatiCarte dati, bool conArchiviate = false)`
- Services/CalcoliCarte.cs:63 `public static VoceCarta? Principale(IReadOnlyList<VoceCarta> elenco)`
- Services/CalcoliCarte.cs:68 `public static IReadOnlyList<MovimentoCarta> Movimenti(VoceCarta voce, DatiCarte dati)`
- Services/CalcoliCarte.cs:72 `public static IReadOnlyList<TotalePersona> PerPersona(IEnumerable<MovimentoCarta> movimenti)`
- Services/CarteRepository.cs:14 `public CarteRepository(SupabaseService supabase, ExpenseRepository spese, RecurringExpenseRepository ricorrenti)` (registrato singleton, Program.cs:25)
- Services/CarteRepository.cs:22 `public async Task<IReadOnlyList<Card>> ElencaAsync(Guid spazioId)`
- Services/CarteRepository.cs:30 `public async Task<Card?> LeggiAsync(Guid cartaId)`
- Services/CarteRepository.cs:38 `public async Task<Card> CreaAsync(Guid spazioId, Guid autore, string nome, decimal saldoIniziale, DateTime dataSaldo, Guid? fondo = null)`
- Services/CarteRepository.cs:52 `public async Task<RisultatoSalvataggio<Card>> RinominaAsync(Guid cartaId, int versioneLetta, string nome)`
- Services/CarteRepository.cs:62 `public async Task<RisultatoSalvataggio<Card>> ArchiviaAsync(Guid cartaId, int versioneLetta, bool archiviata)`
- Services/CarteRepository.cs:73 `public async Task<bool> ScegliPrincipaleAsync(Guid spazioId, Guid? cartaId)` (null = nessuna principale)
- Services/CarteRepository.cs:103 `public async Task<IReadOnlyList<CardTransfer>> TrasferimentiAsync(Guid spazioId)`
- Services/CarteRepository.cs:115 `public async Task<CardTransfer> TrasferisciAsync(Guid spazioId, Guid autore, Guid? daCarta, Guid aCarta, decimal importo, DateTime data, string? nota)`
- Services/CarteRepository.cs:132 `public async Task<bool> AnnullaTrasferimentoAsync(Guid trasferimentoId)`
- Services/CarteRepository.cs:146 `public async Task<DatiCarte> LeggiDatiAsync(Guid spazioId)`
- Services/ExpenseRepository.cs:154 `public async Task<IReadOnlyList<Expense>> SpeseDelleCarteAsync(Guid spazioId, IReadOnlyCollection<Guid> carte)`
- Services/ExpenseRepository.cs:274 `public async Task<Expense> CreaAsync(Guid spazioId, Guid pagante, decimal importo, string descrizione, string categoria, DateTime data, string tipo, Guid? fondo, Guid? carta = null)`
- Services/ExpenseRepository.cs:328 `public Task<RisultatoSalvataggio<Expense>> SalvaAsync(Guid speseId, int versioneLetta, decimal importo, string descrizione, string categoria, DateTime data, Guid? fondo)` — NON tocca card_id, salvo con un fondo (allora lo azzera)
- Services/ExpenseRepository.cs:335 `public Task<RisultatoSalvataggio<Expense>> SalvaAsync(Guid speseId, int versioneLetta, decimal importo, string descrizione, string categoria, DateTime data, Guid? fondo, Guid? carta)` — scrive sempre fondo e carta (null toglie); ArgumentException se entrambi
- Database: tabelle `cards`, `card_transfers`, colonna `expenses.card_id`; vincoli tradotti in futuro da LimitiCampi: `cards_name_forma`, `cards_name_lunghezza` (40), `card_transfers_note_lunghezza` (200); errcode 23503 dai trigger `cards_fondo_valido`, `card_transfers_carte_valide`, `expenses_carta_valida`; 23505 su `cards_principale_uq` se due membri scelgono la principale insieme.

ADJUDICA:
- bug-hunter BH1-1: fondato → corretto — handle_card_update rimetteva a old created_by e fund_id e annullava il set null delle FK — `new.fund_id            := old.fund_id;`
  verificato: risolto — supabase/migrations/20261218000000_carte.sql:71-74
- conformity CO1-1: fondato → corretto — il checker lo dà fuori scope perché la forma inline la imponeva il mio brief; l'errore era del brief, e il file è nel perimetro — `name                text not null check (length(btrim(name)) between 1 and 40),`
  verificato: risolto — supabase/migrations/20261218000000_carte.sql:47-50 e :151
- conformity CO2-1: fondato → corretto — stesso motivo, caratteri non ASCII imposti in parte dal brief — `-- database: Supabase locale (postgres, porta 54322 o quella configurata) — da lanciare dopo ...`
  verificato: risolto — handoff/19-carte/verifica-carte.sql (intero file)
- backend-expert BE1-1: fondato → corretto — check_card_fund con ramo UPDATE e controllo sulle spese irraggiungibili, contraddizione nata nel mio brief — `and (tg_op = 'INSERT' or new.fund_id is distinct from old.fund_id) then`
  verificato: risolto — supabase/migrations/20261218000000_carte.sql:109,125
- backend-expert BE2-1: fondato → corretto — predicato anon della verifica diverso dalla guardia — `and p.proname <> 'assistant_add_expense')`
  verificato: risolto — handoff/19-carte/verifica-carte.sql:85
- bug-hunter BH1-2: fondato → corretto — ScegliPrincipaleAsync toglieva la principale prima di sapere se la nuova era valida — `await altre.Set(c => c.IsPrimary, false).Update();`
  verificato: risolto — Services/CarteRepository.cs:83-85
- backend-expert BE1-2: fondato → corretto — principale con due UPDATE dal client; ora un UPDATE e il trigger toglie la vecchia — `if (cartaId is not { } nuova) return true;`
  verificato: risolto — supabase/migrations/20261218000000_carte.sql:85-88
- backend-expert BE2-2: fuori scope — due SalvaAsync con semantica diversa; fonderli richiede di toccare Pages/SpeseTabella.razor:562,639, fuori perimetro — `=> SalvaCorpoAsync(speseId, versioneLetta, importo, descrizione, categoria, data, fondo, null, false);`
- backend-expert BE3-2: fondato → corretto — regola del saldo della carta-fondo scritta due volte; ora saldo = saldo iniziale + somma dei movimenti — `return (CalcoliFondo.Stato(fondo, dati.Spese, oggi)?.Rimasto ?? 0) + trasferimenti.Sum(m => m.Importo);`
  verificato: risolto — Services/CalcoliCarte.cs:41-42
- backend-expert BE4-2: fondato → corretto — VoceCarta con campi derivati memorizzati — `public sealed record VoceCarta(Guid Chiave, Card? Carta, RecurringExpense? Fondo, string Nome, bool Principale, bool Archiviata, decimal Saldo);`
  verificato: risolto — Services/CalcoliCarte.cs:16-22
- bug-hunter BH1-3: infondato — la versione precedente della migration non è mai stata committata né applicata (Docker spento), i vecchi vincoli senza nome non esistono su nessun database — `name                text not null,`
- backend-expert BE1-3: fondato → corretto — titolo della sezione finale dello script che prometteva una transazione inesistente — `-- PROVE (dentro una transazione annullata)`
  verificato: non istruito dal checker — commento in un file di consegna, corretto dalla sessione (vedi SCOSTAMENTI)
Infondato riverificato a campione: BH1-3, con `git status` (file `??` prima del mio `git add`) e il mandato (STATO: Docker spento).

FUORI SCOPE:
- backend-expert BE2-2: fondere le due `SalvaAsync` in una (passare `nuova.CardId` da Pages/SpeseTabella.razor:562,639) — unità 21, quando tocca le pagine.
- Tradurre in Services/LimitiCampi.cs i vincoli `cards_name_lunghezza`, `cards_name_forma`, `card_transfers_note_lunghezza` (oggi l'utente vedrebbe il messaggio generico) — unità 21; LimitiCampi.cs è fuori perimetro.
- Provare la migration su un database: non fatto stanotte (vedi SCOSTAMENTI per i passi).

GATE: mcp__synapse__test root=G:\Sviluppo\Eton\.unita\19-carte → test: 0 failed, 626 passed, 0 skipped — 4.3s — root: G:/Sviluppo/Eton/.unita/19-carte (609 prima; nessun test esistente modificato: `git diff HEAD --diff-filter=M --name-only -- Eton.Tests` vuoto)
GATE: mcp__synapse__build root=G:\Sviluppo\Eton\.unita\19-carte → build: succeeded — 0 errors, 4 warnings — 2.6s — root: G:/Sviluppo/Eton/.unita/19-carte (i 4 warning NU1903 preesistenti)
GATE: migration riletta da threat-hunter → RILIEVI: 0 (giro 1), RILIEVI: 0 (giro 3, dopo le correzioni)

SCOSTAMENTI:
- La migration NON è stata applicata a nessun database (Docker spento, come da mandato). I trigger, la guardia finale e l'UPDATE annidato che toglie la vecchia principale sono rivisti solo sul testo.
  Come provarla in locale: avviare Docker (`docker desktop start`), poi `supabase start` sulle porte del progetto e `supabase migration up` (o `supabase db reset`, che però ricrea i dati locali); poi lanciare handoff/19-carte/verifica-carte.sql col comando scritto nella sua intestazione (tutte le righe devono dire ok); poi dall'app locale: creare due carte, scegliere la seconda come principale, e controllare con una select che lo spazio abbia una sola principale.
  Per la produzione (la lancia l'utente dal SQL Editor di Supabase): incollare il contenuto di supabase/migrations/20261218000000_carte.sql. **Va lanciata PRIMA di pubblicare il client nuovo**: il modello Expense ora invia `card_id` in ogni inserimento di spesa, e senza la colonna ogni nuova spesa fallirebbe. Se in produzione c'è una funzione di public eseguibile da anon diversa da assistant_add_expense, la guardia finale annulla tutta la migration con l'elenco delle funzioni: niente resta a metà.
- Un file toccato dalla sessione e non da un implementer: handoff/19-carte/verifica-carte.sql, solo il titolo di commento della sezione finale (BE1-3), due righe. Non è codice sorgente.
- Deviazioni degli implementer accettate: ScegliPrincipaleAsync filtra `is_primary`/`archived` con `Filter` e le stringhe "true"/"false" (nessun precedente di `Where` su bool nel repo); `LeggiABlocchiAsync<CardTransfer>` col tipo esplicito (il compilatore non lo inferiva, CS0266/CS4010); guardia finale della migration più stretta del brief (`has_any_column_privilege` e TRUNCATE/REFERENCES/TRIGGER).
- Il diff misurato per il giro 1 è stato preso con `git diff --no-index` per non toccare l'indice mentre il secondo implementer scriveva.
- Nessuna domanda al capo; nessun messaggio ricevuto.

DECISIONI DELL'UTENTE QUI: nessuna

DA RATIFICARE:
- Chi ha creato una carta o un trasferimento: se il suo account viene cancellato, la carta e il trasferimento restano (il campo «chi» diventa vuoto). Raccomandato: sì, una carta condivisa non deve sparire con un account. Annullabile: FK a `cascade`.
- Carta di uno spazio condiviso: ogni membro la rinomina, la archivia, la sceglie come principale e ci fa trasferimenti; un trasferimento lo annulla chi l'ha fatto o il proprietario dello spazio, come per le spese. Raccomandato: sì (lettura del 18 dicembre «ogni persona la muove»).
- Le carte non si cancellano, si archiviano; i trasferimenti non si modificano, si annullano e si rifanno. Raccomandato: sì, la storia del saldo resta.
- Con una carta si pagano solo spese, non entrate; un'occorrenza di una ricorrente sì (abbonamento sulla carta, ricarica del fondo pagata dalla principale). Raccomandato: sì.
- Carta-fondo: le spese si segnano col fondo, non con la carta (il database rifiuta la carta, altrimenti la spesa conterebbe due volte nel mese); il saldo iniziale è 0; il fondo si collega solo creando la carta, non dopo. Raccomandato: sì; collegare dopo richiede un grant e un controllo sulle spese già fatte.
- Saldo iniziale «al giorno X»: comprende tutto ciò che è successo prima di X; spese e trasferimenti dal giorno X compreso in poi lo modificano. Raccomandato: sì.
- Saldo di un fondo prima della sua prima ricarica: va sotto zero per le spese già fatte (prima era 0 nel brief). Raccomandato: sì, è il numero vero.
- Nome della carta al massimo 40 caratteri, nota del trasferimento al massimo 200. Raccomandato: sì, come categorie e descrizioni.
- Il salvataggio della spesa con la firma di oggi non tocca la carta (salvo se scegli un fondo, che la toglie): così la tabella delle spese non cancella la carta in silenzio. Raccomandato: sì fino all'unità 21, che fonde le due firme.

SEGNALAZIONI: nessuna

NOTE: trigger-before-update-su-cards-non-rimet-ecad02db, salvaasync-a-7-argomenti-non-tocca-card--b0abe82e

COMMIT: e49e48d
