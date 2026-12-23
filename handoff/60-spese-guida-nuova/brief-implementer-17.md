# Brief 17 — conferma di «Elimina» per le spese, e il ritorno dalla pagina di un limite

Leggi prima `brief-comune.md` nella stessa cartella (vincoli). Niente build, test, browser: sono vietati ora.
PROGETTO: nessuno · SPECIFICA-UI: guida approvata il 2026-12-22 | docs/direzione-visiva.md · WCAG: 2.1 AA

File tuoi, e solo questi (radice: il worktree): `Pages/SpesaEdit.razor`, `Pages/SpeseTabella.razor`, `Pages/BudgetEdit.razor`,
`Shared/BloccoLimiti.razor`. Nessun CSS, nessun file nuovo, nessun componente nuovo.

## 1. Il riquadro di conferma (forma: `Pages/BudgetEdit.razor:232-233`, parametro `Perdita` di `Shared/ConfermaAzione.razor`)
- `SpesaEdit.razor:236`: aggiungi `Perdita`. Testo per una spesa: «Eliminando questa spesa la togli per tutti quelli dello spazio. Non si può
  annullare.»; per un'entrata «questa entrata» (il tipo del movimento è già noto alla pagina: usa quello salvato, non quello scelto nel modulo).
- `SpeseTabella.razor:222-224`: aggiungi `Perdita`: `Eliminando {Testi.Conteggio(selezione.Count, "movimento", "movimenti")} dalla tabella`
  più ` li togli` / ` lo togli` secondo il numero, poi ` per tutti quelli dello spazio. Non si può annullare.` La domanda dice sempre quanti sono.
  Il resto della chiamata non cambia.

## 2. `BudgetEdit.razor`: si torna da dove si è venuti
- `BloccoLimiti.razor:13`, `:118`, `:133` (il blocco sta in Movimenti): ai tre indirizzi aggiungi `?da=movimenti`. I collegamenti di
  `Pages/SpeseImpostazioni.razor` restano com'erano: senza parametro si torna a Limiti.
- `BudgetEdit.razor`: `@inject NavigationManager Navigazione` (quello di `PaginaEditor` è privato apposta: non toccarlo). Un campo
  `daMovimenti`, letto una volta in `OnInitialized` dalla query dell'indirizzo. **Non** `SupplyParameterFromQuery`: uscendo, il parametro
  cambierebbe e rilancerebbe `OnParametersSetAsync` sulla pagina che si sta lasciando. Una riga di commento lo dice. L'istanza è nuova a ogni
  cambio di percorso (`@key` di `MainLayout`), quindi basta leggerlo una volta.
- Due proprietà: `Ritorno` (`"expenses"` o `"expenses/settings/limits"`) e `RitornoTesto` (`"Movimenti"` o `"Limiti"`). Le usano: la testata
  (`Indietro`/`IndietroTesto`, riga 13), i tre pulsanti «Torna a …» (righe 30, 37, 216), la frase d'errore «Torna a Movimenti per vedere com'è
  adesso» (riga 380), `Esci` in `Salva` (370, resta `replace: true`) e in `Elimina` (539).
- I due collegamenti della pagina verso un altro limite (righe 75 e 200) conservano `?da=movimenti` quando c'è.
- **Anche salvando un limite che esiste già si torna**: in `SalvaCon`, caso `Salvata`, al posto di aggiornare i campi e scrivere «Salvato.» si
  chiama `Esci(Ritorno)`. Vale quindi pure per «Sovrascrivi». «Chiudi a fine mese» resta com'è, sulla pagina.
- Se restano campi o `using` senza più usi, toglili.

BUDGET: nessun tipo nuovo; in `BudgetEdit` un campo, due proprietà, `OnInitialized`. Commenti: al massimo due righe in tutto.

verifica: `mcp__synapse__diagnostics` sui file toccati con `root` sul worktree (legge soltanto), poi rilettura del `git -C <worktree> diff`.
Consegna: FATTO / DEVIAZIONI / VERIFICA / NOTE.
