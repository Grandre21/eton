// Senza questo modulo i pannelli funzionano ancora col mouse, ma Tab può portare il fuoco sulla pagina
// dietro il pannello aperto. Il pannello della spesa sta nel layout e rende inerte il resto; gli altri
// stanno dentro la pagina, quindi non si può rendere inerte il contenitore: il fuoco lo tiene questo file.
// Lo stesso giro di Tab vale per il foglio «Altro» della barra e per la guida del «?» finché sono aperti.
// La guida del «?», riaperta, riparte dall'inizio.
// In più, completa lo scorrimento del fuoco dentro il corpo dei pannelli (v. in fondo).
// E porta in vista l'esito che nasce sotto il campo in cui si scrive o si sceglie (v. in fondo).
// Impedisce che un Invio tenuto premuto scatti da solo il pulsante su cui passa il fuoco dopo un salvataggio (v. in fondo).
// Nessuno stato per pannello: gli ascoltatori sono unici su document, non c'è niente da smontare.

const aperto = () => document.querySelector(".pannello-spesa.aperto");
// Dove i popover non esistono, querySelector lancia su :popover-open.
const conPopover = CSS.supports("selector(:popover-open)");
// Da 900px il CSS nasconde le voci da telefono e il foglio resta aperto senza vedersi: lì non trattiene il Tab.
const foglio = () => conPopover ? [...document.querySelectorAll(".altro-voci:popover-open")].find((e) => e.checkVisibility()) ?? null : null;
const guida = () => conPopover ? document.querySelector(".aiuto-pannello:popover-open") : null;
const campi = (pannello) =>
    [...pannello.querySelectorAll("a[href], button, input, select, textarea, summary, [tabindex]")]
        .filter((e) => e.tabIndex >= 0 && !e.matches(":disabled") && e.checkVisibility());
let indietro = false;   // l'ultimo Tab era Maiusc+Tab

function riporta(pannello) {
    const c = campi(pannello).at(indietro ? -1 : 0);
    c?.focus();
    return c !== undefined;
}

// Se l'ultimo campo è una data, focus() da script va sempre sul giorno e Maiusc+Tab salterebbe mese e anno.
// Si mette il fuoco su uno span in fondo al pannello e si lascia fare il Maiusc+Tab predefinito: il browser entra
// nell'ultimo segmento. Lo span vive un istante, così Blazor non lo incontra.
function rientraDalFondo(pannello) {
    const span = document.createElement("span");
    span.tabIndex = -1;
    pannello.appendChild(span);
    span.focus({ preventScroll: true });
    setTimeout(() => {
        // Il browser non ha spostato il fuoco: si riporta a mano.
        if (document.activeElement === span) riporta(pannello);
        span.remove();
    });
}

// Il keydown e non solo focusin: un Tab verso la pagina dietro la farebbe scorrere prima del focusin.
document.addEventListener("keydown", (e) => {
    if (e.key === "Tab") indietro = e.shiftKey;
    const spesa = aperto();
    if (e.key === "Escape" && spesa && !spesa.contains(e.target)) {
        // Il fuoco è caduto su body (p.es. dopo un clic su una parte vuota): l'Escape va dato al pannello.
        // Il secondo evento ha come target il pannello, quindi non si ripete.
        spesa.dispatchEvent(new KeyboardEvent("keydown", { key: "Escape", bubbles: true }));
        return;
    }
    if (e.key !== "Tab" || e.defaultPrevented) return;
    const pannello = spesa ?? guida() ?? foglio();
    if (!pannello) return;
    const dentro = pannello.contains(e.target);
    // Nella data il Tab passa fra giorno, mese e anno; all'uscita rimedia focusin.
    if (dentro && e.target.matches("input[type=date]")) return;
    const verso = indietro ? Node.DOCUMENT_POSITION_PRECEDING : Node.DOCUMENT_POSITION_FOLLOWING;
    if (dentro && campi(pannello).some((c) => e.target.compareDocumentPosition(c) & verso)) return;
    if (indietro && campi(pannello).at(-1)?.matches("input[type=date]")) {
        rientraDalFondo(pannello);
        return;
    }
    e.preventDefault();
    riporta(pannello);
});

// La guida conserva lo scorrimento di quando è stata chiusa. toggle e non beforetoggle, perché prima di aprirsi non ha
// ancora un riquadro da scorrere; in cattura, perché non risale fino a document.
document.addEventListener("toggle", (e) => {
    if (e.newState !== "open" || !e.target.matches(".aiuto-pannello")) return;
    const corpo = e.target.querySelector(".pannello-corpo");
    if (corpo) corpo.scrollTop = 0;
}, true);

// Rete per il fuoco che arriva altrove (clic, script): torna dentro.
document.addEventListener("focusin", (e) => {
    const pannello = aperto();
    if (!pannello || pannello.contains(e.target)) return;
    // Durante un salvataggio i campi sono tutti disabilitati: non c'è dove riportarlo.
    if (!riporta(pannello)) e.target.blur();
});

// Dando il fuoco il browser scorre finché il solo controllo è visibile: non conta l'etichetta sopra il campo né la
// barra fissa in basso. Qui si completa lo scorrimento, rispettando lo scroll-padding. Non col puntatore: far
// scorrere fra pointerdown e pointerup sposterebbe il pulsante sotto il dito e il clic andrebbe perso.
let premuto = false;
document.addEventListener("pointerdown", () => { premuto = true; }, true);
document.addEventListener("pointerup", () => { premuto = false; }, true);
document.addEventListener("pointercancel", () => { premuto = false; }, true);

document.addEventListener("focusin", (e) => {
    if (premuto) return;
    const corpo = e.target.closest(".pannello-corpo");
    const blocco = e.target.closest(".conferma-coppia") ?? (corpo && e.target.closest(".campo, .scelta, .scelta-categoria"));
    if (!blocco) return;
    // Dopo lo scorrimento del browser, qualunque sia l'ordine degli eventi.
    requestAnimationFrame(() => {
        if (document.activeElement !== e.target) return;
        // Un blocco più alto dell'area visibile non entrerebbe mai: si porta in vista il solo controllo.
        const alto = corpo && blocco.offsetHeight > corpo.clientHeight;
        (alto ? e.target : blocco).scrollIntoView({ block: "nearest" });
        mostraEsito(e.target);
    });
});

// Porta in vista l'esito (il blocco aria-live) scorrendo solo in giù, mai oltre il campo attivo: il fuoco non si sposta.
// visualViewport tiene conto della tastiera del telefono, che copre il corpo senza rimpicciolirlo.
function mostraEsito(campo) {
    const corpo = campo.closest(".pannello-corpo");
    const esito = corpo?.querySelector("[aria-live]");
    // Solo dai campi che stanno prima dell'esito: scrivendo la nota, che sta sotto, non si torna su.
    if (!esito?.firstElementChild || !(campo.compareDocumentPosition(esito) & Node.DOCUMENT_POSITION_FOLLOWING)) return;
    const area = corpo.getBoundingClientRect();
    const stacco = parseFloat(getComputedStyle(corpo).scrollPaddingTop) || 0;
    const vista = window.visualViewport;
    const fondo = Math.min(area.bottom, vista ? vista.offsetTop + vista.height : area.bottom) - stacco;
    const cima = Math.max(area.top, vista ? vista.offsetTop : area.top) + stacco;
    const manca = esito.getBoundingClientRect().bottom - fondo;
    const margine = (campo.closest(".campo, .scelta") ?? campo).getBoundingClientRect().top - cima;
    if (manca > 0 && margine > 0) corpo.scrollTop += Math.min(manca, margine);
}

// input vale anche per radio e date; al fotogramma dopo Blazor ha già ridisegnato l'esito.
document.addEventListener("input", (e) => {
    requestAnimationFrame(() => mostraEsito(e.target));
});

// Col puntatore il focusin non scorre: l'esito si porta in vista al click, cioè a dito già alzato. Il campo è quello del click e non
// document.activeElement, che in Safari non segue i radio.
document.addEventListener("click", (e) => {
    if (e.target.matches("input, select, textarea")) requestAnimationFrame(() => mostraEsito(e.target));
});

// Invio salva dal campo, poi il fuoco passa a un pulsante («Sì, mettili» o quello che ha aperto il pannello): un Invio ancora
// premuto, che si ripete, lo farebbe scattare da solo. Solo la ripetizione si ferma: un Invio nuovo su un pulsante vale come sempre.
document.addEventListener("keydown", (e) => {
    if (e.key === "Enter" && e.repeat && e.target.closest("button")) e.preventDefault();
});
