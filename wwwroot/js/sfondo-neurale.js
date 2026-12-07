// =============================================================================
// Sfondo neurale 3D: un canvas 2D fisso dietro tutta l'applicazione.
//
// Il disegno è «dentro la rete», ispirato a SLY (misure in
// handoff/09-sfondo-visibile/specifica-ui-sly.md) e scelto dall'utente il 2026-12-07 fra
// quattro varianti: una rete fitta di nodi in un volume ellissoidale, vista da vicino con
// proiezione prospettica; nebbia con la profondità; nodi e fili che si ingrandiscono
// avvicinandosi; fili curvi con viaggiatori di luce; un campo di particelle davanti alla
// rete; una vignetta nera ai bordi. La camera ruota lentissima, con parallasse col
// puntatore (o inclinazione su touch) e scroll smorzato. Densità dei pixel al massimo 1,5;
// 30 fotogrammi al secondo; fermo a scheda nascosta. I collegamenti si cercano una volta
// sola con una griglia spaziale: si guardano le 27 celle vicine, non tutte le coppie.
//
// La logica di partenza è quella della funzione N di handoff/direzione-visiva/prototipo-app.html
// (righe 984-1119), con la deroga di docs/direzione-visiva.md §5. Cambiano la forma
// (let/const, funzioni interne) e la possibilità di fermarla, che nel prototipo non serviva
// perché la pagina non veniva mai smontata.
//
// Il tetto di luminanza non cambia: in source-over ogni pixel del canvas è una media
// pesata dei colori disegnati e del trasparente, e la luminanza è convessa nei canali
// sRGB; se ogni colore pieno per l'intensità sta sotto il tetto (L ≤ 0,0176, il testo
// fioco a 4,5:1), ci sta ogni pixel. Per questo si usano solo tinta, luce e il nero della
// vignetta, mai la luce additiva, mai filtri o ombre sfocate, e nessun bianco: la vignetta
// scurisce soltanto. I numeri sono nel commento di app.css.
//
// Intensità e tinte stanno nel foglio di stile, non qui: --neurale-intensita
// (opacità del canvas, .24: il tetto è il contrasto, v. app.css), --neurale-tinta
// (nodi, fili, particelle), --neurale-impulso (viaggiatori).
// =============================================================================

const QUANTI = 320;                    // nodi (sul telefono ×.6)
const SEMIASSI = [3.2, 1.8, 3.2];      // semiassi dell'ellissoide
const CAM = 2.6;                       // distanza della camera dal centro
const DIST = .65;                      // distanza massima di un collegamento
const MAXGRADO = 4;                    // collegamenti al massimo per nodo
const CURVA = .16;                     // curvatura dei fili, in frazione della lunghezza
const VIAGGIATORI = 40, VIAGGIATORI_TEL = 16;   // al massimo, desktop e telefono
const FASCE = 8;                       // fasce di profondità dei fili
const SEME = 20261206;                 // seme fisso: la rete riparte sempre da qui

/**
 * Avvia lo sfondo dentro un canvas.
 *
 * @param {HTMLCanvasElement} tela
 * @returns un oggetto con ferma(), da chiamare quando il componente si smonta.
 */
export function avvia(tela) {
    const cx = tela.getContext("2d");
    if (!cx) return { ferma() { } };

    let W = 0, H = 0, dpr = 1, raf = 0, ultimo = 0, t = 0, sc = 0;
    const nodi = [], archi = [], viaggiatori = [], particelle = [];
    let vig = null, telefono = null;
    // Il ripiego è il colore atteso: uno sfondo con la tinta di riserva è un difetto estetico,
    // uno che lancia è un'applicazione senza sfondo. Deve restare uguale alle variabili di app.css,
    // perché anche il ripiego sta sotto il tetto di luminanza.
    let tinta = [76, 141, 255], luce = [114, 152, 66];
    const par = { x: 0, y: 0, tx: 0, ty: 0 };
    // Fasce di profondità dei fili: una sola path per fascia.
    const fasce = Array.from({ length: FASCE }, () => []), spessori = new Array(FASCE).fill(0);
    let seme = SEME;

    function caso() {
        seme = (seme * 16807) % 2147483647;
        return (seme - 1) / 2147483646;
    }

    function leggiRgb(valore, ripiego) {
        let h = String(valore).trim().replace("#", "");
        if (h.length === 3) h = h.replace(/./g, "$&$&");
        const n = parseInt(h, 16);
        return isNaN(n) ? ripiego : [(n >> 16) & 255, (n >> 8) & 255, n & 255];
    }

    function rgba(c, a) {
        return "rgba(" + c[0] + "," + c[1] + "," + c[2] + "," + a.toFixed(3) + ")";
    }

    function genera() {
        const quanti = telefono ? Math.round(QUANTI * .6) : QUANTI;
        let x, y, z;
        for (let i = 0; i < quanti; i++) {
            do {
                x = caso() * 2 - 1;
                y = caso() * 2 - 1;
                z = caso() * 2 - 1;
            } while (x * x + y * y + z * z > 1);
            nodi.push({ x: x * SEMIASSI[0], y: y * SEMIASSI[1], z: z * SEMIASSI[2], f: caso() * 6.283, sx: 0, sy: 0, k: 0, h: 0, r: 0, p: 0, v: true });
        }
        const griglia = {};
        const chiave = (a, b, c) => a + "|" + b + "|" + c;
        const cella = v => Math.floor(v / DIST);
        nodi.forEach((n, j) => {
            const c = chiave(cella(n.x), cella(n.y), cella(n.z));
            (griglia[c] = griglia[c] || []).push(j);
        });
        const grado = nodi.map(() => 0);
        nodi.forEach((n, a) => {
            const gx = cella(n.x), gy = cella(n.y), gz = cella(n.z);
            for (let dx = -1; dx <= 1; dx++) for (let dy = -1; dy <= 1; dy++) for (let dz = -1; dz <= 1; dz++) {
                const l = griglia[chiave(gx + dx, gy + dy, gz + dz)];
                if (!l) continue;
                for (let q = 0; q < l.length; q++) {
                    const b = l[q];
                    if (b <= a || grado[a] >= MAXGRADO || grado[b] >= MAXGRADO) continue;
                    const m = nodi[b], ex = n.x - m.x, ey = n.y - m.y, ez = n.z - m.z;
                    if (ex * ex + ey * ey + ez * ez < DIST * DIST) {
                        archi.push({ a: n, b: m, kx: 0, ky: 0 });
                        grado[a]++;
                        grado[b]++;
                    }
                }
            }
        });
        // viaggiatori: sul 6% dei fili, 1 o 2 ciascuno, fino al massimo
        const massimo = telefono ? VIAGGIATORI_TEL : VIAGGIATORI;
        let tot = 0;
        for (let i = 0; i < archi.length && tot < massimo; i++) {
            if (caso() >= .06) continue;
            const sulFilo = Math.min(caso() < .5 ? 1 : 2, massimo - tot);
            viaggiatori.push({ a: i, q: sulFilo });
            tot += sulFilo;
        }
    }

    // Particelle davanti alla rete, in coordinate schermo: dipendono dalla finestra, non dalla rete.
    function generaCampo() {
        particelle.length = 0;
        const n = Math.min(200, Math.round(W * H / (telefono ? 60000 : 24000)));
        for (let i = 0; i < n; i++) {
            const dir = caso() * 6.283;
            particelle.push({
                x: caso() * W, y: caso() * H, r: .4 + caso() * .9,
                vx: Math.cos(dir) * 2.7, vy: Math.sin(dir) * 2.7,
                c: rgba(tinta, .15 + caso() * .35)
            });
        }
    }

    function misura() {
        const w = window.innerWidth, h = window.innerHeight, d = Math.min(1.5, window.devicePixelRatio || 1);
        if (w === W && h === H && d === dpr) return;
        // Il telefono ha meno nodi e meno particelle: attraversare la soglia rifà la rete.
        const tel = w < 768;
        // Cambia solo l'altezza (la barra dell'indirizzo del telefono): il campo non si rifà, si scala.
        const soloAltezza = tel === telefono && w === W && d === dpr;
        const hPrima = H;
        W = w;
        H = h;
        dpr = d;
        tela.width = Math.round(W * dpr);
        tela.height = Math.round(H * dpr);
        ultimo = 0;                                              // il prossimo fotogramma ridisegna subito il bitmap azzerato
        const R = Math.sqrt(W * W + H * H) / 2;
        vig = cx.createRadialGradient(W / 2, H / 2, 0, W / 2, H / 2, R);
        vig.addColorStop(0, "rgba(0,0,0,0)");
        vig.addColorStop(.52, "rgba(0,0,0,0)");
        vig.addColorStop(1, "rgba(0,0,0,.42)");
        if (soloAltezza) {
            for (let i = 0; i < particelle.length; i++) particelle[i].y *= H / hPrima;
            return;
        }
        if (tel !== telefono) {
            telefono = tel;
            seme = SEME;
            nodi.length = 0;
            archi.length = 0;
            viaggiatori.length = 0;
            genera();
        }
        generaCampo();
    }

    function colori() {
        const cs = getComputedStyle(document.documentElement);
        tinta = leggiRgb(cs.getPropertyValue("--neurale-tinta"), tinta);
        luce = leggiRgb(cs.getPropertyValue("--neurale-impulso"), luce);
    }

    function frame(ora) {
        raf = requestAnimationFrame(frame);
        if (ultimo && ora - ultimo < 32) return;                 // 30 fotogrammi al secondo
        const dt = ultimo ? Math.min(.1, (ora - ultimo) / 1000) : 0;
        ultimo = ora;
        t += dt;
        par.x += (par.tx - par.x) * .05;
        par.y += (par.ty - par.y) * .05;
        sc += ((window.scrollY || 0) - sc) * .06;
        cx.setTransform(dpr, 0, 0, dpr, 0, 0);
        cx.globalCompositeOperation = "source-over";
        cx.clearRect(0, 0, W, H);
        const yaw = t * .04 + par.x * .3 + sc * .0004;
        const pitch = .20 + .08 * Math.sin(t * .07) + par.y * .16;
        const cyw = Math.cos(yaw), syw = Math.sin(yaw), cp = Math.cos(pitch), sp2 = Math.sin(pitch);
        const f = Math.max(W, H * 1.2) * .92;
        // nebbia esponenziale con i lontani; dissolvenza (smoothstep) dei vicinissimi sull'alpha
        for (let i = 0; i < nodi.length; i++) {
            const n = nodi[i];
            const x = n.x + Math.sin(t * .23 + n.f) * .035, y = n.y + Math.cos(t * .19 + n.f) * .035, z = n.z;
            const x1 = x * cyw - z * syw, z1 = x * syw + z * cyw;
            const y1 = y * cp - z1 * sp2, z2 = y * sp2 + z1 * cp;
            const prof = z2 + CAM;
            n.p = prof;
            if (prof < .3) {
                n.v = false;
                continue;
            }
            n.v = true;
            const s = f / prof, u = Math.min(1, Math.max(0, (prof - .3) / .5)), h = u * u * (3 - 2 * u);
            n.sx = W / 2 + x1 * s;
            n.sy = H / 2 + y1 * s;
            n.h = h;
            n.k = Math.exp(-.35 * Math.max(0, prof - 1.5)) * h;
            n.r = 1.4 * CAM / prof + .35 * Math.sin(t * .9 + n.f);
        }
        // fili in otto fasce di k: un solo tratto per fascia, con spessore e alpha della fascia;
        // il punto di controllo della curva sta sul filo: il punto medio spostato lungo la
        // perpendicolare (in coordinate schermo) di lunghezza × segno alterno × curvatura che oscilla
        for (let i = 0; i < FASCE; i++) {
            fasce[i].length = 0;
            spessori[i] = 0;
        }
        for (let i = 0; i < archi.length; i++) {
            const e = archi[i], p = e.a, q = e.b;
            if (!p.v || !q.v) continue;
            const c = (i % 2 ? 1 : -1) * (CURVA + .03 * Math.sin(t * .4 + i * 1.7));
            e.kx = (p.sx + q.sx) / 2 - (q.sy - p.sy) * c;
            e.ky = (p.sy + q.sy) / 2 + (q.sx - p.sx) * c;
            const fi = Math.min(FASCE - 1, Math.floor(Math.min(p.k, q.k) * FASCE));
            fasce[fi].push(e);
            spessori[fi] += CAM / ((p.p + q.p) / 2);
        }
        for (let i = 0; i < FASCE; i++) {
            const l = fasce[i];
            if (!l.length) continue;
            cx.lineWidth = Math.min(3, Math.max(.5, spessori[i] / l.length));
            cx.strokeStyle = rgba(tinta, .08 + .34 * (i + .5) / FASCE);
            cx.beginPath();
            for (let j = 0; j < l.length; j++) {
                const e = l[j];
                cx.moveTo(e.a.sx, e.a.sy);
                cx.quadraticCurveTo(e.kx, e.ky, e.b.sx, e.b.sy);
            }
            cx.stroke();
        }
        // nodi; i vicini, sul desktop, hanno un alone: disco largo e fioco, senza sfocatura
        for (let i = 0; i < nodi.length; i++) {
            const n = nodi[i];
            if (!n.v) continue;
            const a = (.5 + .5 * n.k) * n.h;
            if (!telefono && n.p < 1.3) {
                cx.fillStyle = rgba(tinta, a * .2);
                cx.beginPath();
                cx.arc(n.sx, n.sy, n.r * 2.5, 0, 6.283);
                cx.fill();
            }
            cx.fillStyle = rgba(tinta, a);
            cx.beginPath();
            cx.arc(n.sx, n.sy, n.r, 0, 6.283);
            cx.fill();
        }
        // viaggiatori lungo la stessa curva del filo
        for (let i = 0; i < viaggiatori.length; i++) {
            const w = viaggiatori[i], e = archi[w.a], p = e.a, q = e.b;
            if (!p.v || !q.v) continue;
            const k = Math.min(p.k, q.k), hh = Math.min(p.h, q.h), rr = (1.4 + 1.3 * k) * CAM / ((p.p + q.p) / 2);
            for (let j = 0; j < w.q; j++) {
                const u = (t * (.11 + (w.a % 4) * .02) + j / w.q + w.a * .13) % 1, v = 1 - u;
                const px = v * v * p.sx + 2 * v * u * e.kx + u * u * q.sx, py = v * v * p.sy + 2 * v * u * e.ky + u * u * q.sy;
                cx.fillStyle = rgba(luce, (.4 + .5 * k) * (1 - Math.abs(u - .5) * 1.1) * hh);
                cx.beginPath();
                cx.arc(px, py, rr, 0, 6.283);
                cx.fill();
            }
        }
        // campo di particelle davanti alla rete, con la parallasse opposta
        for (let i = 0; i < particelle.length; i++) {
            const o = particelle[i];
            o.x += o.vx * dt;
            o.y += o.vy * dt;
            if (o.x < -10) o.x += W + 20; else if (o.x > W + 10) o.x -= W + 20;
            if (o.y < -10) o.y += H + 20; else if (o.y > H + 10) o.y -= H + 20;
            cx.fillStyle = o.c;
            cx.beginPath();
            cx.arc(o.x - par.x * 8, o.y - par.y * 8, o.r, 0, 6.283);
            cx.fill();
        }
        // vignetta nera, per ultima: scurisce soltanto
        cx.fillStyle = vig;
        cx.fillRect(0, 0, W, H);
    }

    function riprendi() {
        if (!raf && !document.hidden) {
            ultimo = 0;
            raf = requestAnimationFrame(frame);
        }
    }

    function sospendi() {
        if (raf) {
            cancelAnimationFrame(raf);
            raf = 0;
        }
    }

    function suVisibilita() {
        if (document.hidden) sospendi(); else riprendi();
    }

    function suPuntatore(e) {
        if (e.pointerType !== "mouse") return;
        par.tx = (e.clientX / (W || 1) - .5) * 2;
        par.ty = (e.clientY / (H || 1) - .5) * 2;
    }

    function suOrientamento(e) {
        if (e.gamma == null || e.beta == null) return;
        par.tx = Math.max(-1, Math.min(1, e.gamma / 30));
        par.ty = Math.max(-1, Math.min(1, (e.beta - 45) / 30));
    }

    document.addEventListener("visibilitychange", suVisibilita);
    window.addEventListener("resize", misura);
    window.addEventListener("pointermove", suPuntatore, { passive: true });
    window.addEventListener("deviceorientation", suOrientamento, { passive: true });

    colori();
    misura();
    riprendi();

    return {
        // Smontare il componente deve lasciare la pagina com'era: senza, il ciclo di animazione e
        // i quattro ascoltatori resterebbero attaccati a un canvas ormai staccato dal documento.
        ferma() {
            sospendi();
            document.removeEventListener("visibilitychange", suVisibilita);
            window.removeEventListener("resize", misura);
            window.removeEventListener("pointermove", suPuntatore);
            window.removeEventListener("deviceorientation", suOrientamento);
        }
    };
}
