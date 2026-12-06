# Brief implementer 2 — correzioni dalla review

ROOT (worktree): G:\Sviluppo\Eton\.unita\02-informativa-account. Correzioni sul lavoro del brief 1 (`brief-implementer-1.md`, stessa cartella), non ancora committato.
PROGETTO: nessun CLAUDE.md di progetto; commenti e nomi in italiano.
SPECIFICA-UI: guida approvata il 2026-12-06 | docs/direzione-visiva.md
WCAG: 2.1 AA

## Cosa fare (solo questo)

1. `Services/AuthStateService.cs`
   - Elimina il metodo privato `EsciEVaiAlBenvenutoAsync` (righe 82-89). `LogoutAsync` torna a contenere le sue quattro righe, sotto il suo commento lungo invariato, ma con firma `public async Task<bool> LogoutAsync()` e `return uscito;` in fondo. Aggiungi al suo commento una riga `/// <returns>` breve: true se la sessione locale è sparita (lo legge `EliminaAccountAsync`).
   - `EliminaAccountAsync`: l'ultima riga diventa `return await LogoutAsync();`. Firma `Task<bool>` invariata (è il contratto con il capo). Doc-comment invariato salvo il riferimento al metodo tolto.
   - `MessaggioRifiuto`: sostituisci la condizione a sei clausole (righe 118-127) con questa forma, stessi esiti:
     ```csharp
     var radice = documento.RootElement;
     if (radice.ValueKind != JsonValueKind.Object) return null;
     if (Testo(radice, "code") != "P0001") return null;
     var testo = Testo(radice, "message");
     return string.IsNullOrWhiteSpace(testo) ? null : testo;
     ```
     con la funzione locale (dentro `MessaggioRifiuto`, dopo il `catch` o in fondo al corpo):
     `static string? Testo(JsonElement oggetto, string nome) => oggetto.TryGetProperty(nome, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;`
   - `Pages/Profile.razor`: la chiamata `await AuthState.LogoutAsync();` in `Esci()` resta com'è (scarta il bool).

2. `Eton.Tests/ContattiTests.cs`: togli il primo `[Fact]` (`L_indirizzo_delle_segnalazioni_e_il_segnaposto`, che confronta la costante con una sua copia). Nel test del mailto la testa si costruisce dalla costante: `var testa = $"mailto:{Contatti.EmailSegnalazioni}?subject=";` al posto del letterale. Il test sugli spazi resta.

3. `Shared/Navigazione.razor.css:16`: `min-height: 44px;` → `min-height: var(--tocco);` come gli altri link dell'unità.

4. `Pages/Profile.razor.css` (riga ~38) e `Pages/Privacy.razor.css` (riga ~33): sopra le due righe `border`/`background` con i rgba, un commento di una riga: i valori sono quelli del «Riquadro di conferma distruttiva» di `docs/direzione-visiva.md` (sezione 1); `--errore-bordo`/`--errore-sfondo` di `app.css` sono colori diversi e restano fino alla tranche grafica del lotto 2. Nessun cambio di valore.

## NON TOCCARE
Tutto il resto. In particolare `wwwroot/`, `Services/Testi.cs`, `Services/CalcoliBudget.cs`, `Shared/ConfermaAzione.razor`.

## Budget
Nessun tipo nuovo, nessun file nuovo.

## Verifica
verifica: `mcp__synapse__diagnostics` sui file toccati, poi `mcp__synapse__build`/`test` (in un worktree con `root=G:\Sviluppo\Eton\.unita\02-informativa-account`); `dotnet build|test` in shell lo nega `hooks/build-via-synapse.ps1`, e solo se il tool synapse fallisce si rilancia con `SYNAPSE_DOWN=1` davanti (PowerShell: `$env:SYNAPSE_DOWN=1;`), detto nel resoconto. Suite intera verde (`mcp__synapse__test` senza filtro).

Restituisci FATTO / DEVIAZIONI / VERIFICA / NOTE.
