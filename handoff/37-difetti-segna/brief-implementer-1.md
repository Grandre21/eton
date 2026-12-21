# Brief 1 — solo il test rosso della descrizione vuota in tabella

Radice: `G:\Sviluppo\Eton\.unita\37-difetti-segna` (worktree). PROGETTO: nessuno.
TEST NUOVO: `Una_descrizione_vuota_diventa_la_categoria_della_spesa` in `Eton.Tests/TabellaSpeseTests.cs`

Tocca solo `Eton.Tests/TabellaSpeseTests.cs`. Nessun file di produzione.

1. Il test `La_descrizione_si_ripulisce_e_non_resta_vuota` (righe 251-257) diventa `La_descrizione_si_ripulisce`:
   resta la sola asserzione su `"  Latte "`; si toglie quella sul messaggio «La descrizione non può restare vuota.».
2. Subito dopo, un `[Theory]` con `[InlineData("")]` e `[InlineData("   ")]`:
   `public void Una_descrizione_vuota_diventa_la_categoria_della_spesa(string scritta)`.
   Applica `TabellaSpese.Applica(Spesa(descrizione: "Cena", categoria: "Ristoranti"), TabellaSpese.Colonne.Descrizione, scritta, Oggi, [])`
   e asserisce `Errore` nullo, `Nuova!.Description == "Ristoranti"` e `Nuova.Category == "Ristoranti"`.

Budget: nessun helper nuovo. **Non lanciare build né test**: li lancia la sessione, che ricopia la riga rossa.
Nel ritorno scrivi in VERIFICA «test non lanciato, per mandato».
