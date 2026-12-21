# Brief 7 — una variabile di troppo in Eliminazione

PROGETTO: nessuno (il repository non ha un CLAUDE.md di progetto)
RADICE: G:\Sviluppo\Eton\.unita\31-carte-archiviate

FILE DA TOCCARE: soltanto `Services/CalcoliCarte.cs`, metodo `Eliminazione` (righe 101-113).

`famiglia` serve solo a ricavare `ids`: tieni un solo insieme di id, chiamato `famiglia`
(`dati.Carte.Where(c => c.Id == cartaId || c.ParentId == cartaId).Select(c => c.Id).ToHashSet()`), usalo nelle tre condizioni, e
togli la variabile `carta` dalla guardia se non serve più. Comportamento identico; summary invariato.

BUDGET DI COMPLESSITÀ: niente di nuovo, solo righe in meno.

VERIFICA: build e test li lancia solo la sessione: non lanciarli.
