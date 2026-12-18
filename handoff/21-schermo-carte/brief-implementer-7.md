BRIEF implementer 7 — unità 21: correzioni della review del brief 5

Root del worktree: G:\Sviluppo\Eton\.unita\21-schermo-carte. Contesto: handoff/21-schermo-carte/brief-implementer-5.md (applicato).
PROGETTO: nessun CLAUDE.md di progetto. SPECIFICA-UI invariata (docs/direzione-visiva-area-spese.md). WCAG: 2.1 AA
File di questo brief: Pages/Budget.razor, Pages/Budget.razor.css, Shared/PannelloCarta.razor, Shared/SchedaCarta.razor,
Shared/SchedaCarta.razor.css. Nient'altro. NON compilare, NON lanciare test (li lancia la sessione). Nessun altro implementer è attivo.

1. (bug-hunter BH1-5) Pages/Budget.razor:~487 e ~493: nella scheda di un fondo «Trasferisci» e «Gestisci» devono passare
   come invocante IL PROPRIO pulsante, non quello di «Segna una spesa dal fondo». Dai a ognuno il suo @ref (per esempio
   un dizionario per fondo con tre riferimenti, o un record/tupla di tre ElementReference per Id: nessun tipo nuovo
   oltre a una tupla). Pota i riferimenti dei fondi spariti come oggi (`pulsantiFondo`).
2. (backend-expert BE1-5 + bug-hunter BH2-5) Shared/PannelloCarta.razor: UNA sola fonte per la carta in gestione,
   `corrente`. Il markup (titolo :15, casella principale :54, pulsante archivia/riattiva :66) legge `corrente`; il
   parametro `Carta` serve solo a dire «nuova o esistente» e a inizializzare `corrente` all'apertura.
   `OnParametersSet` torna a una guardia semplice (`if (!Aperto || eraAperto) return;` più l'inizializzazione) e sparisce
   il confronto di versione (:143). In Pages/Budget.razor `SuSalvato` torna a `=> RileggiERidisegna()` (sparisce il
   ripasso di cartaInGestione da voci, :559).
3. (backend-expert BE2-5) Shared/PannelloCarta.razor, Aggiorna (~:230-233): niente scritture dentro condizioni in corto
   circuito; riscrivi così:
       if (nomeNuovo != corrente.Name)
       {
           var risultato = await Carte.RinominaAsync(corrente.Id, corrente.Version, nomeNuovo);
           if (!await EsitoScrittura(risultato)) return false;
       }
       var principaleDaCambiare = !corrente.Archived && principale != corrente.IsPrimary;
       if (!principaleDaCambiare) return true;
       return await RendiPrincipale(principale ? corrente.Id : null);
4. (backend-expert BE3-5) CSS: togli da Shared/SchedaCarta.razor.css le copie di `.bf-riporto`, `.bf-azioni`,
   `.bf-vuoto` (resta solo `.carta-persone`); in Pages/Budget.razor.css aggiungi a quelle tre regole il selettore
   `.griglia-bf ::deep .bf-…` (corpo invariato), come già si fa per `.testa-rich` (Budget.razor.css:9-11). Se `.bf-riporto`
   non è usata da SchedaCarta, non aggiungerle il ::deep.
5. (conformity CO1-5) Shared/SchedaCarta.razor:119: prefisso di log `[Carte]` invece di `[Budget]`.
6. (backend-expert, nota fuori mandato) Shared/SchedaCarta.razor:~7: `CalcoliCarte.Movimenti(Voce, Dati)` si calcola una
   volta in OnParametersSet (quando cambiano Voce o Dati), non a ogni render.

BUDGET DI COMPLESSITÀ: nessun tipo nuovo, nessun file nuovo; il diff deve togliere più righe di quante ne aggiunga.
verifica: `mcp__synapse__diagnostics` sui file toccati se disponibile; NON build/test.
Ritorno: FATTO (file:line) / DEVIAZIONI / VERIFICA / NOTE, oppure BLOCKED: <domanda>.
