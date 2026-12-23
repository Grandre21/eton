# Brief 15 — il giro di Tab del foglio «Altro» solo quando il foglio si vede

Valgono le regole di `brief-comune.md`. Niente build, niente test, niente browser.

PROGETTO: nessuno · SPECIFICA-UI: guida approvata il 2026-12-22 | docs/direzione-visiva.md · WCAG: 2.1 AA

FILE: `wwwroot/js/pannelli.js`, solo la costante `foglio` (righe 9-13) e il suo commento.

DIFETTO: se il foglio «Altro» è aperto e la finestra si allarga oltre 900px, il CSS nasconde le voci da telefono ma il
popover resta `:popover-open`. `campi(foglio())` è vuoto e il Tab resta bloccato.

FIX: `foglio()` restituisce il foglio solo se è anche visibile (`checkVisibility()`), altrimenti `null`. Prima controlla
nel CSS quale elemento viene nascosto oltre 900px (`.altro-voci` stesso o un suo antenato, oppure solo le voci dentro):
se si nascondono solo le voci, la condizione giusta è «c'è almeno un campo visibile», e usi quella.

NON TOCCARE: `focusin`, l'Escape, il pannello della spesa, ogni altro file.
BUDGET: nessuna funzione nuova, al massimo tre righe cambiate.
Nel ritorno cita la riga di CSS che nasconde il foglio.
