BRIEF 2 — app: «Allinea saldo» e trasferimenti verso fuori (unità 26, Eton, Blazor WebAssembly + Supabase)

PROGETTO: nessun CLAUDE.md di progetto. Convenzioni: commenti e testi in italiano; il testo di un errore del database non va mai all'utente (va in `Diagnostica.ErroreGestito`, all'utente una frase); calcoli puri in `Services/Calcoli*.cs`, senza rete né stato.
SPECIFICA-UI: guida approvata il 2026-12-17 | `docs/direzione-visiva-area-spese.md` con `docs/direzione-visiva.md`. Valori che questa schermata usa (tutti già nelle classi globali di `wwwroot/css/app.css`, da riusare, non da ridefinire): pannello `velo-pannello`/`pannello-spesa` come `Shared/PannelloTrasferimento.razor` (dal basso sotto 900px, da destra da 900px, entra in 560ms); titolo serif 26px con etichetta 14px (`pannello-etichetta`); campi alti 48px, fondo #000, bordo 1px #333333, raggio 8px (`campo`, `etichetta-campo`, `dato`); importo nel pannello mono 26px a destra (`importo-spesa dato`); messaggio d'errore sotto il campo `errore-campo` (--t-sm, #ff9b9b); testo di spiegazione `p.spiega` (--testo-tenue #a1a1a1, --t-sm); pulsante primario «Salva» `btn primario pieno` con rotella e «Salvo…»; pulsanti della scheda `btn compatto` (secondario: trasparente, bordo #333333); cifre con `<Cifra>` e classe `num`; verde --secondario #b6f36a solo per constatare (un'entrata), mai per un'azione; blu solo per premere. Nessun testo sotto 12px, bersagli almeno 44px.
WCAG: 2.1 AA

OBIETTIVO: quando il saldo che Eton mostra per una carta o una sezione non è quello vero, l'utente scrive il saldo vero e la data; Eton mostra la differenza prima di salvare e la registra come trasferimento da fuori (saldo vero più alto) o verso fuori (più basso); differenza zero → non salva. L'allineamento non conta nel mese né nei budget (è un trasferimento: nessun cambio a CalcoliSpese/CalcoliBudget).

FILE DA TOCCARE (solo questi):
- `Models/CardTransfer.cs`
- `Services/CalcoliCarte.cs`
- `Services/CarteRepository.cs`
- `Shared/SchedaCarta.razor`
- `Shared/PannelloAllineamento.razor` (nuovo) e, se serve, `Shared/PannelloAllineamento.razor.css` (nuovo)
- `Pages/Budget.razor`
- `Eton.Tests/CalcoliCarteTests.cs`, `Eton.Tests/CalcoliPassaggiTests.cs`
NON TOCCARE: `Services/CalcoliSpese.cs`, `Services/CalcoliBudget.cs`, `Services/CalcoliFondo.cs`, `Services/Denaro.cs`, `Shared/PannelloTrasferimento.razor`, `supabase/**`, `docs/**`, `handoff/**`. `Services/CalcoliPassaggi.cs` e `Services/PassaggiRepository.cs` non vanno cambiati: dopo il cambio del modello devono compilare così come sono (`CalcoliPassaggi.cs:95` confronta Guid? con Guid, `:105` e `PassaggiRepository.cs:164` assegnano Guid a Guid?); `TrasferimentoGenerato.ToCardId` (`PassaggiRepository.cs:202`) resta `Guid`: un passaggio automatico non va mai verso fuori. Se qualcosa non compila lì, fermati e scrivi BLOCKED.

ORDINE (test prima del codice, §1 del protocollo):
A. Scrivi PRIMA i test nuovi qui sotto, senza toccare nessun file di produzione. Lancia `mcp__synapse__test` (filter `FullyQualifiedName~CalcoliCarteTests|FullyQualifiedName~CalcoliPassaggiTests` va bene): deve fallire in compilazione (firme nuove e `ToCardId = null`). Ricopia nel VERIFICA, per ogni test nuovo, una riga `test rosso  <nome del test>: <riga d'errore ricopiata dall'uscita del comando>` (la stessa riga d'errore del compilatore può valere per più test, se è quella che li ferma).
B. Poi il codice di produzione, poi rilancia i test.

TEST NUOVO: CalcoliCarteTests.Allineamento_con_saldo_vero_piu_alto_entra_da_fuori
TEST NUOVO: CalcoliCarteTests.Allineamento_con_saldo_vero_piu_basso_esce_verso_fuori
TEST NUOVO: CalcoliCarteTests.Allineamento_con_saldo_uguale_non_ha_differenza
TEST NUOVO: CalcoliCarteTests.Allineamento_a_una_data_passata_da_il_saldo_giusto_a_quella_data_e_lascia_le_altre_carte
TEST NUOVO: CalcoliCarteTests.Allineamento_bloccato_su_carta_fondo_archiviata_o_prima_del_saldo_iniziale
TEST NUOVO: CalcoliCarteTests.Saldo_vero_accetta_il_meno_e_lo_zero
TEST NUOVO: CalcoliPassaggiTests.Il_rabbocco_conta_un_trasferimento_verso_fuori_della_carta_di_arrivo

Contenuto dei test (helper esistenti: `CalcoliCarteTests.cs:13-52` — Carta, Spesa, Trasferimento, Fondo, Dati; `CalcoliPassaggiTests.cs:29-43`):
- più alto: carta con saldo iniziale 100 al 1/9, una spesa di 30 il 5/9; saldo vero 80 al 10/9 → `DifferenzaAllineamento` = +10; aggiungendo ai dati il trasferimento che `TrasferimentoDiAllineamento` (vedi sotto) costruisce, `SaldoAFineDi(10/9)` = 80 e il trasferimento ha FromCardId null e ToCardId la carta.
- più basso: stessa carta, saldo vero 50 → −20; il trasferimento ha FromCardId la carta, ToCardId null, Amount 20; dopo, `SaldoAFineDi` = 50 e `Elenco(...)` dà alla carta saldo 50 (nessun movimento dopo il 10/9).
- uguale: saldo vero 70 → 0; `TrasferimentoDiAllineamento` con 0 lancia ArgumentException.
- data passata: carta A (iniziale 100 al 1/9, spese il 5/9 da 30 e il 15/9 da 10) e carta B (iniziale 50, un trasferimento da A a B di 5 il 12/9). Allineamento di A al 10/9 col saldo vero 60 (differenza −10): dopo, `SaldoAFineDi(A, 10/9)` = 60, `SaldoAFineDi(A, 9/9)` invariato (100 − 30 = 70), il saldo finale di A in `Elenco` scende di 10 (= 45: 100−30−10−5−10), e il saldo di B è lo stesso prima e dopo.
- bloccato: `MotivoAllineamentoBloccato` restituisce non-null per una carta con fondo, per una archiviata, per una data prima di `OpeningBalanceOn`; null per una carta normale alla data del saldo iniziale e dopo.
- saldo vero: `ProvaSaldo("−12,50")` e `ProvaSaldo("-12,50")` → −12,50; `"0"` e `"0,00"` → 0; `"1.234,5"`, `""`, `"--3"`, `"-+3"`, `"abc"`, `"1,234"` → false.
- rabbocco: in `CalcoliPassaggiTests`, una regola di rabbocco «fino a 100» verso la carta B; B ha 100 e il giorno prima della data del passaggio esce verso fuori un trasferimento di 30 (FromCardId B, ToCardId null): il passaggio dovuto è 30. Guarda come i test esistenti di rabbocco costruiscono regola e date e rispecchiali.

PRODUZIONE:
1. `Models/CardTransfer.cs:18`: `public Guid? ToCardId`, con un commento come quello di `FromCardId` alla riga 16: «Null = soldi che escono verso fuori (un allineamento del saldo); mai entrambe null». Aggiorna il `<summary>` della classe (righe 6-7) che oggi dice «fra due carte dello spazio, o dall'esterno verso una carta».
2. `Services/CalcoliCarte.cs`, vicino a `SaldoPrimaDi` (`:84-91`), quattro metodi pubblici statici, ciascuno col suo `<summary>`:
   - `decimal SaldoAFineDi(Guid cartaId, DatiCarte dati, DateTime data)` = `SaldoPrimaDi(cartaId, dati, data.Date.AddDays(1))`: il saldo alla fine del giorno, quello che la banca mostra la sera.
   - `decimal DifferenzaAllineamento(Guid cartaId, DatiCarte dati, DateTime data, decimal saldoVero)` = `saldoVero - SaldoAFineDi(...)`; >0 entra da fuori, <0 esce verso fuori, 0 niente.
   - `string? MotivoAllineamentoBloccato(Card carta, DateTime data)`: «Questa carta ha il saldo del suo fondo: non si allinea.» se `FundId` non null; «È archiviata: riattivala per allinearla.» se archiviata; se `data.Date < carta.OpeningBalanceOn.Date` «Prima del saldo iniziale (<Testi.DataSola(OpeningBalanceOn)>) non si allinea: scegli quel giorno o uno dopo.» (verifica che `Testi.DataSola` esista e cosa restituisce; motivo: `MovimentiDi` `:166-168` ignora i trasferimenti prima del saldo iniziale, quindi l'allineamento non conterebbe); altrimenti null.
   - `CardTransfer TrasferimentoDiAllineamento(Guid spazioId, Guid cartaId, decimal differenza, DateTime data, string? nota, Guid? autore)`: differenza 0 → ArgumentException; >0 → FromCardId null, ToCardId cartaId, Amount differenza; <0 → FromCardId cartaId, ToCardId null, Amount −differenza; Id nuovo; TransferredOn = data.Date; Note = nota trim o null se vuota; CreatedBy = autore.
   - `bool ProvaSaldo(string? testo, out decimal saldo)`: il saldo vero può essere negativo (carta di credito) o zero, mentre `Denaro.Verifica` rifiuta zero e negativi (`Services/Denaro.cs:66-100`). Trim; toglie al più UN segno iniziale «-» o «−» (U+2212); il resto non deve iniziare con «+» o «-»; se `Denaro.Verifica(resto)` è `Valido` → ±valore; se è `NonPositivo` (cioè il resto è uno zero) → 0; altrimenti false con saldo 0.
   Nessun altro membro nuovo in CalcoliCarte.
3. `Services/CarteRepository.cs`, dopo `TrasferisciAsync` (`:139-155`), `Task<CardTransfer> AllineaAsync(Guid spazioId, Guid autore, Guid cartaId, decimal differenza, DateTime data, string? nota)`: costruisce con `CalcoliCarte.TrasferimentoDiAllineamento` (con `ExpenseRepository.PerIlDatabase(data)` per la data, come `:150`), inserisce come `TrasferisciAsync`, stessa eccezione se il database non restituisce la riga. `TrasferisciAsync` non cambia.
4. `Shared/SchedaCarta.razor`:
   - `TestoMovimento` (`:177-186`): per un trasferimento in uscita con `ToCardId` null il testo è «Verso fuori» (oggi diventerebbe «Verso un'altra carta», `:184` + `NomeCarta` `:175`). Usa `trasferimento is { ToCardId: null }`, non `trasferimento?.ToCardId is null` (un trasferimento non trovato non è «fuori»).
   - nuovo `[Parameter] public EventCallback<ElementReference> OnAllinea { get; set; }`, con un nuovo `ElementReference pulsanteAllinea` in `:125`.
   - nelle azioni (`:79-95`), subito dopo «Trasferisci» e prima di «Passaggio automatico», dentro il ramo `!Voce.Archiviata`, solo se `Voce.Fondo is null`: `<button type="button" class="btn compatto" @ref="pulsanteAllinea" @onclick="() => OnAllinea.InvokeAsync(pulsanteAllinea)" disabled="@Fermo">Allinea saldo</button>`.
5. `Shared/PannelloAllineamento.razor` (nuovo): stessa struttura di `Shared/PannelloTrasferimento.razor` da riga 1 a 212 (sempre nel DOM, `aperto` e `inert`, Escape, fuoco al primo campo all'apertura e all'invocante alla chiusura, `occupato` in finally, niente chiusura durante il salvataggio, `PostgrestException` con `LimitiCampi.Messaggio` e poi la frase generica). Parametri: `Aperto`, `SpazioId`, `NomeSpazio`, `VoceCarta? Voce`, `DatiCarte? Dati`, `ElementReference? Invocante`, `OnChiudi`, `OnSalvato`. Contenuto:
   - testata: etichetta «In <NomeSpazio>», titolo «Allinea saldo»; sotto la testata, nel corpo, `<p class="spiega">` «Scrivi il saldo che vedi nella banca o nell'app per <nome della voce>. Eton registra la differenza come un movimento da fuori o verso fuori: non conta nelle spese del mese.»
   - campo «Saldo vero» (input testo, `class="importo-spesa dato"`, `inputmode="decimal"`, placeholder «0,00», `@bind:event="oninput"`); errore sotto se non vuoto e `!ProvaSaldo`: «Scrivi un importo, per esempio 1234,56 o −20.»
   - campo «Data» come `PannelloTrasferimento.razor:57-69` ma `max` = oggi, e `DataRagionevole` con anno ≥ 2000 e data ≤ oggi (messaggio: «La data dev'essere fra il 2000 e oggi.»); sotto, se `MotivoAllineamentoBloccato` non è null, il motivo in `errore-campo`.
   - riepilogo, solo con saldo valido, data valida e nessun motivo: due righe in un `<dl class="allineamento">` o simile: «In Eton a fine giornata» con `SaldoAFineDi` e «Differenza» con `+X € · entra da fuori` (classe `verde` sul numero, come `SchedaCarta.razor:173`) o `−X € · esce verso fuori`, oppure, con differenza 0, `<p class="spiega">` «Il saldo è già giusto: non c'è niente da allineare.». Importi con `<Cifra Valore=… />&#160;€` e segno «−» vero, come `SchedaCarta.razor:173`. Usa `aria-live="polite"` sul riepilogo.
   - campo «Nota» precompilato «Allineamento» a ogni apertura, `maxlength="200"`, modificabile.
   - «Salva» abilitato solo con: Voce e Dati non null, saldo valido, data valida, nessun motivo, differenza ≠ 0. Salva chiama `Carte.AllineaAsync(SpazioId, autore, Voce.Carta!.Id, differenza, data, nota)` con l'autore come `PannelloTrasferimento.razor:181-186`; la differenza si ricalcola al click sugli stessi Dati.
   - all'apertura (passaggio da chiuso ad aperto, come `:133-144`): saldo vuoto, data oggi, nota «Allineamento», errore null.
   - stili: se servono oltre alle classi globali, in `Shared/PannelloAllineamento.razor.css` (scoped), solo con variabili della guida (`--t-sm`, `--testo-tenue`, `--testo`, `--s1..--s3`, `--bordo`), righe del riepilogo almeno 44px, etichetta a sinistra e cifra a destra come `SchedaCarta.razor.css:3-14`.
6. `Pages/Budget.razor`:
   - le due `<SchedaCarta …>` (`:116-118` e `:507-508`) ricevono `OnAllinea="r => ApriAllineamento(voce, r)"` / `(s, r)`.
   - stato: `pannelloAllineamentoAperto` accanto agli altri (`:305`), `VoceCarta? voceInAllineamento`; chiusura forzata insieme agli altri dove `:373` li chiude.
   - `ApriAllineamento(VoceCarta voce, ElementReference chiamante)` e `ChiudiPannelloAllineamento()` vicino a `ApriTrasferimento` (`:602-625`).
   - `<PannelloAllineamento Aperto=… SpazioId="@Spazi.Attivo.Id" NomeSpazio="@Spazi.Attivo.Name" Voce="@voceInAllineamento" Dati="@datiCarte" Invocante="@invocante" OnChiudi="ChiudiPannelloAllineamento" OnSalvato="SuSalvato" />` subito dopo `<PannelloTrasferimento …>` (`:273-275`); aggiorna il commento di `:267` («I due pannelli» → quanti sono davvero).

BUDGET DI COMPLESSITÀ: nessuna astrazione nuova oltre ai cinque metodi statici di CalcoliCarte, `AllineaAsync` e il componente nuovo; un solo tipo nuovo (il componente); nessun helper con un solo call-site fuori da questi; non cambiare la firma di `TrasferisciAsync` né il comportamento di `PannelloTrasferimento`.

verifica: `mcp__synapse__diagnostics` sui file toccati, poi `mcp__synapse__build`/`test`; `dotnet build|test` in shell lo nega `hooks/build-via-synapse.ps1`, e solo se il tool synapse fallisce si rilancia con `SYNAPSE_DOWN=1` davanti (PowerShell: `$env:SYNAPSE_DOWN=1;`), detto nel resoconto. Alla fine la suite intera, `mcp__synapse__test` senza filtro: oggi 683 verdi, più i nuovi.

RITORNO: FATTO / DEVIAZIONI / VERIFICA (righe `test rosso`, riga di riepilogo di `mcp__synapse__test` finale) / NOTE, oppure BLOCKED:.
