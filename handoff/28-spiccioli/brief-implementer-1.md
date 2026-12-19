# Brief A — spiccioli, codice C# (unità 28)

PROGETTO: G:\Sviluppo\Eton\CLAUDE.md (se esiste) · convenzioni: italiano nei nomi e nei commenti, commenti che dicono il perché; stile dei file vicini.
SPECIFICA-UI: guida approvata il 2026-12-06 | docs/direzione-visiva.md (§4 «Pulsanti», «Pannello "Segna una spesa"», §7) e docs/direzione-visiva-area-spese.md (approvata 2026-12-17). Nessun CSS nuovo: solo classi già esistenti (`pannello-corpo`, `campi-spesa campi-ricorrente`, `campo`, `etichetta-campo`, `spiega`, `errore`, `btn`, `btn primario pieno`, `occupato`, `ruota`, `dato`). Pulsante primario = «Sì», secondario = «No»; bersagli ≥ 44px (sono già 48px con `.btn`).
WCAG: 2.1 AA

## Obiettivo
Una carta di pagamento può avere «Spiccioli verso» = una sua sezione (salvadanaio o investimento), o nessuna. Quando dal pannello «Segna una spesa» si salva una spesa NUOVA, di una volta sola, pagata con una carta che ha «Spiccioli verso», e l'arrotondamento all'euro superiore dà più di zero, il pannello non si chiude: mostra la domanda «Metti 0,90 € di spiccioli in Investimenti?» con «Sì, mettili» e «No». Sì → trasferimento carta → sezione con la data della spesa e nota «Spiccioli»; No → niente.

## File da toccare (solo questi)
1. `Models/Card.cs` — nuova proprietà, dopo `ParentId` (riga 36):
   ```csharp
   // La sezione di questa carta in cui mettere gli spiccioli delle spese (arrotondamento all'euro); null = nessuna.
   // Solo in update: una carta nuova non ha ancora sezioni, e il grant di insert non la comprende.
   [Column("roundup_to_id", ignoreOnInsert: true)] public Guid? SpiccioliVerso { get; set; }
   ```
2. `Services/CalcoliCarte.cs` — due metodi pubblici statici nuovi in `CalcoliCarte`, dopo `ProvaSaldo` (riga 151):
   ```csharp
   /// <summary>Quanto manca all'euro superiore, in centesimi interi: 1,10 → 0,90; 2,00 → 0; 0,01 → 0,99. Lancia
   /// ArgumentOutOfRangeException se l'importo non è maggiore di zero o ha più di due decimali.</summary>
   public static decimal Spiccioli(decimal importo)
   /// <summary>La domanda degli spiccioli per una spesa di <paramref name="importo"/> pagata con <paramref name="cartaId"/>,
   /// o null: la carta (fra <paramref name="carte"/>) è di pagamento, non archiviata, senza fondo, con SpiccioliVerso; la
   /// sezione è fra le carte, con ParentId = la carta, stesso SpaceId, Kind diverso da pagamento, non archiviata; gli spiccioli > 0.</summary>
   public static (Card Sezione, decimal Importo)? DomandaSpiccioli(Guid cartaId, IReadOnlyList<Card> carte, decimal importo)
   ```
   Calcolo di `Spiccioli`: `var centesimi = importo * 100m;` se `importo <= 0` o `centesimi != decimal.Truncate(centesimi)` → `throw new ArgumentOutOfRangeException(nameof(importo), …)`; poi `var resto = (100 - (long)centesimi % 100) % 100; return resto / 100m;`. Niente `Math.Ceiling` su decimali.
   `DomandaSpiccioli` NON lancia: se l'importo non è valido per `Spiccioli` (≤ 0 o tre decimali) torna null (controllo prima, non try/catch).
3. `Shared/SegnaSpesa.cs` — in `EsitoSegna` (riga 111) un factory accanto a `Singola` (riga 116):
   ```csharp
   /// <summary>Gli spiccioli messi dopo una spesa: stessa spesa e stesso tipo, testo dell'avviso diverso.</summary>
   public static EsitoSegna Spiccioli(EsitoSegna spesa, decimal importo, string sezione)
       => spesa with { Titolo = "Spiccioli", Dettaglio = $"{Denaro.Testo(importo)} € in {sezione}" };
   ```
4. `Services/CarteRepository.cs` — `AggiornaAsync` (riga 62) prende un parametro in più, obbligatorio, in fondo: `Guid? spiccioliVerso`, e scrive sempre `.Set(c => c.SpiccioliVerso!, spiccioliVerso)` nello stesso UPDATE (come `ParentId` a riga 71). Il trigger del database guarda la colonna solo se il valore cambia, quindi riscriverla uguale non fa niente. Aggiorna il `<summary>`. Niente metodi nuovi: il trasferimento degli spiccioli usa `TrasferisciAsync` (riga 140) com'è.
5. `Shared/PannelloCarta.razor` — l'impostazione:
   - parametro nuovo `[Parameter] public IReadOnlyList<VoceCarta> Sezioni { get; set; } = [];` («le sezioni della carta in gestione, archiviate comprese»); proprietà privata `SezioniAttive` = quelle con `!Archiviata`.
   - campo `private string spiccioli = "";` (il Guid come testo, "" = nessuna), come `madre` a riga 150.
   - markup: subito dopo il blocco della casella «È la carta principale» (righe 87-93), dentro `campi-spesa`: se `Carta is not null && !IsSezione && corrente is { Archived: false } && SezioniAttive.Count > 0`:
     ```razor
     <label class="campo">
         <span class="etichetta-campo">Spiccioli verso</span>
         <select @bind="spiccioli">
             <option value="">Nessuna</option>
             @foreach (var s in SezioniAttive) { <option value="@s.Chiave">@s.Nome</option> }
         </select>
     </label>
     <p class="spiega">Quando segni una spesa con questa carta, Eton ti chiede se arrotondarla all'euro e mettere la differenza qui. Con «Nessuna» non chiede niente.</p>
     ```
   - `OnParametersSet` (riga 195): `spiccioli = Carta?.SpiccioliVerso is { } s && SezioniAttive.Any(x => x.Chiave == s) ? s.ToString() : "";` (una sezione non più valida — archiviata o spostata — si mostra come «Nessuna»).
   - `Aggiorna` (riga 279): `Guid? spiccioliScelti = !IsSezione && Guid.TryParse(spiccioli, out var g) ? g : null;` la condizione di scrittura diventa `nomeNuovo != corrente.Name || cambioTipo is not null || spiccioliScelti != corrente.SpiccioliVerso`, e la chiamata passa `spiccioliScelti`.
   - `EsitoScrittura`, ramo Conflitto (righe 319-326): ricarica anche `spiccioli` dalla carta nuova con la stessa regola di `OnParametersSet` (la stessa espressione: se si ripete, un metodo privato `SpiccioliDi(Card?)` usato nei due punti va bene).
6. `Pages/Budget.razor` — una sola modifica, riga 268-272: al `<PannelloCarta …>` aggiungi `Sezioni="@(voci.FirstOrDefault(v => v.Chiave == cartaInGestione?.Id)?.Sezioni ?? [])"` (se il compilatore non accetta `[]` lì, `Array.Empty<VoceCarta>()`). Nient'altro in quel file.
7. `Shared/PannelloSpesa.razor` — la domanda. Unico punto dove nasce una spesa nuova: `Salva`, ramo `default` (riga 489-493).
   - campo `private IReadOnlyList<Card> carteLette = [];` assegnato in `LeggiPagateConAsync` insieme a `voci` (riga 439: `carteLette = carte;`), e azzerato a `[]` dove si azzera `voci` al cambio di spazio (riga 418).
   - tipo privato nel `@code`: `private sealed record Domanda(EsitoSegna Spesa, Guid Autore, Guid CartaId, Card Sezione, decimal Importo, DateTime Data);` e campo `private Domanda? domanda;` — l'unico tipo nuovo del brief.
   - in `Salva`, ramo default, dopo `CreaAsync`: `if (carta is { } c && CalcoliCarte.DomandaSpiccioli(c, carteLette, creata.Amount) is { } d) domanda = new(esito, pagante, c, d.Sezione, d.Importo, creata.SpentOn);` (esito già assegnato prima). Lo svuotamento dei campi resta com'è; `MostraAvviso(esito)` resta; poi **solo se `domanda is null`** `Stato.Chiudi(); Stato.Annuncia(esito);` — con la domanda il pannello resta aperto e l'annuncio aspetta la risposta (Spese.razor, `SuSegnata`, può navigare ai budget: chiuderebbe il pannello con la domanda aperta). Con la domanda, metti il fuoco sul pulsante «Sì» dopo il render (flag + `ElementReference`, come `mettiFuocoImporto`/`campoImporto`, righe 236-237 e 325-329); nel `finally` (riga 529) `mettiFuocoImporto = true` solo se `domanda is null`.
   - metodo `private void ChiudiDomanda(EsitoSegna annuncio)`: `domanda = null; errore = null; Stato.Chiudi(); Stato.Annuncia(annuncio);`.
   - «No», Esc, «Chiudi», clic sul velo, cambio di pagina (`SuNavigazione`, riga 318) con la domanda aperta e `!occupato` → `ChiudiDomanda(domanda.Spesa)`: la spesa è segnata, gli spiccioli no. Instrada `ChiudiSeLibero` (riga 353) e `SuNavigazione` di conseguenza. In `SuCambiato` (riga 276): se `!Stato.Aperto && domanda is not null` → annuncia `domanda.Spesa` e azzera (chiusura arrivata da fuori).
   - «Sì, mettili» → `private async Task MettiSpiccioli()`: guardia `occupato`/`domanda is null`; `occupato = true; errore = null;` `await Carte.TrasferisciAsync(spazio, d.Autore, d.CartaId, d.Sezione.Id, d.Importo, d.Data, "Spiccioli");` con lo spazio di `d.Spesa.SpazioId`; riuscito → `var spiccioli = EsitoSegna.Spiccioli(d.Spesa, d.Importo, d.Sezione.Name); MostraAvviso(spiccioli); ChiudiDomanda(spiccioli);`. Errori, sullo schema di `PannelloCarta.Esegui` (righe 355-371), testo dell'eccezione in `Diagnostica.ErroreGestito("[Spese] Spiccioli non messi: …")`:
     - `PostgrestException` con `CalcoliCarte.RifiutoDelleRegole(ex.Content)` → `errore = "La spesa è segnata, gli spiccioli no: la carta o la sezione non si possono più usare (archiviata o spostata).";`
     - ogni altra eccezione → `errore = "La spesa è segnata, gli spiccioli no: il database non è stato raggiunto. Riprova, oppure scegli «No».";`
     - `finally { occupato = false; }`. Con l'errore la domanda resta, i pulsanti riprovano o rinunciano.
   - markup: con `domanda is not null` il titolo h2 (riga 22) dice «Spiccioli» (l'etichetta sopra resta); al posto del `<fieldset class="pannello-corpo">` (righe 26-187) rendi
     ```razor
     <div class="pannello-corpo">
         <p>Metti <span class="dato">@Denaro.Testo(domanda.Importo)&#160;€</span> di spiccioli in @domanda.Sezione.Name?</p>
         <p class="spiega">La spesa è segnata. Gli spiccioli arrotondano la spesa all'euro e passano dalla carta a @domanda.Sezione.Name con un trasferimento, che non conta nel mese.</p>
     </div>
     ```
     e nel `pannello-piede` (righe 188-197), al posto di «Salva»: l'errore com'è, poi `<button type="button" class="btn primario pieno @(occupato ? "occupato" : null)" aria-busy=… @onclick="MettiSpiccioli" disabled="@occupato" @ref="pulsanteSi"><span class="ruota" aria-hidden="true"></span>@(occupato ? "Metto…" : "Sì, mettili")</button>` e `<button type="button" class="btn pieno" @onclick="NoSpiccioli" disabled="@occupato">No</button>` (con `NoSpiccioli` = `if (!occupato && domanda is { } d) ChiudiDomanda(d.Spesa);`). Il form originale non si tocca: è solo il ramo `else`.
   - `@using Supabase.Postgrest.Exceptions` in testa se serve (come `PannelloCarta.razor` riga 2).

## Test
TEST NUOVO: CalcoliCarteTests.Spiccioli_* e DomandaSpiccioli_* (file `Eton.Tests/CalcoliCarteTests.cs`, coi costruttori di comodo esistenti a righe 12-35; il costruttore `Carta(...)` può ricevere un parametro `spiccioli: Card?` che imposta `SpiccioliVerso`), e SegnaSpesaTests.EsitoSegna_spiccioli_* (`Eton.Tests/SegnaSpesaTests.cs`).
Casi minimi:
- `Spiccioli(1.10m) == 0.90m`; `Spiccioli(2.00m) == 0m`; `Spiccioli(0.01m) == 0.99m`; `Spiccioli(12.345m)` lancia `ArgumentOutOfRangeException`; `Spiccioli(0m)` lancia.
- `DomandaSpiccioli`: carta senza impostazione → null; carta con sezione valida e 1,10 → (sezione, 0,90); stessa con 2,00 → null; sezione archiviata → null; sezione che è figlia di un'altra carta → null; carta archiviata → null; importo 12,345 → null (non lancia).
- `EsitoSegna.Spiccioli(EsitoSegna.Singola(...), 0.90m, "Investimenti")`: Titolo «Spiccioli», Dettaglio «0,90 € in Investimenti», stessa `Creata` e `Tipo`.
Ordine obbligatorio: scrivi PRIMA i test, lanciali sul codice di prima con `mcp__synapse__test` (non compileranno: la riga rossa è l'errore del compilatore ricopiato dall'output di `mcp__synapse__test`), e nel tuo VERIFICA ricopia una riga `test rosso  <nome del test>: <riga di fallimento>` per ogni test nuovo (per i test che non compilano, la stessa riga d'errore del compilatore va bene per ciascuno). Solo dopo, il codice di produzione.

## Budget di complessità
Nessuna astrazione nuova; un tipo nuovo solo (`Domanda`, privato nel componente); nessun CSS; nessun file fuori elenco. Non toccare: `Services/CalcoliSpese.cs`, `Services/CalcoliBudget.cs`, `Services/CalcoliFondo.cs`, `Pages/SpesaEdit.razor`, `supabase/`, `docs/`, `handoff/`.

verifica: `mcp__synapse__diagnostics` sui file toccati, poi `mcp__synapse__build`/`test`; `dotnet build|test` in shell lo nega `hooks/build-via-synapse.ps1`, e solo se il tool synapse fallisce si rilancia con `SYNAPSE_DOWN=1` davanti (PowerShell: `$env:SYNAPSE_DOWN=1;`), detto nel resoconto. Oggi la suite è 696 verdi.
