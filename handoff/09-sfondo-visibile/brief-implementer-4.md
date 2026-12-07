# BRIEF 4 — unità 09 Eton: sfondo 3D dai riferimenti, tre varianti con selettore temporaneo

Repo G:\Sviluppo\Eton (Blazor WASM), lavori nella radice, niente commit. L'ultimo commit (8b0fb49) è la versione «0» di oggi.

## Obiettivo
Riscrivere il disegno di `wwwroot/js/sfondo-neurale.js` perché lo sfondo sia più tridimensionale e più vicino al riferimento SLY (misure in `handoff/09-sfondo-visibile/specifica-ui-sly.md`), con quattro varianti selezionabili dal vivo: 0 (il disegno di oggi, invariato), A, B, C. Un bottone temporaneo, creato dal modulo, le fa ciclare; l'utente sceglie, e in un brief successivo si terrà la sola variante scelta e si toglierà il bottone.

## File
- `wwwroot/js/sfondo-neurale.js` — unico file da modificare.
- NON TOCCARE: `wwwroot/css/app.css` (intensità .24, `--neurale-tinta` #4c8dff, `--neurale-impulso` #729842 restano), `Shared/SfondoNeurale.razor` e `.razor.css`, pagine, servizi, docs, handoff (salvo questo brief).

## Vincolo che non si tocca: il tetto di luminanza
Il commento di app.css:269-286 lo spiega. In pratica, in ogni variante:
- solo compositing `source-over` (mai "lighter", mai `ctx.filter`, mai `shadowBlur`, nessun filtro CSS sul canvas);
- ogni fillStyle/strokeStyle usa SOLO `tinta`, `luce` o il nero (la vignetta), con alpha in [0, 1]; nessun altro colore, nessun bianco;
- la vignetta è un gradiente radiale NERO disegnato nel canvas per ultimo (trasparente fino al 52% del raggio, poi nero fino ad alpha .42 in B, .25 in C): scurisce soltanto.
Così il pixel più chiaro resta ≤ colore pieno × .24, come oggi.

## Contratto che resta
- `export function avvia(tela)` → `{ ferma() }`, stesso uso da `Shared/SfondoNeurale.razor:40`.
- 30 fotogrammi al secondo (scarto sotto 32 ms), dpr ≤ 1,5, fermo a scheda nascosta (`visibilitychange`), ascoltatori tolti in `ferma()` — ora anche il bottone va tolto dal DOM in `ferma()`.
- Seme fisso: ogni variante genera la sua rete con un generatore `caso()` riseminato a 20261206 al cambio di variante, così ogni variante è sempre uguale a sé stessa.
- `colori()` e i ripieghi `tinta = [76,141,255]`, `luce = [114,152,66]` restano.

## Variante 0
Il disegno attuale, identico (stessi valori, stesse formule): spostalo in una funzione/configurazione senza cambiarne il risultato.

## Motore comune ad A, B, C
- Nebbia con la profondità: `k = Math.exp(-.35 * Math.max(0, prof - 1.5)) * smoothstep(.3, .8, prof)` con `smoothstep(a,b,x)` = interpolazione di Hermite clampata; nodi con `prof < .3` saltati, e saltati i fili che li toccano.
- Fili: spessore `clamp(CAM / prof_medio, .5, 3)`, alpha per variante (sotto) in funzione di k del filo = min(k dei due nodi); raggruppa i fili in 8 fasce di k (non 4) e traccia una path per fascia, con spessore e alpha della fascia.
- Nodi: raggio `1.4 * CAM / prof`, alpha `.5 + .5 * k`.
- Camera: `sc += (window.scrollY - sc) * .06` (scroll smorzato); `yaw = t * .04 + par.x * .3 + sc * .0004`; `pitch = .20 + .08 * Math.sin(t * .07) + par.y * .16`. Parallasse puntatore e inclinazione come oggi.
- Telefono (`W < 768`): numero di nodi × .6, niente «sfocato dei vicini» (B), campo con la formula telefono.
- Nessuna allocazione per fotogramma oltre a quelle che già fa il disegno di oggi; i gradienti si creano solo per gli oggetti che li usano.

## Variante A «Profondità»
- 220 nodi, ellissoide di semiassi (2.6, 1.5, 2.4), CAM 3.0, DIST .55, MAXGRADO 4.
- Fili retti, alpha `.15 + .60 * k`.
- Impulsi come la variante 0 (al massimo 3, stessi tempi, stesso disegno, colore `luce`).
- Respiro del raggio dei nodi ±10%: `r *= 1 + .1 * Math.sin(t * .9 + n.f)`.
- Niente campo di particelle, niente vignetta.

## Variante B «Dentro la rete» (la più vicina a SLY)
- 320 nodi, semiassi (3.2, 1.8, 3.2), CAM 2.6, DIST .65, MAXGRADO 4.
- Fili come Bézier quadratiche: controllo sul punto medio spostato lungo la perpendicolare (in coordinate schermo) di `lunghezza * s * (.16 + .03 * Math.sin(t * .4 + φ))`, con `s` = ±1 alterno per indice del filo e `φ` = indice × 1,7. Alpha `.08 + .34 * k`.
- Viaggiatori: sul 6% dei fili (scelti col seme), 1 o 2 per filo, al massimo 40 (telefono 16). Posizione `u = (t * (.11 + (i % 4) * .02) + j / quanti + i * .13) % 1` lungo la stessa Bézier; disco pieno colore `luce`, raggio `(1.4 + 1.3 * k) * CAM / prof_medio`, alpha `(.4 + .5 * k) * (1 - Math.abs(u - .5) * 1.1)`.
- Campo di particelle (strato davanti, in coordinate schermo, fuori dalla camera, disegnato dopo la rete e prima della vignetta): `n = Math.min(200, Math.round(W * H / 24000))` (telefono `W * H / 60000`); raggio .4–1.3, alpha .15–.5, colore `tinta`; deriva 2,7 px/s in direzione casuale (col seme), wrap ai bordi con margine 10 px; parallasse `-par.x * 8`, `-par.y * 8` px. Rigenerato al resize.
- Sfocato dei vicini: nodi con `prof < 1.3` disegnati con raggio × 2,5 e alpha × .2 (disco pieno, niente blur).
- Respiro: raggio nodo `+ .35 * Math.sin(t * .9 + n.f)` px.
- Impulsi della variante 0: no (li sostituiscono i viaggiatori).
- Vignetta nera: trasparente fino al 52% del raggio (raggio = metà della diagonale), poi fino a alpha .42.

## Variante C «Via di mezzo»
- 260 nodi, semiassi (2.8, 1.6, 2.8), CAM 2.8, DIST .60.
- Bézier come B ma curvatura ±.10 (con la stessa oscillazione .03).
- Fili alpha `.12 + .50 * k`.
- Viaggiatori come B ma al massimo 20 (telefono 10).
- Campo come B ma metà particelle e alpha .1–.3.
- Niente sfocato dei vicini. Vignetta come B ma alpha finale .25.

## Selettore temporaneo
- Il modulo crea un `<button type="button">` appeso a `document.body`, `position: fixed`, in basso al centro (`left: 50%; transform: translateX(-50%); bottom: 88px` sopra la barra del telefono), z-index 1000, stile inline minimale coerente: fondo #000, bordo 1px #333, testo #f2f2f2 13px, raggio 8px, padding 6px 12px, font `inherit`.
- Testo «Sfondo: 0 / A / B / C» con la variante attiva (es. «Sfondo: B — cambia»); `aria-label` «Cambia variante dello sfondo, ora B».
- Al click: variante successiva (0→A→B→C→0), salvata in `sessionStorage` chiave `eton-sfondo-variante`; rigenera la rete (seme ripartito) senza ricaricare la pagina. All'avvio legge `sessionStorage` (default B).
- Commento in testa al blocco: «TEMPORANEO (unità 09): si toglie quando l'utente ha scelto la variante».
- `ferma()` lo rimuove.

## Commenti
Aggiorna l'intestazione del file (righe 1-27): disegno nuovo, quattro varianti temporanee, il tetto di luminanza invariato (rimando ad app.css), riferimento SLY (`handoff/09-sfondo-visibile/specifica-ui-sly.md`). Commenti in italiano, nello stile esistente.

## Budget di complessità
- Al massimo una struttura dati di configurazione per variante (un oggetto letterale per variante) e le funzioni interne che servono; nessun file nuovo, nessuna classe, nessuna libreria.
- Un helper con un solo call-site va inline.

SPECIFICA-UI: misurata da ui-recon | handoff/09-sfondo-visibile/specifica-ui-sly.md (riferimento SLY) + guida approvata il 2026-12-06, docs/direzione-visiva.md §5 (colori e intensità). WCAG: 2.1 AA.
PROGETTO: nessun CLAUDE.md di progetto; commenti in italiano come quelli esistenti in sfondo-neurale.js.

verifica: niente C#, quindi niente diagnostics; poi `mcp__synapse__build restart=true` (l'app è avviata con app_start su questa radice); `dotnet build|test` in shell lo nega `hooks/build-via-synapse.ps1`, e solo se il tool synapse fallisce si rilancia con `SYNAPSE_DOWN=1` davanti, detto nel resoconto. Se puoi, controlla la sintassi del modulo con un `Grep` mirato sui punti toccati; non aprire browser.

Rispondi nel formato FATTO / DEVIAZIONI / VERIFICA / NOTE.
