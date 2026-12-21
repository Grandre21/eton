UNITÀ: 34 — ESITO: FATTO

TOCCATI:
- `Eton.Tests/PrimiPassiTests.cs` → +198/−0 (nuovo)
- `Pages/Budget.razor` → +15/−3
- `Pages/Budget.razor.css` → +1/−0
- `Pages/Home.razor` → +22/−5
- `Pages/Spese.razor` → +13/−0
- `Services/PrimiPassi.cs` → +118/−0 (nuovo)
- `Shared/InvitoPrimiPassi.razor` → +103/−0 (nuovo)
- `Shared/InvitoPrimiPassi.razor.css` → +19/−0 (nuovo)
- `Shared/PannelloPrimiPassi.razor` → +599/−0 (nuovo)
- `Shared/PannelloPrimiPassi.razor.css` → +21/−0 (nuovo)

REVIEW:

    review: brief 1 (soli test), 2 e 3 — la procedura, l'invito e le tre pagine (un diff solo, revisionato insieme)
      bug-hunter      RILIEVI: 4
                      NON VERIFICABILE — per live-testing/ui-critic: aspetto e posizione del pulsante «Primi passi» in Budget e dell'invito in Home e Spese, e il comportamento di `inert` e del fuoco tra pannello e pannello della spesa.
      conformity      RILIEVI: 2
      threat-hunter   RILIEVI: 0
      backend-expert  RILIEVI: 4
      test rosso      Si_offre_solo_a_uno_spazio_senza_niente: Eton.Tests/PrimiPassiTests.cs:36:25  error CS0246: The type or namespace name 'RigaMensile' could not be found (are you missing a using directive or an assembly reference?)
      test rosso      Non_si_offre_con_una_carta_una_spesa_o_una_ricorrente: Eton.Tests/PrimiPassiTests.cs:36:25  error CS0246: The type or namespace name 'RigaMensile' could not be found (are you missing a using directive or an assembly reference?)
      test rosso      Non_si_offre_se_una_lettura_e_mancata: Eton.Tests/PrimiPassiTests.cs:36:25  error CS0246: The type or namespace name 'RigaMensile' could not be found (are you missing a using directive or an assembly reference?)
      test rosso      La_carta_si_crea_solo_se_non_ce_n_e_una: Eton.Tests/PrimiPassiTests.cs:36:25  error CS0246: The type or namespace name 'RigaMensile' could not be found (are you missing a using directive or an assembly reference?)
      test rosso      Le_righe_lasciate_vuote_non_creano_niente: Eton.Tests/PrimiPassiTests.cs:36:25  error CS0246: The type or namespace name 'RigaMensile' could not be found (are you missing a using directive or an assembly reference?)
      test rosso      Una_riga_compilata_crea_la_ricorrente_da_oggi: Eton.Tests/PrimiPassiTests.cs:36:25  error CS0246: The type or namespace name 'RigaMensile' could not be found (are you missing a using directive or an assembly reference?)
      test rosso      Un_entrata_non_prende_la_carta: Eton.Tests/PrimiPassiTests.cs:36:25  error CS0246: The type or namespace name 'RigaMensile' could not be found (are you missing a using directive or an assembly reference?)
      test rosso      Tornando_indietro_non_si_crea_due_volte: Eton.Tests/PrimiPassiTests.cs:36:25  error CS0246: The type or namespace name 'RigaMensile' could not be found (are you missing a using directive or an assembly reference?)
      test rosso      Dopo_un_errore_a_meta_si_crea_solo_cio_che_manca: Eton.Tests/PrimiPassiTests.cs:36:25  error CS0246: The type or namespace name 'RigaMensile' could not be found (are you missing a using directive or an assembly reference?)
      test rosso      Una_ricorrente_finita_si_puo_rifare: Eton.Tests/PrimiPassiTests.cs:36:25  error CS0246: The type or namespace name 'RigaMensile' could not be found (are you missing a using directive or an assembly reference?)
      test rosso      Una_riga_incompleta_si_dice: Eton.Tests/PrimiPassiTests.cs:36:25  error CS0246: The type or namespace name 'RigaMensile' could not be found (are you missing a using directive or an assembly reference?)
      test rosso      Due_righe_con_lo_stesso_nome_si_fermano: Eton.Tests/PrimiPassiTests.cs:36:25  error CS0246: The type or namespace name 'RigaMensile' could not be found (are you missing a using directive or an assembly reference?)
      test rosso      Un_nome_gia_usato_con_un_altra_cifra_si_dice: Eton.Tests/PrimiPassiTests.cs:36:25  error CS0246: The type or namespace name 'RigaMensile' could not be found (are you missing a using directive or an assembly reference?)
      test rosso      Un_passo_saltato_resta_scritto_nel_riepilogo: Eton.Tests/PrimiPassiTests.cs:36:25  error CS0246: The type or namespace name 'RigaMensile' could not be found (are you missing a using directive or an assembly reference?)
      checker         VERDETTI: fondati 6 · infondati 0 · fuori scope 0 · non verificabili 0
                      ROSSO: confermati 14 · non confermati 0 · non verificabili 0

    review: brief 4 e 5 — correzioni ai rilievi (un diff solo, revisionato insieme)
      bug-hunter      RILIEVI: 0
                      NON VERIFICABILE — per live-testing: il tempo reale tra un tocco e il ridisegno del pulsante in WebAssembly. Dice se 400 ms bastano a coprire il secondo tocco di un doppio tocco sul telefono.
      conformity      RILIEVI: 2
      threat-hunter   RILIEVI: 0
      backend-expert  RILIEVI: 2
      checker         VERDETTI: risolti 11 · non risolti 0 · non verificabili 0
                      (l'agente si corregge da sé subito sotto: «Il totale corretto è risolti 10 · non risolti 0 · non verificabili 0»)

    review: brief 6 — ritocchi di leggibilità
      bug-hunter      RILIEVI: 0
      conformity      RILIEVI: 0
      threat-hunter   RILIEVI: 0
      backend-expert  non lanciato — 1 file changed, 25 insertions(+), 13 deletions(-)
                      · 0 create mode · 0 dichiarazioni/endpoint
      checker         VERDETTI A: fondati 2 · infondati 0 · fuori scope 0 · non verificabili 0
                      VERDETTI B: risolti 3 · non risolti 0 · non verificabili 0

CONTRATTI:
- `public sealed record DatiPrimiPassi(IReadOnlyList<Card> Carte, IReadOnlyList<RecurringExpense> Regole, IReadOnlyList<CategoryBudget> Budget);` — `Services/PrimiPassi.cs:6`
- `public static bool SiOffre(IReadOnlyList<Card>? carte, IReadOnlyList<RecurringExpense>? regole, IReadOnlyList<string>? categorieUsate)` — `Services/PrimiPassi.cs:27`
- `public static IReadOnlyList<DatiRegola> DaCreare(IReadOnlyList<RigaMensile> righe, IReadOnlyList<RecurringExpense> regole, Guid? carta, DateTime oggi)` — `Services/PrimiPassi.cs:94`
- `<PannelloPrimiPassi Aperto SpazioId NomeSpazio Invocante OnChiudi OnSalvato>` — `Shared/PannelloPrimiPassi.razor:250-255`: legge da sé i dati, chi lo ospita mette `@key` sullo spazio
- `private const string ChiaveRicordo = "eton.primi-passi";` (nel browser) — `Shared/InvitoPrimiPassi.razor:29`

ADJUDICA:
- bug-hunter BH1: fondato → corretto — un doppio tocco su «Salta», «Avanti» o «Indietro» saltava due passi; la correzione del brief 4 non bastava (la pagina si ridisegna subito e il secondo tocco trova il pulsante nuovo), rifatta nel brief 5: per 400 ms dopo un cambio di passo i tocchi sul piede si ignorano — `private Task DalPiede(Func<Task> azione) => Environment.TickCount64 - cambiatoAlle < FinestraDoppioTocco ? Task.CompletedTask : azione();` — verificato: risolto — Shared/PannelloPrimiPassi.razor:418 (oggi :420)
- bug-hunter BH2: fondato → corretto — in Spese una rilettura fallita chiudeva la procedura aperta — `<InvitoPrimiPassi @key="Spazi.Attivo.Id"` fuori dal ramo dei dati letti — verificato: risolto — Pages/Spese.razor:282-283
- bug-hunter BH3: fondato → corretto — una carta sparita nel frattempo veniva sostituita in silenzio; ora ci si ferma e lo si dice — `if (CartaMostrata() != cartaPrima)` — verificato: risolto — Shared/PannelloPrimiPassi.razor:506-510 (oggi :518)
- bug-hunter BH4: fondato → corretto — l'invito non vede chi ha segnato solo entrate o solo un tetto; comportamento tenuto, limite scritto nel `<summary>` e in DA RATIFICARE — `/// entrate, o solo un tetto, può ancora vedere l'invito nei mesi vuoti.</summary>` — verificato: risolto — Services/PrimiPassi.cs:25-26
- conformity CC1: fondato → corretto — altezze minime di 44px più basse di quelle dell'app (48px), tolte — `min-height: 44px;` — verificato: risolto — Shared/PannelloPrimiPassi.razor.css:15-18 e Shared/InvitoPrimiPassi.razor.css:17-19
- conformity CC2: fondato → corretto — nome diverso dal resto del progetto — `@inject BudgetRepository Budget` — verificato: risolto — Shared/PannelloPrimiPassi.razor:5
- backend-expert BE1: fondato → corretto — conferma troppo lunga, controlli in un metodo a parte — `if (await Controlla() is { } autore)` — verificato: risolto — Shared/PannelloPrimiPassi.razor:445
- backend-expert BE2: fondato → corretto — tre casi numerati ora hanno un nome — `private enum CasoCarta { GiaScelta, DaCreare, DaScegliere }` — verificato: risolto — Shared/PannelloPrimiPassi.razor:287
- backend-expert BE3: fondato → corretto — ripiego irraggiungibile tolto — `if (nome.Length == 0) return "Un'altra: scrivi il nome.";` — verificato: risolto — Services/PrimiPassi.cs:72-73
- backend-expert BE4: fondato → corretto — la riga libera si rinnova invece di svuotarsi campo per campo — `righe = [.. righe.Where(r => !r.Libera), new RigaMensile { Libera = true }];` — verificato: risolto — Shared/PannelloPrimiPassi.razor:570
- conformity CC1-2: fondato → corretto — campo in cima e soglia con un nome — `private const long FinestraDoppioTocco = 400;` — verificato: risolto — Shared/PannelloPrimiPassi.razor:281-283
- conformity CC2-2: fondato → corretto — adattatore ripetuto quattro volte nel markup — `@onclick="() => DalPiede(Avanti)"` — verificato: risolto — Shared/PannelloPrimiPassi.razor:236 (e :220, :228, :231)
- backend-expert BE1-2: fondato → corretto — la carta mostrata si decideva in due punti — `string? CartaMostrata() => indice switch` — verificato: risolto — Shared/PannelloPrimiPassi.razor:495-500 e :518
- backend-expert BE2-2: fondato → corretto — lo stesso di CC2-2 — `private Task Avanti()` — verificato: risolto — Shared/PannelloPrimiPassi.razor:236 (e :220, :228, :231)

FUORI SCOPE:
- In «Carte e budget» una rilettura fallita chiude la procedura aperta, come già succede agli altri pannelli di quella pagina: ciò che è confermato resta salvato. Non cambiato, perché riguarda tutta la pagina.

GATE: `mcp__synapse__test root=G:\Sviluppo\Eton\.unita\34-primi-passi` → test: 0 failed, 788 passed, 0 skipped — 17.4s (772 di main più 16 casi nuovi)

SCOSTAMENTI:
- Nessun file fuori perimetro. Nessuna migration, nessuna scrittura in produzione. Nessuna domanda al capo.
- `mcp__synapse__diagnostics` non utilizzabile (vulnerabilità nota di `Microsoft.Extensions.Validation` 10.0.10): la verifica è la compilazione dei test.
- I test provano i calcoli (quando si offre, cosa crea, niente doppioni). La sequenza rilettura-scrittura-rilettura del pannello è stata solo letta dai revisori.
- Due persone che confermano lo stesso passo nello stesso istante possono ancora creare un doppione: il controllo è una rilettura appena prima di scrivere, non un vincolo del database (servirebbe una migration, esclusa dal mandato).
- §7 alla sessione con l'utente: **niente è stato provato nel browser**; `live-testing` e `ui-critic` non lanciati qui per lo stesso motivo (il metro c'è: la guida approvata). NON VERIFICABILE, da provare:
  1. spazio vuoto: l'invito compare in Home e in Spese, e sparisce dopo la prima carta, spesa o ricorrente;
  2. «Non mostrarmelo più»: non torna ricaricando; la procedura si apre ancora da «Primi passi» in «Carte e budget»;
  3. i quattro passi fino in fondo, poi saltandoli tutti, poi tornando indietro: niente doppioni;
  4. uscire a metà e riaprire: ciò che era confermato c'è, e non si ricrea;
  5. rete spenta durante una conferma, poi riaccesa: messaggio chiaro, e una nuova conferma crea solo ciò che manca;
  6. uno spazio con carte ma senza principale: il primo passo chiede quale usare, non ne crea un'altra;
  7. una ricorrente col giorno di oggi: la prima si segna subito, come dice il testo;
  8. un tetto con la sua carta;
  9. «Segna la prima spesa»: si apre il pannello con la carta principale già scelta e il fuoco nel posto giusto;
  10. doppio tocco rapido su «Salta» e «Avanti», sul telefono: si va avanti di un passo solo;
  11. tastiera (Tab, Maiusc+Tab, Escape), aspetto e posizione dell'invito e del pulsante, i due campi affiancati su schermo stretto.

DECISIONI DELL'UTENTE QUI: nessuna

DA RATIFICARE (per tutte la raccomandazione è tenerle):
- L'invito compare solo se carte, spese e ricorrenti si sono lette e sono vuote; una carta archiviata o eliminata conta come «già usato». Chi ha segnato solo entrate o solo un tetto può ancora vederlo nei mesi vuoti. Si cambia in `PrimiPassi.SiOffre`.
- «Non mostrarmelo più» vale per il browser, quindi per tutti gli spazi aperti da lì. Si cambia nella chiave di `Shared/InvitoPrimiPassi.razor`.
- Le uscite di ogni mese si tolgono dalla carta principale; le entrate, come lo stipendio, non cambiano il saldo della carta, e il testo lo dice. Si cambia in `PrimiPassi.DaCreare`.
- Le ricorrenti partono da oggi; se il giorno scelto è oggi, la prima si segna subito, e il testo lo dice.
- Categorie delle righe pronte: affitto e bollette in Casa, abbonamenti in Svago, stipendio in Stipendio, la riga libera in Altro. Si cambia in `PrimiPassi.RigheNuove`.
- «Segna la prima spesa» e la chiusura stanno nella stessa schermata: la persona fa un passo in meno.
- Il pannello della spesa sceglie la carta da sé (la principale, o quella del budget della categoria): la procedura non gliela impone.
- A ogni passo il fuoco va sulla domanda e non sul primo campo, così sul telefono la tastiera non copre la spiegazione.
- Se la carta principale c'è già, il primo passo la mostra e non ne crea altre.
- Una riga libera con lo stesso nome di una ricorrente esistente ma con cifra o giorno diversi si ferma con un avviso, invece di creare un doppione. Le righe pronte già segnate non si mostrano.
- Per 400 millesimi di secondo dopo un cambio di passo i pulsanti in fondo non rispondono, contro il doppio tocco. Si cambia in `FinestraDoppioTocco`.

SEGNALAZIONI: nessuna

NOTE: spese-un-componente-con-pannello-aperto--2294fd4d (resta su questo PC, non è nel commit)

COMMIT: 4d1dc31554b1752a9562b942e74fa2d7fc6a4851
