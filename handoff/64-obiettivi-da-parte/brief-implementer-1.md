# Brief 1: solo i test (devono essere rossi prima del codice)

PROGETTO: nessun CLAUDE.md nella radice; convenzioni: i vicini. Radice: `G:\Sviluppo\Eton\.claude\worktrees\62-dati-entrate-obiettivi-7662eb`. Path assoluti.

FILE: `Eton.Tests/CalcoliObiettivoTests.cs`, `Eton.Tests/CalcoliCarteTests.cs`. Nessun altro file: le firme qui sotto NON esistono ancora e non le scrivi tu.
NON lanciare build né test (li lancia la sessione): è atteso che non compili.

TEST NUOVO: CalcoliObiettivoTests.Un_valore_sbagliato_ha_la_sua_frase
TEST NUOVO: CalcoliObiettivoTests.I_mesi_da_scegliere_partono_dal_prossimo_e_tengono_quello_gia_scelto
TEST NUOVO: CalcoliObiettivoTests.Il_traguardo_dice_la_cifra_e_il_mese
TEST NUOVO: CalcoliObiettivoTests.A_che_punto_lo_dice_con_calma
TEST NUOVO: CalcoliObiettivoTests.La_quota_sta_fra_zero_e_cento
TEST NUOVO: CalcoliCarteTests.Il_salvadanaio_nuovo_nasce_nella_carta_da_cui_si_prendono_i_soldi

Firme (classe `CalcoliObiettivo`):
- `string? ErroreImporto(string importo, DateTime? entro)`
- `decimal? Leggi(string importo)`
- `IReadOnlyList<DateTime> Mesi(DateTime oggi, DateTime? attuale)`
- `string? Traguardo(Card carta)`
- `string? AChePunto(Card carta, decimal saldo, DateTime oggi)`
- `int Quota(decimal obiettivo, decimal saldo)`
Firma (classe `CalcoliCarte`): `VoceCarta? MadrePerNuovo(IReadOnlyList<VoceCarta> voci, Guid? da)`

Contenuto (`Oggi` = 22/12/2026, helper `Salvadanaio` già nel file; lo spazio prima di € è `\u00a0`):
1. ErroreImporto: ("", null) null; ("1200", null) null; ("1200", data) null; ("", data) e ("  ", data) → «Con una data serve anche la cifra: scrivila, oppure scegli «Non lo so» qui sotto.»; ("abc", null) e ("0", null) uguali a `Testi.MessaggioImporto(Denaro.Verifica(...))` e non null. Leggi: "" → null, "abc" → null, "1200,50" → 1200.50m.
2. Mesi(Oggi, null): 36 date, la prima 31/1/2027, la seconda 28/2/2027 (ultimo giorno del mese), l'ultima 31/12/2029. Con attuale 15/6/2027: ancora 36, contiene il 15/6/2027 e non il 30/6/2027. Con attuale 10/3/2026 (passata): 37, è la prima. Con attuale 1/5/2035: 37, è l'ultima.
3. Traguardo: senza obiettivo null; 1200 → «di 1.200,00 €»; 1200 entro 30/6/2027 → «di 1.200,00 €, entro giugno 2027».
4. AChePunto: senza obiettivo null; 100 con saldo 100 e con 130 → «Ci sei: c'è tutto quello che ti serve.» (anche con la data passata); 100, saldo 30, senza data → «Mancano 70,00 €.»; 600 entro 22/6/2027, saldo 0 → «Mancano 600,00 €: servirebbero 100,00 € al mese.»; 100 entro 21/12/2026, saldo 0 → «Mancano 100,00 €. La data scelta è passata: se vuoi, cambiala da «Modifica».»
5. Quota: (100, 0) 0; (100, -5) 0; (100, 99.99) 99; (100, 100) 100; (100, 250) 100.
6. MadrePerNuovo, con gli helper del file (`Carta`, `CalcoliCarte.Elenco`, `ConSezioni`): da una carta di pagamento → lei; da un suo salvadanaio → la sua madre; da fuori (null) → la principale; da una carta col fondo → la principale; senza principale → la prima possibile; nessuna carta possibile → null.

Budget: niente helper nuovi oltre a quelli presenti, se bastano; Theory dove i casi si ripetono.
Ritorno: FATTO / DEVIAZIONI / VERIFICA / NOTE.
