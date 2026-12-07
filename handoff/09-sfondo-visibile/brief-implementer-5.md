# BRIEF 5 — unità 09 Eton: tenere la sola variante B

Repo G:\Sviluppo\Eton, radice, niente commit. Nell'albero c'è il diff del brief 4 (handoff/09-sfondo-visibile/brief-implementer-4.md): `wwwroot/js/sfondo-neurale.js` con quattro varianti 0/A/B/C e un bottone temporaneo. L'utente ha scelto B.

## 1. wwwroot/js/sfondo-neurale.js
- Resta solo la variante B, con i valori e le formule del brief 4 invariati (320 nodi, semiassi 3.2/1.8/3.2, CAM 2.6, DIST .65, MAXGRADO 4; Bézier ±(.16 + .03·sin(t·.4 + φ)); fili alpha .08 + .34k in 8 fasce; viaggiatori 6% dei fili, max 40, telefono 16; campo di particelle; sfocato dei vicini; respiro +.35 px; vignetta .42; motore comune: nebbia, camera con scroll smorzato, telefono nodi ×.6).
- Togli: la variante 0 e la sua funzione di disegno (`disegnaClassico`), la variante A, la variante C, `disegnaImpulsi` (non serve più a B), la tabella `VARIANTI`/`ORDINE` (i valori di B diventano costanti, come prima `QUANTI`, `DIST`, `CAM`, `MAXGRADO`), il bottone temporaneo, `sessionStorage` e `CHIAVE_VARIANTE`, ogni ramo `if (variante …)`.
- `rigenera()` resta solo se serve per il passaggio della soglia dei 768 px (nodi ×.6 sul telefono) e per il resize del campo; altrimenti inline.
- `ferma()` torna a togliere solo ciclo e ascoltatori.
- Intestazione del file: riscritta per il disegno unico «dentro la rete», ispirato a SLY (`handoff/09-sfondo-visibile/specifica-ui-sly.md`), scelto dall'utente il 2026-12-07 fra quattro varianti; il tetto di luminanza invariato (source-over, solo `tinta`/`luce`/nero, alpha in [0,1]; rimando al commento di app.css). Commenti interni dove servono, in italiano, nello stile esistente.
- Il contratto resta: `export function avvia(tela)` → `{ ferma() }`; 30 fps; dpr ≤ 1,5; fermo a scheda nascosta; seme 20261206; ripieghi `tinta = [76,141,255]`, `luce = [114,152,66]`.

## 2. docs/direzione-visiva.md §5
- Aggiorna nella tabella le righe che il disegno nuovo cambia (Nodi, Collegamenti, Nebbia, Impulsi → viaggiatori, Fili, Parallasse/scroll smorzato), nella forma già usata: valore nuovo e fonte Eton `wwwroot/js/sfondo-neurale.js:<riga>` accanto alla riga del prototipo. Nessuna riga nuova per gli elementi che il prototipo non aveva: vanno nel paragrafo.
- Riscrivi il paragrafo «Deroga al prototipo (decisa 2026-12-07, unità 09, da ratificare)»: valori del prototipo (come oggi nel paragrafo) e disegno di Eton (B: tutti i valori sopra, campo di particelle, viaggiatori, sfocato, vignetta, scroll smorzato), perché (richiesta dell'utente di uno sfondo più tridimensionale dai riferimenti, scelta fra quattro varianti; tetto di luminanza invariato), Annullare (ripristinare sfondo-neurale.js del commit 8b0fb49 o del prototipo).
- §7 regola 4: gli impulsi dello sfondo in Eton sono ora «viaggiatori» verdi sui fili in source-over; aggiorna il richiamo.

NON TOCCARE: app.css, Shared/SfondoNeurale.razor(.css), pagine, servizi, handoff (salvo questo brief).
BUDGET: nessuna astrazione nuova; nessun file nuovo; il file deve tornare più corto di com'è ora.
SPECIFICA-UI: misurata da ui-recon | handoff/09-sfondo-visibile/specifica-ui-sly.md + guida approvata il 2026-12-06, docs/direzione-visiva.md §5. WCAG: 2.1 AA.
PROGETTO: nessun CLAUDE.md di progetto; commenti in italiano come quelli esistenti.

verifica: `node --check wwwroot/js/sfondo-neurale.js`; poi `mcp__synapse__build restart=true` (l'app è avviata con app_start su questa radice); `dotnet build|test` in shell lo nega `hooks/build-via-synapse.ps1`, e solo se il tool synapse fallisce si rilancia con `SYNAPSE_DOWN=1` davanti, detto nel resoconto. Non aprire browser.

Rispondi nel formato FATTO / DEVIAZIONI / VERIFICA / NOTE.
