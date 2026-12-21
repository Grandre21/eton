# Brief 2 — «Primi passi»: i calcoli puri e il pannello

PROGETTO: nessuno (il repository non ha un CLAUDE.md di progetto)
RADICE: G:\Sviluppo\Eton\.unita\34-primi-passi
FILE DA CREARE (solo questi): `Services/PrimiPassi.cs`, `Shared/PannelloPrimiPassi.razor`, `Shared/PannelloPrimiPassi.razor.css`.
Un altro implementer lavora insieme a te su `Shared/InvitoPrimiPassi.*`, `Pages/Home.razor`, `Pages/Spese.razor`, `Pages/Budget.razor`: non toccarli.
NON TOCCARE nemmeno: `Eton.Tests/PrimiPassiTests.cs` (già scritto: leggilo, è il contratto dei calcoli), `Services/Calcoli*.cs`, i repository,
`wwwroot/css/app.css`, `Shared/PannelloAllineaTutto.razor`. Nessuna build, nessun test, nessun commit: li fa la sessione.

SPECIFICA-UI: guida approvata il 2026-12-17 | docs/direzione-visiva-area-spese.md (e 2026-12-06 | docs/direzione-visiva.md). Il pannello usa le classi
globali che ci sono già (`velo-pannello`, `pannello-spesa`, `pannello-testa`, `pannello-corpo`, `pannello-piede`, `campi-spesa campi-ricorrente`, `campo`,
`etichetta-campo`, `importo-spesa dato`, `errore-campo`, `spiega`, `allineamento`, `azioni`, `btn`, `scelta-categoria`, `pastiglia`). Nel CSS isolato solo ciò
che manca, coi token di app.css (`--s1`…`--s7`, `--bordo`, `--testo-tenue`, `--t-sm`): bersagli almeno 44px, nessun testo sotto 12px, nessun colore nuovo,
nessuna animazione nuova, nessun blocco `prefers-reduced-motion`.
WCAG: 2.1 AA

## 1. `Services/PrimiPassi.cs`
Le firme e il comportamento sono in `handoff/34-primi-passi/brief-implementer-1.md` («FIRME ATTESE», «COMPORTAMENTO»): scrivili così, con un
`<summary>` breve in italiano dove il perché non è ovvio. Riusa `CalcoliRicorrenti.CarteSceglibili/Prossima`, `Denaro.Verifica/Prova`,
`Testi.MessaggioImporto`, `SchemaCampi.ChiaveConfronto`; confronti fra stringhe `StringComparer.Ordinal`. Le frasi di `Errore` nominano la riga
(«Affitto: scegli il giorno del mese.», «C'è già «Netflix», 9,99 € il 5: cambiala dalla pagina Ricorrenti, oppure usa un altro nome.»). Mai un importo
scritto «€ 5»: sempre «5,00 €» con `Denaro.Testo`.

## 2. `Shared/PannelloPrimiPassi.razor`
MODELLO: `Shared/PannelloAllineaTutto.razor` (leggilo tutto): stessa ossatura, stesso ordine del codice, stessi commenti brevi. Differenze:

Parametri: `Aperto` (bool), `SpazioId` (Guid), `NomeSpazio` (string), `Invocante` (ElementReference?), `OnChiudi`, `OnSalvato` (EventCallback); più
`[CascadingParameter] public SegnaSpesa Pannello { get; set; } = default!;`. La pagina non passa dati: **il pannello li legge da sé**, perché anche la
Home lo ospita. Inject: `CarteRepository Carte`, `RecurringExpenseRepository Ricorrenti`, `BudgetRepository Budget`, `ExpenseCategoryRepository Categorie`,
`AuthStateService AuthState`. Chi lo ospita usa `@key` sullo spazio: `SpazioId` non cambia nella vita del componente.

`private async Task<bool> Leggi()`: `Carte.ElencaAsync`, `Ricorrenti.ElencaAsync`, `Budget.ElencaAsync` in un `DatiPrimiPassi`, e le personali con
`Categorie.NomiOVuotoAsync(SpazioId, "PrimiPassi")`. Non lancia mai: un errore va in `Diagnostica.ErroreGestito`, torna false e lascia `dati` com'era.
All'apertura (passaggio chiuso→aperto in `OnParametersSetAsync`): indice 0, `dati = null`, campi puliti, `righe = PrimiPassi.RigheNuove()`, poi `Leggi()`.
Mentre legge: `<p class="spiega" role="status">Leggo cosa c'è già…</p>`. Lettura fallita: «Non riesco a leggere questo spazio adesso.» e un pulsante
«Riprova» nel piede (senza Salta né Conferma: senza sapere cosa c'è non si scrive).

Testa: `pannello-etichetta` «In {NomeSpazio} · passo {i} di 4», `h2` «Primi passi», «Chiudi». Nel corpo ogni passo apre con un `h3` con la domanda,
`tabindex="-1"` e `@ref`: **il fuoco, all'apertura, a ogni cambio di passo e dopo un errore, va sempre lì** (niente fuoco sui campi: sul telefono aprirebbe
la tastiera sopra la spiegazione). Per il resto fuoco, Escape, velo, ritorno all'invocante e `inert` come nel modello.

**Passo 1 — «Dove tieni i soldi?»** tre casi, secondo `dati`:
- `PrimiPassi.Principale(dati.Carte)` c'è: «La tua carta principale è «X».» e nel piede il primario è «Avanti» (niente da scrivere).
- `PrimiPassi.SiCreaLaCarta(SpazioId, dati.Carte)`: campi «Nome» (maxlength 40, placeholder «Per esempio: Conto, Postepay») e «Quanto c'è oggi» (`importo-spesa dato`,
  `CalcoliCarte.ProvaSaldo`, stesso errore del modello alla riga 66). Spiega: «Il conto o la carta che usi di più. Scrivi quanto c'è adesso: quello che
  hai speso prima non serve.» Conferma = `Carte.CreaAsync(SpazioId, autore, nome.Trim(), saldo, DateTime.Today)` e poi `Carte.ScegliPrincipaleAsync(SpazioId, creata.Id)`.
- altrimenti (carte senza principale, anche dopo un errore a metà fra le due scritture): select «Quale usi di più?» con `CalcoliRicorrenti.CarteSceglibili`,
  la prima già scelta; Conferma = solo `ScegliPrincipaleAsync`. `ScegliPrincipaleAsync` che torna false: «Questa carta non c'è più o non puoi modificarla.»

**Passo 2 — «Cosa esce o entra da solo ogni mese?»** Spiega: «Compila solo quello che ti serve: da lì in poi Eton lo segna da solo, ogni mese. Se una cifra
cambia, scrivine una vicina: la correggi quando vuoi.» Se `OgniMese` non è vuoto, un `dl.allineamento` con nome e «550,00 € · {CalcoliRicorrenti.Cadenza(…)}».
Poi le `righe`, saltando le pronte per cui `GiaSegnata` è vero: ogni riga è un gruppo (`role="group"` con `aria-label` = nome, o «Un'altra») con «Quanto» e «Giorno del mese»
(select: 0 = «scegli», 1…31, come `Pages/RicorrenteEdit.razor:266`). La riga libera ha in più «Nome» (maxlength 200) e il select «Esce»/«Entra» su `Tipo`.
In fondo: «31 = ultimo giorno del mese. Se scegli il giorno di oggi, la prima si segna subito.» e, se la principale è fra le `CarteSceglibili`,
«Le uscite tolgono i soldi da «X»; le entrate, come lo stipendio, non cambiano il saldo della carta: lo rimetti a posto quando allinei.»
Conferma (attiva se almeno una riga compilata e non già segnata): `PrimiPassi.Errore` → si mostra e ci si ferma; poi `DaCreare` e un `Ricorrenti.CreaAsync(SpazioId, autore, d)` per volta.
Tutte create: la riga libera torna vuota.

**Passo 3 — «Vuoi un tetto per qualcosa?»** Spiega: «Un limite al mese per una categoria: Eton ti dice quanto resta. Uno basta per cominciare.» I budget aperti
(`EndsOn` null) in un `dl.allineamento` («Spesa», «300,00 € al mese»). Categoria con le pastiglie di `CalcoliBudget.CategorieDisponibili(dati.Budget, personali)`, markup come
`Shared/PannelloSpesa.razor` (cerca `scelta-categoria`), nessuna scelta all'inizio; «Quanto al mese» (`Denaro.Verifica` + `Testi.MessaggioImporto`); select «Pagato di
solito con» come `Pages/BudgetEdit.razor:142` («Nessuna» più le `CarteSceglibili`), solo se ce ne sono: entrando nel passo parte dalla principale se è sceglibile.
Se tutte le categorie hanno già un tetto, solo il riepilogo e «Avanti». Conferma = `Budget.CreaAsync(SpazioId, autore, categoria, importo, "", CalcoliBudget.InizioDiUnNuovo(dati.Budget, categoria, DateTime.Today), null, carta)`,
poi categoria e importo tornano vuoti.

**Passo 4 — «Segna la prima spesa»**, che è anche la chiusura: `dl.allineamento` con `PrimiPassi.Riepilogo(dati, DateTime.Today)`, poi «Non serve segnare tutto, e il passato
lascialo dov'è: segna quello che ti interessa da oggi. Una volta al mese apri «Carte e budget» e premi «Allinea tutto»: scrivi il saldo vero e i conti tornano.»
Piede: «Indietro» e «Finisci qui» (chiude), primario pieno «Segna la prima spesa»: chiude il pannello e poi chiama `Pannello.Apri(Invocante)`. In questo caso il pannello
**non** riporta il fuoco all'invocante (lo prende il pannello della spesa): un flag. Non passare `carta:`: `SegnaSpesa` propone già la principale, e la
carta di un budget deve poter vincere quando si cambia categoria; un commento lo dice.

**Conferma, e perché non nascono doppioni** (il cuore del brief):
1. `occupato = true`, `errore = null`; si ricorda cosa mostrava il passo 1 (creare o scegliere).
2. `Leggi()` di nuovo **prima di scrivere**: false → «Non riesco a controllare cosa c'è già: riprova fra un momento.» e non si scrive niente.
3. Se i dati appena letti cambiano la domanda, non si scrive: passo 1, il caso non è più quello mostrato → «Nel frattempo le carte sono cambiate: controlla e conferma di
   nuovo.»; passo 3, la categoria non è più fra le disponibili → «C'è già un tetto per {categoria}.». Il passo 2 si regola da solo con `Errore` e `DaCreare`.
4. L'autore da `AuthState.GetUserIdAsync()` come nel modello alla riga 361.
5. Si scrive. Un'eccezione può arrivare anche quando la scrittura è riuscita: per questo, tentata una scrittura, riuscita o no, si fa sempre `Leggi()` e poi `OnSalvato`, così il passo
   mostra ciò che c'è davvero e una nuova conferma crea solo ciò che manca. Riuscita → avanti di un passo.
Errori come nel modello (righe 323-338): `LimitiCampi.Messaggio`, poi il generico; mai il testo del database a schermo. Mentre è occupato non si chiude e non si cambia passo.

«Salta» va avanti senza scrivere e lascia ciò che è scritto nei campi; «Indietro» torna al passo prima (disattivato al primo).

BUDGET DI COMPLESSITÀ: nessun tipo nuovo oltre a quelli del brief 1; un helper con un solo call-site va inline; circa 100 righe per il servizio, 380 per il pannello, 40 di CSS.
Testi semplici, senza gergo; commenti brevi in italiano con gli accenti giusti.
