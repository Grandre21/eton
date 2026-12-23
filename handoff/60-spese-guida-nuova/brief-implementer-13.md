# Brief 13 — la pagina del limite e il ritorno sopra il titolo

Leggi prima `brief-comune.md` nella stessa cartella (vincoli e valori).
PROGETTO: nessuno · SPECIFICA-UI: guida approvata il 2026-12-22 | docs/direzione-visiva.md · WCAG: 2.1 AA

File tuoi, e solo questi: `Pages/BudgetEdit.razor`, `Pages/Categorie.razor`, `Pages/SpeseImpostazioni.razor`, `Shared/Icona.razor` (solo un commento).
Niente build, test, browser. Nessun CSS. `app.css` e `TestataPagina.razor` li sta cambiando un altro implementer. Nessuna modifica nei blocchi `@code`.

## 1. Ritorno sopra il titolo (forma: `Pages/NoteEdit.razor:14`, `Indietro="notes" IndietroTesto="Note"`)
- `Categorie.razor`: `<TestataPagina Titolo="Categorie" Indietro="expenses/settings" IndietroTesto="Impostazioni delle spese">`; via il `<div class="azioni">` alle righe 18-20.
- `SpeseImpostazioni.razor`: `Indietro="@(Limiti ? "expenses/settings" : "expenses")" IndietroTesto="@(Limiti ? "Impostazioni delle spese" : "Movimenti")"`; via i due `<div class="azioni">` col solo ritorno (righe 26-28 e 40-42).
- `BudgetEdit.razor`: `Indietro="expenses/settings/limits" IndietroTesto="Limiti"`. «Torna a Movimenti» resta dov'è, nei tre punti.
- `Icona.razor:103-104`: il commento di `indietro` nomina ora il solo link di `Shared/TestataPagina.razor`.

## 2. `BudgetEdit.razor`: i campi in una scheda
A 390px i testi stanno direttamente sul fondo animato. Avvolgi in un `<div class="scheda">` (come `NoteEdit.razor:63`) tutto ciò che va da
`@* Stessa regola di Services/Permessi.cs …` / `@if (!PuoIntervenire)` fino al `<div class="azioni">` con «Salva» e «Torna a Movimenti», compreso.
Fuori restano `NavigationLock`, la `SchedaConflitto` sopra e la `<section class="scheda">` di chiusura/eliminazione sotto. Rientra il blocco di
quattro spazi; nient'altro cambia: accenti, «», `&#160;` e spazi dentro le frasi identici.

## 3. `BudgetEdit.razor`: la conferma dice cosa si perde (forma: `RicorrenteEdit.razor:450-453`, parametro `Perdita`)
- «Elimina»: `Perdita="@($"Eliminando il limite di {budget!.Category} lo togli anche dai mesi passati, per tutti quelli dello spazio. Le spese restano. Non si può annullare.")"`
- «Chiudi a fine mese»: `Perdita="Dal mese prossimo questo limite non vale più. Per averlo di nuovo dovrai crearne uno nuovo."`
Le due righe `testo-tenue` sopra i pulsanti restano.

Consegna: FATTO / DEVIAZIONI / VERIFICA (rileggi il file; un `git diff -w` in sola lettura è ammesso e deve mostrare solo le righe volute) / NOTE.
