# Brief 2: rilievi della revisione, e «Sposta soldi» su una bozza scritta a metà

Radice: `G:\Sviluppo\Eton\.claude\worktrees\66-ti-aiuto-io-639828` (worktree; mai scrivere in `G:\Sviluppo\Eton` fuori da lì).
PROGETTO: nessuno (nessun `CLAUDE.md` di progetto). Commenti in italiano, brevi, solo per il perché non ovvio.
SPECIFICA-UI: guida approvata | `docs/direzione-visiva.html` riga 361 (13px sotto i 400px)
WCAG: 2.1 AA
TEST NUOVO: `GuidaProceduraTests.Sposta_soldi_su_una_bozza_scritta_a_meta_la_disfa_e_porta_la_cifra_nuova`
TEST NUOVO: `GuidaProceduraTests.Se_la_meta_scritta_non_si_toglie_la_cifra_vecchia_non_si_salva`

Nell'albero ci sono già modifiche non committate (brief 1): si parte da lì, non si ripristina nulla.
Budget: nessun file nuovo, nessun tipo nuovo, nessuna dipendenza.
NON toccare: `supabase/`, `docs/`, `storico/`, `handoff/`, `wwwroot/js/`, `Services/`, i `.csproj`. Niente commit, niente browser, niente app.

**Ordine obbligato**: prima i soli due test del punto 1, lanciati sul codice com'è; ricopia per ciascuno la riga di fallimento nel `VERIFICA` come
`test rosso  <nome>: <riga>`. Usano solo API che esistono già, quindi compilano e falliscono. Poi tutto il resto.

## 1. «Sposta soldi» → «Qualcosa di nuovo» con una bozza scritta a metà
Oggi: `Shared/TiAiuto.cs` `Bozze` riporta cifra e provenienza nella bozza, tranne quando un salvataggio è rimasto a metà (`Tentata: true, Finita: false`):
lì scarta in silenzio i valori nuovi e il riepilogo mostra la cifra vecchia. Devono valere sempre quelli nuovi; ciò che era già scritto con la cifra vecchia si
toglie prima (lo fa già `GuidaProcedura.VaiAAsync`).
- `Shared/GuidaProcedura.cs`, `BozzeProcedura`: `internal (string? Importo, Guid? Da, bool DaFuori)? Riporto { get; set; }` (ciò che «Sposta soldi» ha portato e
  che non è ancora nella bozza) e `internal void Riporta()`: se c'è, lo mette in `Parte` con le regole di oggi (importo solo se non vuoto; `DaFuori` →
  `(null, true)`; `Da` non null → `(carta, false)`; altrimenti la provenienza resta) e lo azzera.
- `TiAiuto.Bozze`: se chi ha aperto ha portato qualcosa (importo non vuoto, `da`, o `daFuori`), `sue.Riporto = …`, e se la bozza non è a metà `sue.Riporta()` subito.
  Se non ha portato niente non tocca un `Riporto` rimasto. I tre campi `…DaRiportare` si azzerano come oggi. Il test esistente
  `Sposta_soldi_non_tocca_una_bozza_scritta_a_meta` deve restare verde senza modifiche.
- `GuidaProcedura`: `VaiAAsync`, dopo il blocco che toglie la metà scritta (se quello non riesce esce con `Errore`, come oggi), per `Procedura.Parte` chiama
  `bozze.Riporta()`. `LeggiAsync` (chi apre): dopo la lettura, se la procedura è Parte e c'è un `Riporto`, `await VaiAAsync(Numero)`: il passo resta quello.
  `RileggiAsync` oggi chiama `LeggiAsync`: deve fare la sola lettura, se no si richiamano a vicenda. `AvantiAsync`: subito dopo `Errore = null`, con lo stesso
  Riporto ancora in attesa, `await VaiAAsync(Numero); return null;`: non si salva mai la cifra vecchia, e quella nuova si vede prima di confermarla.
- Aggiorna i commenti che descrivono il comportamento vecchio (`TiAiuto.cs`, sopra il controllo su `Tentata`).
- I test, in fondo a `Eton.Tests/GuidaProceduraTests.cs`, accanto agli altri «Sposta_soldi_…»; helper `ConConto`, `Apri`, `ParteAllaFine`, `ArchivioFinto.Guasto`
  (in `ScrittoreProcedureTests.cs`: la prossima chiamata a quell'operazione fallisce). Le bozze sono quelle di un `TiAiuto` (`aiuto.Bozze("utente", Spazio)`).
  1. Un secondo conto; `ParteAllaFine`, `Guasto = (nameof(IArchivioProcedure.TrasferisciAsync), true)`, `AvantiAsync` → a metà, col trasferimento da 50 scritto.
     `aiuto.Apri(null, Procedura.Parte, "80", <secondo conto>)` e guida nuova su `aiuto.Bozze(...)`: importo «80», `Da` = secondo conto, `Numero` 4, `Errore` null,
     nessun trasferimento nell'archivio. `AvantiAsync` → salva: un solo trasferimento, 80, dal secondo conto, e un solo salvadanaio.
  2. Come sopra, ma prima di riaprire `Guasto = (nameof(IArchivioProcedure.AnnullaTrasferimentoAsync), false)`: la guida nuova ha `Errore?.Frase` uguale a
     `NonTolta`. Il primo `AvantiAsync` (il guasto è passato) torna null, l'importo è «80» e nessun trasferimento è scritto; il secondo salva: un solo trasferimento, da 80.

## 2. Rilievi della revisione
- `Shared/CorniceGuidata.razor.css:118`: `.8125rem` → `var(--t-xs)` (stesso valore, app.css:42).
- `Shared/PassoProcedura.razor`: `ScriviCategoria` e `ScriviNome` spariscono; nel markup `@onclick="() => Scegli(Procedure.Altro)"`, e `Scegli(string)` finisce con
  `return scelta == Procedure.Altro ? Fuoco.InvokeAsync(Guida.CampoDaRiprendere) : OnAvanza.InvokeAsync();` e un commento breve («Altro» apre il campo da scrivere).

## 3. Il fuoco dopo «Mettili da parte» da Carte
Causa: `FoglioAiuto.Avanti` chiude (il fuoco torna su «Sposta soldi»), poi `Annuncia` fa rileggere la pagina Carte, che intanto spegne i suoi pulsanti
(`Fermo`): il pulsante perde il fuoco, e `ScordaFuoco()` annulla la restituzione che `SegnaSpesa.PaginaPronta` farebbe a rilettura finita, perché quella
andrebbe a chi aveva aperto il pannello della spesa. La restituzione serve, ma deve farla il foglio.
- TEST NUOVO: `Chi_annuncia_puo_rendere_il_fuoco_da_se`, dove stanno i test di `SegnaSpesa` (se non ce ne sono, in fondo a `GuidaProceduraTests.cs`): dopo
  `Annuncia(EsitoSegna.DaRileggere(id), () => n++)`, il primo `PaginaPronta()` chiama la funzione e non `FuocoDaRendere`, il secondo niente; con
  `Annuncia(esito)` solo, come oggi scatta `FuocoDaRendere`. Usa una firma nuova: scrivilo e lancialo DOPO aver visto rossi i due test del punto 1 e
  PRIMA di ogni modifica di produzione (qui il rosso è l'errore del compilatore).
- `Shared/SegnaSpesa.cs`: `Annuncia(EsitoSegna esito, Action? rendiFuoco = null)`: chi rende il fuoco a pagina riletta; null = il pannello, come oggi.
  `PaginaPronta` chiama quella funzione se c'è, se no `FuocoDaRendere`; una volta sola. `Apri` e `ScordaFuoco` dimenticano anche la funzione.
- `Shared/FoglioAiuto.razor`: la coda di `Chiudi()` da `if (Aiuto.Aperto) return;` in poi diventa `private async Task RendiFuoco()`, che `Chiudi` attende;
  `Avanti` fa `Pannello.Annuncia(EsitoSegna.DaRileggere(spazio), () => _ = InvokeAsync(RendiFuoco));` e il `ScordaFuoco()` sotto sparisce col suo commento
  (al suo posto uno breve sul perché).

verifica: `mcp__synapse__diagnostics` sui file toccati, poi `mcp__synapse__test` con `root=G:/Sviluppo/Eton/.claude/worktrees/66-ti-aiuto-io-639828`; `dotnet build|test` in
shell lo nega `hooks/build-via-synapse.ps1`, e solo se il tool synapse fallisce si rilancia con `SYNAPSE_DOWN=1` davanti (PowerShell: `$env:SYNAPSE_DOWN=1;`), detto nel resoconto.
