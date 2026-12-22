# Brief 7 — correzioni dopo la revisione (unico giro)
Leggi prima `brief-comune.md` (vincoli, niente build né test). Solo questi punti, niente altro: le pulizie restano fuori.
File tuoi: quelli nominati qui sotto. SPECIFICA-UI: guida approvata il 2026-12-22 | `docs/direzione-visiva.md`. WCAG: 2.1 AA.

1. `Pages/SpaceDetail.razor:472`: il messaggio d'invito dice «Entra con un codice» (il nome della scheda in `Pages/Spaces.razor:79`), non «Ho ricevuto un codice». Stessa frase in `Eton.Tests/MessaggioInvitoTests.cs:17`.
2. `Pages/CollectionDetail.razor` ~182-187: quando il filtro è attivo e gli elementi mostrati sono meno del totale, `.testa-registro` dice quanti se ne vedono: `Testi.Conteggio(mostrati.Count, "elemento", "elementi")`. Senza filtro resta com'è adesso (il totale è nella frase in alto). «Media» resta a destra in entrambi i casi.
3. `Pages/Notes.razor:16`: con l'elenco vuoto il pulsante in testata non è `primario` (ce l'ha lo stato vuoto): stessa condizione di `Pages/Collections.razor:14`.
4. `Pages/NoteEdit.razor`, titolo: Invio porta il fuoco al testo (`@onkeydown`, un metodo; `e.Key == "Enter"`, non mentre si compone (`e.IsComposing`), solo se la textarea è a schermo, cioè non in anteprima; `area.FocusAsync()`). `enterkeyhint="next"` resta.
5. `Pages/NoteEdit.razor`, «Fatto»: `btn compatto`, non `primario` (il primario è «Salva», e la pagina approvata lo fa così).
6. `Pages/NoteEdit.razor.css`: con `body.con-tastiera` si nasconde `.schede-testo` (la scelta Scrivi / Vedi la nota torna chiudendo la tastiera) e `.corpo-nota` prende `max-height: calc(var(--alto-visibile, 100dvh) - 220px)`: sopra il testo stanno barra 68, titolo 60, attrezzi 60 e bordo 20-32, e titolo, testo e «Fatto» devono starci insieme. `min-height: 120px` resta quello di `app.css`. Se la somma reale dai valori del CSS è diversa, correggi il numero e scrivilo in DEVIAZIONI.
7. `Shared/CampoInput.razor:31, 36, 45`: rimetti lo spazio fra `value="@Valore"` e `@oninput`.
8. `Shared/Navigazione.razor.css:43`: la voce corrente del foglio «Altro» prende anche `background: var(--premi-tenue)`.
9. `Pages/SpaceDetail.razor.css`: dentro `.chi` il nome non si allarga (`.chi .nome { flex: 0 1 auto; }`): la pastiglia «proprietario» sta accanto al nome, non a destra. `app.css` non si tocca.
10. `Eton.Tests/PagineEditorTests.cs`, `Il_titolo_della_collezione_c_e_anche_durante_il_caricamento`: l'`h1` ora lo rende `TestataPagina`. Il test deve continuare a provare la stessa cosa: durante il caricamento e con la collezione sparita la pagina monta il componente `TestataPagina` con un `Titolo` non vuoto (frame `Component` nell'albero reso, e il suo attributo `Titolo`). Se gli aiuti del file non leggono i componenti, il codice sta nel test. In più una riga prova che `TestataPagina` rende un `h1`. TEST DI CARATTERIZZAZIONE: questo stesso.

Ritorno: FATTO / DEVIAZIONI / VERIFICA / NOTE, breve, col `file:line` di ogni punto.
