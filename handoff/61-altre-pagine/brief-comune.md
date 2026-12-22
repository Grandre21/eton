# Parti comuni ai brief dell'unità 61

PROGETTO: nessun CLAUDE.md di progetto; convenzioni dal codice vicino (commenti in italiano, corti, solo dove il perché non si vede).
SPECIFICA-UI: guida approvata il 2026-12-22 | `docs/direzione-visiva.md` (§2, §3, §4, §6, §7, §8) e la pagina approvata `docs/direzione-visiva.html`.
Dove differiscono valgono i valori della pagina. **Della pagina non leggere mai la riga 15** (64 KB di carattere): usa `Grep` o righe a pezzi, 16-389 lo stile.
WCAG: 2.1 AA (contrasto 4,5 per i testi, 3 per bordi e icone; bersagli di 48px; fuoco sempre visibile).
Radice di lavoro, unica: `G:\Sviluppo\Eton\.claude\worktrees\mystifying-greider-839fab`. Mai la cartella `G:\Sviluppo\Eton` fuori da lì.

## Aspetto
- Tre aspetti (`data-aspetto` su `<html>`: luce, sera, colori), colori solo dalle variabili di `wwwroot/css/app.css`: `--sfondo --scheda --scheda-2 --eroe --testo --testo-tenue --premi --premi-su --su-premi --premi-testo --premi-tenue --bene --bene-tenue --errore --su-errore --errore-tenue --bordo-campo --filo --fuoco --barra --barra-fondo --spento --tinta-note --tinta-coll --ico-spese --ico-limiti --ico-parte --ombra --ombra-alta --velo`.
- `--ombra` in Sera e Colori vale `none`: mai in un elenco di `box-shadow`.
- Misure: `--s1`..`--s7` (4 8 12 16 24 32 56), `--t-xs --t-sm --t-md --t-lg --t-xl --t-2xl`, `--raggio` 22 `--raggio-m` 16 `--raggio-s` 12 `--raggio-pieno`, `--tocco` 48, `--breve` `--calmo` `--moto`, `--prosa`.
- **Nomi vecchi da non usare più nei file che tocchi** (restano dichiarati in `:root`, non toglierli): `--superficie --superficie-alta --sfondo-alt --bordo --bordo-forte --testo-fioco --accento --accento-scuro --accento-tenue --secondario --secondario-tenue --mono --f-num --f-cifra --p-cifra --transizione --curva-* --durata-rapida --hover-riga --s8 --t-base`.
- Vietati: righe divisorie fra voci, maiuscolo forzato, etichette sopra i titoli, luce o aloni, vetro, sfumature, testi sotto `--t-xs`, bersagli sotto 48px, scorrimento orizzontale, regole di fuoco che spostano il contenuto, colori scritti a mano, blocchi `prefers-reduced-motion`, rotelle di attesa.
- Campi: etichetta visibile sopra (`<label class="campo"><span class="etichetta-campo">…`), alti almeno 52px. Pulsanti a pillola `.btn`; uno solo `primario` per schermata; mentre si aspetta è spento e dice «Salvo…», «Creo…». Eliminare sta lontano da «Salva», con conferma.
- Tastiera del telefono: `body.con-tastiera` e `--alto-visibile` li mette già `wwwroot/js/tastiera.js`: si usano, non se ne creano altri. Campi con `enterkeyhint`: `next` se Invio porta avanti, `done` se chiude o salva, `enter` nei testi lunghi.
- Testi: frasi brevi, italiano corrente, tu; mai il maschile per la persona («Hai scelto», non «Sei sicuro»). «Lo vedete in 2.» e non «Spazio condiviso · 2 membri». Cambi solo i testi che il brief nomina.

## Contratto comune (lo scrive l'autore del brief 2, gli altri lo usano già adesso)
- `Shared/TestataPagina.razor`, tre parametri nuovi facoltativi: `string? Frase` (la frase sotto il titolo), `string? Indietro` (indirizzo del link sopra il titolo), `string? IndietroTesto` (la sua scritta). Titolo, Azione e Aiuto non cambiano.
- `Shared/Disegno.razor`: `<Disegno Nome="nota" />` e `<Disegno Nome="collezione" />`, decorativo (`aria-hidden`), larghezza massima 216px.
- Classi in `app.css`: `.griglia-schede` (griglia, `gap: var(--s3)`, una colonna, due da 700px, `list-style:none; margin:0; padding:0`); `.colonne` (una colonna, da 1100px `minmax(0,1.1fr) minmax(0,1fr)`, `gap: var(--s5)`, `align-items:start`; i figli diretti sono `div` o `section` che impilano schede con `gap: var(--s4)`); `.dolce` (griglia `104px 1fr`, `gap: var(--s4)`, centrata in verticale, testo tenue: disegno piccolo e una frase).
- La striscia col selettore di spazio e il link al Profilo sul telefono la mette il layout su tutte le pagine: nessuna pagina la ripete, e la riga «In **spazio**» sotto i titoli non serve più.
- Finché l'autore del brief 2 non ha finito, `diagnostics` può segnalare che questi tre parametri o `Disegno` mancano: non è un errore tuo, scrivilo in NOTE.

## Vincoli
- Tocchi SOLO i file del tuo brief: altri autori lavorano adesso sugli altri. Se te ne serve un altro, `BLOCKED:` o una riga in NOTE.
- Mai: `Pages/Spese*`, `SpesaEdit`, `Budget*`, `Ricorrent*`, `RicorrenteEdit`, `Categorie`, `Shared/Pannello*` (tranne `PannelloPrimiPassi`), `Shared/Richiudibile*`, `SchedaCarta*`, `DettaglioSpesa*`, `NavigazioneSpese*`, `RiepilogoPeriodo*`, `ChipFiltro*`, `Guadagno`, `BancaComprende`, `Griglia*`, `wwwroot/js/pannelli.js`, `supabase/`, `docs/`, `storico/`, `handoff/PIANO.md`, `handoff/CODA.md`, `Services/MarkdownRenderer.cs`. Nessuna dipendenza, nessun file cancellato.
- **Nessuna funzione si perde**: ogni pulsante, stato (caricamento, errore, vuoto, conflitto, sola lettura, persa), controllo di permesso e testo d'aiuto di oggi resta. Cambia la disposizione, non la logica in `@code`, salvo dove il brief lo dice.
- Lo stile di una pagina sta nel suo `.razor.css` (se non c'è lo crei). Attenzione: un `.razor.css` non raggiunge il markup di un componente figlio senza `::deep`.
- Niente git, niente browser, niente Docker. **Non lanciare build né test**: li lancia la sessione. Verifica: `mcp__synapse__diagnostics` sui `.cs`/`.razor` toccati (`root` = la radice qui sopra).
- Budget di complessità: nessuna astrazione nuova oltre a quelle nominate; un helper con un solo uso va in linea; nessun tipo nuovo salvo quelli nominati. I commenti lunghi che descrivono una grafica che non c'è più si accorciano o si tolgono; quelli che spiegano un perché ancora vero restano.
- Non leggere `app.css` per intero (2900 righe): cerca il selettore con `Grep`.
- Ritorno: FATTO / DEVIAZIONI / VERIFICA / NOTE, breve.
