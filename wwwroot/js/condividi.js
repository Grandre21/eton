// La condivisione del telefono (Web Share) non esiste su Firefox desktop e non è disponibile su
// http non sicuro: per questo c'è il ripiego sulla copia negli appunti, che a sua volta può
// mancare o essere negata. Chi chiama sa dal valore reso cosa dire all'utente.

/**
 * Apre la condivisione del dispositivo, oppure copia il testo.
 *
 * @param {string} titolo
 * @param {string} testo
 * @returns {Promise<"condiviso" | "annullato" | "copiato" | "fallito">}
 */
export async function condividi(titolo, testo) {
    if (navigator.share) {
        try {
            await navigator.share({ title: titolo, text: testo });
            return "condiviso";
        } catch (e) {
            if (e && e.name === "AbortError") return "annullato";
        }
    }

    try {
        await navigator.clipboard.writeText(testo);
        return "copiato";
    } catch {
        return "fallito";
    }
}
