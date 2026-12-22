UNITÀ: 46 — ESITO: FATTO

Il codice di F1-F4, F6-F8, G1, G5 e G6 è scritto e revisionato, con i test verdi. Ciò che si vede sullo schermo non è stato provato:
il §7 è del capo (elenco in SCOSTAMENTI). **L'unione con main ha due conflitti già individuati: la soluzione è in SCOSTAMENTI.**

TOCCATI:
- Eton.Tests/CalcoliCarteTests.cs → +145/−0
- Eton.Tests/CalcoliPassaggiTests.cs → +39/−0
- Eton.Tests/PassaggiRepositoryTests.cs → +124/−0 (nuovo)
- Eton.Tests/PrimiPassiTests.cs → +16/−1
- Pages/Budget.razor → +1/−0
- Services/CalcoliCarte.cs → +62/−13
- Services/CalcoliPassaggi.cs → +6/−0
- Services/PassaggiRepository.cs → +42/−23
- Services/PrimiPassi.cs → +10/−2
- Shared/ConfermaAzione.razor → +3/−1
- Shared/PannelloCarta.razor → +22/−1
- Shared/PannelloPassaggio.razor → +1/−1
- Shared/PannelloPrimiPassi.razor → +6/−0
- Shared/PannelloTrasferimento.razor → +9/−0
- Shared/PannelloValore.razor → +4/−0
- Shared/SchedaCarta.razor → +2/−2
- wwwroot/css/app.css → +9/−3
- wwwroot/js/pannelli.js → +23/−0

REVIEW:

    review: unità 46 (diff cumulativo dei brief)
      bug-hunter      RILIEVI: 0
                      NON VERIFICABILE — per live-testing/ui-critic: F4 e G6 su 390×844 e 360×740. Serve controllare che `scrollIntoView({block:"nearest"})` lasci i due pulsanti sopra la barra in basso, e che l'etichetta del campo raggiunto a ritroso non finisca sotto un'eventuale testata fissa (non c'è `scroll-padding-top` su `html`).
      conformity      RILIEVI: 1
                      NON VERIFICABILE — per live-testing/ui-critic: bordo del fuoco a tutta larghezza, che dipende dal margine negativo e dal padding laterale di `.pannello-corpo`, anche per `PannelloSpesa`. Resa del blocco `.avvertenza` nei due pannelli a 360px. Scorrimento di `scrollIntoView` con la barra in basso nei pannelli.
      threat-hunter   RILIEVI: 0
      backend-expert  RILIEVI: 4
      test rosso      Un_trasferimento_prima_dell_inizio_si_vede_nei_movimenti_ma_non_cambia_il_saldo: CalcoliCarteTests.cs(112,66): error CS1061: 'MovimentoCarta' does not contain a definition for 'FuoriSaldo'
      test rosso      Un_trasferimento_prima_dell_inizio_di_una_carta_con_fondo_non_e_fuori_dal_saldo: CalcoliCarteTests.cs(126,32): error CS1061: 'MovimentoCarta' does not contain a definition for 'FuoriSaldo'
      test rosso      I_totali_per_persona_non_contano_cio_che_e_fuori_dal_saldo: build: FAILED — 40 errors, 6 warnings — 12.3s (nessuna riga propria: vedi SCOSTAMENTI)
      test rosso      Avviso_prima_dell_inizio_dice_quale_saldo_non_cambia: CalcoliCarteTests.cs(937,71): error CS0117: 'CalcoliCarte' does not contain a definition for 'AvvisoPrimaDellInizio'
      test rosso      Avviso_prima_dell_inizio_non_riguarda_una_carta_con_fondo: CalcoliCarteTests.cs(957,34): error CS0117: 'CalcoliCarte' does not contain a definition for 'AvvisoPrimaDellInizio'
      test rosso      Avviso_valore_piu_vecchio_dice_quale_valore_si_perde: CalcoliCarteTests.cs(970,26): error CS0117: 'CalcoliCarte' does not contain a definition for 'AvvisoValorePiuVecchio'
      test rosso      Nome_gia_usato_a_parte_maiuscole_e_spazi: CalcoliCarteTests.cs(997,34): error CS0117: 'CalcoliCarte' does not contain a definition for 'NomeGiaUsato'
      test rosso      Stessa_regola_ignora_versione_e_periodo_generato_ma_non_il_contenuto: CalcoliPassaggiTests.cs(621,37): error CS0117: 'CalcoliPassaggi' does not contain a definition for 'StessaRegola'
      test rosso      Una_regola_avanzata_solo_dal_generatore_si_salva_al_primo_colpo: PassaggiRepositoryTests.cs(26,46): error CS0117: 'PassaggiRepository' does not contain a definition for 'SalvaSopraIlGeneratore'
      test rosso      Una_regola_scritta_subito_non_si_rilegge: PassaggiRepositoryTests.cs(26,46): error CS0117: 'PassaggiRepository' does not contain a definition for 'SalvaSopraIlGeneratore'
      test rosso      Una_regola_cambiata_da_qualcun_altro_resta_un_conflitto: PassaggiRepositoryTests.cs(26,46): error CS0117: 'PassaggiRepository' does not contain a definition for 'SalvaSopraIlGeneratore'
      test rosso      Una_regola_che_cambia_ancora_durante_il_secondo_tentativo_e_un_conflitto_senza_un_terzo: PassaggiRepositoryTests.cs(26,46): error CS0117: 'PassaggiRepository' does not contain a definition for 'SalvaSopraIlGeneratore'
      test rosso      Una_regola_senza_permesso_resta_rifiutata: PassaggiRepositoryTests.cs(26,46): error CS0117: 'PassaggiRepository' does not contain a definition for 'SalvaSopraIlGeneratore'
      test rosso      Una_regola_sparita_resta_sparita: PassaggiRepositoryTests.cs(26,46): error CS0117: 'PassaggiRepository' does not contain a definition for 'SalvaSopraIlGeneratore'
      test rosso      Il_riepilogo_distingue_entrate_e_uscite: build: FAILED — 40 errors, 6 warnings — 12.3s (nessuna riga propria: vedi SCOSTAMENTI)
      checker         VERDETTI: fondati 1 (CO1) · infondati 0 · fuori scope 0 · non verificabili 0
                      ROSSO: confermati 15 · non confermati 0 · non verificabili 0

Il `checker` ha istruito nello stesso lancio anche le correzioni: `FIX: risolti 5 (CO1, BE1, BE2, BE3, BE4) · non risolti 0 · non verificabili 0`.

CONTRATTI: nessuno nel mandato. Firme nuove o cambiate:
- `public bool FuoriSaldo { get; init; }` su `MovimentoCarta` — Services/CalcoliCarte.cs:25
- `public static bool PrimaDelSaldoIniziale(Card carta, DateTime data) => data.Date < carta.OpeningBalanceOn.Date;` — Services/CalcoliCarte.cs:142 (identica a main)
- `public static string? AvvisoPrimaDellInizio(VoceCarta? da, VoceCarta? verso, DateTime data)` — Services/CalcoliCarte.cs:369
- `public static string? AvvisoValorePiuVecchio(Card carta, DateTime data)` — Services/CalcoliCarte.cs:385
- `public static bool NomeGiaUsato(string nome, Guid? autore, Guid? esclusa, IReadOnlyList<Card> carte)` — Services/CalcoliCarte.cs:394
- `public static bool StessaRegola(CardTransferRule a, CardTransferRule b)` — Services/CalcoliPassaggi.cs:153
- `public async Task<RisultatoSalvataggio<CardTransferRule>> SalvaAsync(CardTransferRule letta, DatiPassaggio dati)` — Services/PassaggiRepository.cs:64
- `[Parameter] public string EtichettaAnnulla { get; set; } = "Annulla";` — Shared/ConfermaAzione.razor:64
- `[Parameter] public IReadOnlyList<Card> CarteDelloSpazio { get; set; } = [];` e `[Parameter] public Guid? MioId { get; set; }` — Shared/PannelloCarta.razor:182 e 185

ADJUDICA:
- conformity CO1: fondato → corretto — il confronto col saldo iniziale era scritto a mano, main ha già l'helper — `public static bool PrimaDelSaldoIniziale(Card carta, DateTime data) => data.Date < carta.OpeningBalanceOn.Date;` — verificato: risolto — Services/CalcoliCarte.cs:142
- backend-expert BE1: fondato → corretto — un ciclo senza uscita per due soli tentativi — `var esito = await Prova(letta.Version);` — verificato: risolto — Services/PassaggiRepository.cs:95-98
- backend-expert BE2: fondato → corretto — soglia e ordinamento scritti due volte — `=> MovimentiDi(voce.Carta, voce.Fondo, dati, conFuoriSaldo: true);` — verificato: risolto — Services/CalcoliCarte.cs:331
- backend-expert BE3: fondato → corretto — l'autore della carta era deciso in due punti — `private Guid? Autore => Carta is null ? MioId : corrente?.CreatedBy;` — verificato: risolto — Shared/PannelloCarta.razor:231-237
- backend-expert BE4: fondato → corretto — condizione sempre vera — `const alto = corpo && blocco.offsetHeight > corpo.clientHeight;` — verificato: risolto — wwwroot/js/pannelli.js:84

Nessun infondato da riverificare a campione. Il codice che tocca dati e concorrenza (`SalvaSopraIlGeneratore`, `MovimentiDi`) l'ho riletto io dopo le correzioni: regge.

FUORI SCOPE:
- L'audit NuGet segnala una vulnerabilità nota di gravità alta in `Microsoft.Extensions.Validation` 10.0.10 (Eton.csproj ed Eton.Tests.csproj). Non è di questa unità: aggiornare è una dipendenza e lo decide l'utente. Build e test passano; `mcp__synapse__diagnostics` diventa poco affidabile.
- Una carta archiviata mostra solo gli ultimi 3 movimenti: un trasferimento vecchio può non comparire finché non la si riattiva. Su una carta attiva con più di 3 movimenti sta sotto «Altro» → «Vedi tutti i movimenti».

GATE: mcp__synapse__test root=G:\Sviluppo\Eton\.unita\46-carte-ultimi-errori → test: 0 failed, 870 passed, 0 skipped (dopo le correzioni, sul codice committato; ramo non ancora unito a main)

SCOSTAMENTI:
1. **Unione con main: due conflitti.** Il ramo parte da bbd4517 e main ha già la 44 e la 45. Provato con `git merge-tree` su main 2b615a1, senza unire. Soluzione:
   - `Services/CalcoliCarte.cs`, ciclo dei trasferimenti di `MovimentiDi`: tenere la riga della 46, `foreach (var t in dati.Trasferimenti)`. Con quella di main i trasferimenti prima dell'inizio non compaiono più nello storico (F1); il test `Un_trasferimento_prima_dell_inizio_si_vede_nei_movimenti_ma_non_cambia_il_saldo` se ne accorge.
   - `Shared/ConfermaAzione.razor`, parametri: tenerli tutti e tre (`EtichettaAnnulla`, `NomeAccessibile`, `NomeAccessibileConferma`). Pulsanti: «Sì» dalla riga di main con `aria-label="@NomeAccessibileConferma"`, l'altro dalla riga della 46 con `@EtichettaAnnulla`.
   - Dopo l'unione vanno rilanciati i test: la somma con la 44 e la 45 non è stata provata.
2. **§7 al capo, come da mandato.** `live-testing` e `ui-critic` non lanciati qui. Da provare nel browser, sul database locale:
   - NON VERIFICABILE — F1: avviso sotto la data prima di salvare (una carta, due carte, letto anche dal lettore di schermo); trasferimento salvato e uno già esistente visibili nello storico con «prima dell'inizio, non cambia il saldo», e annullabili.
   - NON VERIFICABILE — F2: creare un passaggio automatico con partenza oggi e modificarlo subito, al primo colpo; con due sessioni aperte il conflitto vero compare ancora.
   - NON VERIFICABILE — F3: data più vecchia in «Aggiorna il valore»: avviso col valore che si perde, «Salva» attivo.
   - NON VERIFICABILE — F4: Profilo a 390×844 e 360×740, i due pulsanti di «Elimina l'account» in vista sopra la barra. Fermarsi all'apertura della conferma.
   - NON VERIFICABILE — F6: nome già usato creando, rinominando e nei Primi passi; carte già uguali modificabili nel resto; secondo tentativo dopo un errore sulla carta principale.
   - NON VERIFICABILE — F7 «No, lascialo» e F8 «Esce: … · Entra: …».
   - NON VERIFICABILE — G1: prima riga intera in «Aggiorna il valore», «Allinea saldo», «Allinea tutto» (in ogni suo stato).
   - NON VERIFICABILE — G5: bordo del fuoco intero ai lati negli otto pannelli, `PannelloSpesa` compreso, con la larghezza dei campi invariata.
   - NON VERIFICABILE — G6: Tab e Maiusc+Tab con l'etichetta in vista; un clic o un tocco su un campo mezzo nascosto non va perso; Esc, giro del fuoco, pannello riaperto dopo uno scorrimento, pagina dietro ferma.
3. Due test rossi senza una riga d'errore propria, perché il progetto di test non compilava. `Il_riepilogo_distingue_entrate_e_uscite` sarebbe fallito comunque (dal codice di prima, secondo il `checker`). `I_totali_per_persona_non_contano_cio_che_e_fuori_dal_saldo` invece sul codice di prima, compilato, sarebbe passato: protegge dalla regressione che il nuovo elenco dei movimenti avrebbe potuto introdurre.
4. Il file `Shared/PannelloSpesa.razor` non è toccato, ma le regole di `.pannello-corpo` e `pannelli.js` valgono anche per lui (G5 chiede tutti gli otto pannelli).
5. Nessuna domanda al capo, nessun lavoro nuovo arrivato, nessun file fuori perimetro.

DECISIONI DELL'UTENTE QUI: nessuna

DA RATIFICARE:
- Il nome doppio si rifiuta anche per salvadanai e investimenti, non solo per le carte di pagamento. Raccomandazione: tenerlo, perché nelle tendine compaiono col solo nome. Si annulla escludendo le sezioni in `NomeGiaUsato`.
- Gli accenti contano: «Papà» e «Papa» sono due nomi diversi. Raccomandazione: tenerlo.
- Nella conferma per annullare un trasferimento il pulsante che lascia tutto com'è dice «No, lascialo». Raccomandazione: tenerlo; si cambia in una riga di `SchedaCarta.razor`.

SEGNALAZIONI: nessuna
NOTE: stessaregola-confronta-solo-i-campi-modi-d1d311bd (resta solo su questo PC, non entra nel commit)
COMMIT: 3b61bc1
