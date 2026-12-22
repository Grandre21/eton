UNITÀ: 45 — ESITO: FATTO

TOCCATI:
- Eton.Tests/CalcoliCarteTests.cs → +31/−1
- Eton.Tests/CalcoliRegistroTests.cs → +35/−0
- Eton.Tests/DenaroTests.cs → +68/−14
- Eton.Tests/SegnaSpesaTests.cs → +56/−0
- Eton.Tests/TabellaSpeseTests.cs → +34/−1
- Eton.Tests/TestiTests.cs → +8/−2
- Pages/Categorie.razor → +10/−5
- Pages/RicorrenteEdit.razor → +3/−2
- Pages/SpesaEdit.razor → +7/−8
- Pages/Spese.razor → +21/−1
- Pages/SpeseTabella.razor → +3/−7
- Services/CalcoliCarte.cs → +7/−3
- Services/CalcoliGriglia.cs → +2/−2 (solo commento)
- Services/CalcoliRegistro.cs → +15/−4
- Services/Denaro.cs → +35/−21
- Services/ExpenseRepository.cs → +15/−0 (fuori perimetro)
- Services/TabellaSpese.cs → +19/−1
- Services/Testi.cs → +1/−0
- Shared/ConfermaAzione.razor → +6/−2 (fuori perimetro)
- Shared/DettaglioSpesa.razor → +1/−1
- Shared/PannelloSpesa.razor → +63/−19
- Shared/SegnaSpesa.cs → +27/−5
- wwwroot/css/app.css → +14/−0

REVIEW:

    review: A servizi, B pannello, C pagine — un diff solo, rivisto insieme
      bug-hunter      RILIEVI: 0
                      NON VERIFICABILE — per live-testing/ui-critic: la resa di `.riga-categoria .descrizione` in `wwwroot/css/app.css:2345` (flex-basis 100% sotto 40rem, 12rem sopra) a 360 e 390 px, cioè se nome, «Rinomina» e «Togli» si leggono senza troncamenti.
      conformity      RILIEVI: 6
      threat-hunter   RILIEVI: 0
      backend-expert  RILIEVI: 4
      test rosso      Le_migliaia_col_punto_e_la_virgola_decimale_si_accettano: Eton.Tests/DenaroTests.cs:70  Eton.Tests.DenaroTests.Le_migliaia_col_punto_e_la_virgola_decimale_si_accettano(testo: "1.234,56", atteso: "1234.56"): Assert.True() Failure Expected: True Actual:   False
      test rosso      Testo_e_Prova_sono_l_uno_l_inverso_dell_altro_sopra_il_migliaio: Eton.Tests/DenaroTests.cs:251  Eton.Tests.DenaroTests.Testo_e_Prova_sono_l_uno_l_inverso_dell_altro_sopra_il_migliaio: Assert.True() Failure Expected: True Actual:   False
      test rosso      Saldo_vero_accetta_le_migliaia_con_la_virgola: Eton.Tests/CalcoliCarteTests.cs:505  Eton.Tests.CalcoliCarteTests.Saldo_vero_accetta_le_migliaia_con_la_virgola: Assert.True() Failure Expected: True Actual:   False
      test rosso      Le_migliaia_ambigue_dicono_come_scriverle: Eton.Tests/TestiTests.cs:132:49  error CS0117: 'EsitoImporto' does not contain a definition for 'MigliaiaAmbigue' [Eton.Tests]
      test rosso      Le_migliaia_senza_decimali_sono_ambigue: Eton.Tests/DenaroTests.cs:165:35  error CS0117: 'EsitoImporto' does not contain a definition for 'MigliaiaAmbigue' [Eton.Tests]
      test rosso      MesiSceglibili_arriva_al_mese_dell_ultima_spesa_segnata: Eton.Tests/CalcoliRegistroTests.cs:212:36  error CS1501: No overload for method 'MesiSceglibili' takes 3 arguments [Eton.Tests]
      test rosso      MesiSceglibili_senza_futuro_resta_com_era: Eton.Tests/CalcoliRegistroTests.cs:225:46  error CS1501: No overload for method 'MesiSceglibili' takes 3 arguments [Eton.Tests]
      test rosso      MesiSceglibili_ha_un_tetto_anche_in_avanti: Eton.Tests/CalcoliRegistroTests.cs:235:36  error CS1501: No overload for method 'MesiSceglibili' takes 3 arguments [Eton.Tests]
      test rosso      Il_giorno_del_saldo_iniziale_non_e_prima: Eton.Tests/CalcoliCarteTests.cs:519:34  error CS0117: 'CalcoliCarte' does not contain a definition for 'PrimaDelSaldoIniziale' [Eton.Tests]
      test rosso      Spiega_di_una_data_prima_dell_inizio_dice_che_il_saldo_non_si_tocca: Eton.Tests/SegnaSpesaTests.cs:224:23  error CS1501: No overload for method 'Spiega' takes 2 arguments [Eton.Tests]
      test rosso      SpiegaRate_dice_quali_rate_scalano_il_saldo: Eton.Tests/SegnaSpesaTests.cs:245:95  error CS0117: 'PagataCon' does not contain a definition for 'SpiegaRate' [Eton.Tests]
      test rosso      SuperaFondo_parla_solo_quando_l_importo_supera_quello_che_resta: Eton.Tests/SegnaSpesaTests.cs:258:31  error CS0117: 'PagataCon' does not contain a definition for 'SuperaFondo' [Eton.Tests]
      test rosso      NotaRiepilogo_dice_cosa_resta_fuori_dal_totale: Eton.Tests/TabellaSpeseTests.cs:103:34  error CS0117: 'TabellaSpese' does not contain a definition for 'NotaRiepilogo' [Eton.Tests]
      checker         VERDETTI: fondati 6 · infondati 0 · fuori scope 0 · non verificabili 0
                      ROSSO: confermati 13 · non confermati 0 · non verificabili 0
      checker         VERDETTI: risolti 10 · non risolti 0 · non verificabili 0   (sulle correzioni)

CONTRATTI: il mandato non ne fissa. Firme nuove o cambiate:
- `public static bool PrimaDelSaldoIniziale(Card carta, DateTime data)` — Services/CalcoliCarte.cs:138
- `public static IReadOnlyList<(int Anno, int Mese)> MesiSceglibili(DateTime oggi, int quanti = 24, DateTime? ultima = null)` — Services/CalcoliRegistro.cs:74
- `public static bool PagataDaFondo(Expense m)` — Services/CalcoliRegistro.cs:86
- `EsitoImporto.MigliaiaAmbigue` — Services/Denaro.cs:32
- `public async Task<DateTime?> UltimaDataAsync(Guid spazioId)` — Services/ExpenseRepository.cs:188
- `public static string? NotaRiepilogo(IEnumerable<RigaSpesa> righe)`, al posto di `QuantePreviste` — Services/TabellaSpese.cs:213
- `public static string Spiega(VoceCarta v, DateTime? data = null)` — Shared/SegnaSpesa.cs:137
- `public static string SpiegaRate(VoceCarta v, DateTime primaRata)` — Shared/SegnaSpesa.cs:149
- `public static string? SuperaFondo(VoceCarta v, decimal importo)` — Shared/SegnaSpesa.cs:155
- `[Parameter] public string? NomeAccessibile`, `[Parameter] public string? NomeAccessibileConferma` — Shared/ConfermaAzione.razor:65-66

ADJUDICA:
- conformity CF1: fondato → corretto — singolare e plurale scritti a mano invece di `Testi.Conteggio` — `parti.Add("di cui " + Testi.Conteggio(previste, "prevista", "previste"))` — verificato: risolto — Services/TabellaSpese.cs:224-225
- conformity CF2: fondato → corretto — regola «pagata da un fondo» scritta due volte, ora un predicato solo — `public static bool PagataDaFondo(Expense m) => m.FundId is not null && m.Kind != TipoMovimento.Entrata;` — verificato: risolto — Services/CalcoliRegistro.cs:86-89, Services/TabellaSpese.cs:221
- conformity CF3: fondato → corretto — condizione superflua nelle voci di «A rate» — `? voci.Where(v => v.Carta is { } c && CalcoliRicorrenti.CartaUsabile(c)).ToList()` — verificato: risolto — Shared/PannelloSpesa.razor:~340. La lista si ricalcola ancora a ogni lettura: sono poche voci, non vale una copia da tenere allineata
- conformity CF4: fondato → corretto — parole diverse da quelle del registro — `parti.Add("le spese pagate da un fondo non contano nel totale")` — verificato: risolto — Services/TabellaSpese.cs:227, Eton.Tests/TabellaSpeseTests.cs:111 e :118
- conformity CF5: fondato → corretto per il commento, fuori scope per note e collezioni (v. FUORI SCOPE) — `Pages/CollectionEdit.razor` non ha più la stessa condizione — verificato: risolto — Pages/SpesaEdit.razor:~210
- conformity CF6: fondato → corretto — calcolo dell'ultimo mese nel markup — `return CalcoliRegistro.MesiSceglibili(oggi, ultima: ultimaData > aSchermo ? ultimaData : aSchermo);` — verificato: risolto — Pages/Spese.razor (MesiDelPeriodo)
- backend-expert BE1: fondato → corretto — condizione a quattro clausole nel markup, ora `AvvisoFondo` — `return letto is null ? null : PagataCon.SuperaFondo(letto, importo);` — verificato: risolto — Shared/PannelloSpesa.razor (AvvisoFondo)
- backend-expert BE2: fondato → corretto — stesso punto di CF6 — verificato: risolto — Pages/Spese.razor
- backend-expert BE3: fondato → corretto — ternari in catena in `Spiega`, ora `return` in sequenza — `if (v.Fondo is not null)` — verificato: risolto — Shared/SegnaSpesa.cs:140-147
- backend-expert BE4: fondato → corretto — due espressioni regolari quasi uguali, ora una — `new(@"^[+-]?[1-9][0-9]{0,2}(\.[0-9]{3})+(,[0-9]{1,2})?\z")` — verificato: risolto — Services/Denaro.cs:51-52 e :92-96

Fuori conteggio, backend-expert ha notato che la lettura dei saldi dei fondi (`CarteRepository.LeggiDatiAsync`) scrive anche i passaggi ricorrenti dovuti. Ho aperto io il codice: due letture insieme non creano doppioni, perché la scrittura è un upsert su `rule_id,rule_period` che ignora i duplicati (Services/PassaggiRepository.cs:148-153, vincolo `card_transfers_rule_period_uq`). Home delle carte e Registro la chiamano già. Nessuna modifica.

FUORI SCOPE:
- E10: l'app non può sapere se una spesa ha spiccioli messi da parte. Il trasferimento non registra da quale spesa nasce (`Models/CardTransfer.cs` ha solo nota, regola e periodo). Serve una colonna nuova nel database, quindi una migration. La conferma di eliminazione resta com'era.
- «Non c'è niente da salvare» insieme a «Salvata.» resta in Pages/NoteEdit.razor:107, Pages/CollectionEdit.razor:249 e Pages/ItemEdit.razor:133: sono file della 44. La correzione è `avviso is null &&` nella condizione, come in Pages/SpesaEdit.razor.
- Nei pannelli fuori perimetro con un messaggio proprio (per esempio il saldo in Shared/PannelloCarta.razor), «1.234» può essere rifiutato senza la frase nuova. «1.234,56» lì si accetta già.

GATE: mcp__synapse__test root=G:\Sviluppo\Eton\.unita\45-spese-messaggi → test: 0 failed, 885 passed, 0 skipped (lanciato dopo le correzioni; 855 in partenza)

SCOSTAMENTI:
- E10 non fatto, come previsto dal mandato quando il legame non è registrato (v. FUORI SCOPE).
- Due file fuori perimetro: `Services/ExpenseRepository.cs`, perché serve leggere la data dell'ultimo movimento per E1; `Shared/ConfermaAzione.razor`, perché il pulsante «Togli» di E2 deve tenere il nome della categoria per chi usa un lettore. I due parametri nuovi sono facoltativi: gli altri usi non cambiano.
- I test nuovi sono stati scritti e lanciati in un giro a parte, prima del codice, e li ha lanciati questa sessione, perché gli implementer non compilano. I revisori hanno letto un diff solo per i tre brief.
- Nessuna domanda al capo.
- NON VERIFICABILE qui, da provare nel browser sul database locale (§7 al capo):
  - E1: una spesa e un'entrata al 15/01/2027 si raggiungono da «Periodo»; all'apertura il mese è quello di oggi; eliminata l'ultima spesa futura, il mese a schermo resta nell'elenco.
  - E2: Categorie a 360 e 390 con un nome di 40 caratteri, anche con la conferma «Sì, togli» aperta; a 1280 nome e pulsanti sulla stessa riga. È anche il dubbio di bug-hunter.
  - E3: data prima dell'inizio della carta, frase in pannello, modifica e dettaglio; stesso giorno dell'inizio, frase normale.
  - E4: piano a rate con una carta: prima rata con la carta e saldo sceso; passaggio fra «Una volta sola» con un fondo e «A rate»; «Segna senza carta».
  - E5: piede della tabella con spese da un fondo, previste e in arrivo, anche con righe selezionate.
  - E6: «1.234,56», «12.345,60» e «1.234» nel pannello, nella modifica, nel budget, nella tabella e nel saldo di una carta.
  - E7: salvata un'entrata, «Segna spesa» si apre su una spesa, con categoria di spesa.
  - E8: importo oltre il resto del fondo: l'avviso compare e «Salva» funziona; con la lettura dei saldi lenta o fallita l'avviso manca e «Salva» funziona lo stesso.
  - E9: «Esiste già…» sparisce scrivendo e quando l'elenco cambia; dopo «Salvata.» niente «Non c'è niente da salvare», in spesa e ricorrente.
  - Tastiera: giro di Tab e Maiusc+Tab in Categorie e nel pannello, in «Una volta sola» e «A rate».

DECISIONI DELL'UTENTE QUI: nessuna

DA RATIFICARE:
- Il Registro arriva all'ultimo mese con movimenti già segnati, non alle ricorrenti ancora in arrivo, e al massimo 24 mesi avanti. Raccomandazione: tenerlo; una data scritta male non deve creare un elenco di anni. Si annulla in `CalcoliRegistro.MesiSceglibili`.
- A rate si offrono solo le carte, non i fondi: il database non accetta un piano pagato da un fondo. Raccomandazione: tenerlo.
- «Quanto resta nel fondo» comprende anche i trasferimenti verso la sua carta, come il saldo mostrato in Carte e budget. Raccomandazione: tenerlo, così i due numeri coincidono.
- Chi sta scrivendo un'entrata e chiude il pannello, riaprendolo lo ritrova su «Spesa», con importo e descrizione ancora scritti. Raccomandazione: tenerlo, è ciò che chiede E7. Si annulla in `AllApertura` di Shared/PannelloSpesa.razor.

SEGNALAZIONI: nessuna

NOTE: cardtransfer-non-lega-gli-spiccioli-alla-251dd3cd (salvata solo su questo PC, quindi non è nel commit)

COMMIT: 69953b0
