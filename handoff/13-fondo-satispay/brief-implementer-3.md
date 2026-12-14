# Brief 3 — le pagine: segnare una spesa dal fondo, marcare una ricorrente come fondo, vederne il residuo

PROGETTO: nessun CLAUDE.md di progetto; convenzioni in `README.md` e nei file vicini citati sotto. Commenti in italiano, brevi, dicono il perché.
WORKTREE: G:\Sviluppo\Eton\.unita\13-fondo-satispay (path relativi a questa cartella).
SPECIFICA-UI: guida approvata | `docs/direzione-visiva.md`. Nessun CSS nuovo: si riusano solo classi che esistono già (citate sotto con il file dove si vedono usate). I valori che contano della guida: campi alti 48px, etichetta del campo `--t-xs`/500 tenue (§4 «Campi»); interruttore 44×26, acceso blu (§4 «Campi»); barra del budget alta 2px, verde, rossa se oltre (§4 «Budget»); testi mai sotto 12px, bersagli almeno 44px, blu = premere, verde = constatare (§7).
WCAG: 2.1 AA (ogni campo con la sua etichetta visibile e associata; lo stato dell'interruttore leggibile da un lettore di schermo perché è un vero checkbox; niente informazione affidata al solo colore: il residuo negativo si dice anche a parole).

## Il contesto
L'utente ricarica Satispay ogni mese con una spesa ricorrente, poi spende da Satispay. Il brief 2 (già fatto) ha aggiunto:
- `RecurringExpense.IsFund` (bool) e `DatiRegola(..., bool Fondo = false)` in coda (`Services/RecurringExpenseRepository.cs:10`); `SalvaAsync` scrive sempre `is_fund` da `dati.Fondo`;
- `Expense.FundId` (Guid?); `ExpenseRepository.CreaAsync(..., string tipo, Guid? fondo)` e `ExpenseRepository.SalvaAsync(..., DateTime data, Guid? fondo)`;
- `ExpenseRepository.MovimentiDelFondoAsync(RecurringExpense fondo)` → le righe che servono a `CalcoliFondo.Stato`;
- `Services/CalcoliFondo.cs`: `StatoFondo(Dal, Al, Riporto, Ricaricato, Speso, SpeseDelPeriodo)` con `Rimasto`; `CalcoliFondo.Stato(fondo, movimenti, oggi)` (null se la prima ricarica non è ancora arrivata); `CalcoliFondo.Sceglibili(regole, attuale)` (i fondi dello spazio, più la regola `attuale` anche se spenta, ordinati per descrizione).
Le spese con `FundId` sono già fuori dai totali del mese, dalle categorie e dai budget (`Services/CalcoliSpese.cs`): qui si fa solo l'interfaccia.

## File da toccare (solo questi)
`Shared/PannelloSpesa.razor`, `Pages/SpesaEdit.razor`, `Pages/RicorrenteEdit.razor`, `Pages/Ricorrenti.razor`, `Pages/Spese.razor`.
NON TOCCARE: servizi, modelli, test, CSS, migration, `handoff/PIANO.md`, `handoff/CODA.md`, ogni altro file.

## 1. Il campo «Pagata da» (pannello e editor della spesa)
Un `<select>` dentro `<label class="campo">` con `<span class="etichetta-campo">Pagata da</span>`, come il select «Ogni quanto» di `Shared/PannelloSpesa.razor:125-134`. Il select si lega a una **stringa** (`""` = nessun fondo, altrimenti l'id del fondo con `ToString()`), non a un `Guid?`: la conversione si fa con `Guid.TryParse` nel punto in cui si salva. Opzioni:
- `<option value="">I tuoi soldi: conta nel mese</option>`
- una per fondo di `CalcoliFondo.Sceglibili(...)`, col testo della descrizione della regola; se la regola non è più un fondo (`!IsFund`, succede solo nell'editor) il testo è «<descrizione> (non più un fondo)».
Sotto, solo quando è scelto un fondo: `<p class="spiega">Scala quello che resta di «<descrizione>» e non si somma di nuovo al mese né ai budget: quei soldi sono già usciti con la ricarica.</p>`

### 1a. Pannello (`Shared/PannelloSpesa.razor`)
- Il campo compare solo se `nuovoTipo == TipoMovimento.Spesa`, `forma == FormaSpesa.UnaVolta` **e** lo spazio ha almeno un fondo; posizione: subito dopo il blocco della data (riga 91), dentro `div.campi-spesa`.
- I fondi si leggono all'apertura come le personali: un metodo `LeggiFondiAsync` gemello di `LeggiPersonaliAsync` (righe 344-370), chiamato accanto a lui in `AllApertura` (riga 274), con la stessa guardia sul cambio di spazio (righe 349-355 e 365), lo stesso catch che scrive in `Diagnostica` e lascia l'elenco com'era, e `Ricorrenti.ElencaAsync(spazio)` filtrato da `CalcoliFondo.Sceglibili(regole, null)`. Se lo spazio cambia, la scelta torna a `""`; se il fondo scelto non è più nell'elenco letto, torna a `""`.
- `Salva` (riga 415): passa a `CreaAsync` il fondo scelto solo se il campo è visibile (spesa, una volta sola), altrimenti `null`.
- Dopo un salvataggio riuscito la scelta torna a `""` (riga 424 circa, accanto agli altri azzeramenti), con un commento: a differenza di data e categoria, un fondo rimasto scelto per sbaglio toglierebbe la spesa successiva dal mese senza che si veda.
- `ScegliTipo` verso Entrata: la scelta torna a `""`.

### 1b. Editor (`Pages/SpesaEdit.razor`)
- Inietta `RecurringExpenseRepository`. In `OnParametersSetAsync`, accanto alla lettura delle personali (righe 327-330), leggi le regole dello spazio della spesa con `ElencaAsync(spesa.SpaceId)` in un try/catch suo: un errore non blocca la pagina (come il commento di riga 327), scrive in `Diagnostica` e lascia `fondiNonLetti = true`; con la stessa guardia `if (mia != generazione) return;`.
- Il campo compare solo se `Tipo == TipoMovimento.Spesa` e `spesa.RecurringId is null` (un'occorrenza di una ricorrente non esce da un fondo: il database lo vieta), e se c'è almeno un fondo fra `Sceglibili(regole, spesa.FundId)` oppure la spesa ne ha già uno. Posizione: dopo il campo «Quando» (riga 128), dentro `div.campi-spesa`.
- Con `!PuoIntervenire` il campo è in sola lettura come l'importo (righe 101-107): `div.campo.campo-lettura` con l'etichetta e `<p>` col nome del fondo o «I tuoi soldi».
- Con `fondiNonLetti` e una spesa già collegata: il select non si mostra, al suo posto `<p class="spiega">Non sono riuscito a leggere i fondi dello spazio: il collegamento al fondo resta com'è.</p>`, e si salva il valore che la spesa aveva.
- `Cambiata` (righe 265-266) conta anche il cambio di fondo; `SalvaCon` (riga 384) passa il fondo scelto; i tre punti che ricopiano i campi dalla spesa (`OnParametersSetAsync` riga 332-335, `SalvaCon` 389-393, `Ricarica` 420-424) riportano anche la scelta del fondo.
- Il campo è `disabled="@(occupato || !PuoIntervenire)"` come gli altri.

## 2. La ricorrente che fa da fondo (`Pages/RicorrenteEdit.razor`)
### 2a. L'interruttore
Markup e classi di `Pages/CollectionEdit.razor:121-134` (`label.interruttore`, `input type=checkbox`, `span.testi`, `span.titolo`, `span.spiega`), legato a un `bool fondo`. Compare solo se `tipo == TipoMovimento.Spesa` e `!Piano` (anche su una nuova). Posizione: dopo il fieldset delle categorie e il link «Aggiungi una categoria tua» (righe 220-235), prima degli errori. `disabled="@(occupato || !PuoIntervenire)"`.
- Titolo: «Fa da fondo»
- Spiegazione: «Per una ricarica, come Satispay: la ricarica conta nel mese come sempre, e le spese che segni come pagate da qui scalano quello che resta, senza sommarsi di nuovo al mese. Quello che avanza passa al periodo dopo. Spegnendolo, le spese già pagate da qui restano collegate e fuori dai totali.»
- `Cambiata` (righe 399-406): sul ramo non-piano conta anche `fondo != regola.IsFund`.
- `DatiDaSalvare` (righe 539-554): sul ramo non-piano `new DatiRegola(..., Fondo: fondo && tipo == TipoMovimento.Spesa)`.
- `fondo` si riporta da `regola.IsFund` nei punti che ricopiano i campi (`OnParametersSetAsync` 462-470, `SalvaCon` 563-571, `Ricarica` 595-603), e torna `false` nel ramo `Nuova` (435-444) e in `ScegliTipo` verso Entrata.
- `TestataPagina` → `Aiuto` (righe 14-26): un paragrafo in più, solo quando `tipo` è spesa: «Una spesa ricorrente può fare da fondo, come la ricarica di Satispay: le spese pagate da lì le segni scegliendo il fondo in «Pagata da», e qui vedi quanto ne resta.»

### 2b. Il residuo
Quando la pagina mostra una regola esistente con `IsFund` (quella salvata: `regola`, non lo stato del modulo), sotto il blocco delle azioni (dopo la riga 271, prima delle zone Termina/Elimina) una sezione come la voce di budget di `Pages/Budget.razor:55-108`:
```
<section class="scheda">
  <div class="testa-registro"><span>Il fondo · dal <dato>Dal</dato> [al <dato>Al</dato>]</span></div>
  <ul class="barre-categorie"><li> … </li></ul>   (forma di Pages/Budget.razor:86-97)
  … elenco delle spese del periodo …
</section>
```
- `nome-categoria`: «Rimasto»; `barra` con `riempimento` a `width: <quota>%`, dove quota = Speso su (Riporto + Ricaricato), intera fra 0 e 100, e 100 se il disponibile è zero o meno (stesso arrotondamento di `StatoBudget.Quota`, `Services/CalcoliBudget.cs:9`); calcolo inline in un metodo privato della pagina.
- `quota`: con `Rimasto >= 0` «restano X €» (`span.quota.dato` come Budget.razor:91); sotto zero «Sei sotto di <dato>X €</dato>: hai speso più di quanto hai ricaricato» (forma di Budget.razor:95).
- `totale-categoria dato`: «<Speso> / <Riporto + Ricaricato> €».
- `div.azioni` → `span.spiega`: «Ricaricato X € · speso X €» e, solo se il riporto non è zero, « · dal periodo prima +X € / −X €» (`CalcoliSpese.ConSegno`).
- Sotto, se `SpeseDelPeriodo` non è vuoto, `<ul class="registro">` con una riga per spesa come `Pages/Budget.razor:113-121` (`a.riga.riga-spesa` verso `expenses/<id>`, `span.descrizione`, `span.meta` con la data `Testi.DataSola`, `span.importo.dato`); se è vuoto, `<p class="testo-tenue">Nessuna spesa da questo fondo nel periodo.</p>`.
- Se `CalcoliFondo.Stato` dà null: `<p class="testo-tenue">La prima ricarica è il <data di CalcoliRicorrenti.Prossima>: da lì vedrai quanto ne resta.</p>`.
- Lettura: inietta `ExpenseRepository`; un metodo `CaricaFondoAsync` che chiama `MovimentiDelFondoAsync(regola)` e poi `CalcoliFondo.Stato(regola, righe, DateTime.Today)`, in un try/catch proprio (errore → `Diagnostica` + `<p class="spiega">Non sono riuscito a leggere le spese del fondo. Ricarica la pagina per riprovare.</p>`; non blocca il resto). Due call-site: in `OnParametersSetAsync` dopo la lettura della regola (con la guardia `generazione`), e in `SalvaCon` dopo un salvataggio riuscito (il fondo può essere appena stato acceso o spento). Quando `regola.IsFund` è falso lo stato si azzera.
- Su una regola con `IsFund` falso **non** si legge niente e non si mostra la sezione.

## 3. I segni nelle liste
- `Pages/Ricorrenti.razor`: nella `span.meta` della riga (righe 90-93), dopo la pastiglia della categoria, `@if (r.IsFund) { <span class="pastiglia">fondo</span> }`. Nell'`Aiuto` (righe 15-19) un paragrafo: «Una spesa ricorrente può fare da fondo, come la ricarica di Satispay: le spese pagate da lì non si sommano di nuovo al mese, e nella ricorrente vedi quanto ne resta.»
- `Pages/Spese.razor`: nella `span.meta` della riga del registro (righe 179-192), dopo la pastiglia della categoria, `@if (s.FundId is not null) { <span class="pastiglia">dal fondo</span> }`, con un commento di una riga: l'importo si vede ma non è nel totale del mese.

## Budget di complessità
Nessun tipo nuovo, nessun componente nuovo, nessun CSS. Un metodo privato per pagina al più per la lettura dei fondi/del residuo e uno per la quota della barra. Niente logica di dominio nelle pagine oltre a quella scritta qui: il resto è in `CalcoliFondo`.

verifica: `mcp__synapse__diagnostics` sui file toccati, poi `mcp__synapse__build`/`test` con `root=G:\Sviluppo\Eton\.unita\13-fondo-satispay`; `dotnet build|test` in shell lo nega `hooks/build-via-synapse.ps1`, e solo se il tool synapse fallisce si rilancia con `SYNAPSE_DOWN=1` davanti (PowerShell: `$env:SYNAPSE_DOWN=1;`), detto nel resoconto.
