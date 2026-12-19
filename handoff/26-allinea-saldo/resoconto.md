UNITÀ: 26 — ESITO: PARZIALE
TOCCATI:
  .synapse/memory/pitfall/allinea-saldo-bloccato-prima-di-openingb-9cd7356f.md → +12/−0
  Eton.Tests/CalcoliCarteTests.cs → +117/−0
  Eton.Tests/CalcoliPassaggiTests.cs → +16/−0
  Models/CardTransfer.cs → +4/−3
  Pages/Budget.razor → +17/−5
  Services/CalcoliCarte.cs → +57/−0
  Services/CarteRepository.cs → +11/−0
  Shared/PannelloAllineamento.razor → +225/−0 (nuovo)
  Shared/PannelloAllineamento.razor.css → +20/−0 (nuovo)
  Shared/SchedaCarta.razor → +16/−4
  docs/sql/2026-12-19_allinea-saldo_in_produzione-supabase.sql → +137/−0 (nuovo)
  handoff/26-allinea-saldo/brief-implementer-1.md, -2.md, -3.md → +52, +73, +26 (nuovi)
  handoff/26-allinea-saldo/verifica-allinea-saldo.sql → +281/−0 (nuovo)
  supabase/migrations/20261219300000_allinea_saldo.sql → +135/−0 (nuovo)
REVIEW:
  review: 1 — database (migration, copia per la produzione, script di verifica)
    bug-hunter      RILIEVI: 0
    conformity      RILIEVI: 0
    threat-hunter   RILIEVI: 0
    backend-expert  RILIEVI: 3
    checker         nessuna istruttoria (sul brief 1; la correzione BE1-2 è nel tracciato del brief 3)
  review: 2 — app (modello, calcoli, pannello, scheda, Budget, test)
    bug-hunter      RILIEVI: 1
    conformity      RILIEVI: 1
                    NON VERIFICABILE — per live-testing/ui-critic: la resa del riepilogo (righe da 44px, etichetta a sinistra e cifra a destra) e il verde della differenza, dopo la correzione.
    threat-hunter   RILIEVI: 0
    backend-expert  RILIEVI: 4
                    NON VERIFICABILE — per live-testing/ui-critic: (1) il verde della differenza positiva; (2) class="verde" sull'intero <dd>; (3) la riga «Differenza» senza a capo a 320px.
    test rosso      CalcoliCarteTests.Allineamento_con_saldo_vero_piu_alto_entra_da_fuori: Eton.Tests/CalcoliCarteTests.cs:373:39 error CS0117: 'CalcoliCarte' does not contain a definition for 'DifferenzaAllineamento'
    test rosso      CalcoliCarteTests.Allineamento_con_saldo_vero_piu_basso_esce_verso_fuori: Eton.Tests/CalcoliCarteTests.cs:391:39 error CS0117: 'CalcoliCarte' does not contain a definition for 'DifferenzaAllineamento'
    test rosso      CalcoliCarteTests.Allineamento_con_saldo_uguale_non_ha_differenza: Eton.Tests/CalcoliCarteTests.cs:411:39 error CS0117: 'CalcoliCarte' does not contain a definition for 'DifferenzaAllineamento'
    test rosso      CalcoliCarteTests.Allineamento_a_una_data_passata_da_il_saldo_giusto_a_quella_data_e_lascia_le_altre_carte: Eton.Tests/CalcoliCarteTests.cs:426:39 error CS0117: 'CalcoliCarte' does not contain a definition for 'DifferenzaAllineamento'
    test rosso      CalcoliCarteTests.Allineamento_bloccato_su_carta_fondo_archiviata_o_prima_del_saldo_iniziale: Eton.Tests/CalcoliCarteTests.cs:447:37 error CS0117: 'CalcoliCarte' does not contain a definition for 'MotivoAllineamentoBloccato'
    test rosso      CalcoliCarteTests.Saldo_vero_accetta_il_meno_e_lo_zero: Eton.Tests/CalcoliCarteTests.cs:457:34 error CS0117: 'CalcoliCarte' does not contain a definition for 'ProvaSaldo'
    test rosso      CalcoliPassaggiTests.Il_rabbocco_conta_un_trasferimento_verso_fuori_della_carta_di_arrivo: Eton.Tests/CalcoliPassaggiTests.cs:97:82 error CS0037: Cannot convert null to 'Guid' because it is a non-nullable value type
    checker         VERDETTI: fondati 2 · infondati 0 · fuori scope 0 · non verificabili 0
                    ROSSO: confermati 7 · non confermati 0 · non verificabili 0
  review: 3 — correzioni
    test rosso      CalcoliCarteTests.Saldo_vero_rifiuta_un_doppio_segno_con_spazio: Eton.Tests/CalcoliCarteTests.cs:478 Assert.False() Failure Expected: False Actual: True
    checker         VERDETTI: risolti 6 · non risolti 0 · non verificabili 0
                    ROSSO: confermati 1 · non confermati 0 · non verificabili 0
CONTRATTI: nessun contratto con altre unità nel mandato. Firme nuove (Services/CalcoliCarte.cs): SaldoAFineDi(Guid cartaId, DatiCarte dati, DateTime data), DifferenzaAllineamento(Guid cartaId, DatiCarte dati, DateTime data, decimal saldoVero), MotivoAllineamentoBloccato(Card carta, DateTime data), TrasferimentoDiAllineamento(Guid spazioId, Guid cartaId, decimal differenza, DateTime data, string? nota, Guid? autore), ProvaSaldo(string? testo, out decimal saldo); Services/CarteRepository.cs:161 AllineaAsync(Guid spazioId, Guid autore, Guid cartaId, decimal differenza, DateTime data, string? nota); Models/CardTransfer.cs ToCardId: Guid? (null = verso fuori). Per l'unità 27: un allineamento è un card_transfers con from_card_id o to_card_id null e nota «Allineamento» (modificabile), non si può fare su una carta-fondo.
ADJUDICA:
- backend-expert BE1: infondato — il vincolo card_transfers_almeno_una_carta è ridondante con card_transfers_carte_diverse, ma lo chiede il mandato e dà il motivo col nome; resta, col commento, e le prove 06 e 34 accettano i due nomi — supabase/migrations/20261219300000_allinea_saldo.sql:42-45
- backend-expert BE2: fondato → corretto — doppia lettura della carta di partenza in check_card_transfer — `select c.fund_id into v_fondo`
  verificato: risolto — supabase/migrations/20261219300000_allinea_saldo.sql:81-92
- backend-expert BE3: fuori scope — TIPO progetto: scheletro ripetuto negli script di verifica (85 blocchi in quattro script); va all'utente come decisione per i prossimi
- bug-hunter BH1: fondato → corretto — ProvaSaldo accettava «- -3» come 0 e «- +3» come −3
  verificato: risolto — Services/CalcoliCarte.cs:138-139
- conformity CF1: fondato → corretto — la regola scoped `.allineamento dd` batteva `.verde`: un'entrata restava bianca
  verificato: risolto — Shared/PannelloAllineamento.razor.css:20
- backend-expert BE4: fondato → corretto — stato derivato del pannello in quattro proprietà a catena, saldo ricalcolato più volte a ogni tasto
  verificato: risolto — Shared/PannelloAllineamento.razor:130-135
- backend-expert BE5: fuori scope — TIPO progetto: il guscio del pannello è copiato per la quarta volta (151 righe su 222 uguali a PannelloTrasferimento); un componente comune va all'utente
- backend-expert BE6: fondato → corretto — TransferredOn assegnato due volte in AllineaAsync
  verificato: risolto — Services/CarteRepository.cs:161
- backend-expert BE7: fondato → corretto — ternario annidato in TestoMovimento
  verificato: risolto — Shared/SchedaCarta.razor:195
  (Riverificato da me a campione l'unico infondato, BE1: `null is distinct from null` è falso, quindi la coppia (null, null) la rifiuta già carte_diverse; il vincolo resta per il mandato.)
FUORI SCOPE: BE3 e BE5, decisioni di progetto per l'utente (vedi ADJUDICA).
GATE: mcp__synapse__test → test: 0 failed, 691 passed, 0 skipped — 4.8s — root: G:/Sviluppo/Eton (683 + 8 nuovi)
SCOSTAMENTI:
- 2026-12-19 il coordinatore (local_60dd27d5…, «ETON COORD 01») ha scritto: «Docker si è chiuso di nuovo con l'errore «dockerInference», ed è uscito il popup all'utente. Non riavviarlo e non lanciare prove sul Supabase locale finché non ti scrivo che è sistemato.» La sessione aveva lanciato `docker desktop start` prima del messaggio. Da allora nessun comando docker dalla sessione; un revisore (bug-hunter del brief 1) ha lanciato `docker ps`, sola lettura, fallito perché il motore era spento.
- Domanda al capo (2026-12-19, dopo il commit 68d8fe3): via libera su Docker per le prove sul Supabase locale. Risposta del capo, stesso giorno: «Docker non è sistemato. Ogni avvio lascia file che l'avvio dopo non riesce a cancellare, e ora si blocca anche su un secondo file. Non accenderlo. Chiudi l'unità senza le prove sul Supabase locale. Nel resoconto metti la migration e lo script di verifica come GATE non eseguiti, in SCOSTAMENTI con il comando esatto da lanciare, così li eseguo io quando Docker torna a funzionare. L'esito resta PARZIALE solo per quella parte.» (orari esatti non disponibili nella sessione: entrambi nel pomeriggio del 2026-12-19, il timer di 30 minuti era ancora in corso alla risposta).
- GATE NON ESEGUITI (motivo dell'esito PARZIALE), da lanciare quando Docker funziona, dalla radice G:\Sviluppo\Eton, in quest'ordine:
  1. docker exec -i supabase_db_Eton psql -U postgres -d postgres -v ON_ERROR_STOP=1 -f - < G:/Sviluppo/Eton/supabase/migrations/20261219300000_allinea_saldo.sql   → atteso EXIT=0
  2. lo stesso comando una seconda volta → atteso EXIT=0 (idempotenza)
  3. docker exec -i supabase_db_Eton psql -U postgres -d postgres -v ON_ERROR_STOP=1 -f - < G:/Sviluppo/Eton/handoff/26-allinea-saldo/verifica-allinea-saldo.sql 2>&1 | grep -cE '\| ok$'   → atteso il numero di righe dell'elenco controllo|esito, cioè tutte «ok» (prove 01-11, 30-34 e i quattro controlli finali); ogni riga «KO» va letta per intero togliendo il grep.
  Prerequisito: il database locale ha già le migration fino a 20261219200000_carta_ricorrenti.sql (lo controlla il blocco iniziale della migration). Solo dopo questi tre passi verdi va consegnato all'utente lo script di produzione docs/sql/2026-12-19_allinea-saldo_in_produzione-supabase.sql (dopo 2026-12-19_carta-ricorrenti, PRIMA di pubblicare l'app nuova: l'app già pubblicata legge to_card_id come sempre presente). Già verificato senza Docker: la copia per la produzione è identica alla migration dopo le due righe di testa (diff → IDENTICHE, lanciato dal checker).
- §7 non fatto, come dice il mandato (l'app locale punta alla produzione). NON VERIFICABILE, da provare: (1) nella scheda di una carta normale e di una sezione compare «Allinea saldo» dopo «Trasferisci»; non compare su un fondo né su una carta archiviata; (2) il pannello si apre col fuoco sul primo campo, Escape lo chiude e il fuoco torna al pulsante; (3) scritto un saldo vero mostra «In Eton a fine giornata» e «Differenza» con «+X € · entra da fuori» (cifra verde) o «−X € · esce verso fuori»; con saldo uguale «Il saldo è già giusto» e «Salva» spento; (4) data prima del saldo iniziale → messaggio sotto la data e «Salva» spento; (5) salvato, nella scheda compare «Da fuori · Allineamento» o «Verso fuori · Allineamento» e il saldo è quello scritto; il mese e i budget non cambiano; (6) la riga «Differenza» va a capo a 320px; (7) tastiera: Tab e Maiusc+Tab nel pannello.
- Fuori dal PERIMETRO: `.synapse/memory/pitfall/allinea-saldo-bloccato-prima-di-openingb-9cd7356f.md`, la nota di memoria del §8, e `Eton.Tests/CalcoliPassaggiTests.cs` è nel perimetro come «test in Eton.Tests/».
DECISIONI DELL'UTENTE QUI: nessuna
DA RATIFICARE:
- Testi e posto: pulsante «Allinea saldo» nella scheda, subito dopo «Trasferisci», solo per carte e sezioni senza fondo e non archiviate; pannello «Allinea saldo» con «Saldo vero», «Data» (al massimo oggi), riepilogo «In Eton a fine giornata» / «Differenza», nota precompilata «Allineamento». Raccomandazione: tenere.
- Il saldo vero si confronta col saldo di Eton alla FINE del giorno scelto (i movimenti di quel giorno sono già contati), come lo mostra la banca la sera. Raccomandazione: tenere.
- La data non può essere prima del saldo iniziale della carta: lì l'allineamento non conterebbe. Raccomandazione: tenere.
- Il divieto sulla carta-fondo vale solo per l'uscita verso fuori: il «da fuori» verso una carta-fondo resta permesso come oggi (Trasferisci dal fondo). Raccomandazione: tenere; se serve, l'unità 27 decide per Satispay e Hype.
- «Verso fuori» si crea solo con «Allinea saldo»: «Trasferisci» non offre «Verso fuori». Raccomandazione: tenere finché non serve un prelievo esplicito.
- Il campo «Saldo vero» usa il tastierino decimale, che su alcuni telefoni non ha il meno: un saldo negativo si scrive solo con la tastiera che lo ha. Raccomandazione: tenere (saldi negativi rari).
SEGNALAZIONI: nessuna
NOTE: allinea-saldo-bloccato-prima-di-openingb-9cd7356f
COMMIT: 68d8fe3
