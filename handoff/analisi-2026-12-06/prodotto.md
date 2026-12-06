# Analisi di prodotto — 2026-12-06

Autore: `tech-advisor`, su incarico del coordinatore, notte autonoma del 2026-12-06. Base: spec del 2026-09-10 (§6 e
§7), `docs/superpowers/specs/2026-11-12-analisi-prodotto.md`, `2026-11-12-analisi-sicurezza.md`, codice (elenchi e
ricerche), `git log` dal 12 novembre. È un parere: le scelte restano dell'utente.

## A. Verdetto

- **Come registro: sì.** Spese, ricorrenti, rate, entrate, budget (seconda passata chiusa il 20 novembre), note,
  collezioni e spazi condivisi esistono e reggono (18 pagine in `Pages/`, 11 migrazioni).
- **Come guadagno: fermo dal 12 novembre.** Il passo «due persone vere», scelto allora dall'utente, non è stato
  fatto: nessun backup pianificato (in `.github/workflows/` c'è solo `deploy.yml`), nessuna informativa né
  cancellazione dell'account, nessun commit dopo il 12 novembre su inviti, protezione degli script (CSP) o backup.
- **Il rilievo di sicurezza più grave è ancora aperto**: un membro espulso rientra con lo stesso codice d'invito
  (S1, `docs/superpowers/specs/2026-11-12-analisi-sicurezza.md:29`). Va chiuso prima di invitare chiunque.
- **La lista del 6 dicembre è quella del 12 novembre, quasi parola per parola** (spec §6, «Richieste del 12 novembre»):
  ogni voce ha già una collocazione. Va chiesto se le risposte di allora valgono ancora.
- **Critica al piano di stanotte**: metteva fra le unità cruscotto, drawer, note e «console dell'amministratore»,
  saltando «due persone vere» e anticipando la console, che la spec colloca alla soglia del rilascio. Il lavoro va dove
  è più piacevole, non dove si misura (debolezza n. 5 dell'analisi del 12 novembre).
- La guida grafica chiesta stanotte è legittima: è un documento. Il codice che ne discende può aspettare un secondo
  essere umano dentro l'app.
- **Cosa manca di più**: un utente che non sia l'autore. Nessuna delle voci della lista lo porta.

## B. Le voci della lista

| Voce | Parere | Quando |
|---|---|---|
| Home come cruscotto | Fattibile nel solo browser, grafici disegnati a mano in SVG (nessuna libreria). Gli avvisi si calcolano all'apertura; le notifiche a telefono chiuso vorrebbero un server: no. Costo zero, giorni. I calcoli puri («più o meno del mese scorso», «ultima rata») si possono scrivere prima, coi test | dopo «due persone vere», passo della grafica |
| Drawer o modale con attesa | Il blocco del doppio invio c'è già nel codice (stato «occupato» e pulsanti disabilitati), manca il segno che si vede. Proposta: far nascere l'identificativo della spesa all'apertura del drawer, così un secondo invio lo respinge il database (da riverificare in `Services/ExpenseRepository.cs`) | prima unità a guida approvata |
| Registro e tema «neural» nell'app | Il grafo oggi è solo in vetrina (`Shared/GrafoSpazio.razor`). Non dietro tabelle e cifre (contrasto, prestazioni sui telefoni); bene in home, stati vuoti, caricamento, selettore dello spazio. Quanto spingerlo è una preferenza dell'utente | ora come guida, il codice con la grafica |
| AI col proprio account | Vedi sotto | «copia per la tua AI» alla soglia del rilascio; collegamento dopo |
| Drive degli utenti | Fattibile dal solo browser col permesso ristretto ai file scelti (`drive.file`) e il selettore di Google (a memoria). La schermata di consenso pubblicata chiede informativa e dominio verificato (a memoria). Un file nel mio Drive gli altri membri non lo vedono: solo spazio personale. Un fornitore solo | dopo gli allegati, invariato |
| Google Keep | L'API ha solo crea, leggi, elenca, cancella e permessi, nessuna modifica (verificato: https://developers.google.com/workspace/keep/api/reference/rest); è pensata per gli amministratori aziendali (verificato: https://developers.google.com/workspace/keep/api/guides). Una sincronizzazione nei due sensi non si scrive. I collaboratori Eton li ha già negli spazi condivisi | mai (resta al §7) |
| Note con spunte e formattazione | Le caselle sono già disegnate, non cliccabili (`Services/MarkdownRenderer.cs`). Spunta cliccabile: lavoro piccolo, deve passare dal controllo di versione (due membri sulla stessa nota). Barra di pulsanti che inseriscono Markdown: giorni. Un editor «come Word»: no | spunta subito dopo «due persone vere», barra dopo |
| Console dell'amministratore | Tre cose: «cose da migliorare» = una nota con spunte nello spazio personale; segnalazioni = per 2-4 invitati basta un indirizzo email, la casella nell'app alla soglia del rilascio; controllo di gestione = una query salvata in DBeaver (utenti, spazi con due membri attivi nel mese). Un ruolo privilegiato nel database sopra dati economici altrui, con S1 aperto, è un rischio | ora email e query; pagina nell'app al rilascio |

### AI «col proprio account»: cosa esiste oggi

- **OpenAI**: «Sign in with ChatGPT» fa spendere il piano dell'utente in app terze (verificato:
  https://developers.openai.com/siwc, che rimanda a «Request a client ID»); per le app commerciali è una prova limitata
  a partner scelti (fonti terze: https://www.eesel.ai/blog/sign-in-with-chatgpt, https://thenewstack.io/sign-in-with-chatgpt/).
  Non è alla portata di Eton oggi.
- **Anthropic**: nessun login a Claude da app terze (a memoria). **Google Gemini**: chiave dell'utente; l'OAuth
  addebita il progetto dello sviluppatore (a memoria).
- **OpenRouter**: l'unico login self-service; rilascia una chiave addebitata all'utente, ma la sua documentazione vieta
  di tenerla nel browser e la vuole cifrata su un server (verificato:
  https://openrouter.ai/docs/guides/overview/auth/oauth). Eton non ha un server né la protezione degli script (S2):
  nel browser è vietata, sul server sarebbe custodia di chiavi altrui, già rifiutata al §3.3.
- **Chiave incollata dall'utente**: stesso problema.
- **Modello dentro il browser** (Chrome, Gemini Nano): i dati non escono dal dispositivo, ma solo Chrome su hardware
  adeguato, e l'italiano non è fra le lingue servite (fonte terza: https://www.webml.ai/articles/prompt-api-web-pages-chrome-148).
- **Il verso opposto** (fase 3-bis): l'AI dell'utente legge Eton in sola lettura; bloccato dalla beta del server OAuth
  di Supabase (non riverificato).

**«Sicuro al 100%» non esiste.** Si può promettere: Eton non custodisce chiavi né token altrui; nessun dato esce senza
un gesto esplicito e una riga che dice cosa va a chi; l'AI non scrive mai da sola; solo spazio personale.
**Raccomandazione — strada non elencata**: alla soglia del rilascio, «Copia i dati del mese per la tua AI» (testo
negli appunti) e «incolla le righe» sopra l'importazione CSV già prevista. Nessuna chiave, giorni di lavoro. Mai la
chiave nel browser.

## C. Sequenza raccomandata

1. **Inviti sicuri** (S1 e S3): un membro espulso non rientra col vecchio codice, il proprietario lo cambia da una schermata.
2. **Due persone vere**: un backup ripristinato una volta, una pagina di informativa, una seconda persona che registra
   una spesa in uno spazio condiviso.
3. **Guida grafica approvata** (accanto a 1 e 2): l'utente sceglie una direzione e il livello del tema «neural».
4. **Grafica, prima tranche**: drawer o modale con attesa visibile, home con due grafici e tre avvisi, spunte nelle note.
5. **Soglia del rilascio**: CSV, vetrina che si apre senza caricare l'app, donazioni, resto della lista di sicurezza,
   casella delle segnalazioni, «copia per la tua AI».
6. **Misura**: spazi con due membri attivi nel mese; da lì la fase 6.

## D. Domande per l'utente

1. La lista del 6 dicembre è quella del 12 novembre: le risposte di allora valgono ancora? sì / no
2. «Due persone vere» prima del codice di cruscotto e drawer, come scelto il 12 novembre? sì / no
3. C'è già una persona disposta a fare da secondo membro questa settimana? sì / no
4. Tema «neural»: solo in home, stati vuoti e caricamento, o anche dentro tabelle ed elenchi?
5. AI: per ora basta «copia i dati per la tua AI / incolla le righe», senza collegamenti? sì / no
6. Console: fino al rilascio vanno bene email più una query in DBeaver? sì / no
7. Aspettativa: «Eton si paga da sola e poi qualcosa», non uno stipendio? sì / no
8. Soglia che apre le decisioni sul denaro: 10 oppure 25 spazi con due membri attivi nel mese?

Confidenza: alta su A, su Keep e su «mai la chiave nel browser»; media su OpenAI e sul modello nel browser (fonti
terze); bassa su fisco e GDPR.
