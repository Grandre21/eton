# Consenso del 2026-12-14: Muse e Eton

Oggetto: la roadmap di Muse (`C:\Users\Andre!\Downloads\eton-muse-roadmap.pdf`, 19 pagine) e la richiesta dell'utente
(chat 2026-12-14): Muse legge i pagamenti Google Pay e li segna in Eton, ha uno spazio per le note, crea recensioni,
ed Eton si presenta come strumento di Muse. Vincolo: «vorrei rimanere al 100% sicuro».

Panel: 4 voci, 48 agenti, nessun errore. Tutte e quattro: **accordo sull'impianto alla terza tornata**, con modifiche
di dettaglio non votate (sotto). Nessuna modifica alla configurazione. Il panel propone, non applica: nulla è stato
costruito.

## Punti comuni a tutte le voci
- Il «100% sicuro» non esiste: si promette un **danno massimo limitato** (un solo spazio, sola creazione, tetto
  giornaliero, revoca, registro) e lo si prova con uno script di verifica.
- Niente chiave amministrativa (service role), niente account Google per l'API, niente lettura dei dati reali.
- La porta per Muse è una funzione del database chiamabile dal ruolo pubblico (anon) con una chiave generata da Eton
  (almeno 128 bit, salvata solo come impronta, 90 giorni, revocabile). È la **prima eccezione** alla regola
  «anon non può nulla» (`supabase/migrations/..._initial_schema.sql:294-297`) e va vincolata: stessa risposta per
  chiave sbagliata/scaduta/revocata, la funzione ricava spazio e pagante dalla chiave, ricontrolla a ogni chiamata
  che il titolare sia ancora membro, tetto di scritture contato dentro la funzione, anon esegue solo quella funzione
  e non ha privilegi sulle tabelle (verificato con `has_function_privilege`).
- La roadmap parla di «collezione pagamenti» con `amount_cents`/`method`/`note`, che in Eton non esistono: le spese
  vere stanno in `expenses` (importo con due decimali, descrizione, categoria, data; nessun metodo di pagamento).

## Voce 1 — Google Pay → spesa (muse-google-pay)
Non pronta per costruire: nessuna fonte Google Pay verificata. Strada che regge: Muse crea solo **proposte**; la
spesa nasce quando l'utente la conferma in Eton. Fonti escluse: tutte le notifiche, Gmail, open banking. Fonti
possibili: (a) l'utente inoltra a mano a Muse; (b) un'app di automazione sul telefono manda a Eton (è una dipendenza
e un terzo in più). Prima: compilare i segnaposto della pagina Privacy (`Pages/Privacy.razor` righe 30, 44, 52).
Passo 0 dell'utente: dire quale Muse è, chi è il suo fornitore e cosa fa dei dati, e mostrare cosa contiene una
notifica vera di Wallet.

## Voce 2 — Accesso di Muse (muse-accesso-eton)
Un token per un utente e uno spazio, un solo permesso (creare spese), prima in locale, poi spazio di prova con dati
finti, poi quello vero (raccomandato il Personale). Doppioni decisi sul registro, non sulla spesa. Il segreto lo
genera lo script nel SQL Editor e compare una volta sola nel risultato: nessun agente lo vede, non entra in un file.
Domanda da fare a Muse per iscritto: può mandare una POST con l'intestazione `apikey` e il token nel corpo, o solo
`Authorization: Bearer`? Dalla risposta dipende se serve un piccolo pezzo server davanti.

## Voce 3 — Note e recensioni (muse-oltre-spese)
Uno spazio dedicato a Muse, dove scrive e legge solo le sue note (e più avanti recensioni); mai i dati reali degli
altri spazi. In prova può modificare e cancellare le proprie note. Due chiavi separate (spazio Muse, spese), una
colonna di origine che marca le voci di Muse e la imposta solo la funzione.

## Voce 4 — Identità pubblica (muse-identita-eton)
Adesso no. Ordine: rilascio «pronti a invitare» con informativa vera e nessun nome di AI → trasloco (repository
privato, Cloudflare) → accesso per assistenti → nome Muse in pubblico, per ultimo. Domande aperte: chi possiede il
nome Muse (se di terzi, serve il permesso scritto); se dati di Eton passano a Muse o a un'AI; se fare la prova con
un account Google di prova (raccomandato: rimandare, non serve all'API).

## Decisioni dell'utente (chieste in chat il 2026-12-14)
1. Quale Muse è e chi ne possiede il nome.
2. Sorgente dei pagamenti: inoltro manuale o app di automazione.
3. Spazio dove Muse scrive: Personale o condiviso.
4. Conferma di ogni voce in Eton o scrittura diretta.

Risposte:
- 2026-12-14 utente (chat): Muse è «di un azienda, meta».
- 2026-12-14 utente (chat), sulla sorgente: «lui puo leggere le notifiche se gli do il permesso». Il panel aveva
  escluso la lettura di tutte le notifiche: con questo permesso Meta riceve ogni notifica del telefono, non solo i
  pagamenti. Va rimesso davanti all'utente prima di costruire.
- 2026-12-14 utente (chat), sullo spazio: «Solo Personale».
- 2026-12-14 utente (chat), sulla conferma: «Scrive diretto». Servono quindi tetto giornaliero e importo massimo per
  voce, da scegliere prima della funzione.

Restano per dopo, ciascuna al suo momento: tetto giornaliero (30 o 200) e importo massimo per voce; durata del token
(90 giorni); metodo di pagamento (ignorato, in descrizione, o campo nuovo); il sì a ogni migration, a ogni chiave e
alla rete verso il fornitore di Muse; titolare ed email dell'informativa (già in `PIANO.md`, rimandati).
