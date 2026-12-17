# Brief implementer 4 — ultime correzioni della rilettura di «Budget e fondi»

Worktree: G:\Sviluppo\Eton\.unita\15-budget-e-fondi. Sei l'unico agente che scrive o compila: a fine lavoro lancia
`mcp__synapse__build` e `mcp__synapse__test` con `root=G:\Sviluppo\Eton\.unita\15-budget-e-fondi`.
PROGETTO: nessun CLAUDE.md di progetto; commenti in italiano. Base delle pagine: `Shared/PaginaRegistro.cs` (leggi
`Carica`, `CaricaUnGiro`, `SuCambioSpazio`).
SPECIFICA-UI: guida approvata il 2026-12-17 | `docs/direzione-visiva-area-spese.md` — nessun valore visivo cambia.
WCAG: 2.1 AA

Per ogni id scrivi nel FATTO `<id>: <file:riga>`.

**BH2-3** `Pages/Budget.razor`, `Leggi`: con una rilettura in volo un cambio di spazio non abbassa `caricato`
(`PaginaRegistro` lo scarta e fa un secondo giro di `Carica`), quindi oggi la pagina mostra il nome del nuovo spazio
coi dati del vecchio. Aggiungi `private Guid? spazioLetto;`. In testa a `Leggi`, se `attivo.Id != spazioLetto`,
azzera budget, stati, righe, previste, `senzaBudget = false`, fondi, `fondiNonLetti = false`, `pulsantiFondo.Clear()`,
`annoLetto = meseLetto = 0` (così lo scheletro compare: `MeseCambiato` diventa vero) e assegna `spazioLetto = attivo.Id`.
Correggi il commento su `Leggi` (oggi dice che basta `caricato`): una riga che dica le due vie.

**BH1-3** stesso metodo, catch del primo try: oltre ad azzerare i dati metti `annoLetto = meseLetto = 0;` e
`senzaBudget = false;`, così un Riprova dello stesso mese mostra lo scheletro e non «Nessun budget in questo mese».

**BH1-3b** `Pages/Budget.razor`, pulsante «Segna una spesa dal fondo»: `disabled="@rileggoMese"`, come le frecce e Riprova.

**BE4-3** `Pages/Budget.razor`: togli i tre `@key` fissi delle sezioni (`'"sezione-budget"'`, `'"sezione-fondi"'`,
`'"sezione-arrivo"'`): tre componenti in tre punti diversi del markup hanno già sequenze distinte. Restano i `@key`
delle schede nei cicli (`s.Budget.Id`, `fondo.Id`).

**BE2-3** `Services/CalcoliBudget.cs`, `IndirizzoSpeseDelMese`: la categoria diventa obbligatoria
(`string categoria`), cade il ternario; `<summary>`: «La tabella delle spese del mese filtrata sulla categoria: il
«Vedi tutte» della scheda di un budget». Togli il test `La_scorciatoia_apre_la_tabella_sul_mese_tipo_spesa_senza_categoria`
in `Eton.Tests/CalcoliBudgetTests.cs` (~riga 197-209): prova un link senza categoria che la pagina non ha più (Grep per
confermare che nessun altro chiamante passa senza categoria; se ne trovi uno, non togliere nulla e dillo in DEVIAZIONI).

**BE3-3** `Pages/Home.razor`, `CaricaDettagli`: lo spazio oggi è una variabile `Space?` dichiarata prima del try,
assegnata dentro e riletta dopo il finally con una guardia `mia != generazione || spazio is null` sempre falsa.
Cattura `var spazio = Spazi.Attivo;` una sola volta prima di ogni await; se è null alza `caricato = true` e torna
(oggi lo fa il finally: il comportamento non cambia); poi il try/finally di oggi senza il ramo `if (Spazi.Attivo is null) return;`;
dopo il finally, con un commento di una riga («qui la lettura è ancora la corrente: ogni ramo sorpassato è uscito con
return»), `StateHasChanged(); await LeggiFondi(spazio.Id, mia, "letti");`. Leggi tutto il metodo prima: l'ordine
attuale (azzeramenti, `spazioMostrato = ...`) resta.

## NON toccare
Tutto il resto. In particolare `Pages/Spese.razor` e `Shared/PaginaRegistro.cs`.

## Budget di complessità
Nessun tipo nuovo, nessun metodo nuovo; un campo nuovo (`spazioLetto`).

verifica: `mcp__synapse__diagnostics` sui file toccati, poi `mcp__synapse__build`/`test` (in un worktree con
`root=G:\Sviluppo\Eton\.unita\15-budget-e-fondi`); `dotnet build|test` in shell lo nega `hooks/build-via-synapse.ps1`, e solo se il tool synapse
fallisce si rilancia con `SYNAPSE_DOWN=1` davanti (PowerShell: `$env:SYNAPSE_DOWN=1;`), detto nel resoconto.
Rispondi nel formato FATTO / DEVIAZIONI / VERIFICA / NOTE.
