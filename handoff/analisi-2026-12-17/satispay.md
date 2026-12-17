# Collegare Satispay a Eton — parere di tech-advisor del 2026-12-17

Domanda dell'utente (chat, 2026-12-17): «non potremmo avere l'elenco delle spese di satispay collegandolo ? cosi da avere
in automatico tutte le operazioni di spesa e di ricarica segnandole direttamente nel fondo satispay».

## Esito
Oggi non c'è un collegamento automatico praticabile per un conto privato. Raccomandazione: importare il file che l'app
Satispay esporta, letto nel browser, dopo una prova sul telefono dell'utente per vedere che file esce davvero.
Confidenza media.

## Le strade
1. **API ufficiali Satispay**: sono per esercenti (GBusiness); nessuna chiave personale per leggere i propri movimenti.
   Fonti: https://apis.io/providers/satispay/ (estratto di ricerca), https://github.com/EmanueleCoppola/satispay-php-sdk.
2. **PSD2**: Satispay espone l'interfaccia per leggere i movimenti (verificato:
   https://openbanking.satispay.com/reference/get-account-transactions-list), ma la può chiamare solo un soggetto
   autorizzato (AISP con certificato eIDAS: a memoria). Aggregatori: GoCardless/Nordigen ha chiuso le iscrizioni
   (verificato: https://bankaccountdata.gocardless.com/new-signups-disabled); Enable Banking è gratuito solo per i propri
   conti personali (fonti terze), e nessuna fonte trovata dice che copra Satispay
   (https://enablebanking.com/docs/markets/it/). Per Eton vorrebbe dire le prime funzioni server, token finanziari nei
   segreti, rinnovo del consenso ogni 180 giorni (a memoria) e varrebbe solo per il conto di chi l'ha collegato.
   Stima dedotta 5-8 giornate.
3. **Esportazione dall'app Satispay e import in Eton**: l'unica strada confermata da Satispay stessa (forum ufficiale,
   circa 2022: Profilo → «Cerca transazioni» → anno/mese → scarica CSV o XLSX;
   https://community.satispay.com/t/esportazione-estratto-conto/640, solo estratto di ricerca). Fonti recenti parlano
   anche di un PDF mensile sotto «Documenti»: lo stato attuale dell'app non è verificato. Per Eton: lettura del file nel
   browser, anteprima, scarto dei doppioni, ricariche e spese assegnate al fondo; nessun token, nessun server, nessun
   terzo. Stima dedotta 2-3 giornate. Oggi nel codice non c'è alcun import da file (c'è solo l'esportazione CSV,
   `Services/CalcoliGriglia.cs:68`).
4. **Altro** (email delle transazioni, client non ufficiali dell'app): da scartare, invasivo o contro le condizioni d'uso.

## Cosa serve dall'utente
Provare a esportare dall'app Satispay i movimenti di un mese e dire che file esce (CSV, XLSX o PDF), passandone uno di
esempio. Il gesto manuale resta: scarica e carica il file, una volta al mese.
