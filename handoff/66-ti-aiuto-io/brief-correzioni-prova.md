# Brief: sette correzioni dopo la prova nel browser della 66

Radice: `G:\Sviluppo\Eton\.claude\worktrees\66-ti-aiuto-io-639828` (worktree; mai scrivere in `G:\Sviluppo\Eton` fuori da lì).
PROGETTO: nessuno (nessun `CLAUDE.md` di progetto). Commenti in italiano, brevi, solo per il perché non ovvio.
SPECIFICA-UI: guida approvata | `docs/direzione-visiva.html` righe 303, 360-361 (valori copiati al punto 4).
WCAG: 2.1 AA
TEST NUOVO: `GuidaProceduraTests.Tornando_a_un_nome_scritto_a_mano_si_riprende_dal_suo_campo` (punto 5)

Budget: nessun file nuovo, nessun tipo nuovo, nessuna dipendenza. Un helper solo dove è scritto qui.
NON toccare: `supabase/`, `docs/`, `storico/`, `handoff/`, `wwwroot/js/`, `Services/MarkdownRenderer.cs`, i `.csproj`. Niente commit, niente browser, niente app.

**Ordine obbligato**: prima il solo test del punto 5, lanciato sul codice di prima (non compila: va bene, è il rosso); ricopia la riga d'errore
nel `VERIFICA` come `test rosso  <nome>: <riga>`. Poi tutto il resto.

## 1. Il fuoco alla chiusura
Causa: in `Shared/FoglioAiuto.razor` `Chiudi()` (circa riga 220) senza una finestra aperta `chiusura` è già finita, quindi `FocusAsync` parte nella parte
sincrona dell'evento, prima che Blazor ridisegni: `MainLayout` tiene ancora `inert` su menu e pagina e il fuoco non attacca.
- `Shared/PannelloSpesa.razor`, accanto a `FuocoAlSegnaAsync`: nuovo `internal static async Task<bool> FuocoAltroveAsync(IJSRuntime js, string dentro)`:
  vero se il fuoco è su un elemento che non corrisponde al selettore `dentro`; contiene il
  `document.body.matches(":has(:focus:not(<dentro>))")` col suo `catch (JSException)` → `false` e il commento sui browser senza `:has()`.
  Lo usano `RendiFuocoAsync` (stesso file, selettore `[aria-labelledby='pannello-spesa-titolo'] *`) e `Shared/Intervista.razor` `Chiudi`
  (circa riga 334, selettore `dialog.guida *`) al posto della loro copia: comportamento identico a oggi.
- `FoglioAiuto.Chiudi()`: dopo `await chiusura;` aggiungi `await Task.Yield();` con un commento sul perché (il ridisegno che toglie `inert`);
  resta il controllo `if (Aiuto.Aperto) return;`, poi
  `if (await PannelloSpesa.FuocoAltroveAsync(JS, "[aria-labelledby='aiuto-titolo'] *, dialog.guida *")) return;` (un altro pannello può averlo già
  preso: è il caso di «Il saldo non è giusto?» aperto stando già su Carte). Poi il resto com'è.
- `Pages/Budget.razor`, `OnAfterRenderAsync` (circa riga 640): aperto dall'indirizzo, `invocante` è null e alla chiusura il fuoco resta su body.
  Diventa `pulsanteAllineaTutto` (riga 155, il pulsante della pagina che apre lo stesso pannello), ma null se non è mai stato reso
  (`pulsanteAllineaTutto.Context is null`): con un riferimento vuoto `FocusAsync` lancerebbe InvalidOperationException, che il pannello non cattura.

## 2. Il doppio tocco su «Cambia»
Causa: il secondo tocco preme la riga «Cambia» del passo appena comparso. La difesa c'è solo sul piede (`CorniceGuidata.DalPiede`, 400 ms).
- `Shared/CorniceGuidata.razor`: `internal static bool AppenaCambiato(long alle) => Environment.TickCount64 - alle < FinestraDoppioTocco;`, usato anche da `DalPiede`.
- `Shared/PassoProcedura.razor`: in `OnParametersSet…` segna `Environment.TickCount64` quando `(Guida, Guida.Numero)` cambia (`Guida` è un oggetto mutabile: si
  confronta col valore visto l'ultima volta). Finché `AppenaCambiato`, non fanno niente: le righe «Cambia», i tre `Scegli`, `ScriviCategoria`, `ScriviNome`. Il
  controllo va PRIMA di ogni modifica della bozza (un tocco scartato non deve lasciare una scelta cambiata). Non su Invio né su «Usa».
  Le righe «Cambia» oggi chiamano `OnCambia` dal markup: passano da un metodo `Cambia(int passo)`.

## 3. Il testo dopo la X della proposta del saldo
`Shared/InvitoIntervista.razor` riga 186: «Va bene. Quando vuoi, trovi tutto in «Ti aiuto io», nel menu.» (vero sia col foglio «Altro» sia con la colonna).

## 4. «Abbigliamento» si spezza nella tessera
Misurato con Inter 600: 98,3 px a 14px, 91,4 a 13px; lo spazio oggi è 95. La guida (riga 303) vuole `padding: 10px 2px`, e (riga 361)
sotto i 400px, nella cornice delle domande, `font-size: 13px`.
- `wwwroot/css/app.css`: in `.tessere .tessera > span` (riga 2798) e `.tessera-tocco` (2828) il padding orizzontale diventa `2px` (il verticale resta) e si aggiunge
  `hyphens: auto` accanto a `overflow-wrap: anywhere` (un nome più lungo va a capo per sillabe dove il browser sa farlo; la pagina è `lang="it"`).
- `Shared/CorniceGuidata.razor.css`, nel `@media (max-width: 399px)` che c'è già (riga con `.scheda { padding: 16px; }`):
  `.g-foglio ::deep .tessera-tocco, .g-foglio ::deep .tessera-altre { font-size: .8125rem; }`. Controlla la specificità contro `.tessera-altre.nuova` di app.css:
  «Scrivi una categoria nuova» nella guida (riga 361) prende anch'essa 13px.

## 5. Il campo della categoria nuova sotto il piede
Tornando al passo 1 con «Scrivi una categoria nuova» (o «Altro» in «Mettere da parte») già scelto, il fuoco va sul titolo e il campo può restare sotto il piede.
- `Shared/GuidaProcedura.cs`: `public string? CampoDaRiprendere`: il selettore del campo scritto a mano del primo passo: `"[data-campo=libera]"` se
  `quale` è Meno, `Numero` è 1 e `Meno.Scelta == Procedure.Altro`; `"[data-campo=libero]"` se Parte, 1 e `Parte.Scelto == Procedure.Altro`; altrimenti null
  (anche con `Dati` null o `SenzaConto`: il campo non c'è).
- `Shared/PassoProcedura.razor`: quando il passo cambia (stesso punto del §2) e `CampoDaRiprendere` non è null, `await Fuoco.InvokeAsync(selettore)`: la cornice, che
  legge la richiesta dopo il disegno, ci mette il fuoco e il browser lo porta in vista. `Fuoco` deve restare un EventCallback.
- Il test nuovo in `Eton.Tests/GuidaProceduraTests.cs` (helper `Apri`, `ConConto` in testa al file): per le due procedure, a mano al passo 1 → il
  selettore; con una scelta dall'elenco → null; andati al passo 2 → null; tornati al passo 1 con `VaiAAsync(1)` → di nuovo il selettore.

## 6. Invio porta avanti
In `Shared/PassoProcedura.razor` Invio manda avanti nel campo della categoria (riga 52) e non altrove. Aggiungi lo stesso `@onkeydown` ai due campi che sono
l'ultima cosa da scrivere del loro passo: l'importo di (Meno, 2) e «Come lo chiami» di (Parte, 1). Tre usi: un metodo solo `Invio(KeyboardEventArgs e)`. Non
sull'importo di (Parte, 3) né su «Quanto ti serve»: sotto hanno altre scelte.

## 7. Lo stipendio non salvato
`Shared/Intervista.razor`: chi tocca «Spendere meno in qualcosa» con lo stipendio non salvato legge «Non è stato possibile salvare…» e non capisce che cosa.
In `Salva` il `catch` passa anche `cosa` a `Fallito`, che per una `VoceMensile` con `Entrata` vera dice: «Lo stipendio non è ancora salvato: riprova fra un
momento. Quello che hai scritto è ancora qui.» Prima, come oggi, `LimitiCampi.Messaggio`. Le altre frasi e l'altro chiamante (`TogliConto`) restano come sono.

verifica: `mcp__synapse__diagnostics` sui file toccati, poi `mcp__synapse__test` con `root=G:/Sviluppo/Eton/.claude/worktrees/66-ti-aiuto-io-639828`; `dotnet build|test` in
shell lo nega `hooks/build-via-synapse.ps1`, e solo se il tool synapse fallisce si rilancia con `SYNAPSE_DOWN=1` davanti (PowerShell: `$env:SYNAPSE_DOWN=1;`), detto nel resoconto.
