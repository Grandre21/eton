# Il modello di prodotto di Eton — decomposizione e sequenza

Scritto il **10 settembre 2026**, da una conversazione fra l'utente e l'esecutore, con due
consulti di `tech-advisor` (Fable) verificati contro il codice e la documentazione.

**Cos'è questo documento.** Non è la specifica di una funzionalità: è la **decomposizione** di
un cambio di modello di prodotto in fasi indipendenti, ognuna delle quali diventerà una
sessione a sé con la propria specifica e il proprio piano. Chi lo legge non ha bisogno della
conversazione da cui nasce.

**Cosa non è.** Non autorizza nessuna implementazione. Ogni fase passa dal proprio ciclo
`brainstorming → spec → piano → implementazione`.

---

## 1. Da dove nasce

Appunti dell'utente, **verbatim**, 9 settembre 2026:

> «Passare da servizi pre impostati a gestore di servizio quality of Life tramite un market
> Place su cui basiamo il nostro modello di business, ragioniamoci assieme, l'idea sarebbe
> quella di offrire tools free e tools sotto abbonamento e permettere agli utenti di creare il
> proprio tool dando api o roba simile, ancora non ho un idea chiara»
>
> «Passare da app mobile a app + sito.+ App desktop per Windows / altri sistemi operativi,
> ragioniamoci»
>
> «Pensavo di aprire un crowfunding e metterlo nel sito, così se qualcuno volesse donare»

### Le decisioni prese dall'utente in conversazione

**9 settembre 2026:**

1. **Si fanno tutti e tre gli stadi** — catalogo con paywall, piattaforma, marketplace vero —
   in sequenza. Non sono alternative.
2. **Un «tool» creato da un utente deve arrivare a pescare dati da API esterne.** Non deve
   arrivare a eseguire codice scritto dall'utente.

**10 settembre 2026:**

3. **Le spese si fanno, non si archiviano**, e con una direzione dichiarata: *«uno stile più
   tabellare e che ti permetta di gestire in modo molto puntuale le tue spese, non solo un tool
   da app scema»*. V. fase 2.
4. **L'applicazione non deve funzionare offline.** Cade il vincolo di `README.md:157`, e con
   esso l'ostacolo alle immagini remote. V. §3.6.
5. **La piattaforma di donazione resta da scegliere**: l'utente la approfondisce. V. §6.

---

## 2. Tre fatti che riducono il lavoro, verificati

### 2.1 Il punto «app + sito + desktop» descrive lo stato presente

`wwwroot/manifest.webmanifest` ha `display: standalone`, `id`, `scope` e icone maskable.
Installata da Edge o Chrome, Eton **è già** un'applicazione desktop con finestra propria e voce
nel menu Start, su Windows, macOS e Linux. Non è mai esistita un'app mobile separata: è sempre
stata una PWA.

**Nessun wrapper va costruito** — non MAUI (già escluso da `2026-08-11-eton-design.md` §2.1),
non Electron, non Tauri. Le ragioni della spec valgono identiche per tutti: Google blocca OAuth
nelle WebView incorporate, quindi l'autenticazione andrebbe rifatta con browser di sistema,
schema personalizzato e PKCE; più firma del codice, canale di aggiornamento da costruire, CI per
sistema operativo, e una seconda distribuzione da tenere allineata a una PWA che si aggiorna da
sola.

Resta possibile, quando esista un motivo di marketing e non prima: **PWABuilder → MSIX** per
il Microsoft Store, mezza giornata, stessa categoria della TWA già prevista dalla spec.

### 2.2 Il marketplace gratuito non parte da zero

`Models/CampoDefinizione.cs` definisce già campi con `key/label/type/options/order` e cinque
tipi; `supabase/migrations/20260812120000_collections.sql` li salva come `fields` jsonb con i
vincoli. **Un utente di Eton configura già la struttura dei propri dati.** «Installare un tool»,
al primo gradino, significa *copiare un jsonb*.

### 2.3 L'API pubblica esiste di fatto, ma non è usabile com'è

PostgREST è raggiungibile con la chiave `anon`, che è pubblica per costruzione, e la RLS non
distingue uno script dall'interfaccia. **Sul dato, l'API c'è.** Sull'accesso, no:

- La sessione vive in `localStorage["eton.session"]` (`Services/BrowserSessionHandler.cs:19`).
- `supabase/config.toml:171-174` ha `enable_refresh_token_rotation = true` con
  `refresh_token_reuse_interval = 10`. Usare quel token da uno script fuori dalla finestra di
  10 secondi fa considerare **l'intera sessione revocata**, ed Eton reagisce con un logout
  (`Services/SupabaseService.cs:279-282`).
- Uno script può fare **il proprio** login PKCE con redirect su `localhost` e ottenere una
  sessione sua. Il risultato è un bearer con **tutti i poteri dell'account, senza permessi
  ristretti e senza pannello di revoca**.

La forma corretta è già presente e disattivata in `supabase/config.toml:366-372`: il **server
OAuth 2.1** di Supabase Auth emette token con claim `client_id`, e una policy può negare le
scritture ai client di terzi con `auth.jwt()->>'client_id'`. È in beta pubblica e la
documentazione ne sconsiglia l'uso in produzione.

**Conseguenza per il piano:** l'API pubblica è *vera di fatto, non da promettere*. Si dichiara
quando il server OAuth esce di beta **e** qualcuno la chiede. Nota di prodotto: mette i tool
*fuori* da Eton, mentre il marketplace li vuole *dentro*.

---

## 3. Le regole che vincolano tutte le fasi

### 3.1 Il confine di sicurezza non cambia

`README.md` punto 2: la RLS è l'unico confine, perché qualunque controllo scritto in C# è
aggirabile interrogando PostgREST a mano. **Vale identico per il paywall.** Un gate «questo
tool è per abbonati» scritto nell'interfaccia non è un gate.

Il disegno che regge:

- Tabella `subscriptions`, `GRANT SELECT` ad `authenticated` **solo sulla propria riga**.
  Nessun `GRANT INSERT`, nessun `GRANT UPDATE`.
- La scrive esclusivamente una Edge Function col `service_role`, su webhook Stripe.
- Le policy dei contenuti a pagamento chiamano una funzione `stable security definer`
  `has_plan()`, come oggi chiamano `is_space_member`.

È il modello che il README già dichiara — *la RLS filtra, il GRANT concede* — applicato a un
dominio nuovo.

### 3.2 Si pesca alla scrittura, mai alla vista

**La regola di progetto più importante di tutto il documento.** Un tool che legge da un'API
esterna chiama quando **l'autore aggiunge o modifica l'elemento**; il risultato si salva dentro
l'elemento; chi guarda legge dal database.

Tre conseguenze, tutte gratuite:

- **L'elemento è la cache.** Non serve progettare un livello di caching.
- **La quota la paga chi scrive.** Il rischio «un membro dello spazio esaurisce la quota
  guardando la stessa pagina» non va difeso: non esiste per costruzione.
- **Il costo è prevedibile:** cresce col numero di elementi creati, non col traffico.

L'alternativa — pescare quando qualcuno apre la pagina — produce un sistema da difendere da
ogni suo utente.

*Limite noto:* la regola vale per identificatori stabili (un ISBN dà sempre lo stesso libro).
Per dati che cambiano nel tempo — meteo, cambi valuta — non basta, e il conteggio per utente
torna al centro. Se il catalogo si orienta lì, questa sezione va riaperta.

### 3.3 Il proxy generico non si fa

«L'utente incolla l'URL e la chiave dell'API che vuole» è escluso, e non per difficoltà di
scrittura. Le difese contro SSRF si scrivono tutte — solo `https`, risoluzione DNS preventiva
con rifiuto di loopback/RFC1918/link-local/CGNAT/ULA/IPv4-mappati, `redirect: "manual"` con
rivalidazione a ogni salto, mai inoltrare la chiave al dominio di destinazione, tetto su
dimensione e timeout, allowlist di header — ma resta un buco: **il `fetch` di Deno non permette
di fissare l'IP già verificato**, quindi la finestra fra controllo e connessione (DNS
rebinding) resta aperta. Ogni servizio che fa proxy generico presidia quella finestra con una
squadra.

E c'è la parte non tecnica: un utente affiderebbe una chiave che **addebita sul suo conto** a un
progetto di una persona sola, senza capacità di risposta a un incidente.

**La forma ammessa è una sola:** «porta la tua chiave» **limitata a un fornitore già presente
nel catalogo** (fase 8). Toglie il costo di quota senza aprire lo spazio degli URL.

### 3.4 Il crowdfunding resta donazione pura

Piattaforma esterna con link. **Non Kickstarter**, che è crowdfunding *reward-based*, cioè una
prevendita, cioè attività commerciale.

**La trappola da evitare è una e precisa: «dona per sbloccare X».** Trasforma la donazione in
una vendita e fa collassare la fase 1 dentro la fase 7. Nessuna contropartita, nessun
collegamento fra chi dona e cosa vede nell'app.

*Sul fisco: nessuno degli autori di questo documento è un fiscalista.* Le liberalità senza
contropartita ricevute da persona fisica non sono reddito; se diventano abituali e legate
all'uso del software assomigliano a corrispettivi. Prima che superino la cifra da tasca, un
commercialista.

### 3.5 Le formule non si valutano con `eval`

Una formula scritta da un membro gira nel browser degli **altri** membri dello spazio. Un
mini-linguaggio senza rete e senza accesso alla pagina è sicuro per costruzione; un `eval` è
XSS persistente su chi condivide lo spazio.

### 3.6 Gli asset remoti sono ammessi — l'app non deve funzionare offline

**Decisione dell'utente, 10 settembre 2026.** Cade il vincolo di `README.md:157`: *«Nessun
asset remoto. Niente CDN, niente `@import`, niente immagini o font caricati da altri domini:
l'applicazione deve funzionare offline una volta installata.»*

Cosa cambia e cosa no:

- **Le immagini da API esterne sono ammesse** (copertine di libri, locandine). La decisione
  aperta n. 2 è chiusa: si mostrano dal dominio del fornitore, senza copiarle in Storage.
- **Il `README.md` va riscritto**, non lasciato in contraddizione. Chi lo lascia com'è produce
  un documento che vieta ciò che il codice fa, ed è il modo in cui una regola muore restando
  scritta. Va fatto nella prima fase che tocca un asset remoto, non prima e non dopo.
- **Il service worker resta.** Serve all'installabilità e al banner «è disponibile una versione
  nuova», che è già in produzione. Quello che cade è la *promessa* offline, e con essa
  l'obbligo di elencare ogni asset in `offlineAssetsInclude`. Il trattamento esatto del file è
  un compito della fase che lo tocca, non una decisione di questo documento.
- **Font e CSS: nessun motivo di cambiare.** I font serviti da noi restano serviti da noi. Il
  permesso di caricare da fuori non è un invito a farlo: ogni dominio in più è una dipendenza
  in più e un fornitore che può sparire.

**La conseguenza da non perdere di vista.** Un `<img>` verso il dominio di un terzo manda a
quel terzo l'**indirizzo IP e il referer di chi guarda**, a ogni visualizzazione. La regola
del §3.2 — si pesca alla scrittura — protegge la *quota* dell'API, non la privacy di chi
guarda: il dato di testo arriva dal database, ma l'immagine no. Non è un motivo per rovesciare
la decisione, è un fatto che va detto agli utenti nella dichiarazione della fase 5.4, e che
rende l'immagine diversa dal testo nel trattamento.

---

## 4. La sequenza

⚠️ **Dal 12 novembre 2026 la sequenza in vigore è quella del §6, «Revisione del 12 novembre 2026»**: Eton
è un registro, la fase 1 è assorbita dalla soglia del rilascio, le fasi 5 e 8 sono facoltative, la fase 9
è al §7. Le fasi qui sotto restano come descrizione tecnica di ciascun pezzo.

Ogni fase è **una sessione**. Le stime sono ordini di grandezza, non impegni.

### Fase 0 — Chiudere il ciclo aperto · *giorni*

Preesistente a questo documento, e va finita prima di aprire qualunque altra cosa.

| | |
|---|---|
| 0.1 | **Giro D del collaudo** — brief pronto in `handoff/17-collaudo/D-brief.md`, non va riscritto. Richiede il server avviato dal capo e i PID annotati in `handoff/server.md` |
| 0.2 | **Sessione di chiusura** — prompt già scritto in `handoff/CHIUSURA.md`. Prima di aprirla si riempie il campo `ESITO DEL COLLAUDO` con la riga del giro D |
| 0.3 | **Fermare il server di sviluppo** a giro chiuso — entrambi i PID di `handoff/server.md`, e verificare che la 5000 sia tornata libera |

### Fase 1 — La vetrina e le donazioni · *1-2 giorni · nessun codice di Eton toccato*

| | |
|---|---|
| 1.1 | Una **pagina statica separata**: repo proprio o dominio proprio, `index.html` che riusa i valori di `app.css`, con link all'app |
| 1.2 | **Piattaforma di donazione** scelta dall'utente (Ko-fi, GitHub Sponsors, Buy Me a Coffee sono tecnicamente equivalenti — il criterio è dove sta il pubblico) |

**Perché fuori dal WASM.** `Pages/Benvenuto.razor` esiste ed è la vetrina attuale, ma si disegna
solo *dopo* il download del runtime .NET (`wwwroot/index.html:63` mostra «Caricamento…») ed è
invisibile ai motori di ricerca: Blazor WebAssembly standalone non prerenderizza. Per una pagina
che deve essere condivisa, indicizzata e aprirsi in un secondo su un telefono è il veicolo
sbagliato. Far prerenderizzare la vetrina WASM sarebbe invece un progetto.

**Perché prima.** Eton ha già qualcosa da mostrare — note, collezioni, recensioni, spazi
condivisi, collaudati. La vetrina non promette il marketplace: presenta il prodotto che esiste.
È anche lo strumento di misura: se non entra nessuno, l'abbonamento non ha mercato e si scopre
a costo zero. Si aggiorna in un'ora quando la fase 2 consegna.

**Nessun obbligo nuovo:** donazione pura, persona fisica, §3.4.

### Fase 2 — Le spese diventano uno strumento serio · *settimane*

Direzione dell'utente, 10 settembre, **verbatim**: *«uno stile più tabellare e che ti permetta
di gestire in modo molto puntuale le tue spese, non solo un tool da app scema»*.

**Questa direzione era già stata decisa e scritta il 3 settembre**, e il documento che la
registra è `docs/superpowers/specs/2026-09-03-spese-ricorrenti-design.md`, che si apre così:
*«È il primo dei tre lavori in cui è stata decomposta la richiesta "gestione spese più
completa": ricorrenti, poi vista tabellare, poi analisi.»* Non serve riaprire la
decomposizione: serve eseguirla.

| | | Stato |
|---|---|---|
| 2.1 | **Spese ricorrenti** | Design e piano da **sei task** già scritti e approvati (`2026-09-03-spese-ricorrenti-design.md`, `plans/2026-09-03-spese-ricorrenti.md`). Pronto a partire |
| 2.2 | **Vista tabellare** | Da progettare — è il cuore della direzione «puntuale, non da app scema» |
| 2.3 | **Analisi** | Da progettare — dal 19 ottobre 2026 comprende rate, entrate e bilancio (v. §6, «Richieste del 19 ottobre») |
| 2.4 | **Budget mensili e residui dati** | Aggiunta il 24 ottobre 2026, prima della 2.1-bis (v. §6, «Richiesta e piano del 24 ottobre») |

**Perché le ricorrenti vengono per prime, e non la tabella che l'utente ha nominato.** Il
motivo è scritto al §2 di quel design ed è tecnico, non di preferenza: le ricorrenti sono
**l'unico dei tre lavori che tocca lo schema**, e in questo progetto le migrazioni si applicano
a mano in produzione. La forma della riga — `recurring_id`, e la distinzione fra «registrata» e
«prevista» — la decide quel lavoro. Costruire la vista tabellare prima significherebbe rifarne
le righe dopo.

Il criterio portante, già deciso: **il passato si materializza, il futuro si calcola.** Un mese
trascorso è un fatto e sta su disco; un mese a venire è una previsione e resta una regola.

**Perché questa fase sta qui, prima del marketplace.** Sotto il nuovo modello le spese non sono
«un servizio pre-impostato» da smantellare: sono il **tool di punta**, l'esempio di cosa un tool
di Eton può essere quando è fatto sul serio. È anche l'unico lavoro del piano che è già
progettato e pianificato: tutte le fasi successive devono ancora passare dal proprio
`brainstorming → spec → piano`.

### Fase 2.1-bis — Il mandato UI/UX · *settimane · collocata il 19 settembre 2026*

⚠️ **Dal 22 settembre 2026 si apre dopo la 2.2**, non prima: v. decisione 4-bis del §6. Il testo
qui sotto descrive la collocazione originale.

Si apre **dopo la 2.1 e prima della 2.2**, per la decisione 4 del §6, dove stanno le tre ragioni
per esteso. Non ha ancora né spec né piano: passa dal proprio `brainstorming → spec → piano` come
ogni altra fase che non sia la 2.1.

| | |
|---|---|
| 2.1-bis.1 | La direzione SLY tradotta in decisioni: token, tipografia, luce additiva su nero pieno — non neon |
| 2.1-bis.2 | Il sistema applicato alle schermate che esistono, `wwwroot/css/app.css` incluso |
| 2.1-bis.3 | La **2.2** si disegna dentro il sistema nuovo, non prima di esso e non restilizzata dopo |

**Il vincolo che regge anche se la sequenza cambia:** prima della fase 3. La fase 3 costruisce il
catalogo dei template e moltiplica le schermate; un mandato estetico che arriva dopo lavora su un
numero di schermate molto maggiore.

### Fase 3 — I tool gratuiti: template condivisibili · *giorni-settimane · nessun server*

**Questo è il marketplace v1.** I tool gratuiti *sono* i template pubblici.

| | |
|---|---|
| 3.1 | Tabella `templates` (nome, icona, descrizione, `fields` jsonb, pubblico/privato, autore), con RLS e privilegi di colonna secondo il modello esistente |
| 3.2 | **Pubblicare** una collezione come template |
| 3.3 | **Installare** un template nel proprio spazio — copiare il jsonb |
| 3.4 | Il **catalogo** dentro l'app |
| 3.5 | Aggiornare la vetrina della fase 1: adesso mostra invece di promettere |

**Il primo template del catalogo è già scritto:** le spese della fase 2, che diventano l'esempio
di riferimento di cosa un tool può essere.

### Fase 3-bis — Il companion AI in sola lettura · *aggiunta il 22 settembre 2026 · bloccata da una condizione esterna*

Chiesta dall'utente il 22 settembre, verbatim: *«implementerei anche la possibilità di connettere una
propria ai a eton in generale che possa leggere i propri dati soltanto, cosi da avere il tuo companion
sempre pronto»*. È l'«API pubblica dichiarata» del §7, la cui condizione era *che qualcuno la chieda*.

**Non è la fase 8**: quella porta dati **dentro** Eton da fornitori esterni; questa li porta **fuori**,
verso l'AI dell'utente. Direzione e rischio opposti.

**Perché dopo la fase 3**: i template rendono i dati jsonb auto-descritti, cioè leggibili da un modello
senza conoscere Eton.

**La forma che regge**: server OAuth 2.1 di Supabase, con la sola lettura imposta **nel database** (ogni
policy di scrittura rifiuta i token emessi a un client esterno), più un server MCP senza logica di
autorizzazione propria. Scartati: il token di sessione dell'app (poteri pieni, §2.3) e una chiave
dedicata fatta in casa (un secondo sistema di autenticazione).

**Due condizioni prima di aprirla**: (1) il server OAuth di Supabase fuori dalla beta — il 20 settembre
2026 la issue `supabase/auth#2820` mostrava che i connettori MCP reali non completano il collegamento;
(2) una regola per gli spazi condivisi, dove l'AI di un membro leggerebbe i dati degli altri: limite
allo spazio personale, oppure una dichiarazione di trasferimento come quella della fase 5.

Il dettaglio sta nel §9 di `2026-09-22-spese-tabella-design.md`.

### Fase 4 — I tool che calcolano: campi formula · *settimane · nessun server*

| | |
|---|---|
| 4.1 | Un **mini-linguaggio senza I/O**, scritto da noi, senza rete e senza accesso alla pagina (§3.5) |
| 4.2 | Un tipo `formula` in `CampoDefinizione`, con la sua migrazione e i suoi vincoli |
| 4.3 | Valutazione nel browser, con gli errori resi come dice il progetto (mai un messaggio grezzo a schermo) |

### Fase 5 — Il primo tool con dati esterni, **gratis con un tetto** · *settimane*

Un solo fornitore, dall'inizio alla fine. **Nessun pagamento in questa fase:** il tool è
gratuito fino a un tetto basso di chiamate.

| | |
|---|---|
| 5.1 | La regola del §3.2 scritta nel codice: si pesca alla scrittura |
| 5.2 | Edge Function adattatore — la prima del progetto, oggi `supabase/functions/` non esiste. Verifica il JWT, prende `sub`, e **prima** della chiamata esterna esegue un `update contatori set n = n+1 where user_id = $1 and n < limite returning n` — atomico, nella stessa invocazione. Inaggirabile perché la chiave del fornitore esiste solo nei secret della funzione |
| 5.3 | Cache in uno **schema non esposto**, letta e scritta solo dal `service_role`. La domanda sulla RLS non nasce: nessun ruolo client la raggiunge |
| 5.4 | **La dichiarazione di trasferimento**: il tool dichiara «questo campo viene inviato a X», e lo spazio deve poterlo vedere. Le immagini remote vanno dichiarate qui, per il motivo del §3.6 |
| 5.5 | **Riscrivere `README.md:157`**, che oggi vieta gli asset remoti (§3.6). Questa è la fase che li introduce: lasciare il vincolo scritto significherebbe pubblicare un documento che vieta ciò che il codice fa |

**Tetto anche per spazio, non solo per utente:** account Google multipli sono gratuiti.

**Sul costo:** le API candidate (Open Library, Open-Meteo, TMDB non commerciale, cambi valuta)
sono gratuite o a quota. **Il costo vero è mantenere gli adattatori e stare dentro i termini
d'uso di ognuno.** I tool con dati esterni si vendono perché valgono, non perché costano.

**Perché questa fase viene prima del pagamento, e non dopo.** Il contatore per utente è il
paywall, spento. Quando la fase 7 arriverà, non dovrà costruire un gate: dovrà solo far
dipendere un `limite` già esistente da `has_plan()`. E soprattutto: **il tetto misura**. Se
nessuno lo raggiunge, non c'è niente da vendere, e lo si sa prima di aver aperto una partita
IVA. Costruire Stripe prima di questa fase è la trappola nominata da `tech-advisor` — il
problema tecnico meglio specificato e più divertente, affrontato senza sapere cosa si vende.

### Fase 6 — Le decisioni che precedono il denaro · *nessun codice*

Nessuna riga di codice, e **niente della fase 7 può partire prima**. Si apre solo se il tetto
della fase 5 viene raggiunto da qualcuno.

| | |
|---|---|
| 6.1 | **Partita IVA** — vendere un servizio in modo continuativo è attività d'impresa. Forma e regime: commercialista |
| 6.2 | **Supabase Pro** — il piano free **mette in pausa il progetto dopo una settimana di inattività**. Un prodotto a pagamento non ci sta sopra. È la prima voce di spesa, prima delle commissioni |
| 6.3 | **Play Store: pubblicare o no** — dal 30 giugno 2026 Google applica il **10% di service fee anche sugli abbonamenti pagati sul web** quando l'app è pubblicata. Va deciso **prima** di scrivere il webhook, non dopo |
| 6.4 | **La linea gratis / a pagamento**, confermata sui numeri veri della fase 5 — v. §5 |

### Fase 7 — L'abbonamento: alzare il tetto · *settimane*

| | |
|---|---|
| 7.1 | Tabella `subscriptions` con i privilegi del §3.1 e la funzione `has_plan()` |
| 7.2 | Edge Function `stripe-webhook`: `verify_jwt = false` in `config.toml`, firma verificata con `constructEventAsync`, segreti `STRIPE_API_KEY` e `STRIPE_WEBHOOK_SIGNING_SECRET`. Gestisce `checkout.session.completed` e `customer.subscription.updated/deleted` |
| 7.3 | **Stripe Payment Link statico** con `?client_reference_id=<auth.uid()>` — il valore torna nel webhook. Zero codice per creare sessioni di pagamento |
| 7.4 | Il `limite` della fase 5.2 diventa funzione di `has_plan()`. Le altre policy a pagamento chiamano la stessa funzione |
| 7.5 | Lo stato dell'abbonamento nell'interfaccia, e il portale clienti Stripe come link |

**Cosa non regge, ed è già stato scartato:** qualunque controllo in C#; il piano dentro il JWT
via Custom Access Token Hook (utile solo come cache, e il webhook serve lo stesso);
`stripe_fdw` dentro una policy (una chiamata API per riga).

### Fase 8 — Allargare il catalogo, e «porta la tua chiave» · *settimane*

| | |
|---|---|
| 8.1 | Secondo e terzo adattatore. Ogni fornitore è un adattatore da mantenere |
| 8.2 | **«Porta la tua chiave»**, limitata ai fornitori del catalogo (§3.3). Custodia in **Supabase Vault**, letto solo con `service_role`, revocato ad `anon` e `authenticated`. Vault è un deposito **di progetto, non per utente**: garantire che la funzione decifri solo il segreto del chiamante è responsabilità del codice, e un errore lì espone la chiave di un utente a un altro |

### Fase 9 — Il marketplace vero · *mesi · solo se le fasi 3-8 hanno prodotto creatori*

Gli utenti vendono i propri tool ad altri utenti. **Non è un incremento delle fasi precedenti:
è un cambio di natura.** Nel momento in cui il denaro passa *attraverso* di te per arrivare a
qualcun altro, smetti di vendere un servizio e diventi un intermediario di pagamento: Stripe
Connect, payout, rimborsi per conto di terzi, moderazione dei contenuti che vendi, fiscalità di
persone che non sei tu.

**La condizione per aprirla non è tecnica:** che esistano utenti che pubblicano template e
utenti che li installano, in numero tale da rendere sensato che qualcuno li paghi.

---

### Il debito visivo, misurato — e il vincolo su dove cade

Il 10 settembre `ui-critic` ha prodotto **cinque rilievi**, ognuno con il valore letto dal DOM e
la misura attesa dopo il fix. Stanno in
**`docs/superpowers/specs/2026-09-10-rilievi-ui-critic.md`**, e sono tutti **preesistenti e fuori
dal perimetro** del lavoro dei sedici rilievi: nessuno dei sedici li nominava.

Non sono una fase, perché non sono un progetto: sono debito con un numero. Ma hanno un **vincolo
di collocazione**, e non è una preferenza:

> **Due dei cinque si correggono in un punto solo e valgono per tutta l'applicazione** — il token
> `--testo-fioco` (contrasto di ogni micro-etichetta) e il pavimento di tocco a 48px. Correggerli
> **prima della fase 3** significa che ogni schermata nuova del catalogo li eredita già giusti.
> Correggerli dopo significa toccare anche le schermate nuove.

Il rilievo più urgente è il secondo — l'icona di «Profilo» disegnata a cavallo del selettore di
spazio su ogni schermata larga, 9px di sovrapposizione — e ha la particolarità che **la
correzione proposta dall'agente è sbagliata**: nasconderebbe l'etichetta con `display: none`,
togliendo al link il suo unico nome accessibile. Il file spiega qual è il fix giusto, che il
progetto già possiede.

**Collocati il 19 settembre 2026.** Tutti e cinque entrano nel goal aperto quel giorno —
*«vorrei chiudere tutti i punti rimanenti in questa sessione»* — insieme alle altre tredici voci
del `FUORI SCOPE` della chiusura precedente. Il vincolo «i due globali prima della fase 3» è
quindi soddisfatto con un margine ampio, e la fase 2.1 non li trova più davanti a sé: cadono
prima, e `Pages/Spese.razor` e `Pages/Home.razor` — che il task 4 della 2.1 modifica — non si
contendono più con loro.

## 5. La linea gratis / a pagamento

⚠️ **Superata il 12 novembre 2026** dalla linea del §6, «Revisione del 12 novembre 2026»: il registro è
gratis per intero, a pagamento vanno allegati e spazi condivisi oltre una soglia. Il testo qui sotto resta
come storia; il criterio «la percezione, non il costo» e il gate nel database restano in vigore.

Proposta, da confermare alla fase 6.4 sui numeri veri raccolti nella fase 5:

| Gratis | A pagamento |
|---|---|
| Struttura: template pubblici, installazione, catalogo | **Le chiamate esterne oltre il tetto gratuito** |
| Calcoli: campi formula | Eventualmente: allegati e spazio |
| **I tool con dati esterni, fino al tetto** | |
| Tutto ciò che esiste oggi | |

**La categoria «tool con dati esterni» non è a pagamento: lo è il suo consumo oltre una
soglia.** La differenza non è cosmetica — un utente che non ha mai raggiunto il tetto usa il
prodotto completo, e chi paga sa esattamente per cosa. Il tetto esiste già dalla fase 5.2:
l'abbonamento non aggiunge un cancello, sposta un numero.

**Il criterio è la percezione, non il costo.** Un utente capisce di pagare per qualcosa che
consuma; un paywall su funzioni che non costano nulla si sente arbitrario — e, dato il §3.1,
va comunque difeso nel database, non nell'interfaccia.

---

## 6. Decisioni

### Chiuse il 10 settembre 2026

**1 — Le spese ricorrenti: si fanno.** Non si archiviano e non si rinviano. Sono la **fase 2**,
e la direzione dell'utente — *«più tabellare, gestione molto puntuale, non un tool da app
scema»* — coincide con la decomposizione già approvata il 3 settembre: ricorrenti, poi vista
tabellare, poi analisi. Sotto il nuovo modello non sono un residuo da smantellare: sono il tool
di punta.

**2 — Le immagini: ammesse.** L'applicazione **non deve funzionare offline**, quindi il vincolo
di `README.md:157` cade e le copertine si mostrano dal dominio del fornitore, senza copiarle in
Storage. Il ragionamento completo e le sue conseguenze — fra cui l'IP di chi guarda che raggiunge
il fornitore a ogni visualizzazione — stanno al **§3.6**. Il `README.md` si riscrive alla fase
5.5.

### Aperta

**3 — La piattaforma di donazione (blocca la fase 1.2, e nient'altro).** L'utente la
approfondisce. Tecnicamente sono equivalenti: è un link. **I numeri qui sotto non sono
riportati apposta** — le commissioni e la disponibilità per Paese cambiano, e un documento che
li fissa invecchia peggio di uno che dice dove guardare. Gli assi su cui confrontarle:

1. **Dove sta il pubblico.** GitHub Sponsors vive dentro GitHub: lo vedono sviluppatori, ed è
   invisibile a chiunque altro. Ko-fi e Buy Me a Coffee sono generalisti e **non richiedono un
   account a chi dona** — il che, per una donazione da tasca, conta più della commissione.
2. **Quanto trattiene la piattaforma**, che è una cosa diversa da **quanto trattiene il
   processore di pagamento**. Vanno lette come due voci separate, perché spesso vengono
   presentate come una.
3. **Come arrivano i soldi** — accredito diretto su PayPal, oppure payout via Stripe. Cambia i
   tempi e cosa devi già possedere per iniziare.
4. **Se paga verso l'Italia.** Si verifica in cinque minuti creando l'account, ed è la prima
   cosa da controllare, non l'ultima.
5. **Una tantum o ricorrente.** Tutte e tre offrono anche un *abbonamento di sostegno mensile*.
   **Attenzione:** un versamento ricorrente e continuativo verso di te assomiglia molto di più a
   un corrispettivo che a una liberalità. Il §3.4 dice di restare sulla donazione pura: se si
   abilita il sostegno mensile, lo si fa sapendo che avvicina la fase 1 alla fase 7, non prima
   di averne parlato con un commercialista.

### Chiusa il 19 settembre 2026

**4 — La fase dedicata all'interfaccia cade fra la 2.1 e la 2.2.** L'utente ha approvato il
**13 agosto 2026** un mandato pieno sulla UI/UX, con la direzione SLY (luce additiva su nero
pieno, non neon) e il lavoro fatto con un browser vero. **Questo documento non lo conteneva**,
perché nasce dagli appunti del 9 settembre, che parlavano di modello di prodotto.

Non è la stessa cosa dei cinque rilievi di `2026-09-10-rilievi-ui-critic.md`: quelli sono debito
con un numero, si chiudono in ore e hanno solo un vincolo di collocazione. Il mandato UI/UX è un
**progetto di settimane** con una direzione estetica da tradurre in decisioni. Le due cose non si
sostituiscono a vicenda, e infilare la seconda dentro la prima farebbe sparire la più grande.

**La collocazione, decisa il 19 settembre 2026.** L'utente ha delegato la scelta — *«lascio la
scelta a te»* — dopo aver letto la posizione di `tech-advisor`. La fase UI/UX si apre **dopo la
2.1 (spese ricorrenti) e prima della 2.2 (vista tabellare)**, diventando la **fase 2.1-bis** della
sequenza. Tre ragioni, in ordine di forza:

1. **La 2.1 ha spec e piano già approvati** (`2026-09-03-spese-ricorrenti-design.md` e il piano da
   sei task), costruiti sui pattern di oggi e su `PaginaRegistro`/`PaginaEditor`. Aprire la fase
   UI/UX prima significherebbe invalidare un piano approvato o farlo ripianificare, e la
   migrazione della 2.1 — l'unico pezzo irreversibile del piano, applicato a mano in produzione —
   resterebbe ferma ad aspettare una decisione estetica con cui non c'entra.
2. **La 2.2 è la prima schermata il cui design è ancora aperto.** Il §4 la chiama «il cuore della
   direzione *puntuale, non da app scema*» e la dà per *da progettare*: è l'unica del piano che si
   può disegnare **una volta sola**, sotto il sistema nuovo, invece di disegnarla e poi
   restilizzarla.
3. **La fase 3 moltiplica le schermate** — lo dice questo stesso documento al §4 — quindi il
   tetto invalicabile resta «prima della fase 3». «Dopo tutta la fase 2» è una collocazione
   difendibile, e costa la restilizzazione della tabellare; «dopo la fase 3» no.

`tech-advisor` dà confidenza **media** su questa sequenza, e il motivo va scritto invece che
taciuto: è una posizione su un progetto che **non ha ancora né spec né piano**, quindi la sua
dimensione reale non è nota a nessuno. Quando la fase UI/UX passerà dal proprio
`brainstorming → spec → piano`, questa collocazione va riconfermata sui numeri che ne usciranno,
non data per acquisita.

### Rivista il 22 settembre 2026

**4-bis — La fase 2.1-bis si sposta DOPO la 2.2**, e resta prima della fase 3. L'utente ha chiesto
di fare la 2.1 e la 2.2 «o almeno fare totalmente la loro progettazione»; `tech-advisor`, riesaminando
la propria posizione del 19 settembre, l'ha rovesciata, e l'utente ha scelto l'opzione raccomandata.
Il motivo: la ragione 2 qui sopra presume che il sistema visivo detti la forma della tabella, ed è più
vero il contrario — la tabellare è la schermata più densa dell'app, e un sistema disegnato senza
averla davanti si rifà quando arriva. Restilizzarla dopo costa ore; la 2.1-bis.2 restilizza già tutte
le pagine esistenti. La 2.2 si costruisce con resa minima sui token di oggi, **dichiarata
provvisoria**. Le ragioni 1 e 3 restano vere e non sono toccate.

**Il segnale che questa revisione era sbagliata**: se la spec della 2.1-bis cambia il modello di
interazione delle righe, e non solo i token, la tabellare fatta prima si riscrive invece di
restilizzarsi. Il dettaglio sta in `handoff/PIANO.md` del goal del 22 settembre, sezione `DECISIONI`.

### Richieste del 19 ottobre 2026

L'utente ha consegnato in chat un elenco di richieste dopo l'uso delle fasi 2.1 e 2.2. Collocazione
proposta con `tech-advisor` (19 ott, posizioni verificate sul codice); l'ordine delle prime due
l'ha scelto l'utente: 2026-10-19 utente (chat, popup): «Prima i dati (Consigliata)».

| Richiesta | Fase | Nota |
|---|---|---|
| Spese a rate (Scalapay, Cofidis) | **2.3**, prima | Una regola ricorrente che si chiude da sola dopo N quote (`amount` = totale/N, `ends_on` = inizio + N-1 mesi), non un campo «numero rate» su una spesa singola: il passato si materializza, il futuro si calcola. Migrazione piccola su `recurring_expenses` (totale del piano, numero di quote) per «rata k/N» e il resto dell'arrotondamento sull'ultima |
| Ricorrenti divise mensili / annuali / ogni N mesi, con totali | **2.3** | Oggi ordinate per `updated_at` desc (`RecurringExpenseRepository.cs:34`) |
| Quota mensile da accantonare per le annuali | **2.3** | Calcolo puro (importo / mesi del periodo), nessuna migrazione |
| Entrate e bilancio | **2.3** | Tipo di movimento, non importo negativo: `amount > 0` è un check (`20260824000000_spese.sql:22`) |
| Rilievo R1 della chiusura del 12 ott (doppioni oltre 1000 spese) | **2.3**, primo lavoro | Ratificato il 19 ott |
| Registro con solo elenco e grafici; inserimento in drawer su PC e modale su telefono | **2.1-bis** | Nessun drawer né dialog oggi |
| Notifiche a comparsa al posto degli avvisi in pagina | **2.1-bis** | Oggi `<div class="errore" role="alert">` in pagina |
| Loader, sfondo canvas, fasce luminose su componenti e menu | **2.1-bis** | ⚠️ L'utente chiede «fasce neon scattanti», la 2.1-bis.1 dice «non neon»: da sciogliere in brainstorming con prove a confronto |
| Spazi in alto come barra di schede, profilo in alto a destra; tabella delle ricorrenti più curata | **2.1-bis** | Oggi spazi e profilo in fondo al menu laterale (`Shared/Navigazione.razor:41,49`) |
| Importare una collezione privata in uno spazio condiviso | **3** (template) | È una copia, non uno spostamento: `space_id` non ha GRANT UPDATE |
| Tasto «segnala un bug» per utenti scelti e casella delle segnalazioni | anticipabile, senza server | Flag sul profilo + tabella `bug_reports` |
| Area di amministrazione: utenti, blocco, log | **fase nuova, non prima della 5** | Il blocco passa dall'Auth Admin API: serve una Edge Function, la service key mai nel client. `profiles` non ha un ruolo: tabella `admins` senza GRANT ad `authenticated` e `is_admin()` security definer; l'admin **non** entra nelle policy di spese e note |

### Richiesta e piano del 24 ottobre 2026 — chiudere ciò che è aperto

L'utente, a fase 2.3 chiusa, verbatim: *«Sarebbe utile prevedere delle spese ricorrenti in un mese, tipo
prevedo di spendere 50 euro per uscite, ma non sono soldi ancora usciti quindi vorrei che siano previsti ma
poi ogni volta che spendo vado lì e dico quanto ho speso, così mi dice il rimanente del budget che ho previsto
di spendere»*, e subito dopo: *«poi crei tu un piano per chiudere tutto ciò che c'è di aperto»*.

**Il budget mensile per categoria** — posizioni di `tech-advisor` del 24 ott, verificate sul codice:

| | Deciso | Da chi |
|---|---|---|
| Ancoraggio | Il budget vale per **una categoria esistente**; il residuo è *budget − spese della categoria nel mese*, da qualunque punto siano registrate. Tabella sua (`category_budgets`: spazio, categoria, importo, da/a, `version`, RLS come le ricorrenti), **non** un tipo di `recurring_expenses`: le regole ricorrenti generano occorrenze, un budget mai | tech-advisor, da ratificare |
| «Dico quanto ho speso» | Scrive una **spesa vera** con la categoria precompilata: compare in registro, tabella, CSV e bilancio. Le occorrenze ricorrenti della stessa categoria consumano il budget | tech-advisor, da ratificare |
| Fine mese | Il residuo **si azzera**; lo sforamento si mostra come «sforato di X», senza bloccare | 2026-10-24 utente (chat, popup): «Si azzera (Consigliata)» |
| Bilancio | Il bilancio resta com'è; sotto, una **riga a sé** «Da spendere nei budget: X» con una barra per categoria. Nessun saldo previsto di fine mese (sarebbe una funzione nuova) | 2026-10-24 utente (chat, popup): «Riga a sé (Consigliata)» |

**La sequenza per chiudere ciò che è aperto.** Ordine scelto dall'utente: 2026-10-24 utente (chat, popup):
«Budget prima (Consigliata)».

| | Goal | Contenuto | Chi |
|---|---|---|---|
| 1 | **Fase 2.4 — budget e residui dati** | Il budget qui sopra con resa minima; dai residui della 2.3: tetto `installments <= 60` nel database, `CambiaCategoriaAsync` che controlla il tipo (nel client: il database resta senza vincolo categoria↔tipo, come scelto in `Services/CategorieSpesa.cs` — da ratificare), test dedicati a `RecurringExpenseRepository`, la chiave d'ordinamento «senza accenti e maiuscole» in un posto solo, i claims JWT degli script `supabase/verifica-rls-*.sql` in un posto solo. **Una sola migrazione**, applicata a mano dall'utente | capo + unità; l'utente per la migrazione |
| 2 | **Fase 2.1-bis — il mandato UI/UX** | Come descritta al §4, più: le schermate del budget; il debito visivo misurato (§4, «Il debito visivo»); i rilievi grafici rimandati dalla 2.3 (rapporto `storico/handoff/2026-10-20-CHIUSURA-rate-entrate.md`, `FUORI SCOPE`) compreso il componente unico «Numero di rate»; le richieste grafiche del 19 ottobre qui sopra; dal goal del 20 settembre la clausola 1 (superfici come scala), la 25 (pulsante in due forme), la 23b, e il collaudo delle 28, 29, 30 e 35 (barra gialla a rete bloccata, banner sul sito pubblicato, importo in sola lettura con un secondo account, dialogo nativo su «Elimina» di una spesa) | capo + unità, `brainstorming → spec → piano` |
| — | **Configurazione di Claude** (fuori da Eton) | In `~/.claude`: 42 commit da pubblicare, 21 segnalazioni aperte, la clausola 37 del 20 settembre mai applicata (`storico/handoff/2026-09-20-configurazione-da-applicare.md`) | l'utente, quando vuole, in una sessione aperta lì |

Dopo la 2.1-bis si riprende la sequenza del §4 dalla fase 3. Vincolo operativo ancora valido dalla 2.3:
aggiornare la PWA su tutti i dispositivi prima di creare il primo piano a rate.

### Richieste del 12 novembre 2026

L'utente, a fase 2.4 provata e ratificata, verbatim:

> aspe ti mando ancora della roba che mi ero segnato da fare : i budget non hanno una descrizione, ad esempio
> io imposto un budget per le uscite del mese di 200 euro, devo poter segnare a cosa fa riferimento quel 200,
> inoltre sarebbe utile selezionare dalle voci di spesa già registrate quali fanno parte di quel budget, visto
> che avevo già segnato quali erano le spese del mese prima che creassimo il budget.
>
> il budget deve poter essere un budget che io mi fisso ogni mese come potenziale spesa, quindi ricorrente, ma
> potrebbe essere un budget di spesa solo riferito ad un periodo di 1-x mesi.
>
> nella home sarebbe utile avere un cruscotto e non un report, tipo qualche grafico e delle notifiche che mi
> dicano ad esempio che questo mese ho speso piu o meno del mese precedente, o che siamo all'ultima rata, etc..
>
> la maschera di inserimento delle spese sta sopra l'elenco, secondo me andrebbe invece implementato un drawer
> o una modale per gli inserimenti, non c'è uno spinner o un loader che blocchi gli utenti dallo spam click.
>
> graficamente in generale siamo ancora parecchio anonimi, serve fare un design per avere un po di carattere.
>
> servirebbe un analisi critica dell'applicazione, mi serve capire se stiamo raggiungendo il nostro obbiettivo,
> tenendo conto che vorrei guadagnarci qualcosa con questa applicazione in futuro.
>
> serve anche un analisi di sicurezza, e dobbiamo segnarci che prima di rilasciare l'applicazione al pubblico
> (al momento è online ma non la conosce nessuno) vorrei chiudere il codice, al momento è aperto su github,
> ovviamente cercando di risparmiare il piu possibile, non ho molti soldi da investirci.
>
> sarebbe anche utile un analisi di come migliorare le performance e quale potrebbe essere un ottimmizzazione
> che mi permetta di salvare piu dati possibile senza spendere troppi soldi.
>
> insomma, vorrei portare eton ad essere un applicazone di registro, vorrei venisse usato un po di piu il tema
> del neural connection anche nel gestionale e non solo sulla vetrina.
>
> mi piacerebbe anche implementare in futuro dei servizi ai di analisi o di inserimento, ma non diamo noi il
> modello, lasciamo una sorta di login col proprio account (non conosco bene questa cosa, quindi non so che
> problemi potrebbe portare, vorrei rimanere al 100% sicuro, gestiamo dati economici della gente non possiamo
> avere problemi)
>
> potremmo anche pensare a funzionalità di connessione ai drive degli utenti, cosi che noi non ci appesantiamo
> ma diamo da un unico ambiente la possibilità di usare le funzionalità che mettono a disposizione i vari
> provider
>
> ad esempio stavo pensando che potremmo salvare le note anche nel keep di google, so che nel keep si possono
> invitare dei collaboratori, magari possiamo sfruttare questo per registrare le note di eton su google keep e
> viceversa o cose simili.
>
> sarebbe anche carino che le note contengano dei controlli, tipo i controlli sul carattere o le spunte, tipo se
> mi scrivo questi appunti sarebbe carino poterle spuntare come completate o addirittura sarebbe carino che il
> mio utente abbia una console dove mi scrivo le cose da migliorare e ricevo le segnalazioni degli utenti, e ho
> anche un piccolo centro di controllo di gestione

Collocazione proposta con `tech-advisor` il 12 nov (posizioni verificate sul codice e su doc lette quel
giorno); le scelte dell'utente vanno nella tabella delle decisioni qui sotto quando arrivano.

| Richiesta | Fase | Nota |
|---|---|---|
| Descrizione del budget | **2.5 — budget, seconda passata** (nuova, piccola, prima della 2.1-bis) | Oggi `category_budgets` ha solo categoria e importo (`supabase/migrations/20261024000000_budget.sql:18-19`); colonna di testo facoltativa, migrazione additiva |
| «Selezionare le spese già registrate che fanno parte del budget» | **2.5**, forma da scegliere | Il caso citato funziona già: il residuo conta tutte le spese della categoria nel mese, anche quelle registrate prima del budget (`Services/CalcoliBudget.cs:24-31`), e la tabella sposta già più spese in una categoria (`Pages/SpeseTabella.razor:676`). Forme: A resta la categoria + descrizione + scorciatoia alla selezione in tabella; B legame esplicito spesa↔budget (rovescia la decisione del 24 ott, migrazione su `expenses`, ricorrenti da legare); C budget con nome su più categorie |
| Budget ricorrente oppure «per 1-x mesi» | **2.5** | Lo schema copre già «stesso importo per N mesi» (`starts_on`/`ends_on`, `budget.sql:22-36`); manca l'interfaccia (`Pages/BudgetEdit.razor:235,312,318`) e la sovrapposizione va portata nel database (oggi solo client, `CalcoliBudget.cs:45`). Un importo unico sul periodo intero è semantica nuova (contro «si azzera») |
| Cruscotto in home, grafici, avvisi (più/meno del mese scorso, ultima rata) | **2.1-bis** la schermata; i calcoli puri possono stare nella 2.5 | Oggi testo e due elenchi (`Pages/Home.razor:117-145,157`). Avvisi calcolati all'apertura, **non notifiche push** (vorrebbero un server) |
| Inserimento in drawer o modale | **2.1-bis** (già dal 19 ott) | Nessun drawer né dialog |
| «Nessun loader che blocchi lo spam click» | **2.1-bis**, resa | Il doppio clic è già bloccato: `occupato = true` prima di ogni attesa e pulsanti `disabled` (`Pages/Spese.razor:409,158`, `SpesaEdit.razor:345,183`, `BudgetEdit.razor:225,121`). Manca il segnale visibile (`wwwroot/css/app.css:846-860`). Vincolo per il drawer: l'id della spesa nasce a ogni chiamata (`Services/ExpenseRepository.cs:225`), il blocco del pulsante resta l'unica difesa dal doppione |
| «Graficamente anonimi», neural connection nel gestionale | **2.1-bis** | Il grafo a nodi oggi è solo in vetrina (`Pages/Benvenuto.razor:138`, `Shared/GrafoSpazio.razor:14`); nessun conflitto con «non neon». Quanto spingerlo: preferenza dell'utente, da sciogliere con prove a confronto |
| Analisi critica del prodotto rispetto al guadagno | **Sessione senza codice, prima di tutto** | Tensione da sciogliere: «applicazione di registro» contro il guadagno del §5, che sta nel marketplace di template e nei tool con dati esterni |
| Analisi di sicurezza | **Sessione in sola lettura subito**, più un delta alla soglia del rilascio | L'app è online con dati economici veri; il confine resta la RLS (§3.1) |
| Prestazioni e costo dei dati | **Soglia del rilascio pubblico**, come misura | Nessun allegato oggi (nessuna migrazione usa lo storage); il vincolo vero del piano gratuito è la pausa per inattività (§4, fase 6.2) |
| Chiudere il codice spendendo poco | **Soglia del rilascio pubblico** (fase nuova, dopo la 2.1-bis); la chiusura in sé è anticipabile | Su GitHub Free un repository privato perde Pages: «Any published GitHub Pages site will be automatically unpublished» (docs.github.com, setting-repository-visibility, letta il 12 nov). Forme: G1 sorgente privato + repository pubblico con il solo pubblicato (costo zero, indirizzo `/eton/` invariato); G2 Cloudflare Pages gratuito (indirizzo nuovo salvo dominio proprio); G3 Netlify gratuito (circa 20 pubblicazioni al mese: troppo poche); G4 GitHub Pro (a pagamento). **Chiudere non nasconde il programma**: l'assembly di Eton arriva intero al browser (`Eton.csproj:29`), con indirizzo e chiave pubblica di Supabase; si nascondono documenti, migrazioni, script RLS, test e storia. Ciò che è stato pubblico può essere già stato copiato; non c'è un file di licenza |
| AI «col proprio account, non diamo noi il modello» | **Resta la 3-bis** (companion in sola lettura); l'AI che inserisce si rinvia | Il «login col proprio account» non è disponibile per Eton: «Sign in with ChatGPT» è per partner scelti e vuole un backend (developers.openai.com/siwc); Anthropic non permette il login a Claude.ai in app terze (code.claude.com, legal-and-compliance); unica forma self-service OpenRouter, con la chiave nel browser. Lette il 12 nov |
| Note su Google Keep nei due sensi | **§7, cosa non si fa** | L'API di Keep è per amministratori Google Workspace (delega a livello di dominio), non per account personali, e non ha un metodo di modifica (developers.google.com/workspace/keep/api, letta il 12 nov) |
| Connessione ai drive degli utenti | **Fase nuova «allegati nel drive dell'utente», non prima della 5** | Fattibile da solo client con lo scopo `drive.file` (non sensibile); `drive` e `drive.readonly` sono ristretti e vogliono una valutazione di sicurezza annuale. Solo gesti interattivi, niente sincronizzazione in background; negli spazi condivisi il file nel mio Drive non lo vedono gli altri. OneDrive non verificato |
| Note con controlli e caselle da spuntare | **2.1-bis** la barra dell'editor; la spunta cliccabile come piccolo lavoro a sé | Oggi Markdown con liste di attività (`Services/MarkdownRenderer.cs:23-30`), ma le caselle sono solo disegnate (`app.css:1777-1778`) e si scrive in un campo di testo nudo (`Pages/NoteEdit.razor:77`). La spunta riscrive il corpo: deve passare dal controllo di versione |
| Console dell'amministratore: cose da migliorare, segnalazioni, controllo di gestione | Segnalazioni, casella e conteggi: **soglia del rilascio**. Blocco utenti e log: **fase nuova non prima della 5** (invariato dal 19 ott) | Nulla esiste oggi (`bug_reports`, `admins`, `is_admin`: zero occorrenze nelle migrazioni). «Dove mi scrivo le cose da migliorare» è una nota con le spunte nello spazio personale |

**Decisioni dell'utente, 12 nov** (popup, con la posizione di `tech-advisor` dentro ogni domanda):

| | Scelta | Da chi |
|---|---|---|
| Cosa fa parte di un budget | Resta la categoria intera; si aggiungono la descrizione e una scorciatoia dal budget alla selezione delle spese in tabella | 2026-11-12 utente (chat, popup): «Resta la categoria (Consigliata)» |
| Periodo del budget | Stesso importo ogni mese per N mesi, poi il budget finisce da solo; il residuo riparte pieno ogni mese | 2026-11-12 utente (chat, popup): «Stesso importo per N mesi (Consigliata)» |
| Ordine | Analisi critica del prodotto → analisi di sicurezza (anche in parallelo) → 2.5 → 2.1-bis → soglia del rilascio pubblico → fase 3 e seguenti; una sessione per punto | 2026-11-12 utente (chat, popup): «Ordine proposto (Consigliato)» |
| Chiusura del codice | Il codice resta pubblico per ora; la forma (due repository, Cloudflare Pages, GitHub Pro) si sceglie alla soglia del rilascio | 2026-11-12 utente (chat, popup): «Decido al rilascio» |

**Sequenza proposta da `tech-advisor`:** 1 analisi critica del prodotto (senza codice) → 2 analisi di
sicurezza di base (sola lettura, può correre accanto alla 3) → 3 fase 2.5 → 4 fase 2.1-bis, senza altre
inserzioni → 5 soglia del rilascio pubblico → poi fase 3 e seguenti, salvo ciò che il punto 1 riscrive.

Scelte del coordinatore, annullabili (**da ratificare**): l'AI resta la 3-bis, nessuna forma nuova
(raccomandazione: confermare; «100% sicuro» non esiste, e la sola lettura senza chiavi custodite da Eton è la
forma più vicina); la console si riduce a segnalazioni e conteggi alla soglia del rilascio, e la lista «da
migliorare» è una nota con le spunte (raccomandazione: confermare); Keep entra nel §7 (non è una scelta: l'API
non lo consente agli account personali).

### Revisione del 12 novembre 2026 — Eton è un registro

Dall'analisi critica del prodotto (`docs/superpowers/specs/2026-11-12-analisi-prodotto.md`, §7 la proposta,
§8 le decisioni). Scelte dell'utente, tutte del 12 nov (chat, popup): identità «Registro (Consigliata)»;
«due persone vere» «Sì, dopo la 2.5 (Consigliata)»; ricavo «Proposta così (Consigliata)»; allegati
«possiamo fare entrambi, magari ci sono documenti che voglio salvarmi nel drive e altri che voglio
condividere su eton, chiedi al tech advisor», con la convivenza ratificata in chat: «Sì, confermo». Questa
sezione riporta le scelte nella spec; il ragionamento e le fonti restano nel documento di analisi.

**Identità.** Eton è un **registro personale e condiviso** (spese, note, collezioni). I template sono un
meccanismo del registro, non il modello di ricavo; il marketplace con pagamenti fra utenti va al §7.

**La sequenza in vigore** (sostituisce l'ordine del §4 dove diverge):

| | Goal | Nota |
|---|---|---|
| 1 | Analisi critica del prodotto | Fatta il 12 nov |
| 2 | Analisi di sicurezza di base | Fatta il 12 nov (`docs/superpowers/specs/2026-11-12-analisi-sicurezza.md`); i suoi rilievi vanno collocati prima di «due persone vere» |
| 3 | **2.5** — budget, seconda passata | Descrizione, periodo di N mesi, scorciatoia alla selezione in tabella (decisioni qui sopra) |
| 4 | **Pronti a invitare** (era «Due persone vere»; consenso del 6 dic, voce A confermata dall'utente il 7 dic) | La porta è «l'app è pronta a invitare», non più «una seconda persona l'ha usata»: S1 e S3 in una migrazione, informativa, cancellazione dell'account, email per le segnalazioni, backup. Testo originale: circa un giorno: backup pianificato in un posto privato o cifrato, un ripristino provato, informativa di una pagina e cancellazione dell'account (anche manuale), un canale per le segnalazioni; poi 2-4 persone conosciute invitate a mano, la prima come secondo membro di uno spazio condiviso dell'autore |
| 5 | **2.1-bis** — grafica | Dopo gli invitati, così cruscotto e grafica si disegnano su ciò che usano davvero |
| 6 | **Soglia del rilascio pubblico** | Come al riquadro qui sopra, più: importazione CSV delle spese, la vetrina statica (ex fase 1, dopo la grafica perché la mostra), la piattaforma di donazione, gli **allegati su Eton** con quota gratuita (dentro o subito dopo) |
| 7 | Fase 3 — **strutture pronte del registro** | Stesso contenuto tecnico dei template |
| 8 | Fase 3-bis, fase 4 | Invariate |
| 9 | **Drive nello spazio personale** | Dopo la soglia del rilascio; solo nello spazio personale, mentre gli allegati Eton valgono ovunque |
| — | Fasi 5 e 8 | **Facoltative**: solo se un dato esterno serve al registro (es. cambi valuta) |
| — | Fase 6 | Si apre quando una soglia dichiarata è raggiunta (proposta: un numero di spazi con due membri attivi, da scegliere dall'utente) |
| — | Fase 7 | Abbonamento annuale via Merchant of Record; `has_plan()` governa allegati e numero di spazi; la 7.4 cade |

**La linea gratis / a pagamento in vigore** (sostituisce la tabella del §5):

| Gratis | A pagamento (dalla fase 7) |
|---|---|
| Tutto il registro: spese, ricorrenti, rate, entrate, budget, tabella, cruscotto | Allegati e scontrini oltre la quota gratuita |
| Note, collezioni, recensioni, strutture pronte | Spazi condivisi oltre il primo o il secondo |
| Membri illimitati in uno spazio; esportazione e importazione | |
| Tool con dati esterni, se ce ne saranno, fino a un tetto | Il consumo oltre il tetto |
| Allegati Eton fino a una piccola quota; collegamento al proprio Drive nello spazio personale | |

Ricavo: solo donazione fino alla soglia; poi annuale tramite Merchant of Record; niente pagamento «a vita».
Restano il criterio del §5 (*la percezione, non il costo*) e il §3.1 (ogni gate nel database).

**Allegati e Drive.** La riga «Connessione ai drive degli utenti» delle richieste del 12 novembre si
divide in due: prima gli allegati su Eton (passo 6), poi il Drive nello spazio personale (passo 9). Si
riapre se gli invitati allegano soprattutto nello spazio personale.

---

## 7. Cosa non si fa

| | Perché |
|---|---|
| **Wrapper desktop** (MAUI, Electron, Tauri) | §2.1. La PWA installata è già l'app desktop |
| **Proxy generico verso API arbitrarie** | §3.3. DNS rebinding non chiudibile in Deno, e custodia di chiavi altrui senza capacità di risposta |
| **Esecuzione di codice scritto dall'utente** | Escluso dall'utente. Senza sandbox è XSS persistente su chi condivide lo spazio; con sandbox è un'API di plugin da versionare; se deve girare quando l'utente non c'è serve un runtime multi-tenant |
| **API pubblica dichiarata** | §2.3. Quando il server OAuth 2.1 esce di beta *e* qualcuno la chiede |
| **Dati sul dispositivo, con il database come copia compressa** | §3.6 e fondazione dell'11 agosto (online, concorrenza ottimistica). Spazi condivisi con due verità, storage del browser cancellabile, dati in chiaro fuori dalla RLS, un blob compresso annulla RLS per riga, vincoli e indici. Proposto e ritirato dall'utente il 19 ottobre 2026, alternativa leggera compresa (2026-10-19 utente (chat, popup): «Lasciamo perdere») |
| **Kickstarter** | §3.4. È una prevendita, cioè attività commerciale |
| **«Dona per sbloccare X»** | §3.4. Fa collassare la fase 1 dentro la fase 7 |
| **Note su Google Keep nei due sensi** | L'API di Keep è per amministratori Google Workspace, non per account personali, e non ha un metodo di modifica (§6, richieste del 12 novembre) |
| **Collegamento bancario** (PSD2) | Licenza AISP o aggregatore a pagamento per uso commerciale; un server che custodisce i consensi bancari di terzi, cioè la custodia già rifiutata al §3.3 (analisi del prodotto, 12 nov) |
| **Marketplace con pagamenti fra utenti** (ex fase 9) | Intermediazione di pagamento e fiscalità di terzi; condizionato a creatori che non esistono (analisi del prodotto, 12 nov) |
| **Pagamento «a vita»** | Costo ricorrente contro incasso unico (analisi del prodotto, 12 nov) |

---

## 8. Provenienza

`tech-advisor` consultato due volte il 9-10 settembre 2026. Confidenza dichiarata: **alta** sul
disegno del paywall, sui confini della scala dei tool, sul «non fare wrapper», sull'esclusione
del proxy generico; **media** sui dettagli del Play Store (regole in movimento), su PWABuilder,
sulla percentuale di riuso della cache; **bassa** sul fiscale, dove non ha titolo.

Verificato nel codice di questo repo: `wwwroot/manifest.webmanifest`, `wwwroot/index.html:63`,
`Layout/VetrinaLayout.razor`, `Pages/Benvenuto.razor`, `Services/BrowserSessionHandler.cs:19`,
`Services/SupabaseService.cs:279-282`, `Services/MarkdownRenderer.cs:23-24`,
`Models/CampoDefinizione.cs`, `supabase/config.toml:171-174` e `:366-372`,
`supabase/migrations/20260812120000_collections.sql`, `README.md:157`, assenza di
`supabase/functions/`, `docs/superpowers/specs/2026-08-11-eton-design.md` §2 e §2.1.

Verificato in documentazione esterna: Stripe Payment Links (`client_reference_id`), esempio
ufficiale Supabase `stripe-webhooks`, pricing Supabase, Supabase Auth (sessioni e rotazione dei
refresh token, redirect URL, server OAuth 2.1, Vault, limiti delle Edge Functions), blog Android
Developers di giugno 2026 sulle fee di Play.
