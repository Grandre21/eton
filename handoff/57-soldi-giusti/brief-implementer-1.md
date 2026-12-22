# Brief 1 — solo test (giro rosso)

PROGETTO: nessuno (non c'è un CLAUDE.md di progetto). Convenzioni: nomi dei test in italiano con gli underscore, commenti in italiano, riga fino a circa 160 caratteri.

Scrivi SOLO test, in `Eton.Tests/`. Non toccare nessun file di produzione: le firme qui sotto non esistono ancora, e la suite DEVE non compilare o fallire.
Non lanciare build né test: li lancia la sessione. Nel `VERIFICA` scrivi «giro rosso alla sessione».

## Firme che il codice di produzione avrà (altri brief)

`Services/CalcoliCarte.cs`:
- `public static (decimal? Salvadanai, decimal? Investimenti) NelleSezioni(Guid cartaId, DatiCarte dati, DateTime data)` — quanto c'è nelle sezioni
  della carta non archiviate e non eliminate a fine giornata; null se la carta non ha sezioni di quel tipo. Salvadanai: somma dei saldi a fine
  giornata. Investimenti: per ognuno il valore segnato se `ValoreAl` è quel giorno o prima, altrimenti il versato (saldo a fine giornata).
- `public static decimal DifferenzaAllineamento(Guid cartaId, DatiCarte dati, DateTime data, decimal saldoVero, bool comprendeSezioni = false)` —
  con true toglie da `saldoVero` ciò che dà `NelleSezioni`, prima di confrontarlo col disponibile (il saldo della carta).
- `PassiAllineamento` (esiste): l'ordine cambia, le sezioni di una carta vengono PRIMA della carta.

`Shared/SegnaSpesa.cs`:
- `PagataCon.Corrente(string? aMano, string? daChiApre, IReadOnlyList<VoceCarta> voci, Card? dalBudget, Guid? ultimaUsata = null)` — ordine: a mano,
  chi apre, budget, ultima usata, principale. L'ultima usata vale solo se sta fra le voci ed è usabile (`CalcoliRicorrenti.CartaUsabile`).
- `PagataCon.Sceglibili(IReadOnlyList<VoceCarta> voci, FormaSpesa forma)` → `IReadOnlyList<VoceCarta>`: una volta sola = tutte; ricorrente e a rate = solo
  le voci con una carta usabile.
- `PagataCon.SpiegaRicorrente(VoceCarta v, DateTime prima)` → «Ogni volta conta nel suo mese e scala il saldo di «X».» oppure, con la prima data
  prima del saldo iniziale: «Ogni volta conta nel suo mese. Quelle con la data prima del 10/09/2026, il giorno da cui la carta tiene il conto, non toccano il saldo di «X»; le altre lo scalano.»
- `PagataCon.FondoLasciato(VoceCarta? prima, VoceCarta? ora, FormaSpesa forma = FormaSpesa.ARate)` — con `Ricorrente` la frase comincia con
  «Una spesa ricorrente si paga solo con una carta, non con un fondo: al posto di …»; il resto è uguale a quella di oggi.
- `EsitoSegna.Singola(Guid, Expense, string? pagataCon = null)`, `EsitoSegna.Piano(Guid, decimal, int, string? pagataCon = null)`,
  `EsitoSegna.Ricorrente(Guid, string, DatiRegola, string? pagataCon = null)`. Con il nome: «Pane · 3,50 € con Satispay»;
  «3 rate da 33,33 €, l'ultima da 33,34 €, con Revolut»; «Affitto, ogni mese, il 5, con Revolut». Senza nome, il testo di oggi.

`Services/UltimaCarta.cs`, classe `UltimaCarta`, due metodi puri statici sul testo che sta in localStorage:
- `public static string Registra(string? archivio, string utenteId, Guid spazio, Guid carta)` → il testo nuovo; tiene le carte degli altri spazi dello
  stesso utente, scarta tutto se l'archivio è di un altro utente o illeggibile.
- `public static Guid? Cerca(string? archivio, string utenteId, Guid spazio)` → la carta, o null (altro utente, altro spazio, testo vuoto o rovinato).

## Test da scrivere

In `Eton.Tests/CalcoliCarteTests.cs` (helper `Carta`, `Dati`, `Trasferimento`, `Spesa` in testa; modelli a r. 480-545):
- TEST NUOVO: `Con_la_cifra_della_banca_che_comprende_i_salvadanai_non_c_e_niente_da_correggere` — disponibile 100, salvadanaio 50, banca 150 comprensiva → 0.
- TEST NUOVO: `Una_cifra_comprensiva_piu_bassa_toglie_solo_la_differenza_vera` — banca 130 comprensiva → −20.
- TEST NUOVO: `Una_cifra_non_comprensiva_si_confronta_col_solo_disponibile` — banca 130 non comprensiva → +30.
- TEST NUOVO: `NelleSezioni_conta_salvadanai_e_valore_degli_investimenti_a_quella_data` — un salvadanaio con un trasferimento dalla madre dopo la data
  scelta (non conta), un investimento col valore segnato entro la data (conta il valore), uno col valore segnato dopo la data (conta il versato).
- TEST NUOVO: `NelleSezioni_ignora_archiviate_eliminate_e_altre_carte` — e dà (null, null) per una carta senza sezioni.
- TEST NUOVO: `Dopo_aver_allineato_il_salvadanaio_la_carta_toglie_il_saldo_nuovo` — disponibile 100, salvadanaio 50 portato a 60 con
  `TrasferimentoDiAllineamento`, poi banca 160 comprensiva → 0 e, applicando invece banca 150, −10.
- TEST NUOVO: `PassiAllineamento_sezioni_poi_carta_senza_fondi_ne_archiviate` — è il test di r. 839 rinominato, con l'ordine nuovo:
  Salvadanaio, Titoli, Madre. Aggiungi una seconda carta con un suo salvadanaio, per provare che ogni carta ha le sue sezioni subito prima.

In `Eton.Tests/SegnaSpesaTests.cs` (helper nella classe `PagataConTests`):
- TEST NUOVO: `L_ultima_carta_usata_vince_sulla_principale_ma_non_sul_budget_ne_su_chi_apre`
- TEST NUOVO: `Una_scelta_a_mano_vince_sull_ultima_usata` — «Nessuna» compresa.
- TEST NUOVO: `Un_ultima_usata_sparita_archiviata_o_collegata_a_un_fondo_si_ignora` — in tutti e tre i casi si propone la principale.
- TEST NUOVO: `Per_una_ricorrente_e_a_rate_si_scelgono_solo_carte_usabili` — e una volta sola le dà tutte.
- TEST NUOVO: `SpiegaRicorrente_dice_quali_volte_scalano_il_saldo` — modello: `SpiegaRate_dice_quali_rate_scalano_il_saldo`.
- TEST NUOVO: `Passando_a_ricorrente_il_fondo_lasciato_si_dice` — modello: `Passando_a_rate_il_fondo_lasciato_si_dice_con_la_carta_scelta`.
- TEST NUOVO: `L_esito_nomina_la_carta` — singola, piano, ricorrente e spiccioli («Pane · 3,10 € con Revolut e 0,90 € di spiccioli in Investimenti»).
I test esistenti sugli esiti e su `Corrente` restano come sono: provano che senza nome e senza ultima usata non cambia niente.

In un file nuovo `Eton.Tests/UltimaCartaTests.cs` (forma: `Eton.Tests/AllineatoreProfiloTests.cs`):
- TEST NUOVO: `La_carta_ricordata_si_ritrova_per_il_suo_spazio` — due spazi, due carte; registrare di nuovo uno spazio sostituisce solo la sua.
- TEST NUOVO: `Il_ricordo_di_una_persona_non_passa_a_un_altra` — Cerca con un altro utente → null; Registra con un altro utente non tiene le carte del primo.
- TEST NUOVO: `Un_archivio_vuoto_o_rovinato_non_da_niente` — null, "", testo a caso, righe a metà; nessuna eccezione, e Registra ci scrive sopra.

Budget di complessità: nessun helper nuovo salvo uno privato se serve a tre test o più. Usa l'importo atteso scritto a mano, mai ricalcolato con la formula di produzione.
