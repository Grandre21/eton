# Prova nel browser della 65, l'intervista iniziale (23/12, main d75d686)

Leggi prima `handoff/prova-59-62/brief-comune.md`: regole, aspetti, misure, gravità. I passi 65.1-65.28, col risultato atteso, stanno in
`handoff/65-intervista/resoconto.md` («PASSI PER LA PROVA NEL BROWSER»). In fondo a quel file, «FUORI SCOPE» dice i limiti già accettati.

App: solo locale. Accesso: `localStorage['eton.session']` col risultato dell'accesso con email e password all'API locale
`http://127.0.0.1:55321/auth/v1/token?grant_type=password` (chiave pubblica in
`G:/Sviluppo/Eton/.unita/prova-locale/wwwroot/appsettings.Development.json`), nel formato che l'app scrive da sé. Mai verso un altro
indirizzo. Le credenziali finte sono in
`C:\Users\Andre!\AppData\Local\Temp\claude\e042143ea7919886\24a850af-d302-414a-90b2-d12b27d4c5e5\scratchpad\utenti-prova-65.json`:
non riscriverle nel resoconto.

Apri una scheda tua e usa sempre il suo `tabId`; non toccare le altre: una è dell'utente. Un'altra prova gira in parallelo sull'altro indirizzo,
con un altro account. Dopo ogni salvataggio guarda le chiamate al server: nessuna risposta in errore, nessuna scrittura doppia. Scrivi se
puntatore e tasti erano veri o simulati. Misura i pannelli ad animazione finita.
Oggi è il 23 dicembre 2026. Al più 120 turni a giro: solo i passi del giro assegnato, azioni raggruppate con `browser_batch`, e a circa 90 turni
fermati e consegna ciò che hai. Ti verrà chiesto il giro dopo.

Dati, uguali per Anna (`a`) e Bruno (`b`): spazio personale vuoto; «Vuoto 1»…«Vuoto 6» vuoti; «Senza carte» (una spesa che si ripete, nessuna
carta); «Con carta» (300 €); «Condiviso» (di Carla, con la sua «Affitto o mutuo», 700 €).

Già noto, non segnalarlo: segnaposto dell'Informativa; service worker che non si registra qui; il testo che resta tecnico in «Impostazioni delle spese».

## Prova A: il percorso, `http://localhost:5077`, account `a`
- Giro A1, a 390 px, aspetto Colori, spazio personale: 65.1-65.11 in fila
- Giro A2, a 1280 px, «Vuoto 1»: 65.1, 65.3-65.11 in fila; poi 65.24
- Giro A3, «Vuoto 2», aspetti Luce e Sera, a 390 e 1280: 65.1, 65.3, 65.5, 65.8, 65.10, 65.11, guardando contrasto, tagli, scorrimento laterale
- Giro A4: 65.12 in «Vuoto 6» (fra la chiusura e «Riprendi» lancia
  `docker exec -i supabase_db_Eton psql -U postgres -v ON_ERROR_STOP=1 < G:/Sviluppo/Eton/handoff/direzione-visiva/dati-di-prova/ieri_65.sql`), 65.22, 65.23, 65.25

## Prova B: interruzioni ed errori, `http://127.0.0.1:5077`, account `b`
La rete si stacca facendo fallire dalla pagina le sole chiamate verso `127.0.0.1:55321` (sostituendo `fetch`), o come riesci: scrivi come.
- Giro B1: 65.14 (Esc, X, ricarica) in «Vuoto 1», 65.15 in «Vuoto 1», 65.16 in «Vuoto 2», 65.17 in «Vuoto 3»
- Giro B2: 65.18 in «Vuoto 3», 65.19 e 65.21 in «Vuoto 4», 65.20 in «Vuoto 5» (il secondo account è `c`)
- Giro B3: 65.13 simulato con `history.back()` in «Vuoto 6», 65.26-65.28
