Sei la sessione Esecutore del progetto Eton. Lavori senza l'utente (/autonomo fino alle 03:00 del 2026-12-19): non gli parli; un dubbio che il mandato non scioglie va al capo (domanda al capo), una scelta reversibile la prendi tu e la scrivi in DA RATIFICARE.

UNITÀ: 21 — Schermo delle carte: una scheda col saldo di ogni carta

OBIETTIVO: richiesta dell'utente del 2026-12-18 in `handoff/PIANO.md`, DECISIONI: «io farei una visualizzazione a card
del saldo di ogni carta, la carta puo essere sia personale che dello spazio, se creata da uno spazio ogni persona la
muove singolarmente», e prima «gestire intanto il saldo della mia carta principale, e poi gestire quanto mi trasferisco
su ogni carta … mostrare all'utente le informazioni nel modo più semplificato e agevole possibile». Impianto: consenso
`handoff/consenso-2026-12-18/esito.md`, passo U2. Dati e calcoli li ha fatti l'unità 19 (CONTRATTI sotto): qui solo
interfaccia.
1. La pagina «Budget e fondi» (`Pages/Budget.razor`, rotta `/expenses/budgets`, che resta) diventa «Carte e budget»:
   in testa la sezione richiudibile «Carte», una scheda richiudibile per carta (i fondi compaiono come carte, dal
   servizio dell'unità 19) con nome, pillola «principale» sulla principale, saldo grande; aperta: ultimi movimenti con
   chi li ha fatti (in uno spazio condiviso, anche il totale per persona), «Trasferisci», «Segna una spesa con la
   carta», «Vedi tutte»; per la carta-fondo restano riporto, avvertenza sotto il 20% e «Importa da Satispay» come oggi.
   Sotto, la sezione dei budget com'è. La voce delle pillole, la barra laterale e il menu che dicono «Budget e fondi»
   dicono «Carte e budget».
2. «Nuova carta»: nome, spazio corrente, saldo iniziale con data, principale sì/no; rinomina, archivia, cambia la
   principale. Nessun campo per numeri di carta, IBAN o scadenze, né un testo che li chieda.
3. «Trasferisci»: da (principale preselezionata, o «da fuori») a carta, importo, data, nota; annullabile dal movimento.
4. Nel modulo «Segna una spesa» (`Shared/PannelloSpesa.razor`) e nella modifica (`Pages/SpesaEdit.razor`) il campo
   «Pagata da» diventa «Pagata con»: nessuna, una carta o un fondo, dallo stesso elenco unificato; il fondo scrive
   `fund_id` come oggi, la carta la colonna nuova. `SegnaSpesa.Apri` accetta la carta preselezionata.
5. Nel registro (`Pages/Spese.razor`) una riga sobria col saldo della carta principale accanto al riepilogo del periodo
   (nessuna pillola nuova), e le spese pagate con una carta mostrano la carta nella seconda riga («categoria · chi ·
   carta»); il dettaglio della spesa dice con quale carta è stata pagata.
6. Home: la scheda «Fondi» mostra le carte con lo stesso componente, se costa poco; altrimenti FUORI SCOPE col perché.
Regola del mese invariata (DECISIONI 2026-12-18, da ratificare): non toccare `CalcoliSpese`, `CalcoliBudget`; nessun
numero del riepilogo del mese o dei budget cambia per i dati che esistono già.

SPECIFICA-UI: `docs/direzione-visiva-area-spese.md` (vince per l'area spese), poi `docs/direzione-visiva.md`. La scheda di
una carta usa la «Scheda di budget o fondo» della guida (§2: intestazione-pulsante, numero grande mono 26px, aperta con
le ultime 3 righe e le azioni; una colonna, due da 1100px); i moduli usano il pannello della guida; il cambio di nome in
«Carte e budget» è una deviazione dalla guida decisa dal consenso: scrivila in DA RATIFICARE. Ogni valore nuovo che la
guida non dà va in DA RATIFICARE col perché.

PERIMETRO: `Pages/Budget.razor` (+ .css) · `Pages/Spese.razor` (+ .css) · `Pages/SpesaEdit.razor` · `Pages/Home.razor` solo
per la scheda «Fondi» · `Shared/PannelloSpesa.razor`, `Shared/SegnaSpesa.cs`, `Shared/DettaglioSpesa.razor`,
`Shared/RiepilogoPeriodo.razor`, `Shared/NavigazioneSpese.razor`, `Shared/Navigazione.razor` (solo l'etichetta),
componenti nuovi in `Shared/` (+ .css) · `wwwroot/css/app.css` solo classi nuove · `Services/CalcoliRegistro.cs` per la
carta nella riga · `Pages/SpeseTabella.razor` e `Services/ExpenseRepository.cs` solo per fondere le due `SalvaAsync` ·
`Services/LimitiCampi.cs` · i test · `.synapse/memory/` · `handoff/21-schermo-carte/`.
NON TOCCARE: `supabase/`, `Models/` e i servizi dell'unità 19 (se manca qualcosa è una domanda al capo),
`Services/CalcoliSpese.cs`, `Services/CalcoliBudget.cs`, `handoff/PIANO.md`, `handoff/CODA.md`. Nessuna dipendenza nuova.

CAPO: ETON COORD 01
CONTRATTI: dal resoconto dell'unità 19 (`handoff/19-carte/resoconto.md`, sezione CONTRATTI, firme reali con file e
riga: leggila per intera prima del primo brief). In breve: `Models/Card.cs`, `Models/CardTransfer.cs`, `Expense.CardId`;
`CalcoliCarte.Elenco(spazioId, DatiCarte, conArchiviate)` → `VoceCarta(Chiave, Carta, Fondo, Nome, Principale,
Archiviata, Saldo)`, `CalcoliCarte.Principale`, `CalcoliCarte.Movimenti` → `MovimentoCarta` (importo con segno, Chi),
`CalcoliCarte.PerPersona` → `TotalePersona`; `CarteRepository` (`LeggiDatiAsync`, `CreaAsync`, `RinominaAsync`,
`ArchiviaAsync`, `ScegliPrincipaleAsync`, `TrasferisciAsync`, `AnnullaTrasferimentoAsync`); `ExpenseRepository.CreaAsync(…,
fondo, carta = null)` e le due `SalvaAsync` (quella a 7 argomenti non tocca la carta, quella a 8 scrive fondo e carta).
Regole del database da rispettare nell'interfaccia: con una carta si pagano solo spese, non entrate; una carta-fondo non
si sceglie come carta di una spesa (si sceglie il fondo); carte archiviate, non cancellate; trasferimenti annullati, non
modificati; nome massimo 40 caratteri, nota 200.
Due voci lasciate dall'unità 19 entrano qui: fondere le due `SalvaAsync` passando la carta da `Pages/SpeseTabella.razor`
(righe 562 e 639 circa), e tradurre in `Services/LimitiCampi.cs` i vincoli `cards_name_lunghezza`, `cards_name_forma`,
`card_transfers_note_lunghezza` nei messaggi per l'utente.
STATO: main a 3a32d46 dopo l'unione delle unità 19 e 20 (test 626 su main). La migration delle carte NON è applicata
(Docker spento, `db_*` negati di notte): la pagina deve reggere una tabella che non esiste ancora — se la lettura
delle carte fallisce, la sezione Carte mostra i fondi come oggi e un avviso sobrio, senza rompere la pagina.
GATE: `mcp__synapse__build` e `mcp__synapse__test` verdi, nessun test esistente cambiato se non per l'etichetta
rinominata; il §7 nel browser lo fa il coordinatore con l'utente al rientro: nel resoconto scrivi cosa guardare, a 390
e 1280px. Non scrivere in nessun database. Non compilare in parallelo a un implementer: compila tu a fine giro.
BUDGET: 5 M tok_eq
RESOCONTO IN: G:\Sviluppo\Eton\.unita\21-schermo-carte\handoff\21-schermo-carte\resoconto.md
PARTI COMUNI: prima di cominciare, e di nuovo dopo ogni compaction, leggi per intero con Read
C:\Users\Andre!\.claude\architettura-sessioni\cartella-unita.md. La sua sezione «Le parti comuni del
mandato» — la domanda al capo, il lavoro nuovo, la forma del resoconto — vale come scritta in
questo mandato, e non è facoltativa.
