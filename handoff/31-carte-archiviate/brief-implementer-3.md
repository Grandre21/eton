# Brief 3 — solo test su firme nuove (prova rossa)

PROGETTO: nessuno (il repository non ha un CLAUDE.md di progetto)
RADICE: G:\Sviluppo\Eton\.unita\31-carte-archiviate

FILE DA TOCCARE: soltanto `Eton.Tests/CalcoliCarteTests.cs`. Nessun file di produzione: i membri che i test usano non
esistono ancora, ed è voluto (il progetto di test non compilerà).

TEST NUOVO: CalcoliCarteTests.Una_carta_archiviata_senza_movimenti_si_cancella
TEST NUOVO: CalcoliCarteTests.Una_carta_archiviata_con_movimenti_si_nasconde
TEST NUOVO: CalcoliCarteTests.Una_carta_attiva_o_gia_eliminata_non_si_elimina
TEST NUOVO: CalcoliCarteTests.Una_carta_eliminata_sparisce_e_i_saldi_delle_altre_non_cambiano
TEST NUOVO: CalcoliCarteTests.Il_fondo_di_una_carta_archiviata_non_e_in_vista

Firme che nasceranno:

    // Models/Card.cs
    public DateTime? EliminataIl { get; set; }
    // Services/CalcoliCarte.cs
    public enum EsitoEliminazione { Cancellata, Nascosta }
    public static EsitoEliminazione? Eliminazione(Guid cartaId, DatiCarte dati)
    public static bool FondoInVista(Guid fondoId, IEnumerable<Card> carte)

Aggiungi i test in fondo alla classe, con gli helper che ci sono (`Carta`, `Spesa`, `Trasferimento`, `Fondo`, `Dati`):

1. `…senza_movimenti_si_cancella`: una carta archiviata sola, e una madre archiviata con una sezione archiviata vuota →
   `Cancellata`. Un'altra carta con le sue spese non cambia l'esito.
2. `…con_movimenti_si_nasconde`: `Nascosta` in ciascuno di questi casi, ognuno con i suoi dati: una spesa con la carta; un
   trasferimento verso la carta; uno in uscita; un passaggio (`CardTransferRule` in `DatiCarte.Passaggi`) che la tocca;
   una madre senza movimenti la cui sezione ha un trasferimento; una madre senza movimenti con una sezione già eliminata.
3. `…attiva_o_gia_eliminata…`: carta attiva, carta con `EliminataIl` valorizzata, e un id che non c'è → `null`.
4. `…sparisce_e_i_saldi…`: «Conto» con saldo iniziale 100 e un trasferimento di 30 verso «Vecchia» archiviata, più una
   sezione archiviata del Conto con un trasferimento di 10 dal Conto. Il saldo del Conto è 60. Valorizzata `EliminataIl`
   su Vecchia e sulla sezione, `Elenco(Spazio, dati, conArchiviate: true)` dà solo il Conto, senza sezioni, e il saldo è
   ancora 60.
5. `Il_fondo_…`: falso per il fondo di una carta archiviata; vero per il fondo di una carta attiva e per un fondo senza carta.

BUDGET DI COMPLESSITÀ: nessun tipo nuovo; al massimo un helper privato se serve per la regola di passaggio.

VERIFICA: non compilare e non lanciare test (build parallele corrompono `obj/`): il giro rosso lo lancia la sessione.
Al posto della riga `test rosso` scrivi «lo esegue la sessione».
