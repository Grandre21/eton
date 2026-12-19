BRIEF C — correzione del rilievo backend-expert BE1 sul brief B

PROGETTO: nessun CLAUDE.md di progetto; commenti in italiano. Repository G:\Sviluppo\Eton.

In Services/CalcoliPassaggi.cs la validazione della regola settimanale (Weekday presente e 1..7, IntervalWeeks 1..2) è copiata uguale in Date (righe ~45-50) e in Cadenza (righe ~124-128). Estrai un solo metodo privato statico, sotto GiornoIso:

    // Il giorno della settimana di una regola settimanale, dopo aver controllato giorno (1..7) e intervallo (1..2).
    private static int GiornoSettimanaValido(CardTransferRule r)
    {
        var giorno = r.Weekday ?? throw new ArgumentOutOfRangeException(nameof(r), "Una regola settimanale ha il giorno della settimana.");
        ArgumentOutOfRangeException.ThrowIfLessThan(giorno, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(giorno, 7);
        ArgumentOutOfRangeException.ThrowIfLessThan(r.IntervalWeeks, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(r.IntervalWeeks, 2);
        return giorno;
    }

e usalo in Date (`var giornoSettimana = GiornoSettimanaValido(r);`) e in Cadenza (`var giorno = GiornoSettimanaValido(r);`), togliendo le righe copiate. Il summary di Cadenza che dice «Stessa validazione di Date» resta vero. Nessun altro cambiamento; nessun altro file. Non toccare supabase/, docs/, handoff/.

verifica: `mcp__synapse__diagnostics` su Services/CalcoliPassaggi.cs, poi `mcp__synapse__test` (suite intera; oggi 696 verdi); `dotnet build|test` in shell lo nega `hooks/build-via-synapse.ps1`, e solo se il tool synapse fallisce si rilancia con `SYNAPSE_DOWN=1` davanti, detto nel resoconto.

Rispondi nel formato FATTO / DEVIAZIONI / VERIFICA / NOTE (oppure BLOCKED:).
