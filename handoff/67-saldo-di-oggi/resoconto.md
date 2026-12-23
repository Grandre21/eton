UNITÀ: 67 — ESITO: in corso

TOCCATI:
- Eton.Tests/CalcoliCarteTests.cs → +102/−0
- Pages/Budget.razor → +20/−7
- Pages/Budget.razor.css → +4/−4
- Pages/Spese.razor → +1/−1
- Services/CalcoliCarte.cs → +40/−19
- Services/CalcoliSpendibile.cs → +2/−2 (solo commenti; fuori perimetro)
- Shared/ComeCiArrivo.razor → +1/−4
- Shared/PannelloAllineaTutto.razor → +2/−2 (fuori perimetro)
- Shared/PannelloValore.razor → +2/−2 (fuori perimetro)
- Shared/SchedaCarta.razor → +11/−4
- handoff/67-saldo-di-oggi/ → due brief e questo resoconto

REVIEW:

    review: 1 — il saldo di oggi
      bug-hunter      RILIEVI: 1
      conformity      RILIEVI: 1
                      NON VERIFICABILE — per live-testing/ui-critic: in `Pages/Spese.razor:124` il `<br />` mette la seconda riga sotto una riga che contiene il link `inline-flex` alto `--tocco` (`Spese.razor.css:23`); da guardare l'interlinea fra le due a schermo stretto.
      threat-hunter   RILIEVI: 0
      backend-expert  RILIEVI: 3
      test rosso      Il_saldo_di_oggi_lascia_fuori_i_movimenti_con_una_data_futura: Eton.Tests/CalcoliCarteTests.cs:1439:68  error CS1739: The best overload for 'Elenco' does not have a parameter named 'oggi'
      test rosso      Per_un_fondo_il_saldo_di_oggi_e_quello_che_resta_futuri_compresi: Eton.Tests/CalcoliCarteTests.cs:1468:56  error CS1739: The best overload for 'Elenco' does not have a parameter named 'oggi'
      test rosso      Nelle_sezioni_il_saldo_di_oggi_vale_per_totali_e_valore: Eton.Tests/CalcoliCarteTests.cs:1490:68  error CS1739: The best overload for 'Elenco' does not have a parameter named 'oggi'
      test rosso      Archiviando_l_avviso_dice_il_saldo_di_oggi: Eton.Tests/CalcoliCarteTests.cs:1510:114  error CS1739: The best overload for 'Elenco' does not have a parameter named 'oggi'
      checker         VERDETTI: fondati 2 · infondati 0 · fuori scope 0 · non verificabili 0
                      ROSSO: confermati 4 · non confermati 0 · non verificabili 0

    review: 2 — correzioni
      revisori        non rilanciati: un solo giro di revisione, per mandato (vedi SCOSTAMENTI)
                      cumulativo 9 files changed, 147 insertions(+), 36 deletions(-) → 10 files changed, 185 insertions(+), 45 deletions(-)
      test rosso      Un_trasferimento_futuro_con_una_carta_del_fondo_non_cambia_il_totale_di_oggi: Assert.Equal() Failure: Values differ Expected: Tuple (135, 35, 100) Actual:   Tuple (135, 135, 0)
      checker         VERDETTI: risolti 5 · non risolti 0 · non verificabili 0
                      ROSSO: confermati 1 · non confermati 0 · non verificabili 0

CONTRATTI:
- `public static IReadOnlyList<VoceCarta> Elenco(Guid spazioId, DatiCarte dati, bool conArchiviate = false, DateTime? oggi = null)` — Services/CalcoliCarte.cs:85
- `public decimal Dopo { get; init; }` e `public decimal SaldoOggi => Saldo - Dopo;` — Services/CalcoliCarte.cs, in `VoceCarta`
- `VoceCarta.Saldo` non cambia significato: conta anche i movimenti futuri, e ci poggia la cifra della Home.

ADJUDICA:
- bug-hunter BH1: fondato → corretto — uno spostamento futuro fra una carta col fondo e una normale entrava due volte (o spariva) nel totale di «Carte» — `Dopo = fondo is null ? movimenti.Where(m => m.Data.Date > giorno).Sum(m => m.Importo) : 0` (riga di prima)
  verificato: risolto — Services/CalcoliCarte.cs:95-96
- conformity CF1: fondato → corretto — due commenti dicevano ancora che le carte mostrano il saldo coi movimenti futuri — `/// <summary>Soldi con una data futura: sono nel saldo delle carte ma non nella cifra.</summary>` (riga di prima)
  verificato: risolto — Services/CalcoliSpendibile.cs:9, :11
- backend-expert BE1: fondato → corretto — scelta a tre vie annidata nel markup, ora nel metodo `NotaMovimento` — `return mov.Data.Date > DateTime.Today ? " · per dopo, non ancora contato" : null;`
  verificato: risolto — Shared/SchedaCarta.razor:210-214
- backend-expert BE2: fondato → corretto — lista di frasi superflua dopo aver tolto quella su «Carte» — `<span class="sotto">Saldo controllato @Testi.IlGiorno(…)`
  verificato: risolto — Shared/ComeCiArrivo.razor:51
- backend-expert BE3: fondato → corretto — la classe `.obiettivo-c` serviva anche alla riga «per dopo», ora è `.sotto-testa` — `.sotto-testa { grid-column: 2 / -1; display: grid; gap: var(--s1); }`
  verificato: risolto — Pages/Budget.razor:397, :401; Pages/Budget.razor.css:49-53

FUORI SCOPE:
- `Services/CalcoliSpendibile.cs:33` chiama `Elenco` senza passargli il proprio `oggi`: nessun effetto oggi, perché lì nessuno legge `Dopo` o `SaldoOggi`.

GATE: `mcp__synapse__test root=G:\Sviluppo\Eton\.claude\worktrees\67-saldo-di-oggi-a007ff` → test: 0 failed, 1319 passed, 0 skipped — 19.0s

SCOSTAMENTI:
- File fuori perimetro, nessuno fra quelli da non toccare. `Shared/PannelloValore.razor` e `Shared/PannelloAllineaTutto.razor`: mostrano versato e
  guadagno di un investimento; il valore ora è quello di oggi, e col versato che conta anche i versamenti futuri il guadagno sarebbe sbagliato.
  `Services/CalcoliSpendibile.cs`: solo due commenti diventati falsi con questo lavoro.
- `Pages/SpeseTabella.razor` guardata e non toccata: il suo «Saldo» è entrate meno spese delle righe scelte, non il saldo di una carta.
- Le correzioni della revisione non hanno avuto un secondo giro di revisori (il mandato ne chiede uno): le ha verificate il `checker`, più la
  suite intera rilanciata dopo.
- `live-testing` e `ui-critic` non lanciati: la prova nel browser è del capo. Nessuna schermata è stata vista resa. Contrasto e nomi accessibili non misurati.
- La nota di memoria resta solo su questo PC: Synapse non ha il progetto segnato come personale, quindi nel commit non c'è.

Passi per la prova nel browser, ciascuno a 390 e a 1280 px. Dati: una carta principale «Conto» con saldo 900 oggi, un'entrata di 1.100 e una spesa di
200 con data futura; un salvadanaio; un fondo; un investimento con un valore segnato.
- 67.1 «Carte», scheda del Conto → 900,00 € e sotto «Con quello già segnato per dopo: 1.800,00 €». Nessun «A fine mese».
- 67.2 «Controlla il saldo» del Conto, e «Hai adesso» → la stessa cifra, 900,00 €.
- 67.3 Una carta senza movimenti futuri → solo il saldo, nessuna riga sotto.
- 67.4 Sposta 50 € dal Conto al salvadanaio con data futura → il salvadanaio non cambia cifra né barra dell'obiettivo; nella sua testa compare la
  riga «Con quello già segnato per dopo». Guardare che non si accavalli con nome e cifra a 390 px.
- 67.5 Testa di «Carte» → «in tutto» somma i saldi di oggi; sotto, la riga secondaria solo se i movimenti futuri lo cambiano (lo spostamento di 67.4 da
  solo non lo cambia).
- 67.6 Un fondo con una spesa futura → «Rimasti» la conta già, come prima, senza riga «per dopo».
- 67.7 Movimenti del Conto → quelli futuri portano « · per dopo, non ancora contato» dopo la data; quelli di oggi no. In uno spazio condiviso i totali
  per persona non li contano.
- 67.8 «Spese», riga della carta principale → 900,00 € e a capo la riga secondaria. Guardare la distanza fra le due righe a 390 px (dubbio di `conformity`).
- 67.9 Home, «Come ci arrivo» → nessuna frase che dica «In «Carte» leggi…»; «Puoi ancora spendere» uguale a prima della modifica.
- 67.10 Investimento con un versamento futuro → «Oggi vale», versato e guadagno non lo contano, né nella scheda né in «Aggiorna il valore» né in
  «Controlla tutti i saldi».
- 67.11 Archiviare il Conto → l'avviso dice 900,00 €.
- 67.12 Giro di Tab e Maiusc+Tab in «Carte» e «Spese» → l'ordine non cambia: le righe nuove sono testo, non pulsanti.

DECISIONI DELL'UTENTE QUI: nessuna

DA RATIFICARE:
- Avviso quando si archivia una carta: dice il saldo di oggi. Se oggi è 0 e ci sono solo movimenti futuri, l'avviso non compare. Raccomandazione: tenere, è la cifra che si legge sulla carta.
- Obiettivo di un salvadanaio: barra e «quanto manca» contano solo i soldi già arrivati. Raccomandazione: tenere, un versamento di domani non è ancora messo da parte.
- Investimenti: «Oggi vale», versato e guadagno non contano i versamenti con data futura. Raccomandazione: tenere, valore e versato devono stare sullo stesso giorno.
- Spazio condiviso: i totali per persona nella scheda di una carta contano fino a oggi. Raccomandazione: tenere, così tornano con il saldo.
- Spostamento futuro verso o da una carta col fondo: «Rimasti» lo conta già (i fondi restano com'erano), il totale «in tutto» no. Le cifre a schermo, sommate a mano, possono quindi non dare il totale: per esempio 1.000 e 135, in tutto 1.035. Raccomandazione: tenere, è un caso raro e il totale è giusto; l'alternativa è togliere quegli spostamenti anche da «Rimasti».
- Se la carta principale è una carta col fondo, in «Spese» si leggono i suoi «Rimasti», senza riga «per dopo». Raccomandazione: tenere, è la stessa cifra di «Carte».

SEGNALAZIONI: nessuna

NOTE: vocecarta-saldo-comprende-i-movimenti-fu-9b5ceed7

COMMIT: in arrivo
