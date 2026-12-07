// =============================================================================
// Sfondo neurale 3D: un canvas 2D fisso dietro tutta l'applicazione.
//
// 160 nodi in un volume ellissoidale, proiezione prospettica, nebbia con la
// profondità, rotazione lentissima della camera, parallasse col puntatore (o
// inclinazione e scroll su touch), impulsi rari in source-over. Densità dei
// pixel al massimo 1,5; 30 fotogrammi al secondo; fermo a scheda nascosta. I
// collegamenti si cercano una volta sola con una griglia spaziale: si guardano
// le 27 celle vicine, non tutte le coppie.
//
// La logica è quella della funzione N di handoff/direzione-visiva/prototipo-app.html
// (righe 984-1119). Dal 2026-12-07 (unità 09, richiesta dell'utente di uno sfondo
// più visibile) cambiano i valori di disegno di fili, nodi e impulsi, e gli
// impulsi non sono più in luce additiva. Cambiano anche la forma (let/const,
// funzioni interne) e la possibilità di fermarla, che nel prototipo non serviva
// perché la pagina non veniva mai smontata.
//
// Il tetto: in source-over ogni pixel del canvas è una media pesata dei colori
// disegnati e del trasparente, e la luminanza è convessa nei canali sRGB; se ogni
// colore pieno per l'intensità sta sotto il tetto (L ≤ 0,0176, il testo fioco a
// 4,5:1), ci sta ogni pixel. La luce additiva somma i colori e lo romperebbe. I
// numeri sono nel commento di app.css.
//
// Intensità e tinte stanno nel foglio di stile, non qui: --neurale-intensita
// (opacità del canvas, .24: il tetto è il contrasto, v. app.css), --neurale-tinta
// (nodi e fili), --neurale-impulso (impulsi).
// =============================================================================

/**
 * Avvia lo sfondo dentro un canvas.
 *
 * @param {HTMLCanvasElement} tela
 * @returns un oggetto con ferma(), da chiamare quando il componente si smonta.
 */
export function avvia(tela) {
    const cx = tela.getContext("2d");
    if (!cx) return { ferma() { } };

    let W = 0, H = 0, dpr = 1, raf = 0, ultimo = 0, t = 0, attesa = 1.4;
    const nodi = [], archi = [];
    let impulsi = [];
    // Il ripiego è il colore atteso: uno sfondo con la tinta di riserva è un difetto estetico,
    // uno che lancia è un'applicazione senza sfondo. Deve restare uguale alle variabili di app.css,
    // perché anche il ripiego sta sotto il tetto di luminanza.
    let tinta = [76, 141, 255], luce = [114, 152, 66];
    const par = { x: 0, y: 0, tx: 0, ty: 0 };
    const QUANTI = 160, DIST = .5, CAM = 3.5, MAXGRADO = 4;
    // Seme fisso: la rete è sempre la stessa, a ogni caricamento.
    let seme = 20261206;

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
        let x, y, z;
        for (let i = 0; i < QUANTI; i++) {
            do {
                x = caso() * 2 - 1;
                y = caso() * 2 - 1;
                z = caso() * 2 - 1;
            } while (x * x + y * y + z * z > 1);
            nodi.push({ x: x * 2.0, y: y * 1.2, z: z * 1.5, f: caso() * 6.283, sx: 0, sy: 0, k: 0, r: 0 });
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
                        archi.push([a, b]);
                        grado[a]++;
                        grado[b]++;
                    }
                }
            }
        });
    }

    function misura() {
        W = window.innerWidth;
        H = window.innerHeight;
        dpr = Math.min(1.5, window.devicePixelRatio || 1);
        tela.width = Math.round(W * dpr);
        tela.height = Math.round(H * dpr);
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
        const yaw = t * .03 + par.x * .3 + (window.scrollY || 0) * .00035;
        const pitch = .24 + par.y * .16;
        const cyw = Math.cos(yaw), syw = Math.sin(yaw), cp = Math.cos(pitch), sp2 = Math.sin(pitch);
        const f = Math.max(W, H * 1.2) * .92;
        for (let i = 0; i < nodi.length; i++) {
            const n = nodi[i];
            const x = n.x + Math.sin(t * .23 + n.f) * .035, y = n.y + Math.cos(t * .19 + n.f) * .035, z = n.z;
            const x1 = x * cyw - z * syw, z1 = x * syw + z * cyw;
            const y1 = y * cp - z1 * sp2, z2 = y * sp2 + z1 * cp;
            const prof = z2 + CAM, s = f / prof;
            n.sx = W / 2 + x1 * s;
            n.sy = H / 2 + y1 * s;
            n.k = Math.max(.06, Math.min(1, 1 - (prof - 1.9) / 3.4));    // nebbia: lontano = tenue
            n.r = (.7 + 1.8 * n.k) * (CAM / prof);
        }
        cx.setTransform(dpr, 0, 0, dpr, 0, 0);
        cx.globalCompositeOperation = "source-over";
        cx.clearRect(0, 0, W, H);
        // fili in quattro fasce di profondità: un solo tratto per fascia
        const fasce = [[], [], [], []];
        for (let i = 0; i < archi.length; i++) {
            const p = nodi[archi[i][0]], q = nodi[archi[i][1]];
            fasce[Math.min(3, Math.floor(Math.min(p.k, q.k) * 4))].push(p, q);
        }
        cx.lineWidth = 1.25;
        for (let i = 0; i < 4; i++) {
            const l = fasce[i];
            if (!l.length) continue;
            cx.strokeStyle = rgba(tinta, .3 + i * .23);
            cx.beginPath();
            for (let j = 0; j < l.length; j += 2) {
                cx.moveTo(l[j].sx, l[j].sy);
                cx.lineTo(l[j + 1].sx, l[j + 1].sy);
            }
            cx.stroke();
        }
        for (let i = 0; i < nodi.length; i++) {
            const n = nodi[i];
            cx.fillStyle = rgba(tinta, .45 + .55 * n.k);
            cx.beginPath();
            cx.arc(n.sx, n.sy, n.r, 0, 6.283);
            cx.fill();
        }
        // impulsi rari, in source-over: la luce additiva romperebbe il tetto di luminanza
        attesa -= dt;
        if (attesa <= 0 && impulsi.length < 3 && archi.length) {
            impulsi.push({ a: archi[Math.floor(caso() * archi.length)], u: 0, v: .5 + caso() * .35, inv: caso() < .5 });
            attesa = 1.8 + caso() * 2.8;
        }
        impulsi = impulsi.filter(m => {
            m.u += dt * m.v;
            if (m.u >= 1) return false;
            const A = nodi[m.a[m.inv ? 1 : 0]], B = nodi[m.a[m.inv ? 0 : 1]];
            const px = A.sx + (B.sx - A.sx) * m.u, py = A.sy + (B.sy - A.sy) * m.u, k = (A.k + B.k) / 2;
            const sfuma = Math.sin(m.u * Math.PI);
            cx.strokeStyle = rgba(luce, .55 * sfuma * k + .1);
            cx.lineWidth = 1.5;
            cx.beginPath();
            cx.moveTo(A.sx, A.sy);
            cx.lineTo(px, py);
            cx.stroke();
            const r = 6 + 12 * k, g = cx.createRadialGradient(px, py, 0, px, py, r);
            g.addColorStop(0, rgba(luce, .95 * sfuma));
            g.addColorStop(.45, rgba(luce, .45 * sfuma));
            g.addColorStop(1, rgba(luce, 0));
            cx.fillStyle = g;
            cx.beginPath();
            cx.arc(px, py, r, 0, 6.283);
            cx.fill();
            return true;
        });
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

    genera();
    misura();
    colori();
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
