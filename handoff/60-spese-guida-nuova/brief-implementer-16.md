# Brief 16 — il fuoco torna su «Altro» solo se la pagina non cambia

Valgono le regole di `brief-comune.md`. Niente build, niente test, niente browser.

PROGETTO: nessuno · SPECIFICA-UI: guida approvata il 2026-12-22 | docs/direzione-visiva.md · WCAG: 2.1 AA

FILE: `Shared/Navigazione.razor`, solo il metodo `Chiudi()` (righe 103-109).

DIFETTO: toccando Spazi, Profilo o Informativa nel foglio «Altro» la pagina cambia e `FocusOnNavigate` porta il fuoco
sul titolo; poi `Chiudi()` riprende dopo `Task.Yield()` e lo riporta su «Altro». Prima del brief 14 restava sul titolo.

FIX: in `Chiudi()` salva `Navigation.Uri` prima di `Task.Yield()`; dopo, chiama `altro.FocusAsync()` solo se
`Navigation.Uri` è rimasto uguale. `aperture++` resta sempre. Il commento sul fuoco va riscritto perché dica il vero, in
una riga: il foglio ricreato porterebbe via il fuoco; se la pagina cambia, il fuoco è del titolo.

NON TOCCARE: ogni altro metodo e file.
BUDGET: nessun metodo né campo nuovo, al massimo quattro righe cambiate.
