// Un editor senza questo modulo funziona ancora: si scrive il Markdown a mano, e il guasto si contiene
// in Pages/NoteEdit.razor. Il preventDefault sta qui perché @onkeydown:preventDefault di Blazor è un
// booleano statico per elemento, deciso prima di sapere se la riga è una casella: fermerebbe Invio
// su ogni riga, mentre qui serve fermarlo solo dopo una casella.
// I listener stanno su document e non sulla textarea o sulle caselle perché queste si ricreano a ogni
// cambio di scheda, di nota e di testo: così si collegano una volta sola, quando la pagina si apre.

// Dopo una modifica fatta da codice il browser non emette "input": Blazor (@bind:event="oninput")
// non vedrebbe il testo nuovo e lo perderebbe al prossimo render.
function avvisa(area) {
    area.dispatchEvent(new Event("input", { bubbles: true }));
}

// Le modifiche da script non fanno rispettare maxlength al browser: si controlla qui.
function ciSta(area, da, a, inserito) {
    return !(area.maxLength > 0 && area.value.length - (a - da) + inserito.length > area.maxLength);
}

// Inizio e fine della riga che contiene la posizione.
function riga(area, posizione) {
    const testo = area.value;
    const inizio = posizione === 0 ? 0 : testo.lastIndexOf("\n", posizione - 1) + 1;
    const a = testo.indexOf("\n", posizione);
    return { inizio, fine: a === -1 ? testo.length : a };
}

// Una casella dell'anteprima.
function eCasella(elemento) {
    return elemento instanceof HTMLInputElement && elemento.matches(".markdown input[data-casella]");
}

function suTasto(e) {
    if (!(e.target instanceof HTMLTextAreaElement) || !e.target.matches(".corpo-nota")) return;
    if (e.key !== "Enter" || e.shiftKey || e.ctrlKey || e.altKey || e.metaKey || e.isComposing) return;

    const area = e.target;
    if (area.selectionStart !== area.selectionEnd) return;

    const cursore = area.selectionStart;
    const { inizio, fine } = riga(area, cursore);
    const m = /^(\s*)- \[[ xX]\] ?(.*)$/.exec(area.value.slice(inizio, cursore));
    if (!m) return;

    const rientro = m[1];
    const vuota = m[2].trim() === "" && area.value.slice(cursore, fine) === "";
    if (vuota) {
        e.preventDefault();
        area.setRangeText(rientro, inizio, cursore, "end");
    } else {
        const inserito = "\n" + rientro + "- [ ] ";
        if (!ciSta(area, cursore, cursore, inserito)) return;
        e.preventDefault();
        area.setRangeText(inserito, cursore, cursore, "end");
    }
    avvisa(area);
}

/**
 * Su Invio, dopo una riga "- [ ] qualcosa" di una textarea .corpo-nota apre una nuova casella; su una
 * casella vuota toglie il segno e chiude la lista. Al tocco di una casella dell'anteprima chiede a .NET
 * di spuntarla e salvare. Da chiamare una volta sola per pagina.
 *
 * @param pagina riferimento .NET con il metodo Spunta(posizione, spuntata).
 * @returns un oggetto con ferma(), da chiamare quando il componente si smonta.
 */
export function collega(pagina) {
    // La posizione dell'ultima casella che ha preso il fuoco, null se poi è andato su altro.
    let ultima = null;

    function suFuoco(e) {
        const presa = e.target;
        ultima = eCasella(presa) ? Number(presa.dataset.casella) : null;
    }

    async function suTocco(e) {
        const toccata = e.target;
        if (!eCasella(toccata)) return;

        const voluto = toccata.checked;
        const posizione = Number(toccata.dataset.casella);
        // La spunta a schermo la mette il ridisegno dopo il salvataggio: mai una spunta che sembra
        // salvata e non lo è.
        e.preventDefault();
        toccata.setAttribute("aria-busy", "true");

        try {
            const riuscita = await pagina.invokeMethodAsync("Spunta", posizione, voluto);
            // Il ridisegno sostituisce la casella, e il fuoco finirebbe sul body. Torna all'ultima che
            // l'ha avuto, non a quella salvata: intanto chi usa la tastiera può essersi spostato.
            if (riuscita && ultima !== null && document.activeElement === document.body) {
                document.querySelector(`.markdown input[data-casella="${ultima}"]`)?.focus({ preventScroll: true });
            }
        } catch (errore) {
            console.error("[Note] Spunta non riuscita", errore);
        } finally {
            toccata.removeAttribute("aria-busy");
        }
    }

    document.addEventListener("keydown", suTasto);
    document.addEventListener("click", suTocco);
    document.addEventListener("focusin", suFuoco);
    return {
        ferma: () => {
            document.removeEventListener("keydown", suTasto);
            document.removeEventListener("click", suTocco);
            document.removeEventListener("focusin", suFuoco);
        },
    };
}

/**
 * Racchiude la selezione fra ** ; senza selezione inserisce **** con il cursore nel mezzo.
 *
 * @param {HTMLTextAreaElement} area
 */
export function grassetto(area) {
    area.focus();
    const da = area.selectionStart;
    const a = area.selectionEnd;
    const inserito = "**" + area.value.slice(da, a) + "**";
    if (!ciSta(area, da, a, inserito)) return;
    // Senza selezione slice è "": restano quattro asterischi col cursore nel mezzo.
    area.setRangeText(inserito, da, a);
    area.setSelectionRange(da + 2, a + 2);
    avvisa(area);
}

/**
 * Aggiunge una casella da spuntare: sulla riga del cursore se è vuota, altrimenti in una riga nuova sotto.
 *
 * @param {HTMLTextAreaElement} area
 */
export function casella(area) {
    area.focus();
    const cursore = area.selectionStart;
    const { inizio, fine } = riga(area, cursore);
    const vuota = inizio === fine;
    const inserito = vuota ? "- [ ] " : "\n- [ ] ";
    const posto = vuota ? inizio : fine;
    if (!ciSta(area, posto, posto, inserito)) return;
    area.setRangeText(inserito, posto, posto, "end");
    avvisa(area);
}
