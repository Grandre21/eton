BRIEF implementer 1 — unità 10, il numero grande del registro è il saldo del mese

ROOT: G:\Sviluppo\Eton\.unita\10-saldo-registro (worktree; tutti i path sono relativi a questa radice)
PROGETTO: CLAUDE.md alla radice del worktree (convenzioni, commenti in italiano)
SPECIFICA-UI: guida approvata | docs/direzione-visiva.md — importi in carattere mono: ogni importo nel markup resta dentro `<span class="dato">` (o un elemento con classe `dato`), come oggi. Nessun colore, dimensione o classe CSS nuova.
WCAG: 2.1 AA

COSA: quando il mese ha entrate, il numero grande in testa al riepilogo è il SALDO (entrate − spese, col segno: «+1.000,00 €», «−24,34 €»); senza entrate resta il totale speso senza segno, come oggi. La riga sotto dice entrate e spese a parole. La frase del confronto col mese scorso dice che parla di spese. La Home applica la stessa regola, presa dallo stesso codice.

TEST NUOVO: Eton.Tests/CalcoliSpeseTests.cs — tre test, scritti e lanciati PRIMA di toccare la produzione:
  - Con_entrate_il_numero_del_mese_e_il_saldo: spese 361, entrata 1361 nel mese → r.ConSaldo == true, CalcoliSpese.NumeroDelMese(r) == "+1.000,00"
  - Senza_entrate_il_numero_del_mese_e_il_totale_speso: spese 60 + 40, nessuna entrata → r.ConSaldo == false, NumeroDelMese(r) == "100,00"
  - Saldo_negativo_porta_il_meno: spese 1385,34m, entrata 1361 → NumeroDelMese(r) == "−24,34" (il meno è U+2212, quello di ConSegno, riga 46)
  Usa l'helper `Spesa(...)` già nel file (riga 8) e `CalcoliSpese.PerMese(..., 2026, 8)`, come il test a riga 22.
  Sul codice di prima non compilano (membri inesistenti): lancia `mcp__synapse__test filter=FullyQualifiedName~CalcoliSpeseTests root=<ROOT>` e ricopia nel VERIFICA una riga per test: `test rosso  <nome>: <riga d'errore del compilatore ricopiata dall'uscita del comando>`.

PRODUZIONE (dopo il rosso):

1. Services/CalcoliSpese.cs
   - Nel record `RiepilogoMese` (righe 16-24), accanto a `Saldo`, una proprietà:
       /// <summary>Con entrate nel mese il numero che conta è il saldo, come un budget del mese; senza, il totale speso.</summary>
       public bool ConSaldo => Entrate > 0;
   - Nella classe `CalcoliSpese`, subito dopo `ConSegno` (riga 48), un metodo:
       /// <summary>Il numero grande del riepilogo, senza «€»: il saldo col segno se il mese ha entrate, altrimenti il totale speso. Registro e Home lo prendono da qui.</summary>
       public static string NumeroDelMese(RiepilogoMese r) => r.ConSaldo ? ConSegno(r.Saldo) : Denaro.Testo(r.Totale);
   - Aggiorna il summary del record (riga 15) perché non dica più solo «le entrate a parte».

2. Pages/Spese.razor, solo righe 103-116 e il metodo TestoConfronto (righe 475-497):
   - Riga 110: il contenuto diventa `@CalcoliSpese.NumeroDelMese(riepilogo)&#160;€`, e `@key` diventa `CalcoliSpese.NumeroDelMese(riepilogo)` (la chiave segue il numero mostrato: passando dal totale al saldo l'animazione deve ripartire). Aggiorna il commento sopra (righe 103-109) solo dove nomina `riepilogo.Totale`.
   - Riga 111, sostituita da:
       @if (riepilogo.ConSaldo)
       {
           <p class="testo-tenue">Saldo del mese: entrate <span class="dato">@Denaro.Testo(riepilogo.Entrate)&#160;€</span> meno spese <span class="dato">@Denaro.Testo(riepilogo.Totale)&#160;€</span></p>
       }
       else
       {
           <p class="testo-tenue">Speso nel mese. Nessuna entrata segnata.</p>
       }
   - TestoConfronto: le due frasi con la percentuale diventano `$"Spese: il {variazione}% in più del mese scorso{quando}."` e `$"Spese: il {Math.Abs(variazione)}% in meno del mese scorso{quando}."`; quelle con «Come il mese scorso» diventano «Spese come il mese scorso allo stesso giorno.» / «Spese come il mese scorso.». Le frasi «Nessuna spesa…» restano. Aggiungi una riga al commento sopra il metodo: le frasi nominano le spese perché il numero sopra può essere il saldo.

3. Pages/Home.razor, solo il blocco righe 124-173 (striscia-spese):
   - Riga 137: contenuto `@CalcoliSpese.NumeroDelMese(riepilogoSpese)&#160;€`, `@key="CalcoliSpese.NumeroDelMese(riepilogoSpese)"`.
   - Riga 138: stessa regola di Spese.razor, in un `<span>`: con `riepilogoSpese.ConSaldo` → `<span>Saldo: entrate <span class="dato">…Entrate…&#160;€</span> meno spese <span class="dato">…Totale…&#160;€</span></span>`; altrimenti `<span>Speso nel mese</span>`.
   - Riga 165: davanti al numero del confronto corto metti la parola «Spese»: `Spese <strong>@Math.Abs(variazione)%</strong> …` (dopo la freccia, che resta `aria-hidden`). Riga 158: «Hai speso come a …» resta. Le altre frasi già dicono «spese»/«speso»: restano.

NON TOCCARE: nient'altro di Spese.razor e Home.razor; nessun .css (app.css compreso); SpeseTabella.razor, Ricorrenti.razor, supabase/, handoff/PIANO.md, handoff/CODA.md. `Bilancio`, `ConSegno`, `PerMese` restano come sono.

BUDGET DI COMPLESSITÀ: nessuna astrazione nuova oltre `ConSaldo` e `NumeroDelMese`; nessun tipo nuovo; nessun componente nuovo.

verifica: `mcp__synapse__diagnostics` sui file toccati, poi `mcp__synapse__build`/`test` (in un worktree con `root=G:\Sviluppo\Eton\.unita\10-saldo-registro`); `dotnet build|test` in shell lo nega `hooks/build-via-synapse.ps1`, e solo se il tool synapse fallisce si rilancia con `SYNAPSE_DOWN=1` davanti (PowerShell: `$env:SYNAPSE_DOWN=1;`), detto nel resoconto. Alla fine lancia la suite intera (`mcp__synapse__test root=…` senza filtro) e ricopia la riga di riepilogo.

RITORNO: FATTO / DEVIAZIONI / VERIFICA (con le righe `test rosso`) / NOTE.
