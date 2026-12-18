# Brief B — app: sezioni sotto una carta (modello, calcoli, repository, «Carte e budget», test)

PROGETTO: nessun CLAUDE.md di progetto; convenzioni = i file vicini citati qui sotto (commenti in italiano che dicono il
perché, nomi italiani, `record` immutabili nei calcoli puri, nessun accesso a rete in `Services/Calcoli*.cs`).
SPECIFICA-UI: guida approvata il 2026-12-17 | `docs/direzione-visiva-area-spese.md` §2 (righe 34-52) con
`docs/direzione-visiva.md`. Valori usati qui: scheda = fondo `--sfondo-alt`, bordo 1px `--bordo`, raggio 12px, nessuna
ombra (già dato da `Richiudibile` forma Scheda); numero grande della scheda mono `--t-xl` con la parola piccola accanto
(`.bf-rimasto`, `Pages/Budget.razor.css:28-39`); colore del numero da `CalcoliBudget.ClasseRimasto` (positivo
`--testo`, zero `--testo-fioco`, negativo `--errore`); riga secondaria 13px `--testo-tenue` (`.bf-di`, riga 41); riga
di riepilogo alta 44px su `--superficie` (`.bf-riporto`, righe 45-60). Nessun colore, font o ombra nuovi.
WCAG: 2.1 AA (provvisoria): ogni controllo nuovo raggiungibile da tastiera, `<label>` sui campi, testo che non dipende
dal solo colore.

## Contratto col brief A (database, in parallelo: non toccare `supabase/` né `docs/sql/`)
`cards.kind` text, valori `'pagamento' | 'risparmio' | 'investimento'`, default `'pagamento'`; `cards.parent_id` uuid
null = la carta madre. Il database rifiuta: sezione senza madre o pagamento con madre; sezione principale; sezione con
fondo; madre di altro spazio, archiviata, con fondo o che è una sezione; spesa con `card_id` di una sezione;
conversione in sezione di una carta con spese o con sezioni. Il client può inserire e aggiornare `kind` e `parent_id`.

## File (solo questi)
`Models/Card.cs` · `Services/CalcoliCarte.cs` · `Services/CarteRepository.cs` · `Pages/Budget.razor` ·
`Pages/Budget.razor.css` · `Shared/SchedaCarta.razor` · `Shared/PannelloCarta.razor` · `Eton.Tests/CalcoliCarteTests.cs`.
NON TOCCARE: `Services/CalcoliSpese.cs`, `Services/CalcoliBudget.cs`, `Services/CalcoliFondo.cs`, `Shared/SegnaSpesa.cs`,
`Shared/PannelloSpesa.razor`, `Shared/PannelloTrasferimento.razor`, `Pages/Spese.razor`, `Pages/SpesaEdit.razor`, ogni
file in `supabase/`, `docs/`, `handoff/` (tranne la tua risposta). Non toccare come si conta il mese o il budget.

## TEST PRIMA (giro di soli test: scrivili ed eseguili PRIMA di ogni modifica di produzione)
In `Eton.Tests/CalcoliCarteTests.cs`: al helper `Carta(...)` (righe 12-17) aggiungi i parametri facoltativi
`string tipo = TipoCarta.Pagamento, Card? madre = null` (assegna `Kind = tipo, ParentId = madre?.Id`). Test nuovi:
TEST NUOVO: Le_sezioni_non_stanno_in_elenco_ma_sotto_la_madre — madre M, salvadanaio S e investimento I sotto M: `Elenco` ha una sola voce (M) e `Sezioni` = [S, I] (prima i salvadanai, poi gli investimenti, poi per nome).
TEST NUOVO: Messo_da_parte_somma_le_sezioni_e_non_tocca_il_disponibile — M saldo iniziale 1000; trasferimenti M→S 300 e M→I 200: Saldo di M 500, `Salvadanai` 300, `Investimenti` 200, `MessoDaParte` 500; `CalcoliSpese.PerMese` di nessuna spesa resta 0.
TEST NUOVO: Le_sezioni_archiviate_restano_fuori_dal_messo_da_parte — S archiviata: con `conArchiviate: false` non è in `Sezioni`; con `true` c'è ma `MessoDaParte` non la conta.
TEST NUOVO: Le_madri_sono_carte_di_pagamento_attive_senza_fondo — `CalcoliCarte.Madri(elenco, esclusa)` restituisce solo carte di pagamento non archiviate senza fondo, mai una sezione né la carta `esclusa`.
TEST NUOVO: Pagata_con_non_offre_le_sezioni — `PagataCon.Opzioni(Spazio, [M, S], [])` (in `Shared/SegnaSpesa.cs:95`, che NON modifichi) non contiene S.
Esegui `mcp__synapse__test filter=FullyQualifiedName~CalcoliCarteTests` sul codice di prima: deve fallire (non compila:
`Kind`, `ParentId`, `TipoCarta`, `Sezioni`, `Madri` non esistono). In `VERIFICA` una riga per test, forma fissa
`test rosso  <nome del test>: <riga d'errore ricopiata dall'uscita di mcp__synapse__test>` (lo stesso errore del
compilatore vale per tutti i test che lo provocano). Solo dopo, la produzione.

## Produzione

### `Models/Card.cs`
- `[Column("kind")] public string Kind { get; set; } = TipoCarta.Pagamento;` e `[Column("parent_id")] public Guid? ParentId { get; set; }`
  (si inseriscono e si aggiornano: niente ignoreOnInsert/Update), con un commento ciascuna.
- Nello stesso file `public static class TipoCarta` con le tre costanti `Pagamento = "pagamento"`, `Risparmio = "risparmio"`,
  `Investimento = "investimento"` (forma di `TipoMovimento`, `Models/Expense.cs:77`). È l'unico tipo nuovo ammesso.

### `Services/CalcoliCarte.cs`
- `VoceCarta` (righe 16-22): aggiungi `public IReadOnlyList<VoceCarta> Sezioni { get; init; } = [];` (init, NON parametro
  posizionale: i `new VoceCarta(a, b, c)` esistenti in altri file devono compilare invariati), `public bool Sezione =>
  Carta is { } c && c.Kind != TipoCarta.Pagamento;`, `Salvadanai` e `Investimenti` (somma del Saldo delle sezioni non
  archiviate di quel tipo), `MessoDaParte` (le due insieme).
- `Elenco` (righe 39-60): al primo giro solo le carte con `ParentId is null`; per ciascuna le sezioni
  (`ParentId == carta.Id`, filtro archiviate con lo stesso `conArchiviate`) come `VoceCarta(sezione, null, SaldoDi(sezione, null))`,
  ordinate risparmio prima di investimento, poi `SchemaCampi.ChiaveConfronto(nome)`, poi Id, messe in `Sezioni` con
  `with`/inizializzatore. Il saldo di una sezione è già giusto con `MovimentiDi` senza fondo (saldo iniziale +
  trasferimenti dalla data del saldo iniziale). Aggiorna il `<summary>`: le sezioni non sono voci di primo livello, quindi
  «Pagata con» (che usa `Elenco`) non le offre mai. Una sezione la cui madre non è fra le carte lette non compare (il
  database non lo permette): dillo in una riga di commento.
- `public static IReadOnlyList<VoceCarta> ConSezioni(IEnumerable<VoceCarta> elenco)` — ogni voce seguita dalle sue sezioni.
- `public static IReadOnlyList<VoceCarta> Madri(IReadOnlyList<VoceCarta> elenco, Guid? esclusa)` — le voci che possono
  fare da madre: `Carta` non null, `Fondo` null, non archiviate, non sezioni, `Carta.Id != esclusa`.

### `Services/CarteRepository.cs`
- `CreaAsync` (riga 38): due parametri facoltativi in coda, `string tipo = TipoCarta.Pagamento, Guid? madre = null`; guardie
  come quella del fondo (righe 40-41): una sezione vuole la madre e niente fondo, una carta di pagamento niente madre
  (`ArgumentException`); scrive `Kind` e `ParentId`. I chiamanti di oggi restano validi.
- `public async Task<RisultatoSalvataggio<Card>> CambiaTipoAsync(Guid cartaId, int versioneLetta, string tipo, Guid? madre)`
  sullo stampo di `RinominaAsync` (righe 52-59): stesse guardie, `.Set(c => c.Kind, tipo).Set(c => c.ParentId, madre)`,
  `Esito(...)`. Se il `Set` con un Guid null non compila o non manda `null`, guarda come la libreria lo fa altrove nel
  progetto e dillo in `DEVIAZIONI`.

### `Shared/SchedaCarta.razor`
- `[Parameter] public bool Sezione { get; set; }`: se vero il pulsante «Segna una spesa con la carta» (riga 60) non c'è.
  Nient'altro cambia.

### `Pages/Budget.razor` (righe citate dal file di oggi)
- `Leggi` riga 413: `vociTrasferibili` = `CalcoliCarte.ConSezioni(tutte)` filtrate come ora (le sezioni si possono
  scegliere nel pannello del trasferimento, che resta invariato).
- Riga 61 `archiviate` e `TotaleSaldi` (riga 317) contano anche le sezioni (`ConSezioni`); `NumeroCarte` no (le sezioni
  non sono carte a sé). Il totale in testa alla sezione «Carte» resta l'etichetta «Saldo»: tutto il denaro, messo da parte compreso.
- `TestaCarta` (righe 457-460): «€ di saldo» diventa «€ disponibili»; se la carta ha sezioni non archiviate, sotto una
  riga `<span class="bf-di">messo da parte <span class="num"><Cifra Valore="v.MessoDaParte" /></span>&#160;€</span>`.
- Nel corpo di una carta normale (righe 114-118), dopo `<SchedaCarta …/>`, se la voce ha sezioni (filtrate con
  `mostraArchiviate || !s.Archiviata`): un `<div class="bf-sezioni">` con, per ogni tipo presente, una riga di gruppo
  in forma `.bf-riporto` — «Salvadanai» col totale `Salvadanai`, «Investimenti · versato» col totale `Investimenti` —
  seguita dalle sue sezioni, ognuna una `<Richiudibile @key="s.Chiave" Forma="FormaRichiudibile.Scheda" Livello="4">`
  (leggi `Shared/Richiudibile.razor` per cosa fa `Livello`; se 4 non è gestito usa 3 e dillo) con
  `<Testa>@TestaSezione(s)</Testa>` e corpo `<SchedaCarta Voce="s" … Sezione="true" OnTrasferisci="r => ApriTrasferimento(s, r)"
  OnGestisci="r => ApriGestisci(s, r)" />` (gli altri parametri come la scheda madre; `OnSegna` può restare quello della
  madre, il pulsante non si vede).
- `TestaSezione(VoceCarta v)` sullo stampo di `TestaCarta`: nome e `Pillole(v)`, con `<small>` «salvadanaio» o
  «investimento»; il numero con «€ da parte» per un salvadanaio e «€ versati» per un investimento.
- `Budget.razor.css`: `.bf-sezioni { display: grid; gap: var(--s2); padding: var(--s2) 0 0; }` e il numero di una
  sezione un gradino sotto (`.bf-sezioni .bf-rimasto { font-size: var(--t-lg); }`; se l'isolamento CSS lo richiede
  `::deep`, come le righe 9-11 e 46). Nient'altro.
- `ApriTrasferimento` (righe 543-550): per una sezione l'origine proposta è la sua madre (`Carta.ParentId`), non la principale.
- `PannelloCarta` (righe 266-268): passa `Madri="@CalcoliCarte.Madri(voci, cartaInGestione?.Id)"` e
  `PuoDiventareSezione="@PuoDiventareSezione"`, con `PuoDiventareSezione` calcolata nel `@code`: la carta in gestione è
  di pagamento, senza fondo, non principale, senza sezioni (cerca la sua voce in `voci`) e senza spese in
  `datiCarte.Spese` (`CardId == id`).
- `<Aiuto>` (righe 18-24): una riga in più, dopo la prima: «Salvadanai e investimenti sono sezioni di una carta: ci
  sposti i soldi con un trasferimento, che non conta nel mese. Per un investimento il numero è quanto hai versato, non
  quanto vale oggi.»

### `Shared/PannelloCarta.razor`
- Parametri nuovi: `IReadOnlyList<VoceCarta> Madri` (default `[]`) e `bool PuoDiventareSezione`.
- Campi nuovi `tipo` (string, `TipoCarta.*`) e `madre` (string con il Guid, "" = nessuna), caricati in
  `OnParametersSet` dalla carta (`Kind`, `ParentId`) o, per una nuova, pagamento e la prima madre.
- Dopo il campo Nome, un `<label class="campo">` «Tipo» con `<select>`: «Carta di pagamento», «Salvadanaio (dentro una
  carta)», «Investimento (dentro una carta)». Si vede per una carta nuova quando `Madri.Count > 0`, per una sezione
  sempre, per una carta di pagamento in gestione solo se `PuoDiventareSezione && Madri.Count > 0`.
- Con un tipo diverso da pagamento: `<select>` «Dentro la carta» con le madri (più la madre attuale della sezione, se non
  è fra le `Madri`), e `<p class="spiega">`: «Ci entrano e ne escono soldi con i trasferimenti dalla carta, che non
  contano nel mese. Non si usa per pagare.» — per un investimento in più «Il numero è quanto hai versato, non quanto
  vale oggi.». La casella «È la carta principale» non si vede e `principale` vale false.
- Carta nuova sezione: l'etichetta del saldo diventa «Già da parte oggi» (salvadanaio) o «Già versato oggi»
  (investimento), con la spiega «Quanto c'è già dentro. Può essere zero.»
- `ModuloValido`: con un tipo sezione serve una madre scelta.
- `Crea`: passa `tipo` e la madre a `CreaAsync`; principale solo se pagamento.
- `Aggiorna`: dopo la rinomina, se tipo o madre sono cambiati, `CambiaTipoAsync(corrente.Id, corrente.Version, tipo, madre)`
  passando da `EsitoScrittura`; poi la principale come oggi, solo per una carta di pagamento.
- Nel conflitto di `EsitoScrittura` (righe 258-264) ricarica anche `tipo` e `madre` dalla versione nuova.

## Budget di complessità
Un solo tipo nuovo (`TipoCarta`); nessuna astrazione nuova; nessun componente nuovo; i due metodi statici nuovi di
`CalcoliCarte` hanno più di un chiamante o un test. Niente reflection, niente JS.

## Verifica
verifica: `mcp__synapse__diagnostics` sui file toccati, poi `mcp__synapse__build`/`test` (in un worktree con
`root=<worktree>`); `dotnet build|test` in shell lo nega `hooks/build-via-synapse.ps1`, e solo se il tool synapse
fallisce si rilancia con `SYNAPSE_DOWN=1` davanti (PowerShell: `$env:SYNAPSE_DOWN=1;`), detto nel resoconto.
Alla fine `mcp__synapse__test` senza filtro: tutto verde (oggi 641 + i 5 nuovi). Non avviare l'app e non aprire browser.

## Risposta
`FATTO / DEVIAZIONI / VERIFICA / NOTE`, oppure `BLOCKED:`. In `VERIFICA` le righe `test rosso`, la riga di sintesi del
test finale ricopiata, i file creati.
