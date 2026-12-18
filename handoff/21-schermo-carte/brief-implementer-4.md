BRIEF implementer 4 — unità 21: correzioni della review del brief 3

Root del worktree: G:\Sviluppo\Eton\.unita\21-schermo-carte. Il brief 3 (handoff/21-schermo-carte/brief-implementer-3.md)
è già applicato: leggilo per il contesto. Un altro implementer scrive ancora Pages/Budget.razor(+.css),
Shared/PannelloCarta.razor, Shared/PannelloTrasferimento.razor, Pages/Home.razor, Shared/NavigazioneSpese.razor: NON
toccarli. NON compilare e NON lanciare test.
PROGETTO: nessun CLAUDE.md di progetto. SPECIFICA-UI e WCAG come nel brief 3 (nessun cambio di aspetto qui).
WCAG: 2.1 AA
File di questo brief: Shared/SegnaSpesa.cs, Shared/PannelloSpesa.razor, Pages/SpesaEdit.razor, Pages/Spese.razor. Nient'altro.

1. (bug-hunter BH1) Shared/PannelloSpesa.razor, LeggiPagateConAsync (~:440-441): un fondo la cui carta collegata è
   archiviata sparisce dalle opzioni (CalcoliCarte.Elenco senza archiviate lo esclude: Services/CalcoliCarte.cs:51-52),
   e «Segna una spesa dal fondo» salva la spesa senza fondo. Correzione:
   `voci = CalcoliCarte.Elenco(spazio, new DatiCarte(carte, regole, [], []), conArchiviate: true).Where(v => !v.Archiviata || v.Fondo is not null).ToList();`
   (le carte archiviate normali restano fuori, i fondi restano sempre). Poi, PRIMA del controllo «se non c'è torna
   Nessuna»: se `pagataCon` è una carta (`PagataCon.Leggi(pagataCon).Carta is { } c`) e una voce ha `v.Carta?.Id == c`,
   `pagataCon = PagataCon.Valore(v)` (una carta collegata a un fondo si sceglie come il suo fondo).
   Stesso filtro in Pages/SpesaEdit.razor, proprietà Opzioni (~:262-271): Elenco con `conArchiviate: true` e lo stesso
   `.Where(...)`; la voce della carta archiviata già collegata resta aggiunta come oggi.

2. (bug-hunter BH3) Pages/SpesaEdit.razor: `nonLetti` torna a dipendere SOLO dalle regole (come prima del brief 3). Se
   falliscono solo le carte: `carte = []`, e il campo resta con Nessuna e i fondi; SOLO se in più la spesa ha già una
   carta (`spesa.CardId is not null`) vale il comportamento di «non letti» (frase «Non sono riuscito a leggere carte e
   fondi dello spazio: il collegamento resta com'è.» e salvataggio con i valori della spesa). Rendi la frase visibile
   anche quando il select non c'è: oggi sta dentro `if (CampoPagataConVisibile)` e con il campo nascosto non compare.
   Usa due campi con nomi che dicono cosa (rilievo BE5): `regoleNonLette`, `carteNonLette`; la variabile locale non deve
   differire da un campo per una lettera (`letturaFallita` o simile).

3. (bug-hunter BH2 + backend-expert BE3) Pages/Spese.razor, try delle carte (~:545-556):
   - i nomi delle carte (`voci`) vengono da `Carte.ElencaAsync(attivo.Id)` a OGNI lettura, in un try loro: `voci =
     CalcoliCarte.Elenco(attivo.Id, new DatiCarte(carte, [], [], []), conArchiviate: true)` (servono solo i nomi), un
     errore lascia `voci = []`;
   - il saldo della principale si legge con `LeggiDatiAsync` in un try SEPARATO e solo quando serve: se fra le carte
     lette c'è una principale non archiviata, e solo se `datiCartePer != attivo.Id` (campo `Guid? datiCartePer`; il cambio
     di spazio e il ritorno di una spesa segnata o modificata — l'handler dell'evento Segnata della pagina, se c'è —
     lo rimettono a null). Poi `principale = CalcoliCarte.Elenco(attivo.Id, dati).FirstOrDefault(v => v.Principale)`
     (BE3: una sola chiamata a Elenco, non due). Errore → `principale = null`, Diagnostica.ErroreGestito. Se la principale
     non c'è più fra le carte lette, `principale = null` anche se la cache c'era.

4. (backend-expert BE1) Pages/SpesaEdit.razor, getter Opzioni: riscrivi le condizioni con al più due fatti l'una, come qui:
       var occorrenza = spesa.RecurringId is not null;
       if (occorrenza) voci.RemoveAll(v => v.Fondo is not null);
       var fondoAttuale = occorrenza ? null : regole.FirstOrDefault(r => r.Id == spesa.FundId);
       if (fondoAttuale is not null && voci.All(v => v.Fondo?.Id != fondoAttuale.Id)) voci.Add(new VoceCarta(null, fondoAttuale, 0));
       var cartaAttuale = carte.FirstOrDefault(c => c.Id == spesa.CardId);
       if (cartaAttuale is not null && voci.All(v => v.Carta?.Id != cartaAttuale.Id)) voci.Add(new VoceCarta(cartaAttuale, null, 0));
   e nel markup calcola `var opzioni = Opzioni;` una volta in testa al blocco del campo invece di richiamarla più volte.

5. (backend-expert BE2) Shared/SegnaSpesa.cs, in PagataCon: `public static string Spiega(VoceCarta v)` con le due frasi
   oggi duplicate in Shared/PannelloSpesa.razor (~:108-110) e Pages/SpesaEdit.razor (~:166-168); i due .razor fanno
   `<p class="spiega">@PagataCon.Spiega(scelta)</p>`. Se l'etichetta «(fondo)» dell'opzione è calcolata in due posti,
   portala anche lei in PagataCon (`public static string Etichetta(VoceCarta v)`), usata da entrambi.

6. (backend-expert BE4) Shared/SegnaSpesa.cs, PagataCon: costanti private `PrefissoFondo = "fondo:"`, `PrefissoCarta =
   "carta:"` usate in Valore e in Leggi, con `AsSpan(Prefisso….Length)` al posto del 6.

BUDGET DI COMPLESSITÀ: nessun tipo nuovo; al più due metodi statici nuovi in PagataCon (Spiega, Etichetta); nessun file nuovo.

verifica: `mcp__synapse__diagnostics` sui file toccati se disponibile; NON build/test (li lancia la sessione).

Ritorno: FATTO (file:line) / DEVIAZIONI / VERIFICA / NOTE, oppure BLOCKED: <domanda>.
