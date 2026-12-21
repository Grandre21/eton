# Brief 1 — solo test (prova rossa)

PROGETTO: nessuno (il repository non ha un CLAUDE.md di progetto)
RADICE: G:\Sviluppo\Eton\.unita\30-segna-dalla-carta

FILE DA TOCCARE: soltanto `Eton.Tests/SegnaSpesaTests.cs`. Nessun file di produzione: i due membri che i test usano
non esistono ancora, ed è voluto (il progetto di test non compilerà).

TEST NUOVO: SegnaSpesaTests.Il_tasto_fisso_c_e_in_Home_e_in_tutta_l_area_spese
TEST NUOVO: SegnaSpesaTests.Il_fondo_della_pagina_vale_solo_sulla_sua_pagina

Firme che nasceranno in `Shared/SegnaSpesa.cs`, classe `SegnaSpesa`:

    public static bool TastoIn(string percorso)
    public Guid? FondoDellaPagina { get; set; }
    public Guid? FondoIn(string percorso)

`percorso` è quello di `Layout/MainLayout.razor:106-111`: relativo alla radice, senza query né frammento, senza «/» davanti.

Aggiungi alla classe `SegnaSpesaTests`, dopo `Apri_dalla_carta_porta_la_carta_e_una_riapertura_senza_la_toglie`
(`Eton.Tests/SegnaSpesaTests.cs:38-51`), nello stile dei test vicini:

1. `Il_tasto_fisso_c_e_in_Home_e_in_tutta_l_area_spese(string percorso, bool atteso)`, `[Theory]`:
   - true: `""`, `"expenses"`, `"expenses/recurring"`, `"expenses/recurring/new"`, `"expenses/budgets"`,
     `"expenses/categories"`, `"expenses/table"`, `"expenses/00000000-0000-0000-0000-000000000001"`
   - false: `"notes"`, `"spaces"`, `"collections"`, `"profile"`, `"expensesx"`
2. `Il_fondo_della_pagina_vale_solo_sulla_sua_pagina`, `[Fact]`: con `FondoDellaPagina` null, `FondoIn` di
   `$"expenses/recurring/{fondo}"` è null; con `FondoDellaPagina = fondo`, lo stesso percorso dà `fondo`, mentre
   `"expenses/recurring"`, `$"expenses/recurring/{altro}"` e `""` danno null.

BUDGET DI COMPLESSITÀ: nessun helper, nessun tipo nuovo.

VERIFICA: non compilare e non lanciare test (build parallele corrompono `obj/`): il giro rosso lo lancia la sessione.
Nel ritorno, al posto della riga `test rosso`, scrivi «lo esegue la sessione».
