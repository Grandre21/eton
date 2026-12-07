UNITÀ: 08 — ESITO: FATTO
TOCCATI:
- Eton.Tests/AvatarAmmessoTests.cs → +20/−10
- Eton.Tests/CalcoliSpeseTests.cs → +65/−0
- Pages/Home.razor → +6/−6
- Pages/Spese.razor → +16/−5
- Services/AllineatoreProfilo.cs → +4/−1
- Services/CalcoliSpese.cs → +8/−3
- Services/SpaceRepository.cs → +9/−10
- docs/sql/2026-12-07_foto-profilo-google_in_produzione-supabase.sql → +82/−0 (nuovo)
- supabase/migrations/20261207010000_limiti_campi.sql → +1/−0 (solo il commento)
- supabase/migrations/20261207020000_foto_profilo_google.sql → +54/−0 (nuovo)
- supabase/verifica-rls.sql → +20/−1
  (da `git show --numstat eee11b7`)
- totale, ricopiato: 11 files changed, 285 insertions(+), 36 deletions(-)

REVIEW:
review: A — foto del profilo solo da Google
  bug-hunter      RILIEVI: 0
  conformity      RILIEVI: 2
  threat-hunter   RILIEVI: 0
  backend-expert  RILIEVI: 1
  test rosso      Un_indirizzo_non_google_viene_scartato(url: "https://esempio.it/a.png"): Assert.Null() Failure: Value is not null Expected: null Actual: "https://esempio.it/a.png"
  test rosso      Un_indirizzo_non_google_viene_scartato(url: "https://lh3.googleusercontent.com.esempio.it/a.png"): Assert.Null() Failure: Value is not null Expected: null Actual: "https://lh3.googleusercontent.com.esempio.it/a.png"
  test rosso      Un_indirizzo_non_google_viene_scartato(url: "https://lh3.googleusercontent.com"): Assert.Null() Failure: Value is not null Expected: null Actual: "https://lh3.googleusercontent.com"
  test rosso      Un_indirizzo_non_google_viene_scartato(url: "https://lh.googleusercontent.com/a"): Assert.Null() Failure: Value is not null Expected: null Actual: "https://lh.googleusercontent.com/a"
  test rosso      Un_indirizzo_non_google_viene_scartato(url: "https://LH3.googleusercontent.com/a"): Assert.Null() Failure: Value is not null Expected: null Actual: "https://LH3.googleusercontent.com/a"
  test rosso      Un_indirizzo_non_google_viene_scartato(url: "https://lh٣.googleusercontent.com/a"): Assert.Null() Failure: Value is not null Expected: null Actual: "https://lh٣.googleusercontent.com/a"
  test rosso      Un_indirizzo_non_google_viene_scartato(url: "https://evil.it/https://lh3.googleusercontent.com/a"): Assert.Null() Failure: Value is not null Expected: null Actual: "https://evil.it/https://lh3.googleusercontent.com/a"
  checker         VERDETTI: fondati 2 · infondati 0 · fuori scope 0 · non verificabili 0
                  ROSSO: confermati 7 · non confermati 0 · non verificabili 0
  (misura del brief A: 7 files changed, 190 insertions(+), 22 deletions(-) · 2 create mode · 0 dichiarazioni/endpoint)

review: B — confronto col mese scorso allo stesso giorno
  bug-hunter      RILIEVI: 2
  conformity      RILIEVI: 1
  threat-hunter   RILIEVI: 0
  backend-expert  non lanciato — 4 files changed, 94 insertions(+), 14 deletions(-)
                  · 0 create mode · 0 dichiarazioni/endpoint
  test rosso      Il_confronto_fino_al_giorno_conta_il_mese_prima_solo_fino_a_quel_giorno: Eton.Tests/CalcoliSpeseTests.cs:187:38 error CS1501: No overload for method 'PerMese' takes 4 arguments [Eton.Tests]
  test rosso      Il_31_su_un_mese_piu_corto_vale_come_ultimo_giorno: Eton.Tests/CalcoliSpeseTests.cs:204:38 error CS1501: No overload for method 'PerMese' takes 4 arguments [Eton.Tests]
  test rosso      Il_confronto_fino_al_giorno_di_gennaio_guarda_dicembre_dell_anno_prima: Eton.Tests/CalcoliSpeseTests.cs:219:38 error CS1501: No overload for method 'PerMese' takes 4 arguments [Eton.Tests]
  checker         VERDETTI: fondati 2 · infondati 0 · fuori scope 1 · non verificabili 0
                  ROSSO: confermati 3 · non confermati 0 · non verificabili 0
  checker         VERDETTI: risolti 3 · non risolti 0   (sulle correzioni del brief C, che chiude CF1, BE1 di A e BH1, CF3 di B)
  live-testing    non lanciato — §7 alla sessione con l'utente (GATE del mandato: «Le prove nel browser le fa la sessione con l'utente»)
  ui-critic       non lanciato — §7 alla sessione con l'utente; tabella §7 riga 3 (c'è un metro: SPECIFICA-UI della guida)

CONTRATTI:
- Services/CalcoliSpese.cs:68 — `public static RiepilogoMese PerMese(IEnumerable<Expense> spese, int anno, int mese, int? finoAlGiorno = null)`
- Services/SpaceRepository.cs:177 — `internal static string? AvatarAmmesso(string? url)` (firma invariata, regola nuova)

ADJUDICA:
- conformity CF1: fondato → corretto — il `using System.Text.RegularExpressions;` stava dopo `using Eton.Models;` — Services/SpaceRepository.cs:1
  verificato: risolto — Services/SpaceRepository.cs:1-3
- conformity CF2: fondato → fuori scope — la copia di produzione docs/sql/2026-12-07_limiti-campi_in_produzione-supabase.sql non ha il commento nuovo; il mandato vieta di toccare gli altri script in docs/sql/ — differenza di solo commento, nessun SQL eseguibile diverge
- backend-expert BE1: fondato → corretto — `RegexOptions.CultureInvariant` senza IgnoreCase non ha effetto — Services/SpaceRepository.cs:166
  verificato: risolto — Services/SpaceRepository.cs:166
- bug-hunter BH1: fondato → corretto — TestoConfronto rileggeva DateTime.Now al render: a cavallo della mezzanotte di fine mese la frase perdeva «allo stesso giorno» con la percentuale tagliata — Pages/Spese.razor:483-484 (prima)
  verificato: risolto — Pages/Spese.razor:200, 373-374, 398-401, 485-497
- conformity CF3: fondato → corretto — la condizione «mese in corso» era scritta due volte (rilievo CF1 del giro B, rinumerato qui per non ripetere l'id) — Pages/Spese.razor:397, 484 (prima)
  verificato: risolto — Pages/Spese.razor:398-401
- bug-hunter BH2: fuori scope — il totale del mese in corso comprende anche le spese con data futura (la UI le ammette fino a un anno avanti), mentre il mese prima è tagliato a oggi; il brief e il mandato chiedono di non tagliare il mese in corso — Services/CalcoliSpese.cs:74 `var totale = speseDelMese.Sum(s => s.Amount);` — decisione di prodotto, in DA RATIFICARE
- threat-hunter: nessun rilievo su A né su B. Aperto io il codice (§5, sicurezza): migrazione, trigger e vincolo letti per intero; sezione 17 eseguita sul database locale con gli esiti attesi.
- campione sugli infondati: nessun infondato da campionare.

FUORI SCOPE:
- CF2: allineare il commento nella copia di produzione di limiti-campi (`docs/sql/2026-12-07_limiti-campi_in_produzione-supabase.sql`, dopo la riga 107). Fuori perimetro per il mandato.
- Notato da threat-hunter, preesistente e fuori diff: `IdentitaGoogle.NomeDa` non taglia a 200 caratteri, quindi chi si mette da solo un nome Google oltre 200 caratteri fa fallire a ogni avvio la Update di nome e foto (danno solo a sé stesso).

GATE: mcp__synapse__test → test: 0 failed, 520 passed, 0 skipped — 7.1s — root: G:/Sviluppo/Eton
GATE: mcp__synapse__build → build: succeeded — 0 errors, 0 warnings — 3.9s — root: G:/Sviluppo/Eton
GATE: supabase db reset → Finished supabase db reset on branch main. (applicata anche 20261207020000_foto_profilo_google.sql)
GATE: docker exec -i supabase_db_Eton psql -U postgres -d postgres -f - → sezione 17: tre casi «ERROR: … violates check constraint "profiles_avatar_url_forma"», foto Google «UPDATE 1», utente nuovo « t              | t» (gli errori dell'intero script sono 13, uno per ciascun caso «atteso: ERRORE», nessun inatteso)
GATE: threat-hunter sul diff della migrazione → RILIEVI: 0

SCOSTAMENTI:
- Lavoro nuovo parcheggiato, non eseguito. Arrivato da ETON COORD 01 (CAPO) via messaggio fra sessioni, durante il brief A (2026-12-07, circa 01:06), verbatim: «Capo all'unità 08: cambia la destinazione dello script di produzione, per decisione dell'utente (chat, 2026-12-07): «su eton non mi connetto con dbeaver … gli script in produzione li lancio dal web». - Lo script `docs/sql/…_foto-profilo-google_…` lo incolla intero l'utente nel SQL Editor del pannello Supabase di produzione. - Nome del file: `2026-12-07_foto-profilo-google_in_sql-editor-supabase-produzione.sql`. - Prima riga: «Destinazione: SQL Editor del pannello Supabase di produzione (incollare tutto e premere Run)». - Nessun comando psql (righe che cominciano con `\`). - Il SQL Editor mostra solo il risultato dell'ultima istruzione: il conteggio degli indirizzi delle foto e delle foto che verranno svuotate mettilo in fondo, oppure fallo uscire con un RAISE NOTICE. - Il resto del mandato resta com'è.» La domanda è stata posta all'utente nella chat di questa sessione, senza risposta fino alla chiusura. Lo script consegnato è quindi quello del mandato (DBeaver, `…_in_produzione-supabase.sql`); non ha righe psql, ma la sua anteprima esce prima della migrazione e nel SQL Editor non si vedrebbe.
- §7 (live-testing, ui-critic) non eseguito qui: il mandato lo assegna alla sessione con l'utente. Da guardare: Home, striscia spese, nota «Confronto con <mese> allo stesso giorno del mese» e frasi; Spese sul mese in corso («… allo stesso giorno») e su un mese passato (testi di prima).
- Brief eseguiti in sequenza e non in parallelo (le build parallele si corrompono): A, poi B, poi C (correzioni). Base fra A e B fissata con `git stash create` = da7e05df5e7baae86be3f7d5ce01410fefa9f1b5.
- Il database locale resta acceso con le migrazioni fino a 20261207020000 e i dati di prova di verifica-rls: lo spegne il coordinatore.

DECISIONI DELL'UTENTE QUI: nessuna

DA RATIFICARE:
- Il totale del mese in corso non si taglia a oggi: una spesa inserita con data futura nel mese entra nel totale e nel confronto «allo stesso giorno». Raccomandazione: tenerlo così (il totale mostrato resta quello del mese, il caso è raro); se si vuole il confronto esatto, tagliare a oggi anche il mese in corso solo per la percentuale e la differenza. Si annulla con un revert di Services/CalcoliSpese.cs.
- Il vincolo nuovo mantiene il nome `profiles_avatar_url_forma`. Raccomandazione: tenerlo; rieseguire per errore lo script inviti-sicuri dopo questo riporterebbe la regola larga, e la guardia dello script nuovo controlla solo che inviti-sicuri sia già stato applicato.
- In Spese il «mese in corso» del confronto si fissa al momento della lettura (campo `confrontoAlGiorno`), non a ogni ridisegno. Raccomandazione: tenerlo.

SEGNALAZIONI: nessuna

COMMIT: eee11b7
