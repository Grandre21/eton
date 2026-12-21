UNITÀ: 33 — ESITO: FATTO

TOCCATI:
- `Eton.Tests/SegnaSpesaTests.cs` → +95/−0
- `Eton.Tests/SegnaVeloceTests.cs` → +83/−0 (nuovo)
- `Pages/RicorrenteEdit.razor` → +3/−3 (fuori perimetro)
- `Pages/SpesaEdit.razor` → +28/−17
- `Services/ExpenseRepository.cs` → +17/−0 (fuori perimetro)
- `Services/SegnaVeloce.cs` → +37/−0 (nuovo)
- `Shared/DettaglioSpesa.razor` → +1/−1 (fuori perimetro)
- `Shared/PannelloSpesa.razor` → +130/−43
- `Shared/SegnaSpesa.cs` → +24/−0

REVIEW:

    review: brief 1 (soli test) e brief 2 — segnare una spesa con meno tocchi (un diff solo, revisionato insieme)
      bug-hunter      RILIEVI: 1
      conformity      RILIEVI: 0
      threat-hunter   RILIEVI: 0
      backend-expert  RILIEVI: 5
      test rosso      La_scelta_a_mano_vince_su_tutto: SegnaSpesaTests.cs(219,23): error CS0117: 'PagataCon' does not contain a definition for 'Corrente'
      test rosso      Chi_apre_il_pannello_vince_su_budget_e_principale: SegnaSpesaTests.cs(232,70): error CS0117: 'PagataCon' does not contain a definition for 'Corrente'
      test rosso      La_carta_del_budget_vince_sulla_principale: SegnaSpesaTests.cs(243,67): error CS0117: 'PagataCon' does not contain a definition for 'Corrente'
      test rosso      Senza_altro_si_propone_la_principale: SegnaSpesaTests.cs(252,71): error CS0117: 'PagataCon' does not contain a definition for 'Corrente'
      test rosso      Senza_principale_non_si_propone_niente: SegnaSpesaTests.cs(260,51): error CS0117: 'PagataCon' does not contain a definition for 'Corrente'
      test rosso      Una_scelta_che_non_c_e_piu_passa_al_gradino_dopo: SegnaSpesaTests.cs(273,23): error CS0117: 'PagataCon' does not contain a definition for 'Corrente'
      test rosso      Una_principale_collegata_a_un_fondo_non_si_propone: SegnaSpesaTests.cs(285,51): error CS0117: 'PagataCon' does not contain a definition for 'Corrente'
      test rosso      Una_carta_collegata_a_un_fondo_si_sceglie_come_il_fondo: SegnaSpesaTests.cs(295,66): error CS0117: 'PagataCon' does not contain a definition for 'Corrente'
      test rosso      Una_descrizione_vuota_diventa_la_categoria: SegnaVeloceTests.cs(22,33): error CS0103: The name 'SegnaVeloce' does not exist in the current context
      test rosso      Una_descrizione_scritta_resta_senza_spazi_ai_bordi: SegnaVeloceTests.cs(26,43): error CS0103: The name 'SegnaVeloce' does not exist in the current context
      test rosso      Con_poche_spese_le_categorie_restano_nell_ordine_di_oggi: SegnaVeloceTests.cs(31,21): error CS0103: The name 'SegnaVeloce' does not exist in the current context
      test rosso      Con_tante_spese_le_piu_usate_stanno_in_testa: SegnaVeloceTests.cs(40,21): error CS0103: The name 'SegnaVeloce' does not exist in the current context
      test rosso      A_parita_di_uso_vale_l_ordine_dell_elenco: SegnaVeloceTests.cs(49,21): error CS0103: The name 'SegnaVeloce' does not exist in the current context
      test rosso      Le_categorie_fuori_elenco_non_contano: SegnaVeloceTests.cs(58,21): error CS0103: The name 'SegnaVeloce' does not exist in the current context
      test rosso      Un_elenco_corto_non_si_divide: SegnaVeloceTests.cs(67,21): error CS0103: The name 'SegnaVeloce' does not exist in the current context
      test rosso      La_scelta_fuori_dalla_testa_resta_visibile: SegnaVeloceTests.cs(76,21): error CS0103: The name 'SegnaVeloce' does not exist in the current context
      checker         VERDETTI: fondati 1 · infondati 0 · fuori scope 0 · non verificabili 0
                      ROSSO: confermati 16 · non confermati 0 · non verificabili 0

    review: brief 3 — correzioni
      bug-hunter      RILIEVI: 0
      conformity      RILIEVI: 1
      threat-hunter   RILIEVI: 0
      backend-expert  non lanciato — 4 files changed, 36 insertions(+), 29 deletions(-)
                      · 0 create mode · 0 dichiarazioni/endpoint
      checker         VERDETTI: risolti 5 · non risolti 0 · non verificabili 0
      checker         VERDETTI: fondati 0 · infondati 0 · fuori scope 1 · non verificabili 0

CONTRATTI:
- `public const string TestoNessuna = "Contanti o altro";` — `Shared/SegnaSpesa.cs:71`
- `public static string Corrente(string? aMano, string? daChiApre, IReadOnlyList<VoceCarta> voci, Card? dalBudget)` — `Shared/SegnaSpesa.cs:104`
- `public async Task<IReadOnlyList<string>> CategorieUsateAsync(Guid spazioId)` — `Services/ExpenseRepository.cs:171`
- `public static string Descrizione(string? scritta, string categoria)` — `Services/SegnaVeloce.cs:25`
- `public static CategorieInVista Categorie(IReadOnlyList<string> elenco, IReadOnlyList<string> usate)` — `Services/SegnaVeloce.cs:30`

ADJUDICA:
- bug-hunter BH1: fondato → corretto — se la rilettura delle carte dentro «Salva» riusciva dopo un guasto, la spesa andava su una carta mai mostrata; ora si ferma e chiede di controllare — `if (PagataConCorrente == PagataCon.Nessuna) return true;` — verificato: risolto — Shared/PannelloSpesa.razor:624
- backend-expert BE1: fondato → non corretto — un tipo in più per raggruppare tre campi, beneficio basso — `private IReadOnlyList<Card> carteLette = [];`
- backend-expert BE2: fondato → corretto — l'attesa della lettura è in un metodo a parte — `private async Task<bool> PagateConPronteAsync(Guid spazio)` — verificato: risolto — Shared/PannelloSpesa.razor:612
- backend-expert BE3: fondato → corretto — la condizione sulla descrizione ha un nome e il suo perché — `private bool DescrizioneCambiata(Expense s)` — verificato: risolto — Pages/SpesaEdit.razor:339
- backend-expert BE4: fondato → corretto — conteggio senza dizionario — `usate.Count(u => u == c)` — verificato: risolto — Services/SegnaVeloce.cs:32
- backend-expert BE5: fondato → corretto — la precedenza si legge in un solo `return` — `return TraLeVoci(aMano, voci)` — verificato: risolto — Shared/SegnaSpesa.cs:107
- conformity CC1: fuori scope — confronto fra stringhe senza `StringComparer.Ordinal` esplicito, comportamento identico, forma voluta dal brief 3 — `usate.Count(u => elenco.Contains(u)) < SpeseMinime`

FUORI SCOPE:
- BE1 e CC1 (sopra): solo leggibilità e stile.
- La modifica in tabella rifiuta ancora una descrizione vuota («La descrizione non può restare vuota.», `Services/TabellaSpese.cs:278`, segnalato da conformity): il file non è nel perimetro.
- Un cambio di spazio mentre il salvataggio è in corso può mescolare lo spazio vecchio con le carte del nuovo: segnalato da bug-hunter come precedente a questo diff.

GATE: `mcp__synapse__test root=G:\Sviluppo\Eton\.unita\33-segna-veloce` → test: 0 failed, 772 passed, 0 skipped — 16.8s (754 della 32 più 18 casi nuovi)

SCOSTAMENTI:
- File fuori perimetro: `Services/ExpenseRepository.cs` (la lettura delle categorie usate sta dove stanno le altre letture delle spese); `Shared/DettaglioSpesa.razor` e `Pages/RicorrenteEdit.razor` (solo le parole «Contanti o altro», perché la stessa cosa non abbia due nomi).
- `Shared/PannelloSpesa.razor.css` non esiste e non è stato creato; `Services/CategorieSpesa.cs` non è servito.
- Precedenza della carta: chi apre il pannello azzera una scelta a mano rimasta da prima; una scelta fatta a mano dopo l'apertura vince su chi ha aperto.
- Il filtro «I tuoi soldi» di `Pages/Spese.razor` resta: vuol dire «non dal fondo», non «senza carta».
- Effetti visibili da sapere: con la carta principale già scelta, la domanda degli spiccioli compare più spesso a chi l'ha impostata; una spesa senza descrizione mostra la categoria due volte nell'elenco.
- Il limite delle 200 spese comprende le ricorrenti, scartate dopo: con moltissime ricorrenti l'ordine delle categorie torna quello di oggi.
- `mcp__synapse__diagnostics` non utilizzabile (vulnerabilità nota di `Microsoft.Extensions.Validation` 10.0.10): la verifica è la compilazione dei test.
- Nessuna migration, nessuna scrittura in produzione. Nessuna domanda al capo.
- §7 alla sessione con l'utente: **niente è stato provato nel browser**. `ui-critic` non lanciato qui per lo stesso motivo (il metro c'è: la guida approvata). NON VERIFICABILE, da provare:
  1. aprendo dal «+», «Pagata con» parte dalla carta principale;
  2. aprendo da un budget con carta parte quella; da una carta o da un fondo, quelli; cambiando categoria segue il budget;
  3. aprire da una carta, chiudere e riaprire dal «+»: torna la principale;
  4. carte non leggibili (rete spenta): avviso, «Salva» non segna, «Segna senza carta» segna; tornata la rete, «Salva» mostra la carta e chiede di premere di nuovo;
  5. descrizione vuota per spesa, piano a rate, ricorrente e in modifica di una spesa;
  6. «Altre categorie» e «Mostra meno», con almeno 10 spese; la categoria scelta resta visibile;
  7. la domanda degli spiccioli con la carta proposta;
  8. modificare una spesa vecchia senza carta: resta senza carta;
  9. tastiera (Tab e Maiusc+Tab) e resa su telefono di pannello e modifica spesa.

DECISIONI DELL'UTENTE QUI: nessuna

DA RATIFICARE (per tutte la raccomandazione è tenerle):
- «Nessuna: i tuoi soldi» si chiama «Contanti o altro». Si annulla cambiando `PagataCon.TestoNessuna`.
- Le categorie in testa sono le 5 più usate nelle ultime 200 spese, ricorrenti escluse, da 10 spese in su; l'ordine si legge una volta per spazio, così non cambia sotto il dito. Si annulla con `SpeseMinime` e `MassimoInTesta` in `Services/SegnaVeloce.cs`.
- Modificando una spesa l'elenco delle categorie resta intero. Si cambia usando `SegnaVeloce.Categorie` anche in `Pages/SpesaEdit.razor`.
- Modificando una spesa, se la descrizione è uguale alla categoria la segue quando la categoria cambia. Si annulla togliendo `ScegliCategoria`.
- Se carte e fondi non si leggono, «Salva» ritenta una volta e poi si ferma, con «Segna senza carta» come scelta esplicita; se la rilettura riesce, mostra la carta e chiede di premere di nuovo. Si annulla in `PagateConPronteAsync`.
- Se si preme «Salva» mentre la prima lettura è ancora in corso, l'app aspetta e segna sulla carta proposta senza un secondo tocco, anche se il campo non era ancora comparso. Si cambia in `PagateConPronteAsync`.
- La carta di un'apertura annullata non resta scelta all'apertura dopo. Si annulla togliendo `daChiApre = null` in `AllApertura`.
- Una carta principale collegata a un fondo non si propone, perché toglierebbe la spesa dal mese senza dirlo. Si annulla togliendo `CartaUsabile` da `PagataCon.Corrente`.
- La descrizione è facoltativa anche per rate e ricorrenti segnate dal pannello. Si annulla in `ModuloValido`.

SEGNALAZIONI: nessuna

NOTE: pannellospesa-pagata-con-sceltapagatacon-d3d05521 (sostituisce pannellospesa-sceltapagatacon-null-non-t-eb57dbb1; resta su questo PC, non è nel commit)

COMMIT: 9dbbf37ead9de43c339df33c54af9153041eaa1c
