# Brief 2 — correzioni dopo la revisione

PROGETTO: nessun CLAUDE.md di progetto oltre alle convenzioni del brief 1
GUIDA: `docs/direzione-visiva.md` c'è; nessun valore visivo nuovo, solo un nome di classe. WCAG: 2.1 AA (versione provvisoria)
TEST NUOVO: Un_trasferimento_futuro_con_una_carta_del_fondo_non_cambia_il_totale_di_oggi

## Passo 1 — solo il test (poi ti fermi: la prova rossa la lancio io)

In coda a `Eton.Tests/CalcoliCarteTests.cs`, con gli stessi aiuti dei test vicini. Una carta «Conto» con 1.000 iniziali; una carta «Hype» col
suo fondo (come in `Per_un_fondo_il_saldo_di_oggi_…`) e una `Ricarica(fondo, 9)`; un trasferimento futuro di 100 dal Conto a Hype (25 settembre)
e una spesa futura `DalFondo` di 15 (30 settembre). Con `oggi: Oggi`:
- Conto: Saldo 900, SaldoOggi 1000, Dopo −100;
- Hype: Saldo 135, SaldoOggi 35, Dopo 100 (la spesa futura del fondo resta contata, lo spostamento no);
- somma dei `Dopo` = 0 e somma dei `SaldoOggi` = somma dei `Saldo` = 1035.

## Passo 2 — la correzione (solo quando te lo dico)

1. **`Services/CalcoliCarte.cs`**, `VoceDi` in `Elenco`: per una voce con fondo, `Dopo` somma i soli trasferimenti futuri
   (`Tipo is TipoMovimentoCarta.TrasferimentoEntrata or TipoMovimentoCarta.TrasferimentoUscita`); senza fondo, tutti i futuri come adesso.
   Aggiorna i summary di `VoceCarta.Dopo` e di `Elenco`: le spese e le ricariche future di un fondo sono già in «Rimasti» per scelta, gli
   spostamenti no, così nel totale le due parti si compensano. `SaldoOggi`: «quello che si legge sulle carte; per un fondo si legge invece
   <see cref="Saldo"/> («Rimasti»)».
2. **`Pages/Spese.razor`** riga 124: se `p.Fondo` non è null si mostra `p.Saldo` e nessuna riga «per dopo», come «Rimasti» in «Carte».
3. **`Services/CalcoliSpendibile.cs`**, solo due commenti: riga 9 e riga 11 non devono più dire che le carte mostrano il saldo coi movimenti
   futuri. Nessuna riga di codice.
4. **`Shared/SchedaCarta.razor`** riga 203: il ternario annidato diventa un metodo privato `NotaMovimento(MovimentoCarta mov)` accanto a
   `TestoMovimento`. Testi identici.
5. **`Shared/ComeCiArrivo.razor`** righe 47-53: via la lista `frasi`; testo in linea, con la seconda frase facoltativa. Testo reso identico:
   `Saldo controllato …` oppure `Saldo controllato …. È sotto zero: se vuoi, dagli un'occhiata`.
6. **`Pages/Budget.razor`** (2 punti) e **`Pages/Budget.razor.css`** (3 regole): `.obiettivo-c` diventa `.sotto-testa`; commento coerente.

BUDGET DI COMPLESSITÀ: nessun tipo nuovo, nessun file nuovo, un solo metodo nuovo (`NotaMovimento`).
NON TOCCARE: tutto il resto; vale l'elenco del brief 1, salvo i due commenti del punto 3. Nessun commit, nessun `git add`.
VERIFICA: build e test li lancia la sessione (`mcp__synapse__test`); tu rileggi il tuo `git diff`.
