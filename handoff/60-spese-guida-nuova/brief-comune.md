# Parti comuni ai brief dell'unità 60 (area spese alla guida nuova)

Radice: `G:\Sviluppo\Eton\.claude\worktrees\nice-northcutt-29ae04`. Solo path assoluti sotto questa radice.
PROGETTO: nessuno (nessun CLAUDE.md di progetto; convenzioni dal codice vicino: commenti in italiano, corti, solo dove il perché non si vede).
SPECIFICA-UI: guida approvata il 2026-12-22 | `docs/direzione-visiva.md` (leggi §2, §3, §4, §6, §7, §8) e la pagina approvata
`docs/direzione-visiva.html`. Se differiscono valgono i valori della pagina. **Della pagina non leggere mai la riga 15** (64 KB in base64):
leggi solo gli intervalli del tuo brief. CSS comune della pagina: righe 147-389.
WCAG: 2.1 AA (contrasto 4,5 testi, 3 bordi e icone; bersagli 48px; fuoco sempre visibile; un nome accessibile per ogni controllo).

## Valori (dalla guida)
Testo: `--t-xs .8125rem` `--t-sm .9375` `--t-md 1.0625` `--t-lg 1.25` `--t-xl 1.75` `--t-2xl 2.25`. Spazi `--s1..--s7` = 4/8/12/16/24/32/56.
Raggi `--raggio` 22, `--raggio-m` 16, `--raggio-s` 12, pieno 99. `--tocco` 48. Centesimi mai sotto 13px.
Schede: padding 20px, 24 da 600px, fondo `--scheda`, `box-shadow: var(--ombra)`. Righe: griglia `44px minmax(0,1fr) auto`, gap `--s3`,
min 64px, raggio `--raggio-m`, nessun filetto fra le righe, al passaggio `--premi-tenue`. Fuoco 3px `--fuoco` staccato 3px.
Pulsante largo 54px; campo min 52px, bordo 1.5px. Attesa: pulsante spento con «Salvo…». `.stato-pill` verde solo per stati positivi.
Nomi buoni: `--scheda --scheda-2 --sfondo --testo --testo-tenue --premi --premi-testo --premi-tenue --bene --bene-tenue --errore --ombra
--tinta-spese --moto --breve --fuoco`. Nomi VECCHI da non usare più (e da togliere dai file che tocchi): `--superficie* --accento* --bordo* --sfondo-alt
--testo-fioco --curva-* --durata-rapida --f-num --t-base --s8`. Ogni variabile che usi deve esistere in `wwwroot/css/app.css` (`Eton.Tests/AspettiTests.cs`
lo verifica). Nessun colore scritto a mano. `--ombra` può valere `none`: mai in un elenco di ombre.

## Decisioni già prese
- Le rotte di oggi restano tutte: `expenses`, `expenses/budgets` (ora si chiama «Carte»), `expenses/recurring`, `expenses/table`, `expenses/categories`.
  Nuova: `expenses/settings` («Impostazioni delle spese») e `expenses/settings/limits` (elenco dei limiti da cambiare).
- La sottonavigazione ha TRE voci: «Movimenti» `expenses`, «Carte» `expenses/budgets`, «Ogni mese» `expenses/recurring`.
- Le testate di Movimenti, Carte e Ogni mese portano in `Azione` di `TestataPagina`: «Segna una spesa» (classi `btn primario compatto segna-largo`, apre
  `Pannello.Apri(<ElementReference>)` come `Pages/Spese.razor:19`) e il collegamento
  `<a class="btn compatto" href="expenses/settings"><Icona Nome="ingranaggio" /> Impostazioni</a>`.
- I limiti stanno in Movimenti, nel componente nuovo `<BloccoLimiti />` (nessun parametro), non più nella pagina Carte.
- In ciò che si legge si dice «limite», mai «budget»; «ricorrente» diventa «ogni mese»; «sezione», «passaggio automatico» diventano le parole della pagina
  («a parte», «spostamento automatico»); «trasferisci» diventa «Sposta soldi». I nomi nel codice (classi, metodi, rotte) NON cambiano.
- **Nessuna funzione di oggi si perde.** Se la pagina di riferimento non mostra qualcosa che oggi c'è, lo tieni, spostato dove disturba meno («Altro», un
  richiudibile), con i componenti nuovi. **Ciò che l'app non sa fare non si finge**: niente cifra «Puoi ancora spendere», niente carta di arrivo di un'entrata,
  niente obiettivi, niente «Ti aiuto io»/procedure guidate, niente spesa salvata toccando la categoria. Lo scrivi in `NOTE`.
- Se cambi struttura, i nomi di classe che altri leggono restano: `pannelli.js` cerca `.pannello-spesa.aperto`, `.pannello-corpo`, `.campo`, `.scelta`,
  `.scelta-categoria`, `.conferma-coppia`, `[aria-live]`.

## Vincoli
- Tocchi SOLO i file del tuo brief: altri quattro autori lavorano adesso sugli altri. Se te ne serve un altro, una riga in `NOTE` (o `BLOCKED:` se non puoi procedere).
- `wwwroot/css/app.css` è solo del brief 5: chi vuole uno stile suo lo mette nel `.razor.css` del suo componente (attenzione: lo stile isolato non raggiunge i figli,
  serve `::deep`). Le classi già in `app.css` si riusano (`.scheda .btn .campo .registro .riga .righe-s .riga-s .ico-cat .barra .riempimento .rimasto .stato-pill
  .vuoto .spiega .avvertenza .solo-lettori`).
- Mai: `supabase/`, `docs/`, `storico/`, `Layout/`, le altre `Pages/`, `handoff/PIANO.md`, `handoff/CODA.md`. Nessuna dipendenza. Nessun calcolo nuovo o cambiato in `Services/`
  (salvo ciò che il brief 3 nomina). Un file si cancella solo se il brief lo dice.
- Niente git, niente browser, niente Docker. **Non lanciare build né test** (le build parallele si corrompono): verifica con `mcp__synapse__diagnostics` sui file
  toccati, `root` sulla radice qui sopra. (Riga di sistema: `mcp__synapse__build`/`test` li lancia solo la sessione; `dotnet` in shell è negato.)
- Budget: nessuna astrazione nuova oltre a quelle nominate; un helper con un solo uso va in linea; al massimo i tipi nuovi che il brief nomina.
  Codice morto tolto; commenti che descrivono la grafica vecchia aggiornati o tolti.
- Se ti accorgi di stare per finire i turni, lascia i file coerenti (che compilino) e dichiara cosa manca.
Ritorno breve: FATTO / DEVIAZIONI / VERIFICA / NOTE (funzioni che la pagina mostra e l'app non ha; dubbi sulla resa).
