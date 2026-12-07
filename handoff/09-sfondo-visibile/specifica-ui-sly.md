# SPECIFICA-UI — SLY /engine (misurata da ui-recon il 2026-12-07)

Fonte: https://sly.clubop.site/engine → https://sly.systems/work/engine; bundle IntelligenceEngine-D2UtJ4dc.js, engineData-BuP94kie.js, FilmGrain-C6Wg0d8D.js. Valori letti dal codice servito e da getImageData.

## Tecnica
- Canvas 2D puro, nessuna libreria. Contenitore fixed inset-0 fondo #080808, canvas trasparente. Buffer = client × min(2, dpr). rAF continuo, dt = min(.05 s, delta).
- Ordine: particelle (coordinate schermo) → camera → nodi, fili, aloni, onde, centro.
- CSS sul canvas: hue-rotate per fase, valori fissi [0, −16, 26, 12, −8]°, transition 3.6s cubic-bezier(.22,1,.36,1).
- Sopra: grana (SVG feTurbulence baseFrequency .8, 2 ottave, tile 180px, opacity .05, mix-blend overlay); vignetta radial-gradient(ellipse at center, transparent 52%, rgba(0,0,0,.42) 100%); luce calda radial-gradient(120% 80% at 50% 120%, rgba(242,169,140,.07), transparent 60%).

## Colori
- Caldo #F2A98C; bianco fili rgba(236,236,236,…), particelle/nodi rgba(234,234,234,…).

## Particelle di campo (strato di fondo, fuori dalla camera)
- n = min(200, round(w·h/24000)) desktop, w·h/60000 sotto 768px.
- v = ±.045 px/frame; r = .4–1.3 px; alpha .06–.22; source-over, nessun alone; wrap con margine 10px.
- Mouse < 170px: spinta (1 − l/170)·.34 px/frame.

## Nodi (10)
- Su ellisse; rMul .84–1.13; nascita ritardata 200 + s·110 ms, g += (1 − g)·.055.
- Respiro raggio ellisse ±2%, periodo 19,6 s; raggio punto 3 (hot 4,4) + sin(t·.9 + seed)·.35.
- Repulsione mouse < 190px, spinta fino a 12px, ox += (target − ox)·.07.
- Fill rgba(234,234,234,.5·g); hot #F2A98C pieno; alone (solo hot) gradiente raggio 44, stop0 alpha .12–.5.

## Connessioni (centro → nodo), globalCompositeOperation "lighter"
- Bézier quadratica, controllo sulla perpendicolare al punto medio, curvatura ±(.16 + sin(t·.4 + u)·.03), segno alterno.
- Stroke rgba(236,236,236,.07·g) (.14 se attivo), 1px.
- Viaggiatori: 2–4 per curva, tt = (flow·(.11 + (u%4)·.02) + k/F + u·.13) % 1; alpha (.4 + …)·(1 − |tt − .5|·1.1); raggio 1.4–2.7 px; colore caldo; nessun gradiente.

## Centro
- Alone raggio 130, stop0 alpha .16; nucleo con respiro ±14% (periodo 6 s), disco caldo opaco.
- Anello che si espande: r = 26 + (t·34 % 60), alpha max(0, .3 − (r − 26)/200).

## Profondità
- Nessuna z per nodo, nessuna nebbia o blur. Profondità da: zoom camera 1 → 1.24, parallasse globale (mouse − centro)·.014 (±5–6 px), strato di particelle separato, additivo sui fili, vignetta e grana.

## Luminanza misurata
- Massimo 182/255 (nucleo); fuori dal centro 144–168 (punti hot e viaggiatori).
- Media fuori dal centro .5–.98/255. Istogramma: 95,1% dei pixel < 1/255, 2,4% 1–8, 1,8% 8–30, 0,6% oltre 30.
- Quadro: nero quasi pieno con pochi punti isolati luminosi.
