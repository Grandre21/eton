# Brief 8 — ultime correzioni (più i tre ritocchi già fatti a `app.css`: testata senza `:focus-within`, `h3` a `--t-md`, via `--alt-pillola`)

Vale `brief-comune.md`. FILE: `wwwroot/css/app.css`, `Shared/VotoInput.razor`, `Shared/CampoInput.razor`, `Shared/DettaglioSpesa.razor.css`. Nient'altro, nessun riordino.

1. **Leva col contrasto elevato** (`app.css`, sotto le regole di `.interruttore input`): `@media (forced-colors: active)` che rimette la casella nativa: `appearance: auto` (e `-webkit-`), `width`/`height` da casella, `::before` con `content: none`. Deve vincere per specificità su `.interruttore input[type=checkbox]`.
2. **Riga 2739**: `56px` → `var(--tasto-alto)`.
3. **`VotoInput.razor:4`** e **`CampoInput.razor:6`** (ramo di sola lettura): `etichetta-piccola` → `etichetta-campo`. Prima guarda con Grep se un foglio seleziona quelle etichette per classe; `CampoInput.razor:26` resta (lo copre `label.campo > …`).
   Il commento di `app.css` vicino a riga 930 che dice «sinonimo» e «div.campo con etichetta-piccola» diventa falso: correggilo in poche parole, senza cambiare le regole.
4. **`DettaglioSpesa.razor.css`** (pagina 329-330): margini laterali di `.dtt-testa` e `.dtt-corpo` a 20px sotto 900px; da 900px restano 24px come oggi. Se dentro c'è un elemento con margine laterale negativo legato a `--s4`, seguilo.

Niente build né test, niente git. Verifica: `mcp__synapse__diagnostics` sui due `.razor`.
