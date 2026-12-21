UNITÀ: 37 — ESITO: FATTO

TOCCATI:
- `Eton.Tests/TabellaSpeseTests.cs` → +14/−3
- `Services/TabellaSpese.cs` → +2/−3
- `Shared/PannelloSpesa.razor` → +37/−5 (solo `@code`)

IL CAMBIO DI SPAZIO PUÒ ACCADERE (dimostrato leggendo il percorso, non riprodotto nel browser):
- Col pannello aperto la pagina sotto è inerte (`Layout/MainLayout.razor:27,35`), quindi il selettore non si tocca. Ma chi
  crea uno spazio o ci entra, e intanto cambia pagina, lascia in volo `Spazi.RicaricaAsync()` e poi `Spazi.Imposta(id)`
  (`Pages/Spaces.razor:125-126`, `177-178`): lo spazio cambia quando la risposta arriva, anche a metà di un salvataggio.
- `Salva` fissava lo spazio A e aspettava le carte; col cambio a B la lettura di A si scartava, `PagateConPronteAsync`
  rileggeva le carte di B e azzerava la scelta a mano. Se B non proponeva una carta, la spesa andava in A senza la carta
  scelta, in silenzio. Se la proponeva, il messaggio parlava solo di carte e il secondo «Salva» segnava in B.
- La forma esatta temuta, spazio vecchio con carta nuova, non poteva accadere: con una carta di B proposta il metodo si fermava.
- Ora: se le carte di A sono già lette, la spesa va in A con la carta di A; altrimenti non si salva, l'app dice che lo spazio
  è cambiato, e categorie e «Pagata con» si riallineano a B. Importo e descrizione restano scritti.

REVIEW:

    review: brief 1 (solo test) e brief 2 — descrizione vuota e cambio di spazio (un diff solo, revisionato insieme)
      bug-hunter      RILIEVI: 0
      conformity      RILIEVI: 0
      threat-hunter   RILIEVI: 0
      backend-expert  non lanciato — 3 files changed, 53 insertions(+), 11 deletions(-)
                      · 0 create mode · 0 dichiarazioni/endpoint
      ui-critic       non lanciato — tabella §7 riga 1 — 3 files changed, 53 insertions(+), 11 deletions(-)
      test rosso      Una_descrizione_vuota_diventa_la_categoria_della_spesa(scritta: ""): Assert.Null() Failure: Value is not null Expected: null Actual:   "La descrizione non può restare vuota."
      test rosso      Una_descrizione_vuota_diventa_la_categoria_della_spesa(scritta: "   "): Assert.Null() Failure: Value is not null Expected: null Actual:   "La descrizione non può restare vuota."
      checker         VERDETTI: fondati 0 · infondati 0 · fuori scope 0 · non verificabili 0
                      ROSSO: confermati 2 · non confermati 0 · non verificabili 0

CONTRATTI: nessuna firma pubblica cambiata. Regola riusata: `public static string Descrizione(string? scritta, string categoria)` — `Services/SegnaVeloce.cs:25`

ADJUDICA: nessun rilievo

FUORI SCOPE:
- Osservazione di bug-hunter, non un rilievo: se la spesa va in A mentre lo spazio attivo è già B, l'avviso «Segnata» non dice in quale spazio è finita (`Shared/SegnaSpesa.cs:152`).
- In tabella, cambiando la categoria di una spesa la cui descrizione è il nome della categoria, la descrizione non la segue; nella pagina di modifica sì (`Pages/SpesaEdit.razor:334`). È il comportamento di oggi, non toccato.

GATE: `mcp__synapse__test root=G:\Sviluppo\Eton\.unita\37-difetti-segna` → test: 0 failed, 803 passed, 0 skipped — 17.9s (801 più 2 casi nuovi)

SCOSTAMENTI:
- Il cambio di spazio non ha un test automatico: sta in un componente Razor, e provarlo chiederebbe una dipendenza nuova. È coperto dalla lettura del codice e dai revisori.
- Il test rosso l'ha lanciato la sessione e non l'implementer, perché il mandato riserva a lei la build.
- Il test `La_descrizione_si_ripulisce_e_non_resta_vuota` fissava il rifiuto: ora è `La_descrizione_si_ripulisce`, senza quel caso.
- §7 alla sessione con l'utente: **niente è stato provato nel browser**. NON VERIFICABILE, da provare:
  1. in tabella, svuotare una descrizione e confermare: compare il nome della categoria, anche dopo aver ricaricato;
  2. in tabella, svuotare una descrizione con un conflitto aperto e scegliere «Sovrascrivi con la mia»: vale la categoria della versione sul server;
  3. con rete rallentata, creare uno spazio, passare subito a Spese, aprire il pannello e premere «Salva»: o la spesa è nello spazio di partenza con la sua carta, o compare il messaggio sullo spazio cambiato e niente è segnato;
  4. dopo quel messaggio, il pannello mostra lo spazio nuovo con le sue categorie e carte, e un secondo «Salva» segna lì;
  5. segnare una spesa normale dal «+», da una carta e da un budget: come prima.
- Nessuna domanda al capo, nessuna migration, nessuna dipendenza, nessuna scrittura in produzione.

DECISIONI DELL'UTENTE QUI: nessuna

DA RATIFICARE:
- Il salvataggio si ferma anche se lo spazio è cambiato poco prima di premere «Salva», col pannello già aperto, e non solo durante: la conseguenza era la stessa. Vale anche per ricorrenti, rate e «Segna senza carta». Raccomandazione: tenerlo. Si annulla togliendo il controllo su `spazioPagataCon` in `Salva` (`Shared/PannelloSpesa.razor`).

SEGNALAZIONI: nessuna

NOTE: pannellospesa-lo-spazio-attivo-pu-cambia-5e502a93 (resta su questo PC, non è nel commit)

COMMIT: a18b9ce5c056bfc2f89bb9ccfb8c6c3a67b2c5f6
