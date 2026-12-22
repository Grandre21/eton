# Brief 7 — correzioni dopo la review: pagine e stile
Leggi prima `brief-comune.md` qui accanto (vincoli, valori, forma del ritorno). WCAG: 2.1 AA. SPECIFICA-UI: guida approvata il 2026-12-22 | `docs/direzione-visiva.md`.
Nessun tipo nuovo. Un altro autore lavora su `Services/`, `Shared/SegnaSpesa.cs`, `Shared/PannelloCarta.razor`, `Eton.Tests/`: non toccarli.
File tuoi: `Pages/Spese.razor`, `Pages/Ricorrenti.razor`, `Pages/RicorrenteEdit.razor`, `Pages/Budget.razor`, `Pages/SpeseTabella.razor`,
`Shared/BloccoLimiti.razor`, `Shared/PannelloSpesa.razor`, `wwwroot/css/app.css`.

1. **Limiti fermi dopo «Primi passi»** (BH1). `Spese.razor`, `SuPrimiPassi` (~r. 480) rilegge la pagina ma non `<BloccoLimiti />` (r. 89), che ha una lettura sua.
   Dai a `BloccoLimiti` un metodo pubblico che fa la stessa rilettura con ridisegno già usata lì dopo una spesa segnata
   (`RileggiERidisegna` di `Shared/PaginaRegistro.cs`, che non tocchi), prendi il componente con `@ref` e chiamalo da `SuPrimiPassi` se il riferimento non è null.
2. **«Il8 marzo»** (BH2). `Ricorrenti.razor:177`: `"Il" + IlGiorno(...)[2..]` è sbagliato quando `IlGiorno` rende «l'8»/«l'11». Metti in maiuscola solo la
   prima lettera di ciò che `IlGiorno` rende; se la stessa maiuscola serve già altrove nel file (~r. 214), un solo helper privato riusato.
3. **Spazi mancanti** (BH3). `RicorrenteEdit.razor:691, 865, 946, 957`: «:può», «:il» → uno spazio dopo i due punti; `:983` «far finire,altrimenti» → spazio dopo la virgola.
   Cerca nel file se ce ne sono altri uguali.
4. **Dopo una spesa segnata da un limite si resta in Movimenti.** `Spese.razor:460-465`: togli il blocco `DopoSegna.TornaAiBudget(...)` con la navigazione a
   `expenses/budgets` (i limiti ora sono in questa pagina). `daBudget` non serve più: in `OnParametersSet` resta `apriDaBudget = CategorieSpesa.NomeBenFormato(Categoria)`.
   Togli `Navigation` solo se nessun altro la usa. NON toccare `Services/DopoSegna.cs`. Aggiorna i commenti che dicono «budget (Pages/Budget.razor)».
5. **Fascia di fondo delle sezioni richiudibili.** `app.css` ~r. 713: aggiungi `.rich-sezione` al selettore `.testata, .barra-elenco, .vuoto` (fondo di pagina
   dietro al testo) e alla regola sotto che lo annulla dentro `:is(.scheda, .registro)`. `Shared/Richiudibile.razor.css:63-65` lo annulla già in `.scheda`: non toccarlo.
6. **Un solo modo di trovare la voce scelta** (BE5). `PannelloSpesa.razor:62-63`: `VociSceglibili.FirstOrDefault(v => PagataCon.Valore(v) == corrente)` →
   `PagataCon.Voce(corrente, VociSceglibili)` (`Shared/SegnaSpesa.cs`, `internal static VoceCarta? Voce(string? scelta, IReadOnlyList<VoceCarta> voci)`). Controlla che il tipo di
   `VociSceglibili` vada bene; se `Voce` è già usata altrove nel file con la stessa coppia, segui quella forma.
7. **Il «+» uguale nelle quattro testate** (CF8). `Ricorrenti.razor:14` e `SpeseTabella.razor:21` hanno `<span aria-hidden="true">+</span>` davanti a «Segna una spesa»;
   `Spese.razor:20` e `Budget.razor:15` no: aggiungilo identico. Solo le testate, non i pulsanti nelle schede.
