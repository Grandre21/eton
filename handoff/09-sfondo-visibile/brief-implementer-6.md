# BRIEF 6 — unità 09 Eton: correzioni dei revisori sullo sfondo B

Repo G:\Sviluppo\Eton, radice, niente commit. Nell'albero c'è il diff del brief 5 (sola variante B). Non cambiare l'aspetto oltre ciò che è scritto qui; il tetto di luminanza resta (solo source-over; solo `tinta`, `luce`, nero; alpha in [0,1]).

## wwwroot/js/sfondo-neurale.js

1. **`disegna(dt)` torna dentro `frame`** (oggi helper con un solo call-site, :175 e :292). In `frame`, dopo `t += dt`: i tre smorzamenti insieme (`par.x`, `par.y`, `sc += ((window.scrollY || 0) - sc) * .06`), poi setTransform/source-over/clearRect, poi il corpo di oggi di `disegna`, invariato, a passate separate da commenti come nel commit 8b0fb49.
2. **Punto di controllo sul filo, non in variabili della chiusura.** Gli archi diventano oggetti `{ a, b, kx: 0, ky: 0 }` (in `genera`). Nel ciclo che riempie le fasce, per ogni filo visibile calcola `c = (i % 2 ? 1 : -1) * (CURVA + .03 * Math.sin(t * .4 + i * 1.7))` (stesso segno, stessa fase e stessa formula di oggi in `controllo`: verifica che il risultato sia identico), `e.kx`, `e.ky`, e metti nella fascia l'oggetto arco. Tratto e viaggiatori leggono `e.kx/e.ky`. Spariscono `controllo`, `kx`/`ky` della chiusura e la doppia indirezione `nodi[archi[...][0]]`.
3. **Vignetta creata in `misura()`** dopo l'assegnazione di width/height (al posto di `vig = null`), con gli stessi stop di oggi; nel disegno restano solo `cx.fillStyle = vig; cx.fillRect(0, 0, W, H)`.
4. **Costanti con nome**: `const FASCE = 8;` e `const SEME = 20261206;` nel blocco delle costanti (:31-37), usate in tutti i punti dove oggi ci sono i letterali (fasce, `i < 8`, `Math.min(7, … * 8)`, `/ 8`, i due `20261206`).
5. **Viaggiatori**: `const VIAGGIATORI = 40, VIAGGIATORI_TEL = 16;` al posto dell'array; `const massimo = telefono ? VIAGGIATORI_TEL : VIAGGIATORI;`; `quanti2` → `sulFilo`.
6. **Resize senza salti** (`misura`, :140-157):
   - calcola W, H, dpr nuovi; se uguali ai precedenti, `return` subito (nessuna riassegnazione di width/height);
   - se cambia la soglia dei 768 px: come oggi (rete rigenerata con `seme = SEME`, campo rigenerato);
   - altrimenti, se cambia solo l'altezza (stessa larghezza e dpr, il caso della barra dell'indirizzo sul telefono): NON rigenerare il campo; scala la y delle particelle per `Hnuova / Hvecchia`;
   - se cambia la larghezza: rigenera il campo come oggi;
   - dopo ogni riassegnazione di `tela.width/height`, ridisegna subito un fotogramma (così il bitmap azzerato non resta vuoto fino al fotogramma dopo): estrai il minimo indispensabile perché `frame` possa disegnare senza avanzare il tempo, oppure azzera `ultimo` in modo che il prossimo rAF non venga scartato — scegli la forma più semplice e dillo in DEVIAZIONI.
7. **Dissolvenza vera vicino alla camera**: chiama `h` il fattore smoothstep(.3, .8, prof) già calcolato (:197) e salvalo sul nodo (`n.h`). Alpha dei nodi = `(.5 + .5 * n.k) * n.h`; alone dei vicini con la stessa moltiplicazione; per i fili moltiplica l'alpha della fascia per `Math.min(p.h, q.h)`: poiché la fascia ha un solo strokeStyle, metti `Math.min(p.h, q.h) < 1` nei fili di una fascia a parte? NO: più semplice — calcola la fascia del filo con `Math.min(p.k, q.k) * Math.min(p.h, q.h)` invece del solo k (k contiene già h: verifica; se k già include h, la dissolvenza dei fili c'è già e va toccato solo l'alpha dei nodi e dell'alone). Viaggiatori: alpha × `Math.min(p.h, q.h)`. Commento :181 aggiornato: «nebbia esponenziale con i lontani; dissolvenza (smoothstep) dei vicinissimi sull'alpha».

## docs/direzione-visiva.md §5

8. Riga «Impulsi» (:211): la parte del prototipo dice «in luce additiva (`lighter`)», non «in source-over»; la parte Eton resta (viaggiatori in source-over).
9. Paragrafo «Deroga al prototipo» (:218): aggiungi i rimandi `wwwroot/js/sfondo-neurale.js:<riga>` per nodi, alone dei vicini, campo di particelle, vignetta, viaggiatori — con le righe del file DOPO le modifiche di questo brief (rileggi il file alla fine e controlla ogni rimando, anche quelli della tabella :202-213, che le modifiche sposteranno).
10. Riga «Nebbia»: come il commento del punto 7.

NON TOCCARE: app.css, Shared/SfondoNeurale.razor(.css), pagine, servizi, handoff (salvo questo brief).
BUDGET: nessuna funzione nuova salvo, se indispensabile, una per il punto 6; nessun file nuovo.
SPECIFICA-UI: misurata da ui-recon | handoff/09-sfondo-visibile/specifica-ui-sly.md + guida approvata il 2026-12-06, docs/direzione-visiva.md §5. WCAG: 2.1 AA.
PROGETTO: nessun CLAUDE.md di progetto; commenti in italiano come quelli esistenti.

verifica: `node --check wwwroot/js/sfondo-neurale.js`; poi `mcp__synapse__build restart=true` (app avviata con app_start su questa radice); `dotnet build|test` in shell lo nega `hooks/build-via-synapse.ps1`, e solo se il tool synapse fallisce si rilancia con `SYNAPSE_DOWN=1` davanti, detto nel resoconto. Non aprire browser.

Rispondi nel formato FATTO / DEVIAZIONI / VERIFICA / NOTE.
