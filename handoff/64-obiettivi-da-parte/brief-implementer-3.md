# Brief 3: correzioni dopo la revisione

PROGETTO: nessun CLAUDE.md; convenzioni: i file vicini. Radice: `G:\Sviluppo\Eton\.claude\worktrees\62-dati-entrate-obiettivi-7662eb`. Path assoluti.
SPECIFICA-UI: guida approvata il 2026-12-22 | docs/direzione-visiva.md
WCAG: 2.1 AA
FILE: `Shared/PannelloTrasferimento.razor`, `Shared/PannelloCarta.razor`, `Services/CalcoliCarte.cs`. NON TOCCARE altro (nemmeno i test).
BUDGET: nessun tipo nuovo; al netto lo stato del pannello diminuisce (sparisce `creata` da PannelloTrasferimento).

## 1. `PannelloTrasferimento.razor`: via lo stato a metà (BH1-BH4, leggibilità di `Salva`)
Togli il campo `creata` e ogni suo uso (azzeramento, `disabled` del nome, `Omonima` → esclusa `null`). In `Salva`: `if (verso == Nuovo && !await CreaIlNuovo(autore)) return;`, poi lo spostamento com'è.
`private async Task<bool> CreaIlNuovo(Guid autore)`:
1. calcola `inizio` (com'è oggi, col suo commento), `CreaAsync` con gli argomenti di oggi;
2. SUBITO `verso = nuova.Id.ToString();`: da qui è uno spostamento normale, e un secondo tentativo non crea un doppione (commento);
3. se c'è una cifra, scrive l'obiettivo in un `try`: `false` di ritorno oppure eccezione (loggata con `Diagnostica.ErroreGestito("[Carte] …")`) valgono «non salvato»;
4. `await OnSalvato.InvokeAsync()` una volta, dopo il tentativo dell'obiettivo e in ogni caso, così la pagina ha la versione giusta;
5. se non salvato: `errore` = «Il salvadanaio c'è, ma quanto ti serve non è stato salvato: lo aggiungi da «Modifica». I soldi non sono ancora segnati: per segnarli premi di nuovo il pulsante.» e `false`; altrimenti `true`.

## 2. Stesso file: rifiuto delle regole (CF1)
Fra i due `catch` di `Salva`, come `PannelloCarta.razor` (`Esegui`): `catch (PostgrestException ex) when (CalcoliCarte.RifiutoDelleRegole(ex.Content))`, log, `errore` = «Non si può: una delle due carte è cambiata nel frattempo. Ho riletto i dati: controlla e riprova.», `await OnSalvato.InvokeAsync()`.

## 3. `PannelloCarta.razor` (BH5)
Con `creata` non null i campi già scritti non si cambiano più: `readonly="@(creata is not null)"` sul nome (non `disabled`: dopo un errore riceve il fuoco), `disabled="@(creata is not null)"` su «Che cos'è», «Dentro quale carta», saldo e data. Obiettivo, «entro» e «principale» restano attivi. Controlla che `creata` si azzeri all'apertura e sia sempre null in modifica.
In `Crea`, se la scrittura dell'obiettivo dà `false` o lancia (log), l'errore è «Il salvadanaio c'è, ma quanto ti serve non è stato salvato: riprova, oppure chiudi e aggiungilo più tardi da «Modifica».» In `Aggiorna` tutto resta com'è.

## 4. Nome valido (CF3)
`public static bool NomeValido(string nome) => nome.Trim().Length is > 0 and <= 40;` in `CalcoliCarte`, accanto a `NomeDaSalvare`; usalo nei due pannelli (via la proprietà privata di `PannelloCarta`).

VERIFICA: `mcp__synapse__diagnostics` sui file toccati con `root=<radice>`. Build e test li lancia la sessione, NON tu.
Ritorno: FATTO / DEVIAZIONI / VERIFICA / NOTE.
