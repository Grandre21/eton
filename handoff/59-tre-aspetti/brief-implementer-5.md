# Brief 5 — correzioni dell'unità B dopo la revisione

Valgono `brief-comune.md` e i vincoli del brief 3. FILE: `wwwroot/js/tastiera.js`, `wwwroot/js/aspetto.js`, nient'altro.

1. `tastiera.js`, `misura()` (BH1, fondato). «Aperta» non deve dipendere da `offsetTop`: su iOS la vista scorre a tastiera aperta e `h - vista.height - vista.offsetTop` scende sotto 80.
   - `ridotta = vista?.scale === 1 ? Math.round(altezza - vista.height) : 0`; `copre = ridotta > 80`.
   - Con `copre`: `--tastiera` = `Math.max(0, ridotta - Math.round(vista.offsetTop))` px (quanto manca dal fondo della finestra al fondo di ciò che si vede), `--alto-visibile` =
     `Math.round(vista.height)` px. Altrimenti si tolgono tutte e due.
   - Uno scorrimento della vista a tastiera aperta non deve riportare il campo in vista: solo accensione o cambio di campo.
2. `tastiera.js` (leggibilità): nomi parlanti (`altezza`, `larghezza`, `attivo`) e i tre modi di riconoscere la tastiera come costanti con nome e mezza riga di commento:
   `copre`, `stringe` (`alto - altezza > 120`), `pocoPosto` (`altezza < 560`). Via `era`: alla prima accensione `campo` è già `null`, basta `su && campo !== attivo`.
3. `aspetto.js`: via `corrente`; `attuale: () => document.documentElement.dataset.aspetto`.

Nessun altro cambiamento. Niente build né test. Una riga di commento dice che si scosta dalla pagina approvata (righe 1640-1641) e perché.
