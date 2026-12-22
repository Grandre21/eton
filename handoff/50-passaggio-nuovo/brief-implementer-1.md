# Brief 1 — solo test, sul codice di prima

Radice: `G:\Sviluppo\Eton\.unita\50-passaggio-nuovo` (worktree). Tocchi solo `Eton.Tests/`. **Nessun file di produzione.**
**Non compilare e non lanciare test**: li lancia la sessione, che ti dirà l'esito. Puoi usare `mcp__synapse__diagnostics` con `root=` sul worktree.
PROGETTO: nessuno (nessun CLAUDE.md di progetto). Commenti in italiano, nomi dei test in italiano con `_`, come nei file vicini.

TEST NUOVO: Un_passaggio_aggiunto_davanti_a_quello_che_c_era_si_apre_dal_suo_pulsante
TEST NUOVO: Archiviando_gli_avvisi_distinguono_due_passaggi_verso_la_stessa_carta
TEST NUOVO: Due_passaggi_uguali_danno_una_frase_sola_che_li_conta

## A. `Eton.Tests/SchedaCartaTests.cs` (file nuovo)
Difetto: in `Shared/SchedaCarta.razor:80-94` il ciclo dei passaggi non ha `@key`; `@ref="riferimenti[regola.Id]"` si scrive solo quando
l'elemento nasce. Se la regola nuova arriva PRIMA di quella già a schermo, Blazor riusa il primo pulsante per la nuova, il suo id non entra
nel dizionario e il clic lancia `KeyNotFoundException` (riga 86).

Test col motore vero di Blazor, **senza pacchetti nuovi**: una sottoclasse privata minima di
`Microsoft.AspNetCore.Components.RenderTree.Renderer` (`Dispatcher.CreateDefault()`; `HandleException` rilancia, con lo stack;
`UpdateDisplayAsync` ritorna `Task.CompletedTask`), servizi da `ServiceCollection` (transitiva). `SchedaCarta` inietta solo
`CarteRepository`, che il test non usa: registra un'istanza da `RuntimeHelpers.GetUninitializedObject`. `#pragma warning disable BL0006` in testa,
col motivo, come in `Eton.Tests/CampoInputTests.cs:1-3`.
Passi:
1. Rendi `SchedaCarta` con `Voce` di una carta (record `VoceCarta`, `Services/CalcoliCarte.cs:28`), `Dati` con una regola (`Passaggi = [vecchia]`), `NomeDi = _ => null`, `OnPassaggio` che annota la regola e il riferimento ricevuti.
2. Rirendi lo stesso componente con `Passaggi = [nuova, vecchia]`.
3. Trova nei frame correnti (`GetCurrentRenderTreeFrames`) l'`onclick` dei pulsanti dei passaggi nell'ordine a schermo e fai scattare il primo con `DispatchEventAsync`: arriva `nuova`, con un `ElementReference` di `Id` non vuoto. Poi il secondo: arriva `vecchia`, con un riferimento diverso.
Per riconoscere quei pulsanti fra gli altri usa la struttura (es. sono gli unici `button` con classe esattamente `riga-s` e senza `aria-expanded`, se non ci sono movimenti).
Per carte e regole prendi a modello gli helper `Carta`, `Mensile`, `Dati` di `Eton.Tests/CalcoliPassaggiTests.cs:11-55` (sono privati: riscrivi solo ciò che serve).
Budget: un tipo annidato (il renderer), nessun'altra astrazione. Al più ~110 righe.

## B. `Eton.Tests/CalcoliPassaggiTests.cs`
Il testo nuovo di `CalcoliPassaggi.AvvisiArchiviazione` porta l'importo:
- modo fisso: `Se la archivi, si ferma il passaggio automatico di 40,00 € verso «Casa» (ogni mese, il 13).`
- rabbocco: `Se la archivi, si ferma il passaggio automatico fino a 200,00 € verso «Casa» (ogni mese, il 13).`
- N regole che darebbero la stessa identica frase: una frase sola, `Se la archivi, si fermano 2 passaggi automatici di 40,00 € verso «Casa» (ogni mese, il 13).`
Lo spazio prima di `€` è uno spazio normale, come in `Shared/SegnaSpesa.cs` (`{Denaro.Testo(v.Saldo)} €`).
Lavoro:
1. Aggiorna i due testi attesi del test esistente `Archiviando_una_carta_attiva_gli_avvisi_dicono_i_passaggi_che_si_fermano` (riga ~448): `di 40,00 €` verso Casa, `di 10,00 €` da «Mutuo» (ogni lunedì).
2. Accanto, `Archiviando_gli_avvisi_distinguono_due_passaggi_verso_la_stessa_carta`: stessa carta di arrivo e stessa cadenza, un fisso da 40 e un rabbocco a 200 → esattamente le due frasi.
3. `Due_passaggi_uguali_danno_una_frase_sola_che_li_conta`: due fissi da 40 uguali → esattamente la frase «si fermano 2».

Ritorno: `FATTO / DEVIAZIONI / VERIFICA / NOTE`, breve.
