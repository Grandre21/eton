// =============================================================================
// Sfondo neurale 3D: un canvas 2D fisso dietro tutta l'applicazione, con il disegno e i numeri della pagina approvata
// (docs/direzione-visiva.html). Pochi nodi grandi in un volume ellissoidale, proiezione prospettica, nebbia con la
// profondità, rotazione lentissima, parallasse col puntatore (o inclinazione e scroll su touch), impulsi rari.
// Densità dei pixel al massimo 1,5; 30 fotogrammi al secondo; fermo a scheda nascosta.
//
// Intensità e tinte stanno in css/app.css: --neurale-intensita (opacità del canvas), --neurale-tinta (nodi e fili),
// --neurale-impulso (impulsi). Cambiano con l'aspetto.
// =============================================================================

const QUANTI = 46;          // nodi
const DIST = 1;             // distanza massima di un collegamento
const CAM = 3.5;            // distanza della camera dal centro
const MAXGRADO = 3;         // collegamenti al massimo per nodo
const SEME = 20261206;      // seme fisso: la rete riparte sempre da qui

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
    let tinta = null, luce = null;
    const par = { x: 0, y: 0, tx: 0, ty: 0 };
    let seme = SEME;

    function caso() {
        seme = (seme * 16807) % 2147483647;
        return (seme - 1) / 2147483646;
    }

    function leggiRgb(valore) {
        let h = String(valore).trim().replace("#", "");
        if (h.length === 3) h = h.replace(/./g, "$&$&");
        const n = parseInt(h, 16);
        return isNaN(n) ? null : [(n >> 16) & 255, (n >> 8) & 255, n & 255];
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
        // I collegamenti si cercano una volta sola, nelle 27 celle vicine.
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
        const w = window.innerWidth, h = window.innerHeight, d = Math.min(1.5, window.devicePixelRatio || 1);
        // Assegnare width o height azzera il bitmap: solo se è cambiato qualcosa, e mai con misure a zero.
        if (!w || !h || (w === W && h === H && d === dpr)) return;
        W = w;
        H = h;
        dpr = d;
        tela.width = Math.round(W * dpr);
        tela.height = Math.round(H * dpr);
        ultimo = 0;                                              // il prossimo fotogramma ridisegna subito
    }

    function colori() {
        const cs = getComputedStyle(document.documentElement);
        const leggi = nome => leggiRgb(cs.getPropertyValue(nome));
        const ripiego = leggi("--testo-tenue");
        tinta = leggi("--neurale-tinta") ?? ripiego;
        luce = leggi("--neurale-impulso") ?? ripiego;
    }

    function frame(ora) {
        raf = requestAnimationFrame(frame);
        if (ultimo && ora - ultimo < 32) return;                 // 30 fotogrammi al secondo
        if (!tela.isConnected || !W || !tinta || !luce) return;
        const dt = ultimo ? Math.min(.1, (ora - ultimo) / 1000) : 0;
        ultimo = ora;
        t += dt;
        par.x += (par.tx - par.x) * .05;
        par.y += (par.ty - par.y) * .05;
        const yaw = t * .012 + par.x * .16 + (window.scrollY || 0) * .00035;
        const pitch = .24 + par.y * .08;
        const cyw = Math.cos(yaw), syw = Math.sin(yaw), cp = Math.cos(pitch), sp2 = Math.sin(pitch);
        const f = Math.max(W, H * 1.2) * .92;
        for (let i = 0; i < nodi.length; i++) {
            const n = nodi[i];
            const x = n.x + Math.sin(t * .14 + n.f) * .035, y = n.y + Math.cos(t * .12 + n.f) * .035, z = n.z;
            const x1 = x * cyw - z * syw, z1 = x * syw + z * cyw;
            const y1 = y * cp - z1 * sp2, z2 = y * sp2 + z1 * cp;
            const prof = z2 + CAM, s = f / prof;
            n.sx = W / 2 + x1 * s;
            n.sy = H / 2 + y1 * s;
            n.k = Math.max(.06, Math.min(1, 1 - (prof - 1.9) / 3.4));    // nebbia: lontano = tenue
            n.r = (3 + 7 * n.k) * (CAM / prof);
        }
        cx.setTransform(dpr, 0, 0, dpr, 0, 0);
        cx.clearRect(0, 0, W, H);
        // fili in quattro fasce di profondità: un solo tratto per fascia
        const fasce = [[], [], [], []];
        for (let i = 0; i < archi.length; i++) {
            const p = nodi[archi[i][0]], q = nodi[archi[i][1]];
            fasce[Math.min(3, Math.floor(Math.min(p.k, q.k) * 4))].push(p, q);
        }
        cx.lineWidth = 1.5;
        for (let i = 0; i < 4; i++) {
            const l = fasce[i];
            if (!l.length) continue;
            cx.strokeStyle = rgba(tinta, .08 + i * .12);
            cx.beginPath();
            for (let j = 0; j < l.length; j += 2) {
                cx.moveTo(l[j].sx, l[j].sy);
                cx.lineTo(l[j + 1].sx, l[j + 1].sy);
            }
            cx.stroke();
        }
        for (let i = 0; i < nodi.length; i++) {
            const n = nodi[i];
            cx.fillStyle = rgba(tinta, .2 + .8 * n.k);
            cx.beginPath();
            cx.arc(n.sx, n.sy, n.r, 0, 6.283);
            cx.fill();
        }
        // impulsi rari e lenti
        attesa -= dt;
        if (attesa <= 0 && impulsi.length < 2 && archi.length) {
            impulsi.push({ a: archi[Math.floor(caso() * archi.length)], u: 0, v: .22 + caso() * .16, inv: caso() < .5 });
            attesa = 4 + caso() * 4;
        }
        impulsi = impulsi.filter(m => {
            m.u += dt * m.v;
            if (m.u >= 1) return false;
            const A = nodi[m.a[m.inv ? 1 : 0]], B = nodi[m.a[m.inv ? 0 : 1]];
            const px = A.sx + (B.sx - A.sx) * m.u, py = A.sy + (B.sy - A.sy) * m.u, k = (A.k + B.k) / 2;
            const sfuma = Math.sin(m.u * Math.PI);
            cx.strokeStyle = rgba(luce, .55 * sfuma * k + .1);
            cx.lineWidth = 2;
            cx.beginPath();
            cx.moveTo(A.sx, A.sy);
            cx.lineTo(px, py);
            cx.stroke();
            const r = 4 + 9 * k, g = cx.createRadialGradient(px, py, 0, px, py, r);
            g.addColorStop(0, rgba(luce, .95 * sfuma));
            g.addColorStop(.4, rgba(luce, .3 * sfuma));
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
    const osservatore = new MutationObserver(colori);
    osservatore.observe(document.documentElement, { attributes: true, attributeFilter: ["data-aspetto"] });

    genera();
    colori();
    misura();
    riprendi();

    return {
        // Smontare il componente deve lasciare la pagina com'era: senza, il ciclo di animazione e
        // gli ascoltatori resterebbero attaccati a un canvas ormai staccato dal documento.
        ferma() {
            sospendi();
            osservatore.disconnect();
            document.removeEventListener("visibilitychange", suVisibilita);
            window.removeEventListener("resize", misura);
            window.removeEventListener("pointermove", suPuntatore);
            window.removeEventListener("deviceorientation", suOrientamento);
        }
    };
}
