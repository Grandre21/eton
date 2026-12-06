# Check-up del 2026-12-06

- **Versione controllata (HEAD):** `14a43933ebdc503366dbb588e85d9c944d85f29e`
- **Data:** 2026-12-06
- **Aree eseguite:** sicurezza, qualità. La grafica a codice non è stata richiesta: la guida visiva del progetto non esiste ancora.
- **Stato della resa (prova nel browser):** non richiesta.

**Come leggere questo rapporto.** Le descrizioni e le correzioni qui sotto sono proposte scritte dai revisori e confermate da un verificatore (*checker*) che ha riaperto ogni file alla riga citata. Non sono verità: nessuna correzione è stata provata, compilata o eseguita. Prima di applicarne una va riletta sul codice.

## Numeri

| Area | Emessi | Fondati | Infondati | Fuori scope | Non verificati | Troncati |
|---|---|---|---|---|---|---|
| Sicurezza | 3 | 3 | 0 | 0 | 0 | 0 |
| Qualità | 30 | 30 | 0 | 0 | 0 | 0 |

- **Voci verificate su emesse:** 33/33.
- **Zone mandate e tornate:** 6/6.
- **Zone non coperte:** nessuna. **Zone scartate:** nessuna. **File scartati:** 0.
- **Test esclusi dal perimetro:** Eton.Tests.

### Copertura: file letti su file della zona

| Zona | Sicurezza | Qualità |
|---|---|---|
| Services | **14/38** | 38/38 |
| Pages | **5/21** | 20/21 |
| Shared e Layout | **11/26** | 26/26 |
| Models e radice | 17/17 | 17/17 |
| wwwroot | 9/10 | 10/10 |
| supabase | 12/12 | 12/12 |

**Attenzione, copertura parziale della sicurezza.** Il revisore di sicurezza ha letto solo 14 file su 38 in Services, 5 su 21 in Pages e 11 su 26 in Shared e Layout. Per quelle tre zone «nessun altro rilievo» non vuol dire «nessun altro problema»: più della metà dei file non è stata aperta. Ha scelto i file che toccano accesso, sessione e dati degli altri utenti (per esempio OAuthCallback, PkceStore, SpaceRepository, SpaceDetail, Profile, MarkdownView). In wwwroot manca un file su 10 (il foglio di stile `css/app.css`, poco rilevante per la sicurezza).

## Fuori scope

Nessuno.

## Non verificati

Nessuno.

## Sicurezza: rilievi fondati, per gravità

### Alta

**1. Un membro espulso rientra con lo stesso codice d'invito**
- **Dove:** `supabase/migrations/20260811000000_initial_schema.sql:169`
- **Riga citata:** `where invite_code = upper(btrim(p_code)) and not is_personal;`
- **Cosa succede:** il codice d'invito di uno spazio non cambia mai. Nessuna funzione lo rigenera, e il database lascia modificare solo il nome dello spazio (permesso di modifica solo su `name`, riga 311). Ogni membro può leggere il codice. La funzione che fa entrare in uno spazio (`join_space`) non controlla nessuna lista di espulsi. Quindi chi viene espulso conserva il codice e può rientrare subito: l'espulsione non toglie davvero l'accesso a note, spese, recensioni e budget.
- **Correzione proposta:** una funzione che rigenera il codice (eseguibile solo dal proprietario), chiamata in automatico a ogni espulsione da un trigger sulla tabella dei membri. In alternativa o in più, una tabella di espulsi controllata da `join_space`. Da valutare anche di far leggere il codice al solo proprietario.
- **Nota:** coincide con il punto S1 di `docs/superpowers/specs/2026-11-12-analisi-sicurezza.md`. Nelle migrazioni non risulta ancora corretto.

### Bassa

**2. La foto profilo di un membro può puntare a un server qualsiasi (lato dati)**
- **Dove:** `Services/SpaceRepository.cs:125`
- **Riga citata:** `perId.TryGetValue(m.UserId, out var q) ? q.AvatarUrl : null,`
- **Cosa succede:** l'indirizzo della foto profilo (`avatar_url`) passa dal database alla pagina senza controlli. Ogni utente può scrivere nel proprio profilo un indirizzo qualunque, perché il database lo consente e non pone vincoli. Quando un altro membro apre lo spazio, il suo browser scarica l'immagine da quel server: chi lo gestisce vede indirizzo IP e orario della vittima (tracciamento). Non c'è esecuzione di codice.
- **Correzione proposta:** mostrare l'avatar solo se l'indirizzo è https e di un dominio atteso (per esempio quello delle foto di Google). Meglio ancora un vincolo nel database sulla colonna. In alternativa, ignorare il valore e mostrare le iniziali.

**3. La foto profilo dei membri finisce nella pagina senza filtro (lato pagina)**
- **Dove:** `Pages/SpaceDetail.razor:98`
- **Riga citata:** `<img class="avatar" src="@m.Avatar" alt="" referrerpolicy="no-referrer" />`
- **Cosa succede:** è la stessa causa del punto 2, vista dove l'immagine viene mostrata. Chi apre l'elenco membri di uno spazio condiviso contatta un server scelto da un altro membro. Lo stesso accade, in forma minore, per le immagini delle schede elemento in `Pages/CollectionDetail.razor:131`: lì il filtro controlla il tipo di indirizzo ma non il dominio. Il sito non ha una regola del browser che limiti i domini da cui caricare immagini (*Content-Security-Policy*).
- **Correzione proposta:** lista di domini ammessi per l'avatar; oppure vincolo nel database più una Content-Security-Policy con le immagini ristrette ai domini attesi.

I punti 2 e 3 sono un solo difetto: si correggono insieme.

## Infondati

0.

## Semplificazioni (area qualità), per gravità

Tutte e 30 sono fondate. Nessuna cambia il comportamento visibile, salvo dove è detto.

### Alta (3)

1. **`Services/NoteRepository.cs:88`** — La decisione dopo un salvataggio non riuscito (salvata, sparita, conflitto, rifiutata) è scritta sette volte in sette repository, due delle quali già estratte ma con firme diverse. Correzione: una sola funzione generica accanto al tipo del risultato (`RisultatoSalvataggio.cs`), e in ogni repository resta una riga.
2. **`Services/NoteRepository.cs:138`** — L'eliminazione «leggo, cancello, rileggo» è copiata identica in otto repository, con un commento di venti righe ricopiato in quattro. Correzione: un metodo `EliminaVerificandoAsync<T>` nella facciata del client (`SupabaseClient.cs`), chiamato da ogni repository.
3. **`Pages/NoteEdit.razor:296`** — I sei editor ricopiano la stessa macchina di salvataggio: lo switch sui quattro esiti 7 volte, il blocco «occupato / try / catch / finally» 20 volte, gli stessi campi in sei file. Correzione: portare campi e due metodi (`Esegui`, `Applica`) nella classe base `Shared/PaginaEditor.cs`; le pagine tengono solo campi del modulo e frasi. È una scelta di progetto: la decide l'utente.

### Media (15)

4. **`Services/SpaceStateService.cs:153`** — L'accesso al salvataggio locale del browser (*localStorage*) con try/catch e riga di log è riscritto a mano nove volte in quattro classi. Correzione: una piccola classe `ArchivioLocale` per una chiave; cambia solo il testo uniforme delle righe in console.
5. **`Services/SupabaseService.cs:88`** — `GetClientAsync` è lungo 72 righe, annidato su quattro livelli, e fa tre lavori. Correzione: estrarre l'avvio in `AvviaAsync` e il rinnovo in `RinnovaSeInScadenzaAsync`; il metodo pubblico resta di dieci righe.
6. **`Pages/Spese.razor:606`** — La rilettura «flag alzato, carica, flag abbassato» è scritta sette volte in tre pagine, e il calcolo del mese prima/dopo quattro volte a mano. Correzione: flag e metodo `Rileggi` nella classe base `PaginaRegistro`; un solo `CambiaMese(passo)` con `AddMonths`.
7. **`Pages/CollectionDetail.razor:214`** — `Carica()` è lungo 124 righe, con sei ritorni anticipati e tre catch con regole diverse. Correzione: un metodo per ogni lettura, ognuno col suo catch. Togliere anche due `@inject NavigationManager` non usati (qui riga 7 e `Home.razor:9`).
8. **`Pages/SpesaEdit.razor:221`** — La guardia sulla data è ricopiata in più pagine invece di chiamare la funzione che già esiste (`TabellaSpese.cs:252`), e una copia (`Spese.razor:357`) ha un confine diverso dalle altre. Correzione: una sola sede in Services. **Cambia il comportamento in Spese:** quale confine tenere («fino a fine anno prossimo» o «un anno da oggi») lo sceglie l'utente.
9. **`Shared/Griglia.razor:103`** — Il markup della tabella annida sei livelli di controllo. Correzione: estrarre cella e testata di gruppo in frammenti, come già fatto per `Campo`; la riga 106 ha due rami che danno lo stesso risultato e si riduce a una condizione.
10. **`Shared/RecensioniElemento.razor:211`** — `Carica` è lungo 98 righe con tre try/catch in fila; tre righe ripetute tre volte e una frase d'errore scritta due volte. Correzione: un metodo per passo, un `SvuotaMia()`, una costante per la frase.
11. **`Shared/ConfermaAzione.razor:47`** — Due commenti si contraddicono su un fatto: se cambiando pagina (da una nota a un'altra) la pagina viene ricreata o no. Se ha ragione il layout, alcune difese (il parametro `Chiave` obbligatorio, una parte dei controlli di generazione) sono inutili. Correzione: prima una prova nel browser, poi la scelta; finché la prova non c'è non si toglie nessuna guardia. Decisione dell'utente.
12. **`Models/Expense.cs:60`** — Le tre colonne di sola lettura (versione, creazione, modifica) sono ricopiate in sette modelli, col commento in cinque. Correzione: una classe base `ModelloVersionato`; va provata nella pubblicazione Release prima di adottarla. Ripiego a costo zero: ridurre i commenti a un rimando. Decisione dell'utente.
13. **`Program.cs:24`** — La conversione al runtime JavaScript sincrono (`IJSInProcessRuntime`) è scritta a mano in cinque punti. Correzione: registrarla una volta nel contenitore dei servizi e lasciare a lui la costruzione.
14. **`wwwroot/js/grafo-spazio.js:176`** — La funzione `disegna` è lunga 255 righe e mischia aggiornamento dello stato e dieci strati di disegno; il «cerchio pieno» è ricopiato cinque volte. Correzione: spezzarla in passi con un nome, stesso ordine, più un aiuto `disco(x, y, r, colore)`.
15. **`wwwroot/css/app.css:784`** — I due colori d'accento sono riscritti come numeri dieci volte invece di derivare dalle variabili; cambiando tavolozza, aloni e ombre non seguirebbero. Correzione: derivarli con `color-mix` dalle variabili, come il file fa già alla riga 594; usare `--curva` alla riga 1425.
16. **`wwwroot/css/app.css:2703`** — Tre gruppi di dichiarazioni identiche ricopiati (sotto-navigazione e schede di testo, micro-etichetta tre volte, campi che ridichiarano la regola base). Correzione: unire i selettori e lasciare a ogni regola solo le differenze, badando all'ordine con `font: inherit`.
17. **`supabase/migrations/20261020000000_rate_entrate.sql:56`** — Lo stesso corpo di trigger (versione +1, data, colonne bloccate) è scritto dieci volte per sette funzioni. Correzione: dalla prossima migrazione una sola funzione generica che riceve le colonne bloccate come argomenti. Decisione dell'utente.
18. **`supabase/migrations/20260812200000_recensioni.sql:110`** — Ogni migrazione si dichiara «rieseguibile», ma rieseguire da solo un file vecchio riporta indietro policy e permessi più recenti (per esempio toglie il voto al buio). Il caso è realistico perché in produzione i file si incollano a mano. Correzione minima: correggere l'intestazione dei file superati, dicendo cosa regredisce.

### Bassa (12)

19. **`Services/TabellaSpese.cs:72`** — La lettura dei parametri di un indirizzo è scritta due volte con regole diverse (qui e in `OAuthCallback.cs`), con un catch vuoto che sembra irraggiungibile. Correzione: una sola funzione `LeggiQuery` usata da entrambi; differenze minime dichiarate (un `+` scritto a mano diventa spazio).
20. **`Pages/Home.razor:410`** — 29 commenti rimandano ad altri file per numero di riga, e molti numeri sono già sbagliati. Correzione: citare il nome del metodo o del campo, non la riga.
21. **`Shared/RecensioniElemento.razor:16`** — Il blocco «errore con pulsante Riprova» è riscritto due volte, mentre esiste già il componente `ErroreRiprova`. Correzione: usare il componente e togliere il metodo `Riprova` che è solo un altro nome di `Carica`.
22. **`Shared/Tutorial.razor:130`** — In `MostraPasso` le stesse quattro assegnazioni sono scritte due volte. Correzione: un solo punto d'uscita, sette righe in meno.
23. **`Program.cs:11`** — La registrazione di `HttpClient` non ha nessun utilizzatore, come due `using` in `_Imports.razor`. Correzione: toglierli e compilare per conferma.
24. **`Models/Collection.cs:20`** — L'icona di ripiego delle collezioni è decisa uguale in tre pagine. Correzione: un metodo `IconaVisibile()` sul modello, come già `Note.TitoloVisibile()`.
25. **`Models/Expense.cs:68`** — L'elenco dei tipi di movimento (spesa, entrata) è riscritto in tre punti. Correzione: una proprietà `TipoMovimento.Tutti` accanto alle costanti.
26. **`wwwroot/js/grafo-spazio.js:306`** — Tre calcoli inutili: una divisione subito annullata da una moltiplicazione, font riletti a ogni fotogramma, un secondo segnale per il mouse fuori dalla tela. Correzione: calcolare i font una volta, togliere la divisione e il valore -9999.
27. **`wwwroot/css/app.css:314`** — Sei blocchi di commento (circa 45 righe) raccontano regole che non esistono più. Correzione: toglierli, con al più una riga d'avviso dove serve. Abitudine di tutta la zona: decisione dell'utente.
28. **`supabase/migrations/20261120000000_budget_periodo.sql:38`** — Un blocco conta a mano i budget sovrapposti prima di creare il vincolo, che il database controlla già da sé. Correzione: togliere il blocco (e quello analogo in `budget.sql:113`) e lasciare il solo vincolo.
29. **`supabase/migrations/20260812120000_collections.sql:41`** — Il vincolo sui campi controlla due volte che siano un elenco. Correzione: un solo `case`. La migrazione è già applicata: vale come forma per i vincoli futuri.
30. **`supabase/config.toml:66`** — La sezione dei dati di prova è accesa ma punta a un file `seed.sql` che non esiste. Correzione: spegnerla, oppure creare il file se i dati di prova servono.

## Lavori candidati, per zona

Li sceglie l'utente. La grandezza è una stima a parole.

### supabase
- **Espulsione che toglie davvero l'accesso** (sicurezza, alta, punto 1) — medio: una migrazione nuova con funzione e trigger, più una prova su un database locale.
- **Un solo trigger di versione per tutte le tabelle** (semplificazione 17) — medio.
- **Intestazioni oneste sulle migrazioni superate** (18) — piccolo.
- **Pulizie minori: blocchi di conteggio, doppio controllo, sezione seed** (28, 29, 30) — piccolo.

### Services
- **Filtro sulla foto profilo** (sicurezza, bassa, punti 2 e 3, insieme a Pages) — piccolo.
- **Salvataggio ed eliminazione in un punto solo nei repository** (semplificazioni 1 e 2) — medio.
- **Accesso al salvataggio locale del browser in una classe** (4) — piccolo.
- **`GetClientAsync` spezzato** (5) — piccolo.
- **Lettura dei parametri dell'indirizzo unificata** (19) — piccolo.

### Pages
- **Filtro sulla foto profilo, lato pagina** (sicurezza, bassa, punto 3; si fa con il punto 2) — piccolo.
- **Macchina di salvataggio degli editor nella classe base** (3) — medio; conviene dopo i punti 1 e 2.
- **Rilettura e cambio mese nella classe base** (6) — piccolo.
- **`Carica` di CollectionDetail spezzato** (7) — piccolo.
- **Guardia sulla data in un punto solo** (8) — piccolo, ma serve prima la scelta del confine.
- **Rimandi nei commenti per nome, non per riga** (20) — piccolo.

### Shared e Layout
- **Prova sulla ricreazione della pagina, poi eventuale pulizia delle difese** (11) — piccolo la prova, medio la pulizia.
- **Griglia e RecensioniElemento più leggibili** (9, 10, 21) — medio.
- **Tutorial, un solo punto d'uscita** (22) — piccolo.

### Models e radice
- **Classe base per le colonne di sola lettura** (12) — medio per la prova in Release; piccolo il ripiego sui commenti.
- **Pulizie del contenitore dei servizi e dei modelli** (13, 23, 24, 25) — piccolo.

### wwwroot
- **Colori e selettori del foglio di stile derivati dalle variabili** (15, 16) — medio.
- **`disegna` del grafo spezzato e calcoli inutili tolti** (14, 26) — medio.
- **Commenti-cronologia nel foglio di stile** (27) — piccolo, ma è una decisione dell'utente.
