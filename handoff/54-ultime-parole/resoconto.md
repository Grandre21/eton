UNITÀ: 54 — ESITO: FATTO

TOCCATI:
- App.razor → +4/−1
- Eton.Tests/CalcoliCarteTests.cs → +26/−16
- Eton.Tests/CalcoliPassaggiTests.cs → +33/−0
- Eton.Tests/PagineEditorTests.cs → +2/−2
- Pages/Budget.razor → +1/−1
- Pages/ItemEdit.razor → +2/−2
- Services/CalcoliCarte.cs → +11/−7
- Services/CalcoliPassaggi.cs → +8/−2
- Shared/PannelloCarta.razor → +14/−7
- Shared/PannelloPrimiPassi.razor → +2/−2
- Shared/RecensioniElemento.razor → +5/−5

REVIEW: (i tre brief — test nuovi, produzione, attesa di un test esistente — sono stati rivisti insieme sul diff intero)

    review: 1+2+3 — ultime parole
      bug-hunter      RILIEVI: 0
                      NON VERIFICABILE — per live-testing/ui-critic: resa del blocco div.vuoto con il collegamento «Torna alla Home» dentro LayoutView in App.razor, e aspetto dei controlli del voto spenti.
      conformity      RILIEVI: 0
      threat-hunter   RILIEVI: 0
      backend-expert  non lanciato — 11 files changed, 108 insertions(+), 45 deletions(-)
                      · 0 create mode · 0 dichiarazioni/endpoint
      ui-critic       non lanciato — §7 al capo (GATE del mandato)
      test rosso      Una_carta_archiviata_col_nome_di_un_salvadanaio_o_di_un_investimento_nomina_il_tipo: Assert.Equal() Failure: Strings differ ↓ (pos 10) Expected: "C'è già un salvadanaio attivo con questo "···
      test rosso      Un_passaggio_fermo_per_un_salvadanaio_o_un_investimento_archiviato_lo_chiama_col_suo_nome: Assert.Equal() Failure: Strings differ ↓ (pos 7) Expected: "Fermo: il salvadanaio di arrivo è archivi"···
      checker         VERDETTI: fondati 0 · infondati 0 · fuori scope 0 · non verificabili 0
                      ROSSO: confermati 2 · non confermati 0 · non verificabili 0

CONTRATTI: nessuno nel mandato. Firme cambiate in Services/CalcoliCarte.cs:
- nuova: `public static string ConIndeterminativo(string tipo)` — :431
- tolta: `NomeGiaUsato`, rimasta senza usi; al suo posto `CartaColNome`, invariata.

ADJUDICA: nessun rilievo

FUORI SCOPE:
- Pages/CollectionEdit.razor:310: la conferma di eliminazione di una collezione non dice «Non si può annullare.», a differenza di nota ed elemento.
- Services/LimitiCampi.cs:30: «Il nome della carta non può essere vuoto» vale anche per un salvadanaio; il pulsante «Salva» spento col nome vuoto dovrebbe impedire di vederla. Il file è nel perimetro, ma nessun punto del mandato lo nomina.

GATE: mcp__synapse__test → test: 0 failed, 1055 passed, 0 skipped

SCOSTAMENTI:
- File fuori elenco: Shared/PannelloPrimiPassi.razor. Anche «Primi passi» ha un avviso di nome già usato che diceva sempre «una carta», e M21 chiede ogni avviso.
- File fuori elenco nominale ma dentro «test in Eton.Tests/»: PagineEditorTests.cs aspettava nessuna frase con zero recensioni; ora aspetta «Non si può annullare.».
- Frasi gemelle di M23 controllate in NoteEdit, CollectionEdit e ItemEdit: nessuna ha lo stesso errore, quindi NoteEdit e CollectionEdit non cambiano. Corrette le due di RecensioniElemento.
- M21 vale anche per «Riattiva»: una carta archiviata col nome di un salvadanaio attivo ora legge «C'è già un salvadanaio attivo con questo nome: cambiale nome…».
- L'avviso nel pannello di una carta e quello in «Primi passi» non hanno un test proprio: la parola che mostrano viene da ConIndeterminativo, provata tramite l'avviso di riattivazione.
- I test rossi li ha lanciati la sessione, non l'implementer, perché la build la lancia solo la sessione.
- Ramo non pushato: il mandato non lo chiede, l'unione è del capo.
- NON VERIFICABILE qui, §7 al capo nel browser sul database locale:
  1. pannello di una carta vera, nuova e in modifica, col nome di un salvadanaio, di un investimento e di un'altra carta: l'avviso nomina il tipo giusto;
  2. carta vera archiviata col nome di un salvadanaio attivo: spiegazione sotto «Riattiva la carta»;
  3. salvadanaio e investimento archiviati: etichetta «archiviato»; carta archiviata: «archiviata»;
  4. eliminazione di un salvadanaio, con e senza movimenti: nessun cenno a «sue sezioni»; di una carta vera: frase come prima;
  5. passaggio automatico verso e da un salvadanaio archiviato, nella scheda della carta e nel pannello del passaggio: «il salvadanaio di arrivo/partenza è archiviato»;
  6. indirizzo sbagliato: «Pagina non trovata.» col pulsante «Torna alla Home», a 1280 e 390, clic e Tab;
  7. elemento eliminato in un'altra scheda, poi «Salva recensione»: cursore e «Nessun voto» spenti, commento e campi selezionabili e copiabili;
  8. elemento senza recensioni, «Elimina»: «Non si può annullare.»;
  9. stessa recensione cambiata in due schede: «puoi averla salvata tu».

DECISIONI DELL'UTENTE QUI: nessuna

DA RATIFICARE:
- Il collegamento sulla pagina non trovata è un pulsante «Torna alla Home», nella stessa forma di «Torna alle note». Raccomandazione: tenere. Si annulla con un revert del commit.

SEGNALAZIONI: nessuna

NOTE: nessuna — il lavoro è solo di parole e test

COMMIT: 0e43274
