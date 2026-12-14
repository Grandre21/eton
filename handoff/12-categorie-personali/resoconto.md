UNITÀ: 12 — ESITO: FATTO
TOCCATI:
- supabase/migrations/20261215000000_categorie_personali.sql → +178/−0 (nuovo)
- supabase/verifica-categorie-personali.sql → +406/−0 (nuovo)
- docs/sql/2026-12-14_categorie-personali_in_produzione-supabase.sql → +197/−0 (nuovo)
- Models/ExpenseCategory.cs → +18/−0 (nuovo)
- Services/ExpenseCategoryRepository.cs → +66/−0 (nuovo)
- Services/CategorieSpesa.cs → +49/−6
- Services/CalcoliBudget.cs → +2/−2
- Services/TabellaSpese.cs → +8/−4
- Services/ExpenseRepository.cs → +4/−4
- Services/LimitiCampi.cs → +3/−0
- Program.cs → +1/−0
- Pages/Categorie.razor → +293/−0 (nuovo)
- Pages/SpesaEdit.razor → +15/−4
- Pages/RicorrenteEdit.razor → +15/−3
- Pages/BudgetEdit.razor → +6/−1
- Pages/SpeseTabella.razor → +18/−7
- Pages/Spese.razor → +1/−1 (solo il riconoscimento della categoria nell'indirizzo, riga 279; il riepilogo in testa non è toccato)
- Shared/PannelloSpesa.razor → +56/−5
- Shared/NavigazioneSpese.razor → +2/−1
- Eton.Tests/CategorieSpesaTests.cs → +112/−10
- Eton.Tests/CalcoliBudgetTests.cs → +13/−1
- Eton.Tests/TabellaSpeseTests.cs → +48/−21
- Eton.Tests/ExpenseRepositoryTests.cs → +13/−5
- Eton.Tests/LimitiCampiTests.cs → +24/−8
- handoff/12-categorie-personali/brief-implementer-1..8.md (nuovi)

REVIEW:
review: brief 1 — migration, verifica, script di produzione
  bug-hunter      RILIEVI: 2
  conformity      RILIEVI: 0
  threat-hunter   RILIEVI: 1
  backend-expert  RILIEVI: 2
  checker         VERDETTI: fondati 2 · infondati 0 · fuori scope 0 · non verificabili 0
  (misura: 3 file nuovi non tracciati, 170 + 333 + 189 righe da wc -l)

review: brief 2 — servizi e repository
  (misura: 17 files changed, 304 insertions(+), 69 deletions(-) · create mode Models/ExpenseCategory.cs, Services/ExpenseCategoryRepository.cs · 2 dichiarazioni)
  bug-hunter      RILIEVI: 0
  conformity      RILIEVI: 0
  threat-hunter   RILIEVI: 0
  backend-expert  RILIEVI: 1
  test rosso      Di (personali): CategorieSpesaTests.cs:57:37 error CS1501
  test rosso      Conosciuta (personali): CategorieSpesaTests.cs:67:36 error CS1501
  test rosso      Le_personali_stanno_fra_le_fisse_e_Altro: CategorieSpesaTests.cs:76:37 error CS1501
  test rosso      ErroreNome: CategorieSpesaTests.cs:99:51 error CS0117
  test rosso      ErroreNome (doppioni): CategorieSpesaTests.cs:104:36 error CS0117
  test rosso      NomeBenFormato: CategorieSpesaTests.cs:121:48 error CS0117
  test rosso      Le_categorie_disponibili_comprendono_le_personali_senza_budget_aperto: CalcoliBudgetTests.cs:70:39 error CS1501
  test rosso      Applica con personali (1): TabellaSpeseTests.cs:417:34 error CS1501
  test rosso      Applica con personali (2): TabellaSpeseTests.cs:417:34 error CS1501
  test rosso      TipiAmmessi con personali: ExpenseRepositoryTests.cs:150:63 error CS1501
  checker         VERDETTI: fondati 2 · infondati 0 · fuori scope 0 · non verificabili 0
                  ROSSO: confermati 10 · non confermati 0 · non verificabili 0

review: brief 3 — pagine e pannello
  (misura: 7 files changed, 426 insertions(+), 19 deletions(-) · create mode Pages/Categorie.razor · 0 dichiarazioni)
  bug-hunter      RILIEVI: 3
  conformity      RILIEVI: 2
  threat-hunter   RILIEVI: 0
  backend-expert  RILIEVI: 4
  checker         VERDETTI: fondati 5 · infondati 0 · fuori scope 0 · non verificabili 0
                  NON VERIFICABILE — per live-testing/ui-critic: righe div.riga.riga-spesa della pagina Categorie, non cliccabili ma con lo stile al passaggio del mouse delle righe di Spese
                  NON VERIFICABILE — per live-testing/ui-critic: form di rinomina e conferma «Togli» dentro un contenitore flex-wrap
                  NON VERIFICABILE — per live-testing/ui-critic: margine fra label.campo e .azioni nel form di aggiunta
                  NON VERIFICABILE — per live-testing/ui-critic: p.conferma-perdita fuori da una zona-distruttiva

review: brief 4 — correzioni SQL del brief 1
  (misura: 3 files changed, 107 insertions(+), 18 deletions(-))
  checker         VERDETTI: risolti 4 · non risolti 0 · non verificabili 0
  (revisori non rilanciati: vedi SCOSTAMENTI)

review: brief 5 — correzioni dei brief 2 e 3
  (misura: 10 files changed, 97 insertions(+), 72 deletions(-) · 0 dichiarazioni)
  bug-hunter      RILIEVI: 1
  conformity      RILIEVI: 2
  threat-hunter   RILIEVI: 0
  backend-expert  RILIEVI: 3
  test rosso      I_vincoli_delle_categorie_hanno_una_frase (lunghezza): LimitiCampiTests.cs:34 Assert.NotNull() Failure: Value is null
  test rosso      I_vincoli_delle_categorie_hanno_una_frase (forma): LimitiCampiTests.cs:34 Assert.NotNull() Failure: Value is null
  test rosso      I_vincoli_delle_categorie_hanno_una_frase (non_fissa): LimitiCampiTests.cs:34 Assert.NotNull() Failure: Value is null
  checker         VERDETTI: risolti 8 · non risolti 0 · non verificabili 0
                  ROSSO: confermati 3 · non confermati 0 · non verificabili 0
  checker         VERDETTI: fondati 3 · infondati 0 · fuori scope 0 · non verificabili 0

review: brief 6 — pannello e test dei vincoli
  bug-hunter      RILIEVI: 1
  conformity      non lanciato — 2 files changed, 24 insertions(+), 8 deletions(-)
  threat-hunter   RILIEVI: 0
  backend-expert  non lanciato — 2 files changed, 24 insertions(+), 8 deletions(-)
                  · 0 create mode · 0 dichiarazioni/endpoint
  checker         VERDETTI: risolti 3 · non risolti 0 · non verificabili 0
  checker         VERDETTI: fondati 1 · infondati 0 · fuori scope 0 · non verificabili 0
                  VERDETTI: risolti 1 · non risolti 0 · non verificabili 0

review: brief 7 — riallineamento al cambio di spazio
  bug-hunter      RILIEVI: 1
  conformity      non lanciato — cumulativo 2 files changed, 24 insertions(+), 8 deletions(-) → 2 files changed, 25 insertions(+), 8 deletions(-)
  threat-hunter   RILIEVI: 0
  backend-expert  non lanciato — cumulativo 2 files changed, 24 insertions(+), 8 deletions(-) → 2 files changed, 25 insertions(+), 8 deletions(-)
                  · 0 create mode · 0 dichiarazioni/endpoint
  checker         VERDETTI (istruttoria 1): fondati 1 · infondati 0 · fuori scope 0 · non verificabili 0
                  VERDETTI (istruttoria 2, modo fix): risolti 1 · non risolti 0 · non verificabili 0

review: brief 8 — ordine della lettura in AllApertura
  bug-hunter      RILIEVI: 0
  conformity      non lanciato — 1 file changed, 1 insertion(+), 1 deletion(-)
  threat-hunter   RILIEVI: 0
  backend-expert  non lanciato — 1 file changed, 1 insertion(+), 1 deletion(-)
                  · 0 create mode · 0 dichiarazioni/endpoint
  checker         nessuna istruttoria

CONTRATTI: nessuno nel mandato. Firme pubbliche risultanti, a titolo informativo:
- Services/CategorieSpesa.cs: `Di(TipoMovimento tipo, IReadOnlyList<string> personali)`, `Tutte(IReadOnlyList<string> personali)`, `Conosciuta(string? categoria, TipoMovimento tipo, IReadOnlyList<string> personali)`, `NomeBenFormato(string? nome)`, `ErroreNome(string? nome, IEnumerable<string> altrePersonali)`, `NomeMassimo = 40`, `MassimoPerSpazio = 50`
- Services/ExpenseCategoryRepository.cs: `ElencaAsync`, `NomiAsync(Guid spazioId)`, `NomiOVuotoAsync(Guid? spazioId, string marcatore)`, `CreaAsync`, `RinominaAsync` (RPC `rename_expense_category(p_id uuid, p_name text)`), `EliminaAsync`
- database: tabella `public.expense_categories`, funzione `public.rename_expense_category(uuid, text)`

ADJUDICA:
- threat-hunter TH1: fondato → corretto — un ex membro dello spazio poteva ancora rinominare o togliere una categoria che aveva creato — migration: `is_space_member(space_id) and (created_by = auth.uid() or is_space_owner(space_id))`
  verificato: risolto — supabase/migrations/20261215000000_categorie_personali.sql:146-147 e :91-92
- bug-hunter BH1: fondato → corretto — stesso difetto di TH1, visto dalla correttezza
  verificato: risolto — supabase/migrations/20261215000000_categorie_personali.sql:146-147 e :91-92
- bug-hunter BH2: fondato → corretto — il database accettava una personale col nome di una fissa — check `expense_categories_name_non_fissa`
  verificato: risolto — supabase/migrations/20261215000000_categorie_personali.sql:39-40
- backend-expert BE1: fondato → corretto — indice su space_id ridondante con l'indice unico (space_id, lower(name))
  verificato: risolto — supabase/migrations/20261215000000_categorie_personali.sql:44-45
- backend-expert BE2: infondato — lo script di produzione come copia integrale della migration è la convenzione del progetto — storico/docs/sql/2026-12-07_limiti-campi_in_produzione-supabase.sql «È la copia di …»
- backend-expert BE1-2: fondato → corretto — confini 40/41 scritti come stringhe di «a» da contare a occhio — `Il_nome_ammette_NomeMassimo_caratteri_e_non_uno_di_piu`
  verificato: risolto — Eton.Tests/CategorieSpesaTests.cs:123
- bug-hunter BH1-3: fondato → corretto — SpesaEdit assegnava le personali prima della guardia di generazione
  verificato: risolto — Pages/SpesaEdit.razor:330
- bug-hunter BH2-3: fondato → corretto — «Togli» senza il nome della categoria
  verificato: risolto — Pages/Categorie.razor:120
- conformity CF1-3: fondato → corretto — stesso rilievo di BH2-3
  verificato: risolto — Pages/Categorie.razor:120
- bug-hunter BH3-3: fondato → corretto — il pannello rapido portava una personale da uno spazio all'altro
  verificato: risolto — Shared/PannelloSpesa.razor:353-354
- conformity CF2-3: fondato → corretto — cinque copie divergenti della lettura delle personali — `NomiOVuotoAsync`
  verificato: risolto — Services/ExpenseCategoryRepository.cs:25
- backend-expert BE1-3: fondato → corretto — stesso rilievo di CF2-3
  verificato: risolto — Services/ExpenseCategoryRepository.cs:25
- backend-expert BE2-3: fondato → corretto — ScegliTipo con rami ridondanti
  verificato: risolto — Shared/PannelloSpesa.razor:331-334
- backend-expert BE3-3: fondato → corretto — Leggi e Rileggi duplicavano la lettura in Categorie.razor
  verificato: risolto — Pages/Categorie.razor:178
- backend-expert BE4-3: fondato → corretto — ciclo del filtro senza nome per le categorie fuori elenco
  verificato: risolto — Pages/SpeseTabella.razor:132
- bug-hunter BH1-5: fondato → corretto — un errore di rete passeggero azzerava le personali nel pannello e riportava la scelta alla prima fissa
  verificato: risolto — Shared/PannelloSpesa.razor:358-363
- conformity CF1-5: fondato → corretto — il test dei vincoli accettava anche `drop constraint` e commenti
  verificato: risolto — Eton.Tests/LimitiCampiTests.cs:77-79
- conformity CF2-5: fondato → non corretto — i catch usano un helper invece del filtro `when` di ItemEdit.razor:380: deviazione di forma con effetto identico, un solo punto di decisione per tre catch
- backend-expert BE1-5: fuori scope — TIPO progetto: la ricerca della cartella delle migration è copiata in quattro test; un helper comune è una decisione di progetto
- backend-expert BE2-5: fondato → corretto — regola di riallineamento duplicata — `RiallineaCategoria`
  verificato: risolto — Shared/PannelloSpesa.razor:339-341
- backend-expert BE3-5: infondato — `NomiAsync` con un solo chiamante: dopo il brief 6 il pannello lo usa di nuovo, e lo usa `NomiOVuotoAsync`
- bug-hunter BH1-6: fondato → corretto — al cambio di spazio, se la lettura falliva, restava scelta una personale dello spazio precedente — `RiallineaCategoria();` nel ramo del cambio di spazio
  verificato: risolto — Shared/PannelloSpesa.razor:350-355
- bug-hunter BH1-7: fondato → corretto — la lettura partiva prima che `categoriaDaBudget` fosse aggiornato per l'apertura corrente — `_ = LeggiPersonaliAsync();` spostata dopo l'if/else
  verificato: risolto — Shared/PannelloSpesa.razor:274

FUORI SCOPE:
- backend-expert BE1-5 (TIPO progetto): helper comune per trovare la cartella supabase/migrations nei test, oggi copiato in quattro file di test. Decisione per l'utente.
- I quattro NON VERIFICABILE del brief 3 restano per la prova nel browser (§7), che fa la sessione con l'utente.

GATE: mcp__synapse__build root=G:\Sviluppo\Eton\.unita\12-categorie-personali → build: succeeded — 0 errors, 4 warnings — 2.6s — root: G:/Sviluppo/Eton/.unita/12-categorie-personali (avvisi NU1903 su Microsoft.Extensions.Validation 10.0.10, preesistenti)
GATE: mcp__synapse__test root=G:\Sviluppo\Eton\.unita\12-categorie-personali → test: 0 failed, 551 passed, 0 skipped — 4.4s — root: G:/Sviluppo/Eton/.unita/12-categorie-personali
GATE: docker exec -i supabase_db_Eton psql -U postgres -d postgres -f - < /g/Sviluppo/Eton/.unita/12-categorie-personali/supabase/migrations/20261215000000_categorie_personali.sql 2>&1 | grep -c "ERROR:" → 0
GATE: docker exec -i supabase_db_Eton psql -U postgres -d postgres -f - < /g/Sviluppo/Eton/.unita/12-categorie-personali/supabase/verifica-categorie-personali.sql > "$CLAUDE_JOB_DIR/tmp/verifica.txt" 2>&1; grep -c "ERROR:" "$CLAUDE_JOB_DIR/tmp/verifica.txt" → 17 (attesi 17, sezioni 4a-4i, 5, 7a, 7b, 7c, 7f, 8a, 8b, 9d)
GATE: diff <(sed -n '18,195p' …/docs/sql/2026-12-14_categorie-personali_in_produzione-supabase.sql) …/supabase/migrations/20261215000000_categorie_personali.sql → IDENTICO

SCOSTAMENTI:
- File toccati oltre le pagine e i servizi nominati: Program.cs (registrazione del repository nuovo), Services/LimitiCampi.cs ed Eton.Tests/LimitiCampiTests.cs (frasi per i tre vincoli nuovi), Services/TabellaSpese.cs ed ExpenseRepository.cs (filtro e cambio di categoria in blocco), Pages/Spese.razor:279 (riconoscimento della categoria nell'indirizzo, fuori dal riepilogo in testa), Shared/NavigazioneSpese.razor (voce «Categorie»). Tutti servono alla scelta di una categoria personale.
- Migration applicata al Supabase locale con psql, senza `supabase db reset`: il database locale è condiviso con le altre unità. Docker lasciato acceso, come da STATO.
- Brief 4 (correzioni SQL, 107 righe): i revisori non sono stati rilanciati; la correzione è stata verificata dal checker (risolti 4) e riletta per intero da me (sicurezza e dati). Deviazione dal §3, che li prescriverebbe.
- §7 (prova nel browser) non eseguito qui: lo fa la sessione con l'utente, come da GATE del mandato, con i quattro NON VERIFICABILE del brief 3 da guardare. Il diff ha un .razor nuovo con markup (Pages/Categorie.razor), quindi dopo live-testing verde tocca anche a ui-critic.
- Nessuna domanda al capo.
- Push non eseguito: il ramo lo unisce il capo in locale.

DECISIONI DELL'UTENTE QUI: nessuna

DA RATIFICARE:
- Le categorie personali sono dello spazio (le vedono e usano tutti i membri), non della persona. Raccomandazione: tenerlo, così un budget condiviso funziona per tutti.
- Valgono solo per le spese, non per le entrate. Raccomandazione: tenerlo; le entrate hanno poche categorie e nessun budget.
- Rinominare porta il nome nuovo su spese, ricorrenti e budget dello spazio di tutti i membri; è rifiutato se esiste già un budget col nome nuovo (le due categorie si unirebbero). Raccomandazione: tenerlo.
- Togliere una categoria non tocca spese, ricorrenti né budget: restano col loro testo e la categoria compare ancora dove serve. Raccomandazione: tenerlo; nessun dato si perde.
- Al più 50 categorie per spazio, nome da 1 a 40 caratteri (come le spese), senza virgole; vietati i nomi delle categorie fisse. Raccomandazione: tenerlo.
- Rinominare e togliere: può farlo chi ha creato la categoria o chi possiede lo spazio. Raccomandazione: tenerlo.
- Pagina «Categorie» raggiungibile dalla sotto-navigazione delle spese, e un link «Aggiungi una categoria tua» nel pannello rapido. Raccomandazione: tenerlo.
- Lo script di produzione (docs/sql/2026-12-14_categorie-personali_in_produzione-supabase.sql) è la copia della migration, da lanciare nel SQL Editor di Supabase prima di pubblicare l'app. Raccomandazione: lanciarlo prima della pubblicazione, mai dopo.

SEGNALAZIONI: nessuna

NOTE: nessuna — i fatti non ovvi stanno già nei commenti della migration e in questo resoconto

COMMIT: 2300edd
