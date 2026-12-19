Sei la sessione Esecutore del progetto Eton. Lavori con l'utente presente.

UNITÀ: 28 — Gli spiccioli: arrotondamento di una spesa verso una sezione, su conferma
CAPO: local_60dd27d5-940a-47dc-9bd1-5ab5e7cc403c

OBIETTIVO: Satispay arrotonda ogni acquisto all'euro intero e investe la differenza nel fondo Bilanciato (un caffè da
1,10 € → 0,90 € investiti). Eton non lo sa, e il saldo di Satispay si scosta ogni mese. Parole dell'utente
(2026-12-19, chat): «direi di aprire subito il lavoro degli spiccioli, cosi quando segno una spesa sul budget di
satispay in automatico mi chiede se voglio segnare lo spicciolo nel fondo e al mio ok li mette li, mi sembra un lavoro
piccolo».

COSA DEVE ESSERE VERO:
- Una carta può avere un'impostazione «Spiccioli verso»: una sua sezione, oppure nessuna (il default). Si imposta da
  «Gestisci» della carta. Sulla Satispay dell'utente sarà la sezione «Investimenti»: lo imposta l'utente, o il
  coordinatore dall'app, a lavoro pubblicato.
- Quando si salva una spesa NUOVA pagata con una carta che ha «Spiccioli verso», e l'arrotondamento all'euro
  superiore dà più di zero (1,10 → 0,90; 2,00 → niente), dopo il salvataggio l'app chiede in chiaro se mettere quei
  centesimi nella sezione: per esempio «Metti 0,90 € di spiccioli in Investimenti?», con sì e no. Al sì registra un
  trasferimento carta → sezione con stesso giorno della spesa e nota «Spiccioli», che come ogni trasferimento non conta
  nel mese. Al no non fa niente.
- Vale da ogni punto in cui si segna una spesa con una carta: il pannello della spesa, «Segna una spesa con la
  carta» dalla scheda e il modulo della spesa. Cerca dove nasce una spesa nuova prima di decidere dove agganciare la
  domanda, e usa un posto solo.
- Modificare una spesa esistente non chiede niente, né sistema gli spiccioli già messi (DA RATIFICARE).
- Il trasferimento degli spiccioli passa dalle stesse regole dei trasferimenti di oggi: niente carta archiviata,
  niente fondo. Se fallisce, lo dice, e la spesa resta salvata.
- Testi e aspetto della domanda li scegli tu seguendo `docs/direzione-visiva-area-spese.md` e `docs/direzione-visiva.md`,
  e li scrivi in `DA RATIFICARE`.

PERIMETRO: `Models/Card.cs`, `Services/CarteRepository.cs`, `Services/CalcoliCarte.cs` (il calcolo dello spicciolo, in
centesimi interi), `Shared/PannelloCarta.razor` (l'impostazione), il punto in cui nasce una spesa nuova
(`Shared/PannelloSpesa.razor`, `Shared/SegnaSpesa.cs`, `Pages/SpesaEdit.razor` o quello che trovi), `Services/LimitiCampi.cs`
se serve · test in `Eton.Tests/` · una migration nuova in `supabase/migrations/` (la colonna della carta, col vincolo
che la sezione sia figlia della carta stessa e dello stesso spazio) ·
`docs/sql/2026-12-19_spiccioli_in_produzione-supabase.sql` (copia della migration, prima riga: database di produzione,
SQL Editor di Supabase, da lanciare PRIMA di pubblicare l'app nuova, con in testa il controllo dei prerequisiti come
nelle unità 25-27) · `handoff/28-spiccioli/`. Un file fuori elenco che serve davvero va dichiarato in `SCOSTAMENTI`.
NON TOCCARE: `Services/CalcoliSpese.cs`, `Services/CalcoliBudget.cs`, `Services/CalcoliFondo.cs`, le migration già
esistenti, `handoff/PIANO.md`, `handoff/CODA.md`, `docs/sql/2026-12-14_chiave-assistente…`. Non scrivere nel database di
produzione e non chiedere all'utente di lanciare nulla: lo script lo consegna il coordinatore.

GATE: `mcp__synapse__test` verde (oggi 696, più i nuovi: 1,10 → 0,90; 2,00 → niente; 0,01 → 0,99; 12,345 non esiste,
importi a due decimali; carta senza impostazione → niente domanda). Sul Supabase locale: migration due volte, e uno
script di verifica coi rifiuti attesi (sezione di un'altra carta, carta di un altro spazio, sezione archiviata), anche
col ruolo dell'utente, tutte le righe «ok». Docker è acceso: **non spegnerlo e non riavviarlo** (segnalazione
`2026-12-19-docker-si-chiude-per-il-socket-dockerinference`); contenitore `supabase_db_Eton`. §7 alla sessione con
l'utente: l'app locale punta al Supabase di produzione, quindi niente prova nel browser che scriva dati; scrivi i punti
da provare in `SCOSTAMENTI` come NON VERIFICABILE.
RESOCONTO IN: G:\Sviluppo\Eton\handoff\28-spiccioli\resoconto.md
PARTI COMUNI: leggi per intero con Read C:\Users\Andre!\.claude\architettura-sessioni\cartella-unita.md, sezione «Le
parti comuni del mandato».

Chiudi chat e resoconto con `COMPLETATO <hash>` o `ASPETTA L'UTENTE: <cosa>`, e manda la stessa riga con SendMessage al
`CAPO:`.
