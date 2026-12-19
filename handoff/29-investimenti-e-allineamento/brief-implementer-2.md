# Brief 2 — modello, calcoli e lettura/scrittura: valore degli investimenti e allineamento (unità 29)

PROGETTO: G:\Sviluppo\Eton\CLAUDE.md (se esiste) · convenzioni: italiano nei nomi e nei commenti, commenti `///` che dicono il perché; stile dei file vicini.

## Obiettivo
Una sezione «investimento» ha il **versato** (il saldo di oggi, come ora) e un **valore** scritto a mano col suo giorno; se ne calcola il
guadagno. Ogni carta sa l'ultima volta che è stata allineata; dallo spazio si ricava da quanti giorni non si allinea (promemoria a 30).
Una procedura guidata passa le carte una per una: servono i suoi passi. Un altro implementer sta scrivendo in parallelo la migration
(`supabase/migrations/20261219600000_investimenti_valore.sql`): colonne `market_value numeric(12,2)`, `market_value_on date`,
`aligned_at timestamptz` su `public.cards`, grant di update (non di insert) sulle tre, e un trigger che scrive `aligned_at := now()` quando
il client lo cambia o quando cambia il valore. Tu non tocchi SQL.

## File da toccare (solo questi)
1. `Models/Card.cs` — dopo `SpiccioliVerso` (riga 40), tre proprietà:
   ```csharp
   // Quanto vale oggi un investimento, scritto a mano, e il giorno a cui si riferisce; null = mai segnato. Non è un movimento: il
   // saldo resta il versato. Solo in update, come SpiccioliVerso: il grant di insert non le comprende.
   [Column("market_value", ignoreOnInsert: true)] public decimal? Valore { get; set; }
   // DateTime e non DateOnly: v. Expense.SpentOn per la catena di serializzazione e trimming.
   [Column("market_value_on", ignoreOnInsert: true)] public DateTime? ValoreAl { get; set; }
   // L'ultima volta che la carta è stata allineata (saldo o valore). L'ora la scrive il database: il client manda un valore
   // qualunque solo per dire «segnala adesso».
   [Column("aligned_at", ignoreOnInsert: true)] public DateTime? AllineataIl { get; set; }
   ```

2. `Services/CalcoliCarte.cs`
   a. Accanto agli altri record in testa al file (dopo `TotalePersona`, riga 39):
   ```csharp
   /// <summary>I totali degli investimenti attivi di una carta. Valore: quello segnato, o il versato per chi non ne ha
   /// (<see cref="SenzaValore"/> li conta). Percentuale null se il versato non è maggiore di zero.</summary>
   public sealed record TotaliInvestimenti(decimal Versato, decimal Valore, decimal Guadagno, decimal? Percentuale, int SenzaValore);

   public enum TipoPasso { Saldo, Valore }

   /// <summary>Un passo dell'allineamento guidato: una carta o un salvadanaio chiede il saldo vero, un investimento il valore di oggi.</summary>
   public sealed record PassoAllineamento(VoceCarta Voce, TipoPasso Tipo);
   ```
   b. Dentro `CalcoliCarte`, metodi pubblici statici nuovi dopo `DomandaSpiccioli` (riga 176), con `<summary>`:
   - `public const int GiorniPromemoria = 30;`
   - `public static (decimal Euro, decimal? Percentuale) Guadagno(decimal versato, decimal valore)` — `Euro = Math.Round(valore - versato,
     2, MidpointRounding.AwayFromZero)`; `Percentuale = versato > 0 ? Math.Round(Euro / versato * 100m, 1, MidpointRounding.AwayFromZero)
     : null` (mai divisione per zero, e un versato negativo non dà una percentuale con senso).
   - `public static TotaliInvestimenti Totali(IEnumerable<VoceCarta> sezioni)` — solo le voci con `Carta is { Kind: TipoCarta.Investimento,
     Archived: false }`; `Versato` = somma dei `Saldo`; `Valore` = somma di `Carta.Valore ?? Saldo`; `SenzaValore` = quante hanno
     `Carta.Valore` null; `Guadagno`/`Percentuale` da `Guadagno(Versato, Valore)`.
   - `public static string TestoPercentuale(decimal percentuale)` — un decimale, virgola, segno vero: `+12,3%`, `−4,0%` (U+2212), `0,0%`.
     Con `CultureInfo.InvariantCulture` e `Replace('.', ',')` come `Denaro.cs:155` (InvariantGlobalization è attivo).
   - `public static string ClasseGuadagno(decimal euro)` — `"verde"` se > 0, `"rimasto neg"` se < 0, `"rimasto zero"` se 0 (sono le classi
     già in `wwwroot/css/app.css:3079-3080,3150`).
   - `public static bool ProvaValore(string? testo, out decimal valore)` — come `ProvaSaldo` ma solo zero o più: un negativo è false.
     Con false `valore` vale 0.
   - `public static int? GiorniDallUltimoAllineamento(IEnumerable<Card> carte, Guid spazioId, DateTime oggi)` — il più recente
     `AllineataIl` fra le carte con `SpaceId == spazioId` (archiviate comprese: un allineamento fatto resta fatto); null se nessuna ne ha.
     Il giorno dell'allineamento: `Kind == DateTimeKind.Utc ? AllineataIl.ToLocalTime().Date : AllineataIl.Date`. Ritorna
     `Math.Max(0, (oggi.Date - giorno).Days)`.
   - `public static bool ServePromemoria(int? giorni) => giorni >= GiorniPromemoria;`
   - `public static IReadOnlyList<PassoAllineamento> PassiAllineamento(IReadOnlyList<VoceCarta> elenco)` — nell'ordine dell'elenco, per
     ogni voce con `Carta` non null, `Fondo` null, non archiviata e non sezione: prima la carta (`Saldo`), poi le sue `Sezioni` non
     archiviate nel loro ordine (risparmio → `Saldo`, investimento → `Valore`). Fondi senza carta e carte con fondo non entrano (il loro
     saldo è quello del fondo, `MotivoAllineamentoBloccato` riga 109).

3. `Services/CarteRepository.cs`
   - Nuovo, dopo `AllineaAsync` (riga 167):
   ```csharp
   /// <summary>Segna il valore di oggi di un investimento e il giorno a cui si riferisce; il database segna anche l'allineamento.
   /// False se nessuna riga è stata toccata (la carta non c'è più o non è visibile). Il database rifiuta un valore su una carta che
   /// non è un investimento.</summary>
   public async Task<bool> AggiornaValoreAsync(Guid cartaId, decimal valore, DateTime data)
   /// <summary>Segna che la carta è stata allineata adesso: l'ora la scrive il database, quella mandata è solo il segnale.
   /// False se nessuna riga è stata toccata.</summary>
   public async Task<bool> SegnaAllineataAsync(Guid cartaId)
   ```
   `AggiornaValoreAsync`: `valore < 0` → `ArgumentOutOfRangeException`; un UPDATE con `Where(c => c.Id == cartaId)` senza filtro di
   versione (l'ultimo valore scritto vince, come un allineamento), `.Set(c => c.Valore!, (decimal?)valore).Set(c => c.ValoreAl!,
   (DateTime?)ExpenseRepository.PerIlDatabase(data))`, ritorna `risposta.Models.Count > 0`. `SegnaAllineataAsync`: stesso schema con
   `.Set(c => c.AllineataIl!, (DateTime?)DateTime.UtcNow)`. Pattern dell'UPDATE: `ScegliPrincipaleAsync`, righe 109-112.
   - `AllineaAsync` (righe 160-167): dopo l'insert del trasferimento, segna la carta come allineata chiamando `SegnaAllineataAsync`
     dentro un `try/catch (Exception ex)` che scrive `Diagnostica.ErroreGestito($"[Carte] Allineamento non segnato: {ex.Message}")` e
     non rilancia: il trasferimento è già salvato, e il promemoria sbagliato di un giorno non vale un errore a schermo. Aggiorna il
     `<summary>`.

4. `Eton.Tests/CalcoliCarteTests.cs` — test nuovi in fondo, con gli helper già nel file (leggilo per capire come costruisce `Card`,
   `VoceCarta`, `DatiCarte`). Nomi in italiano con underscore, come quelli esistenti.

TEST NUOVO: Guadagno_positivo_in_euro_e_percentuale (versato 1000, valore 1123,45 → 123,45 e 12,3)
TEST NUOVO: Guadagno_negativo (1000 → 900: −100 e −10,0)
TEST NUOVO: Guadagno_zero (1000 → 1000: 0 e 0)
TEST NUOVO: Guadagno_con_versato_zero_non_divide (0 → 50: 50 e null; anche versato negativo → null)
TEST NUOVO: Totali_con_un_titolo_senza_valore_conta_il_versato (due investimenti: saldo 1000 con valore 1200, saldo 500 senza valore; più un salvadanaio e un investimento archiviato che non contano → 1500, 1700, 200, 13,3, 1)
TEST NUOVO: GiorniDallUltimoAllineamento_a_29_giorni_non_serve_il_promemoria
TEST NUOVO: GiorniDallUltimoAllineamento_a_30_giorni_serve_il_promemoria
TEST NUOVO: GiorniDallUltimoAllineamento_senza_allineamenti_e_null_e_nessun_promemoria
TEST NUOVO: GiorniDallUltimoAllineamento_prende_il_piu_recente_dello_spazio (ignora una carta più recente di un altro spazio; conta un'archiviata)
TEST NUOVO: PassiAllineamento_carta_poi_sezioni_senza_fondi_ne_archiviate (tipi Saldo/Valore giusti)
TEST NUOVO: ProvaValore_accetta_zero_e_rifiuta_negativi
TEST NUOVO: TestoPercentuale_segno_vero_e_virgola
TEST NUOVO: ClasseGuadagno_verde_rossa_o_zero

Ordine obbligato (§1 del protocollo): **prima** scrivi solo i test, li lanci sul codice di produzione com'è adesso (non compileranno:
è il rosso atteso), e nel tuo `VERIFICA` ricopi per ognuno una riga `test rosso  <nome>: <riga di errore ricopiata dall'uscita di
mcp__synapse__test>`; **poi** scrivi il codice di produzione e rilanci. Se l'uscita del compilatore non nomina un test per nome (gli
errori sono per riga), abbina ogni test alla prima riga d'errore che cade dentro il suo corpo.

## NON toccare
`Services/CalcoliSpese.cs`, `Services/CalcoliBudget.cs`, `Services/CalcoliFondo.cs`, `Services/LimitiCampi.cs`, ogni `.razor`, ogni
file SQL, `handoff/PIANO.md`, `handoff/CODA.md`. Non cambiare firme né comportamento dei metodi esistenti di `CalcoliCarte` e
`CarteRepository`, salvo la riga aggiunta in `AllineaAsync`. Nessun `git add`/`commit`.

## Budget di complessità
Due record e un enum nuovi (quelli sopra), nessun'altra astrazione; i metodi sopra e nient'altro. Nessun helper privato con un solo
chiamante.

verifica: `mcp__synapse__diagnostics` sui file toccati, poi `mcp__synapse__build`/`test`; `dotnet build|test` in shell lo nega
`hooks/build-via-synapse.ps1`, e solo se il tool synapse fallisce si rilancia con `SYNAPSE_DOWN=1` davanti (PowerShell:
`$env:SYNAPSE_DOWN=1;`), detto nel resoconto. Il numero di partenza dei test verdi è 712: alla fine devono essere 712 più i tuoi, tutti verdi.
