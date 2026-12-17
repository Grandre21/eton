# Eton · Candidata area spese del 2026-12-17

- **Pagina:** `handoff/direzione-visiva/candidata-2026-12-17.html` (copia per intero di `docs/direzione-visiva.html`, poi cambiata solo nell'area spese; il riquadro in testa elenca i cambi).
- **Base:** la guida approvata, variante D (`docs/direzione-visiva.md`). Colori, caratteri, tre livelli di testo, scala dei testi, sfondo neurale e movimento della guida non cambiano.
- **Misure:** `handoff/direzione-visiva/misure/2026-12-17-mercury.md`, `…-actual-budget.md`, `…-linear.md`. Ogni valore qui sotto porta la sua riga di misura.
- **Dove stanno i valori nel file:** il blocco `:root` che apre la sezione «CANDIDATA 2026-12-17 · area spese» in fondo allo `<style>` (righe 742-946); le regole di componente seguono nello stesso blocco.

## 1. Variabili aggiunte

| Ruolo | Variabile | Valore | Provenienza |
|---|---|---|---|
| Curva delle transizioni di colore (hover, pillole, chip) | `--curva-colore` | `cubic-bezier(.25,.46,.45,.94)` | da Linear: ease-out-quad `(.25,.46,.45,.94)` (misura 2026-12-17) |
| Durata di hover e cambi di colore | `--durata-rapida` | `150ms` | da Linear: «background-color .15s ease-out-quad» (misura 2026-12-17) |
| Altezza di pillole e chip | `--alt-pillola` | `32px` | da Mercury: chip 32px (misura 2026-12-17); Linear ha tab a pillola da 28px |
| Altezza delle righe di spese, ricorrenti, budget | `--riga-spesa` | `56px` sotto 900px, `44px` da 900px | adattato, vedi §3 |
| Fondo del chip | `--chip-fondo` | `rgba(255,255,255,.06)` | da Mercury: `rgba(175,178,206,.08)` (misura 2026-12-17), portato su bianco neutro |
| Bordo del chip | `--chip-bordo` | `rgba(255,255,255,.2)` | da Mercury: bordo `.8px rgba(175,178,206,.2)` (misura 2026-12-17) |
| Bordo del chip aperto | `--chip-bordo-aperto` | `rgba(255,255,255,.36)` | da Mercury: «aperto bordo al 36%» (misura 2026-12-17) |
| Spessore del bordo del chip | `--chip-spessore` | `.8px` | da Mercury: bordo `.8px` (misura 2026-12-17) |
| Ombra dei pannelli che galleggiano (popover, scheda del dettaglio) | `--ombra-flottante` | `inset 0 0 0 1px rgba(255,255,255,.08), 0 12px 32px #000` | da Linear: pannello flottante `inset 0 0 0 1px rgba(255,255,255,.08) + 0 12px 32px rgb(8,9,10)` (misura 2026-12-17); il nero di Linear diventa il nero della guida |
| Larghezza della scheda del dettaglio | `--dettaglio-largo` | `424px` | da Mercury: scheda flottante a destra, 424px (misura 2026-12-17) |
| Dimensione dei decimali | `--decimali` | `.73em`, applicata come `max(12px, .73em)` | da Mercury: decimali al 73% (10.95px su 15px) (misura 2026-12-17); col minimo a 12px, vedi §3 |
| Fondo della banda di gruppo (Budget e fondi) | `--banda-fondo` | `var(--superficie-alta)` = `#1b1b1b` | da Actual Budget: «banda piena #334E68, peso 600» (misura 2026-12-17), portata sul grigio della guida |
| Hover delle righe | `--hover-riga` | `rgba(255,255,255,.03)` | valore della guida (righe, `prototipo-app.html:419`), ora con la durata di Linear |

## 2. Valori per componente

| Componente | Valore | Provenienza |
|---|---|---|
| Sotto-navigazione delle spese | 5 pillole (Registro, Tabella, Ricorrenti, Budget e fondi, Categorie), alte 32px, raggio pieno, prosa 500 13px (`--t-sm`), spazio 4px, transizione di fondo e colore `.15s --curva-colore`; scelta: fondo `--accento-tenue` e contorno interno blu 1px | da Linear: «Tab a pillola 28px, 12px/510, raggio pieno; transizione bg e colore .15s» (misura 2026-12-17); scelta in blu dalla guida (blu = navigazione attiva) |
| Riepilogo del periodo | tre numeri (Uscite, Entrate, Saldo) in mono 400 20px (`--t-lg`), etichetta prosa 500 14px tenue, spazio 45px fra i numeri; «€» a 12px tenue | da Mercury: «tre valori (netto, entrate, uscite) a 19px con etichetta 14px #C3C3CC, gap 45px» (misura 2026-12-17) |
| Chip di filtro | alti 32px, raggio 8px (`--raggio-s`), bordo .8px, aperto bordo al 36%; con un valore scelto: fondo blu tenue e bordo blu; popover sotto il chip a 8px, largo 240-320px, raggio 8px, fondo `--superficie`, `--ombra-flottante`; voci del popover alte 44px | da Mercury: «chip 32px, raggio 8, fondo …, bordo .8px …, aperto bordo al 36%; ciascuno apre un popover» (misura 2026-12-17) |
| Intestazione del giorno | resta in cima scorrendo (`position:sticky`), alta almeno 40px, prosa 500 13px tenue a sinistra, totale del giorno in mono 13px tabellare a destra, filetto `--bordo-forte` | da Mercury: «Testata appiccicosa, 40px, 13/20 peso 400 #9D9DA8» (misura 2026-12-17); il gruppo per giorno è della consegna (Mercury non raggruppa per data) |
| Riga di spesa | colonne `22px` (filo) · descrizione · categoria `9rem` · importo `7.5rem` da 600px; importo mono, cifre tabellari, a destra, vero «−» (U+2212); uscite `--testo`, entrate `--secondario` | da Mercury: «Importo a destra, 15/24, tabular-nums, decimali al 73%, segno «−» vero; uscite bianche, entrate verdi» (misura 2026-12-17) |
| Spesa pagata dal fondo | segno «dal fondo Satispay» a bordo tratteggiato, importo in `--testo-tenue`; fuori dal totale del mese, del giorno e dai budget | dalla richiesta dell'utente; il segno riusa `.segno` della guida |
| Ricorrenti in arrivo nel registro | in fondo all'elenco, gruppo «In arrivo a dicembre», righe in `--testo-tenue`, descrizione in corsivo, pillola «in arrivo» alta 20px, raggio pieno, 12px | da Actual Budget: «Ricorrenti programmate DENTRO lo stesso elenco: riga attenuata in corsivo, … pillola di stato («In arrivo» …)» (misura 2026-12-17) |
| Scheda del dettaglio (da 900px) | fissa a destra a 16px dai bordi, larga 424px, fondo `--superficie`, raggio 12px (`--raggio`), `--ombra-flottante`, nessun velo; la pagina si stringe di 440px e resta tutta visibile; ingresso opacità 0 → 1 e `translateX(24px)` → 0 in `.15s cubic-bezier(.16,1,.3,1)` | da Mercury: «scheda flottante a destra, 424px, … nessun velo; la lista resta visibile»; «opacity 0 + translateX(200px) → 1 + 0; transition .15s cubic-bezier(.16,1,.3,1)» (misura 2026-12-17) |
| Dettaglio sotto 900px | pannello dal basso della guida (velo, maniglia, raggio 16px) | guida, `docs/direzione-visiva.md` §4 «Pannello» |
| Contenuto del dettaglio | importo mono 36px (`--t-2xl`) con «€» a .42em; campi con etichetta 12px (`--t-xs`) e valore 15px, righe di almeno 44px: Categoria, Data, Pagata da (I tuoi soldi / Fondo Satispay), Chi ha pagato, Si ripete, Note; «Modifica»; eliminazione staccata e confermata | etichette 12px da Mercury: «campi con etichetta 12px» (misura 2026-12-17); importo e cifra dalla guida §4 «Cifra del mese»; eliminazione dalla guida §7 regola 3 |
| Tabella «Budget e fondi» | una tabella sola su nero, senza riquadri; due gruppi a banda piena (`--banda-fondo`, 600, alta 44px) con freccia per comprimere e il totale sulla stessa riga; intestazioni di colonna mono 12px maiuscole fioche (come la guida); colonne Previsto (o Ricaricato) · Speso · Rimasto a destra, tabellari | da Actual Budget: «Tabella … senza riquadro»; «Gruppi: banda piena …, peso 600, triangolo per comprimere, totale del gruppo sulla stessa riga» (misura 2026-12-17) |
| Rimasto | positivo `--testo`, zero `--testo-fioco`, negativo `--errore`; sotto 900px in pillola: raggio 16px, 13px, alta 24px, fondo `--superficie` (negativo su `rgba(255,155,155,.08)`) | da Actual Budget: «Residuo: positivo testo normale; zero attenuato; negativo #FF9B9B»; «saldo in pillola #102A43, raggio 16, 12px, alta 25px» (misura 2026-12-17) |
| Barra di avanzamento per riga | quella della guida: alta 2px, angoli vivi, verde, rossa se oltre, larga al massimo 320px | guida §4 «Budget» |
| Fondo nella tabella | riga «Fondo Satispay» con il riporto del mese prima scritto a parte sotto il nome; Rimasto = riporto + ricaricato − speso | dalla richiesta dell'utente |
| Avvertenza del fondo | icona 16px in `--errore`, testo `--testo` 13px, quando il rimasto è sotto il 20% di riporto + ricaricato | dalla richiesta dell'utente; la guida non ha un colore «attenzione» (§1), si usa quello d'errore solo sull'icona |
| Importazione da Satispay (finta) | pannello dal basso o da destra della guida; tre passi; righe dell'anteprima alte 56px con casella 18px; pillole di tipo alte 20px, 12px («ricarica» in verde, «spesa dal fondo», «già presente»); doppioni attenuati e senza spunta | composizione nuova sui componenti della guida |
| Profondità | sezioni e righe su fondi e filetti, nessuna ombra; ombra solo su popover e scheda del dettaglio | da Linear: «profondità da tre grigi … più bordo»; «ombra solo sul pannello flottante» (misura 2026-12-17) |

## 3. Valori adattati, col perché

| Valore | Nel riferimento | Qui | Perché |
|---|---|---|---|
| Altezza delle righe | Linear 28px, Actual 32px, Mercury 50,6px (misura 2026-12-17) | 56px sotto 900px, 44px da 900px | l'app è provata con utenti inesperti: bersagli tattili almeno 44px (guida §7 regola 6); sul telefono la riga porta due livelli di testo |
| Decimali | Mercury 73% di 15px = 10,95px (misura 2026-12-17) | `max(12px, .73em)`: 12px nelle righe (80%), 26px nell'importo grande | nessun testo sotto 12px (guida §7 regola 1) |
| Pillole e chip | Linear 28px, Mercury 32px (misura 2026-12-17) | 32px visibili, area di tocco 44px (un margine invisibile di 6px sopra e sotto) | bersagli tattili almeno 44px senza ingrossare il segno |
| Testo delle pillole | Linear 12px/510 (misura 2026-12-17) | 13px peso 500 | la scala della guida (`--t-sm`) e la lettura di utenti inesperti |
| Uscita della scheda | Mercury non chiude con Escape (misura 2026-12-17) | chiude col pulsante ed Escape | difetto loro, da non copiare |
| Spostamento d'ingresso della scheda | Mercury `translateX(200px)` (misura 2026-12-17) | `translateX(24px)` | richiesto dalla consegna; con .15s uno spostamento lungo si legge come uno scatto |
| Pillola del rimasto | Actual 12px, alta 25px (misura 2026-12-17) | 13px, alta 24px | stessa scala della guida (`--t-sm`) |
| Fondo del chip, bordo, banda | grigi bluastri di Mercury e Actual (misura 2026-12-17) | bianco neutro alle stesse opacità; banda `#1b1b1b` | la guida è su nero pieno con grigi neutri (§1) |
| Ombra flottante | Linear `rgb(8,9,10)` (misura 2026-12-17) | `#000` | il nero della guida |
| Raggio della scheda del dettaglio | Mercury 24px (misura 2026-12-17) | 12px (`--raggio`) | la guida ha angoli vivi o raggi da 8/12/16px; 24px non è nella sua scala |

## 4. Valore della guida scritto nel file

- `--t-xs` vale **12px** (`.75rem`) invece degli 11px rimasti nella copia: è il valore già fissato dalla guida (deroga del 2026-12-06, `docs/direzione-visiva.md` §3); non è un cambio, ma senza questa riga le etichette nuove da `--t-xs` sarebbero uscite a 11px.

## 5. Cosa non c'è

- Nessun interruttore «Guida attuale / Candidata»: terrebbe due copie delle pagine delle spese nello stesso file.
- La pagina «Categorie» del prototipo non esisteva: è nuova e minima (totale del mese per categoria, spese dal fondo a parte, tocco = registro filtrato).
- La pagina non è stata aperta in un browser: resa, scorrimento dell'intestazione del giorno e animazioni non sono verificati a occhio.
- Il formato dell'esportazione di Satispay non è verificato: l'anteprima è finta e non legge nessun file.
