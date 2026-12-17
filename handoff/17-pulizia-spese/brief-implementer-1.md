BRIEF A — Services e test (unità 17, pulizia senza cambio di comportamento)
Worktree: G:\Sviluppo\Eton\.unita\17-pulizia-spese (tutti i path sono relativi a questa radice)
PROGETTO: nessuno (nessun CLAUDE.md di progetto; convenzioni: commenti e nomi in italiano, come nei file vicini)

Contesto: togliamo copie di regole già esistenti. Nessuna regola di calcolo cambia corpo; si cambia solo visibilità e posto.
Un secondo implementer, in parallelo, aggiorna le pagine (.razor) per usare i nomi qui sotto: NON toccare file fuori da questo elenco.

FILE DA TOCCARE (solo questi):
1. Services/CalcoliSpese.cs:37 — `private static bool ContaNelMese(Expense s)` diventa `internal static bool ContaNelMese(Expense s)`. Il corpo non cambia di un carattere.
2. Services/CalcoliBudget.cs:114-119 — `UltimeSpese`: il filtro `s.Kind != TipoMovimento.Entrata && s.FundId is null && StringComparer.Ordinal.Equals(s.Category, categoria)` diventa `CalcoliSpese.ContaNelMese(s) && StringComparer.Ordinal.Equals(s.Category, categoria)`. Aggiorna il summary (rimanda a CalcoliSpese.ContaNelMese invece di ripetere la regola).
3. Services/CalcoliBudget.cs — aggiungi, vicino a UltimeSpese:
   /// <summary>La classe CSS del rimasto (app.css, «area spese»): "neg" sotto zero, "zero" a zero, nessuna sopra. Una per Budget, Ricorrenti e Home.</summary>
   public static string? ClasseRimasto(decimal rimasto) => rimasto < 0 ? "neg" : rimasto == 0 ? "zero" : null;
   (È l'espressione identica di Pages/Budget.razor:261 e Pages/Ricorrenti.razor:114.)
4. Services/CalcoliRicorrenti.cs:287-288 — `QuotaMensile` e `Arrotonda` da `private static` a `internal static`; corpi invariati.
5. Services/SezioniRicorrenti.cs:28-31 — togli il commento «La stessa quota mensile…» e la copia: 
   decimal? totale = g.Key == SezioneRicorrenti.Terminate ? null : CalcoliRicorrenti.Arrotonda(g.Sum(CalcoliRicorrenti.QuotaMensile));
   (stessa forma di CalcoliRicorrenti.cs:277; Arrotonda è Math.Round(x, 2, MidpointRounding.AwayFromZero), identico a quello di oggi.)
6. Services/CalcoliRegistro.cs:78-82 — sposta `Iniziale` (col suo commento sull'emoji) in Services/CategorieSpesa.cs, classe `CategorieSpesa`, firma identica `public static string Iniziale(string? categoria)`. Aggiungi `using System.Globalization;` in CategorieSpesa.cs; togli quello di CalcoliRegistro.cs solo se nient'altro lì lo usa (controlla con Grep).
7. Eton.Tests/CalcoliRegistroTests.cs:39-43 — le chiamate `CalcoliRegistro.Iniziale(...)` diventano `CategorieSpesa.Iniziale(...)`; nient'altro cambia nel test.
8. Eton.Tests/CalcoliBudgetTests.cs — TEST DI CARATTERIZZAZIONE: ClasseRimasto_neg_sotto_zero_zero_a_zero_nulla_sopra — un [Fact] con tre Assert: -0.01m → "neg", 0m → "zero", 5m → null. Segui lo stile dei test già nel file.

NON TOCCARE: corpi delle regole di calcolo, Pages/, Shared/, wwwroot/, supabase/, handoff/PIANO.md, handoff/CODA.md. Nessuna dipendenza nuova.
BUDGET DI COMPLESSITÀ: nessuna astrazione nuova, nessun tipo nuovo; un solo metodo nuovo (ClasseRimasto) e un test.

VERIFICA: `mcp__synapse__diagnostics` sui file toccati (root=G:\Sviluppo\Eton\.unita\17-pulizia-spese). NON lanciare build né test: un altro implementer scrive nello stesso worktree e le build parallele si corrompono; compila l'orchestratore a fine giro. Errori in Pages/*.razor dovuti a nomi non ancora aggiornati sono attesi e non tuoi.
Riporta nel formato FATTO / DEVIAZIONI / VERIFICA / NOTE.
