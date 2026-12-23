// La tastiera del telefono: mentre si scrive e lo schermo che resta è poco, <body> prende «con-tastiera»; a tastiera aperta
// <html> ha anche --tastiera e --alto-visibile. Decide solo misura(). Ascoltatori unici su document, come pannelli.js.

const radice = document.documentElement;
const campoTesto = (x) => !!x?.matches?.("input, textarea") && /^(text|textarea|search|email|url|tel|password|number)$/.test(x.type);
// Un pannello che si chiude resta nel DOM, inerte: il suo campo non conta più anche se ha ancora il fuoco.
const scrivibile = (x) => campoTesto(x) && !x.closest("[inert]");
let giu = false, dita = 0, largo = 0, alto = 0, campo = null, attesa = 0;

function misura() {
    // Finché un dito è giù niente si sposta: il tocco finirebbe su un'altra cosa.
    if (giu) return;
    const vista = window.visualViewport, larghezza = window.innerWidth, altezza = window.innerHeight, attivo = document.activeElement;
    if (larghezza !== largo) {
        largo = larghezza;
        alto = 0;
    }
    alto = Math.max(alto, altezza);
    // Diverso dalla pagina approvata (righe 1640-1641): senza offsetTop, perché iOS scorre la vista a tastiera aperta e «aperta» si spegneva.
    const ridotta = vista?.scale === 1 ? Math.round(altezza - vista.height) : 0;
    const copre = ridotta > 80;                  // la tastiera sta sopra la finestra
    const stringe = alto - altezza > 120;        // la tastiera ha accorciato la finestra
    const pocoPosto = altezza < 560;             // lo schermo è già basso di suo
    // A schermo basso, passare da un campo a una scelta dello stesso pannello non deve ridargli la misura piena e farlo scorrere.
    const resta = pocoPosto && document.body.classList.contains("con-tastiera") && !campoTesto(attivo)
        && !!attivo?.closest(".pannello-spesa.aperto") && !attivo.closest("[inert]");
    const su = larghezza < 900 && (resta || (scrivibile(attivo) && (copre || stringe || pocoPosto)));
    if (copre) {
        radice.style.setProperty("--tastiera", `${Math.max(0, ridotta - Math.round(vista.offsetTop))}px`);
        radice.style.setProperty("--alto-visibile", `${Math.round(vista.height)}px`);
    } else {
        radice.style.removeProperty("--tastiera");
        radice.style.removeProperty("--alto-visibile");
    }
    document.body.classList.toggle("con-tastiera", su);
    // Solo all'accensione o cambiando campo; «nearest» non muove niente se il blocco si vede già per intero.
    if (su && campo !== attivo && campoTesto(attivo)) (attivo.closest(".campo, .scelta") ?? attivo).scrollIntoView({ block: "nearest" });
    campo = su ? attivo : null;
}

// Un attimo di attesa: il tocco deve arrivare su quello che si è toccato.
function poi() {
    clearTimeout(attesa);
    attesa = setTimeout(misura, 120);
}

function alzato() {
    giu = false;
    poi();
}

const cattura = { capture: true, passive: true };
document.addEventListener("pointerdown", () => { giu = true; }, cattura);
document.addEventListener("touchstart", (e) => { dita = e.touches.length; }, cattura);
for (const tipo of ["touchend", "touchcancel"]) {
    document.addEventListener(tipo, (e) => {
        dita = e.touches.length;
        if (!dita) alzato();
    }, cattura);
}
// Vale anche per il tocco: se l'elemento toccato sparisce, touchend non arriva fin qui.
document.addEventListener("pointerup", () => { if (dita < 2) alzato(); }, cattura);
// Uno scorrimento manda pointercancel col dito ancora giù.
document.addEventListener("pointercancel", (e) => { if (e.pointerType !== "touch") alzato(); }, cattura);

document.addEventListener("focusin", (e) => { if (campoTesto(e.target)) misura(); else poi(); });
document.addEventListener("focusout", poi);

// «Avanti» passa al campo dopo: in cattura e fermando l'evento, o Blazor (su document, in risalita) salverebbe.
document.addEventListener("keydown", (e) => {
    if (!document.body.classList.contains("con-tastiera") || e.key !== "Enter" || e.repeat || e.isComposing) return;
    if (!e.target.matches("input") || e.target.enterKeyHint !== "next") return;
    const prossimo = [...e.target.closest("main")?.querySelectorAll("input, textarea") ?? []].find((x) =>
        e.target.compareDocumentPosition(x) & Node.DOCUMENT_POSITION_FOLLOWING
        && x.type !== "checkbox" && x.type !== "radio" && !x.matches(":disabled") && x.checkVisibility());
    if (!prossimo) return;
    e.preventDefault();
    e.stopPropagation();
    prossimo.focus();
}, true);

window.addEventListener("resize", misura);
window.visualViewport?.addEventListener("resize", misura);
window.visualViewport?.addEventListener("scroll", misura);

// Un campo tolto o reso inerte col fuoco dentro non manda sempre focusout.
new MutationObserver(() => {
    if (campo && (campo !== document.activeElement || campo.closest("[inert]"))) poi();
}).observe(document.body, { childList: true, subtree: true, attributes: true, attributeFilter: ["inert"] });
