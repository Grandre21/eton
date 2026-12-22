# Brief 4 — solo test: investimento con soldi spostati dopo il valore segnato, e data prima di un saldo iniziale

PROGETTO: nessuno (non c'è un CLAUDE.md di progetto). Stile dei test vicini.
FILE: `Eton.Tests/CalcoliCarteTests.cs`. Nient'altro. Nessun file di produzione.
Pattern: gli helper `Carta`, `Trasferimento`, `Dati` e i test aggiunti dopo `CentoDisponibiliECinquantaDaParte` (r. 550 e seguenti).

TEST NUOVO: `I_soldi_spostati_dopo_il_valore_segnato_non_diventano_un_movimento_finto` (passo 1)
TEST NUOVO: `Il_totale_non_si_confronta_prima_del_saldo_iniziale_di_una_sezione` (passo 2, SOLO quando la sessione te lo chiede)

Passo 1. Madre e investimento «Titoli» con valore segnato 1000 il 5 settembre; versato 900 il 2 settembre; il 10 settembre 400 tornano da Titoli alla madre;
saldo iniziale della madre tale che il 12 settembre il disponibile sia 500 (900 − … : fai i conti con gli helper e scrivili in un commento di una riga).
- `NelleSezioni(madre, dati, 12/9)` → investimenti 600; `DifferenzaAllineamento(madre, dati, 12/9, 1100, comprendeSezioni: true)` → 0.
- alla data 7/9 (dopo il valore, prima dello spostamento) → investimenti 1000.
- un movimento del giorno stesso del valore (5/9) non si aggiunge: è già dentro il valore segnato.
- al contrario: 100 versati in Titoli dopo il valore segnato lo alzano di 100.

Passo 2. Firma nuova: `CalcoliCarte.MotivoTotaleBloccato(Guid cartaId, DatiCarte dati, DateTime data)` → `string?`.
- salvadanaio con saldo iniziale 50 dal 15/9 (come gli altri test impostano `OpeningBalanceOn`): il 10/9 torna una frase che contiene il nome del salvadanaio e la
  data «15»; il 15/9 null.
- stesso salvadanaio con saldo iniziale 0: null anche il 10/9 (non c'è niente da togliere).
- archiviato o eliminato: null.

Niente build, test, né git che scriva: il giro rosso lo lancia la sessione.
