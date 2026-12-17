UNITÀ: 16 — ESITO: FATTO
TOCCATI:
- Eton.Tests/CalcoliRegistroTests.cs → +197/−0 (nuovo)
- Eton.Tests/SezioniRicorrentiTests.cs → +74/−0 (nuovo)
- Pages/Budget.razor.css → +1/−53 (solo lo spostamento delle classi comuni in app.css)
- Pages/Home.razor.css → +1/−9 (solo lo spostamento delle classi comuni in app.css)
- Pages/Ricorrenti.razor → +103/−54
- Pages/Ricorrenti.razor.css → +61/−4
- Pages/Spese.razor → +384/−164
- Pages/Spese.razor.css → +43/−0 (nuovo)
- Services/CalcoliRegistro.cs → +86/−0 (nuovo)
- Services/SezioniRicorrenti.cs → +36/−0 (nuovo)
- Shared/ChipFiltro.razor → +49/−0 (nuovo)
- Shared/ChipFiltro.razor.css → +112/−0 (nuovo)
- Shared/DettaglioSpesa.razor → +113/−0 (nuovo)
- Shared/DettaglioSpesa.razor.css → +146/−0 (nuovo)
- Shared/Icona.razor → +7/−1
- Shared/NavigazioneSpese.razor → +8/−14
- Shared/NavigazioneSpese.razor.css → +46/−3
- Shared/RiepilogoPeriodo.razor → +15/−0 (nuovo)
- Shared/RiepilogoPeriodo.razor.css → +41/−0 (nuovo)
- wwwroot/css/app.css → +90/−38
- .synapse/memory/pitfall/richiudibile-legge-apertaallinizio-solo--3300941d.md (nuovo, nota dell'annotatore)
- handoff/16-registro-schede/brief-implementer-1..7.md (nuovi)

REVIEW:
review: 1 — calcoli del registro e sezioni delle ricorrenti
  bug-hunter      RILIEVI: 0
  conformity      RILIEVI: 0
  threat-hunter   RILIEVI: 0
  backend-expert  RILIEVI: 3
  test rosso      tutti i test dei due file nuovi (mcp__synapse__test sul codice di prima): Eton.Tests/CalcoliRegistroTests.cs:31:22  error CS0103: The name 'CalcoliRegistro' does not exist in the current context [Eton.Tests]
  test rosso      Un_entrata_va_in_Entrate_anche_se_e_un_fondo: Eton.Tests/SezioniRicorrentiTests.cs:21:49  error CS0103: The name 'SezioniRicorrenti' does not exist in the current context [Eton.Tests]
  checker         VERDETTI: fondati 0 · infondati 0 · fuori scope 0 · non verificabili 0
                  ROSSO: confermati 2 · non confermati 0 · non verificabili 0

review: 4 — correzioni del brief 1
  bug-hunter      RILIEVI: 0
  threat-hunter   RILIEVI: 0
  conformity      non lanciato — 2 files changed, 3 insertions(+), 3 deletions(-)
  backend-expert  non lanciato — 2 files changed, 3 insertions(+), 3 deletions(-)
                  · 0 create mode · 0 dichiarazioni/endpoint
  checker         VERDETTI: risolti 2 · non risolti 0 · non verificabili 0

review: 2 — registro a schede
  bug-hunter      RILIEVI: 2
                  NON VERIFICABILE — per live-testing/ui-critic: sfarfallio del dettaglio durante una rilettura e transizione di .con-dettaglio
                  NON VERIFICABILE — per live-testing/ui-critic: nessun antenato con transform o filter sopra il dettaglio fisso (.pagina-entra finisce con transform: none, app.css:2785-2792)
                  NON VERIFICABILE — per live-testing/ui-critic: popover fisso sotto 600px a bottom: 76px
                  NON VERIFICABILE — per live-testing/ui-critic: contrasto di --testo-fioco su .chip-conta e .legenda
  conformity      RILIEVI: 2
                  NON VERIFICABILE — per live-testing/ui-critic: z-index sotto 900px (dettaglio 40/41, popover 11/12, offset 76px), scorrimento orizzontale del riepilogo, padding-right con il dettaglio aperto
  threat-hunter   RILIEVI: 0
  backend-expert  RILIEVI: 4
                  NON VERIFICABILE — per live-testing/ui-critic: il velo .fuori copre il chip aperto (un clic chiude e non riapre?)
                  NON VERIFICABILE — per live-testing/ui-critic: aria-live sul <dl> col filtro di testo (poi tolto nel brief 5)
  checker         VERDETTI: fondati 3 · infondati 0 · fuori scope 1 · non verificabili 0

review: 3 — classi comuni, pillole, ricorrenti
  bug-hunter      RILIEVI: 2
                  NON VERIFICABILE — per live-testing/ui-critic: contrasto di --testo-fioco a --t-xs su --sfondo-alt; scorrimento delle pillole sotto 900px; griglia a 2 colonne da 1100px e barra con grid-column: 2/-1
  conformity      RILIEVI: 5
                  NON VERIFICABILE — per live-testing/ui-critic: contrasto di .pill-rata e --testo-fioco; scorrimento orizzontale della sotto-navigazione coi margini negativi; barra a 2px
  threat-hunter   RILIEVI: 0
  backend-expert  RILIEVI: 5
                  NON VERIFICABILE — per live-testing/ui-critic: resa identica senza ::deep e con segno-fondo
  checker         VERDETTI: fondati 4 · infondati 0 · fuori scope 3 · non verificabili 0

review: 5 — correzioni dei rilievi sui brief 2 e 3
  bug-hunter      RILIEVI: 1
                  NON VERIFICABILE — per live-testing/ui-critic: con role="status" su .chip-conta, che compare insieme al filtro, il primo annuncio può essere perso dai lettori di schermo (la regione nasce già piena), mentre quelli successivi vengono annunciati a ogni tasto del filtro «Testo».
                  NON VERIFICABILE — per live-testing/ui-critic: tolto .sezioni-ric, la spaziatura tra le sezioni di Pages/Ricorrenti.razor dipende solo da Richiudibile; nessuna regola del wrapper rimasta nei CSS, ma l'aspetto va guardato a schermo.
  conformity      RILIEVI: 2
                  NON VERIFICABILE — per live-testing/ui-critic: .imp.verde è tolto e si affida a .verde (specificità 0,1,0 contro .imp che non imposta il colore). Va guardato che gli importi delle entrate in Ricorrenti restino verdi.
                  NON VERIFICABILE — per live-testing/ui-critic: role="status" su .chip-conta, che compare solo quando un filtro è attivo. Un live region inserito insieme al suo contenuto può non essere annunciato da alcuni screen reader.
  threat-hunter   RILIEVI: 0
  backend-expert  RILIEVI: 5
                  NON VERIFICABILE — per live-testing/ui-critic: (a) se il rilievo 5 viene accolto, che .verde/.fioco globali rendano uguale in testa alle schede di Spese e Ricorrenti e in .imp; (b) che le regole di Ricorrenti.razor.css senza .sezioni-ric ::deep colpiscano ancora .griglia-ric, .scheda-voce, .pill-rata, .sotto-soglia dentro <Richiudibile> e che segno-fondo al posto di pill-fondo abbia la stessa resa.
  test rosso      Iniziale_prende_il_primo_carattere_intero_anche_con_un_emoji: Eton.Tests/CalcoliRegistroTests.cs:39:43  error CS0117: 'CalcoliRegistro' does not contain a definition for 'Iniziale' [Eton.Tests]
  checker         VERDETTI: risolti 15 · non risolti 0 · non verificabili 0
                  ROSSO: confermati 1 · non confermati 0 · non verificabili 0
  checker         VERDETTI: fondati 3 · infondati 0 · fuori scope 0 · non verificabili 0

review: 6 — un campo solo per il dettaglio, voce delle ricorrenti, verde e fioco comuni
  bug-hunter      RILIEVI: 0
                  NON VERIFICABILE — per live-testing/ui-critic: nessuna delle classi con scope che usavano .verde/.fioco ha una regola più specifica che le batta; il verde resta da confermare a occhio sul totale del giorno in Spese, sulla cifra delle entrate in Ricorrenti e sul totale in testa alle sezioni.
  conformity      RILIEVI: 1
                  NON VERIFICABILE — per live-testing/ui-critic: la resa del verde delle entrate e del grigio "0,00" nel totale del giorno (Spese) e nella testata di sezione (Ricorrenti), ora da .verde/.fioco globali invece che dalle regole con scope. Dal CSS risulta invariata, ma non ho aperto la pagina.
  threat-hunter   RILIEVI: 0
  backend-expert  RILIEVI: 2
                  NON VERIFICABILE — per live-testing/ui-critic: la resa di .verde/.fioco passate da regole con scope di pagina a regole globali di una sola classe (testa dei giorni in Spese :212/:224, testa delle sezioni e .imp in Ricorrenti :82/:158).
  checker         VERDETTI: risolti 5 · non risolti 0 · non verificabili 0
  checker         VERDETTI: fondati 1 · infondati 0 · fuori scope 0 · non verificabili 0

review: 7 — ritocchi dei rilievi sul brief 6
  bug-hunter      RILIEVI: 0
                  NON VERIFICABILE — per live-testing/ui-critic: che il verde dell'importo di un'entrata nel registro (--secondario) coincida visivamente con prima. Per costruzione i due colori sono lo stesso valore.
  threat-hunter   RILIEVI: 0
  conformity      non lanciato — 4 files changed, 6 insertions(+), 10 deletions(-)
  backend-expert  non lanciato — 4 files changed, 6 insertions(+), 10 deletions(-)
                  · 0 create mode · 0 dichiarazioni/endpoint
  checker         VERDETTI: risolti 3 · non risolti 0 · non verificabili 0

Basi delle misure (git stash create, hash per esteso):
- brief 1: HEAD eba2fa1;
- brief 2-4: 308ed277750d6612cd4771cfe974ca338a09c8ee;
- brief 5: 6f1182bca3c486d69e471d7da471d902711de07e;
- brief 6: 0060830e3ff75c91b3fd23f91ffda573612ac57d;
- brief 7: 14cce3756d6aab77cc64fe62d4c52b3c9255b02f.
La base del brief 5 è stata creata subito dopo il lancio del suo implementer: il rischio che contenesse una sua modifica parziale è basso, e il checker ha confermato la riga test rosso dal transcript.

CONTRATTI:
- Richiudibile, FormaRichiudibile e Cifra (unità 15) riusati senza modifiche:
  - Pages/Spese.razor:202 `<Richiudibile @key="(g.Giorno, filtri.Attivi, contieneNuova)" Forma="FormaRichiudibile.Scheda" ApertaAllInizio="@(CalcoliRegistro.ApertoAllInizio(g.Giorno, oggi, filtri.Attivi) || contieneNuova)">`;
  - Pages/Ricorrenti.razor:77 `<Richiudibile @key="s.Sezione" Forma="FormaRichiudibile.Sezione" Livello="2" ApertaAllInizio="@(s.Sezione != SezioneRicorrenti.Terminate)">`.
  - SegnaSpesa.Apri(..., fondo) non serve al registro: non è usato e non è cambiato.
- Services/CalcoliRegistro.cs:
  - :7 `public sealed record FiltriRegistro(string? Categoria = null, Guid? Pagante = null, bool SoloPropri = false, Guid? Fondo = null, string Testo = "")`
  - :15 `public sealed record GiornoDelRegistro(DateTime Giorno, IReadOnlyList<Expense> Movimenti, decimal Uscite, decimal Entrate, decimal DalFondo);`
  - :18 `public sealed record RiepilogoRegistro(decimal Uscite, decimal Entrate, decimal DalFondo)`
  - :26 `public static IReadOnlyList<Expense> Filtra(IEnumerable<Expense> movimenti, FiltriRegistro filtri)`
  - :38 `public static IReadOnlyList<GiornoDelRegistro> PerGiorno(IEnumerable<Expense> movimenti)`
  - :49 `public static RiepilogoRegistro Riepilogo(IEnumerable<Expense> movimenti)`
  - :56 `public static bool ApertoAllInizio(DateTime giorno, DateTime oggi, bool filtriAttivi)`
  - :63 `public static string TestaGiorno(DateTime giorno, DateTime oggi)`
  - :72 `public static IReadOnlyList<(int Anno, int Mese)> MesiSceglibili(DateTime oggi, int quanti = 24)`
  - :79 `public static string Iniziale(string? categoria)`
- Services/SezioniRicorrenti.cs:
  - :6 `public enum SezioneRicorrenti { Fondi, UsciteFisse, Entrate, Rate, Terminate }`
  - :9 `public sealed record SezioneDiRicorrenti(SezioneRicorrenti Sezione, IReadOnlyList<RecurringExpense> Regole, decimal? TotaleMensile);`
  - :13 `public static SezioneRicorrenti Sezione(RecurringExpense r, DateTime oggi)`
  - :21 `public static IReadOnlyList<SezioneDiRicorrenti> Raggruppa(IReadOnlyList<RecurringExpense> regole, DateTime oggi)`
- Shared/ChipFiltro.razor:
  - parametri `Etichetta`, `Valore` (:26), `ConValore` (:29), `Aperto` (:30), `OnInverti` (:31), `OnChiudi` (:32), `ChildContent` (:33);
  - :39 `public ValueTask MettiFuoco() => bottone.FocusAsync();`
- Shared/DettaglioSpesa.razor:
  - parametri `Spesa` (:69), `NomeFondo` (:72), `Pagante` (:75), `PuoModificare` (:76), `OnChiudi` (:77);
  - :10 `<aside class="dettaglio @(aperto ? "aperto" : null)" role="dialog" aria-modal="false" aria-labelledby="dtt-titolo" inert="@(!aperto)" @onkeydown="Tasto">`;
  - Esc a :112.
- Shared/RiepilogoPeriodo.razor: parametri `Uscite` (:10), `Entrate` (:11), `EtichettaUscite` (:12, default "Uscite").
- wwwroot/css/app.css, classi comuni spostate da Budget.razor.css e Home.razor.css con le stesse dichiarazioni:
  - `.riempimento.oltre`, `.rimasto*`, `.avvertenza` base, `.righe-s`, `.riga-s*`, `.segno-fondo`;
  - nuove: `button.riga-s`, `.con-icona`, `.ico-cat`, `.riga-s.scelta`, `.stato-pill`, `.verde`, `.fioco` (~:3143-3146).
  - Budget.razor.css tiene solo `.avvertenza{margin:0 0 var(--s3);padding:0 var(--s2)}`, Home.razor.css solo `.avvertenza{margin:var(--s2) 0 0}`.

ADJUDICA:
- backend-expert BE1-1: fondato → fuori scope — la quota mensile è ricopiata in SezioniRicorrenti da un metodo privato di CalcoliRicorrenti; unificarla tocca CalcoliRicorrenti.cs, regola di calcolo vietata dal mandato — Services/SezioniRicorrenti.cs (Raggruppa)
- backend-expert BE2-1: fondato → corretto — PerGiorno ripeteva BilancioDi + DalFondo
  verificato: risolto — Services/CalcoliRegistro.cs:43-44
- backend-expert BE3-1: fondato → corretto — la terminata si riconosce con CalcoliRicorrenti.Prossima(r, oggi) is null
  verificato: risolto — Services/SezioniRicorrenti.cs:15
- bug-hunter BH1-2: fondato → corretto — il dettaglio si chiudeva e riapriva durante una rilettura, rubando il fuoco
  verificato: risolto — Pages/Spese.razor:312 `private Expense? spesaDelDettaglio;`
- bug-hunter BH2-2: fondato → corretto — il giorno di una spesa appena segnata, più vecchio di ieri, restava chiuso
  verificato: risolto — Pages/Spese.razor:202
- conformity CF1-2: fuori scope per il checker, corretto comunque (Iniziale duplicata nelle due pagine)
  verificato: risolto — Services/CalcoliRegistro.cs:79
- conformity CF2-2: fondato → corretto — il dizionario righe non si svuotava mai
  verificato: risolto — Pages/Spese.razor:511 `righe.Clear();`
- backend-expert BE1-2: fondato → corretto — il registro leggeva due mesi per un confronto che non c'è più
  verificato: risolto — Pages/Spese.razor:557
- backend-expert BE2-2: fondato → corretto — annidamento a 7 livelli, riga estratta in `Riga(Expense)`
  verificato: risolto — Pages/Spese.razor:658
- backend-expert BE3-2: fondato → corretto — Iniziale in due copie
  verificato: risolto — Services/CalcoliRegistro.cs:79
- backend-expert BE4-2: fondato → corretto — SpesaDelDettaglio valutato quattro volte
  verificato: risolto — Pages/Spese.razor:279
- bug-hunter BH1-3: fondato → corretto — l'iniziale di una categoria che comincia con un'emoji dava un glifo rotto
  verificato: risolto — Services/CalcoliRegistro.cs:79
- bug-hunter BH2-3: fondato → fuori scope — i fondi si leggono in sequenza, uno per uno, come in Budget; cambiarlo tocca ExpenseRepository — Pages/Ricorrenti.razor (StatiDeiFondiAsync)
- conformity CF1-3: fondato → corretto — .pill-fondo duplicava la classe comune segno-fondo
  verificato: risolto — Pages/Ricorrenti.razor:103
- conformity CF2-3: fondato → corretto in parte (nome ClasseRimasto e Iniziale comune); l'helper condiviso con Budget è fuori scope
  verificato: risolto — Pages/Ricorrenti.razor:173
- conformity CF3-3: fondato → corretto — .riga-terminata senza più usi
  verificato: risolto — wwwroot/css/app.css (Grep: 0 occorrenze)
- conformity CF4-3: fondato → corretto — .imp.verde ridondante
  verificato: risolto — Pages/Ricorrenti.razor.css:6
- conformity CF5-3: infondato — 899.98px è il complemento esatto di min-width: 900px, non un valore arbitrario
- backend-expert BE1-3: fondato → corretto — ::deep superflui sul markup scritto nella pagina
  verificato: risolto — Pages/Ricorrenti.razor.css:66
- backend-expert BE2-3: fondato → corretto — Classe → ClasseRimasto, come Budget
  verificato: risolto — Pages/Ricorrenti.razor:173
- backend-expert BE3-3: fondato → corretto — ramo del fondo appiattito
  verificato: risolto — Pages/Ricorrenti.razor:94
- backend-expert BE4-3: fondato → corretto — voce attiva segnata due volte; resta solo aria-current
  verificato: risolto — Shared/NavigazioneSpese.razor:10
- backend-expert BE5-3: fondato → corretto — annidamento del ramo del fondo
  verificato: risolto — Pages/Ricorrenti.razor:94
- bug-hunter BH1-5: fondato → corretto — al cambio di spazio il dettaglio restava aperto sulla spesa dello spazio di prima fino a lettura finita
  verificato: risolto — Pages/Spese.razor:521-522 `spesaDelDettaglio = null;`
- conformity CF1-5: fondato → fuori scope — ClasseRimasto è copia identica di Pages/Budget.razor:261 (e in linea in Home.razor:194); unificarla tocca Budget e Home, vietate — Pages/Ricorrenti.razor:173
- conformity CF2-5: fondato → corretto — .verde/.fioco ripetute nei CSS di pagina, ora classi comuni
  verificato: risolto — wwwroot/css/app.css:3145-3146
- backend-expert BE1-5: fondato → corretto — dettaglioId e spesaDelDettaglio erano lo stesso stato tenuto due volte
  verificato: risolto — Pages/Spese.razor:547-548
- backend-expert BE2-5: fondato → corretto — la voce delle ricorrenti esce dal markup in `Voce(RecurringExpense)`
  verificato: risolto — Pages/Ricorrenti.razor:116
- backend-expert BE3-5: fondato → fuori scope — come CF1-5 (TIPO: progetto)
- backend-expert BE4-5: fondato → fuori scope — Iniziale starebbe meglio in Services/CategorieSpesa.cs, fuori dal perimetro
- backend-expert BE5-5: fondato → corretto — come CF2-5
  verificato: risolto — wwwroot/css/app.css:3145-3146
- conformity CF1-6: fondato → corretto — commento fuori posto e righe vuote doppie dopo lo spostamento di .verde/.fioco
  verificato: risolto — Pages/Ricorrenti.razor.css:5-6
- backend-expert BE1-6: fondato → corretto — «entrata in verde» aveva due nomi (.verde e .riga-s .importo.entrata)
  verificato: risolto — Pages/Spese.razor:681
- backend-expert BE2-6: fondato → corretto — due commenti descrivevano il flusso di prima
  verificato: risolto — Pages/Spese.razor:308

Infondato riverificato a campione: CF5-3 (899.98px), confermato infondato sul CSS: `max-width: 899.98px` accanto a `min-width: 900px`.

FUORI SCOPE:
- BE1-1: la quota mensile è calcolata due volte, in SezioniRicorrenti e in un metodo privato di CalcoliRicorrenti (regola di calcolo, vietata).
- BH2-3: i fondi si leggono in sequenza, una lettura per fondo; lo schema è lo stesso di Budget, e cambiarlo tocca ExpenseRepository.
- CF1-5 / BE3-5 (TIPO: progetto): la regola «rimasto negativo / zero» esiste in tre copie (Budget, Ricorrenti, Home). Unificarla tocca Budget e Home.
- BE4-5: spostare Iniziale in CategorieSpesa.cs.

GATE: mcp__synapse__build root=G:\Sviluppo\Eton\.unita\16-registro-schede → build: succeeded — 0 errors, 4 warnings — 2.6s — root: G:/Sviluppo/Eton/.unita/16-registro-schede (i 4 warning sono NU1903 su Microsoft.Extensions.Validation 10.0.10, preesistenti)
GATE: mcp__synapse__test root=G:\Sviluppo\Eton\.unita\16-registro-schede → test: 0 failed, 608 passed, 0 skipped — 6.1s — root: G:/Sviluppo/Eton/.unita/16-registro-schede (test nuovi: 20 in CalcoliRegistroTests su raggruppamento per giorno, totali senza le spese dal fondo, ordine, giorni aperti di default, filtri e iniziale; 7 in SezioniRicorrentiTests)

SCOSTAMENTI:
- §7 (prova nel browser e ui-critic) alla sessione con l'utente, come dice il GATE del mandato. Il brief di live-testing ha queste cose da guardare:
  - la SPECIFICA-UI (docs/direzione-visiva-area-spese.md) e uno scenario tastiera per ciascuna di Spese, Ricorrenti e sotto-navigazione;
  - le righe NON VERIFICABILE del tracciato qui sopra, che in breve sono:
    - il dettaglio laterale da 900px: niente sfarfallio, chiusura con Esc e col pulsante, fuoco che torna sulla riga, padding-right della lista;
    - sotto 900px: z-index del dettaglio e dei popover, popover a bottom 76px sotto 600px, scorrimento orizzontale di riepilogo e pillole;
    - il velo dei popover, per capire se un clic sul chip aperto lo chiude e lo riapre;
    - role="status" sul conteggio dei filtri;
    - il contrasto di --testo-fioco (chip-conta, legenda, pill-rata, testo piccolo su --sfondo-alt);
    - la griglia delle ricorrenti a 2 colonne da 1100px, la barra delle rate a 2px, la spaziatura fra le sezioni;
    - il colore verde e fioco ora dalle classi comuni: totali dei giorni, entrate del registro e delle ricorrenti, testa delle sezioni;
    - Budget e fondi e Home uguali a prima dopo lo spostamento delle classi comuni.
- File fuori dall'elenco del perimetro: Services/CalcoliRegistro.cs e Services/SezioniRicorrenti.cs, nuovi. Servono ai test che il GATE chiede (raggruppamento per giorno e filtri): una pagina Razor non si testa da Eton.Tests. Non toccano le regole di calcolo esistenti, le riusano (CalcoliSpese.BilancioDi, CalcoliRicorrenti.Prossima).
- Tolte da app.css le regole `.sotto-nav` e `.sotto-nav a*`: la sotto-navigazione ora è a pillole nel suo CSS isolato.
- Shared/PannelloSpesa.razor non toccato: il dettaglio laterale è un componente nuovo (Shared/DettaglioSpesa), aperto dal registro.
- La navigazione principale non ha una voce «Tabella», quindi lì non c'era niente da rinominare. Il titolo interno della pagina della tabella («Spese in tabella») è rimasto, perché la vista tabella è fuori perimetro oltre al nome nella navigazione.
- L'icona d'avviso SVG scritta in linea in Budget e Home è rimasta: quelle pagine si toccano solo per lo spostamento delle classi. Il nuovo `Icona Nome="avviso"` lo usa solo Ricorrenti.
- Il workspace di Synapse non si carica per NU1903 (Microsoft.Extensions.Validation 10.0.10, preesistente): diagnostics e impact non sono affidabili, build e test sì.
- Nessuna domanda al capo, nessun messaggio da altri mittenti, nessun lavoro nuovo arrivato.
- La nota di memoria è scritta, ma Synapse segnala che G:\Sviluppo\Eton non è fra i `memory.trustedRepos`: su questa macchina non sarà richiamata da sola.
- giri: 7 brief, senza tetto GIRI MASSIMI.

DECISIONI DELL'UTENTE QUI: nessuna

DA RATIFICARE:
- Icona della categoria = la sua iniziale (un'emoji iniziale resta intera), in un cerchio. Il progetto non ha icone per categoria. Raccomandazione: tenerla. Si annulla cambiando `ico-cat` in un'icona generica.
- Il chip «Periodo» offre gli ultimi 24 mesi al posto delle frecce mese precedente / successivo. Raccomandazione: tenerlo. Si annulla con `quanti` in `MesiSceglibili`, o rimettendo le frecce.
- Dal registro sono tolti il confronto col mese scorso e le barre delle categorie: la guida li sostituisce con le tre schede in testa, e le categorie restano in «Budget e fondi». Raccomandazione: tenerlo così.
- Il filtro «Categoria» offre solo le categorie presenti nel mese scelto. Raccomandazione: tenerlo.
- Il dettaglio non modifica né elimina sul posto: ha un link «Modifica o elimina» alla pagina della spesa che esiste già, e chi non può intervenire legge la spiegazione dei permessi. Raccomandazione: tenerlo, salvo che l'utente voglia i pulsanti dentro la scheda.
- Le ricorrenti terminate stanno in una quinta sezione «Terminate», chiusa all'inizio. La guida ne nomina quattro. Raccomandazione: tenerla.
- I popover dei chip si chiudono con un velo trasparente, oltre che con Esc. Raccomandazione: tenerlo, salvo che il §7 trovi il difetto del clic sul chip aperto.
- Sotto 900px il dettaglio è un pannello dal basso non modale (aria-modal="false", il resto non diventa inerte), come da 900px. Raccomandazione: tenerlo, e rivederlo se lo scenario tastiera del §7 mostra il fuoco che esce dietro il pannello.

SEGNALAZIONI: nessuna

NOTE: richiudibile-legge-apertaallinizio-solo--3300941d

COMMIT: 9863906
