// Un editor senza questo modulo funziona ancora: si scrive il Markdown a mano, e il guasto si contiene
// in Pages/NoteEdit.razor. Il preventDefault sta qui perché @onkeydown:preventDefault di Blazor è un
// booleano statico per elemento, deciso prima di sapere se la riga è una casella: fermerebbe Invio
// su ogni riga, mentre qui serve fermarlo solo dopo una casella.
// Il listener sta su document e non sulla textarea perché questa si ricrea a ogni cambio di scheda
// e di nota: così si collega una volta sola, quando la pagina si apre, e resta valido.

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
 * casella vuota toglie il segno e chiude la lista. Da chiamare una volta sola per pagina.
 *
 * @returns un oggetto con ferma(), da chiamare quando il componente si smonta.
 */
export function collega() {
    document.addEventListener("keydown", suTasto);
    return { ferma: () => document.removeEventListener("keydown", suTasto) };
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
