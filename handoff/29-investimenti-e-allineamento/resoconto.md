UNITÀ: 29 — ESITO: FATTO

TOCCATI:
- supabase/migrations/20261219600000_investimenti_valore.sql (nuova): colonne `market_value`, `market_value_on`, `aligned_at`; quattro vincoli `cards_valore_*`; trigger `cards_valore_e_allineamento` (funzione `handle_card_value`); grant di update sulle tre colonne a authenticated.
- docs/sql/2026-12-19_investimenti-valore_in_produzione-supabase.sql (nuovo): due righe di testa (database di produzione, SQL Editor di Supabase, prima di pubblicare l'app; controllo dei prerequisiti) più la copia esatta della migration.
- Models/Card.cs: `Valore`, `ValoreAl`, `AllineataIl`.
- Services/CalcoliCarte.cs: `TotaliInvestimenti`, `Guadagno`, `InvestimentiDi`, `TestoPercentuale`, `ClasseGuadagno`, `ProvaValore`, `GiorniDallUltimoAllineamento`, `ServePromemoria`, `PassiAllineamento`, `GiorniPromemoria = 30`.
- Services/CarteRepository.cs: `AggiornaValoreAsync`, `SegnaAllineataAsync`; `AllineaAsync` segna anche l'allineamento.
- Shared/PannelloValore.razor (nuovo): «Aggiorna il valore».
- Shared/PannelloAllineaTutto.razor (nuovo): la procedura guidata «Allinea tutto».
- Shared/Guadagno.razor (nuovo): la cifra del guadagno, verde sopra e rossa sotto, con la percentuale.
- Shared/SchedaCarta.razor: pulsante «Aggiorna il valore» sugli investimenti.
- Pages/Budget.razor: «Allinea tutto», promemoria, valore e guadagno nella testa della sezione, totali del gruppo Investimenti, apertura della procedura con `?allinea=true`.
- Pages/Home.razor: promemoria con link alla procedura.
- wwwroot/css/app.css: blocco `.allineamento` reso globale.
- Eton.Tests/CalcoliCarteTests.cs: 13 test nuovi.
- handoff/29-investimenti-e-allineamento/: brief 1-4, verifica-investimenti.sql, questo resoconto.
- .synapse/memory/pitfall/cards-valore-e-allineamento-azzera-il-va-7cc90487.md: nota dell'annotatore.
Misura complessiva: `git diff HEAD --stat --summary` → 14 files changed, 1598 insertions(+), 16 deletions(-).

REVIEW:
- brief 1 (SQL): threat-hunter RILIEVI: 0; conformity RILIEVI: 0; bug-hunter RILIEVI: 0; backend-expert RILIEVI: 4; checker: nessuna istruttoria (bug-hunter e conformity a 0, nessun TEST NUOVO).
- brief 2 (modello, calcoli, test): threat-hunter RILIEVI: 0; conformity RILIEVI: 1; bug-hunter RILIEVI: 1; backend-expert RILIEVI: 4; checker VERDETTI: fondati 2 · infondati 0 · fuori scope 0 · non verificabili 0; ROSSO: confermati 13 · non confermati 0 · non verificabili 0.
- brief 3 (interfaccia): threat-hunter RILIEVI: 0; conformity RILIEVI: 3; bug-hunter RILIEVI: 4; backend-expert RILIEVI: 5; checker VERDETTI: fondati 4 · infondati 0 · fuori scope 3 · non verificabili 0.
- brief 4 (correzioni): checker in modo fix VERDETTI: risolti 16 · non risolti 0 · non verificabili 0.
- coverage: non lanciato (dentro una sessione-unità non si lancia).

CONTRATTI:
- `CarteRepository.AllineaAsync`: firma invariata; dopo il trasferimento segna `aligned_at`, e un errore lì va solo in Diagnostica e non fa fallire l'allineamento. Unico chiamante: Shared/PannelloAllineamento.razor:203.
- Nuove colonne su `cards`, scrivibili da authenticated solo in update (nessun grant di insert); `aligned_at` la decide sempre il database (`now()`), qualunque valore mandi il client.
- `CalcoliCarte.InvestimentiDi` sostituisce il nome provvisorio `Totali`; unico chiamante Pages/Budget.razor:554.

ADJUDICA:
- bug-hunter brief2 BH1: fondato — «Aggiorna il valore» non contava come allineamento — corretto: `.Set(c => c.AllineataIl!, (DateTime?)DateTime.UtcNow).Update();` verificato: risolto — Services/CarteRepository.cs:194
- conformity brief2 CF1: fondato — classe del guadagno negativo scritta a mano invece di riusare `ClasseRimasto` — `public static string ClasseGuadagno(decimal euro) => euro > 0 ? "verde" : "rimasto " + CalcoliBudget.ClasseRimasto(euro);` verificato: risolto — Services/CalcoliCarte.cs:214
- backend-expert brief2 BE1+BE2: fondato — enum e record dei passi superflui — `=> ConSezioni(Madri(elenco, null)).Where(v => !v.Archiviata).ToList();` verificato: risolto — Services/CalcoliCarte.cs:242
- backend-expert brief2 BE3: fondato — data sentinella al posto di null — `DateTime? ultimo = carte.Where(c => c.SpaceId == spazioId).Max(c => c.AllineataIl is { } quando` verificato: risolto — Services/CalcoliCarte.cs:229
- backend-expert brief2 BE4: fondato — nome `Totali` generico — `public static TotaliInvestimenti InvestimentiDi(IEnumerable<VoceCarta> sezioni)` verificato: risolto — Services/CalcoliCarte.cs:197
- bug-hunter brief3 BH1: fondato — senza campo il fuoco usciva dal pannello ed Escape non lo chiudeva — `await (HaCampo ? campo : pulsanteFuoco).FocusAsync();` verificato: risolto — Shared/PannelloAllineaTutto.razor:247
- bug-hunter brief3 BH2: fondato — riconfermare un passo cancellava l'esito della prima conferma — `esiti[passo.Chiave] = esiti.TryGetValue(passo.Chiave, out var prima) ? $"{prima}; poi {esito}" : esito;` verificato: risolto — Shared/PannelloAllineaTutto.razor:319
- bug-hunter brief3 BH3: fondato — una carta sparita a metà procedura perdeva il nome nel riepilogo, e con carte non lette il pannello taceva — `passi = CalcoliCarte.PassiAllineamento(Voci).Select(v => (v.Chiave, v.Nome, Investimento: v.Carta!.Kind == TipoCarta.Investimento)).ToList();` verificato: risolto — Shared/PannelloAllineaTutto.razor:234 (resta minore: il messaggio «Questa carta non c'è più» non ripete il nome; vedi FUORI SCOPE)
- bug-hunter brief3 BH4: fondato — si poteva confermare il valore di un investimento archiviato a metà — `? InvestimentoAttivo(voce) && ValoreLetto is not null` verificato: risolto — Shared/PannelloAllineaTutto.razor:219
- conformity brief3 CF1 (con backend-expert BE2): fondato — markup del guadagno ripetuto in quattro punti; il checker l'aveva messo fuori scope perché lo dettava il brief, lo correggo perché è nel perimetro — `<span class="num @CalcoliCarte.ClasseGuadagno(Euro)">` verificato: risolto — Shared/Guadagno.razor:3
- conformity brief3 CF2: fondato — regole `.verde`/`.neg` ridefinite dentro `.allineamento` quando esistono globali — `.verde { color: var(--secondario); }` verificato: risolto — wwwroot/css/app.css:3150
- conformity brief3 CF3: fuori scope — copia del blocco «Differenza» da PannelloAllineamento, dettata dal brief; debito dichiarato — riga citata dal checker nel brief 3.
- backend-expert brief3 BE1: fondato — Conferma troppo lunga con `out _` — `var esito = await (passo.Investimento ? ScriviValore(carta) : ScriviSaldo(carta));` verificato: risolto — Shared/PannelloAllineaTutto.razor:315
- backend-expert brief3 BE3: fondato — getter con effetto collaterale su un campo — `private decimal? Valore => CalcoliCarte.ProvaValore(valoreTesto, out var v) ? v : null;` verificato: risolto — Shared/PannelloValore.razor:104
- backend-expert brief3 BE4: fuori scope, TIPO progetto — i sette pannelli non hanno un guscio comune; estrarlo è una scelta che riguarda pannelli fuori da questa unità.
- backend-expert brief3 BE5: fondato — contatore di generazione doppio in Home — `if (mia == generazione)` verificato: risolto — Pages/Home.razor:550
- backend-expert brief1 BE1: fuori scope, TIPO progetto — blocco di rifiuto ricopiato sette volte nello script di verifica, tecnica ereditata dalle unità 23-28.
- backend-expert brief1 BE2: fuori scope — `reset role` ridondante, ereditato dalla 28.
- backend-expert brief1 BE3: fondato — prove dell'ora che passavano anche con aligned_at null — `case when abs(extract(epoch from (v_allineata - now()))) < 60 then 'ok'` verificato: risolto — verifica-investimenti.sql:56,125,226
- backend-expert brief1 BE4: fondato — un solo esito per tre colonne — `select '31 authenticated non esegue handle_card_value',` verificato: risolto — verifica-investimenti.sql:280-286
- checker brief4 EXTRA: fondato — due etichette dello script avevano perso lo spazio (righe 128 e 230), e una riga KO non si sarebbe appaiata al suo controllo; corrette da me (file di lavoro dell'unità, non codice sorgente) e lo script rilanciato con 19 righe «ok».

FUORI SCOPE:
- Notifiche push del promemoria: il mandato lo vuole solo dentro l'app.
- Il guscio comune dei pannelli (brief3 BE4) e il blocco di rifiuto ripetuto negli script di verifica (brief1 BE1): due rilievi di tipo progetto, da decidere fuori da questa unità.
- `reset role` ridondante negli script di verifica (brief1 BE2), ereditato.
- Copia del blocco «Differenza» fra PannelloAllineamento e PannelloAllineaTutto (brief3 CF3).
- La regola `.allineamento` resta anche in Shared/PannelloAllineamento.razor.css, ora duplicata da quella globale: toglierla tocca l'unità 23, fuori perimetro.
- Nel passo di una carta non più ritrovata, il messaggio «Questa carta non c'è più» non ripete il nome salvato (il riepilogo sì).
- Una differenza negativa nel passo della procedura non ha la classe di colore, come già in PannelloAllineamento.
- `AggiornaValoreAsync` e `SegnaAllineataAsync` non hanno test unitari (il repository non ne ha): la loro prova è lo script SQL sul ruolo authenticated.

GATE: mcp__synapse__test → test: 0 failed, 725 passed, 0 skipped — 4.6s — root: G:/Sviluppo/Eton
- Migration sul Supabase locale lanciata due volte da questa sessione (`docker exec -i supabase_db_Eton psql … < 20261219600000_investimenti_valore.sql`): exit 0 entrambe; poi `verifica-investimenti.sql`: (19 rows), tutte «ok», compresi i rifiuti di valore su carta di pagamento (02, 24), valore negativo (04, 23), sezione di un altro spazio (21), col ruolo authenticated (20-25).
- I test sono 725: si partiva da 712, più 13 nuovi (guadagno positivo, negativo e zero; percentuale con versato zero; totali con un titolo senza valore; giorni a 29, a 30 e senza allineamenti; e gli altri del brief 2).

SCOSTAMENTI:
- File fuori dall'elenco del perimetro: wwwroot/css/app.css (il blocco `.allineamento` reso globale, perché lo stile isolato di PannelloAllineamento non arriva ai pannelli nuovi) e Shared/Guadagno.razor (componente nuovo, nato dal rilievo CF1: è «un componente nuovo» delle schede, ma non è quello della procedura).
- Trigger: il testo del brief 1 avrebbe azzerato il valore in silenzio su ogni update di una carta non investimento, invece di farlo rifiutare dal vincolo. L'implementer ha aggiunto la condizione «il tipo è cambiato» (`new.kind is distinct from old.kind`); accettata.
- Services/LimitiCampi.cs non toccato: i vincoli nuovi non hanno una frase tradotta, perché il client valida prima (importo non negativo, data presente) e il test che lega LimitiCampi alle migration avrebbe intrecciato due implementer paralleli. Un rifiuto del database arriva come «Non è stato possibile salvare».
- Fra un brief e l'altro la base del diff è stata fissata con `git stash create` (fd863ca dopo i brief 1-2, d979cda dopo il brief 3): oggetti senza ref, nessuno stash toccato.
- NON VERIFICABILE (§7 passa alla sessione con l'utente: l'app locale punta al Supabase di produzione). Da provare:
  1. Carte e budget: un investimento mostra versato, valore con la data e guadagno verde se sopra, rosso se sotto; senza valore solo il versato.
  2. Gruppo Investimenti: totali di versato, valore e guadagno; con un titolo senza valore compare la nota piccola.
  3. «Aggiorna il valore» salva valore e data senza cambiare il saldo; «Allinea saldo» resta e corregge il versato.
  4. «Allinea tutto»: un passo per carta attiva; saltare, tornare indietro, uscire a metà tiene ciò che è confermato; riepilogo finale; Escape chiude anche nei passi senza campo; un passo riconfermato mostra «…; poi …».
  5. Promemoria: con l'ultimo allineamento a 30 giorni o più compare su Carte e budget e su Home, e il comando apre la procedura; a 29 giorni no; in uno spazio mai allineato no.
  6. Resa: i colori del guadagno dentro `dl.allineamento` e `.bf-riporto`; `p.avvertenza` con il pulsante dentro; la classe `num` nella testa del gruppo; il margine di `.azioni:not(:last-child)` sopra «Conferma».

DECISIONI DELL'UTENTE QUI: nessuna.

DA RATIFICARE:
- Il blocco `.allineamento` è globale in app.css. Annullarlo: riportarlo nei `.razor.css` dei pannelli.
- I testi: «Aggiorna il valore», «Allinea tutto», «Sono passati N giorni dall'ultimo allineamento», le frasi d'aiuto della pagina. Annullarlo: cambiare le stringhe in Budget.razor, Home.razor e nei due pannelli.
- La cifra del guadagno è un componente unico (Guadagno.razor), con il «+» davanti ai positivi. Annullarlo: tornare al markup in linea.
- Nella procedura il valore di un investimento porta sempre la data di oggi; la data diversa si sceglie solo da «Aggiorna il valore». Annullarlo: aggiungere il campo data al passo.
- Riconfermare un passo accoda l'esito nel riepilogo invece di sostituirlo. Annullarlo: assegnare invece di accodare (PannelloAllineaTutto.razor:319).
- L'ultimo allineamento si tiene per carta (`aligned_at`), scritto dal database; il promemoria guarda il più recente dello spazio. Annullarlo: una migration nuova.
- Un passo confermato col saldo già giusto conta come allineamento senza scrivere movimenti.

SEGNALAZIONI: nessuna nuova.

NOTE:
- Lo script per la produzione (docs/sql/2026-12-19_investimenti-valore_in_produzione-supabase.sql) va lanciato PRIMA di pubblicare l'app: lo consegna il coordinatore.
- L'annotatore ha scritto una nota (pitfall) sul trigger che azzera valore e data quando un investimento cambia tipo. Segnala che G:\Sviluppo\Eton non è fra i repository fidati di Synapse su questo PC (memory.trustedRepos in %LOCALAPPDATA%\Synapse\config.json), quindi le note non tornano da sole: è una configurazione dell'utente, non toccata.

COMMIT: 99c7f24 Unità 29: valore degli investimenti e allineamento guidato

COMPLETATO 99c7f24
