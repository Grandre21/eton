# Brief D — correzioni dopo la revisione (unità 24)

PROGETTO: nessun CLAUDE.md di progetto; convenzioni = i brief A, B, C in questa cartella (`brief-implementer-1.md`,
`-2.md`, `-3.md`: leggili, il codice che hanno prodotto è già nell'albero non committato) e i file vicini.
SPECIFICA-UI: guida approvata il 2026-12-17 | `docs/direzione-visiva-area-spese.md` — nessun valore visivo nuovo e
nessun CSS: solo opzioni di select, una variabile di stato e testi già esistenti.
WCAG: 2.1 AA (provvisoria).

## File (solo questi)
`supabase/migrations/20261219100000_passaggi_ricorrenti.sql` · `docs/sql/2026-12-19_passaggi-ricorrenti_in_produzione-supabase.sql`
(rigenerata: le sue due righe d'intestazione invariate + la migration identica) ·
`handoff/24-passaggi-ricorrenti/verifica-passaggi.sql` · `Services/CalcoliPassaggi.cs` · `Services/PassaggiRepository.cs` ·
`Services/CarteRepository.cs` · `Services/LimitiCampi.cs` · `Shared/PannelloPassaggio.razor` · `Shared/SchedaCarta.razor` ·
`Eton.Tests/CalcoliPassaggiTests.cs`.
NON TOCCARE: tutto il resto (in particolare le migration esistenti, `Services/CalcoliSpese.cs`, `CalcoliBudget.cs`,
`CalcoliFondo.cs`, `CalcoliRicorrenti.cs` — si possono CHIAMARE, non modificare —, `handoff/PIANO.md`, `handoff/CODA.md`).

## TEST PRIMA (prima di ogni modifica di produzione)
TEST NUOVO: Due_rabbocchi_verso_la_stessa_carta_nello_stesso_giorno_non_superano_il_tetto — in
`Eton.Tests/CalcoliPassaggiTests.cs`: carta di arrivo C a 0, due regole di rabbocco fino a 200 verso C da due carte
diverse, stesso giorno dovuto → la somma degli importi dovuti per quel giorno è 200 (non 400). E lo stesso con una
regola fissa da 50 e un rabbocco fino a 200 nello stesso giorno: il fisso viene prima? No — l'ordine resta data e poi
Regola.Id; il test costruisce le due regole con Id scelti (Guid fissi) così che il fisso venga prima, e si aspetta
rabbocco = 150. Lancia il test con `mcp__synapse__test` sul codice di prima: deve fallire; ricopia in VERIFICA la riga
`test rosso <nome>: <riga di fallimento>`. Poi correggi.

## Correzioni

### Database
1. (A-BE2) La migration NON ricrea più `card_transfers_insert`. Al suo posto: `drop policy if exists
   card_transfers_insert_regola …; create policy card_transfers_insert_regola on public.card_transfers as restrictive
   for insert with check (rule_id is null or exists (select 1 from public.card_transfer_rules r where r.id =
   card_transfers.rule_id and r.space_id = card_transfers.space_id and r.from_card_id = card_transfers.from_card_id and
   r.to_card_id = card_transfers.to_card_id));` con un commento: si somma in AND alla policy permissiva di
   20261218000000_carte.sql, che resta la sola definizione di card_transfers_insert.
2. (A-BE3) Il trigger `card_transfer_rules_carte_valide` diventa `before insert` soltanto (commento come
   `cards_fondo_valido` in carte.sql:103-104: le carte non sono nel grant di update e il trigger di update le rimette a old).
   Aggiorna la riga di catalogo della verifica che cerca `UPDATE OF from_card_id, to_card_id`.
3. (A-BH2) Verifica: la prova 31 accetta solo il messaggio del trigger ('La carta di partenza%'). Prova nuova col ruolo
   authenticated: l'utente di prova inserisce nel PROPRIO spazio (carte visibili e valide) una regola con
   `created_by` = un altro utente → atteso solo '%row-level security%'. Prova nuova: la policy restrittiva c'è
   (`pg_policies` con policyname 'card_transfers_insert_regola' e permissive = 'RESTRICTIVE') e `card_transfers_insert`
   è ancora quella di carte.sql (la sua `with_check` non contiene 'card_transfer_rules').
4. Applicazione al database locale: siccome la versione di prima ha già riscritto `card_transfers_insert`, prima rilancia
   (idempotenti) `supabase/migrations/20261218000000_carte.sql`, poi `20261219000000_sezioni_carte.sql`, poi la nuova
   due volte, poi la verifica (tutte «ok»). Comandi come nel brief A (docker exec … psql … -f - < path assoluto). Docker
   è già acceso: non avviarlo né fermarlo.
5. Rigenera la copia in docs/sql (intestazione invariata + migration identica) e controlla con
   `diff <(tail -n +3 docs/sql/…) supabase/migrations/…`.

### App
6. (B-BH2) In `CalcoliPassaggi.Dovuti` il saldo di un rabbocco tiene conto anche dei passaggi già calcolati nella
   stessa chiamata con la stessa data: saldo = `CalcoliCarte.SaldoPrimaDi(ToCardId, copia, data)` + (somma degli
   importi dei generati in memoria con data == data verso ToCardId) − (quelli con data == data da ToCardId). Le spese
   del giorno restano escluse (test esistente). Aggiorna il commento.
7. (B-CF1, B-BE1) `Date`, ramo mensile: `CalcoliRicorrenti.Dovuti(r.StartsOn, null, 1, giorno, null, da, a).Select(p => p.Data).ToList()`;
   togli il ciclo copiato e il controllo morto `if (fine < inizio)` del ramo settimanale se non serve più.
8. (B-CF2) `Periodo` mensile: `CalcoliBudget.PrimoDelMese(data)`.
9. (C-CF1, C-BE3) In `CalcoliPassaggi` rendi pubblici `Giorni` (come `IReadOnlyList<string>`) e `GiornoIso(DateTime)`,
   e usali nel pannello (via l'array e le due formule duplicate).
10. (B-CF3) In `PassaggiRepository.GeneraAsync` la chiamata a `CalcoliPassaggi.Dovuti` sta in un try/catch che, in
    caso di eccezione, registra `Diagnostica.ErroreGestito("[Passaggi] …")` e ritorna vuoto: le carte si leggono comunque.
11. (B-BE2) `DatiPassaggio` perde `DaCarta` e `ACarta`; `CreaAsync(Guid spazioId, Guid autore, Guid daCarta, Guid aCarta, DatiPassaggio dati)`
    (stesso controllo daCarta == aCarta). `SalvaAsync` invariata. Adegua test e pannello.
12. (B-BH1) In `CarteRepository.LeggiDatiAsync` le regole si leggono PRIMA dei trasferimenti (stesso try/catch), con
    un commento: un watermark avanzato implica trasferimenti già visibili.
13. (B-CF4) Togli la riga vuota fra i campi readonly di CarteRepository.
14. (C-CF2) `Services/LimitiCampi.cs`: aggiungi `["card_transfer_rules_note_lunghezza"] = FraseTesto` accanto a
    `card_transfers_note_lunghezza` (riga 31).

### Interfaccia
15. (C-BE1) In PannelloPassaggio `da` e `verso` diventano `Guid?` e `giornoSettimana` `int`, legati con `@bind` (forma
    di `Pages/RicorrenteEdit.razor:192` per l'int); via i `.ToString()`, `Guid.TryParse` e `int.Parse` del giorno della
    settimana. `giornoMese` resta stringa (un `type="number"` può contenere testo non valido).
16. (C-BE4) `SezioneVersoMadre` diventa `FuoriDallaMadre` (vero quando «Da» è una sezione e «Verso» non è la sua madre).
17. (C-BH4) Il controllo `FuoriDallaMadre` vale solo per un passaggio nuovo (`corrente is null`): in modifica le carte
    non si cambiano e basta la frase di MotivoFermo; l'errore sotto «Verso» non compare in modifica.
18. (C-BH3) Passaggio nuovo da una sezione: «Verso» proposto è la sua madre (`Carta.ParentId`), come fa
    `Budget.ApriTrasferimento` (Pages/Budget.razor ~606); altrimenti la prima voce senza fondo diversa da «Da».
19. (C-BH1) In modifica, se la carta di «Da» o di «Verso» non è fra le opzioni, aggiungi un'`<option>` col suo nome
    preso da `Carte` per id (o «una carta che non c'è più» se manca anche lì), così il select disabilitato la mostra.
20. (C-BH2) `ConfermaAzione` riceve `Chiave="@(gestito.Id, aperture)"` dove `aperture` è un int incrementato in
    OnParametersSet al passaggio da chiuso ad aperto: riaprire lo stesso passaggio chiede di nuovo la conferma.
21. (C-CF3, C-BE5) In SchedaCarta `NomeCarta` diventa un metodo privato del componente, usato sia in `TestoMovimento`
    sia nella riga del passaggio.

Budget di complessità: nessun tipo nuovo, nessuna astrazione; un helper con un solo call-site va inline.

verifica: `mcp__synapse__diagnostics` sui file toccati, poi `mcp__synapse__build`/`test`; `dotnet build|test` in shell
lo nega `hooks/build-via-synapse.ps1`, e solo se il tool synapse fallisce si rilancia con `SYNAPSE_DOWN=1` davanti
(PowerShell: `$env:SYNAPSE_DOWN=1;`), detto nel resoconto. Più i comandi psql del punto 4 e il diff del punto 5, con le
ultime righe ricopiate in VERIFICA. Non aprire un browser.
