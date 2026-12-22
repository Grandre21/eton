UNITÀ: 62 — Dati e calcoli per entrate sulla carta, «Puoi ancora spendere» e obiettivi
CAPO: local_60dd27d5-940a-47dc-9bd1-5ab5e7cc403c (coordinatore di Eton)

OBIETTIVO: database e calcoli sono pronti per la Home nuova e per gli obiettivi, senza cambiare ancora nessuna schermata. Parole dell'utente
(2026-12-22, chat): «puoi avviare tutte le sessioni mancanti, ho bisogno di finire in fretta». Unisce la parte dati di due lavori: un'entrata
dice su quale carta arriva e ne alza il saldo; per ciò che si mette da parte si dice quanto serve ed entro quando.

COSA DEVE ESSERE VERO:
1. Il database accetta una carta su un'entrata e su una ricorrente di entrata, con lo stesso controllo di oggi per le spese (carta dello
   stesso spazio), e la rifiuta se la carta è alimentata da un fondo. Nessuna riga esistente viene cambiata: le entrate vecchie restano
   senza carta e senza effetto. «Nessuna carta» resta ammessa.
2. Un'entrata con carta ne alza il saldo in ogni calcolo che lo usa; senza carta non cambia niente. Non tocca spiccioli, limiti né totali
   delle spese. Una data prima del saldo iniziale resta esclusa, come oggi.
3. `agent_add_movement` accetta una carta su un'entrata solo se è indicata, senza sceglierne una da sé; la rifiuta se alimentata da un
   fondo. Permessi, doppioni, tetti (spesa 500 €, entrata 10.000 €), registro, `security definer`, `search_path`, grant e firma restano identici.
4. Ciò che si mette da parte ha due dati facoltativi, quanto serve ed entro quando, coi controlli sul valore e leggibili e modificabili da chi
   può già modificare quella carta. Se nel codice esiste già qualcosa di equivalente, si riusa e lo dici.
5. Un calcolo nuovo, in un file suo e tutto provato da test, dà la cifra «Puoi ancora spendere» fino a fine mese per lo spazio attivo e la
   sottrazione che la spiega: somma dei saldi di TUTTE le carte di pagamento attive dello spazio (le carte sono dello spazio, non di una persona),
   senza tessere né salvadanai; meno le spese fisse con carta in arrivo nel mese o scadute e non ancora scritte; meno gli spostamenti
   automatici in arrivo verso salvadanai e investimenti. I limiti non si tolgono, le entrate future non si aggiungono. Restituisce anche: le fisse
   senza carta («non contate»), se la cifra è sotto zero, la data del saldo controllato più vecchio, e il caso «nessuna carta». Fonte:
   `handoff/direzione-visiva/proposta-giro-2.md`, punto A del prototipo.
6. Un calcolo dà, per un obiettivo, quanto manca e quanto servirebbe al mese per arrivarci; niente cifra se manca la data o è passata.
7. Per chi usa l'app oggi non cambia niente di visibile, e l'app compilata con questo codice regge anche un giro di prova con i vincoli già
   tolti. Se un pannello di oggi manderebbe una carta su un'entrata contando sul fatto che il deposito dati la azzera, lascia
   quell'azzeramento e scrivi nel resoconto che cosa deve togliere la 63, punto per punto.
8. Due script di produzione rieseguibili senza danni in `docs/sql/`: `2026-12-22_entrate-su-carta_in_produzione-supabase.sql` e
   `2026-12-22_obiettivi-da-parte_in_produzione-supabase.sql`, uguali alle migration, prima riga con database e connessione come quelli in
   `storico/docs/sql/`. Il sito già pubblicato deve continuare a funzionare dopo gli script.

FATTI DI PARTENZA (da `tech-advisor`, da verificare): oggi i vincoli vietano la carta su un'entrata (`20261218000000_carte.sql`) e su una
ricorrente di entrata (`20261219200000_carta_ricorrenti.sql`), `Services/ExpenseRepository.cs` forza la carta a null e `Services/CalcoliCarte.cs` filtra
le entrate dal saldo. Per la 63, nel resoconto conferma o correggi: in `Shared/PannelloSpesa.razor` la domanda sugli spiccioli e «ultima
carta usata» non guardano il tipo; la carta proposta da un limite va saltata per le entrate; `Pages/SpesaEdit.razor` e `RicorrenteEdit.razor`
possono azzerare la carta di un'entrata quando si modifica.

Da uno `scout`: un obiettivo o una scadenza oggi non esistono; ciò che si mette da parte è una carta di tipo risparmio; le colonne nuove
vanno concesse una per una, o il client non le scrive; un esempio da seguire è la migration degli investimenti (`20261219600000`).

PERIMETRO: `supabase/migrations/` (file nuovi) · `docs/sql/` (file nuovi) · `Models/` · `Services/` di carte, spese, ricorrenti, passaggi e calcoli ·
`Eton.Tests/` (di preferenza file nuovi) · `handoff/35-api-agente/verifica-api-agente.sql` · `handoff/62-dati-entrate-obiettivi/`.
Un file fuori elenco che serve davvero va dichiarato in `SCOSTAMENTI`.
NON TOCCARE: ogni `.razor` e `.razor.css`, `wwwroot/`, `Shared/`, `Layout/`, `Program.cs`: li sta cambiando la 59 nella cartella principale, adesso.
Le migration esistenti, `storico/`, `docs/direzione-visiva*`, `handoff/PIANO.md`, `handoff/CODA.md`, `docs/sql/2026-12-14_chiave-assistente…` (non si
lancia né si consegna mai). Nessuna dipendenza. Nessuna lettura né scrittura di dati in produzione: gli script li lancia l'utente. Nessuna chiave vera.
CONTRATTI: nessuno in ingresso. In uscita, nel resoconto: firme pubbliche dei due calcoli e campi nuovi, che la 63, la 64 e la 65 useranno.
GUIDA: non serve, nessuna interfaccia.
STATO: nel tuo worktree, sul tuo branch, dal commit che contiene questo mandato: committi lì, solo i tuoi file. **Nessun push, nessuna unione
in main**: le fa il capo.

PROVA SUL DATABASE: Supabase locale con Docker, ora spento. Si accende SOLO con `Start-ScheduledTask -TaskName 'Avvia Docker (Eton)'`
(tool PowerShell), mai con `docker desktop start`. Non toccare i contenitori di altri progetti. Migration applicate senza azzerare il database. Lancia
ogni script di produzione due volte. A prove finite spegni il Supabase locale di Eton e poi Docker con `docker desktop stop`. Se un comando
è lento, dividilo.
GATE: `mcp__synapse__test` verde sul tuo worktree, e le verifiche SQL sul Supabase locale con zero KO.
BUDGET: 0,4 M tok_eq
RESOCONTO IN: `handoff/62-dati-entrate-obiettivi/resoconto.md` nel tuo worktree, committato; il testo di chiusura anche con SendMessage al CAPO.
PARTI COMUNI: prima di cominciare, e di nuovo dopo ogni compaction, leggi per intero con Read
C:\Users\Andre!\.claude\architettura-sessioni\cartella-unita.md. La sua sezione «Le parti comuni del
mandato» — la domanda al capo, il lavoro nuovo, la forma del resoconto — vale come scritta in
questo mandato, e non è facoltativa.
