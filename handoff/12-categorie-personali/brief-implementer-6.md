# Brief 6 — ultime correzioni (pannello e un test)

PROGETTO: nessun CLAUDE.md di progetto; README.md.
WORKTREE: G:\Sviluppo\Eton\.unita\12-categorie-personali — nessun altro agente scrive in parallelo.

## 1. Il pannello non perde le personali per un errore di rete (`Shared/PannelloSpesa.razor` ~338-355)
Oggi `LeggiPersonaliAsync` usa `Categorie.NomiOVuotoAsync`, che su errore restituisce `[]`: alla riapertura del pannello nello stesso spazio un errore passeggero azzera `personali` e, con il riallineamento, riporta alla prima fissa una personale già scelta. Il pannello torna a una lettura propria:
```csharp
IReadOnlyList<string> lette;
try { lette = await Categorie.NomiAsync(spazio); }
catch (Exception ex)
{
    // Un errore lascia l'elenco com'era: quello già letto per questo spazio, o le sole fisse.
    Diagnostica.ErroreGestito($"[Pannello] Categorie dello spazio non lette: {ex.Message}");
    return;
}
if (Spazi.Attivo?.Id != spazio) return;
personali = lette;
RiallineaCategoria();
```
(adatta i nomi delle variabili a quelli che il metodo usa già, e aggiorna il commento sopra il metodo perché dica questo comportamento). `NomiAsync` resta pubblico nel repository: è usato qui e da `NomiOVuotoAsync`.

## 2. Una regola sola per riallineare la categoria (stesso file)
```csharp
// La categoria da budget resta anche fuori elenco; ogni altra sconosciuta torna alla prima del tipo.
private void RiallineaCategoria()
{
    if (nuovoTipo == TipoMovimento.Spesa && nuovaCategoria == categoriaDaBudget) return;
    if (!CategorieSpesa.Conosciuta(nuovaCategoria, nuovoTipo, personali))
        nuovaCategoria = CategorieSpesa.Di(nuovoTipo, personali)[0];
}
```
`ScegliTipo` (~331-334) diventa: dopo `nuovoTipo = tipo;` e la riga sulle rate già presenti, `if (tipo == TipoMovimento.Spesa && categoriaDaBudget is not null) nuovaCategoria = categoriaDaBudget;` poi `RiallineaCategoria();`. In `LeggiPersonaliAsync` la chiamata è quella del punto 1. Il comportamento non cambia.

## 3. Il test dei vincoli torna stretto (`Eton.Tests/LimitiCampiTests.cs` ~76)
`Ogni_vincolo_tradotto_esiste_nella_migrazione` oggi accetta qualunque testo `constraint <nome>`, anche `drop constraint <nome>` o un commento. Sostituisci il `Contains` con una regex che riconosce solo una dichiarazione: `Regex.IsMatch(testo, $@"(?<!drop\s+)(?<!--.*)\bconstraint\s+{Regex.Escape(nome)}\b", RegexOptions.IgnoreCase)` — e se il lookbehind sul commento è fragile, togli prima dal testo le righe che, dopo gli spazi, cominciano con `--`, e tieni solo `(?<!drop\s+)\bconstraint\s+<nome>\b`. Verifica che il test passi e che passerebbe a vuoto con un `drop constraint` da solo (prova a mente o con un caso temporaneo che poi togli).

## Budget di complessità
Un solo metodo privato nuovo (`RiallineaCategoria`). Nessun altro file.

NON TOCCARE: tutto il resto.

verifica: `mcp__synapse__diagnostics` sui file toccati, poi `mcp__synapse__build`/`test` (in un worktree con `root=<worktree>`); `dotnet build|test` in shell lo nega `hooks/build-via-synapse.ps1`, e solo se il tool synapse fallisce si rilancia con `SYNAPSE_DOWN=1` davanti (PowerShell: `$env:SYNAPSE_DOWN=1;`), detto nel resoconto.
