# Eton · Direzione visiva, area spese — approvata il 2026-12-17

> **In revisione dal 2026-12-22**, insieme a `docs/direzione-visiva.md`: vale ancora per le correzioni all'app di oggi, non per
> schermate nuove. Confluirà in una guida sola.

Approvata il 2026-12-17 — utente (chat): «si in generale si, ma in generale usiamo piu card e componenti collassabili
nelle spese e meno tabella excel»; la correzione è applicata in questa versione. Fa parte della guida insieme a
`docs/direzione-visiva.md`: per l'area spese (registro, ricorrenti, budget e fondi, categorie, vista tabella, scheda
«Fondi» in Home) vale questo file; per tutto il resto vale `docs/direzione-visiva.md`.

- **Pagina:** `docs/direzione-visiva.html` (copia per intero della guida del 2026-12-06, oggi in `storico/docs/direzione-visiva-2026-12-06.html`, cambiata solo nell'area spese; il riquadro in testa elenca i cambi).
- **Base:** la guida approvata, variante D (`docs/direzione-visiva.md`). Colori, caratteri, tre livelli di testo, scala dei testi, sfondo neurale e movimento della guida non cambiano.
- **Misure:** `handoff/direzione-visiva/misure/2026-12-17-mercury.md`, `…-actual-budget.md`, `…-linear.md`.
- **Correzione dell'utente, 2026-12-17 (chat):** «si in generale si, ma in generale usiamo piu card e componenti collassabili nelle spese e meno tabella excel». I valori che vengono da questa correzione e non da un riferimento sono marcati «correzione dell'utente 2026-12-17».
- **Dove stanno i valori nel file:** il blocco `:root` che apre la sezione «CANDIDATA 2026-12-17 · area spese» in fondo allo `<style>`; le regole di componente seguono nello stesso blocco.

## 1. Variabili aggiunte

| Ruolo | Variabile | Valore | Provenienza |
|---|---|---|---|
| Curva delle transizioni di colore (hover, pillole, chip, freccia dei blocchi) | `--curva-colore` | `cubic-bezier(.25,.46,.45,.94)` | da Linear: ease-out-quad `(.25,.46,.45,.94)` (misura 2026-12-17) |
| Durata di hover, cambi di colore e rotazione della freccia | `--durata-rapida` | `150ms` | da Linear: «background-color .15s ease-out-quad» (misura 2026-12-17) |
| Durata di apertura e chiusura dei blocchi | `--durata-richiudi` | `200ms`, con `--curva-moto` `cubic-bezier(.16,1,.3,1)` della guida | correzione dell'utente 2026-12-17 |
| Altezza di pillole e chip | `--alt-pillola` | `32px` | da Mercury: chip 32px (misura 2026-12-17); Linear ha tab a pillola da 28px |
| Altezza delle righe-scheda delle spese | `--riga-spesa` | `56px` sotto 900px, `44px` da 900px | adattato, vedi §4 |
| Fondo del chip | `--chip-fondo` | `rgba(255,255,255,.06)` | da Mercury: `rgba(175,178,206,.08)` (misura 2026-12-17), portato su bianco neutro |
| Bordo del chip | `--chip-bordo` | `rgba(255,255,255,.2)` | da Mercury: bordo `.8px rgba(175,178,206,.2)` (misura 2026-12-17) |
| Bordo del chip aperto | `--chip-bordo-aperto` | `rgba(255,255,255,.36)` | da Mercury: «aperto bordo al 36%» (misura 2026-12-17) |
| Spessore del bordo del chip | `--chip-spessore` | `.8px` | da Mercury: bordo `.8px` (misura 2026-12-17) |
| Ombra dei pannelli che galleggiano (popover, scheda del dettaglio) | `--ombra-flottante` | `inset 0 0 0 1px rgba(255,255,255,.08), 0 12px 32px #000` | da Linear: pannello flottante `inset 0 0 0 1px rgba(255,255,255,.08) + 0 12px 32px rgb(8,9,10)` (misura 2026-12-17) |
| Larghezza della scheda del dettaglio | `--dettaglio-largo` | `424px` | da Mercury: scheda flottante a destra, 424px (misura 2026-12-17) |
| Dimensione dei decimali | `--decimali` | `.73em`, applicata come `max(12px, .73em)` | da Mercury: decimali al 73% (misura 2026-12-17); col minimo a 12px, vedi §4 |
| Hover delle righe | `--hover-riga` | `rgba(255,255,255,.03)` | valore della guida (righe), ora con la durata di Linear |

## 2. Valori per componente

| Componente | Valore | Provenienza |
|---|---|---|
| Blocco richiudibile | intestazione = un pulsante largo quanto il blocco, alto almeno 56px sotto 900px e 48px da 900px, con `aria-expanded` e `aria-controls`; freccia 18px che ruota di 90° in `.15s --curva-colore`; il corpo si apre con `grid-template-rows: 0fr → 1fr` in `.2s cubic-bezier(.16,1,.3,1)` e si chiude con lo stesso tempo; il corpo chiuso è inerte (né fuoco né lettore di schermo) | correzione dell'utente 2026-12-17 |
| Scheda | fondo `--sfondo-alt` `#0a0a0a`, bordo `1px --bordo` `#242424`, raggio `--raggio` 12px, nessuna ombra | superfici, bordo e raggio della guida (§1, §3); correzione dell'utente 2026-12-17 |
| Sezione richiudibile (Budget del mese, Fondi, gruppi delle ricorrenti) | sul nero, filetto alto `--bordo-forte` come le sezioni della guida, titolo serif 20px (`--t-lg`), totale a destra nell'intestazione, 24px fra due sezioni | forma della sezione dalla guida (§4 «Blocco»); correzione dell'utente 2026-12-17 |
| Sotto-navigazione delle spese | 5 pillole: Registro, Ricorrenti, Budget e fondi, Categorie, Vista tabella; alte 32px, raggio pieno, prosa 500 13px, transizione `.15s --curva-colore`; scelta in blu tenue con contorno blu | pillole da Linear: «Tab a pillola 28px, 12px/510, raggio pieno; transizione bg e colore .15s» (misura 2026-12-17); ordine e «Vista tabella» per ultima: correzione dell'utente 2026-12-17 |
| Riepilogo del periodo | tre schede piccole affiancate (Uscite, Entrate, Saldo): numero mono 20px, etichetta prosa 500 14px; sotto 900px scorrono in orizzontale, larghe almeno 156px, con aggancio | tre valori a 19-20px con etichetta 14px da Mercury (misura 2026-12-17); schede e scorrimento: correzione dell'utente 2026-12-17 |
| Chip di filtro | alti 32px, raggio 8px, bordo .8px, aperto bordo al 36%; con un valore scelto fondo blu tenue e bordo blu; popover a 8px sotto, 240-320px, voci alte 44px | da Mercury (misura 2026-12-17) |
| Giorno del registro | scheda richiudibile: in testa nome del giorno («Oggi», «Ieri», poi il giorno della settimana) e data, numero dei movimenti (con «dal fondo X € a parte»), totale del giorno in mono tabellare a destra; oggi e ieri aperti, gli altri chiusi col totale visibile; con un filtro attivo tutti aperti | correzione dell'utente 2026-12-17 |
| Riga-scheda di spesa | colonne `36px` (icona) · testo · importo; nessun bordo di griglia, divisore tenue `rgba(255,255,255,.05)` fra le righe, raggio 8px all'hover; icona della categoria 18px su un quadrato 36px `--superficie-alta`; descrizione su una riga, sotto «categoria · chi» in prosa 12px fioca; importo mono a destra, tabellare, vero «−»; uscite `--testo`, entrate `--secondario` | correzione dell'utente 2026-12-17; cifre da Mercury: «tabular-nums, decimali al 73%, segno «−» vero; uscite bianche, entrate verdi» (misura 2026-12-17) |
| Spesa pagata dal fondo | segno «dal fondo Satispay» a bordo tratteggiato, importo in `--testo-tenue`; fuori dal totale del mese, del giorno e dai budget | dalla richiesta dell'utente |
| Ricorrenti in arrivo nel registro | in fondo, una scheda richiudibile «In arrivo a dicembre» (aperta), righe attenuate in corsivo con la pillola «in arrivo» alta 20px, 12px | da Actual Budget: «riga attenuata in corsivo, … pillola di stato («In arrivo» …)» (misura 2026-12-17) |
| Scheda del dettaglio (da 900px) | a destra a 16px dai bordi, 424px, fondo `--superficie`, raggio 12px, `--ombra-flottante`, nessun velo; la pagina si stringe e resta visibile; ingresso opacità 0 → 1 e `translateX(24px)` → 0 in `.15s cubic-bezier(.16,1,.3,1)`; sotto 900px il pannello dal basso della guida | da Mercury (misura 2026-12-17) |
| Scheda di budget o fondo | intestazione-pulsante con nome (e periodo o ricarica), **rimasto grande** in mono 26px (`--t-xl`) con «€ rimasti», «speso X di Y €» 13px, barra della guida (2px, verde, rossa se oltre); aperta mostra le ultime 3 spese e le azioni. Budget: «Vedi tutte», «Modifica il budget». Fondo: riga del riporto, avvertenza sotto il 20%, «Segna una spesa dal fondo», «Importa da Satispay», «Vedi tutte». Una colonna, due da 1100px | correzione dell'utente 2026-12-17; barra dalla guida §4 «Budget» |
| Rimasto | positivo `--testo`, zero `--testo-fioco`, negativo `--errore`; anche sotto 900px è il numero grande della scheda, non più una pillola | colori da Actual Budget: «Residuo: positivo testo normale; zero attenuato; negativo #FF9B9B» (misura 2026-12-17); niente pillola: correzione dell'utente 2026-12-17 |
| Scheda di ricorrente | pulsante-scheda alto almeno 64px: icona della categoria, descrizione, «prossimo addebito il … · ogni mese» (o «prossimo accredito», o «rata x/y»), importo a destra; il fondo ha la pillola «fondo» e «rimasti X €»; le rate hanno la barra. Sezioni richiudibili Fondi, Uscite fisse, Entrate, Rate, col totale al mese in testa | correzione dell'utente 2026-12-17 |
| Avvertenza del fondo | icona 16px in `--errore`, testo `--testo` 13px, quando il rimasto è sotto il 20% di riporto + ricaricato | dalla richiesta dell'utente; la guida non ha un colore «attenzione» (§1) |
| Importazione da Satispay (finta) | pannello della guida; tre passi; anteprima di 5 righe alte 56px con casella 18px; pillole «ricarica» (verde), «spesa dal fondo», «già presente»; doppioni senza spunta | composizione sui componenti della guida |
| Profondità | fondi (`#000`, `#0a0a0a`, `#121212`, `#1b1b1b`) e bordi; ombra solo su popover e scheda del dettaglio | da Linear: «profondità da tre grigi … più bordo»; «ombra solo sul pannello flottante» (misura 2026-12-17) |

## 3. Tolto o cambiato con la correzione dell'utente 2026-12-17

| Prima | Ora |
|---|---|
| Registro come elenco continuo con intestazione del giorno appiccicosa (da Mercury, testata appiccicosa 40px) | schede del giorno richiudibili, senza intestazione appiccicosa |
| Righe con colonna della categoria da 9rem e colonna dell'importo da 7.5rem da 600px | righe-scheda senza colonne: categoria e chi nella seconda riga, icona della categoria a sinistra |
| Il filo che lega le spese dello stesso budget, nel registro | tolto dal registro: con i giorni chiusi non legherebbe righe visibili (resta in Home, che non cambia) |
| Riepilogo in tre numeri nudi, a 45px uno dall'altro (da Mercury) | tre schede piccole |
| «Budget e fondi» come tabella unica con bande piene (da Actual Budget: banda `#334E68`, peso 600) e la variabile `--banda-fondo` | due sezioni richiudibili con una scheda per voce; `--banda-fondo` tolta |
| Rimasto in pillola sotto 900px (da Actual Budget: raggio 16, 12px, alta 25px) | numero grande della scheda a ogni larghezza |
| Ricorrenti in elenchi «Ogni mese», «Ogni qualche mese», «A rate» | schede in sezioni Fondi, Uscite fisse, Entrate, Rate (aggiunta nei dati finti la ricorrente «Stipendio», per la sezione Entrate) |
| Pillole: Registro, Tabella, Ricorrenti, Budget e fondi, Categorie | Registro, Ricorrenti, Budget e fondi, Categorie, Vista tabella; anche la pagina, la barra laterale e il menu «Altro» dicono «Vista tabella» |

## 4. Valori adattati, col perché

| Valore | Nel riferimento | Qui | Perché |
|---|---|---|---|
| Altezza delle righe | Linear 28px, Actual 32px, Mercury 50,6px (misura 2026-12-17) | 56px sotto 900px, 44px da 900px | utenti inesperti: bersagli tattili almeno 44px (guida §7 regola 6) |
| Decimali | Mercury 73% di 15px = 10,95px (misura 2026-12-17) | `max(12px, .73em)`: 12px nelle righe, 73% nei numeri grandi | nessun testo sotto 12px (guida §7 regola 1) |
| Pillole e chip | Linear 28px, Mercury 32px (misura 2026-12-17) | 32px visibili, area di tocco 44px (margine invisibile di 6px sopra e sotto) | bersagli tattili almeno 44px |
| Testo delle pillole | Linear 12px/510 (misura 2026-12-17) | 13px peso 500 | scala della guida (`--t-sm`) |
| Chiusura della scheda del dettaglio | Mercury non chiude con Escape (misura 2026-12-17) | pulsante ed Escape | difetto loro, da non copiare |
| Ingresso della scheda | Mercury `translateX(200px)` (misura 2026-12-17) | `translateX(24px)` | richiesto dalla consegna |
| Fondi e bordi dei chip | grigi bluastri di Mercury (misura 2026-12-17) | bianco neutro alle stesse opacità | la guida è su nero pieno con grigi neutri (§1) |
| Ombra flottante | Linear `rgb(8,9,10)` (misura 2026-12-17) | `#000` | il nero della guida |
| Raggio della scheda del dettaglio | Mercury 24px (misura 2026-12-17) | 12px (`--raggio`) | la scala dei raggi della guida è 8/12/16px |

## 5. Valore della guida scritto nel file

- `--t-xs` vale **12px** (`.75rem`) invece degli 11px rimasti nella copia: è il valore già fissato dalla guida (deroga del 2026-12-06, `docs/direzione-visiva.md` §3), non un cambio.

## 6. Cosa non c'è

- Nessun interruttore «Guida attuale / Candidata»: terrebbe due copie delle pagine delle spese.
- La pagina «Categorie» non esisteva nella guida: è nuova e minima, un elenco di righe-scheda dentro una scheda.
- La Home non cambia, salvo la scheda «Fondi»: «Ultimi movimenti» resta col registro della guida (colonne e filo).
- La pagina non è stata aperta in un browser: resa, aperture e chiusure dei blocchi, scorrimento delle schede del riepilogo non sono verificati a occhio.
- Il formato dell'esportazione di Satispay non è verificato: l'anteprima è finta e non legge nessun file.
