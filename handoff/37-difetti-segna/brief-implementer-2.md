# Brief 2 — descrizione vuota in tabella, cambio di spazio durante il salvataggio

Radice: `G:\Sviluppo\Eton\.unita\37-difetti-segna` (worktree). PROGETTO: nessuno.
Tocca solo `Services/TabellaSpese.cs` e `Shared/PannelloSpesa.razor` (solo dentro `@code`, nessun markup).
NON TOCCARE: test, `supabase/`, `docs/`, `Pages/`, `Program.cs`, `wwwroot/`, altri file di `handoff/`.
Budget: un solo metodo privato nuovo in ciascun punto dove è scritto; nessun tipo nuovo, nessuna dipendenza.

## A — `Services/TabellaSpese.cs`, `Applica`, caso `Colonne.Descrizione` (righe 275-283)

`var descrizione = SegnaVeloce.Descrizione(testo, spesa.Category);` al posto di `testo.Trim()`, e si toglie il ramo
`descrizione.Length == 0`. La regola è quella di `Services/SegnaVeloce.cs:25`: si riusa, non si riscrive.
Il limite dei 200 caratteri resta com'è. Una riga di commento: vuota diventa la categoria, come nel pannello.

## B — `Shared/PannelloSpesa.razor`

Il difetto. Il pannello si apre nello spazio A; `Salva` fissa `attivo` = A e aspetta la lettura delle carte. Se intanto lo
spazio attivo diventa B (creazione o ingresso in uno spazio ancora in corso, `Pages/Spaces.razor:125-126` e `177-178`),
la lettura di A si scarta, `PagateConPronteAsync(A)` rilegge le carte di **B**, la scelta a mano si azzera, e se B non
propone una carta torna `true`: la spesa va in A **senza la carta scelta, in silenzio**. Se B ne propone una, il messaggio
parla solo di carte e il secondo «Salva» segna in B.

Comportamento voluto: se le carte di A sono già pronte la spesa va in A con la carta di A, come oggi. Altrimenti, se lo
spazio attivo non è più quello del salvataggio, non si salva, si dice che lo spazio è cambiato e i campi si riallineano
allo spazio nuovo.

1. Estrai da `AllApertura` (righe 376-378) le tre letture in un metodo
   `private void LeggiDelloSpazio()` (`_ = LeggiPersonaliAsync(); _ = LeggiUsateAsync(); letturaPagataCon = LeggiPagateConAsync();`)
   e chiamalo lì, nello stesso punto e ordine.
2. Aggiungi `private async Task FermaPerCambioDiSpazioAsync()`: chiama `LeggiDelloSpazio()`, aspetta `letturaPagataCon`,
   poi imposta
   `errore = "La spesa non è ancora segnata: nel frattempo lo spazio attivo è cambiato. Controlla in che spazio sei, la categoria e «Pagata con», e premi di nuovo «Salva».";`
   Importo e descrizione restano scritti.
3. In `PagateConPronteAsync(Guid spazio)`: il primo `await` e il primo `return true` restano come sono. Poi:
   - rileggi (le due righe `letturaPagataCon = LeggiPagateConAsync(); await letturaPagataCon;`) solo se
     `Spazi.Attivo?.Id == spazio`;
   - dopo, se `Spazi.Attivo?.Id != spazio`: `await FermaPerCambioDiSpazioAsync(); return false;`;
   - il resto (`pagateConLette != true`, `PagataConCorrente == Nessuna`, messaggio finale) invariato.
   Aggiorna il commento sopra il metodo con una frase sul perché.
4. In `Salva`, subito dopo il controllo `attivo is null`: se `spazioPagataCon` non è null ed è diverso da `attivo.Id`,
   `await FermaPerCambioDiSpazioAsync(); return;`. `spazioPagataCon` è lo spazio per cui il modulo è stato compilato
   (fissato all'apertura); null vuol dire aperto prima che gli spazi fossero caricati, e si prosegue come oggi. Vale per
   ogni forma (una volta, ricorrente, a rate) e per «Segna senza carta». Commento di una o due righe sul perché.

I commenti seguono lo stile del file: italiano, il perché e non il cosa.

**Non lanciare build né test** (mandato: li lancia la sessione). Nel ritorno scrivi in VERIFICA «non lanciata, per mandato».
