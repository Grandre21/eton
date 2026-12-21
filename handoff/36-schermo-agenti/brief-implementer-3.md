# Brief 3 — correzioni dopo la revisione

RADICE: `G:\Sviluppo\Eton\.unita\36-schermo-agenti` (worktree; i path sono relativi a questa).
PROGETTO: nessuno (il progetto non ha un `CLAUDE.md`; le convenzioni si leggono dai file omologhi citati).
SPECIFICA-UI: guida approvata | `docs/direzione-visiva.md` — nessun valore nuovo: si riusa una classe che esiste già.
WCAG: 2.1 AA

Tocca SOLO: `Shared/NuovaChiaveAgente.razor`, `Shared/NuovaChiaveAgente.razor.css`, `Shared/SezioneAgenti.razor`,
`wwwroot/agente/istruzioni.md`. **Non lanciare build né test**: lo fa la sessione. Nessun test nuovo.

## 1. `Shared/NuovaChiaveAgente.razor`

**`Invia` (riga 153)** — un solo `try`, stesso comportamento. Restano com'erano le validazioni in testa, i testi degli errori, il
commento «Prima le istruzioni, poi la chiave…» e i due log. Il secondo `catch` scrive solo il tipo dell'eccezione, mai il messaggio.

```csharp
inCorso = true;
string? modello = null;
try
{
    // Prima le istruzioni, poi la chiave: se il modello non si leggesse a chiave creata, il segreto andrebbe perso.
    var letto = await Http.GetStringAsync(IstruzioniAgente.Percorso);
    if (!IstruzioniAgente.Completo(letto)) throw new InvalidOperationException("Il file delle istruzioni non è quello atteso.");
    modello = letto;

    var permessi = …come oggi…;
    var creata = await Chiavi.CreaAsync(nome, permessi);
    testo = IstruzioniAgente.Componi(modello, …come oggi…);
    stato = Stato.Creata;
    spostaFuoco = true;
}
catch (Exception ex) when (modello is null)
{
    // log e testo del modello non letto, come oggi
}
catch (Exception ex)
{
    // log col solo tipo, come oggi
    erroreCreazione = AuthStateService.MessaggioRifiuto((ex as PostgrestException)?.Content)
        ?? "Non so se la chiave è stata creata: …testo di oggi…";
}
finally
{
    inCorso = false;
}
// Anche dopo un errore: la chiave potrebbe esistere, e l'elenco lo dice.
if (modello is not null) await OnCreata.InvokeAsync();
```

**Fuoco** — aprendo «Nuova chiave» il pulsante sparisce e il fuoco si perde: deve andare sul campo del nome. Al posto dei due
booleani `fuocoSuTitolo` e `fuocoSuNuova` uno solo, `spostaFuoco`; in `OnAfterRenderAsync`, se è vero, lo azzera e porta il fuoco
sull'elemento dello stato corrente (`stato switch`: Chiuso → `pulsanteNuova`, Modulo → `campoNome`, Creata → `titoloCreata`), con lo
stesso `catch (JSException)`. `campoNome` è un `ElementReference` sull'`<input>` del nome. Il pulsante «Nuova chiave» chiama un metodo
`Apri()` che mette `stato = Stato.Modulo` e `spostaFuoco = true`. Aggiorna il commento sopra `OnAfterRenderAsync`.

**Fieldset (riga 37)** — aggiungi `class="scelta-forma"` (classe globale, `wwwroot/css/app.css:2974`, uso omologo
`Shared/PannelloSpesa.razor:141`). In `NuovaChiaveAgente.razor.css` togli la regola `fieldset { … }`.

## 2. `Shared/SezioneAgenti.razor`

- `revocando` da `Guid?` a `bool`; `Occupato="@revocando"`.
- `Revoca`: se la risposta si è persa la chiave può essere già revocata, quindi il testo non afferma che è attiva e l'elenco si rilegge
  sempre.

```csharp
if (revocando) return;
revocando = true;
erroreRevoca = null;
try { await Chiavi.RevocaAsync(chiave.Id); }
catch (Exception ex)
{
    // log come oggi
    erroreRevoca = AuthStateService.MessaggioRifiuto((ex as PostgrestException)?.Content)
        ?? "Non so se la chiave è stata revocata: può essere la connessione. Se la vedi ancora fra le attive, riprova.";
}
finally { revocando = false; }
await Leggi();
```
  Aggiorna il commento sopra il metodo perché dica questo (rilettura anche dopo un errore), tenendo la frase su `false`.
- Il blocco `@if (erroreRevoca is not null) { … }` va spostato FUORI dal ramo `else if (chiavi is not null)`, subito prima di
  `@if (erroreLettura is not null)`: se cade la connessione fallisce anche la rilettura, e i due avvisi devono vedersi entrambi.
  `NuovaChiaveAgente` resta il primo figlio dopo il paragrafo, dov'è ora.

## 3. `wwwroot/agente/istruzioni.md`, riga 35

La frase iniziale «Negli esempi metti la chiave personale al posto di `CHIAVE_PERSONALE`.» diventa:
«`INDIRIZZO`, `CHIAVE_PUBBLICA` e `CHIAVE_PERSONALE` stanno per i valori scritti in «Dati per collegarti»: sostituiscili in ogni chiamata.»
Il resto della riga non cambia.

NON TOCCARE: tutto il resto; in particolare `Pages/`, `Services/`, `Models/`, `Eton.Tests/`, `supabase/`, `docs/`, `app.css`.
Budget di complessità: nessun tipo nuovo, un solo metodo nuovo (`Apri`). UTF-8 senza BOM, LF.

Torna con `FATTO / DEVIAZIONI / VERIFICA / NOTE`; in `VERIFICA` scrivi che non hai lanciato nulla.
