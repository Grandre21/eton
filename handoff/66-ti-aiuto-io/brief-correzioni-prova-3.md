# Brief 3 — rilievi della revisione del secondo giro

Radice: `G:/Sviluppo/Eton/.claude/worktrees/66-ti-aiuto-io-639828` (path assoluti; niente git che scrive, niente app, niente Docker).
PROGETTO: nessun CLAUDE.md di progetto. GUIDA: nessun markup né CSS toccato.

TEST NUOVO: `Un_secondo_Sposta_soldi_senza_cifra_tiene_quella_in_attesa` (GuidaProceduraTests)
TEST NUOVO: `Se_nessuna_pagina_rilegge_il_fuoco_di_chi_annuncia_non_resta_in_sospeso` (SegnaSpesaTests)

## 0. Prima i due test, da soli
Scrivili con le firme di OGGI (compilano entrambi), lancia `mcp__synapse__test` sul codice di produzione com'è e ricopia nel
VERIFICA una riga `test rosso  <nome>: <riga di fallimento>` per ciascuno. Se uno passa già: `BLOCKED:`.
- GuidaProceduraTests, sotto `Se_la_meta_scritta_non_si_toglie…`, con `RimastaAMeta()`: guasto una volta su
  `AnnullaTrasferimentoAsync` (come nel test vicino); `Apri(null, Parte, "80")` e guida aperta → errore `NonTolta`;
  `aiuto.Chiudi()`; `Apri(null, Parte, null, secondo.Id)` e guida aperta → importo "80", Da = secondo, errore null.
- SegnaSpesaTests: senza nessuno su `Segnata`, `Annuncia(esito, () => sue++)` poi `PaginaPronta()` → sue 0; il fuoco del pannello
  (`FuocoDaRendere`) non viene chiamato. Con un ascoltatore su `Segnata`, lo stesso giro → sue 1.

## 1. `Shared/TiAiuto.cs` + `Shared/GuidaProcedura.cs`
- I tre campi paralleli diventano uno: `private (string? Importo, Guid? Da, bool DaFuori)? daRiportare;`, null = niente da riportare
  (in `Apri`: null se importo vuoto, `da` null e `daFuori` falso). Aggiorna il commento che c'è.
- In `Bozze`, un riporto nuovo si unisce a quello ancora in attesa in `sue.Riporto`: ciò che il nuovo non dice resta quello di prima
  (cifra vuota → la cifra in attesa; né `Da` né `DaFuori` → la provenienza in attesa). Poi come oggi: `Riporta()` subito se la bozza
  non è `{ Tentata: true, Finita: false }`.
- `GuidaProcedura.LeggiAsync` pubblico → `ApriAsync` (stesso corpo, `<summary>`: legge i dati e, se «Sposta soldi» ha portato una
  cifra, la mette nella bozza togliendo prima la metà già scritta); la riga di sola lettura diventa `private async Task LeggiAsync()`, usata
  da `ApriAsync` e da `RileggiAsync`. Chiamanti: `Shared/FoglioAiuto.razor`, `Shared/Intervista.razor`, helper `Apri` dei test.

## 2. `Shared/SegnaSpesa.cs`
Un campo solo: `private Action? fuocoInSospeso;` (chi rende il fuoco a rilettura finita; null = niente in sospeso).
- `Annuncia`: senza `rendiFuoco` → in sospeso `() => FuocoDaRendere?.Invoke()`, com'è oggi, anche se nessuno ascolta `Segnata`; con
  `rendiFuoco` → quello, ma solo se `Segnata` ha un ascoltatore, se no null (nessuna pagina rilegge, e chi annuncia il fuoco l'ha già reso).
- `ScordaFuoco` lo mette a null; `PaginaPronta` lo prende, lo scorda e lo invoca.
- `Chi_annuncia_puo_rendere_il_fuoco_da_se` ora ha bisogno di `stato.Segnata += _ => { };`: aggiungilo, le asserzioni non cambiano.

## 3. `Shared/FoglioAiuto.razor`, `Carica()`
Aprendo su un riporto in attesa si annullano scritture: intanto il foglio non si deve chiudere. Prima di `ApriAsync`, se
`bozze.Riporto is not null`, `occupato = true` e `StateHasChanged()`. A lavoro finito, riuscito o no, e solo se `giro == apertura`,
`occupato = false`. Se intanto lo spazio attivo non è più `spazio`, dopo averlo spento `await Chiudi()` e basta, come fa `Avanti`.
Non spegnere `occupato` quando `giro != apertura` (lo azzera già `SuCambiato`).

## NON TOCCARE
Tutto il resto; in particolare `PannelloSpesa.razor`, `PaginaRegistro.cs`, `Procedure.cs`, `handoff/`, `docs/`, `supabase/`, `storico/`.

## Budget
Nessun tipo né astrazione nuovi; commenti brevi, solo il perché, in italiano con gli accenti come i vicini.

verifica: `mcp__synapse__diagnostics` sui file toccati, poi `mcp__synapse__test` con `root=G:/Sviluppo/Eton/.claude/worktrees/66-ti-aiuto-io-639828`; `dotnet build|test` in shell lo nega `hooks/build-via-synapse.ps1`, e solo se il tool synapse fallisce si rilancia con `SYNAPSE_DOWN=1` davanti, detto nel resoconto.
