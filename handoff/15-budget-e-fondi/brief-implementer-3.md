# Brief implementer 3 — correzioni dei rilievi dei brief 1 e 2

Worktree: G:\Sviluppo\Eton\.unita\15-budget-e-fondi. Nessun altro agente scrive o compila ora: a fine lavoro lancia tu
`mcp__synapse__build` e `mcp__synapse__test` con `root=G:\Sviluppo\Eton\.unita\15-budget-e-fondi`.
PROGETTO: nessun CLAUDE.md di progetto; commenti in italiano; CSS isolato per componente.
SPECIFICA-UI: guida approvata il 2026-12-17 | `docs/direzione-visiva-area-spese.md` — nessun valore visivo cambia in questo brief.
WCAG: 2.1 AA

Ogni punto ha un id: scrivi nel tuo FATTO, per ciascuno, `<id>: <file:riga dopo la correzione>`.

## Servizi e test (rilievi del brief 1)

**BH1-1** `Shared/PannelloSpesa.razor`, `AllApertura`, ramo `if (Stato.Fondo is { } idFondo)` (~riga 302-307): dopo
`nuovoTipo = TipoMovimento.Spesa;` chiama `RiallineaCategoria();` (metodo esistente ~riga 375): una categoria di entrata
rimasta da un'apertura precedente non deve restare scelta su una spesa dal fondo. Nient'altro.

**BE2-1** `Services/CalcoliBudget.cs`: togli `IndirizzoSpeseDellaCategoria` e dai a `IndirizzoSpeseDelMese` un parametro
`string? categoria = null`: con la categoria il filtro aggiunge `Categorie = new HashSet<string>(StringComparer.Ordinal) { categoria }`,
senza resta com'è oggi. Aggiorna il commento `<summary>` (oggi dice «senza filtro di categoria»: di' che la categoria è
facoltativa, e senza è il riepilogo del mese). Aggiorna il test `L_indirizzo_delle_spese_della_categoria_filtra_mese_tipo_e_categoria`
perché chiami `IndirizzoSpeseDelMese(…, "Casa")`, e il chiamante in `Pages/Budget.razor` (il «Vedi tutte» del budget).
Il chiamante esistente senza categoria (se ancora c'è: Grep `IndirizzoSpeseDelMese`) resta valido.

**BE3-1** `Services/ExpenseRepository.cs` `StatiDeiFondiAsync`: togli il parametro `DateTime oggi`; dentro
`var oggi = DateTime.Today;` con un commento di una riga («come MovimentiDelFondoAsync, che taglia le previste alla
stessa data»). Aggiorna i due chiamanti (`Pages/Budget.razor`, `Pages/Home.razor`, Grep `StatiDeiFondiAsync`).

**CF2-1 + BE4-1** `Eton.Tests/CalcoliBudgetTests.cs`: togli l'helper `SpesaDelGiorno`; dai all'helper `Spesa` (riga 12-13)
un parametro `int giorno = 2` usato in `SpentOn = new DateTime(2026, mese, giorno)`; i due test delle ultime spese usano
`Spesa(10, giorno: N)` (importo fisso, non legato al giorno) e il test dell'ordine asserisce sui giorni:
`Assert.Equal([15, 9, 7], ultime.Select(s => s.SpentOn.Day));` (adatta ai giorni reali del test).

**CF3-1** `Eton.Tests/CalcoliFondoTests.cs`: sposta l'helper `StatoConDisponibile100` in testa, accanto agli helper delle
righe 10-22. Il test di caratterizzazione resta com'è.

## Pagina «Budget e fondi» (rilievi del brief 2)

**BH1-2 + BE2-2** `Pages/Budget.razor`: un solo punto di rilettura, come `Pages/Spese.razor:338-367` (leggilo):
`private bool rileggiAncora;` e `private async Task RileggiMese()` con la guardia `if (rileggoMese || !caricato) { rileggiAncora = true; return; }`,
poi `rileggoMese = true; try { do { rileggiAncora = false; await Carica(); } while (rileggiAncora); } finally { rileggoMese = false; }`.
`Riprova`, `MesePrecedente`, `MeseSuccessivo` passano da `RileggiMese` (le frecce cambiano anno/mese **solo se**
`!rileggoMese`, poi `await RileggiMese()`). `SuSegnata`: `if (esito.SpazioId != spazioMostrato) return;` poi
`var rilettura = RileggiMese(); StateHasChanged(); await rilettura; StateHasChanged();` (come `Pages/Spese.razor:330-335`).
Aggiungi `OnAfterRenderAsync` come `Pages/Spese.razor:303-310` (solo il ramo `rileggiAncora`), con il commento.
Copia in sostanza il commento di Spese su `rileggiAncora` (una frase), non i paragrafi.

**BH2-2 + BH5-2** `Pages/Budget.razor`: una rilettura dello stesso spazio non deve distruggere le schede aperte.
- `Leggi` non azzera più i campi in testa: legge in variabili locali e assegna `budget`, `senzaBudget`, `righe`,
  `previste`, `stati` insieme alla fine del primo try, e `fondi`/`fondiNonLetti` alla fine del secondo. Nel catch del
  primo try, oltre a `SegnalaNonLetti(ex)`, azzera budget/stati/righe/previste (il markup mostra comunque il ramo
  `datiNonLetti`); nel catch del secondo `fondi = []; fondiNonLetti = true;` come oggi. Un cambio di spazio non mostra
  dati vecchi perché `PaginaRegistro.SuCambioSpazio` abbassa `caricato` e la pagina mostra lo scheletro iniziale:
  scrivilo in un commento di una riga su `Leggi`.
- Campi `private int annoLetto, meseLetto;` assegnati con i dati del mese. Nella sezione «Budget del mese» lo
  `<Scheletro Righe="2" />` compare solo se `rileggoMese && (anno, mese) != (annoLetto, meseLetto)` (il mese è
  cambiato e i dati a schermo sono di un altro mese); con lo stesso mese (rilettura dopo un salvataggio) le schede
  restano a schermo. Lo stesso criterio per testa della sezione (small e `.tot` omessi solo in quel caso).
- `@key` su ogni `<Richiudibile>` delle schede: `@key="s.Budget.Id"` per i budget, `@key="fondo.Id"` per i fondi;
  e su ciascuna delle tre sezioni una chiave fissa (`@key="\"sezione-budget\""`, `"sezione-fondi"`, `"sezione-arrivo"`).
- `pulsantiFondo`: prima di assegnare i nuovi `fondi`, togli dal dizionario le chiavi dei fondi che non ci sono più.

**BE1-2** `Pages/Budget.razor`: la testa della scheda (le quattro righe `bf-nome` / `bf-rimasto` / `bf-di` / barra) è
scritta due volte (budget e fondo): un solo `private RenderFragment TestaScheda(string nome, RenderFragment sotto, decimal rimasto, decimal speso, decimal di, int quota)`
nella stessa forma di `RigheScheda` (già nel file), usato dalle due schede. Markup reso identico a oggi.

**CF1-2** `Pages/Budget.razor.css`: togli la regola `.num { font-variant-numeric: tabular-nums; }` (la classe globale
`.num` di `wwwroot/css/app.css:565` fa già mono e cifre tabellari) e dalla regola `.riga-s .importo` togli
`font-family` e `font-variant-numeric` (l'elemento porta già `num`).

**BE4-2** `Shared/Richiudibile.razor`: il `<button class="testa-rich">` è scritto due volte (rami h2 e h3). Scrivilo
una volta come `RenderFragment` locale in un blocco `@{ }` e usalo nei due rami. Nome, parametri, classi e markup
reso NON cambiano (è un contratto).

## Home (rilievi del brief 2)

**BH3-2 + BH4-2 + BE5-2** `Pages/Home.razor`: un solo metodo
`private async Task LeggiFondi(Guid spazioId, int mia, string quando)` con contatore `++generazioneFondi`, lettura
`StatiDeiFondiAsync(spazioId)`, assegnazione `fondiHome = letti;` solo se `mia == generazione && miaFondi == generazioneFondi`,
catch con `Diagnostica.ErroreGestito($"[Home] Fondi non {quando}: {ex.Message}")`.
- In `CaricaDettagli` la lettura dei fondi esce dal try esterno: dopo il `finally` che alza `caricato`, se
  `mia == generazione` e lo spazio letto non è null, `StateHasChanged();` e poi `await LeggiFondi(spazio.Id, mia, "letti");`
  (così la Home non aspetta i fondi per mostrarsi). Lo spazio va catturato in una variabile visibile dopo il finally.
- In `SuSegnata` la rilettura dei fondi non dipende più dalla striscia: la striscia assegna `riepilogoSpese` solo se
  ancora sua (senza `return`), poi, se `esito.Creata?.FundId is not null`, `await LeggiFondi(spazio.Id, mia, "riletti");`,
  poi `StateHasChanged();`.

## NON toccare
`supabase/`, `Services/CalcoliSpese.cs`, `Services/CalcoliFondo.cs`, `Shared/SegnaSpesa.cs`, `wwwroot/`, le pagine diverse
da `Budget.razor`/`Home.razor`, `Shared/` salvo `PannelloSpesa.razor` (solo BH1-1) e `Richiudibile.razor` (solo BE4-2),
`handoff/PIANO.md`, `handoff/CODA.md`. Nessuna dipendenza nuova.

## Budget di complessità
Nessun tipo nuovo. Metodi nuovi ammessi: `RileggiMese`, `OnAfterRenderAsync` (Budget), `TestaScheda`, `LeggiFondi` (Home).

verifica: `mcp__synapse__diagnostics` sui file toccati, poi `mcp__synapse__build`/`test` (in un worktree con
`root=G:\Sviluppo\Eton\.unita\15-budget-e-fondi`); `dotnet build|test` in shell lo nega `hooks/build-via-synapse.ps1`, e solo se il tool synapse
fallisce si rilancia con `SYNAPSE_DOWN=1` davanti (PowerShell: `$env:SYNAPSE_DOWN=1;`), detto nel resoconto.
Rispondi nel formato FATTO / DEVIAZIONI / VERIFICA / NOTE.
