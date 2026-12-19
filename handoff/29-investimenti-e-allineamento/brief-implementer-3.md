# Brief 3 — interfaccia: valore degli investimenti, «Allinea tutto», promemoria dei 30 giorni (unità 29)

PROGETTO: G:\Sviluppo\Eton\CLAUDE.md (se esiste) · convenzioni: italiano nei nomi, nei testi e nei commenti, commenti che dicono il perché; stile dei file vicini.
SPECIFICA-UI: guida approvata il 2026-12-06 | docs/direzione-visiva.md (§4 «Pulsanti», «Campi», «Pannello "Segna una spesa"», §7) e docs/direzione-visiva-area-spese.md (approvata 2026-12-17: «Scheda di budget o fondo», «Rimasto», «Avvertenza del fondo»). Valori che la schermata usa, tutti già nelle classi esistenti: primario fondo `#4c8dff` testo `#04122e` 600 alto 48px raggio 8px (`.btn.primario`); secondario trasparente bordo `#333333` (`.btn`); campo alto 48px, importo nel pannello 64px mono 26px a destra (`.importo-spesa`); pannello da destra `min(440px, 100vw - 48px)` da 900px, dal basso sotto 900px (`.pannello-spesa`); rimasto/valore: positivo `--testo`, zero `--testo-fioco`, negativo `--errore` (`.rimasto`, `.zero`, `.neg`), guadagno positivo in verde `--secondario` (`.verde`); avvertenza: icona 16px in `--errore`, testo 13px (`.avvertenza` + `<Icona Nome="avviso" />`). Fila di pulsanti: `.azioni` (app.css:1014). **Nessuna classe e nessun colore nuovo**, con un'unica eccezione al punto 6.
WCAG: 2.1 AA

## Obiettivo
1. Una sezione investimento mostra versato, valore col suo giorno, guadagno in euro e percentuale (verde sopra, rosso sotto). Senza valore,
   com'è oggi. 2. Il gruppo «Investimenti» di una carta mostra in testa versato, valore e guadagno totali, con una nota piccola se un
   titolo non ha valore (conta il versato). 3. Su una sezione investimento c'è «Aggiorna il valore», diverso da «Allinea saldo» che resta.
   4. «Allinea tutto» sulla pagina Carte e budget apre una procedura un passo per carta. 5. Dopo 30 giorni dall'ultimo allineamento,
   Carte e budget e Home mostrano «Sono passati N giorni dall'ultimo allineamento» col comando che apre la procedura.

## Cosa c'è già (scritto dal brief 2, leggilo prima: non cambiarlo)
`Models/Card.cs`: `Valore` (decimal?), `ValoreAl` (DateTime?), `AllineataIl` (DateTime?). `Services/CalcoliCarte.cs`: `Guadagno`,
`Totali` → `TotaliInvestimenti`, `TestoPercentuale`, `ClasseGuadagno`, `ProvaValore`, `GiorniDallUltimoAllineamento`, `ServePromemoria`,
`PassiAllineamento` → `PassoAllineamento(Voce, Tipo)` con `TipoPasso.Saldo|Valore`, `SaldoAFineDi`, `DifferenzaAllineamento`,
`MotivoAllineamentoBloccato`, `ProvaSaldo`. `Services/CarteRepository.cs`: `AggiornaValoreAsync(cartaId, valore, data)` → bool,
`SegnaAllineataAsync(cartaId)` → bool, `AllineaAsync` (che ora segna anche l'allineamento da sé).

## File da toccare (solo questi)

### 1. `Shared/PannelloValore.razor` — nuovo, «Aggiorna il valore»
Copia la struttura di `Shared/PannelloAllineamento.razor` per intero (velo, aside con `inert`, maniglia, testata con «Chiudi», fieldset
disabilitato quando occupato, piede con errore e «Salva» con la rotella, fuoco all'apertura sul campo e all'invocante alla chiusura,
Escape, `occupato` nel finally, `catch (PostgrestException ex) when (LimitiCampi.Messaggio(ex.Content) is { } leggibile)` poi `catch
(Exception)` con la stessa frase generica). Parametri: `Aperto`, `SpazioId`, `NomeSpazio`, `Voce` (`VoceCarta?`), `Invocante`,
`OnChiudi`, `OnSalvato`. Titolo `Aggiorna il valore`. Corpo, in `campi-spesa campi-ricorrente`:
- `<p class="spiega">Scrivi quanto vale oggi @Nome, come lo vedi nell'app della banca o del broker. Non è un movimento: il versato resta quello.</p>`
  e, se la carta ha già un valore, una seconda `spiega`: «Ultimo valore segnato: X € al gg/mm/aaaa.» (`Denaro.Testo`, `Testi.DataSola`).
- campo «Valore di oggi» (stessa `input` del «Saldo vero», `importo-spesa dato`, `inputmode="decimal"`, placeholder `0,00`); se scritto e
  non valido per `CalcoliCarte.ProvaValore`: `<p class="errore-campo">Scrivi un importo, zero o più, per esempio 1234,56.</p>`.
- campo «Data» come in PannelloAllineamento (righe 33-45, con `DataRagionevole`; nessun «Motivo»).
- in `aria-live="polite"`, con valore valido: `<dl class="allineamento">` con «Versato» (il `Saldo` della voce) e «Guadagno»
  (`<span class="num @CalcoliCarte.ClasseGuadagno(euro)">` col segno «+» se > 0, «−» via `Cifra` se < 0, poi ` €` e, se la percentuale non
  è null, ` · ` + `TestoPercentuale`).
- `Salva` abilitato con valore valido e data ragionevole; chiama `Carte.AggiornaValoreAsync(carta.Id, valore, data)`; se torna false:
  errore «Questo investimento non c'è più o non puoi modificarlo: chiudi e ricarica la pagina.»; altrimenti `OnSalvato`, poi `OnChiudi`.
- Non serve `AuthState`.

### 2. `Shared/PannelloAllineaTutto.razor` — nuovo, la procedura guidata
Stessa struttura di pannello (velo, aside, maniglia, testata, fieldset, piede, fuoco, Escape, occupato nel finally, catch come sopra).
Parametri: `Aperto`, `SpazioId`, `NomeSpazio`, `Voci` (`IReadOnlyList<VoceCarta>`: le voci della pagina, archiviate comprese), `Dati`
(`DatiCarte?`), `Fermo` (bool: la pagina sta rileggendo), `Invocante`, `OnChiudi`, `OnSalvato`.
Stato: `passi` = lista di `(Guid Chiave, TipoPasso Tipo)` presa **all'apertura** (passaggio da chiuso ad aperto, come
`OnParametersSet` di PannelloAllineamento righe 141-150) da `CalcoliCarte.PassiAllineamento(Voci)`; `indice`; `testo` del campo; `esiti`
= `Dictionary<Guid, string>` (cosa è cambiato, per passo confermato); `finito`.
La voce del passo corrente si cerca **a ogni render** in `CalcoliCarte.ConSezioni(Voci)` per chiave (i dati si rileggono dopo ogni
conferma); se non c'è più: `spiega` «Questa carta non c'è più.» e solo «Salta».
- Testata: `<p class="pannello-etichetta">In @NomeSpazio · passo @(indice + 1) di @passi.Count</p>`, `<h2>Allinea tutto</h2>`; nel
  riepilogo l'etichetta dice solo «In @NomeSpazio».
- Nessun passo: `spiega` «Non c'è niente da allineare: crea una carta per cominciare.» e il piede ha solo «Chiudi» (primario pieno).
- **Passo Saldo** (carta o salvadanaio): `<p class="spiega"><strong>@Nome</strong> · @(salvadanaio ? "salvadanaio" : "carta"). Scrivi il
  saldo che vedi nella banca o nell'app: Eton registra la differenza come un movimento da fuori o verso fuori.</p>`; `<dl
  class="allineamento">` con «In Eton adesso» = `CalcoliCarte.SaldoAFineDi(id, Dati, DateTime.Today)` (segno «−» e `Cifra` come
  PannelloAllineamento riga 64); campo «Saldo vero» (come PannelloAllineamento riga 26, errore come riga 30); se
  `MotivoAllineamentoBloccato(carta, DateTime.Today)` non è null, `errore-campo` col motivo e niente «Conferma»; con saldo valido, in
  `aria-live`, la differenza come righe 55-70 di PannelloAllineamento (o «Il saldo è già giusto.»).
- **Passo Valore** (investimento): `spiega` `<strong>@Nome</strong> · investimento. Scrivi quanto vale oggi.`; `dl.allineamento` con
  «Versato» e «Valore segnato» (`X € al gg/mm/aaaa`, oppure «mai segnato»); campo «Valore di oggi» con `ProvaValore` e l'errore del punto 1;
  con valore valido, il guadagno come al punto 1.
- La data è sempre oggi: in fondo al corpo di ogni passo `<p class="spiega">Tutto con la data di oggi.</p>`.
- **Piede**: errore; poi `<div class="azioni">` con «Indietro» (`btn compatto`, disabilitato al primo passo) e «Salta» (`btn compatto`);
  poi «Conferma» (`btn primario pieno`, con rotella e «Salvo…» come «Salva»), abilitato solo con il campo valido, nessun motivo di blocco,
  `!Fermo` e `!occupato` (`Fermo`: finché la pagina non ha riletto, il saldo «in Eton» potrebbe essere vecchio e una seconda conferma
  registrerebbe la differenza due volte).
- **Conferma Saldo**: differenza = `DifferenzaAllineamento(id, Dati, DateTime.Today, vero)`; se ≠ 0 `Carte.AllineaAsync(SpazioId, autore,
  id, differenza, DateTime.Today, "Allineamento")` (autore da `AuthState.GetUserIdAsync`, come PannelloAllineamento righe 197-201),
  esito «saldo da X € a Y €»; se = 0 `Carte.SegnaAllineataAsync(id)`, esito «saldo già giusto, X €». **Conferma Valore**:
  `Carte.AggiornaValoreAsync(id, valore, DateTime.Today)` (false → errore come al punto 1, e il passo non avanza), esito «valore da X € a Y
  €» o «valore Y €» se prima non c'era. Dopo la scrittura: `esiti[id] = …`, `await OnSalvato.InvokeAsync()`, campo vuoto, passo dopo
  (o `finito` dopo l'ultimo), fuoco sul campo del passo nuovo (come `mettiFuoco`). Ciò che è confermato resta anche uscendo a metà.
- **Salta**: passo dopo senza scrivere. **Indietro**: passo prima (dal riepilogo, torna all'ultimo passo); il campo si svuota.
- **Riepilogo** (`finito`): `<p class="spiega">@(esiti.Count == 0 ? "Non hai cambiato niente." : "Ecco cosa è cambiato.")</p>` e un
  `<dl class="allineamento">` con una riga per passo: `<dt>` il nome, `<dd>` l'esito o «saltato». Piede: «Indietro» (in `.azioni`) e
  «Chiudi» primario pieno che chiama `OnChiudi`.
- «Chiudi» in testata ed Escape chiudono in ogni momento (non durante `occupato`).
- Gli importi nei testi di esito con `Denaro.Testo` e il segno «−» vero per i negativi.

### 3. `Shared/SchedaCarta.razor`
- Parametro nuovo `[Parameter] public EventCallback<ElementReference> OnAggiornaValore { get; set; }` (con `<summary>`), un
  `ElementReference pulsanteValore` accanto agli altri (riga 129).
- Nelle azioni (righe 77-96), subito dopo «Trasferisci»: se `Voce.Carta is { Kind: TipoCarta.Investimento }` (e non archiviata: siamo già
  dentro `!Voce.Archiviata`) `<button type="button" class="btn compatto" @ref="pulsanteValore" @onclick="() =>
  OnAggiornaValore.InvokeAsync(pulsanteValore)" disabled="@Fermo">Aggiorna il valore</button>`. «Allinea saldo» resta com'è.

### 4. `Pages/Budget.razor` (Carte e budget)
- **Aiuto** (riga 20): sostituisci il paragrafo con: «Salvadanai e investimenti sono sezioni di una carta: ci sposti i soldi con un
  trasferimento, che non conta nel mese. Per un investimento vedi quanto hai versato e, se lo segni con «Aggiorna il valore», quanto vale
  oggi e quanto ci guadagni.» e aggiungi dopo: «Allinea tutto ti porta carta per carta a controllare saldi e valori. Se passano 30 giorni
  dall'ultimo allineamento, te lo ricordiamo qui e nella pagina iniziale.»
- **Promemoria**: subito dopo `<p class="sottotitolo">` (riga 50), se `datiCarte` non è null e
  `CalcoliCarte.ServePromemoria(giorni)` con `giorni = CalcoliCarte.GiorniDallUltimoAllineamento(datiCarte.Carte, Spazi.Attivo.Id,
  DateTime.Today)`: `<p class="avvertenza"><Icona Nome="avviso" /><span>Sono passati @giorni giorni dall'ultimo allineamento.</span>
  <button type="button" class="btn compatto" @ref="pulsantePromemoria" @onclick="() => ApriAllineaTutto(pulsantePromemoria)"
  disabled="@rileggendo">Allinea tutto</button></p>`.
- **«Allinea tutto»** nelle azioni della sezione Carte (righe 146-155): dopo «Nuova carta», quando `schede.Count > 0`: `<button
  type="button" class="btn compatto" @ref="pulsanteAllineaTutto" @onclick="() => ApriAllineaTutto(pulsanteAllineaTutto)"
  disabled="@rileggendo">Allinea tutto</button>`.
- **Testa di una sezione investimento** (`TestaSezione`, righe 489-492): se `v.Carta is { Kind: TipoCarta.Investimento, Valore: { }
  valore, ValoreAl: { } al }`: sotto il nome `<small>investimento · valore al @Testi.DataSola(al)</small>`; numero grande = il valore
  (`rimasto @CalcoliBudget.ClasseRimasto(valore)`) con `<small>€ valore</small>`; poi `<span class="bf-di">versato <span
  class="num"><Cifra Valore="v.Saldo" /></span>&#160;€ · <span class="num @CalcoliCarte.ClasseGuadagno(euro)">@(euro > 0 ? "+" :
  null)<Cifra Valore="euro" />&#160;€@(perc is { } p ? " · " + CalcoliCarte.TestoPercentuale(p) : null)</span></span>` con `(euro, perc)
  = CalcoliCarte.Guadagno(v.Saldo, valore)`. Altrimenti com'è oggi.
- **Gruppo Investimenti** (`CorpoSezioni`, righe 495-521): per gli investimenti il gruppo non usa più `Gruppo("Investimenti · versato",
  …)` ma una testa propria con `var t = CalcoliCarte.Totali(voce.Sezioni)`: `<div class="bf-riporto"><span>Investimenti</span><span
  class="num"><Cifra Valore="t.Valore" />&#160;€</span></div>` seguito da `<p class="bf-periodo">versato <Cifra Valore="t.Versato" />&#160;€
  · guadagno <span class="@CalcoliCarte.ClasseGuadagno(t.Guadagno)">@(t.Guadagno > 0 ? "+" : null)<Cifra Valore="t.Guadagno" />&#160;€@(t.Percentuale
  is { } p ? " · " + CalcoliCarte.TestoPercentuale(p) : null)</span>@(t.SenzaValore > 0 ? $" · {t.SenzaValore} senza valore segnato: conta il versato" : null)</p>`,
  poi le schede come fa `Gruppo`. Il numero di destra e le cifre dicono «valore»: `aria-label` o testo per lettori sullo span di destra
  come la `solo-lettori` di riga 79 («Valore: »). I salvadanai restano col loro `Gruppo`. Evita di duplicare il ciclo delle schede:
  estrai le schede da `Gruppo` in un `RenderFragment` riusato dalle due teste (un solo frammento, due chiamanti).
- **Schede delle sezioni** (riga 511-512): aggiungi `OnAggiornaValore="r => ApriValore(s, r)"`.
- **Pannelli** (dopo riga 278): `<PannelloValore Aperto="@pannelloValoreAperto" SpazioId=… NomeSpazio=… Voce="@voceInValore"
  Invocante="@invocante" OnChiudi="ChiudiPannelloValore" OnSalvato="SuSalvato" />` e `<PannelloAllineaTutto
  Aperto="@pannelloAllineaTuttoAperto" SpazioId=… NomeSpazio=… Voci="@voci" Dati="@datiCarte" Fermo="@rileggendo" Invocante="@invocante"
  OnChiudi="ChiudiPannelloAllineaTutto" OnSalvato="SuSalvato" />`.
- **Codice**: campi `pannelloValoreAperto`, `pannelloAllineaTuttoAperto` (aggiungili anche all'azzeramento di riga 377), `voceInValore`,
  `pulsanteAllineaTutto`, `pulsantePromemoria`; metodi `ApriValore(VoceCarta, ElementReference)`, `ApriAllineaTutto(ElementReference)`,
  `ChiudiPannelloValore`, `ChiudiPannelloAllineaTutto`, come `ApriAllineamento`/`ChiudiPannelloAllineamento` (righe 616-638).
- **Apertura da Home**: `[SupplyParameterFromQuery(Name = "allinea")] public bool? Allinea { get; set; }` (forma di
  `Pages/Spese.razor:342`); quando la pagina ha le carte lette per la prima volta (`datiCarte` non null, `caricato`) e `Allinea == true`,
  apri la procedura una volta sola (un campo `allineaDaIndirizzoFatto`), con `invocante = null`. Il posto giusto è un override di
  `OnAfterRenderAsync` che chiama prima `await base.OnAfterRenderAsync(firstRender)` (PaginaRegistro lo usa, `Shared/PaginaRegistro.cs:178-181`),
  poi apre e `StateHasChanged()`.

### 5. `Pages/Home.razor`
- `@inject CarteRepository Carte`.
- Campo `private int? giorniAllineamento;` e `private int generazioneAllineamento;`, azzerato a null dove si azzera `fondiHome` (riga 440).
- Metodo `LeggiAllineamento(Guid spazioId, int mia)` con la stessa forma di `LeggiFondi` (righe 532-545): `var carte = await
  Carte.ElencaAsync(spazioId); var giorni = CalcoliCarte.GiorniDallUltimoAllineamento(carte, spazioId, DateTime.Today);` scritto solo se
  `mia == generazione && miaAll == generazioneAllineamento`; errore → `Diagnostica.ErroreGestito($"[Home] Allineamento non letto: …")`.
  Chiamato subito dopo `await LeggiFondi(spazio.Id, mia, "letti");` (riga 527), poi `StateHasChanged()`.
- Markup: subito prima del blocco della scheda «Fondi» (riga 182), se `CalcoliCarte.ServePromemoria(giorniAllineamento)`: `<p
  class="avvertenza"><Icona Nome="avviso" /><span>Sono passati @giorniAllineamento giorni dall'ultimo allineamento.</span> <a class="btn
  compatto" href="expenses/budgets?allinea=true">Allinea tutto</a></p>`.

### 6. `wwwroot/css/app.css` — l'unica eccezione
Il riepilogo `dl.allineamento` oggi ha lo stile solo in `Shared/PannelloAllineamento.razor.css` (CSS isolato: non arriva ai due pannelli
nuovi). Aggiungi in fondo ad `app.css`, sotto un commento che dice perché, le stesse regole di quel file rese globali (`.allineamento`,
`.allineamento > div`, `.allineamento dt, .allineamento dd`, `.allineamento dd`, `.allineamento .verde`), più `.allineamento .neg {
color: var(--errore); }` per il guadagno negativo. **Non toccare** `Shared/PannelloAllineamento.razor.css` (resta com'è).

## NON toccare
`Services/*` (salvo leggere), `Models/*`, `Shared/PannelloAllineamento.razor` e il suo `.razor.css`, `Shared/PannelloCarta.razor`,
`Services/CalcoliSpese.cs`, `Services/CalcoliBudget.cs`, `Services/CalcoliFondo.cs`, ogni SQL, `handoff/PIANO.md`, `handoff/CODA.md`.
Nessun `git add`/`commit`.

## Budget di complessità
Due componenti nuovi (i due pannelli), nessun servizio o classe C# nuova; nessun helper con un solo chiamante salvo il frammento delle
schede condiviso del punto 4; niente JS.

verifica: `mcp__synapse__diagnostics` sui file toccati, poi `mcp__synapse__build`/`test`; `dotnet build|test` in shell lo nega
`hooks/build-via-synapse.ps1`, e solo se il tool synapse fallisce si rilancia con `SYNAPSE_DOWN=1` davanti (PowerShell:
`$env:SYNAPSE_DOWN=1;`), detto nel resoconto. I test devono restare tutti verdi.
