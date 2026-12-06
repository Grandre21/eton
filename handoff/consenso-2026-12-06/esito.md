# Esito del panel di consenso — 2026-12-06

4 voci, 48 agenti (tre seggi per voce: fatti, configurazione, secondo parere; un relatore riassume; al più tre tornate).

**Il panel propone, non applica.** Nessun file del progetto è stato modificato dal panel. Ogni passo qui sotto parte solo dopo la risposta dell'utente o, dove è detto, come scelta del coordinatore «da ratificare».

Oggetti originali: `01-strada.md`, `02-direzione-grafica.md`, `03-ai-e-servizi-esterni.md`, `04-chiusura-codice-e-console.md` in questa cartella. Dati grezzi: uscita del workflow del panel (file temporaneo della sessione, non conservato nel progetto).

## Sintesi

| Voce | Esito | Raccomandazione in una riga |
|---|---|---|
| 01 strada | Accordo sull'impianto alla tornata 3, dissensi di dettaglio | Primo goal «pronti a invitare» (S1 e S3 in una migrazione, backup, informativa, email); grafica dopo, a direzione scelta; cruscotto, drawer, spunte e console rinviati. |
| 02 direzione grafica | Accordo sull'impianto alla tornata 3, dissensi di dettaglio | Base B (libro mastro), grafo nuovo solo in home, da C tre componenti e niente vetro; tutto in un quarto file D da far approvare all'utente. |
| 03 AI, Drive, Keep | Accordo sull'impianto alla tornata 3, dissensi di dettaglio | AI senza collegamenti (copia e incolla alla soglia del rilascio); Drive invariato, dopo gli allegati; Keep senza sincronizzazione, «Condividi» come domanda aperta. |
| 04 chiusura del codice e console | Accordo sull'impianto alla tornata 3, dissensi di dettaglio | Un solo trasloco: sito su Cloudflare, prova di accesso, poi repository privato; console oggi solo email, nota e query in DBeaver. Il momento lo sceglie l'utente. |

Nota: per tutte e quattro le voci la versione finale è la «proposta con modifiche», che recepisce le correzioni della tornata 3 e **non è stata rivotata**.

Nota tecnica: il sistema del panel ha segnalato che l'uscita del seggio configurazione sulla voce 04 (tornata 1) conteneva testo a forma di istruzione (riferimenti a `settings.json`), neutralizzato. Nel contenuto finale non c'è nessuna modifica a `settings.json` né ai permessi: lo si riporta solo per trasparenza.

---

## 01 — La strada dei prossimi goal

**Esito:** accordo sull'impianto alla tornata 3, con dissensi di dettaglio. **Fondatezza:** parziale.

In breve: il passo «due persone vere» scelto il 12 novembre non è mai partito, e il difetto degli inviti è ancora aperto (un membro espulso rientra col vecchio codice, *S1*). La lista di stanotte è la lista del 12 novembre ricopiata quasi parola per parola, quindi non è un ordine nuovo. Il panel tiene l'ordine del 12 novembre, ma cambia la porta: non più «una seconda persona ha usato l'app», ma «l'app è pronta a invitare», che non aspetta nessuno.

### La proposta (versione finale, non votata)

1. Nessun file si modifica prima delle risposte dell'utente alle voci A e B della scheda.
2. Spec di prodotto (`docs/superpowers/specs/2026-09-10-modello-prodotto-design.md`, tabella «La sequenza in vigore», righe 719-722): dopo il sì alla voce A, la riga 4 diventa «Pronti a invitare» con la porta «app pronta a invitare»; la riga 5 resta la grafica, dopo. La sotto-sequenza interna del goal grafico non entra nella spec.
3. `handoff/PIANO.md` riga 78: non si sostituisce con il goal nuovo. Le unità di stanotte non fatte restano, con stato BLOCKED e motivo «rinviata dal consenso al goal dopo pronti a invitare». Il goal nuovo vive nella spec.
4. Primo goal, nucleo certo: S1 (codice d'invito visibile e cambiabile solo dal proprietario, con rotazione; oggi è mostrato a ogni membro in `Pages/SpaceDetail.razor:78-84`) e S3 (l'ex membro non scrive più), in un'unica migrazione. La migrazione è uno script SQL che lancia l'utente da DBeaver: va in «Aspetta te» col testo pronto.
5. S4 (limiti di dimensione dei campi) entra nella stessa migrazione solo se non la allarga; altrimenti va alla soglia del rilascio.
6. Foto profilo dei membri (rilievi 2 e 3 del check-up, bassi): non è solo SQL, tocca anche `Services/SpaceRepository.cs:125`, `Pages/SpaceDetail.razor:98`, `Pages/CollectionDetail.razor:131`. Entra solo come voce da ratificare e non conta nel criterio «una sola migrazione». La protezione degli script (*CSP*) manca e resta fuori dal primo goal.
7. Backup pianificato con ripristino provato, informativa con cancellazione dell'account, email per le segnalazioni: restano dentro «pronti a invitare», come nella lista del 12 novembre. Il backup si verifica prima del brief con `doc-checker`; solo se serve un servizio esterno o uno strumento nuovo si chiede all'utente quella cosa sola.
8. Console dentro l'app: rinviata al goal dopo. Fino al rilascio, email e query in DBeaver (dettaglio nella voce 04). Registrata da ratificare, senza popup.
9. Goal grafico: parte solo dopo «pronti a invitare» e solo a direzione scelta dall'utente. Sotto-sequenza proposta (drawer con attesa visibile, spunta cliccabile nelle note, cruscotto per ultimo): ipotesi da ratificare dal coordinatore.
10. Chiusura del codice e cambio di indirizzo: voce B della scheda, posta una sola volta insieme alla voce 04.
11. Memoria `piano-prodotto-nove-fasi.md` riga 17: si allinea dopo il sì alla voce A (la frase «non va più rimandata dopo gli invitati» contraddice la spec riga 722 ed è una nota di un agente, non una scelta dell'utente).
12. Check-up: `handoff/check-up/2026-12-06/rapporto.md` esiste e indica S1 come unico rilievo alto. Prima dei brief il coordinatore ricontrolla i numeri di riga citati. La copertura su Services, Pages e Shared è parziale e va detta nella scheda.
13. `.github/workflows/deploy.yml:9-11` ha `contents: read`, `pages: write`, `id-token: write`: l'analisi che parla di «permessi di scrittura su tutto il workflow» va corretta.
14. L'obiettivo del goal nuovo non lo scrive il capo: elenca i candidati, la frase la scrive l'utente in chat.
15. Il resoconto di chiusura dichiara le voci della lista non fatte come «rinviate dal consenso».
16. La scheda ha due voci (A e B), ciascuna con «Dove siamo» e «Se non rispondi», e la riga `tech-advisor:` in fondo.
17. Nessun codice di cruscotto, drawer, spunte o console nel primo goal.

### Chi dissente su cosa

- **Fatti:** d'accordo; chiedeva che la foto profilo non fosse trattata come solo SQL e che i numeri di riga del rapporto fossero ricontrollati. Accolto. In tornata 2 chiedeva una data di ripiego per «due persone vere»: respinta, perché la nuova porta non aspetta nessuno.
- **Configurazione:** voleva **tre** voci nella scheda, con il backup come voce C (è una dipendenza nuova). **Non accolto**: la versione finale ne tiene due e chiede il backup solo se `doc-checker` trova un servizio o uno strumento nuovo. È il dissenso residuo principale.
- **Parere:** d'accordo; le sue tre correzioni (direzione grafica all'utente e non al coordinatore, backup già scelto il 12 novembre, riga 78 di PIANO.md non sostituita) sono tutte accolte.

### Cosa decide l'utente

1. Voce A (scheda): l'ordine del 12 novembre vale nella forma «pronti a invitare», con cruscotto, drawer, spunte e console rinviati al goal dopo, anche se stanotte avevi scritto «falli fino a completamento»? Sì / no.
2. Voce B (scheda): chiudere il codice e cambiare indirizzo adesso, prima degli inviti, oppure al rilascio come avevi deciso il 12 novembre? Adesso / al rilascio. (Se dopo, il costo è un messaggio a 2-4 persone.)
3. In chat: scrivi tu la frase dell'obiettivo del primo goal? Sì, la scrivo io (obbligatorio per regola).
4. In chat, come «Aspetta te»: scegli tu la direzione grafica (A, B, C) e quanto tema «neural» in tabelle ed elenchi, prima di qualsiasi codice grafico? Vedi voce 02.
5. In chat, non bloccante: hai già una persona disposta a fare da secondo membro? Sì / no.

---

## 02 — Direzione grafica

**Esito:** accordo sull'impianto alla tornata 3, con dissensi di dettaglio. **Fondatezza:** parziale.

**Raccomandazione del panel: una combinazione con B come base.** Impaginazione di B (libro mastro), grafo categorie-budget ispirato ad A solo nella home (disegno nuovo), dal C solo tre idee di componente, niente vetro sfocato e niente rete animata dietro le cifre. Nessuno dei tre file mostra questa combinazione, quindi serve un quarto file D da far approvare all'utente.

### La proposta (versione finale, non votata)

1. Raccomandazione condizionata ai titoli con le grazie (*serif*):
   - se sì: base B con serif di sistema, e si decide insieme la deroga alla regola «Inter scrive la prosa» (`wwwroot/css/app.css:30`);
   - se no: base B con titoli in Inter (angoli vivi, sezioni separate da linee, etichette in maiuscolo monospazio, scala dei titoli di B), senza deroga;
   - ripiego solo se l'utente rifiuta anche l'impaginazione di B: aspetto di oggi più filo e grafo.
2. Tema neurale in home: il grafo categorie-budget è un disegno nuovo, in una scheda sua. Da `wwwroot/js/grafo-spazio.js` si ricopiano solo le protezioni (densità dei pixel al massimo 2, pausa fuori schermo, passo di 50 ms, colori presi dal foglio di stile). Serve una regola di disposizione per un numero qualsiasi di categorie e uno stato vuoto per chi non ha budget. Il grafo dello spazio in `Pages/Benvenuto.razor:138` non si tocca.
3. Registro delle spese: niente animazione di sfondo (*canvas*). Si usa il filo di B, un gruppo alla volta, più visibile a riposo (oggi opacità 0.22, e su telefono non c'è il passaggio del mouse). Mai dietro cifre e tabelle. Stati vuoti e caricamento vanno disegnati: oggi nessun mockup li mostra.
4. Da C si prendono solo: categorie a pillola nel cassetto, maniglia del cassetto, pallino «nuovo» sugli avvisi. Non si prendono rete di sfondo, vetro sfocato (*backdrop-filter*) né ombre animate. Le schede restano piene su #121212.
5. Correzioni oggettive da fare in D senza chiedere:
   - blu solo dove si preme (etichette di sezione di B in grigio, filo solo verde, barra del mese corrente di C in verde);
   - cifre in Plex Mono come oggi (A e C le hanno in Inter);
   - ingressi con il tetto alla sesta riga come oggi (A non ha tetto; B parte col contenuto invisibile);
   - misure fuori scala (10, 11, 11.5, 14 px) riportate ai gradini della scala;
   - nomi di variabili del foglio di stile con i valori del foglio di stile, non quelli dei mockup;
   - una sola convenzione per la percentuale dei budget (C mostra 82% e 18% per lo stesso budget).
6. Scelte di gusto, mostrate in D con il valore di oggi come default: micro-etichette 11 o 12 px; durata degli ingressi 380 ms (oggi) o 700-750 ms (mockup); percentuale speso o rimasto. Se l'utente risponde, la risposta si trascrive con la data; solo se D esce senza risposta su una di esse, quella va in DECISIONI da ratificare.
7. Riferimenti Copilot Money, Monarch, Lunch Money: da ratificare in DECISIONI. Le loro misure restano a margine e non entrano in un brief come specifica.
8. File D: `handoff/direzione-visiva/D-<nome>.html`, documento e non codice, scritto dalla sessione con l'utente e mostrato nel browser integrato. Il coordinatore notturno non lo scrive.
9. La guida (`docs/direzione-visiva.html` e `.md`) parte solo dopo il sì dell'utente su D, trascritto con la data. Gli scartati vanno in `storico/`. Se nessuna guida si scrive, DECISIONI riporta «nessuna guida: <motivo>» da ratificare.
10. Nel riporto all'utente: oggi la guida non esiste; la «direzione approvata» del 13 agosto non ha un documento che la sostenga; il vetro è escluso; restano non misurati il costo del vetro sui telefoni deboli, le prestazioni del grafo e la resa del serif su Android (da affidare a una prova dal vivo).
11. Tre domande in chat, chiuse e a freddo (vedi sotto).

### Chi dissente su cosa

- **Fatti:** approva. Nota solo un numero di riga (il passo a 50 ms è alla riga 178, non 181), già corretto. In tornata 1 proponeva di riusare il grafo esistente come disegno: superato, perché quel file non riceve budget.
- **Configurazione:** non voleva righe «da ratificare» per scelte che l'utente fa già cliccando D (dopo sette giorni diventerebbero un falso allarme). Accolto.
- **Parere:** voleva che il «no» al serif non buttasse via tutta l'impaginazione di B. Accolto. Resta una piccola incoerenza segnalata da lui e non sistemata: i 380 ms compaiono sia fra le correzioni senza domanda (passo 5) sia fra le scelte di gusto (passo 6). Va letto così: il tetto alla sesta riga è una correzione, la durata è una scelta.
- Dubbio non risolto (parere, tornata 1): il gusto dichiarato dell'utente (luce additiva su nero, sito SLY) è più vicino ad A che a B, e B potrebbe sembrargli troppo austera. È una preferenza, senza prova: la giudica l'utente cliccando.

### Cosa decide l'utente

1. Titoli, dopo aver aperto B nel browser: B con le grazie, B senza grazie (titoli in Inter), oppure schede arrotondate come oggi con filo e grafo? Una delle tre.
2. Se scegli le grazie: accetti che il carattere cambi da un dispositivo all'altro, oppure vuoi un file di carattere servito dall'app (è una dipendenza, serve un sì a parte)? Una delle due.
3. Quanto spingere il tema neurale: solo home e filo nel registro, oppure anche stati vuoti, caricamento e selettore dello spazio? Una delle due. Resta fermo «mai dietro cifre e tabelle».
4. Quando D è pronto: approvi D così com'è, oppure scegli uno dei tre file già scritti? Una delle due.
5. Scelte di gusto, cliccando D: micro-etichette 11 o 12 px? Ingressi 380 o 700-750 ms? Percentuale dei budget speso o rimasto?
6. Da ratificare in DECISIONI: confermi i tre siti di riferimento (Copilot Money, Monarch, Lunch Money)? Sì / no.
7. Vetro sfocato di C: confermi l'esclusione? Sì / no (se lo vuoi, lo chiedi per iscritto sapendo il costo sui telefoni deboli).

---

## 03 — AI, Drive e Keep

**Esito:** accordo sull'impianto alla tornata 3, con dissensi di dettaglio. **Fondatezza:** parziale.

In breve: le tre conclusioni dell'analisi reggono (AI senza collegamenti ora, Drive dopo gli allegati e solo nello spazio personale, nessuna sincronizzazione con Keep). Due errori dell'analisi vanno corretti: la chiave di una AI tenuta su un server non è «già rifiutata» dalla spec (non è né rifiutata né prevista); e il rifiuto di tenere la chiave nel browser è una scelta di Eton, non una regola di OpenRouter. «Sicuro al 100%» non si può promettere: tre frasi precise sì.

### La proposta (versione finale, non votata)

1. Correggere `handoff/analisi-2026-12-06/prodotto.md` righe 46-49:
   - sulla chiave: il §3.3 della spec rifiuta il proxy generico e ammette la chiave dell'utente solo per un fornitore di dati del catalogo (fase 8.2, custodia in Supabase Vault). Una chiave di AI su un server non è né rifiutata né prevista: sarebbe una forma nuova, con i rischi delle righe 402 e 151-152 della spec;
   - sul browser: la guida di OpenRouter ammette la chiave nel browser (dato da ricerca web, pagina non riletta per intero). Il rifiuto è una scelta di Eton, per il rischio di una chiave che addebita affidata a un progetto di una persona sola e per la protezione degli script (*S2*) che ancora manca.
2. Aggiungere nella spec, §6, un blocco datato 6 dicembre 2026:
   - AI: alla soglia del rilascio, dentro esportazione e importazione già previste, un tasto «Copia i dati del mese» e un «Incolla le righe» con anteprima e conferma; nessun collegamento; la lettura diretta (fase 3-bis) resta ferma. OpenRouter non entra nel piano;
   - tasto «Copia i dati» solo nello spazio personale (da ratificare);
   - Drive: invariato rispetto al 12 novembre, dopo gli allegati, nello spazio personale, dopo S2; permesso limitato ai file scelti (*drive.file*), tenuto solo in memoria; come Google tiene il permesso accanto alla sessione di Supabase è a memoria, da verificare prima di costruire;
   - Keep: sincronizzazione fuori. La strada «Condividi» si scrive «aperto, da chiedere».
3. Informativa: oggi non esiste una pagina. Le tre frasi sono bozza per «pronti a invitare» e non si pubblicano senza il sì esplicito dell'utente:
   - «Eton non manda i tuoi dati a nessuna AI: li porti tu, col tuo account.»
   - «L'AI non scrive mai da sola: ciò che incolli lo confermi tu.»
   - «Oggi Eton non custodisce chiavi né password di altri servizi» — da verificare prima di pubblicare: Eton entra con Google e salva la sessione nel browser (`Services/SupabaseService.cs:83` e `:185`); se nella sessione salvata resta il permesso di Google, la frase si riscrive o si toglie.
4. In `handoff/PIANO.md`: in DECISIONI, «da ratificare», solo la scelta sull'AI e il tasto «Copia» nello spazio personale. In APERTO, senza marcatore, le domande su Keep e sulle frasi dell'informativa, da porre in chat una alla volta. Tolte: la domanda su Drive (già ratificata il 12 novembre) e quella sulla chiave di AI su server (si riapre solo se l'utente la chiede).
5. Nessun file di codice o configurazione cambia in questa fase. Le fonti web (OpenAI, OpenRouter, Keep, Gemini Nano, consenso di Google) restano verificate solo con ricerca.

### Chi dissente su cosa

- **Fatti:** voleva che la frase su OpenRouter non attribuisse a Eton un «divieto» che la spec non scrive. Accolto.
- **Configurazione:** approva così com'è.
- **Parere:** voleva in DECISIONI solo le scelte prese, e Keep e informativa in APERTO; e la seconda frase di promessa marcata «da verificare». Entrambi accolti.
- Residui: in tornata 1 fatti e configurazione restavano su «Keep mai»; «Condividi» non è adottato, è solo una domanda. La pagina di OpenRouter non è stata riletta per intero.

### Cosa decide l'utente

1. AI: resta ferma la lettura diretta, e alla soglia del rilascio bastano «Copia i dati del mese» e «Incolla le righe», senza collegamenti? Sì / no (da ratificare; chiude anche la riga 696 della spec).
2. Il tasto «Copia i dati» solo nello spazio personale? Sì / no, anche negli spazi condivisi (da ratificare; tecnicamente non cambia nulla).
3. Keep: un tasto «Condividi» nei due sensi, un gesto alla volta e senza sincronizzazione, risponde a ciò che volevi? Sì / no.
4. Tu e gli invitati usate Android o iPhone? (Su iPhone il ritorno da Keep a Eton non funziona.)
5. Le tre frasi di promessa vanno bene come bozza per l'informativa, da pubblicare solo col tuo sì? Sì / no.
6. Accetti che un dato copiato e incollato in una AI di terzi esca dal perimetro di Eton, senza garanzie da parte nostra? Sì / no.

(Non è una decisione tua: se la verifica trova il permesso di Google nella sessione salvata, la seconda frase si riscrive o si toglie.)

---

## 04 — Chiusura del codice e console

**Esito:** accordo sull'impianto alla tornata 3, con dissensi di dettaglio. **Fondatezza:** parziale.

In breve: un solo trasloco a 0 euro al mese (repository privato su GitHub, sito su Cloudflare), con il sito vecchio acceso fino alla prova di accesso. Il trasloco cambia più dell'indirizzo: il file di pubblicazione, il file 404, gli indirizzi di ritorno di Supabase, il README. Il motivo più forte per farlo adesso: nel repository pubblico c'è l'analisi di sicurezza con gli otto difetti aperti. La chiusura nasconde la mappa, non cura i difetti. Console: oggi nessun codice e nessun ruolo di amministratore.

### La proposta (versione finale, non votata)

1. Prima di tutto, `doc-checker` verifica sulla documentazione di Cloudflare e GitHub: Pages o Workers per un sito statico; uso commerciale e banda; tetto di 500 pubblicazioni; comportamento con e senza il file 404 sulle rotte interne; la regola di GitHub per cui i segreti non si usano direttamente nella condizione di un passo. Esito: una scelta di prodotto scritta, prima di chiedere l'account.
2. Codice, preparato anche di notte ma **non inviato**, in un commit solo:
   - `.github/workflows/deploy.yml`: lancio solo manuale; via la correzione del percorso `/eton/` (riga 36), `.nojekyll` (riga 44) e la pubblicazione su GitHub Pages (righe 46-58); permessi ridotti a sola lettura; azioni fissate a una versione precisa (chiude S6); passo Cloudflare inerte senza segreti, con i segreti passati come variabili d'ambiente; commenti superati riscritti;
   - `wwwroot/404.html` tolto dal sorgente, mai dalla cartella pubblicata (il service worker scarica ogni `.html` con controllo d'integrità);
   - lo script di ripristino in `wwwroot/index.html` resta; si riscrivono i commenti che citano il 404;
   - nessun file di intestazioni in questo commit; il README non entra.
3. In `handoff/PIANO.md`, DECISIONI «da ratificare»: la console esce dalle unità di stanotte (riga 78); la pubblicazione automatica è sospesa dal commit del passo 2 fino al passo 9; il commit resta in attesa e si invia solo con l'utente presente. È un'eccezione all'autorizzazione permanente di inviare su main, da ratificare.
4. Gesto dell'utente 1: aprire l'account Cloudflare e creare il progetto. Esito: c'è un indirizzo di prova.
5. Gesto dell'utente 2: creare un gettone limitato e metterlo, con l'identificativo dell'account, fra i segreti del repository. Esito: i due nomi compaiono, i valori no.
6. Con l'utente presente: si controlla che il commit in attesa non porti altro, si invia, si lancia il workflow a mano. Esito: il sito nuovo risponde, e un indirizzo interno ricaricato non rimbalza sulla radice.
7. Gesto dell'utente 3, pannello Supabase: aggiungere il nuovo indirizzo fra quelli di ritorno, lasciando il vecchio; l'indirizzo principale (*Site URL*) non si cambia ancora. Su Google nessun gesto (il ritorno passa da Supabase, `SupabaseService.cs:183-189`), salvo se la prova fallisce.
8. Gesto dell'utente 4: accesso con Google dal nuovo indirizzo e reinstallazione dell'app sui propri dispositivi. Se fallisce, il sito vecchio è ancora acceso.
9. Dopo la prova riuscita, l'esecutore in un commit: README aggiornato (righe 4, 24, 28, 104-112); pubblicazione automatica rimessa a ogni invio su main, ora verso Cloudflare; prova con un invio. Il test `OAuthCallbackTests.cs` non si tocca (usa un indirizzo finto).
10. Gesto dell'utente 5: contare le copie pubbliche (*fork*) e annotare il numero.
11. Gesto dell'utente 6, solo dopo 8 e 9: rendere privato il repository. Esito: il vecchio indirizzo non risponde più. Poi in Supabase il nuovo indirizzo diventa il principale e il vecchio si toglie.
12. Dopo la chiusura, in un cambio separato con la sua prova: file di intestazioni con la protezione degli script (S2), sintassi verificata da `doc-checker`.
13. Console adesso: nota di Eton con le caselle a mano, email per le segnalazioni, conteggi con una query salvata in DBeaver (`docs/sql/<data>_<slug>_in_<destinazione>.sql`, la lancia l'utente). Nessun codice, tabella, regola o ruolo nuovo.
14. Al rilascio, dopo S1 e la fase 5: tabella di segnalazioni dove l'utente può solo inserire, con tetti di lunghezza e numero al giorno; se l'utente vuole la pagina, una funzione che restituisce solo numeri e testo delle segnalazioni; mai una lettura dell'amministratore su spese, note e budget (spec riga 580).

### Chi dissente su cosa

- **Fatti:** voleva l'elenco completo delle righe del README da aggiornare. Accolto. Segnalato come non verificato: chi riceve davvero il codice d'invito (filtro del database dietro `SpaceDetail.razor:78-84`).
- **Configurazione:** voleva rimettere la pubblicazione automatica **dopo** la chiusura del repository (gesto 6). **Non accolto**: vince il parere, che la rimette subito dopo la prova di accesso, così il sito resta fermo il meno possibile.
- **Parere:** voleva che il commit del workflow non arrivasse su main prima che Cloudflare fosse pronto, e che la pubblicazione automatica tornasse in modo esplicito. Accolto.
- Punto aperto: un commit tenuto in locale verrebbe inviato insieme a qualunque altro invio su main. Il passo 6 chiede di controllarlo prima, ma il rischio resta finché l'attesa dura.

### Cosa decide l'utente

1. Chiudere il codice adesso o alla soglia del rilascio (come avevi deciso il 12 novembre)? Adesso / al rilascio. Posizione tecnica dei seggi: adesso. La risposta si registra in chat come decisione nuova.
2. Prodotto Cloudflare: Pages o Workers? Si sceglie dopo la verifica di `doc-checker`, prima del gesto 1.
3. Apri tu l'account Cloudflare e metti gettone e identificativo nei segreti del repository, un passo alla volta? Sì / no.
4. Indirizzo del sito: sottodominio gratuito di Cloudflare o dominio proprio (circa 10-15 euro l'anno, stima a memoria)? Uno dei due; conviene deciderlo prima di invitare.
5. Dopo il trasloco, pubblicazione automatica a ogni invio (proposta) o a mano? Una delle due.
6. Email per le segnalazioni: quella personale o una dedicata?
7. Cose da migliorare: in una nota dentro Eton o nell'elenco delle attività del repository privato? Una delle due.
8. Al rilascio: pagina di controllo nell'app o solo DBeaver? Una delle due.
9. Confermi nessun ruolo di amministratore nel database prima della chiusura di S1 e della fase 5? Sì / no.
10. Fai tu, di persona e passo per passo, i gesti sul pannello Supabase e sugli indirizzi di ritorno? Sì / no.
