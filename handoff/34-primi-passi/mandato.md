UNITÀ: 34 — «Primi passi»: la procedura guidata per chi inizia
CAPO: COORIDNATORE ETON

OBIETTIVO: chi apre l'area spese per la prima volta viene accompagnato a impostare il minimo e a partire da oggi, senza
dover ricostruire il passato. Parole dell'utente (2026-12-21, chat): «metterei varie procedure guidate per le persone
che iniziano a usare eton, specialmente sulle spese, cosi da non ritrovarsi con un mondo di cose da segnare».

COSA DEVE ESSERE VERO:
- Una procedura a passi, sul modello di «Allinea tutto» (`Shared/PannelloAllineaTutto.razor`): ogni conferma salva
  subito, ogni passo si salta, si torna indietro e si esce a metà senza perdere ciò che è confermato.
  1. «Dove tieni i soldi?»: nome della carta e saldo di oggi. Crea la carta principale.
  2. «Cosa esce o entra da solo ogni mese?»: righe già pronte (affitto, bollette, abbonamenti, stipendio) da completare
     con importo e giorno, più una libera. Crea le ricorrenti; da lì si segnano da sole.
  3. «Vuoi un tetto per qualcosa?»: un budget, con la sua carta se c'è (unità 32).
  4. «Segna la prima spesa»: apre il pannello con la carta già scelta.
  La chiusura dice in chiaro che non serve segnare tutto e che una volta al mese si allinea il saldo vero.
- Parte da un pulsante negli stati vuoti di Home e Spese quando lo spazio non ha carte, spese né ricorrenti; non si
  apre da sola. «Non mostrarmelo più» resta nel browser, come fa `Shared/Tutorial.razor`.
- Resta richiamabile dopo, da un punto discreto della pagina «Carte e budget».
- Rifarla o tornare indietro non crea doppioni di ciò che è stato confermato.
- Nessuna migration. Testi semplici, senza gergo; scelte in `DA RATIFICARE`.

PERIMETRO: componenti nuovi in `Shared/`, `Pages/Home.razor`, `Pages/Spese.razor`, `Pages/Budget.razor` coi loro `.css`,
un file nuovo in `Services/` per i calcoli puri · test in `Eton.Tests/` · `handoff/34-primi-passi/`. Un file fuori elenco
che serve davvero va dichiarato in `SCOSTAMENTI`.
NON TOCCARE: `supabase/`, `docs/`, `Services/Calcoli*.cs` esistenti, `Pages/Profile.razor`, `Pages/Benvenuto.razor`,
`handoff/PIANO.md`, `handoff/CODA.md`. Non scrivere nel database di produzione.

STATO: unità 30-33 unite su main prima del tuo lancio; resoconti nelle loro cartelle in `handoff/`. Analisi in
`handoff/analisi-2026-12-21/semplicita.md`.

GATE: `mcp__synapse__test` verde (il numero che trovi su main, più i nuovi: quando la procedura si offre e quando no;
passi saltati; nessun doppione tornando indietro). La build la lancia solo la tua sessione, non gli implementer. §7
alla sessione con l'utente: l'app locale punta al Supabase di produzione; i punti da provare in `SCOSTAMENTI` come NON
VERIFICABILE. | BUDGET: 4 M tok_eq
RESOCONTO IN: G:\Sviluppo\Eton\.unita\34-primi-passi\handoff\34-primi-passi\resoconto.md
PARTI COMUNI: prima di cominciare, e di nuovo dopo ogni compaction, leggi per intero con Read
C:\Users\Andre!\.claude\architettura-sessioni\cartella-unita.md. La sua sezione «Le parti comuni del
mandato» — la domanda al capo, il lavoro nuovo, la forma del resoconto — vale come scritta in
questo mandato, e non è facoltativa.
