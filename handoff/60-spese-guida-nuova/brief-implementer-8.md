# Brief 8 — correzioni dopo la review: una formula sola e le parole
Leggi prima `brief-comune.md` qui accanto (vincoli, forma del ritorno). Un altro autore lavora su `Pages/`, `Shared/BloccoLimiti.razor`, `Shared/PannelloSpesa.razor`, `wwwroot/`: non toccarli.
File tuoi: `Services/CalcoliCarte.cs`, `Services/CalcoliPassaggi.cs`, `Services/CalcoliRicorrenti.cs`, `Services/TabellaSpese.cs`, `Shared/SegnaSpesa.cs`,
`Shared/PannelloCarta.razor`, e in `Eton.Tests/` solo i test che fissano le frasi o la voce toccate qui.
Nessun tipo nuovo, nessun risultato numerico cambia: solo la formula in un posto e i testi. Nomi di classi, metodi, commenti di dominio non si rinominano.

## A — la formula del valore di un investimento, una volta sola (`CalcoliCarte.cs`)
Oggi è scritta in `Elenco` (~:93, `ValoreOggi`) e in `NelleSezioni` (~:165-170). Un helper:
`private static decimal? ValoreCon(Card c, DatiCarte dati, decimal saldo) => c is { Kind: TipoCarta.Investimento, Valore: { } valore, ValoreAl: { } al } ? valore + saldo - SaldoAFineDi(c.Id, dati, al) : null;`
`Elenco` lo usa col suo saldo. `NelleSezioni` lo usa col saldo a fine `data` SOLO se `ValoreAl.Date <= data.Date`, altrimenti il saldo a fine `data`, come oggi.
`InvestimentiDi` (~:291): `v.ValoreOggi ?? v.Saldo` (via `v.Carta!.Valore`, che dava la cifra vecchia). I test che costruiscono a mano una `VoceCarta` con `Valore` senza
`ValoreOggi` (`CalcoliCarteTests.cs` ~:933) si costruiscono con `{ ValoreOggi = <lo stesso valore> }`: l'atteso NON cambia. Se un altro atteso dovesse cambiare, `BLOCKED:`.

## B — le parole (i pulsanti ora si chiamano «Nascondi», «Rimetti in uso», «Sposta soldi»)
In ogni testo che si legge: archivia/archiviata → nascondi/nascosta; riattiva → rimetti in uso; trasferisci → sposta; passaggio automatico → spostamento automatico; sezione →
«salvadanaio o investimento»; budget → limite; ricorrente → ogni mese. Accordi di genere come nella frase di oggi. Frasi:
- `CalcoliCarte.cs` ~197 «È nascosta: rimettila in uso per allinearla.»; ~363 «Ha dei salvadanai o degli investimenti in uso: nascondili prima, o spostali in un'altra carta.»;
  ~367 «La carta che lo contiene è nascosta: rimetti in uso prima quella.»; ~373-374 «…premi «Salva», poi rimettila in uso.» / «…rimettilo in uso.»;
  ~389-390 «se lo nascondi, … finché resta nascosto.» / «se la nascondi, … finché resta nascosta.»; ~395 «…spostalo prima {dove}.»
- `CalcoliPassaggi.cs` ~75 «Fermo: da un salvadanaio o da un investimento i soldi tornano solo alla carta che lo contiene.»; ~81-82 «è nascosto o non c'è più» / «è nascosta o non c'è più»;
  ~182 «Gli spostamenti automatici riprendono dalla prossima data: quelli saltati non si recuperano.»; ~197-212 «Se lo nascondi»/«Se la nascondi», «si ferma lo spostamento automatico»,
  «si fermano N spostamenti automatici»; ~229-230 «Sparisce anche lo spostamento automatico collegato.» / «Spariscono anche i N spostamenti automatici collegati.»
  (con «gli» davanti: «Spariscono anche gli altri» NO; scrivi «Spariscono anche {quanti} spostamenti automatici collegati.»).
- `CalcoliRicorrenti.cs` ~200 «è nascosta: …»; ~203 «sta a parte in un'altra carta: le spese nascono senza carta».
- `SegnaSpesa.cs` ~156 «(nascosta)»; ~175 «…al mese né ai limiti: …»; ~200 «Una spesa di ogni mese»; ~240 titolo «Segnata ogni mese».
- `TabellaSpese.cs` ~336 «registrata · ogni mese», con il suo commento. Prima controlla con Grep che quella stringa non sia confrontata altrove (filtri, colonne): se lo è, dillo in NOTE
  e lascia tutto com'era.
- `PannelloCarta.razor` ~94, il testo è falso: → «Te la propongo quando segni una spesa, se non ne hai usata un'altra di recente. È anche quella da cui parte «Sposta soldi».»
  ~425 «può averla nascosta qualcun altro».
Poi un Grep in quei sei file per `archivi|riattiv|trasferi|passagg|ricorrent|sezion|budget` dentro stringhe a schermo: correggi quelle rimaste uguali per tipo, elencale nel ritorno.
Aggiorna i test che fissano queste frasi: solo il testo atteso, nessun test tolto.
