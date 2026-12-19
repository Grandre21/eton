BRIEF E — correzioni del giro D (unità 24, passaggi automatici)
PROGETTO: G:\Sviluppo\Eton\CLAUDE.md

Tre correzioni piccole. Non compilare la soluzione in parallelo con altri: lavori da solo.

FILE DA TOCCARE (solo questi):
- Services/CalcoliPassaggi.cs
- Shared/PannelloPassaggio.razor
- Eton.Tests/CalcoliPassaggiTests.cs

NON TOCCARE: tutto il resto, in particolare Services/CalcoliCarte.cs, Services/CalcoliSpese.cs, CalcoliBudget.cs, CalcoliFondo.cs, le migration, handoff/PIANO.md, handoff/CODA.md.

TEST NUOVO: Un_passaggio_gia_scritto_oggi_conta_per_il_rabbocco_dello_stesso_giorno

1. (bug, D-BH1) Services/CalcoliPassaggi.cs:93-97. Oggi `delGiorno` somma solo i passaggi calcolati nella stessa chiamata
   (`risultato`). Un passaggio di regola già scritto in una chiamata precedente, con TransferredOn uguale a `data`, sta in
   `dati.Trasferimenti` ma non conta: SaldoPrimaDi esclude il giorno stesso. Esempio: fisso 50 verso C già scritto oggi,
   poi un rabbocco fino a 200 verso C creato oggi → passa 200 e C arriva a 250.
   Correzione: calcola `delGiorno` da `copia.Trasferimenti` (non più da `risultato`), prendendo i trasferimenti con
   `RuleId is not null && TransferredOn.Date == data.Date`, col segno attuale: +Amount se ToCardId == regola.ToCardId,
   −Amount se FromCardId == regola.ToCardId. `copia` contiene già sia quelli scritti (da `dati`) sia quelli calcolati in
   questa chiamata (righe 100-108), quindi niente doppio conteggio: non sommare anche `risultato`. Aggiorna il commento
   della riga 93 in una riga: «SaldoPrimaDi non conta il giorno stesso: i passaggi automatici di questo giorno, scritti o
   appena calcolati, si aggiungono qui; i movimenti manuali del giorno restano fuori.»
   Test, scritto e lanciato PRIMA della correzione (deve fallire sul codice attuale), nello stile dei due test del giro D
   in Eton.Tests/CalcoliPassaggiTests.cs (usa gli stessi helper del file): carta C con saldo iniziale 0 prima della data;
   in `Trasferimenti` un CardTransfer già scritto verso C di 50 con data = giorno dovuto, RuleId = id della regola A e
   RulePeriod valorizzato; la regola A (fisso 50, già con MaterializedThrough sul periodo, così non viene ricalcolata) e la
   regola B (rabbocco fino a 200 verso C, stesso giorno). Atteso: un solo dovuto, quello di B, con Importo 150.
   Nel VERIFICA ricopia la riga a formato fisso: `test rosso  <nome>: <riga di fallimento ricopiata>`.

2. (leggibilità, D-BE1) Shared/PannelloPassaggio.razor:212-214 e 239-241: la ricerca della sezione scelta in «Da» è
   scritta due volte in due forme. Introduci una proprietà privata
       // La sezione scelta in «Da», o null se «Da» non è una sezione.
       private Card? SezioneDiPartenza
           => Voci.FirstOrDefault(v => v.Chiave == da) is { Sezione: true, Carta: { } c } ? c : null;
   e usala in entrambi i punti:
       private bool FuoriDallaMadre => corrente is null && SezioneDiPartenza is { } s && s.ParentId != verso;
       verso = SezioneDiPartenza?.ParentId ?? Voci.FirstOrDefault(v => v.Fondo is null && v.Chiave != da)?.Chiave;
   Tieni i commenti esistenti sopra i due punti. Controlla che il tipo `Card` sia quello già usato nel file (Models).

3. (leggibilità, D-BE2) Shared/PannelloPassaggio.razor:142: `Chiave="@((gestito.Id, aperture))"` diventa
   `Chiave="@aperture"` (l'id non cambia mai senza che cambi `aperture`; ConfermaAzione confronta con Equals).

BUDGET: nessun tipo nuovo, nessun helper nuovo oltre a SezioneDiPartenza (due call-site).

verifica: `mcp__synapse__diagnostics` sui file toccati, poi `mcp__synapse__build`/`test`; `dotnet build|test` in shell lo
nega `hooks/build-via-synapse.ps1`, e solo se il tool synapse fallisce si rilancia con `SYNAPSE_DOWN=1` davanti, detto nel
resoconto.

Resoconto: FATTO / DEVIAZIONI / VERIFICA (con la riga test rosso e la riga finale del test della suite) / NOTE.
