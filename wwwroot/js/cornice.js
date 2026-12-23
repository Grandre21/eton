// La cornice delle domande (Shared/CorniceGuidata.razor): un <dialog> modale con una sua voce di cronologia, perché
// «indietro» del telefono torni di un passo invece di lasciare la pagina. Ciò che apri() torna vale per una sola apertura.

export function apri(dialogo, componente) {
    const indirizzo = location.href;
    const radice = document.documentElement;
    const scorrimento = radice.style.overflow;
    let chiusura = null, consumata = null, attesa = 0, conTastiera = false;

    // Un segno per apertura: una voce rimasta da prima di un ricaricamento non passa per la nostra.
    const segno = Date.now();
    // Stesso indirizzo e stesso state di Blazor, che così non vede una navigazione.
    const segna = () => history.pushState({ ...history.state, guida: segno }, "", indirizzo);

    // In cattura e fermando l'evento: il router di Blazor non deve reagire.
    const suCronologia = async (e) => {
        if (location.href !== indirizzo) return;
        e.stopImmediatePropagation();
        if (consumata) { consumata(); return; }
        if (chiusura) return;
        if (await componente.invokeMethodAsync("IndietroTelefono") && !chiusura) segna();
    };

    const suTasto = (e) => {
        if (e.key !== "Escape") return;
        e.preventDefault();
        if (!e.repeat) componente.invokeMethodAsync("Annulla");
    };

    // Senza il tasto Esc è il gesto «indietro» di Android, che sulle finestre modali non passa dalla cronologia.
    const suRichiesta = (e) => {
        e.preventDefault();
        componente.invokeMethodAsync("IndietroTelefono");
    };

    // Il browser può chiudere la finestra anche se la richiesta è stata annullata: si riapre.
    const suChiusa = () => {
        // Il «close» arriva dopo: se la finestra è già aperta è quello di un'apertura precedente.
        if (chiusura || !dialogo.isConnected || dialogo.open) return;
        dialogo.showModal();
        componente.invokeMethodAsync("IndietroTelefono");
    };

    const campo = (x) => !!x?.matches?.("input, textarea") && dialogo.contains(x);
    const haUnCampoDopo = (x) => {
        const campi = [...dialogo.querySelectorAll("input, textarea")].filter((y) => !y.disabled && y.checkVisibility());
        const i = campi.indexOf(x);
        return i >= 0 && i < campi.length - 1;
    };

    // A tastiera aperta, finché c'è un altro campo da scrivere «Avanti» è quello della tastiera e il piede aspetta.
    const aggiorna = () => {
        const x = document.activeElement, su = document.body.classList.contains("con-tastiera");
        const inMezzo = campo(x) && haUnCampoDopo(x);
        if (campo(x)) x.enterKeyHint = inMezzo ? "next" : "done";
        dialogo.classList.toggle("campo-in-mezzo", su && inMezzo);
        // Chiusa la tastiera testata e piede tornano alti: la domanda deve restare in vista.
        if (conTastiera && !su) dialogo.querySelector(".g-domanda")?.scrollIntoView({ block: "nearest" });
        conTastiera = su;
    };
    const poi = () => {
        clearTimeout(attesa);
        attesa = setTimeout(aggiorna, 120);
    };
    const osserva = new MutationObserver(aggiorna);

    const mostra = (fuoco, errore, daCapo) => {
        if (daCapo) dialogo.querySelector(".g-corpo").scrollTop = 0;
        const x = fuoco ? dialogo.querySelector(fuoco) : null;
        x?.focus();
        // Di una domanda si mostra tutto, fino a «Lascia perdere questa voce».
        x?.closest(".g-domanda")?.scrollIntoView({ block: "nearest" });
        if (errore) dialogo.querySelector(".g-errore")?.scrollIntoView({ block: "nearest" });
        poi();
    };

    const chiudi = () => chiusura ??= (async () => {
        clearTimeout(attesa);
        osserva.disconnect();
        document.removeEventListener("keydown", suTasto);
        dialogo.removeEventListener("cancel", suRichiesta);
        dialogo.removeEventListener("close", suChiusa);
        dialogo.removeEventListener("focusin", poi);
        dialogo.removeEventListener("focusout", poi);
        if (dialogo.open) dialogo.close();
        dialogo.classList.remove("campo-in-mezzo");
        radice.style.overflow = scorrimento;
        // Solo se la voce è ancora la nostra: dopo una navigazione non si torna indietro.
        if (location.href === indirizzo && history.state?.guida === segno) {
            await new Promise((fatto) => {
                const limite = setTimeout(fatto, 1000);
                consumata = () => {
                    clearTimeout(limite);
                    fatto();
                };
                history.back();
            });
        }
        window.removeEventListener("popstate", suCronologia, true);
    })();

    window.addEventListener("popstate", suCronologia, true);
    document.addEventListener("keydown", suTasto);
    dialogo.addEventListener("cancel", suRichiesta);
    dialogo.addEventListener("close", suChiusa);
    dialogo.addEventListener("focusin", poi);
    dialogo.addEventListener("focusout", poi);
    osserva.observe(document.body, { attributes: true, attributeFilter: ["class"] });

    dialogo.showModal();
    radice.style.overflow = "hidden";
    segna();

    return { chiudi, mostra };
}
