BRIEF 2 — «Invita una persona», le cancellazioni nella pagina dello spazio, Benvenuto, verifica-rls

Worktree: G:\Sviluppo\Eton\.unita\06-invito-e-cancellazioni (path assoluti, tutto qui dentro).
PROGETTO: nessuno (nessun CLAUDE.md di progetto). Convenzioni da rispecchiare: commenti in italiano che dicono il PERCHÉ
(Pages/SpaceDetail.razor ne è pieno: stessa voce); testi a schermo in italiano semplice; Diagnostica.ErroreGestito per
ogni catch, mai il testo dell'eccezione all'utente (Pages/SpaceDetail.razor:225-234).
SPECIFICA-UI: guida approvata il 2026-12-06 | docs/direzione-visiva.md — valori usati qui:
  - pulsante primario = `btn primario` (§4 Pulsanti); secondario = `btn`; in una riga di elenco `btn compatto`
    (altezza piena 48px = --tocco, app.css:928). Bersagli almeno 44px (§7 regola 6).
  - §7 regola 3: azioni distruttive in zona propria con filetto e 24px sopra, conferma in riquadro a parte: la zona la
    rende già Shared/ConfermaAzione.razor coi parametri `Titolo`, `Spiegazione`, `Perdita` (brief 1, già applicato:
    leggi il componente prima di cominciare). `Perdita` da sola (senza Titolo) rende solo il riquadro
    `<p class="conferma-perdita" role="alert">` nel ramo armato, con `flex-basis: 100%`.
WCAG: 2.1 AA.

TEST NUOVO: Eton.Tests/MessaggioInvitoTests.cs
Scrivilo PER PRIMO, prima di qualunque modifica di produzione, lancialo con `mcp__synapse__test
root=G:\Sviluppo\Eton\.unita\06-invito-e-cancellazioni filter=FullyQualifiedName~MessaggioInvito` sul codice di prima
(non compilerà: va bene, è il rosso) e ricopia nel VERIFICA la riga
    test rosso  MessaggioInvitoTests: <riga d'errore del compilatore ricopiata dall'uscita del comando>
Poi scrivi il codice e rilancia lo stesso comando finché è verde.
Contenuto del test (namespace Eton.Tests, stile di Eton.Tests/AvatarAmmessoTests.cs):
  - `SpaceDetail.MessaggioInvito("Casa", "AB12CD34", "https://eton.example/")` contiene: «Casa», "AB12CD34",
    "https://eton.example/" e «Ho ricevuto un codice» (con le virgolette basse);
  - il codice compare una volta sola;
  - con un nome che contiene spazi e apostrofi ("Casa d'Andrea") il nome compare intatto.
  (`Eton.Pages.SpaceDetail` è la classe del componente: aggiungi `using Eton.Pages;`.)

## 1. Pages/SpaceDetail.razor

a) Funzione pura, nel blocco @code:
     public static string MessaggioInvito(string nomeSpazio, string codice, string indirizzo)
   rende esattamente (righe separate da "\n"):
     Ti invito nello spazio «{nomeSpazio}» su Eton.
     1. Apri {indirizzo} ed entra con Google.
     2. Apri la pagina Spazi e tocca «Ho ricevuto un codice».
     3. Scrivi questo codice: {codice}
   L'indirizzo che passa la pagina è `Navigation.BaseUri`.

b) Query `?invita=1`: `[SupplyParameterFromQuery(Name = "invita")] public int? Invita { get; set; }`. Campo
   `bool invitoAperto`; in OnParametersSetAsync, nel blocco degli azzeramenti in testa (:188-192), `invitoAperto =
   Invita == 1;`.

c) Markup: per `sonoProprietario && !spazio.IsPersonal`, PRIMA della scheda «Rinomina» (cioè subito dopo errore/avviso):
     <div class="azioni">
         <button type="button" class="btn primario" aria-expanded="@(invitoAperto ? "true" : "false")"
                 aria-controls="scheda-invito" @onclick="() => invitoAperto = !invitoAperto">Invita una persona</button>
     </div>
   (aria-expanded vuole la stringa: v. Pages/NoteEdit.razor:64.)
   La scheda «Codice invito» di oggi (:78-99) si sposta subito sotto, si rende SOLO con `invitoAperto`, prende
   `id="scheda-invito"` e la classe aggiuntiva `scheda-invito` (`<div class="scheda scheda-invito" id="scheda-invito">`).
   Dentro, nel ramo col codice, la riga `.campo` diventa: il `<code class="codice-grande">`, poi
     <button type="button" class="btn primario" @onclick="InviaInvito" disabled="@occupato">Invia l'invito</button>
   poi «Copia» e «Cambia codice» come oggi. Il testo tenue :82 diventa:
     «Con «Invia l'invito» scegli come mandarlo — WhatsApp, un messaggio, una email: il testo è già scritto e contiene il
     codice. «Copia» copia il solo codice. Lo vedi solo tu, e cambia da solo ogni volta che qualcuno esce o viene rimosso.»
   Il ramo senza codice resta com'è.

d) InviaInvito: modulo JS caricato una volta, come in Pages/NoteEdit.razor:260-274 (import in OnAfterRenderAsync al
   firstRender, `IJSObjectReference? modulo`, try/catch con Diagnostica) e rilasciato in `DisposeAsync` come
   NoteEdit.razor:295-312 (qui senza `base.Dispose()`: aggiungi `@implements IAsyncDisposable`). Il modulo è
   `./js/condividi.js` (sotto). Il metodo:
     - se `modulo is null` o `codice` vuoto: `avviso` = frase del caso «fallito» qui sotto, e return;
     - `errore = avviso = null; copiato = false;`
     - `var esito = await modulo.InvokeAsync<string>("condividi", $"Invito a {spazio!.Name}", MessaggioInvito(spazio.Name, codice, Navigation.BaseUri));`
     - "condiviso" o "annullato": nessun messaggio (la condivisione del telefono ha già detto tutto, o è stata chiusa);
     - "copiato": avviso = «Qui la condivisione non si apre: il messaggio con il codice è stato copiato. Incollalo in
       WhatsApp, in un SMS o in una email.»
     - "fallito" o eccezione (catch con Diagnostica.ErroreGestito("[Spazi] Invio dell'invito non riuscito: …")):
       avviso = «Non è stato possibile né aprire la condivisione né copiare il messaggio. Manda tu il codice qui sopra a
       chi vuoi invitare, e digli di toccare «Ho ricevuto un codice» nella pagina Spazi.»
   Nessun `occupato` attorno (la condivisione non scrive dati).

e) «Rimuovi» nella riga del membro (:120-123): al posto del `<button class="btn piccolo">`:
     <ConfermaAzione Chiave="@m.UtenteId" Etichetta="Rimuovi" EtichettaConferma="Sì, rimuovi"
                     Occupato="@occupato" OnConferma="() => Rimuovi(m)"
                     Perdita="@($"Togliendo {m.Nome} dallo spazio non vedrà più niente di quello che contiene, e il codice invito cambierà. Quello che ha scritto resta.")" />

f) «Elimina lo spazio» (ramo `sonoProprietario` di :129-155): sostituisci la `scheda pericolo` del proprietario con
     <ConfermaAzione Chiave="@Id" Occupato="@occupato" OnConferma="Elimina"
                     Titolo="Elimina lo spazio"
                     Spiegazione="Sparisce per tutti i membri, insieme a tutto quello che contiene."
                     Etichetta="Elimina lo spazio" EtichettaConferma="Sì, elimina lo spazio"
                     Perdita="@($"Eliminando «{spazio.Name}» cancelli per tutti i membri le note, le collezioni con i voti, le spese, i budget e le ricorrenti che contiene. Non si può annullare.")" />
   Il ramo del non proprietario («Esci dallo spazio», `scheda pericolo`) resta identico. Togli il campo
   `confermaRichiesta` e i suoi usi (:165, :191, :415): lo stato di conferma ora vive nel componente.
   Resta l'ultima cosa della pagina.

g) Aiuto in testa, terzo paragrafo (:32) diventa: «Il codice invito lo vede solo il proprietario, che con «Invita una
   persona» lo manda in un messaggio già scritto. Cambia da solo ogni volta che qualcuno esce o viene rimosso, e il
   proprietario può cambiarlo quando vuole: chi aveva quello vecchio non entra più.» Aggiorna anche il commento
   :15-19 se cita testi che non ci sono più.

## 2. Pages/SpaceDetail.razor.css — FILE NUOVO
  /* commento: perché ciascuna regola */
  .membro { flex-wrap: wrap; }                 /* il riquadro di conferma di «Rimuovi» va a capo a tutta riga */
  .scheda-invito .campo { flex-wrap: wrap; }   /* codice e tre pulsanti non stanno su 360px */
Niente altro. NON toccare wwwroot/css/app.css.

## 3. wwwroot/js/condividi.js — FILE NUOVO
  export async function condividi(titolo, testo) — Web Share con ripiego sulla copia; rende una stringa:
    - se `navigator.share` esiste: `await navigator.share({ title: titolo, text: testo })` → "condiviso";
      se rifiuta con `e.name === "AbortError"` → "annullato"; con altri errori prosegue al ripiego;
    - ripiego: `await navigator.clipboard.writeText(testo)` → "copiato"; se lancia o manca → "fallito".
  Commento in testa: perché il ripiego (Web Share non c'è su Firefox desktop né su http non sicuro). Nient'altro.

## 4. Pages/Spaces.razor
  - `@inject AuthStateService AuthState`; campo `Guid? mioId`; in OnInitializedAsync, DENTRO il try esistente dopo
    `AssicuraCaricatoAsync`: `if (Guid.TryParse(await AuthState.GetUserIdAsync(), out var id)) mioId = id;`
    (stesso pattern di Pages/NoteEdit.razor:200).
  - Nel `<li>` dell'elenco (:33-45), con `var invitabile = !s.IsPersonal && s.OwnerId == mioId;`:
      <li class="@(invitabile ? "con-invito" : null)">
          <a class="riga riga-spazio" …invariato…>…</a>
          @if (invitabile)
          {
              <a class="btn compatto" href="spaces/@s.Id?invita=1" aria-label="@($"Invita una persona in {s.Name}")">Invita una persona</a>
          }
      </li>
    (il nome accessibile contiene il testo visibile: WCAG 2.5.3.)
  - Scheda «Entra con un codice» (:60-69): titolo «Ho ricevuto un codice»; testo tenue «Scrivi il codice che ti ha
    mandato chi ti ha invitato.»
  - Scheda «Crea uno spazio», testo tenue :51: «Ne diventi il proprietario, e poi inviti chi vuoi con «Invita una persona».»
  - Aiuto (:11): «Per far entrare qualcuno in uno spazio tuo tocca «Invita una persona»: gli arriva un messaggio con il
    codice. Se il codice l'hai ricevuto tu, scrivilo in «Ho ricevuto un codice». Lo spazio personale non si condivide.»
    Il secondo paragrafo resta.

## 5. Pages/Spaces.razor.css — FILE NUOVO (perimetro allargato dal capo)
  .elenco-spazi li.con-invito { display: flex; align-items: center; gap: var(--s2); padding-right: var(--s4);
                                border-bottom: 1px solid var(--bordo); }
  .elenco-spazi li.con-invito:last-child { border-bottom: none; }
  .elenco-spazi li.con-invito > .riga { flex: 1; min-width: 0; border-bottom: none; }
  Commento: il filo di separazione passa dalla riga al <li> perché ora la riga ha un fratello (app.css:1455, :1465);
  un pulsante dentro un link non è ammesso.

## 6. Pages/Benvenuto.razor
  :101 e :111 «codice di sei caratteri» → «codice di otto caratteri» (generate_invite_code ne produce 8:
  supabase/verifica-rls.sql sezione 3). Nient'altro.

## 7. supabase/verifica-rls.sql
  Prima di `\echo '=== FINE ==='` (:338) una sezione nuova, SENZA accenti (v. :19-20 del file):
    \echo '=== 19. Chiavi esterne verso auth.users e regola di cancellazione (atteso: nessuna NO ACTION o RESTRICT, che farebbe fallire delete_my_account) ==='
    select conrelid::regclass as tabella, conname as vincolo,
           case confdeltype when 'a' then 'NO ACTION' when 'r' then 'RESTRICT' when 'c' then 'CASCADE'
                            when 'n' then 'SET NULL' when 'd' then 'SET DEFAULT' end as alla_cancellazione
    from pg_constraint
    where contype = 'f' and confrelid = 'auth.users'::regclass
    order by 1, 2;

## Budget di complessità
Nessuna astrazione nuova; nessun tipo nuovo; un helper con un solo call-site va inline (MessaggioInvito resta un metodo
perché lo usa anche il test). File nuovi: SpaceDetail.razor.css, Spaces.razor.css, js/condividi.js, il test.
NON toccare: Shared/ConfermaAzione.razor(.css) (già fatto dal brief 1), Pages/SpesaEdit.razor, Layout/,
Pages/Home.razor, Pages/Spese.razor, wwwroot/css/app.css, supabase/migrations/, docs/, Services/.

## Verifica
`mcp__synapse__diagnostics` sui file toccati, poi `mcp__synapse__build`/`test` con `root=G:\Sviluppo\Eton\.unita\06-invito-e-cancellazioni`;
`dotnet build|test` in shell lo nega `hooks/build-via-synapse.ps1`, e solo se il tool synapse fallisce si rilancia con
`SYNAPSE_DOWN=1` davanti (PowerShell: `$env:SYNAPSE_DOWN=1;`), detto nel resoconto.
Riporta FATTO / DEVIAZIONI / VERIFICA (con la riga `test rosso`) / NOTE, elencando i file creati.
