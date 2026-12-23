# Brief 1 — il saldo di oggi nelle carte

RADICE: `G:\Sviluppo\Eton\.claude\worktrees\67-saldo-di-oggi-a007ff` (ogni path è relativo a questa; non toccare `G:\Sviluppo\Eton\` fuori di qui).
PROGETTO: nessuno (il repo non ha un CLAUDE.md). Commenti e testi in italiano, commenti brevi come quelli vicini.
SPECIFICA-UI: guida approvata | `docs/direzione-visiva.md` (§7 tono, §8 divieti): si riusano solo classi esistenti, nessun colore, nessuna misura nuova.
WCAG: 2.1 AA

OBIETTIVO: dove si legge quanto c'è su una carta, la cifra è quella a fine giornata di oggi. I movimenti con data futura stanno in una riga
secondaria «Con quello già segnato per dopo: 1.800,00 €», solo se cambiano la cifra. `VoceCarta.Saldo` NON cambia significato (ci poggia
`CalcoliSpendibile`). I fondi restano come sono.

## Due passi: FERMATI dopo il primo
**Passo 1 — solo i test** in `Eton.Tests/CalcoliCarteTests.cs`, nessun file di produzione. Poi termina il turno e dillo: la prova rossa la lancia la
sessione. **Passo 2 — la produzione**, quando la sessione ti riscrive. Tu non compili e non lanci test (`obj/` è conteso): né build né test, in
nessuna forma; puoi usare `mcp__synapse__diagnostics` con `root` sulla RADICE.

### Passo 1
TEST NUOVO: `Il_saldo_di_oggi_lascia_fuori_i_movimenti_con_una_data_futura`
TEST NUOVO: `Per_un_fondo_il_saldo_di_oggi_e_quello_che_resta_futuri_compresi`
TEST NUOVO: `Nelle_sezioni_il_saldo_di_oggi_vale_per_totali_e_valore`
TEST NUOVO: `Archiviando_l_avviso_dice_il_saldo_di_oggi`
Usano gli helper in testa al file (`Carta`, `Spesa`, `Trasferimento`, `Fondo`, `Ricarica`, `DalFondo`, `Dati`, `Oggi` = 20/9/2026) e le firme del passo 2.
1. Conto con saldo iniziale 900; spesa 200 il 30/9; entrata 1100 il 27/9 (`Kind = TipoMovimento.Entrata`): `Saldo` 1800, `SaldoOggi` 900, `Dopo` 900.
   E `SaldoOggi == CalcoliCarte.SaldoAFineDi(id, dati, Oggi)`. Un movimento datato proprio `Oggi` conta in `SaldoOggi`. Un trasferimento futuro
   conta solo dopo anche lui, da entrambe le parti.
2. Un fondo senza carta e una carta collegata a un fondo, con una spesa futura dal fondo: `Dopo` 0 e `SaldoOggi == Saldo`.
3. Madre con un salvadanaio e un investimento (con `Valore` e `ValoreAl`), con versamenti prima e dopo `Oggi`: `Salvadanai`, `Investimenti`,
   `ValoreOggi` e `InvestimentiDi(...)` (versato, valore, guadagno) senza quelli futuri.
4. `AvvisoSaldoArchiviando` con un movimento futuro dice la cifra di oggi.
Ogni chiamata nuova passa l'oggi: `CalcoliCarte.Elenco(Spazio, dati, oggi: Oggi)`.

### Passo 2
**`Services/CalcoliCarte.cs`**
- `VoceCarta` (riga 31): `public decimal Dopo { get; init; }` — quanto cambiano il saldo i movimenti con una data futura; 0 per un fondo, che li conta
  già in «Rimasti» per scelta — e `public decimal SaldoOggi => Saldo - Dopo;`. Un `<summary>` ciascuna.
- `Elenco` (riga 75): parametro in coda `DateTime? oggi = null` (null = `DateTime.Today`; dirlo nel summary, insieme a `Dopo`). `Dopo` = somma dei
  movimenti di `MovimentiDi` con `Data.Date > oggi`, solo se il fondo è null; vale per carte e sezioni. Evita di chiamare `MovimentiDi` due volte per voce.
- `ValoreOggi` si calcola sul saldo di oggi: `ValoreCon(c, dati, <saldo di oggi>)`. Il summary di `ValoreOggi` dica «fino a oggi».
- `Salvadanai`, `Investimenti` (righe 47-49), `InvestimentiDi` (289): `SaldoOggi` al posto di `Saldo`. Aggiorna i summary.
- `AvvisoSaldoArchiviando` (394): `voce.SaldoOggi` al posto di `voce.Saldo` nelle due letture; aggiorna il summary.
- Summary della classe o di `Elenco`: `Saldo` conta anche i movimenti futuri, `SaldoOggi` no.

**`Pages/Budget.razor`**
- Riga 107: `voce.SaldoOggi` (due volte). Subito sotto il `div.saldo-c`, se `voce.Dopo != 0`:
  `<p class="bf-vuoto">Con quello già segnato per dopo: <span class="num"><Cifra Valore="voce.Saldo" />&#160;€</span></p>`.
- Riga 118 (fondi): non si tocca.
- `TotaleSaldi` (225): somma `SaldoOggi`; accanto una proprietà `TotaleDopo` che somma `Dopo` con lo stesso filtro. Alla riga 84, se `TotaleDopo != 0`, un
  secondo `<p class="bf-vuoto fuori">Con quello già segnato per dopo: …</p>` con `TotaleSaldi + TotaleDopo`.
- Righe 380-392 (sezioni): `quanto = s.ValoreOggi ?? s.SaldoOggi`; obiettivo (`Quota`, `AChePunto`) su `s.SaldoOggi`. Se `s.Dopo != 0`, nella `<Testa>`,
  prima del blocco dell'obiettivo: `<span class="obiettivo-c"><small>Con quello già segnato per dopo: <Cifra Valore="quanto + s.Dopo" />&#160;€</small></span>`
  (nella testa solo `span`/`small`: è dentro un pulsante).
- Aiuto, riga 24: dopo «meno le spese segnate con la carta.» aggiungi «Quello che ha una data futura si conta quando arriva il suo giorno.»
**`Pages/Budget.razor.css`**: solo il commento sopra `.obiettivo-c`, che ora vale anche per la riga di «per dopo».

**`Shared/SchedaCarta.razor`** (la usano solo carte e sezioni, mai i fondi)
- Righe 26-27: `Voce.SaldoOggi` al posto di `Voce.Saldo`.
- `RigaMovimento` (203): un movimento con `Data.Date > DateTime.Today`, se non è `FuoriSaldo`, porta dopo la data « · per dopo, non ancora contato».
- Riga 76, `PerPersona`: solo i movimenti fino a oggi, così torna con la cifra.

**`Pages/Spese.razor`** riga 124: `p.SaldoOggi`; dopo il link, se `p.Dopo != 0`, `<br />Con quello già segnato per dopo: <span class="num"><Cifra Valore="p.Saldo" /> €</span>`.

**`Shared/ComeCiArrivo.razor`** riga 48: togli la frase «In «Carte» leggi …» (tutta la riga); `v.Saldo` lì non serve più. Il resto non cambia.

**`Shared/PannelloValore.razor`** righe 35 e 60, **`Shared/PannelloAllineaTutto.razor`** righe 137 e 171: `SaldoOggi` al posto di `Saldo`, perché il
versato stia sullo stesso giorno di `ValoreOggi`. Nient'altro in questi due file.

BUDGET DI COMPLESSITÀ: nessun tipo nuovo, nessun componente nuovo, nessun file nuovo; in `CalcoliCarte` solo i due membri e il parametro.
NON TOCCARE: `Shared/Intervista*`, `Shared/InvitoIntervista*`, `Shared/CorniceGuidata*`, `Shared/VoceOgniMese*`, `Shared/RiquadroCifra*`,
`Pages/Home.razor`, `Services/*Intervista*`, `Services/CalcoliSpendibile.cs`, `Pages/SpeseTabella.razor` (il suo «Saldo» è entrate meno spese delle righe
scelte, non di una carta), `supabase/`, `docs/`, `storico/`. Nessun commit, nessun `git add`.
VERIFICA: la build e i test li lancia la sessione (`mcp__synapse__test`); tu rileggi il tuo `git diff`.
