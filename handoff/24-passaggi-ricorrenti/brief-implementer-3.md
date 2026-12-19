# Brief C — interfaccia: impostare e vedere i passaggi automatici dalla scheda della carta

PROGETTO: nessun CLAUDE.md di progetto; convenzioni = i brief A e B in questa cartella (`brief-implementer-1.md`,
`brief-implementer-2.md`: leggili, il codice che hanno prodotto è già nell'albero) e i file vicini citati.
SPECIFICA-UI: guida approvata il 2026-12-17 | `docs/direzione-visiva-area-spese.md` — nessun valore visivo nuovo e
nessun CSS nuovo: il pannello è quello della guida (classi di `Shared/PannelloTrasferimento.razor`: `velo-pannello`,
`pannello-spesa`, `pannello-testa`, `pannello-corpo`, `campi-spesa campi-ricorrente`, `campo`, `etichetta-campo`,
`spiega`, `errore-campo`, `pannello-staccato`, `pannello-piede`, `btn primario pieno`); le righe nella scheda sono le
righe-scheda già usate per i movimenti (`righe-s`, `riga-s`, `voce`, `n`, `sotto`, `importo num`) e l'intestazione di
gruppo è `bf-riporto` come in `Pages/Budget.razor:492`.
WCAG: 2.1 AA (provvisoria): ogni campo ha la sua `<label>`, il pannello ha `role="dialog"`, `aria-modal`,
`aria-labelledby`, Escape chiude, il fuoco va al primo campo all'apertura e torna all'invocante alla chiusura (tutto già
nella forma di PannelloTrasferimento: copiala).

## Obiettivo
Dalla scheda di una carta (o di una sezione) in «Carte e budget» si vedono i passaggi automatici che la toccano e se ne
crea uno nuovo, si modifica o si elimina. Il pannello imposta: da quale carta, verso quale, «una cifra fissa» o
«riempi fino a», l'importo, ogni mese (giorno del mese) o ogni settimana (giorno della settimana), da quando, una nota.

## File (solo questi)
1. NUOVO `Shared/PannelloPassaggio.razor` — stessa struttura, stessi stati e stesso ciclo di
   `Shared/PannelloTrasferimento.razor` (leggilo per intero: apertura/chiusura, `eraAperto`, `mettiFuoco`, `Invocante`,
   `occupato` in un finally, errori del database mai mostrati grezzi). Per la gestione degli esiti di salvataggio
   (Salvata/Conflitto/Sparita/Rifiutata) e per i catch rispecchia `Shared/PannelloCarta.razor` righe 308-378 (anche il
   catch `CalcoliCarte.RifiutoDelleRegole(ex.Content)` → rilettura e frase).
   Parametri: `Aperto`, `SpazioId`, `NomeSpazio`, `Voci` (IReadOnlyList<VoceCarta>, le stesse di «Trasferisci»),
   `Regola` (`CardTransferRule?`, null = nuovo), `Da` (`Guid?`, la carta di partenza proposta per un passaggio nuovo),
   `Invocante`, `OnChiudi`, `OnSalvato`. Inject `PassaggiRepository` e `AuthStateService`.
   Campi, in quest'ordine:
   - «Da» — select con tutte le `Voci` (testo `PagataCon.Etichetta(v)`, come in PannelloTrasferimento:27). In modifica
     è disabilitato, e sotto `<p class="spiega">Le carte non si cambiano: per cambiarle elimina il passaggio e creane un altro.</p>`
   - «Verso» — select con le `Voci` senza fondo (`v.Fondo is null`). Disabilitato in modifica. Errori sotto il campo
     (`errore-campo`): da = verso → «Scegli due carte diverse.»; se «Da» è una sezione (`v.Sezione`) e «Verso» non è la
     sua madre → «Da una sezione i soldi tornano solo alla carta che la contiene.»
   - «Quanto» — select: «Una cifra fissa» (`ModoPassaggio.Fisso`) / «Riempi fino a una cifra» (`ModoPassaggio.Rabbocco`).
   - «Importo» (con fisso) oppure «Fino a» (con rabbocco) — input come l'importo di PannelloTrasferimento:48-53
     (`Denaro.Verifica`, `Testi.MessaggioImporto`).
   - «Ogni» — select: «Mese» / «Settimana».
   - con «Mese»: «Il giorno» — input `type="number"` min 1 max 31, errore «Un giorno fra 1 e 31.»; con «Settimana»:
     «Il giorno» — select lunedì … domenica (valori 1..7).
   - «A partire dal» — date, come «Data» di PannelloTrasferimento:55-67 (stessa guardia DataRagionevole e stessi messaggi).
   - «Nota» — input testo maxlength 150, placeholder «Facoltativa».
   - sotto i campi una `<p class="spiega">` fissa: «Si fa da solo quando è il giorno, e non conta nel mese. Con «Riempi
     fino a» passa solo quanto manca alla carta di arrivo per arrivare a quella cifra: se ce l'ha già, non passa niente.»
   - in modifica, se `CalcoliPassaggi.MotivoFermo(regola, carte)` non è null, la frase in un `<p class="spiega">` in testa ai campi.
   - in modifica, un blocco `pannello-staccato` con `ConfermaAzione` (Shared/ConfermaAzione.razor: `Etichetta="Elimina il
     passaggio"`, `EtichettaConferma="Sì, eliminalo"`, `Chiave` = id della regola, `Occupato`) e sotto
     `<p class="spiega">I trasferimenti già fatti restano.</p>`; a eliminazione riuscita `OnSalvato` e `OnChiudi`; se
     `EliminaAsync` torna false: «Non è stato eliminato: può eliminarlo chi l'ha creato o chi possiede lo spazio.»
   - Titolo h2: «Nuovo passaggio automatico» o «Passaggio automatico». Pulsante «Salva» / «Salvo…».
   Il pannello ha bisogno delle carte per MotivoFermo: aggiungi il parametro `Carte` (`IReadOnlyList<Card>`).
   Valori iniziali di un passaggio nuovo: Da = parametro `Da`; Verso = la prima voce di Verso diversa da Da; Fisso;
   importo vuoto; Mese; giorno = oggi; A partire dal = oggi; nota vuota. In modifica: i valori della regola.
   Salva: `PassaggiRepository.CreaAsync(SpazioId, autore, DatiPassaggio)` o `SalvaAsync(regola.Id, versione, DatiPassaggio)`
   (leggi le firme reali in `Services/PassaggiRepository.cs`).
2. `Shared/SchedaCarta.razor` — sotto le righe dei movimenti (e sopra il trasferimento armato) un gruppo «Passaggi
   automatici», solo se esistono regole con `FromCardId` o `ToCardId` uguale alla carta della voce
   (`Dati.Passaggi`): `<div class="bf-riporto"><span>Passaggi automatici</span></div>` e un `<ul class="righe-s">` con
   un `<button type="button" class="riga-s">` per regola che chiama `OnPassaggio.InvokeAsync((regola, riferimento))`.
   Nella riga: `n` = «Verso {nome della carta di arrivo}» se la regola parte da qui, altrimenti «Da {nome della carta di
   partenza}»; `sotto` = `CalcoliPassaggi.Cadenza(regola)` e, se fermo, « · » + il motivo; `importo num` = «fino a
   {cifra} €» per un rabbocco, «{cifra} €» per un fisso, con «−» davanti se esce da qui e «+» (classe `verde`, come i
   movimenti in entrata alla riga 145 di oggi) se entra. La cifra con `<Cifra Valore=… />` e `&#160;€` come nelle righe vicine.
   Nei `bf-azioni`, solo se la voce non è archiviata, dopo «Trasferisci»: `<button class="btn compatto">Passaggio automatico</button>`
   che chiama `OnPassaggio.InvokeAsync((null, riferimento))`. Il nome del parametro nuovo:
   `[Parameter] public EventCallback<(CardTransferRule? Regola, ElementReference Riferimento)> OnPassaggio { get; set; }`.
   I riferimenti dei bottoni delle righe: un `Dictionary<Guid, ElementReference>` come `pulsantiFondo` in Budget.razor:288.
3. `Pages/Budget.razor` — ospita `<PannelloPassaggio … />` accanto a PannelloTrasferimento (riga 273-275), con
   `Voci="@vociTrasferibili"`, `Carte="@(datiCarte?.Carte ?? [])"`, `Regola="@passaggioInGestione"`,
   `Da="@passaggioDa"`, `Invocante="@invocante"`, `OnChiudi` (chiude) e `OnSalvato="SuSalvato"`. Campi
   `pannelloPassaggioAperto`, `passaggioInGestione`, `passaggioDa`, azzerati nel cambio di spazio come gli altri
   (righe 352-371). Metodo `ApriPassaggio(VoceCarta voce, (CardTransferRule? Regola, ElementReference Riferimento) e)`:
   regola = e.Regola, da = voce.Carta!.Id, invocante = e.Riferimento, apri. Passa `OnPassaggio` alle due `<SchedaCarta>`
   (righe 116-118 e 500-501).

NON TOCCARE: ogni file `.cs` di Services e Models (se ti manca qualcosa da lì, è un BLOCKED: con la firma che ti serve),
`Shared/PannelloTrasferimento.razor`, `Shared/PannelloCarta.razor`, ogni `.css`, ogni migration,
`handoff/PIANO.md`, `handoff/CODA.md`.

Budget di complessità: un componente nuovo; nessun CSS; nessuna classe C# nuova; un helper con un solo call-site va inline.

verifica: `mcp__synapse__diagnostics` sui file toccati, poi `mcp__synapse__build`/`test`; `dotnet build|test` in shell
lo nega `hooks/build-via-synapse.ps1`, e solo se il tool synapse fallisce si rilancia con `SYNAPSE_DOWN=1` davanti
(PowerShell: `$env:SYNAPSE_DOWN=1;`), detto nel resoconto. Non aprire un browser.
