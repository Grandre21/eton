# Brief 4 — SpeseTabella: tre commenti da riallineare al codice

PROGETTO: nessuno (il repository non ha un CLAUDE.md di progetto)
RADICE: G:\Sviluppo\Eton\.unita\30-segna-dalla-carta

FILE DA TOCCARE: soltanto `Pages/SpeseTabella.razor`, solo commenti. Nessuna riga di codice cambia.

`Riprova` ora chiama `RileggiInCoda()` (Shared/PaginaRegistro.cs), non più `Carica()`. Da correggere, restando brevi:

1. il commento sopra `ScartaCambioSpazio` («…i percorsi che portano a Carica() (Riprova, cambio di periodo, azioni di
   massa)…»): dire che portano a una rilettura, e che `Riprova` passa da `RileggiInCoda`;
2. il commento sopra `Rileggi(VistaTabella nuova)` («Riprova alza rileggo prima di Carica e lo abbassa nel finally»):
   prima della rilettura;
3. il commento sopra `SuSegnata`: con `rileggo` vero o la pagina in caricamento `RileggiERidisegna` accoda un giro se una
   lettura è in volo; durante la scrittura di un'azione di massa (nessuna lettura in volo) rilegge subito, e la `Riprova` di
   `Massa` accoda la sua: l'ultima lettura parte comunque dopo entrambe le scritture.

VERIFICA: niente build né test.
