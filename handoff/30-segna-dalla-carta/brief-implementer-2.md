# Brief 2 — «Segna una spesa» da ogni carta, da ogni fondo e in tutta l'area spese

PROGETTO: nessuno (il repository non ha un CLAUDE.md di progetto)
RADICE: G:\Sviluppo\Eton\.unita\30-segna-dalla-carta (tutti i path qui sotto sono relativi a questa)

SPECIFICA-UI: guida approvata il 2026-12-17 | docs/direzione-visiva-area-spese.md (e docs/direzione-visiva.md, 2026-12-06)
Valori usati, tutti già nelle classi esistenti: primario = `.btn.primario` (fondo #4c8dff, testo #04122e); secondario =
`.btn`; pulsanti di scheda = `.btn.compatto`; tasto fisso = `.tasto-segna` (`wwwroot/css/app.css:2992-3015`,
`:3068-3069`); spazi `--s5` 24px, `--s7` 48px. Nessun colore, ombra o animazione nuovi.
WCAG: 2.1 AA

FILE DA TOCCARE: `Shared/SegnaSpesa.cs`, `Layout/MainLayout.razor`, `Layout/MainLayout.razor.css` (nuovo),
`Shared/SchedaCarta.razor`, `Pages/Budget.razor`, `Pages/RicorrenteEdit.razor`, `Pages/Ricorrenti.razor`,
`Pages/SpeseTabella.razor`.
NON TOCCARE: `wwwroot/`, `supabase/`, `docs/`, `Eton.Tests/`, `Shared/PannelloSpesa.razor`, `Shared/PannelloCarta.razor`,
`Services/`, `Shared/PaginaRegistro.cs`, `Shared/PaginaEditor.cs`, e ogni altro file.

I test di questo lavoro ci sono già in `Eton.Tests/SegnaSpesaTests.cs` e la sessione li ha già visti fallire.

## 1. Shared/SegnaSpesa.cs

Nella classe `SegnaSpesa`; `Apri(...)` resta identica.

    /// <summary>Il tasto fisso del layout c'è in Home e in tutte le pagine dell'area spese; il percorso è senza query.</summary>
    public static bool TastoIn(string percorso)   // "" , "expenses", o StartsWith("expenses/", Ordinal)

    /// <summary>Il fondo della pagina di una ricorrente, dichiarato da quella pagina; vale solo sul suo percorso (v. FondoIn).</summary>
    public Guid? FondoDellaPagina { get; set; }

    /// <summary>Il fondo che il tasto fisso preseleziona. Il confronto col percorso rende innocuo un valore rimasto da una pagina già lasciata.</summary>
    public Guid? FondoIn(string percorso)   // FondoDellaPagina se percorso == $"expenses/recurring/{fondo}", altrimenti null

Aggiorna i commenti `///` della classe e di `Segnata` che nominano solo Home e Spese (righe 7-10 e 30).

## 2. Layout/MainLayout.razor e MainLayout.razor.css

- `ConTastoSegna` (riga 76): `Spazi.Attivo is not null && SegnaSpesa.TastoIn(PercorsoSenzaQuery())`.
- Nuova proprietà `TastoAncheLargo`: vera quando il percorso NON è `""` né `"expenses"`. Da 900px Home e Spese hanno il
  pulsante in testata; le altre pagine dell'area non ce l'hanno, e lì il tasto fisso resta.
- Il pulsante (riga 64): classe `tasto-segna`, più `anche-largo` se `TastoAncheLargo`; al clic
  `pannello.Apri(tastoSegna, fondo: pannello.FondoIn(PercorsoSenzaQuery()))`.
- `<main>` (riga 35): con `ConTastoSegna` la classe `con-tasto-segna`, e in più `con-tasto-largo` se `TastoAncheLargo`.
- Aggiorna i commenti delle righe 15-17 e 74-75.
- `MainLayout.razor.css`, solo questo (con un commento di una o due righe):

      @media (min-width: 900px) {
          .tasto-segna.anche-largo { display: inline-flex; right: var(--s5); bottom: var(--s5); }
          .app-layout.con-tasto-largo { padding-bottom: calc(56px + var(--s7)); }
      }

## 3. Shared/SchedaCarta.razor

Le azioni della scheda (`<div class="bf-azioni">` alle righe 77-100) salgono IN CIMA al corpo, prima degli ultimi movimenti:
chi apre una carta deve trovare subito il comando. Il blocco del trasferimento armato (65-72) e `messaggio` (73-76) restano dove sono.
Ordine dentro la riga, per una voce non archiviata:

1. se `!Voce.Sezione`: «Segna una spesa», `btn compatto primario` (stesso `@ref`, `@onclick`, `disabled` di oggi; cambia
   il testo, che oggi è «Segna una spesa con la carta»);
2. «Trasferisci»: `btn compatto`, e `primario` solo se `Voce.Sezione` (lì il comando per segnare non c'è);
3. «Aggiorna il valore», alla condizione di oggi;
4. «Allinea saldo», alla condizione di oggi;
5. «Altro»: `<button type="button" class="btn compatto" aria-expanded="@(altro ? "true" : "false")" @onclick="() => altro = !altro">Altro</button>`,
   con un campo `private bool altro;`;
6. solo se `altro`, nella stessa riga flex: «Passaggio automatico», «Vedi tutti i movimenti»/«Mostra solo gli ultimi»
   (alla condizione di oggi, `tutti.Count > 3`), «Gestisci».

Per una voce archiviata resta com'è oggi il solo «Gestisci», a vista e senza «Altro». Scrivi il pulsante «Gestisci» una volta
sola (condizione `Voce.Archiviata || altro`). Aggiorna il commento in testa al file (righe 4-5).

## 4. Pages/Budget.razor

- `CorpoFondo` (righe 570-605): la riga `bf-azioni` sale in cima al corpo, prima di `bf-riporto`. Ordine:
  1. «Segna una spesa» (oggi «Segna una spesa dal fondo»), sempre `btn compatto primario`;
  2. «Trasferisci», alla condizione di oggi, `btn compatto` senza `primario`;
  3. «Altro», come in SchedaCarta; lo stato sta in `private readonly HashSet<Guid> fondiConAltro = [];` (id del fondo aperto):
     il clic aggiunge o toglie l'id;
  4. solo se aperto: «Vedi tutte» (il link di oggi) e «Gestisci» (alla condizione di oggi).
  `@ref`, `@onclick` e `disabled` dei pulsanti restano quelli di oggi. Aggiorna il commento della riga 570.
- Nient'altro in questo file. «Allinea saldo» su un fondo non c'è oggi e non si aggiunge.

## 5. Pages/RicorrenteEdit.razor

È la pagina a cui porta un fondo toccato in Home (`Pages/Home.razor:199`) o in Ricorrenti.

- La sezione del fondo (righe 334-401) si sposta IN CIMA: subito dopo il blocco `conflitto` (57-64), prima di
  `@if (!PuoIntervenire)` (67). Il contenuto resta, con un'aggiunta: dentro `<section class="scheda">`

      <div class="azioni">
          <button type="button" class="btn primario" @ref="pulsanteSegna" @onclick="() => Pannello.Apri(pulsanteSegna, fondo: regola.Id)">Segna una spesa</button>
      </div>

  una volta sola nel sorgente, visibile in tutti e tre i rami (fondo non letto, con stato, senza stato) e PRIMA della lista
  delle spese del periodo: per esempio come primo figlio della sezione, sopra le testate dei rami.
  Il pulsante c'è solo se `regola.SpaceId == Spazi.Attivo?.Id`: il pannello scrive nello spazio attivo, e con un altro
  spazio la spesa finirebbe là. Un commento breve lo dice.
- `[CascadingParameter] public SegnaSpesa Pannello { get; set; } = default!;` come in `Pages/Budget.razor:339`, e
  `private ElementReference pulsanteSegna;`.
- In `CaricaFondoAsync`, subito dopo aver letto `regola` in `letta` (682) e prima del ramo che esce:
  `Pannello.FondoDellaPagina = letta is { IsFund: true } ? letta.Id : null;` (il metodo gira a ogni cambio di `regola`:
  apertura, salvataggio, ricarica, chiusura).
- `OnInitialized`: si iscrive a `Pannello.Segnata` e a `Spazi.Cambiato`; `Dispose` (override di `PaginaEditor.Dispose`,
  chiamando `base.Dispose()`) si disiscrive. Pattern: `Pages/Budget.razor:359-370` e `Layout/MainLayout.razor:78-92`.
  - su `Segnata`: `_ = InvokeAsync(async () => { … })`; se `esito.SpazioId != regola?.SpaceId` esce; altrimenti
    `await CaricaFondoAsync(); StateHasChanged();`. I campi del modulo non si toccano: possono contenere modifiche non salvate.
  - su `Cambiato`: `_ = InvokeAsync(StateHasChanged)` (serve alla condizione sullo spazio del pulsante).
- Testo di aiuto, riga 29: «…le spese pagate da lì le segni scegliendo il fondo in «Pagata da», e qui vedi quanto ne resta.»
  diventa «…le spese pagate da lì le segni da qui con «Segna una spesa», o scegliendo il fondo in «Pagata con», e qui vedi
  quanto ne resta.»

## 6. Pages/Ricorrenti.razor

Il tasto fisso ora c'è anche qui: dopo una spesa segnata «rimasti X €» dei fondi, e una ricorrente nuova, vanno riletti. Stesso
pattern di `Pages/Budget.razor:339`, `:359-370` e `:719-724` (`Pannello`, `OnInitializedAsync`, `Dispose`, `SuSegnata`
con la guardia `esito.SpazioId != spazioMostrato` e `RileggiERidisegna()`), con un commento di una riga.

## 7. Pages/SpeseTabella.razor

Come sopra, ma questa pagina ha la sua guardia `rileggo` (righe 327-330, 395-407):

- `Riprova` (396-407): dentro il `try`, `await RileggiInCoda();` al posto di `await Carica();`, così due riletture non partono mai insieme.
- `Pannello`, iscrizione in `OnInitializedAsync` prima di `await base.OnInitializedAsync()` (324), `Dispose` con `base.Dispose()`.
- `SuSegnata(EsitoSegna esito)`: `_ = InvokeAsync(async () => { … })`; esce se `esito.SpazioId != spazioMostrato`; se
  `rileggo || !caricato` chiama `await RileggiERidisegna()` (accoda un giro dopo quello in volo) ed esce; altrimenti
  `var rilettura = Riprova(); StateHasChanged(); await rilettura; StateHasChanged();`.

## Budget di complessità

Nessun componente, tipo o servizio nuovo; nessun helper oltre alle firme elencate. Un solo file nuovo (`MainLayout.razor.css`).
Commenti: in italiano, brevi, solo il perché. Accenti UTF-8 veri.

VERIFICA: `mcp__synapse__diagnostics` sui file toccati, con `root=G:\Sviluppo\Eton\.unita\30-segna-dalla-carta`. NON lanciare build né
test: li lancia la sessione (build parallele corrompono `obj/`). `dotnet build|test` in shell lo nega un hook.
