# Unità 65 — contratti fra i brief

Fonte dell'aspetto e dei testi: `docs/direzione-visiva.md` §5-6 e `docs/direzione-visiva.html` (CSS 349-381, HTML 450-458,
intervista JS 2599-2743, cornice e azioni 2824-3062, inviti 1217-1239). Se differiscono vale la pagina.

## Tabella

| Area | File | Agente | Dipende da |
|---|---|---|---|
| T prove | `Eton.Tests/IntervistaTests.cs`, `RicordoIntervistaTests.cs`, `ScrittoreIntervistaTests.cs`, `RicordiGuideTests.cs` | 1 | questo file |
| L logica | `Services/Intervista.cs`, `RicordoIntervista.cs`, `ScrittoreIntervista.cs`, `ArchivioIntervista.cs`, `RicordiGuide.cs`, `Program.cs` | 2 | T |
| U cornice e passi | `Shared/CorniceGuidata.razor(.css)`, `Shared/Intervista.razor(.css)`, `Shared/VoceOgniMese.razor(.css)`, `wwwroot/js/cornice.js`, `Shared/Icona.razor`, `Shared/Disegno.razor` | 3 | L (firme qui sotto) |
| I inviti e rimozione | `Shared/InvitoIntervista.razor(.css)`, `RiquadroCifra.razor`, `Pages/Home.razor`, `Spese.razor`, `Budget.razor`, `Privacy.razor`; via `InvitoPrimiPassi*`, `PannelloPrimiPassi*`, `Services/PrimiPassi.cs`, `PrimiPassiTests.cs` | 4 | U (parametri qui sotto) |
| P punto 8 | `Pages/NoteEdit`, `ItemEdit`, `CollectionEdit`, `SpaceDetail` | 5 | niente |

## L — logica (namespace `Eton.Services`)

```csharp
public enum PassoIntervista { Ciao, Soldi, Mese, Aiuto, Fine }

public sealed class ContoScritto            // la scheda del conto, legata ai campi
{
    public const string AltroNome = "*";
    public Guid? Carta { get; set; }         // null finché non è salvato
    public string Scelto { get; set; } = ""; // uno di Intervista.NomiConto, oppure AltroNome
    public string Libero { get; set; } = "";
    public string Importo { get; set; } = "";
    // calcolate, fuori dal JSON ([JsonIgnore]): Nome (Scelto o Libero, Trim), Iniziato (Scelto o Importo non vuoti)
}

public sealed class VoceMensile
{
    public string Nome { get; set; } = "";
    public string Icona { get; set; } = "altro";
    public string Categoria { get; set; } = "Altro";
    public string Tipo { get; set; } = TipoMovimento.Spesa;
    public bool Libera { get; set; }
    public string Importo { get; set; } = "";
    public int Giorno { get; set; }          // 0 = non scelto
    public bool? GiaUscita { get; set; }
    public Guid? Regola { get; set; }        // null finché non è salvata
    public bool DaPrima { get; set; }        // la regola ha già un movimento fino a oggi, o è cominciata prima di questo mese:
                                             // non si chiede «già uscito?», non si toglie da qui
    // [JsonIgnore] bool Entrata, bool Iniziata (importo, giorno, o nome se Libera)
}

public sealed class StatoIntervista
{
    public PassoIntervista Passo { get; set; }
    public bool Iniziata { get; set; }
    public bool Finita { get; set; }
    public bool InvitoChiuso { get; set; }
    public ContoScritto Conto { get; set; } = new();
    public List<VoceMensile> Voci { get; set; } = [];   // solo uscite
    public VoceMensile Stipendio { get; set; } = …;      // Entrata, «Stipendio», categoria «Stipendio»
}

public enum MancaVoce { Niente, NonIniziata, Nome, Importo, Giorno, Risposta }   // Niente = completa

public static class Intervista              // pura, senza rete né orologio
{
    public static readonly IReadOnlyList<string> NomiConto; // "Conto in banca","Carta prepagata","Satispay"
    public static StatoIntervista Nuova();   // le quattro voci pronte e lo stipendio
    public static bool ChiedeSeUscita(VoceMensile v, DateTime oggi);  // !DaPrima, giorno scelto, DataDelMese <= oggi (oggi compreso)
    public static MancaVoce Manca(VoceMensile v, DateTime oggi);
    public static string? ErroreConto(ContoScritto c, Guid? autore, IReadOnlyList<Card> carte); // frasi della guida; null = completo
    public static PrimaVolta? Quando(VoceMensile v, DateTime oggi, DateTime? saldoDal);
    public static DatiRegola? Regola(VoceMensile v, DateTime oggi, Guid? carta, DateTime? saldoDal); // null se incompleta
    public static void Riallinea(StatoIntervista s, Guid spazioId, DatiIntervista dati, DateTime oggi);
    public static bool SiApreDaSola(DatiIntervista dati, bool haRicordo, bool haCategorieUsate); // spazio del tutto vuoto e nessun ricordo
    public static bool DaRiprendere(StatoIntervista? s, bool haConto); // s?.Finita == true ? false : !haConto || s?.Iniziata == true
}

public sealed record DatiIntervista(DatiCarte Carte, IReadOnlyList<Expense> Movimenti); // Movimenti: dal primo del mese a oggi+40 giorni
```

**`Quando`** (`saldoDal` = `OpeningBalanceOn` della carta, null senza carta):
- giorno di questo mese dopo oggi → `new(data, null, true)`;
- giorno oggi o passato, risposta mancante → null;
- «Sì»: se `saldoDal` c'è e `data > saldoDal` → `new(data, data, false)` (è uscito dopo che il saldo è stato scritto, va tolto);
  altrimenti → `new(<stesso giorno del mese prossimo>, null, true)`, nessun movimento: è già fuori dal saldo;
- «No»: `new(data, <ultimo del mese, o domani se oggi è l'ultimo>, false)`, anche se il giorno è oggi. Mai una data fino a oggi.

**`Regola`**: importo, nome `Trim()`, categoria, ogni 1 mese, `Kind: v.Tipo`, `Carta: carta` **anche per lo stipendio**, `Inizio` da `Quando`.

**`Riallinea`**: le voci e il conto si rileggono dai dati veri. Una voce con `Regola` prende nome, importo (`Denaro.TestoDigitabile`), giorno, `DaPrima`,
e se `ChiedeSeUscita` la risposta è `StartsOn` dopo questo mese → true, altrimenti false; se la regola non c'è più o è finita
(`CalcoliRicorrenti.Prossima` null) la voce libera sparisce, la pronta torna vuota. Una voce pronta (e lo stipendio) senza `Regola` e non iniziata si lega alla
regola viva dello stesso `Kind` e nome (`SchemaCampi.ChiaveConfronto`), mai a una già legata. Ciò che è scritto a metà resta com'è.
Conto con `Carta` sparita, archiviata o eliminata → `new()`; altrimenti nome e saldo di adesso.

Categorie: «Affitto o mutuo» Casa, «Luce e gas» Casa, «Telefono» Casa, «Abbonamenti» Svago, libere «Altro»: l'elenco dell'app
(`Services/CategorieSpesa.cs:25`) non ha «Bollette» né «Abbonamenti». Icone: casa, bolletta, telefono, ripeti, altro; stipendio: spese.

```csharp
public class RicordoIntervista              // stampo: Services/UltimaCarta.cs; chiave localStorage "eton.intervista"
{
    // JSON { "Utente": "...", "Spazi": { "<guid>": StatoIntervista } }; di un altro utente o illeggibile = niente
    public static string Registra(string? archivio, string utenteId, Guid spazio, StatoIntervista stato);
    public static StatoIntervista? Cerca(string? archivio, string utenteId, Guid spazio);
    public void Ricorda(string utenteId, Guid spazio, StatoIntervista stato);   // non lancia mai
    public StatoIntervista? Per(string? utenteId, Guid spazio);                 // non lancia mai
}
```
Si cancella in `RicordiGuide.Dimentica()`, che già parte con «Esci».

```csharp
public interface IArchivioIntervista        // il vero è ArchivioIntervista, sopra i tre repository
{
    Task<DatiIntervista> LeggiAsync(Guid spazioId);
    Task<Card> CreaContoAsync(Guid spazioId, Guid autore, string nome, decimal saldo, DateTime oggi);
    Task<bool> ScegliPrincipaleAsync(Guid spazioId, Guid cartaId);
    Task<bool> RinominaContoAsync(Card letta, string nome);
    Task CorreggiSaldoAsync(Guid spazioId, Guid autore, Guid cartaId, decimal differenza, DateTime oggi);
    Task TogliContoAsync(Card letta);       // archivia, poi elimina
    Task<RecurringExpense> CreaRegolaAsync(Guid spazioId, Guid autore, DatiRegola dati);
    Task SegnaPrimaAsync(RecurringExpense regola, DateTime periodo, DateTime data);
    Task<bool> SalvaRegolaAsync(RecurringExpense letta, DatiRegola dati);
    Task<bool> TogliRegolaAsync(Guid regolaId);   // con i suoi movimenti
}

public sealed class ScrittoreIntervista(IArchivioIntervista archivio)   // uno per apertura dell'intervista
{
    // Una scrittura per volta (SemaphoreSlim). Ogni metodo rilegge, scrive solo la differenza, torna i dati riletti dopo.
    // Le eccezioni risalgono: la voce resta senza Regola (o com'era) e si può riprovare.
    public Task<DatiIntervista> SalvaContoAsync(Guid spazioId, Guid autore, ContoScritto c, DateTime oggi);
    public Task<DatiIntervista> SalvaVoceAsync(Guid spazioId, Guid autore, VoceMensile v, DateTime oggi);
    public Task<DatiIntervista> TogliVoceAsync(Guid spazioId, VoceMensile v, DateTime oggi);
    public Task<DatiIntervista> TogliContoAsync(Guid spazioId, ContoScritto c);
    public static bool PuoTogliereConto(Guid cartaId, DatiIntervista dati); // non principale, nessuna spesa, passaggio o regola sopra
}
```

**`SalvaContoAsync`**: incompleto (`ErroreConto`) → non scrive. Senza `Carta`: se c'è già una carta viva dello stesso autore con lo stesso nome e lo stesso saldo
iniziale di oggi, la prende (la risposta di prima si è persa); se no la crea. Poi, se nello spazio non c'è una principale viva, la sceglie. Con `Carta`: rinomina se il
nome è diverso, corregge il saldo se `CalcoliCarte.DifferenzaAllineamento` non è 0. Infine lega alla principale le regole vive **create dall'intervista e senza carta**:
lo fa chi chiama, ripassando le voci con `Regola` da `SalvaVoceAsync`.

**`SalvaVoceAsync`** (la carta è la principale viva dello spazio, o nessuna):
- completa, senza `Regola`: se fra le regole vive e non legate ce n'è una identica (Kind, nome, importo, giorno) la prende, se no la crea; poi se
  `SegnaSubito` c'è, `SegnaPrimaAsync`; solo a tutto riuscito `v.Regola = id`. Se `SegnaPrimaAsync` fallisce: `TogliRegolaAsync`, poi l'eccezione risale;
- completa, con `Regola`, niente di diverso da com'è scritta (importo, nome, giorno, carta, inizio): nessuna scrittura;
- diversa e la regola ha un movimento con data fino a oggi, o è cominciata prima di questo mese: `SalvaRegolaAsync` tenendo il suo `StartsOn`; false → eccezione;
- diversa e nessun movimento fino a oggi: `TogliRegolaAsync` (false → eccezione), `v.Regola = null`, poi come se fosse nuova;
- incompleta con `Regola` e non partita: `TogliRegolaAsync`, `v.Regola = null`; partita: non tocca niente.
Due chiamate insieme con la stessa voce creano **una** regola.

## U — componenti

```razor
<CorniceGuidata Aperta NomeAvanzamento="2 di 3" Passo="2" Passi="3" Titolo Frase Disegno Occupato TestoAvanti
    MostraIndietro MostraSalta MostraBasta TestoSalta
    OnAvanti OnIndietro OnSalta OnBasta OnChiudi OnIndietroTelefono Errore ChildContent />
```
`<dialog class="guida">` aperto con `showModal()` da `wwwroot/js/cornice.js`: fuoco trattenuto, resto inerte ed Esc li dà il browser. Non sa niente dell'intervista
(la riusa la 66). Si chiama `CorniceGuidata` e non `Pannello…`: `PannelliTests` pretende altro dai `Pannello*`.

```razor
<Intervista @ref SpazioId Spendibile="Spendibile?" CifraLetta="bool" OnSalvato="EventCallback" OnChiusa="EventCallback" />
   public Task ApriAsync(ElementReference? invocante, PassoIntervista? passo = null)
```
`OnSalvato`: la pagina rilegge (attesa); `OnChiusa`: a dialogo chiuso, l'invito si ricalcola. La cifra di «Ecco da dove parti» è `Spendibile`, quella della Home: non si ricalcola.

## I — invito

`InvitoIntervista` (al posto di `InvitoPrimiPassi`, stessa posizione in Home, `@key` sullo spazio) ospita `<Intervista>` e il blocco chiudibile con la cifra, e dice alla
Home quale invito mostrare senza cifra: `public enum InvitoHome { Partiamo, Riprendiamo, SoloSaldo }` in `Services/Intervista.cs`.
`RiquadroCifra`: `[Parameter] InvitoHome? Invito`, `string? Punto` (titolo del passo dove si era), `EventCallback<ElementReference> OnGuida`.

## Correzioni dopo le revisioni (valgono al posto di ciò che sopra dice altro)

Proprietà: **L** = `Services/*` e `Eton.Tests/*`; **U** = `Shared/*`, `Pages/*`, `wwwroot/*`. Nessuno tocca i file dell'altro.

### Firme
```csharp
// Services/Intervista.cs
public sealed record Mancanza(string Frase, string? Campo = null);      // Campo: "nome" | "libero" | "importo" | "giorno" | "risposta"
public static Mancanza? ErroreConto(ContoScritto c, Guid? autore, IReadOnlyList<Card> carte);
public static string Titolo(PassoIntervista passo);                     // unica fonte dei titoli; il saluto col nome resta in Intervista.razor
public static bool SpazioVuoto(DatiIntervista dati, bool haCategorieUsate);  // al posto di SiApreDaSola: il ricordo lo guarda chi chiama
// DaRiprendere sparisce: l'invito usa  stato is { InvitoChiuso: false, Iniziata: true, Finita: false }
public static void Riallinea(StatoIntervista s, Guid spazioId, Guid autore, DatiIntervista dati, DateTime oggi);
// VoceMensile: public bool Creata { get; set; }   nel JSON; true quando lo scrittore ha creato o ripreso la regola
// Services/ScrittoreIntervista.cs
public sealed class ScrittoreIntervista(IArchivioIntervista archivio, IEnumerable<Guid> legate)  // le regole già date alle voci dello stato
```

### L — comportamenti
- BH1 `Riallinea` lega a una voce pronta solo una regola di `autore` (`PaidBy`), mensile, senza rate, non fondo. Non mette mai `Creata`.
  Una regola con `Creata == false` tiene la carta che ha (anche nessuna) e non si elimina e ricrea.
- BH2 `_legate` nasce da `legate`.
- BH3 una scheda con `Carta` null, nome e saldo uguali a una carta viva dello stesso autore si riaggancia, in `Riallinea` e in `SalvaContoAsync`,
  con qualunque data del saldo iniziale (il saldo scritto si confronta con quello iniziale). Poi in `SalvaContoAsync` si allinea come sempre.
- BH5 `_create`: le regole create in questa apertura. Per quelle «partita» vale false, anche in `TogliVoceAsync`: «Sì» → «No» rifà il movimento
  a fine mese e «Togli» toglie davvero regola e movimento. Se `SegnaSubito` è dovuto e il movimento manca, la voce è diversa da com'è scritta.
  Se cambia solo ciò che non sposta l'inizio e non c'è un movimento da rifare, `SalvaRegolaAsync` tenendo la stessa regola.
- CO6/BH8a se `SegnaPrimaAsync` fallisce si tenta di togliere la regola; il fallimento di quel tentativo (false o eccezione) va in
  `Diagnostica.ErroreGestito` e risale SEMPRE il primo errore. Se la regola è rimasta: `v.Regola` = id, `Creata` = true, id in `_create` e `_legate`.
- BE1 `SalvaVoceAsync` divisa in due metodi privati: aggiorna, riprendi o crea.
- TH1 `RicordoIntervista.Registra` serializza una copia: nome e importo vuoti per le voci con `Regola` e per il conto con `Carta` (`Scelto`, `Libero`,
  `Importo`). Giorno e risposta restano. L'oggetto passato non cambia. `Riallinea` rimette i valori dai dati; se la regola non c'è più, la voce
  pronta torna quella di `Nuova()`, nome compreso.
- CO2 un solo metodo in `PrimaVolta` per la data del «non ancora uscito», usato da `Di` e da `Intervista.Quando`.

### U — comportamenti
- Adegua a tutte le firme qui sopra. In `Intervista.razor` un campo solo per l'errore; `VoceOgniMese` riceve `string? CampoErrato`.
- Lo scrittore nasce DOPO aver letto stato e dati, con le `Regola` di `Voci` e di `Stipendio`; `Riallinea` e `SpazioVuoto` nei loro punti di oggi.
- Il giro che, nato il conto, ricollega le voci alla principale passa solo quelle con `Creata`.
- BH3 dopo `Riprova` al passo Soldi si ricontrolla il conto come fa «Avanti».
- BH4 `Ricorda()` anche quando un salvataggio fallisce.
- BH6 i saldi mostrati: `CalcoliCarte.SaldoAFineDi(carta, dati.Carte, Oggi)`.
- BH7 le risposte lasciate a metà contano anche lo stipendio; «Rispondi adesso» porta ad Aiuto se manca solo quello.
- BH8b in Togli e TogliConto, se dopo un'eccezione `Regola`/`Carta` è già null la scheda si svuota comunque.
- CO7 il `ConSegno` locale sparisce: `importo < 0 ? CalcoliSpese.ConSegno(importo) : Denaro.Testo(importo)`.
- CO1 `Articolo` sparisce: `TestiSegna.Il` e `TestiSegna.Dal` (da rendere pubblico, `Shared/TestiSegna.cs:126`).
- CO3/BE5 i titoli vengono da `Intervista.Titolo`, anche in `InvitoIntervista`.
- CO4 via `BloccoLimiti.Rileggi()` e il suo commento (nessuno lo chiama più); i commenti che nominano i componenti tolti
  (`wwwroot/css/app.css:3051`, `Shared/PannelloSpesa.razor:648`) nominano quelli di oggi; `Pages/Budget.razor:178` riprende la `}` a capo.
- CO8 `.d-g { fill: var(--dis-l); }` in `Shared/Disegno.razor.css` e la classe al posto dello `style=`.
- Fuoco: dopo la X della proposta in Home (`InvitoIntervista.ChiudiProposta`) il fuoco va al primo «Segna una spesa» visibile, col meccanismo
  `data-segna` che usa già `PannelloSpesa.razor` (verso riga 648).
