# Brief 4 — leggibilità, comportamento invariato

Radice, divieti, SPECIFICA-UI, WCAG e PROGETTO come nel brief 3. Niente build né test. Solo questi due file.

1. `Shared/PannelloSpesa.razor`
   - `private string PaginaAttuale => new Uri(Navigation.Uri).AbsolutePath;` accanto al campo `paginaDiApertura`, usata in `AllApertura` e in `RendiFuocoAsync`.
   - Il ramo dell'h1 esce da `RendiFuocoAsync` in `private async Task<bool> FuocoAlTitoloAsync()` (true se il fuoco è stato messo, false se l'h1 manca o su `JSException`); in `RendiFuocoAsync` resta `if (PaginaAttuale != paginaDiApertura && await FuocoAlTitoloAsync()) return;`. Il commento sull'Indietro del browser passa sul metodo nuovo.
   - Il campo `paginaDiApertura`, col suo commento, e `PaginaAttuale` vanno spostati sopra, fra gli altri campi (vicino a `eraAperto`): ora separano il commento di `AllApertura` dal metodo.
2. `Services/CalcoliPassaggi.cs`, `AvvisiArchiviazione`: la lambda dentro il `foreach` diventa una funzione locale `string Descrizione(CardTransferRule r)`, con un commento che ne dà un esempio, e `regole.GroupBy(Descrizione)`. Nessun altro helper.
