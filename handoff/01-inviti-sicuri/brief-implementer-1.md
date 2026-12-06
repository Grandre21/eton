BRIEF implementer 1 — unità 01 «inviti sicuri»

ROOT del worktree: G:\Sviluppo\Eton\.unita\01-inviti-sicuri (tutti i path qui sotto sono relativi a questa cartella)
PROGETTO: nessun CLAUDE.md di progetto; convenzioni = commenti e stile dei file esistenti citati qui (commenti in italiano che spiegano il perché; SQL idempotente e rieseguibile, «drop ... if exists» prima di «create»; script verifica-rls*.sql senza accenti).
SPECIFICA-UI: guida approvata il 2026-12-06 | docs/direzione-visiva.md — questa unità NON fa grafica: nel markup usi solo le classi già presenti nella stessa pagina (`scheda`, `campo`, `btn`, `btn piccolo`, `codice-grande`, `testo-tenue`, `avviso`, `errore`, `azioni`), nessun CSS nuovo, nessun file .css toccato.
WCAG: 2.1 AA (pulsanti veri `<button>`, testo che dice cosa fanno; stato di caricamento non solo a colori).

## Obiettivo
Una sola migrazione nuova che chiude: (S1) il codice d'invito lo legge e lo cambia solo il proprietario, e cambia da solo a ogni uscita/rimozione; (S3) chi non è più membro non può modificare/cancellare righe di uno spazio; (S4 ridotto) vincolo su `profiles.avatar_url` (solo https, max 2000) e `profiles.display_name` (max 200); (contratto) `public.delete_my_account()`. Più le parti di app che la usano e i test.

## Ordine di lavoro (obbligatorio, regola «test rosso»)
1. Scrivi PRIMA i due file di test (sezione «Test») e lanciali con `mcp__synapse__test root=G:\Sviluppo\Eton\.unita\01-inviti-sicuri filter=FullyQualifiedName~PolicyScrittura|FullyQualifiedName~AvatarAmmesso` sul codice com'è ora, senza nessuna altra modifica. Il test delle policy deve fallire; quello dell'avatar non compila (simbolo nuovo): va bene, è il rosso. Nel tuo VERIFICA ricopia una riga per test nella forma
   `test rosso  <nome del test>: <riga di fallimento o di errore del compilatore ricopiata dall'output>`
2. Poi scrivi migrazione, script, codice app.
3. Rilancia i test (suite intera, sotto «verifica»).

## File da toccare (solo questi)
1. `supabase/migrations/20261207000000_inviti_sicuri.sql` — NUOVO
2. `docs/sql/2026-12-07_inviti-sicuri_in_produzione-supabase.sql` — NUOVO (cartella nuova `docs/sql/`)
3. `supabase/verifica-rls.sql` e gli altri sette `supabase/verifica-rls-*.sql` che leggono `invite_code` (budget, collezioni, note, rate-entrate, recensioni, ricorrenti, spese, voto-al-buio)
4. `Models/Space.cs`
5. `Services/SpaceRepository.cs`
6. `Pages/SpaceDetail.razor`
7. `Pages/Spaces.razor` (solo testi)
8. `Eton.Tests/PolicyScritturaTests.cs` — NUOVO
9. `Eton.Tests/AvatarAmmessoTests.cs` — NUOVO

NON TOCCARE: ogni migrazione esistente in `supabase/migrations/`, `Pages/Profile.razor`, `Services/AuthStateService.cs`, `Services/AllineatoreProfilo.cs`, `Shared/`, `Layout/`, `wwwroot/`, `handoff/` (salvo nulla), `Pages/Home.razor`, `Pages/Benvenuto.razor`, `Eton.Tests/PrivilegiInsertTests.cs`.

## 1. La migrazione `supabase/migrations/20261207000000_inviti_sicuri.sql`
Testata a commento come `20260811000000_initial_schema.sql:1-4` (cosa fa, «Idempotente e rieseguibile», da quali migrazioni dipende). Sezioni, in quest'ordine:

### 1a. Tabella del codice (S1)
```
create table if not exists public.space_invites (
    space_id uuid primary key references public.spaces (id) on delete cascade,
    code     text not null unique
);
alter table public.space_invites enable row level security;
```
Nessuna policy (di proposito: nessun client la legge, solo le funzioni SECURITY DEFINER sotto). Commento che lo dica, e che lo spazio personale non ha riga.

### 1b. `generate_invite_code()` ridefinita
Copia identica di `initial_schema.sql:109-133` (`create or replace`, stessi commenti brevi), con l'unica differenza alla riga di uscita dal ciclo: `exit when not exists (select 1 from space_invites where code = tentativo);`.

### 1c. Codice nuovo a ogni spazio condiviso esistente
Blocco `do $$ ... $$` con un ciclo `for r in select id from spaces where not is_personal loop insert into space_invites (space_id, code) values (r.id, generate_invite_code()) on conflict (space_id) do nothing; end loop;` (un insert per giro, così generate_invite_code vede i codici già inseriti). Commento: i codici vecchi li hanno visti tutti i membri, compresi quelli già usciti o rimossi, quindi non si copiano: alla prima esecuzione ogni spazio condiviso riceve un codice nuovo; rieseguita, non cambia nulla.

### 1d. `create_space` e `join_space` ridefinite
- `create_space(p_name text)`: come `initial_schema.sql:138-156`, ma l'insert in `spaces` non scrive più `invite_code` (`insert into spaces (name, owner_id, is_personal) values (btrim(p_name), auth.uid(), false) returning id into v_space;`), poi `insert into space_invites (space_id, code) values (v_space, generate_invite_code());`, poi la membership come oggi.
- `join_space(p_code text)`: come `initial_schema.sql:158-179`, ma la ricerca è `select s.id into v_space from space_invites i join spaces s on s.id = i.space_id where i.code = upper(btrim(p_code)) and not s.is_personal;`. Resto identico.

### 1e. Togliere la colonna
`alter table public.spaces drop column if exists invite_code;` con commento: il codice ora sta in space_invites, che nessun client legge; la colonna era leggibile da ogni membro (spaces_select + grant select).

### 1f. Lettura e cambio del codice, solo proprietario
```
create or replace function public.invite_code_of(p_space uuid)
returns text language sql security definer stable
set search_path = public as $$
    select code from space_invites
     where space_id = p_space and public.is_space_owner(p_space);
$$;
```
(null per chi non è proprietario e per lo spazio personale: non distingue i due casi, di proposito.)
```
create or replace function public.rotate_invite_code(p_space uuid)
returns text language plpgsql security definer
set search_path = public as $$
declare v_code text;
begin
    if auth.uid() is null then raise exception 'non autenticato'; end if;
    if not public.is_space_owner(p_space) then
        raise exception 'solo chi possiede lo spazio puo cambiare il codice' using errcode = '42501';
    end if;
    update space_invites set code = generate_invite_code() where space_id = p_space
    returning code into v_code;
    if v_code is null then raise exception 'questo spazio non ha un codice invito'; end if;
    return v_code;
end;
$$;
```
(Testi delle eccezioni senza accenti e senza le parole grant/revoke: vedi «Trappole».)

### 1g. Rotazione automatica a ogni uscita o rimozione
```
create or replace function public.handle_space_member_delete()
returns trigger language plpgsql security definer
set search_path = public as $$
begin
    update space_invites set code = generate_invite_code() where space_id = old.space_id;
    return null;
end;
$$;
drop trigger if exists space_members_after_delete on public.space_members;
create trigger space_members_after_delete
    after delete on public.space_members
    for each row execute function public.handle_space_member_delete();
```
Commento: chi esce o viene rimosso conosceva il codice, quindi il codice cambia sempre; sullo spazio personale non c'è riga e l'update non tocca nulla; nella cancellazione a cascata di uno spazio la riga di space_invites sparisce con lo spazio.

### 1h. S3 — chi scrive deve essere ancora membro
Ricrea (`drop policy if exists` + `create policy`) le policy di UPDATE e DELETE di queste sette tabelle, aggiungendo `public.is_space_member(space_id) and (…)` davanti alla condizione di oggi, in `using` e in `with check`:
| tabella | condizione di oggi (da conservare identica dentro le parentesi) | dove sta oggi |
|---|---|---|
| notes | `owner_id = auth.uid() or public.is_space_owner(space_id)` | `20260812000000_note.sql:97-103` |
| collections | `owner_id = auth.uid() or public.is_space_owner(space_id)` | `20260812120000_collections.sql:177-183` |
| collection_items | `added_by = auth.uid() or public.is_space_owner(space_id)` | `20260812120000_collections.sql:200-206` |
| expenses | `paid_by = auth.uid() or public.is_space_owner(space_id)` | `20260824000000_spese.sql:113-119` |
| recurring_expenses | `paid_by = auth.uid() or public.is_space_owner(space_id)` | `20260922000000_ricorrenti.sql:171-177` |
| category_budgets | `created_by = auth.uid() or public.is_space_owner(space_id)` | `20261024000000_budget.sql:88-93` |
| reviews | `user_id = auth.uid()` | `20260812200000_recensioni.sql:128-134` |
Stessi nomi di policy (`<tabella>_update`, `<tabella>_delete`). Forma, per esempio:
```
drop policy if exists notes_update on public.notes;
create policy notes_update on public.notes
    for update using      (public.is_space_member(space_id) and (owner_id = auth.uid() or public.is_space_owner(space_id)))
              with check  (public.is_space_member(space_id) and (owner_id = auth.uid() or public.is_space_owner(space_id)));
```
Un commento in testa alla sezione: le policy di SELECT già pretendono l'appartenenza, ma un UPDATE/DELETE senza filtro non legge colonne e non le attraversa; il proprietario è sempre membro (la sua riga non si rimuove), quindi per lui nulla cambia. Non toccare le policy di INSERT né di SELECT.

### 1i. S4 ridotto — profilo
```
update public.profiles set avatar_url = null
 where avatar_url is not null and not (avatar_url ~ '^https://' and length(avatar_url) <= 2000);
update public.profiles set display_name = left(display_name, 200)
 where length(display_name) > 200;
alter table public.profiles drop constraint if exists profiles_avatar_url_forma;
alter table public.profiles add constraint profiles_avatar_url_forma
    check (avatar_url is null or (avatar_url ~ '^https://' and length(avatar_url) <= 2000));
alter table public.profiles drop constraint if exists profiles_display_name_lunghezza;
alter table public.profiles add constraint profiles_display_name_lunghezza
    check (display_name is null or length(display_name) <= 200);
```
Poi ridefinisci `handle_new_user()` (copia di `initial_schema.sql:182-208`, stesso trigger, non ricrearlo) cambiando solo i valori del profilo, così un metadato fuori forma non fa fallire l'iscrizione:
- display_name: `left(coalesce(new.raw_user_meta_data ->> 'full_name', new.raw_user_meta_data ->> 'name', new.email), 200)`
- avatar_url: `case when (new.raw_user_meta_data ->> 'avatar_url') ~ '^https://' and length(new.raw_user_meta_data ->> 'avatar_url') <= 2000 then new.raw_user_meta_data ->> 'avatar_url' end`
Commento: senza questo, un avatar http nei metadati farebbe fallire il trigger e quindi la creazione dell'utente.

### 1j. Contratto `delete_my_account()` (la chiama l'unità 02; firma ESATTA)
```
create or replace function public.delete_my_account() returns void language plpgsql security definer set search_path = public as $$
declare
    v_uid   uuid := auth.uid();
    r       record;
    v_erede uuid;
begin
    if v_uid is null then raise exception 'non autenticato'; end if;

    for r in select id from spaces where owner_id = v_uid and not is_personal loop
        v_erede := null;
        select user_id into v_erede from space_members
         where space_id = r.id and user_id <> v_uid
         order by joined_at, user_id limit 1;
        if v_erede is null then
            delete from spaces where id = r.id;
        else
            update spaces set owner_id = v_erede where id = r.id;
        end if;
    end loop;

    delete from spaces where owner_id = v_uid;   -- lo spazio personale
    delete from auth.users where id = v_uid;
end;
$$;
```
Commento sopra la funzione: cosa sparisce (profilo, spazio personale, spazi condivisi dove era solo, e per cascata su auth.users ogni nota, collezione, elemento, recensione, spesa, ricorrente e budget scritti a suo nome anche negli spazi altrui: tutte le FK verso auth.users sono `on delete cascade`); uno spazio condiviso con altri membri passa al membro entrato per primo (joined_at, poi user_id), che da lì vede il codice e lo può cambiare; il codice cambia comunque da solo quando la membership del cancellato sparisce. Una sola istruzione per spazio, quindi il vincolo `no action` di expenses.recurring_id è rispettato (spesa e regola dello stesso pagante cadono nella stessa istruzione).

### 1k. Privilegi (in fondo, come `initial_schema.sql:292-334`)
```
revoke all on public.space_invites from anon, authenticated;
grant all on public.space_invites to service_role;
revoke all on function public.invite_code_of(uuid) from public, anon;
grant execute on function public.invite_code_of(uuid) to authenticated;
revoke all on function public.rotate_invite_code(uuid) from public, anon;
grant execute on function public.rotate_invite_code(uuid) to authenticated;
revoke all on function public.delete_my_account() from public, anon;
grant execute on function public.delete_my_account() to authenticated;
revoke all on function public.handle_space_member_delete() from public, anon, authenticated;
revoke all on function public.generate_invite_code() from public, anon, authenticated;
revoke all on function public.create_space(text) from public, anon;
grant execute on function public.create_space(text) to authenticated;
revoke all on function public.join_space(text) from public, anon;
grant execute on function public.join_space(text) to authenticated;
```

### Trappole (leggile, sono vere)
- `Eton.Tests/PrivilegiInsertTests.cs:45-131` legge TUTTE le migrazioni, toglie il testo dopo `--` su ogni riga, spezza su `;` e lancia un'eccezione su ogni frammento che contiene la parola intera `grant` o `revoke` e non è un grant/revoke riconosciuto (pattern a riga 20-24: `on public.<tabella> ... to|from <ruoli>` oppure `on function|schema|sequence|all`). Quindi: nessuna parola `grant`/`revoke` dentro corpi di funzione, stringhe di eccezione o testo non commentato; nei commenti `--` va bene. Ruoli ammessi solo authenticated, anon, service_role, public.
- Nessun `--` dentro stringhe SQL.
- La migrazione NON ha `begin;`/`commit;`.

## 2. `docs/sql/2026-12-07_inviti-sicuri_in_produzione-supabase.sql`
Prima riga: `-- Database: postgres del progetto Supabase di produzione · Connessione DBeaver: produzione-supabase`. Poi 3-6 righe di commento: cosa fa, che è la copia di `supabase/migrations/20261207000000_inviti_sicuri.sql`, che si lancia tutto con «Esegui script» (Alt+X), che è rieseguibile, che cambia il codice d'invito di ogni spazio condiviso (chi aspettava di entrare col vecchio codice ne riceve uno nuovo dal proprietario). Poi `begin;`, il contenuto della migrazione IDENTICO, `commit;`. (Questo file non sta in `supabase/migrations/`, quindi i test non lo leggono.)

## 3. Script di verifica (senza accenti, stile di `supabase/verifica-rls.sql`)
- Negli otto script, ogni `select invite_code as codice from public.spaces where id = :'condiviso' \gset` va sostituito. Guarda se la riga gira dentro un blocco `set local role authenticated` con i claims del proprietario: in quel caso `select public.invite_code_of(:'condiviso') as codice \gset`; se gira come postgres (fuori dal blocco), `select code as codice from public.space_invites where space_id = :'condiviso' \gset`. Stesso criterio per ogni altra lettura di `invite_code`.
- `verifica-rls.sql`: la sezione 5 (`s.invite_code is null as senza_codice`) diventa `not exists (select 1 from space_invites i where i.space_id = s.id) as senza_codice`. Aggiungi in fondo, prima della pulizia finale se c'è, sezioni nuove numerate, ognuna con l'esito atteso nell'`\echo`:
  a. privilegi: `has_table_privilege('authenticated','public.space_invites','SELECT')` (atteso f); colonna `invite_code` assente da spaces (`select count(*) from information_schema.columns where table_schema='public' and table_name='spaces' and column_name='invite_code'`, atteso 0); EXECUTE di authenticated su invite_code_of, rotate_invite_code, delete_my_account (atteso t) e di anon (atteso f).
  b. S1: come Alice proprietaria, `invite_code_of` dello spazio condiviso (atteso: un codice di 8 caratteri); Bruno entra con quel codice; come Bruno `invite_code_of` (atteso null) e `rotate_invite_code` (atteso ERRORE 42501); Alice rimuove Bruno; il codice è cambiato (atteso t confrontando vecchio e nuovo, letti come postgres da space_invites); Bruno prova `join_space` col vecchio codice (atteso null) e vede 0 righe dello spazio; Alice chiama `rotate_invite_code` (atteso codice nuovo, diverso).
  c. S3: prima che Bruno venga rimosso al punto b (o con una seconda entrata col codice nuovo) Bruno scrive una nota nello spazio condiviso; dopo la rimozione, come Bruno: `update notes set title = 'x'` SENZA filtro e `delete from notes` SENZA filtro (atteso: UPDATE 0 / DELETE 0; leggi poi come postgres che la nota è intatta). Più una query catalogo su `pg_policies` per le sette tabelle della sezione 1h, cmd UPDATE e DELETE: `qual` e (per UPDATE) `with_check` contengono `is_space_member` (atteso: tutte t).
  d. Profilo: come Alice `update profiles set avatar_url = 'http://esempio.it/a.png' where id = <alice>` (atteso ERRORE check), `'https://esempio.it/a.png'` (atteso UPDATE 1), un display_name di 201 caratteri con `repeat('a',201)` (atteso ERRORE check).
  e. delete_my_account: crea Carla (insert in auth.users come la sezione 5, id `33333333-...`), Carla crea uno spazio condiviso, Bruno ci entra col codice (invite_code_of come Carla), Carla crea anche uno spazio condiviso dove è sola; come Carla `select public.delete_my_account();` (atteso: nessun errore); come postgres: Carla non c'è più in auth.users né in profiles (atteso 0), il primo spazio esiste con owner_id = Bruno (atteso t), il secondo non esiste più (atteso 0); come anon (`set local role anon`) `select public.delete_my_account()` (atteso ERRORE permesso).
  Se lo script ha una pulizia finale degli utenti di prova, aggiungi Carla.

## 4. App
### `Models/Space.cs`
Togli la proprietà `InviteCode` (riga 21) e aggiorna il commento a riga 18-19 se nomina il codice; nel `<summary>` aggiungi una frase: il codice invito non sta più qui ma in `space_invites`, che il client non legge; lo dà `SpaceRepository.CodiceInvitoAsync` al solo proprietario.

### `Services/SpaceRepository.cs`
- Due metodi nuovi dopo `EntraAsync` (riga 58-63), stesso stile (client da `_supabase.GetClientAsync()`, `client.Rpc<string?>(..., new Dictionary<string, object> { ["p_space"] = spazioId.ToString() })`):
  - `public async Task<string?> CodiceInvitoAsync(Guid spazioId)` → `invite_code_of`; restituisce la stringa con `Trim('"')` o null se vuota/null. Summary: null se non sei il proprietario o lo spazio è personale (il database non distingue).
  - `public async Task<string> CambiaCodiceAsync(Guid spazioId)` → `rotate_invite_code`; se la risposta è null o vuota `throw new InvalidOperationException("Il database non ha restituito il codice nuovo.")`. Summary: lancia se non sei il proprietario (il database rifiuta).
- `internal static string? AvatarAmmesso(string? url)`: restituisce `url` solo se `url` non è null, `url.Length <= 2000`, `Uri.TryCreate(url, UriKind.Absolute, out var u)` e `u.Scheme == Uri.UriSchemeHttps`; altrimenti null. Summary: lo stesso vincolo di `profiles_avatar_url_forma` nel database, ripetuto qui perché il dato arriva da un altro utente e il database di produzione può non avere ancora la migrazione; senza, il browser di chi apre lo spazio contatterebbe un server scelto da un altro membro.
- `MembriAsync` riga 125: `perId.TryGetValue(m.UserId, out var q) ? AvatarAmmesso(q.AvatarUrl) : null,`.
- Il commento della classe e di `EntraAsync` restano veri; aggiorna solo ciò che citasse il codice letto da `spaces`.

### `Pages/SpaceDetail.razor`
- Campo nuovo `private string? codice;` e `private bool cambioCodiceInCorso` NON serve: usa `occupato`.
- In `OnParametersSetAsync`, azzera `codice = null;` insieme agli altri azzeramenti (riga 177-180). Dopo `sonoProprietario = ...` (riga 195), se `sonoProprietario && !spazio.IsPersonal`, leggi il codice in un `try` suo, dopo il controllo `if (mia != generazione) return;` come gli altri await: `codice = await Repository.CodiceInvitoAsync(Id);`. Nel `catch` di questo try: `Diagnostica.ErroreGestito($"[Spazi] Lettura del codice invito non riuscita: {ex.Message}");` e `codice = null;` (la pagina resta usabile; la scheda mostra il messaggio di codice non disponibile).
- La scheda «Codice invito» (righe 78-88) cambia condizione: `@if (sonoProprietario && !spazio.IsPersonal)`. Contenuto:
  - `<h2>Codice invito</h2>`
  - `<p class="testo-tenue">Chi ha questo codice può entrare. Lo vedi solo tu: dallo solo a chi vuoi dentro. Cambia da solo ogni volta che qualcuno esce o viene rimosso.</p>`
  - se `codice` non è vuoto: `<div class="campo"><code class="codice-grande">@codice</code><button class="btn" @onclick="Copia" disabled="@occupato">@(copiato ? "Copiato" : "Copia")</button><button class="btn" @onclick="CambiaCodice" disabled="@occupato">Cambia codice</button></div>`
  - altrimenti: `<p class="testo-tenue">Il codice non è disponibile in questo momento. Ricarica la pagina per riprovare.</p>`
- `Copia()` (riga 381-395): usa `codice` al posto di `spazio!.InviteCode`.
- Metodo nuovo `CambiaCodice()`, stesso schema di `Rinomina` (`occupato = true; errore = avviso = null; try ... catch ... finally { occupato = false; }`): `codice = await Repository.CambiaCodiceAsync(Id); copiato = false; avviso = "Codice cambiato: quello di prima non funziona più.";` Nel catch: `Diagnostica.ErroreGestito($"[Spazi] Cambio del codice invito non riuscito: {ex.Message}");` e `errore = "Non è stato possibile cambiare il codice: il database ha rifiutato la richiesta, oppure non è stato raggiunto. Ricarica la pagina per vedere qual è il codice adesso.";` (nessuna promessa sullo stato: la risposta può perdersi dopo un cambio riuscito; commento breve che lo dica, come a riga 294-297).
- `Rimuovi` (riga 264-302): dopo la rilettura dei membri (nel try annidato a riga 281-288) rileggi anche `codice = await Repository.CodiceInvitoAsync(Id);` dentro lo stesso try annidato; l'avviso diventa `$"{m.Nome} non fa più parte dello spazio. Il codice invito è cambiato: a chi deve entrare da adesso dai quello nuovo."`.
- Testi: riga 32 diventa `<p>Il codice invito lo vede solo il proprietario. Cambia da solo ogni volta che qualcuno esce o viene rimosso, e il proprietario può cambiarlo quando vuole: chi aveva quello vecchio non entra più.</p>`; riga 140 diventa `Smetterai di vederne il contenuto. Per rientrare ti servirà un codice nuovo da chi possiede lo spazio.`; il commento a riga 15-17 va allineato (oggi dice «il codice invito non ha scadenza né revoca»).

### `Pages/Spaces.razor` (solo testi)
- riga 12: `<p>Da uno spazio condiviso si può uscire dalla sua pagina: smetti di vederne il contenuto, e per rientrare serve un codice nuovo da chi lo possiede.</p>`
- riga 11: `<p>Uno spazio si condivide col codice invito, che vede solo chi lo possiede: chi ce l'ha entra e vede tutto quello che contiene. Lo spazio personale non si condivide.</p>`
- riga 154: `errore = "Codice non valido. Controlla di averlo copiato per intero; se è passato del tempo, chiedine uno aggiornato a chi possiede lo spazio, perché cambia ogni volta che qualcuno esce.";` (resta vago sul perché, come dice il commento a riga 152-153).

## 5. Test
TEST NUOVO: Eton.Tests/PolicyScritturaTests.cs
TEST NUOVO: Eton.Tests/AvatarAmmessoTests.cs
- `PolicyScritturaTests`: legge le migrazioni come fa `PrivilegiInsertTests.LeggiGrantInsert` (risale da `AppContext.BaseDirectory` fino a `supabase/migrations`, file in ordine ordinale, testo dopo `--` tolto, spazi collassati, split su `;`). Per ogni frammento che comincia con `create policy` estrae nome, tabella e comando (regex su `create policy (\w+) on public\.(\w+) for (update|delete)`), tenendo l'ULTIMA definizione per (tabella, comando). `[Theory]` con `[InlineData]` per le sette tabelle × {update, delete}: l'ultima policy esiste e contiene `public.is_space_member(space_id)` nella parte `using (...)`; per update anche nella parte `with check (...)` (basta contare almeno 2 occorrenze per update, almeno 1 per delete). Nomi dei test in italiano, stile `PrivilegiInsertTests` (es. `L_ultima_policy_di_scrittura_pretende_l_appartenenza`).
- `AvatarAmmessoTests`: `SpaceRepository.AvatarAmmesso` — https valido → stesso valore; `http://...` → null; `javascript:alert(1)` → null; `//esempio.it/a.png` → null; null e "" → null; https lungo 2001 caratteri → null; https di esattamente 2000 → valore.
Pattern di riferimento per lo stile dei test: `Eton.Tests/MarkdownRendererTests.cs:70-85` (Theory con InlineData su `UrlAmmessa`).

## Budget di complessità
Nessuna astrazione nuova; nessun tipo nuovo nell'app (solo le due classi di test); un helper con un solo call-site resta inline, eccetto `AvatarAmmesso` che è `internal static` perché è testato. Nessun pacchetto nuovo.

## Ritorno
`FATTO / DEVIAZIONI / VERIFICA / NOTE`. In VERIFICA: le righe `test rosso` (punto 1 dell'ordine di lavoro) e le prime righe di esito di build e test finali. In NOTE: per ognuno degli otto script, quale forma hai usato (invite_code_of o space_invites) e perché.

verifica: `mcp__synapse__diagnostics` sui file .cs/.razor toccati, poi `mcp__synapse__build root=G:\Sviluppo\Eton\.unita\01-inviti-sicuri` e `mcp__synapse__test root=G:\Sviluppo\Eton\.unita\01-inviti-sicuri`; `dotnet build|test` in shell lo nega `hooks/build-via-synapse.ps1`, e solo se il tool synapse fallisce si rilancia con `SYNAPSE_DOWN=1` davanti (PowerShell: `$env:SYNAPSE_DOWN=1;`), detto nel resoconto. Il database NON si tocca: niente `db_*`, niente Docker, niente `supabase start`.
