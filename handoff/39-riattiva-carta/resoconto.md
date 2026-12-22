UNITÀ: 39 — ESITO: FATTO

Riattivare una carta non genera più i trasferimenti automatici saltati mentre era archiviata: ripartono dalla prima data
dopo la riattivazione. Nessuna migration, nessuna dipendenza. La prova nel browser resta alla sessione con l'utente.

TOCCATI:
- Eton.Tests/CalcoliPassaggiTests.cs → +225/−0
- Eton.Tests/CarteRepositoryTests.cs (nuovo) → +72/−0
- Pages/Budget.razor → +5/−1
- Services/CalcoliPassaggi.cs → +50/−0
- Services/CarteRepository.cs → +48/−15
- Services/PassaggiRepository.cs → +18/−4
- Shared/PannelloCarta.razor → +10/−0
- .synapse/memory/fact/passaggi-ricorrenti-limiti-noti-di-rabbo-4e1276d7.md → +2/−1 (fuori perimetro, v. SCOSTAMENTI)

REVIEW:

    review: brief 1, 2 e 3 — riproduzione, test, correzione (revisionati insieme, sul diff cumulativo)
      bug-hunter      RILIEVI: 1
                      NON VERIFICABILE — per live-testing/ui-critic: la resa dei paragrafi `<p class="spiega">` degli avvisi sotto il pulsante in PannelloCarta.razor (spaziatura, quanti ne compaiono con molte regole).
      conformity      RILIEVI: 2
      threat-hunter   RILIEVI: 0
      backend-expert  RILIEVI: 1
      test rosso      Riattivata_la_carta_i_periodi_trascorsi_da_ferma_non_si_generano: Assert.Empty() Failure: Collection was not empty
      test rosso      CalcoliPassaggiTests (casi nuovi): CalcoliPassaggiTests.cs:318:53 error CS0117: 'CalcoliPassaggi' does not contain a definition for 'DaSaltare'
      test rosso      CarteRepositoryTests: CarteRepositoryTests.cs:16:43 error CS0117: 'CarteRepository' does not contain a definition for 'DopoAverSaltato'
      checker         VERDETTI: fondati 2 · infondati 0 · fuori scope 1 · non verificabili 0
                      ROSSO: confermati 3 · non confermati 0 · non verificabili 0

    review: brief 4 — commento e spostamento di un helper dei test
      review: nessuna — commenti e formattazione: Services/CalcoliPassaggi.cs, Eton.Tests/CalcoliPassaggiTests.cs
                      cumulativo 7 files changed, 427 insertions(+), 20 deletions(-) → 7 files changed, 428 insertions(+), 20 deletions(-)
      checker         VERDETTI: risolti 2 · non risolti 0 · non verificabili 0

CONTRATTI: il mandato non ne fissa. Firme nuove:
- Services/CalcoliPassaggi.cs:82 `public static IReadOnlyList<(CardTransferRule Regola, DateTime Periodo)> DaSaltare(Guid cartaId, IReadOnlyList<CardTransferRule> regole, IReadOnlyList<Card> carte, DateTime oggi)`
- Services/CalcoliPassaggi.cs:158 `public static IReadOnlyList<string> AvvisiArchiviazione(Guid cartaId, DatiCarte dati, IReadOnlyList<CategoryBudget> budget, DateTime oggi)`
- Services/PassaggiRepository.cs:178 `public async Task SaltaFermiAsync(Guid spazioId, Guid cartaId, IReadOnlyList<Card> carte, DateTime oggi)`
- Services/CarteRepository.cs:159 `internal static async Task<RisultatoSalvataggio<Card>> DopoAverSaltato(int versioneLetta, Func<Task<Card?>> leggi, Func<Card, Task> salta, Func<Task<RisultatoSalvataggio<Card>>> scrivi)`

ADJUDICA:
- bug-hunter BH1: fondato → non corretto, di proposito — senza la tabella dei passaggi la riattivazione dà errore. Lo script della tabella è già in `storico/docs/sql/`, quindi lanciato in produzione. Ignorare l'errore di lettura, come proposto, riattiverebbe la carta con gli arretrati pronti a ogni caduta di rete: è il difetto da togliere — `var regole = await ElencaAsync(spazioId);`
- conformity CF1: fuori scope per il checker, corretto lo stesso con un commento — l'avviso vale anche per i budget che cominciano nei prossimi mesi, perché restano collegati alla carta — `foreach (var categoria in budget.Where(b => b.CardId == cartaId && (b.EndsOn is null || b.EndsOn.Value.Date >= primo))`
  verificato: risolto — Services/CalcoliPassaggi.cs:181
- conformity CF2: fondato → corretto — l'helper dei test sta con gli altri in cima — `private static CategoryBudget Budget(string categoria, Card carta, DateTime? fine = null)`
  verificato: risolto — Eton.Tests/CalcoliPassaggiTests.cs:47
- backend-expert BE1: infondato → scartato — la riscrittura è più lineare, ma toglie l'unico test che prova l'ordine «prima il salto, poi la carta», cioè la garanzia sul fallimento a metà — `return await DopoAverSaltato(versioneLetta, () => LeggiAsync(cartaId), SaltaFermi, Scrivi);`

Aperti da me per dati e concorrenza: `CarteRepository.cs`, `PassaggiRepository.cs`, `CalcoliPassaggi.cs`. Reggono: la versione
si controlla prima del salto, il salto precede la scrittura della carta, e `LeggiDatiAsync` legge le carte prima delle regole,
quindi chi vede la carta attiva vede anche il salto. Il checker non ha dato infondati, quindi nessun campione da riverificare.

FUORI SCOPE:
- Arretrati di prima dell'archiviazione: se l'app resta aperta per giorni e la carta si archivia senza rileggere i dati, i
  passaggi dovuti in quei giorni non sono stati generati e alla riattivazione si perdono.
- `GeneraAsync` scrive il segno di avanzamento senza condizioni, come prima di questa unità: un'altra persona con dati letti
  prima dell'archiviazione potrebbe riportarlo indietro. Serve una coincidenza di pochi istanti.
- Fra il controllo di versione e la scrittura della carta resta una finestra di millisecondi: se nel mezzo l'altra persona
  riattiva la stessa carta, gli arretrati si saltano comunque, che è il risultato voluto.
- Carta di arrivo collegata a un fondo: non coperta. È quasi irraggiungibile, perché il fondo di una carta non si cambia e il
  database rifiuta una regola verso quella carta. L'altra causa, la sezione spostata sotto un'altra carta, è coperta.
- Avviso di vulnerabilità nota su `Microsoft.Extensions.Validation` 10.0.10 (Eton.csproj, Eton.Tests.csproj): non toccato, è una dipendenza.

GATE: mcp__synapse__test root=G:\Sviluppo\Eton\.unita\39-riattiva-carta → test: 0 failed, 847 passed, 0 skipped — 16.7s (dopo l'ultima modifica al codice; 827 di partenza più 20 nuovi)

SCOSTAMENTI:
- NON VERIFICABILE qui, §7 alla sessione con l'utente. Da provare in Budget, pannello di una carta:
  1. carta con un trasferimento automatico e un budget collegato: sotto «Archivia» compaiono la frase della regola e quella del budget;
  2. carta senza regole né budget: nessuna frase; archiviazione bloccata: solo il motivo del blocco;
  3. carta archiviata con una regola: sotto «Riattiva» la frase sulla prossima data;
  4. riattivazione con periodi saltati: nessun trasferimento arretrato, né subito né dopo aver ricaricato la pagina;
  5. lo stesso con due persone nello stesso spazio, la seconda con la pagina già aperta;
  6. giro da tastiera del pannello, e resa delle frasi quando le regole sono molte.
- `ui-critic` non lanciato: il brief 3 porta una `SPECIFICA-UI`, quindi per il §7 è dovuto; segue la prova nel browser, fuori da qui.
- Le prove rosse le ha lanciate la sessione, non gli `implementer`: il mandato riserva a lei build e test.
- Fuori perimetro: segnata come ritirata una nota di memoria del repository, resa falsa da questo lavoro (diceva che alla
  riattivazione gli arretrati si generano). Si annulla con `git checkout babd3ff -- <file>`. La nota che la sostituisce sta solo su questo PC.
- `mcp__synapse__diagnostics` nel worktree non carica il progetto per l'avviso di vulnerabilità qui sopra: la verifica è la suite.

DECISIONI DELL'UTENTE QUI: nessuna

DA RATIFICARE:
- Le frasi dicono «passaggio automatico», la parola già sullo schermo, e non «trasferimento automatico» come nel mandato. Raccomandazione: tenere, così l'app usa un nome solo.
- Una data che cade nel giorno stesso della riattivazione è saltata: si riparte dalla prima dopo. Raccomandazione: tenere, è la lettura letterale del mandato.
- Il salto vale anche quando si sposta una sezione sotto un'altra carta o se ne cambia il tipo. Raccomandazione: tenere, è lo stesso difetto per un'altra strada.

SEGNALAZIONI: nessuna

NOTE: passaggi-ricorrenti-limiti-noti-di-rabbo-80f1ca6d

COMMIT: 8195384
