UNITÀ: 53 — ESITO: FATTO

TOCCATI:
- Eton.Tests/CalcoliCarteTests.cs → +19/−6
- Eton.Tests/CalcoliPassaggiTests.cs → +22/−0
- Services/CalcoliCarte.cs → +33/−10
- Services/CalcoliPassaggi.cs → +7/−3
- Shared/PannelloCarta.razor → +23/−11
- Shared/RecensioniElemento.razor → +2/−2

REVIEW: (i due brief, soli test e produzione, sono stati rivisti insieme sul diff intero)

    review: 1+2 — parole del tipo e avviso recensioni
      bug-hunter      RILIEVI: 1
      conformity      RILIEVI: 2
                      NON VERIFICABILE — per live-testing/ui-critic: la resa dei testi più lunghi sul pulsante «Sì, elimina il salvadanaio» (larghezza di ConfermaAzione).
      threat-hunter   RILIEVI: 0
      backend-expert  non lanciato — 6 files changed, 106 insertions(+), 32 deletions(-)
                      · 0 create mode · 0 dichiarazioni/endpoint
      ui-critic       non lanciato — §7 al capo (GATE del mandato)
      test rosso      Anche_un_salvadanaio_o_un_investimento_non_si_riattiva_col_nome_di_una_carta_attiva: Assert.Equal() Failure: Strings differ ↓ (pos 10) Expected: "C'è già un salvadanaio attivo con questo "···
      test rosso      Archiviando_un_salvadanaio_o_un_investimento_gli_avvisi_sono_al_maschile: Assert.Equal() Failure: Collections differ ↓ (pos 0) Expected: <generated>  ["Se lo archivi, si ferma il passaggio automatico di"···
      checker         VERDETTI: fondati 3 · infondati 0 · fuori scope 0 · non verificabili 0
                      ROSSO: confermati 2 · non confermati 0 · non verificabili 0
      checker         VERDETTI: risolti 1 · non risolti 0 · non verificabili 0

CONTRATTI: nessuno nel mandato. Firme nuove in Services/CalcoliCarte.cs:
- `public static Card? CartaColNome(string nome, Guid? autore, Guid? esclusa, IReadOnlyList<Card> carte)` — :409
- `public static string Parola(string tipo)` — :419
- `public static string ConArticolo(string tipo)` — :427
- `NomeGiaUsato` (:402) conserva firma e comportamento.

ADJUDICA:
- conformity CC2: fondato → corretto — il booleano «maschile» è il concetto che il codice chiama già «sezione» — `var sezione = carta.Kind != TipoCarta.Pagamento;`
  verificato: risolto — Services/CalcoliPassaggi.cs:190, Shared/PannelloCarta.razor:245
- bug-hunter BH1: fondato → non corretto (bassa, sotto soglia) — con due omonimi già attivi, una carta e una sezione, la frase nomina il primo: resta vera, e il controllo del nome impedisce di creare quel caso — `return carte.FirstOrDefault(c => c.CreatedBy == autore && …`
- conformity CC1: fondato → non corretto (bassa, sotto soglia) — «una carta»/«un salvadanaio» si decide in due frasi diverse (una con «attiva/attivo», l'altra senza): unirle chiede un helper in più per due righe — `var quale = altra.Kind == TipoCarta.Pagamento ? "una carta attiva" : …`

FUORI SCOPE:
- BH1 e CC1, qui sopra.
- Pages/Budget.razor:600: l'etichetta accanto al nome dice «archiviata» anche per un salvadanaio o un investimento (fuori perimetro).
- Services/LimitiCampi.cs:30: «Il nome della carta non può essere vuoto» vale anche per un salvadanaio; il pulsante «Salva» spento col nome vuoto dovrebbe impedire di vederla.

GATE: mcp__synapse__test → test: 0 failed, 1050 passed, 0 skipped

SCOSTAMENTI:
- File fuori elenco: Services/CalcoliPassaggi.cs (e il suo test CalcoliPassaggiTests.cs). Gli avvisi sotto «Archivia» nascono lì e dicevano «Se la archivi…» e «questa carta» anche per un salvadanaio.
- Shared/SchedaCarta.razor non è cambiato: l'unica «carta» che mostra è «un'altra carta», cioè davvero un'altra.
- RecensioniElemento: corretta anche la frase gemella («Avevi già recensito questo elemento altrove…»), che nominava lo stesso pulsante «Salva».
- I test rossi li ha lanciati la sessione, non l'implementer, perché la build la lancia solo la sessione; il checker li ha confermati.
- Restano «Nuova carta» (titolo del pannello nuovo), «altre carte» nella conferma di eliminazione e «la carta o le sue sezioni sono cambiate»: la prima è fuori dalle azioni elencate, le altre due parlano di altre carte o della carta che contiene.
- NON VERIFICABILE qui, §7 al capo nel browser sul database locale:
  1. salvadanaio e investimento attivi, «Gestisci»: pulsante «Archivia il salvadanaio» / «Archivia l'investimento», spiegazione «Un salvadanaio archiviato…», avvisi «Se lo archivi…» con un passaggio automatico;
  2. gli stessi archiviati: «Riattiva…», «Elimina…», conferma «Sì, elimina il salvadanaio» (guardare che il testo più lungo ci stia, anche a larghezza telefono);
  3. nome già usato da un altro salvadanaio, da un investimento e da una carta vera: le prime due frasi dicono il tipo, la terza «una carta»; archiviato con nome già preso: «cambiagli nome… poi riattivalo»;
  4. carta vera: tutte le frasi come prima;
  5. stessa recensione cambiata in due schede: l'avviso dice «premi «Salva recensione» di nuovo»;
  6. giro di Tab nel pannello.

DECISIONI DELL'UTENTE QUI: nessuna

DA RATIFICARE:
- Nel «nome già usato» si nomina il tipo di chi ha già quel nome, non quello che si sta modificando: se il nome è di una carta vera, anche dal pannello di un salvadanaio si legge «una carta». Raccomandazione: tenere, è l'unica versione vera. Si annulla con un revert del commit.
- Dal pannello di una carta vera si legge «una carta» anche quando il nome è di un salvadanaio, perché il mandato chiede che lì non cambi una parola. Raccomandazione: tenere.
- L'avviso sul budget, per un salvadanaio, finisce con «potrai scegliere un'altra carta nel budget» invece di «sceglierne un'altra», che al maschile non si reggeva. Raccomandazione: tenere.

SEGNALAZIONI: nessuna

NOTE: nessuna — note escluse da git

COMMIT: 0b5d0aa
