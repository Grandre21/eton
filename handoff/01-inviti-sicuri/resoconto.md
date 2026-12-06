UNITÀ: 01 — ESITO: FATTO
TOCCATI:
- supabase/migrations/20261207000000_inviti_sicuri.sql → +349/−0 (nuovo)
- docs/sql/2026-12-07_inviti-sicuri_in_produzione-supabase.sql → +358/−0 (nuovo)
- supabase/verifica-rls.sql → +176/−2
- supabase/verifica-rls-budget.sql, -collezioni, -note, -rate-entrate, -recensioni, -ricorrenti, -spese, -voto-al-buio → +1/−1 ciascuno
- supabase/verifica-budget-periodo.sql → +1/−1 (fuori perimetro: v. SCOSTAMENTI)
- Models/Space.cs → +4/−1
- Services/SpaceRepository.cs → +41/−1
- Pages/SpaceDetail.razor → +87/−15
- Pages/Spaces.razor → +3/−3
- Eton.Tests/PolicyScritturaTests.cs → +81/−0 (nuovo)
- Eton.Tests/AvatarAmmessoTests.cs → +41/−0 (nuovo)
- handoff/01-inviti-sicuri/brief-implementer-1.md → +248/−0, brief-implementer-2.md → +64/−0

REVIEW:
review: brief-implementer-1 — migrazione, script, app, test
  bug-hunter      RILIEVI: 3
  conformity      RILIEVI: 2
  threat-hunter   RILIEVI: 1
  backend-expert  RILIEVI: 4
                  NON VERIFICABILE — per live-testing/ui-critic: in G:\Sviluppo\Eton\.unita\01-inviti-sicuri\Pages\SpaceDetail.razor:85-89 il `div.campo` ora contiene il codice e due pulsanti («Copia», «Cambia codice») invece di uno: come va a capo su schermo stretto non l'ho potuto vedere.
  test rosso      AvatarAmmessoTests (tutti): Eton.Tests/AvatarAmmessoTests.cs:13:69  error CS0117: 'SpaceRepository' does not contain a definition for 'AvatarAmmesso' [Eton.Tests]  (build FAILED, 4 errors)
  test rosso      PolicyScritturaTests.L_ultima_policy_di_scrittura_pretende_l_appartenenza(tabella: "notes", comando: "update"): notes: la policy di update non pretende l'appartenenza nella parte using  (test: 14 failed, 0 passed, 0 skipped)
  checker         VERDETTI: fondati 5 · infondati 0 · fuori scope 0 · non verificabili 0
                  ROSSO: confermati 2 · non confermati 0 · non verificabili 0
  ui-critic       non lanciato — §7 alla sessione con l'utente (GATE del mandato)
review: brief-implementer-2 — correzioni BH1 BH2 BH3 C2 BE3 BE4 e nota TH1
  bug-hunter      RILIEVI: 1
  conformity      RILIEVI: 0
                  NON VERIFICABILE — per live-testing/ui-critic: il pulsante «Cambia codice» da solo dentro `<div class="azioni">`, sotto il testo tenue, quando il codice manca. Non ho verificato come si presenta.
  threat-hunter   RILIEVI: 0
  backend-expert  non lanciato — 4 files changed, 77 insertions(+), 41 deletions(-)
                  · 0 create mode · 0 dichiarazioni/endpoint
  checker         VERDETTI: risolti 7 · non risolti 0 · non verificabili 0
  checker         VERDETTI: fondati 1 · infondati 0 · fuori scope 0 · non verificabili 0
  ui-critic       non lanciato — §7 alla sessione con l'utente (GATE del mandato)
review: brief-implementer-3 — `copiato = false;` in Rimuovi (BH1-2), brief inline nel prompt
  bug-hunter      RILIEVI: 0
  threat-hunter   RILIEVI: 0
  checker         VERDETTI: risolti 1 · non risolti 0 · non verificabili 0
  ui-critic       non lanciato — §7 alla sessione con l'utente (GATE del mandato)

CONTRATTI:
- delete_my_account, supabase/migrations/20261207000000_inviti_sicuri.sql:304-306:
      create or replace function public.delete_my_account()
      returns void language plpgsql security definer
      set search_path = public as $$
  privilegi a :342-343: `revoke all on function public.delete_my_account() from public, anon;` · `grant execute on function public.delete_my_account() to authenticated;`
  Chiamata lato client: `Rpc("delete_my_account", null)`. Senza utente: eccezione `non autenticato`.
  Scelta sullo spazio condiviso di cui è proprietario con altri membri: NESSUNA eccezione, passaggio di proprietà al membro entrato per primo (`order by joined_at, user_id limit 1`); il codice d'invito cambia da solo quando sparisce la membership del cancellato. Spazi condivisi dove era solo, spazio personale e tutto ciò che ha scritto altrove (FK `on delete cascade` verso auth.users) spariscono.
  Presupposto: Eton non usa Supabase Storage (la doc dice che un utente proprietario di oggetti di storage non si cancella).
- Altre firme nuove usate dall'app: `public.invite_code_of(p_space uuid) returns text` (null per chi non è proprietario o per lo spazio personale), `public.rotate_invite_code(p_space uuid) returns text` (42501 per chi non è proprietario); `SpaceRepository.CodiceInvitoAsync(Guid)` Services/SpaceRepository.cs:67, `SpaceRepository.CambiaCodiceAsync(Guid)` :76. Tolta `Space.InviteCode` e la colonna `spaces.invite_code`: un'altra unità che la leggesse non compila / non trova la colonna.

ADJUDICA:
- bug-hunter BH1: fondato → corretto — CambiaCodice e Rimuovi scrivevano lo stato dopo un await senza la guardia `generazione` — `codice = await Repository.CambiaCodiceAsync(Id);`
  verificato: risolto — Pages/SpaceDetail.razor:441 `if (mia != generazione) return;`
- bug-hunter BH2: fondato → corretto — dopo la rimozione restava a schermo il codice già invalidato — `codice = await Repository.CodiceInvitoAsync(Id);`
  verificato: risolto — Pages/SpaceDetail.razor:307 `codice = null;`
- bug-hunter BH3: fondato → corretto — uno spazio condiviso senza riga in space_invites non si riparava — `update space_invites set code = generate_invite_code() where space_id = p_space`
  verificato: risolto — supabase/migrations/20261207000000_inviti_sicuri.sql:144 `select p_space, generate_invite_code() from spaces where id = p_space and not is_personal`
- conformity C1: fuori scope — la lettura delle migrazioni in PolicyScritturaTests ricopia quella di PrivilegiInsertTests; estrarla tocca un test esistente fuori perimetro — `var testoCollassato = Regex.Replace(string.Join(' ', righeSenzaCommenti), @"\s+", " ").Trim();`
- conformity C2: fondato → corretto — Trim('"') ripetuto a mano in due metodi — `var codice = risposta?.Trim('"');`
  verificato: risolto — Services/SpaceRepository.cs:193 `=> risposta?.Trim('"') is { Length: > 0 } testo ? testo : null;`
- threat-hunter TH1: fuori scope — il vincolo ammette qualunque server https, quindi il tracciamento tramite foto profilo (S5) resta; il mandato chiede solo https e lunghezza; corretto solo il commento che prometteva di più — `check (avatar_url is null or (avatar_url ~ '^https://' and length(avatar_url) <= 2000));`
- backend-expert BE1: infondato — le policy restrittive `for all` aggiungerebbero is_space_member anche a ogni riga letta in SELECT (che già lo valuta), raddoppiando la chiamata sul percorso più caldo; la forma esplicita è quella di S3 nella spec e il test PolicyScritturaTests ne sorveglia la regressione — `for update using (public.is_space_member(space_id) and (owner_id = auth.uid() or public.is_space_owner(space_id)))`
- backend-expert BE2: fuori scope — stesso difetto di C1 — `var partenza = AppContext.BaseDirectory;`
- backend-expert BE3: fondato → corretto — lettura del codice con try annidato e seconda forma in Rimuovi — `var codiceLetto = await Repository.CodiceInvitoAsync(Id);`
  verificato: risolto — Pages/SpaceDetail.razor:211 `var codiceLetto = await CodiceONullaAsync();`
- backend-expert BE4: fondato → corretto — ramo di cancellazione ridondante con la delete finale e assegnazione morta — `v_erede := null;`
  verificato: risolto — supabase/migrations/20261207000000_inviti_sicuri.sql:319-321 `if v_erede is not null then update spaces set owner_id = v_erede where id = r.id; end if;`
- bug-hunter BH1-2: fondato → corretto — dopo la rimozione il pulsante poteva dire «Copiato» accanto al codice nuovo — `codice = codiceLetto;`
  verificato: risolto — Pages/SpaceDetail.razor:307-308 `codice = null;` `copiato = false;`
Campione sugli infondati: BE1 riaperto da me sul testo della migrazione e delle policy di SELECT (note.sql:84, collections.sql:165) — confermato infondato.
Rilievi di sicurezza aperti da me: TH1 (riga 252 della migrazione: il vincolo non limita il server, confermato).

FUORI SCOPE:
- TH1 / S5: un membro può mettere come foto un'immagine https su un server suo e vedere IP e orario di chi apre lo spazio. Proposta: ammettere solo `https://*.googleusercontent.com/` (unico fornitore di accesso), nel vincolo e in `AvatarAmmesso`; da decidere con l'utente perché cambia il contratto del mandato.
- C1 / BE2: un helper comune per leggere le migrazioni nei test (tocca Eton.Tests/PrivilegiInsertTests.cs).
- Pages/Benvenuto.razor:101 e :111 dicono «codice di sei caratteri», ma il codice ne ha 8 (generate_invite_code): difetto preesistente, non toccato perché il significato non cambia con questa unità.
- Corsa teorica segnalata da bug-hunter giro 3 senza rilievo: `Copia` non imposta `occupato`, quindi una copia lenta può segnare «Copiato» sul codice nuovo; preesistente in CambiaCodice.

GATE: mcp__synapse__build root=G:\Sviluppo\Eton\.unita\01-inviti-sicuri → build: succeeded — 0 errors, 0 warnings — 3.5s — root: G:/Sviluppo/Eton/.unita/01-inviti-sicuri
GATE: mcp__synapse__test root=G:\Sviluppo\Eton\.unita\01-inviti-sicuri → test: 0 failed, 476 passed, 0 skipped — 5.3s — root: G:/Sviluppo/Eton/.unita/01-inviti-sicuri

SCOSTAMENTI:
- Database NON toccato. La migrazione e gli script `supabase/verifica-rls*.sql` (sezioni nuove 14-18 di verifica-rls.sql: privilegi, S1 espulso che non rientra, S3 ex membro che non scrive con UPDATE/DELETE senza filtro più controllo su pg_policies, vincoli del profilo, delete_my_account con Carla e rifiuto per anon) NON sono stati eseguiti: li lancia l'utente. La correttezza delle policy è provata solo dal test PolicyScritturaTests (legge il testo delle migrazioni) e dalla lettura dei revisori.
- §7 non eseguito qui: lo fa la sessione con l'utente (GATE del mandato). Da guardare nel browser: le due righe NON VERIFICABILE del tracciato (scheda «Codice invito» con tre elementi su schermo stretto; «Cambia codice» da solo quando il codice manca), più il giro di Tab sulla scheda. ui-critic: c'è un metro (guida approvata) e il markup di SpaceDetail.razor è cambiato, quindi la tabella del §7 dice sì.
- supabase/verifica-budget-periodo.sql (fuori perimetro: il perimetro dice `verifica-rls*.sql`) toccato in una riga: leggeva `invite_code` da spaces e dopo la migrazione si sarebbe rotto. Si annulla con il revert di quella sola riga.
- category_budgets inclusa nelle policy S3 anche se l'OBIETTIVO elenca solo note, collezioni, elementi, spese, ricorrenti, recensioni: S3 della spec di sicurezza la elenca fra le sette tabelle.
- La copia per DBeaver ha in più `begin;` in testa e `commit;` in coda: tutto o niente se si ferma a metà.
- Giro 3: brief inline nel prompt (nessun file) e diff non misurato da un comando prima della review: per questo conformity e backend-expert non hanno una riga «non lanciato» con la misura; il giro è una riga sola, `copiato = false;` (Pages/SpaceDetail.razor:308).
- Domanda al capo (doc-checker senza rete) sul claim «postgres può fare delete from auth.users dentro una funzione security definer»: inviata poco prima delle 00:18 del 2026-12-07 (ora di invio non registrata), risposta di ETON COORD 01 alle 00:18. Risposta: sì, ma conferma solo indiretta (https://github.com/orgs/supabase/discussions/34270; https://supabase.com/docs/guides/database/postgres/roles; https://supabase.com/docs/guides/troubleshooting/dashboard-errors-when-managing-users-N1ls4A); nessuna pagina dice esplicitamente che postgres ha DELETE su auth.users. Avvertenze: utente proprietario di oggetti di storage non si cancella (Eton non usa lo storage); FK verso auth.users senza cascade/set null fa fallire la delete (verificato: tutte le FK verso auth.users nelle migrazioni sono `on delete cascade`). La prova della delete su un utente di prova c'è già (verifica-rls.sql, sezione con Carla).
- LAVORO NUOVO parcheggiato, dalla risposta del capo (canale: messaggio fra sessioni da ETON COORD 01, 00:18): «nello script di verifica aggiungi la query su pg_constraint dove confrelid = 'auth.users'::regclass». Non eseguito.
- Il claim su auth.users resta quindi verificato solo indirettamente: la prova vera è la sezione delete_my_account dello script di verifica, da lanciare sul Supabase locale.

DECISIONI DELL'UTENTE QUI: nessuna

DA RATIFICARE:
- Nome della connessione DBeaver di produzione non noto: usato `produzione-supabase` (file docs/sql/2026-12-07_inviti-sicuri_in_produzione-supabase.sql). Raccomando di rinominare il file col nome vero, se diverso.
- Alla prima esecuzione la migrazione dà un codice nuovo a OGNI spazio condiviso (i vecchi li avevano visti tutti i membri, anche gli usciti): chi aspettava di entrare col vecchio codice ne riceve uno nuovo dal proprietario. Raccomando di tenerlo: è ciò che chiude S1 per chi è già stato rimosso.
- Il codice cambia anche quando un membro esce da solo, non solo quando viene rimosso. Raccomando di tenerlo: chi esce conosceva il codice.
- delete_my_account passa lo spazio condiviso al membro entrato per primo invece di rifiutare la cancellazione. Raccomando di tenerlo: nessuno perde uno spazio con dati di altri. Si annulla sostituendo l'update con un raise exception.
- La colonna spaces.invite_code viene tolta (non solo svuotata): l'app pubblicata prima del deploy nasconde la scheda del codice finché non arriva la versione nuova. Raccomando di lanciare lo script e pubblicare l'app insieme.
- display_name limitato a 200 caratteri (troncato nelle righe esistenti e alla creazione dell'utente). Raccomando di tenerlo.

SEGNALAZIONI: nessuna

COMMIT: c26164385e86a6e6ab58fbb71f3774c00e0c422c
