# Brief 5 — correzioni dopo la review dei brief 2 e 3

PROGETTO: nessun CLAUDE.md di progetto; README.md e i file omologhi citati.
WORKTREE: G:\Sviluppo\Eton\.unita\12-categorie-personali
Contesto: `handoff/12-categorie-personali/brief-implementer-2.md` e `brief-implementer-3.md` (leggili per sapere cosa c'è); i file sono già nel worktree. Nessun altro agente scrive in parallelo.

## Correzioni (ciascuna piccola; non toccare altro)

1. **Una lettura sola, con ripiego, delle categorie personali** (5 copie divergenti oggi: `Pages/BudgetEdit.razor` ~245, `Pages/RicorrenteEdit.razor` ~487 `LeggiPersonaliAsync`, `Pages/SpesaEdit.razor` ~328, `Pages/SpeseTabella.razor` ~382, `Shared/PannelloSpesa.razor` ~350). In `Services/ExpenseCategoryRepository.cs` aggiungi:
   ```csharp
   /// <summary>Le personali dello spazio, o un elenco vuoto se la lettura fallisce: chi sceglie una categoria
   /// può sempre usare le fisse, e la categoria già salvata compare comunque come pastiglia in più.</summary>
   public async Task<IReadOnlyList<string>> NomiOVuotoAsync(Guid? spazioId, string marcatore)
   {
       if (spazioId is null) return [];
       try { return await NomiAsync(spazioId.Value); }
       catch (Exception ex)
       {
           Diagnostica.ErroreGestito($"[{marcatore}] Categorie dello spazio non lette: {ex.Message}");
           return [];
       }
   }
   ```
   (`Diagnostica.ErroreGestito` è già usato in `Services/ExpenseRepository.cs:184`.) Nelle quattro pagine, sempre la stessa forma: `var lette = await Categorie.NomiOVuotoAsync(<spazio>, "<marcatore che la pagina usa già>"); if (mia != generazione) return; personali = lette;` — l'assegnazione **dopo** la guardia di generazione (oggi `SpesaEdit` assegna prima: una lettura vecchia che risponde dopo una nuova riscrive l'elenco di un altro spazio). Togli `LeggiPersonaliAsync` da `RicorrenteEdit`. In `SpeseTabella` usa la stessa chiamata nella forma che rispetta la sua guardia esistente. In `PannelloSpesa` usa `NomiOVuotoAsync` ma tieni il suo comportamento (lettura scartata se lo spazio è cambiato).
2. **Il pannello non porta una categoria da uno spazio all'altro** (`Shared/PannelloSpesa.razor`): quando arriva l'elenco delle personali (in `LeggiPersonaliAsync`, dopo il controllo sullo spazio), se `nuovaCategoria != categoriaDaBudget` e `!CategorieSpesa.Conosciuta(nuovaCategoria, nuovoTipo, personali)`, riportala a `CategorieSpesa.Di(nuovoTipo, personali)[0]`. Così una personale dello spazio X non resta scelta aprendo il pannello nello spazio Y, né dopo che è stata tolta o rinominata.
3. **`ScegliTipo` più semplice** (`Shared/PannelloSpesa.razor` ~331-334), stesso comportamento:
   ```csharp
   // Tornando a Spesa da un budget si riprende la sua categoria, e resta com'è anche se non è (ancora) fra le pastiglie.
   if (tipo == TipoMovimento.Spesa && categoriaDaBudget is not null)
       nuovaCategoria = categoriaDaBudget;
   else if (!CategorieSpesa.Conosciuta(nuovaCategoria, tipo, personali))
       nuovaCategoria = CategorieSpesa.Di(tipo, personali)[0];
   ```
4. **«Togli» dice quale categoria** (`Pages/Categorie.razor` ~165): `Etichetta="@($"Togli {c.Name}")"` e `EtichettaConferma="@($"Sì, togli {c.Name}")"`. Nessuna modifica a `Shared/ConfermaAzione.razor`.
5. **Una sola lettura in `Pages/Categorie.razor`** (~179-201): `Leggi(Space attivo)` azzera lo stato della pagina (elenco, riga in rinomina, nome nuovo, i tre errori) e chiama `Rileggi(attivo.Id)`; la lettura e il suo catch stanno solo in `Rileggi`.
6. **Il ciclo del filtro con un nome** (`Pages/SpeseTabella.razor` ~130-133):
   ```razor
   @{
       var elencoFiltro = CategorieSpesa.Tutte(personali);
       var fuoriElenco = vista.Filtri.Categorie.Except(elencoFiltro).Order(StringComparer.Ordinal);
   }
   @foreach (var c in elencoFiltro.Concat(fuoriElenco))
   ```
7. **I vincoli nuovi tradotti** (`Services/LimitiCampi.cs`, dizionario `Vincoli` `:14-26`): aggiungi
   `["expense_categories_name_lunghezza"] = FraseTesto`,
   `["expense_categories_name_forma"] = "Il nome della categoria non può contenere virgole né spazi all'inizio o alla fine."`,
   `["expense_categories_name_non_fissa"] = "C'è già una categoria fissa con questo nome: scegline un altro."`.
   In `Pages/Categorie.razor`, nei catch di aggiungi e rinomina, prima del messaggio generico prova anche `LimitiCampi.Messaggio(ex.Content)` (forma: `catch (PostgrestException ex) when (LimitiCampi.Messaggio(ex.Content) is { } leggibile)` come `Pages/ItemEdit.razor:380`), accanto a `MessaggioRifiuto`.

## Test
TEST NUOVO: Eton.Tests/CategorieSpesaTests.cs — `Le_fisse_coincidono_con_il_vincolo_della_migration`: legge `supabase/migrations/20261215000000_categorie_personali.sql` (trova la cartella risalendo dalla directory del test come `Eton.Tests/PrivilegiInsertTests.cs:45-57`), estrae i nomi fra apici dentro il check `expense_categories_name_non_fissa` e verifica che, come insieme, siano uguali a `CategorieSpesa.Tutte([])` portate in minuscolo (`ToLowerInvariant`). Questo test passa già sul codice di oggi (le due liste coincidono): **dichiaralo** `TEST DI CARATTERIZZAZIONE: Le_fisse_coincidono_con_il_vincolo_della_migration` e non scrivere una riga «test rosso» per lui.
TEST NUOVO: Eton.Tests/LimitiCampiTests.cs — `I_vincoli_delle_categorie_hanno_una_frase`: per i tre nomi di vincolo del punto 7, `LimitiCampi.Messaggio(Corpo("23514", "expense_categories", <nome>))` non è null (usa l'helper `Corpo` del file). Scrivilo e lancialo **prima** del punto 7: il suo rosso è un fallimento di asserzione (oggi torna null).
Nel tuo `VERIFICA`: `test rosso  I_vincoli_delle_categorie_hanno_una_frase: <riga di fallimento ricopiata dall'uscita di mcp__synapse__test>`.
**Leggibilità dei test esistenti** (`Eton.Tests/CategorieSpesaTests.cs` ~91, ~105, ~117-118): i confini 40/41 scritti come stringhe di «a» da contare a occhio diventano un `[Fact]` `Il_nome_ammette_NomeMassimo_caratteri_e_non_uno_di_piu` con `new string('a', CategorieSpesa.NomeMassimo)` e `+ "a"`, che controlla `NomeBenFormato` e `ErroreNome` sui due confini; togli quei casi dalle `Theory` e dal `Fact` dove stanno oggi.

## Budget di complessità
Un solo metodo nuovo (`NomiOVuotoAsync`), nessun tipo nuovo, nessun CSS. Nessun'altra modifica.

NON TOCCARE: `supabase/`, `docs/`, `Shared/ConfermaAzione.razor`, il riepilogo in testa a `Pages/Spese.razor` e `Pages/Home.razor`, i `.css`.

verifica: `mcp__synapse__diagnostics` sui file toccati, poi `mcp__synapse__build`/`test` (in un worktree con `root=<worktree>`); `dotnet build|test` in shell lo nega `hooks/build-via-synapse.ps1`, e solo se il tool synapse fallisce si rilancia con `SYNAPSE_DOWN=1` davanti (PowerShell: `$env:SYNAPSE_DOWN=1;`), detto nel resoconto.
