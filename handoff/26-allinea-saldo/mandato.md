Sei la sessione Esecutore del progetto Eton. Lavori con l'utente presente.

UNITÀ: 26 — «Allinea saldo» di una carta o sezione, e soldi che escono verso fuori
CAPO: local_60dd27d5-940a-47dc-9bd1-5ab5e7cc403c

OBIETTIVO: quando il saldo che Eton mostra per una carta (o una sua sezione) non coincide con quello vero della banca o
dell'app — centesimi di arrotondamento, un prelievo, una commissione — l'utente scrive il saldo vero e Eton registra la
differenza come movimento di allineamento, così da lì in poi la carta torna giusta. Serve anche per la conversione
dello storico (unità 27), che porterà Satispay e Hype al saldo reale. Fonte: `handoff/PIANO.md`, DECISIONI e
PROSSIMA AZIONE del 2026-12-19, e `handoff/CODA.md`.

DECISIONI GIÀ PRESE:
- l'allineamento è un trasferimento da o verso «fuori»: se il saldo vero è più alto entra da fuori
  (`from_card_id` null, già possibile), se è più basso esce verso fuori. Oggi `card_transfers.to_card_id` è
  obbligatorio: la migration nuova lo rende facoltativo, con un vincolo che vieta un trasferimento senza nessuna delle
  due carte.
- come i trasferimenti, l'allineamento non conta nel mese né nei budget: è una correzione, non una spesa. Nessun cambio
  a `Services/CalcoliSpese.cs` né a `Services/CalcoliBudget.cs`.
- si fa dalla scheda della carta (e di una sezione), accanto a «Trasferisci»: l'utente scrive il saldo vero e la data,
  l'app mostra la differenza prima di salvare; differenza zero → non salva niente. Nota automatica riconoscibile
  (per esempio «Allineamento»), modificabile. Testi e posto esatto li scegli tu seguendo
  `docs/direzione-visiva-area-spese.md` e `docs/direzione-visiva.md`, e li scrivi in `DA RATIFICARE`.
- l'allineamento di una data passata deve dare il saldo giusto a quella data, con i calcoli di saldo che esistono
  (`CalcoliCarte.SaldoPrimaDi` e simili), e non sposta i saldi delle altre carte.
- i trasferimenti verso fuori devono funzionare ovunque oggi si legge `to_card_id` come sempre presente: saldo, elenco
  dei trasferimenti nella scheda, passaggi automatici (`CalcoliPassaggi`, che non devono mai generare verso fuori).
  Cerca ogni uso prima di cambiare il modello.
- nessun allineamento su una carta-fondo né su una carta archiviata (come oggi per i trasferimenti).

PERIMETRO: `Models/CardTransfer.cs`, `Services/CalcoliCarte.cs`, `Services/CarteRepository.cs`,
`Services/CalcoliPassaggi.cs` e `Services/PassaggiRepository.cs` solo dove leggono `to_card_id`, `Shared/SchedaCarta.razor(.css)`,
`Shared/PannelloTrasferimento.razor` o un pannello nuovo, `Pages/Budget.razor`, `Services/LimitiCampi.cs` se serve ·
test in `Eton.Tests/` · una migration nuova in `supabase/migrations/` ·
`docs/sql/2026-12-19_allinea-saldo_in_produzione-supabase.sql` (copia della migration, prima riga: database di
produzione, SQL Editor di Supabase; va lanciato dopo `2026-12-19_carta-ricorrenti`, con in testa il controllo dei
prerequisiti come quello dell'unità 25) · `handoff/26-allinea-saldo/`. Un file fuori elenco che serve davvero va
dichiarato in `SCOSTAMENTI`.
NON TOCCARE: `Services/CalcoliSpese.cs`, `Services/CalcoliBudget.cs`, `Services/CalcoliFondo.cs`, le migration già
esistenti, `handoff/PIANO.md`, `handoff/CODA.md`, `docs/sql/2026-12-14_chiave-assistente…`. Non scrivere nel database
di produzione e non chiedere all'utente di lanciare nulla: lo script lo consegna il coordinatore.

GATE: `mcp__synapse__test` verde (oggi 683, più i nuovi: saldo vero più alto, più basso, uguale → niente; allineamento
a una data passata che dà il saldo giusto a quella data e lascia invariate le altre carte; un trasferimento verso fuori
che il rabbocco dei passaggi automatici conta correttamente); la migration applicata due volte al Supabase locale
(Docker si accende con `docker desktop start` e si spegne a fine prova con `docker desktop stop`; contenitore
`supabase_db_Eton`) e uno script di verifica in `handoff/26-allinea-saldo/` coi rifiuti attesi (nessuna delle due
carte, carta di un altro spazio, carta archiviata, carta-fondo), anche col ruolo dell'utente, tutte le righe «ok». §7
alla sessione con l'utente: l'app locale punta al Supabase di produzione, quindi niente prova nel browser che scriva
dati; scrivi i punti da provare in `SCOSTAMENTI` come NON VERIFICABILE.
RESOCONTO IN: G:\Sviluppo\Eton\handoff\26-allinea-saldo\resoconto.md
PARTI COMUNI: leggi per intero con Read C:\Users\Andre!\.claude\architettura-sessioni\cartella-unita.md, sezione «Le
parti comuni del mandato».

Chiudi chat e resoconto con `COMPLETATO <hash>` o `ASPETTA L'UTENTE: <cosa>`, e manda la stessa riga con SendMessage al
`CAPO:`.
