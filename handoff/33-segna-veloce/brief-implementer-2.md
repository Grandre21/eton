# Brief 2 — segnare una spesa con meno tocchi

PROGETTO: nessuno (il repository non ha un CLAUDE.md di progetto)
RADICE: G:\Sviluppo\Eton\.unita\33-segna-veloce
SPECIFICA-UI: guida approvata il 2026-12-06 (area spese 2026-12-17) | docs/direzione-visiva.md, docs/direzione-visiva-area-spese.md
  valori usati, già in `app.css` nelle classi esistenti: pastiglia `button.pastiglia` alta 48px, raggio pieno, scelta `accesa`;
  pulsante secondario `btn pieno`; testo di servizio `.spiega`; errore `.errore`. Nessun CSS nuovo, nessun colore nuovo.
WCAG: 2.1 AA
FILE DA TOCCARE: `Services/SegnaVeloce.cs` (nuovo), `Shared/SegnaSpesa.cs`, `Shared/PannelloSpesa.razor`, `Pages/SpesaEdit.razor`,
`Services/ExpenseRepository.cs`, `Shared/DettaglioSpesa.razor`, `Pages/RicorrenteEdit.razor`.
NON TOCCARE: i test (già scritti), `supabase/`, `docs/`, `Services/Calcoli*.cs`, `wwwroot/`, ogni altro file.
VERIFICA: non lanciare build né test (li lancia la sessione). Rileggi il tuo diff. Nessun commit.

## 1. `Services/SegnaVeloce.cs` e `PagataCon` (calcoli puri)
Firme e regole: `handoff/33-segna-veloce/brief-implementer-1.md`, sezione «FIRME ATTESE». I test sono già scritti
(`Eton.Tests/SegnaVeloceTests.cs`, `PagataConTests` in `Eton.Tests/SegnaSpesaTests.cs`): leggili. `CategorieInVista` sta nello stesso file di
`SegnaVeloce`. Conteggi e confronti a parità ordinale, come `CategorieSpesa`. Per l'ordine basta un `OrderByDescending` (è stabile).
`PagataCon.Corrente` usa `CalcoliCarte.Principale(voci)`; un helper privato solo per «il valore di questa scelta, se è fra le voci».

## 2. `Services/ExpenseRepository.cs`
Un metodo nuovo, dopo `SpeseDelleCarteAsync`:
`public async Task<IReadOnlyList<string>> CategorieUsateAsync(Guid spazioId)` — le categorie delle ultime 200 spese dello spazio, una voce per
spesa, senza le entrate e senza le occorrenze delle ricorrenti (nascono da sole, non le sceglie nessuno). Query:
`.Select("category,recurring_id")`, `.Where(e => e.SpaceId == spazioId)`, `.Filter("kind", Constants.Operator.Equals, TipoMovimento.Spesa)`,
i due `.Order` di `SpeseDelleCarteAsync` (:162-163), `.Limit(200)`, `.Get()`; le occorrenze si scartano sul client (`RecurringId is null`).
Il summary dice perché 200 (l'abitudine recente, una richiesta sola) e che non materializza.

## 3. `Shared/PannelloSpesa.razor`
**Carta proposta.** `PagataConCorrente` in lettura diventa `PagataCon.Corrente(sceltaPagataCon, daChiApre, voci, CalcoliBudget.CartaDelBudget(…come oggi…))`.
Nuovo campo `private string? daChiApre;`: la carta o il fondo di chi ha aperto il pannello. In `AllApertura`:
- all'inizio `daChiApre = null` a ogni apertura (oggi la carta di un'apertura annullata resta scelta alla successiva);
- nel ramo `Stato.Fondo`/`Stato.Carta`: `daChiApre = …` (l'espressione di oggi) e `sceltaPagataCon = null`, così chi apre vince su una scelta a mano rimasta da prima;
- il ramo del budget azzera `sceltaPagataCon` come oggi.
`daChiApre = null` anche dove oggi `sceltaPagataCon` si azzera per il passaggio a Entrata e dopo un salvataggio riuscito. Al cambio di spazio in
`LeggiPagateConAsync` si azzera solo `sceltaPagataCon`. La correzione della scelta a fine `LeggiPagateConAsync` (:535-542) sparisce: la fa già `Corrente`.
Riscrivi i commenti di :243-246, :350 e :493-497 su ciò che il codice fa ora.

**Lettura di carte e fondi, mai più in silenzio.** `private bool? pagateConLette;` — null non ancora, false fallita, true riuscita.
- `LeggiPagateConAsync`: all'inizio `pagateConLette = null`; un contatore (`letturaNumero`, come `generazione` in `Pages/SpesaEdit.razor:359`) scarta una
  lettura superata da un'altra, accanto al controllo sullo spazio che c'è già. Regole e carte in un solo `try`: se fallisce una delle due,
  `Diagnostica.ErroreGestito`, poi (se non superata) `voci = []`, `carteLette = []`, `budgetLetti = []`, `pagateConLette = false` e ridisegno. I budget restano in un
  `try` a parte come oggi. A lettura riuscita `pagateConLette = true`. La scelta a mano e `daChiApre` non si toccano: se la lettura riesce al giro dopo tornano a valere.
- Una proprietà `SpesaUnaVolta => nuovoTipo == TipoMovimento.Spesa && forma == FormaSpesa.UnaVolta`, usata anche da `CampoPagataConVisibile`.
- Nel corpo, al posto del campo «Pagata con», se `SpesaUnaVolta && pagateConLette == false`:
  `<p class="spiega" role="status">Non sono riuscito a leggere le tue carte e i tuoi fondi. «Salva» ci riprova.</p>`
- Nel piede, sotto «Salva» e con la stessa condizione, un pulsante `btn pieno` «Segna senza carta» (`disabled` come «Salva») che chiama `Salva(senzaCarta: true)`.
- `Salva(bool senzaCarta = false)` (il pulsante «Salva» diventa `@onclick="() => Salva()"`): prima dello `switch`, dopo il controllo del pagante, se `SpesaUnaVolta && !senzaCarta`:
  aspetta `letturaPagataCon`; se `pagateConLette != true || spazioPagataCon != attivo.Id` rilancia la lettura (`letturaPagataCon = LeggiPagateConAsync()`) e la aspetta;
  se ancora `pagateConLette != true`, `errore = "La spesa non è ancora segnata: non riesco a leggere le tue carte e i tuoi fondi. Riprova, oppure scegli «Segna senza carta»."` e `return`.
  Il caso `default` dello switch non aspetta più; con `senzaCarta` fondo e carta sono null.

**Descrizione facoltativa.** `placeholder="Facoltativa"` (come `Pages/BudgetEdit.razor:122`). `ModuloValido` non la chiede più (il limite del piano resta).
In `Salva` una sola variabile locale `SegnaVeloce.Descrizione(nuovaDescrizione, nuovaCategoria)`, usata nei tre rami.

**Categorie.** Campi `private IReadOnlyList<string> usate = [];`, `private Guid? spazioUsate;` (lo spazio di cui `usate` è già letto), `private bool tutteLeCategorie;`.
- `LeggiUsateAsync()`, lanciato da `AllApertura` accanto a `LeggiPersonaliAsync` e scritto come quello: se lo spazio è già letto non fa niente (l'ordine non
  deve cambiare sotto il dito a ogni apertura); a spazio nuovo `usate = []`; un errore va in `Diagnostica` e l'ordine resta quello di oggi, si riprova alla
  prossima apertura; una risposta di un altro spazio si scarta.
- Nel markup le pastiglie vengono da `SegnaVeloce.Categorie(CategorieSpesa.Di(nuovoTipo, personali), usate)`, con `Mostrate(nuovaCategoria, tutteLeCategorie)`. Per
  un'entrata l'elenco è corto e non si divide. La pastiglia della categoria sconosciuta resta com'è.
- Se `Altre` non è vuoto, ultima nel fieldset una pastiglia `type="button"` `aria-expanded="true|false"` (stringa, v. il commento a :39) col testo
  «Altre categorie» da chiusa e «Mostra meno» da aperta, che inverte `tutteLeCategorie`. `AllApertura` la richiude.

L'opzione vuota del select usa `@PagataCon.TestoNessuna`.

## 4. `Pages/SpesaEdit.razor`
- «Nessuna: i tuoi soldi» e «I tuoi soldi» → `PagataCon.TestoNessuna`. La carta di una spesa esistente non cambia mai da sola: nessun'altra modifica lì.
- Descrizione facoltativa: `placeholder="Facoltativa"`; `ImportoValido` non la chiede; in `SalvaCon` passa `SegnaVeloce.Descrizione(descrizione, categoria)`; il messaggio di
  `Sovrascrivi` diventa «Controlla importo e data prima di sovrascrivere.». `Cambiata`: svuotare una descrizione che è già il nome della categoria non è una modifica
  (`descrizione != spesa.Description && SegnaVeloce.Descrizione(descrizione, categoria) != spesa.Description`).
- Scegliendo un'altra categoria, se la descrizione è uguale a quella di prima la segue (metodo `ScegliCategoria(string c)`): altrimenti una spesa nata senza
  descrizione resterebbe «Ristoranti» sotto «Trasporti».
- Aggiorna i commenti che dicono obbligatoria la descrizione (:46-51, :323-327). L'elenco delle categorie qui resta intero.

## 5. Stesse parole altrove
`Shared/DettaglioSpesa.razor:44` e `Pages/RicorrenteEdit.razor:332` e `:348`: `PagataCon.TestoNessuna`. In `RicorrenteEdit.razor:355` «Nessuna» → `«@PagataCon.TestoNessuna»`.
Nient'altro in quei file. Il filtro «I tuoi soldi» di `Pages/Spese.razor` vuol dire un'altra cosa (non dal fondo) e resta.

BUDGET DI COMPLESSITÀ: tipi nuovi `SegnaVeloce` e `CategorieInVista`, nessun altro; nessun componente nuovo; un helper con un solo call-site va inline.
Commenti in italiano con gli accenti giusti, brevi, sul perché.
