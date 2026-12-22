UNITÀ: 39 — Carte archiviate e trasferimenti automatici
CAPO: COORIDNATORE ETON

OBIETTIVO: archiviare e riattivare una carta non sposta soldi a sorpresa, e prima di archiviarla si sa che cosa si
ferma. Parole dell'utente (2026-12-21, chat): «voglio che finiamo di sistemare i problemi che ci sono sul progetto».

IL DIFETTO, letto nel codice e mai riprodotto: `Services/CalcoliPassaggi.cs:84-98` (`Dovuti`) salta le regole ferme
(`MotivoFermo`), ma il loro watermark `MaterializedThrough` non avanza mentre sono ferme
(`Services/PassaggiRepository.cs:108-162` lo scrive solo per i gruppi dovuti). Quando la carta torna attiva,
`Dovuti` riparte da `StartsOn` e genera insieme tutti i periodi saltati.

COSA DEVE ESSERE VERO:
- Prima un test rosso che riproduce il recupero dei periodi arretrati. Se non accade, non correggere e scrivi perché.
- Riattivata una carta, le sue regole (in partenza e in arrivo) riprendono dalla prima data dopo la riattivazione: i
  periodi trascorsi mentre erano ferme non si generano mai. I trasferimenti già scritti e le regole di altre carte non
  cambiano. Vale anche con due persone nello stesso spazio, e se una scrittura fallisce a metà non resta una carta
  attiva con gli arretrati pronti a partire.
- Una regola che non è ferma e ha periodi arretrati solo perché nessuno ha aperto l'app li genera ancora, come oggi.
- Le altre cause di `MotivoFermo` (carta alimentata da un fondo, sezione verso un'altra carta) hanno lo stesso
  recupero quando la causa cade: se la stessa correzione le copre senza complicarsi, bene; se no, `FUORI SCOPE`.
- `Shared/PannelloCarta.razor`, sotto «Archivia la carta»: quando ce ne sono, dice in parole semplici quali
  trasferimenti automatici si fermano e quale budget resta con una carta archiviata. Sotto «Riattiva la carta»: che
  i trasferimenti riprendono dalla prossima data, senza recuperare quelli saltati. Frasi brevi, niente se non serve.
- Preferita una soluzione senza migration. Se ti pare indispensabile, fermati e chiedi al capo.

PERIMETRO: `Services/CalcoliPassaggi.cs`, `Services/PassaggiRepository.cs`, `Services/CarteRepository.cs`,
`Shared/PannelloCarta.razor`, `Pages/Budget.razor` · test in `Eton.Tests/` · `handoff/39-riattiva-carta/`. Un file
fuori elenco che serve davvero va dichiarato in `SCOSTAMENTI`.
NON TOCCARE: `supabase/`, `docs/`, `wwwroot/`, `Program.cs`, `handoff/direzione-visiva/`, `handoff/PIANO.md`,
`handoff/CODA.md`. Nessuna dipendenza. Non scrivere nel database di produzione.

STATO: unità 30-38 unite su main prima del tuo lancio, 827 test verdi.

GATE: `mcp__synapse__test` verde (827 più i nuovi). La build la lancia solo la tua sessione, non gli implementer. §7
alla sessione con l'utente: i punti da provare in `SCOSTAMENTI` come NON VERIFICABILE. | BUDGET: 1 M tok_eq
RESOCONTO IN: G:\Sviluppo\Eton\.unita\39-riattiva-carta\handoff\39-riattiva-carta\resoconto.md
PARTI COMUNI: prima di cominciare, e di nuovo dopo ogni compaction, leggi per intero con Read
C:\Users\Andre!\.claude\architettura-sessioni\cartella-unita.md. La sua sezione «Le parti comuni del
mandato» — la domanda al capo, il lavoro nuovo, la forma del resoconto — vale come scritta in
questo mandato, e non è facoltativa.
