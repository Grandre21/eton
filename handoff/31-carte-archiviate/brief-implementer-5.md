# Brief 5 — solo test (prova rossa delle correzioni)

PROGETTO: nessuno (il repository non ha un CLAUDE.md di progetto)
RADICE: G:\Sviluppo\Eton\.unita\31-carte-archiviate

FILE DA TOCCARE: soltanto `Eton.Tests/CalcoliCarteTests.cs`. Nessun file di produzione.

TEST NUOVO: CalcoliCarteTests.Una_sezione_eliminata_senza_movimenti_non_impedisce_la_cancellazione
TEST NUOVO: CalcoliCarteTests.Una_carta_con_una_sezione_eliminata_non_diventa_sezione

1. `Una_carta_archiviata_con_movimenti_si_nasconde` (righe 807-811): togli il caso «madre con eliminata» e portalo in un test
   suo, `Una_sezione_eliminata_senza_movimenti_non_impedisce_la_cancellazione`, che si aspetta `EsitoEliminazione.Cancellata`:
   `delete_card` guarda solo i movimenti, non se una sezione era già eliminata.
2. `Una_carta_con_una_sezione_eliminata_non_diventa_sezione`, dopo il test di riga 315: una carta di pagamento attiva senza
   spese, con una sezione archiviata ed eliminata (`EliminataIl = Oggi`); `CalcoliCarte.PuoDiventareSezione` con la firma di
   oggi (carta, elenco con le archiviate, spese vuote), come a riga 328, deve dare `false`.

I due test devono compilare e fallire per asserzione sul codice di oggi: è voluto.

BUDGET DI COMPLESSITÀ: nessun tipo né helper nuovo.

VERIFICA: non compilare e non lanciare test (build parallele corrompono `obj/`): il giro rosso lo lancia la sessione.
Al posto della riga `test rosso` scrivi «lo esegue la sessione».
