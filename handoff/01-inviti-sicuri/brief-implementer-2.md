BRIEF implementer 2 — unità 01 «inviti sicuri», correzioni dopo la review

ROOT del worktree: G:\Sviluppo\Eton\.unita\01-inviti-sicuri (path relativi a questa cartella). Lavori sopra il diff del brief 1 (non committato): non riscriverlo, applica solo questo.
PROGETTO: nessun CLAUDE.md di progetto; stesse convenzioni del brief 1 (handoff/01-inviti-sicuri/brief-implementer-1.md, sezione «Trappole» compresa: nessuna parola grant/revoke fuori dai comandi, nessun `--` dentro stringhe SQL).
SPECIFICA-UI: guida approvata il 2026-12-06 | docs/direzione-visiva.md — nessun CSS nuovo, solo classi già usate nella pagina.
WCAG: 2.1 AA.

File da toccare: `Pages/SpaceDetail.razor`, `Services/SpaceRepository.cs`, `supabase/migrations/20261207000000_inviti_sicuri.sql`, `docs/sql/2026-12-07_inviti-sicuri_in_produzione-supabase.sql`. Nient'altro (in particolare non toccare `Eton.Tests/PrivilegiInsertTests.cs` né `Eton.Tests/PolicyScritturaTests.cs`).

## 1. SpaceDetail.razor — gara con la navigazione e codice stantio (BH1, BH2, BE3)
a. Helper privato, accanto a `Ricarica()`:
```
// La pagina resta usabile anche senza codice: la scheda lo dice e offre di cambiarlo.
private async Task<string?> CodiceONullaAsync()
{
    try { return await Repository.CodiceInvitoAsync(Id); }
    catch (Exception ex)
    {
        Diagnostica.ErroreGestito($"[Spazi] Lettura del codice invito non riuscita: {ex.Message}");
        return null;
    }
}
```
b. `OnParametersSetAsync`: il blocco try/catch annidato della lettura del codice diventa
```
if (sonoProprietario && !spazio.IsPersonal)
{
    var codiceLetto = await CodiceONullaAsync();
    if (mia != generazione) return;
    codice = codiceLetto;
}
```
c. `Rimuovi`: cattura `var mia = generazione;` in testa. Subito dopo che `EsciAsync` ha reso true, `codice = null;` (il trigger l'ha già invalidato: meglio «non disponibile» che un codice morto con «Copia»). Il try annidato rilegge SOLO i membri; poi, fuori da quel try, `var codiceLetto = await CodiceONullaAsync();`. Dopo ogni await (EsciAsync, MembriAsync, CodiceONullaAsync) `if (mia != generazione) return;` prima di assegnare `membri`, `codice`, `errore` o `avviso` (anche nel ramo false e nel catch esterno: se la generazione è cambiata non si scrive nulla). Assegna `codice = codiceLetto;`. L'avviso finale resta quello di oggi.
d. `CambiaCodice`: cattura `var mia = generazione;` in testa; dopo l'await, `if (mia != generazione) return;` prima di assegnare `codice`, `copiato`, `avviso`; nel catch, stesso controllo prima di `errore`.
e. Scheda «Codice invito»: il pulsante «Cambia codice» c'è anche quando `codice` è vuoto. Struttura: se `codice` non vuoto `<div class="campo">` con codice, Copia e Cambia codice (come oggi); altrimenti `<p class="testo-tenue">Il codice non è disponibile in questo momento. Ricarica la pagina, oppure creane uno nuovo.</p>` seguito da `<div class="azioni"><button class="btn" @onclick="CambiaCodice" disabled="@occupato">Cambia codice</button></div>`.
f. Commento breve sopra CambiaCodice/Rimuovi (una riga ciascuno al massimo) che rimandi al commento su `generazione` in OnParametersSetAsync.

## 2. SpaceRepository.cs (C2 + nota TH1)
a. Helper privato accanto a `LeggiIdRpc`, con summary di una riga che rimanda al suo commento:
```
private static string? LeggiTestoRpc(string? risposta)
    => risposta?.Trim('"') is { Length: > 0 } testo ? testo : null;
```
Usalo in `CodiceInvitoAsync` e `CambiaCodiceAsync` al posto del `Trim('"')` a mano.
b. Il summary di `AvatarAmmesso` oggi promette troppo («senza, il browser di chi apre lo spazio contatterebbe un server scelto da un altro membro»): riscrivilo in modo onesto — scarta ciò che non è https (http, javascript:, data:, relativi) e gli indirizzi oltre 2000 caratteri, come il vincolo `profiles_avatar_url_forma`; NON limita il server: un membro può ancora indicare un'immagine https su un server suo e vedere chi apre lo spazio (S5 di docs/superpowers/specs/2026-11-12-analisi-sicurezza.md, aperto).

## 3. Migrazione `supabase/migrations/20261207000000_inviti_sicuri.sql`
a. `rotate_invite_code` (BH3): al posto dell'`update ... returning`, un upsert che ripara anche lo spazio condiviso rimasto senza riga:
```
insert into space_invites (space_id, code)
select p_space, generate_invite_code() from spaces where id = p_space and not is_personal
on conflict (space_id) do update set code = excluded.code
returning code into v_code;
```
Il controllo `if v_code is null then raise exception 'questo spazio non ha un codice invito'; end if;` resta (vale per lo spazio personale). Commento di due righe: crea la riga se manca (uno spazio nato da una create_space vecchia mentre la migrazione girava), così il proprietario può sempre rimediare da «Cambia codice».
b. `delete_my_account` (BE4): togli `v_erede := null;` e il ramo che cancella lo spazio senza erede; resta `if v_erede is not null then update spaces set owner_id = v_erede where id = r.id; end if;`. La riga dopo il ciclo diventa `delete from spaces where owner_id = v_uid;   -- lo spazio personale e i condivisi dove era solo`. Aggiungi un commento di una riga: `select into` senza righe assegna null. Riformatta la testata della funzione su più righe come le altre (`returns void language plpgsql security definer` / `set search_path = public as $$`): la firma resta esattamente `public.delete_my_account() returns void language plpgsql security definer set search_path = public`.
Nessun'altra modifica alla migrazione.

## 4. `docs/sql/2026-12-07_inviti-sicuri_in_produzione-supabase.sql`
Rigenera il corpo fra `begin;` e `commit;` dalla migrazione aggiornata, identico (le righe di testata restano).

## Ritorno
`FATTO / DEVIAZIONI / VERIFICA / NOTE`.
verifica: `mcp__synapse__diagnostics` sui file .cs/.razor toccati, poi `mcp__synapse__build root=G:\Sviluppo\Eton\.unita\01-inviti-sicuri` e `mcp__synapse__test root=G:\Sviluppo\Eton\.unita\01-inviti-sicuri`; `dotnet build|test` in shell lo nega `hooks/build-via-synapse.ps1`, e solo se il tool synapse fallisce si rilancia con `SYNAPSE_DOWN=1` davanti (PowerShell: `$env:SYNAPSE_DOWN=1;`), detto nel resoconto. Il database NON si tocca.
