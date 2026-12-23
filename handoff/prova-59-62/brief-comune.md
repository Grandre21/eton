# Prova nel browser della grafica nuova (59, 60, 61, 62): parte comune

Browser: solo quello integrato dell'app (`mcp__Claude_Browser__*`), in una scheda tua. Mai Playwright, mai altri browser. Non modifichi codice,
non apri pagine fuori da localhost, non lanci altri agenti.
App: già accesa, punta al solo database locale. Non riavviarla e non compilare: se non risponde, fermati e dillo.
Guida di riferimento: `docs/direzione-visiva.md` (leggila prima di giudicare misure e colori); pagina approvata `docs/direzione-visiva.html`.
Accesso: email e password sono nel file indicato dal tuo brief, valori finti creati per il database locale; non scrivere la password nel resoconto.
Aspetto: `localStorage['eton.aspetto']` = `luce` | `sera` | `colori`, poi ricarica; oppure Profilo → Aspetto.
Misure: `resize_window` 390x844 e 1280x800. Dopo ogni cambio prendi uno screenshot prima di cliccare per coordinate; meglio cliccare con `ref`.
Tastiera del telefono: non si può simulare quella vera. Si approssima con 390x430; scrivi nel resoconto che è un'approssimazione.
Risparmio: per i controlli ripetuti su più pagine e aspetti usa un solo `javascript_tool` che misura (scorrimento laterale =
`document.documentElement.scrollWidth > innerWidth`, contrasto di testo e fondo, elementi coperti), e uno screenshot per pagina.
Non eliminare l'account e non cambiare password o email. Il resto dei dati è finto: si può modificare.

Per ogni passo: `OK` oppure `DIFETTO` con aspetto, larghezza, cosa si vede, cosa ci si aspettava, valore misurato, come rifarlo; `NON PROVATO` col motivo.
Gravità: BLOCCANTE (non si pubblica), SERIO, LIEVE. Errori nella console: riportali col testo.
Scrivi solo passi eseguiti davvero. Chiudi con l'elenco dei difetti in ordine di gravità.
