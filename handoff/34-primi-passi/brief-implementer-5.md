# Brief 5 — il doppio tocco (BH1), rifatto

PROGETTO: nessuno (il repository non ha un CLAUDE.md di progetto)
RADICE: G:\Sviluppo\Eton\.unita\34-primi-passi
FILE DA MODIFICARE: solo `Shared/PannelloPrimiPassi.razor`. Nessuna build, nessun test, nessun commit: li fa la sessione.
SPECIFICA-UI: guida approvata il 2026-12-17 | docs/direzione-visiva-area-spese.md — nessun cambio d'aspetto.
WCAG: 2.1 AA

PERCHÉ: il passo catturato nel pulsante (`qui`, brief 4) non ferma il doppio tocco. In WebAssembly la pagina si ridisegna subito dopo il primo tocco, quindi il
secondo, 100-300 ms dopo, trova già il pulsante nuovo col passo nuovo. Serve il tempo passato dal cambio di passo.

- Togli `qui` dal markup (riga 206-207, col commento) e il parametro `da` da `Avanti` e `Indietro`, che tornano senza argomenti; `Conferma` chiude con `if (riuscita) Avanti();`.
  Sistema il commento di `Conferma` alla riga 433.
- Campo `private long cambiatoAlle;`, scritto in `VaiA` con `Environment.TickCount64`.
- `private Task DalPiede(Func<Task> azione) => Environment.TickCount64 - cambiatoAlle < 400 ? Task.CompletedTask : azione();` con un commento breve: il secondo tocco di un
  doppio tocco cade sul pulsante del passo nuovo, che sta nello stesso punto.
- Passano da lì i pulsanti del piede che cambiano passo o chiudono: «Indietro» (due), «Salta», «Avanti», «Finisci qui», «Segna la prima spesa»
  (per esempio `@onclick="() => DalPiede(SegnaLaPrima)"`). `Avanti` e `Indietro` sono `void`: scegli la forma più corta che compila (per esempio
  `DalPiede` con un `Action` in overload NO, un solo metodo: `() => DalPiede(() => { Avanti(); return Task.CompletedTask; })`, oppure rendi i due metodi `Task`).
- «Conferma» non ci passa: ha `occupato` e il suo `PuoConfermare`. Nemmeno «Chiudi» in testa, Escape e velo: non stanno dove stava un altro pulsante.

BUDGET DI COMPLESSITÀ: un campo e un metodo nuovi, nessun tipo.
