# Unità 66: contratti fra i brief

Due procedure guidate: «spendere meno in qualcosa» (`Meno`) e «mettere da parte per qualcosa» (`Parte`). Qui c'è la logica, senza
interfaccia. I testi sono quelli della pagina approvata (`docs/direzione-visiva.html` 2730-2830): si copiano, non si riscrivono.
Le cifre passano da `Denaro.Testo`; fra cifra e «€» ci va lo spazio non separabile (`\u00a0`), come fa `TestiSegna.Euro`.

## `Services/Procedure.cs` (puro, nessun accesso al database)

```csharp
public enum PassoMeno { Categoria, Quanto, Fine }
public enum PassoParte { Nome, Serve, Quanto, Fine }

/// La bozza di «spendere meno». Vive in memoria, una per spazio.
public sealed class BozzaMeno
{
    public PassoMeno Passo { get; set; }
    public string Scelta { get; set; } = "";     // una categoria, oppure Procedure.Altro
    public string Libera { get; set; } = "";
    public string Importo { get; set; } = "";
    public bool Tentata { get; set; }            // una scrittura è già partita: la risposta può essersi persa
    public Guid? Limite { get; set; }            // il limite creato: con questo la procedura è finita
    public string Categoria => (Scelta == Procedure.Altro ? Libera : Scelta).Trim();
}

public sealed class BozzaParte
{
    public PassoParte Passo { get; set; }
    public string Scelto { get; set; } = "";     // un nome proposto, oppure Procedure.Altro; vuoto se Salvadanaio c'è
    public string Libero { get; set; } = "";
    public Guid? Salvadanaio { get; set; }       // uno che c'era già, o quello creato
    public bool Creato { get; set; }             // Salvadanaio l'ha creato questa bozza
    public string Serve { get; set; } = "";
    public DateTime? Entro { get; set; }
    public string Importo { get; set; } = "";    // «Adesso»; vuoto = niente
    public bool OgniMese { get; set; }
    public int Giorno { get; set; } = 1;         // 1-28
    public Guid? Da { get; set; }                // la carta di partenza; null = la principale, poi la prima, poi nessuna
    public bool Tentata { get; set; }
    public Guid? Trasferimento { get; set; }     // l'id nasce prima della scrittura e resta
    public Guid? Passaggio { get; set; }
    public bool Finita { get; set; }
    public string Nome => (Scelto == Procedure.Altro ? Libero : Scelto).Trim();
}

public sealed record DatiProcedure(DatiCarte Carte, IReadOnlyList<CategoryBudget> Limiti, IReadOnlyList<string> Personali,
    IReadOnlyList<Expense> RigheMese);   // i movimenti del mese in corso

public static class Procedure
{
    public const string Altro = "*";
    public static readonly IReadOnlyList<string> NomiParte = ["Vacanze", "Imprevisti", "Un regalo"];

    /// Il nome come lo scrive Eton se la categoria di spesa c'è già (senza badare alle maiuscole), altrimenti quello scritto.
    public static string CategoriaVera(string scritta, IReadOnlyList<string> personali);

    /// Che cosa manca al passo della bozza; null se si può andare avanti. A Fine ricontrolla tutti i passi.
    public static Mancanza? Manca(BozzaMeno b, DatiProcedure dati);
    public static Mancanza? Manca(BozzaParte b, Guid spazioId, Guid? autore, DatiProcedure dati);

    /// I salvadanai che si possono scegliere: in uso, dello spazio, TipoCarta.Risparmio.
    public static IReadOnlyList<Card> Salvadanai(Guid spazioId, DatiCarte dati);

    /// La carta da cui si prendono: b.Da se è ancora sceglibile, poi la principale, poi la prima; null se non ce n'è.
    public static Card? Partenza(BozzaParte b, Guid spazioId, DatiCarte dati);

    /// La cifra della Home oggi e dopo il salvataggio, col ricalcolo vero (CalcoliSpendibile.Calcola) su una copia dei dati.
    /// Le due null se la Home non ha una cifra.
    public static (decimal? Prima, decimal? Dopo) Effetto(BozzaParte b, Guid spazioId, DatiProcedure dati, DateTime oggi);

    /// Le frasi di «Va bene così?», già in ordine.
    public static IReadOnlyList<string> Riepilogo(BozzaMeno b, Guid spazioId, DatiProcedure dati, DateTime oggi);
    public static IReadOnlyList<string> Riepilogo(BozzaParte b, Guid spazioId, DatiProcedure dati, DateTime oggi);

    /// Speso in questa categoria nel mese di oggi.
    public static decimal Speso(string categoria, DatiProcedure dati, DateTime oggi);

    /// La proposta «il saldo è fermo»: da 30 giorni in poi (CalcoliCarte.ServePromemoria) e, se è stata chiusa, dopo altri 30 giorni.
    public static bool ProponiSaldo(int? giorni, DateTime? chiusaIl, DateTime oggi);
}
```

`Mancanza(Frase, Campo)` è quella di `Services/Intervista.cs`. I `Campo`: `categoria`, `libera`, `importo`, `nome`, `libero`, `serve`.

### Frasi di `Manca`
- Meno, Categoria: niente scelto → «Tocca una categoria.» (`categoria`); Altro e campo vuoto → «Scrivi un nome, per esempio Medicine.» (`libera`);
  c'è già un limite aperto (`EndsOn` null) su quella categoria e non è `b.Limite` → «Per «X» c'è già un limite: lo trovi in Home.»
  (`categoria`, o `libera` se scritta); nome nuovo non valido → la frase di `CategorieSpesa.ErroreNome` (`libera`). Un nome scritto uguale a una
  categoria che c'è già non è un errore: vale quella.
- Meno, Quanto: vuoto → «Scrivi la cifra, per esempio 60,00.»; non valido → `Testi.MessaggioImporto(Denaro.Verifica(...))` (`importo`).
- Parte, Nome: niente → «Tocca un nome.» (`nome`); Altro e vuoto → «Scrivi un nome, per esempio Bici nuova.» (`libero`); oltre 40
  caratteri → «Il nome può avere al massimo 40 caratteri.» (`libero`); una carta dell'autore ha già quel nome (`CalcoliCarte.CartaColNome`)
  ed è un salvadanaio in uso → ««X» c'è già: sceglilo qui sopra, oppure scrivi un altro nome.»; altra carta → ««X» c'è già: scegli un altro nome.»
  Con `Salvadanaio` valorizzato il nome non si controlla.
- Parte, Serve: `CalcoliObiettivo.ErroreImporto(Serve, Entro)` (`serve`).
- Parte, Quanto: vuoto va bene, salvo `OgniMese` → «Per ripeterlo ogni mese serve una cifra, per esempio 50,00.»; altrimenti il messaggio
  dell'importo (`importo`). «0» o «0,00» vale come vuoto.

### Frasi di `Riepilogo`
Meno: (1) «CAT: al massimo X € al mese.» (2) resto ≥ 0 «Questo mese ne restano X.» senza spese vale l'intero; sotto zero «Questo mese sei già
oltre di X €: puoi partire lo stesso, e a MESE+1 si ricomincia.» (3) con la cifra «La cifra della Home non cambia: resta X €. Un limite ti dice
a che punto sei, non blocca niente.»; senza cifra «Un limite ti dice a che punto sei, non blocca niente.» Se il limite nuovo parte da un mese dopo
(`CalcoliBudget.InizioDiUnNuovo`), la (2) è «Comincia a MESE.»

Parte: (1) «NOME: da parte ci sono X €.», con quanto serve «NOME: da parte ci sono X € dei Y € che servono.», raggiunto «…che servono, ci sei già.»;
X è il saldo del salvadanaio più quello che si mette adesso. (2) cifra cambiata «La cifra della Home passa da X € a Y €.», e se Y < 0 «La cifra della Home
passa da X € a Y €: così non ci starebbe tutto quello che deve ancora uscire.»; uguale «La cifra della Home non cambia: resta X €.»; senza cifra «La Home
non ha ancora una cifra: quando scrivi quanto hai, questi restano a parte.» (3) solo se c'è un importo: «In banca questi soldi li sposti tu: Eton li segna
soltanto.», e con `OgniMese` si aggiunge « Ogni mese, il G, li segna da solo.» (con «l'1», «l'8», «l'11»: usare `TestiSegna.Il` se dà quella forma).

## `Services/ScrittoreProcedure.cs`

```csharp
public interface IArchivioProcedure
{
    Task<DatiProcedure> LeggiAsync(Guid spazioId);
    Task CreaCategoriaAsync(Guid spazioId, Guid autore, string nome);
    Task<CategoryBudget> CreaLimiteAsync(Guid spazioId, Guid autore, string categoria, decimal importo, DateTime inizio);
    Task<bool> TogliLimiteAsync(Guid limiteId);
    Task<Card> CreaSalvadanaioAsync(Guid spazioId, Guid autore, string nome, DateTime oggi, Guid? madre);
    Task<bool> SalvaObiettivoAsync(Guid cartaId, decimal? obiettivo, DateTime? entro);
    Task TrasferisciAsync(Guid spazioId, Guid autore, Guid? da, Guid a, decimal importo, DateTime data, Guid id);
    Task<bool> AnnullaTrasferimentoAsync(Guid id);
    Task<CardTransferRule> CreaPassaggioAsync(Guid spazioId, Guid autore, Guid da, Guid a, DatiPassaggio dati);
    Task<bool> TogliPassaggioAsync(Guid id);
    /// Archivia, poi elimina, come ArchivioIntervista.TogliContoAsync.
    Task TogliSalvadanaioAsync(Card letta);
}

public sealed class ScrittoreProcedure(IArchivioProcedure archivio)
{
    /// Null se è scritto. Una Mancanza se intanto è cambiato qualcosa (e allora non ha scritto). Le eccezioni risalgono e si può riprovare.
    public Task<Mancanza?> SalvaAsync(Guid spazioId, Guid autore, BozzaMeno b, DateTime oggi);
    public Task<Mancanza?> SalvaAsync(Guid spazioId, Guid autore, BozzaParte b, DateTime oggi);
    /// «Annulla» della conferma: toglie ciò che questa bozza ha scritto; falso se non ci è riuscito. La bozza resta scritta, pronta a rifarsi.
    public Task<bool> AnnullaAsync(Guid spazioId, BozzaMeno b);
    public Task<bool> AnnullaAsync(Guid spazioId, BozzaParte b);
}
```

Regole di scrittura:
- Una scrittura per volta (semaforo, come `ScrittoreIntervista.UnaPerVolta`): due tocchi insieme scrivono una volta. Una bozza già scritta
  (`Limite` valorizzato, `Finita`) torna null senza scrivere.
- Si rilegge prima di scrivere e si ripassa `Manca` a Fine; `Tentata` diventa vero subito prima della prima scrittura.
- Meno: se `Tentata` e c'è un limite aperto dell'autore, stessa categoria e stesso importo, è quello della risposta persa: si riprende, non si dice
  «c'è già». Categoria nuova: si crea solo se non c'è (rilettura). Inizio: `CalcoliBudget.InizioDiUnNuovo`.
- Parte: salvadanaio con saldo iniziale 0 da oggi, madre `CalcoliCarte.MadrePerNuovo(CalcoliCarte.ConSezioni(CalcoliCarte.Elenco(...)), partenza)`.
  Con `Tentata`, uno in uso dell'autore con quel nome e tipo Risparmio è quello della risposta persa: si riprende con `Creato` vero. Obiettivo: solo se diverso da
  quello che c'è, e con `Serve` vuoto non si toglie quello di un salvadanaio che c'era già. Trasferimento di oggi solo con un importo; se l'id è già fra i
  trasferimenti letti non si ripete. `OgniMese`: anche una regola `ModoPassaggio.Fisso`, `CadenzaPassaggio.Mensile`, col giorno scelto, inizio = quel giorno del mese dopo,
  nota «Messi da parte»; con `Tentata`, una uguale (`CalcoliPassaggi.StessaRegola`, stesse carte, stesso autore) si riprende. Senza una carta di partenza niente regola.
- Se fallisce a metà risale l'eccezione; riprovando riparte da dove era, senza doppioni.
- `AnnullaAsync` di Parte: regola, poi trasferimento, poi salvadanaio solo se `Creato` e se non ha altri movimenti, sezioni o regole; poi azzera gli id e
  `Finita`/`Tentata`. Un salvadanaio che c'era già riprende l'obiettivo di prima. Una riga già assente è un passo riuscito. La categoria creata resta.

## `Services/ArchivioProcedure.cs`
`IArchivioProcedure` sopra i repository, sul modello di `Services/ArchivioIntervista.cs`; nota del trasferimento «Messi da parte».
Il rifiuto del database per due limiti sovrapposti (`CalcoliBudget.RifiutoPerSovrapposizione`) risale: chi mostra l'errore lo dice in parole normali.

## Precisazioni del 2026-12-23 (dopo il giro dei test; vincono su ciò che sta sopra)
- **Gli id nascono nella bozza prima della scrittura** e si riprende solo per id, mai per nome, categoria o importo. Le tre `Crea…Async` di
  `IArchivioProcedure` (limite, salvadanaio, passaggio) prendono un `Guid id` in fondo. `BozzaMeno.Finita` dice che il limite è scritto.
- `BozzaParte.DaFuori`: i soldi non vengono da una carta di Eton; `Procedure.Partenza` è null, il trasferimento non ha partenza e la cifra della Home non cambia.
- **Un salvadanaio vuole una carta che lo contenga** (`CarteRepository.ControllaTipo`): madre null non è ammessa. `Manca(BozzaParte)` al passo Nome (e
  quindi a Fine), senza `Salvadanaio` e senza nessuna madre possibile, rende «Prima dimmi quanti soldi hai: un salvadanaio sta dentro un conto.»
  (`nome`), prima di ogni altro controllo. Il parametro `madre` di `CreaSalvadanaioAsync` è `Guid`, non nullable.
- Il giorno si scrive con `TestiSegna.Il` («il 1», «l'8», «l'11»).
- Una cifra negativa si scrive col segno «−» come nel resto dell'app.
- `BozzaParte.ObiettivoPrima`: `(decimal? Cifra, DateTime? Entro)?`, valorizzato dallo scrittore quando cambia l'obiettivo di un salvadanaio che c'era: serve ad
  «Annulla» anche con un'altra istanza dello scrittore; dopo l'annullamento torna null.
- `Campo` delle frasi «c'è già» di Parte: `libero` se il nome è scritto, `nome` se è uno di quelli proposti.
- Dopo «Annulla»: Meno azzera `Limite`; Parte azzera `Trasferimento`, `Passaggio`, `Finita`, `Tentata`; `Salvadanaio` e `Creato` solo se il salvadanaio
  creato è stato tolto. Se il salvadanaio creato resta perché ha dell'altro, il risultato è vero.
- Con un salvadanaio già scelto il NOME del riepilogo è quello della carta. `Effetto` non cambia la bozza.
