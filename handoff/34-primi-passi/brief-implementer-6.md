# Brief 6 — tre ritocchi di leggibilità

PROGETTO: nessuno (il repository non ha un CLAUDE.md di progetto)
RADICE: G:\Sviluppo\Eton\.unita\34-primi-passi
FILE DA MODIFICARE: solo `Shared/PannelloPrimiPassi.razor`. Comportamento identico. Nessuna build, nessun test, nessun commit: li fa la sessione.
SPECIFICA-UI: guida approvata il 2026-12-17 | docs/direzione-visiva-area-spese.md — nessun cambio d'aspetto.
WCAG: 2.1 AA

- **CC1-2** Il campo `cambiatoAlle` (riga 407) sale nel blocco dei campi in cima a `@code`, vicino a `apreLaSpesa`, col suo commento; la soglia diventa
  `private const long FinestraDoppioTocco = 400;` lì accanto, in millisecondi. `DalPiede` resta dov'è.
- **CC2-2 e BE2-2** `Avanti` e `Indietro` tornano `Task` (`return Task.CompletedTask;`), così i quattro pulsanti scrivono `@onclick="() => DalPiede(Avanti)"` e
  `@onclick="() => DalPiede(Indietro)"`. In `Conferma`: `if (riuscita) await Avanti();`.
- **BE1-2** In `Controlla` (righe 490-510) la carta mostrata si decide in un posto solo, con una funzione locale:

      // La carta che il passo mostra come scelta, null se non ne mostra.
      string? CartaMostrata() => indice switch
      {
          0 when Caso(dati!) == CasoCarta.DaScegliere => cartaScelta,
          2 => cartaTetto,
          _ => null,
      };

  chiamata prima di `Leggi()` (`var cartaPrima = CartaMostrata();`) e dopo il controllo su `Caso(d) != mostrato` (`if (CartaMostrata() != cartaPrima)`), con lo stesso
  messaggio. Il commento che dice perché ci si ferma resta.

BUDGET DI COMPLESSITÀ: nessun tipo e nessun membro nuovo oltre alla costante.
