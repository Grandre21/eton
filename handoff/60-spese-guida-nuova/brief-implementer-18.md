# Brief 18 — quattro difetti delle altre pagine

Radice: `G:\Sviluppo\Eton\.claude\worktrees\nice-northcutt-29ae04`. Path assoluti, mai `cd`. Niente browser, niente commit.
PROGETTO: nessuno
SPECIFICA-UI: guida approvata il 2026-12-22 | docs/direzione-visiva.md — pannello: «titolo e X sempre in vista», `--velo` dietro; margine della pagina `--s4` (16px), `--s6` (32px) da 900px; bersagli `--tocco`.
WCAG: 2.1 AA
TEST NUOVO: in `Eton.Tests/ChiaveAgenteTests.cs`, il test che legge la risposta di `agent_create_key` (~riga 37) controlla anche l'`Id`

File da toccare, e solo questi: `Shared/TestataPagina.razor`, `wwwroot/css/app.css`, `Models/ChiaveAgente.cs`, `Shared/NuovaChiaveAgente.razor`, `Shared/SezioneAgenti.razor`, `Pages/Benvenuto.razor.css`, `Shared/Richiudibile.razor.css`, `Eton.Tests/ChiaveAgenteTests.cs`.

Budget: nessun tipo nuovo, nessun JavaScript, nessuna classe CSS nuova. Commenti brevi, in italiano, solo dove il perché non si vede.

## 0. Prima il test
Aggiungi al test esistente l'asserzione sull'`Id` (il JSON del test lo porta già) e lancia `mcp__synapse__test` con `root=G:\Sviluppo\Eton\.claude\worktrees\nice-northcutt-29ae04` e `filter=FullyQualifiedName~ChiaveAgenteTests` PRIMA di ogni altra modifica. Non compilare vale come rosso: ricopia la riga `test rosso  <nome>: <riga di fallimento>`.

## 1. La guida del «?» sta nello schermo e si chiude con un pulsante
`Shared/TestataPagina.razor:56`. Dentro il `<div id="aiuto-schermata" popover class="aiuto-pannello">` riusa testa, «×» e corpo dei pannelli (`app.css` ~2714-2750 e ~2860):

    <div class="pannello-testa">
        <div><h2>Come si usa</h2></div>
        <button type="button" class="btn chiudi-x" popovertarget="aiuto-schermata" popovertargetaction="hide" aria-label="Chiudi">×</button>
    </div>
    <div class="pannello-corpo">@Aiuto</div>

(per la «×» guarda come la scrivono già i pannelli, p.es. `Shared/PannelloCarta.razor`, e fai uguale.)

`app.css` ~1223, `.aiuto-pannello`:
- altezza massima lo schermo meno i margini: `calc(100vh - 2 * var(--s4))` e poi la stessa con `100dvh` (come a ~2685); da 900px il margine è `--s6`.
- larghezza com'è. Il padding in basso si riduce perché `.pannello-corpo` ha già il suo `--s4` sotto.
- la colonna flex SOLO su `.aiuto-pannello:popover-open { display: flex; flex-direction: column; }`: un `display` sulla regola base vincerebbe sul `display: none` del browser e la guida resterebbe sempre aperta.
- nel blocco `@supports not selector(:popover-open)` esistente: la «×» è nascosta (`.aiuto-pannello .chiudi-x { display: none; }`) e l'altezza massima è `none`, perché lì il riquadro sta nel flusso.
- controlla che nessuna regola di `.pannello-testa`, `.pannello-corpo`, `.btn.chiudi-x` venga scavalcata o si perda per ordine o specificità.

Aggiorna il commento in testa a `TestataPagina.razor`: il paragrafo «Niente pulsante di chiusura…» ora è falso. Di' in due righe che la «×» c'è perché su un telefono il riquadro può occupare quasi tutto lo schermo, e che il CSS la nasconde dove popover non esiste.

## 2. Revocata la chiave appena creata, il riquadro «Copia adesso le istruzioni» sparisce
- `Models/ChiaveAgente.cs`, `ChiaveCreata`: `[JsonProperty("id")] public Guid Id { get; set; }` (la funzione del database lo restituisce già: `20261221900000_api_agente.sql:390`).
- `Shared/NuovaChiaveAgente.razor`: un campo `private Guid? creataId;`, valorizzato in `Invia` insieme a `testo`, azzerato in `Azzera`. Metodo pubblico accanto a `TogliErroreCreazione`:
  `public void TogliChiave(Guid id)`: se `creataId == id` chiama `Azzera()` e `StateHasChanged()`. NON sposta il fuoco: lo fa già la sezione, sul titolo «Agenti».
- `Shared/SezioneAgenti.razor`, `Revoca`: chiamalo se `RevocaAsync` è finita senza eccezione (anche con `false`: vuol dire già revocata), oppure se, dopo la rilettura, l'elenco dice che quella chiave ha `RevokedAt` valorizzato. Se la revoca è fallita e la chiave risulta attiva, il riquadro resta. Un'altra chiave revocata non lo tocca.

## 3. Il carattere dei pulsanti
Un `<button>` non eredita il carattere. Metti `font: inherit;` PRIMA di `font-size`/`font-weight` in:
- `Pages/Benvenuto.razor.css` ~232, `.azione`;
- `wwwroot/css/app.css` ~1189, `.aiuto-apri` (il «?» lo disegna `::before`, che ha già font-size e peso suoi).
Gli altri pulsanti li ho già controllati: non toccarli.

## 4. «Non più attive»: il fondo al passaggio ha aria ai lati
`Shared/Richiudibile.razor.css`, `.rich-sezione > .rich-h > .testa-rich` (oggi `padding: 10px 0`). Il fondo deve sporgere di `--s2` per lato e freccia e testo restare dove sono:
`width: calc(100% + 2 * var(--s2)); margin-inline: calc(-1 * var(--s2)); padding: 10px var(--s2);`
Vale anche per «N in corso» in `Shared/BloccoLimiti.razor`, che usa la stessa forma: controlla che nessun contenitore tagli la sporgenza (`overflow: hidden`).

## Verifica
`mcp__synapse__diagnostics` sui file toccati, poi `mcp__synapse__test` con lo stesso `root` e `filter=FullyQualifiedName~ChiaveAgenteTests`. La suite intera la lancia la sessione. `dotnet build|test` in shell è negato; solo se il tool synapse fallisce si rilancia con `SYNAPSE_DOWN=1` davanti, detto nel resoconto.
