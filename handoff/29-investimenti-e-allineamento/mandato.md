Sei la sessione Esecutore del progetto Eton. Lavori con l'utente presente.

UNITÀ: 29 — Investimenti per titolo, valore di mercato, allineamento guidato e promemoria dei 30 giorni
CAPO: local_60dd27d5-940a-47dc-9bd1-5ab5e7cc403c

OBIETTIVO: oggi una sezione «investimento» sa solo quanto ci è stato versato. L'utente ha quattro titoli dentro
Satispay (due fondi e due azioni): li vuole tenere separati, segnare quanto ci versa, e ogni tanto aggiornare a mano
quanto valgono per vedere guadagno o perdita. Vuole anche una procedura guidata che lo porti ad allineare tutto in una
volta (saldi delle carte, salvadanai, valori degli investimenti) e un promemoria quando sono passati 30 giorni
dall'ultimo allineamento. Parole dell'utente (2026-12-19, chat): «io direi di tenere traccia dei soldi che investo io e
io ogni tot allineo i guadagni totali di tutto, magari con una procedura guidata, quindi negli investimenti bisogna
differenziare le varie cose. e metterei un alert ogni 30 giorni dall'ultimo salvataggio che mi ricorda di allineare
tutte le cose che devo allineare».

COSA DEVE ESSERE VERO:
- Ogni titolo è una sezione «investimento» a sé, dentro la carta (si creano con «Nuova carta» come oggi: nessun codice
  nuovo per questo). La sezione distingue due cifre:
  - **versato**: quanto ci ha messo l'utente. È il saldo di oggi, fatto di trasferimenti. Non cambia per il mercato.
  - **valore**: quanto vale adesso, con la data in cui è stato segnato. Lo scrive l'utente. Non è un movimento e non
    tocca il saldo di nessuna carta.
  La scheda della sezione mostra versato, valore con la sua data, e guadagno in euro e in percentuale (verde se sopra,
  rosso se sotto). Senza valore segnato mostra solo il versato, come oggi.
- L'intestazione del gruppo «Investimenti» mostra i totali: versato, valore e guadagno. Un titolo senza valore conta
  il versato come valore, e lo dici con una nota piccola.
- Su una sezione investimento c'è un comando per segnare il valore («Aggiorna il valore», o il testo che scegli). È
  diverso da «Allinea saldo», che resta e corregge il versato.
- **Allineamento guidato**: un comando sulla pagina Carte e budget («Allinea tutto», o il testo che scegli) apre una
  procedura un passo per carta attiva dello spazio: carte di pagamento e salvadanai chiedono il saldo vero (stessa
  logica di «Allinea saldo»); gli investimenti chiedono il valore di oggi. Ogni passo mostra la cifra che Eton ha
  adesso. Si può saltare un passo, tornare indietro e uscire a metà: ciò che è stato confermato resta. Alla fine un
  riepilogo di cosa è cambiato.
- **Promemoria**: se sono passati 30 giorni o più dall'ultimo allineamento, la pagina Carte e budget e la Home mostrano
  un avviso in chiaro («Sono passati N giorni dall'ultimo allineamento») col comando che apre la procedura. L'ultimo
  allineamento è l'ultima volta che si è confermato almeno un passo della procedura guidata, o un «Allinea saldo» o un
  «Aggiorna il valore» singolo. Se nello spazio non c'è mai stato un allineamento, l'avviso non compare. Solo dentro
  l'app: niente notifiche push (fuori scope, scrivilo in `FUORI SCOPE`).
- Testi e aspetto seguono `docs/direzione-visiva-area-spese.md` e `docs/direzione-visiva.md`. Le scelte che fai vanno
  in `DA RATIFICARE`.

PERIMETRO: `Models/Card.cs` (o un modello nuovo per il valore), `Services/CarteRepository.cs`,
`Services/CalcoliCarte.cs` (guadagno e totali, in centesimi interi; giorni dall'ultimo allineamento),
`Shared/PannelloCarta.razor`, le schede delle carte e la pagina Carte e budget (cerca dove stanno), un componente nuovo
per la procedura guidata, la Home per l'avviso, `Services/LimitiCampi.cs` se serve · test in `Eton.Tests/` · una
migration nuova in `supabase/migrations/` (valore e data sulla sezione investimento, coi vincoli: valore solo su
`investimento`, non negativo; e quanto serve a sapere l'ultimo allineamento) ·
`docs/sql/2026-12-19_investimenti-valore_in_produzione-supabase.sql` (copia della migration, prima riga: database di
produzione, SQL Editor di Supabase, da lanciare PRIMA di pubblicare l'app nuova, con in testa il controllo dei
prerequisiti come nelle unità 25-28) · `handoff/29-investimenti-e-allineamento/`. Un file fuori elenco che serve
davvero va dichiarato in `SCOSTAMENTI`.
NON TOCCARE: `Services/CalcoliSpese.cs`, `Services/CalcoliBudget.cs`, `Services/CalcoliFondo.cs`, le migration già
esistenti, ciò che ha fatto l'unità 28 (spiccioli) salvo dove l'allineamento lo tocca per forza, `handoff/PIANO.md`,
`handoff/CODA.md`, `docs/sql/2026-12-14_chiave-assistente…`. Non scrivere nel database di produzione e non chiedere
all'utente di lanciare nulla: lo script lo consegna il coordinatore.

GATE: `mcp__synapse__test` verde (il numero di partenza è quello che lascia l'unità 28, più i nuovi: guadagno positivo,
negativo e zero; percentuale con versato zero, che non deve dividere per zero; totali con un titolo senza valore;
giorni dall'ultimo allineamento a 29, 30 e senza allineamenti). Sul Supabase locale: migration due volte, e uno script
di verifica coi rifiuti attesi (valore su una carta di pagamento, valore negativo, sezione di un altro spazio), anche
col ruolo dell'utente, tutte le righe «ok». Docker è acceso: **non spegnerlo e non riavviarlo** (segnalazione
`2026-12-19-docker-si-chiude-per-il-socket-dockerinference`); contenitore `supabase_db_Eton`. §7 alla sessione con
l'utente: l'app locale punta al Supabase di produzione, quindi niente prova nel browser che scriva dati; scrivi i punti
da provare in `SCOSTAMENTI` come NON VERIFICABILE.
RESOCONTO IN: G:\Sviluppo\Eton\handoff\29-investimenti-e-allineamento\resoconto.md
PARTI COMUNI: leggi per intero con Read C:\Users\Andre!\.claude\architettura-sessioni\cartella-unita.md, sezione «Le
parti comuni del mandato».

Chiudi chat e resoconto con `COMPLETATO <hash>` o `ASPETTA L'UTENTE: <cosa>`, e manda la stessa riga con SendMessage al
`CAPO:`.
