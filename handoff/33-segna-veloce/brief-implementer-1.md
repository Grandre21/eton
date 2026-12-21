# Brief 1 — soli test: carta proposta, descrizione vuota, ordine delle categorie

PROGETTO: nessuno (il repository non ha un CLAUDE.md di progetto)
RADICE: G:\Sviluppo\Eton\.unita\33-segna-veloce
FILE DA TOCCARE: `Eton.Tests/SegnaSpesaTests.cs` (classe `PagataConTests`, in coda) e il nuovo `Eton.Tests/SegnaVeloceTests.cs`.
Nessun file di produzione: le firme qui sotto non esistono ancora e il progetto di test non deve compilare. Non lanciare
build né test: li lancia la sessione, che ricopia la riga rossa.

FIRME ATTESE (le scriverà il brief 2):
- `Eton.Shared.PagataCon`:
  - `public const string TestoNessuna = "Contanti o altro";`
  - `public static string Corrente(string? aMano, string? daChiApre, IReadOnlyList<VoceCarta> voci, Card? dalBudget)` — il
    valore del select. Ordine: scelta a mano (`PagataCon.Nessuna` = scelta a mano di nessuna carta, vale subito); carta o fondo
    di chi apre; carta del budget; carta principale; `Nessuna`. Un candidato che non è fra `voci` si salta e si passa al gradino
    dopo. Una carta collegata a un fondo si sceglie come il suo fondo. La principale si propone solo se è `CalcoliRicorrenti.CartaUsabile`
    (una principale collegata a un fondo toglierebbe la spesa dal mese senza dirlo).
- `Eton.Services.SegnaVeloce` (classe statica):
  - `public const int SpeseMinime = 10;` e `public const int MassimoInTesta = 5;`
  - `public static string Descrizione(string? scritta, string categoria)` — `scritta.Trim()`, o la categoria se è vuota o di soli spazi.
  - `public static CategorieInVista Categorie(IReadOnlyList<string> elenco, IReadOnlyList<string> usate)` — `usate` ha una voce per spesa.
    Con meno di `SpeseMinime` voci che stanno in `elenco`, o con `elenco.Count <= MassimoInTesta + 1`: `Testa` = l'elenco com'è, `Altre` vuoto.
    Altrimenti `Testa` = le prime `MassimoInTesta` per numero di spese, a parità nell'ordine dell'elenco (le mai usate riempiono i posti
    rimasti in quell'ordine); `Altre` = le restanti nell'ordine dell'elenco.
- `public sealed record CategorieInVista(IReadOnlyList<string> Testa, IReadOnlyList<string> Altre)` con
  `public IReadOnlyList<string> Mostrate(string scelta, bool tutte)`: con `tutte` Testa poi Altre; senza, Testa più la scelta se sta in Altre.

TEST NUOVO (in `PagataConTests`):
- La_scelta_a_mano_vince_su_tutto (e «Nessuna» scelta a mano resta «Nessuna» anche con carta di chi apre, budget e principale)
- Chi_apre_il_pannello_vince_su_budget_e_principale (una volta con una carta, una con un fondo)
- La_carta_del_budget_vince_sulla_principale
- Senza_altro_si_propone_la_principale
- Senza_principale_non_si_propone_niente
- Una_scelta_che_non_c_e_piu_passa_al_gradino_dopo (a mano e di chi apre fuori dalle voci: vale il budget; anche il budget fuori: la principale)
- Una_principale_collegata_a_un_fondo_non_si_propone
- Una_carta_collegata_a_un_fondo_si_sceglie_come_il_fondo (passata da chi apre come `carta:`, dà `fondo:`)

TEST NUOVO (in `SegnaVeloceTests`):
- Una_descrizione_vuota_diventa_la_categoria (Theory: null, "", "   ")
- Una_descrizione_scritta_resta_senza_spazi_ai_bordi
- Con_poche_spese_le_categorie_restano_nell_ordine_di_oggi (SpeseMinime − 1 voci; elenco `CategorieSpesa.Di(TipoMovimento.Spesa, [])`)
- Con_tante_spese_le_piu_usate_stanno_in_testa (conteggi diversi, ordine esatto di Testa e di Altre, nessuna categoria persa)
- A_parita_di_uso_vale_l_ordine_dell_elenco (comprese le mai usate che riempiono la testa)
- Le_categorie_fuori_elenco_non_contano (SpeseMinime spese ma alcune in una categoria tolta: ordine di oggi)
- Un_elenco_corto_non_si_divide (`CategorieSpesa.Entrate` con tante voci usate)
- La_scelta_fuori_dalla_testa_resta_visibile (Mostrate: scelta in Altre con tutte=false e true, scelta già in Testa senza doppioni)

PATTERN: `Eton.Tests/SegnaSpesaTests.cs:165` per stile e nomi; helper privati per carta e fondo come `Eton.Tests/CalcoliCarteTests.cs:14`,
solo coi parametri che usi. Una voce si costruisce con `new VoceCarta(carta, fondo, 0)`. Fuori da `aMano`/`daChiApre` niente stringhe
a mano: si usano `PagataCon.Valore(...)`.
BUDGET DI COMPLESSITÀ: nessun tipo nuovo oltre alla classe di test; circa 170 righe in tutto.
Lingua: italiano con gli accenti giusti nei commenti; i nomi dei test esattamente quelli qui sopra. Nessun commit.
