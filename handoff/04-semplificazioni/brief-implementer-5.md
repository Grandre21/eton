BRIEF 5 — Due correzioni sul brief 1

Worktree: G:\Sviluppo\Eton\.unita\04-semplificazioni (tool synapse: root=G:\Sviluppo\Eton\.unita\04-semplificazioni)
PROGETTO: nessuno. SPECIFICA-UI: guida approvata il 2026-12-06 | docs/direzione-visiva.md (nessuno stile nuovo). WCAG: 2.1 AA

File da toccare (solo questi): Services/CalcoliRicorrenti.cs, Pages/RicorrenteEdit.razor

1. Services/CalcoliRicorrenti.cs:198, summary di `Stato`: nomina tutto ciò che restituisce, in una riga:
   «La prossima rata, il residuo (prossima compresa), la data dell'ultima rata e quante ne restano; la rata di oggi conta come già pagata.»

2. Pages/RicorrenteEdit.razor ~117-120, la riga `<p class="spiega">… pagate su … · Ultima rata: … · ne restano …</p>`:
   mostrala solo a piano partito: condizione `Bloccato && CalcoliRicorrenti.Stato(conflitto ?? regola!, DateTime.Today) is { } statoPiano`
   (`Bloccato` è a RicorrenteEdit.razor ~345). Perché: prima della partenza «Numero di rate» si può ancora cambiare, e la riga, che legge il piano salvato,
   contraddirebbe il paragrafo subito sopra («12 rate da …» contro «0 pagate su 10»). Un commento di una riga lo dice.

NON toccare: ogni altro file. Budget di complessità: nessun codice nuovo oltre la condizione.
Verifica: `mcp__synapse__diagnostics` sui file toccati, poi `mcp__synapse__build` e `mcp__synapse__test` con root=G:\Sviluppo\Eton\.unita\04-semplificazioni (sei l'unico che compila ora); `dotnet build|test` in shell lo nega `hooks/build-via-synapse.ps1`.
Rispondi nel formato FATTO / DEVIAZIONI / VERIFICA / NOTE.
