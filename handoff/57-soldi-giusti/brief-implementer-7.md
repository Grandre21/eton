# Brief 7 — due test più precisi

PROGETTO: nessuno (non c'è un CLAUDE.md di progetto). Commenti e testi in italiano, stile dei file vicini.
FILE: `Eton.Tests/UltimaCartaTests.cs`, `Eton.Tests/CalcoliCarteTests.cs`. NON TOCCARE: ogni altro file, il codice di produzione compreso.
TEST DI CARATTERIZZAZIONE: `Un_archivio_vuoto_o_rovinato_non_da_niente`, `Il_totale_non_si_confronta_prima_del_saldo_iniziale_di_una_sezione` — il codice provato c'è già ed è giusto.

1. `Un_archivio_vuoto_o_rovinato_non_da_niente` (BH5, BE7): il formato vero è una riga per spazio, «spazio carta», separati da uno spazio (`Services/UltimaCarta.cs:31-41`), e nessun
   campione arrivava alla lettura del guid. Campioni nuovi, al posto di tutti quelli di oggi: `null`, `""`, `"testo a caso"`, `$"{UtenteA}\n{Casa}"`, `$"{UtenteA}\n{Casa} non-un-guid"`,
   `$"{UtenteA}\nnon-un-guid {Guid.NewGuid()}"`. Via `intero` e `aMeta`. Per ognuno restano le due asserzioni: `Cerca` dà null, e dopo `Registra` la carta si ritrova. Una riga di
   commento: vuoto, non nostro, riga a metà, carta o spazio illeggibile.
2. `Il_totale_non_si_confronta_prima_del_saldo_iniziale_di_una_sezione` (BE8): una carta nuova per scenario, senza modificare e ripristinare lo stesso `salvadanaio`. Funzioni locali
   dentro il test, nessun helper di classe. Asserzioni identiche a oggi: nome e «15» nella frase al 10/9; null al 15/9; null con saldo iniziale 0, archiviata, eliminata (al 10/9).

Budget: nessun tipo, nessun helper di classe.

verifica: `mcp__synapse__diagnostics` sui file toccati. Build e test NON li lanci: li lancia la sessione (mandato). Nessun git che scriva.
