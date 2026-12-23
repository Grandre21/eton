# Brief 1 — solo test: il valore degli investimenti è uno solo

Radice: `G:\Sviluppo\Eton\.claude\worktrees\nice-northcutt-29ae04` (path assoluti).

UNICO file da toccare: `Eton.Tests/CalcoliCarteTests.cs`. Nessun codice di produzione: il fix lo fa un altro brief dopo.
Non compilare e non lanciare i test: li lancio io. Solo `mcp__synapse__diagnostics` sul file con `root` sulla radice qui sopra.

TEST NUOVO: `InvestimentiDi_e_NelleSezioni_danno_lo_stesso_valore_quando_si_versa_dopo_il_valore_segnato`

Aggiungilo subito dopo `NelleSezioni_conta_salvadanai_e_valore_degli_investimenti_a_quella_data` (circa r. 584-606), con gli
stessi helper (`Carta`, `Dati`, `Trasferimento`): una carta madre (`iniziale: 1000`), un investimento con `Valore = 230m` e
`ValoreAl = 2026-09-10`, due trasferimenti dalla madre: 200 il 5/9 e 40 il 12/9. Si chiama
`CalcoliCarte.Elenco(<id spazio usato dagli altri test del file>, dati)`, si prende la voce della madre e si verifica che
`CalcoliCarte.InvestimentiDi(voce.Sezioni).Valore` sia `270m` e uguale a
`CalcoliCarte.NelleSezioni(madre.Id, dati, new DateTime(2026, 9, 30)).Investimenti`; e che `Guadagno` sia `30m`
(270 di valore meno 240 versati).

Il test usa solo firme che esistono oggi, e oggi deve FALLIRE (230 invece di 270).
Budget: un metodo di test, nessun helper nuovo. Commento solo se spiega un perché.
PROGETTO: nessuno
Ritorno: FATTO / DEVIAZIONI / VERIFICA / NOTE.
