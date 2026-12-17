BRIEF C — correzioni dopo la review (unità 17)
Worktree: G:\Sviluppo\Eton\.unita\17-pulizia-spese (path relativi a questa radice). Il diff dei brief A e B è già nell'albero, non committato.
PROGETTO: nessuno (commenti e nomi in italiano, come i file vicini)
SPECIFICA-UI: guida approvata il 2026-12-17 | docs/direzione-visiva-area-spese.md — nessun valore cambia (qui si toccano solo commenti di markup e codice C#).
WCAG: 2.1 AA (nessun cambio).

FILE DA TOCCARE (solo questi): Shared/PaginaRegistro.cs, Pages/Spese.razor, Eton.Tests/CalcoliRegistroTests.cs, Eton.Tests/CategorieSpesaTests.cs.

1. (backend-expert BE1) Shared/PaginaRegistro.cs, SuCambioSpazio (~:243-254): stessa logica, guardia leggibile. Sostituisci il blocco
       if (inCaricamento || rileggendo || ScartaCambioSpazio()) { …commento BH2-3… if (inCaricamento && caricato && Spazi.Attivo is { } nuovo && nuovo.Id != spazioMostrato) { … } return; }
   con
       if (inCaricamento)
       {
           // <commento BH2-3 di oggi, più: il ramo vale solo qui perché è il Carica in volo a rileggere lo spazio nuovo
           //  (v. il ciclo di Carica) e a rimettere caricato = true nel suo finally>
           if (caricato && Spazi.Attivo is { } nuovo && nuovo.Id != spazioMostrato)
           {
               PrimaDiRicaricare();
               caricato = false;
               StateHasChanged();
           }
           return;
       }
       if (rileggendo || ScartaCambioSpazio()) return;
   La riga successiva `if (Spazi.Attivo?.Id == spazioMostrato) return;` e il resto restano identici.

2. (conformity CF1-2) Shared/PaginaRegistro.cs: PrimaDiRicaricare la sovrascrivono Spese e SpeseTabella (Pages/SpeseTabella.razor:332). Correggi il summary di PrimaDiRicaricare (~:84 «Oggi la usa solo Spese.» → «Oggi la usano Spese e SpeseTabella.») e il paragrafo della classe (~:16-17 → «Oggi li usano SpeseTabella (tutti e due) e Spese (il secondo).»).

3. (backend-expert BE2) Pages/Spese.razor, commenti orfani dopo lo spostamento:
   a. il blocco di commento ~:313-319 che descrive 'rileggendo' (campo della base) senza dichiarazione sotto: toglilo. La sua frase propria della pagina («il riepilogo e i chip restano a schermo, e solo l'elenco delle spese cede il posto a <Scheletro>») va nel commento di markup ~:174, che oggi rimanda a «il commento su rileggendo in @code»: riscrivilo perché dica da sé quella frase e rimandi, per il campo, a Shared/PaginaRegistro.cs.
   b. il blocco ~:448-456 sopra PrimaDiRicaricare: va TENUTO (Pages/SpeseTabella.razor:327, che non si tocca, rimanda a «il commento sopra ScartaCambioSpazio» in Spese.razor), ma accorciato a un rimando: che la guardia (rileggendo) e la sua convenzione stanno in Shared/PaginaRegistro.cs, che Spese non sovrascrive più ScartaCambioSpazio, e la convenzione in una riga (chi aggiunge un percorso con un await prima di Carica() alza rileggendo prima di quell'await). Togli ciò che ripete PaginaRegistro.
   c. sposta la convenzione della riga qui sopra anche nel commento del campo `rileggendo` in Shared/PaginaRegistro.cs (~:47-49), dove vive la guardia.
   d. i commenti ~:548 e ~:558 che dicono «v. il commento sul campo»: falli puntare a Shared/PaginaRegistro.cs.

4. (conformity CF1) sposta il [Fact] Iniziale_prende_il_primo_carattere_intero_anche_con_un_emoji da Eton.Tests/CalcoliRegistroTests.cs a Eton.Tests/CategorieSpesaTests.cs, identico (nome, corpo e assert). Aggiungi lo using che serve, se serve; togli da CalcoliRegistroTests uno using rimasto senza uso, se c'è.

NON TOCCARE: nient'altro; in particolare Pages/SpeseTabella.razor, Services/, wwwroot/.
BUDGET DI COMPLESSITÀ: nessun metodo, campo o tipo nuovo; nessun cambio di comportamento.

VERIFICA: `mcp__synapse__diagnostics` sui file toccati, poi `mcp__synapse__build`/`test` con `root=G:\Sviluppo\Eton\.unita\17-pulizia-spese` (sei l'unico che scrive: puoi compilare). `dotnet build|test` in shell lo nega `hooks/build-via-synapse.ps1`; solo se il tool synapse fallisce si rilancia con `SYNAPSE_DOWN=1` davanti, detto nel resoconto. Attesi 609 test verdi.
Riporta nel formato FATTO / DEVIAZIONI / VERIFICA / NOTE.
