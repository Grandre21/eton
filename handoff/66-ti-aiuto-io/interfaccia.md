# Unità 66: disegno dell'interfaccia

Sopra la logica di `contratti.md`. Testi e disposizione: `docs/direzione-visiva.html` 2600-2830, 2850-2970, 3064-3106 (pagina approvata).
La pagina è un prototipo: si copiano testi, ordine e valori, non il JavaScript. Dove il comportamento diverge vale questo file.

## Pezzi nuovi
| File | Che cosa fa |
|---|---|
| `Shared/GuidaProcedura.cs` | Una procedura in corso, senza markup. La usano il pannello e l'intervista: è ciò che evita la seconda copia. |
| `Shared/PassoProcedura.razor` (+ `.css`) | Solo il corpo del passo. |
| `Shared/TiAiuto.cs` | L'oggetto a cascata, sul modello di `Shared/SegnaSpesa.cs`. |
| `Shared/FoglioAiuto.razor` (+ `.css`) | In `MainLayout`: l'elenco delle voci e, dentro `CorniceGuidata`, la procedura scelta. |
| `Shared/SceltaGrande.razor` (+ `.css`) | Il pulsante `.scelta-g` (icona, titolo, frase): elenco del pannello e passo `Aiuto`. |

## Firme

```csharp
public enum Procedura { Meno, Parte }

/// Le bozze di una persona in uno spazio: restano finché l'app è aperta.
public sealed class BozzeProcedura
{
    public BozzaMeno Meno { get; set; } = new();
    public BozzaParte Parte { get; set; } = new();
}

/// Ciò che c'è da dire dopo il salvataggio, e come tornare indietro.
public sealed record EsitoProcedura(
    Func<decimal?, string> Conferma,   // per AvvisoSegna.Avviso.Testo: nomi e cifre in grassetto con InGrassetto
    string Detto,                      // «Fatto: …. Vuoi altro?», la frase del passo Aiuto dell'intervista
    Func<Task<bool>> Annulla);         // toglie ciò che è stato scritto e rimette la bozza al suo posto

public sealed class GuidaProcedura(Procedura quale, BozzeProcedura bozze, IArchivioProcedure archivio, Guid spazioId, Guid autore)
{
    public Procedura Quale { get; }
    public BozzaMeno Meno { get; }          // la bozza in uso
    public BozzaParte Parte { get; }
    public DatiProcedure? Dati { get; }     // null finché non sono letti
    public Mancanza? Errore { get; }
    public int Numero { get; }              // da 1
    public int Totale { get; }              // 3 o 4
    public string Titolo { get; }
    public string? Frase { get; }
    public string? Disegno { get; }         // solo al primo passo: «limite», «parte»
    public string TestoAvanti { get; }
    public string TestoSalta { get; }       // «Salta»; all'ultimo «Non creare il limite» / «Non mettere da parte»
    public bool SenzaConto { get; }         // Parte senza una carta che lo contenga: al posto del passo c'è la frase col pulsante

    public Task ApriAsync();                // le eccezioni risalgono: chi ospita mostra «Riprova»
    public Task<EsitoProcedura?> AvantiAsync(DateTime oggi);  // passo dopo, oppure salva; non null = finita. Non lancia: l'errore va in Errore
    // Indietro e VaiA: v. Precisazioni
    public void Scritto();                  // un campo è cambiato: toglie l'errore
}

public sealed class TiAiuto
{
    public bool Aperto { get; }
    public ElementReference? Invocante { get; }
    public Procedura? Quale { get; }        // null = l'elenco delle voci
    public event Action? Cambiato;
    public event Action? ChiediIntervista;   // la ascolta chi ospita l'intervista (Home)
    public void Apri(ElementReference? invocante, Procedura? quale = null, string? importo = null, Guid? da = null, bool daFuori = false);
    public void Chiudi();
    public BozzeProcedura Bozze(string utente, Guid spazio);
    public void ApriIntervista(PassoIntervista? passo);        // chiude, e la porta in Home se si è altrove
    public PassoIntervista? PrendiRichiesta(out bool ce);      // la Home, montandosi, consuma la richiesta in sospeso
}
```

Con `importo`/`da` («Sposta soldi») la bozza `Parte` riceve cifra e carta di partenza; una bozza già iniziata non si perde: si aggiornano solo quei due campi.

## Comportamento
- **Toccare una categoria o un nome avanza da solo**; «Altro» e «Scrivi una categoria nuova» aprono il campo e gli danno il fuoco. Un salvadanaio che
  c'è già porta con sé quanto serve ed entro quando.
- Un errore: la frase in `CorniceGuidata.Errore`, `aria-invalid` e `aria-describedby` sul campo, il fuoco sul campo.
- «Cambia» riporta a un passo senza perdere ciò che è scritto dopo.
- Mentre salva la cornice è `Occupato`: niente chiusura, niente secondo tocco.
- Il rifiuto del database per due limiti sovrapposti (`CalcoliBudget.RifiutoPerSovrapposizione`) si dice «Per «X» c'è già un limite: lo trovi in Home.»; gli
  altri errori «Non è stato possibile salvare: riprova fra un momento. Quello che hai scritto è ancora qui.»
- **Chiudere a metà** conserva la bozza e non scrive niente. Dopo un salvataggio la bozza riparte vuota.
- **Dal pannello**, finita la procedura: si chiude, `SegnaSpesa.Annuncia` fa rileggere le pagine, e l'avviso in basso ha «Annulla» (senza «Correggi»). Annullata:
  «Annullato: quello che avevi scritto è ancora lì.»
- **Dall'intervista**: torna ad `Aiuto` con la frase «Fatto: …. Vuoi altro?», `OnSalvato` fa rileggere la pagina. L'avanzamento resta «3 di 3».
- Con il pannello aperto navigazione e contenuto sono `inert`, come per `PannelloSpesa`. Esc e «indietro» del telefono chiudono.
- Senza un conto «Mettere da parte» mostra «Prima dimmi quanti soldi hai: un salvadanaio sta dentro un conto.» e «Scrivi quanto hai», che apre l'intervista a `Soldi`.

## Ingressi
| Da dove | Che cosa cambia |
|---|---|
| `Shared/Navigazione.razor` | «Ti aiuto io» prima voce di «Altro» e in `.nav-piede`, icona `spunta` |
| `Pages/Home.razor` 98 | «Aggiungi un limite» diventa un pulsante che apre `Meno` |
| `Shared/BloccoLimiti.razor` 13 | lo stesso in Spese |
| `Shared/PannelloTrasferimento.razor` | «Qualcosa di nuovo» chiude il foglio e apre `Parte` con cifra e carta di partenza; `CreaIlNuovo` e i suoi campi spariscono |
| `Shared/Intervista.razor`, passo `Aiuto` | le due scelte e «Per ora basta così», sotto lo stipendio, che resta |
| `Shared/InvitoIntervista.razor` | ramo `else if`: il saldo fermo da 30 giorni, uno alla volta; la chiusura è una data in `StatoIntervista`, nessuna chiave nuova |

`expenses/budgets/new` resta per chi arriva da un indirizzo salvato. La prima voce del pannello porta a `expenses/budgets?allinea=true`.

## Divisione di `Shared/Intervista.razor`
Prima di aggiungere il passo escono i due pezzi che si guardano soltanto: l'esito finale (`Shared/EsitoIntervista.razor`) e «Quello che ho capito»
(`Shared/QuelloCheHoCapito.razor`), ciascuno col suo CSS. Stato, scritture e il passo dei soldi, legato ai campi in scrittura, restano dove sono.

## Ordine dei brief
| Brief | File | Dipende da |
|---|---|---|
| L | `Services/Procedure.cs`, `ScrittoreProcedure.cs`, `ArchivioProcedure.cs`, `Program.cs` | contratti |
| D | `Shared/Intervista.razor`(+css), `EsitoIntervista`, `QuelloCheHoCapito` | commit dei difetti lievi |
| U1, U2 | i pezzi nuovi, `MainLayout.razor`, `AvvisoSegna.razor`, `Icona.razor`, `Disegno.razor` | commit dei difetti lievi, firme di `contratti.md` |
| I | navigazione, Home, limiti, `PannelloTrasferimento`, invito, passo `Aiuto` | D e U |

## Da ratificare
- Le bozze delle procedure vivono finché l'app è aperta: un ricaricamento le perde. Per tenerle servirebbe una chiave nuova sul dispositivo e una riga nell'informativa.
- Limiti e salvadanai creati nell'intervista non compaiono in «Quello che ho capito»: li dice la frase «Fatto: …».

## Precisazioni del 2026-12-23 (vincono su ciò che sta sopra)
- Il foglio si chiama `Shared/FoglioAiuto.razor` e non «Pannello…»: `PannelliTests` pretende da ogni `Shared/Pannello*.razor` un modulo in un `fieldset`, e qui non c'è.
- **U1** = `GuidaProcedura.cs`, `PassoProcedura.razor`(+css), `Icona.razor`, `Disegno.razor`, `Eton.Tests/GuidaProceduraTests.cs`.
  **U2** = `TiAiuto.cs`, `FoglioAiuto.razor`(+css), `SceltaGrande.razor`(+css), `MainLayout.razor`, `AvvisoSegna.razor`, `SegnaSpesa.cs`.
- `Procedura`, `BozzeProcedura`, `EsitoProcedura` stanno in `GuidaProcedura.cs`.
- `GuidaProcedura` ha in più:
  ```csharp
  public void ScegliCategoria(string categoria);   // o Procedure.Altro; svuota Libera se non è Altro
  public void ScegliNome(string nome);             // o Procedure.Altro; lascia il salvadanaio scelto prima, con ciò che si era portato dietro
  public void ScegliSalvadanaio(Card carta);       // porta con sé quanto serve ed entro quando
  public Task<bool> IndietroAsync();               // al posto di Indietro()
  public Task VaiAAsync(int passo);                // al posto di VaiA(); da 1
  ```
  Chi ospita chiama poi `AvantiAsync`. Da Categoria si va dritti a Fine se la cifra c'è già.
- Tornare indietro da una `Parte` con `Tentata` (un salvataggio fallito a metà) prima toglie ciò che era stato scritto, con `ScrittoreProcedure.AnnullaAsync`; se non
  riesce resta dov'è con `Errore` = «Una parte era già stata scritta e non riesco a toglierla: riprova fra un momento.»
- `PassoProcedura`: `[Parameter, EditorRequired] GuidaProcedura Guida`, `EventCallback OnAvanza` (una tessera o una pillola toccata), `EventCallback<int> OnCambia`,
  `EventCallback<string> Fuoco` (selettore CSS, chi ospita lo passa a `CorniceGuidata.Fuoco`), `EventCallback OnScriviConto` («Scrivi quanto hai»). I campi portano `data-campo`.
- `SceltaGrande`: `Icona`, `Titolo`, `Sotto`, `EventCallback OnClick`, `string? Href` (con `Href` è un collegamento).
- `SegnaSpesa` ha `event Action<AvvisoSegna.Avviso>? DaMostrare` e `void Mostra(AvvisoSegna.Avviso avviso)`: `AvvisoSegna` l'ascolta da sé. E
  `EsitoSegna.DaRileggere(Guid spazioId)`: le pagine rileggono, nessun avviso loro (`Annullamento` vero).
- `AvvisoSegna.Avviso` ha `Func<Task<bool>>? Annullamento`: «Annulla» senza «Correggi».
- `TiAiuto.Scegli(Procedura quale)`: dall'elenco alla procedura, col foglio che si chiude.
- `TiAiuto.ApriIntervista`: chiude, tiene la richiesta e alza `ChiediIntervista`; se nessuno l'ha presa (`PrendiRichiesta`) `FoglioAiuto` naviga alla Home, che la prende montandosi.
