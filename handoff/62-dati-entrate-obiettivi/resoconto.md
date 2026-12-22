UNITÀ: 62 — ESITO: FATTO

TOCCATI:
- `Eton.Tests/ApiAgenteTests.cs` → +28/−5
- `Eton.Tests/CalcoliObiettivoTests.cs` → +56/−0 (nuovo)
- `Eton.Tests/CalcoliSpendibileTests.cs` → +425/−0 (nuovo)
- `Eton.Tests/EntrateSuCartaTests.cs` → +121/−0 (nuovo)
- `Models/Card.cs` → +7/−1
- `Models/RecurringExpense.cs` → +1/−2 (solo commento)
- `Services/CalcoliCarte.cs` → +13/−10
- `Services/CalcoliObiettivo.cs` → +27/−0 (nuovo)
- `Services/CalcoliSpendibile.cs` → +71/−0 (nuovo)
- `Services/CarteRepository.cs` → +18/−0
- `Services/ExpenseRepository.cs` → +1/−0 (solo commento)
- `docs/sql/2026-12-22_entrate-su-carta_in_produzione-supabase.sql` → +224/−0 (nuovo)
- `docs/sql/2026-12-22_obiettivi-da-parte_in_produzione-supabase.sql` → +115/−0 (nuovo)
- `supabase/migrations/20261222200000_entrate_su_carta.sql` → +222/−0 (nuovo)
- `supabase/migrations/20261222300000_obiettivi_da_parte.sql` → +113/−0 (nuovo)
- `handoff/35-api-agente/verifica-api-agente.sql` → +31/−8
- `handoff/62-dati-entrate-obiettivi/verifica-entrate-obiettivi.sql` → +459/−0 (nuovo)
- `handoff/62-dati-entrate-obiettivi/brief-implementer-1.md`, `-2.md`, `-3.md` (nuovi)

REVIEW:

    review: 1 — SQL, script e verifiche
      bug-hunter      RILIEVI: 0
      conformity      RILIEVI: 0
      threat-hunter   RILIEVI: 0
      backend-expert  RILIEVI: 3
      checker         nessuna istruttoria

    review: 2 — calcoli C# e test (con le correzioni del brief 3)
      bug-hunter      RILIEVI: 2
      conformity      RILIEVI: 1
      threat-hunter   RILIEVI: 0
      backend-expert  RILIEVI: 1
      test rosso      Un_entrata_con_carta_alza_il_saldo: Assert.Equal() Failure: Values differ Expected: 150 Actual:   100
      test rosso      Prima_del_saldo_iniziale_e_esclusa_e_nel_giorno_stesso_e_contata: Assert.Equal() Failure: Values differ Expected: 125 Actual:   100
      test rosso      Il_movimento_ha_importo_positivo_la_descrizione_e_conta_fra_le_entrate_della_persona: Assert.Single() Failure: The collection was empty
      test rosso      Un_rabbocco_vede_il_saldo_alzato_della_carta_di_arrivo: Assert.Equal() Failure: Values differ Expected: 70 Actual:   100
      test rosso      CalcoliSpendibileTests: Eton.Tests/CalcoliSpendibileTests.cs:50:20  error CS0246: The type or namespace name 'Spendibile' could not be found
      test rosso      CalcoliObiettivoTests: Eton.Tests/CalcoliObiettivoTests.cs:16:24  error CS0103: The name 'CalcoliObiettivo' does not exist in the current context
      checker         VERDETTI: fondati 3 · infondati 0 · fuori scope 0 · non verificabili 0
                      ROSSO: confermati 6 · non confermati 0 · non verificabili 0
      test rosso      Una_ricarica_di_fondo_scaduta_e_non_scritta_sta_fra_le_non_contate: Assert.Single() Failure: The collection was empty
      test rosso      Un_trasferimento_futuro_che_porta_soldi_da_fuori_dalle_carte_contate_non_si_conta: Assert.Equal() Failure: Values differ Expected: 100 Actual:   330
      checker         VERDETTI: risolti 5 · non risolti 0 · non verificabili 0
                      ROSSO: confermati 2 · non confermati 0 · non verificabili 0

CONTRATTI (per 63, 64, 65):

«Puoi ancora spendere» — `Services/CalcoliSpendibile.cs:6` e `:22`

```csharp
public sealed record Spendibile(decimal Saldi, IReadOnlyList<Expense> Fisse, IReadOnlyList<PassaggioDovuto> Passaggi,
    IReadOnlyList<Expense> NonContate, DateTime FinoAl, DateTime SaldoControllatoIl)
    // più: decimal TotaleFisse, decimal TotalePassaggi, decimal Cifra (Saldi − TotaleFisse − TotalePassaggi), bool SottoZero
public static Spendibile? CalcoliSpendibile.Calcola(Guid spazioId, DatiCarte dati, DateTime oggi)
```

- `null` = nessuna carta di pagamento attiva. `dati` è quello di `CarteRepository.LeggiDatiAsync`.
- `NonContate` = fisse senza una carta contata, ricariche dei fondi comprese. `SaldoControllatoIl` = la data più vecchia.

Obiettivo — `Services/CalcoliObiettivo.cs:6` e `:12`

```csharp
public sealed record StatoObiettivo(decimal Manca, decimal? AlMese);
public static StatoObiettivo? CalcoliObiettivo.Stato(Card carta, decimal saldo, DateTime oggi)
```

- `null` = nessun obiettivo; `Manca` 0 = raggiunto; `AlMese` null = manca la data, è passata, o l'obiettivo è raggiunto.

Campi nuovi — `Models/Card.cs:53` e `:55`; scrittura `Services/CarteRepository.cs:243`

```csharp
[Column("goal_amount", ignoreOnInsert: true)] public decimal? Obiettivo { get; set; }
[Column("goal_on", ignoreOnInsert: true)] public DateTime? ObiettivoEntro { get; set; }
public async Task<bool> AggiornaObiettivoAsync(Guid cartaId, decimal? obiettivo, DateTime? entro)
```

- Tutti e due null tolgono l'obiettivo. Solo sui salvadanai (`kind = 'risparmio'`). Una carta nuova nasce senza: si scrive con un
  secondo passo dopo la creazione. Non esisteva niente di equivalente da riusare.
- `agent_add_movement`: firma identica.

CHE COSA DEVE TOGLIERE O CAMBIARE LA 63 (l'azzeramento è rimasto, per non cambiare niente oggi):
1. `Services/ExpenseRepository.cs`, `CreaAsync`: `CardId = tipo == TipoMovimento.Spesa ? carta : null` → passare `carta`. Il fondo
   (`FundId`) resta nullo per le entrate.
2. `Shared/PannelloSpesa.razor`: «Pagata con» è nascosto per le entrate. Aprendolo: proporre solo carte senza fondo; saltare per le
   entrate la proposta della carta del budget (righe 308-310), la domanda degli spiccioli (887) e il ricordo dell'ultima carta
   (893-896), che oggi non guardano il tipo.
3. Testi che diventano falsi: `PagataCon.SpiegaEntrata` («non cambia il saldo») usato in `PannelloSpesa.razor:150-152`, e
   `Spiega`/`SpiegaRipetuta` in `Shared/SegnaSpesa.cs`, che parlano solo di scalare.
4. `Pages/SpesaEdit.razor:281-282`: il campo si vede solo per le spese (salvando, la carta di un'entrata è conservata); `Opzioni`
   offre anche i fondi.
5. `Pages/RicorrenteEdit.razor`: `CampoCartaVisibile` (495) e `CartaDaSalvare` (823) AZZERANO la carta di una ricorrente di
   entrata al salvataggio; vedi anche la riga 558.
6. `Shared/SchedaCarta.razor:201-219`: un'entrata sulla carta si vede già, con la sua descrizione e il «+». Serve un tipo suo solo
   se la 63 vuole un testo diverso.

ADJUDICA:
- bug-hunter BH1: fondato → corretto — le ricariche di un fondo scadute e non scritte sparivano da «non contate» — `var vere = dati.Spese.Where(e => e.CreatedAt != default || e.CardId is not null).ToList();` — verificato: risolto — Services\CalcoliSpendibile.cs:49
- bug-hunter BH2: fondato → corretto — un trasferimento futuro da fuori entrava già nella cifra — `&& !ToccaISaldi(t.FromCardId, t.TransferredOn))` — verificato: risolto — Services\CalcoliSpendibile.cs:40-43
- conformity CO1: fondato → corretto — commento senza le entrate — `da saldo iniziale, trasferimenti, spese ed entrate` — verificato: risolto — Models\Card.cs:8
- backend-expert BE1: fondato → corretto — condizione ripetuta tre volte in `Calcola` — `bool ToccaISaldi(Guid? cartaId, DateTime data)` — verificato: risolto — Services\CalcoliSpendibile.cs:33-34
- backend-expert BE2: fondato → corretto — test con aritmetica sugli indici — `var atteso = prima.Replace(tolte, "").Replace(precede, precede + aggiunte);` — verificato: risolto — Eton.Tests\ApiAgenteTests.cs:112-127
- backend-expert BE3: fondato → non corretto — otto blocchi quasi uguali nella verifica SQL; è uno script di prova già a zero KO e riscriverlo vuol dire riprovarlo tutto
- backend-expert BE4: fondato → non corretto (bassa) — la guardia finale sui vincoli in `20261222200000_entrate_su_carta.sql:212` non può scattare; è innocua

FUORI SCOPE:
- `wwwroot/agente/istruzioni.md:104` e `:159` dicono ancora che un'entrata non si collega a una carta: finché non cambiano, l'agente non la manderà. Fuori perimetro.
- `agent_create_recurring` (`20261221900000_api_agente.sql:1103-1105`) rifiuta ancora la carta su una ricorrente di entrata; il mandato nomina solo `agent_add_movement`.
- `handoff/25-carta-sulle-ricorrenti/verifica-carta-ricorrenti.sql` dà 5 KO: 05, 09, 33 e il controllo del vincolo per il nome cambiato, 06 per la regola cambiata di proposito. `handoff/19-carte/verifica-carte.sql` dà 2 KO: `expenses_carta_solo_spese`, tolto qui, e «nessuna funzione eseguibile da anon», che le funzioni dell'API dell'agente contraddicono di proposito (dedotto: la verifica non è stata lanciata prima delle migration nuove). Fuori perimetro.
- BE3 e BE4 qui sopra.

GATE: mcp__synapse__test root=G:\Sviluppo\Eton\.claude\worktrees\62-dati-entrate-obiettivi-7662eb → test: 0 failed, 1182 passed, 0 skipped

VERIFICHE SQL sul Supabase locale di Eton (rilanciate dalla sessione):
- i due script di produzione lanciati due volte ciascuno con `ON_ERROR_STOP=1`: uscita 0 in tutti e quattro i lanci; uguali alle migration, tolte le due righe in testa
- `verifica-entrate-obiettivi.sql`: prima delle migration ok=10 KO=23 (lanciata dall'`implementer`), dopo ok=33 KO=0
- `verifica-api-agente.sql`: prima ok=142 KO=3 (19e, 19f, 19g; lanciata dall'`implementer`), dopo ok=145 KO=0

SCOSTAMENTI:
- Nessun file fuori perimetro. Nessuna domanda al capo.
- `AggiornaObiettivoAsync` non è provato contro un database: nessuna schermata lo chiama e i test del repository non hanno un client finto. Nel codice della libreria (Postgrest 4.4.0) un null è accettato da `Set`; che arrivi nella richiesta lo prova la prima unità che lo usa, togliendo un obiettivo.
- L'app compilata non è stata aperta nel browser: il punto 7 è coperto dai test, dalla lettura di `bug-hunter` e dalla compilazione; nessuna schermata è cambiata. Il giro di prova coi vincoli tolti resta da fare con l'app aperta.
- I revisori non sono stati rilanciati sulle correzioni del brief 3: le ha verificate il `checker`.
- Il primo commit «unita 62: esito» (`6376e7f`) porta per errore il resoconto ancora «in corso»: vale quello successivo.
- Non c'è un `CLAUDE.md` di progetto: i revisori hanno usato i file omologhi.
- Le migration nuove restano applicate nel database locale; database e Docker sono spenti, dati conservati.
- `mcp__synapse__diagnostics`/`source`/`impact` danno su questo worktree un errore di MSBuild (`Microsoft.Extensions.Validation` 10.0.10); build e test passano. Non indagato.

DECISIONI DELL'UTENTE QUI: nessuna

DA RATIFICARE:
- L'obiettivo sta solo sui salvadanai, non sugli investimenti. Raccomandazione: tenerlo; si allarga cambiando un vincolo e il trigger.
- Una data senza cifra è rifiutata. Raccomandazione: tenerlo, da sola non dice niente.
- «Puoi ancora spendere» non conta i soldi segnati con una data futura, siano entrate o trasferimenti da fuori o da un salvadanaio, anche se la carta li mostra già nel saldo. Raccomandazione: tenerlo; la 64 lo dica nella spiegazione, perché la somma può differire dai saldi mostrati.
- Una carta mai allineata vale come controllata il giorno del suo saldo iniziale. Raccomandazione: tenerlo.
- La quota al mese dell'obiettivo conta i mesi interi, almeno uno, e arrotonda per eccesso al centesimo. Raccomandazione: tenerlo.
- Nella scheda della carta un'entrata usa lo stesso tipo di riga delle spese, col «+». Raccomandazione: tenerlo finché la 63 non decide il testo.

SEGNALAZIONI: nessuna

NOTE: leggidatiasync-daticarte-spese-contiene--80d9a592, i-saldi-di-calcolicarte-elenco-comprendo-2fcd4160, un-entrata-con-carta-un-movimento-di-tip-948661e4 (solo su questo PC, non nel commit)

COMMIT: a5b5da5 sul ramo `SYS/62-dati-entrate-obiettivi-7662eb`

COMPLETATO a5b5da5
