# Prestazioni, capienza, chiusura del codice, sicurezza — 2026-12-06

Autore: `tech-advisor`, su incarico del coordinatore, notte autonoma del 2026-12-06. È un parere; le scelte restano
dell'utente. **In sintesi: tutto il necessario si fa a 0 €/mese.** Tre punti cambiano rispetto al 12 novembre:
(a) la pubblicazione va su Cloudflare Pages, non nella forma «due repository» su GitHub Pages; (b) i limiti di
dimensione dei campi (S4) pesano più di S3 al rilascio; (c) la durata massima delle sessioni (S8) sul piano gratuito
di Supabase non esiste.

## 1. Prestazioni

- Lo sfoltimento del codice inutile (trimming) è già al massimo e la globalizzazione è spenta (`Eton.csproj:10,15-16`).
  La precompilazione (AOT) è assente, ed è giusto: ingrossa lo scaricamento. Dalla seconda visita tutto arriva dalla
  copia locale (service worker).
- **Non misurato**: quanto pesa il sito pubblicato.
- Primo caricamento: GitHub Pages non serve i file già compressi in Brotli che la pubblicazione produce (verificato:
  learn.microsoft.com/aspnet/core/blazor/host-and-deploy/webassembly, «Compression»). Cloudflare comprime da sé
  (a memoria): circa 15-20% in meno da scaricare (a memoria), senza toccare il codice.
- Sospetto (dedotto): la libreria JSON delle librerie Supabase (Newtonsoft) trattiene parti di .NET per circa 5 MB non
  compressi. Toglierla vuol dire riscrivere lo strato dati: non prima del rilascio.
- Navigazione: ogni apertura delle spese fa 2-3 viaggi di rete in fila (`Services/ExpenseRepository.cs:111,119-125`),
  per disegno. Una cache in memoria si valuta solo dopo una misura.
- Query: l'indice (spazio, data) serve la lettura (`supabase/migrations/20260824000000_spese.sql:51`). Nessun
  intervento sotto qualche migliaio di righe per lettura.

## 2. Capienza al minimo costo

- Piano gratuito Supabase (verificato: supabase.com/pricing): database 500 MB, file 1 GB, banda 5 GB + 5 GB dalla
  cache, 50.000 utenti al mese, pausa dopo una settimana di bassa attività, **nessun backup**. Sopra quota le richieste
  tornano errore 402; 40-60 MB sono già del sistema (verificato: supabase.com/docs/guides/platform/database-size). Pro da 25 $/mese.
- Cosa si esaurisce prima: (1) oggi la pausa per inattività; (2) col pubblico l'abuso: un solo account riempie il
  database dai campi senza tetto (S4); (3) con gli allegati il GB dei file (circa 500 foto da 2 MB o 5.000 da 200 KB);
  (4) per ultimo il database da uso onesto: circa 0,3 KB per spesa (stimato), oltre un milione di spese.
- Tipi di colonna e indici già giusti: non cambiarli, non aggiungere indici.
- Allegati: la leva vera è rimpicciolire l'immagine nel browser prima di caricarla (10-20 volte meno), più una quota
  per utente nel database. Prima lo storage di Eton, poi il Drive (solo spazio personale).
- Alternativa registrata, non ora: Cloudflare R2, 10 GB gratis e banda gratuita (verificato:
  developers.cloudflare.com/r2/pricing), ma serve una funzione server che firma i caricamenti.
- Primo pagamento inevitabile: 25 $/mese quando gli allegati superano 1 GB.

## 3. Chiudere il codice

- Con un repository privato sul piano gratuito GitHub Pages si spegne (verificato:
  docs.github.com/en/pages/getting-started-with-github-pages/creating-a-github-pages-site).
- **Fatto nuovo**: GitHub Pages vieta di ospitare un servizio commerciale e sconsiglia transazioni sensibili
  (verificato: docs.github.com/en/pages/getting-started-with-github-pages/github-pages-limits). Con un abbonamento Eton ci
  ricadrebbe, anche con due repository o con GitHub Pro.
- **Raccomandazione**: repository privato e pubblicazione su Cloudflare Pages dal workflow di GitHub (2.000 minuti al
  mese gratis sui privati, verificato: github.com/pricing). Limiti: 500 pubblicazioni al mese, 20.000 file, 25 MB per
  file, intestazioni HTTP personalizzate (verificato: developers.cloudflare.com/pages/platform/limits); banda illimitata
  e uso commerciale ammesso (a memoria).
- Perché ora e non dopo: cambia l'indirizzo, e oggi non ci sono utenti che perderebbero app installata e accesso.
- Scartati: Netlify (circa 20 pubblicazioni al mese gratis, verificato: netlify.com/pricing), Azure Static Web Apps
  gratuito («per progetti personali», verificato: learn.microsoft.com/azure/static-web-apps/plans).
- Dominio proprio (circa 1 €/mese, a memoria): l'unico modo per non cambiare più indirizzo; preferenza dell'utente.
- Cosa protegge la chiusura: documenti, cartelle di lavoro, migrazioni, script di verifica, test, storia. **Cosa no**:
  il programma, che arriva al browser e si decompila; l'indirizzo e la chiave pubblica di Supabase. Ciò che è stato
  pubblico può essere già stato copiato (contare le copie pubbliche prima di chiudere). La difesa resta nel database.

## 4. Sicurezza

- **S1-S8 sono tutti aperti.** Dopo il 12 novembre c'è una sola migrazione, sul budget. Il codice d'invito è ancora
  mostrato a ogni membro (`Pages/SpaceDetail.razor:78,84`). Nessuna politica di contenuto in `wwwroot/index.html`.
  Permessi del workflow: `contents: read`, `pages: write`, `id-token: write` (`.github/workflows/deploy.yml:9-11`;
  corretto il 2026-12-07 dal consenso, voce 01 punto 13: non è «scrittura su tutto»). File di debug fra quelli tenuti
  offline (`wwwroot/service-worker.published.js:25`).
- Prima del rilascio, in ordine: S1 (l'espulso rientra); S4 (un account qualunque ferma l'app a tutti); S3 nella stessa
  migrazione; S2 con S5 (politica di contenuto, che su Cloudflare diventa un'intestazione vera); S6 e file di debug col
  nuovo workflow.
- S8: durata e inattività delle sessioni solo dal piano Pro (verificato: supabase.com/docs/guides/auth/sessions).
- Da verificare solo dall'utente: pannello di produzione (solo Google, accessi anonimi spenti, indirizzi di ritorno),
  schema di produzione uguale alle migrazioni.

## Interventi, in ordine

1. Una migrazione con S1, S4, S3 e il filtro sull'immagine del profilo, più i casi negli script di verifica.
2. Repository privato e pubblicazione su Cloudflare Pages, con S6, file di debug e politica di contenuto.
3. Controlli nel pannello Supabase e query di confronto in produzione, a cura dell'utente.
4. Backup pianificato proprio e chiamata periodica contro la pausa.
5. Misura del pubblicato file per file.
6. Allegati con immagine rimpicciolita nel browser e quota per utente.
7. Verifiche d'accesso automatiche prima di ogni pubblicazione.

Da non fare: precompilazione, cambio dei tipi di colonna, nuovi indici, R2 adesso, GitHub Pro, Netlify, Azure.
Confidenza media: alta su sicurezza e limiti verificati; la limitano il peso del pubblicato non misurato e i punti a
memoria (Brotli e banda di Cloudflare, uso commerciale, prezzi).
