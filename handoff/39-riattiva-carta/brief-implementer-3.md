# Brief 3 — la correzione

ROOT: G:\Sviluppo\Eton\.unita\39-riattiva-carta (worktree). PROGETTO: nessuno.
FILE DA TOCCARE: `Services/CalcoliPassaggi.cs`, `Services/PassaggiRepository.cs`, `Services/CarteRepository.cs`,
`Shared/PannelloCarta.razor`, `Pages/Budget.razor`. NON TOCCARE: i test, `Services/CalcoliCarte.cs`, `supabase/`,
`wwwroot/`, `docs/`. Le firme e i testi esatti sono in `handoff/39-riattiva-carta/brief-implementer-2.md`, sezione «Firme».

## Il difetto
Una regola ferma non avanza `MaterializedThrough`; quando la carta torna attiva `Dovuti` genera insieme tutti i periodi saltati.
Rimedio: prima di riattivare la carta si porta avanti il watermark delle sue regole ferme. In quest'ordine: se una scrittura
fallisce, la carta resta archiviata e niente parte.

## CalcoliPassaggi.cs
- `DaSaltare`, dopo `MotivoFermo`: usa `MotivoFermo`, `Date(r, r.StartsOn, oggi)` e `Periodo`. Il watermark non torna mai indietro.
- `AvvisiArchiviazione`, in fondo. «Come se la carta fosse attiva»: `MotivoFermo` su `dati.Carte` con la carta sostituita da
  una `new Card { Id, FundId, ParentId }` (mai mutare la carta letta). Cadenza con `Cadenza(r)`. Mese con `CalcoliBudget.PrimoDelMese`.

## PassaggiRepository.cs
- `public async Task SaltaFermiAsync(Guid spazioId, Guid cartaId, IReadOnlyList<Card> carte, DateTime oggi)`: rilegge le regole
  con `ElencaAsync`, e per ogni voce di `DaSaltare` scrive il watermark. Nessun try/catch: un errore deve risalire.
- La scrittura del watermark di `GeneraAsync` (righe 157-161) diventa un metodo privato usato da entrambi.

## CarteRepository.cs
- `DopoAverSaltato` (statico, accanto a `Esito`). La versione si controlla PRIMA di saltare: se un'altra persona ha già
  riattivato la carta, le sue regole girano e i loro arretrati non vanno persi. Dillo in un commento breve.
- `ArchiviaAsync`: con `archiviata == true` resta com'è; con `false` l'UPDATE passa da `DopoAverSaltato`, con `LeggiAsync(cartaId)`
  e un `salta` che chiama `_passaggi.SaltaFermiAsync(carta.SpaceId, carta.Id, await ElencaAsync(carta.SpaceId), DateTime.Today)`.
- `AggiornaAsync`: con `cambioTipo` non null, stesso passaggio (spostare una sezione può far cadere «verso un'altra carta»);
  senza `cambioTipo` resta com'è. `ControllaTipo` resta prima di ogni accesso. Aggiorna i `<summary>`.

## Budget.razor e PannelloCarta.razor
- Nuovo parametro del pannello `IReadOnlyList<string> Avvisi` (default `[]`), con `<summary>` come i vicini (`:159-160`).
- In `Budget.razor` una proprietà accanto a `MotivoArchiviazioneBloccata` (`:377-379`), stesso schema: con `cartaInGestione` e
  `datiCarte` non null chiama `AvvisiArchiviazione(c.Id, dati, budget, DateTime.Today)`, altrimenti `[]`; passata a `:291-296`.
- Nel pannello, dentro `pannello-staccato` dopo il `<p class="spiega">` di `:115`, un `<p class="spiega">` per avviso, solo se
  `MotivoArchiviazioneBloccata` è null.

SPECIFICA-UI: guida approvata il 2026-12-06 | docs/direzione-visiva.md — testo di servizio: classe esistente `.spiega`
(`--t-sm` 13px, `--testo-tenue` #a1a1a1). Nessuno stile nuovo, nessun colore nuovo.
WCAG: 2.1 AA

BUDGET DI COMPLESSITÀ: nessun tipo nuovo; solo i metodi nominati qui più il privato del watermark; commenti in italiano e brevi.
VERIFICA: `mcp__synapse__diagnostics` sui file toccati (root=il worktree). NON lanciare build né test: li lancia la sessione.
