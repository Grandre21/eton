UNITÀ: 10 — ESITO: FATTO
TOCCATI:
- Services/CalcoliSpese.cs → +8/−1 (RiepilogoMese.ConSaldo, CalcoliSpese.NumeroDelMese)
- Pages/Spese.razor → +21/−12 (numero grande, riga sotto, frasi del confronto, commento)
- Pages/Home.razor → +10/−3 (numero della striscia, riga sotto, «Spese» nel confronto corto)
- Eton.Tests/CalcoliSpeseTests.cs → +25/−0 (tre test nuovi)
- handoff/10-saldo-registro/brief-implementer-1.md → nuovo
REVIEW:
review: brief-implementer-1 — saldo del mese
  bug-hunter      RILIEVI: 0
                  NON VERIFICABILE — per live-testing/ui-critic: in Home.razor:172 la parola «Spese» è un nodo di testo nudo tra la freccia `.freccia` e `<strong>` dentro `.confronto-corto`. Non so se `.confronto-corto` è un flex o ha regole sugli spazi, quindi non so se il testo si allinea e si spazia come prima. Serve la prova nel browser sul testo del confronto in Home.
  conformity      RILIEVI: 2
  threat-hunter   RILIEVI: 0
  backend-expert  non lanciato — 4 files changed, 58 insertions(+), 11 deletions(-)
                  · 0 create mode · 0 dichiarazioni/endpoint
  test rosso      Con_entrate_il_numero_del_mese_e_il_saldo: Eton.Tests/CalcoliSpeseTests.cs:38:23 error CS1061: 'RiepilogoMese' does not contain a definition for 'ConSaldo'
  test rosso      Senza_entrate_il_numero_del_mese_e_il_totale_speso: Eton.Tests/CalcoliSpeseTests.cs:46:24 error CS1061: 'RiepilogoMese' does not contain a definition for 'ConSaldo'
  test rosso      Saldo_negativo_porta_il_meno: Eton.Tests/CalcoliSpeseTests.cs:55:45 error CS0117: 'CalcoliSpese' does not contain a definition for 'NumeroDelMese'
  checker         VERDETTI: fondati 1 · infondati 0 · fuori scope 1 · non verificabili 0
                  ROSSO: confermati 3 · non confermati 0 · non verificabili 0
  checker         VERDETTI: risolti 1 · non risolti 0 · non verificabili 0
  live-testing    non lanciato — §7 alla sessione con l'utente (GATE del mandato)
  ui-critic       non lanciato — §7 alla sessione con l'utente (GATE del mandato); con metro dal §0 la tabella del §7 dice sì
  annotatore      NOTE: nessuna — la regola e le frasi stanno nel diff e nel resoconto
CONTRATTI: nessuno.
ADJUDICA:
- conformity CF2: fondato → corretto — commento sopra il numero grande oltre le 100 colonne, riandato a capo — Pages/Spese.razor:104 «speso, CalcoliSpese.NumeroDelMese) cambia da un mese all'altro, Blazor non aggiorna»
  verificato: risolto — Pages/Spese.razor:104 (righe 103-110 a 94-99 colonne, parole invariate)
- conformity CF1: infondato — le due righe non sono testi identici: la Home è una striscia compatta («Saldo: entrate … meno spese …», «Speso nel mese») e il registro ha la frase lunga; entrambe portano gli importi in `<span class="dato">` (mono, guida visiva), che le funzioni di Services/Testi.cs, tutte `string`, non possono portare; la regola condivisa (ConSaldo, NumeroDelMese) è già in un punto solo. Il checker l'ha dato fuori scope per il budget del brief; riverificato da me a campione (Home.razor:140, Testi.cs:34) — Pages/Home.razor:140 «<span>Saldo: entrate <span class="dato">@Denaro.Testo(riepilogoSpese.Entrate)&#160;€</span> meno spese …»
FUORI SCOPE:
- Pages/Spese.razor:25, testo d'aiuto «cambiano il totale e le categorie»: con le entrate il numero grande può essere il saldo, e la frase si legge meno precisa. Fuori dal perimetro (solo riepilogo e confronto); nota di bug-hunter, non un rilievo.
GATE: mcp__synapse__test root=G:\Sviluppo\Eton\.unita\10-saldo-registro → test: 0 failed, 523 passed, 0 skipped — 5.9s
GATE: mcp__synapse__build root=G:\Sviluppo\Eton\.unita\10-saldo-registro → build: succeeded — 0 errors, 4 warnings — 2.9s
SCOSTAMENTI:
- §7 (live-testing, ui-critic) non eseguito qui: il mandato lo assegna alla sessione con l'utente. Da provare nel browser: pagina Spese su un mese con entrate (numero col segno, riga «Saldo del mese: entrate … meno spese …»), su un mese senza entrate (totale speso, «Speso nel mese. Nessuna entrata segnata.»), saldo negativo (meno tipografico «−»); Home, striscia «Questo mese» negli stessi tre casi; la riga NON VERIFICABILE di bug-hunter sul confronto corto. Letto da me: `.confronto-corto` in Pages/Home.razor.css:3-10 non è un flex (testo in linea, `white-space: nowrap`), quindi «Spese» si spazia come il resto; resta da guardare a occhio.
- La riga di --stat di backend-expert è la misura presa prima della correzione di CF2 (solo a capo di un commento); dopo: 4 files changed, 64 insertions(+), 16 deletions(-). Sempre sotto le 120 righe, 0 file nuovi, 0 dichiarazioni.
- mcp__synapse__diagnostics su Pages/Spese.razor dà 11 errori sui membri della base dei componenti (NavigationManager, StateHasChanged…) con la build vera verde: limite dello strumento sui .razor, non del codice.
DECISIONI DELL'UTENTE QUI: nessuna
DA RATIFICARE:
- La soglia: il saldo compare appena il mese ha una entrata qualsiasi (Entrate > 0). Raccomandazione: tenerla; annullabile cambiando RiepilogoMese.ConSaldo.
- Testi del registro: numero grande «−24,34 €», sotto «Saldo del mese: entrate 1.361,00 € meno spese 1.385,34 €»; senza entrate «Speso nel mese. Nessuna entrata segnata.» (prima la riga «Entrate +0,00 € · Saldo −X €» compariva anche senza entrate). Raccomandazione: tenerli.
- Testi della Home (striscia compatta): «Saldo: entrate … meno spese …» / «Speso nel mese»; nel confronto corto «Spese ↓ 18% · …». Raccomandazione: tenerli.
- Frasi del confronto nel registro: «Spese: il 18% in più del mese scorso.», «Spese come il mese scorso.»; restano «Nessuna spesa il mese scorso…». Raccomandazione: tenerle.
- Il saldo negativo non ha un colore suo: stessi stili di oggi, nessun CSS toccato. Raccomandazione: decidere solo dopo averlo visto nel browser.
SEGNALAZIONI: nessuna
NOTE: nessuna — la regola e le frasi stanno nel diff e nel resoconto
COMMIT: 925de72
