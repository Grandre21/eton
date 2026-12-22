// L'aspetto del dispositivo (data-aspetto su <html>). Script classico nell'<head>, prima dei fogli di stile: niente lampo di un
// altro colore. sfondo e schema ripetono --sfondo e color-scheme di css/app.css, che qui non è ancora letto.
(function () {
    const chiave = "eton.aspetto";
    const aspetti = {
        luce: { sfondo: "#EDF3FA", schema: "light" },
        sera: { sfondo: "#24172B", schema: "dark" },
        colori: { sfondo: "#FFF6DB", schema: "light" }
    };
    const noto = (nome) => Object.hasOwn(aspetti, nome);

    function applica(nome) {
        document.documentElement.dataset.aspetto = nome;
        document.querySelector('meta[name="theme-color"]').content = aspetti[nome].sfondo;
        document.querySelector('meta[name="color-scheme"]').content = aspetti[nome].schema;
    }

    let salvato = null;
    try {
        salvato = localStorage.getItem(chiave);
    } catch { /* memoria negata: Colori */ }
    applica(noto(salvato) ? salvato : "colori");

    window.etonAspetto = {
        attuale: () => document.documentElement.dataset.aspetto,
        scegli(nome) {
            if (!noto(nome)) return;
            applica(nome);
            try {
                localStorage.setItem(chiave, nome);
            } catch { /* memoria negata: la scelta vale fino alla chiusura */ }
        }
    };
})();
