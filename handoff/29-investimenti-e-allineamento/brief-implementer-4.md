# Brief 4 — correzioni dopo la revisione dei brief 1 e 2 (unità 29)

PROGETTO: G:\Sviluppo\Eton\CLAUDE.md (non esiste) · convenzioni: italiano nei nomi e nei commenti, commenti che dicono il perché; stile dei file vicini.

## Obiettivo
Applicare le correzioni adjudicate. Nessun comportamento visibile cambia, salvo il punto 1 (un allineamento col valore invariato ora conta).

## File da toccare (solo questi)

### 1. `Services/CarteRepository.cs` — `AggiornaValoreAsync` (bug-hunter BH1)
Nello stesso UPDATE aggiungi `.Set(c => c.AllineataIl!, (DateTime?)DateTime.UtcNow)`, con un commento: senza, riscrivere lo stesso valore
con lo stesso giorno non cambia niente per il trigger e l'allineamento non conta. Il `<summary>` resta vero.

### 2. `Services/CalcoliCarte.cs`
- **conformity CF1** — `ClasseGuadagno`: il ramo non positivo diventa `"rimasto " + CalcoliBudget.ClasseRimasto(euro)` (stesse stringhe di
  uscita, la soglia sta in un posto solo).
- **backend-expert BE1 + BE2** — togli `enum TipoPasso` e `record PassoAllineamento`. `PassiAllineamento` diventa:
  ```csharp
  /// <summary>… (riscrivi: le carte che si allineano — quelle di Madri — ognuna seguita dalle sue sezioni attive; un investimento
  /// chiede il valore, le altre il saldo, e lo dice il Kind della voce) …</summary>
  public static IReadOnlyList<VoceCarta> PassiAllineamento(IReadOnlyList<VoceCarta> elenco)
      => ConSezioni(Madri(elenco, null)).Where(v => !v.Archiviata).ToList();
  ```
  (`Madri` e `ConSezioni` stanno nello stesso file.)
- **backend-expert BE3** — `GiorniDallUltimoAllineamento`: niente sentinella `DateTime.MinValue`; `Max` su `DateTime?` e pattern `is { }
  quando`, come la RISCRITTURA: 
  ```csharp
  DateTime? ultimo = carte.Where(c => c.SpaceId == spazioId).Max(c => c.AllineataIl is { } quando
      ? (quando.Kind == DateTimeKind.Utc ? quando.ToLocalTime() : quando).Date
      : (DateTime?)null);
  return ultimo is { } giorno ? Math.Max(0, (oggi.Date - giorno).Days) : null;
  ```
- **backend-expert BE4** — rinomina `Totali` in `InvestimentiDi` (corpo invariato), `<summary>` che dice che conta solo gli investimenti non archiviati.

### 3. `Shared/PannelloAllineaTutto.razor` (scritto dal brief 3)
- **Passi** (BE1/BE2 sopra, più bug-hunter BH3): all'apertura `passi` = per ogni voce di `CalcoliCarte.PassiAllineamento(Voci)` una
  tupla `(Guid Chiave, string Nome, bool Investimento)` con `Investimento = v.Carta!.Kind == TipoCarta.Investimento`. Il nome salvato
  serve al riepilogo e al passo quando la voce non si ritrova; nessun tipo nuovo (niente record/enum). Il passo è «del valore» se
  `Investimento` è vero.
- **BH3** — se `Dati` è null (la rilettura delle carte è fallita) il passo mostra `<p class="spiega">Non riesco a leggere le carte
  adesso: chiudi e riprova.</p>` invece di «Questa carta non c'è più.», e solo «Salta». Il riepilogo usa il nome salvato, mai
  «Carta non più presente».
- **BH4** — passo del valore: se la voce ritrovata è archiviata o il suo `Kind` non è più `investimento`, `<p class="errore-campo">Non è
  più un investimento attivo: salta questo passo.</p>` e «Conferma» spenta (come il motivo di blocco del passo del saldo).
- **BH1** — fuoco: quando il pannello è aperto e non c'è un passo col campo (riepilogo, nessun passo, voce non ritrovata, carte non
  lette) il fuoco va sul pulsante primario del piede (`@ref`, «Chiudi» o «Salta»): mai fuori dall'`<aside>`, così Escape chiude sempre.
  Vale all'apertura e a ogni cambio di passo.
- **BH2** — esiti: riconfermare un passo già confermato non sostituisce l'esito, lo accoda: `esiti[k] = esiti.TryGetValue(k, out var
  prima) ? $"{prima}; poi {esito}" : esito;`.
- **backend-expert BE1 (interfaccia)** — `Conferma` si spezza: `Conferma` tiene occupato, esito, `OnSalvato`, avanti, catch e finally;
  la scrittura sta in `Task<string?> ScriviSaldo(Card carta)` e `Task<string?> ScriviValore(Card carta)`, che tornano l'esito o null dopo
  aver scritto `errore`. Il valore letto si prende da una proprietà annullabile come al punto 5 (niente `out _` buttato), così il metodo
  non dipende da un controllo fatto altrove.
- Il guadagno usa il componente del punto 4.

### 4. `Shared/Guadagno.razor` — nuovo (conformity CF1 + backend-expert BE2 dell'interfaccia)
```razor
@* Il guadagno di un investimento: euro col segno (verde sopra, rosso sotto) e, se c'è, la percentuale sul versato. Una sola resa
   per le schede, il gruppo Investimenti e i due pannelli. *@
<span class="num @CalcoliCarte.ClasseGuadagno(Euro)">@(Euro > 0 ? "+" : null)<Cifra Valore="Euro" />&#160;€@(Percentuale is { } p ? " · " + CalcoliCarte.TestoPercentuale(p) : null)</span>
@code {
    [Parameter] public decimal Euro { get; set; }
    [Parameter] public decimal? Percentuale { get; set; }
}
```
Usalo nei quattro punti: `Shared/PannelloValore.razor` (~60), `Shared/PannelloAllineaTutto.razor` (~121), `Pages/Budget.razor` testa
della sezione (~513) e testa del gruppo Investimenti (~557, che oggi non ha la classe `num`: col componente l'ha).

### 5. `Shared/PannelloValore.razor` (backend-expert BE3 dell'interfaccia)
Via il campo `valore` e la proprietà `ValoreValido` che lo scrive leggendo: `private decimal? Valore => CalcoliCarte.ProvaValore(
valoreTesto, out var v) ? v : null;`, `ModuloValido => Voce?.Carta is not null && Valore is not null && DataRagionevole`; markup e
`Salva` usano `Valore is { } …` come nella RISCRITTURA del revisore.

### 6. `Pages/Home.razor` (backend-expert BE5 dell'interfaccia)
Via `generazioneAllineamento` e `miaAll`: `LeggiAllineamento` ha un solo chiamante e basta `mia == generazione`; commento che lo dice.

### 7. `wwwroot/css/app.css` (conformity CF2 dell'interfaccia)
Togli `.allineamento .verde` e `.allineamento .neg` dal blocco aggiunto: la `.verde` globale (app.css:3150) e `.rimasto.neg`
(app.css:3080) colpiscono già lo span. Il commento del blocco non nomina più il guadagno negativo.

### 8. `Pages/Budget.razor`
La rinomina `Totali` → `InvestimentiDi`, il componente del punto 4; ovunque `Grep` trovi `CalcoliCarte.Totali(`, `TipoPasso` o
`PassoAllineamento` (anche nei test) va adeguato.

### 9. `Eton.Tests/CalcoliCarteTests.cs`
Adegua `PassiAllineamento_carta_poi_sezioni_senza_fondi_ne_archiviate` (stesso ordine e stessi casi; il tipo del passo si verifica
dal `Kind` della voce) e la chiamata di `Totali`. Non togliere né indebolire nessun caso.

### 10. `handoff/29-investimenti-e-allineamento/verifica-investimenti.sql` (backend-expert sullo script, BE3 e BE4)
- Prove 01, 07, 22: la condizione su `aligned_at` è solo `abs(extract(epoch from (v_allineata - now()))) < 60` (gli altri termini sono
  implicati), con il KO che dice il valore (`coalesce(v_allineata::text, 'null')`).
- Prova 30: un esito per colonna (`30 anon: nessun privilegio su cards.<colonna>`, con `unnest`) e uno a parte `31 authenticated non
  esegue handle_card_value`, come la RISCRITTURA:
  ```sql
  insert into esiti
  select '30 anon: nessun privilegio su cards.' || c,
         case when not has_column_privilege('anon', 'public.cards', c, 'SELECT,INSERT,UPDATE') then 'ok' else 'KO' end
    from unnest(array['market_value', 'market_value_on', 'aligned_at']) c;
  insert into esiti
  select '31 authenticated non esegue handle_card_value',
         case when not has_function_privilege('authenticated', 'public.handle_card_value()', 'EXECUTE') then 'ok' else 'KO' end;
  ```
- Rilancia la verifica sul Supabase locale (Docker acceso: non spegnerlo né riavviarlo; contenitore `supabase_db_Eton`):
  `docker exec -i supabase_db_Eton psql -U postgres -d postgres -v ON_ERROR_STOP=1 -f - < handoff/29-investimenti-e-allineamento/verifica-investimenti.sql`
  e ricopia la tabella d'uscita intera nel `VERIFICA`.

## NON toccare
Le migration (nessuna, nemmeno la nuova), `docs/sql/`, `Models/`, `Services/CalcoliSpese.cs`, `Services/CalcoliBudget.cs`,
`Services/CalcoliFondo.cs`, `handoff/PIANO.md`, `handoff/CODA.md`. Nessun `git add`/`commit`.

## Budget di complessità
Un componente nuovo (`Shared/Guadagno.razor`) e due metodi privati in PannelloAllineaTutto; si tolgono un enum e un record. Nient altro.

verifica: `mcp__synapse__diagnostics` sui file toccati, poi `mcp__synapse__build`/`test`; `dotnet build|test` in shell lo nega
`hooks/build-via-synapse.ps1`, e solo se il tool synapse fallisce si rilancia con `SYNAPSE_DOWN=1` davanti (PowerShell:
`$env:SYNAPSE_DOWN=1;`), detto nel resoconto. Tutti i test verdi (725 di partenza).
