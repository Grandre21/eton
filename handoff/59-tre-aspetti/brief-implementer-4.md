# Brief 4 — Profilo, informativa, componenti

Leggi prima `handoff/59-tre-aspetti/brief-comune.md`. FILE: `Pages/Profile.razor`, `Pages/Profile.razor.css`, `Pages/Privacy.razor`, `Pages/Privacy.razor.css`, `Shared/SceltaAspetto.razor` e
`.razor.css` (nuovi), `Shared/Icona.razor` (solo un disegno in più), tutti gli altri `Shared/*.razor.css` tranne `SfondoNeurale`, `Shared/Pannello*.razor` (solo la rotella), `Layout/*.razor.css`, `Pages/*.razor.css`
(solo colori a mano). Non toccare `Shared/SfondoNeurale*`, `wwwroot/`, `Services/`, `Program.cs`, `Eton.Tests/`.

## Blocco «Aspetto» nel Profilo
`Shared/SceltaAspetto.razor`, inserito in `Profile.razor` fra la scheda col nome e `.azioni` con «Esci», come sezione `.scheda` con `<h2>` «Aspetto» (modello di sezione: `Shared/SezioneAgenti.razor`).
Markup della pagina approvata, righe 1561-1568, stile righe `.scelte-asp`, `.ant*`, `.asp-uso` (cerca nella pagina, righe 290-389):
- `fieldset` con `legend` per i soli lettori (`.solo-lettori`) «Aspetto»; frase `id="asp-nota"` «Vale solo su questo dispositivo: altrove puoi sceglierne un altro.»; tre `label.tessera` con radio **nativi**
  dello stesso `name` (le frecce vengono da lì), `aria-label` col nome, `aria-describedby="asp-nota"`; anteprima `aria-hidden` con classe `ant ant-luce|sera|colori`; nome; «In uso» con la spunta, `aria-hidden`
  (lo stato lo dice già il radio).
- Cambiando radio si chiama `Aspetto.Scegli(nome)` e basta: niente «Salva». Il radio acceso è `Aspetto.Attuale()` letto all'avvio, poi la scelta.
- Il servizio lo scrive ADESSO un altro autore, in `Services/Aspetto.cs`, singleton: `public string Attuale()` e `public void Scegli(string nome)`, nomi `"luce"`, `"sera"`, `"colori"`. `diagnostics` può non vederlo ancora: è atteso, dillo.
- La classe `.tessera` (label, input invisibile, span disegnato, scelta, fuoco) la crea il brief 2 in `app.css`: qui solo griglia, anteprime e «In uso». `.ant-*` porta le variabili dei colori: non riscriverle.
- `Icona.razor`: aggiungi `"spunta"`, stessa forma degli altri disegni, tracciato della pagina approvata (cerca `spunta` nelle icone dello script).
- Il testo d'aiuto «?» del Profilo prende un paragrafo corto: l'aspetto vale su questo dispositivo e resta anche dopo «Esci».

## Informativa
`Pages/Privacy.razor` riga 32: aggiungi che nella memoria del browser resta anche l'aspetto scelto nel Profilo, se ne hai scelto uno, e che questo NON si cancella con «Esci» (resta finché non cancelli i dati del sito
dal browser). La frase «Si cancellano quando premi “Esci”» deve restare vera per le altre voci. Aggiorna il commento con le fonti in testa al file, se c'è (`Services/Aspetto.cs`, `wwwroot/js/aspetto.js`, chiave `eton.aspetto`).

## Componenti
- Togli `<span class="ruota" aria-hidden="true"></span>` da tutti i `Shared/*.razor`; il testo «Salvo…»/«Metto…» resta dov'è, `aria-busy` e la classe `occupato` pure.
- In `Shared/*.razor.css` e `Layout/*.razor.css`: nomi nuovi delle variabili, nessun colore a mano (`ChipFiltro:107`, `ConfermaAzione:38-39`, `DettaglioSpesa:7,45`, `NavigazioneSpese:29`), nessun filetto fra righe,
  raggi della guida, `--barra` come larghezza → `--nav-larga` (`DettaglioSpesa:124`), cifre in Inter tabulare. Riquadro di conferma `--errore-tenue` a `--raggio-m`. Fondi pieni che si premono: `--premi`/`--su-premi`.
  `VetrinaLayout`: via il commento sul nero e le due variabili dei titoli, ora uguali a `:root`. Non rifare la disposizione: è lavoro delle unità 60 e 61.
- Un `position: sticky` o un riquadro che copre ciò che scorre ha un fondo pieno della superficie su cui sta (`--scheda` dentro una scheda, `--sfondo` fuori).
- `Pages/*.razor.css` diversi da Profilo e Privacy: SOLO i colori scritti a mano che nei tre aspetti darebbero chiaro su chiaro o scuro su scuro. `Benvenuto.razor.css`: `.azione.primaria` fondo `--premi` e testo `--su-premi`
  (hover `--premi-su`); bagliori, `drop-shadow` e aloni rgba via; il blocco `.chiara` (righe 468-480) smette di ridefinire i colori e usa `--scheda`; il marchio sfumato diventa `--premi-testo` pieno; mai `--ombra` in un elenco.

BUDGET: due file nuovi (il componente e il suo css), `SceltaAspetto.razor` sotto 45 righe, nessun tipo nuovo oltre a un elenco di tuple.
Nel ritorno, **file per file**, cosa nei componenti resta diverso dalla guida (per le unità 60 e 61).
