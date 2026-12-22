# Parti comuni ai brief dell'unità 59

PROGETTO: nessun CLAUDE.md di progetto; convenzioni dal codice vicino (commenti in italiano, corti, solo dove il perché non si vede).
SPECIFICA-UI: guida approvata il 2026-12-22 | `docs/direzione-visiva.md` (§2, §3, §4, §6, §8), e la pagina approvata `docs/direzione-visiva.html`.
Se differiscono valgono i valori della pagina. **Della pagina non leggere mai la riga 15** (64 KB di carattere in base64): leggi a pezzi,
righe 16-389 lo stile, 844-1045 lo sfondo, 1561-1568 le tessere dell'aspetto, 1605-1750 la tastiera.
WCAG: 2.1 AA (contrasto 4,5 per i testi, 3 per bordi e icone; bersagli di 48px; fuoco sempre visibile).

## Decisioni già prese (non rimetterle in discussione)
- L'aspetto è l'attributo `data-aspetto` su `<html>`: `luce`, `sera`, `colori`. Predefinito `colori`, scritto anche nell'HTML.
- I colori stanno una volta sola in `wwwroot/css/app.css`, in tre blocchi col selettore doppio della pagina:
  `.ant-luce, :root[data-aspetto="luce"] { … }`, idem `sera` e `colori`. Le classi `.ant-*` servono alle anteprime del Profilo.
- I nomi vecchi (`--superficie`, `--accento`, `--bordo`, …) restano come alias in `:root`, risolti con `var()` sui nomi nuovi, finché le unità
  60 e 61 non rifanno le pagine. Nel codice che si tocca adesso si usano i nomi nuovi.
- `--barra` era la larghezza della colonna (248px), ora è un colore: la larghezza si chiama `--nav-larga` e vale `264px`.
- `--ombra` in Colori e Sera vale `none`: `box-shadow: var(--ombra), altro` diventa una dichiarazione NON VALIDA. Mai combinarla in un elenco.
- Chiave del browser: `eton.aspetto`. Classe `con-tastiera` su `<body>`; `--tastiera` e `--alto-visibile` su `<html>`, solo a tastiera aperta.
- Niente rotella sui pulsanti: spenti con «Salvo…». Niente blocco `prefers-reduced-motion`. Solo Inter. Niente luce additiva, aloni, vetro.
- Nessun colore scritto a mano fuori dai blocchi delle variabili.

## Vincoli
- Tocchi SOLO i file del tuo brief: altri autori lavorano adesso sugli altri. Se te ne serve un altro, `BLOCKED:` o una riga in `NOTE`.
- Mai: `supabase/`, `docs/`, `storico/`, `handoff/PIANO.md`, `handoff/CODA.md`, `Services/MarkdownRenderer.cs`. Nessuna dipendenza, nessun file cancellato.
- Nessun testo né flusso cambia, tranne ciò che il brief nomina. Niente git (né add, né commit, né stash), niente browser, niente Docker.
- **Non lanciare build né test**: li lancia la sessione (le build parallele si corrompono). Verifica: `mcp__synapse__diagnostics` sui `.cs`/`.razor` toccati.
- Commenti che descrivono la grafica vecchia (nero pieno, serif, Plex Mono, neon) e non sono più veri: aggiornali in poche parole o toglili.
