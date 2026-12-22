# Brief 3 — le correzioni (M7, M8, M9, M1, M2)

Radice: `G:\Sviluppo\Eton\.unita\50-passaggio-nuovo`. **Non compilare e non lanciare test**: lo fa la sessione.
PROGETTO: nessuno (nessun CLAUDE.md). Commenti in italiano, brevi, solo dove il perché non si vede dal codice.
SPECIFICA-UI: guida approvata il 2026-12-06 e il 2026-12-17 | docs/direzione-visiva.md, docs/direzione-visiva-area-spese.md. Nessun valore visivo cambia: niente classi, stili o testi nuovi oltre a quelli scritti qui.
WCAG: 2.1 AA (i pulsanti e i campi restano raggiungibili e nominati come oggi).
NON TOCCARE: i test, `Shared/CampoInput.razor`, `Pages/NoteEdit*`, `Pages/ItemEdit*`, `Pages/Collection*`, `wwwroot/css/`, `Layout/`, `App.razor`, `supabase/`, `docs/`.
Budget: nessun tipo nuovo, un solo metodo pubblico nuovo (`CalcoliCarte.NomeDaSalvare`), nessuna astrazione nuova.

## M7 — `@key` dove un `@ref` riempie un dizionario
Blazor scrive il `@ref` solo quando l'elemento nasce: senza `@key` un elemento riusato per un'altra riga lascia il dizionario sbagliato.
1. `Shared/SchedaCarta.razor:85`: `<li @key="regola.Id">`, con un commento di una o due righe sul perché.
2. `Pages/Budget.razor:143`, il `<div>` del ramo `else` (fondo senza stato), oggi senza chiave fra i `Richiudibile` che ce l'hanno: dagli una chiave diversa da `voce.Chiave`, perché i due rami di sopra usano già quella e la stessa chiave non deve abbinare un div a un componente: `@key='("attesa", voce.Chiave)'`. Nel commento già presente sopra il div aggiungi il perché. Le righe 249, 608, 611 e 619 stanno dentro `Richiudibile` con `@key`: non toccarle.
3. `Pages/Spese.razor:218-221` e `:670-723`: qui `righe` si legge con `TryGetValue` e non va in errore, ma cambiando un filtro (categoria A → B) le righe si riusano e il fuoco torna alla riga sbagliata. Porta il `<li>` nel ciclo, `<li @key="s.Id">@Riga(s)</li>`, e fai tornare a `Riga` il solo contenuto (`@<text>…</text>` al posto di `@<li>…</li>`). `Riga` ha quel solo chiamante.

## M8 — `Services/CalcoliPassaggi.cs:171-178`, `AvvisiArchiviazione`
- fisso: `Se la archivi, si ferma il passaggio automatico di 40,00 € verso «Casa» (ogni mese, il 13).`
- rabbocco (`ModoPassaggio.Rabbocco`): `… il passaggio automatico fino a 200,00 € verso «Casa» (…)`
- regole che danno la stessa descrizione: una frase sola, `Se la archivi, si fermano 2 passaggi automatici di 40,00 € verso «Casa» (…).`
Componi la descrizione (`di 40,00 € verso «Casa» (ogni mese, il 13)`), raggruppa per quella mantenendo l'ordine (`GroupBy`), e scegli singolare o plurale dal conteggio. Importo con `Denaro.Testo`, spazio normale prima di `€`. Aggiorna il `<summary>` del metodo («una per ogni regola» non è più esatto).

## M9 — il nome di una carta con uno spazio solo
1. `Services/CalcoliCarte.cs`: `public static string NomeDaSalvare(string scritto, string? salvato = null)`: se `scritto.Trim() == salvato` torna `salvato` (non modificato: resta com'è), altrimenti le parole unite da uno spazio solo. `NomeGiaUsato` (riga 394) usa lo stesso compattamento: riusa il metodo nella sua `Normalizzato` invece di ripetere lo `Split`/`Join`.
2. `Shared/PannelloCarta.razor`: `NomeDoppio` (235-237) confronta `CalcoliCarte.NomeDaSalvare(nome, corrente?.Name)` con `corrente?.Name` al posto di `nome.Trim()`; `Crea` (365) salva `CalcoliCarte.NomeDaSalvare(nome)`; in `Aggiorna` (376) `nomeNuovo = CalcoliCarte.NomeDaSalvare(nome, corrente.Name)`.
3. `Shared/PannelloPrimiPassi.razor:564`: `CalcoliCarte.NomeDaSalvare(nomeCarta)` al posto di `nomeCarta.Trim()`. È l'unico altro punto che crea una carta.

## M1 — Invio salva, `Shared/PannelloSpesa.razor`
- Sui due input Importo (54) e Descrizione (64): `@onkeydown="TastoInvio"`.
- `private Task TastoInvio(KeyboardEventArgs e) => CampoInput.EInvio(e) ? Salva() : Task.CompletedTask;` accanto a `Tasto` (547), modello `Pages/ItemEdit.razor:276`. `Salva()` si ferma già da sé se è occupato o se il modulo non è valido (790): nessun'altra guardia.
- `wwwroot/js/pannelli.js`: dopo il salvataggio il fuoco passa a un pulsante («Sì, mettili» o quello che ha aperto il pannello), e un Invio ancora premuto lo farebbe scattare da solo. Aggiungi in fondo un ascoltatore `keydown` su `document`: se `e.key === "Enter" && e.repeat && e.target.closest("button")` → `e.preventDefault()`. Commento col perché; aggiungi una riga anche alla testata del file, che elenca cosa fa il modulo.

## M2 — Indietro col pannello aperto, `Shared/PannelloSpesa.razor`
Causa: `FocusOnNavigate` mette il fuoco sull'h1 mentre la pagina nuova è ancora `inert` per il pannello aperto, quindi va perso; poi `RendiFuocoAsync` cerca un invocante che non c'è più.
- Campo `private string paginaDiApertura = "";`, scritto in `AllApertura` (dopo la guardia iniziale) con `new Uri(Navigation.Uri).AbsolutePath` (senza query: un filtro nell'indirizzo non è un cambio di pagina).
- In `RendiFuocoAsync`, dopo il controllo «il fuoco è già altrove» e prima dell'invocante: se `new Uri(Navigation.Uri).AbsolutePath != paginaDiApertura`, `document.querySelector` su `"h1"` come fa già il ciclo in fondo al metodo; se c'è, `setAttribute("tabindex", "-1")` (un h1 non prende il fuoco senza; `FocusOnNavigate` fa lo stesso), `focus` con `new { preventScroll = true }`, e `return`. `JSException` ignorata come nel ciclo. Se l'h1 non c'è, si prosegue come oggi.
- Aggiorna i commenti di `SuNavigazione` (476-478) e di `RendiFuocoAsync` (503-507) che ora non dicono tutto.

Ritorno: `FATTO / DEVIAZIONI / VERIFICA / NOTE`, breve.
