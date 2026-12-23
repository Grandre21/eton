# Prova nel browser di 63 e 64 (23/12, main 2552e6c)

Leggi prima `handoff/prova-59-62/brief-comune.md`: regole, aspetti, misure, gravità. I passi numerati stanno, col risultato atteso, in
`handoff/63-puoi-ancora-spendere/resoconto.md` («Prova nel browser», 63.n) e `handoff/64-obiettivi-da-parte/resoconto.md` («Passi per la prova
nel browser», 64.n).

App: solo locale. Accesso, se la sessione manca o è scaduta: `localStorage['eton.session']` col risultato dell'accesso con email e password
all'API locale `http://127.0.0.1:55321/auth/v1/token?grant_type=password` (chiave pubblica in
`G:/Sviluppo/Eton/.unita/prova-locale/wwwroot/appsettings.Development.json`), nello stesso formato che l'app scrive da sé. Mai verso un altro
indirizzo. Le credenziali finte sono nel file indicato nel tuo mandato: non riscriverle nel resoconto.

Apri una scheda tua e usa sempre il suo `tabId`. Non toccare le altre schede: una è dell'utente. Un'altra prova gira in parallelo sull'altro
indirizzo, con un altro account: non riguarda te.
Dopo ogni salvataggio guarda anche le chiamate al server: nessuna risposta in errore. Scrivi se puntatore e tasti erano veri o simulati.
I pannelli si aprono con un'animazione: misura quando è finita.

Oggi è il 23 dicembre 2026. Hai al più 120 turni a giro: fai solo i passi del giro che ti è assegnato, raggruppa le azioni con `browser_batch`,
poi fermati e consegna il resoconto. Ti verrà chiesto il giro dopo.

Già noto, non segnalarlo: sul telefono «Carte» non ha «Segna una spesa» nel corpo (si sta correggendo); la guida dei primi passi dice che le
entrate non cambiano il saldo; i segnaposto dell'Informativa; il service worker che non si registra in questo browser.

## Prova A: Home e spese, `http://localhost:5077`, account `giro-rosa`
Spazio personale: Conto corrente (principale, spiccioli verso «Vacanze»), Satispay, Tessera mensa (fondo), «Vacanze», «Fondo prudente», due
limiti, ricorrenti con carta e una senza («Giornale», giorno 29). C'è anche «Spazio vuoto», senza carte.
- Giro A1: 63.1-63.7, 63.10
- Giro A2: 63.8, 63.11-63.19 e 63.21
- Giro A3: 63.22-63.32
- Giro A4: 63.9, 63.20 (a 390x430), 63.33-63.35, 63.37

## Prova B: salvadanai e giro generale, `http://127.0.0.1:5077`, account `uno`
Spazio personale: Prova (principale, 800 € in partenza), Altra, «Vacanze» dentro Prova, fondo «Buoni pasto» con «Tessera mensa».
- Giro B1: 64.1-64.8
- Giro B2: 64.10, 64.12-64.14; 64.11 solo se si riesce a far fallire la sola PATCH su `cards` dalla pagina (per esempio sostituendo `fetch`)
- Giro B3: 63.36, 63.38; nei tre aspetti a 390 e 1280: Home, Carte, Movimenti, Limiti, Ogni mese, Tabella, Note, Collezioni, Spazi, Profilo:
  scorrimento laterale, contrasto, colori mancanti (dopo la pulizia dei nomi delle variabili: cerca `var(--…)` non definite nei fogli caricati)
- Per ultimo 64.15
